# Classic page

**The top of the page.**

![The top of the Classic page with numbered callouts: the top bar, the meters, the power and mic gain row and the window keys](../pictures/Callouts_Classic_Top.png)

1. Page links: **Views**, Spot Map, Recorder, Remote Audio, Rotator, Settings, Memories and the rest ([Top Bar](#top-bar)).
2. User Manual and About.
3. Buttons that start WSJT-X, Log4OM, JTAlert and GridTracker ([Use other programs with IWC](../how-to/other-programs.md)).
4. UTC clock.
5. Memories ([Use radio memories](../how-to/memories.md)) and the S-meter history.
6. VFO B, swap, copy and split keys ([VFO Panels](#vfo-panels)).
7. Connection to the radio.
8. Radio power.
9. Meters ([Meters](#meters)).
10. Power, mic gain and speech processor ([Power, Mic Gain and Speech Processor](#power-mic-gain-and-speech-processor)).
11. ATU, Tune, monitor and VOX.
12. Keys that open the CW Reader, CW Send, RTTY, DX Spots and Voice windows, and **Hide meters** ([Pop-out windows](#pop-out-windows)).

**The spectrum and the VFOs.**

![The spectrum and the VFO panels of the Classic page with numbered callouts](../pictures/Callouts_Classic_VFOs.png)

1. Spectrum layout: stacked or side by side; VFO A, VFO B or both.
2. Span, Hold, X-Watch and Live; the row below sets the range, speed, brightness, look, Refine, step and height ([Spectrum Display](spectrum.md#spectrum-display)).
3. Spectrum and waterfall: click to tune.
4. **Save to Mem** ([Use radio memories](../how-to/memories.md)).
5. Band keys ([Band and Segment Selection](receive-transmit.md#band-and-segment-selection)).
6. Mode.
7. The voice control mic button and its tuning step, shown when voice control is on ([Using the mic button](../how-to/voice-control.md#using-the-mic-button)).
8. Receive settings: AGC, preamp, ATT, noise reduction, noise blanker, notch, filter, IF shape, IF width, notch position and RF gain ([Receiver Controls](receive-transmit.md#receiver-controls)).
9. Segment and APF.
10. Frequency: click a digit and turn the mouse wheel, or use **▲** and **▼** ([Frequency Display and Tuning](#frequency-display-and-tuning)).
11. AF gain ([IF Width, IF Shape, Filter Slot, and AF Gain](receive-transmit.md#if-width-if-shape-filter-slot-and-af-gain)).
12. **Twin PBT** and **RX Tone**.
13. Status line.
14. VFO B, the same again.
15. Clarifier.

## Top Bar

The top bar contains navigation links, external application buttons, and the radio power button. The app name and current version number (e.g., **Icom Web Control v1.7.2**) are shown in the top-left corner.

**Views** in the top bar chooses how you work the radio: **Classic** (this page), **Experimental** ([Experimental UI](#experimental-ui)), **Radio** ([Radio panel](radio-panel.md#radio-panel)) or **Radio-S**, which is Radio [with sliders instead of the small knobs](radio-panel.md#radio-s-sliders-instead-of-small-knobs). The same **Views** list is on them all, and the one you are on is highlighted. IWC remembers the view you opened last and starts in it next time, from the desktop shortcut or the tray icon.

The other pages (Settings, Application Setup, Memories, the User Manual and the rest) are links along the Classic page's top bar, which a screen reader announces as **Site pages**. On the Experimental UI they are under **Menu**, and on the Radio panel under its **MENU** key; from there each opens in a new tab, so the view keeps running behind it.

**Update notification** — on startup the app silently checks GitHub for a newer version. If one is available, a small banner appears listing what has changed, with a **Download** link that opens the releases page in your browser, and a **Dismiss** button. No banner appears if you are already on the newest version or if the internet is not available.

**What it offers you depends on which build you are running, and on nothing else.**

- **On a full release** — for example **v1.1.0** — the banner only ever tells you about another **full release**. Pre-releases are deliberately left out: if you want to try one you go and fetch it yourself from the [releases page](https://github.com/mm5agm/Icom_Web_Control/releases), rather than being nudged towards a less-tested build while you're operating. There is no setting that changes this.
- **On a pre-release** — anything with a `-pre` in its name, such as **v1.2.0-pre1** — the banner also tells you about newer pre-releases, and marks them **Pre-release** so you can see what you are being offered. You chose to test, so leaving you on an old test build helps nobody; if you report something that three pre-releases ago fixed, neither of us finds out. When the finished version arrives you are offered that instead.

Either way the banner never offers you a nightly `unstable-` build, and dismissing it is remembered for that version.

**External app buttons** (WSJT-X, JTAlert, Log4OM, GridTracker, Fldigi) appear if they are enabled in Application Setup. The colour of each button indicates status:

| Colour | Meaning |
|--------|---------|
| Green | Application is running and connected |
| Yellow | Application is running but waiting for UDP data (WSJT-X only) |
| Red | Application is not running |

Click a button to launch the application. If it is already running, it is brought to the front.

**Logger buttons** (N1MM Logger+, DXLab, HRD Logbook, N3FJP ACL) appear after them when ticked in [Application Setup](settings.md#logger-buttons). Green means the logger is running, red means it isn't, and grey means IWC can't find the program: click a grey one and IWC offers to open Application Setup.

The **WSJT-X** button also shows a red **TX** badge when WSJT-X is currently transmitting.

**POWER button** (top right) turns the radio on or off. The button is green when the radio is on and red when it is off. If IWC can't open the radio's port, nothing is sent, the button stays red, and the log says why.

**UTC clock** — a yellow `HH:MM:SS Z` clock sits just left of the Buy Me a Coffee button. Amateur radio operates on UTC for logging, contests and beacon schedules, so the time is always visible regardless of your PC's local time zone.

> **Where the time comes from.** The clock reads your **PC's system clock**, converted to UTC. There is no separate network time source — IWC trusts whatever Windows says the time is. Hovering the clock gives a one-line reminder; **clicking it** opens a popover with a full explanation and step-by-step instructions for verifying Windows time-sync.
>
> **Why this matters beyond just the clock display.** The same PC time is also used for:
>
> - The **Age** and **Time UTC** columns in the DX Spots list ([DX Spots List](dx-spots.md#dx-spots-list))
> - The **15-minute spot age-out** ([Spectrum Display](spectrum.md#spectrum-display))
> - The **TX timeout warning** countdown ([Transmit Controls](receive-transmit.md#transmit-controls))
> - QSO timestamps in any external logger you're using (Log4OM, JTAlert)
>
> If the PC clock is wrong, all of those misbehave.
>
> **For users with constant internet**, Windows syncs against `time.windows.com` typically once a week or whenever the connection comes back. Your clock stays within a second of UTC without effort.
>
> **For users who operate offline a lot**, a typical PC clock drifts seconds-to-minutes per week. Fine for SSB casual logging, problematic for FT8 and contests. Re-sync whenever you reconnect to the internet (Windows Settings → Time & Language → Date & time → Sync now).

**Status line** — each VFO panel has its own compact one-line summary directly below the IF Width row, banner-coloured to match the panel (blue for VFO A, green for VFO B):

```
VFO A:  40m / USB / 7.100.000 / 100W
VFO B:  17m / USB / 18.110.000
```

The line shows the current band, mode and frequency, with transmit power appended on the VFO A line. When split mode is active the VFO A line ends with **SPLIT  RX** and the VFO B line ends with **TX**, making the transmit-vs-receive role obvious at a glance. The line updates live whenever any of these values change.

## Meters

A scrollable row of meters is displayed above the VFO panels. Leftmost is the 30-second S-meter history strip (see below — it can be hidden), then the S-meter itself. To the right of the S-meter come the transmit-related meters. The IC-7300 is a single-receiver radio, so there is one S-meter (VFO A):

| Meter | What it shows |
|-------|--------------|
| S-meter | Receive signal strength — always live |
| Power | Output power (Po) — only active during transmit |
| SWR | Standing wave ratio on the antenna — only active during transmit |
| ALC | Automatic Level Control — only active during transmit |
| Compression | Speech compression — only active during transmit |
| Id | PA drain current in amps — only active during transmit |
| Vd | PA supply voltage in volts — read slowly in both RX and TX |

The IC-7300 has **no PA temperature meter over CI-V**, so there is no Temp gauge. Each meter is read with its own CI-V `15`-family query (S-meter `15 02`, Po `15 11`, SWR `15 12`, ALC `15 13`, COMP `15 14`, Vd `15 15`, Id `15 16`).

All meters update in real time at approximately 10 times per second. The TX meters automatically read zero when the radio is receiving; the S-meter is always live and is zeroed while transmitting (it has no meaning on transmit).

**The transmit meters dim when you are not transmitting.** Power, SWR, ALC, Compression and Id fade back to about half strength on receive and come up to full the moment you key the radio, so the meter row is not competing for your attention with five needles that are reading nothing. They stay exactly where they are — dimmed, not hidden — so nothing on the page moves when you transmit, and the gauges remain in the same place for a screen reader and for voice control. The S-meter is unaffected, and so is **Vd**: the radio reports the PA supply voltage on receive as well as transmit, so that gauge stays at full strength throughout.

The meter scales are calibrated to show meaningful units rather than raw CI-V values. See [Calibrate the meters](../how-to/calibrate-meters.md) (Meter Calibration) if you want to adjust the calibration for your radio.

**S-meter history strip.** A small 30-second strip-chart sits to the left of the S-meter gauge in the top meter row. It is shown by default; click the **S-hist** button in the top toolbar to hide it, and again to bring it back. The choice is remembered between sessions, so if you have previously turned the strip off it stays off. The strip shows three things at once:

- **Green line** — the actual S-meter trace over the last 30 seconds. Lets you see QSB fading patterns and brief interference spikes that the analog needle barely registered.
- **Yellow dashed line** — the peak hold for the window, useful for noting a station's actual peak signal during an over without staring at the needle.
- **Red dashed line** — the noise-floor reference (the 10th-percentile reading in the window). When the line jumps up suddenly, a noise source has switched on — often a useful diagnostic when QRM appears.

The vertical axis is calibrated in S-units (S1, S5, S9, S9+30, S9+60) using the same calibration table as the analog gauge. The horizontal axis runs from **-30s** on the left to **now** on the right. The strip is purely a visual aid — none of the information is sent to the radio.

## Power, Mic Gain and Speech Processor

**Power slider** — Sets the IC-7300's transmit power. The IC-7300 puts out up to 100 W (up to 25 W in AM). The slider drives the radio's RF Power setting; the current value is shown to the right of the slider.

The radio is the source of truth for RF Power, and **IWC follows it continuously**. The Power setting is read from the radio (CI-V `14 0A`) about once a second, so turning the radio's own **RF POWER** knob moves the slider and the label in IWC within a second or so — you do not have to touch anything in the app, and a page you left open does not go stale. Opening IWC on a second computer or another browser tab shows the radio's real setting straight away rather than the last value that computer happened to send.

The slider will not move under your hand: while you are actually dragging it, updates from the radio are held back until you let go.

> **Before v1.0.5 this was not true.** IWC only read the Power setting back immediately after *it* had set it, so a change made on the radio's front panel never reached the app — the slider stayed where the app had last put it, and could disagree with the radio indefinitely. If you are on an earlier version, the value shown is what IWC last sent, not necessarily what the radio is set to.

The slider snaps to 5 W steps for ease of dragging, but the numerical label shows the radio's **exact** value. If the radio is set to an odd value like 73 W or 91 W via the front-panel knob, the label reads `73 W` or `91 W` even though the slider visually sits at the nearest 5 W mark. Moving the slider yourself sends the chosen 5 W step to the radio, overwriting the odd value.

**MIC Gain / Data Out Gain slider** — Sets the microphone gain (0–100). When the radio is in a data mode (DATA-U, DATA-L, PSK, RTTY, or DATA-FM), the label changes to **Data Out Gain** automatically.

**PROC button** — Toggles the speech processor on and off. The button is amber when the processor is active and grey when off. The speech processor increases the average power of your transmitted audio, which can improve readability at the other end — particularly useful for SSB DX and pile-ups.

**PROC Level slider** — Sets the speech processor compression level (0–100). A typical starting point is around 50. Higher values increase average power further but can make the audio sound over-processed and harder to copy. Monitor the compression meter while speaking and aim for 6–10 dB of compression. Both the PROC on/off state and the level are saved and restored when the app restarts.

## VFO Panels

There are two VFO panels side by side:

- **VFO A** (blue border) — the operating VFO.
- **VFO B** (green border) — the second VFO. The IC-7300 has **one physical receiver**, so VFO B is a frequency / mode slot through which that single receiver is steered; it is not a second, independently-listening receiver.

**Greying behaviour.** Because there is only one receiver, only the VFO the radio is currently operating on can be edited:

- **Normal mode** (split off): the **active** VFO panel is fully usable; the **inactive** VFO's card body is greyed. Mode, IF Width, Notch, and the rest still display their stored values for reference, but cannot be edited — those values only take effect when you make that VFO active via the **A↔B** button. The card header stays normal colour.
- **Split mode**: the **receive** VFO is fully usable; the **transmit** VFO's card body is greyed — opposite of normal mode for which panel is inactive. The TX panel's **frequency field is still editable** so you can set the TX frequency from IWC without un-splitting first — click a digit and scroll the mouse wheel, or use the keyboard icon next to MHz to type one in. Everything else in that card body stays read-only. The card header stays normal, so the TX button and SPLIT badge on the transmit panel remain full-colour and clearly active.

**S-meter location — not in the VFO panels.** The S-meter and its 30-second history strip live in the **top meter row** (just below the toolbar), not inside the VFO A / VFO B panels. There is a single S-meter, since the IC-7300 has one physical receiver.

**Antenna selector.** The IC-7300 has a single antenna connector, so no antenna selector is shown.

Both panels have identical controls — changing a control on the active (fully usable) panel writes to the radio immediately; changing a control on the inactive panel's greyed body does nothing (apart from the TX frequency in split, as noted).

**VFO-B toggle** — the **VFO-B** button in the toolbar shows or hides the VFO B panel. The last state is remembered across sessions.

**A↔B Swap** — the **A↔B** button in the toolbar swaps the frequencies and modes between VFO A and VFO B in one click.

**B→A Copy** — the **B→A** button copies VFO B's frequency and mode into VFO A. **VFO B is left unchanged.** This is the right control to use when you want to transmit on VFO B's settings without enabling split — after the copy, VFO A holds the same frequency and mode as VFO B and the radio transmits normally on VFO A. Different from swap (which exchanges both VFOs), and different from split (which leaves the VFOs alone but uses VFO B as the TX frequency only while in RX/TX mode).

**A→B Copy** — the **A→B** button is the mirror operation: copies VFO A's frequency and mode into VFO B with VFO A left unchanged. Useful for seeding VFO B from your current operating frequency before nudging one of the two (e.g. to set up split manually).

**Split** — enables split operation: VFO A is the receive frequency, VFO B is the transmit frequency. The button turns red and shows **Split ON** when active. Pressing it again turns split off. **No frequencies are changed** — whatever VFO B is currently set to becomes the TX frequency. Use this button whenever you want to transmit on a different frequency from your receive frequency, including cross-band split (e.g. listening on 20m, transmitting on 6m) or any arbitrary TX offset.

**+5k (Quick Split)** — a DX pile-up convenience button. It always sets VFO B to **VFO A + 5 kHz** and enables split in one click. Use this when a DX station says "listening 5 up". It is not a general-purpose split button — it will overwrite whatever VFO B was set to. For any split scenario other than +5 kHz, set VFO B to the desired TX frequency first and then press **Split**.

> **Example — cross-band split (6m TX, 20m RX):**
> 1. Tune VFO A to your 20m listening frequency
> 2. Tune VFO B to your 6m transmit frequency
> 3. Press **Split** — you are now receiving on 20m and transmitting on 6m
> 4. Do **not** press +5k, as that would move VFO B back to 20m + 5 kHz

## Frequency Display and Tuning

The frequency display shows the current VFO frequency in MHz to 1 Hz resolution (e.g., **14.074.000**).

**Digit tuning with the mouse wheel:**

1. Click on any digit in the frequency display. The selected digit is highlighted.
2. Roll the mouse wheel up to increase that digit, or down to decrease it.
3. Carry-over is automatic — for example, scrolling 9 → 0 on the kHz digit also increments the 10 kHz digit.
4. The new frequency is sent to the radio approximately 200 ms after you stop scrolling.
5. Click anywhere outside the frequency display to deselect.

**Clicking a digit also sets the spectrum wheel step.** Whichever digit you select becomes the step the mouse wheel uses over that VFO's spectrum panel — click the 10 Hz digit and the spectrum tunes in 10 Hz. The step is latched when you click, so it survives deselecting. See [Spectrum Display](spectrum.md#spectrum-display) for the other three ways to set it.

**On a tablet or phone**, tap a digit to select it, then use the **▲** and **▼** buttons that appear below the display to adjust it.

---

**On-screen frequency keyboard:**

A numeric entry button (**⑁**) appears to the right of the **MHz** label on each VFO panel. Click or tap it to open a floating on-screen number pad for typing in a frequency directly.

The keyboard pre-fills with the current VFO frequency when it opens. The display shows the frequency as **XX.YYYYYY MHz** with the current digit position highlighted in blue.

You can enter digits by clicking the on-screen buttons **or by typing on your physical keyboard** — whichever is more convenient.

| Key | Action |
|-----|--------|
| **0–9** | Enter a digit at the cursor position and advance the cursor one place to the right |
| **◀ / ▶** | Move the cursor left or right without changing any digit |
| **⌫** | Zero the digit at the cursor and move the cursor left |
| **CLR** | Reset all digits to zero |
| **↵ Enter** | Validate and send the frequency to the radio, then close the keyboard |
| **✕** (title bar) | Close the keyboard without changing the frequency |
| **Esc** | Close the keyboard without changing the frequency |

The same actions are available from the physical keyboard: digit keys type digits; **← →** move the cursor; **Backspace** zeros the current digit; **Delete** clears all digits; **Enter** sends the frequency; **Esc** closes the keyboard.

If you enter a frequency outside the radio's range (0.030–75.000 MHz) an error message appears and the frequency is not sent.

**Moving and resizing the keyboard:** Drag the title bar to move the keyboard anywhere on screen (touch drag is also supported on tablets). Drag the bottom-right corner to resize it. The position and size are saved automatically and restored the next time you open the keyboard.

All keys have accessible labels for screen readers.

## Pop-out windows

A panel on the main page can be dragged around and resized, but it can't leave the browser window it's in. To put one on a second monitor, open it in a window of its own. At the moment the **CW Reader** ([CW Reader](cw-reader.md)), **CW Send** ([CW Send](cw-send.md)), the **RTTY** panel ([RTTY tuner and reader](rtty.md)), **Twin PBT** ([Receiver Controls](receive-transmit.md#receiver-controls)), **Remote Audio** ([Set up Remote Audio](../how-to/remote-audio.md)) and the **DX Spots** list ([DX Spots List](dx-spots.md#dx-spots-list)) can do this.

- **To pop a panel out**, press the **↗** button in its title bar. The panel closes in the main page and opens in its own window. Its button on the main page changes to show that it's popped out, for example **CW Read (pop-out)**, and pressing that button brings the window to the front instead of opening a second copy.
- **To put it back**, press **Reattach** in the pop-out window. The window closes and the panel opens in the main page again. Closing the window with **×** also works, but leaves the panel closed.
- **Size and position are remembered.** The next time you pop the panel out, IWC asks the browser for the same size and place. The first time, the CW Reader opens at a quarter of the screen (half its width by half its height), so its edges are easy to grab and drag to the size you want.
- **Reattach keeps the size you chose.** Size the **CW Reader**, **CW Send** or the **RTTY Tuner** window how you like it and press **Reattach**: the panel comes back into the main page at that size, rather than snapping back to the size it had before. If the window was larger than the browser window it is coming home to, it is brought down to fit. **Twin PBT** and the **DX Spots** list are not resized this way — they return at their usual size.
- **Second monitor.** The first time, the window opens on the same monitor as the main page, so drag it across. Chrome and Edge only let a page put a window on a *different* monitor if you give it permission to place windows, so on a computer with more than one monitor the pop-out window shows a bar asking for it. Press **Allow**, then **Allow** again when the browser asks, and the window should reopen on the monitor you left it on. Press **Not now** and the bar doesn't come back; the window then reopens on the main page's monitor and you drag it across each time. Firefox doesn't ask, and places the window itself.
- **It goes behind the main page.** On the same monitor, clicking or scrolling the main page brings the main page to the front and covers the pop-out window, as with any two windows. A browser can't keep a window on top, so the pop-out is at its best on a second monitor. Press the panel's button on the main page, for example **CW Read (pop-out)**, to bring it back to the front, or use **Alt+Tab**.
- **A blocked pop-up.** If your browser blocks the window, IWC says so. Allow pop-ups for IWC's address (usually `http://localhost:8080`) and press **↗** again.
- **Reloading the main page** while a panel is popped out is fine. The main page still knows the window is open.
- **A pop-out keeps IWC running.** IWC shuts down about 30 seconds after the last browser page closes (unless you have told it not to, [Web Server Settings](settings.md#web-server-settings)). A pop-out window counts as a page, so closing the main tab and keeping only, say, the CW Reader window open on a second monitor does not shut the app down underneath it.
- **Pop-out windows belong to this computer.** A tablet or a second PC using IWC at the same time keeps its own panels and doesn't see your pop-out.

## Experimental UI

**Experimental** under **Views** in the top bar ([Top Bar](#top-bar)) opens a second way of working the radio, at `http://localhost:8080/flexui`. Its dockable workspace was designed by Fabio Valente (CS7CDC) for Yaesu Web Control, and IWC uses the same one. The Classic page described in the rest of [Classic page](#) is unchanged; **Classic** under **Views** in the Experimental UI's top bar takes you back, and both can be open in different tabs at once. The other pages are under **Menu**, each opening in a new tab.

![The Experimental UI with numbered callouts: the toolbar along the top and the panels below it](../pictures/Callouts_Experimental.png)

1. **Views** and **Menu**: the other views, the other pages and the manual.
2. Buttons that start WSJT-X, Log4OM, JTAlert and GridTracker.
3. Memories and the S-meter history.
4. **Panels**: show or hide each panel.
5. Layouts: the name of the one in use, **Save current as…** and **Manage layouts…**.
6. Size of the text and controls.
7. **Reset** layout.
8. Connection to the radio and radio power.
9. Levels: POWER, MIC, PROC and MONI.
10. VFO Actions: swap, copy, split and +5k.
11. Buttons: ATU, Tune, VOX and the keys that open the CW, RTTY, DX Spots, Voice and other windows.
12. Clarifier.
13. Linear Meters: power, SWR, compression, ALC, current and voltage.
14. Meters: the round gauges, in a tab beside Linear Meters.
15. Spectrum: click to tune.
16. VFO A: frequency, gains, band, mode, filters and receive settings.
17. VFO B, the same again.
18. Panel buttons: pop the panel out into a window of its own, or fill the page with it.

The Experimental UI has a dark look, also Fabio's. Its controls are the Classic page's own controls, rearranged: every button, slider and readout behaves exactly as it does on the Classic page; only where it sits and how it looks are different. Underneath the toolbar strip it has these panels:

- **The toolbar strip** runs across the top, under the menu bar, and is not a panel. It holds the UTC clock, **Mem**, **S-hist**, the logger buttons and **Connect** / **POWER**. The dock's own controls are in front of Connect: **Panels**, the layouts menu, the UI size and **Reset**.
- **Levels** — **POWER**, **MIC**, **PROC** and **MONI** keys. Each one shows its current setting and follows the radio.
- **VFO Actions** — **A↔B**, **B→A**, **A→B**, **Split** and **+5k**.
- **Buttons** — **ATU**, **Tune**, **FM Rep** and **VOX**, plus the keys that open the CW, CW Reader, CW Send, RTTY, DX Spots, DX Watch and Voice panels. ATU works as it does on Classic: tap it to switch the tuner in or out, and hold it to start a tune.
- **Clarifier** — the same as on the Classic page.
- **Linear Meters** — PWR, SWR, COMP, ALC, IDD and VDD as bars in a narrow column beside the Spectrum. Each bar reads the same as the dial meter on the **Meters** tab behind it. The IC-7300 doesn't report temperature over CI-V, so there is no TEMP bar.
- **Spectrum** — the radio's band scope, as on the Classic page.
- **VFO A** and **VFO B** — one card per VFO, in three columns:
    - Tuning: frequency, a bar S-meter, RF and AF gain, band, mode and Save to Mem.
    - Filter: IF width, filter slot, IF shape, APF, Twin PBT and RX Tone.
    - Keys: the voice mic button, AGC, preamp, ATT, NR, NB and notch.

  The IC-7300 has one receiver, so only the VFO you are listening on shows a reading. The other S-meter shows S0, greyed out. Showing and hiding VFO B is done with its tab, so the Classic VFO-B key is hidden here.

- **Arranging panels.** Drag a panel by its tab to move it. Drop it on the edge of another panel to dock it beside it, or in the middle to put the two together as tabs. Drag the dividers between panels to resize them.
- **Popping a panel out.** The pop-out button at the right of a panel's tab bar moves the panel into a window of its own, which you can put on another screen. It keeps working there, meters and scope included. Close the window to bring the panel back into the main page.
- **Showing and hiding panels.** The **Panels** menu shows or hides each one, so a panel you have closed can be brought back. A hidden panel keeps up with the radio, so it is current the moment you show it again.
- **UI size.** The size box (X-Small to Large) changes the size of the text and controls without moving the panels.
- **Layouts.** The layouts menu, which shows the name of the layout in use, holds named arrangements. **Save current as…** saves what is on screen under a name, and **Manage layouts…** renames or deletes them. Layouts are saved in IWC itself (`flex-layouts.json`, in the same folder as your settings), not in the browser, so another browser or PC using the same IWC sees the same list. Once a named layout is chosen, changes to it are saved as you make them. **Default** is the built-in arrangement and is never overwritten: changes made to it are kept by this browser only, until you save them under a name.
- **Reset** puts the panels back where the Default arrangement has them.
- **Coming from v1.5.0.** If you rearranged **Default** in v1.5.0, those changes are set back the first time you open this version, because the old **Toolbar** panel has gone. Your named layouts are still in the layouts menu, but they were saved before the new panels existed. Add the new panels from the **Panels** menu, or press **Reset** and save the new arrangement under a name.

It is called experimental because it is new. If something works on the Classic page and not here, please report it and say which page you were on.
