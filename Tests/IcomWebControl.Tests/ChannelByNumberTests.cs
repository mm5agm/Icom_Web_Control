using System.Reflection;
using Icom_Web_Control.Controllers;
using Icom_Web_Control.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using RadioWebControl.Core.Models;
using RadioWebControl.Core.Services;
using Xunit;

namespace IcomWebControl.Tests;

/// <summary>
/// A memory channel typed by its number (IWC D#318): an empty one is never gone
/// to, and a frequency the radio refuses is not reported as set.
/// </summary>
public class ChannelByNumberTests
{
    [Theory]
    [InlineData(3, 200, "select 3")]
    [InlineData(4, 409, null)]      // empty
    [InlineData(5, 504, null)]      // no answer
    [InlineData(0, 400, null)]
    [InlineData(496, 400, null)]
    public async Task InMemoryModeOnlyAChannelThatHoldsSomethingIsSelected(int ch, int status, string? sent)
    {
        var (c, radio) = New();
        Assert.Equal(status, Status(await c.RadioSelectChannel(ch, check: true)));
        Assert.Equal(sent == null ? Array.Empty<string>() : new[] { sent }, radio.Sent);
    }

    [Fact]
    public async Task TheEmptyChannelIsNamedByItsBank()
    {
        var (c, _) = New();
        var r = Assert.IsAssignableFrom<ObjectResult>(await c.RadioSelectChannel(104, check: true));
        Assert.Contains("B-05 is empty.", r.Value!.ToString());
    }

    [Fact]
    public async Task AVfoTunedToAChannelTheRadioRefusesSaysSo()
    {
        var (c, radio) = New();
        Assert.Equal(200, Status(await c.RadioChannelToVfo(3, "a")));
        radio.Refuse = true;
        var r = Assert.IsAssignableFrom<ObjectResult>(await c.RadioChannelToVfo(3, "a"));
        Assert.Equal(502, r.StatusCode);
        Assert.Contains("press MEMO first", r.Value!.ToString());
    }

    // While M▸SCAN is in use the number is a place in its list (D#318).
    [Fact]
    public async Task APlaceInTheScannedListIsGoneToAndARefusalSaysWhy()
    {
        var (c, radio) = New();
        Assert.Equal(200, Status(await c.ScanGo(2)));
        Assert.Contains("inUse = True, number = 2, count = 2", c.ScanStatus() is OkObjectResult ok ? ok.Value!.ToString() : "");
        Assert.Equal(409, Status(await c.ScanGo(3)));
        radio.Refuse = true;
        var r = Assert.IsAssignableFrom<ObjectResult>(await c.ScanGo(1));
        Assert.Equal(409, r.StatusCode);
        Assert.Contains("press VFO first", r.Value!.ToString());
        Assert.Contains("number = 2", ((OkObjectResult)c.ScanStatus()).Value!.ToString());   // still there
        Assert.Equal(200, Status(await c.RadioSelectChannel(3, check: true)));
        Assert.Contains("inUse = False", ((OkObjectResult)c.ScanStatus()).Value!.ToString());
    }

    private static int? Status(IActionResult r) => Assert.IsAssignableFrom<ObjectResult>(r).StatusCode;

    private static (MemoryController, FakeRadio) New()
    {
        var radio = DispatchProxy.Create<IRadioController, FakeRadio>();
        var (_, state, settings, _) = TestHost.NewControllerWithHub(new ReplayCivClient(CivRecording.Load()));
        var file = Path.Combine(Path.GetTempPath(), $"iwc-tests-{Guid.NewGuid():N}.json");
        var memories = new MemoryService(file);
        foreach (var hz in new long[] { 7_074_000, 0, 14_074_000 })
            memories.AddAsync(new AppMemory { Label = "M", FrequencyHz = hz, Mode = "USB" }).Wait();
        File.Delete(file);
        return (new MemoryController(null!, settings, state, NullLogger<MemoryController>.Instance, null!, null!, radio,
            new MemoryListScanner(memories, new IcomListScanRadio(radio, state)),
            new IcomRadioScan(radio, () => false, () => 0),
            new RadioChannelList(radio, state, NullLogger<RadioChannelList>.Instance)), (FakeRadio)(object)radio);
    }

    public class FakeRadio : DispatchProxy
    {
        public List<string> Sent { get; } = new();
        public bool Refuse { get; set; }

        protected override object? Invoke(MethodInfo? method, object?[]? args)
        {
            switch (method!.Name)
            {
                case "get_IsConnected": return true;
                case "get_ModelId": return "IC-7100";
                case nameof(IRadioController.ReadMemoryChannelAsync):
                    var ch = (int)args![0]!;
                    return Task.FromResult<RadioMemoryChannel?>(ch switch
                    {
                        3 => new RadioMemoryChannel { Channel = 3, FrequencyHz = 14_025_000, Mode = "CW" },
                        5 => null,
                        _ => new RadioMemoryChannel { Channel = ch, IsEmpty = true },
                    });
                case nameof(IRadioController.SelectMemoryChannelAsync):
                    Sent.Add($"select {args![0]}");
                    return Task.FromResult(true);
                case nameof(IRadioController.SetFrequencyHzAsync):
                    return Task.FromResult(!Refuse);
            }
            if (method.ReturnType == typeof(Task)) return Task.CompletedTask;
            if (method.ReturnType == typeof(void)) return null;
            throw new NotSupportedException(method.Name);
        }
    }
}
