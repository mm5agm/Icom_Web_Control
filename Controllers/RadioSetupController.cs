using Icom_Web_Control.Services;
using Icom_Web_Control.Services.RadioSetup;
using Microsoft.AspNetCore.Mvc;

namespace Icom_Web_Control.Controllers
{
    /// <summary>
    /// The Radio setup check, on the Settings page and at the end of the setup
    /// wizard. GET only reads the radio. POST sets one named item to the value
    /// <see cref="RadioSetupCheck"/> holds for it; the
    /// caller can only pick another from the item's own Choices.
    /// </summary>
    [ApiController]
    [Route("api/radio-setup")]
    public class RadioSetupController : ControllerBase
    {
        private static readonly SemaphoreSlim Gate = new(1, 1);

        private readonly IRadioController _radio;
        private readonly ISettingsService _settings;
        private readonly RadioStateService _state;
        private readonly ILogger<RadioSetupController> _logger;

        public RadioSetupController(IRadioController radio, ISettingsService settings, RadioStateService state, ILogger<RadioSetupController> logger)
        {
            _radio = radio;
            _settings = settings;
            _state = state;
            _logger = logger;
        }

        private async Task<RadioSetupCheck> CheckAsync()
        {
            var s = await _settings.GetSettingsAsync();
            return new(_radio, s.FullNetwork, _state.ActiveVfo == 1 ? RadioVfo.B : RadioVfo.A, () => _state.IsTransmitting, s.NetworkTransmit);
        }

        private const string NotConnected = "The radio isn't connected. Connect it, then check again.";
        private const string Busy = "IWC is already checking the radio. Try again in a moment.";

        [HttpGet("")]
        public async Task<IActionResult> Read(CancellationToken ct)
        {
            if (!_radio.IsConnected) return StatusCode(503, new { error = NotConnected });
            var check = await CheckAsync();
            if (check.Ids.Count == 0)
                return Ok(new { supported = false, model = _radio.ModelId, items = Array.Empty<RadioSetupItem>(),
                    message = $"IWC can't check the {_radio.ModelId}'s menu settings yet." });
            if (!await Gate.WaitAsync(0, ct)) return Conflict(new { error = Busy });
            try
            {
                return Ok(new { supported = true, model = _radio.ModelId, items = await check.ReadAllAsync(ct), message = check.LeftOut });
            }
            finally { Gate.Release(); }
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> Set(string id, CancellationToken ct, [FromQuery] string? choice = null)
        {
            if (!_radio.IsConnected) return StatusCode(503, new { error = NotConnected });
            var check = await CheckAsync();
            if (!check.Ids.Contains(id)) return NotFound(new { error = "That isn't a setting IWC sets on this radio." });
            if (choice is not null && !check.ChoicesFor(id).Contains(choice)) return BadRequest(new { error = "That isn't one of the choices for this setting." });
            if (!await Gate.WaitAsync(0, ct)) return Conflict(new { error = Busy });
            try
            {
                var r = await check.SetAsync(id, ct, choice);
                _logger.LogInformation("Radio setup check: {Item} now {Now}{Problem}", id, r.Item?.Now, r.Error is null ? "" : $" ({r.Error})");
                return r.Error is null ? Ok(new { item = r.Item }) : StatusCode(502, new { error = r.Error, item = r.Item });
            }
            finally { Gate.Release(); }
        }
    }
}
