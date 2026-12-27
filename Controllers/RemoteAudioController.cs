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
        private readonly IRemoteAudioOutput _output;
        private readonly ProgramSoundService _programs;
        private readonly ProgramTransmitSoundService _fromPrograms;

        public RemoteAudioController(ISettingsService settings, RemoteAudioService audio, PcVoiceKeyerService keyer,
            IRemoteAudioOutput output, ProgramSoundService programs, ProgramTransmitSoundService fromPrograms)
        {
            _settings = settings;
            _audio = audio;
            _keyer = keyer;
            _output = output;
            _programs = programs;
            _fromPrograms = fromPrograms;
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
                fullNetwork = s.FullNetwork,
                receiveDevice = s.FullNetwork ? "the radio, over the network" : string.IsNullOrWhiteSpace(s.CwAudioDeviceName) ? null : s.CwAudioDeviceName,
                networkTransmit = s.FullNetwork && s.NetworkTransmit,
                transmitDevice = s.FullNetwork ? s.NetworkTransmit ? "the radio, over the network" : null : await _keyer.OutputDeviceAsync(),
                rxGain = RemoteAudioService.ClampGain(s.AudioRxGain),
                txGain = RemoteAudioService.ClampGain(s.AudioTxGain),
            });
        }

        /// <summary>The radio's network sound on its way to WSJT-X and other programs.</summary>
        [HttpGet("programs")]
        public IActionResult Programs() => Ok(_programs.Now);

        /// <summary>WSJT-X's transmit sound on its way to the radio over the network.</summary>
        [HttpGet("programs/transmit")]
        public IActionResult ProgramsTransmit() => Ok(_fromPrograms.Now);

        /// <summary>
        /// What would stop the operator's voice going out: the radio's MOD input
        /// not being USB (LAN over the network), or Windows having the radio's sound device muted or
        /// turned right down. Reads only; changes neither.
        /// </summary>
        [HttpGet("transmit-check")]
        public async Task<IActionResult> TransmitCheck(CancellationToken ct)
        {
            var s = await _settings.GetSettingsAsync();
            // With transmitting over the network off, the page has already been told.
            if (s.FullNetwork && !s.NetworkTransmit) return Ok(new { warnings = Array.Empty<string>() });
            var device = s.FullNetwork ? null : await _keyer.OutputDeviceAsync();
            var warnings = new[]
            {
                await _keyer.ModInputRefusalAsync(ct),
                device is null ? null : _output.VolumeOf(device)?.Warning(device),
            };
            return Ok(new { warnings = warnings.Where(w => w is not null) });
        }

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
