using Icom_Web_Control.Services;

namespace IcomWebControl.Tests;

// Paul VK2AHB 2026-12-07: IWC closed itself 30 s after the last browser tab
// went, cutting WSJT-X off in the middle of an evening of WSPR. These pin the
// counting that keeps IWC open while a rigctld program is connected.
public sealed class CatClientPresenceTests
{
    [Fact]
    public void Nothing_connected_is_not_any()
    {
        var p = new CatClientPresence();
        Assert.False(p.Any);
        Assert.Equal("none", p.Describe());
    }

    [Fact]
    public void A_rigctld_client_keeps_it_busy_until_it_goes()
    {
        var p = new CatClientPresence();
        p.RigctldConnected();
        Assert.True(p.Any);
        Assert.Contains("WSJT-X", p.Describe());
        p.RigctldDisconnected();
        Assert.False(p.Any);
    }

    [Fact]
    public void Two_programs_both_have_to_go()
    {
        var p = new CatClientPresence();
        p.RigctldConnected();
        p.RigctldConnected();
        p.RigctldDisconnected();
        Assert.True(p.Any);
        p.RigctldDisconnected();
        Assert.False(p.Any);
    }

    [Fact]
    public void Extra_disconnects_never_go_below_zero()
    {
        var p = new CatClientPresence();
        p.RigctldDisconnected();
        p.RigctldConnected();
        Assert.Equal(1, p.Rigctld);
    }
}
