using Icom_Web_Control.Controllers;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>
/// The operator's CAT buttons. A button only sends commands on a short list of
/// receive and operating settings; nothing that could transmit or change what the
/// radio keeps gets out, at save or at press. The frames are checked at the bus.
/// </summary>
public sealed class CatButtonsTests
{
    private static byte[] Bytes(string hex) => Convert.FromHexString(hex.Replace(" ", ""));

    [Theory]
    [InlineData("05 00 40 07 14 00")]        // 14.074 MHz
    [InlineData("06 01 02")]                 // USB, FIL2
    [InlineData("07 01")]                    // VFO B
    [InlineData("0F 01")]                    // split on
    [InlineData("11 20")]                    // attenuator
    [InlineData("12 00 01")]                 // receive antenna
    [InlineData("14 06 01 28")]              // NR level
    [InlineData("14 0A 00 64")]              // RF power
    [InlineData("16 40 01")]                 // NR on
    [InlineData("16 65 01")]                 // IP+
    [InlineData("1A 03 20")]                 // filter width
    [InlineData("1A 06 01 01")]              // data mode
    [InlineData("1B 00 08 85")]              // 88.5 Hz tone
    [InlineData("21 00 50 00 00")]           // RIT +50 Hz
    [InlineData("25 01 00 40 07 14 00")]     // the other VFO's frequency
    [InlineData("26 00 01 01 01")]           // USB-D, FIL1
    [InlineData("27 15 00 00 00 05 00 00")]  // scope span
    public void ReceiveAndOperatingSettingsAreAllowed(string hex) => Assert.Null(CatButtonCommands.Problem(Bytes(hex)));

    // Written out rather than taken from the list, so that a slip in it fails here.
    [Theory]
    [InlineData("1C 00 01")]                 // transmit
    [InlineData("1C 00 00")]
    [InlineData("1C 01 02")]                 // tuner tune
    [InlineData("1C 01 01")]
    [InlineData("17 43 51")]                 // CW text
    [InlineData("28 00 01")]                 // voice keyer
    [InlineData("16 46 01")]                 // VOX
    [InlineData("16 46 00")]
    [InlineData("16 47 02")]                 // break-in
    [InlineData("16 66 00")]                 // TX inhibit off
    [InlineData("14 16 02 55")]              // VOX sensitivity
    [InlineData("14 17 00 00")]              // anti-VOX
    [InlineData("18 00")]                    // power off
    [InlineData("18 01")]
    [InlineData("08 00 01")]                 // memories
    [InlineData("09")]
    [InlineData("0A")]
    [InlineData("0B")]
    [InlineData("0E 01")]                    // scan
    [InlineData("0E B1 01")]                 // marks a memory
    [InlineData("1A 00 00 01 FF")]           // clears a memory
    [InlineData("1A 01 05 01")]
    [InlineData("1A 02 01 41")]
    [InlineData("1A 05 00 96 01")]           // USB SEND
    [InlineData("1A 07 01")]
    [InlineData("12 01 00")]                 // another antenna
    [InlineData("07 D1")]                    // IC-9700 Sub band
    [InlineData("24 00 00 01")]
    [InlineData("27 10 00")]                 // IWC's own scope
    [InlineData("27 11 00")]
    [InlineData("7F 01")]
    [InlineData("00 00 40 07 14 00")]        // the radio doesn't answer these
    [InlineData("01 01 01")]
    public void AnythingThatCouldTransmitOrChangeWhatTheRadioKeepsIsRefused(string hex) =>
        Assert.Contains("not allowed", CatButtonCommands.Problem(Bytes(hex)));

    /// <summary>Every command and sub-command there could be, against IWC's own idea of transmitting.</summary>
    [Fact]
    public void NoAllowedCommandTransmits_OrIsAFamilyThatCould()
    {
        byte[] never = { 0x08, 0x09, 0x0A, 0x0B, 0x0E, 0x17, 0x18, 0x1C, 0x28 };
        for (int cmd = 0; cmd < 256; cmd++)
            for (int sub = 0; sub < 256; sub++)
                for (int data = 0; data <= 6; data++)
                {
                    var body = new byte[2 + data];
                    body[0] = (byte)cmd; body[1] = (byte)sub;
                    Array.Fill(body, (byte)0x01, 2, data);
                    if (CatButtonCommands.Problem(body) is not null) continue;
                    Assert.False(RadioProfile.IsTransmitBody(body), CivMacroCodec.Describe(body));
                    Assert.DoesNotContain(body[0], never);
                    Assert.False(cmd == 0x1A && (sub is 0x00 or 0x01 or 0x02 or 0x05), CivMacroCodec.Describe(body));
                }
    }

    [Theory]
    [InlineData("16 40")]
    [InlineData("14 06")]
    [InlineData("1A 03")]
    [InlineData("25 00")]
    [InlineData("26 00")]
    [InlineData("27 14 00")]
    [InlineData("07")]
    [InlineData("05 00 40")]
    public void AReadIsRefused(string hex) => Assert.Contains("only set things", CatButtonCommands.Problem(Bytes(hex)));

    [Theory]
    [InlineData("FE FE 94 E0 16 40 01 FD", "leave out")]
    [InlineData("16 40 01 01", "too long")]
    public void AWholeFrameOrTooMuchDataIsExplained(string hex, string says) => Assert.Contains(says, CatButtonCommands.Problem(Bytes(hex)));

    [Fact]
    public void LinesForOtherBandsAreLeftOut_ButStillChecked()
    {
        const string text = "16 40 01;\n40m: 11 20;\n20M: 11 00; 16 02 01;";
        Assert.Equal(["16 40 01", "11 00", "16 02 01"], CatButtonCommands.For(text, "20m").Commands.Select(CivMacroCodec.Describe));
        Assert.Equal(["16 40 01"], CatButtonCommands.For(text, null).Commands.Select(CivMacroCodec.Describe));
        Assert.Single(CatButtonCommands.For("16 40 01;\n40m: 1C 00 01;", "20m").Problems);
        Assert.Single(CatButtonCommands.For("NR01;", null).Problems);
    }

    [Fact]
    public async Task ABadButtonIsRefusedWhole_AndBlankRowsAreDropped()
    {
        var (c, _, _, _, settings) = await New();
        Assert.IsType<BadRequestObjectResult>(await c.Save([new() { Name = "Good", Commands = "16 40 01;" }, new() { Name = "Tx", Commands = "1C 00 01;" }]));
        Assert.IsType<BadRequestObjectResult>(await c.Save([new() { Name = "Good", Commands = "16 40 01;", Second = "16 46 01;" }]));
        Assert.Empty(settings.CatButtons);
        Assert.IsType<OkObjectResult>(await c.Save([new() { Name = " Good ", Commands = "16 40 01;\r\n20m: 11 00;", Banks = [" SSB ", "ssb"] }, new(), new() { Name = "Two", Commands = "11 20;", Banks = ["Ssb"] }]));
        Assert.Equal(["Good", "Two"], settings.CatButtons.Select(b => b.Name));
        Assert.Equal("16 40 01;\n20m: 11 00;", settings.CatButtons[0].Commands);
        Assert.Equal(["SSB"], settings.CatButtons[0].Banks);
        Assert.Equal(["SSB"], CatButtonsController.BankNames(settings.CatButtons));
    }

    [Fact]
    public void NamesCommandsAndLimits()
    {
        var errors = CatButtonsController.Problems([new() { Name = "", Commands = "16 40 01;" }, new() { Name = "Empty" }]);
        Assert.Equal(2, errors.Count);
        Assert.Contains("at most 34", Assert.Single(CatButtonsController.Problems([.. Enumerable.Range(1, 35).Select(i => new CatButton { Name = "B" + i, Commands = "16 40 01;" })])));
        Assert.Contains("All", Assert.Single(CatButtonsController.Problems([new() { Name = "A", Commands = "16 40 01;", Banks = ["all"] }])));
    }

    [Fact]
    public async Task APressSendsEveryBandsLinesThenTheBandInUse()
    {
        var (c, radio, bus, state, settings) = await New();
        state.FrequencyA = 14_074_000; state.FrequencyB = 7_074_000;
        settings.CatButtons = [new() { Name = "B", Commands = "16 40 01;\n40m: 11 20;\n20m: 11 00;", Second = "16 40 00;" }];

        Assert.IsType<OkObjectResult>(await c.Send(1, radio));
        Assert.Equal(["FE FE B6 E0 16 40 01 FD", "FE FE B6 E0 11 00 FD"], bus.SentHex);

        bus.Sent.Clear();
        state.ActiveVfo = 1;
        Assert.IsType<OkObjectResult>(await c.Send(1, radio));
        Assert.Equal(["FE FE B6 E0 16 40 01 FD", "FE FE B6 E0 11 20 FD"], bus.SentHex);

        bus.Sent.Clear();
        Assert.IsType<OkObjectResult>(await c.Send(1, radio, second: true));
        Assert.Equal(["FE FE B6 E0 16 40 00 FD"], bus.SentHex);
    }

    [Fact]
    public async Task ChoosingAVfoTellsIwcToo()
    {
        var (c, radio, bus, state, settings) = await New();
        settings.CatButtons = [new() { Name = "B", Commands = "07 01;" }];
        Assert.IsType<OkObjectResult>(await c.Send(1, radio));
        Assert.Contains("FE FE B6 E0 07 01 FD", bus.SentHex);
        Assert.Equal(1, state.ActiveVfo);
    }

    [Fact]
    public async Task AVfoTheRadioRefusesIsNotTakenAsChosen()
    {
        var (_, radio, bus, state, _) = await New();
        bus.Replies["07 00 FD"] = [CivProtocol.AckOk];
        Assert.True(await radio.SelectVfoAsync(RadioVfo.A));
        bus.Replies["07 01 FD"] = [CivProtocol.AckNg];
        Assert.False(await radio.SelectVfoAsync(RadioVfo.B));
        Assert.Equal(0, state.ActiveVfo);
    }

    [Fact]
    public async Task NothingIsSentWhileTransmitting_OrForABadOrMissingButton()
    {
        var (c, radio, bus, state, settings) = await New();
        // The last two as if typed into the settings file, past the check at save.
        settings.CatButtons = [new() { Name = "Ok", Commands = "16 40 01;" }, new() { Name = "Tx", Commands = "16 40 01; 1C 00 01;" }, new() { Name = "None", Commands = "40m: 11 20;" }];
        state.FrequencyA = 14_074_000;

        state.IsTransmitting = true;
        Assert.IsType<ConflictObjectResult>(await c.Send(1, radio));
        state.IsTransmitting = false;
        Assert.IsType<BadRequestObjectResult>(await c.Send(2, radio));
        Assert.IsType<BadRequestObjectResult>(await c.Send(3, radio));
        Assert.IsType<BadRequestObjectResult>(await c.Send(1, radio, second: true));
        Assert.IsType<NotFoundObjectResult>(await c.Send(4, radio));
        Assert.Empty(bus.Sent);
    }

    [Fact]
    public async Task ACommandThisRadioDoesNotHaveStopsTheWholeButton()
    {
        var (c, radio, bus, _, settings) = await New(0x88);
        settings.CatButtons = [new() { Name = "APF", Commands = "16 40 01; 16 32 01;" }];
        var r = Assert.IsType<BadRequestObjectResult>(await c.Send(1, radio));
        Assert.Contains("IC-7100", r.Value!.ToString());
        Assert.Empty(bus.Sent);
    }

    [Fact]
    public async Task ItStopsAtTheFirstCommandTheRadioRefuses()
    {
        var (c, radio, bus, _, settings) = await New();
        bus.Replies["11 20 FD"] = [0xFA];
        settings.CatButtons = [new() { Name = "B", Commands = "16 40 01; 11 20; 16 02 01;" }];
        var r = Assert.IsType<ObjectResult>(await c.Send(1, radio));
        Assert.Equal(502, r.StatusCode);
        Assert.Contains("11 20", r.Value!.ToString());
        Assert.DoesNotContain("FE FE B6 E0 16 02 01 FD", bus.SentHex);
    }

    private static async Task<(CatButtonsController, CivRadioController, SimulatedRadioClient, RadioStateService, ApplicationSettings)> New(byte address = 0xB6)
    {
        var bus = new SimulatedRadioClient(address);
        var (radio, state, settings, _) = TestHost.NewControllerWithHub(bus);
        // The recording holds no answers to these, so the radio's OK is given here.
        foreach (var body in new[] { "16 40 01", "16 40 00", "11 00", "11 20", "16 02 01", "07 01" })
            bus.Replies[body + " FD"] = [0xFB];
        await radio.ConnectAsync();
        bus.Sent.Clear();
        var c = new CatButtonsController(settings, state, NullLogger<CatButtonsController>.Instance)
        { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };
        return (c, radio, bus, state, settings.Settings);
    }
}
