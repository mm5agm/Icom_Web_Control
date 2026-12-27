using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>Keying over the network, against a stand-in radio on this PC. No real radio is involved.</summary>
public sealed class NetworkTransmitTests : IDisposable
{
    private readonly FakeLanRadio _radio = new();
    private CivNetworkBusService _bus = null!;
    private NetworkTransmitGuard _guard = null!;
    private string? _model = "IC-7300MK2";
    private bool _switchedOn = true;
    private int _voxSwitchedOff;

    private static byte[] Command(params byte[] body) => [0xFE, 0xFE, FakeLanRadio.Address, 0xE0, .. body, 0xFD];
    private static readonly byte[] Key = Command(0x1C, 0x00, 0x01), Unkey = Command(0x1C, 0x00, 0x00), Tune = Command(0x1C, 0x01, 0x02);

    private async Task Connect(bool transmit = true)
    {
        _bus = new CivNetworkBusService(_radio.Link(transmit: transmit), NullLogger<CivNetworkBusService>.Instance);
        _guard = new NetworkTransmitGuard(_bus, () => _model, () => Task.FromResult(_switchedOn), NullLogger.Instance, () => _voxSwitchedOff++);
        Assert.True(await _guard.OpenAsync("", 0));
    }

    public void Dispose() { _bus?.Dispose(); _radio.Dispose(); }

    private bool Heard(byte[] frame) => _radio.CivReceived.Any(f => f.SequenceEqual(frame));
    private Task<CivFrame?> Send(byte[] frame) => _guard.TransactAsync(frame, CivProtocol.AckOk);

    private static async Task<bool> Until(Func<bool> done, int ms = 3000)
    {
        for (int i = 0; i < ms / 20 && !done(); i++) await Task.Delay(20);
        return done();
    }

    [Fact]
    public async Task KeysWhenItIsSwitchedOnAndTheTimerIsOn()
    {
        await Connect();
        Assert.Equal(NetworkTransmitGuard.NotChecked, _guard.Refusal);
        await _guard.RefreshAsync(FakeLanRadio.Address);
        Assert.Null(_guard.Refusal);
        Assert.Equal(3, _guard.TimerMinutes);
        Assert.Equal(CivProtocol.AckOk, (await Send(Key))?.Cmd);
        Assert.True(_radio.Keyed);
        Assert.Equal(CivProtocol.AckOk, (await Send(Unkey))?.Cmd);
        Assert.False(_radio.Keyed);
    }

    [Theory]
    [InlineData("IC-7300MK2", false, 1, NetworkTransmitGuard.SwitchedOff)]
    [InlineData("IC-7300MK2", true, 0, NetworkTransmitGuard.TimerOff)]
    [InlineData("IC-7300MK2", true, -1, NetworkTransmitGuard.TimerUnread)]
    [InlineData("IC-7300MK2", true, 9, NetworkTransmitGuard.TimerUnread)]
    [InlineData("IC-9700", true, 1, "IC-9700 yet")]
    [InlineData(null, true, 1, "this radio yet")]
    public async Task RefusesAndSaysWhy(string? model, bool switchedOn, int timer, string why)
    {
        (_model, _switchedOn, _radio.Timer) = (model, switchedOn, timer);
        await Connect();
        foreach (var frame in new[] { Key, Tune, Command(0x17, 0x45), Command(0x28, 0x00, 0x01) })
        {
            Assert.Null(await Send(frame));
            Assert.False(Heard(frame));
        }
        Assert.Contains(why, _guard.Refusal);
        // Letting go is never refused.
        Assert.NotNull(await Send(Unkey));
    }

    [Fact]
    public async Task TheTimerIsReadAgainEachTime()
    {
        await Connect();
        Assert.NotNull(await Send(Key));
        await Send(Unkey);
        _radio.Timer = 0;   // switched off on the radio
        Assert.Null(await Send(Key));
        Assert.Equal(NetworkTransmitGuard.TimerOff, _guard.Refusal);
        Assert.False(_radio.Keyed);
    }

    [Fact]
    public async Task VoxIsSwitchedOffFirstAndNeverOn()
    {
        _radio.Vox = 1;
        await Connect();
        Assert.NotNull(await Send(Key));
        Assert.Equal(0, _radio.Vox);
        Assert.Equal(1, _voxSwitchedOff);
        await Send(Unkey);
        Assert.Null(await Send(Command(0x16, 0x46, 0x01)));
        Assert.Null(await _bus.TransactAsync(Command(0x16, 0x46, 0x01), CivProtocol.AckOk));
        Assert.Equal(0, _radio.Vox);

        _radio.Vox = -1;    // can't be read
        Assert.Null(await Send(Key));
        Assert.False(_radio.Keyed);
    }

    [Fact]
    public async Task LettingGoWhileTheRadioIsBeingAskedMeansItIsNotKeyed()
    {
        await Connect();
        Task? letGo = null;
        _radio.OnTimerAsked = () => { letGo = Send(Unkey); Thread.Sleep(50); };
        Assert.Null(await Send(Key));
        Assert.NotNull(letGo);
        await letGo!;
        Assert.False(Heard(Key));
        Assert.False(_radio.Keyed);
    }

    [Fact]
    public async Task ClosingTheLinkLetsTheRadioGo()
    {
        await Connect();
        Assert.NotNull(await Send(Key));
        Assert.True(_radio.Keyed);
        await _guard.CloseAsync();
        Assert.True(await Until(() => !_radio.Keyed));
        Assert.True(await Until(() => _radio.Logouts == 1));

        // Nothing keyed: nothing extra is said.
        int before = _radio.CivReceived.Count;
        Assert.True(await _guard.OpenAsync("", 0));
        await _guard.CloseAsync();
        Assert.Equal(before, _radio.CivReceived.Count);
    }

    [Fact]
    public async Task ThrowingTheLinkAwayLetsTheRadioGoEvenIfTheKeyingWasNeverAnswered()
    {
        _radio.LosesKeyingAnswers = true;
        await Connect();
        Assert.Null(await Send(Key));
        Assert.True(_radio.Keyed);
        _bus.Dispose();     // what a change of settings does
        Assert.True(await Until(() => !_radio.Keyed));
    }

    [Fact]
    public async Task ALostKeyingPacketIsNotSentAgainOnceLetGo()
    {
        await Connect();
        await Send(Key);
        ushort key = _radio.Numbered.First(n => n.Civ.SequenceEqual(Key)).Seq;
        _radio.AskAgainFor(key);
        Assert.True(await Until(() => _radio.SentAgain.Count == 1));
        Assert.True(_radio.SentAgain.First().Length > 16);     // still held down: sent again

        await Send(Unkey);
        _radio.AskAgainFor(key);
        Assert.True(await Until(() => _radio.SentAgain.Count == 2));
        Assert.Equal(16, _radio.SentAgain.Last().Length);      // an empty packet instead
    }

    [Fact]
    public async Task ALateRequestDoesNotKeyTheRadioEither()
    {
        await Connect();
        await Send(Key);
        ushort key = _radio.Numbered.First(n => n.Civ.SequenceEqual(Key)).Seq;
        await Task.Delay(IcomUdpLink.KeyingResendMs + 150);
        _radio.AskAgainFor(key);
        Assert.True(await Until(() => _radio.SentAgain.Count == 1));
        Assert.Equal(16, _radio.SentAgain.First().Length);
    }

    [Fact]
    public async Task AnUnansweredWriteMayNotKeyTheRadio()
    {
        await Connect();
        await _guard.SendRawAsync(Key);
        Assert.NotNull(await Send(Unkey));
        Assert.False(Heard(Key));
    }

    [Fact]
    public async Task TheControllerSetsTheTimerKeysAndLetsGoAfterALostLink()
    {
        _radio.Timer = 0;
        _bus = new CivNetworkBusService(_radio.Link(transmit: true), NullLogger<CivNetworkBusService>.Instance);
        var (controller, state, settings, _) = TestHost.NewControllerWithHub(_bus);
        settings.Settings.NetworkTransmit = true;
        settings.Settings.RadioModel = "IC-7300MK2";
        try
        {
            await controller.StartAsync(default);
            Assert.True(await Until(() => controller.TransmitRefusal == NetworkTransmitGuard.TimerOff, 10000), controller.TransmitRefusal);
            Assert.Equal("IC-7300MK2", controller.ModelId);
            Assert.Equal(NetworkTransmitGuard.TimerOff, controller.TransmitRefusal);
            Assert.NotNull(controller.VoxRefusal);
            await controller.SetTransmitAsync(true);
            Assert.False(Heard(Key));

            var now = await controller.GetNetworkTransmitAsync(setTimer: false);
            Assert.Equal((true, true, 0, NetworkTransmitGuard.TimerOff, null), (now.OnNetwork, now.Proved, now.TimerMinutes, now.Refusal, now.Problem));
            Assert.Equal(0, _radio.Timer);      // looking changes nothing
            now = await controller.GetNetworkTransmitAsync(setTimer: true);
            Assert.Equal((1, 3, null, null), (_radio.Timer, now.TimerMinutes, now.Refusal, now.Problem));

            await controller.SetTransmitAsync(true);
            Assert.True(_radio.Keyed);
            Assert.True(state.IsTransmitting);

            Assert.True(await Until(() => state.IsConnected, 15000));

            // The network fails. The radio stays keyed, and is let go as soon as it is back.
            _radio.Gone = true;
            Assert.True(await Until(() => !state.IsConnected, 15000));
            Assert.True(_radio.Keyed);
            _radio.Gone = false;
            Assert.True(await Until(() => !_radio.Keyed, 20000));
            Assert.Single(_radio.CivReceived, f => f.SequenceEqual(Key));
        }
        finally { await controller.StopAsync(default); }
    }

    [Fact]
    public async Task OverUsbNothingIsAskedOrRefused()
    {
        var usb = new CountingUsb();
        var guard = new NetworkTransmitGuard(usb, () => null, () => Task.FromResult(false), NullLogger.Instance);
        await guard.RefreshAsync(0xB6);
        Assert.Null(guard.Refusal);
        Assert.Null(guard.TimerMinutes);
        await guard.TransactAsync(Key, CivProtocol.AckOk);
        await guard.TransactAsync(Command(0x16, 0x46, 0x01), CivProtocol.AckOk);
        Assert.Equal(2, usb.Sent);
    }

    private sealed class CountingUsb : ICivClient
    {
        public int Sent;
        public bool IsOpen => true;
        public string? PortName => "COM8";
        public string RecentReceivedHex() => "";
        public void SetDtr(bool on) { }
        public event EventHandler<CivFrame>? UnsolicitedFrame { add { } remove { } }
        public Task<bool> OpenAsync(string portName, int baudRate) => Task.FromResult(true);
        public Task CloseAsync() => Task.CompletedTask;
        public Task<CivFrame?> TransactAsync(byte[] frame, byte expectedCmd, int timeoutMs = 500, CancellationToken cancellationToken = default)
        { Sent++; return Task.FromResult<CivFrame?>(null); }
        public Task SendRawAsync(byte[] bytes, CancellationToken cancellationToken = default) { Sent++; return Task.CompletedTask; }
    }
}
