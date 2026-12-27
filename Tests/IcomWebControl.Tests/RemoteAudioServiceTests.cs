using System.Buffers.Binary;
using System.Net.WebSockets;
using System.Text.Json;
using System.Threading.Channels;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services.Audio;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace IcomWebControl.Tests;

/// <summary>
/// Remote Audio carries the operator's microphone to the radio, so these pin
/// when it may get there, and that the devices are always given back. The
/// browser, the capture and the radio's sound device are all fakes.
/// </summary>
public class RemoteAudioServiceTests
{
    private readonly TestHost.MemorySettings _settings = new();
    private readonly FakeInput _input = new();
    private readonly FakeOutput _output = new();
    private string? _device = "Speakers (USB Audio CODEC)";
    private volatile bool _keyed;
    private readonly RemoteAudioService _audio;

    public RemoteAudioServiceTests()
    {
        _audio = new RemoteAudioService(_settings, _input, _output, () => Task.FromResult(_device), () => _keyed,
            NullLogger<RemoteAudioService>.Instance);
    }

    private async Task<(FakeSocket Socket, Task Run)> Connect(string codec = "pcm16", bool listenOnly = false)
    {
        var socket = new FakeSocket();
        socket.FromBrowser(AudioWireProtocol.FrameControl(0, new { cmd = "hello", codecs = new[] { codec }, listenOnly }));
        var run = _audio.RunAsync(socket, default);
        Assert.Equal("ready", (await socket.NextControl()).GetProperty("cmd").GetString());
        return (socket, run);
    }

    private static byte[] Pcm(short value, int samples = 480)
    {
        var bytes = new byte[samples * 2];
        for (int i = 0; i < samples; i++) BinaryPrimitives.WriteInt16LittleEndian(bytes.AsSpan(2 * i), value);
        return bytes;
    }

    private static async Task Until(Func<bool> done)
    {
        for (int i = 0; i < 500 && !done(); i++) await Task.Delay(10);
        Assert.True(done(), "Waited 5 s for it.");
    }

    [Theory]
    [InlineData(true, true, false, true)]
    [InlineData(false, true, false, false)]   // WSJT-X, the radio's own PTT or VOX is transmitting
    [InlineData(true, false, false, false)]   // asked for, but the radio hasn't gone to transmit
    [InlineData(true, true, true, false)]     // a recorded voice message is playing
    [InlineData(false, false, false, false)]
    public void TheMicrophonePassesOnlyWhileIwcItselfHoldsTransmit(bool keyed, bool transmitting, bool message, bool passes) =>
        Assert.Equal(passes, RemoteAudioService.MicMayPass(keyed, transmitting, message));

    [Fact]
    public async Task MicrophoneAudioReachesTheRadioOnlyWhileTheGateIsOpen()
    {
        var (socket, run) = await Connect();
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgPcmTx, 1, Pcm(1000)));
        // The meter works with transmit off, so this also says the packet was handled.
        while ((await socket.NextControl("levels")).GetProperty("tx").GetDouble() == 0) { }
        Assert.Equal(0, _output.Samples);

        _keyed = true;
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgPcmTx, 2, Pcm(2000)));
        await Until(() => _output.Samples == 480);

        _keyed = false;
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgPcmTx, 3, Pcm(3000)));
        socket.BrowserCloses();
        await run;
        Assert.Equal(480, _output.Samples);
    }

    [Fact]
    public async Task TheRadiosAudioReachesTheBrowserWithTheGainApplied()
    {
        _settings.Settings.AudioRxGain = 2;
        var (socket, run) = await Connect();
        var frame = new float[AudioConstants.FrameSamples];
        Array.Fill(frame, 0.25f);
        _input.Give(frame);
        var payload = await socket.Next(AudioConstants.MsgPcmRx);
        Assert.Equal(960, payload.Length);
        Assert.InRange(BinaryPrimitives.ReadInt16LittleEndian(payload), 16300, 16400);
        socket.BrowserCloses();
        await run;
    }

    [Fact]
    public async Task OpusGoesBothWays()
    {
        _keyed = true;
        var (socket, run) = await Connect("opus");
        using var browser = new OpusCodec();
        var tone = new float[AudioConstants.FrameSamples];
        for (int i = 0; i < tone.Length; i++) tone[i] = (float)(0.5 * Math.Sin(2 * Math.PI * 1000 * i / 48000.0));

        _input.Give(tone);
        var heard = new float[AudioConstants.OpusDecodeMaxSamples];
        Assert.Equal(480, browser.Decode(await socket.Next(AudioConstants.MsgOpusRx), heard));

        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgOpusTx, 1, browser.Encode(tone)));
        await Until(() => _output.Samples == 480);
        socket.BrowserCloses();
        await run;
    }

    [Fact]
    public async Task ADamagedPacketDoesNotEndTheSession()
    {
        _keyed = true;
        var (socket, run) = await Connect("opus");
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgOpusTx, 1, new byte[] { 0xFF, 0xFF, 0xFF }));
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgControl, 2, "not json"u8));
        socket.FromBrowser(new byte[] { 1 });
        using var browser = new OpusCodec();
        int before = _output.Samples;
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgOpusTx, 3, browser.Encode(new float[480])));
        await Until(() => _output.Samples > before);
        socket.BrowserCloses();
        await run;
    }

    [Fact]
    public async Task ASecondBrowserIsToldItIsBusyAndTheFirstCarriesOn()
    {
        var (first, run) = await Connect();
        var second = new FakeSocket();
        await _audio.RunAsync(second, default);
        Assert.Equal("busy", (await second.NextControl()).GetProperty("cmd").GetString());
        Assert.True(_audio.Streaming);
        Assert.True(_output.IsOpen);
        first.BrowserCloses();
        await run;
        Assert.False(_audio.Streaming);

        // And then the next one gets in.
        var (third, again) = await Connect();
        third.BrowserCloses();
        await again;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]   // the network went away instead of closing
    public async Task TheDevicesAreGivenBackHoweverItEnds(bool broken)
    {
        var (socket, run) = await Connect();
        Assert.True(_input.Running);
        Assert.Equal("Speakers (USB Audio CODEC)", _output.OpenedOn);
        if (broken) socket.Breaks(); else socket.BrowserCloses();
        await run;
        Assert.False(_input.Running);
        Assert.False(_output.IsOpen);
        Assert.False(_audio.Streaming);
    }

    [Fact]
    public async Task WithoutTheRadiosSoundDeviceItOnlyListens()
    {
        _device = null;
        var (socket, run) = await Connect();
        Assert.Contains("microphone can't reach the radio", (await socket.NextControl("error")).GetProperty("message").GetString());
        Assert.Null(_output.OpenedOn);
        _input.Give(new float[AudioConstants.FrameSamples]);
        await socket.Next(AudioConstants.MsgPcmRx);
        socket.BrowserCloses();
        await run;
    }

    [Fact]
    public async Task WithFullNetworkOperationTheUsbSoundDeviceIsNeverOpened()
    {
        _settings.Settings.FullNetwork = true;
        _keyed = true;
        var (socket, run) = await Connect();
        Assert.Contains("microphone can't reach the radio", (await socket.NextControl("error")).GetProperty("message").GetString());
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgPcmTx, 1, Pcm(1000)));
        _input.Give(new float[AudioConstants.FrameSamples]);
        await socket.Next(AudioConstants.MsgPcmRx);
        Assert.Null(_output.OpenedOn);
        socket.BrowserCloses();
        await run;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task WithTransmittingOverTheNetworkTheMicrophoneGoesThere(bool listenOnly)
    {
        _settings.Settings.FullNetwork = true;
        bool held = true;
        int loud = 0, blocks = 0;
        var network = new NetworkTransmitSound(() => null, () => held, () => true, () => false,
            pcm => { blocks++; if (pcm.IndexOfAnyExcept((byte)0) >= 0) loud++; return true; }, NullLogger.Instance);
        var audio = new RemoteAudioService(_settings, _input, _output, () => Task.FromResult(_device), () => held,
            NullLogger<RemoteAudioService>.Instance, network: network);
        var socket = new FakeSocket();
        socket.FromBrowser(AudioWireProtocol.FrameControl(0, new { cmd = "hello", codecs = new[] { "pcm16" }, listenOnly }));
        var run = audio.RunAsync(socket, default);
        Assert.Equal("ready", (await socket.NextControl()).GetProperty("cmd").GetString());
        network.Step(0);
        for (uint i = 0; i < 20; i++) socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgPcmTx, i, Pcm(1000)));
        while ((await socket.NextControl("levels")).GetProperty("tx").GetDouble() == 0) { }
        await Task.Delay(100);
        for (long t = 20; t <= 400; t += 20) network.Step(t);
        Assert.Equal(!listenOnly, loud > 0);
        Assert.True(blocks > 15);
        Assert.Null(_output.OpenedOn);
        socket.BrowserCloses();
        await run;
    }

    [Fact]
    public async Task ListeningOnlyNeverOpensTheRadiosSoundDeviceOrPassesAMicrophone()
    {
        _keyed = true;
        var (socket, run) = await Connect(listenOnly: true);
        // A browser that sends a microphone anyway.
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgPcmTx, 1, Pcm(1000)));
        while ((await socket.NextControl("levels")).GetProperty("tx").GetDouble() == 0) { }
        _input.Give(new float[AudioConstants.FrameSamples]);
        await socket.Next(AudioConstants.MsgPcmRx);
        Assert.Null(_output.OpenedOn);
        Assert.Equal(0, _output.Samples);
        socket.BrowserCloses();
        await run;

        // The next session, with a microphone, gets the device as usual.
        var (again, second) = await Connect();
        Assert.Equal("Speakers (USB Audio CODEC)", _output.OpenedOn);
        again.BrowserCloses();
        await second;
    }

    [Fact]
    public async Task ReceiveAudioThatWontOpenIsReportedAndLeavesNothingOpen()
    {
        _input.Refusal = "No such device.";
        var socket = new FakeSocket();
        socket.FromBrowser(AudioWireProtocol.FrameControl(0, new { cmd = "hello", codecs = new[] { "opus" } }));
        await _audio.RunAsync(socket, default);
        Assert.Equal("No such device.", (await socket.NextControl("error")).GetProperty("message").GetString());
        Assert.Null(_output.OpenedOn);
        Assert.False(_audio.Streaming);
    }

    [Fact]
    public async Task AGainFromTheBrowserIsHeldToSafeLimits()
    {
        _keyed = true;
        var (socket, run) = await Connect();
        socket.FromBrowser(AudioWireProtocol.FrameControl(1, new { cmd = "setGain", tx = 1000 }));
        socket.FromBrowser(AudioWireProtocol.Frame(AudioConstants.MsgPcmTx, 2, Pcm(3277)));
        await Until(() => _output.Samples == 480);
        Assert.InRange(_output.Last, 0.39f, 0.41f);   // 0.1 x 4, not x 1000
        Assert.Equal(1f, RemoteAudioService.ClampGain(double.NaN));
        socket.BrowserCloses();
        await run;
    }

    [Fact]
    public void TheBrowsersFirstCodecThatIwcSpeaksIsUsed()
    {
        Assert.Equal("opus", RemoteAudioService.ChooseCodec(new[] { "mp3", "opus", "pcm16" }));
        Assert.Equal("pcm16", RemoteAudioService.ChooseCodec(new[] { "pcm16", "opus" }));
        Assert.Null(RemoteAudioService.ChooseCodec(new[] { "mp3", null }));
        Assert.Null(RemoteAudioService.ChooseCodec(null));
    }

    [Theory]
    [InlineData(null, "shack", true)]
    [InlineData("https://shack:8444", "shack", true)]
    [InlineData("http://192.168.1.5:8080", "192.168.1.5", true)]
    [InlineData("http://[::1]:8080", "[::1]", true)]
    [InlineData("https://evil.example", "shack", false)]
    [InlineData("null", "shack", false)]
    public void AnotherWebSiteCannotOpenIt(string? origin, string host, bool allowed) =>
        Assert.Equal(allowed, RemoteAudioService.SameSite(origin, host));

    [Fact]
    public async Task ItIsOffUntilTurnedOnAndRefusesOtherSites()
    {
        Assert.False(new ApplicationSettings().AudioStreamingEnabled);

        var plain = new DefaultHttpContext();
        await _audio.HandleWebSocketAsync(plain);
        Assert.Equal(400, plain.Response.StatusCode);

        Assert.Equal(403, await StatusFor("http://shack:8080"));   // the setting is off
        _settings.Settings.AudioStreamingEnabled = true;
        Assert.Equal(403, await StatusFor("https://evil.example"));
    }

    private async Task<int> StatusFor(string origin)
    {
        var ctx = new DefaultHttpContext();
        ctx.Features.Set<Microsoft.AspNetCore.Http.Features.IHttpWebSocketFeature>(new RefusesToAccept());
        ctx.Request.Host = new HostString("shack", 8080);
        ctx.Request.Headers.Origin = origin;
        await _audio.HandleWebSocketAsync(ctx);
        return ctx.Response.StatusCode;
    }

    private sealed class RefusesToAccept : Microsoft.AspNetCore.Http.Features.IHttpWebSocketFeature
    {
        public bool IsWebSocketRequest => true;
        public Task<WebSocket> AcceptAsync(WebSocketAcceptContext context) => throw new InvalidOperationException("It was let in.");
    }

    private sealed class FakeInput : IRemoteAudioInput
    {
        private Action<ReadOnlyMemory<float>>? _onFrame;
        public string? Refusal;
        public bool Running => _onFrame is not null;
        public string? Error => null;
        public Task<string?> StartAsync(Action<ReadOnlyMemory<float>> onFrame)
        {
            if (Refusal is null) _onFrame = onFrame;
            return Task.FromResult(Refusal);
        }
        public Task StopAsync() { _onFrame = null; return Task.CompletedTask; }
        public void Give(float[] frame) => _onFrame!(frame);
    }

    private sealed class FakeOutput : IRemoteAudioOutput
    {
        public string? OpenedOn;
        public bool IsOpen;
        public volatile int Samples;
        public float Last;
        public string? Error => null;
        public string? Open(string device) { OpenedOn = device; IsOpen = true; return null; }
        public void Write(ReadOnlySpan<float> samples) { Last = samples[0]; Samples += samples.Length; }
        public void Close() => IsOpen = false;
    }

    /// <summary>The browser's end: what it sends is queued, what it is sent is kept.</summary>
    private sealed class FakeSocket : WebSocket
    {
        private readonly Channel<byte[]?> _toServer = Channel.CreateUnbounded<byte[]?>();
        private readonly Channel<byte[]> _toBrowser = Channel.CreateUnbounded<byte[]>();
        private WebSocketState _state = WebSocketState.Open;

        public void FromBrowser(byte[] message) => _toServer.Writer.TryWrite(message);
        public void BrowserCloses() => _toServer.Writer.TryWrite(null);
        public void Breaks() => _toServer.Writer.TryComplete(new WebSocketException("gone"));

        public async Task<byte[]> Next(byte type)
        {
            using var soon = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            while (true)
            {
                var m = await _toBrowser.Reader.ReadAsync(soon.Token);
                Assert.Equal((uint)(m.Length - 4), BinaryPrimitives.ReadUInt32BigEndian(m));
                if (m[4] == type) return m[9..];
            }
        }

        public async Task<JsonElement> NextControl(string? cmd = null)
        {
            while (true)
            {
                var e = JsonDocument.Parse(await Next(AudioConstants.MsgControl)).RootElement;
                if (cmd is null || e.GetProperty("cmd").GetString() == cmd) return e;
            }
        }

        public override async Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken ct)
        {
            var m = await _toServer.Reader.ReadAsync(ct);
            if (m is null)
            {
                _state = WebSocketState.CloseReceived;
                return new WebSocketReceiveResult(0, WebSocketMessageType.Close, true);
            }
            m.CopyTo(buffer.AsSpan());
            return new WebSocketReceiveResult(m.Length, WebSocketMessageType.Binary, true);
        }

        public override Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType type, bool end, CancellationToken ct)
        {
            _toBrowser.Writer.TryWrite(buffer.ToArray());
            return Task.CompletedTask;
        }

        public override Task CloseOutputAsync(WebSocketCloseStatus status, string? text, CancellationToken ct)
        {
            _state = WebSocketState.Closed;
            return Task.CompletedTask;
        }
        public override Task CloseAsync(WebSocketCloseStatus status, string? text, CancellationToken ct) => CloseOutputAsync(status, text, ct);
        public override void Abort() => _state = WebSocketState.Aborted;
        public override void Dispose() { }
        public override WebSocketCloseStatus? CloseStatus => null;
        public override string? CloseStatusDescription => null;
        public override WebSocketState State => _state;
        public override string? SubProtocol => null;
    }
}
