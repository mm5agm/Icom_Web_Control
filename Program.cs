using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Icom_Web_Control.Services;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.Json;
#if WINDOWS
using System.Windows.Forms;
#endif

// A page named on the command line (Icom_Web_Control.exe rtty-contest) is
// opened in place of /start, here or by the copy already running.
Icom_Web_Control.Services.LaunchPage.ReadFrom(args);

// ── Single-instance guard ────────────────────────────────────────────────────
const string MutexName = "Global\\Icom_Web_Control_SingleInstance";
var mutex = new Mutex(initiallyOwned: true, name: MutexName, out bool createdNew);

if (!createdNew)
{
#if WINDOWS
    // This used to be an OK-only "already running" box, which is a dead end when
    // the running copy is a stuck one: the operator sees no window, closes
    // nothing, and every relaunch hits this same box. That is exactly what
    // GitHub #2 reported — the only way out was Task Manager. Offer the two
    // useful actions instead: go to the running copy, or end it and start fresh.
#pragma warning disable CA1416
    var me = Process.GetCurrentProcess();
    Process[] others;
    try   { others = Process.GetProcessesByName(me.ProcessName).Where(p => p.Id != me.Id).ToArray(); }
    catch { others = Array.Empty<Process>(); }

    int existingPort = LoadConfiguredHttpPort();
    string url = $"http://{LoadConfiguredUrlHost()}:{existingPort}";
    string who = others.Length > 0
        ? $"(process ID {string.Join(", ", others.Select(p => p.Id))})"
        : "(its window may be minimised to the system tray)";

    var choice = MessageBox.Show(
        $"Icom Web Control is already running {who}.\n\n" +
        $"Yes\t— open the running copy at {url}\n" +
        "No\t— close the running copy and start a new one\n" +
        "Cancel\t— do nothing",
        "Already Running",
        MessageBoxButtons.YesNoCancel,
        MessageBoxIcon.Information);

    if (choice == DialogResult.Yes)
    {
        try { Process.Start(new ProcessStartInfo(Icom_Web_Control.Services.LaunchPage.At(url)) { UseShellExecute = true }); } catch { }
        mutex.Dispose();
        return;
    }

    if (choice != DialogResult.No)
    {
        mutex.Dispose();
        return;
    }

    // Asked to end the running copy: request a clean close first, then force it.
    foreach (var p in others)
    {
        try
        {
            if (!p.CloseMainWindow() || !p.WaitForExit(4000))
                p.Kill(entireProcessTree: true);
            p.WaitForExit(4000);
        }
        catch { /* already gone, or access denied — the mutex retry below decides */ }
    }

    // The old process holds the mutex until it actually exits; give the handle a
    // moment to be released, then try to claim it ourselves.
    mutex.Dispose();
    Thread.Sleep(500);
    mutex = new Mutex(initiallyOwned: true, name: MutexName, out createdNew);
    if (!createdNew)
    {
        MessageBox.Show(
            "The running copy of Icom Web Control could not be closed.\n\n" +
            "End \"Icom_Web_Control.exe\" in Task Manager (Ctrl+Shift+Esc), then start it again.",
            "Still Running",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        mutex.Dispose();
        return;
    }
#pragma warning restore CA1416
#else
    Console.Error.WriteLine("Icom Web Control is already running.");
    mutex.Dispose();
    return;
#endif
}

// Keep the mutex alive for the lifetime of the process
AppDomain.CurrentDomain.ProcessExit += (_, _) => { try { mutex.ReleaseMutex(); } catch { } mutex.Dispose(); };

// ── Helpers ──────────────────────────────────────────────────────────────────
#if WINDOWS
static bool IsPortInUseException(Exception ex)
{
    var full = ex.ToString();
    return full.Contains("address already in use", StringComparison.OrdinalIgnoreCase)
        || full.Contains("Only one usage of each socket address", StringComparison.OrdinalIgnoreCase)
        || full.Contains("WSAEADDRINUSE", StringComparison.OrdinalIgnoreCase);
}
#endif

static string? GetPortOwner(int port)
{
    try
    {
        using var proc = Process.Start(new ProcessStartInfo
        {
            FileName               = "netstat",
            Arguments              = "-ano",
            UseShellExecute        = false,
            RedirectStandardOutput = true,
            CreateNoWindow         = true
        });
        if (proc is null) return null;

        var output = proc.StandardOutput.ReadToEnd();
        proc.WaitForExit();

        foreach (var line in output.Split('\n'))
        {
            if (line.Contains($":{port}") && line.Contains("LISTENING", StringComparison.OrdinalIgnoreCase))
            {
                var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 1 && int.TryParse(parts[^1], out int pid))
                {
                    try   { return $"{Process.GetProcessById(pid).ProcessName} (PID {pid})"; }
                    catch { return $"PID {pid}"; }
                }
            }
        }
    }
    catch { }
    return null;
}

// Probe a TCP port to see if IWC can bind to it. Uses Socket.Bind on
// IPAddress.Any so we catch the full set of "port unavailable" cases:
//   - port already in use by another listener
//   - port in a Windows excluded range (WSL / Hyper-V / Docker)
//   - "socket access permissions" denial (some antivirus winsock hooks)
// All of these surface as a SocketException at bind time. We open and
// immediately close — there's a small race between this probe and Kestrel's
// real bind a few milliseconds later, but in practice that race window is
// short enough not to matter.
static bool IsPortFree(int port)
{
    // Enumerate every TCP port currently in LISTENING state on the system.
    // Way more reliable than trying to Bind() a probe socket: on Windows,
    // a second `Bind` to a port that another process is already listening
    // on can silently succeed (both end up in LISTENING; only one actually
    // receives traffic — the other "shadows" the first). SO_EXCLUSIVEADDRUSE
    // is supposed to prevent this but its semantics depend on flags both
    // sockets were created with, so we don't trust it. The active-listeners
    // enumeration sees the OS truth directly.
    var listeners = System.Net.NetworkInformation.IPGlobalProperties
        .GetIPGlobalProperties()
        .GetActiveTcpListeners();
    foreach (var endpoint in listeners)
    {
        if (endpoint.Port == port)
            return false;
    }
    return true;
}

#if WINDOWS
// Host to put in the URL of the running copy: its bound address when it is a specific IP
// (a server bound to 192.168.x.x does not answer on localhost). Only the Windows
// "already running" box uses it.
static string LoadConfiguredUrlHost()
{
    var path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MM5AGM", "Icom Web Control", "appsettings.user.json");
    return WebBindAddress.TryLoadFromFile(path, out var bind, out _) && bind is not null ? bind.ResolveForStartup(out _).UrlHost : "localhost";
}
#endif

// Pre-startup helper: read the user's configured HTTP port from
// appsettings.user.json (if it exists) without spinning up the full DI
// container. Falls back to 8080. Bounded to a sane range. We only need
// the one field so a minimal JSON parse keeps startup fast and avoids
// circular dependencies between port resolution and DI.
static int LoadConfiguredHttpPort()
{
    try
    {
        var path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MM5AGM", "Icom Web Control", "appsettings.user.json");
        if (!File.Exists(path)) return 8080;
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        if (doc.RootElement.TryGetProperty("HttpPort", out var p) && p.TryGetInt32(out int port))
        {
            if (port >= 1 && port <= 65535) return port;
        }
    }
    catch { }
    return 8080;
}

// The optional HTTPS listener (Settings), read the same way and for the same reason.
static (bool enabled, int port) LoadConfiguredHttps()
{
    try
    {
        var path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MM5AGM", "Icom Web Control", "appsettings.user.json");
        if (!File.Exists(path)) return (false, 8444);
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        bool enabled = doc.RootElement.TryGetProperty("HttpsEnabled", out var e) && e.ValueKind == JsonValueKind.True;
        int port = 8444;
        if (doc.RootElement.TryGetProperty("HttpsPort", out var p) && p.TryGetInt32(out int hp) && hp >= 1 && hp <= 65535)
            port = hp;
        return (enabled, port);
    }
    catch { }
    return (false, 8444);
}

// ── Serilog file logging ────────────────────────────────────────────────────
// IWC is a WinExe (no console window) so stdout-based loggers are invisible.
// Wire up Serilog with a rolling-daily file sink under %APPDATA% so we have a
// readable record of what the app did — essential for diagnosing shutdown
// hangs, CAT timeouts, SDR init failures and anything else the user can't see.
var logDir = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "MM5AGM", "Icom Web Control", "logs");
try { Directory.CreateDirectory(logDir); } catch { /* fall through, Serilog will surface the problem */ }

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore.SignalR", Serilog.Events.LogEventLevel.Warning)
    // Keep Hosting.Lifetime at Information so we see exactly when
    // StopApplication is called and when each hosted service's StopAsync runs
    // — invaluable for diagnosing shutdown stalls.
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    // Wrap the file sink in Serilog.Sinks.Async so log writes happen on a
    // dedicated background thread rather than on the calling thread. The bare
    // synchronous File sink — especially with shared:true (a cross-process
    // mutex taken per event) — blocks whichever thread logs, and under the
    // startup logging flood (54-command init burst + concurrent meter polling,
    // each CAT response emitting several lines) that blocked dozens of
    // thread-pool threads at once. The pool then injected replacements at only
    // ~1/sec, dilating the whole app — including the init burst's Task.Delay
    // continuations — to roughly 1 Hz, so the init sequence never reached the
    // DT0 step and the app hung at "Initializing". Intermittent because it
    // depends on disk / AV / file-lock timing (issue #73, wa6auf). Dropped
    // shared:true as well — IWC is the only writer of this file.
    .WriteTo.Async(a => a.File(
        Path.Combine(logDir, "iwc-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        flushToDiskInterval: TimeSpan.FromSeconds(1),
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"))
    .CreateLogger();

Log.Information("Icom Web Control starting (v{Version})", Icom_Web_Control.AppVersion.Display);

// Raise the thread-pool floor so cold start doesn't bottleneck on the pool's
// ~1/sec starvation-recovery thread injection. Startup fires many concurrent
// hosted services (radio init burst, meter polling, rigctld, SignalR) at once;
// if any of them briefly blocks a pool thread, a low floor forces new work to
// wait ~1s per thread for the pool to grow. A modest floor absorbs that spike.
// Belt-and-suspenders alongside the async logging sink above (issue #73).
{
    ThreadPool.GetMinThreads(out int minWorker, out int minIo);
    int targetWorker = Math.Max(minWorker, Math.Max(16, Environment.ProcessorCount * 2));
    int targetIo = Math.Max(minIo, 16);
    ThreadPool.SetMinThreads(targetWorker, targetIo);
    Log.Information("ThreadPool min threads set: worker {Worker} (was {OldWorker}), IO {Io} (was {OldIo}); processors={Cpu}",
        targetWorker, minWorker, targetIo, minIo, Environment.ProcessorCount);
}

// The content root defaults to the current directory. A Mac app opened from Finder
// starts in /, where there is no wwwroot, so use the program's own folder unless the
// current directory has one (dotnet run does). From YWC.
var contentRoot = Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"))
    ? Directory.GetCurrentDirectory()
    : AppContext.BaseDirectory;
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = contentRoot,
});

// Cap the host's overall shutdown timeout. Default is 30 s (which we hit on
// every tray Exit before adding this cap); 2 s is plenty for our user
// services to wind down their StopAsync routines. Tracked in the project
// todo memory.
builder.Services.Configure<HostOptions>(opts =>
{
    opts.ShutdownTimeout = TimeSpan.FromSeconds(2);

    // Never let one background service's unhandled exception stop the whole
    // host. The default (StopHost) means a single throw from e.g. the CI-V
    // poll loop while the radio's USB port is yanked would kill the app,
    // leaving the web page up with no comms. Individual services already log
    // and recover; this is the backstop so a missed case degrades one service
    // instead of taking everything (SignalR, voice, rigctld) down with it.
    opts.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});

builder.Services.AddSingleton<CalibrationContributionsStore>();
builder.Services.AddSingleton<CalibrationStorage>();
builder.Services.AddSingleton<ICalibrationService, CalibrationService>();

// ADD SIGNALR EARLY (before services that depend on IHubContext):
builder.Services.AddSignalR(options =>
{
    // The default ClientTimeoutInterval is 30 seconds: a client that has sent
    // nothing in that time is considered gone, which can arm RadioHub's
    // shutdown countdown. Everything that makes a browser "send something" --
    // SignalR's own ping, and site.js's 5-second Heartbeat -- is a JS timer,
    // and browsers throttle and freeze timers in tabs they judge to be in the
    // background. Measured in Yaesu Web Control on 2026-09-19: an idle page
    // was dropped after 24 minutes and the host exited 30 seconds later with
    // the page still on screen. Two minutes is longer than any throttling
    // interval a browser applies, so an idle tab stays counted.
    //
    // This does not delay the ordinary case. Closing a tab closes the socket,
    // which the server sees immediately -- the timeout only governs
    // connections that go silent without closing.
    options.ClientTimeoutInterval = TimeSpan.FromMinutes(2);

    // Server -> client ping. Kept well under the client's own serverTimeout
    // (100s, set in core/js/hub/hub-connection.js) so the browser does not
    // decide the server has gone while the server is perfectly happy.
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
});

// Register the persistence service (no hub dependency)
builder.Services.AddSingleton<RadioStatePersistenceService>();

// Band edges for the operator's own IARU region, read from
// wwwroot/bandplan.default.json — the same file the browser overlays at
// startup. RadioStateService resolves BandA/BandB through this, so the server
// and the waterfall can no longer disagree about where a band ends.
builder.Services.AddSingleton<IBandPlanService, BandPlanService>();

// Register RadioStateService as a singleton
builder.Services.AddSingleton<RadioStateService>();

// ── IRadioController seam (Phase 2) ─────────────────────────────────────────
// The semantic, protocol-free seam IWC introduces. Phase 2 backs it with the
// real CI-V link: CivBusService owns the serial port and frames the bus;
// CivRadioController is the single class below the seam that emits CI-V and,
// as a hosted service, connects to the IC-7300 MkII and polls VFO-A frequency
// into RadioStateService → SignalR. The Phase 1 canned StubRadioController is
// retained in the tree (unregistered) as a no-hardware fallback for reference.
// See docs/design/iwc-clone-split-plan.md.
// USB or the radio's LAN port, whichever Settings asks for (CivLinkSelector).
builder.Services.AddSingleton(new Icom_Web_Control.Services.RadioNetworkLoginStore(
    Icom_Web_Control.Services.RadioNetworkLoginStore.DefaultFolder()));
builder.Services.AddSingleton<Icom_Web_Control.Services.Civ.Lan.CivLinkSelector>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Civ.ICivClient>(sp =>
    sp.GetRequiredService<Icom_Web_Control.Services.Civ.Lan.CivLinkSelector>());
builder.Services.AddSingleton<Icom_Web_Control.Services.Civ.RadioFinder>();

// No-hardware preview mode: set IWC_USE_STUB_RADIO=1 to back the seam with the
// canned StubRadioController instead of the real CI-V link. Lets the pseudo-dual
// two-panel spectrum UI (and gauges) be demoed/developed without a radio plugged
// in. The real CivRadioController is still registered as a plain singleton so
// anything resolving it directly keeps working; it just isn't hosted (won't open
// the serial port) in stub mode.
var useStubRadio = string.Equals(
    Environment.GetEnvironmentVariable("IWC_USE_STUB_RADIO"), "1", StringComparison.Ordinal);

builder.Services.AddSingleton<CivRadioController>();
if (useStubRadio)
{
    builder.Services.AddSingleton<StubRadioController>();
    builder.Services.AddSingleton<IRadioController>(sp => sp.GetRequiredService<StubRadioController>());
    builder.Services.AddHostedService(sp => sp.GetRequiredService<StubRadioController>());
}
else
{
    builder.Services.AddSingleton<IRadioController>(sp => sp.GetRequiredService<CivRadioController>());
    builder.Services.AddHostedService(sp => sp.GetRequiredService<CivRadioController>());
}

// Reads the radio's own memory channels soon after it connects, and keeps them.
builder.Services.AddSingleton<RadioChannelList>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<RadioChannelList>());

// Logs when IWC itself is starved of time, or the PC is busy or asleep (IWC D#51).
builder.Services.AddSingleton<StarvationMonitor>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<StarvationMonitor>());

// Register the rigctld server as a background service
// Programs on the rigctld port (WSJT-X, loggers): while any is connected,
// closing the last browser tab doesn't close IWC.
builder.Services.AddSingleton<CatClientPresence>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.ProgramKeying>();
builder.Services.AddHostedService<RigctldServer>();

// HRD Logbook: IWC answers as HRD Rig Control's IP server (port 7809), and
// the link to N3FJP's Amateur Contact Log (its TCP API, port 1100). Both off
// by default; frequency and mode only, never transmit (YWC #567, #569).
builder.Services.AddSingleton<Icom_Web_Control.Services.Hrd.HrdServer>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.Hrd.HrdServer>());
builder.Services.AddSingleton<Icom_Web_Control.Services.AcLog.AcLogClient>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.AcLog.AcLogClient>());

// DXLab: IWC stands in for DXLab Commander over Windows DDE, so DXKeeper and
// SpotCollector follow the radio. Off by default; never transmit (YWC #631).
builder.Services.AddSingleton<Icom_Web_Control.Services.DxLab.DxLabCommanderService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.DxLab.DxLabCommanderService>());

// High SWR / high ALC alert for every page (YWC Discussion #257); GET /api/txalert.
builder.Services.AddSingleton<TxAlertService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<TxAlertService>());
// Transmit off when the SWR goes over the user's limit, whichever program keyed the radio.
builder.Services.AddSingleton(_ => new RadioWebControl.Core.Services.TxSafety.SwrStop());
builder.Services.AddHostedService<SwrStopService>();
// Web/voice TX keep-alive, last-browser and 10-minute unkey (review 2026-12-10 item 1).
builder.Services.AddSingleton<RadioWebControl.Core.Services.TxSafety.TxWatchdog>();
builder.Services.AddSingleton<TxWatchdogService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<TxWatchdogService>());

// Register your settings service
builder.Services.AddSingleton<ISettingsService, SettingsService>();

// Meter polling was the Yaesu CAT MeterPollingService — deleted in the carve.
// Meter reads (S-meter, Po/SWR/ALC) now come through the CI-V seam
// (CivRadioController), so there is no separate hosted poller to register.

// Register the radio state service — reuse the same singleton instance as RadioStateService
builder.Services.AddSingleton<IRadioStateService>(sp => sp.GetRequiredService<RadioStateService>());

// The Yaesu RadioInitializationService (serial connect + read-burst + state
// restore) was deleted in the carve. Its job — connect the radio and restore
// state at startup — is now owned by CivRadioController (hosted) over CI-V, and
// the Connect / Test-Connection endpoints call IRadioController.ConnectAsync.

// ADD THIS LINE for Razor Pages support:
// /flexui is the Index page itself, in the dock layout: the same markup and
// the same scripts, so the Experimental UI cannot drift from Classic.
builder.Services.AddRazorPages(options =>
    options.Conventions.AddPageRoute("/Index", "flexui"));

// The Memories page posts every row in one form: see WebFormLimits.
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(
    o => o.ValueCountLimit = Icom_Web_Control.WebFormLimits.ValueCountLimit);
builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(
    o => o.MaxModelBindingCollectionSize = Icom_Web_Control.WebFormLimits.ModelBindingCollectionSize);

// ── Web address (Settings, Web / HTTP, Network Interface) ──────────────────
// Before this, IWC ignored WebAddress and always listened on every interface.
// On the first start of this version, any saved value other than 0.0.0.0 is
// reset once so existing users keep network access; after that the setting is
// honoured. Unparseable values log a warning and use 0.0.0.0 for that run.
var userSettingsPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "MM5AGM", "Icom Web Control", "appsettings.user.json");
var bindAddress = WebBindAddress.LoadForStartup(userSettingsPath, out var migrationNotice, out var loadWarning);
if (migrationNotice is not null) Log.Information("{Message}", migrationNotice);
if (loadWarning is not null) Log.Warning("{Message}", loadWarning);
bindAddress = bindAddress.ResolveForStartup(out var bindFallbackWarning);
if (bindFallbackWarning is not null) Log.Warning("{Message}", bindFallbackWarning);
if (HostRuntime.IsContainer && bindAddress.Mode == WebBindMode.Localhost)
    Log.Warning("WebAddress is set to \"localhost\" inside a container; published container ports will not be reachable from the host");

// ── HTTP port resolution ────────────────────────────────────────────────────
// Pick the port BEFORE Kestrel binds, so we can fall back gracefully if the
// user's configured port (default 8080) is held by another program. We try
// the configured port plus the nine above it; whichever is free first wins.
// The chosen port is published as a singleton HttpPortInfo so the browser
// launcher, system tray, and Settings UI all read the same value (Issue #13).
int basePort = LoadConfiguredHttpPort();
int chosenPort = -1;
var triedPorts = new List<int>();
for (int candidate = basePort; candidate < basePort + 10 && candidate <= 65535; candidate++)
{
    triedPorts.Add(candidate);
    if (IsPortFree(candidate))
    {
        chosenPort = candidate;
        break;
    }
}
if (chosenPort < 0)
{
#if WINDOWS
#pragma warning disable CA1416
    var diag = string.Join("\n",
        triedPorts.Select(p => $"  {p,5} — {GetPortOwner(p) ?? "unknown / Windows-reserved"}"));
    MessageBox.Show(
        $"Icom Web Control couldn't find a free TCP port to listen on.\n\n" +
        $"Tried ports {triedPorts.First()}–{triedPorts.Last()}:\n\n{diag}\n\n" +
        $"Either close one of those programs, or open Icom Web Control's\n" +
        $"Settings page on a working installation and change the HttpPort\n" +
        $"value in %APPDATA%\\MM5AGM\\Icom Web Control\\appsettings.user.json\n" +
        $"to a free port (e.g. 9080), then restart.",
        "No free port available",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
#pragma warning restore CA1416
#else
    Console.Error.WriteLine($"Icom Web Control couldn't find a free TCP port. Tried {triedPorts.First()} to {triedPorts.Last()}.");
#endif
    return;
}

// Optional HTTPS (self-signed) listens beside HTTP when it is switched on in
// Settings and a certificate has been generated there. A browser on another
// computer needs it for Web MIDI (the CW Paddle page).
var (httpsWanted, httpsPortCfg) = LoadConfiguredHttps();
int? httpsListenPort = null;
if (httpsWanted)
{
    if (!HttpsCertificateService.CertificateExists)
        Log.Warning("HTTPS enabled but no certificate at {Path}; generate one in Settings and restart",
            HttpsCertificateService.CertificatePath);
    else if (httpsPortCfg == chosenPort || !IsPortFree(httpsPortCfg))
        Log.Warning("HTTPS enabled but port {Port} is in use ({Owner}); staying HTTP-only",
            httpsPortCfg, httpsPortCfg == chosenPort ? "the HTTP port" : GetPortOwner(httpsPortCfg) ?? "unknown");
    else
        httpsListenPort = httpsPortCfg;
}

// Bind the web host to the configured WebAddress and the chosen port.
builder.WebHost.ConfigureKestrel(options =>
{
    bindAddress.ConfigureListener(options, chosenPort);
    Log.Information("HTTP listening on {BindAddress}:{Port}", bindAddress.DisplayLabel, chosenPort);
    if (httpsListenPort is int hp)
    {
        bindAddress.ConfigureListener(options, hp, listen => listen.UseHttps(
            HttpsCertificateService.CertificatePath, HttpsCertificateService.PfxPassword));
        Log.Information("HTTPS listening on {BindAddress}:{Port}", bindAddress.DisplayLabel, hp);
    }
});

// Publish the chosen port and host so every consumer reads from one source of truth.
builder.Services.AddSingleton(new HttpPortInfo(chosenPort, httpsListenPort, bindAddress.UrlHost));

builder.Services.AddSingleton<BrowserLauncher>();
#if WINDOWS
// System tray icon — gives operators a visible "IWC is running" indicator
// and a clean Exit menu. Implemented as an STA-threaded hosted service.
builder.Services.AddHostedService<SystemTrayService>();
#endif

// Register WSJT-X UDP listener as a singleton so it can be injected into controllers
// Each QSO WSJT-X logs, passed on to loggers that can't hear WSJT-X
// themselves because IWC holds its UDP port (the N3FJP link).
builder.Services.AddSingleton<Icom_Web_Control.Services.Wsjtx.WsjtxLoggedQsoFeed>();
builder.Services.AddSingleton<WsjtxUdpService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<WsjtxUdpService>());

// Register process status cache service for efficient process lookups
builder.Services.AddSingleton<ProcessStatusCacheService>();

// Register radio memories services. Both live in core (shared with Yaesu
// Web Control) and know nothing about where this app keeps its files, so the
// paths are handed in here.
var memoriesFolder = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "MM5AGM", "Icom Web Control");
builder.Services.AddSingleton(new RadioWebControl.Core.Services.MemoryService(
    Path.Combine(memoriesFolder, "memories.json")));
builder.Services.AddSingleton(sp => new RadioWebControl.Core.Services.MemoryBankService(
    sp.GetRequiredService<RadioWebControl.Core.Services.MemoryService>(),
    Path.Combine(memoriesFolder, "memory-banks.json")));
builder.Services.AddSingleton<Icom_Web_Control.Services.IcomListScanRadio>();
builder.Services.AddSingleton(sp =>
{
    var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("ListScan");
    return new RadioWebControl.Core.Services.MemoryListScanner(
        sp.GetRequiredService<RadioWebControl.Core.Services.MemoryService>(),
        sp.GetRequiredService<Icom_Web_Control.Services.IcomListScanRadio>(),
        sp.GetRequiredService<RadioWebControl.Core.Services.MemoryBankService>())
    { Log = m => log.LogInformation("[Memories] {Message}", m) };
});
builder.Services.AddSingleton(sp =>
{
    var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("RadioScan");
    var state = sp.GetRequiredService<Icom_Web_Control.Services.RadioStateService>();
    return new Icom_Web_Control.Services.IcomRadioScan(
        sp.GetRequiredService<Icom_Web_Control.Services.IRadioController>(),
        () => state.IsTransmitting, () => state.FrequencyA)
    { Log = m => log.LogInformation("[Memories] {Message}", m) };
});

// Named Experimental UI (/flexui) layouts - flex-layouts.json in the same
// folder. The store is in core (shared with Yaesu Web Control); the
// controller is this app's.
builder.Services.AddSingleton<RadioWebControl.Core.Services.Flex.IFlexLayoutStore>(sp =>
{
    var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("FlexLayoutStore");
    return new RadioWebControl.Core.Services.Flex.FlexLayoutStore(
        Path.Combine(memoriesFolder, "flex-layouts.json"),
        msg => log.LogWarning("{Message}", msg));
});

// Named RTTY Contest view (/rtty-contest) layouts, apart from Experimental's:
// RttyContestLayoutController asks for this store by its key.
builder.Services.AddKeyedSingleton<RadioWebControl.Core.Services.Flex.IFlexLayoutStore>(
    Icom_Web_Control.Controllers.RttyContestLayoutController.StoreKey, (sp, _) =>
{
    var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("RttyContestLayoutStore");
    return new RadioWebControl.Core.Services.Flex.FlexLayoutStore(
        Path.Combine(memoriesFolder, "rtty-contest-layouts.json"),
        msg => log.LogWarning("{Message}", msg));
});

// Register DX cluster service — single instance shared between controllers and
// the background hosted service so the API can read the spot buffer.
// DX cluster password, in its own file (dxcluster-credentials.json), out of
// appsettings.user.json, backups and logs.
builder.Services.AddSingleton(new Icom_Web_Control.Services.DxClusterCredentialsStore(
    Icom_Web_Control.Services.DxClusterCredentialsStore.DefaultPath()));
builder.Services.AddSingleton<Icom_Web_Control.Services.DxClusterService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.DxClusterService>());
// Reverse Beacon Network spots: off until switched on in the DX Spots list.
builder.Services.AddSingleton<Icom_Web_Control.Services.RbnSpotService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.RbnSpotService>());
// The spot feed for N1MM Logger+'s Telnet window: CW Reader calls clicked go
// to N1MM's band map (from YWC #394). Off until turned on in Settings.
builder.Services.AddSingleton<Icom_Web_Control.Services.N1mm.N1mmSpotFeed>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.N1mm.N1mmSpotFeed>());
// A clicked spot's call for Log4OM's callsign box (from YWC, Rick W2JAZ 2026-12-06).
builder.Services.AddSingleton<Icom_Web_Control.Services.Loggers.LoggerCallsignService>();
// Propagation page: N0NBH's solar figures from hamqsl.com, fetched at most hourly.
builder.Services.AddSingleton(_ =>
{
    var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd("RadioWebControl/1.0");
    return new RadioWebControl.Core.Services.Propagation.SolarDataCache(http);
});
// Callsign lookup (core): HamQTH or QRZ.com, login kept in its own file
// beside the app's other files. A plain HttpClient, so no request logging
// can write the login URL to the log.
builder.Services.AddSingleton(_ =>
{
    var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd("RadioWebControl/1.0");
    var store = new RadioWebControl.Core.Services.Callsign.CallsignLookupSettingsStore(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MM5AGM", "Icom Web Control", "callsign-lookup.json"));
    return new RadioWebControl.Core.Services.Callsign.CallsignLookupService(http, store);
});

// Rotator (core, GS-232): its COM port and baud rate in a file of their own.
// Made on the first /api/rotator request, so no port is opened until the
// Rotator page or a Turn rotator button asks. Let go when nothing uses it,
// and at exit.
builder.Services.AddSingleton(sp =>
{
    var store = new RadioWebControl.Core.Services.Rotator.RotatorSettingsStore(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MM5AGM", "Icom Web Control", "rotator.json"));
    var rotatorLog = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Icom_Web_Control.Rotator");
    var rotator = new RadioWebControl.Core.Services.Rotator.RotatorService(store, Icom_Web_Control.Services.Rotator.SerialRotatorPort.Open,
        log: line => rotatorLog.LogInformation("{Line}", line));
    rotator.Start();
    return rotator;
});

// QSO recorder: the radio's RX audio to .wav files in Music\Icom Web
// Control Recordings. Holds the receive audio only while recording.
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.QsoRecorderService>(sp =>
    new Icom_Web_Control.Services.Audio.QsoRecorderService(
        sp.GetRequiredService<Icom_Web_Control.Services.Audio.ReceiveAudioHold>(),
        sp.GetRequiredService<Icom_Web_Control.Services.RadioStateService>(),
        sp.GetRequiredService<ILogger<Icom_Web_Control.Services.Audio.QsoRecorderService>>()));

// PC voice keyer: voice messages as .wav files on this PC, played by keying
// the radio and sending the sound to its USB sound device. Windows sound
// only for now; the Mac build says so. The hosted service unkeys at exit.
builder.Services.AddSingleton<Icom_Web_Control.Services.VoiceKeyer.PcVoiceMessageStore>();
#if WINDOWS
builder.Services.AddSingleton<Icom_Web_Control.Services.VoiceKeyer.IPcVoiceAudio, Icom_Web_Control.Services.Voice.NAudioPcVoiceAudio>();
#else
builder.Services.AddSingleton<Icom_Web_Control.Services.VoiceKeyer.IPcVoiceAudio, Icom_Web_Control.Services.VoiceKeyer.UnavailablePcVoiceAudio>();
#endif
builder.Services.AddSingleton<Icom_Web_Control.Services.VoiceKeyer.PcVoiceKeyerService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.VoiceKeyer.PcVoiceKeyerService>());

// Remote Audio: the radio's receive audio to a browser and its microphone to
// the radio, over the /audio WebSocket. Never keys the radio itself.
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.IRemoteAudioInput, Icom_Web_Control.Services.Audio.SharedReceiveInput>();
#if WINDOWS
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.IRemoteAudioOutput, Icom_Web_Control.Services.Voice.NAudioRemoteAudioOutput>();
#else
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.IRemoteAudioOutput, Icom_Web_Control.Services.Audio.UnavailableRemoteAudioOutput>();
#endif
// The radio's network sound into a virtual cable, for WSJT-X and other programs.
#if WINDOWS
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.IProgramSoundOutput, Icom_Web_Control.Services.Voice.NAudioProgramSoundOutput>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.IProgramSoundInput, Icom_Web_Control.Services.Voice.NAudioProgramSoundInput>();
#else
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.IProgramSoundOutput, Icom_Web_Control.Services.Audio.UnavailableProgramSoundOutput>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.IProgramSoundInput, Icom_Web_Control.Services.Audio.UnavailableProgramSoundInput>();
#endif
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.ProgramSoundService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.Audio.ProgramSoundService>());
// Sound to the radio over the network: the one sender, and WSJT-X's sound for it.
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.NetworkTransmitSound>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.Audio.NetworkTransmitSound>());
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.ProgramTransmitSoundService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.Audio.ProgramTransmitSoundService>());
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.RemoteAudioService>(sp =>
    ActivatorUtilities.CreateInstance<Icom_Web_Control.Services.Audio.RemoteAudioService>(sp));

#if WINDOWS
// Voice control (in-process SAPI). VoiceControlService is the IHostedService
// that owns the SpeechRecognitionEngine; IntentDispatcher maps recognised
// intents to CAT actions; VoiceTtsService speaks confirmation phrases;
// VoiceController exposes /api/voice/*. See docs/VoiceControl/v1-plan.md.
builder.Services.AddSingleton<Icom_Web_Control.Services.Voice.IntentDispatcher>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Voice.VoiceTtsService>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Voice.VoicePhraseStore>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Voice.VoiceSetupProgressStore>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Voice.VoiceSetupHiddenStore>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Voice.VoiceSetupClipStore>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Voice.VoiceControlService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Icom_Web_Control.Services.Voice.VoiceControlService>());
#endif

// CW reader. Singletons, all four: one recording device, one decoder, one
// piece of decoded text however many browser tabs are open. Reader Mode in
// particular has to be a singleton or the record of what the operator's filter
// used to be would be per-request, which is the same bug as keeping it in the
// browser tab. Nothing here starts until the operator presses Start - the
// device is not opened at boot.
builder.Services.AddSingleton<UsbReceiveAudioSource>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.NetworkReceiveAudioSource>();
builder.Services.AddSingleton<ReceiveAudioSource>();
// One WinMM capture device, two features that want it. The hold is what
// lets the CW reader and the RTTY tuner run at the same time - and, more
// to the point, stops either one's Stop from deafening the other.
builder.Services.AddSingleton<Icom_Web_Control.Services.Audio.ReceiveAudioHold>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Cw.CwReaderService>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Cw.CwQsoLogService>();
builder.Services.AddSingleton<Icom_Web_Control.Services.Cw.CwReaderModeService>();
// The CW reader's Auto button: dial onto pitch, then the filter for the speed.
builder.Services.AddSingleton<Icom_Web_Control.Services.Cw.CwAutoService>();
// The CW Paddle page's keying: plays the browser keyer's elements onto DTR
// (dry run until the operator chooses a key line; never saved).
builder.Services.AddSingleton<Icom_Web_Control.Services.Cw.CwKeyingService>();

// RTTY tuning scope. Nothing runs until the operator opens the dialog;
// the service takes its audio hold on the first start and drops it a
// couple of seconds after the last poll.
builder.Services.AddSingleton<Icom_Web_Control.Services.Rtty.RttyTunerService>();

// The reader that decodes what the tuner is looking at. A singleton for the
// same reasons the CW reader is one: one recording device, one decoder, and one
// piece of decoded text however many browser tabs are open. It takes mark,
// shift, reverse and speed from the tuner rather than keeping its own, so there
// is no second set of settings to get out of step.
builder.Services.AddSingleton<Icom_Web_Control.Services.Rtty.RttyReaderService>();

// The tuner needs the radio in a mode that can carry a tone pair, and puts the
// mode and filter back when it stops. A singleton because the record of what
// the operator was in has to outlive their browser tab.
builder.Services.AddSingleton<Icom_Web_Control.Services.Rtty.RttyTunerModeService>();

// The tuner's Auto button: four seconds of audio through Core's signal
// analyser, on demand. It takes its own audio hold, so it works whether or
// not the scope is running.
builder.Services.AddSingleton<Icom_Web_Control.Services.Rtty.RttyAutoService>();
// Optional web page password (YWC #552): the rules are in core, the hash in web-access.json.
builder.Services.AddSingleton(_ => new RadioWebControl.Core.Services.WebAccess.WebAccessGate(
    new RadioWebControl.Core.Services.WebAccess.WebAccessStore(Icom_Web_Control.Services.WebAccessEndpoints.DefaultStorePath()),
    Icom_Web_Control.Services.WebAccessEndpoints.CookieName));

// Route everything through Serilog (file sink configured above). The previous
// console + filter chain is gone — it was invisible in a WinExe anyway, and
// the file sink captures Information+ globally so we can read what happened
// after the fact without a console window.
builder.Logging.ClearProviders();
builder.Host.UseSerilog();

// Set once the app has started. An exception after that is a shutdown
// problem, not a startup failure, so it must not show "Startup Error".
var appStarted = false;

try
{
    var app = builder.Build();

    // Middleware to force Content-Language: en on all responses
    app.Use(async (context, next) =>
    {
        context.Response.OnStarting(() => {
            if (!context.Response.Headers.ContainsKey("Content-Language"))
            {
                context.Response.Headers.Append("Content-Language", "en");
            }
            return System.Threading.Tasks.Task.CompletedTask;
        });
        await next();
    });

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    else
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    // Web page password (YWC #552): before static files, so pages, scripts and
    // the SignalR hub are all behind it once a password is set.
    Icom_Web_Control.Services.WebAccessEndpoints.UseWebAccessGate(app);
    Icom_Web_Control.Services.RadioMenu.TrayExitSave.InternalKey =
        app.Services.GetRequiredService<RadioWebControl.Core.Services.WebAccess.WebAccessGate>().InternalKey;

    // Static files must be REVALIDATED, not trusted from cache.
    //
    // Without an explicit Cache-Control, ASP.NET Core sends only Last-Modified
    // and ETag, which leaves the browser free to apply heuristic freshness —
    // commonly a tenth of the file's age. A file that was already a fortnight
    // old when the browser cached it therefore stays "fresh" for a day or more,
    // and the browser will not so much as ask whether it changed.
    //
    // Installing a new version over the top replaces the file on disk but does
    // nothing to that cached copy, so v1.0.6 shipped its two headline fixes —
    // the Fixed-mode spectrum window and the Firefox meter needles — to users
    // who carried on running the old JavaScript and saw neither. Ctrl+F5 fixed
    // it, which is not something an operator should have to know.
    //
    // "no-cache" does NOT mean "do not store": the browser keeps the file and
    // revalidates it, so an unchanged file costs one conditional GET answered
    // with a 304 and no body. On a localhost or LAN app that is free, and it is
    // the price of never shipping a fix that fails to arrive.
    // .bin is not in the default MIME map: the paddle adapter firmware
    // (wwwroot/firmware/paddle-adapter) would 404 without it.
    var contentTypes = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
    contentTypes.Mappings[".bin"] = "application/octet-stream";
    app.UseStaticFiles(new StaticFileOptions
    {
        ContentTypeProvider = contentTypes,
        OnPrepareResponse = ctx =>
        {
            ctx.Context.Response.Headers.CacheControl = "no-cache, must-revalidate";
        }
    });
    var picturesPath = System.IO.Path.Combine(app.Environment.ContentRootPath, "pictures");
    if (System.IO.Directory.Exists(picturesPath))
    {
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(picturesPath),
            RequestPath = "/pictures"
        });
    }
    // The keep-alive ends a session whose browser vanished without closing it.
    app.UseWebSockets(new WebSocketOptions
    {
        KeepAliveInterval = TimeSpan.FromSeconds(10),
        KeepAliveTimeout = TimeSpan.FromSeconds(10),
    });
    app.UseRouting();
    app.UseAuthorization();
    //app.MapGet("/", () => "ROOT ROUTE HIT");

    app.MapRazorPages();
    app.MapControllers();
    Icom_Web_Control.Services.WebAccessEndpoints.MapWebAccessEndpoints(app);

    // The view the operator last used (ApplicationSettings.LastView). This is
    // what the app opens at start-up and from the tray, so it comes back up in
    // Classic, Experimental or Radio, whichever was open last.
    app.MapGet("/start", async (Icom_Web_Control.Services.ISettingsService settingsService) =>
        Results.Redirect(Icom_Web_Control.Models.AppViews.For((await settingsService.GetSettingsAsync()).LastView).Path));

    // MAP SIGNALR HUB:
    app.MapHub<Icom_Web_Control.Hubs.RadioHub>("/radioHub");

    app.Map("/audio", (HttpContext ctx, Icom_Web_Control.Services.Audio.RemoteAudioService audio) => audio.HandleWebSocketAsync(ctx));

    // `detail` carries a human-readable reason the link isn't up (e.g. the
    // configured serial port isn't present) so the init overlay can show the
    // cause instead of an indefinite "Initializing…" spinner. Empty when OK.
    app.MapGet("/api/status/init", (Icom_Web_Control.Services.RadioStateService state) =>
        new { status = Icom_Web_Control.Services.AppStatus.InitializationStatus, detail = state.ConnectionStatusText ?? "" });

    app.MapGet("/api/ports", async (Icom_Web_Control.Services.ISettingsService settingsService, Icom_Web_Control.Services.Civ.ICivClient civ, Icom_Web_Control.Services.IRadioController radio) =>
    {
        // On Linux the stable /dev/serial/by-id names are offered as well.
        var listed = System.IO.Ports.SerialPort.GetPortNames();
        var byIdDir = RadioWebControl.Core.Services.SerialPortPaths.ByIdDir;
        var ports = RadioWebControl.Core.Services.SerialPortPaths.WithById(listed,
            OperatingSystem.IsLinux() && Directory.Exists(byIdDir) ? Directory.GetFiles(byIdDir) : Array.Empty<string>(), p => p);
        var configured = (await settingsService.GetSettingsAsync()).SerialPort;
        return new { ports, configuredPort = configured, configuredPresent = RadioWebControl.Core.Services.SerialPortPaths.IsPresent(configured ?? "", listed), overNetwork = civ.NetworkAddress != null,
            connected = radio.IsConnected, linkQuality = civ.LinkQuality };
    });

    // Serve accessible labels from AppData — copy default on first run so users can find and edit it.
    app.MapGet("/i18n/labels.json", (IWebHostEnvironment env) =>
    {
        var userPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MM5AGM", "Icom Web Control", "labels.json");

        if (!File.Exists(userPath))
        {
            var defaultPath = Path.Combine(env.WebRootPath, "i18n", "labels.default.json");
            Directory.CreateDirectory(Path.GetDirectoryName(userPath)!);
            File.Copy(defaultPath, userPath);
        }

        return Results.File(userPath, "application/json");
    });

    // Open browser automatically when app starts (but not when debugging in Visual Studio)
    var browserLauncher = app.Services.GetRequiredService<BrowserLauncher>();
    var portInfo        = app.Services.GetRequiredService<HttpPortInfo>();
    var lifetime        = app.Services.GetRequiredService<IHostApplicationLifetime>();

    // Lifecycle-event log fences so we can see in the Serilog file exactly
    // when each shutdown phase fires. Helps diagnose "what's the framework
    // doing for 30 s between ApplicationStopping and the first hosted-service
    // StopAsync" — see project todo memory.
    lifetime.ApplicationStarted.Register(() => appStarted = true);
    lifetime.ApplicationStopping.Register(() => { appStarted = true; Log.Information("[Lifecycle] ApplicationStopping fired"); });
    lifetime.ApplicationStopped.Register(()  => Log.Information("[Lifecycle] ApplicationStopped fired"));

    // Hard-exit watchdog. Shutdown is capped (HostOptions.ShutdownTimeout = 2 s)
    // and each service unwinds its own blocking reads, but a process that
    // *doesn't* exit is uniquely bad here: the single-instance mutex then blocks
    // every relaunch, so the operator is locked out of the app entirely with no
    // window to close (GitHub #2). Whatever the cause of a stall — a serial read
    // wedged in the driver, a non-background thread nobody joined — 10 seconds
    // after shutdown starts we leave. Logged so the file still names the stall.
    lifetime.ApplicationStopping.Register(() =>
    {
        var bail = new Thread(() =>
        {
            Thread.Sleep(10_000);
            Log.Warning("[Lifecycle] Still alive 10s after ApplicationStopping — forcing exit");
            Log.CloseAndFlush();
            Environment.Exit(0);
        })
        { IsBackground = true, Name = "ShutdownWatchdog" };
        bail.Start();
    });

    lifetime.ApplicationStarted.Register(() =>
    {
        // IWC_NO_BROWSER=1: for test runs, which should not open tabs in the operator's browser.
        if (Environment.GetEnvironmentVariable("IWC_NO_BROWSER") != "1")
        {
            // Builds the settings service now if nothing has yet, so a new
            // installation is known before the page is chosen.
            _ = app.Services.GetRequiredService<Icom_Web_Control.Services.ISettingsService>();
            browserLauncher.OpenOnce(Icom_Web_Control.Services.LaunchPage.At(portInfo.RootUrl));
        }
    });

    app.Run();
    Log.Information("app.Run() returned cleanly — flushing logs and exiting");
    Log.CloseAndFlush();
}
catch (Exception ex) when (appStarted)
{
    // Something threw while IWC was closing. The radio side has already been
    // handled by each service's StopAsync; log it and exit quietly.
    Log.Warning(ex, "Error while shutting down");
    Log.CloseAndFlush();
}
catch (Exception ex)
{
    var msg = $"[FATAL] Application failed to start: {ex.Message}\n{ex.StackTrace}";
    Console.Error.WriteLine(msg);
    try { File.AppendAllText("fatal_startup_error.log", $"{DateTime.Now:u} {msg}\n"); } catch { }
    Log.Fatal(ex, "Application failed to start");
    Log.CloseAndFlush();

#if WINDOWS
#pragma warning disable CA1416
    if (IsPortInUseException(ex))
    {
        // We pre-probed the port before configuring Kestrel, so this catch is
        // only reached if the chosen port was grabbed by another process in
        // the race window between probe and bind. Report whichever port we
        // actually chose, not the hardcoded default.
        var owner = GetPortOwner(chosenPort);
        var portMsg = owner is not null
            ? $"Port {chosenPort} is already in use by {owner}.\n\nClose that application and try again."
            : $"Port {chosenPort} is already in use by another application.\n\nClose that application and try again.";
        MessageBox.Show(portMsg, "Port In Use", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    else
    {
        MessageBox.Show(
            $"Icom Web Control failed to start:\n\n{ex.Message}",
            "Startup Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
#pragma warning restore CA1416
#endif

    throw;
}


