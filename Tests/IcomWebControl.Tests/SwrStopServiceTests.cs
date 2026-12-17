using Microsoft.Extensions.Logging.Abstractions;
using RadioWebControl.Core.Services.TxSafety;
using Icom_Web_Control.Services;

namespace IcomWebControl.Tests;

// The high SWR stop: transmit off goes first, then WSJT-X and any message.
public sealed class SwrStopServiceTests
{
    private long _now = 100_000;
    private bool _tx = true;
    private double? _swr = 6;
    private bool _unkeyFails;
    private Func<Task<SwrStopLimits>> _limits = () => Task.FromResult(new SwrStopLimits(true, 3));
    private readonly List<string> _sent = [];

    private SwrStopService New() => new(new SwrStop(() => _now),
        () => new SwrStopReading(_tx, _swr, 100, null), () => _limits(),
        _ => { _sent.Add("RX"); return _unkeyFails ? Task.FromException(new IOException("port")) : Task.CompletedTask; },
        (again, _) => { _sent.Add(again ? "senders+radio" : "senders"); return Task.CompletedTask; },
        NullLogger<SwrStopService>.Instance);

    private async Task Run(SwrStopService s, int ms)
    {
        for (int t = 0; t < ms; t += 100) { await s.TickAsync(default); _now += 100; }
    }

    [Fact]
    public async Task Transmit_off_goes_first_and_once()
    {
        var s = New();
        await Run(s, 600);
        _tx = false;
        await Run(s, 5000);
        Assert.Equal(["RX", "senders"], _sent);
    }

    [Fact]
    public async Task A_failed_send_still_stops_the_senders_and_is_tried_again()
    {
        _unkeyFails = true;
        await Run(New(), 1700);
        Assert.Equal(["RX", "senders", "RX", "senders+radio"], _sent);
    }

    [Fact]
    public async Task A_good_SWR_or_the_stop_switched_off_sends_nothing()
    {
        _swr = 1.4;
        await Run(New(), 20_000);
        _swr = 9;
        _limits = () => Task.FromResult(new SwrStopLimits(false, 3));
        await Run(New(), 20_000);
        Assert.Empty(_sent);
    }

    [Fact]
    public async Task Unreadable_settings_leave_the_stop_on()
    {
        _limits = () => throw new IOException("locked");
        await Run(New(), 600);
        Assert.Equal(["RX", "senders"], _sent);
    }

    [Fact]
    public void A_tune_is_timed_from_when_the_tuner_starts()
    {
        var t = new SwrStopService.TuneStart();
        Assert.Null(t.Update(false, 1));
        Assert.Equal(2, t.Update(true, 2));
        Assert.Equal(2, t.Update(true, 3));
        Assert.Equal(2, t.Update(false, 4));
        Assert.Equal(5, t.Update(true, 5));
    }
}
