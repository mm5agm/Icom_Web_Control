using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Icom_Web_Control.Controllers;
using Icom_Web_Control.Services;

namespace IcomWebControl.Tests;

/// <summary>
/// The voice keyer TRANSMITS, so these check the frames it puts on the bus
/// and, above all, when it puts none. All on a simulated radio: nothing here
/// can reach a real one. 28 00 0n still needs a bench check.
/// </summary>
public class VoiceKeyerControllerTests
{
    [Theory]
    [InlineData(1, "28 00 01")]
    [InlineData(8, "28 00 08")]
    public async Task A_memory_in_USB_sends_28_00_n(int channel, string body)
    {
        var (c, bus) = await New(mode: "USB");
        await c.Play(new VoiceKeyerController.PlayRequest(channel), CancellationToken.None);
        Assert.Equal(["FE FE B6 E0 " + body + " FD"], bus.SentHex);
    }

    [Theory]
    [InlineData("CW")]
    [InlineData("USB-D")]
    [InlineData("FM-D")]
    [InlineData("RTTY")]
    [InlineData("DV")]
    [InlineData("WFM")]
    public async Task Outside_a_phone_mode_nothing_is_sent(string mode)
    {
        var (c, bus) = await New(mode: mode);
        var r = await c.Play(new VoiceKeyerController.PlayRequest(1), CancellationToken.None);
        Assert.Equal(409, Assert.IsType<ObjectResult>(r).StatusCode);
        Assert.Empty(bus.Sent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public async Task A_channel_outside_1_to_8_is_refused(int channel)
    {
        var (c, bus) = await New(mode: "USB");
        Assert.IsType<BadRequestObjectResult>(await c.Play(new VoiceKeyerController.PlayRequest(channel), CancellationToken.None));
        Assert.Empty(bus.Sent);
    }

    [Fact]
    public async Task Stop_sends_28_00_00_in_any_mode()
    {
        var (c, bus) = await New(mode: "CW");
        await c.Stop(CancellationToken.None);
        Assert.Equal(["FE FE B6 E0 28 00 00 FD"], bus.SentHex);
    }

    [Fact]
    public async Task In_split_the_other_VFO_is_checked()
    {
        var (c, bus) = await New(mode: "USB", split: 1, modeB: "CW");
        var r = await c.Play(new VoiceKeyerController.PlayRequest(1), CancellationToken.None);
        Assert.Equal(409, Assert.IsType<ObjectResult>(r).StatusCode);
        Assert.Empty(bus.Sent);
    }

    [Fact]
    public async Task Status_never_sends()
    {
        var (c, bus) = await New(mode: "LSB");
        Assert.IsType<OkObjectResult>(c.Status());
        Assert.Empty(bus.Sent);
    }

    private static async Task<(VoiceKeyerController, SimulatedRadioClient)> New(string mode, int split = 0, string? modeB = null)
    {
        var bus = new SimulatedRadioClient(0xB6);
        var (radio, state) = TestHost.NewController(bus);
        Assert.True(await radio.ConnectAsync());
        bus.Sent.Clear();
        state.ActiveVfo = 0;
        state.SplitMode = split;
        state.ModeA = mode;
        state.ModeB = modeB ?? mode;
        return (new VoiceKeyerController(radio, state, NullLogger<VoiceKeyerController>.Instance), bus);
    }
}
