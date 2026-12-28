using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Xunit;

namespace IcomWebControl.Tests;

/// <summary>
/// TX Inhibit (16 66) on as IWC closes and off again when it next connects. The
/// radio here is simulated: that TX Inhibit stops the radio transmitting, and that
/// switching it off and on clears it, was proved by hand on an IC-7300MK2.
/// </summary>
public class TxInhibitAtExitTests
{
    private const byte Mk2 = 0xB6;

    private static (CivRadioController, SimulatedRadioClient, TestHost.MemorySettings, RadioStateService) New(byte address = Mk2, bool answers = true)
    {
        var bus = new SimulatedRadioClient(address);
        byte[] reply = { answers ? CivProtocol.AckOk : (byte)0xFA };
        bus.Replies["16 66 01 FD"] = reply;
        bus.Replies["16 66 00 FD"] = reply;
        bus.Replies["1C 00 00 FD"] = new[] { CivProtocol.AckOk };
        var (controller, state, settings, _) = TestHost.NewControllerWithHub(bus);
        return (controller, bus, settings, state);
    }

    private static string[] Inhibits(SimulatedRadioClient bus) =>
        bus.SentHex.Where(h => h.Contains(" 16 66 ")).Select(h => h[^5..^3]).ToArray();

    [Fact]
    public async Task On_at_exit_and_off_at_the_next_connect()
    {
        var (c, bus, s, state) = New();
        s.Settings.TxInhibitAtExit = true;
        Assert.True(await c.ConnectAsync());
        Assert.Empty(Inhibits(bus));
        state.IsConnected = true;
        await c.LeaveRadioAtExitAsync();
        Assert.Equal(new[] { "01" }, Inhibits(bus));
        Assert.True(s.Settings.TxInhibitLeftOn);

        // The next run, even with the setting switched off since.
        var (c2, bus2, s2, _) = New();
        s2.Settings.TxInhibitLeftOn = true;
        Assert.True(await c2.ConnectAsync());
        Assert.Equal(new[] { "00" }, Inhibits(bus2));
        Assert.False(s2.Settings.TxInhibitLeftOn);
    }

    [Fact]
    public async Task Never_sent_with_the_setting_off()
    {
        var (c, bus, s, state) = New();
        Assert.True(await c.ConnectAsync());
        state.IsConnected = true;
        await c.LeaveRadioAtExitAsync();
        Assert.Empty(Inhibits(bus));
        Assert.False(s.Settings.TxInhibitLeftOn);
    }

    [Theory]
    [InlineData(0x94)]   // IC-7300
    [InlineData(0xA2)]   // IC-9700
    [InlineData(0x88)]   // IC-7100
    public async Task Never_sent_to_a_model_it_has_not_been_tried_on(byte address)
    {
        var (c, bus, s, state) = New(address);
        s.Settings.TxInhibitAtExit = s.Settings.TxInhibitLeftOn = true;
        await c.ConnectAsync();
        state.IsConnected = true;
        await c.LeaveRadioAtExitAsync();
        Assert.Empty(Inhibits(bus));
    }

    [Fact]
    public async Task A_transmitting_radio_goes_back_to_receive_first()
    {
        var (c, bus, s, state) = New();
        s.Settings.TxInhibitAtExit = true;
        Assert.True(await c.ConnectAsync());
        state.IsConnected = state.IsTransmitting = true;
        bus.Sent.Clear();
        await c.LeaveRadioAtExitAsync();
        Assert.Equal(new[] { "1C 00 00 FD", "16 66 01 FD" }, bus.Sent.Select(f => CivRecording.Hex(f[4..])));
    }

    [Fact]
    public async Task A_radio_that_refuses_to_clear_it_says_so_and_is_asked_again_next_time()
    {
        var (c, bus, s, state) = New(answers: false);
        s.Settings.TxInhibitLeftOn = true;
        Assert.True(await c.ConnectAsync());
        Assert.Equal(3, Inhibits(bus).Length);
        Assert.True(s.Settings.TxInhibitLeftOn);
        Assert.Contains("TX Inhibit", state.ConnectionStatusText);
    }

    [Fact]
    public async Task Switching_the_radio_off_at_exit_comes_first()
    {
        var (c, bus, s, state) = New();
        bus.Replies["18 00 FD"] = new[] { CivProtocol.AckOk };
        s.Settings.TxInhibitAtExit = s.Settings.PowerOffAtExit = true;
        Assert.True(await c.ConnectAsync());
        state.IsConnected = true;
        await c.LeaveRadioAtExitAsync();
        Assert.Empty(Inhibits(bus));
        Assert.Contains(bus.Sent, f => f[4] == CivProtocol.CmdPower);
    }
}
