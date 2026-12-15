# Starting IWC

Double-click the **Icom Web Control** shortcut on your desktop. The app starts in the background and your default browser opens automatically to whichever port IWC managed to bind (usually `http://localhost:8080`, but IWC will fall back to 8081–8089 if 8080 was already in use on your PC). The very first time IWC starts on a computer, the browser opens on the **setup wizard** ([Setup wizard](first-setup.md#setup-wizard)), so you can choose your radio and its port before anything else. If YWC is installed, IWC copies your callsign and other shared settings from it, but you still choose the Icom's port. Once your settings are saved, IWC opens on its usual page from then on.

A small **IWC tray icon** appears in the Windows system tray (down by the clock, possibly under the **Show hidden icons ︿** arrow). The tray icon is your "the app is running" indicator and gives you a clean way to manage it without juggling Task Manager:

- **Hover** over the icon — a tooltip confirms the version and the actual URL (e.g. `http://localhost:8080` or `http://localhost:8081`). If you ever wonder which port IWC ended up on, this is the fastest way to check.
- **Double-click** the icon — opens IWC in your default browser (handy if you've closed all browser tabs and need to get back to the app).
- **Right-click** the icon — opens a menu:

| Menu item | What it does |
|---|---|
| Open Icom Web Control | Opens IWC in your default browser. |
| Setup wizard | Opens the setup wizard ([Setup wizard](first-setup.md#setup-wizard)), to choose the radio, port, baud rate and band plan again. |
| About — version vX.Y.Z | Shows version, release date, and licence. The browser About page (top nav bar) has full details and a Copy diagnostics button. |
| Open user data folder | Opens `%APPDATA%\MM5AGM\Icom Web Control\` in File Explorer — handy for grabbing the backup zip after export, or inspecting/editing JSON files. |
| Exit Icom Web Control | Confirms then shuts the app down cleanly. WSJT-X / Log4OM / JTAlert / GridTracker / Fldigi lose their CAT connection until you restart IWC. If a front panel setting (MIC GAIN, NB, AGC and so on) has changed since you last saved the radio's settings, it offers to save them first: **Yes** saves then stops, **No** stops without saving, **Cancel** keeps IWC running. See [Radio Menu](../how-to/back-up-radio.md#radio-menu). |

![IWC tray icon with right-click menu open, showing Open / About / Open user data folder / Exit](../pictures/SystemTrayIcon.png)

If the radio is powered on and the serial connection is correct, a full-screen **start-up panel** with a spinner covers the page while the app gets going. It reports what it is waiting for:

- **"Initializing radio, please wait…"** — IWC is opening the serial port and reading the radio's current state.
- **"Starting spectrum scope, please wait…"** — the radio is talking; IWC is now waiting for the first spectrum sweep.

The panel clears when the spectrum appears, so the page you are handed is finished rather than still rearranging itself. On a healthy start with the radio already on this takes about a second and you may barely see it.

If the scope cannot produce a sweep — switched off at the radio, or a fault on the CI-V bus — the panel gives up after about 12 seconds and hands you the rest of the app anyway. There is also a **Continue anyway** button: you should never need it, but the panel covers the whole page, so it is there to make sure nothing can lock you out.

Once it clears, all controls reflect the current state of the radio. This includes frequencies, mode, AGC, NB level, ATU state, VOX settings, FM repeater settings, CW keyer speed and break-in mode, IF width, and more — no software defaults are applied.

If the radio is switched **off**, the panel clears straight away and leaves you on the main page so you can turn the radio on with the power button. If the serial port is wrong or missing, the panel says so and offers a link to Settings rather than spinning indefinitely.

**Closing the app:** Three ways:

1. **Right-click the tray icon → Exit Icom Web Control.** Cleanest — confirms first, then shuts the server down properly.
2. **Close the browser tab and walk away.** The app detects no browser is connected and begins a 30-second countdown; if no browser reconnects within 30 seconds it exits automatically. It stays open while WSJT-X, JS8Call or a logger is connected through rigctld (port 4532), and closes about 30 seconds after the last of them disconnects *(new in v1.7.1-pre11)*.
3. **Force-quit** via Task Manager (Ctrl+Shift+Esc → find `Icom_Web_Control.exe` → End Task). Use this only if something has hung.

**Accessing the app from another device:** If you set **Network Interface** to `0.0.0.0 (all interfaces)` in Settings (the default), the app is also accessible from any device on your local network. The Settings page shows the full URL for each network interface — bookmark one of these on your tablet or phone.
