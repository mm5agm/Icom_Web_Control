using Microsoft.AspNetCore.Mvc;
using Icom_Web_Control.Services;

namespace Icom_Web_Control.Controllers
{
    /// <summary>
    /// Backs the first-run setup wizard (/setup, core/js/setup).
    ///
    /// Like FeatureSetupController it is not a general settings-write
    /// endpoint: it writes the radio model, serial port, baud rate and band
    /// plan, nothing else, and only models, rates and band plans the Settings
    /// page offers (SetupWizardOptions). The connection test is the existing
    /// Test Connection (POST api/cat/reinitialize), which only reads.
    /// </summary>
    [ApiController]
    [Route("api/setup-wizard")]
    public class SetupWizardController : ControllerBase
    {
        private readonly ISettingsService _settings;
        private readonly IRadioController? _radio;
        private readonly ILogger<SetupWizardController> _logger;

        /// <summary>Off Windows IWC opens the port only once the USB lines are confirmed (CivRadioController.CheckUsbLines).</summary>
        internal static Func<bool> ChecksUsbLines = () => !OperatingSystem.IsWindows();

        public SetupWizardController(ISettingsService settings, IRadioController? radio,
            ILogger<SetupWizardController> logger)
        {
            _settings = settings;
            _radio = radio;
            _logger = logger;
        }

        public sealed record RadioRequest(string? RadioModel, string? SerialPort, int BaudRate);
        public sealed record BandPlanRequest(string? BandPlan);

        [HttpGet("state")]
        public async Task<IActionResult> State()
        {
            var s = await _settings.GetSettingsAsync();
            var bandPlan = s.BandPlan switch { "UK" => "Region1", "USA" => "Region2", var v => v };
            return Ok(new
            {
                firstRun = _settings.IsFirstRun,
                radioModel = SetupWizardOptions.IsModel(s.RadioModel) ? s.RadioModel : "",
                serialPort = s.SerialPort ?? "",
                baudRate = s.BaudRate,
                bandPlan = SetupWizardOptions.IsBandPlan(bandPlan) ? bandPlan : "",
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
            bool changed = modelChanged
                || !string.Equals(current.SerialPort, port, StringComparison.OrdinalIgnoreCase)
                || current.BaudRate != request.BaudRate;

            current.RadioModel = request.RadioModel!;
            current.SerialPort = port;
            current.BaudRate = request.BaudRate;
            await _settings.SaveSettingsAsync(current);
            _logger.LogInformation("Setup wizard saved RadioModel={Model}, SerialPort={Port}, BaudRate={Baud}",
                current.RadioModel, current.SerialPort, current.BaudRate);

            // Off Windows the port stays shut until the operator confirms the
            // radio's USB lines are off, so a test now would only say "did not
            // respond". Say why instead.
            string? notReady = ChecksUsbLines() && current.UsbLinesOffConfirmedFor != current.UsbLinesKey()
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
    }
}
