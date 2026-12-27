using System.Buffers.Binary;
using System.Net.WebSockets;
using System.Text.Json;
using System.Threading.Channels;
using Icom_Web_Control.Services.VoiceKeyer;
using RadioWebControl.Core.Services.TxSafety;

namespace Icom_Web_Control.Services.Audio
{
    /// <summary>
    /// Remote Audio: the radio's receive audio to one browser, and that
    /// browser's microphone to the radio's USB sound device, or to the radio over
    /// the network with full network operation, over the /audio WebSocket. The wire format and the browser side (core/js/audio) are
    /// YWC's, by Fabio Valente CS7CDC.
    ///
    /// It never keys the radio: the page's TX button does, through
    /// /api/cat/tx and the transmit watchdog. The microphone reaches the radio
    /// only while that button holds transmit, so an open microphone can't trip
    /// the radio's VOX or get into a WSJT-X transmission.
    /// </summary>
    public sealed class RemoteAudioService
    {
        private const int MaxMessageBytes = 64 * 1024;
        private const int OutgoingFrames = 48;

        private readonly ISettingsService _settings;
        private readonly IRemoteAudioInput _input;
        private readonly IRemoteAudioOutput _output;
        private readonly NetworkTransmitSound? _network;
        private readonly Func<Task<string?>> _outputDevice;
        private readonly Func<bool> _micMayPass;
        private readonly ILogger<RemoteAudioService> _logger;
        private readonly CancellationToken _appStopping;
        private int _busy;

        public RemoteAudioService(ISettingsService settings, IRemoteAudioInput input, IRemoteAudioOutput output,
            PcVoiceKeyerService keyer, TxWatchdog watchdog, RadioStateService state, NetworkTransmitSound network,
            IHostApplicationLifetime lifetime, ILogger<RemoteAudioService> logger)
            : this(settings, input, output, keyer.OutputDeviceAsync,
                () => MicMayPass(watchdog.Armed, state.IsTransmitting, keyer.PlayingId is not null),
                logger, lifetime.ApplicationStopping, network)
        {
        }

        internal RemoteAudioService(ISettingsService settings, IRemoteAudioInput input, IRemoteAudioOutput output,
            Func<Task<string?>> outputDevice, Func<bool> micMayPass, ILogger<RemoteAudioService> logger,
            CancellationToken appStopping = default, NetworkTransmitSound? network = null)
        {
            _network = network;
            _settings = settings;
            _input = input;
            _output = output;
            _outputDevice = outputDevice;
            _micMayPass = micMayPass;
            _logger = logger;
            _appStopping = appStopping;
        }

        internal const string NoMicrophone = "You can listen, but your microphone can't reach the radio.";

        public bool Streaming => Volatile.Read(ref _busy) != 0;

        /// <summary>
        /// The microphone goes to the radio only while IWC's own TX button (or
        /// a voice command) holds transmit and no recorded message is playing.
        /// </summary>
        internal static bool MicMayPass(bool keyedByIwc, bool transmitting, bool messagePlaying) =>
            keyedByIwc && transmitting && !messagePlaying;

        /// <summary>
        /// Browsers let any web site open a WebSocket to this PC, so a request
        /// from another site's page is refused here. No Origin: not a browser.
        /// </summary>
        internal static bool SameSite(string? origin, string? host)
        {
            if (string.IsNullOrEmpty(origin)) return true;
            return Uri.TryCreate(origin, UriKind.Absolute, out var from)
                && string.Equals(from.Host.Trim('[', ']'), host?.Trim('[', ']'), StringComparison.OrdinalIgnoreCase);
        }

        public static float ClampGain(double gain) =>
            double.IsFinite(gain) ? (float)Math.Clamp(gain, AudioConstants.MinGain, AudioConstants.MaxGain) : 1f;

        public async Task HandleWebSocketAsync(HttpContext ctx)
        {
            if (!ctx.WebSockets.IsWebSocketRequest)
            {
                ctx.Response.StatusCode = 400;
                return;
            }
            if (!SameSite(ctx.Request.Headers.Origin.ToString(), ctx.Request.Host.Host))
            {
                _logger.LogWarning("Remote audio: refused a connection from another web site");
                ctx.Response.StatusCode = 403;
                return;
            }
            if (!(await _settings.GetSettingsAsync()).AudioStreamingEnabled)
            {
                ctx.Response.StatusCode = 403;
                return;
            }

            using var socket = await ctx.WebSockets.AcceptWebSocketAsync();
            using var stop = CancellationTokenSource.CreateLinkedTokenSource(ctx.RequestAborted, _appStopping);
            await RunAsync(socket, stop.Token);
        }

        /// <summary>One browser's session, from hello to goodbye.</summary>
        internal async Task RunAsync(WebSocket socket, CancellationToken ct)
        {
            if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
            {
                await RefuseAsync(socket, "busy", "Remote Audio is already open in another window or browser. Stop it there first.", ct);
                return;
            }
            try
            {
                await new Session(this, socket).RunAsync(ct);
            }
            catch (Exception ex) when (ex is OperationCanceledException or WebSocketException)
            {
                // The browser went away, or the app is closing.
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Remote audio session failed");
            }
            finally
            {
                // In this order, and each whatever the other did: the next
                // browser must find the devices closed.
                try { _output.Close(); } catch (Exception ex) { _logger.LogWarning(ex, "Remote audio: closing the radio's sound device"); }
                _network?.Close();
                try { await _input.StopAsync(); } catch (Exception ex) { _logger.LogWarning(ex, "Remote audio: releasing receive audio"); }
                Volatile.Write(ref _busy, 0);
            }
        }

        private static async Task RefuseAsync(WebSocket socket, string cmd, string message, CancellationToken ct)
        {
            try
            {
                await socket.SendAsync(AudioWireProtocol.FrameControl(0, new { cmd, message }), WebSocketMessageType.Binary, true, ct);
                await CloseAsync(socket);
            }
            catch (Exception ex) when (ex is OperationCanceledException or WebSocketException) { }
        }

        private static async Task CloseAsync(WebSocket socket)
        {
            if (socket.State is not (WebSocketState.Open or WebSocketState.CloseReceived)) return;
            using var soon = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            try { await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, soon.Token); }
            catch (Exception ex) when (ex is OperationCanceledException or WebSocketException) { }
        }

        /// <summary>The codec to use: the browser's first choice that IWC speaks.</summary>
        internal static string? ChooseCodec(IEnumerable<string?>? offered) =>
            offered?.FirstOrDefault(c => c is AudioConstants.CodecOpus or AudioConstants.CodecPcm16);

        private sealed class Session(RemoteAudioService owner, WebSocket socket)
        {
            private readonly Channel<byte[]> _outgoing = Channel.CreateBounded<byte[]>(
                new BoundedChannelOptions(OutgoingFrames) { FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true });
            private readonly byte[] _in = new byte[MaxMessageBytes];
            private readonly float[] _mic = new float[AudioConstants.OpusDecodeMaxSamples];
            private OpusCodec? _opus;
            private volatile float _rxGain = 1f, _txGain = 1f;
            private float _rxPeak, _txPeak;
            private uint _rxSeq;
            private volatile bool _listenOnly;
            /// <summary>Where the microphone goes in this session: the USB sound device, or the network.</summary>
            private volatile IRemoteAudioOutput _out = owner._output;

            public async Task RunAsync(CancellationToken outer)
            {
                using var stop = CancellationTokenSource.CreateLinkedTokenSource(outer);
                var codec = await HelloAsync(stop.Token);
                if (codec is null)
                {
                    await RefuseAsync(socket, "error", "The browser offered no sound format IWC knows.", stop.Token);
                    return;
                }

                var s = await owner._settings.GetSettingsAsync();
                _rxGain = ClampGain(s.AudioRxGain);
                _txGain = ClampGain(s.AudioTxGain);
                using var opus = codec == AudioConstants.CodecOpus ? new OpusCodec() : null;
                _opus = opus;

                if (await owner._input.StartAsync(OnReceiveFrame) is { } error)
                {
                    await RefuseAsync(socket, "error", error, stop.Token);
                    return;
                }

                // No device for the microphone isn't fatal: listening still works.
                var device = s.FullNetwork || _listenOnly ? null : await owner._outputDevice();
                bool network = s.FullNetwork && !_listenOnly;
                if (network && owner._network is { } radio) _out = radio;
                var micProblem = _listenOnly ? null
                    : network ? owner._network is null ? NoMicrophone : owner._network.Open() is { } why ? $"{NoMicrophone} {why}" : null
                    : device is null
                    ? "IWC can't find the radio's USB sound device, so your microphone can't reach the radio. Choose it on the Voice Keyer page, under Setup."
                    : owner._output.Open(device);
                owner._logger.LogInformation("Remote audio started ({Codec}; microphone to {Device})", codec, micProblem is not null ? "nothing" : network ? "the radio, over the network" : device ?? "nothing");

                Control(new
                {
                    cmd = "ready",
                    codec,
                    sampleRate = AudioConstants.SampleRate,
                    frameSamples = AudioConstants.FrameSamples,
                });
                if (micProblem is not null) Control(new { cmd = "error", message = micProblem });

                var send = SendLoopAsync(stop.Token);
                var levels = LevelsLoopAsync(stop.Token);
                try { await ReceiveLoopAsync(stop.Token); }
                finally
                {
                    stop.Cancel();
                    // The capture must stop calling this session before its codec goes.
                    await owner._input.StopAsync();
                    try { await Task.WhenAll(send, levels); } catch { /* both end with the socket */ }
                    await CloseAsync(socket);
                    owner._logger.LogInformation("Remote audio stopped");
                }
            }

            private void Control(object payload) => _outgoing.Writer.TryWrite(AudioWireProtocol.FrameControl(0, payload));

            private async Task<string?> HelloAsync(CancellationToken ct)
            {
                using var soon = CancellationTokenSource.CreateLinkedTokenSource(ct);
                soon.CancelAfter(TimeSpan.FromSeconds(10));
                return ReadHello(await ReceiveMessageAsync(soon.Token));
            }

            private string? ReadHello(int n)
            {
                if (n < 4 || !AudioWireProtocol.TryParse(_in.AsSpan(4, n - 4), out var type, out _, out var payload)
                    || type != AudioConstants.MsgControl) return null;
                try
                {
                    using var doc = JsonDocument.Parse(AudioWireProtocol.ControlJson(payload));
                    var root = doc.RootElement;
                    if (root.ValueKind != JsonValueKind.Object
                        || !root.TryGetProperty("cmd", out var cmd) || cmd.ValueKind != JsonValueKind.String || cmd.GetString() != "hello"
                        || !root.TryGetProperty("codecs", out var codecs) || codecs.ValueKind != JsonValueKind.Array) return null;
                    // No microphone from this browser: the radio's sound device isn't opened for it.
                    _listenOnly = root.TryGetProperty("listenOnly", out var listen) && listen.ValueKind == JsonValueKind.True;
                    return ChooseCodec(codecs.EnumerateArray()
                        .Select(c => c.ValueKind == JsonValueKind.String ? c.GetString() : null).ToList());
                }
                catch (JsonException) { return null; }
            }

            /// <summary>One whole message into _in. Its length, or -1 when the browser closed or sent too much.</summary>
            private async Task<int> ReceiveMessageAsync(CancellationToken ct)
            {
                int n = 0;
                while (true)
                {
                    if (n == _in.Length) return -1;
                    var r = await socket.ReceiveAsync(_in.AsMemory(n), ct);
                    if (r.MessageType == WebSocketMessageType.Close) return -1;
                    n += r.Count;
                    if (r.EndOfMessage) return n;
                }
            }

            private async Task ReceiveLoopAsync(CancellationToken ct)
            {
                int n;
                while ((n = await ReceiveMessageAsync(ct)) >= 0)
                {
                    if (n < 4) continue;
                    // A damaged packet costs 10 ms of sound, not the session.
                    try { Handle(_in.AsSpan(4, n - 4)); }
                    catch (Exception ex) { owner._logger.LogDebug(ex, "Remote audio: dropped a bad packet"); }
                }
            }

            private void Handle(ReadOnlySpan<byte> body)
            {
                if (!AudioWireProtocol.TryParse(body, out var type, out _, out var payload)) return;
                switch (type)
                {
                    case AudioConstants.MsgOpusTx when _opus is not null:
                        int decoded = _opus.Decode(payload, _mic);
                        if (decoded > 0) Microphone(_mic.AsSpan(0, decoded));
                        break;
                    case AudioConstants.MsgPcmTx:
                        int count = Math.Min(payload.Length / 2, _mic.Length);
                        for (int i = 0; i < count; i++)
                            _mic[i] = BinaryPrimitives.ReadInt16LittleEndian(payload.Slice(2 * i, 2)) / 32768f;
                        Microphone(_mic.AsSpan(0, count));
                        break;
                    case AudioConstants.MsgControl:
                        using (var doc = JsonDocument.Parse(AudioWireProtocol.ControlJson(payload)))
                        {
                            var root = doc.RootElement;
                            if (root.TryGetProperty("cmd", out var cmd) && cmd.GetString() == "setGain")
                            {
                                if (root.TryGetProperty("rx", out var rx)) _rxGain = ClampGain(rx.GetDouble());
                                if (root.TryGetProperty("tx", out var tx)) _txGain = ClampGain(tx.GetDouble());
                            }
                        }
                        break;
                }
            }

            private void Microphone(Span<float> samples)
            {
                Gain(samples, _txGain, ref _txPeak);
                // The meter works with TX off, so the level can be set first.
                if (!_listenOnly && owner._micMayPass()) _out.Write(samples);
            }

            // On the capture's own pump thread.
            private void OnReceiveFrame(ReadOnlyMemory<float> frame)
            {
                try
                {
                    if (frame.Length != AudioConstants.FrameSamples) return;
                    Span<float> samples = stackalloc float[AudioConstants.FrameSamples];
                    frame.Span.CopyTo(samples);
                    Gain(samples, _rxGain, ref _rxPeak);
                    byte[] packet;
                    byte type;
                    if (_opus is not null)
                    {
                        packet = _opus.Encode(samples);
                        type = AudioConstants.MsgOpusRx;
                    }
                    else
                    {
                        packet = new byte[samples.Length * 2];
                        for (int i = 0; i < samples.Length; i++)
                            BinaryPrimitives.WriteInt16LittleEndian(packet.AsSpan(2 * i, 2), (short)(samples[i] * 32767f));
                        type = AudioConstants.MsgPcmRx;
                    }
                    _outgoing.Writer.TryWrite(AudioWireProtocol.Frame(type, ++_rxSeq, packet));
                }
                catch (Exception ex) { owner._logger.LogDebug(ex, "Remote audio: dropped a receive frame"); }
            }

            private static void Gain(Span<float> samples, float gain, ref float peak)
            {
                float max = 0;
                for (int i = 0; i < samples.Length; i++)
                {
                    samples[i] = Math.Clamp(samples[i] * gain, -1f, 1f);
                    max = Math.Max(max, Math.Abs(samples[i]));
                }
                if (max > Volatile.Read(ref peak)) Volatile.Write(ref peak, max);
            }

            private async Task SendLoopAsync(CancellationToken ct)
            {
                try
                {
                    await foreach (var message in _outgoing.Reader.ReadAllAsync(ct))
                        await socket.SendAsync(message, WebSocketMessageType.Binary, true, ct);
                }
                catch (Exception ex) when (ex is OperationCanceledException or WebSocketException) { }
            }

            private async Task LevelsLoopAsync(CancellationToken ct)
            {
                string? told = null;
                using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(200));
                try
                {
                    while (await timer.WaitForNextTickAsync(ct))
                    {
                        Control(new { cmd = "levels", rx = Interlocked.Exchange(ref _rxPeak, 0), tx = Interlocked.Exchange(ref _txPeak, 0) });
                        var error = owner._input.Error ?? _out.Error;
                        if (error is not null && error != told) Control(new { cmd = "error", message = error });
                        told = error;
                    }
                }
                catch (OperationCanceledException) { }
            }
        }
    }
}
