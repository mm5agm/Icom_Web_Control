using Microsoft.AspNetCore.Mvc;
using RadioWebControl.Core.Services.VoiceKeyer;
using Icom_Web_Control.Services;

namespace Icom_Web_Control.Controllers
{
    /// <summary>
    /// The SSB voice keyer: plays one of the radio's Voice TX memories T1-T8
    /// (CI-V 28 00 0n) or stops it (28 00 00). Playing a memory TRANSMITS.
    /// Nothing here runs on its own: a memory is only played from the
    /// operator's button press, and only in a phone mode.
    ///
    /// Not yet bench-checked: the bytes are from the CI-V reference guides.
    /// </summary>
    [ApiController]
    [Route("api/voicekeyer")]
    public class VoiceKeyerController : ControllerBase
    {
        private readonly IRadioController _radio;
        private readonly RadioStateService _state;
        private readonly ILogger<VoiceKeyerController> _logger;

        public VoiceKeyerController(IRadioController radio, RadioStateService state, ILogger<VoiceKeyerController> logger)
        {
            _radio = radio;
            _state = state;
            _logger = logger;
        }

        public sealed record PlayRequest(int Channel);

        [HttpGet("status")]
        public IActionResult Status()
        {
            var (vfo, mode, refusal) = Check();
            return Ok(new
            {
                channels = VoiceKeyerCommands.IcomChannels,
                vfo,
                mode,
                ready = refusal is null,
                reason = refusal,
                transmitting = _state.IsTransmitting,
            });
        }

        [HttpPost("play")]
        public async Task<IActionResult> Play([FromBody] PlayRequest request, CancellationToken ct)
        {
            if (request.Channel < 1 || request.Channel > VoiceKeyerCommands.IcomChannels)
                return BadRequest(new { error = $"Message must be 1 to {VoiceKeyerCommands.IcomChannels}." });

            var (vfo, mode, refusal) = Check();
            if (refusal is not null)
            {
                _logger.LogInformation("Voice memory T{Channel} refused: {Reason}", request.Channel, refusal);
                return StatusCode(409, new { error = refusal, vfo, mode });
            }

            try
            {
                _logger.LogInformation("Voice memory T{Channel} (VFO {Vfo}, {Mode})", request.Channel, vfo, mode);
                if (!await _radio.PlayVoiceMemoryAsync(request.Channel, ct))
                    return StatusCode(502, new { error = $"The radio didn't accept T{request.Channel}. Check that its SD card is in and T{request.Channel} has a recording." });
                return Ok(new { playing = request.Channel });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Voice memory T{Channel} failed", request.Channel);
                return StatusCode(500, new { error = "Couldn't send the message to the radio." });
            }
        }

        /// <summary>Stop is always allowed, in any mode.</summary>
        [HttpPost("stop")]
        public async Task<IActionResult> Stop(CancellationToken ct)
        {
            if (!_radio.IsConnected)
                return Ok(new { stopped = false });
            try
            {
                _logger.LogInformation("Voice memory stop");
                return Ok(new { stopped = await _radio.PlayVoiceMemoryAsync(0, ct) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Voice memory stop failed");
                return StatusCode(500, new { error = "Couldn't send stop to the radio." });
            }
        }

        /// <summary>The transmit VFO, its mode, and why a memory can't play (null if it can).</summary>
        private (string Vfo, string Mode, string? Refusal) Check()
        {
            // In split the radio transmits on the other VFO.
            int tx = _state.SplitMode > 0 ? 1 - _state.ActiveVfo : _state.ActiveVfo;
            var vfo = tx == 1 ? "B" : "A";
            var mode = (tx == 1 ? _state.ModeB : _state.ModeA) ?? "";

            if (!_radio.IsConnected)
                return (vfo, mode, "The radio isn't connected.");
            if (_radio.TransmitRefusal is { } refused)
                return (vfo, mode, refused);
            if (string.IsNullOrEmpty(mode))
                return (vfo, mode, "The radio's mode isn't known yet.");
            if (!VoiceKeyerCommands.IsVoiceMode(mode))
                return (vfo, mode, $"VFO {vfo} is in {mode}. Voice messages play only in LSB, USB, AM or FM.");
            return (vfo, mode, null);
        }
    }
}
