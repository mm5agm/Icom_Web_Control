# Radio panel

## Radio panel

**Radio** under **Views**, on both the Classic page and the Experimental UI, opens a third way of working the radio, at `http://localhost:8080/radio`. It is laid out like the front of a transceiver: the meter and the keys down the left, a screen in the middle with the VFOs, the band scope and the band and mode keys, the main dial on the right, and a row of knobs along the bottom. **Views** in its top strip moves between the three, and they can all be open in different tabs at once.

The panel itself is shared with Yaesu Web Control; what is on it is the IC-7300's. Everything on it works the radio: the keys, the knobs, the main dial and the windows opened from the keys under the meter.

![The Radio panel on an IC-7300MK2 with numbered callouts: the meter and keys on the left, VFO-A and VFO-B above the band scope in the middle, the main dial on the right and the knobs along the bottom](../pictures/Callouts_Radio.png)

1. **VIEWS**: Classic, Experimental, Radio and RTTY Contest.
2. UTC clock and the **CI-V**, **SCOPE**, **DX** and WSJT-X TX lamps, then any [logger buttons](settings.md#logger-buttons) you ticked: **N1MM**, **DXLab**, **HRD**, **N3FJP**. A logger's lamp is green while it runs, red when it doesn't, and dark when IWC can't find the program; click the name to open it.
3. Theme and size.
4. **MENU**: Settings, IWC's other pages and the User Manual.
5. The meter.
6. What the meter shows on transmit: PO, SWR, ALC, COMP, IDD and VDD.
7. **VFO A / B**, **COMP**, **MONI**, **ATU**, **TUNE**, **TX**, **VOICE**, **X-WATCH** and **MOD IN** keys.
8. **WINDOWS** keys, which open the CW, RTTY, Memories, DX, Meters and RX Setup windows.
9. **VFO-A** box.
10. **VFO-B** box.
11. The band scope: click to tune ([Spectrum Display](spectrum.md#spectrum-display)).
12. **⇱** opens the scope in a window of its own.
13. **SPAN**, **REFINE**, **HOLD** and **SCOPE**.
14. **VFO-A**, **VFO-B** or **BOTH**.
15. Band keys.
16. Mode keys.
17. The main dial.
18. **STEP** and the **−** and **+** keys.
19. VFO keys: **A▶B**, **B▶A**, **A⇄B**, **SPLIT** and **Q.SPLIT**.
20. Memory keys ([Use radio memories](../how-to/memories.md)).
21. Clarifier: **RIT**, **ΔTX** and **CLR**.
22. Receiver knobs and keys: AF/RF-SQL, Twin PBT, Notch/NR, P.AMP, ATT, AGC, Filter, NB, NR, AN, MN and APF.
23. Transmit knobs: MIC/COMP, POWER/MONI and SPEED/PITCH.

Each part is described below.

**The screen.**

- **VFO-A** and **VFO-B** show each VFO's frequency, mode, IF width, AGC and filter, and anything switched on, such as P.AMP, ATT, NB, NR, AN, MN or APF. **SPLIT** appears beside VFO-A when split is on. The **SEG** chip shows the band segment, and clicking it gives a list to change it. **ENT** opens a keypad for typing in a frequency.
- **The band scope** is the radio's own scope, the same one as the spectrum on the Classic page ([Spectrum Display](spectrum.md#spectrum-display)), with the passband shaded, the band edges and band-plan marks, the frequency along the bottom and DX cluster spots ([DX Spots List](dx-spots.md#dx-spots-list)) marked on it. **OUT OF BAND** appears when the dial is outside the band. The **VFO-A**, **VFO-B** and **Both** tabs choose which VFO's scope you see. With pseudo-dual on, VFO-B on another band is the cross-band watch, and it is kept fresh while its tab (or **Both**) is showing, as on the Classic page ([Spectrum Display](spectrum.md#spectrum-display)). **X-WATCH** (below) switches it; with it off, only the VFO you are hearing is shown until X-WATCH comes back on or the VFOs share a band; with pseudo-dual off in Settings ([Spectrum Scope](spectrum.md#spectrum-scope)) the scope follows the selected VFO. If the radio has stopped sending scope data, the scope says why. With the radio's scope in **Fixed** (or a **Scroll** mode), the panel shows the radio's own range, the same as the radio's screen, and the dial line moves across it; the scope's caption says **SCOPE FIX**. In **Centre** the dial stays in the middle.
    - **Click** to tune there, or turn the **mouse wheel** to tune one step a notch. A thin line and a readout follow the mouse and show exactly the frequency a click would send. While the dial moves under a still mouse, the readout keeps showing the frequency now under it.
    - **Shift+click** drops a marker; Shift+click on it again to clear it. Markers are not saved.
    - **Why the passband is not centred on the dial.** The dial shows the carrier frequency, not the middle of what you hear. In **USB** and **USB-D** the radio passes the band just above the dial, so the shading starts 100 Hz above the dial and runs upward for the IF width. On 14.074 with a 3 kHz width it covers roughly 14.0741 to 14.0771, which is where the FT8 signals are, and a signal 1,500 Hz above the dial comes out of the speaker as a 1,500 Hz tone. **LSB** and **LSB-D** are the mirror image, with the shading just below the dial. **CW**, **RTTY**, **AM** and **FM** are shaded evenly either side of the dial. The 100 Hz gap is drawn as the usual low edge of a voice filter, not read from the radio. The span (5 kHz, 10 kHz and so on) is the width of the whole display, not the passband.
    - In the scope's bottom-left corner are the **span** list, **REFINE**, **HOLD**, and **SCOPE**, which sets the range, speed, brightness, passband shading and **Look**: **Sharp** (the default) or **Classic** ([Spectrum Display](spectrum.md#spectrum-display)), for each spectrum. **REFINE** is how much the radio's sweeps are averaged before they are drawn, from **RAW** to **5**; see **Refine** in [Spectrum Display](spectrum.md#spectrum-display). The pop-out spectrum has the same list beside its span.
    - **The other VFO's span on the same band.** There is one scope, centred on the VFO you are hearing. When the other VFO is on the same band, its scope is cut from that one sweep: the widest window, centred on that VFO, that fits inside the sweep. So its caption can show a span the list does not offer, such as **SPAN 7 kHz**, and the nearer the two VFOs are to each other, the wider it is. The caption is the true width. The span list shows the nearest span the radio has, and choosing one sets the radio's scope, so both VFOs' scopes change.
    - **The other VFO's passband.** The radio only reports the IF width of the VFO in use, so IWC works out the other VFO's width:
    - Each filter slot (FIL1, FIL2, FIL3) in each mode has one width, whichever VFO uses it. IWC can read the other VFO's mode and slot without switching, so if VFO A has used the same mode and slot, VFO B shows that width.
    - With **X-Watch** on and the VFOs on different bands, each peek also reads the other VFO's width.
    - With **X-Watch** on and both VFOs on the same band, if the width is still not known (just after switching X-Watch on, or after the other VFO moved to a new mode or slot), IWC switches to the other VFO once to read it. You hear a dip of about a tenth of a second.
    - Otherwise the other VFO shows no width and no passband shading until it is selected.
    - The **⇱** key opens the scope in a browser window of its own, for a second screen. It works as the scope on the panel does: **click** to tune there, and turn the **mouse wheel** to move the dial by the panel's **STEP** a notch. The line and readout follow the mouse there too.
- **The top strip** has lamps for the radio's CI-V link (**CI-V**), the band scope (**SCOPE**) and the DX cluster (**DX**): green is working, amber is connecting, red is a fault. **SCOPE** only shows the state: the scope itself is in the middle of the panel, and its on / off switch is on the Classic page ([Spectrum Display](spectrum.md#spectrum-display)). **Click CI-V** to disconnect from the radio, and again to connect, as **Connect** does on the Classic page; while it is disconnected IWC lets go of the COM port, so another program can use it. Beside the lamps are WSJT-X's transmit state and a UTC clock. **F** fills the screen with the panel; Esc goes back. **MENU**, at the right-hand end, drops down IWC's other pages: Settings, Application Setup, Memories, Labels, Meter Calibration and Diagnostics, then the User Manual and About. Each opens in a new tab, so the panel keeps running behind it.

**Changing things in the VFO boxes.** Click the mode, the IF width or the AGC in a VFO box to get a list, and click one to change it; click anywhere else or press Esc to close the list. Click P.AMP, ATT, NB and the other words in a box to switch them, as their keys do. Hold the mouse over a digit of a frequency and turn the mouse wheel to move that digit up or down. Only the VFO the radio is on can be changed this way; the other one is shown but cannot be changed from its box.

**The selected VFO.** One VFO is outlined and tagged **SELECTED**. That is the VFO the radio is on, and it is the one the keys, knobs and mode keys work on. **Click the other VFO**, or press **VFO A / B**, to select it. If you change it on the radio itself, the outline follows.

**The main dial and the knobs.** Turn the mouse wheel over a knob, or drag it round, to turn it.

- **The main dial** tunes the selected VFO one step at a time. The **−** and **+** keys under it tune down or up by one step, landing on a whole step as the radio's dial does. Press **STEP** to go through 10 Hz, 50 Hz, 100 Hz, 500 Hz, 1 kHz, 5 kHz and 10 kHz; this browser remembers it.

  Dragged, the dial behaves like a weighted knob. Turned slowly, each tenth of a turn is one step, so fine tuning is exact. Spin it faster than about one and a half turns a second and each step goes further, up to eight times as far at four turns a second. Let go while spinning fast and it runs on for a moment, slowing down; click it, or turn the mouse wheel over it, to stop it. After a slow turn it stops dead. The mouse wheel is always one step a notch. The idea comes from the tuning dial in Brian Clark's IC-7300-Scope. *New in v1.6.0.*
- **AF / RF·SQL**: the inner knob is the AF gain (volume), the outer ring the RF gain.
- **TWIN PBT**: inner and outer passband tuning. Both at the centre is no shift.
- **NOTCH / NR**: the inner knob is the manual notch position, the outer ring the noise reduction level.
- **MIC / COMP**: the inner knob is the mic gain, the outer ring the compressor level. **POWER / MONI**: the inner knob is the RF power, the outer ring the monitor level. **SPEED / PITCH** is the CW keyer speed and the CW pitch.
- **The clarifier knob** sets the RIT / ΔTX offset. **RIT** and **ΔTX** beside it switch them on and off, and **CLR** sets the offset back to zero without switching either off.

**The keys.** Each key's light shows whether that function is on, and the small text under some of them shows the setting.

- **P.AMP** steps through off, P.AMP1 and P.AMP2. **ATT** switches the 20 dB attenuator.
- **AGC** steps through FAST, MID and SLOW. **FILTER** steps through FIL1, FIL2 and FIL3. Under each key is what it is set to, and under **FILTER** that is the slot and its width.
- **NB**, **NR** and **AN** (auto notch) switch on and off. **MN** switches the manual notch on; each press while it is on steps its width. **APF** steps through OFF, WIDE, MID and NAR.
- **COMP** switches the speech compressor, which only affects transmit audio. **MONI** switches the monitor on and off; it does not transmit. With pseudo-dual on, **X-WATCH** sets cross-band watch ([Spectrum Display](spectrum.md#spectrum-display)): it lists **Off** and the peek intervals, **5 s** to **60 s**, and shows the one in use (or **OFF**) under its label. On, the other VFO on another band is refreshed by briefly retuning the receiver, which dips your audio; pick **Off** for a QSO. With it off and the VFOs on different bands, the scope (and its pop-out spectrum window) shows only the VFO you are hearing, and goes back to the tab you had when X-Watch comes on again.
- **ATU** puts the radio's antenna tuner in line (**ON**) or through (**THRU**). It does not transmit. **TUNE** starts a tune, and it **transmits a carrier**, so it takes two presses: the first lights it red and shows **AGAIN**, and a second press within four seconds starts the tune. Left alone, it goes back after four seconds and nothing is sent. While the radio is tuning the key shows **STOP**, and a press stops it. TUNE isn't there on a radio IWC is still testing. *As asked for on Discussion #51.*
- **TX** is the same as the TX button on the Classic page: press it to transmit and press it again to go back to receive. It glows red while the radio transmits, whatever keyed it. In **FM** or **AM** it sends a steady carrier, which is handy for tuning an external tuner or an amplifier into a dummy load. In **CW** the radio goes into transmit but waits for your key, and in SSB it waits for audio, so no power comes out. Unlike **TUNE**, it doesn't start the radio's tuner. IWC turns transmit off by itself if this page closes or loses its connection for 8 seconds, or after 10 minutes of transmitting. Like TUNE, it isn't there on a radio IWC is still testing. *New in v1.7.1-pre19.*
- **MOD IN** chooses where transmit audio comes from: the radio's **MOD Input** menu items, so you don't have to go into the radio's menu. A press reads both from the radio and lists them. **DATA OFF MOD** is used in SSB, AM and FM, and **DATA MOD** in USB-D and LSB-D. The one the transmit VFO uses now says **(IN USE NOW)**, and the current choice in each has a ✓. Pick **MIC**, **USB**, **ACC**, **MIC,USB**, **MIC,ACC** or **LAN** to set it; IWC reads it back to check the radio took it. The source in use shows under the key's label. Choosing one doesn't transmit. The key is there for the IC-7300MK2, the original IC-7300 (which has no LAN choice) and the IC-9700. *As asked for in issue #144.*
- **VOICE** is voice control's mic button ([Control IWC by voice](../how-to/voice-control.md)). It is only there when voice control is switched on. Hold it down while you speak a command and let go when you have finished; the command works on the selected VFO. While it listens the key lights and shows **LISTENING**, then shows what it heard, **???** if it didn't recognise it, or **ERROR** in red if something went wrong. Right-click it for the list of voice commands, with a link to **Voice Setup** ([Voice Setup: test your words](../how-to/voice-control.md#voice-setup-test-your-words)) at the top.
- **A▸B**, **B▸A**, **A⇄B** and **SPLIT** copy, swap and split the VFOs. **Q.SPLIT** puts the other VFO 5 kHz up and turns split on.
- **M.STORE** adds the selected VFO to IWC's memory list, the one on the Memories page ([Use radio memories](../how-to/memories.md)), and shows **SAVED** under it. It does not write to the radio's own memories.
- **M▸VFO** and **VFO▸M** work with the radio's own 99 memory channels. The IC-7300 cannot tell IWC which channel it is on, so both keys drop down a list to pick from. **M▸VFO** lists the channels that have something in them; click one and the selected VFO tunes to it. **VFO▸M** lists all 99, empty ones included; click one, and the key names it, such as **M13?**. Press **VFO▸M** again within four seconds to write the selected VFO over that channel, or leave it and nothing is written. This writes to the radio's memory, not to IWC's memory list.
- **◂M.CH** and **M.CH▸** step the selected VFO to the radio's previous or next memory channel, like turning the radio's M-CH knob. Empty channels are skipped, and after the last channel it goes round to the first. The key shows the channel, such as **M13**. The first press reads the radio's channels, which takes a few seconds (longer on the IC-7100, with its five banks). The radio stays in VFO mode: IWC tunes the VFO to the channel, as **M▸VFO** does. A step starts from the last channel you went to with **M▸VFO** or these keys. After **MEMO**, the keys move the radio itself to the channel instead, in memory mode *(new in v1.7.2-pre11)*.
- **VFO** and **MEMO** put the radio in VFO mode or memory mode. The key you pressed last is lit. If you change mode on the radio itself, IWC doesn't see it, so press the key again. IC-7100 and IC-7300 family *(new in v1.7.2-pre11)*.
- **BANK** (IC-7100) lists banks **A** to **E**. Picking one puts the radio in memory mode on that bank *(new in v1.7.2-pre11)*.
- **SCAN** drops down a list: **SCAN MY MEMORY LIST, STOP AT** and an S-level scans your memories in IWC, and **THE RADIO'S OWN SCAN** lists the radio's scans (memory, select memory, programmed, ΔF and the rest; mode select on the IC-7100). Choose one to start it; the key lights and its second line says which scan is running. Press SCAN again to stop. **S.SCAN** starts the radio's select memory scan in one press; it only visits channels marked SEL, and the radio won't start it until at least 2 are marked, when the key says **NO SEL**. **RESUME** drops down **Resume on** (the scan pauses about 10 seconds on a signal, then moves on) and **Resume off** (it stops on a signal). The radio doesn't report its scan state, so the keys show what IWC last sent *(new in v1.7.2-pre11)*. See [Scanning Your Memories](../how-to/memories.md#the-radios-own-scans).
- **M.CLR** empties one of the radio's own memory channels. Use it when the radio's memory screen closes before you can clear a channel there. It lists the channels that have something in them; click one and the key names it, such as **M13?**. Press **M.CLR** again within four seconds to empty that channel, or leave it and nothing is cleared. If the channel has changed on the radio since the list was shown, it is left alone and the key shows **CHANGED**. IWC's memory list is not touched.

**Bands and modes.** The band keys under the scope change band on the selected VFO, and the mode keys change its mode; the lit mode key is the one it is in.

**The meter.** On receive, the needle shows the S-meter. On transmit, the **PO**, **SWR**, **ALC**, **COMP** and **IDD** buttons under it choose what the lower scale and the needle show. **VDD**, the supply voltage, is read all the time.

**The windows.** The keys under the meter open windows on top of the panel. Drag a window by its title bar and resize it from its corner. Each part of a window can be closed (**×**), or torn off into a window of its own and put back into its group again. A key is lit while anything it opened is showing, torn-off parts included; press it then to close them all at once *(new in v1.7.1-pre11)*. Press it again and they all come back, anything you closed with **×** too, and torn-off parts come back torn off. A window opened in a browser window of its own with **⇱** stays open. Where each window was, and which were open, is remembered by this browser.

- **CW** (switches to CW): the keyer, the CW Reader ([CW Reader](cw-reader.md)) and CW Send ([CW Send](cw-send.md)). The keyer's **SPEED** and **PITCH** step with their **−** / **+** keys or with the mouse wheel over them — 1 WPM, or 10 Hz, a notch. **RATIO** is the radio's dot/dash ratio and steps 0.1 a notch, from 1:1:2.8 to 1:1:4.5; it is shown only on a radio IWC can read it from (IC-7300MK2, IC-7300, IC-9700).
- **RTTY** (switches to RTTY): the RTTY tuner and reader ([RTTY tuner and reader](rtty.md)). Its send part only explains why sending is not offered yet.
- **MEMORIES**: IWC's own memories and banks ([Use radio memories](../how-to/memories.md)), not the radio's channels.
- **DX**: the DX spots list and the watch list ([DX Spots List](dx-spots.md#dx-spots-list)).
- **METERS**: all the meters, and the S-meter history.
- **RX SETUP**: Twin PBT and the receive levels.
- **AUDIO**: Remote Audio, to hear the radio in this browser and talk through its microphone ([Set up Remote Audio](../how-to/remote-audio.md)). Closing the window stops the audio. *New in v1.7.2-pre2.*

**The mode opens the CW and RTTY windows too.** Changing the selected VFO to CW or CW-R opens the CW window, and changing it to RTTY or RTTY-R opens the RTTY window, whether the change comes from a mode key, the radio's own controls or a voice command. Changing to any other mode closes the window again, so pressing **USB** while the RTTY window is open closes it and changes the mode. Pieces torn off into windows of their own, and a window opened with **⇱ WINDOW**, are left as they are.

**⇱ WINDOW** in the title bar of the CW and RTTY windows opens the whole window in a browser window of its own, and the DX spots and Remote Audio have a **⇱** key that does the same for them. Unlike a window on the panel, that one can go on another screen. While it is open, the window's key under the meter brings it to the front instead of opening a second copy on the panel. CW Send's Send key and keyer memories make the radio transmit, and are marked in red. **TX** in Remote Audio transmits too.

**Theme and size.** The two boxes at the right of the top strip choose the colours and the size. **Dark console** is the usual look; **Night (red)**, **Silver classic**, **Daylight**, **Green display** and **High contrast** are the others, and **Match computer** follows Windows' light or dark setting. **Fit** makes the whole panel fit the window; the percentages fix its size and let you scroll. Or drag the grip in the panel's bottom-right corner to any size; the size box then lists it as a percentage and keeps it. Both are remembered by this browser, so a tablet and a PC can each have their own.

The Radio panel has none of the screen-reader or voice-control work of the Classic page, and no launch buttons for WSJT-X or other programs. Those stay on the Classic page.
