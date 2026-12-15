using RadioWebControl.Core.Services.Loggers.DxLab;
using Icom_Web_Control.Services.Hrd;

namespace Icom_Web_Control.Services.DxLab
{
    /// <summary>
    /// Stands in for DXLab Commander, so DXKeeper and SpotCollector follow
    /// the radio's frequency and mode while IWC holds the COM port. Commander
    /// itself can't open the port then, and DXKeeper takes frequency and mode
    /// from nowhere else (from YWC; Rick W2JAZ, 2026-12-08: a 20 m CW QSO
    /// logged as 40 m). IWC answers to Commander's DDE name (core
    /// CommanderDdeServer); DXKeeper and SpotCollector connect to it as if it
    /// were Commander, and a spot clicked in IWC goes into DXKeeper's Capture
    /// window.
    ///
    /// Receive only. DXLab may change frequency and mode (a spot clicked in
    /// SpotCollector) when Settings allows it, through the same checks as the
    /// HRD server; transmit requests are refused. Windows only, off by
    /// default. Settings are read every two seconds, so turning it on or off
    /// takes effect without a restart.
    /// </summary>
    public sealed class DxLabCommanderService : BackgroundService
    {
        private static readonly TimeSpan SettingsPoll = TimeSpan.FromSeconds(2);

        private readonly ISettingsService _settings;
        private readonly ILogger<DxLabCommanderService> _logger;
        private readonly ICommanderRadio _radio;
        private CommanderDdeServer? _server;
        private string? _lastError;
        private bool _warned;

        public DxLabCommanderService(IRadioController radio, RadioStateService state,
            ISettingsService settings, ILogger<DxLabCommanderService> logger)
            : this(new IwcCommanderRadio(state, new IwcHrdRadio(radio, state, logger, "DXLab"), logger), settings, logger) { }

        internal DxLabCommanderService(ICommanderRadio radio, ISettingsService settings, ILogger<DxLabCommanderService> logger)
        {
            _radio = radio;
            _settings = settings;
            _logger = logger;
        }

        /// <summary>For the Settings page: answering as Commander, DXLab
        /// programs connected, and why it couldn't start.</summary>
        public (bool Running, int Clients, string? Error) Status =>
            (_server?.Running ?? false, _server?.ClientCount ?? 0, _lastError);

        /// <summary>Whether a clicked spot's call should go to DXKeeper.</summary>
        public async Task<bool> SpotCallsWantedAsync()
        {
            var s = await _settings.GetSettingsAsync();
            return s.DxLabCommanderEnabled && s.DxKeeperSendSpotCalls;
        }

        /// <summary>
        /// A clicked spot's call for DXKeeper's Capture window. Null when not
        /// wanted (stand-in or the option off), false when the stand-in isn't
        /// running. The radio's frequency and mode go with the call: on the
        /// bench (2026-12-11) DXKeeper filled no mode from Commander when it got
        /// the call alone.
        /// </summary>
        public async Task<bool?> SendSpotCallAsync(string call)
        {
            if (!await SpotCallsWantedAsync()) return null;
            var server = _server;
            if (server is null || !server.Running) return false;
            var radio = SafeSnapshot();
            server.SendNewEntry(call, radio.RxHz, radio.Mode);
            return true;
        }

        internal CommanderSnapshot SafeSnapshot()
        {
            try { return _radio.Snapshot() ?? CommanderSnapshot.Empty; }
            catch { return CommanderSnapshot.Empty; }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!OperatingSystem.IsWindows()) return;
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    await ReconcileAsync();
                    await Task.Delay(SettingsPoll, stoppingToken);
                }
            }
            catch (OperationCanceledException) { }
            finally
            {
                StopServer();
            }
        }

        private async Task ReconcileAsync()
        {
            bool wanted;
            try { wanted = (await _settings.GetSettingsAsync()).DxLabCommanderEnabled; }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "DXLab Commander stand-in: settings not readable yet");
                return;
            }

            if (!wanted)
            {
                StopServer();
                _lastError = null;
                _warned = false;
                return;
            }
            if (_server is { Running: true }) return;

            // Not running: start it, or try again (real Commander may have closed).
            StopServer();
            var server = new CommanderDdeServer(_radio, m => _logger.LogInformation("{Message}", m), AllowTune);
            if (server.Start())
            {
                _server = server;
                _lastError = null;
                _warned = false;
                return;
            }
            _lastError = server.StartError;
            server.Dispose();
            if (!_warned)
            {
                _logger.LogWarning("DXLab Commander stand-in not started: {Error} IWC keeps trying.", _lastError);
                _warned = true;
            }
        }

        // Called on the DDE thread. GetSettingsAsync completes at once while the
        // settings file is unchanged; refuse if it can't be read.
        private bool AllowTune()
        {
            try { return _settings.GetSettingsAsync().GetAwaiter().GetResult().DxLabCommanderAllowTune; }
            catch { return false; }
        }

        private void StopServer()
        {
            var s = _server;
            _server = null;
            s?.Dispose();
        }

        public override void Dispose()
        {
            StopServer();
            base.Dispose();
        }
    }

    /// <summary>IWC's radio state for the Commander stand-in; tune requests
    /// go through the HRD server's adapter (tunable check).</summary>
    internal sealed class IwcCommanderRadio : ICommanderRadio
    {
        // Modes IWC can set (CivRadioController.ModeNameToIcom); anything else
        // is ignored.
        private static readonly HashSet<string> SettableModes = new(StringComparer.OrdinalIgnoreCase)
            { "LSB", "USB", "CW-U", "CW-L", "FM", "AM", "RTTY-L", "RTTY-U", "DATA-L", "DATA-U", "DATA-FM", "WFM", "DV" };

        private readonly RadioStateService _state;
        private readonly IHrdRadio _radio;
        private readonly ILogger _logger;
        private (long, long, int, string?) _last;
        private DateTime _lastChange = DateTime.MinValue;

        public IwcCommanderRadio(RadioStateService state, IHrdRadio radio, ILogger logger)
        {
            _state = state;
            _radio = radio;
            _logger = logger;
        }

        /// <summary>The mode to set, or null for one IWC can't set.</summary>
        internal static string? SettableMode(string? appMode) =>
            appMode is not null && SettableModes.Contains(appMode) ? appMode.ToUpperInvariant() : null;

        public CommanderSnapshot Snapshot()
        {
            var a = _state.FrequencyA;
            var b = _state.FrequencyB;
            var mode = _state.ModeA;
            var now = (a, b, _state.SplitMode, mode);
            if (now != _last)
            {
                _last = now;
                _lastChange = DateTime.UtcNow;
            }
            return new CommanderSnapshot(a, b, _state.SplitMode != 0, mode, _state.RadioModel ?? "", _state.IsTransmitting, _lastChange);
        }

        public void RequestTune(long hz, string? appMode)
        {
            var mode = SettableMode(appMode);
            _ = Task.Run(async () =>
            {
                try
                {
                    // Mode first, as in YWC: a radio that moves the dial by the
                    // CW pitch on a CW/SSB change would otherwise land 600-odd
                    // Hz off (seen on the FTdx101 2026-12-11).
                    if (mode is not null) await _radio.SetModeAsync(mode, CancellationToken.None);
                    if (hz > 0) await _radio.SetFrequencyAsync(hz, false, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "DXLab: couldn't tune to {Hz} Hz {Mode}", hz, mode);
                }
            });
        }
    }
}
