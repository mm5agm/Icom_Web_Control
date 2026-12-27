using System.Diagnostics;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using Microsoft.AspNetCore.SignalR;
using RadioWebControl.Core.Services.Cw;
using RadioWebControl.Core.Services.TxSafety;
using Icom_Web_Control.Hubs;
using Icom_Web_Control.Services.Civ;

namespace Icom_Web_Control.Services.Cw
{
    /// <summary>
    /// The key line for the dry run: it logs and does nothing else. It never
    /// opens a COM port and never touches DTR. It is the line at start-up,
    /// and what the service drops back to if the real port fails.
    /// </summary>
    public sealed class DryRunCwKeyLine : ICwKeyLine
    {
        private readonly ILogger _logger;
        public DryRunCwKeyLine(ILogger logger) => _logger = logger;
        public void SetKey(bool down) => _logger.LogDebug("CW keying (dry run): key {State}", down ? "down" : "up");
    }

    /// <summary>
    /// Plays a paddle keyer in the operator's browser on this PC: packets come
    /// in on RadioHub.CwKey, a <see cref="CwKeyingPlayer"/> holds them in its
    /// jitter buffer, and a dedicated thread plays each event at its moment.
    ///
    /// Ordinary timers are no use for this: a .NET timer on Windows fires on
    /// the 15.6 ms system tick, which is a quarter of a dit at 20 WPM. The
    /// thread sleeps 1 ms at a time with the system timer raised to 1 ms
    /// (timeBeginPeriod, only while it is running) and spins the last 2 ms.
    ///
    /// One browser owns the key at a time: the first to send, until it
    /// disconnects or goes quiet for <see cref="OwnerIdle"/> with the key up.
    /// Another browser sending meanwhile is told so and ignored.
    ///
    /// Reports (each element played, every safety let-go) go to the owning
    /// browser for its log, sent from a separate task so the timing thread
    /// never waits on the network.
    ///
    /// The key line starts as the dry run (<see cref="DryRunCwKeyLine"/>) at
    /// every start-up. The operator can switch it to DTR or RTS on a COM port
    /// from the page; the port is not saved (the page remembers DTR or RTS).
    /// The CI-V port keys by DTR only: RTS there is usually USB SEND (PTT). On an original IC-7300 that is the
    /// CI-V port itself (its one USB port), keyed through IWC's own open
    /// handle (<see cref="CivDtrCwKeyLine"/>); on an IC-7300MK2 it can be its
    /// second USB port (<see cref="SerialCwKeyLine"/>). If the port fails
    /// while keying, the key is let go and the line goes back to the dry run.
    ///
    /// The same as YWC's apart from the key lines: the player is in core.
    /// </summary>
    public sealed class CwKeyingService : IDisposable
    {
        public const string ReportMethod = "CwKeyReport";
        private static readonly TimeSpan OwnerIdle = TimeSpan.FromSeconds(5);
        private const double SpinMs = 2;

        private readonly IHubContext<RadioHub> _hub;
        private readonly ILogger<CwKeyingService> _logger;
        private readonly CwKeyingPlayer _player;
        private readonly object _lock = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly AutoResetEvent _wake = new(false);
        private readonly Channel<(string ConnectionId, CwKeyingReport Report)> _reports =
            Channel.CreateUnbounded<(string, CwKeyingReport)>(new UnboundedChannelOptions { SingleReader = true });
        private Thread? _thread;
        private volatile bool _stopping;
        private readonly ICivClient _civ;
        private readonly DryRunCwKeyLine _dryRun;
        private string? _owner;
        private double _ownerLastMs;
        // The real key line, when the operator has chosen one; null = dry run.
        private IPortCwKeyLine? _serial;
        // Set by the line when the port failed mid-keying; acted on after the player returns.
        private Exception? _lineFailed;

        private readonly RadioStateService? _radioState;
        private readonly ISettingsService? _settings;
        // Null in tests. Says no while another radio is connected.
        private readonly ConnectedRadios? _connected;
        // The model chosen in Settings, read when a key port is chosen.
        private volatile string? _chosenModel;

        public CwKeyingService(IHubContext<RadioHub> hub, ILogger<CwKeyingService> logger, ICivClient civ,
                               RadioStateService? radioState = null, ISettingsService? settings = null,
                               ConnectedRadios? connected = null)
        {
            _connected = connected;
            _hub = hub;
            _logger = logger;
            _civ = civ;
            _radioState = radioState;
            _settings = settings;
            _dryRun = new DryRunCwKeyLine(logger);
            _player = new CwKeyingPlayer(new SwitchLine(this));
            _player.Report += OnReport;
            _ = Task.Run(ForwardReportsAsync);
        }

        private double NowMs => _clock.Elapsed.TotalMilliseconds;

        /// <summary>
        /// The under-test model (RadioProfile.TransmitBlocked) the key would go to,
        /// or null when keying is allowed. The radio that answered decides; before
        /// one has, or if IWC didn't recognise it, the model chosen in Settings.
        /// </summary>
        private string? TransmitBlockedModel()
        {
            var answered = _radioState?.RadioModel;
            var model = RadioProfile.ForModel(answered) != null ? answered : _chosenModel;
            return RadioProfile.TransmitBlockedFor(model) ? model : null;
        }

        internal const string NoNetworkPaddle = "The paddle keys the radio through its USB lead, so it can't be used while IWC reaches the radio over the network. " +
            "To use it, connect the USB lead, then in Settings → Network → Radio Connection switch Full network operation off and choose USB only.";

        private string Mode => _serial is null ? "dry run" : $"{CwKeySignals.Name(_serial.Signal)} on {_serial.PortName}";

        /// <summary>The player's line: whichever is chosen. Called under _lock.</summary>
        private sealed class SwitchLine(CwKeyingService s) : ICwKeyLine
        {
            public void SetKey(bool down)
            {
                if (s._serial is null)
                {
                    s._dryRun.SetKey(down);
                    return;
                }
                if (down && s._connected?.RecentRefusal() is { } refused)
                {
                    s._lineFailed = new InvalidOperationException(refused);
                    s.CloseSerial();
                    return;
                }
                if (down && s._civ.NetworkAddress != null)
                {
                    // The key port is the radio's USB, so it would transmit although control is by network.
                    s._lineFailed = new InvalidOperationException(NoNetworkPaddle);
                    s.CloseSerial();
                    return;
                }
                if (down && s.TransmitBlockedModel() is { } blocked)
                {
                    // The radio changed to an under-test one after the port was chosen.
                    s._lineFailed = new InvalidOperationException($"{blocked} is under test, and IWC doesn't key it yet");
                    s.CloseSerial();
                    return;
                }
                try
                {
                    s._serial.SetKey(down);
                }
                catch (Exception ex)
                {
                    s._lineFailed = ex;
                    s.CloseSerial();
                }
            }
        }

        // Under _lock, after anything that may have keyed: a port that failed
        // is reported, and the player lets go and waits for the next key down.
        private void CheckLine(double now)
        {
            if (_lineFailed is not { } ex) return;
            _lineFailed = null;
            _logger.LogWarning(ex, "CW keying: the key port failed or keying was refused; back to the dry run.");
            _player.Abort($"keying stopped ({ex.Message}); back to the dry run", now);
        }

        private void CloseSerial()
        {
            var s = _serial;
            _serial = null;
            if (s is null) return;
            s.Dispose();
            _logger.LogInformation("CW keying: key port {Port} closed.", s.PortName);
        }

        /// <summary>For the page: the key line now, the CI-V port, and the COM ports to choose from.</summary>
        /// <summary>True while a real key line is chosen; false in the dry run.</summary>
        public bool Live { get { lock (_lock) return _serial != null; } }

        public object LineStatus()
        {
            var ports = SerialCwKeyLine.Ports();
            string? civ = _civ.PortName;
            lock (_lock)
            {
                return new
                {
                    bufferMs = _player.BufferMs,
                    keyPort = _serial?.PortName,
                    keySignal = _serial is null ? null : CwKeySignals.Name(_serial.Signal),
                    civPort = civ,
                    ports = ports.Select(p => new { name = p.Name, description = p.Description }),
                };
            }
        }

        /// <summary>
        /// Chooses the key line: a COM port to key by DTR or RTS ("DTR" when
        /// not given), or null for the dry run. Lets go of the key first.
        /// Returns null when done, or why not.
        /// </summary>
        public string? SetKeyPort(string? port, string? signal = null)
        {
            port = string.IsNullOrWhiteSpace(port) ? null : port.Trim();
            var sig = CwKeySignals.Parse(signal);
            lock (_lock)
            {
                if (string.Equals(port, _serial?.PortName, StringComparison.OrdinalIgnoreCase) && (port is null || sig == _serial!.Signal)) return null;
                // Before anything is let go or closed: the CI-V port never keys by RTS.
                if (sig == CwKeySignal.Rts && port is not null && string.Equals(port, _civ.PortName, StringComparison.OrdinalIgnoreCase))
                    return $"{port} is the CI-V port, which keys by DTR only: RTS there is usually USB SEND, which is PTT. Choose DTR, or the radio's second USB port.";
                if (_player.KeyDown) _player.Abort("the key line changed", NowMs);
                CloseSerial();
                if (port is null)
                {
                    _logger.LogInformation("CW keying: key line is the dry run.");
                    return null;
                }
                if (_civ.NetworkAddress != null)
                    return NoNetworkPaddle + " The dry run still works.";
                try { _chosenModel = _settings?.GetSettingsAsync().GetAwaiter().GetResult().RadioModel; }
                catch (Exception ex) { _logger.LogDebug(ex, "CW keying: settings not read."); }
                if (TransmitBlockedModel() is { } blocked)
                {
                    _logger.LogWarning("CW keying: key port refused, {Model} is under test.", blocked);
                    return $"The {blocked} is under test, and IWC doesn't transmit on it yet. The dry run still works.";
                }
                if (!OperatingSystem.IsWindows())
                    return "Keying by DTR or RTS isn't available on this system yet. The dry run still works.";
                if (!SerialPort.GetPortNames().Contains(port, StringComparer.OrdinalIgnoreCase))
                    return $"{port} is not on this PC.";
                try
                {
                    // The CI-V port is already open in IWC, and Windows lets
                    // only one program open a port: key through IWC's handle.
                    _serial = string.Equals(port, _civ.PortName, StringComparison.OrdinalIgnoreCase)
                        ? new CivDtrCwKeyLine(_civ, port)
                        : new SerialCwKeyLine(port, sig);
                }
                catch (UnauthorizedAccessException)
                {
                    return $"{port} is in use by another program (WSJT-X or a logger using it for PTT?). Close that, or choose another port.";
                }
                catch (Exception ex)
                {
                    return $"{port} could not be opened: {ex.Message}";
                }
                _logger.LogWarning("CW keying: keying the radio by {Signal} on {Port}{Civ}.", CwKeySignals.Name(sig), port,
                    _serial is CivDtrCwKeyLine ? " (the CI-V port)" : "");
                return null;
            }
        }

        /// <summary>A packet from a browser's keyer (RadioHub.CwKey).</summary>
        public void Receive(string connectionId, CwKeyPacket packet)
        {
            lock (_lock)
            {
                double now = NowMs;
                if (_owner is not null && _owner != connectionId)
                {
                    bool ownerGone = !_player.KeyDown && now - _ownerLastMs > OwnerIdle.TotalMilliseconds;
                    if (!ownerGone)
                    {
                        if (packet.Events.Count > 0)
                            _reports.Writer.TryWrite((connectionId, new CwKeyingReport("busy", "Another browser has the key", now)));
                        return;
                    }
                }
                if (_owner != connectionId)
                {
                    _player.Reset(now);
                    _owner = connectionId;
                    _logger.LogInformation("CW keying ({Mode}): browser {ConnectionId} has the key.", Mode, connectionId);
                }
                _ownerLastMs = now;
                _player.Receive(packet, now);
                CheckLine(now);
                EnsureThread();
            }
            _wake.Set();
        }

        /// <summary>A browser connection closed: if it had the key, let go.</summary>
        public void Disconnected(string connectionId)
        {
            lock (_lock)
            {
                if (_owner != connectionId) return;
                _player.Abort("the browser disconnected", NowMs);
                _owner = null;
            }
            _wake.Set();
        }

        private void OnReport(CwKeyingReport r)
        {
            // Called under _lock, from Receive or the timing thread.
            if (r.Kind == "safety") _logger.LogWarning("CW keying ({Mode}): {Text}", Mode, r.Text);
            else _logger.LogDebug("CW keying ({Mode}): {Text} (late {Late:0.0} ms)", Mode, r.Text, r.LateMs);
            if (_owner is not null) _reports.Writer.TryWrite((_owner, r));
        }

        private async Task ForwardReportsAsync()
        {
            await foreach (var (id, r) in _reports.Reader.ReadAllAsync())
            {
                try
                {
                    await _hub.Clients.Client(id).SendAsync(ReportMethod,
                        new { kind = r.Kind, text = r.Text, atMs = r.AtMs, lateMs = r.LateMs, playedMs = r.PlayedMs, sentMs = r.SentMs, bufferLeftMs = r.BufferLeftMs });
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "CW keying: report to {ConnectionId} not sent.", id);
                }
            }
        }

        private void EnsureThread()
        {
            if (_thread is not null) return;
            _thread = new Thread(Run) { IsBackground = true, Name = "CW keying", Priority = ThreadPriority.Highest };
            _thread.Start();
        }

        private void Run()
        {
            bool raised = OperatingSystem.IsWindows() && TimeBeginPeriod(1) == 0;
            try
            {
                while (!_stopping)
                {
                    double? due;
                    lock (_lock)
                    {
                        double now = NowMs;
                        _player.Tick(now);
                        CheckLine(now);
                        due = _player.NextDueMs;
                    }
                    if (due is null)
                    {
                        _wake.WaitOne(250);
                        continue;
                    }
                    double wait = due.Value - NowMs;
                    if (wait > SpinMs)
                        _wake.WaitOne(TimeSpan.FromMilliseconds(Math.Min(wait - SpinMs, 250)));
                    else
                        while (NowMs < due.Value && !_stopping) Thread.SpinWait(20);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CW keying thread failed.");
                lock (_lock)
                {
                    _player.Abort("the keying thread failed", NowMs);
                    CloseSerial();
                }
            }
            finally
            {
                if (raised) TimeEndPeriod(1);
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _player.Abort("IWC is shutting down", NowMs);
                CloseSerial();
            }
            _stopping = true;
            _wake.Set();
            _thread?.Join(500);
            _reports.Writer.TryComplete();
        }

        [DllImport("winmm.dll", EntryPoint = "timeBeginPeriod")]
        private static extern uint TimeBeginPeriod(uint ms);

        [DllImport("winmm.dll", EntryPoint = "timeEndPeriod")]
        private static extern uint TimeEndPeriod(uint ms);
    }
}
