using System.Reflection;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Cw;
using Microsoft.Extensions.Logging.Abstractions;
using RadioWebControl.Core.Services.Cw;
using RadioWebControl.Core.Services.TxSafety;

namespace IcomWebControl.Tests;

/// <summary>No radio transmits while more than one is connected.</summary>
public sealed class OneRadioTransmitTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "OneRadioTransmitTests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try { Directory.Delete(_folder, true); } catch (IOException) { }
    }

    private static async Task<bool> Sent(string body, string? refusal, string? model = "IC-7300MK2")
    {
        var inner = new SimulatedRadioClient(0xB6);
        var guard = new CivFrameGuard(inner, () => model, NullLogger.Instance, txRefusal: () => refusal);
        var frame = CivProtocol.BuildFrame(0xB6, CivProtocol.ControllerAddress, Convert.FromHexString(body));
        await guard.TransactAsync(frame, CivProtocol.AckOk);
        int answered = inner.Sent.Count;
        await guard.SendRawAsync(frame);
        Assert.Equal(answered * 2, inner.Sent.Count);
        return answered > 0;
    }

    [Theory]
    [InlineData("1C0001")]     // PTT
    [InlineData("1C0102")]     // antenna tuner tune
    [InlineData("174351")]     // CW text
    [InlineData("280001")]     // voice memory 1
    [InlineData("164601")]     // VOX on
    public async Task Frames_that_key_the_radio_are_dropped(string body)
    {
        Assert.False(await Sent(body, "another radio"));
        Assert.False(await Sent(body, "another radio", model: null));
        Assert.True(await Sent(body, null));
    }

    [Theory]
    [InlineData("1C0000")]
    [InlineData("1C00")]
    [InlineData("1C0100")]
    [InlineData("1C0101")]
    [InlineData("17FF")]
    [InlineData("280000")]
    [InlineData("164600")]
    [InlineData("03")]
    public async Task Everything_else_goes_through(string body) => Assert.True(await Sent(body, "another radio"));

    [Fact]
    public async Task The_simulated_radio_keeps_the_rule_too()
    {
        using var ours = new ConnectedRadios(_folder, () => "Ours");
        using var other = new ConnectedRadios(_folder, () => "Other");
        var (_, state) = TestHost.NewController(new SimulatedRadioClient(0xB6));
        using var radio = new StubRadioController(state, new TestHost.SilentHubContext(), NullLogger<StubRadioController>.Instance, ours);

        other.SetConnected(true);
        Assert.Contains("Other", radio.TransmitRefusal);
        await radio.SetTransmitAsync(true);
        Assert.False(state.IsTransmitting);

        other.SetConnected(false);
        Assert.Null(radio.TransmitRefusal);
        await radio.SetTransmitAsync(true);
        Assert.True(state.IsTransmitting);
        other.SetConnected(true);
        await radio.SetTransmitAsync(false);
        Assert.False(state.IsTransmitting);
    }

    private sealed class KeyLine : IPortCwKeyLine
    {
        public readonly List<bool> Keyed = new();
        public bool Closed;
        public string PortName => "COM199";
        public CwKeySignal Signal => CwKeySignal.Dtr;
        public void SetKey(bool down) => Keyed.Add(down);
        public void Dispose() => Closed = true;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_paddle_does_not_key_the_radio(bool another)
    {
        using var ours = new ConnectedRadios(_folder, () => "Ours");
        using var other = new ConnectedRadios(_folder, () => "Other");
        other.SetConnected(another);
        using var service = new CwKeyingService(new TestHost.SilentHubContext(), NullLogger<CwKeyingService>.Instance,
            new SimulatedRadioClient(0xB6), connected: ours);
        var line = new KeyLine();
        typeof(CwKeyingService).GetField("_serial", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(service, line);
        service.Receive("browser", new CwKeyPacket { Now = 1000, Events = { new CwKeyEvent { Seq = 1, Down = true, T = 1000 } } });
        for (int i = 0; i < 100 && line.Keyed.Count == 0 && !line.Closed; i++) await Task.Delay(20);
        Assert.Equal(!another, line.Keyed.Contains(true));
        Assert.Equal(another, line.Closed);
        Assert.Equal(!another, service.Live);
    }

    [Fact]
    public async Task Our_transmission_is_stopped_when_another_radio_connects()
    {
        using var ours = new ConnectedRadios(_folder, () => "Ours");
        using var other = new ConnectedRadios(_folder, () => "Other");
        bool connected = true, transmitting = true;
        int stops = 0;
        var service = new OneRadioTransmitService(ours, () => connected, () => transmitting,
            _ => { stops++; return Task.CompletedTask; }, NullLogger<OneRadioTransmitService>.Instance);

        Assert.False(await service.TickAsync(0, default));
        other.SetConnected(true);
        Assert.True(await service.TickAsync(250, default));
        Assert.False(await service.TickAsync(500, default));
        Assert.True(await service.TickAsync(2300, default));
        Assert.Equal(2, stops);
        Assert.Equal(new[] { "Other" }, service.Others());

        transmitting = false;
        Assert.False(await service.TickAsync(5000, default));
        // Disconnecting ours frees the other one.
        connected = false;
        await service.TickAsync(5250, default);
        Assert.Null(other.Refusal());
        Assert.Empty(service.Others());
    }

    [Fact]
    public async Task A_radio_that_is_not_answering_does_not_stop_another()
    {
        using var ours = new ConnectedRadios(_folder, () => "Ours");
        using var other = new ConnectedRadios(_folder, () => "Other");
        other.SetConnected(true);
        var service = new OneRadioTransmitService(ours, () => false, () => false,
            _ => Task.CompletedTask, NullLogger<OneRadioTransmitService>.Instance);
        await service.TickAsync(0, default);
        Assert.Null(other.Refusal());
    }
}
