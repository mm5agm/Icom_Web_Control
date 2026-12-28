using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using Microsoft.Extensions.Hosting;
using Icom_Web_Control.Services;

namespace Icom_Web_Control.Hubs
{
    public class RadioHub : Hub
    {
        private readonly ILogger<RadioHub> _logger;
        private readonly IHostApplicationLifetime _lifetime;
        private readonly RadioStateService _radioState;
        private readonly IRadioController _radio;
        private readonly ISettingsService _settings;
        private readonly Icom_Web_Control.Services.Cw.CwKeyingService _cwKeying;

        // Every currently open SignalR connection, and the whole of what the
        // host means by "a browser is watching". Presence used to mean a
        // connection that had called Heartbeat(), which only site.js and the
        // Classic pop-outs do. The Radio panel (/radio) and its pop-outs set
        // Layout = null and never heartbeated, so with /radio open and one
        // Classic pop-out, closing the pop-out shut the host down 30s later.
        // Counting the connection itself asks nothing of a new page beyond
        // connecting to this hub. Same rule as YWC's RadioHub.
        // The value is whether the page is on this PC, not a tablet or another computer.
        private static readonly ConcurrentDictionary<string, bool> _connections = new();

        /// <summary>A page is open in a browser on this PC.</summary>
        internal static bool PageOpenHere => _connections.Values.Contains(true);

        private bool IsOnThisPc()
        {
            var c = Context.GetHttpContext()?.Connection;
            return c?.RemoteIpAddress is { } from && (System.Net.IPAddress.IsLoopback(from) || from.Equals(c.LocalIpAddress));
        }

        // Which spectrum panels each main-page tab currently has on screen, as
        // reported by SpectrumPanels(). The cross-band peek borrows the receiver
        // (and dips the audio) to fill the watch panel, so it needs to know when
        // nobody can see that panel — "VFO A only", scope collapsed, no browser.
        private static readonly ConcurrentDictionary<string, (bool A, bool B)> _spectrumPanels = new();

        // Grace-period shutdown: starts when all heartbeating clients disconnect,
        // cancelled if any client reconnects within the window.
        private static readonly TimeSpan ShutdownGrace = TimeSpan.FromSeconds(30);
        private static CancellationTokenSource? _shutdownCts;
        private static readonly object _shutdownLock = new();
        // Set when the countdown found WSJT-X or a logger still connected, so
        // the log says so once rather than every 30 s.
        private static bool _keptForCatClients;
        private readonly CatClientPresence? _catClients;
        // Told when browsers come and go, so web/voice TX unkeys when the last one closes.
        private readonly RadioWebControl.Core.Services.TxSafety.TxWatchdog? _txWatchdog;

        public RadioHub(ILogger<RadioHub> logger, IHostApplicationLifetime lifetime,
                        RadioStateService radioState, IRadioController radio,
                        ISettingsService settings,
                        Icom_Web_Control.Services.Cw.CwKeyingService cwKeying,
                        CatClientPresence? catClients = null,
                        RadioWebControl.Core.Services.TxSafety.TxWatchdog? txWatchdog = null)
        {
            _catClients = catClients;
            _txWatchdog = txWatchdog;
            _logger   = logger;
            _lifetime = lifetime ?? throw new ArgumentNullException(nameof(lifetime));
            _radioState = radioState;
            _radio = radio;
            _settings = settings;
            _cwKeying = cwKeying;
        }

        public override async Task OnConnectedAsync()
        {
            if (_connections.TryAdd(Context.ConnectionId, IsOnThisPc()))
                _txWatchdog?.BrowserConnected();
            CancelShutdown();

            // Replay the full state snapshot to this client only. Regular
            // broadcasts fire on change, so without this a browser that
            // connects after startup (second tab, another computer) keeps the
            // frontend JS defaults for everything not server-rendered in the
            // Razor page — most visibly ActiveVfo/TxVfo/SplitMode, which made
            // VFO A always appear active on late-joining clients.
            foreach (var (property, value) in _radioState.GetClientStateSnapshot())
            {
                await Clients.Caller.SendAsync("RadioStateUpdate", new { property, value });
            }

            // The snapshot above covers RadioStateUpdate properties, but the
            // spectrum panel is revealed by SdrStatus, which is broadcast on a
            // sweep counter running from app start — not from connect. Ask for an
            // immediate re-announce so this client's panel appears on the next
            // sweep rather than up to 29 sweeps later, with frames arriving into a
            // still-hidden card the whole time.
            _radio.RequestScopeStatusAnnounce();

            // Not radio state but settings: the X-Watch keys show them, and the
            // Radio panel has no server-rendered copy.
            var settings = await _settings.GetSettingsAsync();
            await Clients.Caller.SendAsync("RadioStateUpdate", new { property = "CrossBandWatch",
                value = Controllers.RadioController.CrossBandWatchState(settings) });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_connections.TryRemove(Context.ConnectionId, out _))
                _txWatchdog?.BrowserDisconnected();
            _spectrumPanels.TryRemove(Context.ConnectionId, out _);
            _cwKeying.Disconnected(Context.ConnectionId);

            // A navigation or a closed tab arrives with no exception. A
            // connection the server gave up on -- one that sent nothing within
            // ClientTimeoutInterval -- arrives with one. Logged so that a host
            // that exits under an idle page says which end let go first.
            if (exception is not null)
            {
                _logger.LogWarning(exception,
                    "Browser connection {ConnectionId} ended with an error rather than a clean close.",
                    Context.ConnectionId);
            }

            await base.OnDisconnectedAsync(exception);

            // Only trigger the shutdown countdown when the last connection of
            // any kind has gone — and only when AutoShutdownWhenNoBrowsers is
            // on, which it is by default.
            if (_connections.IsEmpty)
            {
                var settings = await _settings.GetSettingsAsync();
                // A container is a headless controller: it stays up with no tabs open.
                if (!settings.AutoShutdownWhenNoBrowsers || HostRuntime.IsContainer)
                {
                    _logger.LogInformation(
                        "All browser tabs closed — auto-shutdown disabled; host keeps running.");
                    return;
                }

                // A connection the server timed out is a tab that is still open
                // but went quiet: the PC stalled, the network blinked, or IWC
                // itself was held up. It reconnects when it can, so shutting
                // down here only takes IWC away from under it.
                if (exception is not null)
                {
                    _logger.LogInformation(
                        "The last browser timed out rather than closing; IWC keeps running for it to reconnect.");
                    return;
                }

                // This fires on every page change too: the page being left
                // drops its connection a moment before the new page opens its
                // own, and the cancel in OnConnectedAsync follows at once.
                _logger.LogInformation(
                    "Last live browser connection dropped (page change or tab closed). Shutting down in {s}s unless one reconnects.",
                    ShutdownGrace.TotalSeconds);
                ScheduleShutdown();
            }
        }

        // The CW Paddle page: its keyer's packets, and the key line. Packets
        // are sent fire-and-forget; CwKeyingService plays them after its
        // jitter buffer and reports back on CwKeyReport.
        public void CwKey(RadioWebControl.Core.Services.Cw.CwKeyPacket packet) => _cwKeying.Receive(Context.ConnectionId, packet);
        public object CwKeyLineStatus() => _cwKeying.LineStatus();
        public string? CwSetKeyLine(string? port, string? signal) => _cwKeying.SetKeyPort(port, signal);

        // What the paddle page's keyer sent, read back as text there, passed
        // to the other pages for the CW Send log. Whether it reached the radio
        // is the server's word, not the page's: is a key line chosen.
        public Task CwPaddleText(string? text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > 16) return Task.CompletedTask;
            return Clients.Others.SendAsync("CwPaddleText", text, _cwKeying.Live);
        }

        // Called every 5 seconds by site.js and by the Classic pop-outs.
        // Presence is the connection itself now, so this no longer decides
        // whether the host lives -- but it still cancels a pending shutdown,
        // because a page that connects before the previous tab's
        // OnDisconnectedAsync runs would otherwise miss the cancel in
        // OnConnectedAsync and let that disconnect arm the timer.
        public Task Heartbeat()
        {
            CancelShutdown();
            return Task.CompletedTask;
        }

        // Called by the main page whenever its spectrum layout changes, and
        // again every few seconds so a reconnected connection (new id) is
        // re-registered without the page having to notice the reconnect.
        public Task SpectrumPanels(bool a, bool b)
        {
            var now = (a, b);
            if (!_spectrumPanels.TryGetValue(Context.ConnectionId, out var was) || was != now)
            {
                _spectrumPanels[Context.ConnectionId] = now;
                // Logged on change only. The id is the SignalR connection, so a
                // second tab or another machine shows up as a second line — the
                // peek runs if ANY of them wants the watch panel.
                _logger.LogInformation("[RadioHub] Spectrum panels wanted by {Id}: A={A} B={B} ({N} browser(s) reporting)",
                    Context.ConnectionId[..8], a, b, _spectrumPanels.Count);
            }
            return Task.CompletedTask;
        }

        /// <summary>True if any connected browser is showing the spectrum panel for <paramref name="sdrId"/> ("A" or "B").</summary>
        public static bool AnyClientShowsSpectrumPanel(string sdrId)
        {
            bool wantB = sdrId == "B";
            foreach (var (_, p) in _spectrumPanels)
                if (wantB ? p.B : p.A) return true;
            return false;
        }

        // ── Shutdown helpers ──────────────────────────────────────────────────

        private void ScheduleShutdown()
        {
            lock (_shutdownLock)
            {
                _shutdownCts?.Cancel();
                _shutdownCts?.Dispose();
                _shutdownCts = new CancellationTokenSource();
                var token = _shutdownCts.Token;

                Task.Delay(ShutdownGrace, token).ContinueWith(t =>
                {
                    if (!t.IsCanceled && _connections.IsEmpty)
                    {
                        // WSJT-X or a logger still using the radio through IWC:
                        // closing now would cut it off (Paul VK2AHB, WSPR
                        // overnight, 2026-12-07; YWC's W2JAZ fix, 2026-11-27).
                        // Look again in another ShutdownGrace.
                        if (_catClients is { Any: true } cat)
                        {
                            if (!_keptForCatClients)
                            {
                                _keptForCatClients = true;
                                _logger.LogInformation(
                                    "No browser tabs open, but {Programs} connected to IWC, so IWC keeps running. It closes about {s}s after they disconnect, unless a browser reconnects.",
                                    cat.Describe(), ShutdownGrace.TotalSeconds);
                            }
                            ScheduleShutdown();
                            return;
                        }
                        _logger.LogInformation("No clients reconnected — stopping application.");
                        _lifetime.StopApplication();
                    }
                }, TaskScheduler.Default);
            }
        }

        private static void CancelShutdown()
        {
            lock (_shutdownLock)
            {
                _keptForCatClients = false;
                if (_shutdownCts is not null)
                {
                    _shutdownCts.Cancel();
                    _shutdownCts.Dispose();
                    _shutdownCts = null;
                }
            }
        }

        public async Task SendInitializationStatus(string status)
        {
            await Clients.All.SendAsync("InitializationStatus", status);
        }
    }
}
