using Icom_Web_Control.Services;
using Icom_Web_Control.Services.Civ.Lan;
using Microsoft.AspNetCore.Mvc;

namespace Icom_Web_Control.Controllers
{
    /// <summary>
    /// The Settings page's two network buttons: find an Icom on this network, and test
    /// the sign-in. Neither changes a setting, and no answer carries the user ID or password.
    /// Also whether transmitting over the network is ready, and the button that sets the radio's timer for it.
    /// </summary>
    [ApiController]
    [Route("api/radio-network")]
    public class RadioNetworkController(CivLinkSelector link, RadioNetworkLoginStore login, IRadioController radio) : ControllerBase
    {
        private static readonly SemaphoreSlim Searching = new(1, 1);

        public sealed record DetectRequest(int Port);
        public sealed class TestRequest
        {
            public string? Host { get; set; }
            public int Port { get; set; }
            public string? User { get; set; }
            public string? Password { get; set; }
        }

        private static int Port(int typed) => typed is >= 1 and <= 65533 ? typed : LanLink.DefaultControlPort;

        [HttpPost("detect")]
        public async Task<IActionResult> Detect([FromBody] DetectRequest request, CancellationToken ct)
        {
            var addresses = HomeNetwork.Neighbours(HomeNetwork.OwnAddresses());
            await Searching.WaitAsync(ct);
            try
            {
                var found = addresses.Count == 0 ? [] : await IcomFinder.AskAsync(addresses, Port(request.Port), rounds: 3, TimeSpan.FromMilliseconds(500), ct: ct);
                return Ok(new { found = found.Select(a => a.ToString()), searched = addresses.Count });
            }
            finally { Searching.Release(); }
        }

        /// <summary>As saved and connected now. Reads the radio's time-out timer; changes nothing.</summary>
        [HttpGet("transmit")]
        public async Task<IActionResult> Transmit(CancellationToken ct) => Ok(await radio.GetNetworkTransmitAsync(setTimer: false, ct));

        /// <summary>Sets the radio's CI-V Time-Out Timer to 3 minutes. Doesn't transmit.</summary>
        [HttpPost("transmit/set-timer")]
        public async Task<IActionResult> SetTransmitTimer() => Ok(await radio.GetNetworkTransmitAsync(setTimer: true, CancellationToken.None));

        [HttpPost("test")]
        public async Task<IActionResult> Test([FromBody] TestRequest request)
        {
            var host = (request.Host ?? "").Trim();
            if (host.Length == 0) return Ok(new { success = false, message = "Enter the radio's network address first." });
            if (HomeNetwork.HostProblem(host) is { } hostProblem) return Ok(new { success = false, message = hostProblem });
            var (use, problem) = login.Resolve(host, request.User, request.Password);
            if (use is null) return Ok(new { success = false, message = problem });
            var result = await link.TestAsync(new LanLink { Host = host, User = use.User, Password = use.Password, ControlPort = Port(request.Port) });
            return Ok(new { success = result.Success, message = result.Message });
        }
    }
}
