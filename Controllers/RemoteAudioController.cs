using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Audio;
using Icom_Web_Control.Services.VoiceKeyer;
using Microsoft.AspNetCore.Mvc;

namespace Icom_Web_Control.Controllers
{
    /// <summary>The Remote Audio page's settings and state. The sound itself goes over the /audio WebSocket.</summary>
    [ApiController]
    [Route("api/audio")]
    public sealed class RemoteAudioController : ControllerBase
    {
        private readonly ISettingsService _settings;
        private readonly RemoteAudioService _audio;
        private readonly PcVoiceKeyerService _keyer;

        public RemoteAudioController(ISettingsService settings, RemoteAudioService audio, PcVoiceKeyerService keyer)
        {
            _settings = settings;
            _audio = audio;
            _keyer = keyer;
        }

        public sealed class GainRequest
        {
            public double? Rx { get; set; }
            public double? Tx { get; set; }
        }

        [HttpGet("status")]
        public async Task<IActionResult> Status()
        {
            var s = await _settings.GetSettingsAsync();
            return Ok(new
            {
                enabled = s.AudioStreamingEnabled,
                streaming = _audio.Streaming,
                receiveDevice = string.IsNullOrWhiteSpace(s.CwAudioDeviceName) ? null : s.CwAudioDeviceName,
                transmitDevice = await _keyer.OutputDeviceAsync(),
                rxGain = RemoteAudioService.ClampGain(s.AudioRxGain),
                txGain = RemoteAudioService.ClampGain(s.AudioTxGain),
            });
        }

        /// <summary>Why the radio wouldn't send USB audio, read from the radio; null when it would.</summary>
        [HttpGet("mod-input")]
        public async Task<IActionResult> ModInput(CancellationToken ct) =>
            Ok(new { warning = await _keyer.ModInputRefusalAsync(ct) });

        [HttpPost("gain")]
        public async Task<IActionResult> Gain([FromBody] GainRequest request)
        {
            var s = await _settings.GetSettingsAsync();
            if (request.Rx is { } rx) s.AudioRxGain = RemoteAudioService.ClampGain(rx);
            if (request.Tx is { } tx) s.AudioTxGain = RemoteAudioService.ClampGain(tx);
            await _settings.SaveSettingsAsync(s);
            return Ok(new { rx = s.AudioRxGain, tx = s.AudioTxGain });
        }
    }
}
