using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Xunit;

namespace IcomWebControl.Tests;

/// <summary>
/// Disconnect used to close the port and the poll loop opened it again at once,
/// so the port was never free for another program (found adding the CONNECT key
/// to the radio display, IWC D#318).
/// </summary>
public class OperatorDisconnectTests
{
    private static async Task<bool> Until(Func<bool> condition, int ms = 10_000)
    {
        var until = DateTime.UtcNow.AddMilliseconds(ms);
        while (!condition() && DateTime.UtcNow < until) await Task.Delay(20);
        return condition();
    }

    [Fact]
    public async Task Disconnect_lasts_until_Connect()
    {
        var (controller, bus, state) = TestHost.NewController();
        await controller.StartAsync(default);
        try
        {
            Assert.True(await Until(() => state.IsConnected));

            await controller.DisconnectAsync();
            Assert.False(bus.IsOpen);
            Assert.False(state.IsConnected);
            // The loop used to have the port open again within one pass (well under a second).
            Assert.False(await Until(() => bus.IsOpen || state.IsConnected, 1500));
            Assert.Contains("Press Connect", state.ConnectionStatusText);

            Assert.True(await controller.ConnectAsync());
            Assert.True(await Until(() => state.IsConnected));
            Assert.True(bus.IsOpen);
        }
        finally { await controller.StopAsync(default); }
    }

    [Fact]
    public async Task A_link_that_drops_by_itself_still_comes_back()
    {
        var (controller, bus, state) = TestHost.NewController();
        await controller.StartAsync(default);
        try
        {
            Assert.True(await Until(() => state.IsConnected));
            await bus.CloseAsync();
            Assert.True(await Until(() => bus.IsOpen));
        }
        finally { await controller.StopAsync(default); }
    }

    [Fact]
    public async Task Power_on_ends_a_disconnect()
    {
        var (controller, bus, state) = TestHost.NewController();
        await controller.StartAsync(default);
        try
        {
            Assert.True(await Until(() => state.IsConnected));
            await controller.DisconnectAsync();
            Assert.Null(await controller.SetPowerAsync(true));
            Assert.True(await Until(() => bus.IsOpen && state.IsConnected));
        }
        finally { await controller.StopAsync(default); }
    }

    /// <summary>D#318: with another program on the port nothing was sent, but POWER said ON.</summary>
    [Fact]
    public async Task Power_on_says_why_when_the_port_does_not_open()
    {
        var (controller, bus, state) = TestHost.NewController();
        bus.PortBusy = true;
        state.RadioPowerOn = false;   // as the poll loop leaves it with no link
        Assert.False(string.IsNullOrWhiteSpace(await controller.SetPowerAsync(true)));
        Assert.False(state.RadioPowerOn);
        Assert.Empty(bus.Sent);

        bus.PortBusy = false;
        Assert.Null(await controller.SetPowerAsync(true));
        Assert.True(state.RadioPowerOn);
        Assert.Contains(bus.Sent, f => f.TakeLast(3).SequenceEqual(new byte[] { 0x18, 0x01, 0xFD }));
    }
}
