# RTTY Contest

## RTTY Contest

*New in v1.6.0, and still being tested.*

![The RTTY Contest screen on the German weather station DDK9: the spectrum over the waterfall with the two tones, the RTTY tuner docked at the side with a sharp cross at Mark 2448, Shift 450, 50 baud, reversed, and decoded text giving the callsign, the frequencies and a gale warning for the German Bight](../pictures/RTTY_DDK9_RTTY_Contest.png)

*The German weather station DDK9 on 10.1008 MHz. The decoded text is the station giving its callsign and frequencies, then a gale warning. The picture is from YWC, the Yaesu program, so its band keys and receiver names differ a little from IWC.*

**RTTY Contest** has only what a contest RTTY operator uses, on one screen: the frequency, the radio's band scope over its waterfall, and the RTTY tuner docked at the side. Pick it from **Views** on the Radio panel ([Radio panel](radio-panel.md#radio-panel)), or go to `http://localhost:8080/rtty-contest`. **VIEWS** beside the title on the page itself goes back to the other GUIs, and **MENU** beside it has Settings, the other setup pages, the manual and About, each opening in a new tab so RTTY Contest keeps running. It is the RTTY Contest page from Yaesu Web Control, shared between the two apps. It receives only: nothing on it transmits. Transmit from your logger, or from MMTTY.

While it is open, its tuner keeps the radio in the mode chosen in **MODE** (below). If something else changes the mode, CW Reader Mode or a band change, the tuner puts it back, so close the page, or use another GUI, for CW.

**The top strip**

- **The frequency** of the VFO on screen. Click it to type a frequency: `14.08` and `14080` and `14080000` all mean 14.080 MHz. Enter tunes there and Esc leaves it as it was. Hold the mouse over a digit and turn the wheel to move that digit up or down, as on the Radio panel.
- **MODE** is a list of RTTY, RTTY-R, LSB-D and USB-D, as the radio's screen names them (IWC's RTTY-L, RTTY-U, DATA-L and DATA-U). LSB-D or USB-D is for AFSK, where your RTTY software makes the tones. A pick is kept (it is the same setting as **RTTY mode** in Settings, [RTTY Tuner](settings.md#rtty-tuner)), the tuner holds the radio in it, and the band keys use it. A mode outside the four, CW say, shows as itself in amber, so you can see at a glance that the radio isn't in RTTY: open the list to pick one. Then the tuner's **MARK / SHIFT**, then **RX** or **TX**.
- **Meters:** S, and PO, SWR and ALC while transmitting. **METERS** hides or shows them.
- **VFO-A / VFO-B** chooses which VFO is on screen. The IC-7300's scope follows the selected VFO, so this selects it on the radio, as the VFO keys on the Radio panel do, and a VFO change on the radio moves the page with it.
- **DX SPOTS** switches the spot tags on the spectrum on and off.
- **SPAN** is a list in the label at the top of the spectrum, beside the frequency, and sets the scope's span.
- **SPEED**, beside REFINE, is how often the radio sends a sweep, **FAST**, **MID** or **SLOW**, the same as the SPEED key on the radio's own scope; see **Sweep** in [Spectrum Display](spectrum.md#spectrum-display).
- **REFINE**, beside SPAN, is how much the radio's sweeps are averaged before they are drawn, from **RAW** to **5**: higher settles the noise floor so weak signals stand out, but follows a signal that comes and goes more slowly. It is the same setting as on the other pages; see **Refine** in [Spectrum Display](spectrum.md#spectrum-display).
- **LAYOUT** saves and recalls named layouts (below).
- **The theme list**, beside LAYOUT, is this page's colour theme, the same themes as the Radio panel. Until you pick one here the page follows the Radio panel's theme; once you have, the two are separate. The page's windows follow it, and it is kept in this browser, not in a layout.

The frequency, the MODE list and the keys keep their colours readable in every Radio panel theme; the page takes its theme from the Radio panel.

**The band keys**

Under the strip is a row of band keys. A key tunes the radio to the RTTY part of the band and puts it in the mode chosen in **MODE**. The spot comes from your band plan's RTTY segment where it has one. Where it doesn't, the keys use 1.838, 3.580, 7.040, 10.140, 14.080, 18.105, 21.080, 24.925, 28.080 and 50.300 MHz. The band plan the other GUIs use is not changed. **60 m and 4 m** have no RTTY spot here: their keys go to the radio's own band memory, as the band keys on the other GUIs do, and then to that mode. The key for the band you are on is lit, however you got there.

**BANDS**, in the scope row, opens a box with a tick for each band key. Untick the bands you don't work and their keys go. The choices are kept in this browser; they are not part of a layout.

**MEM**, next to BANDS, opens a list of your memories, the same ones the Memories page keeps ([Use radio memories](../how-to/memories.md)). Click one to tune the VFO on screen, A or B, to it. The list stays open while you work, so you can hop between your spots. **EDIT** opens the Memories page in a new tab, to add, change or delete them; the list catches up when you come back. **×**, Escape or MEM again closes it. With more memories than fit on the screen, the list scrolls. *As Bruce VK2RT asked for Yaesu Web Control.*

**CAT**, next to MEM, drops down your own CAT buttons ([Make your own CAT buttons](../how-to/cat-buttons.md)). If you have made [banks](../how-to/cat-buttons.md#banks), **BANK** chooses which to show. **EDIT** in its title bar changes them, and **⇱ WINDOW** opens them in a browser window of their own. *New in v1.7.2.*

**The scope row**

- **REF** moves the bottom of the trace up or down from the noise floor. **AUTO** lets the floor follow the noise; off, it stays where it is.
- **RANGE** is how many dB the trace covers. **FIT** sets it so the strongest signal of the last few seconds just fits, as does a double-click on the bar between the spectrum and the waterfall.
- **WF ON TOP** puts the waterfall above the spectrum.
- **SHARP** / **CLASSIC** shows the spectrum look and switches it, one setting for the page. **SHARP** (lit, the default) is a thin line with no smoothing and the audio waterfall's colours. **CLASSIC** is the filled trace; the faintest traces in the noise stand out a little better there, so try it when hunting weak DX ([Spectrum Display](spectrum.md#spectrum-display)).
- **FIXED** holds the spectrum still while the dial moves. Click a signal and only the passband and the dial line move, so the stations stay where you saw them. The spectrum moves on only when the passband goes past the edge of the screen, or you change the span or the band. Tuning past an edge turns the page: the next stretch of band comes up with the passband near the opposite edge, so tuning up the band carries on from left to right. A jump of more than a screen width, such as a band change or a typed frequency, centres the passband instead. Off, the spectrum stays centred on the dial. The IC-7300 sends its scope centred on the dial, so with FIXED on, a strip at one edge can be blank, as wide as the dial has moved from the middle.
- **STEP** is how far one notch of the mouse wheel moves the dial over the spectrum, 1 Hz to 1 kHz.
- **TRACE** is how thick the spectrum's line is.
- **BANDS** chooses the band keys (above).
- **MEM** lists your memories, to tune to one (above).
- **POP OUT** opens the spectrum, the waterfall, or both, in a window of their own.

**Tuning**

Click a signal on the spectrum or on the waterfall to tune to it. The **arrows** at the left and right edges of the spectrum move the dial down or up by one span, to look along the band a screen at a time. The page never changes the mode when you click, whatever the band plan says about that part of the band.

Click between a station's two traces. In **RTTY** and **RTTY-R** alike the IC-7300's dial shows the higher of the two tones, so the dial goes half the shift above where you clicked, and the pair lands on the tuner's Mark and Shift. That was checked on DDK9 on 10.1008 MHz in both modes. In **LSB-D** and **USB-D** the dial is the carrier, so the dial goes the tuner's Mark/Shift midpoint away from the click: with the software on Mark 1415 / 170, as MMTTY has them, 1500 Hz above the signal in LSB-D and 1500 Hz below it in USB-D.

**The tuner**

The RTTY tuner ([RTTY tuner and reader](rtty.md)) is docked at the right, as in Contest Mode ([Contest Mode: the tuner on its own](rtty.md#contest-mode-the-tuner-on-its-own)), with **From radio**, **Auto** and **Clear** on it. The keys on its bar:

- **DECODE** puts the decoded text in the tuning dial's place, under the tuner, and starts the decoder. The key then reads **VFO WHEEL**: press it to put the dial back, which stops the decoder. The text box has its own **POP OUT** (see *The tuning dial* below for how the two windows behave).
- **RTTY TUNER** moves the tuner into a window of its own, the same window every GUI pops its tuner out to. It sits under the **POP OUT** keys for the spectrum and waterfall.
- **ON TOP** puts it in a small window that stays above other programs, such as your logger, where the browser allows it (Chrome and Edge do).

The docked tuner starts small; its grabs make it bigger. Under it is a box with **PWR**, 5 W to the radio's maximum, and **WIDTH**, the radio's IF widths for the mode. There is no SHIFT, because the IC-7300 has Twin PBT instead of an IF shift, and the tuner keeps PBT centred while it is open ([What the tuner changes on your radio](rtty.md#what-the-tuner-changes-on-your-radio)). A slider writes to the radio when you let go of it, or a moment after the last notch of the mouse wheel over it.

**WIDTH is kept.** A width you set while the tuner is open is kept for that mode (RTTY-L, RTTY-U, DATA-L or DATA-U), and the tuner uses it each time it starts in that mode instead of working one out. The status line says *"IF filter 350 Hz, as you set it."* Closing the tuner leaves the width where you put it, rather than putting back the one from before. Until now the tuner worked out its own width each time it started.

**AUTO**, at the end of the WIDTH row, is lit while the tuner works the width out itself, and dark while a width you set is kept; hold the mouse over it to see which width and mode. Press it to go back to the tuner's own width for the mode VFO A is in: the kept width is forgotten, the tuner sizes the filter again straight away if it is open, and closing it puts back the width from before it opened. Setting WIDTH by hand while the tuner is open keeps a width again. AUTO is only for VFO A, because the tuner only sets VFO A.

**The tuning dial.** Under those controls is the Radio panel's tuning dial, made smaller, in a box headed **VFO WHEEL**. Both parts tune VFO A: the outer ring in big steps and the inner knob in small ones. Turn the mouse wheel over a part, or drag it round. Pick each part's step in the lists beside the dial, **OUTER** (100 Hz to start with) and **INNER** (10 Hz). The steps are kept in this browser. Dragged fast it speeds up, and runs on when let go mid-spin, as the Radio panel's dial does ([Radio panel](radio-panel.md#radio-panel)). The box reaches down to the bottom of the window.

The dial and the decoded text share that place, one at a time: **DECODE** on the tuner's bar shows the text, and **VFO WHEEL** shows the dial again. Each has its own **POP OUT**, so either can go to a window of its own, on another monitor if you like, and the other then has the place to itself. A window stays out whichever is showing on the page. **DOCK** in a window puts it back on the page if its place is showing there; if the other one is showing, DOCK just closes the window. The decoder runs while the text is showing, on the page or in its window. *As Bruce VK2RT asked.*

**MONI**, under PWR in the box below the tuner, switches the radio's monitor on and off and sets its level, so you can keep your own transmit audio quieter than the receiver and never wonder which you are hearing. It doesn't transmit. Your choice is kept in this browser: MONI is on each time the page opens unless you turned it off, and the level you last set is put back. The radio has one monitor, for VFO A and VFO B alike. It stays on the page while the tuner is in a window of its own, as PWR does. *As Bruce VK2RT asked for Yaesu Web Control.*

**Starting on RTTY Contest.** Add the page's name after the program in a desktop shortcut's **Target**, and IWC opens on it:

    "C:\Program Files\MM5AGM\Icom Web Control\Icom_Web_Control.exe" rtty-contest

`radio`, `classic`, `experimental` and `settings` work the same way. With no name, IWC opens the view you used last, as before. If IWC is already running, choosing **Keep** in the red window opens the named page.

**The Mark and Shift** are kept by IWC itself, not just by the browser, and every window's tuner starts from the last ones used. Each browser, and each address (localhost or the PC's name), keeps its own, so before this a window that had never had its Mark set could start the tuner on 2125. If the Mark ever changes when you didn't change it, IWC's log has a line starting *RTTY tuner tones now mark* that names the page that changed it.

**Sizes, windows and layouts**

Drag the right edge, the bottom edge or the bottom-right corner of the spectrum, or of the docked tuner, to size it. A box you haven't sized fills the room it has. Each part that pops out leaves the page, and comes back with **DOCK** in its window, or when its window closes.

**LAYOUT** saves all of this by name, on the computer running IWC: the sizes, the choices above, which parts are in windows of their own, and where each window is. Recalling a layout puts every window back where it was, so each can go on its own monitor. If the browser blocks some of the windows, a bar says so with a key for each: one click opens one window.
