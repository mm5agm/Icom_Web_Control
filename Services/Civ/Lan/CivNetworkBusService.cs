using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Icom_Web_Control.Services.Civ.Lan;

/// <summary>The radio's network address and its Network User sign-in. The password is never logged.</summary>
public sealed class LanLink
{
    public required string Host { get; init; }
    public required string User { get; init; }
    public required string Password { get; init; }

    /// <summary>The radio's control port; CI-V is the next one up.</summary>
    public int ControlPort { get; init; } = DefaultControlPort;
    public const int DefaultControlPort = 50001;

    /// <summary>Full network operation: ask for the radio's receive audio as well.</summary>
    public bool ReceiveAudio { get; init; }

    /// <summary>
    /// The operator has switched on transmitting over the network. Off, nothing that keys the
    /// radio is sent. On with <see cref="ReceiveAudio"/>, transmit sound is asked for as well.
    /// </summary>
    public bool Transmit { get; init; }
}

/// <summary>
/// CI-V over the radio's LAN port: the same request and reply channel as
/// <see cref="CivBusService"/>, which looks after USB, over two UDP streams.
/// One stream signs in and keeps the session alive, the other carries CI-V.
///
/// <para>A frame that would transmit is refused here unless <see cref="LanLink.Transmit"/>
/// is on, and VOX is refused always. <see cref="NetworkTransmitGuard"/>, above this, checks
/// the radio's own time-out timer first. A radio this link has keyed is let go before the
/// session is closed. The radio's receive audio comes on a third stream when Settings asks
/// for full network operation. Sound goes the other way only with both switched on, and
/// only while this link holds the radio in transmit (<see cref="SendSound"/>).</para>
/// </summary>
public sealed class CivNetworkBusService : ICivClient, IDisposable
{
    internal const int LoginTimeoutMs = 6000;

    /// <summary>The radio sends something at least every half second. This long without a packet means it has gone.</summary>
    internal const int SilentMs = 5000;

    private readonly ILogger<CivNetworkBusService> _logger;
    private readonly LanLink _link;
    private readonly CivBusGate _gate;
    private readonly SemaphoreSlim _openClose = new(1, 1);

    private Session? _session;
    private Pending? _pending;
    private byte[] _recent = Array.Empty<byte>();
    private bool _loginRefused;
    private string? _lastWarned;

    public CivNetworkBusService(LanLink link, ILogger<CivNetworkBusService> logger)
    {
        _link = link;
        _logger = logger;
        _gate = new CivBusGate(logger);
    }

    private volatile bool _disposed;
    public string? NetworkAddress => _link.Host;
    /// <summary>The radio said no to the user ID or password. It isn't asked again with the same ones.</summary>
    public bool LoginRefused => Volatile.Read(ref _loginRefused);
    /// <summary>What the radio calls itself (its Network Radio Name), while connected.</summary>
    public string? RadioName => Volatile.Read(ref _session)?.Control.RadioName;
    /// <summary>The CI-V address the radio gave at sign-in, or 0 (which every Icom answers) before then.</summary>
    public byte RadioAddress => Volatile.Read(ref _session)?.Control.CivAddress ?? 0;
    public string? LinkQuality => Volatile.Read(ref _session) is { Alive: true } s
        ? $"packets asked for again {s.Civ.ResendsAsked}, recovered {s.Civ.Recovered}, lost {s.Civ.Lost}; longest reply time {s.Civ.LongestPingMs} ms" +
          (s.Audio is { } a ? $"; sound packets asked for again {a.ResendsAsked}, recovered {a.Recovered}, lost {a.Lost}" : "") : null;
    public string? LastOpenProblem { get; private set; }
    public ConnectFailure LastOpenFailure => LastOpenProblem is null ? ConnectFailure.None : ConnectFailure.Other;
    public event EventHandler<CivFrame>? UnsolicitedFrame;

    /// <summary>The radio's receive audio, 48 kHz 16-bit mono, in order. Raised on the network reader.</summary>
    public event Action<ReadOnlyMemory<byte>>? AudioReceived;

    /// <summary>Why there is no receive audio over the network, or null while it is coming.</summary>
    public string? AudioProblem =>
        !_link.ReceiveAudio ? "Full network operation is off, so the radio isn't sending its sound over the network."
        : Volatile.Read(ref _session) is not { Alive: true } s
            ? $"No sound: IWC isn't connected to the radio over the network. {LastOpenProblem}".TrimEnd()
        : s.AudioProblem;

    // Set once 1C 00 01 has gone, cleared before 1C 00 00 goes.
    private volatile bool _pttHeld;

    /// <summary>This link has keyed the radio with PTT and not let it go.</summary>
    public bool PttHeld => _pttHeld && IsOpen;

    /// <summary>
    /// Why transmit sound can't be sent, or null when it can. Unlike <see cref="AudioProblem"/>
    /// it doesn't mind the receive sound stopping, which a radio might do while transmitting.
    /// </summary>
    public string? TransmitSoundProblem =>
        !_link.ReceiveAudio ? AudioProblem
        : !_link.Transmit ? "Transmitting over the network is switched off. Switch it on in Settings → Network → Radio Connection."
        : Volatile.Read(ref _session) is { Alive: true } s ? s.StartProblem : AudioProblem;

    /// <summary>
    /// Sends 48 kHz 16-bit mono sound to the radio. False, and nothing sent, unless transmitting
    /// over the network is on and this link holds the radio in transmit.
    /// </summary>
    public bool SendSound(ReadOnlySpan<byte> pcm) =>
        _link.Transmit && PttHeld && Volatile.Read(ref _session)?.Audio is { } audio && audio.Send(pcm);

    private static bool IsPtt(byte[] frame, byte on) =>
        frame.Length == 8 && frame[4] == CivProtocol.CmdTransmit && frame[5] == CivProtocol.SubTxStatus && frame[6] == on;

    public bool IsOpen => Volatile.Read(ref _session)?.Alive ?? false;

    public string RecentReceivedHex()
    {
        var r = Volatile.Read(ref _recent);
        return r.Length == 0 ? "nothing" : BitConverter.ToString(r, 0, Math.Min(r.Length, 96)).Replace('-', ' ');
    }

    /// <summary>Signs in and opens the CI-V stream. The port name and speed are USB's, and aren't used.</summary>
    public async Task<bool> OpenAsync(string portName, int baudRate)
    {
        await _openClose.WaitAsync();
        try
        {
            if (IsOpen) return true;
            await CloseSessionAsync();
            if (_disposed) return false;
            // Asking again every few seconds with a password the radio has refused can't help.
            if (_loginRefused) return false;

            var address = await ResolveAsync(_link.Host);
            if (address is null) return Failed($"IWC can't find {_link.Host} on the network. Check the radio's network address in Settings → Network → Radio Connection.");
            // Before anything is sent: the login must never leave the operator's own network.
            if (!HomeNetwork.Contains(address))
                return Failed($"{_link.Host} is an internet address, so IWC hasn't sent the radio's user ID and password to it. " +
                              "Use the radio's address on your own network. From away from home, use a VPN.");

            Session session;
            try { session = new Session(address, _link, message => _logger.LogInformation("[CivLan] {Message}", message)); }
            catch (SocketException ex) { return Failed($"IWC couldn't open a network connection to {_link.Host}: {ex.Message}"); }

            string? problem;
            try { problem = await session.OpenAsync(); }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "[CivLan] Opening the link failed");
                problem = ex.Message;
            }
            if (problem != null)
            {
                _loginRefused = session.Control.WrongLogin;
                await Task.Run(session.Dispose);
                return Failed(_loginRefused
                    ? $"The radio at {_link.Host} refused the network user ID or password. Enter them again in Settings → Network → Radio Connection."
                    : $"IWC couldn't connect to the radio at {_link.Host}: {problem}. Check that it is switched on and on the network, and that Network Control is ON " +
                      "(in the radio's SET menu, under Network; it takes effect after the radio is switched off and on). If IWC or another program stopped suddenly while connected, the radio can take a minute or two to let go. IWC keeps trying.");
            }

            var frames = new CivFrameBuffer();
            frames.FrameReceived += (_, frame) => OnFrame(frame);
            session.Civ.Data += bytes =>
            {
                Volatile.Write(ref _recent, bytes);
                frames.Append(bytes);
            };
            if (session.Audio != null) session.Audio.Audio += pcm => AudioReceived?.Invoke(pcm);
            _gate.Reset();
            Volatile.Write(ref _session, session);
            session.StartAudio();
            if (_disposed) { await CloseSessionAsync(); return false; }
            LastOpenProblem = null;
            _lastWarned = null;
            _logger.LogInformation("✓ CI-V open over the network to {Host} ({Radio})", _link.Host, session.Control.RadioName);
            return true;
        }
        finally { _openClose.Release(); }
    }

    internal static async Task<IPAddress?> ResolveAsync(string host)
    {
        try { return Array.Find(await Dns.GetHostAddressesAsync(host), a => a.AddressFamily == AddressFamily.InterNetwork); }
        catch (Exception ex) when (ex is SocketException or ArgumentException) { return null; }
    }

    // The connect loop tries every few seconds, so the same problem is a warning once, then Debug.
    private bool Failed(string problem)
    {
        LastOpenProblem = problem;
        _logger.Log(problem == _lastWarned ? LogLevel.Debug : LogLevel.Warning, "[CivLan] {Problem}", problem);
        _lastWarned = problem;
        return false;
    }

    public async Task CloseAsync()
    {
        await _openClose.WaitAsync();
        try { await CloseSessionAsync(); }
        finally { _openClose.Release(); }
    }

    private async Task CloseSessionAsync()
    {
        _pttHeld = false;
        var session = Interlocked.Exchange(ref _session, null);
        if (session is null) return;
        _pending?.Reply.TrySetResult(null);
        _logger.LogInformation("[CivLan] Closing the network link. Packets asked for again: {Asked}, recovered: {Recovered}, lost: {Lost}; longest ping {Ping} ms",
            session.Civ.ResendsAsked, session.Civ.Recovered, session.Civ.Lost, session.Civ.LongestPingMs);
        if (session.Audio is { } audio)
            _logger.LogInformation("[CivLan] Sound packets asked for again: {Asked}, recovered: {Recovered}, lost: {Lost}; silence put in for lost ones: {Ms} ms",
                audio.ResendsAsked, audio.Recovered, audio.Lost, audio.SilenceSamples / 48);
        await Task.Run(() => { LetGo(session); session.Dispose(); });
    }

    // What this link has keyed and not yet seen let go, as the frames that let go.
    private readonly Dictionary<(byte, byte), (byte[] Frame, long At)> _toLetGo = new();
    /// <summary>A tuning cycle or a piece of CW text has ended by itself by now.</summary>
    private const int EndsByItselfMs = 30_000;

    /// <summary>
    /// Notes a frame that keys the radio, or one that lets it go. The radio doesn't stop
    /// transmitting because a session ends (seen on an IC-7300MK2), so closing has to do it.
    /// </summary>
    private void NoteKeying(byte[] frame, bool answered)
    {
        if (frame.Length < 7) return;
        lock (_toLetGo)
        {
            if (RadioProfile.IsTransmitFrame(frame))
            {
                byte[] body = frame[4] == CivProtocol.CmdCwSend ? [CivProtocol.CmdCwSend, CivProtocol.CwStop]
                    : frame[5] == CivProtocol.SubTuner ? [CivProtocol.CmdTransmit, CivProtocol.SubTuner, 0x01]
                    : [CivProtocol.CmdTransmit, CivProtocol.SubTxStatus, 0x00];
                _toLetGo[(body[0], body[0] == CivProtocol.CmdCwSend ? (byte)0 : body[1])] =
                    (CivProtocol.BuildFrame(frame[2], CivProtocol.ControllerAddress, body), Environment.TickCount64);
            }
            else if (answered && NetworkTransmitGuard.IsRelease(frame))
                _toLetGo.Remove((frame[4], frame[4] == CivProtocol.CmdCwSend ? (byte)0 : frame[5]));
        }
    }

    private void LetGo(Session session)
    {
        byte[][] frames;
        lock (_toLetGo)
        {
            frames = [.. _toLetGo.Where(k => k.Key == (CivProtocol.CmdTransmit, CivProtocol.SubTxStatus)
                                             || Environment.TickCount64 - k.Value.At < EndsByItselfMs).Select(k => k.Value.Frame)];
            _toLetGo.Clear();
        }
        if (frames.Length == 0) return;
        _logger.LogInformation("[CivLan] Letting the radio go back to receive before closing the network link");
        // Three times, because nothing waits for the answer. The link resends lost ones meanwhile.
        for (int i = 0; i < 3; i++)
        {
            foreach (var frame in frames) session.Civ.Send(frame);
            Thread.Sleep(60);
        }
    }

    private void OnFrame(CivFrame frame)
    {
        // The radio sends our own commands back over the network, always.
        if (!CivBusService.IsForController(frame)) return;
        var pending = _pending;
        if (pending != null && (frame.Cmd == pending.ExpectedCmd || frame.Cmd == CivProtocol.AckNg))
        {
            pending.Reply.TrySetResult(frame);
            return;
        }
        UnsolicitedFrame?.Invoke(this, frame);
    }

    public async Task<CivFrame?> TransactAsync(byte[] frame, byte expectedCmd, int timeoutMs = 500, CancellationToken cancellationToken = default)
    {
        if (!IsOpen || TransmitRefused(frame)) return null;
        bool keys = RadioProfile.IsTransmitFrame(frame);
        long asked = Environment.TickCount64;
        try
        {
            if (!await _gate.EnterAsync(mayBeSkipped: true, cancellationToken)) return null;
        }
        catch (OperationCanceledException) { return null; }
        try
        {
            var session = Volatile.Read(ref _session);
            if (session is null) return null;
            // Held up behind a radio that wasn't answering: too late to key it now.
            if (keys && Environment.TickCount64 - asked > StaleKeyMs)
            {
                _logger.LogWarning("[CivLan] Not keyed: the command waited {Ms} ms for the link", Environment.TickCount64 - asked);
                return null;
            }
            if (keys) NoteKeying(frame, false);
            var pending = new Pending(expectedCmd);
            _pending = pending;
            if (IsPtt(frame, 0)) _pttHeld = false;
            session.Civ.Send(frame);
            if (IsPtt(frame, 1)) _pttHeld = true;
            var reply = await pending.Reply.Task.WaitAsync(TimeSpan.FromMilliseconds(timeoutMs), cancellationToken);
            if (reply != null) _gate.Answered();
            if (reply?.Cmd == CivProtocol.AckOk) NoteKeying(frame, true);
            if (reply?.Cmd == CivProtocol.AckNg && IsPtt(frame, 1)) _pttHeld = false;
            return reply;
        }
        catch (TimeoutException)
        {
            _gate.TimedOut();
            return null;
        }
        catch (OperationCanceledException) { return null; }
        finally
        {
            _pending = null;
            _gate.Release();
        }
    }

    public async Task SendRawAsync(byte[] bytes, CancellationToken cancellationToken = default)
    {
        if (!IsOpen || TransmitRefused(bytes)) return;
        try
        {
            if (!await _gate.EnterAsync(mayBeSkipped: false, cancellationToken)) return;
        }
        catch (OperationCanceledException) { return; }
        try
        {
            if (IsPtt(bytes, 0)) _pttHeld = false;
            Volatile.Read(ref _session)?.Civ.Send(bytes);
        }
        finally { _gate.Release(); }
    }

    /// <summary>A command that keys the radio isn't sent if it had to wait longer than this for its turn.</summary>
    internal const int StaleKeyMs = 1000;

    private bool TransmitRefused(byte[] frame)
    {
        if (!RadioProfile.IsTransmitFrame(frame)) return false;
        bool vox = frame.Length > 5 && frame[4] == 0x16 && frame[5] == CivProtocol.SubVox;
        if (_link.Transmit && !vox) return false;
        _logger.LogWarning("[CivLan] Transmit refused: {Why}: {Frame}",
            vox ? "VOX isn't used over the network" : "transmitting over the network is switched off", Convert.ToHexString(frame));
        return true;
    }

    public void Dispose()
    {
        // The semaphores are left alone: a caller may still be waiting on one when the
        // settings change, and they hold nothing that needs releasing.
        _disposed = true;
        _pttHeld = false;
        if (Interlocked.Exchange(ref _session, null) is not { } session) return;
        LetGo(session);
        session.Dispose();
    }

    private sealed class Pending(byte expectedCmd)
    {
        public byte ExpectedCmd { get; } = expectedCmd;
        public TaskCompletionSource<CivFrame?> Reply { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    /// <summary>One signed-in session. Closed as a whole, and never reused.</summary>
    private sealed class Session : IDisposable
    {
        public readonly IcomControlLink Control;
        public IcomCivLink Civ { get; private set; }
        /// <summary>The radio's receive audio, or null when it wasn't asked for.</summary>
        public IcomAudioLink? Audio { get; }
        private readonly int _civPort;
        private readonly Action<string> _log;
        private readonly IPAddress _address;

        public Session(IPAddress address, LanLink link, Action<string> log)
        {
            _civPort = link.ControlPort + 1;
            _log = log;
            _address = address;
            Control = new IcomControlLink(new IPEndPoint(address, link.ControlPort), link.User, link.Password, link.ReceiveAudio, link.ReceiveAudio && link.Transmit) { Log = log };
            // Made before the sign-in, because the radio is told its port when the stream is asked for.
            Civ = new IcomCivLink(new IPEndPoint(address, _civPort)) { Log = log };
            Control.CivLocalPort = Civ.LocalPort;
            Control.AudioLocalPort = Civ.LocalPort + 1;
            if (!link.ReceiveAudio) return;
            Audio = new IcomAudioLink(new IPEndPoint(address, _civPort + 1)) { Log = log };
            Control.AudioLocalPort = Audio.LocalPort;
        }

        private volatile string? _audioProblem = "Waiting for the radio's sound over the network.";

        /// <summary>Sound that stops doesn't end the session: control of the radio matters more.</summary>
        public string? StartProblem => _audioProblem;
        public string? AudioProblem => _audioProblem
            ?? (Audio!.NoAudioMs is null or > 2000 ? "The radio has stopped sending its sound over the network. IWC can still control it." : null);

        /// <summary>Starts the sound without holding up CI-V, which works without it.</summary>
        public void StartAudio()
        {
            if (Audio is null) return;
            if (Control.AudioPort != _civPort + 1)
            {
                _audioProblem = Control.AudioPort == 0 ? "The radio didn't offer its sound over the network."
                    : $"The radio's audio port is {Control.AudioPort}, and IWC only knows {_civPort + 1}.";
                _log(_audioProblem);
                return;
            }
            Audio.Audio += _ => { if (_audioProblem != null) { _audioProblem = null; _log("the radio's sound is arriving over the network"); } };
            _ = Audio.OpenAsync();
            _ = Task.Run(async () =>
            {
                await Task.Delay(4000);
                if (_audioProblem == null || _disposed) return;
                _audioProblem = "The radio isn't sending its sound over the network. IWC can still control it.";
                _log(_audioProblem);
            });
        }

        private volatile bool _disposed;

        public bool Alive => !Control.Ended && !Civ.Ended && Control.SilentMs < SilentMs && Civ.SilentMs < SilentMs;

        /// <summary>Null once CI-V is flowing, else why not.</summary>
        public async Task<string?> OpenAsync()
        {
            var problem = await Control.ConnectAsync(TimeSpan.FromMilliseconds(LoginTimeoutMs));
            if (problem != null) return problem;
            if (Control.CivPort != _civPort) return $"its CI-V port is {Control.CivPort}, and IWC only knows {_civPort}";
            if (!await OpenCivAsync()) return NoCiv;
            if (!await LeftoverAsync()) return null;

            // A program that stopped without signing off leaves its CI-V stream running in
            // the radio. We are then joined to that one: scope data arrives, but our packets
            // start again from 1, so the radio takes them for old repeats and ignores every
            // command (seen on an IC-7300MK2). A goodbye on this stream clears it.
            _log("the radio still has a CI-V stream open from a session that ended suddenly; closing that and opening a new one");
            await Task.Run(Civ.Dispose);
            Civ = new IcomCivLink(new IPEndPoint(_address, _civPort)) { Log = _log };
            await Task.Delay(300);
            if (!await OpenCivAsync()) return NoCiv;
            return await LeftoverAsync() ? "its CI-V stream from an earlier session wouldn't close" : null;
        }

        private const string NoCiv = "it signed in, but its CI-V port didn't answer";

        private async Task<bool> OpenCivAsync()
        {
            try { await Civ.OpenAsync().WaitAsync(TimeSpan.FromSeconds(3)); return true; }
            catch (TimeoutException) { return false; }
        }

        /// <summary>A new stream numbers its packets from 1; a leftover one is in the hundreds or thousands.</summary>
        private async Task<bool> LeftoverAsync()
        {
            for (int waited = 0; Civ.FirstNumber < 0 && waited < 500; waited += 20) await Task.Delay(20);
            return Civ.FirstNumber > 50;
        }

        public void Dispose()
        {
            _disposed = true;
            Audio?.Dispose();
            Civ.Dispose();
            Control.Dispose();
        }
    }
}
