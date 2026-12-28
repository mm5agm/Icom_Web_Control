using RadioWebControl.Core.Services.TxAlert;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;
using Icom_Web_Control.Hubs;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Icom_Web_Control.Pages
{
    public class SettingsModel : PageModel
    {
        private readonly ISettingsService _settingsService;
        private readonly ILogger<SettingsModel> _logger;
        private readonly IRadioController _radio;
        private readonly IHostApplicationLifetime _lifetime;
        private readonly IHubContext<RadioHub> _hubContext;
        private readonly HttpPortInfo _portInfo;
        private readonly DxClusterCredentialsStore _dxClusterCredentials;
        private readonly RadioNetworkLoginStore _networkLogin;
        private readonly ICivClient _link;
        private readonly Services.Audio.IProgramSoundOutput _programSound;
        private readonly Services.Audio.IProgramSoundInput _programInput;

        /// <summary>
        /// The port IWC is actually listening on right now. This is the port
        /// the displayed network URLs on the Settings page use — so the
        /// Local-Access / Network-Access boxes always show something that
        /// actually works, even when the configured Settings.HttpPort has been
        /// changed but the app hasn't yet been restarted.
        /// </summary>
        public int CurrentRunningPort => _portInfo.Port;

        [BindProperty]
        public ApplicationSettings Settings { get; set; } = new();

        /// <summary>True when a DX cluster password is saved in the separate credential store.</summary>
        public bool DxClusterHasPassword => _dxClusterCredentials.HasPassword();

        /// <summary>Write-only input for replacing the DX cluster password; never filled on GET.</summary>
        [BindProperty]
        public string? DxClusterPasswordInput { get; set; }

        /// <summary>When ticked on save, removes any saved DX cluster password.</summary>
        [BindProperty]
        public bool ClearDxClusterPassword { get; set; }

        /// <summary>True when the radio's Network User ID and password are saved for the address in Settings.</summary>
        public bool NetworkHasLogin => _networkLogin.For(Settings.NetworkHost) != null;

        /// <summary>The radio's Network User ID and password. Write-only: never filled on GET.</summary>
        [BindProperty]
        public string? NetworkUserInput { get; set; }
        [BindProperty]
        public string? NetworkPasswordInput { get; set; }

        /// <summary>When ticked on save, removes the saved user ID and password.</summary>
        [BindProperty]
        public bool ClearNetworkLogin { get; set; }

        /// <summary>The way IWC is reaching the radio now, for the page's summary.</summary>
        public string LiveLink => !_radio.IsConnected ? "not connected"
            : _link.NetworkAddress is { } address ? $"connected over the network ({address})" : $"connected over USB ({_link.PortName})";

        /// <summary>
        /// Path the SdrplayDllResolver would currently auto-detect, or null
        /// if no SDRplay install was found in any of the standard locations.
        /// Shown on the Settings page next to the manual override input so
        /// users can see whether auto-detect is working and grab the path
        /// with one click if they want to fill the override.
        /// </summary>
        public string? DetectedSdrplayInstallPath { get; set; }

        [TempData]
        public string? StatusMessage { get; set; } = string.Empty;

        /// <summary>
        /// Set after a save where a restart-sensitive setting (most importantly
        /// RadioModel) was changed. Lifts the user past the bug reported as
        /// Issue #9 — the change has been written to disk and is picked up by
        /// backend services on their next read, but some frontend state and
        /// any open browser tabs from before the change can show the old radio.
        /// A full restart is the unambiguous way to reset everything.
        /// </summary>
        [TempData]
        public string? RestartRequiredReason { get; set; }

        /// <summary>
        /// False while the CI-V port is not open. The Radio &amp; CAT section
        /// opens itself in that state, because the "port not found" banner
        /// on the main page sends people here to fix exactly that, and a
        /// collapsed section under a read-only summary looks like a page
        /// that cannot be edited (#43).
        /// </summary>
        public bool RadioConnected => _radio.IsConnected;

        public List<string> NetworkAddresses { get; set; } = new();

        /// <summary>
        /// The Windows recording devices the CW reader could listen to.
        ///
        /// Enumerated on the server rather than fetched by the browser so the
        /// stored choice can be re-offered even when the device is not present
        /// - the radio being switched off while the operator edits an unrelated
        /// setting must not silently clear their device on the next save.
        /// </summary>
        public List<string> CwAudioDeviceNames { get; set; } = new();

        /// <summary>Why the radio's sound can't go to other programs here, or null.</summary>
        public string? ProgramSoundUnavailable => _programSound.Unavailable;

        /// <summary>The virtual cables on this computer, the one to choose first, and the saved one even if it has gone.</summary>
        public List<string> ProgramSoundDevices => _programSound.Devices().Where(Services.Audio.ProgramSoundService.IsCable)
            .Append(Settings.ProgramSoundDevice ?? "").Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(Services.Audio.ProgramSoundService.IsTheOneToChoose).ToList();

        /// <summary>The virtual cables WSJT-X's transmit sound could come from, and the saved one even if it has gone.</summary>
        public List<string> ProgramTransmitSoundDevices => _programInput.Devices().Where(Services.Audio.ProgramTransmitSoundService.IsCable)
            .Append(Settings.ProgramTransmitSoundDevice ?? "").Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

        public SettingsModel(
            ISettingsService settingsService,
            ILogger<SettingsModel> logger,
            IRadioController radio,
            IHostApplicationLifetime lifetime,
            IHubContext<RadioHub> hubContext,
            HttpPortInfo portInfo,
            DxClusterCredentialsStore dxClusterCredentials,
            RadioNetworkLoginStore networkLogin,
            ICivClient link,
            Services.Audio.IProgramSoundOutput programSound,
            Services.Audio.IProgramSoundInput programInput)
        {
            _settingsService = settingsService;
            _logger = logger;
            _radio = radio;
            _lifetime = lifetime;
            _hubContext = hubContext;
            _portInfo = portInfo;
            _dxClusterCredentials = dxClusterCredentials;
            _networkLogin = networkLogin;
            _link = link;
            _programSound = programSound;
            _programInput = programInput;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Settings = await _settingsService.GetSettingsAsync();
            Settings.BandPlan = Settings.BandPlan switch { "UK" => "Region1", "USA" => "Region2", var v => v };
            Settings.TxToggleKey = NormalizeTxToggleKey(Settings.TxToggleKey);
            NetworkAddresses = GetLocalIPAddresses();
            CwAudioDeviceNames = BuildCwAudioDeviceNames(Settings.CwAudioDeviceName);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // DX cluster host/callsign also allowed empty (empty = feature disabled).
            ModelState.Remove("Settings.DxClusterHost");
            ModelState.Remove("Settings.HttpsSanHosts");
            ModelState.Remove("Settings.DxClusterLoginCallsign");
            ModelState.Remove(nameof(DxClusterPasswordInput));
            ModelState.Remove("Settings.DxClusterPostLoginCommands");
            ModelState.Remove("Settings.ConnectionMode");
            ModelState.Remove("Settings.NetworkHost");
            ModelState.Remove("Settings.ProgramSoundDevice");
            ModelState.Remove("Settings.ProgramTransmitSoundDevice");
            ModelState.Remove(nameof(NetworkUserInput));
            ModelState.Remove(nameof(NetworkPasswordInput));
            var saved = await _settingsService.GetSettingsAsync();
            var network = ReadNetworkFields(saved, _networkLogin, Settings, NetworkUserInput, NetworkPasswordInput, ClearNetworkLogin);
            if (network.Problem != null) ModelState.AddModelError("Settings.NetworkHost", network.Problem);
            // Accessibility TX shortcut is optional — empty = disabled.
            ModelState.Remove("Settings.TxToggleKey");
            // "no device chosen" is a legitimate saved value, and without this
            // the implicit [Required] that <Nullable>enable</Nullable> puts on
            // a non-nullable string blocks the whole save with no visible
            // error - the same trap the DX cluster fields above are dodging.
            ModelState.Remove("Settings.CwAudioDeviceName");

            // An unchosen port is the fresh-install state (the default is blank
            // rather than the port this app was developed on — #43). It is still
            // not savable, but the implicit [Required] above would report it as
            // "The SerialPort field is required", which says nothing about what
            // to do; replace it with the instruction.
            // Over the network there may be no port to choose.
            bool noPort = string.IsNullOrWhiteSpace(Settings.SerialPort);
            if (noPort)
            {
                ModelState.Remove("Settings.SerialPort");
                Settings.SerialPort = "";
                if (!network.Ready)
                    ModelState.AddModelError("Settings.SerialPort",
                        "Choose the COM port your radio is connected to, or press Find my radio.");
            }

            if (!ModelState.IsValid)
            {
                // Log every ModelState error so we can see exactly which
                // field failed validation. Without this the page silently
                // redisplays with no visible error indication.
                foreach (var (key, entry) in ModelState)
                {
                    foreach (var err in entry.Errors)
                    {
                        _logger.LogWarning("[Settings] Validation error on {Key}: {Msg}",
                            key, err.ErrorMessage);
                    }
                }
                var shown = new[] { "Settings.NetworkHost", "Settings.SerialPort" }
                    .Select(k => ModelState.TryGetValue(k, out var e) && e.Errors.Count > 0 ? e.Errors[0].ErrorMessage : null)
                    .FirstOrDefault(m => m != null);
                StatusMessage = shown != null
                    ? "❌ Settings not saved — " + shown
                    : "❌ Settings not saved — see console log for validation errors.";
                NetworkAddresses = GetLocalIPAddresses();
                CwAudioDeviceNames = BuildCwAudioDeviceNames(Settings.CwAudioDeviceName);
                return Page();
            }

            // Validate Serial Port format: COM ports on Windows, device paths
            // elsewhere (the manual's section 2.4 has Mac users choose /dev/cu.*).
            if (!noPort && !IsValidSerialPort(Settings.SerialPort))
            {
                ModelState.AddModelError("Settings.SerialPort",
                    OperatingSystem.IsWindows()
                        ? "Serial port must start with 'COM' (e.g., COM3, COM4)."
                        : "Serial port must be a device path (e.g. /dev/cu.usbserial-…).");
                NetworkAddresses = GetLocalIPAddresses();
                CwAudioDeviceNames = BuildCwAudioDeviceNames(Settings.CwAudioDeviceName);
                return Page();
            }

            if (!WebBindAddress.TryParse(Settings.WebAddress, out _, out var webAddressError))
            {
                ModelState.AddModelError("Settings.WebAddress", webAddressError!);
                StatusMessage = "❌ Settings not saved — invalid Web Server address.";
                NetworkAddresses = GetLocalIPAddresses();
                CwAudioDeviceNames = BuildCwAudioDeviceNames(Settings.CwAudioDeviceName);
                return Page();
            }

            try
            {
                // Read-modify-write: load current settings so fields not on this form
                // (external app paths, LastRadioState, etc.) are not overwritten with defaults.
                var current = await _settingsService.GetSettingsAsync();

                // Capture pre-change values for restart-sensitive fields BEFORE we
                // overwrite `current` — used below to decide whether the user
                // needs to restart for the change to fully take effect (Issue #9).
                var oldRadioModel = current.RadioModel;
                var oldWebAddress = current.WebAddress;
                var oldHttpPort   = current.HttpPort;
                var oldHttpsEnabled = current.HttpsEnabled;
                var oldHttpsPort    = current.HttpsPort;

                // Capture pre-change CAT connection values so the radio reconnect
                // below only fires when something that actually affects the CAT
                // link changed — previously it ran unconditionally on every save,
                // including fields like Accessibility/Voice Control toggles that
                // have nothing to do with the radio connection.
                var oldSerialPort = current.SerialPort;
                var oldBaudRate   = current.BaudRate;
                var oldNetwork    = (current.ConnectionMode, current.FullNetwork, current.NetworkTransmit, current.NetworkHost, current.NetworkControlPort, _networkLogin.Version);

                current.RadioModel        = Settings.RadioModel;
                // HttpPort is bound from a number input; clamp to a sane range.
                // 1024+ avoids privileged-port territory; we'd reach the upper
                // limit through user typo long before normal use.
                current.HttpPort          = (Settings.HttpPort >= 1 && Settings.HttpPort <= 65535)
                    ? Settings.HttpPort
                    : 8080;
                current.HttpsEnabled      = Settings.HttpsEnabled;
                current.HttpsPort         = (Settings.HttpsPort >= 1 && Settings.HttpsPort <= 65535)
                    ? Settings.HttpsPort
                    : 8444;
                current.HttpsSanHosts     = Settings.HttpsSanHosts ?? "";
                current.SerialPort        = Settings.SerialPort;
                current.BaudRate          = Settings.BaudRate;
                current.ConnectionMode    = network.Mode;
                current.FullNetwork       = network.Full;
                current.NetworkTransmit   = Settings.NetworkTransmit && RadioProfile.ForModel(Settings.RadioModel)?.CivTimeOutTimerItem != null;
                current.NetworkHost       = network.Host;
                current.NetworkControlPort = network.Port;
                // The login is kept in its own file, never in settings.
                if (network.NewLogin != null) _networkLogin.Save(network.NewLogin);
                else if (ClearNetworkLogin) _networkLogin.Clear();
                current.WebAddress        = Settings.WebAddress;
                // Read by RadioHub on every disconnect, so it applies without a
                // restart -- and it is deliberately not in the restart reasons
                // below for that reason.
                current.AutoShutdownWhenNoBrowsers = Settings.AutoShutdownWhenNoBrowsers;
                // Read at connect and at stop, so these apply without a restart too.
                current.PowerOnAtStart    = Settings.PowerOnAtStart;
                current.PowerOffAtExit    = Settings.PowerOffAtExit;
                current.TxInhibitAtExit   = Settings.TxInhibitAtExit;
                current.TxAlertEnabled    = Settings.TxAlertEnabled;
                current.TxAlertSwrLimit   = TxAlertLimits.ClampSwr(Settings.TxAlertSwrLimit);
                current.TxAlertAlcEnabled = Settings.TxAlertAlcEnabled;
                current.TxAlertAlcPercent = TxAlertLimits.ClampAlcPercent(Settings.TxAlertAlcPercent);
                current.SwrStopEnabled    = Settings.SwrStopEnabled;
                current.SwrStopLimit      = RadioWebControl.Core.Services.TxSafety.SwrStopLimits.Clamp(Settings.SwrStopLimit);
                // External-SDR spectrum config was removed from the Settings page
                // (the IC-7300's scope comes over CI-V, not an IF-tapped SDR).
                // The Sdr* fields are left untouched here so their persisted
                // values survive the read-modify-write; the CI-V scope work
                // (Phase 3 block 6) will decide their ultimate fate.
                current.BandPlan          = Settings.BandPlan;
                current.AutoModeChangeOnTune = Settings.AutoModeChangeOnTune;
                // Icom IC-7300 / MkII is a direct-sampling SDR with no roofing
                // filters and no CAT filter-selection command, so there is nothing
                // to configure. Keep the list empty. (Field retained on the model
                // as a migration anchor from the inherited Yaesu code.)
                current.InstalledRoofingFilters = new List<string>();
                if (Settings.CwMessages != null && Settings.CwMessages.Count == 5)
                    current.CwMessages = Settings.CwMessages;

                // CW reader. The width is clamped rather than validated so a
                // hand-edited settings file cannot ask for something the
                // filter ladder has no rung anywhere near; the controller
                // snaps within that range anyway.
                // Hidden with Full network operation off; what was saved stays.
                if (network.Full)
                {
                    current.ProgramSoundDevice = (Settings.ProgramSoundDevice ?? "").Trim();
                    current.ProgramTransmitSoundDevice = (Settings.ProgramTransmitSoundDevice ?? "").Trim();
                }
                current.CwAudioDeviceName = (Settings.CwAudioDeviceName ?? "").Trim();
                current.CwReaderFilterHz  = Math.Clamp(Settings.CwReaderFilterHz, 50, 1000);
                current.CwReaderUseApf    = Settings.CwReaderUseApf;
                // The gains belong to the Remote Audio page, so they aren't copied here.
                current.AudioStreamingEnabled = Settings.AudioStreamingEnabled;
                // Contest Mode arrived with its checkbox and without this
                // line, so the switch would not stay where it was put: this
                // handler copies field by field, and a property it does not
                // name is discarded on save behind a "saved successfully".
                current.RttyContestMode    = Settings.RttyContestMode;
                current.RttyTunerSetMode   = Settings.RttyTunerSetMode;
                current.RttyTunerMode      = Icom_Web_Control.Services.Rtty.RttyTunerModeService.Normalise(Settings.RttyTunerMode)
                                             ?? current.RttyTunerMode;
                current.RttyAutoCentreMark = Settings.RttyAutoCentreMark;

                // DX cluster settings — copy through. Normalise callsign to upper case.
                current.DxClusterEnabled         = Settings.DxClusterEnabled;
                current.DxClusterHost            = (Settings.DxClusterHost ?? "").Trim();
                current.DxClusterPort            = Settings.DxClusterPort > 0 ? Settings.DxClusterPort : 7300;
                current.DxClusterLoginCallsign   = (Settings.DxClusterLoginCallsign ?? "").Trim().ToUpperInvariant();
                current.DxSpotAgeMinutes         = Settings.DxSpotAgeMinutes > 0 ? Settings.DxSpotAgeMinutes : 15;
                current.DxClusterPostLoginCommands = Settings.DxClusterPostLoginCommands ?? "";

                // DX cluster password: kept in its own file, never in settings.
                // Blank keeps the saved one; the tick box clears it.
                if (ClearDxClusterPassword)
                    _dxClusterCredentials.ClearPassword();
                else if (!string.IsNullOrWhiteSpace(DxClusterPasswordInput))
                    _dxClusterCredentials.SavePassword(DxClusterPasswordInput);

                // N1MM Logger+ spot feed
                current.N1mmSpotFeedEnabled      = Settings.N1mmSpotFeedEnabled;
                current.N1mmSpotFeedPort         = Icom_Web_Control.Services.N1mm.N1mmSpotFeed.ClampPort(Settings.N1mmSpotFeedPort);
                current.N1mmSpotFeedRelayCluster = Settings.N1mmSpotFeedRelayCluster;
                current.Log4omCallsignEnabled = Settings.Log4omCallsignEnabled;
                current.Log4omHost = RadioWebControl.Core.Services.Loggers.Log4omRemoteControl.CleanHost(Settings.Log4omHost);
                current.Log4omPort = RadioWebControl.Core.Services.Loggers.Log4omRemoteControl.ClampPort(Settings.Log4omPort);
                current.N1mmSpotFeedAllowNetwork = Settings.N1mmSpotFeedAllowNetwork;
                current.RigctldAllowNetwork = Settings.RigctldAllowNetwork;

                // HRD Logbook port and the N3FJP link
                current.HrdServerEnabled      = Settings.HrdServerEnabled;
                current.HrdServerPort         = Icom_Web_Control.Services.Hrd.HrdServer.ClampPort(Settings.HrdServerPort);
                current.HrdServerAllowNetwork = Settings.HrdServerAllowNetwork;
                current.AcLogEnabled          = Settings.AcLogEnabled;
                current.AcLogHost             = Icom_Web_Control.Services.AcLog.AcLogClient.CleanHost(Settings.AcLogHost);
                current.AcLogPort             = Icom_Web_Control.Services.AcLog.AcLogClient.ClampPort(Settings.AcLogPort);
                current.AcLogSendWsjtxQsos    = Settings.AcLogSendWsjtxQsos;
                current.AcLogSendSpotCalls    = Settings.AcLogSendSpotCalls;
                current.DxLabCommanderEnabled   = Settings.DxLabCommanderEnabled;
                current.DxLabCommanderAllowTune = Settings.DxLabCommanderAllowTune;
                current.DxKeeperSendSpotCalls   = Settings.DxKeeperSendSpotCalls;

                // Accessibility
                current.ShowFrequencyArrowButtons = Settings.ShowFrequencyArrowButtons;
                // Space cannot round-trip as a lone " " through HTML form posts —
                // store the KeyboardEvent.code token "Space" (and migrate legacy " ").
                current.TxToggleKey = NormalizeTxToggleKey(Settings.TxToggleKey);

                // Voice Control (v1)
                current.VoiceControlEnabled = Settings.VoiceControlEnabled;
                current.VoiceSpokenConfirmationEnabled = Settings.VoiceSpokenConfirmationEnabled;

                // Pseudo-dual receiver (Phase 5)
                current.PseudoDualReceiverEnabled = Settings.PseudoDualReceiverEnabled;
                // Cross-band watch and its peek interval are not on this page:
                // the X-Watch keys set them (RadioController), so a save here
                // leaves them as they are.
                // Watch-panel (VFO B) span-button behaviour; fall back to the
                // ZoomIn default for any unrecognised value.
                current.PseudoDualWatchSpanMode =
                    Settings.PseudoDualWatchSpanMode is "ZoomIn" or "Shared" or "Hidden"
                        ? Settings.PseudoDualWatchSpanMode
                        : "ZoomIn";

                await _settingsService.SaveSettingsAsync(current);

                // Only reconnect the radio if something that actually affects the
                // CAT link changed — Radio Model (different init command set),
                // Serial Port, or Baud Rate. Previously this ran on every save
                // regardless of which field changed, so even an unrelated toggle
                // (e.g. Accessibility/Voice Control) would visibly reconnect the
                // radio.
                bool catConnectionChanged =
                       !string.Equals(oldRadioModel, current.RadioModel, StringComparison.Ordinal)
                    || !string.Equals(oldSerialPort, current.SerialPort, StringComparison.OrdinalIgnoreCase)
                    || oldBaudRate != current.BaudRate
                    || oldNetwork != (current.ConnectionMode, current.FullNetwork, current.NetworkTransmit, current.NetworkHost, current.NetworkControlPort, _networkLogin.Version);

                if (catConnectionChanged)
                {
                    // Reset initialization status so app will try again
                    Icom_Web_Control.Services.AppStatus.InitializationStatus = "initializing";

                    // The CI-V port changed, so ask the seam to reconnect on the new
                    // port in the background rather than awaiting it here — a connect
                    // can take a moment and awaiting it would make Save appear to hang
                    // (wa6auf11, #73 follow-up). CivRadioController owns the link and
                    // also auto-reconnects on its own loop; this just nudges it to pick
                    // up the new setting immediately. Its own catch means this never
                    // surfaces an unobserved exception.
                    _ = _radio.ConnectAsync();
                }

                StatusMessage = "✓ Settings saved successfully." + network.Note;

                // Decide whether a restart is needed. Backend services re-read
                // settings from disk on each request, so most field changes
                // are picked up immediately — but a radio-model change can
                // leave stale state in any browser tab opened before the
                // change, and a WebAddress change requires Kestrel to rebind.
                // A full app restart resets everything unambiguously.
                var reasons = new List<string>();
                if (!string.Equals(oldRadioModel, current.RadioModel, StringComparison.Ordinal))
                    reasons.Add($"radio model ({oldRadioModel} → {current.RadioModel})");
                if (!string.Equals(oldWebAddress, current.WebAddress, StringComparison.Ordinal))
                    reasons.Add($"web server address ({oldWebAddress} → {current.WebAddress})");
                if (oldHttpPort != current.HttpPort)
                    reasons.Add($"HTTP port ({oldHttpPort} → {current.HttpPort})");
                if (oldHttpsEnabled != current.HttpsEnabled || oldHttpsPort != current.HttpsPort)
                    reasons.Add("HTTPS settings");
                if (reasons.Count > 0)
                {
                    RestartRequiredReason = string.Join(" and ", reasons);
                }

                _logger.LogInformation(
                    "Settings updated: RadioModel={RadioModel}, SerialPort={SerialPort}, BaudRate={BaudRate}, WebAddress={WebAddress}",
                    Settings.RadioModel, Settings.SerialPort, Settings.BaudRate, Settings.WebAddress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving settings");
                StatusMessage = "❌ Error saving settings. Please try again.";
                ModelState.AddModelError(string.Empty, "An error occurred while saving settings.");
                NetworkAddresses = GetLocalIPAddresses();
                CwAudioDeviceNames = BuildCwAudioDeviceNames(Settings.CwAudioDeviceName);
                return Page();
            }

            return RedirectToPage();
        }

        /// <summary>
        /// Restart Now action — invoked from the restart-required banner on the
        /// Settings page. Spawns a small detached helper that waits two seconds
        /// then relaunches the IWC executable, broadcasts ServerShutdown so any
        /// open browser tab shows "Icom Web Control is restarting",
        /// and stops the host. The pages reload themselves once the app is back.
        ///
        /// Restart only works when running as the published `Icom_Web_Control.exe`
        /// — if IWC was launched via `dotnet run` the auto-relaunch path is
        /// skipped, but the host still stops cleanly. Dev users can rerun
        /// `dotnet run` manually.
        /// </summary>
        public async Task<IActionResult> OnPostRestartAsync()
        {
            // Tell open browser tabs the server is going down so they don't sit
            // on stale data. Best-effort — short timeout so we don't block the
            // restart if SignalR is slow.
            try
            {
                await _hubContext.Clients.All
                    .SendAsync("RadioStateUpdate", new { property = "ServerShutdown", value = true, restart = true })
                    .WaitAsync(TimeSpan.FromMilliseconds(300));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to broadcast ServerShutdown before restart");
            }

            // Schedule a relaunch of the same exe. We use a detached cmd helper
            // that waits 2 s (long enough for the current host to fully stop and
            // release its HTTP port) and then `start`s the exe — `start` returns
            // immediately so cmd exits cleanly, leaving the new IWC running.
            try
            {
                var exePath = Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrEmpty(exePath) &&
                    exePath.EndsWith("Icom_Web_Control.exe", StringComparison.OrdinalIgnoreCase) &&
                    System.IO.File.Exists(exePath))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName  = "cmd.exe",
                        Arguments = $"/c timeout /t 2 /nobreak >nul && start \"\" \"{exePath}\"{RadioWebControl.Core.Services.RigName.RestartArguments(Environment.ProcessId)}",
                        UseShellExecute = false,
                        CreateNoWindow  = true,
                    });
                    _logger.LogInformation("Scheduled IWC relaunch via detached cmd helper: {Exe}", exePath);
                }
                else
                {
                    _logger.LogWarning("Skipping auto-relaunch — running under dotnet run or exe not found. User will need to relaunch manually.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to schedule IWC relaunch — user will need to relaunch manually");
            }

            // A restart is not the operator closing the app: leave the radio on.
            Icom_Web_Control.Services.AppLifecycle.RestartRequested = true;

            // Stop the host. Hosted services (MeterPollingService, the tray icon,
            // etc.) get their StopAsync calls; the multiplexer's serial port is
            // closed cleanly via RadioInitializationService.StopAsync.
            _lifetime.StopApplication();
            return new EmptyResult();
        }

        /// <summary>
        /// Every recording device WinMM reports, plus the stored choice if it
        /// is not among them. The absent one is kept in the list because the
        /// dropdown is what gets posted back: drop it and an operator who
        /// saves anything on this page while the radio is unplugged loses the
        /// device they picked, and the reader then fails with "no CW audio
        /// device has been chosen" for a reason they never did.
        /// </summary>
        private static List<string> BuildCwAudioDeviceNames(string? stored)
        {
            var names = Services.Cw.CwAudioDevices.List().Select(d => d.Name).ToList();
            if (!string.IsNullOrWhiteSpace(stored) &&
                !names.Contains(stored, StringComparer.OrdinalIgnoreCase))
            {
                names.Add(stored);
            }
            return names;
        }

        private List<string> GetLocalIPAddresses()
        {
            var addresses = new List<string>();

            try
            {
                var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(ni => ni.OperationalStatus == OperationalStatus.Up &&
                                ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

                foreach (var networkInterface in networkInterfaces)
                {
                    var ipProperties = networkInterface.GetIPProperties();
                    foreach (var ip in ipProperties.UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork) // IPv4 only
                        {
                            addresses.Add(ip.Address.ToString());
                        }
                    }
                }

                _logger.LogDebug("Detected network addresses: {Addresses}", string.Join(", ", addresses));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to detect network addresses");
            }

            return addresses;
        }

        /// <summary>
        /// Space cannot round-trip through an HTML form as a lone " " (Tag Helpers
        /// and browsers treat whitespace-only input values as empty). Persist the
        /// KeyboardEvent.code token instead; migrate any legacy " " on save.
        /// </summary>
        private static string NormalizeTxToggleKey(string? key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (key == " " || key.Equals("Space", StringComparison.OrdinalIgnoreCase))
                return "Space";
            return key;
        }

        /// <summary>Windows: COM ports. Mac, Linux and Pi: serial device nodes under /dev.</summary>
        internal sealed record NetworkFields(string Mode, string Host, int Port, RadioNetworkLoginStore.Login? NewLogin, bool Ready, string? Problem, string Note = "", bool Full = false);

        /// <summary>
        /// Checks the network fields before anything is saved. With USB only they are
        /// hidden, so what was saved stays and what a browser may have filled in is ignored.
        /// </summary>
        internal static NetworkFields ReadNetworkFields(ApplicationSettings saved, RadioNetworkLoginStore store,
            ApplicationSettings typed, string? user, string? password, bool clear)
        {
            var mode = ConnectionModes.Clean(typed.ConnectionMode);
            // The mode under it is kept as it was, for when it is switched off again.
            bool full = typed.FullNetwork && RadioProfile.ForModel(typed.RadioModel) is { HasNetwork: true };
            bool needed = full || mode == ConnectionModes.Network;
            var useUsb = full ? "switch Full network operation off" : "choose USB";
            if (mode == ConnectionModes.Serial && !full)
                return new(mode, saved.NetworkHost ?? "", saved.NetworkControlPort, null, false, null);

            var host = (typed.NetworkHost ?? "").Trim();
            int port = typed.NetworkControlPort is >= 1 and <= 65533 ? typed.NetworkControlPort : LanLink.DefaultControlPort;
            NetworkFields Wrong(string problem) => new(mode, host, port, null, false, problem, "", full);

            if (host.Length == 0)
                return needed
                    ? Wrong("Enter the radio's network address, or press Find it on my network.")
                    : new(mode, host, port, null, false, null);
            // Said only when the network is asked for: Auto on another radio is just USB.
            if (RadioProfile.ForModel(typed.RadioModel) is { HasNetwork: false })
                return Wrong($"The {typed.RadioModel} has no network socket. Choose USB, or clear the network address.");
            if (HomeNetwork.HostProblem(host) is { } hostProblem) return Wrong(hostProblem);

            bool typedLogin = !string.IsNullOrWhiteSpace(user) || !string.IsNullOrEmpty(password);
            if (clear && !typedLogin)
                return needed
                    ? Wrong($"This connection needs the radio's user ID and password. To clear them, first {useUsb}.")
                    : new(mode, host, port, null, false, null, " IWC will use USB, because it has no user ID and password for the network.");

            var (login, problem) = store.Resolve(host, user, password);
            if (problem != null)
                return needed || typedLogin
                    ? Wrong(problem)
                    : new(mode, host, port, null, false, null, " IWC will use USB until you enter the radio's network user ID and password for this address.");
            return new(mode, host, port, typedLogin ? login : null, true, null, "", full);
        }

        internal static bool IsValidSerialPort(string? port, bool? windows = null)
        {
            if (string.IsNullOrWhiteSpace(port)) return false;
            if (windows ?? OperatingSystem.IsWindows())
                return port.StartsWith("COM", StringComparison.OrdinalIgnoreCase);
            return port.StartsWith("/dev/", StringComparison.Ordinal);
        }
    }
}