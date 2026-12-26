using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using RadioWebControl.Core.Services.TxSafety;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ;
using Icom_Web_Control.Services.Civ.Lan;

namespace Icom_Web_Control.Controllers
{
    /// <summary>
    /// Backs the first-run setup wizard (/setup, core/js/setup).
    ///
    /// Like FeatureSetupController it is not a general settings-write
    /// endpoint: it writes the radio model, serial port, baud rate, band
    /// plan and high SWR stop, nothing else, and only values the Settings page
    /// offers (SetupWizardOptions, SwrStopLimits). The connection test is the existing
    /// Test Connection (POST api/cat/reinitialize), which only reads.
    ///
    /// The wizard's extra pages (About you, and one page per feature ticked)
    /// save through POST you and POST extras/{id}. Each of those writes only
    /// the fields its own page shows, by name, and nothing that keys the
    /// radio. Every one of these settings is read live by its service, so no
    /// restart is needed.
    /// </summary>
    [ApiController]
    [Route("api/setup-wizard")]
    public class SetupWizardController : ControllerBase
    {
        private readonly RadioNetworkLoginStore? _networkLogin;
        private readonly ISettingsService _settings;
        private readonly IRadioController? _radio;
        private readonly ILogger<SetupWizardController> _logger;

        /// <summary>Off Windows IWC opens the port only once the USB lines are confirmed (CivRadioController.CheckUsbLines).</summary>
        internal static Func<bool> ChecksUsbLines = () => !OperatingSystem.IsWindows();

        public SetupWizardController(ISettingsService settings, IRadioController? radio,
            ILogger<SetupWizardController> logger, RadioNetworkLoginStore? networkLogin = null)
        {
            _networkLogin = networkLogin;
            _settings = settings;
            _radio = radio;
            _logger = logger;
        }

        /// <summary>The entry in the wizard's port list for a radio on the network.</summary>
        internal const string NetworkPort = "Network (LAN)";

        /// <summary>The computer's serial ports, and the network, for a radio that has a socket for it.</summary>
        [HttpGet("ports")]
        public IActionResult Ports()
        {
            var dir = RadioWebControl.Core.Services.SerialPortPaths.ByIdDir;
            var ports = RadioWebControl.Core.Services.SerialPortPaths.WithById(System.IO.Ports.SerialPort.GetPortNames(),
                OperatingSystem.IsLinux() && Directory.Exists(dir) ? Directory.GetFiles(dir) : [], p => p);
            return Ok(new
            {
                ports = ports.Append(NetworkPort),
                details = new[] { new { port = NetworkPort, description = "IC-7300 MkII or IC-9700 by network lead; receive only for now", role = "" } },
            });
        }

        public sealed record RadioRequest(string? RadioModel, string? SerialPort, int BaudRate);
        public sealed record BandPlanRequest(string? BandPlan);
        public sealed record SwrStopRequest(bool Enabled, double Limit);

        [HttpGet("state")]
        public async Task<IActionResult> State()
        {
            var s = await _settings.GetSettingsAsync();
            var bandPlan = s.BandPlan switch { "UK" => "Region1", "USA" => "Region2", var v => v };
            return Ok(new
            {
                firstRun = _settings.IsFirstRun,
                radioModel = SetupWizardOptions.IsModel(s.RadioModel) ? s.RadioModel : "",
                serialPort = s.FullNetwork || s.ConnectionMode == ConnectionModes.Network ? NetworkPort : s.SerialPort ?? "",
                baudRate = s.BaudRate,
                bandPlan = SetupWizardOptions.IsBandPlan(bandPlan) ? bandPlan : "",
                swrStopEnabled = s.SwrStopEnabled,
                swrStopLimit = SwrStopLimits.Clamp(s.SwrStopLimit),
            });
        }

        /// <summary>
        /// Saves the radio, port and baud rate. If any of them changed the
        /// radio is reconnected before this answers, so the Test Connection
        /// that follows reports the new port.
        /// </summary>
        [HttpPost("radio")]
        public async Task<IActionResult> Radio([FromBody] RadioRequest request, CancellationToken cancellationToken)
        {
            var port = (request.SerialPort ?? "").Trim();
            if (!SetupWizardOptions.IsModel(request.RadioModel))
                return BadRequest(new { error = "Choose a radio from the list." });
            if (port.Length == 0 || port.Length > 260)
                return BadRequest(new { error = "Choose a port." });
            if (!SetupWizardOptions.IsBaud(request.BaudRate))
                return BadRequest(new { error = "Choose a baud rate from the list." });

            var current = await _settings.GetSettingsAsync();
            bool modelChanged = !string.Equals(current.RadioModel, request.RadioModel, StringComparison.Ordinal);
            bool network = port == NetworkPort;
            if (network && RadioProfile.ForModel(request.RadioModel) is not { HasNetwork: true })
                return BadRequest(new { error = $"The {request.RadioModel} has no network socket. Choose its serial port." });
            // A serial port chosen here after Network only means USB from now on.
            var mode = network ? ConnectionModes.Network
                : current.FullNetwork || current.ConnectionMode == ConnectionModes.Network ? ConnectionModes.Serial : current.ConnectionMode;
            if (network) port = current.SerialPort ?? "";
            bool fullNetwork = network && current.FullNetwork;
            bool changed = modelChanged
                || current.ConnectionMode != mode
                || current.FullNetwork != fullNetwork
                || !string.Equals(current.SerialPort, port, StringComparison.OrdinalIgnoreCase)
                || current.BaudRate != request.BaudRate;

            current.RadioModel = request.RadioModel!;
            current.SerialPort = port;
            current.ConnectionMode = mode;
            current.FullNetwork = fullNetwork;
            current.BaudRate = request.BaudRate;
            await _settings.SaveSettingsAsync(current);
            _logger.LogInformation("Setup wizard saved RadioModel={Model}, SerialPort={Port}, BaudRate={Baud}",
                current.RadioModel, current.SerialPort, current.BaudRate);

            // Off Windows the port stays shut until the operator confirms the
            // radio's USB lines are off, so a test now would only say "did not
            // respond". Say why instead.
            string? notReady = network
                ? _networkLogin?.For(current.NetworkHost) != null ? null
                    : "Saved. IWC now needs the radio's network address, user ID and password. Finish the wizard, then enter them in Settings → Network → Radio Connection, " +
                      "where IWC can also find the radio on your network for you."
                : ChecksUsbLines() && current.UsbLinesOffConfirmedFor != current.UsbLinesKey()
                ? $"Saved. IWC won't open {port} until you confirm the radio's USB SEND and USB Keying are OFF: " +
                  "opening it otherwise could make the radio transmit. Finish the wizard, then confirm in Settings → Radio & CAT."
                : null;

            // Reconnect even then: it lets go of the port the operator moved away from.
            if (changed && _radio != null)
            {
                AppStatus.InitializationStatus = "initializing";
                try { await _radio.ConnectAsync(cancellationToken); }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Test Connection, next, reports the state.
                    _logger.LogWarning(ex, "Setup wizard: reconnect after saving failed");
                }
            }

            return Ok(new
            {
                saved = true,
                changed,
                // Same rule as Settings, except on a new installation: nothing
                // was open with the old radio then.
                restartNeeded = modelChanged && !_settings.IsFirstRun,
                notReady,
            });
        }

        [HttpPost("band-plan")]
        public async Task<IActionResult> BandPlan([FromBody] BandPlanRequest request)
        {
            if (!SetupWizardOptions.IsBandPlan(request.BandPlan))
                return BadRequest(new { error = "Choose a band plan from the list." });
            var current = await _settings.GetSettingsAsync();
            current.BandPlan = request.BandPlan!;
            await _settings.SaveSettingsAsync(current);
            _logger.LogInformation("Setup wizard saved BandPlan={BandPlan}", current.BandPlan);
            return Ok(new { saved = true });
        }

        /// <summary>The SWR above which IWC turns transmit off (SwrStopService).</summary>
        [HttpPost("swr-stop")]
        public async Task<IActionResult> SwrStop([FromBody] SwrStopRequest request)
        {
            if (!(request.Limit >= SwrStopLimits.MinLimit && request.Limit <= SwrStopLimits.MaxLimit))
                return BadRequest(new { error = $"Enter an SWR from {SwrStopLimits.MinLimit:0.0} to {SwrStopLimits.MaxLimit:0.0}." });
            var current = await _settings.GetSettingsAsync();
            current.SwrStopEnabled = request.Enabled;
            current.SwrStopLimit = SwrStopLimits.Clamp(request.Limit);
            await _settings.SaveSettingsAsync(current);
            _logger.LogInformation("Setup wizard saved SwrStop={On} at {Limit}", current.SwrStopEnabled, current.SwrStopLimit);
            return Ok(new { saved = true });
        }

        // ── The extra pages ────────────────────────────────────────────────

        /// <summary>The extra pages' fields, by setting name.</summary>
        [HttpGet("extras")]
        public async Task<IActionResult> Extras()
        {
            var s = await _settings.GetSettingsAsync();
            return Ok(new
            {
                values = new Dictionary<string, object?>
                {
                    ["callsign"] = s.DxClusterLoginCallsign ?? "",
                    [nameof(s.DxClusterEnabled)] = s.DxClusterEnabled,
                    [nameof(s.DxClusterHost)] = s.DxClusterHost ?? "",
                    [nameof(s.DxClusterPort)] = s.DxClusterPort,
                    [nameof(s.Log4omCallsignEnabled)] = s.Log4omCallsignEnabled,
                    [nameof(s.N1mmSpotFeedEnabled)] = s.N1mmSpotFeedEnabled,
                    [nameof(s.HrdServerEnabled)] = s.HrdServerEnabled,
                    [nameof(s.AcLogEnabled)] = s.AcLogEnabled,
                },
                lists = new { },
            });
        }

        public sealed record YouRequest(string? Callsign);

        /// <summary>
        /// Saves the operator's callsign as the DX cluster login, the one place
        /// the app keeps it. The grid square stays in the browser, where the
        /// Spot Map, Callsign Lookup and Rotator pages keep it.
        /// </summary>
        [HttpPost("you")]
        public async Task<IActionResult> You([FromBody] YouRequest request)
        {
            var call = (request.Callsign ?? "").Trim().ToUpperInvariant();
            if (!SetupWizardOptions.IsCallsign(call))
                return BadRequest(new { error = "That doesn't look like a callsign." });
            var s = await _settings.GetSettingsAsync();
            s.DxClusterLoginCallsign = call;
            await _settings.SaveSettingsAsync(s);
            _logger.LogInformation("Setup wizard saved the callsign {Call}", call);
            return Ok(new { saved = true });
        }

        /// <summary>
        /// Saves one feature page. Only that page's fields are read from the
        /// body; anything else in it is ignored.
        /// </summary>
        [HttpPost("extras/{id}")]
        public async Task<IActionResult> SaveExtra(string id, [FromBody] Dictionary<string, JsonElement>? body)
        {
            body ??= new();
            var s = await _settings.GetSettingsAsync();
            string message;
            switch (id)
            {
                case "spots":
                {
                    bool on = Bool(body, nameof(s.DxClusterEnabled));
                    var host = Text(body, nameof(s.DxClusterHost));
                    int port = Int(body, nameof(s.DxClusterPort));
                    if (on)
                    {
                        if (host.Length == 0 || host.Length > 253 || host.Any(char.IsWhiteSpace))
                            return Ok(new { success = false, error = "Enter the cluster's address, for example dxc.nc7j.com." });
                        if (port <= 0 || port > 65535)
                            return Ok(new { success = false, error = "Enter the cluster's port, usually 7300 or 7373." });
                        if (string.IsNullOrWhiteSpace(s.DxClusterLoginCallsign))
                            return Ok(new { success = false, error = "The cluster logs you in with your callsign: go Back to About you and enter it." });
                    }
                    s.DxClusterEnabled = on;
                    s.DxClusterHost = host;
                    s.DxClusterPort = port is > 0 and <= 65535 ? port : 7300;
                    message = on ? "Saved. The cluster connects within about 15 seconds." : "The DX cluster is off.";
                    break;
                }

                case "logger":
                    s.Log4omCallsignEnabled = Bool(body, nameof(s.Log4omCallsignEnabled));
                    s.N1mmSpotFeedEnabled = Bool(body, nameof(s.N1mmSpotFeedEnabled));
                    s.HrdServerEnabled = Bool(body, nameof(s.HrdServerEnabled));
                    s.AcLogEnabled = Bool(body, nameof(s.AcLogEnabled));
                    message = "Saved. Log4OM and other programs use the rigctld port 4532"
                        + (s.N1mmSpotFeedEnabled ? "; the spot feed for N1MM is on port " + s.N1mmSpotFeedPort : "")
                        + (s.HrdServerEnabled ? "; HRD Logbook's port " + s.HrdServerPort + " starts within a few seconds" : "")
                        + (s.AcLogEnabled ? "; IWC connects to N3FJP on port " + s.AcLogPort + " once its TCP API is on" : "") + ".";
                    break;

                default:
                    return NotFound(new { error = "There is no setup page called " + id + "." });
            }
            await _settings.SaveSettingsAsync(s);
            _logger.LogInformation("Setup wizard saved the {Page} page", id);
            return Ok(new { success = true, message });
        }

        private static bool Bool(Dictionary<string, JsonElement> body, string key) =>
            body.TryGetValue(key, out var v) && v.ValueKind == JsonValueKind.True;

        private static string Text(Dictionary<string, JsonElement> body, string key) =>
            body.TryGetValue(key, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "").Trim() : "";

        private static int Int(Dictionary<string, JsonElement> body, string key) =>
            body.TryGetValue(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var n) ? n : 0;
    }
}
