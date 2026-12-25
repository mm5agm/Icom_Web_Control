# Receive and transmit controls

## Receiver Controls

Each VFO panel has a row of dropdowns for the main receiver settings. All are two-way — if you change a setting on the radio's front panel, the dropdown updates automatically.

**Mode** — Select the operating mode. The IC-7300 modes are:
LSB, USB, CW-U, CW-L, FM, AM, RTTY-L, RTTY-U, DATA-L, DATA-U, DATA-FM

(DATA-L / DATA-U are the radio's data-mode variants of LSB / USB, used for FT8, FT4, PSK and similar via USB audio.)

**Antenna** — The IC-7300 has a single antenna connector, so there is no antenna selector to show. On radios with more than one antenna jack the selector would appear here.

**Control column** (the grid of controls to the right). Each is a set of segmented buttons or a slider, and all are two-way — they update when you change the corresponding setting on the radio:

| Control | Options |
|---------|---------|
| AGC | FAST, MID, SLOW |
| Preamp | OFF, P.AMP1, P.AMP2 |
| ATT | OFF, 20 dB |
| NR | OFF, ON |
| NR Lvl | Slider 0–15 (noise-reduction depth; matches the radio's own scale) |
| NB | OFF, ON |
| NB Level | Slider 0–100% (noise-blanker depth) |
| Notch | OFF, AN (auto notch), MN (manual notch) |
| MN Width | WIDE, MID, NAR — width of the manual notch (relevant when Notch is set to MN) |
| Notch Pos | Slider 0–255 — manual-notch position (0 = low, 128 = centre, 255 = high; relevant when Notch is set to MN) |
| RF Gain | Slider 0–255. At 255 (maximum) sensitivity is highest; reducing RF Gain helps when a strong nearby signal is overloading the front end. |
| Squelch | Slider 0–255, in every mode. 0 = squelch fully open (hear everything); higher values cut off weaker signals. The radio has one squelch setting, so both VFOs show the same value. If the radio goes quiet, check this first. |

All of these settings are read from the radio when the app connects.

The IF filter controls (**IF Shape**, the **FIL1 / FIL2 / FIL3** slot selector, and **IF Width**) also sit in this control grid — they are described in [IF Width, IF Shape, Filter Slot, and AF Gain](#if-width-if-shape-filter-slot-and-af-gain).

**Twin PBT** — The first of the two buttons at the end of the VFO panel's button row opens the **Twin PBT** (Digital Passband Tuning) dialog. This is the radio's `TWIN PBT CLR` pair of knobs, brought out as two sliders.

PBT works on the **IF** passband, not the audio, and it is the strongest interference tool the radio has. Each slider shifts one edge of the passband — **PBT1** the inner, **PBT2** the outer — and the label beside it reads **Centre** at no shift, or a signed offset either side.

Two ways to use it, both worth knowing:

- **Shift the two sliders in *opposite* directions** and the passbands overlap less, so the filter narrows. This is how you squeeze an interfering signal out of one side without retuning.
- **Set both sliders to the *same* value** and the passband keeps its width but moves bodily. That is an **IF Shift**, and it is how you slide a whole crowded passband off an adjacent carrier.

**Clear PBT** returns both to centre — the same as holding the radio's `TWIN PBT CLR` knob for a second.

Things the radio does that the dialog cannot show you:

- **PBT applies to SSB, CW, RTTY and AM only.** FM has no adjustable IF passband, so the sliders will do nothing there.
- **The radio memorises PBT per band**, so a setting you leave on 40 m is still there when you come back to it.
- **Changing IF Width resets both PBT shifts to centre.** That is the radio's behaviour, not the app's. If the dialog happens to be open when you change the width, close and reopen it to see the reset — it reads the radio when it opens.
- On the radio's own display, a dot **·** appears on the passband indicator whenever PBT is shifting the width.
- **The spectrum's passband shading follows PBT** on the Radio panel, the pop-out spectrum and the RTTY Contest page, for the selected VFO. Turn both knobs the same way and the shading slides; turn them opposite ways and it narrows. It follows the radio's own knobs too, within a couple of seconds. Each knob can move its edge by up to half the filter width, in the radio's own steps, so on a 250 Hz CW filter a small turn may not move it at all.

The sliders are read from the radio when you open the dialog, and again whenever you come back to it - click on the dialog, or switch back to the browser window - rather than polled continuously. So a change made at the radio's knobs shows up as soon as you return to the dialog.

**In a window of its own.** The **↗** button in the dialog's title bar opens Twin PBT in a separate window, which can go on a second monitor ([Pop-out windows](main-panel.md#pop-out-windows)). Each VFO button has its own window, though on the single-receiver IC-7300 both move the same passband. **Reattach** puts it back in the main page.

**RX Tone** — The second button opens the **RX Tone Control** dialog. This is the radio's own *SET > Tone Control > RX* menu group, brought out where you can reach it: the audio filter edges plus the bass and treble shelves. It shapes the **receive audio only** — it does not touch the IF filter, and it has no effect on what you transmit.

Everything in the dialog belongs to the VFO's **current mode**. The radio stores these settings per mode, not per VFO, so the values you see are whatever that mode is set to, and changing them changes them for that mode everywhere. Switch mode with the dialog open and it re-reads for the new mode.

| Control | Range | Notes |
|---------|-------|-------|
| HPF | Through, 100 Hz – 2000 Hz | High-pass: cuts the **low** edge of the receive audio. "Through" = no cut. |
| LPF | 500 Hz – 2400 Hz, Through | Low-pass: cuts the **high** edge. "Through" = no cut. |
| Bass | −5 to +5 | Low-frequency shelf, 0 = flat. |
| Treble | −5 to +5 | High-frequency shelf, 0 = flat. |

**Widest** sets both filter edges to Through. **Flat** returns Bass and Treble to 0.

> **Changing HPF or LPF resets Bass and Treble to 0.** That is the radio's own behaviour, not the app's — it treats the filter edges and the shelves as alternative ways of shaping the same audio. The dialog re-reads and shows the new zeros, so set the filter edges first and the shelves afterwards.

Not every mode has every control, and the dialog greys out what does not apply, with a line of text saying so:

- **SSB, AM, FM** — all four controls.
- **CW and RTTY** — HPF and LPF only. The radio has no Bass or Treble for these modes.
- **DATA modes (DATA-U / DATA-L)** — none of them. The radio disables RX Tone Control entirely in the data modes, so that the audio reaching WSJT-X and friends is unshaped.

A common use: on a crowded SSB band, set HPF to 300 Hz and LPF to 2400 Hz to tighten the audio around speech, then lift Treble a little for intelligibility. On AM, open both edges to Through and the audio widens out again.

## IF Width, IF Shape, Filter Slot, and AF Gain

The IC-7300 gives each mode three selectable IF filter presets — **FIL1**, **FIL2**, **FIL3** — and for each one you choose a **passband width** and a filter **shape**. IWC exposes all three of these directly on the VFO panel, so you can set the filter you want without stepping through the radio's own FIL popup. Every control here is two-way: change it on the radio and the app updates, and vice versa.

**IF Width** — Sets the IF passband width for the currently selected filter slot.

The dropdown is **mode-aware** — it is rebuilt whenever you change mode and shows the actual widths (in Hz / kHz) the IC-7300 supports for that mode:

- **SSB and CW** (LSB, USB, CW-U/-L, and the DATA variants) — 50 Hz to 500 Hz in 50 Hz steps, then 600 Hz up to **3.6 kHz** in 100 Hz steps.
- **RTTY** — 50 Hz to 500 Hz in 50 Hz steps, then 600 Hz up to **2.7 kHz** in 100 Hz steps.
- **AM** — 200 Hz up to **10 kHz** in 200 Hz steps.
- **FM** — the IF Width row is hidden. FM has no adjustable IF width on the IC-7300.

The current width is read back from the radio, so the dropdown always reflects the width the radio is actually on. Pick a value and it is sent immediately. If you pick a width the radio can't land on exactly it snaps to the nearest supported step, and the dropdown updates to show what the radio settled on.

> Changing the width **resets Twin PBT to centre** — the radio does this itself. Set the width first, then the PBT shifts, or you will lose them. See Twin PBT in [Receiver Controls](#receiver-controls).

**Filter slot (FIL1 / FIL2 / FIL3)** — Selects which of the mode's three filter presets is active. Each slot remembers its own width and shape, so you can set, for example, FIL1 wide for rag-chewing, FIL2 medium, and FIL3 narrow for digging a weak signal out of QRM — then switch between them with a single click. Selecting a slot switches the radio to it, and the IF Width dropdown above updates to show that slot's stored width.

**IF Shape (SHARP / SOFT)** — Sets the filter shape for the current slot. **SHARP** gives steeper skirts for maximum adjacent-signal rejection; **SOFT** gives gentler skirts that many operators find easier on the ear for SSB and AM listening.

**AF Gain** — Sets the audio output level (0–255). Drag the slider and release to send the new value to the radio. It sits on the frequency row of each VFO panel.

## Band and Segment Selection

**Band buttons** — Click a band button (160m, 80m, 40m, etc.) to switch the VFO to that band. The radio tunes to the last-used frequency on that band. You can also navigate between band buttons with the keyboard: **Tab** moves focus into the band group, then the **left/right arrow keys** move between bands and activate the selected one immediately.

Available bands depend on your band plan setting:

| Band Plan | Bands |
|-----------|-------|
| IARU Region 1 (Europe, Africa, Middle East) | 160m, 80m, 60m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, **4m** |
| IARU Region 2 (Americas) | 160m, 80m, 60m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m |
| IARU Region 3 (Asia-Pacific) | 160m, 80m, 60m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m |
| Japan (JARL) | 160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m |

Region 1 is the only plan that includes the 4m (70 MHz) band. Japan has no 60m secondary allocation.

**Out of band — the red band button.** The band buttons use the band plan you selected, not a generic worldwide table. If you tune outside every allocation in your own region, no band button lights up normally; instead the button for the band you were **nearest to** turns **red** with bold black text. If voice announcements are on, the band is spoken as **"out of band"**.

This matters most in Region 1, where several allocations are narrower than the worldwide envelope: 80m ends at 3.800 (not 4.000), 40m ends at 7.200 (not 7.300), and 160m starts at 1.810 (not 1.800). Tuning to 3.900 MHz as a Region 1 operator is out of band, and IWC now says so.

The red marker answers "which band were you aiming at" — it is **not** a licence check and it is not permission to transmit. Your own licence conditions are narrower than the IARU allocation in many countries. Check your licence, not this button.

If your national allocation differs from the IARU default, you can edit the band edges yourself without waiting for an IWC release — see [Updating the band plan without an IWC release](spectrum.md#updating-the-band-plan-without-an-iwc-release) in [Spectrum Scope](spectrum.md#spectrum-scope).

**Segment dropdown** — After selecting a band, a dropdown appears above the frequency display showing common operating segments for that band. Select a segment to jump directly to its standard frequency and set the appropriate mode:

| Segment | Example (20m) | Mode set |
|---------|--------------|---------|
| CW | 14.025 MHz | CW-U |
| FT8 | 14.074 MHz | DATA-U |
| SSB | 14.150 MHz | USB |
| RTTY | 14.080 MHz | RTTY-U |

On **2 m** and **70 cm** the segments are CW, FT8, SSB and FM, at your region's calling frequencies: in Region 1 SSB 144.300 / 432.200 and FM 145.500 / 433.500, in Region 2 SSB 144.200 / 432.100 and FM 146.520 / 446.000, in Region 3 (VK as the reference) SSB 144.100 / 432.100 and FM 146.500 / 439.000. Japan has CW and FM (145.00 / 433.00) only for now. If your country uses other spots, edit `bandplan.default.json` in the install folder. *(New in v1.7.0-pre18.)*

The last segment you used on each band is remembered, so when you return to a band the dropdown re-selects your previous segment.

**Auto-sync to current frequency** — the Segment dropdown also follows your actual tuning. When you change frequency by any means (clicking the spectrum, turning the radio's front-panel knob, typing on the on-screen frequency keyboard), the dropdown updates to show the segment that contains your new frequency. If you tune into a gap between segments (e.g. 14.150 — between FT8 at 14.074 and SSB at 14.225 on 20m), the dropdown shows the closest segment at or below your frequency. This keeps the dropdown's display honest — it always tells you where you actually are, not where you last clicked.

**Out of band — OOB.** Segments describe activity centres and have no upper edge of their own, so they stop at the band edge. Tune outside your region's allocation and the dropdown goes **red and reads OOB**, matching the red band button. It is disabled while it says OOB — there is no segment to select, and choosing one cannot retune the radio. Tune back into the band and it returns to the correct segment for wherever you now are.

This is different from **`--`**, which means the band you are on has no segments defined in the band plan (4m outside Region 1, for example). `--` says "no plan for this band"; **OOB** says "you are outside the band".

**Per-band frequency and mode memory** — When you switch away from a band the app saves the frequency and mode you were last using on that band. When you return to the band it takes you back to that spot instead of a fixed default. Settings are saved per-VFO (VFO A and VFO B are independent) and persist between sessions.

**60m — Region 1 and Region 3:** Shows FT8 (5.357 MHz) and USB (5.362 MHz) segments, covering the WRC-15 secondary allocation (5351.5–5366.5 kHz). Access to 60m varies by country within these regions.

**60m — Region 2 (Americas):** Shows the five FCC-designated channels (5.331, 5.347, 5.357, 5.372, 5.404 MHz).

**60m — Japan:** No 60m secondary allocation; the 60m band does not appear for the Japan plan.

## Transmit Controls

**TX button** — Appears on whichever VFO is currently the transmit VFO. Click to start transmitting; click again to return to receive. The button turns red and the label changes to **TX** while transmitting.

**Radio POWER button** — Turns the radio on or off. The button shows green (on) or red (off).

**Connect button** — Manually connects or disconnects the CAT serial link to the radio. The button reflects the actual serial port state when the page loads:

- **Connected** (green) — the serial port is open and the radio is communicating
- **Disconnected** (red) — the serial port is closed or the radio is not responding

The button updates automatically — if the radio is powered off or stops responding, it switches to red/Disconnected within a few seconds without any action needed.

Click the button to toggle the connection. While connecting, it briefly shows "Connecting…". On reconnect the app re-reads all radio settings so the controls reflect the current radio state. Useful if the radio was powered on after the app started, or after a USB cable was unplugged and re-plugged.

**ATU and Tune buttons** — Control the IC-7300's internal automatic antenna tuner (CI-V `1C 01`).

- **ATU** toggles the tuner between **ATU On** (green) and **ATU Off** (grey). On = the tuner network is engaged in the signal path; Off = bypassed.
- **Tune** starts the radio's auto-tune cycle. The ATU button turns red and shows **Tuning…** while the radio searches for a low-SWR match — typically 2-7 seconds — and the Tune button becomes **Stop**. Press **Stop** (or the red ATU button) to end the cycle early; the app then re-reads the tuner from the radio, so whatever state the interrupted cycle left behind is what you see. When the cycle finishes on its own the buttons go back to **ATU On** and **Tune**.
- **Long press the ATU button (≥500 ms)** does the same as the Tune button. This is how the radio's own front-panel TUNER key works, so it is kept for anyone used to it — but it is no longer the only way in. A long press cannot be announced by a screen reader or performed by voice, and for a while the Tune function was advertised in a tooltip alone.

Both are also on voice control: "tuner on", "tuner off", and "tune antenna" to start or stop a cycle — see [Control IWC by voice](../how-to/voice-control.md).

The IC-7300 has a single tuner state (there is no separate per-VFO ATU setting), so the buttons reflect the same state whichever VFO is active.

**Mon button** — Toggles the TX monitor (sidetone) on and off. The button is amber when the monitor is active and grey when off. Click to toggle.

**Mon level slider** — Sets the TX monitor volume (0–100). Controls how much of the transmitted audio you hear in the headphones during TX. Drag and release to apply. Both the on/off state and the level are read from the radio when the app connects.

**TX timeout warning** — If the radio has been transmitting continuously for longer than a configurable threshold (default **120 seconds**), a red banner appears across the top of the page reading *"TX has been ON for more than N seconds — check your microphone, keyer or VOX!"* and a tone beeps every three seconds until the warning is cleared. The warning triggers regardless of how TX was started (app button, hardware PTT, VOX, CAT) and automatically clears the moment the radio returns to receive.

Click **Dismiss** on the banner to silence it without stopping TX (useful for a long deliberate transmission). Click **Change timeout…** to set a different threshold (5–3600 seconds); the new value is remembered between sessions for that browser. The warning exists as a safety net against open mics, stuck PTTs and VOX false-triggers — it doesn't stop the transmission itself.

**VOX button** — Opens the **VOX Settings** panel. The button shows **VOX: On** (green) or **VOX: Off** (grey) based on the current VOX state.

**CW button** — Opens the **CW Keyer** panel. See [CW Keyer Panel](#cw-keyer-panel).

**CW Read** and **CW Send buttons** — sit beside it: the reader that decodes what you hear ([CW Reader](cw-reader.md)) and the box that keys what you type ([CW Send](cw-send.md)).

**Audio button** — Opens the **Remote Audio** panel, to hear the radio in this browser and talk through its microphone. See [Set up Remote Audio](../how-to/remote-audio.md). *New in v1.7.2-pre2.*

**FM Rep button** — Opens the **FM Repeater** panel. See [FM Repeater Panel](#fm-repeater-panel).

All of these panels can be open at the same time and can be dragged anywhere on screen by their title bar.

![VOX, CW Keyer and FM Repeater panels open simultaneously](../pictures/Screen%20popups.png)

**MIC Gain** — Drag the slider to set the microphone gain (0–100). The value is sent to the radio as you release.

**PROC** — Speech processor toggle. Shows **Proc On** (green) or **Proc Off** (grey).

**PROC Level** — Speech processor level slider (0–100).

## VOX Panel

Click the **VOX** button to open the VOX pop-up panel.

| Control | Description |
|---------|-------------|
| VOX toggle | Enables or disables VOX. Shows **VOX: On** (green) or **VOX: Off** (grey) |
| Gain | VOX sensitivity (0–100). Higher values trigger TX more easily |
| Delay | VOX hang time (0–2500 ms). Time TX stays active after audio stops |
| Anti-VOX | Anti-VOX level (0–100). Suppresses the receiver audio from triggering VOX |

![VOX panel showing Gain, Delay and Anti-VOX sliders](../pictures/Vox-Control.png)

Close the panel by clicking the **×** button in its title bar. Drag the title bar to reposition the panel anywhere on screen. Its position is remembered between sessions.

## CW Keyer Panel

Click the **CW** button to open the CW Keyer pop-up panel.

> **Note:** the CW Keyer panel is wired to the IC-7300's CI-V keyer — memory send, speed, pitch, break-in and break-in delay all map to real CI-V commands. It is, however, **untested on air**: I don't operate CW, so this is the one panel in IWC that has never been exercised by someone who would notice it misbehaving. Feedback from CW operators is especially welcome.

| Control | Description |
|---------|-------------|
| Speed | Keyer speed in WPM (6–48) |
| *(no ZIN here)* | The IC-7300 has no CI-V command to zero-beat a signal for you — that is a Yaesu feature, and earlier versions of this manual described it here in error. IWC works the correction out itself instead, from the tone the CW reader is hearing, and offers it as the **ZIN** button in the CW Reader panel (see [ZIN - zero in on the signal](cw-reader.md#zin---zero-in-on-the-signal)). |
| Break-in | **Off** (keyer only), **Semi** (semi break-in), or **Full** (QSK full break-in) |
| Delay | Semi break-in delay (0–2500 ms) — only relevant in Semi mode |
| Ratio | Dot/dash ratio, 1:1:2.8 to 1:1:4.5 (3.0 is textbook Morse). The radio's own **Dot/Dash Ratio** menu setting, read on connect and written when you move it. A longer ratio makes each dash longer, so CW Send waits longer between pieces. Shown on the IC-7300MK2, IC-7300 and IC-9700; the IC-7100 has no CI-V command for it. *New in v1.7.2-pre10.* |
| Pitch | CW sidetone pitch frequency (300–1050 Hz in 10 Hz steps). Also sets the CW receive offset so the radio zero-beats at this tone. Read from the radio on connect. |
| M1–M5 buttons | Sends the corresponding stored CW memory message |
| Stop | Halts a message part way through (CI-V `17 FF`) |

To send text you type rather than a stored message, use the **CW Send** panel ([CW Send](cw-send.md)). Its **Speed** slider is the same setting as this one, and the M1–M5 buttons are unavailable while it is keying a line.

**CW memory messages** are configured on the **Settings** page (see [CW Memory Messages (M1–M5)](settings.md#cw-memory-messages-m1m5)). Each message can be up to 24 characters. Use `{CALL}` as a placeholder — it is sent literally (the radio does not expand it; configure your callsign in the message text directly for CW use).

![CW Keyer panel with Speed, Break-in, Delay, Pitch and M1–M5 memory buttons](../pictures/CW-Keyer.png)

Close the panel by clicking the **×** button in its title bar. Drag the title bar to reposition the panel anywhere on screen. Its position is remembered between sessions.

## FM Repeater Panel

Click the **FM Rep** button to open the FM Repeater pop-up panel. These settings apply when using FM mode.

| Control | Description |
|---------|-------------|
| Shift | **None**, **Positive** (+), **Negative** (−), or **Split** |
| Offset | Repeater offset in kHz. Common values: 600 kHz (2m), 1600 kHz (70cm) |
| CTCSS Mode | **Off**, **Encoder**, **Decoder**, or **Encoder + Decoder** |
| CTCSS Tone | Select the required CTCSS sub-tone from the standard set (67.0 Hz – 254.1 Hz) |
| Apply button | Sends all FM repeater settings to the radio in one operation |

![FM Repeater panel showing Shift, Offset, CTCSS Mode and CTCSS Tone controls](../pictures/FM-Repeater.png)

Close the panel by clicking the **×** button in its title bar. Drag the title bar to reposition the panel anywhere on screen. Its position is remembered between sessions.
