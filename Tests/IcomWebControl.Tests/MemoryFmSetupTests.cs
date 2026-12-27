using Icom_Web_Control.Controllers;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using RadioWebControl.Core.Models;

namespace IcomWebControl.Tests;

/// <summary>
/// A memory's tones, shift and offset (Toine PD4AJM, D#318): what is read from
/// the radio's channels and what a recall sends. The IC-7100's bytes are from its
/// manual, pages 20-3, 20-13 and 20-16. No real IC-7100 has answered these yet.
/// </summary>
public class MemoryFmSetupTests
{
    [Theory]
    [InlineData(null, null, null, null, 0)]
    [InlineData(885, null, true, false, 885)]
    [InlineData(885, 0, true, false, 885)]
    [InlineData(null, 885, false, true, 885)]
    [InlineData(885, 885, false, true, 885)]
    [InlineData(885, 770, true, false, 885)]     // two tones: the one sent is right, the receiver open
    [InlineData(0, 0, false, false, 0)]
    [InlineData(0, 885, false, false, 0)]        // TSQL would send a tone the memory says not to
    [InlineData(null, 0, null, false, 0)]
    [InlineData(5, null, null, null, 0)]         // not a tone
    public void TheTwoSwitches(int? tx, int? rx, bool? tone, bool? tsql, int tenths) =>
        Assert.Equal((tone, tsql, tenths), MemoryFmSetup.Tones(tx, rx));

    private static AppMemory Fm(int? tx = null, int? rx = null, string? shift = null, int? offset = null, string mode = "FM") =>
        new() { Label = "GB3XX", FrequencyHz = 145_600_000, Mode = mode, ToneTxTenths = tx, ToneRxTenths = rx, RepeaterShift = shift, RepeaterOffsetHz = offset };

    private static async Task<(List<string> Sent, string? Note)> Recall(byte address, AppMemory m,
        Action<SimulatedRadioClient>? setUp = null)
    {
        var bus = new SimulatedRadioClient(address);
        // Every set below is acknowledged; the tone frequencies read back as set.
        foreach (var body in new[]
        {
            "16 42 00", "16 42 01", "16 43 00", "16 43 01", "1B 00 00 08 85", "1B 01 00 08 85",
            "0D 00 60 00", "0F 00", "0F 01", "0F 10", "0F 11", "0F 12", "07 A0",
        })
            bus.Replies[body + " FD"] = new byte[] { 0xFB };
        bus.Replies["1B 00 FD"] = new byte[] { 0x1B, 0x00, 0x00, 0x08, 0x85 };
        bus.Replies["1B 01 FD"] = new byte[] { 0x1B, 0x01, 0x00, 0x08, 0x85 };
        setUp?.Invoke(bus);
        var (c, state) = TestHost.NewController(bus);
        Assert.True(await c.ConnectAsync());
        bus.Sent.Clear();
        var note = await MemoryFmSetup.ApplyAsync(c, state, RadioVfo.A, m);
        string prefix = $"FE FE {address:X2} E0 ";
        return (bus.SentHex.Select(h => h.Replace(prefix, "").Replace(" FD", "")).ToList(), note);
    }

    [Fact]
    public async Task AnIc7100GetsItsOwnDuplex()
    {
        var (sent, note) = await Recall(0x88, Fm(885, 0, "minus", 600_000));
        Assert.Null(note);
        Assert.Equal(new[] { "16 42 00", "16 43 00", "1B 00 00 08 85", "1B 00", "16 42 01",
            "0F 00", "0D 00 60 00", "0F 11" }, sent);
    }

    [Fact]
    public async Task SimplexAndNoToneTurnBothOff()
    {
        var (sent, _) = await Recall(0x88, Fm(0, 0, "simplex"));
        Assert.Equal(new[] { "16 42 00", "16 43 00", "0F 00", "0F 10" }, sent);
    }

    [Fact]
    public async Task AToneTheRadioRefusesIsLeftOff()
    {
        var (sent, note) = await Recall(0x88, Fm(770, 0), b => b.Replies["1B 00 00 07 70 FD"] = new byte[] { 0xFA });
        Assert.DoesNotContain("16 42 01", sent);
        Assert.Contains("77.0 Hz", note);
    }

    [Fact]
    public async Task ARefusedOffsetLeavesTheShiftAlone()
    {
        var (sent, note) = await Recall(0x88, Fm(null, null, "plus", 600_000), b => b.Replies["0D 00 60 00 FD"] = new byte[] { 0xFA });
        Assert.DoesNotContain("0F 12", sent);
        Assert.NotNull(note);
    }

    [Theory]
    [InlineData(0x88, "USB")]
    [InlineData(0x94, "USB")]
    public async Task NothingIsSentOutsideFm(byte address, string mode) =>
        Assert.Empty((await Recall(address, Fm(885, 885, "minus", 600_000, mode))).Sent);

    [Fact]
    public async Task NothingIsSentForAMemoryWithoutThem() => Assert.Empty((await Recall(0x88, Fm())).Sent);

    [Fact]
    public async Task AnIc9700IsLeftAlone()
    {
        var (sent, note) = await Recall(0xA2, Fm(885, 0, "minus", 600_000));
        Assert.Empty(sent);
        Assert.NotNull(note);
    }

    [Fact]
    public async Task ShiftWithoutAnOffsetSendsNothingAndSaysSo()
    {
        var (sent, note) = await Recall(0x88, Fm(shift: "minus"));
        Assert.Empty(sent);
        Assert.Contains("no offset", note);
    }

    [Fact]
    public async Task A7300ShiftsBySplit()
    {
        var m = Fm(885, 0, "minus", 100_000);
        m.FrequencyHz = 29_660_000;
        var (sent, note) = await Recall(0x94, m, b =>
        {
            b.Replies["25 01 00 00 56 29 00 FD"] = new byte[] { 0xFB };
            b.Replies["25 01 FD"] = new byte[] { 0x25, 0x01, 0x00, 0x00, 0x56, 0x29, 0x00 };
        });
        Assert.Null(note);
        Assert.Equal(new[] { "16 42 00", "16 43 00", "1B 00 00 08 85", "1B 00", "16 42 01",
            "07 A0", "25 01 00 00 56 29 00", "25 01", "0F 01" }, sent);
    }

    [Fact]
    public async Task NoSplitWhenTheOtherVfoDidNotTakeIt()
    {
        var m = Fm(shift: "minus", offset: 100_000);
        m.FrequencyHz = 29_660_000;
        var (sent, note) = await Recall(0x94, m, b =>
        {
            b.Replies["25 01 00 00 56 29 00 FD"] = new byte[] { 0xFA };
            b.Replies["25 01 FD"] = new byte[] { 0x25, 0x01, 0x00, 0x00, 0x66, 0x29, 0x00 };
        });
        Assert.DoesNotContain("0F 01", sent);
        Assert.NotNull(note);
    }

    // A real IC-7300MK2 showing one of its memory channels answered 07 A0 with FA.
    [Fact]
    public async Task NoSplitWhenTheRadioWillNotMakeTheVfosEqual()
    {
        var m = Fm(shift: "minus", offset: 100_000);
        m.FrequencyHz = 29_660_000;
        var (sent, note) = await Recall(0x94, m, b => b.Replies["07 A0 FD"] = new byte[] { 0xFA });
        Assert.Equal(new[] { "07 A0" }, sent);
        Assert.NotNull(note);
    }

    [Theory]
    [InlineData(0x94, "FM", "minus", true)]
    [InlineData(0x94, "FM", "simplex", false)]
    [InlineData(0x94, "USB", "minus", false)]
    [InlineData(0x88, "FM", "minus", false)]     // duplex: no second VFO needed
    public async Task OnlyAShiftBySplitGoesToTheVfoFirst(byte address, string mode, string shift, bool goes)
    {
        var bus = new SimulatedRadioClient(address);
        bus.Replies["07 00 FD"] = new byte[] { 0xFB };
        var (c, state) = TestHost.NewController(bus);
        Assert.True(await c.ConnectAsync());
        bus.Sent.Clear();
        await MemoryFmSetup.PrepareAsync(c, state, RadioVfo.A, Fm(shift: shift, offset: 100_000, mode: mode));
        Assert.Equal(goes ? new[] { $"FE FE {address:X2} E0 07 00 FD" } : [], bus.SentHex);
    }

    // Page 20-3: bare 0F answers 11 or 12 for duplex, which isn't split.
    [Theory]
    [InlineData(0x00, false)]
    [InlineData(0x01, true)]
    [InlineData(0x11, false)]
    [InlineData(0x12, false)]
    public async Task DuplexIsNotSplit(byte answer, bool split)
    {
        var bus = new SimulatedRadioClient(0x88);
        bus.Replies["0F FD"] = new byte[] { 0x0F, answer };
        var (c, _) = TestHost.NewController(bus);
        Assert.True(await c.ConnectAsync());
        Assert.Equal(split, await c.GetSplitAsync());
    }

    // One IC-7100 record; the second block is the split transmit side.
    private static byte[] Record7100(byte split, byte duplexTone, byte txDuplexTone = 0)
    {
        var d = new List<byte> { 0x00, 0x02, 0x00, 0x01, split };
        void Block(byte[] hz, byte dt)
        {
            d.AddRange(hz);
            d.AddRange(new byte[] { 0x05, 0x01, 0x00, dt, 0x00,
                0x00, 0x08, 0x85, 0x00, 0x07, 0x70, 0x00, 0x00, 0x23, 0x00, 0x00, 0x60, 0x00 });
            d.AddRange(System.Text.Encoding.ASCII.GetBytes(new string(' ', 24)));
        }
        Block(new byte[] { 0x00, 0x00, 0x60, 0x45, 0x01 }, duplexTone);
        Block(new byte[] { 0x00, 0x00, 0x00, 0x45, 0x01 }, txDuplexTone);
        d.AddRange(System.Text.Encoding.ASCII.GetBytes("GB3XX".PadRight(16)));
        return d.ToArray();
    }

    [Theory]
    [InlineData(0x00, 0, 0, "simplex", null)]
    [InlineData(0x11, 885, 0, "minus", 600_000)]
    [InlineData(0x22, 770, 770, "plus", 600_000)]
    [InlineData(0x13, null, null, "minus", 600_000)]   // DTCS: the tone isn't guessed at
    public void AnIc7100ChannelIsImportedWhole(byte duplexTone, int? tx, int? rx, string shift, int? offset)
    {
        var c = Ic7100MemoryCodec.Parse(100, Record7100(0, duplexTone))!;
        Assert.Equal("GB3XX", c.Name);
        var m = new AppMemory { FrequencyHz = c.FrequencyHz, Mode = c.Mode };
        MemoryController.FillFm(m, c);
        Assert.Equal((tx, rx, shift, offset), (m.ToneTxTenths, m.ToneRxTenths, m.RepeaterShift, m.RepeaterOffsetHz));
    }

    [Fact]
    public void ASplitChannelsShiftAndToneComeFromItsTransmitSide()
    {
        var c = Ic7100MemoryCodec.Parse(100, Record7100(0x10, 0x00, 0x01))!;
        var m = new AppMemory { FrequencyHz = c.FrequencyHz, Mode = c.Mode };
        MemoryController.FillFm(m, c);
        Assert.Equal((885, 0, "minus", 600_000), (m.ToneTxTenths, m.ToneRxTenths, m.RepeaterShift, m.RepeaterOffsetHz));
    }

    [Fact]
    public void NothingIsFilledInOutsideFm()
    {
        var m = new AppMemory { FrequencyHz = 14_074_000, Mode = "USB" };
        MemoryController.FillFm(m, new RadioMemoryChannel { FrequencyHz = 14_074_000, ToneTxTenths = 885, ToneRxTenths = 0 });
        Assert.Null(m.ToneTxTenths);
        Assert.Null(m.RepeaterShift);
    }
}
