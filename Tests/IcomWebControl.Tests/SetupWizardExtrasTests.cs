using System.Text.Json;
using System.Text.RegularExpressions;
using Icom_Web_Control.Controllers;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>
/// The setup wizard's extra pages (About you and one page per feature):
/// each page writes only its own fields, whatever else the request holds.
/// </summary>
[Collection("SetupWizard")]
public class SetupWizardExtrasTests
{
    [Fact]
    public async Task About_you_saves_the_callsign_as_the_cluster_login_and_nothing_else()
    {
        var (c, s) = New(new ApplicationSettings { DxClusterHost = "dx.example", SerialPort = "COM3" });
        Assert.IsType<OkObjectResult>(await c.You(new(" g4abc ")));
        Assert.Equal("G4ABC", s.Saved!.DxClusterLoginCallsign);
        Assert.Equal("dx.example", s.Saved.DxClusterHost);
        Assert.Equal("COM3", s.Saved.SerialPort);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABCDEF")]
    [InlineData("G4<script>")]
    [InlineData(null)]
    public async Task About_you_refuses_what_is_not_a_callsign(string? call)
    {
        var (c, s) = New(new ApplicationSettings());
        Assert.IsType<BadRequestObjectResult>(await c.You(new(call)));
        Assert.Null(s.Saved);
    }

    [Fact]
    public async Task A_page_ignores_fields_that_are_not_its_own()
    {
        var (c, s) = New(new ApplicationSettings { SerialPort = "COM3", DxClusterEnabled = false });
        var r = Ok(await c.SaveExtra("logger", Body(new { Log4omCallsignEnabled = true, SerialPort = "COM9", DxClusterEnabled = true, N1mmSpotFeedAllowNetwork = true })));
        Assert.Equal(true, Prop(r, "success"));
        Assert.True(s.Saved!.Log4omCallsignEnabled);
        Assert.Equal("COM3", s.Saved.SerialPort);
        Assert.False(s.Saved.DxClusterEnabled);
        Assert.False(s.Saved.N1mmSpotFeedAllowNetwork);
    }

    [Fact]
    public async Task Spots_needs_an_address_a_port_and_the_callsign_from_About_you()
    {
        var (c, s) = New(new ApplicationSettings { DxClusterLoginCallsign = "" });
        var r = Ok(await c.SaveExtra("spots", Body(new { DxClusterEnabled = true, DxClusterHost = "dx.example", DxClusterPort = 7300 })));
        Assert.Equal(false, Prop(r, "success"));
        Assert.Contains("About you", (string)Prop(r, "error")!);
        Assert.Null(s.Saved);

        (c, s) = New(new ApplicationSettings { DxClusterLoginCallsign = "G4ABC" });
        Assert.Equal(false, Prop(Ok(await c.SaveExtra("spots", Body(new { DxClusterEnabled = true, DxClusterHost = "", DxClusterPort = 7300 }))), "success"));
        Assert.Equal(false, Prop(Ok(await c.SaveExtra("spots", Body(new { DxClusterEnabled = true, DxClusterHost = "dx.example", DxClusterPort = 70000 }))), "success"));
        Assert.Null(s.Saved);

        Assert.Equal(true, Prop(Ok(await c.SaveExtra("spots", Body(new { DxClusterEnabled = true, DxClusterHost = " dx.example ", DxClusterPort = 7373 }))), "success"));
        Assert.True(s.Saved!.DxClusterEnabled);
        Assert.Equal("dx.example", s.Saved.DxClusterHost);
        Assert.Equal(7373, s.Saved.DxClusterPort);
        Assert.Equal("G4ABC", s.Saved.DxClusterLoginCallsign);
    }

    [Fact]
    public async Task Spots_can_be_turned_off_without_an_address()
    {
        var (c, s) = New(new ApplicationSettings { DxClusterEnabled = true, DxClusterHost = "old" });
        Assert.Equal(true, Prop(Ok(await c.SaveExtra("spots", Body(new { DxClusterEnabled = false, DxClusterHost = "", DxClusterPort = 0 }))), "success"));
        Assert.False(s.Saved!.DxClusterEnabled);
        Assert.Equal(7300, s.Saved.DxClusterPort);
    }

    [Fact]
    public async Task Logger_sets_its_two_switches_and_names_the_spot_feed_port()
    {
        var (c, s) = New(new ApplicationSettings { N1mmSpotFeedPort = 7374 });
        var r = Ok(await c.SaveExtra("logger", Body(new { Log4omCallsignEnabled = false, N1mmSpotFeedEnabled = true })));
        Assert.False(s.Saved!.Log4omCallsignEnabled);
        Assert.True(s.Saved.N1mmSpotFeedEnabled);
        Assert.Contains("7374", (string)Prop(r, "message")!);
    }

    [Theory]
    [InlineData("ft8")]
    [InlineData("cw")]
    [InlineData("audio")]
    [InlineData("../settings")]
    public async Task A_page_with_no_fields_or_an_unknown_page_saves_nothing(string id)
    {
        var (c, s) = New(new ApplicationSettings());
        Assert.IsType<NotFoundObjectResult>(await c.SaveExtra(id, Body(new { SerialPort = "COM9" })));
        Assert.Null(s.Saved);
    }

    [Fact]
    public void Every_field_on_the_Setup_page_is_one_its_page_saves_and_none_keys_the_radio()
    {
        var root = RepoRoot();
        var page = File.ReadAllText(Path.Combine(root, "Pages", "Setup.cshtml"));
        var controller = File.ReadAllText(Path.Combine(root, "Controllers", "SetupWizardController.cs"));
        var keys = Regex.Matches(page, @"key: '(\w+)'").Select(m => m.Groups[1].Value).ToList();
        Assert.NotEmpty(keys);
        foreach (var k in keys)
        {
            Assert.Contains($"nameof(s.{k})", controller);
            Assert.DoesNotMatch("(?i)ptt|tune|keying|keyer|dtr|rts|vox|transmit|power", k);
        }
    }

    // Users have thought IWC downloads, installs and sets up WSJT-X and the
    // loggers. Every page with steps for another program says it does not.
    [Fact]
    public void Every_page_with_steps_for_another_program_says_the_user_installs_it()
    {
        var page = File.ReadAllText(Path.Combine(RepoRoot(), "Pages", "Setup.cshtml"));
        var blocks = Regex.Split(page, @"(?=\bid: '\w+', label)").Skip(1).ToList();
        Assert.NotEmpty(blocks);
        foreach (var b in blocks.Where(b => b.Contains("how: [")))
        {
            var id = Regex.Match(b, @"id: '(\w+)'").Groups[1].Value;
            Assert.True(b.Contains("install: {"), $"{id} has steps for another program but no install box");
            Assert.Matches(@"title: 'IWC does not download or install", b);
            Assert.Matches(@"short: 'You download, install and set up", b);
        }
        Assert.Equal(2, blocks.Count(b => b.Contains("install: {")));
    }

    [Fact]
    public async Task Extras_state_returns_the_fields()
    {
        var (c, _) = New(new ApplicationSettings { DxClusterLoginCallsign = "G4ABC", DxClusterPort = 7373 });
        var r = Ok(await c.Extras());
        var values = (Dictionary<string, object?>)Prop(r, "values")!;
        Assert.Equal("G4ABC", values["callsign"]);
        Assert.Equal(7373, values["DxClusterPort"]);
    }

    private static OkObjectResult Ok(IActionResult r) => Assert.IsType<OkObjectResult>(r);

    private static Dictionary<string, JsonElement> Body(object o) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(JsonSerializer.Serialize(o))!;

    private static object? Prop(OkObjectResult r, string name) =>
        r.Value!.GetType().GetProperty(name)!.GetValue(r.Value);

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Icom_Web_Control.csproj"))) dir = dir.Parent;
        return dir!.FullName;
    }

    private static (SetupWizardController, FakeSettings) New(ApplicationSettings s)
    {
        var fake = new FakeSettings(s);
        return (new SetupWizardController(fake, null, NullLogger<SetupWizardController>.Instance), fake);
    }

    private sealed class FakeSettings(ApplicationSettings s) : ISettingsService
    {
        public ApplicationSettings? Saved { get; private set; }
        public bool IsFirstRun => false;
        public Task<ApplicationSettings> GetSettingsAsync() => Task.FromResult(s);
        public Task SaveSettingsAsync(ApplicationSettings settings) { Saved = settings; return Task.CompletedTask; }
        public string GetSettingsFilePath() => "";
        public void InvalidateCache() { }
    }
}
