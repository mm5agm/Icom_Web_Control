# Calibrate the meters

The calibration page lets you adjust the scale of each meter gauge to match your radio's actual output. This is useful if the meter readings seem inaccurate.

Access calibration from **Meter Calibration** in the navigation bar.

![The Meter Calibration page: a live gauge and its raw-to-display point table for each meter](../pictures/Calibration.png)

Each meter gets its own column — a live gauge at the top, then the table of calibration points below it. The **Raw:** and **Calibrated:** readings above each table show what the radio is sending right now and what your table turns it into, so you can watch the effect of a change as you make it. The path to the file your work is saved in is shown at the top of the page.

**How calibration works:**

Each meter has a table of calibration points. Each point maps a **raw value** (the number the radio sends) to a **display value** (what is shown on the gauge).

For example, the S-meter might have points like:

- Raw 0 → S0
- Raw 120 → S9
- Raw 200 → S9+20dB

The gauge interpolates between points to produce smooth readings.

> **Important — where each number comes from.** The gauges and value badges on the calibration page (the needle, the **Power Out X.XW** badge, the S-unit label, and so on) are the app's *output*: it produces them by running the raw value through the **current** calibration curve. They are **not** the numbers you record. To make a calibration point you pair two things:
>
> - the **raw value** — read from the **`Raw:`** indicator on the page (the number the radio sends, before any calibration); and
> - the **true value** — read from the **radio's own meter or display** (or an external reference, such as a wattmeter into a dummy load).
>
> Copying the page's own gauge reading back into the table calibrates the app against itself and achieves nothing. Always take the true value from the radio, never from IWC's gauge.

**Editing calibration:**

1. To add a point: click **Add Point**, then enter the raw and display values.
2. To delete a point: click the **×** button next to it.
3. To test: click the **TX** button on the calibration page to transmit a test signal and watch the meters respond in real time.
4. Click **Save Calibration** when finished.
5. Click **Reload From File** to discard unsaved changes.

Calibration is saved to `%APPDATA%\MM5AGM\Icom Web Control\calibration.user.json`.

**Per-model defaults:** IWC ships a default calibration table for each supported radio (`calibration.default.IC-7300.json`, `calibration.default.IC-7300MK2.json`) in the installation folder. On first launch your `calibration.user.json` is created by copying the default for whichever radio you have configured. These defaults are starting points typed by hand, not measurements; if you calibrate your own radio (especially the S-Meter) and would like to help, please share your `calibration.user.json` on [Discussion #3](https://github.com/mm5agm/Icom_Web_Control/discussions/3), or use the **✉ Email calibration to developer** button on the Meter Calibration page. Contributions are folded into the per-model defaults shipped with future releases: every operator's measurements are kept separately and the shipped table is the **median** across all of them, so one unusual radio cannot drag the default off, and the more people who send theirs in the better the starting point gets for everybody.

> **Changing radio model later:** if you switch to a different radio in Settings, your existing calibration is **not** automatically reset to the new model's defaults — your custom values stay in place. If you want a fresh start tuned for the new radio, open the **Meter Calibration** page and click the **Reset to Defaults** button. It rebuilds your calibration from the shipped defaults for whichever radio you currently have configured.

## Calibrating the S-Meter (receive)

The shipped default is a starting point. Your individual radio may differ by 1–3 S-units. Here is how to calibrate it against your own rig without needing test equipment.

**Before you start — three things to check:**

1. **The RF/SQL control must be acting as RF Gain — not Squelch.** The IC-7300's [RF/SQL] control can be configured to act as RF Gain, Squelch, or an auto blend of the two. The S-meter responds to **RF Gain** (which actually attenuates the received signal); it does NOT respond to squelch (which only changes the audio-gating threshold). **If you try to calibrate while the control is acting as squelch, IWC's reading will not track the rig's display and the calibration will be wrong.**

    Set it via **MENU → SET → Function → RF/SQL Control → "RF"** so the control is RF Gain in all modes.

2. **Use the RF GAIN control.** The IC-7300's [AF·RF/SQL] is a single concentric knob — the outer ring is AF (audio level) and the inner ring is RF/SQL. Turn the **inner RF/SQL ring** to vary RF Gain while calibrating; leave the outer AF ring alone.

3. **Provide a steady signal.** Easiest: connect a **dummy load** to the antenna socket — the receiver picks up internal background noise which is stable and predictable. Alternatively, tune to a strong stable broadcast station or beacon.

**The procedure:**

1. Open the **Meter Calibration** page on IWC. Watch the **Raw** indicator above the S-Meter row — it updates live.
2. Turn the RF GAIN (inner RF/SQL ring) **fully clockwise** — maximum RF gain. The rig's S-meter will read its highest value with this signal source. Note the IWC Raw value and the S-unit the rig is showing. Click **Edit** on the matching row in the calibration table (or **Add Point** if no row matches) and enter the raw value alongside the S-unit the rig displays.
3. **Slowly turn the control anti-clockwise.** Both the rig's S-meter AND IWC's Raw value will drop together — that's RF Gain actually attenuating the signal in the RF/IF stages, not just changing what's shown.
4. When the rig's S-meter reaches each labelled S-unit boundary (S9 → S7 → S5 → S3 → S1 → S0), pause and update the corresponding row in the calibration table with the IWC Raw value at that point.
5. Repeat down to S0 (or as far as the control will go).
6. Click **Save Calibration**.
7. **Look at the gauge.** The needle should now move to the correct S-unit position as you adjust the signal. Walk the control through one more time to verify IWC tracks the rig at each S-unit.
8. After you're finished, return the control to fully clockwise (max RF gain) for normal listening.

**Sharing your data.** If your calibration result is meaningfully different from the shipped default, please copy your `calibration.user.json` to [Discussion #3](https://github.com/mm5agm/Icom_Web_Control/discussions/3). Multiple submissions per model are averaged into improved shipped defaults in future releases.

## Calibrating the Power meter (transmit)

The power meter on IWC reads the radio's transmitted RF power. To calibrate it, you transmit at known power levels and record the raw values IWC sees.

![The Power panel on the Meter Calibration page. The live Raw indicator (ringed) is the whole number you read while transmitting; the Raw Value column below it is where you type that number, with the known watts going in the Radio Value column alongside.](../pictures/Calibration-Power-Annotated.png)

**Before you start:**

- Have a **dummy load** connected — not an antenna, since you'll be transmitting briefly at various power levels.
- Decide the band and mode you want to calibrate on — CW gives the cleanest carrier for short test transmits; SSB into a dummy load with mic gain low also works.

**The procedure:**

1. Open the **Meter Calibration** page on IWC. The Power row's **Raw** indicator (just above the Raw Value column) updates only during transmit, and is always a **whole number**.
2. Set the radio's RF Power to a low value (e.g. 5 W) via the radio's RF POWER control or IWC's slider.
3. Press the PTT or use IWC's TX button briefly — long enough for the meter to stabilise (about a second).
4. Note the whole-number **Raw** value IWC shows. Release PTT. In the calibration table, type that number into the **Raw Value** box and the known power into the **Radio Value** box (for example `Raw Value = 83`, `Radio Value = 25`).
5. Increase RF Power to the next test point (e.g. 10 W → 25 W → 50 W → 100 W for the IC-7300).
6. Repeat brief transmits at each level and record the raw values.
7. Click **Save Calibration**.

> **Get the two columns the right way round.** The **Raw Value** is the whole number IWC reports; the **Radio Value** is the watts you set on the rig. Don't put watts in the Raw box.
>
> **Every higher power must give a higher Raw.** More output always drives the meter reading up, so your raw numbers must *increase* with the power. If 25 W ever shows a *lower* raw than 10 W, two readings have got crossed — redo that pair. This is the single most common power-calibration mistake, and it makes the gauge read backwards.

For a quick sanity check after saving: transmit at a known power and watch IWC's power gauge — the needle should sit on the correct watts label.

## Other meters

The same general approach applies to the other meters (SWR, ALC, Compression, Id, Vd), but the techniques differ:

- **SWR**: vary the antenna mismatch in known steps (a known-load or a controllable mismatch box).
- **ALC**: speak into the mic and adjust MIC GAIN to walk the ALC reading through known points.
- **Compression**: enable the Speech Processor and walk the COMP level.
- **Id / Vd**: PA drain current and supply voltage vary with RF power output and band — calibrate alongside Power.

These are lower-priority for most users than the S-Meter and Power calibrations. (The IC-7300 has no PA temperature meter over CI-V, so there is nothing to calibrate there.)
