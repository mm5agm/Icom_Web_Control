# Troubleshooting

## Tell us how it's going

**Tell us how it's going** (**Feedback** in Classic's top bar, **HELP** in the other views' Menu, and on the About page) gets a GitHub post ready with your IWC version, radio and computer already in it. Choose **It works** or **I have a problem**, type a few words, and press **Open GitHub with this ready**. Nothing is posted until you press **Start discussion** on GitHub. You need a free GitHub account, and posts there are public.

"It works" is worth telling me: most radios are only known to work because somebody said so.

For a fault with steps to follow, the bug report below asks for more.

## Reporting a bug

The fastest way to get a bug fixed is a good report. IWC has three features that work together to make this easy.

**1. The Diagnostics block on the About page.** Click **About** in the top navigation bar. The page shows app information, useful resource links, and a **Diagnostics** block — a single small text block listing:

- IWC version and release date
- Radio model and selected band plan
- Serial port and baud rate
- Current radio connection state
- Band scope state — whether it is on, how many sweeps have arrived, how many were dropped, and how long ago the last one was
- DX cluster host and your cluster login callsign (if configured)
- Browser and version
- .NET runtime version and Windows version
- The firmware versions of my bench radio (so you can compare against yours — see below)

That gives me everything needed to reproduce your setup — including a callsign so I know who I'm talking to.

**If you are on a pre-release, the version tells me so.** A pre-release shows its full label — `1.0.6-pre4` rather than just `1.0.6` — in the Diagnostics block, in the title bar and on the system tray icon. Earlier pre-releases did not: pre1, pre2 and pre3 all called themselves "1.0.6", so a report could not say which of the three it came from. Quote the version exactly as it appears.

**Radio firmware versions worth knowing.** Above the Diagnostics block on the About page there's a section titled **Developer's tested radio firmware** that lists my bench radio firmware values. Some IWC behaviours can depend on the radio's firmware version, because Icom has both added CI-V commands and changed the behaviour of existing ones between firmware releases. If you're hitting a CI-V-related bug, comparing your firmware against the listed values quickly tells you whether a firmware difference might be involved. To read your own firmware on an IC-7300 MkII: **MENU → SET → Others → Information → Version** on the radio's front panel. Include any firmware mismatch in your bug report.

This is what my radio was on when v1.1.0 was released (the About page always shows the values for the version you are running):

| Component | Developer's IC-7300 MkII |
|---|---|
| Main CPU | 1.02 |
| Front CPU | 1.01 |
| DSP Program | 1.01 |
| DSP Data | 1.00 |
| FPGA | 1.01 |

If yours is behind, updating the radio is the first thing to try — the firmware is on Icom's support site (IC-7300MK2 → Firmware) and goes in via the SD card; back your settings up to the card first. A firmware update can reset the radio's CI-V settings, so if the scope stops streaming afterwards, re-check **CI-V USB Port** and **CI-V USB Baud Rate** — the CI-V address itself needs no attention, as IWC detects it. If yours is *ahead* of this table, say so in the report: it means Icom has released something I have not tested against yet.

![The About page — version + release date at top, Resources section, Diagnostics block with the user's environment summary, and the Copy diagnostics + Report a bug buttons that send everything straight into a GitHub bug-report form](../pictures/AboutPage.png)

**2. Report a bug button** *(recommended)*. Right below the Diagnostics block. Clicking it opens a pre-filled bug-report form on GitHub in a new browser tab. The new tab takes a second or two to load while it negotiates with GitHub — be patient, don't keep clicking. Once it lands you'll see the form with the Diagnostics section already populated; you only need to type a description of what went wrong and, ideally, the steps to reproduce. Submit when ready.

![GitHub new-issue page after clicking the Report-a-bug button — the bug-report template is selected and the Diagnostics section is pre-filled](../pictures/GitHubCreateIssue.png)

If you're not already signed in to GitHub, you'll be asked to sign in first — GitHub then brings you back to the form with the diagnostics still intact. You'll need a (free) GitHub account; new operators can sign up at https://github.com/signup in about a minute.

**3. Copy diagnostics button**. The alternative path for anyone who'd rather paste the diagnostics somewhere else — an email to me (mm5agm@outlook.com), a GitHub Discussion, etc. Clicking it puts the same diagnostics block onto your clipboard; you can then paste with Ctrl+V into wherever you're writing.

**Going to GitHub manually?** When you click **New issue** on the GitHub Issues page, you'll be offered a template picker — pick **Bug report** and the new-issue editor pre-fills with a structured skeleton: *Describe the bug · Steps to reproduce · Expected behaviour · Actual behaviour · Diagnostics · Screenshots / logs · Anything else*. Fill in each section as best you can. Paste the diagnostics block into the **Diagnostics** section. (The **Report a bug** button does all of this automatically — recommended.)

If you've got an F12 → Console error message, paste that into the **Screenshots / logs** section too — JavaScript errors are often the smoking gun for UI bugs that don't reproduce in the backend logs.

**Attaching a log file.** For anything involving the radio connection, CAT commands, or rigctld (WSJT-X, Log4OM, etc.), the backend log is usually more useful than a screenshot. IWC writes one log file per day to `%APPDATA%\MM5AGM\Icom Web Control\logs\iwc-YYYYMMDD.log` — paste that path into Windows Explorer's address bar, find the file covering when the problem happened, and attach it to your GitHub report in the **Screenshots / logs** section. GitHub's attachment picker doesn't always accept a `.log` extension — if the upload fails, rename it to `.txt` or zip it first.

A **Feature request** template is also available for ideas / improvements rather than bugs.

> Please report on **GitHub**. GitHub Issues stay open until fixed and closed when resolved, with the conversation preserved — far easier to track than an email thread. See the [Issues page](https://github.com/mm5agm/Icom_Web_Control/issues).

## Common problems

**"Not transmitting: another radio is connected"**

- Another copy of Yaesu Web Control or Icom Web Control has a radio connected. Close one of them. See [Use more than one radio](more-than-one-radio.md).

**Start-up panel stays on "Initializing radio, please wait…"**

The radio is not answering on CI-V. IWC keeps retrying, so it clears itself the moment the link comes up.

- **Check the USB cable at both ends.** A cable that has worked loose at the radio is the commonest cause of all, and it looks identical to every other fault.
- Check that the radio is powered on.
- Check the COM port in Settings. The **Open Settings to choose the port or find the radio** link in the "Radio not connected" banner takes you straight to the port list; **Find my radio** there will locate the radio and correct the port and speed for you. **Diagnostics → COM Ports** shows the same list.
- Check the baud rate in Settings. On the **original IC-7300** it must match the radio's **MENU → SET → Connectors → CI-V → CI-V USB Baud Rate** — that is the USB port's own setting, and the plain **CI-V Baud Rate** below it belongs to the round [REMOTE] socket and has no effect on a USB connection. (If that item offers you only 4800/9600/19200/Auto, it *is* the [REMOTE] one — see [I have the original IC-7300, not the MkII — what do I need to set differently?](../reference/radios.md#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).) Easier: press **Find my radio**, which reports the speed the radio actually answered at. The **MkII has no CI-V USB Baud Rate menu at all**, so there is nothing to match: set Settings to **19200** and ignore the radio's **CI-V Baud Rate**, which is the [REMOTE] socket's.
- **The CI-V address is not something to check** — IWC detects it, by asking on the CI-V broadcast address at connect and using whichever address replies. Some radios ignore the broadcast question, so if nothing answers IWC asks again at each model's default address (`B6` for the MkII, `94` for the original IC-7300, `88` for the IC-7100, `A2` for the IC-9700). There is no box for it in Settings.
- Click **Test Connection** in Settings.
- If IWC knows *why* it cannot connect — a COM port that is not present, for instance — the panel says so and offers a link to Settings instead of spinning.

**"Radio not connected" — what the banner is telling you**

When IWC cannot reach the radio it shows a yellow banner across the top of the main page with the reason. It is worth reading the exact wording, because the three messages mean quite different things:

| The banner says | What it means | What to do |
|---|---|---|
| *"COMx **isn't there**. … Ports available now: …"* | Windows has no such port: the radio is off, its USB cable is out, or the port number is wrong. The list that follows is what your PC actually has. | Pick one of the listed ports in Settings. If the list is empty or has nothing radio-shaped in it, install Icom's USB driver — the original IC-7300 needs it before Windows creates a port at all. |
| *"COMx **is in use by another program**"* | The port exists, but Windows refused it because another program has it open. | Close whatever else is talking to the radio — WSJT-X in direct CAT mode, Ham Radio Deluxe, N1MM, Omni-rig, or a second copy of IWC. See [Can I use VSPE, OmniRig, com0com or a similar virtual COM port sharer?](faq.md#can-i-use-vspe-omnirig-com0com-or-a-similar-virtual-com-port-sharer) on port sharers. |
| *"The radio **isn't answering** on COMx"* | The port is fine. The radio is not answering on it, most often because it is switched off. | See the next entry. |

Whichever it is, you don't need to restart IWC: it tries again every 3 seconds and connects as soon as the port is free, appears, or the radio answers. The same message shows on the **Radio** page too (*new in v1.7.1-pre14*). Each reason is written to the log once, not every 3 seconds.

**"The radio isn't answering on COMx"**

The port opened cleanly, so the driver, the cable and the port number are all correct. Something is stopping the radio from answering.

- **If you are on v1.0.4-pre1 or earlier, check CI-V USB Echo Back first.** With that setting on, those versions cannot connect *at all* — the radio is answering perfectly and IWC is failing to listen. Switch it off at **MENU → SET → Connectors → CI-V** (the MkII has **CI-V USB (A) Echo Back** and **(B)** — switch both off; the original IC-7300 has one). **v1.0.4-pre2 and later work either way**, so on current versions you can skip this.
- **Do not go hunting for a CI-V address setting** — there isn't one. IWC asks for the radio's identity on the CI-V broadcast address at connect and adopts whichever address answers. If nothing answers that, it asks at each model's default address: `B6` (MkII), `94` (original IC-7300), `88` (IC-7100) and `A2` (IC-9700). The one case this can't cover is a radio that ignores the broadcast question *and* has had its address changed from the factory default, so if you have changed it, set it back.
- Check the baud rate in Settings. On the **original IC-7300** it must match **CI-V USB Baud Rate** on the radio — not the plain **CI-V Baud Rate**, which is the [REMOTE] socket's setting; if that is on **Auto**, set both ends to **19200** while you are diagnosing. On the **MkII** there is no USB baud menu, so just set Settings to **19200**.
- **On the IC-7300 MkII, make sure you are on the right port.** The radio presents *two* USB serial ports and only one of them carries CI-V — the one Windows names **"IC-7300MK2 Serial Port A (CI-V)"**. Port B will open happily and never answer.
- A quick sanity check: if another program — N1MM, WSJT-X, Ham Radio Deluxe — can talk to the radio on that same port, then the port and radio are definitely fine and the fault is in how IWC is addressing it. Say so in your bug report ([Reporting a bug](#reporting-a-bug)); it narrows things down enormously.

**Start-up panel stays on "Starting spectrum scope, please wait…"**

The radio is talking, but no spectrum sweep has arrived. The panel gives up after about 12 seconds and hands you the rest of the app, so this is never permanent.

- Check the **Scope** switch above the spectrum display is on.
- Check the scope is switched on at the radio itself.
- Everything except the spectrum works normally in the meantime — use **Continue anyway** if you do not want to wait out the 12 seconds.

**Spectrum panel is empty, or says "Waiting for the radio's band scope…"**

The panel is on screen and the radio is connected, but no sweep is arriving. The status badge at the right-hand end of the panel header says the same thing in one word (**Scope off**, **Connecting…**, **Live**, **Scope blocked**).

- Check the **Scope** switch above the panel, and the scope on the radio's own screen.
- Open **About** and read the **Band scope** line in the Diagnostics block. If it begins **"BLOCKED by the radio"** the rest of the line tells you exactly which radio setting is refusing and what to change it to — do that and nothing else here applies. "on, but NO sweep has ever arrived" means the radio is not sending scope data and has not said why; a large discard count means sweeps are arriving but being broken up by bus traffic — try a higher CI-V baud rate. The **Band scope delivery** panel on the Diagnostics page ([Diagnostics](../reference/diagnostics.md)) shows the same counters live, plus the measured sweeps-per-second.
- Include that Diagnostics block in any bug report about a missing spectrum ([Reporting a bug](#reporting-a-bug)).

**The spectrum freezes while you are using the radio's own menus**

Expected, and not a fault. **The IC-7300 stops sending scope data while its SET
menu is open on the front panel**, and starts again a moment after you leave it
— which the radio does by itself after a few idle seconds if you touch nothing.
The trace picks up where it left off. Measured on a MkII on 2026-09-24, four
times over.

It matters more than it sounds because the RTTY Tuner ([RTTY tuner and reader](../reference/rtty.md))
invites you into exactly that menu to set Mark and Shift. If you would rather
not lose the trace at all, set the tones from the tuner instead — it writes them
to the radio for you, with no trip to the front panel.

IWC also watches for this. If the sweeps do not come back within about eight
seconds it quietly re-sends the two commands that start them, which is what
brings the trace back on the rare occasion the radio does not restart the stream
by itself. You should never see that happen; it is in the log if you go looking.

**Spectrum panel says "The radio refused to send scope data" (badge: Scope blocked)**

The radio understood the command to start sending scope data and declined it. That is not a bus fault — everything else is working — so the panel prints the reason underneath. On the original IC-7300 the reason is almost always the baud rate: the original model only sends scope data when its **CI-V USB Port** is **Unlink from [REMOTE]** and its **CI-V USB Baud Rate** is **115200**. The MkII has no such restriction.

- On the radio: **MENU → SET → Connectors → CI-V**, set **CI-V USB Port** to **Unlink from [REMOTE]** and **CI-V USB Baud Rate** to **115200**.
- In IWC: **Settings → Radio & CAT → Baud Rate**, set **115200** and save.
- Restart IWC so it reopens the port at the new rate.

**The page opens, but there are no meters and no value ever changes** (v1.0.3 and earlier)

The layout, the buttons and the band selectors are all there, but the gauges are missing, the frequency never moves, and the icons show as empty boxes. The browser's status bar may sit on "Transferring data from cdn.jsdelivr.net…" while the page loads.

Up to and including v1.0.3, the page fetched three files from public servers on the internet. A PC that had been online at some point kept its own copy of them and worked fine; a PC that had never been online got nothing, and without the library that carries live updates the rest of the page's script stopped before it started. See the note in [What IWC is](../getting-started/introduction.md).

- **Upgrade to v1.0.4 or later** (its pre-releases carry the fix too). All three files now ship inside IWC and nothing is fetched from the internet. There is no setting to change and no workaround on older versions.

**Frequency display shows 0 or does not update**

- The radio may not be responding to CAT commands. Test the connection from the Settings page.
- Check that no other software (e.g., another instance of the app, Ham Radio Deluxe, WSJT-X in direct CAT mode, Omni-rig) is using the same COM port. If you use Log4OM with Omni-rig, see [Log4OM](log4om.md#log4om) — Omni-rig is not needed and will conflict with this app.

**WSJT-X does not show as connected**

- Make sure you have configured WSJT-X's **WebApp** profile (see [Memories Editor](memories.md#memories-editor)). This must be done once after a fresh install.
- Check that the UDP address in Application Setup (default 239.255.0.1) matches WSJT-X's **Settings → Reporting → UDP Server** address.
- Check that the UDP port (default 2237) also matches.
- If WSJT-X was already running when you started the app, restart WSJT-X from the app button.

**WSJT-X cannot control the radio (CAT fails)**

- Make sure WSJT-X's Radio settings are:
    - Rig: Hamlib NET rigctl
    - Network Server: localhost, port 4532
- The rigctld server starts automatically when this app starts. Check the app is running.

**fldigi (or another program) says "not responding" and won't stay connected**

- The program's **Rig** must be **NET rigctl** from the Hamlib list, not your radio's own model. In fldigi that is **Configure → Config dialog → Rig Control → Hamlib**: Rig **NET rigctl**, Device `localhost:4532`, then tick **Use Hamlib** and click **Initialize**. Leave RigCAT and flrig unticked.
- If the Rig is left on **IC-7300** (or any Icom model) with `localhost:4532` as the device, the program talks raw CI-V to IWC instead of rigctl. IWC can't answer that, so the program gives up after about 4 seconds and says the radio is not responding. IWC's log then says "This program is sending Icom CI-V, not rigctl commands".
- The audio is separate: fldigi's **Soundcard** stays on the radio's **USB Audio CODEC**. IWC only carries the CAT side.

**Spectrum display is blank or never appears**

The scope comes from the radio over CI-V, so there is no SDR, driver or device setting to check — if the rest of the app is talking to the radio, the scope should follow.

- **Original IC-7300 (not the MkII): check the baud rate first.** The original model refuses to send scope data unless the radio's **CI-V USB Port** is **Unlink from [REMOTE]** and its **CI-V USB Baud Rate** is **115200**, with 115200 set in IWC's Settings to match. At IWC's default of 19200 the rest of the app works perfectly and the spectrum never appears. IWC now says so in the panel itself, and warns in Settings the moment you pick the combination.
- Check the panel's **scope on/off** toggle hasn't been left off. Switching it off is remembered for the rest of the session — IWC won't quietly switch the scope back on under you if the radio drops and reconnects — so it stays off until you switch it back on or restart the app.
- Confirm the radio itself is connected — if the meters are dead and the frequency isn't tracking the VFO knob, fix the CI-V connection first (see the two entries at the top of this section).
- The scope shares the CI-V bus with everything else. At the default 19200 baud a sweep takes a noticeable slice of the link, and IWC deliberately slows its meter polling while the scope streams. If the trace is ragged rather than absent, a higher rate leaves more headroom: on the **original IC-7300** set **115200** on the radio (**MENU → SET → Connectors → CI-V → CI-V USB Baud Rate**) and in Settings; on the **MkII** just raise **Settings → Baud Rate**, as the radio has no USB baud menu to match.

**Why the trace updates so slowly, and why you cannot read CW on it.** IWC receives about **four sweeps per second** from the radio over CI-V. That is what the radio delivers over its USB port, not a limit IWC imposes and not something the baud rate changes — measured on a MkII, 19200 and 115200 give an identical ~4 sweeps per second. (The radio splits each sweep into eleven CI-V segments on the USB path and paces them out one after another; IWC draws the sweep as soon as the last one lands.) At that rate the display simply cannot show keying: a dot at 20 WPM lasts about 60 milliseconds, and the trace only redraws every 240. The radio's own screen is quicker because it draws the scope internally, with no serial link in the way, and nothing sent down CI-V will ever match it. Turning the averaging down ([Spectrum Display](../reference/spectrum.md#spectrum-display)) makes the trace livelier but does not add sweeps.

**Meter needles smear, detach, or shoot past the end of the scale — in Firefox** (v1.0.5 and earlier)

While transmitting, a needle appears to come away from its gauge, is drawn well beyond the end of its arc, or leaves a small red fragment above or to the left of the gauge for a fraction of a second before tidying itself up. It happens repeatedly for as long as you are transmitting and is worst when the readings are moving fastest. Reloading the page does not help.

This affects **Firefox only**. Edge, Chrome and other Chromium-based browsers never showed it. It is purely a drawing fault in the browser — the readings themselves are correct, and nothing is wrong with the radio or the CI-V link.

Up to and including v1.0.5, each needle was animated: told to sweep to its new position over 400 milliseconds. But readings arrive from the radio roughly every 150 milliseconds, so a new sweep began before the previous one had finished — up to three running at once. Chromium discards the frames that have been superseded; Firefox keeps them on the canvas, and the leftovers merge into what looks like one needle running off the end of the dial. On receive, with a steady signal, the needles barely move and the fault does not appear at all.

- **Upgrade to v1.0.6 or later.** The animation has been removed, so needles move straight to each new reading — which at six to seven updates a second looks the same, without the artefacts. There is no setting to change.
- **Staying on an older version?** Use Edge or Chrome for IWC and the gauges draw cleanly. There is no workaround within Firefox itself.

**Meters appear to show incorrect values**

- The meters use a default calibration that may not exactly match every individual radio. See [Calibrate the meters](calibrate-meters.md) to adjust the calibration.

**A red window says "DANGER: YOU COULD DESTROY YOUR RADIO"**

- Another copy of Yaesu Web Control or Icom Web Control is already running, perhaps with no window open: look for its icon by the clock. Only one may run, because two could put two transmitters on at once.
- **Keep ...** leaves the running copy alone and opens its page. Use it when you only lost the tab.
- **Close it and start ...** closes the running copy, then starts the new one. Use it to change radio, or when the running copy is stuck.
- If it could not be closed, end **Yaesu_Web_Control.exe** or **Icom_Web_Control.exe** in Task Manager (**Ctrl+Shift+Esc**), check that its radio isn't transmitting, then press **OK**.
- More in [Use more than one radio](more-than-one-radio.md). *Changed in v1.7.2-pre24.*

**App shuts down unexpectedly after closing the browser**

- This is normal behaviour. When the last browser tab is closed, the app waits 30 seconds for a reconnection before exiting, so closing the last tab closes the app.
- IWC stays open while WSJT-X, JS8Call, Log4OM or another program is connected through rigctld (port 4532), even with no browser open. It closes about 30 seconds after the last of them disconnects *(new in v1.7.1-pre11)*.
- If you want it to keep running with nothing connected at all, while a DX cluster feed is up, say, turn off **Automatically exit when no browser is connected** in **Settings → Web Server**, and quit it from the system tray instead. The change takes effect straight away; no restart needed. Otherwise, just leave any one tab open.
- If you need to force-quit immediately without waiting, open Windows Task Manager (**Ctrl+Shift+Esc**), find **Icom_Web_Control.exe**, and click **End Task**.

**Cannot access the app from a tablet**

- Check that **Network Interface** in Settings is set to `0.0.0.0 (all interfaces)`, not `localhost`.
- Check that Windows Firewall allows inbound connections on port 8080. You may see a firewall prompt the first time you use the app.
- Make sure the tablet is on the same Wi-Fi network as the shack PC.
