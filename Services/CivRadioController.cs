using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Icom_Web_Control.Hubs;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;
using RadioWebControl.Core.Services.Spectrum;
using RadioWebControl.Core.Services.TxSafety;

namespace Icom_Web_Control.Services
{
    /// <summary>
    /// Phase 2 — the first real radio link. This is the single class below the
    /// <see cref="IRadioController"/> seam that emits CI-V, replacing the Phase 1
    /// <see cref="StubRadioController"/>. It proves the whole spine end-to-end:
    /// real IC-7300 MkII → CI-V transport → <see cref="RadioStateService"/> →
    /// SignalR → the web page's VFO-A display.
    ///
    /// Scope is deliberately narrow (see docs/design/iwc-clone-split-plan.md,
    /// Phase 2): connect, learn the radio's address/ID (command 19 00, never
    /// hard-coded), and poll operating frequency (command 03). Mode, S-meter,
    /// PTT and the rest arrive one command per commit in Phase 3. The unimplemented
    /// seam members return safe values so nothing above the seam throws.
    ///
    /// Like the stub, it does NOT set <see cref="RadioStateService.IsInitialized"/>:
    /// broadcasting live values to the UI is the goal, but persisting a 4 Hz
    /// frequency stream to radio_state.json is needless disk churn this early.
    /// Persistence is turned on in a later phase alongside the full read-back.
    /// </summary>
    public sealed class CivRadioController : BackgroundService, IRadioController
    {
        private const int PollIntervalMs = 150;      // ~6–7 Hz — snappy meters/dial
        // When the scope is streaming, the CI-V bus (19200 baud ≈ 1920 B/s) is
        // near-saturated by the ~550-byte sweeps; a solicited read that lands
        // mid-sweep makes the radio skip a scope segment, and the assembler then
        // discards the whole sweep — the "once-a-second" spectrum stutter. Pacing
        // the poll loop slower while the scope runs hands that bus time back to
        // the scope. Every read still happens; the S-meter just drops to ~3.5 Hz,
        // imperceptible on a gauge, and the dial/meters stay responsive.
        private const int ScopePollIntervalMs = 280; // ~3–4 Hz while scope streams
        private const int ModePollEveryNLoops = 3;    // mode changes rarely; ~2 Hz is plenty
        private const int SplitPollEveryNLoops = 4;    // split rarely toggles; ~1.5 Hz is plenty
        private const int ReconnectDelayMs = 3000;
        private const int MaxConsecutiveReadMisses = 5;
        private const int PeekWindowMs = 450;          // scope-borrow window per cross-band peek (~1 sweep)

        private readonly RadioStateService _state;
        private readonly ICivClient _bus;
        private readonly RadioFinder _finder;

        // True while FindRadioAsync has the serial ports: the reconnect loop
        // must not open the configured port under the probe, or one of them
        // reads "in use" and the answer is wrong either way.
        private volatile bool _findInProgress;

        // The poll loop's heartbeat, for the watchdog in ExecuteAsync: when the
        // loop last started a step, and which step. IWC #128 / D#51: the loop
        // stopped after dropping the link and nothing in the log said where.
        private long _loopBeatMs = Environment.TickCount64;
        private volatile string _loopStage = "starting";
        private const int LoopStallWarnMs = 20000;
        // Keeps the watchdog's lines for the Diagnostics page (IWC D#51).
        private readonly StarvationMonitor? _load;

        // PowerOnAtStart is tried once per run, the first time the port opens:
        // after that a radio that stops answering was switched off on purpose.
        private bool _startPowerOnTried;
        private const int StartPowerOnWaitMs = 8000;   // the radio's boot, with margin

        // PowerOffAtExit or TxInhibitAtExit is sent the moment the host starts stopping: by the time
        // StopAsync runs, the other services have used up the 2 s shutdown cap.
        private Task? _exitRadio;
        private volatile bool _exiting;
        private readonly ISettingsService _settings;
        private readonly IHubContext<RadioHub> _hubContext;
        private readonly ILogger<CivRadioController> _logger;

        // The radio's CI-V address. Starts at the IC-7300 MkII default and is
        // replaced with whatever actually answers (reply From byte) on connect.
        private byte _radioAddress = CivProtocol.DefaultRadioAddress;
        private bool _radioAddressLearned;   // a radio has answered in this run
        private int _noAnswerCount; // connects in a row with no answer; see ConnectAsync

        // Spectrum scope (block 6): reassembles the unsolicited 27 00 waveform
        // stream and counts broadcasts so we can re-assert "streaming" as a
        // heartbeat for clients that load after the stream is already flowing.
        private readonly CivScopeAssembler _scope = new();
        private int _scopeBroadcasts;

        // Averages the first few seconds of scope trace and logs the numbers
        // once, so the shape of the trace and the level of the centre bin are
        // on record. The panel's Low/High/Gain sliders make the display itself
        // useless as evidence. See ScopeProbe.cs.
        private readonly ScopeProbe _scopeProbe = new();

        // Refine: each sweep averaged with the last few before any page draws
        // it, so the floor settles and weak signals stand out (ScopeRefine has
        // the steps and the measurements). Both refiners are used only on the
        // serial reader thread. The primary one sees the sweeps centred on the
        // operating VFO, refined before the watch panel's crop is cut from
        // them; a cross-band peek is another band, so it has its own. The step
        // is read from settings on the slow poll, like the pseudo-dual flags.
        // The scope probe and anything else that measures see the raw sweep.
        private readonly SpectrumRefiner _refinePrimary = new(ScopeRefine.WeightFor(ScopeRefine.DefaultLevel));
        private readonly SpectrumRefiner _refinePeek = new(ScopeRefine.WeightFor(ScopeRefine.DefaultLevel));
        private volatile int _refineLevel = ScopeRefine.DefaultLevel;

        // TickCount64 of the last completed sweep, written on the serial-reader
        // thread and read by the poll loop to decide whether the scope is live.
        // While it is, the loop paces itself with ScopePollIntervalMs so solicited
        // reads stop crowding the scope frames off the bus. long writes are atomic
        // on this x64-only build; Volatile keeps the reader-thread store visible.
        private long _lastSweepTicks;

        // Diagnostics: log the scope frame-drop rate periodically while streaming
        // so bus-contention stutter is a measured number. Snapshots of the
        // assembler counters at the last log, plus when that log last fired.
        private long _lastScopeLogTicks;
        private long _lastLoggedSweeps;
        private long _lastLoggedDiscards;

        // Measured sweep delivery rate, surfaced on Diagnostics and About. Counted
        // over a rolling window rather than derived from the poll interval, because
        // the interval is what we *ask* for and the rate is what the radio and the
        // cable actually deliver — the whole point of showing it is that the two
        // differ. Window is long enough to smooth the per-sweep jitter (measured at
        // sd 3.4 ms over LAN) and short enough to react when the operator changes
        // span or transport. Only the serial reader thread writes the two window
        // fields, so they need no interlocking; _sweepsPerSecond is read from
        // request threads and is exchanged atomically.
        private const int ScopeRateWindowMs = 3000;
        private const double ScopeRateStaleSeconds = 2.0;
        private long _rateWindowStartTicks;
        private long _rateWindowSweeps;
        private double _sweepsPerSecond;

        // Pseudo-dual receiver (Phase 5, same-band). Cached copy of the setting,
        // refreshed on a slow poll phase so the serial-reader thread (which raises
        // OnUnsolicitedFrame) never has to await the settings store. When on, the
        // single Center-mode sweep — which is wide enough to include a nearby watch
        // VFO — is cropped around the watch VFO and re-broadcast as the other panel.
        // _watchInRange tracks whether the watch VFO currently falls inside the
        // sweep so we only emit an "out of range" status on transitions.
        private volatile bool _pseudoDual;
        private volatile bool _watchInRange = true;

        // Cross-band peek supervisor (Phase 5, optional additive layer). When the
        // two VFOs are on different bands the same-band crop can't reach the watch
        // VFO, so — if the operator opts in — the poll loop periodically borrows the
        // receiver: it selects the watch VFO for one Center sweep (tagged to the
        // watch panel via _peekWatchId), then hands it straight back. Costs a brief
        // audio dip on the listen VFO, so it's off by default and rate-limited.
        // _crossBandPeek / _peekIntervalMs are cached copies of the settings,
        // refreshed on the same slow poll phase as _pseudoDual. _peekWatchId is
        // non-null only while a borrow is in flight (read by the reader thread).
        private volatile bool _crossBandPeek;
        private volatile int _peekIntervalMs = 15000;
        private volatile string? _peekWatchId;
        private long _peekLastTicks;
        private volatile bool _peekHeldForPanel; // written on the poll thread, read on the reader thread

        // While the peek has the receiver on the watch VFO, every command that
        // addresses "the displayed VFO" (05 frequency, 06 mode, 07 select, the
        // per-mode filter and RX controls — nearly all of them) would land on
        // the wrong VFO. It happened: a voice "band up" arrived during a borrow,
        // the radio ACKed 05 into VFO B, the peek restored VFO A untouched, and
        // the operator was told "successful" with the band unchanged. The peek
        // holds this gate for the whole borrow and every other transaction
        // waits behind it (at most ~PeekWindowMs plus two selects). The peek's
        // own selects go straight to the bus, so they must never take the gate.
        private readonly SemaphoreSlim _peekGate = new(1, 1);

        // The other VFO's IF width. 1A 03 reads only the operating VFO, so the
        // watch VFO's width is learned three ways: read during each cross-band
        // peek while the receiver is on it; looked up by its mode and FIL slot
        // (26 01 reads both without switching), since a mode's FIL slot holds
        // one width whichever VFO uses it; and, failing both, one short borrow
        // when X-Watch is on (MaybeBorrowWatchWidthAsync). Keyed by the 26
        // reply's mode, data and filter bytes. Indexed by VfoIndex:
        // _modeFilSeen is each VFO's mode/FIL at its last read, _widthKnownFor
        // the mode/FIL its shown width belongs to.
        private readonly Dictionary<(byte mode, byte data, byte fil), int> _widthByModeFil = new();
        private readonly (byte mode, byte data, byte fil)?[] _modeFilSeen = new (byte, byte, byte)?[2];
        private readonly (byte mode, byte data, byte fil)?[] _widthKnownFor = new (byte, byte, byte)?[2];
        private long _watchBorrowAfterTicks;
        private const int WatchBorrowRetryMs = 30000;   // a borrow that read nothing waits this long before dipping the audio again

        // Watch-panel span (Phase 5). The single scope has one span, so the watch
        // panel is a crop of that sweep; "ZoomIn" mode lets the operator narrow the
        // crop around the watch VFO in software without touching the physical scope.
        // _watchZoomIn caches whether that mode is active (refreshed with the other
        // pseudo-dual settings); _watchCropHalfHz is the requested crop ± half-width
        // (0 = auto/widest). When not in ZoomIn mode the crop reverts to auto.
        private volatile bool _watchZoomIn = true;
        private volatile int _watchCropHalfHz;

        // When the operator manually selects Fixed mode via the panel's
        // Centre/Fixed button or scope-mode badge, remember it so a reconnect's
        // EnableScopeAsync doesn't yank the scope back to Center under them.
        // Selecting Center again clears it. Mirrored to settings
        // (ScopeFixedMode) so the choice also survives a restart — in-memory
        // only, IWC forced Center again at every launch (GitHub #2).
        private volatile bool _operatorFixedMode;

        // When the operator turns the scope off (via the panel toggle), remember it
        // so a reconnect's EnableScopeAsync leaves it off rather than switching it
        // back on. Turning it on again clears it.
        private volatile bool _operatorScopeOff;

        // Set when the radio refuses "scope waveform output" (27 11). The original
        // IC-7300 — not the MkII — only accepts that command when its CI-V USB Port
        // is "Unlink from [REMOTE]" *and* its CI-V USB Baud Rate is 115200; below
        // that it answers NG and never streams a single 27 00 sweep. Until this was
        // surfaced, the refusal produced one log line and the panel sat on
        // "Waiting for the radio's band scope…" for ever with nothing to act on
        // (GitHub #2). Null means "not refused"; otherwise it is the operator-facing
        // explanation sent alongside the "blocked" status.
        private volatile string? _scopeOutputBlocked;

        // The original IC-7300's CI-V USB Port, read at connect (1A 05 00 74):
        // CivProtocol.CivUsbPortLink / CivUsbPortUnlink, or -1 when not read
        // (another model, or no answer). Lets a refused scope name the cause.
        private volatile int _usbPortSetting = -1;

        // Set by RequestScopeStatusAnnounce (a browser just connected) and cleared
        // by the next sweep, which announces regardless of where the periodic
        // counter happens to be. int rather than bool so Interlocked can
        // read-and-clear it in one step — the sweep handler and the hub run on
        // different threads.
        private int _announceScopeStatus;

        // Scope-status heartbeat (GitHub #1). "SdrStatus" used to be emitted only
        // from the sweep-assembly path, so a radio whose scope never streams — off,
        // or not pushing 27 00 at all — sent no status ever, and the frontend keeps
        // its panel hidden until one arrives. Since the Scope on/off switch lives
        // inside that hidden card, the operator was left with a blank page and no
        // way back. These drive a watchdog that announces the true state whether or
        // not sweeps are flowing. TickCount64 of the last such announce.
        private long _lastScopeAnnounceTicks;
        private const int ScopeStaleMs = 2000;          // no sweep this long ⇒ not streaming
        private const int ScopeAnnounceEveryMs = 5000;  // watchdog re-announce cadence

        // Scope waveform-output watchdog. The radio can stop sending 27 00 while
        // the app still believes the scope is on: it was streaming, the port is
        // open, nothing was switched off, and then the sweeps simply stop.
        //
        // The everyday cause is now known, confirmed on a MkII on 2026-09-24
        // over four deliberate tries: **the radio stops waveform output while
        // its own SET menu is open on the front panel**, and resumes a moment
        // after it closes (it closes itself after a few idle seconds). That is
        // benign, and it matters here only because the RTTY tuner's
        // follow-the-radio feature invites the operator into that menu. A nudge
        // sent while the menu is up achieves nothing — the radio acknowledges it
        // and goes on sending nothing — which is why the first two nudges of a
        // run are ordinary events rather than warnings.
        //
        // What is not benign, and is what this exists for, is that twice the
        // same day the stream did *not* come back: sweeps stopped and stayed
        // stopped for six minutes with enabled true and zero discards, until
        // 27 10 01 / 27 11 01 sent by hand restored it instantly. Why that
        // sticks sometimes and not others is still unknown. Before this there
        // was no way back short of the operator finding the Scope switch and
        // toggling it.
        //
        // Only ever after a sweep has been seen this run. A scope that has never
        // streamed is the different fault of GitHub #2 / #47 — a refusal, or a
        // band with no scope — and re-sending the same two commands every few
        // seconds would bury that in the log rather than fix it.
        private long _lastScopeReassertTicks;
        private long _scopeReasserts;
        private int _reassertsSinceSweep;
        private const int ScopeSilentBeforeReassertMs = 8000;   // silence this long ⇒ nudge it
        private const int ScopeReassertEveryMs = 15000;         // and no more often than this
        private const int ScopeReassertAttempts = 3;            // and give up after this many

        /// <inheritdoc />
        public void RequestScopeStatusAnnounce()
        {
            Interlocked.Exchange(ref _announceScopeStatus, 1);
            // If nothing is streaming there is no next sweep to carry that request,
            // so answer the joining client immediately as well.
            AnnounceScopeStatus();
        }

        /// <summary>
        /// Broadcast the scope's current status without waiting for a sweep, so a
        /// panel that will never receive one still learns why. No-op while sweeps
        /// are arriving — that path owns "streaming"/"outofrange" and knows about
        /// the watch panel — unless <paramref name="force"/> says the state just
        /// changed under it (scope switched off).
        /// </summary>
        private void AnnounceScopeStatus(bool force = false)
        {
            if (!force && Environment.TickCount64 - Volatile.Read(ref _lastSweepTicks) < ScopeStaleMs)
                return;

            // Order matters. A refusal only means anything while the operator wants
            // the scope on and the port is open, so it sits below both of those.
            var blocked = _scopeOutputBlocked;
            string status = !_bus.IsOpen      ? "disconnected"
                          : !HasScope         ? "noscope"
                          : _operatorScopeOff ? "unconfigured"
                          : blocked != null   ? "blocked"
                                              : "connecting";

            Volatile.Write(ref _lastScopeAnnounceTicks, Environment.TickCount64);
            // SdrError first: the panel paints its overlay synchronously inside
            // setStatus, so a detail arriving afterwards would miss the first draw.
            if (status == "blocked")
                SendHub("SdrError", new { sdrId = "A", detail = blocked });
            SendHub("SdrStatus", new { sdrId = "A", status });
            if (_pseudoDual)
            {
                if (status == "blocked")
                    SendHub("SdrError", new { sdrId = "B", detail = blocked });
                SendHub("SdrStatus", new { sdrId = "B", status });
            }
        }

        /// <summary>
        /// Re-assert scope on + waveform output when the radio has gone quiet
        /// under us. See <see cref="_lastScopeReassertTicks"/> for why.
        /// </summary>
        private async Task MaybeReassertScopeOutputAsync(CancellationToken ct)
        {
            if (_operatorScopeOff || !_bus.IsOpen || _scopeOutputBlocked != null)
                return;
            // Not while transmitting — the radio has its own reasons to stop the
            // trace there, and a SET write mid-transmission is worth avoiding.
            if (_state.IsTransmitting)
                return;

            long now = Environment.TickCount64;
            long lastSweep = Volatile.Read(ref _lastSweepTicks);
            if (lastSweep == 0)                                      // never streamed: not ours
                return;
            if (now - lastSweep < ScopeSilentBeforeReassertMs)
                return;
            if (now - Volatile.Read(ref _lastScopeReassertTicks) < ScopeReassertEveryMs)
                return;
            // Three tries, then leave it alone until a sweep proves the stream
            // is back. Some silences are not a stuck stream and never will be:
            // a band the scope will not run on answers every nudge politely and
            // goes on sending nothing (GitHub #47). Nudging that for ever would
            // put a CI-V write on the bus every fifteen seconds and bury the
            // real diagnosis in the log.
            if (Volatile.Read(ref _reassertsSinceSweep) >= ScopeReassertAttempts)
                return;

            Volatile.Write(ref _lastScopeReassertTicks, now);
            long n = Interlocked.Increment(ref _scopeReasserts);
            int sinceSweep = Interlocked.Increment(ref _reassertsSinceSweep);

            // The first nudge of a silence is routine — an open SET menu looks
            // exactly like this and is over in seconds. Only a silence that
            // survives being nudged is worth a warning.
            const string Message =
                "[CivRadioController] No scope sweep for {Age:F1}s with the scope on — re-asserting 27 10/27 11 (nudge #{Count}, {Since} since the last sweep)";
            if (sinceSweep <= 1)
                _logger.LogInformation(Message, (now - lastSweep) / 1000.0, n, sinceSweep);
            else
                _logger.LogWarning(Message, (now - lastSweep) / 1000.0, n, sinceSweep);

            await SendScopeSetAsync(CivProtocol.SubScopeOnOff, 0x01, "scope on (watchdog)", ct);
            await NoteScopeOutputResultAsync(
                await SendScopeSetAsync(CivProtocol.SubScopeOutput, 0x01, "scope waveform output (watchdog)", ct), ct);
        }

        /// <inheritdoc />
        public ScopeDiagnostics GetScopeDiagnostics()
        {
            long last = Volatile.Read(ref _lastSweepTicks);
            double? age = last == 0 ? null : (Environment.TickCount64 - last) / 1000.0;

            // Report the rate only while sweeps are actually arriving. The last
            // completed window's figure would otherwise sit on screen unchanged
            // after the scope was switched off, reading as a live measurement.
            double rate = Interlocked.CompareExchange(ref _sweepsPerSecond, 0, 0);
            double? measured = (age is <= ScopeRateStaleSeconds && rate > 0) ? rate : null;

            return new ScopeDiagnostics(
                Enabled: HasScope && !_operatorScopeOff,
                SweepsCompleted: _scope.SweepsCompleted,
                SweepsDiscarded: _scope.SweepsDiscarded,
                SecondsSinceLastSweep: age,
                SweepsPerSecond: measured,
                // Only meaningful while the operator wants the scope on, matching
                // the precedence in AnnounceScopeStatus — a stale refusal from
                // before they switched it off would otherwise outrank "off".
                BlockedReason: _operatorScopeOff ? null : _scopeOutputBlocked,
                NoScope: !HasScope);
        }

        public CivRadioController(
            RadioStateService state,
            ICivClient bus,
            ISettingsService settings,
            IHubContext<RadioHub> hubContext,
            RadioFinder finder,
            ILogger<CivRadioController> logger,
            IHostApplicationLifetime? lifetime = null,
            StarvationMonitor? load = null,
            ConnectedRadios? connected = null)
        {
            _connected = connected;
            _load = load;
            _state = state;
            ChangeWatch = new RadioChangeWatch(logger);
            _netTransmit = new NetworkTransmitGuard(bus, () => ModelId, async () => (await settings.GetSettingsAsync()).NetworkTransmit, logger,
                () => _state.VoxOn = false);
            _bus = new CivFrameGuard(_netTransmit, () => ModelId, logger, () => _chosenModel, ChangeWatch.NoteSent,
                () => _connected?.Refusal());
            _settings = settings;
            _hubContext = hubContext;
            _finder = finder;
            _logger = logger;

            lifetime?.ApplicationStopping.Register(() => _exitRadio = Task.Run(LeaveRadioAtExitAsync));

            // The radio pushes 27 00 scope frames unsolicited (they never match a
            // pending transaction), so they arrive here rather than through the
            // request/reply path.
            _bus.UnsolicitedFrame += OnUnsolicitedFrame;
            _state.PropertyChanged += OnRadioStateChanged;
        }

        private readonly NetworkTransmitGuard _netTransmit;

        /// <summary>Logs transmit, split and TX VFO changes, and whether IWC caused them (YWC #666).</summary>
        internal RadioChangeWatch ChangeWatch { get; }

        private void OnRadioStateChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (!_bus.IsOpen) return;
            switch (e.PropertyName)
            {
                case nameof(RadioStateService.IsTransmitting): ChangeWatch.OnTransmitChanged(_state.IsTransmitting); break;
                case nameof(RadioStateService.SplitMode): ChangeWatch.OnSplitChanged(_state.SplitMode != 0); break;
                case nameof(RadioStateService.TxVfo): ChangeWatch.OnTxVfoChanged(_state.TxVfo); break;
            }
        }

        public bool IsConnected => _bus.IsOpen;
        public string? ModelId { get; private set; }

        // The model chosen in Settings, for the frame guard's transmit block: an
        // under-test radio whose CI-V address was changed isn't recognised from
        // its ID, so the choice in Settings is honoured as well.
        private volatile string? _chosenModel;

        /// <summary>
        /// Off Windows, opening a serial port may raise DTR and RTS, and a radio set
        /// to use them transmits. So no port opens until the operator has confirmed
        /// the radio's items are OFF, and each connect checks. Windows opens with both
        /// lines low. A property so tests can run this on any system.
        /// </summary>
        internal bool CheckUsbLines { get; set; } = !OperatingSystem.IsWindows();

        /// <summary>
        /// How long to listen, once the port opens, for scope data left flowing by
        /// an earlier session (see <see cref="StopLeftoverScopeStreamAsync"/>). Zero
        /// skips the check; the tests set it so a connect doesn't wait.
        /// </summary>
        internal int LeftoverScopeListenMs { get; set; } = 300;

        // TickCount64 of the last 27 00 frame of any kind, and who sent it. Unlike
        // _lastSweepTicks this counts part-sweeps too, so a stream the assembler
        // can't make sense of yet (address unknown, mid-sweep) is still seen.
        private long _lastScopeFrameTicks;
        private volatile byte _lastScopeFrameFrom;

        /// <summary>The byte for attenuator on. "20" stays the app's own word for on, whatever the size.</summary>
        private byte AttenuatorOnCode => RadioProfile.ForModel(ModelId)?.AttenuatorOn ?? CivProtocol.AttOn20dB;

        /// <summary>False once a radio with no spectrum scope has identified itself. Nothing scope-related is sent to it.</summary>
        private bool HasScope => RadioProfile.ForModel(ModelId)?.HasScope ?? true;

        // -- IRadioController ---------------------------------------------------

        // The operator's Disconnect. The poll loop opens a closed port again by
        // itself, so without this Disconnect lasted no time at all and the port
        // was never free for another program (Toine's Connect key, IWC D#318).
        private volatile bool _keptOff;

        // One connect or disconnect at a time: the poll loop's own and the operator's.
        private readonly SemaphoreSlim _linkGate = new(1, 1);

        /// <summary>The operator's connect (or a settings change): ends a Disconnect.</summary>
        public async Task<bool> ConnectAsync(CancellationToken cancellationToken = default)
        {
            _keptOff = false;
            await _linkGate.WaitAsync(cancellationToken);
            try { return await OpenLinkAsync(cancellationToken); }
            finally { _linkGate.Release(); }
        }

        /// <summary>The poll loop's connect: not after a Disconnect, nor over a port the operator has just opened (null: look again).</summary>
        private async Task<bool?> ReconnectAsync(CancellationToken cancellationToken)
        {
            await _linkGate.WaitAsync(cancellationToken);
            try { return _keptOff || _bus.IsOpen ? null : await OpenLinkAsync(cancellationToken); }
            finally { _linkGate.Release(); }
        }

        private async Task<bool> OpenLinkAsync(CancellationToken cancellationToken)
        {
            var settings = await _settings.GetSettingsAsync();
            _chosenModel = settings.RadioModel;
            await _bus.ChooseLinkAsync();
            var lan = _bus.NetworkAddress;
            var port = lan ?? settings.SerialPort;
            var baud = settings.BaudRate;
            // The USB lines can't key a radio IWC reaches over the network.
            bool checkUsbLines = CheckUsbLines && lan == null;

            // No port chosen yet — a fresh install (the default is blank so a
            // new user is told to choose, rather than handed the port the app
            // was developed on; issue #43). If the PC has exactly one serial
            // port there is nothing to choose, so take it and save it; with
            // none or several, say what is there and where to pick.
            if (string.IsNullOrWhiteSpace(port))
            {
                var present = System.IO.Ports.SerialPort.GetPortNames();
                // Off Windows a lone port may be the console or some other device,
                // so it has to be chosen by hand.
                if (present.Length == 1 && OperatingSystem.IsWindows())
                {
                    port = present[0];
                    settings.SerialPort = port;
                    await _settings.SaveSettingsAsync(settings);
                    _logger.LogInformation("[CivRadioController] No serial port configured and {Port} is the only one present — using and saving it", port);
                }
                else
                {
                    var list = present.Length > 0
                        ? string.Join(", ", present.OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                        : "none";
                    _state.ConnectionStatusText =
                        $"No serial port has been chosen yet. Ports available now: {list}. " +
                        (OperatingSystem.IsWindows()
                            ? "Open Settings → Radio & CAT and press Find my radio, or choose the port from the list."
                            : "Open Settings → Radio & CAT and choose the port from the list.");
                    return false;
                }
            }

            if (checkUsbLines && settings.UsbLinesOffConfirmedFor != settings.UsbLinesKey())
            {
                // Also lets go of a port the operator has just moved away from.
                await _bus.CloseAsync();
                _state.ConnectionStatusText =
                    $"IWC hasn't opened {port}. Opening it could make the radio transmit unless its USB lines are switched off. " +
                    "Open Settings → Radio & CAT and confirm.";
                return false;
            }

            if (lan != null) _logger.LogInformation("[CivRadioController] Connecting to {Host} over the network…", lan);
            else _logger.LogInformation("[CivRadioController] Connecting to {Port} @ {Baud} 8N1…", port, baud);
            if (!await _bus.OpenAsync(port, baud))
            {
                if (_bus.LastOpenProblem is { } problem)
                {
                    _state.ConnectionStatusText = problem;
                    return false;
                }

                _state.ConnectionStatusText = WhyPortDidNotOpen(port);
                return false;
            }

            // A port that opens is NOT proof the radio is usable: over USB the
            // COM port can stay enumerated while the radio is off, and the
            // IC-7300's CI-V circuit still answers 19 00 in soft-off/standby
            // (display dark). So neither "port open" nor "ID answered" means the
            // radio is operational. Gate the connection on the operating-frequency
            // read (03) — the same liveness signal the poll loop uses to hold the
            // link — so a powered-off radio reads as disconnected (steady red)
            // instead of flashing the power button green↔red as each reconnect
            // flags "connected" only to drop on the very next read miss.
            // Before asking anything: a radio still streaming scope data from an
            // earlier session can drop most of what we send (IWC #128).
            await StopLeftoverScopeStreamAsync(cancellationToken);

            await IdentifyAsync(cancellationToken); // learn address/model if it answers; best-effort
            bool firstOpen = !_startPowerOnTried;
            _startPowerOnTried = true;
            if (await ReadOperatingFrequencyAsync(cancellationToken) < 0
                // Not off Windows: the radio would come up with the lines already raised,
                // and a container restarting on its own could be doing it with nobody there.
                && !(firstOpen && settings.PowerOnAtStart && !checkUsbLines && await PowerOnAtStartAsync(cancellationToken)))
            {
                // Say what came back, on the first miss and about once a minute after,
                // so a radio left off doesn't fill the log. Before this the log showed
                // only "Connecting…" lines and nothing about why (IWC #128).
                if (_noAnswerCount++ % 15 == 0)
                    _logger.LogWarning("[CivRadioController] No answer on {Port} at {Baud} to a frequency read at CI-V address " +
                                       "{Addr:X2} (model {Model}). Bytes received: {Bytes}",
                        port, baud, _radioAddress, ModelId, _bus.RecentReceivedHex());
                await _bus.CloseAsync();
                _state.ConnectionStatusText = ConnectFailureText.RadioNotAnswering(port);
                return false;
            }

            if (checkUsbLines)
            {
                var problem = await FindUsbLineProblemAsync(cancellationToken);
                if (problem != null)
                {
                    // Closing drops the lines, so this comes before anything else. The
                    // confirmation goes too, or the retry would raise them every few seconds.
                    await _bus.CloseAsync();
                    settings.UsbLinesOffConfirmedFor = "";
                    await _settings.SaveSettingsAsync(settings);
                    _logger.LogWarning("[CivRadioController] Closed {Port}: {Problem}", port, problem);
                    _state.ConnectionStatusText =
                        $"IWC closed {port}: {problem} Fix that, then confirm again in Settings → Radio & CAT.";
                    return false;
                }
            }

            if (lan != null)
            {
                // The link went down with the radio keyed by IWC, and an IC-7300MK2 goes on
                // transmitting then. The poll loop's first step sends PTT off.
                if (Volatile.Read(ref _pttCommanded) == 1) _rxReleasePending = true;
                await _netTransmit.RefreshAsync(_radioAddress, cancellationToken);
            }

            // Link is genuinely up — clear any earlier problem banner.
            _state.ConnectionStatusText = "";
            _noAnswerCount = 0;
            await ClearTxInhibitAsync(settings, cancellationToken);

            // A radio with a Sub band (IC-9700): IWC drives Main, so select it,
            // so the frequency and mode commands and the scope are all Main's.
            if (RadioProfile.ForModel(ModelId)?.HasSubBand == true)
                await SelectMainBandAsync(cancellationToken);

            // Seed the RX controls so every slider/dropdown shows the radio's
            // real position on first paint rather than a default. All are
            // receiver-wide, so both panels mirror the one value. Best-effort —
            // a miss just leaves the existing default.
            await SeedRxControlsAsync(cancellationToken);

            // Before the scope is turned on, so a refusal can name the cause.
            await ReadUsbPortSettingAsync(settings, cancellationToken);

            // Turn on the CI-V spectrum scope and its waveform-to-controller
            // stream so the radio starts pushing 27 00 frames we reassemble into
            // the web spectrum. Best-effort — a miss just means no scope trace.
            await EnableScopeAsync(cancellationToken);

            // Tell the browser where the scope stands *now*. Sweeps may never come
            // (scope off, or a radio that doesn't push 27 00), and until this the
            // panel — and the Scope switch inside it — stayed hidden. GitHub #1.
            AnnounceScopeStatus();

            return true;
        }

        /// <summary>
        /// Why this radio must not stay connected off Windows, or null if it may. Only
        /// a clear answer passes: a reply that doesn't come counts against. These only
        /// read; IWC never changes the items itself.
        /// </summary>
        private async Task<string?> FindUsbLineProblemAsync(CancellationToken ct)
        {
            // First, because if the lines have keyed the radio this ends it.
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdTransmit, CivProtocol.SubTxStatus);
            bool? transmitting = null;
            for (int i = 0; i < 2 && transmitting == null; i++)
            {
                var reply = await TransactAsync(frame, CivProtocol.CmdTransmit, cancellationToken: ct);
                if (reply != null && reply.Cmd == CivProtocol.CmdTransmit
                    && reply.Data.Length >= 2 && reply.Data[0] == CivProtocol.SubTxStatus)
                    transmitting = reply.Data[1] != 0;
            }
            if (transmitting == null) return "the radio didn't say whether it was transmitting.";
            if (transmitting == true) return "the radio was transmitting when IWC connected.";

            // Asked again because a model left from an earlier connect could be out of date.
            if (!await IdentifyAsync(ct)) return "the radio didn't say which model it is.";
            var profile = RadioProfile.ForModel(ModelId);
            if (profile == null) return $"IWC doesn't know which items to check on this radio ({ModelId}).";

            foreach (var (item, name) in profile.UsbLineItems)
            {
                var value = await ReadMenuItemAsync(item, ct) ?? await ReadMenuItemAsync(item, ct);
                if (value == null) return $"IWC couldn't read {name} from the radio.";
                if (value.Length != 1 || value[0] != 0) return $"{name} isn't OFF on the radio.";
            }
            return null;
        }

        /// <summary>
        /// Select the Main band (07 D0) and the Main scope (27 12 00) on a radio
        /// with a Sub band. Best-effort: a miss is logged, and IWC carries on.
        /// </summary>
        private async Task SelectMainBandAsync(CancellationToken ct)
        {
            var band = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSelectVfo, CivProtocol.SelectMainBand);
            var reply = await TransactAsync(band, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] selecting the Main band was not acknowledged");
            if (HasScope)
                await SendScopeSetAsync(CivProtocol.SubScopeMainSub, CivProtocol.ScopeMain, "Main scope", ct);
        }

        // -- Spectrum scope (Phase 3 block 6) ----------------------------------

        /// <summary>
        /// Enable the spectrum scope and switch on the waveform output to the
        /// controller. Normally forces Center mode (the assumption the web
        /// SpectrumPanel's axis is built on), but respects a manual Fixed choice
        /// the operator made via the panel's Centre/Fixed button or badge — in
        /// this run or an earlier one — so neither a reconnect nor a restart
        /// overrides it. Sent once per connect; best-effort.
        /// </summary>
        private async Task EnableScopeAsync(CancellationToken ct)
        {
            // Respect a manual scope-off from an earlier session — don't switch the
            // scope back on under the operator on reconnect.
            if (_operatorScopeOff || !HasScope)
                return;

            // Pick up a Fixed choice made in an earlier run before asserting a
            // mode below, so a restart doesn't drag the operator back to Centre.
            await LoadPersistedScopeModeAsync();

            // Switch the scope on and start waveform output first, then assert the
            // mode — the radio can power up (or be left) in Fixed mode. Force
            // Center unless the operator deliberately chose Fixed.
            await SendScopeSetAsync(CivProtocol.SubScopeOnOff, 0x01, "scope on", ct);
            await NoteScopeOutputResultAsync(
                await SendScopeSetAsync(CivProtocol.SubScopeOutput, 0x01, "scope waveform output", ct), ct);
            bool center = !_operatorFixedMode;
            await SetScopeModeAsync(center ? CivProtocol.ScopeModeCenter : CivProtocol.ScopeModeFixed,
                center ? "scope center mode" : "scope fixed mode", ct);
        }

        private const int LeftoverScopeQuietMs = 250;
        private const int LeftoverScopeTries = 8;

        /// <summary>
        /// Stop scope data that is already flowing when the port opens. IWC turns
        /// on the radio's waveform output (27 11 01) when it connects, and the radio
        /// keeps sending until it is told to stop or switched off. After IWC was
        /// killed, or closed without a clean stop, the next start found it still
        /// pouring out. On a radio set to CI-V USB Port = Link to [REMOTE], which
        /// echoes and drops what arrives while it is sending, most of the start-up
        /// questions were lost: a start that took minutes, "Waiting for data", and
        /// everything fine after the radio was switched off and on (IWC #128, an
        /// original IC-7300). So send 27 11 00 to whoever is streaming, and repeat
        /// until the stream goes quiet. EnableScopeAsync turns it back on once the
        /// radio is identified and read. Only a scope setting: nothing transmits.
        /// </summary>
        private async Task StopLeftoverScopeStreamAsync(CancellationToken ct)
        {
            if (LeftoverScopeListenMs <= 0) return;
            long opened = Environment.TickCount64;
            await Task.Delay(LeftoverScopeListenMs, ct);
            if (Volatile.Read(ref _lastScopeFrameTicks) < opened) return;

            byte from = _lastScopeFrameFrom;
            _logger.LogWarning("[CivRadioController] Scope data from {Addr:X2} was already flowing when the port opened, " +
                               "left on by an earlier session. Stopping it before talking to the radio.", from);
            var off = CivProtocol.BuildFrame(from, CivProtocol.ControllerAddress,
                CivProtocol.CmdScope, CivProtocol.SubScopeOutput, 0x00);
            for (int i = 1; i <= LeftoverScopeTries; i++)
            {
                await _bus.SendRawAsync(off, ct);
                await Task.Delay(LeftoverScopeQuietMs * 2, ct);
                if (Environment.TickCount64 - Volatile.Read(ref _lastScopeFrameTicks) >= LeftoverScopeQuietMs)
                {
                    _logger.LogInformation("[CivRadioController] Scope data stopped after {Count} request(s).", i);
                    return;
                }
            }
            _logger.LogWarning("[CivRadioController] Scope data still flowing after {Count} requests to stop it. " +
                               "Carrying on; switching the radio off and on stops it.", LeftoverScopeTries);
        }

        /// <summary>
        /// Turn the scope + waveform output on or off (CI-V 27 10 / 27 11). On
        /// re-asserts the scope mode too; off stops the 27 00 stream. Remembers a
        /// manual off across reconnects via <see cref="_operatorScopeOff"/>.
        /// </summary>
        public async Task SetScopeEnabledAsync(bool enabled, CancellationToken cancellationToken = default)
        {
            if (!HasScope)
                return;
            _operatorScopeOff = !enabled;
            if (enabled)
            {
                await SendScopeSetAsync(CivProtocol.SubScopeOnOff, 0x01, "scope on", cancellationToken);
                await NoteScopeOutputResultAsync(
                    await SendScopeSetAsync(CivProtocol.SubScopeOutput, 0x01, "scope waveform output", cancellationToken),
                    cancellationToken);
                bool center = !_operatorFixedMode;
                await SetScopeModeAsync(center ? CivProtocol.ScopeModeCenter : CivProtocol.ScopeModeFixed,
                    center ? "scope center mode" : "scope fixed mode", cancellationToken);
                // No-op if sweeps are already flowing; otherwise the panel shows
                // "waiting" rather than sitting on a stale "scope off".
                AnnounceScopeStatus();
            }
            else
            {
                // Stop the PC waveform stream first, then power the scope down.
                await SendScopeSetAsync(CivProtocol.SubScopeOutput, 0x00, "scope waveform output off", cancellationToken);
                await SendScopeSetAsync(CivProtocol.SubScopeOnOff, 0x00, "scope off", cancellationToken);
                // Forced: the last sweep is seconds old at most, but the operator
                // has just turned the scope off and the panel must say so.
                AnnounceScopeStatus(force: true);
            }
        }

        /// <summary>
        /// Set the scope mode (CI-V 27 14) to Center or Fixed. Public entry point
        /// for the panel's Centre/Fixed button and scope-mode badge; delegates to
        /// the retrying setter.
        /// </summary>
        public async Task SetScopeModeAsync(bool center, CancellationToken cancellationToken = default)
        {
            // Before the setting is saved: this choice belongs to a radio with a scope.
            if (!HasScope)
                return;
            // Remember a manual Fixed choice so a later reconnect respects it
            // instead of forcing Center (see EnableScopeAsync), and mirror it to
            // settings so a restart does too.
            _operatorFixedMode = !center;
            await PersistScopeModeAsync(!center);
            byte mode = center ? CivProtocol.ScopeModeCenter : CivProtocol.ScopeModeFixed;
            await SetScopeModeAsync(mode, center ? "scope center mode" : "scope fixed mode", cancellationToken);
        }

        /// <summary>
        /// Seed <see cref="_operatorFixedMode"/> from the persisted setting.
        /// Best-effort: a settings-read failure leaves the in-memory choice (and
        /// therefore Center) as it stands, which is the safe default.
        /// </summary>
        private async Task LoadPersistedScopeModeAsync()
        {
            try
            {
                var settings = await _settings.GetSettingsAsync();
                _operatorFixedMode = settings.ScopeFixedMode;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[CivRadioController] Could not read the persisted scope mode; assuming Center.");
            }
        }

        /// <summary>
        /// Mirror a Centre/Fixed choice into settings. Best-effort and only when
        /// the value actually changes — this runs on a button click, and the
        /// settings file is rewritten whole on every save.
        /// </summary>
        private async Task PersistScopeModeAsync(bool fixedMode)
        {
            try
            {
                var settings = await _settings.GetSettingsAsync();
                if (settings.ScopeFixedMode == fixedMode)
                    return;
                settings.ScopeFixedMode = fixedMode;
                await _settings.SaveSettingsAsync(settings);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[CivRadioController] Could not persist the scope mode; it will hold for this session only.");
            }
        }

        /// <summary>
        /// Set the scope mode (27 14). The payload is two bytes — the Main-scope
        /// selector (00) then the mode — see <see cref="CivProtocol.ScopeMain"/>.
        /// Retried a few times because a front-panel/reconnect can leave the
        /// scope in Fixed mode, which misaligns the (Center-assuming) web panel.
        /// </summary>
        private async Task SetScopeModeAsync(byte mode, string what, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdScope, CivProtocol.SubScopeMode, CivProtocol.ScopeMain, mode);
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
                if (reply != null && reply.Cmd == CivProtocol.AckOk)
                    return;
                if (attempt < 3)
                    await Task.Delay(150, ct);
            }
            _logger.LogWarning("[CivRadioController] {What} was not acknowledged", what);
        }

        /// <summary>Outcome of a 27-family scope set. Refused and NoReply are worth
        /// telling apart: the radio answering NG means it understood and declined,
        /// which is a settings problem the operator can fix, while silence usually
        /// means the bus or the port is the problem.</summary>
        private enum ScopeSetResult { Ok, Refused, NoReply }

        /// <summary>Send a 27-family scope set (27 &lt;sub&gt; &lt;val&gt;) and expect an ack.</summary>
        private async Task<ScopeSetResult> SendScopeSetAsync(byte sub, byte val, string what, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdScope, sub, val);
            // TransactAsync completes on AckNg as well as on the expected command
            // (CivBusService.DispatchFrame), so a refusal arrives as a frame rather
            // than as a timeout.
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply != null && reply.Cmd == CivProtocol.AckOk)
                return ScopeSetResult.Ok;

            var result = reply?.Cmd == CivProtocol.AckNg ? ScopeSetResult.Refused : ScopeSetResult.NoReply;
            _logger.LogWarning("[CivRadioController] {What} was not acknowledged ({Result})", what, result);
            return result;
        }

        /// <summary>
        /// Record — or clear — the reason the radio will not stream scope data, and
        /// tell the browser. Called with the outcome of the 27 11 (waveform output)
        /// set, which is the one the original IC-7300 rejects below 115200 baud.
        /// </summary>
        private async Task NoteScopeOutputResultAsync(ScopeSetResult result, CancellationToken ct)
        {
            if (result == ScopeSetResult.Ok)
            {
                if (_scopeOutputBlocked == null) return;
                _scopeOutputBlocked = null;
                AnnounceScopeStatus(force: true);
                return;
            }

            // A timeout says nothing specific — the existing "connecting" state and
            // the connection banner already cover a bus that has gone quiet. Only an
            // explicit NG is worth putting in front of the operator.
            if (result != ScopeSetResult.Refused) return;

            var settings = await _settings.GetSettingsAsync();
            _scopeOutputBlocked = ScopeRefusedReason(IsOriginalIc7300(settings), settings.BaudRate, _usbPortSetting);

            _logger.LogWarning("[CivRadioController] Scope waveform output refused: {Reason}", _scopeOutputBlocked);
            AnnounceScopeStatus(force: true);
        }

        /// <summary>
        /// What to tell the operator when the radio refuses scope waveform output
        /// (27 11). <paramref name="usbPort"/> is the original IC-7300's CI-V USB
        /// Port as read at connect (<see cref="CivProtocol.CivUsbPortLink"/>,
        /// <see cref="CivProtocol.CivUsbPortUnlink"/>, or -1 when not read). When
        /// the radio has said it is on Link, that is the cause for certain and
        /// the advice says so, rather than leaving the operator to check.
        /// </summary>
        internal static string ScopeRefusedReason(bool isOriginalIc7300, int baud, int usbPort)
        {
            if (isOriginalIc7300 && usbPort == CivProtocol.CivUsbPortLink)
                return "Your IC-7300's CI-V USB Port is set to \"Link to [REMOTE]\", and the radio only sends " +
                       "scope data over USB when it is unlinked. On the radio, MENU → SET → Connectors → CI-V: " +
                       "set CI-V USB Port to \"Unlink from [REMOTE]\" first, then CI-V USB Baud Rate to 115200. " +
                       "Then set Baud Rate to 115200 in Settings so the two match.";
            if (isOriginalIc7300 && baud < 115200)
                return $"The IC-7300 only sends scope data at 115200 baud — this connection is {baud}. " +
                       "On the radio set MENU → SET → Connectors → CI-V → CI-V USB Baud Rate to 115200 " +
                       "(and CI-V USB Port to \"Unlink from [REMOTE]\"), then set Baud Rate to 115200 in Settings.";
            return "The radio refused the scope waveform-output command (CI-V 27 11). " +
                   "Check CI-V USB Port is \"Unlink from [REMOTE]\" in the radio's Connectors menu.";
        }

        /// <summary>
        /// The scope's USB restrictions are the original IC-7300's alone. Prefer
        /// what the radio told us about itself over the configured model, so a
        /// mis-set Radio Model dropdown cannot produce advice for the wrong rig.
        /// </summary>
        private bool IsOriginalIc7300(ApplicationSettings settings)
            => (ModelId ?? settings.RadioModel ?? string.Empty)
                .Replace("-", "").Replace(" ", "")
                .Equals("IC7300", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Read the original IC-7300's CI-V USB Port setting (1A 05 00 74) into
        /// <see cref="_usbPortSetting"/>, so a refused scope can say exactly why.
        /// A read only, best-effort: a miss leaves it unknown and the older advice
        /// stands. Not sent to any other model, whose SET menus number differently.
        /// </summary>
        private async Task ReadUsbPortSettingAsync(ApplicationSettings settings, CancellationToken ct)
        {
            _usbPortSetting = -1;
            if (!IsOriginalIc7300(settings)) return;
            int v = await ReadSetMenuByteAsync(CivProtocol.MenuHiCivUsbPort, CivProtocol.MenuLoCivUsbPort, ct);
            if (v is not (CivProtocol.CivUsbPortLink or CivProtocol.CivUsbPortUnlink)) return;
            _usbPortSetting = v;
            if (v == CivProtocol.CivUsbPortLink)
                _logger.LogWarning("[CivRadioController] The IC-7300's CI-V USB Port is \"Link to [REMOTE]\". " +
                                   "It needs \"Unlink from [REMOTE]\" and 115200 baud to send the scope over USB.");
            else
                _logger.LogInformation("[CivRadioController] The IC-7300's CI-V USB Port is \"Unlink from [REMOTE]\".");
        }

        /// <summary>
        /// Set the scope span (Center mode). <paramref name="spanHz"/> is the radio
        /// SPAN ± half-width in Hz (2500 … 500000) sent as 27 15 00 &lt;5-byte BCD&gt;.
        /// The waveform-info span field reads back the same value, which the
        /// assembler doubles for the displayed full width.
        /// </summary>
        public async Task SetScopeSpanAsync(int spanHz, CancellationToken cancellationToken = default)
        {
            if (!HasScope)
                return;
            // The scope selector (00 Main) comes first, as for 27 14, then the span
            // as 5-byte BCD in Hz. Until v1.7.2-pre22 the last byte was missing: the
            // IC-7300 MkII took the short frame, an IC-9700 user's span didn't change.
            var body = new byte[3 + 5];
            body[0] = CivProtocol.CmdScope;
            body[1] = CivProtocol.SubScopeSpan;
            body[2] = CivProtocol.ScopeMain;
            var bcd = CivProtocol.EncodeBcd(spanHz, 5);
            Array.Copy(bcd, 0, body, 3, 5);
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, body);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] scope span ±{SpanHz} Hz was not acknowledged", spanHz);
        }

        public bool HasScopeSpeed => RadioProfile.ForModel(ModelId)?.HasScopeSpeed ?? HasScope;

        // The last sweep speed the radio gave, and when, so several open pages
        // asking every few seconds cost the CI-V bus one question.
        private const int ScopeSpeedFreshMs = 2000;
        private volatile int _scopeSpeed = -1;
        private long _scopeSpeedAtMs = long.MinValue / 2;

        public async Task<int> GetScopeSpeedAsync(CancellationToken cancellationToken = default)
        {
            if (!HasScopeSpeed)
                return -1;
            if (Environment.TickCount64 - Interlocked.Read(ref _scopeSpeedAtMs) < ScopeSpeedFreshMs)
                return _scopeSpeed;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdScope, CivProtocol.SubScopeSpeed, CivProtocol.ScopeMain);
            var reply = await TransactAsync(frame, CivProtocol.CmdScope, cancellationToken: cancellationToken);
            int speed = reply is { Cmd: CivProtocol.CmdScope }
                        && reply.Data is [CivProtocol.SubScopeSpeed, CivProtocol.ScopeMain, <= 2, ..]
                ? reply.Data[2] : -1;
            NoteScopeSpeed(speed);
            return speed;
        }

        public async Task<bool> SetScopeSpeedAsync(int speed, CancellationToken cancellationToken = default)
        {
            if (!HasScopeSpeed || speed is < 0 or > 2)
                return false;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdScope, CivProtocol.SubScopeSpeed, CivProtocol.ScopeMain, (byte)speed);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply is { Cmd: CivProtocol.AckOk })
            {
                NoteScopeSpeed(speed);
                return true;
            }
            _logger.LogWarning("[CivRadioController] scope sweep speed {Speed} was not acknowledged", speed);
            return false;
        }

        private void NoteScopeSpeed(int speed)
        {
            _scopeSpeed = speed;
            Interlocked.Exchange(ref _scopeSpeedAtMs, Environment.TickCount64);
        }

        /// <summary>
        /// Set the watch panel's crop ± half-width (Phase 5 "ZoomIn" span mode).
        /// Display-only: it stores the requested half-width that
        /// <see cref="BroadcastWatchCrop"/> applies on the next sweep — no CI-V is
        /// sent, so the physical scope and the primary panel are untouched.
        /// </summary>
        public Task SetWatchCropSpanAsync(int halfHz, CancellationToken cancellationToken = default)
        {
            _watchCropHalfHz = Math.Max(0, halfHz);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Feed unsolicited frames to the scope assembler. Runs on the serial
        /// reader thread; the assembler is single-threaded by that contract, and
        /// the SignalR broadcast is fire-and-forget so we never block the reader.
        /// </summary>
        private void OnUnsolicitedFrame(object? sender, CivFrame frame)
        {
            ChangeWatch.NoteUnasked(frame);
            if (frame.Cmd != CivProtocol.CmdScope)
                return;
            if (frame.Data.Length > 0 && frame.Data[0] == CivProtocol.SubScopeWaveform)
            {
                _lastScopeFrameFrom = frame.From;
                Volatile.Write(ref _lastScopeFrameTicks, Environment.TickCount64);
            }
            var sweep = _scope.Add(frame);
            if (sweep == null)
                return;

            if (_scopeProbe.Add(sweep))
                foreach (string line in _scopeProbe.Format())
                    _logger.LogInformation("[CivRadioController] {Line}", line);

            // Mark the scope live so the poll loop backs off and lets the sweep
            // frames have the bus (see ScopePollIntervalMs).
            long sweepTicks = Environment.TickCount64;
            Volatile.Write(ref _lastSweepTicks, sweepTicks);
            // The stream is alive, so the watchdog's budget is refilled.
            Volatile.Write(ref _reassertsSinceSweep, 0);
            AccumulateSweepRate(sweepTicks);

            double refineWeight = ScopeRefine.WeightFor(_refineLevel);
            _refinePrimary.Weight = refineWeight;
            _refinePeek.Weight = refineWeight;

            // The radio's live scope mode (tracks front-panel changes), carried on
            // every SpectrumUpdate so the panel can label CENT / FIX etc.
            string mode = ScopeModeName(sweep.Mode);

            // Re-assert "streaming" on the first sweep and every ~30 thereafter
            // so a client that loads mid-stream un-hides its spectrum panel.
            // The counter runs from app start, not from connect, so on its own it
            // leaves a newly-connected browser waiting up to 29 sweeps with the
            // panel still hidden — RadioHub asks for an immediate announce on
            // connect and that request is honoured here. The read-and-clear is on
            // its own line so the request is consumed even on a sweep where the
            // periodic announce was due anyway.
            bool requested = Interlocked.Exchange(ref _announceScopeStatus, 0) == 1;
            bool announce = _scopeBroadcasts++ % 30 == 0 || requested;

            if (!_pseudoDual)
            {
                sweep = Refine(_refinePrimary, sweep);
                if (announce)
                    SendHub("SdrStatus", new { sdrId = "A", status = "streaming" });
                SendHub("SpectrumUpdate", new
                {
                    sdrId = "A",
                    bins = sweep.BinsDb,
                    centreHz = sweep.CentreHz,
                    spanHz = sweep.SpanHz,
                    mode,
                });
                return;
            }

            // A cross-band peek is in progress: the receiver is momentarily tuned
            // to the watch band, so this whole sweep belongs to the watch panel —
            // route it there and leave the primary panel frozen for the ~0.4 s dip.
            string? peek = _peekWatchId;
            if (peek != null)
            {
                // Trust the header, not the clock. A sweep completing inside the
                // borrow window can still be centred on the operating VFO — the
                // one in flight when the select went out, or the first one after
                // the hand-back — and shown on the watch panel it is the wrong
                // band under the right labels: a frozen trace with a spike that
                // is not there. Only a sweep the radio says is centred on the
                // watch VFO goes to the watch panel; anything else falls through
                // to the ordinary routing below.
                long peekHz = peek == "B" ? _state.FrequencyB : _state.FrequencyA;
                bool onWatchBand = sweep.SpanHz > 0 && Math.Abs(sweep.CentreHz - peekHz) <= sweep.SpanHz / 2;
                _logger.LogDebug("[CivRadioController] Peek sweep centre={Centre} Hz span={Span} Hz watch={Watch} Hz -> {Where}",
                    sweep.CentreHz, sweep.SpanHz, peekHz, onWatchBand ? "panel " + peek : "primary (not on the watch band)");
                if (onWatchBand)
                {
                    sweep = Refine(_refinePeek, sweep);
                    if (announce)
                        SendHub("SdrStatus", new { sdrId = peek, status = "streaming" });
                    SendHub("SpectrumUpdate", new
                    {
                        sdrId = peek,
                        bins = sweep.BinsDb,
                        centreHz = sweep.CentreHz,
                        spanHz = sweep.SpanHz,
                        mode,
                    });
                    return;
                }
            }

            // Pseudo-dual receiver (Phase 5, same-band): the Center-mode sweep is
            // centred on the operating VFO, so it feeds the primary panel; a window
            // cropped around the watch VFO feeds the other panel. No extra CI-V, no
            // scope-mode churn — the audio VFO never moves. When the watch VFO is
            // outside the sweep (cross-band, or the span is too narrow) the watch
            // panel reports "out of range"; the optional peek layer fills that gap
            // later.
            RadioVfo active = ActiveVfo;
            string primaryId = active == RadioVfo.A ? "A" : "B";
            string watchId   = active == RadioVfo.A ? "B" : "A";
            long watchHz     = active == RadioVfo.A ? _state.FrequencyB : _state.FrequencyA;

            // Refined before the crop, so the watch panel's slice is refined too.
            sweep = Refine(_refinePrimary, sweep);
            if (announce)
                SendHub("SdrStatus", new { sdrId = primaryId, status = "streaming" });
            SendHub("SpectrumUpdate", new
            {
                sdrId = primaryId,
                bins = sweep.BinsDb,
                centreHz = sweep.CentreHz,
                spanHz = sweep.SpanHz,
                mode,
            });

            BroadcastWatchCrop(sweep, watchId, watchHz, announce, mode);
        }

        /// <summary>
        /// The sweep as a page should draw it: averaged by <paramref name="refiner"/>.
        /// A sweep the radio flags out of range is passed on
        /// as it is and the average starts again after it.
        /// </summary>
        private static ScopeSweep Refine(SpectrumRefiner refiner, ScopeSweep sweep)
        {
            if (sweep.OutOfRange)
            {
                refiner.Reset();
                return sweep;
            }
            return new ScopeSweep
            {
                BinsDb = refiner.Add(sweep.BinsDb, sweep.CentreHz, sweep.SpanHz),
                CentreHz = sweep.CentreHz,
                SpanHz = sweep.SpanHz,
                OutOfRange = sweep.OutOfRange,
                Mode = sweep.Mode,
            };
        }

        /// <summary>
        /// Phase 5 same-band watch panel: crop the widest window centred on the
        /// watch VFO that still fits inside the primary sweep and broadcast it as
        /// <paramref name="watchId"/>. The frontend panel centres on its own VFO
        /// frequency, so a slice tagged with <c>centreHz = watchHz</c> lands
        /// correctly with no frontend change. Out-of-range (cross-band) emits an
        /// "outofrange" status on transitions, and streaming is re-asserted on the
        /// <paramref name="announce"/> heartbeat for late-loading clients.
        /// </summary>
        private void BroadcastWatchCrop(ScopeSweep sweep, string watchId, long watchHz, bool announce, string mode)
        {
            int n = sweep.BinsDb.Length;
            long lo = sweep.CentreHz - sweep.SpanHz / 2;
            long hi = sweep.CentreHz + sweep.SpanHz / 2;

            // Need the watch VFO comfortably inside the sweep (a little margin each
            // side) and enough bins to be worth drawing.
            long margin = sweep.SpanHz / 20;
            bool inRange = n >= 16 && sweep.SpanHz > 0 && watchHz > 0
                           && watchHz > lo + margin && watchHz < hi - margin;

            long halfB = 0, wLo = 0, wHi = 0;
            int iLo = 0, iHi = 0;
            if (inRange)
            {
                // Widest symmetric crop that fits inside the sweep. In "ZoomIn"
                // mode a requested narrower half-width tightens it around the watch
                // VFO (display-only, no CI-V, no effect on the primary); a request
                // wider than what fits just clamps to this geometric max.
                long geoMax = Math.Min(watchHz - lo, hi - watchHz);
                int req = _watchZoomIn ? _watchCropHalfHz : 0;
                halfB = req > 0 ? Math.Min(geoMax, req) : geoMax;
                wLo = watchHz - halfB;
                wHi = watchHz + halfB;
                double binsPerHz = (double)(n - 1) / sweep.SpanHz;
                iLo = Math.Clamp((int)Math.Round((wLo - lo) * binsPerHz), 0, n - 1);
                iHi = Math.Clamp((int)Math.Round((wHi - lo) * binsPerHz), 0, n - 1);
                if (iHi - iLo < 8)
                    inRange = false;
            }

            if (!inRange)
            {
                // Cross-band peek fills this panel by borrowing the receiver every
                // few seconds; between borrows keep the last peeked trace frozen
                // rather than wiping it with an "off-screen" overlay. Only when
                // peek is off — or paused because no browser is showing the
                // panel — do we tell the panel the watch VFO is unreachable. The
                // paused case matters: the page only offers the Both/Stacked
                // strip once panel B has SOME status, and with "VFO A" remembered
                // the peek never runs, so without this the operator could never
                // get back to Both. A resumed peek's first sweep makes it live.
                if ((!_crossBandPeek || _peekHeldForPanel) && (announce || _watchInRange))
                    SendHub("SdrStatus", new { sdrId = watchId, status = "outofrange" });
                _watchInRange = false;
                return;
            }

            if (announce || !_watchInRange)
                SendHub("SdrStatus", new { sdrId = watchId, status = "streaming" });
            _watchInRange = true;

            var slice = new float[iHi - iLo + 1];
            Array.Copy(sweep.BinsDb, iLo, slice, 0, slice.Length);
            SendHub("SpectrumUpdate", new
            {
                sdrId = watchId,
                bins = slice,
                centreHz = watchHz,
                spanHz = wHi - wLo,
                mode,
            });
        }

        /// <summary>
        /// Map the waveform header's scope-mode byte (field ④) to the short label
        /// the radio's own screen uses. Center is the mode IWC forces and the web
        /// panel assumes; the others mean the panel's axis may not line up.
        /// </summary>
        private static string ScopeModeName(byte mode) => mode switch
        {
            0x00 => "CENT",
            0x01 => "FIX",
            0x02 => "SCROLL-C",
            0x03 => "SCROLL-F",
            _    => "?",
        };

        /// <summary>
        /// Cross-band peek (Phase 5): when the two VFOs are on different bands the
        /// same-band crop can't reach the watch VFO, so momentarily borrow the
        /// receiver — select the watch VFO, let a Center sweep arrive (tagged as the
        /// watch panel via <see cref="_peekWatchId"/>), then hand it straight back.
        /// Costs a brief (~0.4 s) audio dip on the listen VFO, which is why it's
        /// opt-in and rate-limited. Called every poll loop but a no-op unless the
        /// operator enabled it, the interval has elapsed, and the watch VFO isn't
        /// already visible in the same-band crop. Runs on the poll thread, so the
        /// borrow blocks meter reads for its window — acceptable, audio is dipping
        /// anyway. The caller guards on connected + !transmitting.
        /// </summary>
        private async Task MaybePeekWatchBandAsync(CancellationToken ct)
        {
            if (!_crossBandPeek)
                return;
            long now = Environment.TickCount64;
            if (now - _peekLastTicks < _peekIntervalMs)
                return;

            // Same-band crop already covers the watch VFO — no borrow needed. Reset
            // the clock so a later cross-band retune waits a full interval rather
            // than dipping the instant the VFOs part.
            if (_watchInRange)
            {
                _peekLastTicks = now;
                return;
            }

            RadioVfo active = ActiveVfo;
            RadioVfo watch = active == RadioVfo.A ? RadioVfo.B : RadioVfo.A;
            string watchId = active == RadioVfo.A ? "B" : "A";

            // Nobody is looking at the watch panel (the operator picked "VFO A"
            // only, or the scope is collapsed, or no browser is open) — then the
            // sweep would be thrown away and the audio dip is pure cost. The
            // browsers report what they show over the hub; hold off until one of
            // them shows this panel again. Logged on the transitions only.
            bool wanted = RadioHub.AnyClientShowsSpectrumPanel(watchId);
            if (wanted == _peekHeldForPanel)
            {
                _peekHeldForPanel = !wanted;
                _logger.LogInformation(wanted
                    ? "[CivRadioController] Cross-band peek resumed: watch panel {Id} is on screen again"
                    : "[CivRadioController] Cross-band peek paused: watch panel {Id} is not on screen in any browser", watchId);
                // Pausing: the frozen last trace would otherwise sit there looking
                // live; say "off-screen" so the panel (and the Both button) stay
                // offered. Resuming: the next borrowed sweep announces itself.
                if (!wanted)
                    SendHub("SdrStatus", new { sdrId = watchId, status = "outofrange" });
            }
            if (!wanted)
            {
                _peekLastTicks = now;
                return;
            }

            // Borrow the receiver. Route arriving sweeps to the watch panel via
            // _peekWatchId; send the selects over the bus directly so the persistent
            // ActiveVfo / "listening" badge never flips. Hold _peekGate throughout
            // so no other command can be applied to the borrowed VFO.
            await _peekGate.WaitAsync(ct);
            _peekWatchId = watchId;
            try
            {
                long peekStart = Environment.TickCount64;
                if (await RawSelectVfoAsync(watch, ct))
                    await ReadBorrowedWidthAsync(watch, ct);   // its width, while the receiver is on it
                await DelayQuiet(Math.Max(0, PeekWindowMs - (int)(Environment.TickCount64 - peekStart)), ct);
            }
            finally
            {
                // Always hand the receiver back — leaving it on the watch VFO would
                // strand the audio there — and retry, since a dropped select is far
                // worse here than elsewhere. Clear the peek tag only once restored,
                // and release the gate only after that.
                try
                {
                    for (int i = 0; i < 3 && !await RawSelectVfoAsync(active, ct); i++)
                        await DelayQuiet(30, ct);
                }
                finally
                {
                    _peekWatchId = null;
                    _peekLastTicks = Environment.TickCount64;
                    _peekGate.Release();
                }
            }
        }

        /// <summary>
        /// Every transaction the controller makes goes through here rather than
        /// straight to the bus, so a cross-band peek can hold the receiver on the
        /// watch VFO without any command from voice, the browser, rigctld or CW
        /// Send slipping in and being applied to it. Same signature as the bus.
        /// </summary>
        private async Task<CivFrame?> TransactAsync(byte[] frame, byte expectedCmd, int timeoutMs = 500, CancellationToken cancellationToken = default)
        {
            await _peekGate.WaitAsync(cancellationToken);
            try
            {
                return await _bus.TransactAsync(frame, expectedCmd, timeoutMs, cancellationToken);
            }
            finally
            {
                _peekGate.Release();
            }
        }

        /// <summary>
        /// Select a VFO (command 07) over the bus WITHOUT mutating
        /// <see cref="RadioStateService.ActiveVfo"/> — used by the peek supervisor to
        /// borrow the receiver transiently. Returns whether the radio acknowledged.
        /// </summary>
        private async Task<bool> RawSelectVfoAsync(RadioVfo vfo, CancellationToken ct)
        {
            byte v = vfo == RadioVfo.B ? CivProtocol.VfoSelectB : CivProtocol.VfoSelectA;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSelectVfo, v);
            // Straight to the bus: the peek is holding _peekGate while it calls this.
            var reply = await _bus.TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            return reply != null && reply.Cmd == CivProtocol.AckOk;
        }

        private void SendHub(string property, object value)
            => _ = _hubContext.Clients.All.SendAsync("RadioStateUpdate", new { property, value });

        /// <summary>
        /// One-shot read of the receiver-wide RX controls at connect, mirrored
        /// into both A/B state fields. Best-effort; a missed read leaves the
        /// existing value. The slow poll keeps AF gain live thereafter.
        /// </summary>
        private async Task SeedRxControlsAsync(CancellationToken ct)
        {
            var af = await GetAfGainAsync(ct);        if (af >= 0)  { _state.AfGainA = af;   _state.AfGainB = af; }
            var rf = await GetRfGainAsync(ct);        if (rf >= 0)  { _state.RfGainA = rf;   _state.RfGainB = rf; }
            var sq = await GetSquelchAsync(ct);       if (sq >= 0)  { _state.SquelchA = sq;  _state.SquelchB = sq; }
            var nrl = await GetNrLevelAsync(ct);      if (nrl >= 0) { _state.NrLevelA = nrl; _state.NrLevelB = nrl; }
            var nbl = await GetNbLevelAsync(ct);      if (nbl >= 0) { _state.NbLevelA = nbl; _state.NbLevelB = nbl; }
            var np = await GetNotchPositionAsync(ct); if (np >= 0)  { _state.ManualNotchFreqA = np; _state.ManualNotchFreqB = np; }
            var pa = await GetPreampAsync(ct);        if (pa >= 0)  { _state.IpoA = pa.ToString(); _state.IpoB = pa.ToString(); }
            var agc = await GetAgcAsync(ct);          if (agc >= 0) { _state.AgcA = agc.ToString(); _state.AgcB = agc.ToString(); }
            _state.NbA = await GetNoiseBlankerAsync(ct)   ? "1" : "0"; _state.NbB = _state.NbA;
            _state.NrA = await GetNoiseReductionAsync(ct) ? "1" : "0"; _state.NrB = _state.NrA;
            _state.AutoNotchA = await GetAutoNotchAsync(ct)   ? "1" : "0"; _state.AutoNotchB = _state.AutoNotchA;
            _state.ManualNotchA = await GetManualNotchAsync(ct) ? "1" : "0"; _state.ManualNotchB = _state.ManualNotchA;
            var mnw = await GetManualNotchWidthAsync(ct); if (mnw >= 0) { _state.ManualNotchWidthA = mnw.ToString(); _state.ManualNotchWidthB = _state.ManualNotchWidthA; }
            var ifs = await GetIfFilterShapeAsync(ct);    if (ifs >= 0) { _state.IfShapeA = ifs.ToString(); _state.IfShapeB = _state.IfShapeA; }
            _state.AttA = await GetAttenuatorAsync(ct) ? "20" : "00"; _state.AttB = _state.AttA;
        }

        // Rotating RX-control poll: mirror front-panel changes to AGC, preamp,
        // NB, NR, notch, attenuator and the levels back to the app. These move
        // rarely, so we read exactly one per poll loop and cycle through the
        // set — each control refreshes roughly every couple of seconds without
        // crowding out the S-meter / dial. AF gain has its own faster phase.
        //
        // Every branch reads the raw int (or command-11 byte) and only writes
        // state when the read succeeded (>= 0): a bus miss must never blink a
        // control to OFF. The state setters broadcast only on change, so a
        // steady radio produces no SignalR traffic here.
        private int _rxPollIndex;
        private const int RxControlCount = 24;
        private const int RxControlsPerLoop = 2;   // under 2 s to sweep them all

        internal async Task PollNextRxControlAsync(CancellationToken ct)
        {
            switch (_rxPollIndex % RxControlCount)
            {
                case 0:  { int v = await ReadFunc16Async(CivProtocol.SubAgc, ct);    if (v >= 0) { _state.AgcA = v.ToString(); _state.AgcB = _state.AgcA; } break; }
                case 1:  { int v = await GetPreampAsync(ct); if (v >= 0) { _state.IpoA = v.ToString(); _state.IpoB = _state.IpoA; } break; }
                case 2:  { int v = await ReadFunc16Async(CivProtocol.SubNoiseBlanker, ct);   if (v >= 0) { _state.NbA = v == 1 ? "1" : "0"; _state.NbB = _state.NbA; } break; }
                case 3:  { int v = await ReadFunc16Async(CivProtocol.SubNoiseReduction, ct); if (v >= 0) { _state.NrA = v == 1 ? "1" : "0"; _state.NrB = _state.NrA; } break; }
                case 4:  { int v = await ReadFunc16Async(CivProtocol.SubAutoNotch, ct);   if (v >= 0) { _state.AutoNotchA = v == 1 ? "1" : "0"; _state.AutoNotchB = _state.AutoNotchA; } break; }
                case 5:  { int v = await ReadFunc16Async(CivProtocol.SubManualNotch, ct); if (v >= 0) { _state.ManualNotchA = v == 1 ? "1" : "0"; _state.ManualNotchB = _state.ManualNotchA; } break; }
                case 6:  { int v = await ReadAttenuatorRawAsync(ct); if (v >= 0) { _state.AttA = v == AttenuatorOnCode ? "20" : "00"; _state.AttB = _state.AttA; } break; }
                case 7:  { int v = await GetRfGainAsync(ct);        if (v >= 0) { _state.RfGainA = v;   _state.RfGainB = v; } break; }
                case 8:  { int v = await GetSquelchAsync(ct);       if (v >= 0) { _state.SquelchA = v;  _state.SquelchB = v; } break; }
                case 9:  { int v = await GetNrLevelAsync(ct);       if (v >= 0) { _state.NrLevelA = v;  _state.NrLevelB = v; } break; }
                case 10: { int v = await GetNbLevelAsync(ct);       if (v >= 0) { _state.NbLevelA = v;  _state.NbLevelB = v; } break; }
                case 11: { int v = await GetNotchPositionAsync(ct); if (v >= 0) { _state.ManualNotchFreqA = v; _state.ManualNotchFreqB = v; } break; }
                case 12: { int v = await ReadFunc16Async(CivProtocol.SubManualNotchWidth, ct); if (v >= 0) { _state.ManualNotchWidthA = v.ToString(); _state.ManualNotchWidthB = _state.ManualNotchWidthA; } break; }
                case 13: { int v = await ReadFunc16Async(CivProtocol.SubIfFilterShape, ct);    if (v >= 0) { _state.IfShapeA = v.ToString(); _state.IfShapeB = _state.IfShapeA; } break; }
                case 14: { int v = await GetTunerAsync(ct); if (v >= 0) { _state.AtuEnabled = v != CivProtocol.TunerOff; _state.AtuTuning = v == CivProtocol.TunerTune; } break; }
                case 15: await PollIfWidthAndFilterAsync(ct); break;
                // RF output power (14 0A). Not an RX control, but it belongs on
                // this round-robin for the same reason the rest are here: it is
                // slow-moving and the operator can change it from the front
                // panel. Until this was added it was only ever read back
                // immediately after the app itself set it, so turning the
                // radio's own RF POWER knob left the slider showing whatever it
                // last sent, and a fresh page load showed the persisted value
                // rather than the radio's. Percent maps 1:1 to watts on a 100 W
                // radio, which is the same assumption CatController's slider
                // endpoint makes.
                case 16: { int v = await GetRfPowerPercentAsync(ct); if (v >= 0) _state.Power = RadioProfile.OrDefault(ModelId).WattsFor(_state.ActiveVfo == 1 ? _state.FrequencyB : _state.FrequencyA, v); break; }
                // CW break-in (16 47): decides whether a keyed message goes to
                // the antenna or only to the sidetone, so the CW panels show
                // which. Slow-moving, front-panel changeable - same reasons.
                case 17: { int v = await GetCwBreakInAsync(ct); if (v >= 0) _state.CwBreakIn = v.ToString(); break; }
                // Twin PBT (14 07 / 14 08): the spectrum's passband box
                // follows it, so a turn of the radio's own knobs shows too.
                case 18: { int v = await GetPbtInnerAsync(ct); if (v >= 0) _state.PbtInner = v; break; }
                case 19: { int v = await GetPbtOuterAsync(ct); if (v >= 0) _state.PbtOuter = v; break; }
                // Why TX is refused over the network, kept right for the buttons. Asks nothing over USB.
                case 20: await _netTransmit.RefreshAsync(_radioAddress, ct); break;
                // Mic gain and the speech compressor (14 0B, 16 44, 14 0E): until
                // these were read, only a change made in IWC was ever shown.
                case 21: { int v = await GetMicGainPercentAsync(ct); if (v >= 0) _state.MicGain = v; break; }
                case 22: { int v = await ReadFunc16Async(CivProtocol.SubSpeechComp, ct); if (v >= 0) _state.ProcEnabled = v == 1; break; }
                case 23: { int v = await GetCompressorLevelPercentAsync(ct); if (v >= 0) _state.ProcLevel = v; break; }
            }
            _rxPollIndex++;
        }

        /// <summary>
        /// Poll the operating VFO's selected filter slot and IF passband width
        /// in one pass. The 1A 03 width command is receiver-wide, so it only
        /// reflects the operating VFO; the mode read (26) also yields the FIL
        /// slot, so both come from a single extra transaction plus (for modes
        /// that have a width) the 1A 03 read. FM clears the width to "".
        /// </summary>
        private async Task PollIfWidthAndFilterAsync(CancellationToken ct)
        {
            await PollActiveWidthAsync(ct);
            await PollWatchWidthAsync(ct);
        }

        private async Task PollActiveWidthAsync(CancellationToken ct)
        {
            var vfo = ActiveVfo;
            var m = await ReadVfoModeRawAsync(SelectorFor(vfo), ct);
            if (!m.ok) return;

            if (m.filter is >= 0x01 and <= 0x03)
            {
                string f = m.filter.ToString();
                if (vfo == RadioVfo.A) _state.SelectedFilterA = f; else _state.SelectedFilterB = f;
            }

            var group = FilterWidthCodec.GroupForModeByte(m.mode);
            if (group == FilterWidthCodec.Group.None)
            {
                SetIfWidth(vfo, "");
                NoteWidthFor(vfo, (m.mode, m.data, m.filter), null);
                return;
            }

            int code = await ReadMenuByteAsync(CivProtocol.SubIfWidth, ct);
            if (code < 0) return;
            int hz = FilterWidthCodec.CodeToHz(group, code);
            if (hz < 0) return;
            SetIfWidth(vfo, hz.ToString());
            NoteWidthFor(vfo, (m.mode, m.data, m.filter), hz);
        }

        /// <summary>
        /// The watch VFO's mode and FIL slot (26 01, no switching) and, when that
        /// pair's width is known from the operating VFO or an earlier peek, its
        /// width. A mode or FIL change with no known width blanks it rather than
        /// leave the old one showing; MaybeBorrowWatchWidthAsync can then fetch it.
        /// </summary>
        private async Task PollWatchWidthAsync(CancellationToken ct)
        {
            var watch = ActiveVfo == RadioVfo.A ? RadioVfo.B : RadioVfo.A;
            var m = await ReadVfoModeRawAsync(CivProtocol.VfoUnselected, ct);
            if (!m.ok) return;

            if (m.filter is >= 0x01 and <= 0x03)
            {
                string f = m.filter.ToString();
                if (watch == RadioVfo.A) _state.SelectedFilterA = f; else _state.SelectedFilterB = f;
            }

            var key = (m.mode, m.data, m.filter);
            int i = VfoIndex(watch);
            _modeFilSeen[i] = key;
            if (FilterWidthCodec.GroupForModeByte(m.mode) == FilterWidthCodec.Group.None)
            {
                SetIfWidth(watch, "");
                _widthKnownFor[i] = key;
                return;
            }
            int hz;
            lock (_widthByModeFil)
                if (!_widthByModeFil.TryGetValue(key, out hz)) hz = -1;
            if (hz > 0)
            {
                SetIfWidth(watch, hz.ToString());
                _widthKnownFor[i] = key;
            }
            else if (_widthKnownFor[i] != key)
            {
                SetIfWidth(watch, "");
            }
        }

        /// <summary>Record that <paramref name="vfo"/> is on this mode/FIL and (unless null) that its width is <paramref name="hz"/>.</summary>
        private void NoteWidthFor(RadioVfo vfo, (byte mode, byte data, byte fil) key, int? hz)
        {
            int i = VfoIndex(vfo);
            _modeFilSeen[i] = key;
            _widthKnownFor[i] = key;
            if (hz is int w)
                lock (_widthByModeFil) _widthByModeFil[key] = w;
        }

        private void SetIfWidth(RadioVfo vfo, string width)
        {
            if (vfo == RadioVfo.A) _state.IfWidthA = width; else _state.IfWidthB = width;
        }

        /// <summary>
        /// With the receiver borrowed onto <paramref name="vfo"/> (the caller holds
        /// _peekGate and has selected it), read its mode/FIL and width straight
        /// from the bus and record them. Best-effort: a miss leaves things as they were.
        /// </summary>
        private async Task ReadBorrowedWidthAsync(RadioVfo vfo, CancellationToken ct)
        {
            var modeFrame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdVfoMode, CivProtocol.VfoSelected);
            var mr = await _bus.TransactAsync(modeFrame, CivProtocol.CmdVfoMode, cancellationToken: ct);
            if (mr == null || mr.Cmd != CivProtocol.CmdVfoMode || mr.Data.Length < 4 || mr.Data[0] != CivProtocol.VfoSelected)
                return;
            (byte mode, byte data, byte fil) key = (mr.Data[1], mr.Data[2], mr.Data[3]);
            var group = FilterWidthCodec.GroupForModeByte(key.mode);
            if (group == FilterWidthCodec.Group.None)
            {
                SetIfWidth(vfo, "");
                NoteWidthFor(vfo, key, null);
                return;
            }
            var widthFrame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubIfWidth);
            var wr = await _bus.TransactAsync(widthFrame, CivProtocol.CmdMenu, cancellationToken: ct);
            if (wr == null || wr.Cmd != CivProtocol.CmdMenu || wr.Data.Length < 2 || wr.Data[0] != CivProtocol.SubIfWidth)
                return;
            int hz = FilterWidthCodec.CodeToHz(group, CivProtocol.BcdByte(wr.Data[1]));
            if (hz < 0) return;
            SetIfWidth(vfo, hz.ToString());
            NoteWidthFor(vfo, key, hz);
        }

        /// <summary>
        /// With X-Watch on and both VFOs on the same band (cross-band, the peek
        /// reads the width), borrow the receiver once for the watch VFO's width
        /// when neither the operating VFO nor a peek has told us it: at switch-on,
        /// or after its mode or FIL slot changed to a pair not seen before. Just
        /// the select, two reads and the hand-back, about a tenth of a second
        /// of audio dip. Never during TX (the caller guards).
        /// </summary>
        private async Task MaybeBorrowWatchWidthAsync(CancellationToken ct)
        {
            if (!_crossBandPeek || !_watchInRange)
                return;
            RadioVfo active = ActiveVfo;
            RadioVfo watch = active == RadioVfo.A ? RadioVfo.B : RadioVfo.A;
            int i = VfoIndex(watch);
            if (_modeFilSeen[i] is not { } seen || _widthKnownFor[i] == seen)
                return;
            long now = Environment.TickCount64;
            if (now < _watchBorrowAfterTicks)
                return;
            _watchBorrowAfterTicks = now + WatchBorrowRetryMs;

            await _peekGate.WaitAsync(ct);
            try
            {
                if (await RawSelectVfoAsync(watch, ct))
                    await ReadBorrowedWidthAsync(watch, ct);
            }
            finally
            {
                // As the peek: always hand the receiver back, with retries.
                try
                {
                    for (int n = 0; n < 3 && !await RawSelectVfoAsync(active, ct); n++)
                        await DelayQuiet(30, ct);
                }
                finally
                {
                    _peekGate.Release();
                }
            }
            _logger.LogInformation("[CivRadioController] Borrowed VFO {Vfo} for its IF width: {Width}",
                watch, watch == RadioVfo.A ? _state.IfWidthA : _state.IfWidthB);
        }

        /// <summary>Read the attenuator (command 11) as its raw byte. -1 on a miss; 0x20 = 20 dB.</summary>
        private async Task<int> ReadAttenuatorRawAsync(CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, CivProtocol.CmdAttenuator);
            var reply = await TransactAsync(frame, CivProtocol.CmdAttenuator, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.CmdAttenuator || reply.Data.Length < 1)
                return -1;
            return reply.Data[0];
        }

        /// <summary>Close the port and leave it closed until <see cref="ConnectAsync"/> or a power on.</summary>
        public async Task DisconnectAsync()
        {
            _keptOff = true;
            await _linkGate.WaitAsync();
            try
            {
                if (!_keptOff) return; // Connect was pressed meanwhile
                await _bus.CloseAsync();
                await SetConnectedAsync(false);
                _state.ConnectionStatusText = "Disconnected. Press Connect to use the radio again.";
                _logger.LogInformation("[CivRadioController] Link closed by the operator; the port stays closed until Connect");
            }
            finally { _linkGate.Release(); }
        }

        // Per-VFO addressing (block 5): the operating (active) VFO keeps the
        // hardware-proven operating commands 03/05 — frequency is also the poll
        // loop's liveness signal, so it must never regress to an unproven path.
        // The *other* VFO is reached without disturbing operation via 25 01
        // (unselected). If 25 is unsupported, only the watch VFO goes blank; the
        // link and the operating VFO are unaffected.

        public async Task<long> GetFrequencyHzAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
        {
            if (vfo != ActiveVfo)
                return await ReadFrequencyBySelectorAsync(CivProtocol.VfoUnselected, cancellationToken); // 25 01
            long hz = await ReadOperatingFrequencyAsync(cancellationToken); // command 03
            return hz > 0 ? hz : -1; // an empty memory channel has no frequency to give
        }

        /// <summary>
        /// Read the operating VFO frequency (command 03). -1 on any miss, and
        /// <see cref="EmptyChannelHz"/> when the radio is on an empty memory channel.
        /// It then answers <c>03 FF</c> (measured on an IC-7300MK2, 2026-12-27) and
        /// everything else as usual, so the link is up. Counted as a miss, it dropped
        /// the link and kept it down until someone changed channel on the radio.
        /// </summary>
        private async Task<long> ReadOperatingFrequencyAsync(CancellationToken cancellationToken)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, CivProtocol.CmdReadFrequency);
            var reply = await TransactAsync(frame, CivProtocol.CmdReadFrequency, cancellationToken: cancellationToken);
            if (reply != null && CivProtocol.IsEmptyChannelReply(reply))
                return EmptyChannelHz;
            if (reply == null || reply.Cmd != CivProtocol.CmdReadFrequency || reply.Data.Length < 5)
                return -1;
            return CivProtocol.DecodeBcd(reply.Data.AsSpan(0, 5));
        }

        private const long EmptyChannelHz = 0;

        /// <summary>
        /// Read a VFO frequency by selected/unselected selector (command 25).
        /// Reply is <c>25 &lt;sel&gt; &lt;5 BCD LE&gt;</c>; -1 on any miss.
        /// </summary>
        private async Task<long> ReadFrequencyBySelectorAsync(byte sel, CancellationToken cancellationToken)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdVfoFrequency, sel);
            var reply = await TransactAsync(frame, CivProtocol.CmdVfoFrequency, cancellationToken: cancellationToken);
            // Reply body: 25 <sel> <5 BCD> → Data = [sel, b0..b4].
            if (reply == null || reply.Cmd != CivProtocol.CmdVfoFrequency
                || reply.Data.Length < 6 || reply.Data[0] != sel)
                return -1;
            return CivProtocol.DecodeBcd(reply.Data.AsSpan(1, 5));
        }

        public async Task<bool> SetFrequencyHzAsync(RadioVfo vfo, long frequencyHz, CancellationToken cancellationToken = default)
        {
            var bcd = CivProtocol.EncodeBcd(frequencyHz, 5);
            byte[] body;
            if (vfo == ActiveVfo)
            {
                // Operating VFO — command 05 (proven).
                body = new byte[1 + bcd.Length];
                body[0] = CivProtocol.CmdSetFrequency;
                Array.Copy(bcd, 0, body, 1, bcd.Length);
            }
            else
            {
                // Other VFO — command 25 01, without switching the operating VFO.
                body = new byte[2 + bcd.Length];
                body[0] = CivProtocol.CmdVfoFrequency;
                body[1] = CivProtocol.VfoUnselected;
                Array.Copy(bcd, 0, body, 2, bcd.Length);
            }

            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, body);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.AckOk)
            {
                if (vfo == RadioVfo.A) _state.FrequencyA = frequencyHz;
                else _state.FrequencyB = frequencyHz;
                return true;
            }
            _logger.LogWarning("[CivRadioController] Set frequency {Hz} Hz was not acknowledged", frequencyHz);
            return false;
        }

        /// <summary>
        /// The VFO the radio is currently operating on, tracked from our own 07
        /// sends (there is no CI-V read for the active VFO). Maps
        /// <see cref="RadioStateService.ActiveVfo"/> (0=A/1=B) to <see cref="RadioVfo"/>.
        /// Front-panel A/B presses are the one known desync — a poll can't detect them.
        /// </summary>
        private RadioVfo ActiveVfo => _state.ActiveVfo == 1 ? RadioVfo.B : RadioVfo.A;

        private static int VfoIndex(RadioVfo vfo) => vfo == RadioVfo.B ? 1 : 0;

        private void SetVfoFrequency(RadioVfo vfo, long hz)
        {
            if (vfo == RadioVfo.A) _state.FrequencyA = hz; else _state.FrequencyB = hz;
        }

        private static bool IsCwMode(string? mode)
            => mode != null && mode.StartsWith("CW", StringComparison.OrdinalIgnoreCase);

        private void SetVfoMode(RadioVfo vfo, string mode)
        {
            if (vfo == RadioVfo.A) _state.ModeA = mode; else _state.ModeB = mode;
        }

        // -- Mode (Phase 3 blocks 2 + 5) ---------------------------------------
        //
        // Block 5 folds the former two-frame 06 + 1A 06 dance into the single
        // atomic command 26, which carries <mode> <data> <filter> together and
        // addresses either VFO via the selected/unselected selector. Mode reads
        // are best-effort in the poll loop (a miss never drops the link), so
        // unlike frequency there's no need to keep the legacy 04 path.

        public async Task<string> GetModeAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
        {
            byte sel = SelectorFor(vfo);
            var m = await ReadVfoModeRawAsync(sel, cancellationToken);
            if (!m.ok)
                return vfo == RadioVfo.A ? (_state.ModeA ?? "") : (_state.ModeB ?? "");
            return NameForMode(m.mode, m.data != 0);
        }

        public async Task SetModeAsync(RadioVfo vfo, string mode, CancellationToken cancellationToken = default)
        {
            if (!ModeNameToIcom.TryGetValue(mode, out var target))
            {
                // Modes with no IC-7300 CI-V equivalent (PSK, FM-N, AM-N, …).
                _logger.LogWarning("[CivRadioController] Unsupported mode '{Mode}' — ignored", mode);
                return;
            }

            if (!RadioProfile.OrDefault(ModelId).HasMode(mode))
            {
                _logger.LogWarning("[CivRadioController] {Model} has no mode '{Mode}' — ignored", ModelId, mode);
                return;
            }

            byte sel = SelectorFor(vfo);

            // Preserve the VFO's current filter (FIL1/2/3); default FIL1 if it
            // can't be read. In command 26 the filter is always 1–3 (unlike the
            // 1A 06 form where it was 00 when data was off).
            byte filter = 0x01;
            var cur = await ReadVfoModeRawAsync(sel, cancellationToken);
            if (cur.ok && cur.filter is >= 0x01 and <= 0x03) filter = cur.filter;
            if (target.BaseByte == ModeByteWfm) filter = 0x01;  // WFM is always FIL1 (IC-7100 manual, p. 20-11)

            byte dataByte = target.Data ? (byte)0x01 : (byte)0x00;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdVfoMode, sel, target.BaseByte, dataByte, filter);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
            {
                _logger.LogWarning("[CivRadioController] Set mode '{Mode}' (26) was not acknowledged", mode);
                return;
            }

            var name = NameForMode(target.BaseByte, target.Data);
            if (vfo == RadioVfo.A) _state.ModeA = name; else _state.ModeB = name;
        }

        /// <summary>
        /// Read a VFO's mode/data/filter (command 26). Reply is
        /// <c>26 &lt;sel&gt; &lt;mode&gt; &lt;data&gt; &lt;filter&gt;</c>;
        /// <c>ok=false</c> on any miss.
        /// </summary>
        private async Task<(bool ok, byte mode, byte data, byte filter)> ReadVfoModeRawAsync(
            byte sel, CancellationToken cancellationToken)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdVfoMode, sel);
            var reply = await TransactAsync(frame, CivProtocol.CmdVfoMode, cancellationToken: cancellationToken);
            // Reply body: 26 <sel> <mode> <data> <filter> → Data = [sel, mode, data, filter].
            if (reply == null || reply.Cmd != CivProtocol.CmdVfoMode
                || reply.Data.Length < 4 || reply.Data[0] != sel)
                return (false, 0, 0, 0);
            return (true, reply.Data[1], reply.Data[2], reply.Data[3]);
        }

        /// <summary>Map an A/B target to the 25/26 selected(00)/unselected(01) byte.</summary>
        private byte SelectorFor(RadioVfo vfo)
            => vfo == ActiveVfo ? CivProtocol.VfoSelected : CivProtocol.VfoUnselected;

        private const byte ModeByteWfm = 0x06;  // receive only
        private const byte ModeByteDv = 0x17;

        // CI-V base-mode byte (+ DATA flag) → the display strings already spoken
        // by RadioStateService, the web mode dropdown, voice, and rigctld. The
        // "-U"/"-L" suffix follows the existing UI vocabulary — CW normal is
        // shown as "CW-U" and CW-R as "CW-L"; RTTY normal as "RTTY-L", RTTY-R
        // as "RTTY-U". Data variants: USB-D→"DATA-U", LSB-D→"DATA-L",
        // FM-D→"DATA-FM". The CW suffixes are names, not sidebands: on the
        // IC-7300 the CW-normal BFO sits above the signal, so the tone follows
        // the dial - the opposite of Yaesu's CW-U. Anything that needs the
        // physics (CwReaderService.IsLowerSideband) must not read it off the
        // name.
        internal static string NameForMode(byte baseByte, bool data) => baseByte switch
        {
            0x00 => data ? "DATA-L" : "LSB",
            0x01 => data ? "DATA-U" : "USB",
            0x02 => "AM",   // AM-data has no distinct UI string; report as AM
            0x03 => "CW-U",
            0x04 => "RTTY-L",
            0x05 => data ? "DATA-FM" : "FM",
            ModeByteWfm => "WFM",
            0x07 => "CW-L",
            0x08 => "RTTY-U",
            ModeByteDv => "DV",
            _ => $"?{baseByte:X2}",
        };

        // Display string → (base-mode byte, DATA flag). Covers every mode the
        // IC-7300 exposes over CI-V, and the IC-7100's WFM and DV, which
        // RadioProfile.HasMode stops going to any other radio; Yaesu-only strings (PSK, FM-N, AM-N,
        // DATA-FM-N) are intentionally absent and rejected by SetModeAsync.
        private static readonly Dictionary<string, (byte BaseByte, bool Data)> ModeNameToIcom =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["LSB"] = (0x00, false),
                ["USB"] = (0x01, false),
                ["AM"] = (0x02, false),
                ["CW-U"] = (0x03, false), ["CW"] = (0x03, false),
                ["RTTY-L"] = (0x04, false), ["RTTY"] = (0x04, false),
                ["FM"] = (0x05, false),
                ["CW-L"] = (0x07, false), ["CW-R"] = (0x07, false),
                ["RTTY-U"] = (0x08, false), ["RTTY-R"] = (0x08, false),
                ["DATA-L"] = (0x00, true),
                ["DATA-U"] = (0x01, true),
                ["DATA-FM"] = (0x05, true),
                ["WFM"] = (ModeByteWfm, false),
                ["DV"] = (ModeByteDv, false),
            };

        // -- Meters (Phase 3 blocks 3–4) ---------------------------------------

        public async Task<int> ReadSMeterAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
        {
            // Command 15 02, level 0–255 as two big-endian BCD bytes
            // (00 00=S0, 01 20=S9, 02 41=S9+60 dB).
            int level = await ReadMeterAsync(CivProtocol.SubSMeter, cancellationToken);
            if (level < 0)
                return vfo == RadioVfo.A ? (_state.SMeterA ?? 0) : (_state.SMeterB ?? 0);
            return level;
        }

        public async Task<bool?> ReadSquelchOpenAsync(CancellationToken cancellationToken = default)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdReadMeter, CivProtocol.SubSquelchStatus);
            var reply = await TransactAsync(frame, CivProtocol.CmdReadMeter, cancellationToken: cancellationToken);
            // Reply body is 15 01 <00 or 01>: Data = [01, state].
            if (reply == null || reply.Cmd != CivProtocol.CmdReadMeter
                || reply.Data.Length < 2 || reply.Data[0] != CivProtocol.SubSquelchStatus)
                return null;
            return reply.Data[1] == 0x01;
        }

        /// <summary>
        /// Read one meter from the 15 family (S-meter 02, Po 11, SWR 12). All
        /// share the same reply shape — 15 &lt;sub&gt; &lt;d1&gt; &lt;d2&gt; with a
        /// 0–255 big-endian BCD level. Returns -1 on any miss (wrong sub, short
        /// frame, no reply) so callers can decide the fallback.
        /// </summary>
        private async Task<int> ReadMeterAsync(byte sub, CancellationToken cancellationToken)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdReadMeter, sub);
            var reply = await TransactAsync(frame, CivProtocol.CmdReadMeter, cancellationToken: cancellationToken);
            // Reply body is 15 <sub> <d1> <d2>: Data = [sub, d1, d2].
            if (reply == null || reply.Cmd != CivProtocol.CmdReadMeter
                || reply.Data.Length < 3 || reply.Data[0] != sub)
                return -1;
            return CivProtocol.BcdByte(reply.Data[1]) * 100 + CivProtocol.BcdByte(reply.Data[2]);
        }

        // -- PTT / TX status + TX meters (Phase 3 block 4) ---------------------

        // The poll loop keeps _state.IsTransmitting live (via PollTransmitAsync),
        // so on-demand callers (rigctld, voice) get the cached value cheaply
        // rather than firing another bus transaction at ~7 Hz.
        public Task<bool> GetTransmitAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_state.IsTransmitting);

        /// <summary>
        /// How long after an acknowledged PTT command a poll reading that
        /// disagrees with it is ignored (IWC D#51). A 1C 00 read queued just
        /// before the command can answer with the old state; written straight
        /// into the cache it made get_ptt say "RX" while JS8Call's Tune was on,
        /// and JS8Call then sent set_ptt 0 about 150 ms after set_ptt 3.
        /// </summary>
        internal const int PttHoldMs = 1000;

        /// <summary>How many times "PTT off" is sent straight away before the poll loop takes over.</summary>
        internal const int RxImmediateTries = 3;

        // The last acknowledged PTT command: -1 none, 0 RX, 1 TX; and when (TickCount64).
        private int _pttCommanded = -1;
        private long _pttCommandedAt;
        // "PTT off" was asked for but the radio never acknowledged it (IWC D#51).
        // The poll loop keeps sending it, first thing each loop and first thing
        // after a reconnect, until the radio says RX.
        private volatile bool _rxReleasePending;
        internal Func<long> PttClock { get; set; } = () => Environment.TickCount64;

        /// <summary>Whether IWC is still trying to get the radio back to receive.</summary>
        internal bool RxReleasePending => _rxReleasePending;

        // Null in tests. Says no while another radio is connected.
        private readonly ConnectedRadios? _connected;

        public string? TransmitRefusal => _connected?.Refusal() ?? _netTransmit.Refusal;
        public string? VoxRefusal => _bus.NetworkAddress == null ? _connected?.Refusal() : NetworkTransmitGuard.VoxRefused;

        /// <summary>See <see cref="IRadioController.GetNetworkTransmitAsync"/>.</summary>
        public async Task<NetworkTransmitStatus> GetNetworkTransmitAsync(bool setTimer, CancellationToken cancellationToken = default)
        {
            var item = RadioProfile.ForModel(ModelId)?.CivTimeOutTimerItem;
            bool connected = IsConnected;
            string? problem = null;
            if (setTimer)
            {
                if (!connected) problem = "The radio isn't connected.";
                else if (_bus.NetworkAddress == null) problem = "IWC isn't connected to the radio over the network, so there is no need.";
                else if (item is not int number) problem = NetworkTransmitGuard.NotProved(ModelId);
                else if (await WriteMenuItemAsync(number, [NetworkTransmitGuard.ShortestTimer], cancellationToken) != true)
                    problem = "The radio didn't accept the change. Try again.";
                else _logger.LogInformation("[CivRadioController] CI-V Time-Out Timer set to 3 minutes, as asked for in Settings");
            }
            if (connected) await _netTransmit.RefreshAsync(_radioAddress, cancellationToken);
            return new(connected && _bus.NetworkAddress != null, item != null, _netTransmit.TimerMinutes, connected ? _netTransmit.Refusal : null, problem);
        }

        public async Task SetTransmitAsync(bool transmit, CancellationToken cancellationToken = default)
        {
            if (transmit) _rxReleasePending = false; // a new key-up replaces an unfinished release

            int tries = transmit ? 1 : RxImmediateTries;
            for (int i = 0; i < tries; i++)
            {
                if (await SendPttAsync(transmit, cancellationToken))
                {
                    if (!transmit && i > 0)
                        _logger.LogInformation("[CivRadioController] Set PTT RX acknowledged on try {Try}", i + 1);
                    return;
                }
                if (cancellationToken.IsCancellationRequested) break;
            }

            if (transmit)
            {
                _logger.LogWarning("[CivRadioController] Set PTT TX was not acknowledged");
                // Over the network it may have arrived and only the answer been lost. Nobody
                // has been told the radio is transmitting, so make sure that it isn't.
                if (_bus.NetworkAddress != null && _netTransmit.Refusal == null) _rxReleasePending = true;
            }
            else
            {
                _rxReleasePending = true;
                _logger.LogWarning("[CivRadioController] Set PTT RX was not acknowledged; IWC will keep sending RX until the radio answers");
            }
        }

        /// <summary>
        /// Send 1C 00 01/00 once. True if the radio acknowledged it, and then
        /// the cache follows the command and the hold starts.
        /// </summary>
        private async Task<bool> SendPttAsync(bool transmit, CancellationToken cancellationToken)
        {
            // Software PTT: command 1C 00 with a data byte (01=TX, 00=RX).
            byte v = transmit ? (byte)0x01 : (byte)0x00;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdTransmit, CivProtocol.SubTxStatus, v);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply == null || reply.Cmd != CivProtocol.AckOk) return false;

            Volatile.Write(ref _pttCommandedAt, PttClock());
            Volatile.Write(ref _pttCommanded, transmit ? 1 : 0);
            if (!transmit) _rxReleasePending = false;
            _state.IsTransmitting = transmit;
            return true;
        }

        /// <summary>
        /// The poll loop's first step each loop: if "PTT off" is still owed,
        /// send it once more. Runs on the poll loop, so the bus never skips it
        /// while the radio is silent.
        /// </summary>
        internal async Task SendPendingRxAsync(CancellationToken cancellationToken)
        {
            if (!_rxReleasePending) return;
            if (await SendPttAsync(false, cancellationToken))
                _logger.LogInformation("[CivRadioController] Set PTT RX acknowledged after retrying; the radio is back on receive");
        }

        /// <summary>
        /// The poll loop's TX/RX step: read 1C 00 and update the cache, unless
        /// the reading disagrees with a PTT command acknowledged in the last
        /// <see cref="PttHoldMs"/>. Returns the state the cache now holds.
        /// </summary>
        internal async Task<bool> PollTransmitAsync(CancellationToken cancellationToken)
        {
            bool? read = await ReadTransmitRawAsync(cancellationToken);
            if (read is not bool transmitting) return _state.IsTransmitting; // a miss keeps the last state

            // The radio says RX: nothing is owed any more.
            if (!transmitting && _rxReleasePending)
            {
                _rxReleasePending = false;
                _logger.LogInformation("[CivRadioController] The radio reports RX; PTT release done");
            }

            int commanded = Volatile.Read(ref _pttCommanded);
            bool held = commanded >= 0
                && (transmitting ? 1 : 0) != commanded
                && PttClock() - Volatile.Read(ref _pttCommandedAt) < PttHoldMs;
            if (!held) _state.IsTransmitting = transmitting; // broadcasts on change
            return _state.IsTransmitting;
        }

        /// <summary>
        /// Read the transmit state (command 1C 00, no data byte). Null on a
        /// miss so a dropped frame never spuriously flips TX/RX.
        /// </summary>
        private async Task<bool?> ReadTransmitRawAsync(CancellationToken cancellationToken)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdTransmit, CivProtocol.SubTxStatus);
            var reply = await TransactAsync(frame, CivProtocol.CmdTransmit, cancellationToken: cancellationToken);
            // Reply body is 1C 00 <status>: Data = [00, status].
            if (reply != null && reply.Cmd == CivProtocol.CmdTransmit
                && reply.Data.Length >= 2 && reply.Data[0] == CivProtocol.SubTxStatus)
                return reply.Data[1] != 0;
            return null;
        }

        // -- Antenna tuner (CI-V 1C 01) ----------------------------------------

        /// <summary>
        /// Read the antenna-tuner state (command 1C 01, no data byte):
        /// 0=OFF, 1=ON, 2=TUNING. -1 on any miss. The poll loop keeps
        /// _state.AtuEnabled / _state.AtuTuning live from this.
        /// </summary>
        public async Task<int> GetTunerAsync(CancellationToken cancellationToken = default)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdTransmit, CivProtocol.SubTuner);
            var reply = await TransactAsync(frame, CivProtocol.CmdTransmit, cancellationToken: cancellationToken);
            // Reply body is 1C 01 <status>: Data = [01, status].
            if (reply != null && reply.Cmd == CivProtocol.CmdTransmit
                && reply.Data.Length >= 2 && reply.Data[0] == CivProtocol.SubTuner)
                return reply.Data[1];
            return -1;
        }

        public async Task SetTunerAsync(int state, CancellationToken cancellationToken = default)
        {
            if (state < 0 || state > 2) return;
            byte v = (byte)state;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdTransmit, CivProtocol.SubTuner, v);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.AckOk)
            {
                // 00=OFF, 01=ON, 02=start tuning. A tuning cycle leaves the tuner
                // ON when it finishes; reflect "enabled" for both 01 and 02.
                _state.AtuEnabled = state != CivProtocol.TunerOff;
                _state.AtuTuning = state == CivProtocol.TunerTune;
            }
            else
            {
                _logger.LogWarning("[CivRadioController] Set tuner {State} was not acknowledged", state);
            }
        }

        // -- RF output power set (CI-V 14 0A) ----------------------------------

        /// <summary>
        /// Read RF output power (command 14 0A). The reply carries a 0–255 level
        /// as two big-endian BCD bytes (same form as the 15-family meters); we
        /// return it as a 0–100 % value. -1 on any miss.
        /// </summary>
        public async Task<int> GetRfPowerPercentAsync(CancellationToken cancellationToken = default)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSetLevel, CivProtocol.SubRfPower);
            var reply = await TransactAsync(frame, CivProtocol.CmdSetLevel, cancellationToken: cancellationToken);
            // Reply body is 14 0A <d1> <d2>: Data = [0A, d1, d2].
            if (reply == null || reply.Cmd != CivProtocol.CmdSetLevel
                || reply.Data.Length < 3 || reply.Data[0] != CivProtocol.SubRfPower)
                return -1;
            int level = CivProtocol.BcdByte(reply.Data[1]) * 100 + CivProtocol.BcdByte(reply.Data[2]);
            return (int)Math.Round(Math.Clamp(level, 0, 255) * 100.0 / 255.0);
        }

        /// <summary>
        /// Set RF output power (command 14 0A). The 0–100 % level is scaled to the
        /// radio's 0–255 range and sent as two big-endian BCD bytes.
        /// </summary>
        public async Task SetRfPowerPercentAsync(int percent, CancellationToken cancellationToken = default)
        {
            int level = (int)Math.Round(Math.Clamp(percent, 0, 100) * 255.0 / 100.0);
            byte d1 = (byte)(level / 100);                    // 0–2: a single BCD digit is its own value
            int rem = level % 100;
            byte d2 = (byte)(((rem / 10) << 4) | (rem % 10)); // packed BCD of the low two digits
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSetLevel, CivProtocol.SubRfPower, d1, d2);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set RF power {Percent}% (level {Level}) was not acknowledged",
                    percent, level);
        }

        // -- AF (volume) level (CI-V 14 01) ------------------------------------
        // Receiver-wide 0–255 audio level; same 14-family form as RF power/PBT.

        public Task<int> GetAfGainAsync(CancellationToken cancellationToken = default)
            => ReadLevel14Async(CivProtocol.SubAfGain, cancellationToken);

        public Task SetAfGainAsync(int value, CancellationToken cancellationToken = default)
            => WriteLevel14Async(CivProtocol.SubAfGain, value, "AF gain", cancellationToken);

        // -- Twin PBT (CI-V 14 07 / 14 08) -------------------------------------
        // Same wire form as RF power (14 0A): two big-endian BCD bytes 00 00–02 55
        // where 01 28 (=128) is centre. Read and write share one helper each.

        public Task<int> GetPbtInnerAsync(CancellationToken cancellationToken = default)
            => ReadLevel14Async(CivProtocol.SubPbtInner, cancellationToken);

        // The state follows a set at once, so the passband box moves with
        // the knob rather than at the next poll.
        public async Task SetPbtInnerAsync(int value, CancellationToken cancellationToken = default)
        {
            await WriteLevel14Async(CivProtocol.SubPbtInner, value, "PBT inner", cancellationToken);
            _state.PbtInner = Math.Clamp(value, 0, 255);
        }

        public Task<int> GetPbtOuterAsync(CancellationToken cancellationToken = default)
            => ReadLevel14Async(CivProtocol.SubPbtOuter, cancellationToken);

        public async Task SetPbtOuterAsync(int value, CancellationToken cancellationToken = default)
        {
            await WriteLevel14Async(CivProtocol.SubPbtOuter, value, "PBT outer", cancellationToken);
            _state.PbtOuter = Math.Clamp(value, 0, 255);
        }

        /// <summary>
        /// Read a 14-family level (command 14 &lt;sub&gt;). The reply carries a
        /// 0–255 value as two big-endian BCD bytes. Returns -1 on any miss.
        /// </summary>
        private async Task<int> ReadLevel14Async(byte sub, CancellationToken cancellationToken)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSetLevel, sub);
            var reply = await TransactAsync(frame, CivProtocol.CmdSetLevel, cancellationToken: cancellationToken);
            // Reply body is 14 <sub> <d1> <d2>: Data = [sub, d1, d2].
            if (reply == null || reply.Cmd != CivProtocol.CmdSetLevel
                || reply.Data.Length < 3 || reply.Data[0] != sub)
                return -1;
            return CivProtocol.BcdByte(reply.Data[1]) * 100 + CivProtocol.BcdByte(reply.Data[2]);
        }

        /// <summary>
        /// Write a 14-family level (command 14 &lt;sub&gt;) as two big-endian BCD
        /// bytes. The value is clamped to 0–255.
        /// </summary>
        private async Task WriteLevel14Async(byte sub, int value, string what, CancellationToken cancellationToken)
        {
            int level = Math.Clamp(value, 0, 255);
            byte d1 = (byte)(level / 100);                    // 0–2: a single BCD digit is its own value
            int rem = level % 100;
            byte d2 = (byte)(((rem / 10) << 4) | (rem % 10)); // packed BCD of the low two digits
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSetLevel, sub, d1, d2);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set {What} to {Level} was not acknowledged", what, level);
        }

        // -- RX controls (receiver-wide) ---------------------------------------
        // 14-family levels reuse the shared BCD helpers; the 16-family functions
        // and the attenuator get their own small read/write helpers below.

        public Task<int> GetRfGainAsync(CancellationToken ct = default) => ReadLevel14Async(CivProtocol.SubRfGain, ct);
        public Task SetRfGainAsync(int value, CancellationToken ct = default) => WriteLevel14Async(CivProtocol.SubRfGain, value, "RF gain", ct);
        public Task<int> GetSquelchAsync(CancellationToken ct = default) => ReadLevel14Async(CivProtocol.SubSquelch, ct);
        public Task SetSquelchAsync(int value, CancellationToken ct = default) => WriteLevel14Async(CivProtocol.SubSquelch, value, "squelch", ct);
        public Task<int> GetNrLevelAsync(CancellationToken ct = default) => ReadLevel14Async(CivProtocol.SubNrLevel, ct);
        public Task SetNrLevelAsync(int value, CancellationToken ct = default) => WriteLevel14Async(CivProtocol.SubNrLevel, value, "NR level", ct);
        public Task<int> GetNbLevelAsync(CancellationToken ct = default) => ReadLevel14Async(CivProtocol.SubNbLevel, ct);
        public Task SetNbLevelAsync(int value, CancellationToken ct = default) => WriteLevel14Async(CivProtocol.SubNbLevel, value, "NB level", ct);
        public Task<int> GetNotchPositionAsync(CancellationToken ct = default) => ReadLevel14Async(CivProtocol.SubNotchPos, ct);
        public Task SetNotchPositionAsync(int value, CancellationToken ct = default) => WriteLevel14Async(CivProtocol.SubNotchPos, value, "notch position", ct);

        private bool HasExternalPreamp => RadioProfile.ForModel(ModelId)?.HasExternalPreamp == true;

        // The external preamp bit (0 or 2) as last read from 16 02 on a radio
        // that has one, so a write that can't read first still keeps it.
        private int _externalPreampBit;

        /// <summary>
        /// The internal preamp: 0 OFF, 1 P.AMP1, 2 P.AMP2. On a radio with an
        /// external preamp in the same command (IC-9700) only bit 0 is the
        /// internal one, so 02 (external only) reads as OFF and 03 as on.
        /// </summary>
        public async Task<int> GetPreampAsync(CancellationToken ct = default)
        {
            int raw = await ReadFunc16Async(CivProtocol.SubPreamp, ct);
            if (raw < 0 || !HasExternalPreamp) return raw;
            _externalPreampBit = raw & 0x02;
            return raw & 0x01;
        }

        public async Task SetPreampAsync(int value, CancellationToken ct = default)
        {
            if (!HasExternalPreamp)
            {
                await WriteFunc16Async(CivProtocol.SubPreamp, Math.Clamp(value, 0, 2), "preamp", ct);
                return;
            }
            // Read first, so an external preamp switched on at the radio since
            // the last poll stays on.
            await GetPreampAsync(ct);
            await WriteFunc16Async(CivProtocol.SubPreamp, (value > 0 ? 0x01 : 0x00) | _externalPreampBit, "preamp", ct);
        }
        public Task<int> GetAgcAsync(CancellationToken ct = default) => ReadFunc16Async(CivProtocol.SubAgc, ct);
        public Task SetAgcAsync(int value, CancellationToken ct = default) => WriteFunc16Async(CivProtocol.SubAgc, Math.Clamp(value, 1, 3), "AGC", ct);

        public async Task<bool> GetNoiseBlankerAsync(CancellationToken ct = default) => await ReadFunc16Async(CivProtocol.SubNoiseBlanker, ct) == 1;
        public Task SetNoiseBlankerAsync(bool on, CancellationToken ct = default) => WriteFunc16Async(CivProtocol.SubNoiseBlanker, on ? 1 : 0, "noise blanker", ct);
        public async Task<bool> GetNoiseReductionAsync(CancellationToken ct = default) => await ReadFunc16Async(CivProtocol.SubNoiseReduction, ct) == 1;
        public Task SetNoiseReductionAsync(bool on, CancellationToken ct = default) => WriteFunc16Async(CivProtocol.SubNoiseReduction, on ? 1 : 0, "noise reduction", ct);
        public async Task<bool> GetAutoNotchAsync(CancellationToken ct = default) => await ReadFunc16Async(CivProtocol.SubAutoNotch, ct) == 1;
        public Task SetAutoNotchAsync(bool on, CancellationToken ct = default) => WriteFunc16Async(CivProtocol.SubAutoNotch, on ? 1 : 0, "auto notch", ct);
        public async Task<bool> GetManualNotchAsync(CancellationToken ct = default) => await ReadFunc16Async(CivProtocol.SubManualNotch, ct) == 1;
        public Task SetManualNotchAsync(bool on, CancellationToken ct = default) => WriteFunc16Async(CivProtocol.SubManualNotch, on ? 1 : 0, "manual notch", ct);
        public Task<int> GetManualNotchWidthAsync(CancellationToken ct = default) => ReadFunc16Async(CivProtocol.SubManualNotchWidth, ct);
        public Task SetManualNotchWidthAsync(int value, CancellationToken ct = default) => WriteFunc16Async(CivProtocol.SubManualNotchWidth, Math.Clamp(value, 0, 2), "manual notch width", ct);
        public Task<int> GetIfFilterShapeAsync(CancellationToken ct = default) => ReadFunc16Async(CivProtocol.SubIfFilterShape, ct);
        public Task SetIfFilterShapeAsync(int value, CancellationToken ct = default) => WriteFunc16Async(CivProtocol.SubIfFilterShape, Math.Clamp(value, 0, 1), "IF filter shape", ct);

        // -- IF passband filter width + FIL slot (CI-V 1A 03 / 26) -------------
        //
        // Width (1A 03) is a single BCD code whose Hz meaning depends on the
        // current mode group — FilterWidthCodec is the one place that mapping
        // lives (mirrored in wwwroot/js/ui/ic7300-if-width.js for the dropdown).
        // The command is receiver-wide, so it reflects the operating VFO's mode;
        // we interpret the code using the requested VFO's own mode group.
        //
        // The FIL slot (1/2/3) rides in the command 26 mode frame, so selecting
        // a slot is a re-send of the current mode/data with the filter byte
        // changed — the mirror of SetModeAsync, which preserves the filter.

        public async Task<int> GetIfFilterWidthHzAsync(RadioVfo vfo, CancellationToken ct = default)
        {
            var group = await ReadModeGroupAsync(vfo, ct);
            if (group == FilterWidthCodec.Group.None)
                return -1;                                   // FM / unknown — no adjustable width
            int code = await ReadMenuByteAsync(CivProtocol.SubIfWidth, ct);
            if (code < 0) return -1;
            int hz = FilterWidthCodec.CodeToHz(group, code);
            if (hz < 0) return -1;
            if (vfo == RadioVfo.A) _state.IfWidthA = hz.ToString(); else _state.IfWidthB = hz.ToString();
            return hz;
        }

        public async Task SetIfFilterWidthHzAsync(RadioVfo vfo, int hz, CancellationToken ct = default)
        {
            var group = await ReadModeGroupAsync(vfo, ct);
            if (group == FilterWidthCodec.Group.None)
            {
                _logger.LogWarning("[CivRadioController] IF width not adjustable in the current mode — ignored");
                return;
            }
            await WriteIfWidthCodeAsync(vfo, group, FilterWidthCodec.HzToCode(group, hz), ct);
        }

        public async Task<IfFilterWidthStep> NudgeIfFilterWidthAsync(RadioVfo vfo, int steps, CancellationToken ct = default)
        {
            var group = await ReadModeGroupAsync(vfo, ct);
            if (group == FilterWidthCodec.Group.None)
            {
                _logger.LogInformation("[CivRadioController] IF width not adjustable in the current mode — nudge ignored");
                return new IfFilterWidthStep(-1, false);
            }

            int code = await ReadMenuByteAsync(CivProtocol.SubIfWidth, ct);
            if (code < 0)
            {
                _logger.LogWarning("[CivRadioController] Could not read the current IF width — nudge ignored");
                return new IfFilterWidthStep(-1, false);
            }

            // Clamped, not wrapped: an operator asking for "narrower" at the
            // bottom of the ladder wants the narrowest, not the widest.
            int next = Math.Clamp(code + steps, 0, FilterWidthCodec.LastCode(group));
            if (next == code)
            {
                // Already at the end. Nothing is written — the width is right,
                // the step is what was refused, and the caller is told so it can
                // say something other than the read-back it just gave.
                _logger.LogInformation("[CivRadioController] IF width already at the {End} of the {Group} ladder",
                    steps > 0 ? "top" : "bottom", group);
                return new IfFilterWidthStep(FilterWidthCodec.CodeToHz(group, code), AtLimit: true);
            }

            await WriteIfWidthCodeAsync(vfo, group, next, ct);
            return new IfFilterWidthStep(FilterWidthCodec.CodeToHz(group, next), AtLimit: false);
        }

        // Shared by the Hz setter and the step nudge. Split out so the nudge does
        // not have to re-read the mode group it has already read — on a 19200 bus
        // shared with the scope, one avoided transaction is worth the helper.
        private async Task WriteIfWidthCodeAsync(
            RadioVfo vfo, FilterWidthCodec.Group group, int code, CancellationToken ct)
        {
            byte bcd = (byte)(((code / 10) << 4) | (code % 10));   // one BCD digit-pair; code ≤ 49
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubIfWidth, bcd);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
            {
                _logger.LogWarning("[CivRadioController] Set IF width code {Code} was not acknowledged", code);
                return;
            }
            int snapped = FilterWidthCodec.CodeToHz(group, code);
            if (vfo == RadioVfo.A) _state.IfWidthA = snapped.ToString(); else _state.IfWidthB = snapped.ToString();
        }

        public async Task<int> GetSelectedFilterAsync(RadioVfo vfo, CancellationToken ct = default)
        {
            var m = await ReadVfoModeRawAsync(SelectorFor(vfo), ct);
            if (!m.ok || m.filter is < 0x01 or > 0x03) return -1;
            if (vfo == RadioVfo.A) _state.SelectedFilterA = m.filter.ToString(); else _state.SelectedFilterB = m.filter.ToString();
            return m.filter;
        }

        public async Task SetSelectedFilterAsync(RadioVfo vfo, int fil, CancellationToken ct = default)
        {
            if (fil is < 1 or > 3)
            {
                _logger.LogWarning("[CivRadioController] Invalid filter slot {Fil} — ignored", fil);
                return;
            }
            byte sel = SelectorFor(vfo);
            var cur = await ReadVfoModeRawAsync(sel, ct);
            if (!cur.ok)
            {
                _logger.LogWarning("[CivRadioController] Could not read current mode to change filter — ignored");
                return;
            }
            // Re-send command 26 with mode/data preserved, only the filter byte changed.
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdVfoMode, sel, cur.mode, cur.data, (byte)fil);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
            {
                _logger.LogWarning("[CivRadioController] Select filter FIL{Fil} (26) was not acknowledged", fil);
                return;
            }
            if (vfo == RadioVfo.A) _state.SelectedFilterA = fil.ToString(); else _state.SelectedFilterB = fil.ToString();
            // Each FIL slot holds its own width. Read it now rather than leave
            // the old one showing until the slow poll comes round (seconds).
            // 1A 03 is receiver-wide, so only the operating VFO's is readable.
            if (vfo == ActiveVfo) await GetIfFilterWidthHzAsync(vfo, ct);
        }

        /// <summary>Read the given VFO's mode and map it to its filter-width group. None on a miss.</summary>
        private async Task<FilterWidthCodec.Group> ReadModeGroupAsync(RadioVfo vfo, CancellationToken ct)
        {
            var m = await ReadVfoModeRawAsync(SelectorFor(vfo), ct);
            return m.ok ? FilterWidthCodec.GroupForModeByte(m.mode) : FilterWidthCodec.Group.None;
        }

        /// <summary>Read a one-byte menu value (1A &lt;sub&gt;) as BCD. Reply is 1A &lt;sub&gt; &lt;byte&gt;. -1 on a miss.</summary>
        private async Task<int> ReadMenuByteAsync(byte sub, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, sub);
            var reply = await TransactAsync(frame, CivProtocol.CmdMenu, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.CmdMenu
                || reply.Data.Length < 2 || reply.Data[0] != sub)
                return -1;
            return CivProtocol.BcdByte(reply.Data[1]);
        }

        // -- RX Tone Control: HPF/LPF audio filter (CI-V 1A 05 <item>) ---------
        //
        // The RX high-pass (low-cut) and low-pass (high-cut) audio filter edges
        // are per-mode menu items in the 1A 05 family. Which item applies is
        // decided by the requested VFO's current mode (SSB/AM/FM/CW/RTTY each own
        // one); SSB-DATA has no Tone Control on the radio, so we report it as
        // unavailable rather than writing a menu item that would be ignored.
        // The wire data is two BCD bytes HH LL; RxToneCodec is the one place the
        // code↔Hz mapping and Through sentinel (0 Hz) live.

        public async Task<(int hpfHz, int lpfHz)> GetRxFilterAsync(RadioVfo vfo, CancellationToken ct = default)
        {
            byte item = (await RxToneItemsForVfoAsync(vfo, ct)).Filter;
            if (item == RxToneUnavailable) return (-1, -1);

            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubRxTone, 0x00, item);
            var reply = await TransactAsync(frame, CivProtocol.CmdMenu, cancellationToken: ct);
            // Reply body: 1A 05 00 <item> HH LL → Data = [05, 00, item, HH, LL].
            if (reply == null || reply.Cmd != CivProtocol.CmdMenu
                || reply.Data.Length < 5 || reply.Data[0] != CivProtocol.SubRxTone
                || reply.Data[2] != item)
                return (-1, -1);
            int hpf = RxToneCodec.HpfCodeToHz(CivProtocol.BcdByte(reply.Data[3]));
            int lpf = RxToneCodec.LpfCodeToHz(CivProtocol.BcdByte(reply.Data[4]));
            return (hpf, lpf);
        }

        public async Task SetRxFilterAsync(RadioVfo vfo, int hpfHz, int lpfHz, CancellationToken ct = default)
        {
            byte item = (await RxToneItemsForVfoAsync(vfo, ct)).Filter;
            if (item == RxToneUnavailable)
            {
                _logger.LogWarning("[CivRadioController] RX Tone Control not available in the current mode — ignored");
                return;
            }

            int hpfCode = RxToneCodec.HpfHzToCode(hpfHz);
            int lpfCode = RxToneCodec.LpfHzToCode(lpfHz);
            byte hh = (byte)(((hpfCode / 10) << 4) | (hpfCode % 10));   // BCD, code ≤ 20
            byte ll = (byte)(((lpfCode / 10) << 4) | (lpfCode % 10));   // BCD, code ≤ 25
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubRxTone, 0x00, item, hh, ll);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set RX filter HPF {Hpf} / LPF {Lpf} Hz was not acknowledged", hpfHz, lpfHz);
        }

        // -- RX Tone Control: Bass/Treble (CI-V 1A 05 <item>) ------------------
        //
        // The same SET > Tone Control > RX menu group as the HPF/LPF pair above,
        // but each shelf is its own single-byte item, so a read or a write costs
        // two transactions rather than one. The wire value is BCD 00–10 meaning
        // −5…+5, hence the constant 5 offset either way.
        //
        // Coverage is narrower than HPF/LPF: the radio has Bass/Treble for SSB,
        // AM and FM only. CW and RTTY have the audio filter but no shelves, and
        // SSB-DATA has neither — those report unavailable instead of a level.
        //
        // BOTH MODELS: items 00 01 – 00 16 are identical on the IC-7300 and the
        // MkII, so nothing here needs to know which radio it is talking to. That
        // stops being true at 00 17. The MkII inserts an SSB-D TBW item there and
        // every later item shifts up by one:
        //
        //                        IC-7300      MkII
        //   SSB-D TBW            (absent)     00 17
        //   AM TX Bass/Treble    00 17/18     00 18/19
        //   FM TX Bass/Treble    00 19/20     00 20/21
        //
        // So if TX Tone Control is ever built, its item numbers MUST be chosen
        // per model — writing the MkII's FM TX Treble to an original IC-7300
        // would land on beep gain limit instead. SSB TX Bass/Treble (00 12/13)
        // is the same on both.

        /// <summary>The level a Bass/Treble wire code of 0–10 represents: −5…+5.</summary>
        private const int RxToneLevelOffset = 5;

        public async Task<(bool available, int bass, int treble)> GetRxToneAsync(RadioVfo vfo, CancellationToken ct = default)
        {
            var items = await RxToneItemsForVfoAsync(vfo, ct);
            if (items.Bass == RxToneUnavailable) return (false, 0, 0);

            int b = await ReadSetMenuByteAsync(0x00, items.Bass, ct);
            int t = await ReadSetMenuByteAsync(0x00, items.Treble, ct);
            if (b < 0 || t < 0) return (false, 0, 0);
            return (true, b - RxToneLevelOffset, t - RxToneLevelOffset);
        }

        public async Task SetRxToneAsync(RadioVfo vfo, int bass, int treble, CancellationToken ct = default)
        {
            var items = await RxToneItemsForVfoAsync(vfo, ct);
            if (items.Bass == RxToneUnavailable)
            {
                _logger.LogWarning("[CivRadioController] RX Bass/Treble not available in the current mode — ignored");
                return;
            }

            await WriteSetMenuByteAsync(0x00, items.Bass,
                Math.Clamp(bass, -5, 5) + RxToneLevelOffset, "RX Bass", ct);
            await WriteSetMenuByteAsync(0x00, items.Treble,
                Math.Clamp(treble, -5, 5) + RxToneLevelOffset, "RX Treble", ct);
        }

        /// <summary>Sentinel item byte meaning "no RX Tone Control in this mode".</summary>
        private const byte RxToneUnavailable = 0xFF;

        /// <summary>The three 1A 05 RX Tone-Control items for one mode; any may be unavailable.</summary>
        private readonly record struct RxToneItems(byte Filter, byte Bass, byte Treble);

        /// <summary>
        /// Map the requested VFO's current mode to its 1A 05 Tone-Control item
        /// bytes (the literal BCD menu numbers). SSB-DATA and any unreadable or
        /// unknown mode yield <see cref="RxToneUnavailable"/> throughout; CW and
        /// RTTY yield an HPF/LPF item but no Bass/Treble, which the radio does
        /// not have for those modes.
        /// </summary>
        private async Task<RxToneItems> RxToneItemsForVfoAsync(RadioVfo vfo, CancellationToken ct)
        {
            var none = new RxToneItems(RxToneUnavailable, RxToneUnavailable, RxToneUnavailable);
            var m = await ReadVfoModeRawAsync(SelectorFor(vfo), ct);
            if (!m.ok) return none;
            return m.mode switch
            {
                // LSB/USB → SSB, but only when it is not the DATA variant.
                0x00 or 0x01 => m.data != 0 ? none : new RxToneItems(0x01, 0x02, 0x03),
                0x02 => new RxToneItems(0x04, 0x05, 0x06),                          // AM
                0x05 => new RxToneItems(0x07, 0x08, 0x09),                          // FM
                0x03 or 0x07 => new RxToneItems(0x10, RxToneUnavailable, RxToneUnavailable), // CW / CW-R
                0x04 or 0x08 => new RxToneItems(0x11, RxToneUnavailable, RxToneUnavailable), // RTTY / RTTY-R
                _ => none,
            };
        }

        // Single source of truth for the 1A 05 HPF/LPF code ↔ Hz mapping. The
        // radio codes each edge in one BCD byte; we surface Hz with 0 = Through
        // (no filtering) as the natural sentinel for both edges.
        //   HPF: code 0 = Through, 1–20 = 100–2000 Hz  (×100, low-cut)
        //   LPF: code 25 = Through, 5–24 = 500–2400 Hz (×100, high-cut)
        private static class RxToneCodec
        {
            public static int HpfCodeToHz(int code)
                => code <= 0 ? 0 : Math.Clamp(code, 1, 20) * 100;

            public static int HpfHzToCode(int hz)
                => hz <= 0 ? 0 : Math.Clamp((int)Math.Round(hz / 100.0), 1, 20);

            public static int LpfCodeToHz(int code)
                => code >= 25 ? 0 : (code < 5 ? 0 : Math.Clamp(code, 5, 24) * 100);

            public static int LpfHzToCode(int hz)
                => hz <= 0 ? 25 : Math.Clamp((int)Math.Round(hz / 100.0), 5, 24);
        }

        // Single source of truth for the CI-V 1A 03 width code ↔ Hz mapping,
        // per mode group. The IC-7300 packs the width into one BCD byte whose
        // meaning depends on the mode: SSB/CW and RTTY share a 50 Hz-stepped low
        // range (codes 0–9 → 50–500 Hz) then a 100 Hz-stepped high range from
        // code 10 (RTTY stops at 2700 Hz, SSB/CW at 3600 Hz); AM is a flat
        // 200 Hz step (codes 0–49 → 200 Hz–10 kHz). FM has no adjustable width.
        private static class FilterWidthCodec
        {
            public enum Group { None, SsbCw, Rtty, Am }

            private static readonly int[] SsbCwHz = BuildStepped(41);  // codes 0..40 → 50..3600
            private static readonly int[] RttyHz  = BuildStepped(32);  // codes 0..31 → 50..2700
            private static readonly int[] AmHz    = BuildAm();          // codes 0..49 → 200..10000

            // Shared SSB/CW/RTTY curve: 0–9 → (c+1)*50, else 600+(c-10)*100.
            private static int[] BuildStepped(int count)
            {
                var a = new int[count];
                for (int c = 0; c < count; c++) a[c] = c <= 9 ? (c + 1) * 50 : 600 + (c - 10) * 100;
                return a;
            }
            private static int[] BuildAm()
            {
                var a = new int[50];
                for (int c = 0; c < 50; c++) a[c] = 200 + c * 200;
                return a;
            }

            private static int[]? Table(Group g) => g switch
            {
                Group.SsbCw => SsbCwHz,
                Group.Rtty  => RttyHz,
                Group.Am    => AmHz,
                _ => null,
            };

            public static Group GroupForModeByte(byte mode) => mode switch
            {
                0x00 or 0x01 or 0x03 or 0x07 => Group.SsbCw,   // LSB/USB/CW/CW-R (+DATA)
                0x04 or 0x08 => Group.Rtty,                    // RTTY/RTTY-R
                0x02 => Group.Am,                              // AM
                _ => Group.None,                               // FM (0x05) / unknown
            };

            /// <summary>Highest valid code for the group; -1 if the group has no width.</summary>
            public static int LastCode(Group g) => (Table(g)?.Length ?? 0) - 1;

            /// <summary>Code → Hz for the group; -1 if the code is out of range or the group has no width.</summary>
            public static int CodeToHz(Group g, int code)
            {
                var t = Table(g);
                return (t == null || code < 0 || code >= t.Length) ? -1 : t[code];
            }

            /// <summary>Nearest valid code for the requested Hz within the group (0 if the group has no width).</summary>
            public static int HzToCode(Group g, int hz)
            {
                var t = Table(g);
                if (t == null) return 0;
                int best = 0, bestErr = int.MaxValue;
                for (int c = 0; c < t.Length; c++)
                {
                    int err = Math.Abs(t[c] - hz);
                    if (err < bestErr) { bestErr = err; best = c; }
                }
                return best;
            }
        }

        /// <summary>Read a 16-family function (16 &lt;sub&gt;). Reply is 16 &lt;sub&gt; &lt;val&gt;. -1 on a miss.</summary>
        private async Task<int> ReadFunc16Async(byte sub, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSetFunc, sub);
            var reply = await TransactAsync(frame, CivProtocol.CmdSetFunc, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.CmdSetFunc
                || reply.Data.Length < 2 || reply.Data[0] != sub)
                return -1;
            return reply.Data[1];
        }

        /// <summary>Write a 16-family function (16 &lt;sub&gt; &lt;val&gt;) and expect an ack.</summary>
        private async Task WriteFunc16Async(byte sub, int value, string what, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSetFunc, sub, (byte)value);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set {What} to {Value} was not acknowledged", what, value);
        }

        // -- Front panel save --------------------------------------------------
        // Only the commands in the radio menu's front panel tables pass; the
        // check is here, at the port, as well as in the callers.

        public async Task<int> ReadPanelSettingAsync(byte command, byte sub, CancellationToken ct = default)
        {
            if (!Services.RadioMenu.RadioKnobs.IsPanelCommand(command, sub)) return -1;
            return command switch
            {
                CivProtocol.CmdSetLevel => await ReadLevel14Async(sub, ct),
                CivProtocol.CmdSetFunc => await ReadFunc16Async(sub, ct),
                CivProtocol.CmdAttenuator => await ReadAttenuatorRawAsync(ct),
                _ => -1,
            };
        }

        public async Task<bool> WritePanelSettingAsync(byte command, byte sub, int value, CancellationToken ct = default)
        {
            if (!Services.RadioMenu.RadioKnobs.IsPanelCommand(command, sub))
            {
                _logger.LogWarning("[CivRadioController] Front panel write {Cmd:X2} {Sub:X2} refused: not a front panel setting", command, sub);
                return false;
            }
            byte[] body = command switch
            {
                CivProtocol.CmdSetLevel => [sub, (byte)(Math.Clamp(value, 0, 255) / 100),
                    (byte)((((Math.Clamp(value, 0, 255) % 100) / 10) << 4) | (Math.Clamp(value, 0, 255) % 10))],
                CivProtocol.CmdSetFunc => [sub, (byte)Math.Clamp(value, 0, 255)],
                _ => [(byte)Math.Clamp(value, 0, 255)],
            };
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, [command, .. body]);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            bool ok = reply != null && reply.Cmd == CivProtocol.AckOk;
            if (!ok)
                _logger.LogWarning("[CivRadioController] Front panel write {Cmd:X2} {Sub:X2} = {Value} was not acknowledged", command, sub, value);
            return ok;
        }

        public async Task<bool> GetAttenuatorAsync(CancellationToken ct = default)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, CivProtocol.CmdAttenuator);
            var reply = await TransactAsync(frame, CivProtocol.CmdAttenuator, cancellationToken: ct);
            // Reply body: 11 <val> → Data = [val]; 0x20 = 20 dB on.
            if (reply == null || reply.Cmd != CivProtocol.CmdAttenuator || reply.Data.Length < 1)
                return false;
            return reply.Data[0] == AttenuatorOnCode;
        }

        public async Task SetAttenuatorAsync(bool on, CancellationToken ct = default)
        {
            byte val = on ? AttenuatorOnCode : CivProtocol.AttOff;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdAttenuator, val);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set attenuator {State} was not acknowledged", on ? "20 dB" : "off");
        }

        // -- CW keyer (CI-V 17 / 14 0C / 14 09 / 14 0F / 16 47) ----------------
        //
        // The memory-keyer send (17) transmits ASCII characters as Morse; the
        // settings ride the shared 14 (level) and 16 (function) helpers. Speed,
        // pitch and break-in delay convert between the operator's natural units
        // (WPM / Hz / dots) and the radio's 0–255 code — CwKeyerCodec owns those
        // linear mappings. These are the IC-7300 equivalents of the Yaesu
        // KY/KS/KP/BI/SD commands the inherited panel used to drive.

        // Characters the IC-7300 memory keyer accepts (17 <ASCII…>). Each keyed
        // byte IS the character's ASCII code; 0x5E ('^') marks "no inter-char
        // space" and is passed through verbatim if the caller includes it.
        private static bool IsCwSendable(char c) =>
            (c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
            c == ' ' || c == '/' || c == '?' || c == '.' || c == '-' || c == ',' ||
            c == ':' || c == '\'' || c == '(' || c == ')' || c == '=' || c == '+' ||
            c == '"' || c == '@' || c == '^';

        public async Task<string> SendCwMessageAsync(string message, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(message)) return "";
            // Keep only sendable characters, cap at the radio's 30-char limit.
            var clean = new string((message ?? "").Where(IsCwSendable).Take(30).ToArray());
            if (clean.Length == 0) return "";

            // Body = 17 followed by one ASCII byte per character.
            var body = new byte[1 + clean.Length];
            body[0] = CivProtocol.CmdCwSend;
            for (int i = 0; i < clean.Length; i++) body[i + 1] = (byte)clean[i];
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, body);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] CW send '{Msg}' was not acknowledged", clean);
            return clean;
        }

        public async Task StopCwAsync(CancellationToken ct = default)
        {
            // 17 FF aborts a message already keying.
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdCwSend, CivProtocol.CwStop);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] CW stop (17 FF) was not acknowledged");
        }

        public async Task<int> GetCwSpeedWpmAsync(CancellationToken ct = default)
        {
            int code = await ReadLevel14Async(CivProtocol.SubCwSpeed, ct);
            return code < 0 ? -1 : CwKeyerCodec.CodeToWpm(code);
        }

        public Task SetCwSpeedWpmAsync(int wpm, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubCwSpeed, CwKeyerCodec.WpmToCode(wpm), "CW speed", ct);

        public async Task<int> GetCwPitchHzAsync(CancellationToken ct = default)
        {
            int code = await ReadLevel14Async(CivProtocol.SubCwPitch, ct);
            return code < 0 ? -1 : CwKeyerCodec.CodeToPitchHz(code);
        }

        public Task SetCwPitchHzAsync(int hz, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubCwPitch, CwKeyerCodec.PitchHzToCode(hz), "CW pitch", ct);

        public async Task<double> GetCwBreakInDelayDotsAsync(CancellationToken ct = default)
        {
            int code = await ReadLevel14Async(CivProtocol.SubCwBreakInDelay, ct);
            return code < 0 ? -1 : CwKeyerCodec.CodeToDots(code);
        }

        public Task SetCwBreakInDelayDotsAsync(double dots, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubCwBreakInDelay, CwKeyerCodec.DotsToCode(dots), "CW break-in delay", ct);

        public Task<int> GetCwBreakInAsync(CancellationToken ct = default)
            => ReadFunc16Async(CivProtocol.SubCwBreakIn, ct);

        public Task SetCwBreakInAsync(int mode, CancellationToken ct = default)
            => WriteFunc16Async(CivProtocol.SubCwBreakIn, Math.Clamp(mode, 0, 2), "CW break-in", ct);

        // Linear code (0–255) ↔ operator-unit mappings for the three CW levels.
        //   Speed : 0–255 = 6–48 WPM
        //   Pitch : 0–255 = 300–900 Hz
        //   Delay : 0–255 = 2.0–13.0 dots
        private static class CwKeyerCodec
        {
            public static int WpmToCode(int wpm)
                => (int)Math.Round((Math.Clamp(wpm, 6, 48) - 6) / 42.0 * 255.0);
            public static int CodeToWpm(int code)
                => (int)Math.Round(6 + Math.Clamp(code, 0, 255) / 255.0 * 42.0);

            public static int PitchHzToCode(int hz)
                => (int)Math.Round((Math.Clamp(hz, 300, 900) - 300) / 600.0 * 255.0);
            public static int CodeToPitchHz(int code)
                => (int)Math.Round(300 + Math.Clamp(code, 0, 255) / 255.0 * 600.0);

            public static int DotsToCode(double dots)
                => (int)Math.Round((Math.Clamp(dots, 2.0, 13.0) - 2.0) / 11.0 * 255.0);
            public static double CodeToDots(int code)
                => Math.Round((2.0 + Math.Clamp(code, 0, 255) / 255.0 * 11.0) * 10.0) / 10.0;
        }

        // -- TX audio chain, VOX and APF ---------------------------------------
        //
        // Everything here is one of the two families already established above,
        // so the only work is the unit conversion the seam promises. Percent ↔
        // 0–255 rounds rather than truncates, so a slider at 50 % comes back as
        // 50 % rather than 49 % after a read-back.

        public async Task<int> GetMicGainPercentAsync(CancellationToken ct = default)
            => RawToPercent(await ReadLevel14Async(CivProtocol.SubMicGain, ct));
        public Task SetMicGainPercentAsync(int percent, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubMicGain, PercentToRaw(percent), "mic gain", ct);

        public async Task<bool> GetSpeechCompressorAsync(CancellationToken ct = default)
            => await ReadFunc16Async(CivProtocol.SubSpeechComp, ct) == 1;
        public Task SetSpeechCompressorAsync(bool on, CancellationToken ct = default)
            => WriteFunc16Async(CivProtocol.SubSpeechComp, on ? 1 : 0, "speech compressor", ct);

        public async Task<int> GetCompressorLevelPercentAsync(CancellationToken ct = default)
            => RawToPercent(await ReadLevel14Async(CivProtocol.SubCompLevel, ct));
        public Task SetCompressorLevelPercentAsync(int percent, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubCompLevel, PercentToRaw(percent), "compressor level", ct);

        public async Task<bool> GetMonitorAsync(CancellationToken ct = default)
            => await ReadFunc16Async(CivProtocol.SubMonitor, ct) == 1;
        public Task SetMonitorAsync(bool on, CancellationToken ct = default)
            => WriteFunc16Async(CivProtocol.SubMonitor, on ? 1 : 0, "TX monitor", ct);

        public async Task<int> GetMonitorLevelPercentAsync(CancellationToken ct = default)
            => RawToPercent(await ReadLevel14Async(CivProtocol.SubMonitorLevel, ct));
        public Task SetMonitorLevelPercentAsync(int percent, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubMonitorLevel, PercentToRaw(percent), "monitor level", ct);

        public async Task<bool> GetVoxAsync(CancellationToken ct = default)
            => await ReadFunc16Async(CivProtocol.SubVox, ct) == 1;
        public Task SetVoxAsync(bool on, CancellationToken ct = default)
            => WriteFunc16Async(CivProtocol.SubVox, on ? 1 : 0, "VOX", ct);

        public async Task<int> GetVoxGainPercentAsync(CancellationToken ct = default)
            => RawToPercent(await ReadLevel14Async(CivProtocol.SubVoxGain, ct));
        public Task SetVoxGainPercentAsync(int percent, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubVoxGain, PercentToRaw(percent), "VOX gain", ct);

        public async Task<int> GetAntiVoxPercentAsync(CancellationToken ct = default)
            => RawToPercent(await ReadLevel14Async(CivProtocol.SubAntiVox, ct));
        public Task SetAntiVoxPercentAsync(int percent, CancellationToken ct = default)
            => WriteLevel14Async(CivProtocol.SubAntiVox, PercentToRaw(percent), "anti-VOX", ct);

        public Task<int> GetApfAsync(CancellationToken ct = default)
            => ReadFunc16Async(CivProtocol.SubApf, ct);

        public Task SetApfAsync(int setting, CancellationToken ct = default)
        {
            if (setting is < CivProtocol.ApfOff or > CivProtocol.ApfNarrow)
            {
                _logger.LogWarning("[CivRadioController] Invalid APF setting {Setting} (0–3) — ignored", setting);
                return Task.CompletedTask;
            }
            return WriteFunc16Async(CivProtocol.SubApf, setting, "APF", ct);
        }

        // VOX delay is a SET-menu item in 0.1 s steps, not a 14-family level, so
        // it gets the menu read/write rather than the level helpers.
        public async Task<int> GetVoxDelayMsAsync(CancellationToken ct = default)
        {
            int tenths = await ReadSetMenuByteAsync(CivProtocol.MenuHiVoxDelay, CivProtocol.MenuLoVoxDelay, ct);
            return tenths < 0 ? -1 : tenths * 100;
        }

        public Task SetVoxDelayMsAsync(int ms, CancellationToken ct = default)
        {
            int tenths = Math.Clamp((int)Math.Round(ms / 100.0), 0, CivProtocol.VoxDelayMaxTenths);
            return WriteSetMenuByteAsync(CivProtocol.MenuHiVoxDelay, CivProtocol.MenuLoVoxDelay,
                tenths, "VOX delay", ct);
        }

        /// <summary>Convert a raw 0–255 level to 0–100 %, preserving the -1 miss sentinel.</summary>
        private static int RawToPercent(int raw)
            => raw < 0 ? -1 : (int)Math.Round(Math.Clamp(raw, 0, 255) / 255.0 * 100.0);

        /// <summary>Convert 0–100 % to the radio's raw 0–255 level.</summary>
        private static int PercentToRaw(int percent)
            => (int)Math.Round(Math.Clamp(percent, 0, 100) / 100.0 * 255.0);

        // -- SET-menu single-byte items (1A 05 <hi> <lo>) ----------------------
        // The RX Tone Control helpers above are shaped for two-byte HH LL data;
        // most other SET items are a single byte, so they get their own pair.

        /// <summary>Read a one-byte SET-menu item (1A 05 hi lo). -1 on a miss.</summary>
        private async Task<int> ReadSetMenuByteAsync(byte hi, byte lo, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubSetMenu, hi, lo);
            var reply = await TransactAsync(frame, CivProtocol.CmdMenu, cancellationToken: ct);
            // Reply body: 1A 05 hi lo <val> → Data = [05, hi, lo, val].
            if (reply == null || reply.Cmd != CivProtocol.CmdMenu
                || reply.Data.Length < 4 || reply.Data[0] != CivProtocol.SubSetMenu
                || reply.Data[1] != hi || reply.Data[2] != lo)
                return -1;
            return CivProtocol.BcdByte(reply.Data[3]);
        }

        /// <summary>See <see cref="IRadioController.ReadMenuItemAsync"/>.</summary>
        public async Task<byte[]?> ReadMenuItemAsync(int number, CancellationToken cancellationToken = default)
        {
            if (number is < 1 or > 9999) return null;
            byte hi = (byte)(((number / 1000) << 4) | (number / 100 % 10));
            byte lo = (byte)(((number / 10 % 10) << 4) | (number % 10));
            // A read is the item number and nothing after it; data here would be a write.
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubSetMenu, hi, lo);
            var reply = await TransactAsync(frame, CivProtocol.CmdMenu, 300, cancellationToken);
            // Reply body: 1A 05 hi lo <data…> → Data = [05, hi, lo, data…].
            if (reply == null || reply.Cmd != CivProtocol.CmdMenu
                || reply.Data.Length < 4 || reply.Data[0] != CivProtocol.SubSetMenu
                || reply.Data[1] != hi || reply.Data[2] != lo)
                return null;
            return reply.Data[3..];
        }

        /// <summary>See <see cref="IRadioController.WriteMenuItemAsync"/>.</summary>
        public async Task<bool?> WriteMenuItemAsync(int number, byte[] data, CancellationToken cancellationToken = default)
        {
            // No data after the item number is a read, not a write.
            if (number is < 1 or > 9999 || data.Length == 0) return null;
            byte hi = (byte)(((number / 1000) << 4) | (number / 100 % 10));
            byte lo = (byte)(((number / 10 % 10) << 4) | (number % 10));
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                new byte[] { CivProtocol.CmdMenu, CivProtocol.SubSetMenu, hi, lo }.Concat(data).ToArray());
            var reply = await TransactAsync(frame, CivProtocol.AckOk, 500, cancellationToken);
            return reply?.Cmd == CivProtocol.AckOk ? true : reply?.Cmd == CivProtocol.AckNg ? false : null;
        }

        /// <summary>Write a one-byte SET-menu item (1A 05 hi lo val), value 0–99 as BCD.</summary>
        private async Task WriteSetMenuByteAsync(byte hi, byte lo, int value, string what, CancellationToken ct)
        {
            int v = Math.Clamp(value, 0, 99);
            byte packed = (byte)(((v / 10) << 4) | (v % 10));
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubSetMenu, hi, lo, packed);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set {What} to {Value} was not acknowledged", what, value);
        }

        // -- RTTY (FSK) tones (CI-V 1A 05 00 39 / 00 40) -----------------------
        //
        // Two SET-menu items, each a one-byte index rather than a value:
        //   00 39  RTTY Mark Frequency   00=1275, 01=1615, 02=2125 Hz
        //   00 40  RTTY Shift Width      00=170,  01=200,  02=425 Hz
        //
        // There is deliberately no third read here. The neighbouring item,
        // 00 41 RTTY Keying Polarity, looks like the reverse switch and is not:
        // the Basic manual defines it as "Key open/close = Mark/Space" versus
        // "= Space/Mark", so it is the polarity of the FSK KEYING LINE from an
        // external terminal unit on transmit. Which side of mark the space tone
        // lands on in the RECEIVE audio is decided by the mode - RTTY vs RTTY-R
        // - and RttyTunerService.TonesFor already reads that from the mode
        // string. Wiring 00 41 to the tuner's Rev box would be reading a
        // transmit setting to answer a receive question, and on a station that
        // keys reversed it would get the answer backwards.
        //
        // There is also no RTTY speed here, because the radio has none: its
        // decoder is fixed at 45.45 baud and the CI-V set has no command for it.

        private static int RttyMarkHzFromCode(int code) => code switch
        {
            0 => 1275,
            1 => 1615,
            _ => 2125,
        };

        private static int RttyShiftHzFromCode(int code) => code switch
        {
            0 => 170,
            1 => 200,
            _ => 425,
        };

        // The inverses. Exact matches only - see RttyToneWrite for why an
        // unmatched value is refused rather than snapped to the nearest rung.
        private static int RttyMarkCodeFromHz(int hz) => hz switch
        {
            1275 => 0,
            1615 => 1,
            2125 => 2,
            _    => -1,
        };

        private static int RttyShiftCodeFromHz(int hz) => hz switch
        {
            170 => 0,
            200 => 1,
            425 => 2,
            _   => -1,     // 450 and 850 are real shifts the IC-7300 cannot be told about
        };

        /// <inheritdoc />
        public async Task<RttyToneSettings?> GetRttyToneSettingsAsync(CancellationToken cancellationToken = default)
        {
            if (!IsConnected) return null;
            int mark  = await ReadSetMenuByteAsync(0x00, 0x39, cancellationToken);
            int shift = await ReadSetMenuByteAsync(0x00, 0x40, cancellationToken);
            if (mark < 0 || shift < 0)
            {
                _logger.LogDebug("[CivRadioController] RTTY tone menu read failed (mark {Mark}, shift {Shift})", mark, shift);
                return null;
            }
            return new RttyToneSettings(RttyMarkHzFromCode(mark), RttyShiftHzFromCode(shift));
        }

        /// <inheritdoc />
        public async Task<RttyToneWrite> SetRttyToneSettingsAsync(int markHz, int shiftHz, CancellationToken cancellationToken = default)
        {
            if (!IsConnected) return new RttyToneWrite(null, null);

            int markCode  = RttyMarkCodeFromHz(markHz);
            int shiftCode = RttyShiftCodeFromHz(shiftHz);

            // Written one at a time, and each only if it has a rung. A shift the
            // radio cannot hold must not stop the mark being set: the operator
            // asked for both and should get whichever of them is possible.
            if (markCode >= 0)
                await WriteSetMenuByteAsync(0x00, 0x39, markCode, $"RTTY mark {markHz} Hz", cancellationToken);
            if (shiftCode >= 0)
                await WriteSetMenuByteAsync(0x00, 0x40, shiftCode, $"RTTY shift {shiftHz} Hz", cancellationToken);

            return new RttyToneWrite(markCode  >= 0 ? markHz  : null,
                                     shiftCode >= 0 ? shiftHz : null);
        }

        // -- RIT / ΔTX (CI-V 21) -----------------------------------------------
        //
        // One offset, two switches. The offset's wire form is two little-endian
        // BCD bytes of the MAGNITUDE followed by a separate sign byte — the sign
        // is not folded into the digits, so a negative offset is encoded as its
        // absolute value plus a 01. 10 Hz is the finest step the field expresses.

        public async Task<int> GetRitOffsetHzAsync(CancellationToken ct = default)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdRit, CivProtocol.SubRitFrequency);
            var reply = await TransactAsync(frame, CivProtocol.CmdRit, cancellationToken: ct);
            // Reply body: 21 00 <d0> <d1> <sign> → Data = [00, d0, d1, sign].
            if (reply == null || reply.Cmd != CivProtocol.CmdRit
                || reply.Data.Length < 4 || reply.Data[0] != CivProtocol.SubRitFrequency)
                return 0;
            long magnitude = CivProtocol.DecodeBcd(reply.Data.AsSpan(1, 2));
            return reply.Data[3] == CivProtocol.RitSignMinus ? (int)-magnitude : (int)magnitude;
        }

        public async Task SetRitOffsetHzAsync(int hz, CancellationToken ct = default)
        {
            int clamped = Math.Clamp(hz, -CivProtocol.RitMaxHz, CivProtocol.RitMaxHz);
            int stepped = (int)Math.Round(clamped / 10.0) * 10;   // the field carries no 1 Hz digit
            var digits = CivProtocol.EncodeBcd(Math.Abs(stepped), 2);
            byte sign = stepped < 0 ? CivProtocol.RitSignMinus : CivProtocol.RitSignPlus;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdRit, CivProtocol.SubRitFrequency, digits[0], digits[1], sign);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set RIT offset to {Hz} Hz was not acknowledged", stepped);
        }

        public async Task<bool> GetRitEnabledAsync(CancellationToken ct = default)
            => await ReadRitSwitchAsync(CivProtocol.SubRitOn, ct) == 1;
        public Task SetRitEnabledAsync(bool on, CancellationToken ct = default)
            => WriteRitSwitchAsync(CivProtocol.SubRitOn, on, "RIT", ct);

        public async Task<bool> GetDeltaTxEnabledAsync(CancellationToken ct = default)
            => await ReadRitSwitchAsync(CivProtocol.SubDeltaTxOn, ct) == 1;
        public Task SetDeltaTxEnabledAsync(bool on, CancellationToken ct = default)
            => WriteRitSwitchAsync(CivProtocol.SubDeltaTxOn, on, "ΔTX", ct);

        /// <summary>Read a 21-family on/off switch (21 01 / 21 02). -1 on a miss.</summary>
        private async Task<int> ReadRitSwitchAsync(byte sub, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdRit, sub);
            var reply = await TransactAsync(frame, CivProtocol.CmdRit, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.CmdRit
                || reply.Data.Length < 2 || reply.Data[0] != sub)
                return -1;
            return reply.Data[1];
        }

        /// <summary>Write a 21-family on/off switch (21 01 / 21 02) and expect an ack.</summary>
        private async Task WriteRitSwitchAsync(byte sub, bool on, string what, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdRit, sub, (byte)(on ? 1 : 0));
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set {What} {State} was not acknowledged", what, on ? "on" : "off");
        }

        // -- FM repeater tone (CI-V 16 42 / 16 43 / 1B 00 / 1B 01 / 1A 05) -----
        //
        // The two on/off switches are ordinary 16-family functions. The tone
        // frequencies are command 1B, whose three data bytes are BIG-endian BCD
        // in tenths of a Hz — the opposite order to the frequency commands, so
        // CivProtocol.EncodeBcd/DecodeBcd (little-endian) do not apply here.

        public async Task<bool> GetRepeaterToneAsync(CancellationToken ct = default)
            => await ReadFunc16Async(CivProtocol.SubRepeaterTone, ct) == 1;
        public Task SetRepeaterToneAsync(bool on, CancellationToken ct = default)
            => WriteFunc16Async(CivProtocol.SubRepeaterTone, on ? 1 : 0, "repeater tone", ct);

        public async Task<bool> GetToneSquelchAsync(CancellationToken ct = default)
            => await ReadFunc16Async(CivProtocol.SubTsql, ct) == 1;
        public Task SetToneSquelchAsync(bool on, CancellationToken ct = default)
            => WriteFunc16Async(CivProtocol.SubTsql, on ? 1 : 0, "tone squelch", ct);

        public Task<int> GetRepeaterToneTenthsHzAsync(CancellationToken ct = default)
            => ReadToneFrequencyAsync(CivProtocol.SubToneFrequency, ct);
        public Task SetRepeaterToneTenthsHzAsync(int tenthsHz, CancellationToken ct = default)
            => WriteToneFrequencyAsync(CivProtocol.SubToneFrequency, tenthsHz, "repeater tone frequency", ct);

        public Task<int> GetToneSquelchTenthsHzAsync(CancellationToken ct = default)
            => ReadToneFrequencyAsync(CivProtocol.SubTsqlFrequency, ct);
        public Task SetToneSquelchTenthsHzAsync(int tenthsHz, CancellationToken ct = default)
            => WriteToneFrequencyAsync(CivProtocol.SubTsqlFrequency, tenthsHz, "tone squelch frequency", ct);

        /// <summary>Read a 1B tone frequency in tenths of a Hz. -1 on a miss.</summary>
        private async Task<int> ReadToneFrequencyAsync(byte sub, CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdToneFreq, sub);
            var reply = await TransactAsync(frame, CivProtocol.CmdToneFreq, cancellationToken: ct);
            // Reply body: 1B <sub> 00 <100Hz|10Hz> <1Hz|0.1Hz> → Data = [sub, b0, b1, b2].
            if (reply == null || reply.Cmd != CivProtocol.CmdToneFreq
                || reply.Data.Length < 4 || reply.Data[0] != sub)
                return -1;
            return CivProtocol.BcdByte(reply.Data[1]) * 10000
                 + CivProtocol.BcdByte(reply.Data[2]) * 100
                 + CivProtocol.BcdByte(reply.Data[3]);
        }

        /// <summary>Write a 1B tone frequency given in tenths of a Hz (885 = 88.5 Hz).</summary>
        private async Task WriteToneFrequencyAsync(byte sub, int tenthsHz, string what, CancellationToken ct)
        {
            int t = Math.Clamp(tenthsHz, 0, 9999);
            byte b0 = 0x00;                                                   // 10 kHz / 1 kHz digits: no CTCSS tone reaches these
            byte b1 = (byte)((((t / 1000) % 10) << 4) | ((t / 100) % 10));     // 100 Hz | 10 Hz
            byte b2 = (byte)((((t / 10) % 10) << 4) | (t % 10));               // 1 Hz | 0.1 Hz
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdToneFreq, sub, b0, b1, b2);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set {What} to {Tenths} (tenths of a Hz) was not acknowledged", what, t);
        }

        // The radio keeps two FM split offsets, one for HF and one for 6 m, so
        // which menu item to touch depends on where the operating VFO is tuned.
        private async Task<byte> FmSplitOffsetItemAsync(CancellationToken ct)
        {
            long hz = await GetFrequencyHzAsync(ActiveVfo, ct);
            return hz >= CivProtocol.SixMetreBandStartHz
                ? CivProtocol.MenuLoFmSplitOffset6m
                : CivProtocol.MenuLoFmSplitOffsetHf;
        }

        public async Task<int> GetFmSplitOffsetHzAsync(CancellationToken ct = default)
        {
            byte item = await FmSplitOffsetItemAsync(ct);
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubSetMenu, CivProtocol.MenuHiFmSplitOffset, item);
            var reply = await TransactAsync(frame, CivProtocol.CmdMenu, cancellationToken: ct);
            // Reply body: 1A 05 00 <item> <d0> <d1> <d2> <dir> → Data = [05, 00, item, …].
            if (reply == null || reply.Cmd != CivProtocol.CmdMenu
                || reply.Data.Length < 7 || reply.Data[0] != CivProtocol.SubSetMenu
                || reply.Data[2] != item)
                return -1;
            // Three little-endian BCD bytes carry the offset in units of 100 Hz.
            long magnitude = CivProtocol.DecodeBcd(reply.Data.AsSpan(3, 3)) * 100;
            return reply.Data[6] == CivProtocol.RitSignMinus ? (int)-magnitude : (int)magnitude;
        }

        public async Task SetFmSplitOffsetHzAsync(int hz, CancellationToken ct = default)
        {
            byte item = await FmSplitOffsetItemAsync(ct);
            // The 100 Hz digit is fixed at 0, so the offset lands on a whole kHz.
            int stepped = (int)Math.Round(Math.Clamp(hz, -9_999_000, 9_999_000) / 1000.0) * 1000;
            var digits = CivProtocol.EncodeBcd(Math.Abs(stepped) / 100, 3);
            byte dir = stepped < 0 ? CivProtocol.RitSignMinus : CivProtocol.RitSignPlus;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubSetMenu, CivProtocol.MenuHiFmSplitOffset, item,
                digits[0], digits[1], digits[2], dir);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            if (reply == null || reply.Cmd != CivProtocol.AckOk)
                _logger.LogWarning("[CivRadioController] Set FM split offset to {Hz} Hz was not acknowledged", stepped);
        }

        // -- VFO select / exchange / split (Phase 3 block 5) -------------------

        public async Task<bool> SelectVfoAsync(RadioVfo vfo, CancellationToken cancellationToken = default)
        {
            // Command 07 00/01 — set-only; no read of the active VFO exists, so
            // we mirror the change into RadioStateService.ActiveVfo, which is the
            // source of truth SelectorFor / ActiveVfo read back.
            byte v = vfo == RadioVfo.B ? CivProtocol.VfoSelectB : CivProtocol.VfoSelectA;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSelectVfo, v);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.AckOk)
            {
                _state.ActiveVfo = vfo == RadioVfo.B ? 1 : 0;
                return true;
            }
            _logger.LogWarning("[CivRadioController] Select VFO {Vfo} was not acknowledged", vfo);
            return false;
        }

        public async Task ExchangeVfosAsync(CancellationToken cancellationToken = default)
        {
            // Command 07 B0 — swap A↔B; the selected VFO letter is unchanged, so
            // ActiveVfo stays put. Swap the cached freq/mode for a snappy UI; the
            // poll re-reads both within a couple of loops regardless.
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSelectVfo, CivProtocol.VfoExchange);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.AckOk)
            {
                (_state.FrequencyA, _state.FrequencyB) = (_state.FrequencyB, _state.FrequencyA);
                (_state.ModeA, _state.ModeB) = (_state.ModeB, _state.ModeA);
            }
            else
            {
                _logger.LogWarning("[CivRadioController] Exchange VFOs was not acknowledged");
            }
        }

        public async Task<bool> EqualizeVfosAsync(CancellationToken cancellationToken = default)
        {
            // Command 07 A0 — make both VFOs equal (the unselected takes the
            // selected VFO's contents). Mirror selected → other in cache.
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSelectVfo, CivProtocol.VfoEqualize);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.AckOk)
            {
                if (ActiveVfo == RadioVfo.A) { _state.FrequencyB = _state.FrequencyA; _state.ModeB = _state.ModeA; }
                else                          { _state.FrequencyA = _state.FrequencyB; _state.ModeA = _state.ModeB; }
                return true;
            }
            _logger.LogWarning("[CivRadioController] Equalize VFOs was not acknowledged");
            return false;
        }

        public async Task<bool> GetSplitAsync(CancellationToken cancellationToken = default)
        {
            // Command 0F with no data reads split; reply 0F <00=off|01=on>.
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, CivProtocol.CmdSplit);
            var reply = await TransactAsync(frame, CivProtocol.CmdSplit, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.CmdSplit && reply.Data.Length >= 1)
                return reply.Data[0] == CivProtocol.SplitOn;   // an IC-7100 answers 11 or 12 for duplex, which isn't split
            return _state.SplitMode > 0; // keep last known on a miss
        }

        public async Task<bool> SetDuplexAsync(int signedOffsetHz, CancellationToken cancellationToken = default)
        {
            if (!RadioProfile.OrDefault(ModelId).HasDuplex || Math.Abs(signedOffsetHz) > MemoryFmSetup.OffsetMaxHz) return false;
            if (signedOffsetHz != 0)
            {
                var d = CivProtocol.EncodeBcd(Math.Abs(signedOffsetHz) / 100, 3);   // 100 Hz steps (IC-7100 manual, p. 20-13)
                if (!await SendAckedAsync("Duplex offset", cancellationToken, CivProtocol.CmdSetDuplexOffset, d[0], d[1], d[2])) return false;
            }
            byte way = signedOffsetHz == 0 ? CivProtocol.DuplexSimplex
                : signedOffsetHz < 0 ? CivProtocol.DuplexMinus : CivProtocol.DuplexPlus;
            return await SendAckedAsync("Duplex", cancellationToken, CivProtocol.CmdSplit, way);
        }

        public async Task SetSplitAsync(bool on, CancellationToken cancellationToken = default)
        {
            byte v = on ? CivProtocol.SplitOn : CivProtocol.SplitOff;
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdSplit, v);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.AckOk)
            {
                // Preserve a UI-set quick-split (2); only sync the on/off axis.
                if (on) { if (_state.SplitMode == 0) _state.SplitMode = 1; }
                else _state.SplitMode = 0;
            }
            else
            {
                _logger.LogWarning("[CivRadioController] Set split {State} was not acknowledged", on ? "ON" : "OFF");
            }
        }

        // -- Power on/off (Phase 3 block 7, command 18) ------------------------

        public async Task<string?> SetPowerAsync(bool on, CancellationToken cancellationToken = default)
        {
            if (!on)
            {
                await PowerOffAsync(cancellationToken);
                return null;
            }

            _keptOff = false;
            // An open port is used at once. A closed one is opened under the gate, or
            // the poll loop, free to connect again, could be opening it at the same time.
            if (_bus.IsOpen) return await PowerOnAsync(cancellationToken);
            await _linkGate.WaitAsync(cancellationToken);
            try { return await PowerOnAsync(cancellationToken); }
            finally { _linkGate.Release(); }
        }

        /// <summary>
        /// Tells the operator *why* the port didn't open. The common case is a
        /// wrong or re-numbered port (radio off, cable in a different USB socket,
        /// driver not loaded), so name the configured port and the ones present.
        /// Access denied means another program holds the port (YWC #460), so say
        /// that plainly, not "may be"; the loop keeps trying either way.
        /// </summary>
        private string WhyPortDidNotOpen(string port)
        {
            var available = System.IO.Ports.SerialPort.GetPortNames();
            if (RadioWebControl.Core.Services.SerialPortPaths.IsPresent(port, available))
                return ConnectFailureText.Describe(_bus.LastOpenFailure, port);
            var list = available.Length > 0
                ? string.Join(", ", available.OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                : "none";
            return ConnectFailureText.Describe(ConnectFailure.PortMissing, port) + $" Ports available now: {list}.";
        }

        /// <summary>
        /// Power the radio down (18 00). The radio ACKs FB then powers off, so
        /// the ack is best-effort — a null reply here is expected, not an error.
        /// We flag RadioPowerOn false immediately; the poll loop's own
        /// miss-detection then drops the link naturally once the radio stops
        /// answering (no forced close from this thread, which would race the
        /// poll's in-flight transaction).
        /// </summary>
        private async Task PowerOffAsync(CancellationToken ct)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdPower, CivProtocol.PowerOff);
            await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: ct);
            _state.RadioPowerOn = false;
            _logger.LogInformation("[CivRadioController] Power OFF (18 00) sent");
        }

        /// <summary>
        /// Power the radio up (18 01). The asleep CI-V circuit is woken with a
        /// burst of 0xFE bytes sized to the baud rate, sent in one write with the
        /// frame appended so no inter-byte gap lets it doze off again. The USB
        /// port stays present while the radio is in standby (tested on the
        /// IC-7300MK2: up about 4 s after 18 01). On success the poll loop reconnects and
        /// re-identifies once the radio's bus starts answering.
        /// Returns why nothing was sent, or null once it has been (Toine, D#318:
        /// POWER said ON while the port was shut).
        /// </summary>
        private async Task<string?> PowerOnAsync(CancellationToken ct)
        {
            var settings = await _settings.GetSettingsAsync();
            if (!_bus.IsOpen) await _bus.ChooseLinkAsync();

            if (!_bus.IsOpen && _bus.NetworkAddress == null && CheckUsbLines && settings.UsbLinesOffConfirmedFor != settings.UsbLinesKey())
            {
                _logger.LogWarning("[CivRadioController] Power ON: the port stays shut until the USB lines are confirmed off in Settings");
                return $"IWC hasn't opened {settings.SerialPort}. Open Settings → Radio & CAT and confirm the radio's USB lines are switched off.";
            }

            var port = _bus.NetworkAddress ?? settings.SerialPort;
            if (!_bus.IsOpen && string.IsNullOrWhiteSpace(port))
                return "No serial port has been chosen yet. Choose it in Settings → Radio & CAT.";
            if (!_bus.IsOpen && !await _bus.OpenAsync(port, settings.BaudRate))
            {
                var why = _bus.LastOpenProblem ?? WhyPortDidNotOpen(port);
                _logger.LogWarning("[CivRadioController] Power ON not sent: {Why}", why);
                return why;
            }

            // A radio that has been off since IWC started hasn't told us its address, and
            // the default is the MkII's: an IC-7100 (88) ignored POWER sent to B6 (Toine, D#318).
            var address = _radioAddressLearned
                ? _radioAddress
                : RadioProfile.OrDefault(settings.RadioModel).CivAddress;
            int wake = CivProtocol.PowerOnWakePreambleCount(settings.BaudRate);
            var frame = CivProtocol.BuildFrame(address, CivProtocol.ControllerAddress,
                CivProtocol.CmdPower, CivProtocol.PowerOn);
            var burst = new byte[wake + frame.Length];
            for (int i = 0; i < wake; i++) burst[i] = CivProtocol.Preamble; // 0xFE
            Array.Copy(frame, 0, burst, wake, frame.Length);

            await _bus.SendRawAsync(burst, ct);
            _state.RadioPowerOn = true;
            _logger.LogInformation("[CivRadioController] Power ON (18 01) sent to {Addr:X2} with {Wake}× FE wake preamble", address, wake);
            return null;
        }

        /// <summary>
        /// PowerOnAtStart: the port is open and the radio is silent, so send
        /// 18 01 and wait for the operating-frequency read to answer. True
        /// once it does; false if it never comes up in StartPowerOnWaitMs.
        /// </summary>
        private async Task<bool> PowerOnAtStartAsync(CancellationToken ct)
        {
            _logger.LogInformation("[CivRadioController] Radio not answering at start — sending power ON");
            _state.ConnectionStatusText = "Turning the radio on…";
            await PowerOnAsync(ct);
            var until = DateTime.UtcNow.AddMilliseconds(StartPowerOnWaitMs);
            while (DateTime.UtcNow < until)
            {
                await Task.Delay(500, ct);
                if (await ReadOperatingFrequencyAsync(ct) >= 0)
                {
                    _logger.LogInformation("[CivRadioController] Radio came up after power ON");
                    await IdentifyAsync(ct);
                    return true;
                }
            }
            _state.RadioPowerOn = false;
            _logger.LogWarning("[CivRadioController] Radio did not answer within {Ms} ms of power ON", StartPowerOnWaitMs);
            return false;
        }

        /// <summary>
        /// Leave the radio quiet: stop its waveform output (27 11 00) as IWC exits,
        /// so the next start, IWC's or another program's, doesn't open the port into
        /// a stream of scope data (IWC #128). One raw write, no wait for the ack, so
        /// it can't hold shutdown up. The scope on the radio's own screen stays on.
        /// A kill from Task Manager skips this; StopLeftoverScopeStreamAsync covers that.
        /// </summary>
        private async Task StopScopeOutputAtExitAsync()
        {
            try
            {
                if (!_bus.IsOpen || !HasScope) return;
                using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
                await _bus.SendRawAsync(CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                    CivProtocol.CmdScope, CivProtocol.SubScopeOutput, 0x00), cts.Token);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "[CivRadioController] Scope output off at exit failed (non-fatal)");
            }
        }

        /// <summary>
        /// PowerOffAtExit: switch the radio off as the host starts stopping,
        /// while the poll loop and port are still up. Otherwise TxInhibitAtExit:
        /// leave it on but unable to transmit. Skipped for Settings'
        /// Restart Now, and best-effort with its own short timeout so a silent
        /// radio cannot hold shutdown up.
        /// </summary>
        internal async Task LeaveRadioAtExitAsync()
        {
            _exiting = true;
            try
            {
                var settings = await _settings.GetSettingsAsync();
                if (AppLifecycle.RestartRequested || !_bus.IsOpen || !_state.IsConnected) return;
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
                if (settings.PowerOffAtExit) await PowerOffAsync(cts.Token);
                else if (settings.TxInhibitAtExit && RadioProfile.ForModel(ModelId)?.HasTxInhibit == true)
                    await SetTxInhibitAtExitAsync(settings, cts.Token);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[CivRadioController] Power OFF or TX Inhibit on exit failed — non-fatal");
            }
        }

        private async Task SetTxInhibitAtExitAsync(ApplicationSettings settings, CancellationToken ct)
        {
            // Back to receive first: what TX Inhibit does to a radio already transmitting hasn't been tried.
            if (_state.IsTransmitting) await SendPttAsync(false, ct);
            // Noted before it is sent, or an exit cut short could leave it on with nobody knowing.
            settings.TxInhibitLeftOn = true;
            await _settings.SaveSettingsAsync(settings);
            for (int i = 0; i < 2; i++)
                if (await SendTxInhibitAsync(true, ct))
                {
                    _logger.LogInformation("[CivRadioController] TX Inhibit switched on in the radio as IWC closes");
                    return;
                }
            _logger.LogWarning("[CivRadioController] The radio didn't confirm TX Inhibit as IWC closed: it may still be able to transmit");
        }

        /// <summary>Switch off a TX Inhibit IWC left on when it last closed. One the operator set is left alone.</summary>
        private async Task ClearTxInhibitAsync(ApplicationSettings settings, CancellationToken ct)
        {
            if (!settings.TxInhibitLeftOn || _exiting || RadioProfile.ForModel(ModelId)?.HasTxInhibit != true) return;
            for (int i = 0; i < 3; i++)
                if (await SendTxInhibitAsync(false, ct))
                {
                    settings.TxInhibitLeftOn = false;
                    await _settings.SaveSettingsAsync(settings);
                    _logger.LogInformation("[CivRadioController] TX Inhibit, set when IWC last closed, switched off again");
                    return;
                }
            _logger.LogWarning("[CivRadioController] The radio didn't confirm switching TX Inhibit off");
            _state.ConnectionStatusText = "IWC couldn't switch the radio's TX Inhibit off, so the radio may not transmit. Switch the radio off and on: that clears it.";
        }

        private async Task<bool> SendTxInhibitAsync(bool on, CancellationToken ct)
        {
            var reply = await TransactAsync(CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                0x16, CivProtocol.SubTxInhibit, on ? (byte)0x01 : (byte)0x00), CivProtocol.AckOk, 300, ct);
            return reply?.Cmd == CivProtocol.AckOk;
        }

        /// <summary>Let an exit power-off or TX Inhibit finish before the port closes.</summary>
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_exitRadio != null) await _exitRadio;
            await StopScopeOutputAtExitAsync();
            await base.StopAsync(cancellationToken);
        }

        // -- Radio memory channels (CI-V 1A 00) --------------------------------
        //
        // The 1A 00 content frame carries 47 data bytes after the channel number:
        //   [chHi chLo] (2)  channel number, BCD 00 01–00 99
        //   [split/sel] (1)  hi nibble SPLIT (0/1), lo nibble SELECT (0=off)
        //   [RX block]  (14) freq(5 BCD LE) mode(1) filter(1) data/tone(1)
        //                    rptrTone(3) toneSql(3)
        //   [TX block]  (14) same layout, used when split is on
        //   [name]      (16) ASCII, space-padded
        // Tone frequency is 3 BCD bytes 0-0 / 100-10 Hz / 1-0.1 Hz; 88.5 Hz
        // (00 08 85) is the radio default and inert while the tone type is OFF,
        // so it is a safe filler for channels we write with no tone.

        private const int MemoryNameLength = 16;
        private static readonly byte[] DefaultToneFreq = { 0x00, 0x08, 0x85 }; // 88.5 Hz

        // -- Memory mode, channel and bank select, and the radio's own scans (07, 08, 0E).
        // The allow-list refuses these on a radio whose profile lacks them.

        private async Task<bool> SendAckedAsync(string what, CancellationToken cancellationToken, params byte[] body)
        {
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, body);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            if (reply != null && reply.Cmd == CivProtocol.AckOk) return true;
            _logger.LogWarning("[CivRadioController] {What} was not acknowledged", what);
            return false;
        }

        public Task<bool> SetMemoryModeAsync(bool memory, CancellationToken cancellationToken = default) =>
            memory
                ? SendAckedAsync("Memory mode", cancellationToken, CivProtocol.CmdMemoryMode)
                : SendAckedAsync("VFO mode", cancellationToken, CivProtocol.CmdSelectVfo);

        public async Task<bool> SelectMemoryChannelAsync(int channel, CancellationToken cancellationToken = default)
        {
            var profile = RadioProfile.OrDefault(ModelId);
            if (channel < 1 || channel > profile.MemoryChannels) return false;
            int ch = channel;
            if (profile.MemoryBanks > 0)
            {
                int bank = (channel - 1) / Ic7100MemoryCodec.ChannelsPerBank + 1;
                ch = (channel - 1) % Ic7100MemoryCodec.ChannelsPerBank + 1;
                if (!await SelectMemoryBankAsync(bank, cancellationToken)) return false;
            }
            return await SendAckedAsync($"Memory channel {channel}", cancellationToken,
                CivProtocol.CmdMemoryMode, 0x00, (byte)(((ch / 10) << 4) | (ch % 10)));
        }

        public Task<bool> SelectMemoryBankAsync(int bank, CancellationToken cancellationToken = default)
        {
            var profile = RadioProfile.OrDefault(ModelId);
            if (bank < 1 || bank > profile.MemoryBanks) return Task.FromResult(false);
            return SendAckedAsync($"Memory bank {bank}", cancellationToken,
                CivProtocol.CmdMemoryMode, 0xA0, (byte)bank);
        }

        public Task<bool> RadioScanAsync(RadioScanAction action, CancellationToken cancellationToken = default)
        {
            byte sub = action switch
            {
                RadioScanAction.Memory => 0x22,
                RadioScanAction.SelectMemory => 0x23,
                RadioScanAction.ResumeOff => 0xD0,
                RadioScanAction.ResumeOn => 0xD3,
                _ => 0x00,
            };
            return SendAckedAsync($"Scan {action}", cancellationToken, CivProtocol.CmdScan, sub);
        }

        public Task<bool> RadioScanCodeAsync(byte sub, CancellationToken cancellationToken = default) =>
            SendAckedAsync($"Scan 0E {sub:X2}", cancellationToken, CivProtocol.CmdScan, sub);

        public async Task<RadioMemoryChannel?> ReadMemoryChannelAsync(int channel, CancellationToken cancellationToken = default)
        {
            var profile = RadioProfile.OrDefault(ModelId);
            if (channel < 1 || channel > profile.MemoryChannels) return null;
            if (profile.MemoryBanks > 0)
            {
                var ask = Ic7100MemoryCodec.ReadData(channel);
                var readFrame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                    CivProtocol.CmdMenu, ask[0], ask[1], ask[2], ask[3]);
                var answer = await TransactAsync(readFrame, CivProtocol.CmdMenu, cancellationToken: cancellationToken);
                return answer == null || answer.Cmd != CivProtocol.CmdMenu
                    ? null
                    : Ic7100MemoryCodec.Parse(channel, answer.Data);
            }
            byte chLo = (byte)(((channel / 10) << 4) | (channel % 10));

            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubMemoryChannel, 0x00, chLo);
            var reply = await TransactAsync(frame, CivProtocol.CmdMenu, cancellationToken: cancellationToken);

            // Reply body: 1A 00 <chHi> <chLo> [<content…>] → Data = [00, chHi, chLo, …].
            if (reply == null || reply.Cmd != CivProtocol.CmdMenu
                || reply.Data.Length < 3 || reply.Data[0] != CivProtocol.SubMemoryChannel)
                return null; // transaction miss — distinct from an empty channel

            var d = reply.Data;

            // A blank channel echoes just the number with no content payload.
            if (d.Length < 18)
                return new RadioMemoryChannel { Channel = channel, IsEmpty = true };

            int p = 3;                                          // skip sub + 2 ch bytes
            byte split = d[p]; p += 1;
            long rxFreq = CivProtocol.DecodeBcd(d.AsSpan(p, 5)); p += 5;
            byte rxMode = d[p]; p += 1;
            byte rxFilter = d[p]; p += 1;
            byte rxDataTone = d[p]; p += 1;
            var (toneTx, toneRx) = ChannelTones(rxDataTone & 0x0F, d.AsSpan(p, 6));
            p += 6;                                             // rptr tone (3) + tone sql (3)

            long txFreq = rxFreq; byte txMode = rxMode; byte txDataTone = rxDataTone;
            if (d.Length >= 32)                                 // TX block present
            {
                txFreq = CivProtocol.DecodeBcd(d.AsSpan(p, 5)); p += 5;
                txMode = d[p]; p += 1;
                p += 1;                                         // TX filter (unused by the app)
                txDataTone = d[p]; p += 1;
                if ((split >> 4) != 0) toneTx = ChannelTones(txDataTone & 0x0F, d.AsSpan(p, 6)).Tx;
                p += 6;                                         // TX rptr tone (3) + tone sql (3)
            }

            string name = "";
            if (d.Length >= p + MemoryNameLength)
                name = DecodeName(d.AsSpan(p, MemoryNameLength));

            return new RadioMemoryChannel
            {
                Channel       = channel,
                IsEmpty       = false,
                FrequencyHz   = rxFreq,
                Mode          = NameForMode(rxMode, (rxDataTone >> 4) != 0),
                Filter        = rxFilter is >= 1 and <= 3 ? rxFilter : 1,
                SplitOn       = (split >> 4) != 0,
                Selected      = (split & 0x0F) != 0,
                TxFrequencyHz = txFreq,
                TxMode        = NameForMode(txMode, (txDataTone >> 4) != 0),
                Name          = name,
                ToneTxTenths  = toneTx,
                ToneRxTenths  = toneRx,
            };
        }

        /// <summary>
        /// The tones in a memory record: the type (0 off, 1 TONE, 2 TSQL), then the
        /// repeater tone and the squelch tone, three BCD bytes each. Null for a type
        /// IWC doesn't know (DTCS on the IC-7100) or a number that isn't a tone.
        /// </summary>
        internal static (int? Tx, int? Rx) ChannelTones(int type, ReadOnlySpan<byte> tones)
        {
            static int? Tone(ReadOnlySpan<byte> b)
            {
                int t = CivProtocol.BcdByte(b[0]) * 10000 + CivProtocol.BcdByte(b[1]) * 100 + CivProtocol.BcdByte(b[2]);
                return t is >= MemoryFmSetup.ToneMinTenths and <= MemoryFmSetup.ToneMaxTenths ? t : null;
            }
            switch (type)
            {
                case 0: return (0, 0);
                case 1: return Tone(tones[..3]) is int t ? (t, 0) : (null, null);
                case 2: var s = Tone(tones.Slice(3, 3)); return (s, s);
                default: return (null, null);
            }
        }

        public async Task<bool> WriteMemoryChannelAsync(RadioMemoryChannel memory, CancellationToken cancellationToken = default)
        {
            if (!RadioProfile.OrDefault(ModelId).CanWriteMemories) return false;
            if (memory.Channel is < 1 or > 99) return false;
            byte chLo = (byte)(((memory.Channel / 10) << 4) | (memory.Channel % 10));

            var body = new List<byte>(49)
            {
                CivProtocol.CmdMenu, CivProtocol.SubMemoryChannel,
                0x00, chLo,
                (byte)(memory.SplitOn ? 0x10 : 0x00),          // split hi nibble, select 0
            };
            AppendModeBlock(body, memory.FrequencyHz, memory.Mode, memory.Filter);
            // TX block: mirror RX when not splitting (the manual's recommendation).
            if (memory.SplitOn)
                AppendModeBlock(body, memory.TxFrequencyHz, memory.TxMode, memory.Filter);
            else
                AppendModeBlock(body, memory.FrequencyHz, memory.Mode, memory.Filter);
            body.AddRange(EncodeName(memory.Name));

            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, body.ToArray());
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            bool ok = reply != null && reply.Cmd == CivProtocol.AckOk;
            if (!ok)
                _logger.LogWarning("[CivRadioController] Write memory channel {Ch} was not acknowledged", memory.Channel);
            return ok;
        }

        public async Task<bool> ClearMemoryChannelAsync(int channel, CancellationToken cancellationToken = default)
        {
            if (!RadioProfile.OrDefault(ModelId).CanWriteMemories) return false;
            if (channel is < 1 or > 99) return false;
            byte chLo = (byte)(((channel / 10) << 4) | (channel % 10));

            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdMenu, CivProtocol.SubMemoryChannel, 0x00, chLo, 0xFF);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            bool ok = reply != null && reply.Cmd == CivProtocol.AckOk;
            if (!ok)
                _logger.LogWarning("[CivRadioController] Clear memory channel {Ch} was not acknowledged", channel);
            return ok;
        }

        // -- Raw command escape hatch (voice macros and CAT buttons) -----------
        // See IRadioController.SendRawCommandAsync. The body comes from a user's
        // Custom Command; framing and address stay ours, so a macro chooses the
        // command but never the frame. Set commands answer FB/FA — a read
        // command in a macro answers with data instead and is reported as an
        // unacknowledged send, which is honest: nothing consumes the reply.

        public async Task<bool> SendRawCommandAsync(IReadOnlyList<byte> commandBody, CancellationToken cancellationToken = default)
        {
            if (commandBody == null || commandBody.Count == 0) return false;

            var body = commandBody as byte[] ?? commandBody.ToArray();
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, body);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            bool ok = reply != null && reply.Cmd == CivProtocol.AckOk;
            if (!ok)
                _logger.LogWarning("[CivRadioController] Raw command {Body} was not acknowledged",
                    CivMacroCodec.Describe(body));
            return ok;
        }

        // -- Voice keyer -------------------------------------------------------
        // 28 00 0n plays Voice TX memory Tn and transmits it; 28 00 00 stops.
        // The bytes come from core VoiceKeyerCommands. Bench-checked on an
        // IC-7300MK2 2026-12-05. The radio answers NG at once if the memory is
        // empty or there is no SD card, which holds the recordings.

        public async Task<bool> PlayVoiceMemoryAsync(int channel, CancellationToken cancellationToken = default)
        {
            var body = channel == 0
                ? RadioWebControl.Core.Services.VoiceKeyer.VoiceKeyerCommands.IcomStop()
                : RadioWebControl.Core.Services.VoiceKeyer.VoiceKeyerCommands.IcomPlay(channel);
            var frame = CivProtocol.BuildFrame(_radioAddress, CivProtocol.ControllerAddress, body);
            var reply = await TransactAsync(frame, CivProtocol.AckOk, cancellationToken: cancellationToken);
            bool ok = reply != null && reply.Cmd == CivProtocol.AckOk;
            if (!ok)
                _logger.LogWarning("[CivRadioController] Voice memory {Channel} was not acknowledged", channel);
            return ok;
        }

        /// <summary>Append a 14-byte RX-or-TX block: freq(5) mode(1) filter(1) data/tone(1) rptrTone(3) toneSql(3).</summary>
        private static void AppendModeBlock(List<byte> body, long freqHz, string mode, int filter)
        {
            body.AddRange(CivProtocol.EncodeBcd(freqHz, 5));
            var (baseByte, data) = ModeNameToIcom.TryGetValue(mode, out var m) ? m : ((byte)0x01, false); // default USB
            byte fil = filter is >= 1 and <= 3 ? (byte)filter : (byte)0x01;
            body.Add(baseByte);
            body.Add(fil);
            body.Add((byte)(data ? 0x10 : 0x00));               // DATA hi nibble, TONE type OFF
            body.AddRange(DefaultToneFreq);                     // repeater tone (inert while OFF)
            body.AddRange(DefaultToneFreq);                     // tone squelch  (inert while OFF)
        }

        /// <summary>16 ASCII bytes, space-padded, disallowed characters mapped to space.</summary>
        private static byte[] EncodeName(string name)
        {
            var bytes = new byte[MemoryNameLength];
            for (int i = 0; i < MemoryNameLength; i++)
            {
                char c = i < name.Length ? name[i] : ' ';
                bytes[i] = c is >= ' ' and <= '~' ? (byte)c : (byte)' ';
            }
            return bytes;
        }

        /// <summary>Decode a fixed-width memory name, trimming trailing spaces and nulls.</summary>
        internal static string DecodeName(ReadOnlySpan<byte> raw)
        {
            Span<char> chars = stackalloc char[raw.Length];
            int n = 0;
            foreach (var b in raw)
                chars[n++] = b is >= 0x20 and <= 0x7E ? (char)b : ' ';
            return new string(chars).TrimEnd(' ', '\0');
        }

        // -- Connect / identify -------------------------------------------------

        /// <summary>
        /// Read the transceiver ID (19 00). The reply's From byte is the radio's
        /// real CI-V address; its data byte is the model's default address, which
        /// distinguishes IC-7300 MkII (B6) from the classic IC-7300 (94) and other
        /// Icoms — hence "read the ID, don't hard-code." The query is addressed to
        /// the CI-V broadcast address (0x00) so any Icom answers regardless of its
        /// address — otherwise a classic IC-7300 (94) would ignore a frame sent to
        /// the B6 default and never connect. Some radios ignore the broadcast
        /// request all the same (IWC #128), so <see cref="IdentifyByAddressAsync"/>
        /// then asks at each known address. Returns false when the radio doesn't
        /// answer at all: the port opened but nothing is on the bus (radio powered
        /// off or asleep), which is not a real connection.
        /// </summary>
        private async Task<bool> IdentifyAsync(CancellationToken cancellationToken)
        {
            var frame = CivProtocol.BuildFrame(CivProtocol.BroadcastAddress, CivProtocol.ControllerAddress,
                CivProtocol.CmdReadId, CivProtocol.SubReadId);
            var reply = await TransactAsync(frame, CivProtocol.CmdReadId, cancellationToken: cancellationToken);
            if (reply == null || reply.Cmd != CivProtocol.CmdReadId)
                return await IdentifyByAddressAsync(cancellationToken);

            // Never take our own address off the wire. CivBusService drops echo
            // frames before they get here, so this should be unreachable — but
            // the cost of being wrong is a silent total failure that looks like
            // a dead radio (issues #2, #5), so it is worth a second lock on the
            // one assignment that can cause it. A radio answering as E0 is not
            // a radio.
            if (reply.From == CivProtocol.ControllerAddress)
            {
                _logger.LogWarning("[CivRadioController] Ignoring identify reply from the controller address " +
                                   "({Addr:X2}) — this is our own bus echo, not a radio.", reply.From);
                return false;
            }

            if (reply.From != 0x00)
            {
                _radioAddress = reply.From;
                _radioAddressLearned = true;
            }

            byte idByte = _radioAddress;
            if (reply.Data.Length >= 2)
                idByte = reply.Data[^1]; // 19 00 <id>

            ModelId = MapModel(idByte);
            _state.RadioModel = ModelId;
            _logger.LogInformation("[CivRadioController] Radio identified: {Model} (CI-V address {Addr:X2})",
                ModelId, _radioAddress);
            return true;
        }

        private static string MapModel(byte idByte) => RadioProfile.ModelNameForId(idByte);

        // Per directed question when the broadcast one went unanswered. A radio at
        // 19200 replies in a few ms; this keeps a powered-off radio's reconnect
        // attempt to about two seconds of asking.
        private const int DirectedIdTimeoutMs = 250;

        /// <summary>
        /// The fallback when nothing answered 19 00 on the broadcast address, as on
        /// Paul VK2AHB's original IC-7300 (IWC #128): only our echo came back, yet
        /// the radio answered 03 sent to 94. Ask 19 00 at each known model's address,
        /// the one chosen in Settings first; if none answers that, a frequency read
        /// (03) at each, taking the model from the address that answered. Both are
        /// reads: nothing on the radio changes.
        /// </summary>
        private async Task<bool> IdentifyByAddressAsync(CancellationToken ct)
        {
            var settings = await _settings.GetSettingsAsync();
            var addresses = RadioProfile.AddressesToTry(settings.RadioModel);
            bool log = _noAnswerCount % 15 == 0; // the same rate as the no-answer warning
            if (log)
                _logger.LogInformation("[CivRadioController] No answer to the ID request on the broadcast address; " +
                                       "asking at {Addresses}", string.Join(", ", addresses.Select(a => a.ToString("X2"))));

            foreach (var address in addresses)
            {
                var frame = CivProtocol.BuildFrame(address, CivProtocol.ControllerAddress,
                    CivProtocol.CmdReadId, CivProtocol.SubReadId);
                var reply = await TransactAsync(frame, CivProtocol.CmdReadId, DirectedIdTimeoutMs, ct);
                if (reply == null || reply.Cmd != CivProtocol.CmdReadId || reply.From != address)
                    continue;
                _radioAddress = address;
                _radioAddressLearned = true;
                ModelId = MapModel(reply.Data.Length >= 2 ? reply.Data[^1] : address);
                _state.RadioModel = ModelId;
                _logger.LogInformation("[CivRadioController] Radio identified: {Model} (CI-V address {Addr:X2}); " +
                                       "it answered the ID request at its own address, not on broadcast",
                    ModelId, _radioAddress);
                return true;
            }

            foreach (var address in addresses)
            {
                var frame = CivProtocol.BuildFrame(address, CivProtocol.ControllerAddress, CivProtocol.CmdReadFrequency);
                var reply = await TransactAsync(frame, CivProtocol.CmdReadFrequency, DirectedIdTimeoutMs, ct);
                if (reply == null || reply.Cmd != CivProtocol.CmdReadFrequency || reply.From != address)
                    continue;
                _radioAddress = address;
                _radioAddressLearned = true;
                ModelId = MapModel(address);
                _state.RadioModel = ModelId;
                _logger.LogInformation("[CivRadioController] Radio identified: {Model} (CI-V address {Addr:X2}); " +
                                       "it answered a frequency read but no ID request, so the model is taken from the address",
                    ModelId, _radioAddress);
                return true;
            }
            if (log)
                _logger.LogWarning("[CivRadioController] Nothing answered the ID request or a frequency read at {Addresses}. " +
                                   "Bytes received: {Bytes}", string.Join(", ", addresses.Select(a => a.ToString("X2"))),
                    _bus.RecentReceivedHex());
            return false;
        }

        public async Task<RadioDiscovery> FindRadioAsync(CancellationToken cancellationToken = default)
        {
            // Connected already: the answer is the live link. Probing would
            // mean closing it, and the operator pressing Find on a working
            // radio is far more likely checking than lost. Over the network the
            // serial ports are free, so they are searched and the link left alone.
            bool overNetwork = _bus.IsOpen && _bus.NetworkAddress != null;
            if (_bus.IsOpen && _state.IsConnected && !overNetwork)
            {
                var settings = await _settings.GetSettingsAsync();
                return new RadioDiscovery(true, settings.SerialPort, settings.BaudRate,
                    ModelId ?? settings.RadioModel, Array.Empty<string>(), Array.Empty<string>());
            }

            _findInProgress = true;
            try
            {
                // A connect attempt may hold the configured port for up to a
                // second (open, ID, frequency read, close). Give it that long
                // to let go before the probe reports the port as busy.
                for (int i = 0; i < 8 && _bus.IsOpen && !overNetwork; i++)
                    await Task.Delay(250, cancellationToken);
                if (_bus.IsOpen && !overNetwork)
                    await _bus.CloseAsync();

                var r = await _finder.FindAsync(null, cancellationToken);
                return new RadioDiscovery(r.Found, r.Port, r.Baud, r.Model, r.PortsProbed, r.PortsBusy);
            }
            finally
            {
                _findInProgress = false;
            }
        }

        // -- Hosted poll loop ---------------------------------------------------

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[CivRadioController] Phase-3 CI-V link starting.");
            // Only this loop waits for the bus as long as it takes (IWC D#51).
            CivBusGate.MarkPollLoop();
            int misses = 0;
            long loop = 0;
            // Its own thread, not the pool, so it still reports when every
            // pool thread is stuck (IWC D#51, Paul's 17-minute freeze).
            new Thread(() => WatchLoop(stoppingToken)) { IsBackground = true, Name = "IWC poll-loop watchdog" }.Start();

            while (!stoppingToken.IsCancellationRequested)
            {
                Beat("checking the port");
                if (!_bus.IsOpen)
                {
                    if (_findInProgress || _keptOff)
                    {
                        await DelayQuiet(250, stoppingToken);
                        continue;
                    }

                    bool? ok;
                    try
                    {
                        Beat("connecting");
                        ok = await ReconnectAsync(stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        // Connect touches the serial port (open, ID, freq read,
                        // close), any of which can throw while the radio is being
                        // powered off and its USB port vanishes. Swallow it here —
                        // this call sits outside the poll try/catch below, so an
                        // escape would fault the BackgroundService and take the
                        // whole host down. Treat it as a failed connect and retry.
                        _logger.LogWarning(ex, "[CivRadioController] Connect attempt threw — retrying");
                        ok = false;
                    }

                    if (ok == null) continue;
                    if (ok == false)
                    {
                        await SetConnectedAsync(false);
                        await DelayQuiet(ReconnectDelayMs, stoppingToken);
                        continue;
                    }

                    misses = 0;
                    await SetConnectedAsync(true);
                }

                try
                {
                    // Which VFO the radio is operating on decides how each panel
                    // is addressed: the active VFO rides the proven operating
                    // commands, the other is the "watch" VFO read via 25/26.
                    RadioVfo active = ActiveVfo;
                    RadioVfo other = active == RadioVfo.A ? RadioVfo.B : RadioVfo.A;

                    // "PTT off" still owed from a release the radio didn't
                    // acknowledge: send it before anything else, every loop and
                    // first thing after a reconnect (IWC D#51).
                    Beat("sending PTT off");
                    await SendPendingRxAsync(stoppingToken);

                    // Operating frequency (command 03) is the liveness signal —
                    // the only read that counts misses and can drop the link.
                    Beat("polling");
                    long hz = await ReadOperatingFrequencyAsync(stoppingToken);
                    if (hz >= 0) // 0: there, but on an empty memory channel
                    {
                        misses = 0;
                        // The operating-freq read is the liveness signal, so a good
                        // read means we're connected — regardless of how the port
                        // got opened. It can be opened out-of-band by PowerOnAsync
                        // (IWC's power button sends 18 01 on a port it opens itself),
                        // which skips the reconnect block above and its
                        // SetConnectedAsync(true); without this the init spinner
                        // would spin forever even though control works.
                        if (!_state.IsConnected && !_keptOff)
                            await SetConnectedAsync(true);
                        _state.EmptyMemoryChannel = hz == EmptyChannelHz && _state.IsConnected;
                        if (hz > 0) SetVfoFrequency(active, hz); // broadcasts on change
                    }
                    else if (++misses >= MaxConsecutiveReadMisses)
                    {
                        _logger.LogWarning("[CivRadioController] {Misses} consecutive frequency-read misses — dropping link", misses);
                        Beat("closing the port after the link dropped");
                        await _bus.CloseAsync();
                        Beat("reporting the link down");
                        await SetConnectedAsync(false);
                        _logger.LogInformation("[CivRadioController] Link dropped; trying to reconnect every {Seconds} s", ReconnectDelayMs / 1000);
                        continue; // link is down — don't chase further reads
                    }

                    // Watch VFO frequency (command 25 01) — best-effort, every
                    // other loop. A miss (or an unsupported 25) just leaves the
                    // last value; it never affects liveness.
                    Beat("reading the watch VFO, TX state and meters");
                    if (loop % 2 == 1)
                    {
                        long otherHz = await ReadFrequencyBySelectorAsync(CivProtocol.VfoUnselected, stoppingToken);
                        if (otherHz > 0) SetVfoFrequency(other, otherHz);
                    }

                    // TX/RX status (command 1C 00) every loop — cheap, and it
                    // decides which meters are worth reading. Best-effort: a miss
                    // keeps the last state and never drops the link.
                    // A recent PTT command wins over a stale reading (IWC D#51).
                    bool transmitting = await PollTransmitAsync(stoppingToken);

                    if (transmitting)
                    {
                        // Transmitting: the S-meter is meaningless; the TX needles
                        // — Po (15 11), SWR (15 12), ALC (15 13), COMP (15 14) and
                        // Id (15 16) — are live. A -1 miss leaves the last value.
                        int po = await ReadMeterAsync(CivProtocol.SubPoMeter, stoppingToken);
                        if (po >= 0) _state.PowerMeter = po;
                        int swr = await ReadMeterAsync(CivProtocol.SubSwrMeter, stoppingToken);
                        if (swr >= 0) _state.SWRMeter = swr;
                        int alc = await ReadMeterAsync(CivProtocol.SubAlcMeter, stoppingToken);
                        if (alc >= 0) _state.ALCMeter = alc;
                        int comp = await ReadMeterAsync(CivProtocol.SubCompMeter, stoppingToken);
                        if (comp >= 0) _state.CompressionMeter = comp;
                        int id = await ReadMeterAsync(CivProtocol.SubIdMeter, stoppingToken);
                        if (id >= 0) _state.IDDMeter = id;
                    }
                    else
                    {
                        // Receiving: S-meter (command 15 02) is the fast-moving
                        // meter. Zero the TX-only needles once so they don't hang
                        // at their last transmit reading after unkey.
                        _state.SMeterA = await ReadSMeterAsync(RadioVfo.A, stoppingToken);
                        if (_state.PowerMeter is not (null or 0)) _state.PowerMeter = 0;
                        if (_state.SWRMeter is not (null or 0)) _state.SWRMeter = 0;
                        if (_state.ALCMeter is not (null or 0)) _state.ALCMeter = 0;
                        if (_state.CompressionMeter is not (null or 0)) _state.CompressionMeter = 0;
                        if (_state.IDDMeter is not (null or 0)) _state.IDDMeter = 0;
                    }

                    // Vd — the PA supply rail (15 15) — is present in both states
                    // (idle voltage on RX, sagging under load on TX), so read it
                    // independently of the TX/RX branch but slowly; it moves
                    // gently and shouldn't crowd out the S-meter.
                    if (loop % SplitPollEveryNLoops == 0)
                    {
                        int vd = await ReadMeterAsync(CivProtocol.SubVdMeter, stoppingToken);
                        if (vd >= 0) _state.VDDMeter = vd;
                    }

                    Beat("reading mode, split and AF");
                    // Mode (command 26) changes rarely, so poll it less often to
                    // keep the bus free for the meter, and interleave the two
                    // VFOs onto different phases. Skip "?XX" (unmapped) values.
                    if (loop % ModePollEveryNLoops == 0)
                    {
                        var modeName = await GetModeAsync(active, stoppingToken);
                        if (!string.IsNullOrEmpty(modeName) && !modeName.StartsWith('?'))
                            SetVfoMode(active, modeName);
                    }
                    else if (loop % ModePollEveryNLoops == 1)
                    {
                        var modeName = await GetModeAsync(other, stoppingToken);
                        if (!string.IsNullOrEmpty(modeName) && !modeName.StartsWith('?'))
                            SetVfoMode(other, modeName);
                    }
                    // Keyer speed (14 0C) on the mode stagger's spare phase, and
                    // only in CW: the CW Send panel paces its 30-character
                    // pieces from this number, so a KEY SPEED turned at the
                    // front panel has to reach the page within about half a
                    // second or the next piece goes out early. Outside CW the
                    // number cannot matter and the bus is left alone.
                    else if (loop % ModePollEveryNLoops == 2 && IsCwMode(active == RadioVfo.A ? _state.ModeA : _state.ModeB))
                    {
                        int wpm = await GetCwSpeedWpmAsync(stoppingToken);
                        if (wpm > 0) _state.CwSpeed = wpm; // broadcasts on change
                    }

                    // Split state (command 0F) — slow-moving; refresh a few times
                    // a second. Reading only distinguishes on/off, so preserve a
                    // UI-set quick-split (2). In split, the watch VFO transmits.
                    if (loop % SplitPollEveryNLoops == 2)
                    {
                        bool split = await GetSplitAsync(stoppingToken);
                        if (split) { if (_state.SplitMode == 0) _state.SplitMode = 1; }
                        else _state.SplitMode = 0;
                        _state.TxVfo = VfoIndex(split ? other : active);
                    }

                    // AF (volume) level (14 01) — mirror front-panel AF-knob
                    // turns back to the app slider. Receiver-wide and slow, so
                    // ride a spare split-poll phase (~1.5 Hz). A miss leaves the
                    // last value; the state setter only broadcasts on change, so
                    // this is quiet unless the knob actually moved.
                    if (loop % SplitPollEveryNLoops == 3)
                    {
                        int af = await GetAfGainAsync(stoppingToken);
                        if (af >= 0) { _state.AfGainA = af; _state.AfGainB = af; }
                    }

                    // Refresh the cached pseudo-dual flag occasionally so the
                    // scope-broadcast path (on the serial-reader thread) never has
                    // to await the settings store. Cheap and slow-moving.
                    if (loop % SplitPollEveryNLoops == 1)
                    {
                        var s = await _settings.GetSettingsAsync();
                        // Pseudo-dual shares out the scope, so with no scope it is off.
                        // Otherwise a peek would retune the receiver for nothing.
                        _pseudoDual = HasScope && s.PseudoDualReceiverEnabled;
                        _crossBandPeek = _pseudoDual && s.PseudoDualCrossBandEnabled;
                        _peekIntervalMs = Math.Clamp(s.PseudoDualPeekIntervalSeconds, 5, 60) * 1000;
                        _watchZoomIn = string.Equals(s.PseudoDualWatchSpanMode, "ZoomIn", StringComparison.OrdinalIgnoreCase);
                        _refineLevel = ScopeRefine.Clamp(s.ScopeRefineLevel);
                    }

                    // A couple of RX controls per loop, cycling through AGC/
                    // preamp/NB/NR/notch/att/levels so front-panel changes to any
                    // of them make it back to the app within about a second.
                    Beat("reading the RX controls");
                    for (int i = 0; i < RxControlsPerLoop; i++)
                        await PollNextRxControlAsync(stoppingToken);

                    // Cross-band peek: briefly borrow the receiver to refresh a
                    // watch VFO on a different band. Internally rate-limited and a
                    // no-op unless the operator enabled it; never during TX.
                    if (!transmitting)
                    {
                        Beat("peeking at the watch VFO");
                        await MaybePeekWatchBandAsync(stoppingToken);
                        await MaybeBorrowWatchWidthAsync(stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "[CivRadioController] Radio poll failed");
                }

                // Scope-status watchdog: while sweeps are flowing this is a no-op
                // and the sweep path does the announcing. When they stop — or never
                // start — it keeps the panel's status honest so the card stays
                // visible and the Scope switch reachable. GitHub #1.
                if (Environment.TickCount64 - Volatile.Read(ref _lastScopeAnnounceTicks) >= ScopeAnnounceEveryMs)
                    AnnounceScopeStatus();

                // …and the stream itself, which the status watchdog above can only
                // report on, never restart.
                Beat("checking the scope stream");
                try { await MaybeReassertScopeOutputAsync(stoppingToken); }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception ex) { _logger.LogWarning(ex, "[CivRadioController] Scope re-assert failed"); }

                loop++;
                Beat("pausing between polls");
                await DelayQuiet(ScopeAwarePollIntervalMs(), stoppingToken);
            }

            await _bus.CloseAsync();
        }

        private void Beat(string stage)
        {
            _loopStage = stage;
            Interlocked.Exchange(ref _loopBeatMs, Environment.TickCount64);
        }

        /// <summary>
        /// Logs when the poll loop stops making progress, and which step it
        /// stopped in, then again when it moves on. Nothing else in the log can
        /// say where a stuck loop is (IWC #128, D#51).
        /// </summary>
        private void WatchLoop(CancellationToken stoppingToken)
        {
            long reportedBeat = -1;
            long lastTick = Environment.TickCount64;
            try
            {
                while (!stoppingToken.WaitHandle.WaitOne(5000))
                {
                    long now = Environment.TickCount64;
                    long gap = now - lastTick;
                    lastTick = now;
                    // This thread didn't run either: the PC was asleep. The
                    // starvation monitor logs that; give the loop a moment.
                    if (gap >= StarvationMonitor.AsleepGapMs) continue;

                    long beat = Interlocked.Read(ref _loopBeatMs);
                    long stalledMs = now - beat;
                    if (stalledMs >= LoopStallWarnMs && reportedBeat != beat)
                    {
                        reportedBeat = beat;
                        WatchdogLine(true, $"Poll loop has made no progress for {stalledMs / 1000} s; stuck while {_loopStage}. {ThreadPoolSnapshot.Describe()}");
                    }
                    else if (reportedBeat >= 0 && reportedBeat != beat)
                    {
                        reportedBeat = -1;
                        WatchdogLine(false, $"Poll loop moving again ({_loopStage})");
                    }
                }
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "[CivRadioController] Poll loop watchdog stopped");
            }
        }

        private void WatchdogLine(bool warning, string text)
        {
            if (_load != null) { _load.Record(warning, "CivRadioController", text); return; }
            if (warning) _logger.LogWarning("[CivRadioController] {Text}", text);
            else _logger.LogInformation("[CivRadioController] {Text}", text);
        }

        private Task SetConnectedAsync(bool connected)
        {
            _state.IsConnected = connected;
            _state.RadioPowerOn = connected;
            if (!connected) _state.EmptyMemoryChannel = false;
            // The first reads after connecting aren't changes.
            if (connected) ChangeWatch.Arm(); else ChangeWatch.Disarm();

            // Leave the frontend's "connecting…" overlay once we have a link, in
            // the same way the Phase 1 stub did.
            AppStatus.InitializationStatus = connected ? "complete" : _keptOff ? "disconnected" : "initializing";

            // Sent, not awaited, like every other broadcast here: a send to all
            // browsers finishes only when the slowest has taken it, and a frozen
            // browser takes nothing until SignalR gives up on it, minutes later.
            // The poll loop must never wait on a browser (D#51). The value is
            // also polled via /api/cat/status/init.
            _ = _hubContext.Clients.All.SendAsync("InitializationStatus", AppStatus.InitializationStatus)
                .ContinueWith(t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Count one completed sweep into the rolling rate window and publish the
        /// rate when the window closes. Serial reader thread only.
        /// </summary>
        private void AccumulateSweepRate(long nowTicks)
        {
            long elapsed = nowTicks - _rateWindowStartTicks;

            // First sweep, or the stream stopped and started again: open a fresh
            // window rather than averaging across the gap, which would report a
            // rate far below the real one for the first window after a restart.
            if (_rateWindowStartTicks == 0 || elapsed > ScopeRateWindowMs * 4)
            {
                _rateWindowStartTicks = nowTicks;
                _rateWindowSweeps = 0;
                return;
            }

            _rateWindowSweeps++;
            if (elapsed < ScopeRateWindowMs)
                return;

            Interlocked.Exchange(ref _sweepsPerSecond, _rateWindowSweeps * 1000.0 / elapsed);
            _rateWindowStartTicks = nowTicks;
            _rateWindowSweeps = 0;
        }

        // Choose the inter-poll delay based on whether the scope is currently
        // streaming, and — while it is — log the frame-drop rate every ~5 s so the
        // effect is measurable. The scope counts as live if a sweep completed
        // within the last second (a sweep arrives a few times a second when on).
        private int ScopeAwarePollIntervalMs()
        {
            long now = Environment.TickCount64;
            bool scopeStreaming = now - Volatile.Read(ref _lastSweepTicks) < 1000;
            if (!scopeStreaming)
                return PollIntervalMs;

            // Seed the baseline the first time we see the scope live so the first
            // logged window measures a real 5 s, not everything since startup.
            if (_lastScopeLogTicks == 0)
            {
                _lastScopeLogTicks = now;
                _lastLoggedSweeps = _scope.SweepsCompleted;
                _lastLoggedDiscards = _scope.SweepsDiscarded;
            }
            else if (now - _lastScopeLogTicks >= 5000)
            {
                long sweeps = _scope.SweepsCompleted;
                long discards = _scope.SweepsDiscarded;
                long dSweeps = sweeps - _lastLoggedSweeps;
                long dDiscards = discards - _lastLoggedDiscards;
                long attempts = dSweeps + dDiscards;
                if (attempts > 0)
                {
                    _logger.LogDebug(
                        "[CivRadioController] Scope: {Sweeps} sweeps, {Discards} dropped ({Pct:0.0}%) in last {Secs:0.0}s",
                        dSweeps, dDiscards, 100.0 * dDiscards / attempts,
                        (now - _lastScopeLogTicks) / 1000.0);
                }
                _lastScopeLogTicks = now;
                _lastLoggedSweeps = sweeps;
                _lastLoggedDiscards = discards;
            }

            return ScopePollIntervalMs;
        }

        private static async Task DelayQuiet(int ms, CancellationToken ct)
        {
            try { await Task.Delay(ms, ct); }
            catch (OperationCanceledException) { /* shutting down */ }
        }
    }
}
