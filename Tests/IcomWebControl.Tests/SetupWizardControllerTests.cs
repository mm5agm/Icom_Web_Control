using System.Text.Json;
using System.Text.RegularExpressions;
using Icom_Web_Control.Controllers;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>
/// The first-run setup wizard's API (/api/setup-wizard): it saves the radio
/// model, port, baud rate, band plan and SWR stop and nothing else, and only values
/// the Settings page offers.
/// </summary>
[Collection("SetupWizard")]
public class SetupWizardControllerTests : IDisposable
{
    private readonly Func<bool> _savedCheck = SetupWizardController.ChecksUsbLines;

    public SetupWizardControllerTests() => SetupWizardController.ChecksUsbLines = () => false;
    public void Dispose() => SetupWizardController.ChecksUsbLines = _savedCheck;

    private sealed class Store : ISettingsService
    {
        public ApplicationSettings Settings { get; set; } = new()
        {
            RadioModel = "IC-7300MK2", SerialPort = "COM8", BaudRate = 19200, BandPlan = "Region1",
        };
        public int Saves { get; private set; }
        public bool FirstRun { get; set; }
        public bool IsFirstRun => FirstRun;
        public Task<ApplicationSettings> GetSettingsAsync() => Task.FromResult(Settings);
        public Task SaveSettingsAsync(ApplicationSettings settings) { Saves++; Settings = settings; return Task.CompletedTask; }
        public string GetSettingsFilePath() => "(memory)";
        public void InvalidateCache() { }
    }

    private static SetupWizardController Make(Store store) =>
        new(store, null, NullLogger<SetupWizardController>.Instance);

    private static JsonElement Body(IActionResult r)
    {
        var ok = Assert.IsType<OkObjectResult>(r);
        return JsonSerializer.SerializeToElement(ok.Value);
    }

    [Fact]
    public async Task SavesTheRadioPortAndBaudAndLeavesTheRestAlone()
    {
        var store = new Store();
        store.Settings.HttpPort = 8090;
        store.Settings.PowerOffAtExit = true;
        var body = Body(await Make(store).Radio(new("IC-9700", " COM12 ", 115200), default));

        Assert.True(body.GetProperty("saved").GetBoolean());
        Assert.True(body.GetProperty("changed").GetBoolean());
        Assert.Equal("IC-9700", store.Settings.RadioModel);
        Assert.Equal("COM12", store.Settings.SerialPort);
        Assert.Equal(115200, store.Settings.BaudRate);
        Assert.Equal(8090, store.Settings.HttpPort);
        Assert.True(store.Settings.PowerOffAtExit);
        Assert.Equal("Region1", store.Settings.BandPlan);
    }

    [Theory]
    [InlineData("FTdx10", "COM5", 19200)]
    [InlineData(null, "COM5", 19200)]
    [InlineData("IC-7300", "", 19200)]
    [InlineData("IC-7300", "   ", 19200)]
    [InlineData("IC-7300", "COM5", 12345)]
    public async Task RefusesAnythingSettingsWouldNotOfferAndSavesNothing(string? model, string port, int baud)
    {
        var store = new Store();
        var r = await Make(store).Radio(new(model, port, baud), default);
        Assert.IsType<BadRequestObjectResult>(r);
        Assert.Equal(0, store.Saves);
        Assert.Equal("IC-7300MK2", store.Settings.RadioModel);
    }

    [Fact]
    public async Task SwrStopSavesOnlyItselfAndRefusesALimitOutOfRange()
    {
        var store = new Store();
        Assert.True(store.Settings.SwrStopEnabled);
        Assert.Equal(3.0, store.Settings.SwrStopLimit);
        Body(await Make(store).SwrStop(new(false, 2.5)));
        Assert.False(store.Settings.SwrStopEnabled);
        Assert.Equal(2.5, store.Settings.SwrStopLimit);
        Assert.Equal("Region1", store.Settings.BandPlan);
        Assert.Equal(2.5, Body(await Make(store).State()).GetProperty("swrStopLimit").GetDouble());
        foreach (var bad in new[] { 1.0, 9.0, double.NaN })
            Assert.IsType<BadRequestObjectResult>(await Make(store).SwrStop(new(true, bad)));
        Assert.Equal(1, store.Saves);
    }

    [Fact]
    public async Task AMacPortIsAccepted()
    {
        var store = new Store();
        Body(await Make(store).Radio(new("IC-7300", "/dev/cu.SLAB_USBtoUART", 115200), default));
        Assert.Equal("/dev/cu.SLAB_USBtoUART", store.Settings.SerialPort);
    }

    [Fact]
    public async Task SameValuesAreNotAChange()
    {
        var store = new Store();
        var body = Body(await Make(store).Radio(new("IC-7300MK2", "com8", 19200), default));
        Assert.False(body.GetProperty("changed").GetBoolean());
        Assert.False(body.GetProperty("restartNeeded").GetBoolean());
    }

    [Fact]
    public async Task ANewModelNeedsARestartExceptOnANewInstallation()
    {
        var store = new Store();
        Assert.True(Body(await Make(store).Radio(new("IC-7100", "COM8", 19200), default))
            .GetProperty("restartNeeded").GetBoolean());

        var fresh = new Store { FirstRun = true };
        Assert.False(Body(await Make(fresh).Radio(new("IC-7100", "COM8", 19200), default))
            .GetProperty("restartNeeded").GetBoolean());

        // A new port or rate alone reconnects without a restart.
        Assert.False(Body(await Make(new Store()).Radio(new("IC-7300MK2", "COM9", 9600), default))
            .GetProperty("restartNeeded").GetBoolean());
    }

    [Fact]
    public async Task OffWindowsItSaysWhyThePortStaysShutUntilTheUsbLinesAreConfirmed()
    {
        SetupWizardController.ChecksUsbLines = () => true;
        var store = new Store();
        var body = Body(await Make(store).Radio(new("IC-7300", "/dev/cu.usbserial-1", 115200), default));
        var notReady = body.GetProperty("notReady").GetString();
        Assert.NotNull(notReady);
        Assert.Contains("/dev/cu.usbserial-1", notReady);
        Assert.Contains("USB SEND", notReady);
        Assert.Equal(1, store.Saves);

        store.Settings.UsbLinesOffConfirmedFor = store.Settings.UsbLinesKey();
        body = Body(await Make(store).Radio(new("IC-7300", "/dev/cu.usbserial-1", 115200), default));
        Assert.Equal(JsonValueKind.Null, body.GetProperty("notReady").ValueKind);
    }

    [Fact]
    public async Task OnWindowsThereIsNoNotReady()
    {
        var body = Body(await Make(new Store()).Radio(new("IC-7300", "COM3", 115200), default));
        Assert.Equal(JsonValueKind.Null, body.GetProperty("notReady").ValueKind);
    }

    [Fact]
    public async Task SavesOnlyAListedBandPlan()
    {
        var store = new Store();
        Assert.IsType<BadRequestObjectResult>(await Make(store).BandPlan(new("Mars")));
        Assert.Equal(0, store.Saves);

        Body(await Make(store).BandPlan(new("Region2")));
        Assert.Equal("Region2", store.Settings.BandPlan);
        Assert.Equal("IC-7300MK2", store.Settings.RadioModel);
    }

    [Fact]
    public async Task StateMapsTheOldBandPlanNamesAndBlanksUnknownValues()
    {
        var store = new Store { FirstRun = true };
        store.Settings.BandPlan = "USA";
        var body = Body(await Make(store).State());
        Assert.True(body.GetProperty("firstRun").GetBoolean());
        Assert.Equal("Region2", body.GetProperty("bandPlan").GetString());
        Assert.Equal("IC-7300MK2", body.GetProperty("radioModel").GetString());

        store.Settings.BandPlan = "UK";
        store.Settings.RadioModel = "FTdx10";
        body = Body(await Make(store).State());
        Assert.Equal("Region1", body.GetProperty("bandPlan").GetString());
        Assert.Equal("", body.GetProperty("radioModel").GetString());
    }

    [Theory]
    [InlineData("IC-7300", 115200)]
    [InlineData("IC-9700", 115200)]
    [InlineData("IC-7300MK2", 19200)]
    [InlineData("IC-7100", 19200)]
    public void SuggestsTheRateTheSettingsPageAdvises(string model, int baud) =>
        Assert.Equal(baud, SetupWizardOptions.SuggestedBaud(model));

    [Fact]
    public void TheWizardOffersWhatTheSettingsPageOffers()
    {
        var src = File.ReadAllText(Locate("Pages/Settings.cshtml"));
        string[] OptionsOf(string field)
        {
            var m = Regex.Match(src, $"<select asp-for=\"Settings\\.{field}\"[^>]*>(.*?)</select>", RegexOptions.Singleline);
            Assert.True(m.Success, field);
            return Regex.Matches(m.Groups[1].Value, "<option value=\"([^\"]+)\"").Select(x => x.Groups[1].Value).ToArray();
        }

        Assert.Equal(OptionsOf("RadioModel"), SetupWizardOptions.Models.Select(x => x.Value));
        Assert.Equal(OptionsOf("BaudRate"), SetupWizardOptions.Bauds.Select(x => x.ToString()));
        Assert.Equal(OptionsOf("BandPlan"), SetupWizardOptions.BandPlans.Select(x => x.Value));
    }

    private static string Locate(string relative)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Icom_Web_Control.csproj"))) dir = dir.Parent;
        return Path.Combine(dir!.FullName, relative);
    }
}
