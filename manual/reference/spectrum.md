# Spectrum display

## Spectrum Display

*The IC-7100 sends no band scope over CI-V, so on that radio the spectrum and waterfall stay empty ([I have an IC-7100: what works, and what should I avoid?](radios.md#i-have-an-ic-7100-what-works-and-what-should-i-avoid)).*

The spectrum comes from the **IC-7300's own built-in band scope**, streamed to the app over CI-V — there is no external SDR and nothing extra to plug in. It shows a real-time spectrum and scrolling waterfall of the band around the current VFO A frequency, and appears automatically once the radio is connected.

![The spectrum panel: span buttons, Hold and status badges along the header, the Range / Speed / Bright / Step bar below it, then the spectrum trace with DX spots, band-plan markers and guard rails, and the waterfall underneath](../pictures/Spectrum_Scope.png)

**Scope switch** — a small **Scope** switch sits above the panel. Turning it off tells the radio to stop producing scope data altogether (CI-V `27 11`) and the trace goes quiet; turning it back on resumes it. It is there for three reasons: to give the screen space back to the rest of the control panel, to stop the display when you don't want it, and as the quick A/B test if you ever suspect the scope stream itself is adding noise to your receive audio — switch it off, listen, switch it back on.

**Switching the scope off collapses the panel**, so the spectrum, waterfall, span buttons and the Range / Speed / Bright / Step bar all fold away and everything below them moves up. The switch itself stays put on its own row, with the reminder *"Spectrum hidden — switch Scope on to show it"* beside it, so the way back is always on screen. Your choice is remembered between sessions.

If the scope stops streaming for any other reason — it is off at the radio, or no sweep has arrived yet — the panel stays on screen and says what is happening instead ("Band scope is off — switch it on above the panel", or "Waiting for the radio's band scope…"). Only the switch collapses the panel; nothing the radio does can take the way of switching it back on off the screen.

**Span buttons** — eight buttons in the panel header set the visible bandwidth, from **±2.5k** (narrowest — a single QSO fills the screen) through **±5k**, **±10k**, **±25k**, **±50k**, **±100k**, **±250k** to **±500k** (widest — a 1 MHz-wide view). The figure is the *half*-width either side of centre, matching the way the IC-7300 labels its own scope, so **±500k** shows a megahertz across the screen. Clicking one sets the radio's scope span, so the radio's front panel changes too; equally, changing the span on the radio lights the matching button in IWC, because the active button is re-synced from every incoming sweep.

**Click to tune** — Click anywhere on the spectrum **or the waterfall** to tune VFO A to that frequency. A click on a signal trail in the waterfall QSYs to the frequency of that column, which is the natural way to chase an interesting signal you can see slowly drifting down the screen. **The mode also changes automatically** to match the segment of the band you clicked into — CW below the digital sub-band, DATA-U around the FT8/FT4/RTTY watering holes, USB/LSB in the phone segment, FM at the top of 10m and on 2m/4m. If you click somewhere outside the recognised amateur bands the mode is left as-is. **You can turn the automatic mode change off** in **Settings → [Radio Connection](settings.md#radio-connection)** (*Change mode automatically when tuning from the band plan*) — see the note below.

> **When the automatic mode change gets in the way.** The band plan is where most people
> operate, not where everyone operates, and on a contest weekend it is not where anyone
> operates. RTTY runs well above 14.100; 40m SSB is used around 7.050. In both cases the
> mode you want is not the mode the band plan gives, so every click puts the radio back
> where you did not want it.
>
> **RTTY has no segment of its own in the band plan at all**, so it gets the worst of it:
> 17m RTTY sits squarely inside the FT8/data segment, and a click there answers with
> **DATA-U** and takes you straight out of RTTY.
>
> This is worth more than the annoyance it looks like. **MENU → SET → Connectors → MOD Input**
> names the transmit audio source separately either side of the Data switch — **DATA OFF MOD**
> (SSB, AM and FM; default **MIC, USB**) and **DATA MOD** (the data modes; default **USB**).
> At the factory settings both admit USB audio, but setting DATA OFF MOD to **MIC** only is
> the usual cure for Windows sounds going out on SSB, and with that set a mode change you
> did not ask for quietly cuts your data software out of the transmit path. Receive audio is
> produced in every mode, so you will not notice until you transmit and nothing goes out.
>
> Switch off **Follow the band plan** in [Quick settings](settings.md#quick-settings), or
> untick **Change mode automatically when tuning from the band plan** in
> **Settings → [Radio Connection](settings.md#radio-connection)** and IWC leaves the mode entirely to you. Clicking the spectrum and
> clicking a DX spot row then tune only. Picking a named segment — CW, FT8, SSB, RTTY —
> from a VFO’s band dropdown still sets that segment’s mode either way, because that is a
> choice you made rather than a guess from a frequency.

**Mouse wheel to tune** — Scroll the mouse wheel over the spectrum to tune that panel's VFO up or down by one **tuning step**. The step starts at 1 kHz and is remembered per VFO across browser reloads. Four things set it, and they all set the same thing:

- **The Step box** on the spectrum's control bar, beside Bright — anything from 1 Hz to 1 MHz.
- **Right-click on the spectrum** for the same list as a pop-up menu, with the current step ticked. Escape or a click elsewhere closes it, and the arrow keys, Home and End move through it.
- **Click a digit in the frequency display** — the digit you pick becomes the wheel step, so clicking the 100 Hz digit gives you a 100 Hz wheel. This is usually the quickest route, because you are already pointing at the digit you want to work in.
- **The Voice Nudge Step Size** for that VFO, from its dropdown or by voice. The wheel and the voice nudge share one step per VFO, so changing either moves the other.

Every change is announced to screen readers. 1 Hz is offered everywhere, including the voice nudge — 1 kHz is far too coarse for chasing RTTY, and no use at all for zero-beating CW. The feature came from Yaesu Web Control, where Bruce VK2RT [asked for it](https://github.com/mm5agm/Yaesu_Web_Control/discussions/168).

**A 1 Hz step works, but the radio's own display will not show it.** The IC-7300's front panel normally reads seven digits, down to 10 Hz, so a 1 Hz step moves IWC's frequency display and leaves the radio's looking untouched. The radio has taken the command — IWC reads the frequency back from the rig rather than assuming it, so the eighth digit on screen is the VFO's real setting. To see that digit on the radio too, **touch the Hz digits on the radio's screen and hold for one second** to turn on its **1 Hz step Fine Tuning function**; hold them again to turn it back off. On the **original IC-7300** that function is offered in SSB, CW and RTTY only; the **MkII** sets no such restriction.

**Look** — beside Bright. **Sharp** (the default) draws the spectrum the way the audio waterfall does: a thin line with no smoothing and no shading, and a black, blue, yellow, red and white waterfall whose colours cover the same levels as the trace, so a signal's colour matches its height. **Classic** is the smoothed trace with a shaded area under it. **When to use Classic:** Sharp shows each signal crisply, and strong and medium signals stand out far more. Classic smooths the noise and keeps it nearly black, so the very faintest traces stand out a little better there. If you're hunting a weak DX station that could be in the noise, try Classic. Its smoothed trace is also calmer for watching SSB. Set per VFO and remembered by the browser.

**Frequency crosshair** — Move the mouse over the spectrum to see the exact RF frequency at the cursor position displayed above the waterfall.

**Panel height** — the whole spectrum panel can be made taller. There are two ways, and they set the same thing:

- **The Height box** on the control bar, after Step — **50%**, **75%**, **100%**, **150%**, **200%** or **300%**, where 100% is the normal height (280 pixels). This is the one to use if you just want it bigger without fiddling, and it is always on screen however tall the panel has become.
- **The grip along the bottom of the panel** — a full-width strip with a dotted marker in the middle. Drag it down for more, up for less. Anything between 40 and 1000 pixels is allowed, so you are not limited to the six presets — when you drag to a size that is not one of them the Height box shows that size as a percentage, such as **137%**. **Double-click the grip** to go straight back to the default height.
- **At the short end the frequency scale drops out.** Below about 80 pixels there is no room for both the labels and the trace, so the labels go and the trace keeps the space — which is the point of a short panel. The Height box does not go that low; dragging the grip does, and at the 40-pixel floor the whole card is about 135 pixels tall, most of which is the title bar and the control bar above the trace.

  The grip also takes the keyboard. Tab to it (or click it once) and use **up and down arrows** to change the height 10 pixels at a time, **Shift** with them for 50, **Page Up / Page Down** for 100, and **Home** / **End** for the smallest and largest sizes. It works with a finger on a tablet too.

The height is remembered per VFO across browser reloads, and A and B are independent, so you can run a tall VFO A and a short VFO B if that suits how you operate. The split between the trace and the waterfall (below) is kept as a proportion, so both grow together when you make the panel taller. It came over from Yaesu Web Control, where Bruce VK2RT asked for it.

> A very tall panel is more work for your browser to draw, because the waterfall has to be redrawn in full on every frame and there is simply more of it. On a desktop PC you will not notice. On a Raspberry Pi, or any low-powered machine, come down a size or two if the waterfall starts to stutter.

**Resize spectrum vs waterfall** — Hover the horizontal boundary between the spectrum trace (top) and the waterfall (bottom); the cursor becomes a vertical-resize arrow. Drag up to give the spectrum more vertical room — useful when you're hunting weak signals close to the noise floor. Drag down to give the waterfall more history. The ratio is remembered per VFO across browser reloads, so the next time you open IWC the panel is back the way you left it. Two short grey grip-bars at the centre of the boundary mark the handle; they turn cyan while you're dragging.

**Centre / Fixed** — The button beside **Hold** shows which scope mode the radio is in and switches it. In **Centre** mode the frequency you are tuned to stays in the middle of the screen and the band slides past underneath as you tune; in **Fixed** mode the band stays where it is and your marker moves across it, which is the better view for watching a whole segment. The button carries the mode the radio actually reports — change it on the radio's own screen and the button follows — and it stays greyed out reading *Cent/Fix* until the first sweep arrives, because until then IWC does not know which mode you are in.

**Fixed mode turns the button amber.** That is simply how the two modes are told apart at a glance — it is not a warning. IWC draws the display from the window the radio reports in the sweep itself, so in Fixed mode the trace, the frequency scale, the band-plan markers and any DX spots all line up on the band segment the radio is showing, and your VFO marker moves across it as you tune.

**The VFO marker** — a magenta vertical line marks where VFO A is sitting in the window, with the frequency in a boxed label at the top of the trace. In Centre mode it sits in the middle, because that is where the radio puts it; in Fixed mode it travels across the segment as you tune. Magenta is used because everything else on the panel is already spoken for — the trace and the persistent cursor are blue and cyan, the band-plan markers cyan, the DX spots and the Fixed badge amber, the band-edge guard rails red — so the marker stays findable on a busy sweep. If you tune outside the window the radio is showing (easy to do in Fixed mode), the label parks against the nearer edge of the panel with an arrow pointing the way, so you can always see how far off the display you have gone and in which direction.

**IWC asserts a scope mode when it connects**, which is why the radio may go back to Centre when you start the app or reconnect. Whichever mode you last chose *in IWC* — from this button or from the badge on the canvas — is the one it asserts, and that choice is now remembered between sessions. Choosing a mode on the radio's own screen is not remembered, so if you want Fixed to stick, set it from IWC.

**Hold** — Freezes the spectrum and waterfall on the frame that was on screen when you clicked, so you can study a fleeting signal without it scrolling away — or grab a screenshot of a particular moment. Three things show it is frozen: the button turns amber, the status badge changes to a yellow **Hold**, and a small `HOLD` banner appears in the top-left of the canvas. Click **Hold** again to resume live streaming. Hold affects only what is drawn — the radio keeps sweeping, and frequency, mode and meters carry on updating as normal. The state is per panel, so you can freeze one and leave the other running.

**Persistent cursor — bookmark a frequency** — **Shift-click** anywhere on the panel to drop a persistent cyan cursor at that frequency, with the frequency in a small boxed label beside it. It stays put as you tune around with ordinary clicks, so you can mark a station to come back to. To remove it, **Shift-click on or near it** (within about 10 pixels).

### The Range / Speed / Bright / Step bar

The sliders under the panel header shape the display. Range, Speed and Bright are per-VFO, Refine is one setting for both, and all four are saved **on the server**, not just in your browser, so they follow you to a phone or tablet as well as surviving a reload. The **Step** box at the end of the bar is not a display control — it sets how far the mouse wheel tunes, and it is kept in your browser rather than on the server.

**Range** — the height of the vertical scale, in dB (5–140). This is a gain control for the trace: a *smaller* Range makes peaks taller, a *larger* one flattens everything out. It does **not** move the noise floor. IWC measures the noise floor on every sweep and pins it just above the bottom edge of the panel automatically, so the noise stays where you put it no matter how you set Range, and no matter how far you zoom the span in or out. Wind Range down until weak signals stand clear of the grass, and up again if strong signals are running off the top.

**Speed** — how fast the waterfall scrolls, from **Full** down to **1/128**. Drag it left if signal trails are scrolling past faster than you can read them. The spectrum trace above the waterfall keeps updating live regardless of this setting.

**Sweep** — how often the radio sends a new sweep: **FAST**, **MID** or **SLOW**. This is the **SPEED** key on the radio's own scope, so it changes on the radio too, and there is one setting for both VFOs. Over the network, FAST is about 30 sweeps a second on an IC-7300 MkII, MID about 10 and SLOW about 4. Over USB it is 3 or 4 whichever you choose. On the Radio page, its pop-out spectrum and RTTY Contest the list is called **SPEED**, beside **REFINE**. *New in v1.7.2-pre16.*

**Bright** — lifts the waterfall's colour mapping by up to 60 dB, bringing weak signals further up the colour scale so they show as blue-green rather than near-black. **Off** (0) is the unmodified mapping. Like Speed, it affects only the waterfall; the spectrum trace above it is untouched. The change applies to new rows as they scroll in — the history already on screen keeps the colours it was drawn with.

**Refine** — how much the radio's scope sweeps are averaged before they are drawn, from **Raw** to **5**. Each sweep the IC-7300 sends is a separate snapshot, about three a second over USB, and the noise floor in it is rough. Averaging a few lets the floor settle into a thin line, so a weak signal stands up out of it instead of hiding in the grass. **Raw** is the sweeps exactly as the radio sends them. Each step up is calmer but slower to follow a signal that comes and goes: at **5** a new signal takes about a second to reach full height. The default, **3**, takes about two-thirds of a second. Tuning does not smear the trace, because the average moves with the dial; a band change, a new span or a big jump starts it again from the next sweep. Refine changes the trace and the waterfall alike, and it is one setting for the radio, not per VFO: there is one scope, so a pseudo-dual watch panel shows the same averaged sweeps. It is saved on the server, so every view and every browser sees the same trace.

On 20 m FT8 with the filters wide open I measured how far the floor jumps from one sweep to the next: about 6 dB raw, under 3 dB at step 3 and under 2 dB at step 5, and the FT8 signals stood about half as high again out of the floor at step 3, and twice as high at step 5.

**Step** — how far one mouse-wheel notch over this panel moves the dial, from 1 Hz to 1 MHz. It is the same number as the right-click menu, the selected digit on the frequency display and that VFO's voice nudge step; see **Mouse wheel to tune** above.

### The three badges

**Scope mode** (top-left of the canvas) — shows the scope mode the radio is actually in, read from the sweep data itself: **CENT**, **FIX**, **SCROLL-C** or **SCROLL-F**. **CENT** is green and the other three are amber, so you can see at a glance whether the display is following your VFO or holding a fixed segment; the frequency axis is correct either way. **Clicking the badge switches the radio between Centre and Fixed** — it does exactly what the **Centre / Fixed** button in the panel header does, so use whichever is nearer. The button is the one to reach for with a keyboard or a screen reader.

**Scope status** (right-hand end of the panel header) — **Scope off** (no sweeps; the scope is switched off, or the radio isn't up yet), **Connecting…**, **Live** (green — sweeps are arriving), **Hold** (yellow — frozen, see above), **Disconnected**, **Off-screen** (amber — the watch panel described below is pointed at a frequency the single scope cannot currently show; with **X-Watch** off and the VFOs on different bands the watch panel is hidden instead), or **Scope blocked** (red — the radio understood the request for scope data and refused it; the panel prints the reason and what to change, see [Common problems](../how-to/troubleshooting.md#common-problems)).

**DX cluster** (top-right of the canvas) — the cluster connection state: green for *connected*, amber for *connecting*, red for *disconnected*, grey for *off*. See [DX Cluster](dx-spots.md#dx-cluster) for cluster setup and troubleshooting.

### Overlays

**DX cluster spots** — If you have configured a DX cluster server in Settings (see [DX Cluster](dx-spots.md#dx-cluster)), incoming spots are overlaid as small yellow callsign labels along the top of the spectrum at each spot's frequency. Clicking on a spot (within a few pixels of its marker) tunes VFO A exactly to that frequency. Spots outside the current span are not drawn; spots older than the configured age (default 15 minutes) are removed automatically.

**How spots are filtered for display** — the spectrum panel shows any spot whose frequency falls inside the currently visible window (VFO A ± half the span). When you change band, VFO A moves and the spectrum recentres, so the visible spots change automatically to match the new band. There is no explicit band filter — just a "is this spot inside the visible window?" check. In practice this means you see only the current band, because amateur bands have large gaps between them. At the widest span (±500 kHz) you'd technically see a wider chunk, but adjacent bands rarely overlap that window.

The cluster feed itself is not band-filtered by IWC — spots arrive for every band the cluster carries. They are all kept client-side; only the ones inside the visible window get drawn. To reduce traffic at the source (for example, to receive only 20 m and 40 m spots), add a line like `set/filter band 20 or band 40` to **Settings → DX Cluster → Post-login commands**. That filter runs on the cluster server and cuts down on spots before they reach IWC.

On crowded bands (the lower end of 20m on a contest weekend, for example) labels are stacked across up to five rows to avoid overlap. If even five rows can't fit everything in a tight cluster of nearby frequencies, **the app drops the spots that don't fit rather than letting labels overlap and become illegible**. The dropped spots are still in the underlying spot list — they just aren't drawn. Zooming the spectrum to a narrower span (e.g. ±100k or ±50k) spreads spots out and reveals the ones that were hidden.

**Decluttering with the watch list** — if cluster traffic is making the spectrum unreadable, open the DX Watch popup ([DX Watch Panel](dx-spots.md#dx-watch-panel)) and tick **Show only watched callsigns**. Every yellow (non-watched) spot disappears from the spectrum and the DX Spots list, leaving only the red watched-list matches. Toast / beep / voice alerts still fire as normal on watched spots; the toggle only changes what's drawn. Untick to bring all spots back. Setting is remembered per browser.

**Band-plan markers** — small cyan tick marks at the bottom of the spectrum show the standard activity frequencies for the currently visible band: CW, FT8, RTTY, SSB DX window etc. The exact frequencies come from your selected IARU region ([Radio Connection](settings.md#radio-connection) Band Plan). The markers update automatically as you change band or zoom the spectrum; only segments whose frequency falls inside the visible window are drawn. Where two markers would overlap (e.g. FT8 at 14.074 and RTTY at 14.080 — only 6 kHz apart), the labels stack vertically so both remain readable. They're a quick orientation aid — especially helpful when visiting an unfamiliar band — and they don't interact with anything; nothing happens if you click them.

**Band-edge guard rails** — dashed red vertical lines drawn at the lower and upper edges of every amateur band that falls inside the visible window. They make it immediately obvious when you've tuned outside the amateur allocation (e.g. clicking 14.396 MHz on the spectrum lands you above the 20m upper edge at 14.350 — the red line is right there, telling you why no DX cluster spots are appearing and why the mode hasn't auto-changed). The edges use the worldwide amateur envelopes (the broadest limits across all regions), so a Region 1 operator may see a guard rail slightly beyond their own legal limit on a few bands — never the other way round.

### Two panels — the pseudo-dual receiver

By default IWC shows **one** spectrum panel, for VFO A. The IC-7300 has a single receiver and a single scope, so that is the honest picture.

Switching on **Enable pseudo-dual receiver** in **Settings → Spectrum Display** adds a second panel for VFO B — a *watch* panel — by time-sharing the one scope between them. On the **same band** both panels update live and your audio is never interrupted, because the single sweep covers both frequencies. Watching a **different** band is only possible by briefly borrowing the receiver: that is *cross-band watch*. With it on, IWC retunes for a moment every few seconds and your listening audio dips for about 0.4 s per peek. It is set with the **X-Watch** key beside the **Listening** badge, on whichever panel you are hearing, and with **X-WATCH** on the Radio panel ([Radio panel](radio-panel.md#radio-panel)); it is not in Settings. Click **X-Watch** to switch it on or off in one go, for instance when a QSO starts: the peek stops within about a second. The arrow beside it lists **Peek every 5 s** to **Peek every 60 s** (default 15 s); larger means fewer audio dips but a staler watch trace, and picking one also switches it on. The key reads **X-Watch 15 s** when on and **X-Watch Off** when off. With cross-band watch off and the VFOs on different bands, the watch panel could only say it was out of range, so it is hidden and the panel you are hearing shows alone; it comes back when you switch X-Watch on or put both VFOs on one band, and your Single/Dual choice is kept. Same-band watch carries on whatever X-Watch says, because it never retunes. The peek only runs while a browser is actually showing the watch panel, on the Classic page, the Radio panel ([Radio panel](radio-panel.md#radio-panel)) or its spectrum window: show only your own VFO's panel, switch the Radio panel to another view, minimise the page, or switch the scope off, and the retuning stops until the watch panel is back on screen. Commands you send during a peek — a voice **Band up**, a click on the spectrum, a memory recall — are held for the fraction of a second the receiver is borrowed and then applied to your own VFO, never to the one being watched.

![Both spectrum panels side by side — VFO A listening, VFO B as the silent watch panel, each with its own tuning step: 1 Hz on A, 1 kHz on B](../pictures/Spectrum_Scope_Both.png)

**Listen / Listening** — with two panels up, the one you are hearing carries a green **Listening** badge and the other carries a **Listen** button. Click **Listen** to move the radio's audio to that VFO; the badge and button swap over. The badge follows the radio, so switching VFOs on the front panel moves it too.

**Layout toggles** — two small button groups appear above the panels (only when both are showing):

- **Stacked** / **Side by side** — panels one above the other, or splitting the width between them.
- **VFO A** / **VFO B** / **Both** — show just one panel, or both.

Both choices are remembered in your browser.

**The watch panel's span buttons** — because there is only one scope with one span, VFO B can never show a *wider* view than VFO A. **Settings → Spectrum Display → Watch panel (VFO B) span buttons** decides what B's buttons do:

- **Zoom in independently** (default) — B's buttons crop its own view tighter in software, leaving VFO A and the radio alone.
- **Share one span** — B's buttons drive the one physical span exactly as A's do, and both panels' buttons light up together.
- **Hide** — B has no span buttons at all; only VFO A controls the shared span.

## Spectrum Scope

The spectrum comes from the **IC-7300's own built-in band scope**, streamed to the app over the CI-V connection. There is **no external SDR, no IF tap, and no extra hardware or drivers** — once the radio is connected the spectrum and waterfall appear on the main page automatically.

> **Original IC-7300 owners: the scope needs 115200 baud.** The original model only sends scope data when the radio's **CI-V USB Port** is **Unlink from [REMOTE]** and its **CI-V USB Baud Rate** is **115200**, with 115200 also set in Settings ([Radio Connection](settings.md#radio-connection)). At any lower rate the radio refuses, and the panel says so — everything else, including the radio connection itself, carries on working normally. The **IC-7300 MkII has no such restriction** and streams the scope at any baud rate.
 Span, Range, waterfall Speed, Brightness and Refine are all driven from the panel itself; see [Spectrum Display](#spectrum-display) for those. This section covers the handful of settings that decide **how many panels you get**.

The radio has one receiver and one scope, so a second panel can only ever be made by time-sharing that one scope. These settings control whether IWC does that. Cross-band watch and how often it peeks are set on the **X-Watch** key ([Spectrum Display](#spectrum-display)), not here, so they can be changed mid-QSO:

| Setting | Default | What it does |
|---------|---------|--------------|
| **Enable pseudo-dual receiver (two spectrum panels)** | Off | Adds a second, *watch* panel for VFO B, with a **Listen** button on each panel to choose which one you hear. Off gives the plain single-panel layout. |
| **Watch panel (VFO B) span buttons** | Zoom in independently | Whether VFO B's span buttons crop its own view in software, share the one physical span with VFO A, or are hidden entirely. VFO B can never be *wider* than VFO A. |

[Spectrum Display](#spectrum-display) shows what each of these looks like in use.

### Updating the band plan without an IWC release

The band-plan data (activity-centre markers like CW / FT8 / SSB, plus the red band-edge guard rails) lives in a JSON file inside IWC's install folder:

```
<IWC install folder>\wwwroot\bandplan.default.json
```

If a regulator (RSGB, FCC, JARL, etc.) tweaks a band plan and the change matters to you, download an updated copy of `bandplan.default.json` from the IWC GitHub release page and drop it in over the existing file. Restart IWC and the new values take effect — no need to wait for a full app release. The hardcoded JS defaults shipped inside the app are used as a fallback if the JSON file is missing or corrupt, so a botched edit can't permanently break anything; just delete the file and IWC reverts to the built-in defaults.
