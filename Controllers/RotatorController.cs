using Microsoft.AspNetCore.Mvc;
using RadioWebControl.Core.Services;
using RadioWebControl.Core.Services.Rotator;
using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Cw;

namespace Icom_Web_Control.Controllers
{
    /// <summary>
    /// The Rotator page's API (core RotatorService, GS-232). Reading the
    /// heading never moves the rotator; only POST turn does, and POST stop
    /// stops it. The radio's own CAT port can't be chosen.
    /// </summary>
    [ApiController]
    [Route("api/rotator")]
    public class RotatorController : ControllerBase
    {
        private readonly RotatorService _rotator;
        private readonly ISettingsService _settings;

        public RotatorController(RotatorService rotator, ISettingsService settings)
        {
            _rotator = rotator;
            _settings = settings;
        }

        // peek: only asking whether a rotator is set up, so the COM port is
        // left alone. Without it the caller is showing the heading.
        [HttpGet("status")]
        public IActionResult Status([FromQuery] bool peek = false) => Ok(peek ? _rotator.Status : _rotator.Watch());

        // Sent as a page showing the heading closes: frees the COM port soon.
        [HttpPost("release")]
        public IActionResult Release()
        {
            _rotator.Release();
            return NoContent();
        }

        [HttpGet("ports")]
        public async Task<IActionResult> Ports()
        {
            var cat = await CatPortAsync();
            return Ok(new
            {
                catPort = cat is null ? null : SerialPortPaths.RealPath(cat),
                bauds = RotatorSettings.Bauds,
                ports = SerialCwKeyLine.Ports().Select(p => new { name = p.Name, description = p.Description }),
            });
        }

        public sealed record SetupBody(string? Port, int Baud, bool? TurnOnCall = null);

        [HttpPost("setup")]
        public async Task<IActionResult> Setup([FromBody] SetupBody body)
        {
            var port = (body.Port ?? "").Trim();
            if (port.Length > 260) return BadRequest(new { error = "That port name is too long." });
            if (port.Length > 0)
            {
                if (await CatPortAsync() is { } cat && string.Equals(SerialPortPaths.RealPath(port), SerialPortPaths.RealPath(cat), StringComparison.OrdinalIgnoreCase))
                    return BadRequest(new { error = $"{port} is the radio's CAT port. Choose the rotator controller's port." });
                if (!SerialPortPaths.IsPresent(port, System.IO.Ports.SerialPort.GetPortNames()))
                    return BadRequest(new { error = $"{port} is not on this PC." });
            }
            _rotator.Configure(port, body.Baud, body.TurnOnCall);
            return Ok(_rotator.Status);
        }

        public sealed record TurnBody(int Bearing);

        [HttpPost("turn")]
        public IActionResult Turn([FromBody] TurnBody body)
        {
            if (body.Bearing < -360 || body.Bearing > 720) return BadRequest(new { error = "Give a bearing from 0 to 359." });
            var why = _rotator.Turn(body.Bearing);
            return why is null ? Ok(_rotator.Status) : BadRequest(new { error = why });
        }

        [HttpPost("stop")]
        public IActionResult Stop()
        {
            var why = _rotator.Stop();
            return why is null ? Ok(_rotator.Status) : BadRequest(new { error = why });
        }

        private async Task<string?> CatPortAsync()
        {
            var port = (await _settings.GetSettingsAsync()).SerialPort;
            return string.IsNullOrWhiteSpace(port) || port == "Not Set" ? null : port.Trim();
        }
    }
}
