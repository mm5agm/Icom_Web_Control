# Icom Web Control - release history

Every version's notes are kept here, newest first, so the README stays short. The
installers are all still on the
[releases page](https://github.com/mm5agm/Icom_Web_Control/releases).

This file exists because most of those release pages carry no notes of their own -
the older ones say only "see README.md", or nothing at all - so for most versions
this is the only copy. It is the operator-facing record, moved out of the README
unchanged, and it is not [CHANGELOG.md](CHANGELOG.md), which is a closed archive in
a different and much older format.

### v1.7.2-pre38 (2027-01-02)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre37 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **New: every Morse station in the passband at once.** With **DEEP** chosen in the CW Reader, press **All stations**. IWC opens the filter to about 3 kHz and shows one line for each station: its frequency, strength, speed and newest text. Stations sending now are bright and quiet ones are dimmed. Lines with nothing that looks like a contact are left out. The list starts filling before you open it. [Manual](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#all-stations).
- **Click a station to tune to it.** IWC tunes to it with a narrow filter and opens CW Send beside the text. Clicking never transmits. **Back to all stations** opens the filter again and goes back to where you were.
- **New: M1 to M5 in CW Send.** Your saved messages, a click away while you type. [Manual](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html).
- **Fixed: `{CALL}` in the CW Keyer's messages.** It was sent as the word CALL. It now sends your callsign, and if none is set the message is refused and IWC says why.
- **Fixed: Auto in the CW Reader could tune the wrong way.** Its first move went away from the station in ordinary CW.
- **Changed: RF gain and squelch have a slider each on the Radio page,** as on Radio-S. An amber **RF** badge shows when the RF gain is below half, which makes the radio sound deaf.
- **Changed: the CW Reader's Follow switch is now called Scroll.** It works as before: it keeps the newest text in view.

**Tested:** the station list on a real IC-7300MK2, where clicking a station tuned to it and IWC kept reading it. Everything else was tested with simulated radios and automatic tests only. **Not tested yet:** Auto's fix on the air, sending M1 to M5 on a real radio, other Icom radios, and a Raspberry Pi.

### v1.7.2-pre37 (2027-01-02)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre36 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Fixed: the VFO and MEMO keys.** When IWC started, neither key was lit and nothing said why. The radio doesn't tell IWC which of the two modes it is in, so both keys now say **NOT KNOWN** until you press one. Choosing VFO A or VFO B also puts the radio in VFO mode, and the **VFO** key now lights when you do. If the radio refuses the change, IWC no longer shows it as done. The lamp on **VFO A / B** goes out when the radio is not connected. Reported by an IC-7100 user. [Manual](https://mm5agm.co.uk/Icom_Web_Control/reference/radio-panel.html).
- **New: a Listen key on the Controls page.** It plays the radio's sound on a tablet or phone, beside the tuning dial. It only listens and never uses the microphone. It needs Remote Audio and HTTPS turned on first, and if it can't start, the page says why. [Manual](https://mm5agm.co.uk/Icom_Web_Control/how-to/tablet-or-phone.html#the-controls-page).
- **New: Quick settings.** A list of the switches you may want to change while operating, each with an ON / OFF button, so you don't have to open Settings. They include following the band plan, the RTTY tuner holding the mode, APF in the CW Reader and the transmit alerts. It is in the top bar, or the **QUICK** key on Radio and Radio-S. A change is saved at once. [Manual](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#quick-settings).
- **New: IWC says why the mode won't change.** While the RTTY tuner is open it holds the radio in RTTY. A box beside the mode buttons now tells you so. [Manual](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html).
- **New: Remote Audio adjusts its own delay.** After a pause on the network it holds back a little more sound, up to half a second, so the next pause isn't heard. The delay comes down again when the network is steady. The idea is from ShackCat by Martin Bradford. [Manual](https://mm5agm.co.uk/Icom_Web_Control/how-to/remote-audio.html#sound-format).
- **New: Tell us how it's going.** A page that gets a GitHub post ready with your IWC version, radio and computer filled in. Nothing is posted until you press the button on GitHub. [Manual](https://mm5agm.co.uk/Icom_Web_Control/how-to/troubleshooting.html#tell-us-how-its-going).

**Tested:** with simulated radios only. **Not tested yet:** any of this on a real radio, the Listen key on a real tablet or phone, and Remote Audio on a network that really does pause.

### v1.7.2-pre36 (2027-01-01)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre35 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **New: a second Morse decoder in the CW Reader, chosen with a FAST / DEEP key above the text.** **FAST** is the decoder you already have, unchanged, and is still the normal choice. **DEEP** is [DeepCW](https://github.com/e04/deepcw-engine) by e04, a neural network that reads much weaker signals and prints far fewer stray letters. Its text comes 2 to 3 seconds later. Both run together, so you can change over at any time without losing anything, and the choice is remembered in your browser. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#fast-and-deep).
- **When to use FAST.** Below about 12 words per minute DEEP can put spaces inside words, and on a rough, crowded band it can print nonsense that looks like Morse.
- **What DEEP needs.** Windows, and the Microsoft Visual C++ Redistributable, a free download from Microsoft. If it is missing, the DEEP key is grey and says so, and FAST works as before. DEEP adds about 30 MB to the installed program.

**Tested:** the same decoder read several stations on 20 m CW in Yaesu Web Control, with a Yaesu radio. In IWC the key was tested on Windows with a simulated radio only. **Not tested yet:** DEEP with a real Icom radio, and slow Morse off the air.

### v1.7.2-pre35 (2027-01-01)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre34 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Fixed: spots clicked in Ham Radio Deluxe Logbook could leave the radio off frequency.** This was reported on a Yaesu radio with Yaesu Web Control, when the spot also changed the mode. IWC worked the same way, so it now sets the frequency again after the mode.
- **Fixed: IWC could fail to start because of a port Windows had reserved.** Windows sometimes reserves blocks of network ports for its own use. If the port for IWC's web page was in one, IWC did not start. It now uses the next free port.

**Tested** on Windows with a simulated radio and automatic tests only. **Not tested yet:** the spot fix with HRD Logbook itself and on a real radio, macOS and Linux.

### v1.7.2-pre34 (2026-12-31)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre33 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **New: make your own CAT buttons.** Up to 34 named buttons, each sending CI-V commands you choose, such as a set of filter, noise reduction and attenuator settings. A button can have second commands, sent by Shift+click, a right-click or a long press, and lines for one band only. Set them up in **Settings**, **Radio** tab, **CAT Buttons**, then use them from **CAT BUTTONS** on the Radio page or **CAT** on the RTTY Contest page. Anything that could transmit, or change the radio's memories or SET menu, is refused. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/how-to/cat-buttons.html).
- **New: button banks.** Group the buttons under names of your own, such as SSB, WSJT-X and VarAC, and choose which bank to see. A button can be in more than one bank. IWC never changes the bank for you.
- **New: NR on the Controls page.** An **NR** button, lit when noise reduction is on, and a slider for its level. Both follow the radio; a change made on the radio itself can take about two seconds to show. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/how-to/tablet-or-phone.html#the-controls-page).

**Tested:** NR on the Controls page, from a tablet with an IC-7300MK2. The CAT buttons and their banks were tested on Windows with a simulated radio and automatic tests only. **Not tested yet:** the CAT buttons and banks on a real radio, NR on the Controls page with other radios, macOS and Linux.

### v1.7.2-pre33 (2026-12-31)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre32 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **New: a Controls page for a tablet or phone.** It is made for fingers, with a big tuning dial, **−**, **+** and **Lock** under it, and large controls for the tuning step, band, mode, volume, squelch, RF gain and filter width. It has no transmit controls. Open it on the tablet or phone by putting `/controls` on the end of the address. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/how-to/tablet-or-phone.html#the-controls-page).
- **New: a Gauges page.** One to six large gauges, round or linear, with a dark or lit face. Tap a gauge to choose what it shows. Choose **Gauges** in the menu, or put `/gauges` on the end of the address on a tablet. The power gauge also shows the power you have set, ALC shows the mic gain, and compression shows the compressor level. **Open in its own window** puts gauges on a second monitor, and **Full screen** hides everything else. The page only shows readings and changes nothing on the radio. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/how-to/tablet-or-phone.html#the-gauges-page).
- **Mic gain and the speech compressor follow the radio.** IWC now reads them from the radio, so a change made on its front panel shows on the pages.
- **Fixed: the bars in the audio filter display dropped when Remote Audio started.** This changes the display only, not the sound. This fix was already in v1.7.2-pre32, but its notes left it out.

**Tested** on Windows. Colin tried both new pages on a real radio and they worked well. The rest was tested with a simulated radio and automatic tests only. **Not tested yet:** the new pages on other radio models, on a phone and on a second monitor, the audio filter display on a real radio, macOS and Linux.

### v1.7.2-pre32 (2026-12-31)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre31 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Fixed: POWER did not turn the radio on if it had been off since IWC started.** This affected every radio except the IC-7300MK2. IWC learns the radio's CI-V address from its first answer, and until then it sent "turn on" to the IC-7300MK2's address, which other radios ignore. It now uses the address of the radio you chose in **Settings**, so check that the right model is chosen there. On Windows this also fixes **Turn the radio on when Icom Web Control starts**. If you have changed the CI-V address in the radio's own menu, turn the radio on by hand the first time. (Reported by a user.)

**Tested** with automatic tests only, for the IC-7100, IC-7300 and IC-7300MK2 addresses. **Not tested yet:** turning on a real radio.

### v1.7.2-pre31 (2026-12-30)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre30 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **◂M.CH and M.CH▸ step through the M▸SCAN list.** While you are using that list, these keys go to the memory before or after the one you are on. Before, they jumped to the radio's own memory channels. **MEMO**, **VFO**, **BANK** or tuning away puts them back on the radio's own channels. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#going-to-a-memory-by-its-number). (Reported by a user.)
- **Fixed: an old memory channel could show after the connection was lost.** If another program, such as flrig, used the radio in between, IWC could still think the radio was in memory mode, and show **MEMO** and a channel on a VFO when you changed VFO. IWC now forgets this when the connection closes. (Reported by a user.)
- **Fixed: clicking a spot in Ham Radio Deluxe Logbook did not tune the radio.** HRD Logbook version 6 sends a command for spots that IWC did not know. IWC now sets the frequency and the mode from it. (Reported by a user.)

**Tested** on Windows with simulated radios only. **Not tested yet:** any of these on a real radio, spots with HRD Logbook itself, macOS and Linux.

### v1.7.2-pre30 (2026-12-30)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre29 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **STEP opens a list.** On the Radio and Radio-S pages, **STEP** now lists all the tuning steps, with the one in use ticked. Before, each press went on to the next step, so you had to click through them all. **−** and **+** still tune one step a click. (Asked for by a user.)
- **The place number while M▸SCAN runs.** While it runs, and after it stops, the VFO box shows the memory's place in the list, such as **SCAN 3**. It is the same number you can type on the keypad with **CHANNEL** lit. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#going-to-a-memory-by-its-number). (Asked for by a user.)
- **Fixed: POWER could say ON when nothing had been sent.** This happened if IWC couldn't open the radio's port. On the Radio and Radio-S pages the key now says **FAILED**: hold the mouse over it to see why. On the Classic page the button stays red, and the log says why.

**Tested** on Windows with simulated radios, and the POWER fix also with a port that doesn't exist. **Not tested yet:** any of these on a real radio, macOS and Linux.

### v1.7.2-pre29 (2026-12-30)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre28 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **New view: Radio-S, with sliders instead of small knobs.** It is under **Views**, and is the Radio page with a slider in place of each small knob, for anyone who finds the two-part knobs awkward. Drag a slider, use its **−** and **+** keys, the mouse wheel, or the arrow keys. RF gain and squelch each have their own slider. Pressing on a track without dragging changes nothing. The Radio page is still there. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/reference/radio-panel.html#radio-s-sliders-instead-of-small-knobs).
- **A warning when the squelch is up.** While the squelch is above zero, an amber **SQL** badge shows above the receiver controls on Radio and Radio-S. Weak signals and band noise are then silent, which can look like a fault.
- **A memory's number while M▸SCAN is in use.** On the Radio page, with **CHANNEL** lit on the keypad, the number you type is now that memory's place in the list being scanned. The scan stops there. Before, it went to the radio's own channel of that number. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#going-to-a-memory-by-its-number). (Asked for by a user.)

**Tested** on Windows with simulated radios only. **Not tested yet:** any of these on a real radio, macOS and Linux.

### v1.7.2-pre28 (2026-12-29)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre27 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Go to a memory channel by its number.** On the Radio page, the keypad that **ENT** opens now has **FREQ** and **CHANNEL** keys. With **CHANNEL** lit, type a number from 1 to 99 and press **ENTER**. After **MEMO** the keypad opens on **CHANNEL** and the radio goes to that channel; otherwise the VFO is tuned to it. On the IC-7100 the number is in the bank you are using. An empty channel isn't gone to: the keypad stays open and says it is empty. If you put the radio in memory mode on the radio itself, press **MEMO** first, because the radio doesn't tell IWC. The manual has [the details](https://mm5agm.co.uk/Icom_Web_Control/reference/radio-panel.html#channel-on-the-ent-keypad). (Asked for by a user.)
- **The keypads say when a frequency isn't set.** If the radio refuses a frequency, the keypads on the Radio and Classic pages stay open and give the reason, and the dial goes back to where the radio is. Before, they closed and nothing had changed. (Reported by a user.)
- **Fixed: the S-meter read too high just above S9.** The number and the needle are now right between the marks. The S-meter history labels were also in the wrong places, so the history and the meter didn't agree. (Reported by a user.)

**Tested** on Windows with simulated radios only. **Not tested yet:** any of these on a real radio, macOS and Linux.

### v1.7.2-pre27 (2026-12-29)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre26 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Safety: transmit is switched off if WSJT-X's network connection is lost.** If WSJT-X, or another program using the same connection, had the radio transmitting from a different computer and the network failed, IWC didn't notice, and only the 3-minute cut-off would stop the transmission. IWC now notices in about 10 seconds and switches transmit off, repeating the command until the radio confirms it.

**Tested** with unit tests. Noticing a lost connection was timed on real connections between Windows and Linux, and took 5 to 12 seconds. **Not tested yet:** a real radio transmitting, and macOS.

### v1.7.2-pre26 (2026-12-29)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre25 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **The VFO box names the memory channel while the radio scans.** During S.SCAN, or the radio's own memory or mode select scan, the Radio page shows the channel the scan is on, such as **M13**, or **B-05** on the IC-7100. It stays when you stop the scan, and M.CH goes on from there. The radio can't tell IWC its channel, so IWC finds it from the frequency. If two channels share a frequency it uses the one marked SEL, or shows both. If you have changed channels on the radio itself, press M▸VFO and then READ AGAIN. (Asked for by a user.)
- **A VFO keeps its memory channel.** Put VFO A on a memory channel with MEMO, select VFO B, and then select A again: IWC sends the radio back to that channel. This works when you change VFO on the Radio page, not on the radio itself. Pressing the VFO key ends it. (Asked for by a user.)
- **The MEMORIES key has moved** to the Memory group on the Radio page, with MEMO, BANK and the other memory keys. (Asked for by a user.)
- **Fixed: an error on a new install** when several pages opened at once, before IWC had made its labels file.

**Tested** on Windows with simulated radios only. **Not tested yet:** any of these on a real radio, macOS and Linux.

### v1.7.2-pre25 (2026-12-28)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre24 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Stop the radio transmitting while IWC is closed (IC-7300 MkII only).** A new switch in **Settings → Radio**, off unless you turn it on. IWC switches the radio's own TX Inhibit on as it closes, and off again when it next connects. In between, the radio stays in receive whatever asks it to transmit: the microphone, the TRANSMIT and TUNER keys, VOX or another program. **To transmit without IWC, switch the radio off and on:** that clears it. It isn't set if IWC ends unexpectedly, and it doesn't protect a receiver from another radio's transmitter.
- **Add another radio from Settings (Windows).** Type a name under **Settings → Overview → Radios on this PC** and click **Add radio**. IWC puts a shortcut for it on the desktop. The panel also lists the radios you have set up.
- **Copy settings to the new radio.** The first time you start it, a page asks what to copy from a radio you have already set up, such as your callsign, DX spots, loggers and layout. Its port, sound devices, passwords and voice messages are never copied. The steps are in the manual: [Use more than one radio](https://mm5agm.co.uk/Icom_Web_Control/how-to/more-than-one-radio.html).
- **Changing from one copy to another is tidier.** **Keep** no longer opens a second page. **Close it and start** closes the old copy's page too, or the page says the app has closed.
- **IC-7100: a bank starts at its channel 1.** Before, **BANK** left the radio on whichever channel it last used there. (Asked for by a user.)
- **The VFO box names the memory channel,** such as **M13**, or **B-05** on the IC-7100, when IWC put it there with M▸VFO, M.CH or BANK. It goes when you tune away. The radio can't tell IWC its channel, so one chosen on the radio itself isn't shown. (Asked for by a user.)
- **IC-7100: S-meter history in the empty spectrum space.** Press **S-METER** to see the last minute of signal, peak and noise floor there. (Asked for by a user.)
- **Fixed: the S-meter history** stood still on a steady signal, and labelled its 60 seconds as 30.

**Tested:** TX Inhibit on a real IC-7300 MkII over USB. With it on, the microphone, TRANSMIT, TUNER and VOX all stayed in receive into a dummy load. IWC set it on closing and cleared it on connecting. Everything else was tried on Windows with simulated radios only. **Not tested yet:** TX Inhibit when closing from the tray, while transmitting or over the network; the IC-7100 changes on a real IC-7100; changing between real radios; macOS and Linux.

### v1.7.2-pre24 (2026-12-27)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre23 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Only one copy of Icom Web Control or Yaesu Web Control runs at a time.** If one is already running and you start another, a red **DANGER** window warns you that two transmitters on at once could destroy a radio, and asks which one you want. **Keep** leaves the running one alone. **Close it and start** makes the running one stop transmitting and close before the new one starts.
- **This replaces what pre23 allowed,** which was an Icom and a Yaesu both connected and listening. I decided that was too dangerous. If two radios ever are connected together, neither will transmit, as in pre23.
- **If you have both programs, update both** (Yaesu Web Control v2.5.8-pre35). This version can't close an older one: it asks you to close it yourself.
- **A profile for each radio.** Start IWC with `--rig-name=` and a name, such as `--rig-name=IC-7100`, and that radio has its own settings, memories, logs and recordings. Put it in a desktop shortcut for each extra radio. Your first radio needs no name and nothing about it changes. A new profile starts with nothing set. The name shows in the browser tab, in the icon by the clock and in the names of backup files. The steps are in the manual: [Use more than one radio](https://mm5agm.co.uk/Icom_Web_Control/how-to/more-than-one-radio.html).
- **What it can't stop:** power from one radio can still damage another through their aerials, even when no program is using the second one, so disconnect the aerial from a radio you aren't using. IWC can't see a copy on another PC or in Docker, or another program connected straight to a radio.

**Tested** on Windows with simulated radios: changing from Yaesu Web Control to an Icom Web Control profile and back. **Not tested yet:** real radios, changing over while transmitting, an older version already running, macOS and Linux.

### v1.7.2-pre23 (2026-12-27)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre22 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **No radio can transmit while more than one is connected.** This is a safety change for anyone who runs Icom Web Control and Yaesu Web Control on the same PC. Both can listen, but neither can transmit until the other is disconnected or its program is closed. Before, both could transmit, and power from one radio can destroy the receiver of another through their aerials. It covers TX, TUNE, switching VOX on, CW, the CW paddle, voice messages, and WSJT-X or a logger working through IWC. If one radio is already transmitting when the second connects, it is put back to receive. With one radio connected, nothing changes.
- **A red box on every page** says **RECEIVE ONLY** and names the other radio.
- **Update both programs.** An older version of either one isn't seen, so nothing is refused.
- **What it can't stop:** the radio's own microphone, key, foot switch or TUNE button, VOX that is already on, a program with its own connection to the radio, or a radio on another PC or in Docker. It doesn't make a shared aerial safe either. Please read [Use more than one radio](https://mm5agm.co.uk/Icom_Web_Control/how-to/more-than-one-radio.html) in the manual.
- **Not tried on real radios yet**, so don't rely on it to protect your radio. It was tried with both programs side by side on simulated radios, and by automatic tests.

### v1.7.2-pre22 (2026-12-27)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre21 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **Listen with no USB lead (IC-7300 MkII and IC-9700).** Switch on **Full network operation** in **Settings → Network → Radio Connection**, and control, the band scope and the radio's receive sound all come over the network. The CW and RTTY decoders, the recorder and Remote Audio use that sound. It is off unless you turn it on. See the [manual](https://mm5agm.co.uk/Icom_Web_Control/how-to/network-connection.html).
- **Transmit over the network (IC-7300 MkII only, off unless you turn it on).** Keying, antenna tuning, CW messages and the radio's own voice memories can work over the network. **If the network or your computer fails while you are transmitting, the radio could go on transmitting for up to 3 minutes.** The radio's own CI-V Time-Out Timer is what stops it, so IWC won't transmit over the network unless that timer is on, and it can set it for you. It also keeps VOX off. With **Full network operation** on as well, your voice, IWC's recorded messages and WSJT-X's sound go over the network too. WSJT-X needs a second virtual audio cable for that. **Voice and CW have been tried into a dummy load on one IC-7300 MkII. WSJT-X's transmit sound has not been tried on a real radio, so please use a dummy load first.** Read [the manual](https://mm5agm.co.uk/Icom_Web_Control/how-to/network-connection.html#transmitting-over-the-network) before switching it on.
- **WSJT-X can hear the radio over the network too**, through a virtual audio cable such as VB-CABLE. Windows only.
- **Radio Setup Check.** **Settings → Radio → Radio Setup Check**, and the last page of the setup wizard, look at the few settings in the radio's own menus that WSJT-X needs. Checking only reads. Each setting that is wrong has its own **Set it for me** button. You can also choose the filter width for data modes, up to 3600 Hz.
- **Tones, shift and offset in memories.** An FM memory now keeps its CTCSS tones, repeater shift and offset, and sets them when you recall it. **Import from the radio** brings them in. They are under **Show advanced fields** on the Memories page.
- **Change a bank's name or order.** **Edit bank...** can now rename a bank, put it in frequency order, or delete it. The Memories page has a **Rename…** button too.
- **Scan settings in one place on the radio display.** The **MEMORIES** window has an **M▸SCAN** part: what to scan, when to stop, how long to listen and what to do on a signal. The **M▸SCAN** key starts and stops that scan, and **RADIO SCAN** has the radio's own scans. They replace **SCAN** and **RESUME**.
- **A scan can listen for half a second** on each memory, to get round a long list sooner. It may miss a signal. It is still 1 second unless you change it.
- **IC-7100: M.CH stays in the memory bank you pick.** Pick a bank under **BANK** on the radio display, and the **M.CH** keys go round inside it. **ALL BANKS** in the same list steps through all five, as before. The **BANK** key now shows the bank's letter after a restart too. (An IC-7100 user's ideas.) The radio can't tell IWC which bank it is in, so a bank changed on the radio itself doesn't show.
- **Set BREAK-IN from the CW window and from CW Send.** The CW window on the radio display has **OFF**, **SEMI** and **FULL** keys, and CW Send has a **Break-in** list, in its pop-out window too. Before, only the Classic page could set it.
- **Remote Audio: Listen only.** Tick it and the browser doesn't ask for a microphone.
- **See what you type in a password box.** In Settings, press **Show** beside it.
- **Fixed: the Memories page with VHF or UHF memories.** One memory above 75 MHz stopped **Add Memory**, **Save** and the trash icon from working. (From an IC-7100 user's report.)
- **Fixed: the connection dropped on an empty memory channel,** and stayed down until you changed channel on the radio. Picking an IC-7100 bank could do it. IWC now stays connected and tells you. (From an IC-7100 user's report and log.)
- **IC-9700: setting the scope span should now work.** IWC sent the span command one byte short. An IC-7300 MkII accepted it anyway. Not tried on an IC-9700 yet. (From an IC-9700 user's report.)
- **Fixed: long memory lists.** From 69 memories on, adding, saving and deleting failed.
- The radio's network address, user ID and password are now on the **Network** tab in Settings. They were on the Radio & CAT tab.

**Tested** on a real IC-7300 MkII, receiving only: over an hour of sound over the network with the USB lead out, WSJT-X's sound through VB-CABLE, the Radio Setup Check's filter setting, tones and shift, the empty memory channel, and the scope span. The rest of the receiving side was tested with IWC's simulated radio. **Not tested yet** on an IC-9700, IC-7100 or IC-7300. **Transmitting over the network** on the same radio, into a dummy load at 10 W: the TX button, a typed CW line, a recorded message and speech from a webcam's microphone all worked. Not tested: WSJT-X transmitting, or anything on the air. In a separate test program on that radio: with the timer at 3 minutes, the radio went back to receive by itself 3 minutes after transmit began when the program was killed and when the network lead was pulled.

### v1.7.2-pre21 (2026-12-26)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre20 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **You can choose how long a scan listens on each memory**: 1, 2, 3 or 5 seconds. Try a longer time if the scan of your memory list or a bank goes past signals, which may happen if the radio's squelch is slow to open. It is in the lists beside **Scan**, and under the **SCAN** key on the radio display. You can change it while a scan runs. It is 1 second unless you change it. (From an IC-7100 user's report.)
- **◀ and ▶ on the radio display's spectrum.** Each press tunes down or up by one span. They are on the separate spectrum window too.

**Tested** with IWC's simulated radio only. **Not tested yet** on a real radio.

### v1.7.2-pre20 (2026-12-25)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre19 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **The list under M▸VFO on the radio display now opens at once.** IWC reads the radio's own memory channels in the background soon after it connects, instead of when you first press the key, which took about half a minute on the IC-7100. **VFO▸M**, **M.CLR** and the **M.CH** keys use the same list. If you change a channel on the radio itself, press **READ AGAIN** at the top of the list. (From an IC-7100 user's report.)

**Tested** with IWC's simulated radio only. **Not tested yet** on a real radio.

### v1.7.2-pre19 (2026-12-25)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre18 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **CONNECT, POWER and FM-D keys on the radio display.** **CONNECT** disconnects from the radio and connects again. **POWER** switches the radio on, or off with two presses. **FM-D** is FM data mode, beside LSB-D and USB-D. (Asked for by an IC-7100 user.)
- **Disconnect now stays disconnected.** Before, IWC opened the COM port again straight away, so another program could not use it. It now stays closed until you press Connect or restart IWC. IWC won't disconnect while the radio is transmitting. This applies to the Classic page's Connect button too.

**Tested** with IWC's simulated radio only. **Not tested yet** on a real radio.

### v1.7.2-pre18 (2026-12-25)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre17 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **A scan of your memory list or a bank can now stop when the radio's squelch opens**, instead of at an S-meter level. Choose **Stop when the squelch opens** in the list beside **Scan**, or **SQUELCH OPENS** under the SCAN key on the radio display. Set the squelch first, so that it is closed when there is no signal. (Asked for by an IC-7100 user.)
- **Under the SCAN key on the radio display, what to scan and when to stop are now ticked together.** Tick your memory list or a bank, tick a level, then press **START** at the top of the list. Before, choosing a level dropped the bank and started a scan of your memory list. (Reported by a Yaesu Web Control user.)
- **A scan of your memory list or a bank can go on by itself after a signal**: after 5 seconds, or when the signal has gone. Choose it under the **RESUME** key, or in the list beside **Scan**. While it stays on a signal, the SCAN key stays lit and says **SIGNAL**. It still stops on a signal unless you change it. Before, RESUME only set the radio's own scan.

**Tested** with IWC's simulated radio only. **Not tested yet** on a real radio.

### v1.7.2-pre17 (2026-12-25)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre16 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

- **The SCAN key on the radio display now follows a scan started anywhere in IWC.** Before, a scan started from the MEMORIES window, the Memories page or another browser never lit the key, so it never said why the scan stopped. (From an IC-7100 user's report.)

**Tested** in Edge on Windows with IWC's simulated radio only: scans started from the MEMORIES window, from outside the page, and from the SCAN key itself. **Not tested yet** on a real radio.

### v1.7.2-pre16 (2026-12-25)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre15 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**Connect to the radio by network, receive only for now** (asked for on Facebook)

- The IC-7300 MkII and IC-9700 have a network socket, and IWC can now use it instead of the USB lead. The band scope can be much faster: with the radio's scope SPEED on FAST, about 30 sweeps a second on my IC-7300 MkII, against about 4 over USB. On MID it is about 10, and on SLOW about 4.
- **Transmit and the radio's audio don't work over the network yet.** IWC refuses to key the radio over it, and that includes the CW paddle and the voice keyer. To transmit, or to use WSJT-X, choose **USB only**.
- To set it up, open **Settings → Radio & CAT**. **Find it on my network** looks for the radio, and **Test network connection** checks the sign-in. The setup wizard has a **Network (LAN)** choice too.
- The radio's user ID and password are kept encrypted on your computer. IWC never shows them again, leaves them out of exports, backups and logs, and won't send them to an internet address.
- **If you use USB, nothing changes.** IWC stays on USB until you save a network address, user ID and password.
- The steps are in the manual, on the page [Connect to the radio by network](https://github.com/mm5agm/Icom_Web_Control/blob/develop/manual/how-to/network-connection.md).

**Radio display: fixes and changes** (M▸VFO, SCAN and the RF·SQL ring are from an IC-7100 user's report)

- **The scope no longer has a blank strip at one side.** In SSB the radio centres its scope 1.5 kHz from the dial, but IWC drew it centred on the dial, so the edge was blank and the other edge was cut off. The whole sweep now shows, with the dial line 1.5 kHz from the middle, over USB too. It is fixed in the pop-out spectrum and the RTTY Contest page as well, except when the spectrum is set to stay fixed.
- **New SPEED list for the scope: FAST, MID or SLOW.** It sets how often the radio sends a sweep, the same as the SPEED key on the radio's own scope. It is beside REFINE on the Radio page, its pop-out spectrum and RTTY Contest, and is called **Sweep** on the Classic page and the Experimental UI. Over the network, FAST is what makes the scope quick; over USB it makes little difference. For the IC-7300, IC-7300 MkII and IC-9700.
- **M▸VFO opens at once after the first press.** It used to read every channel each time, nearly half a minute on an IC-7100. **READ AGAIN** at the top of the list reads them afresh.
- **The SCAN key says why a scan stopped:** SIGNAL, TUNED, TX, NO RADIO, FAILED or ENDED. Before, it only said SIGNAL.
- **The RF·SQL ring now sets the squelch too.** Turn it up past full RF gain, after a short pause, to raise the squelch.
- **The Squelch slider now shows in every mode** on the Classic page and the Experimental UI. It was hidden except in FM, though the squelch works in SSB and CW too.

The network code is based on [wfview](https://wfview.org), with thanks to its authors.

**Tested** on my IC-7300 MkII: the network link itself (receive controls and the band scope), finding the radio, signing in from the new Settings page, and a wrong password being refused with a clear message. The Settings page, setup wizard and "can't transmit" message were tested in Edge on Windows. The scope fix was checked on the Radio page in Edge, with the live scope from that radio in upper sideband. The SPEED list, the RF·SQL ring, the M▸VFO list and the SCAN reasons SIGNAL and TUNED were tested on that radio too.

**Not tested yet:** the M▸VFO list on an IC-7100; the SPEED list on the Experimental UI; whether the Squelch slider mutes the sound in SSB or CW (it moves and sends its setting in upper sideband, but nobody was listening); the scope fix in lower sideband, over the USB lead, in the pop-out and on the RTTY Contest page; the network lead being pulled out or the radio switched off and on, another program using the radio's network connection at the same time, the IC-9700, and Mac, Linux and Docker. If you try any of these, please say how it went on [Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions).

### v1.7.2-pre15 (2026-12-24)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre14 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**Make a scan bank by ticking channels** (prompted by a user's question)

- **New bank...** shows your memories as a list. Tick the channels to scan, give the bank a name, and save. **Edit bank...** changes one the same way. Neither one loads the bank or changes your memories.
- It's in the Memory Panel (Classic and Experimental) and in the MEMORIES window on the radio panel, and it works by touch.

**Radio panel: change memories in the MEMORIES window**

- Right-click a memory, or press **CHANGE...** and then the memory, to rename it, change its mode, add it to a bank or delete it.

**Fix: Space in a memory dialog can no longer transmit**

- If you had set Space (or another key) as the transmit key in Settings, pressing it on a button in the Memory Panel's Rename and Delete dialogs could key the radio. Keys pressed in these dialogs now stay in the dialog.

Checked in a browser on the simulated radio, with simulated touch. On an IC-7300MK2, a bank made by ticking three of six channels was scanned on receive, and the radio went to those three only. The menu in the MEMORIES window hasn't been tried on a real radio or a real touch screen.

### v1.7.2-pre14 (2026-12-24)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre13 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**Scan banks: IWC says when you have no bank to scan**

- Before you had saved a memory bank, the **Scan bank** choice was simply missing. It now shows, and says that no bank is saved yet and to save one first. The **SCAN** key's list on the radio panel says so too.
- A Yaesu Web Control user asked for it; both apps share this part.
- Checked in a browser on the simulated radio. Not yet tried on a real radio.

### v1.7.2-pre13 (2026-12-24)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre12 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**CW Paddle: choose DTR or RTS for the key line** (as in Yaesu Web Control v2.5.8-pre26)

- The CW Paddle page has a new **Signal** choice beside the key port: DTR or RTS. If DTR doesn't key your radio through a separate key port, try RTS.
- The radio's own CI-V port keys by DTR only. RTS is refused there, because on an Icom it is usually USB SEND, which is PTT.
- The key port still starts on the dry run each time; only the signal choice is remembered.
- Tried only in the automated tests: not yet on the simulated radio, in a browser or on a real radio.

**Radio page: the bottom rows no longer run under the knob strip**

- On radios with more than nine memory keys, the keys took an extra row and pushed the bottom of the page under the strip of knobs. The keys now sit four to a row, and the page grows to fit if it needs more room.
- A Yaesu Web Control user reported it; both apps share this page.
- Checked in a browser on the simulated radio, for the IC-7300MK2, IC-7300 and IC-7100. Not yet tried on a real radio.

---

### v1.7.2-pre12 (2026-12-23)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre11 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**Scan banks: scan a saved bank without loading it** (as in Yaesu Web Control v2.5.8-pre25)

- The list beside **Scan** now has **Scan bank:** and each of your saved memory banks. The scan uses that bank and never loads it, so your memories stay as they are. Make one bank per set you scan, such as "Scan HF" and "Scan 6m".
- On the radio panel, the **SCAN** key's list has a **SCAN A BANK** group, and the Memories window has the same choice beside **SCAN**.
- **Add to bank…** (right-click a memory in the Memory Panel) copies one memory into a bank without loading it. In the radio panel's Memories window, choose the bank under **BANK** and right-click a memory.
- **Show a bank's entries…** in the Memory Panel's Banks list shows a bank without loading it, with **✕** to take a memory out.
- Tried only in the automated tests: not yet on the simulated radio, in a browser or on a real radio.

---

### v1.7.2-pre11 (2026-12-22)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre10 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**Scanning: your memory list, and every scan the radio has**

- **Scan** on the Memories page and the Memory Panel, and **SCAN** in the radio panel's Memories window, scan your memory list in IWC. IWC tunes to each memory, listens, and stops on the first with a signal at the level you pick (S1 to S9+20). It reads the S-meter, so the radio's squelch doesn't matter.
- The same list has the radio's own scans: memory, select memory (SEL channels), programmed, fine programmed, ΔF (±5 kHz to ±1 MHz) and fine ΔF, plus mode select on the IC-7100. A **Scan resume** list sets on or off. They are on Classic, Experimental and both radio panel layouts, as in Yaesu Web Control.
- On the radio panel, **SCAN** opens that list. **S.SCAN** starts the select memory scan in one press, and **RESUME** sets scan resume.
- The radio doesn't report its scan, so a scan stopped on the radio's front panel isn't seen: press Stop to clear it.
- The IC-9700 has the list scan but none of the radio's own scans yet.
- Tried on an IC-7300MK2 (receive only): the list scan, and the memory, programmed, fine programmed, ΔF and fine ΔF scans. Not yet tried: select memory scan with channels marked SEL, and anything on the IC-7100.

**Radio panel: the radio's memory channels and modes** (asked for on [D#318](https://github.com/mm5agm/Icom_Web_Control/discussions/318))

- **◂M.CH** and **M.CH▸** step through the radio's programmed memory channels. On the VFO they tune the VFO to each channel; after **MEMO** they move the radio itself to the channel.
- **VFO** and **MEMO** put the radio on the VFO or in memory mode. On the IC-7100, **BANK** picks memory bank A to E.
- Tried on an IC-7300MK2.

**Import (Add) skips memories already in the list**

- Pressing Import (Add) twice used to give two copies of every channel. Now a channel whose frequency and mode are already in the list is left out, and the message says how many.

**CW Send: more room for heavy weights**

- With a long dot/dash ratio, CW Send leaves a little more time between pieces, so the end of one doesn't clip the next. Not yet tried on air.

### v1.7.2-pre10 (2026-12-22)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre9 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**CW dot/dash ratio**

- The CW Keyer panel, CW Send and the CW window on the radio page gain a **Ratio** control (1:1:2.8 to 1:1:4.5). It is the radio's own Dot/Dash Ratio menu setting: IWC reads it on connect and writes it when you move it. All three follow each other.
- CW Send now times each piece with the ratio, so with a long ratio the next piece no longer starts before the last has finished. If the ratio can't be read, it allows for the longest.
- On the IC-7300MK2, IC-7300 and IC-9700. The IC-7100 has no CI-V command for it, so the control is hidden there.
- Not yet tried on a radio: the menu numbers come from the CI-V manuals.

### v1.7.2-pre9 (2026-12-21)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre8 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**Memories: the same controls in every window**

- The floating Memories panel gains **Save VFO-A**, **Save VFO-B** and **Save to Bank…**. Loading a bank now asks first.
- The buttons are now called **Import (Replace)**, **Import (Add)**, **Export to Radio** and **Export to Radio (Add)**, in the panel and on the Memories page. Buttons the radio can't use are hidden.
- The Memories window on the radio page gains a **RADIO** card with Import and Export. Each needs two presses.
- A long message in the Memories panel now wraps onto its own line instead of being cut off.
- Tried on an IC-7300MK2.

**Export to Radio (Add) doesn't write a memory twice**

- Export to Radio (Add) now reads the radio's channels first. A memory with the same frequency and mode as one the radio already has is not written again, and the message says how many were left out.
- Before, pressing it twice filled empty channels with copies.
- Tested on an IC-7300MK2: Import then Export to Radio (Add) wrote nothing and left out all 13 memories.

**M.CLR: empty one of the radio's own memory channels**

- A new **M.CLR** key among the radio panel's memory keys. Pick a used channel, then press again within 4 seconds to empty it. If the channel has changed on the radio since the list was shown, it is left alone.
- The IC-7300's own memory screen closes too quickly to clear a channel from the front panel. This is for that.
- Tested on an IC-7300MK2 by writing a spare channel and clearing it. The key on the panel itself has not been pressed on a real radio yet.

**The log says when another program changes the radio**

- When the radio goes into transmit, or split or the TX VFO changes, the log says whether IWC or a program connected through it sent a command that could have done it. If none did, it says another program sharing the port, or the radio's own controls, made the change.
- Once a minute the log lists the messages from the radio that IWC didn't ask for.
- Unit tests only. Not yet tried on a radio.

**Smaller changes**

- Application Setup: the Log4OM hint now says port 2237 multicast, which is where WSJT-X sends. It said 2236.
- The manual says what the radio keeps in a memory channel, and what IWC keeps.
- The bug report form asks which radio firmware you have, official or modified.

---

### v1.7.2-pre8 (2026-12-18)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Changes from v1.7.2-pre1 to pre7 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v172-pre1-2026-12-15).

**Spot Map: RBN stations calling CQ**

- A new **RBN stations** button on the Spot Map shows the stations the Reverse Beacon Network hears calling CQ on CW and RTTY, as small dots. Off until you click it.
- It uses the same filters as the RBN strip in DX Spots: continent, World Wide Award stations only, and near me.
- A station's position is approximate, worked out from its callsign.
- Click a dot and press **Tune** to put VFO A on its frequency and mode.
- Tested in Yaesu Web Control, which shares this code, with live RBN spots. Not yet tried in IWC.

**Spot Map: close the "No spots yet" notice**

- The notice now has an **×** at its top right. It stays closed until you open the Spot Map again.

---

### v1.7.2-pre7 (2026-12-17)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

**HRD Logbook v6: the frequency and band come through**

- With HRD Logbook v6 connected, its Radio pane stayed blank and HRD Alert showed the band as "infm". Logbook v6 asks for the frequency in a way IWC didn't answer. IWC now answers the way HRD Rig Control does. Found by Bruce VK2RT on Yaesu Web Control, which has the same code.
- Tested with unit tests only, not yet with HRD Logbook itself.

**Reverse Beacon Network spots in DX Spots**

- DX Spots can now list CW and RTTY spots from the Reverse Beacon Network (RBN), and show them on the spectrum. Off until you switch it on.
- A strip under the DX Spots title has the switch and the filters: continent (where the station is, or where it was heard), World Wide Award stations only, and near me (heard by a receiver within a distance you set).
- RBN spots can be kept off the spectrum while they are still listed. They are not passed to N1MM Logger+.
- It connects straight to the network with your DX cluster callsign. You don't need a DX cluster.

**Spot Map: who hears me**

- A new **RBN** button on the Spot Map shows the Reverse Beacon Network receivers that hear you calling CQ on CW or RTTY. Off by default, and separate from the DX Spots switch.
- IWC keeps each receiver's latest report per band for 24 hours.

The RBN parts were tested with unit tests, a stand-in RBN server and the simulated radio. A real login to the network and live spots in DX Spots have been tried in YWC, which shares this code, not yet in IWC. "Who hears me" hasn't been tried with real reports yet.

**Spectrum fixes**

- Leaving the main page and coming back with the Back button: the spectrum now comes back at once. Before, it often didn't come back at all.
- The pop-out spectrum window stayed empty when pseudo-dual was switched off in Settings. It now starts properly.

Both fixes were tested with the simulated radio only.

---

### v1.7.2-pre6 (2026-12-17)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

**High SWR stop: on when you update, at 3.0 : 1**

- When the SWR goes over your limit, IWC turns transmit off, whichever program keyed the radio: WSJT-X, N1MM, a logger or IWC. It doesn't need an IWC page open. It also tells WSJT-X to halt. Until now IWC only showed a warning.
- A red box gives the SWR, your limit and the time.
- The limit is 3.0 : 1 unless you change it, from 1.5 to 5.0. The setup wizard asks for it, and it is in **Settings**, **Transmit alerts and high SWR stop**, where you can also turn it off. If your antenna is normally near 3 : 1 on a band you use, set it higher.
- It leaves the radio's antenna tuner alone when you start a tune from IWC, and any transmission with the power set to 10 W or less, so you can still tune up.
- It can't release a microphone PTT or footswitch you are holding down; the box tells you to let go. Keep the radio's own protection as well.
- Tested with the simulated radio only, not yet with a real radio and a real mismatch. The manual has the details: [High SWR stop](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#high-swr-stop).

---

### v1.7.2-pre5 (2026-12-16)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

**Rotator: click the compass to choose a bearing**

- On the Rotator page, click the compass where you want to point. A thin blue line marks the bearing and fills it in beside **Turn to**; press **Turn** and the beam goes there. The click alone never turns the beam, so a stray click does no harm. Suggested by Bruce VK2RT.

**Rotator: the COM port is free when you aren't using it**

- IWC used to hold the rotator's COM port until IWC itself was closed. Now close the Rotator page and the port is free for PSTRotator or another program about 5 seconds later. IWC can stay running.
- Open the Rotator page again, or turn the beam from the Spot Map or Callsign Lookup, and IWC takes the port back. After a turn with no Rotator page open, it is freed a little over a minute later.
- Opening the Radio page, Spot Map, Callsign Lookup or Settings no longer takes the port. Asked for by Bruce VK2RT.

I've tested both with a simulated controller, not with a real rotator. The manual's [Rotator page](https://mm5agm.co.uk/Icom_Web_Control/how-to/rotator.html) has the details.

---

### v1.7.2-pre4 (2026-12-16)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

**A less crowded Spot Map.**

- **Lines: Newest or All.** On a busy band the map filled up with lines. The page now starts with **Lines** at the top set to **Newest**: only new stations get a line and a big dot, and older ones stay as small dots. New means WSJT-X decoded the station in the last 45 seconds, or PSK Reporter has a spot from the last 3 minutes. Pick **All** for a line to every station, as before. The page remembers your choice.
- **Zoom in to separate the stations.** With **Newest**, the dots are small on the whole world and grow as you zoom in, so crowded places such as Europe spread out. It works on the flat map and the globe.

The manual's [Spot Map page](https://mm5agm.co.uk/Icom_Web_Control/reference/spot-map.html) has the details. I've tried it with a mouse on a PC in Edge, not on a tablet, so if you use it on a touch screen, please say on [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) how it behaves.

---

### v1.7.2-pre3 (2026-12-16)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

**The Spot Map has seven maps to choose from, and a globe.**

- **Seven maps.** Press **Maps** at the top and click a picture: Countries, Satellite, Dark, Terrain, Oceans, Atlas or Topographic. The page remembers your choice. It now starts with **Countries**, each country in its own colour; for the map it had before, pick **Dark**.
- **Globe.** Press **Globe** to see any of those maps as a globe, with the paths rising off it. Drag it to turn it, use the wheel to zoom, and press **World** to bring it back to you. Click a station in the list and the globe turns to it. It needs a current version of Edge, Chrome, Firefox or Safari.
- **Coloured maps stay bright at night.** The grey line's shading is lighter on them than on the Dark map.
- **The high SWR and ALC warnings** now show at the foot of the map. They used to cover the buttons at the top.

The manual's [Spot Map page](https://mm5agm.co.uk/Icom_Web_Control/reference/spot-map.html) has the details. I've tried it with a mouse on a PC, not on a tablet, so if you use it on a touch screen, please say on [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) how the globe behaves.

---

### v1.7.2-pre2 (2026-12-15)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

**Remote Audio is now on the Radio panel and the Classic page, so you can see the meters while you talk.**

- **Press AUDIO on the Radio panel, or Audio on the Classic page.** It opens as a panel you can drag about, or pop out to another screen. The menu still opens it in a tab of its own. Closing the panel or leaving the page stops the audio.
- **It warns you when Windows has the radio's sound device muted or turned down to 10% or less.** Your voice goes through that device, so you can press TX, see nothing wrong and make little or no power. IWC only reads the volume and never changes it.
- **SWR: a sudden jump is no longer ignored.** IWC used to throw away an SWR reading that was far from the one before it, as a possible glitch, so a real fault could show late or not at all. Now every reading reaches the meter and the high SWR warning.

**Speech has now been transmitted, into a dummy load.** On an IC-7300MK2, from a browser on the same PC, the power meter follows your voice. **Set the ALC before you use the aerial:** turn **Microphone gain** down until the ALC stays in its zone. It was at full scale here at 200%, and right at 40%. The steps are in [Set up Remote Audio](https://mm5agm.co.uk/Icom_Web_Control/how-to/remote-audio.html) in the manual.

**Still not tested:** speech on the air, another computer over HTTPS, a tablet or phone, and a VPN. Use a dummy load and low power the first time you press TX.

If you try it, please say on [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) how it goes, with your radio and browser.

---

### v1.7.2-pre1 (2026-12-15)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.1. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

**Remote Audio: hear the radio in a browser on another computer, tablet or phone, and talk through that browser's microphone.** For your own network or a VPN. *Ported from Yaesu Web Control, where it is Fabio Valente's (CS7CDC) work.*

- **It is off until you turn it on**, in **Settings > Network > Remote Audio**. Then open **Remote Audio** from the menu. It has its own window, so the sound carries on while you use the rest of IWC.
- **Your voice reaches the radio only while IWC is holding transmit.** TX goes off when you press **Stop audio**, close the window or lose the connection.
- **From another computer you need HTTPS**, because browsers only allow the microphone on a secure page. The steps are in [Set up Remote Audio](https://mm5agm.co.uk/Icom_Web_Control/how-to/remote-audio.html) in the manual.
- **To transmit, set DATA OFF MOD on the radio to USB or MIC,USB.** Listening doesn't need it.
- **Windows only**, and one browser at a time.

**What has and hasn't been tested.** Receive works here from an IC-7300MK2, in a browser on the same PC, in both sound formats. **Not tested yet:** speech transmitted through the radio, another computer over HTTPS, a tablet or phone, and a VPN. Use a dummy load and low power the first time you press TX.

If you try it, please say on [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) how it goes, with your radio and browser.

---

### v1.7.1 (2026-12-15)

> **A full release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. It includes everything in the v1.7.1 pre-releases, whose notes are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/main/RELEASE_HISTORY.md). Like v1.7.0 it is unsigned, and Edge or Defender may flag it; the README's Windows Security section says what to do.

**The headlines: your logger follows the radio with no COM port splitter, IWC turns your rotator, a setup wizard gets you started, the Radio panel works with a screen reader, and transmit turns itself off if the page goes away.**

**Check this after you update.** IWC now takes WSJT-X packets and rigctld connections from this PC only. If WSJT-X or your logger runs on another PC, tick **WSJT-X runs on another PC** in **Settings > Application Setup** and restart IWC, and tick **Allow WSJT-X and loggers on another PC** in **Settings > Programs & Spots**. If you chose an address in **Network Interface**, set it again: it was ignored before, it works now, and this version resets it once to all networks.

**Safety and security** ([manual](https://mm5agm.co.uk/Icom_Web_Control/))

- If you key the radio from a web page and the page closes, the browser crashes or the network drops, IWC drops back to receive within about 10 seconds. After 10 minutes keyed it drops back however it was keyed.
- You can set a password for IWC's web pages. It is off until you set one, and the PC running IWC never asks.
- The command lines IWC starts for other programs can be changed only from the PC running IWC.

**Loggers, with no COM port splitter**

- **[Ham Radio Deluxe Logbook](https://mm5agm.co.uk/Icom_Web_Control/how-to/hrd-logbook.html)** shows the frequency and mode, and a spot clicked in it tunes the radio.
- **[N3FJP Amateur Contact Log](https://mm5agm.co.uk/Icom_Web_Control/how-to/n3fjp.html)** follows the radio, gets the call of a spot you click in IWC, and logs your WSJT-X QSOs.
- **[DXKeeper and SpotCollector](https://mm5agm.co.uk/Icom_Web_Control/how-to/dxlab.html)** follow the radio, with IWC standing in for DXLab Commander, and a clicked spot fills in DXKeeper's Capture window.
- **[Log4OM](https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html)** gets the call when you click a spot.
- **Logger buttons** open N1MM Logger+, DXLab, HRD Logbook or N3FJP from IWC, and show whether each is running.
- All of them are off until you turn them on. The HRD, N3FJP and DXLab links carry frequency and mode only, so nothing those programs send can make the radio transmit. They came from Yaesu Web Control, where Rick W2JAZ suggested and tested them. If you use one with an Icom, please say on GitHub how it goes.

**New pages**

- **[Rotator](https://mm5agm.co.uk/Icom_Web_Control/how-to/rotator.html):** turns the beam through a Yaesu GS-232A/B controller, or a box that copies one. Type a bearing or a callsign, or click a station on the Spot Map. It turns only when you ask.
- **[Propagation](https://mm5agm.co.uk/Icom_Web_Control/reference/propagation.html)** and **[Callsign Lookup](https://mm5agm.co.uk/Icom_Web_Control/reference/callsign-lookup.html):** both open as panels on the Spot Map.
- **[QSO Recorder](https://mm5agm.co.uk/Icom_Web_Control/reference/qso-recorder.html):** records what the radio receives to .wav files on this PC.
- **[Voice Keyer](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html):** one page for messages kept on this computer and messages kept in the radio. It now finds the Icom's own sound device, even with another radio on the desk.

**Getting started**

- A **setup wizard** asks for the radio, port, baud rate and band plan one at a time, tests the connection, then offers tick boxes for FT8, DX spots, a logger, CW, voice control and the rotator. It is the first tab in **Settings**, and Settings itself is now split into tabs.
- A new **[user manual](https://mm5agm.co.uk/Icom_Web_Control/)** with a search box and numbered pictures of the main screens. **User Manual** in IWC opens it from your own PC, with no internet needed.
- When the radio isn't connected, IWC says why, and connects as soon as the port is free.

**Accessibility**

- **[Screen readers](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html)** now work on the Radio panel and the RTTY Contest page as well as Classic, and the dial and knobs work from the keyboard.
- **[Voice Setup](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html)** tests each voice word with your own voice, on tiles as big as you need. Every mode can be said, and 2 m and 70 cm on radios that have them.

**Radio page**

- **TX**, **ATU** and **TUNE** keys. TUNE transmits, so it takes two presses.
- Changing to CW or RTTY opens that window, and changing away closes it. One press of a lit window key closes everything it opened.
- More spot callsigns, in rows, so they no longer cover each other. The scope draws correctly in Fixed and Scroll mode.

**Spots and WSJT-X**

- Clicking a spot sets the mode the spot gives, and Region 2 has the US CW segments.
- You can chase CW or SSB with WSJT-X still open: the radio no longer jumps back to FT8 or to a data mode.
- IWC stays open while WSJT-X or a logger is connected, as Paul VK2AHB found it didn't.
- WSJT-X built on Hamlib 4.7 no longer stalls for 20 seconds on a mode change.
- The DX cluster can log in to clusters that need a password.

**Your radio**

- **Save radio menu to file** saves the front panel settings on the IC-7300, IC-7100 and IC-9700 as well as the IC-7300MK2. The menu itself is still saved only on the IC-7300MK2.
- On an original IC-7300 with no scope, IWC says when the radio's **CI-V USB Port** setting is the reason.

**Other changes**

- Saved backups are listed in Settings with **Import this one** beside each.
- On Mac, Linux and Raspberry Pi, Settings accepts `/dev` serial ports.
- The CW Paddle port list is no longer empty, SWR past the end of the meter shows **▲**, and closing IWC no longer shows "A task was canceled".

---

### v1.7.1-pre23 (2026-12-11)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

DXKeeper and SpotCollector follow the radio, a clicked spot fills in DXKeeper and N3FJP, and buttons that open your logger. Everything in v1.7.1-pre22 is included. *All ported from Yaesu Web Control.*

- **DXKeeper and SpotCollector follow the radio.** They get the radio's frequency and mode from DXLab Commander, which needs the radio's CI-V port, and IWC already has it. IWC can now stand in for Commander, so DXKeeper's Capture window fills in the frequency and mode, and clicking a spot in SpotCollector tunes the radio. Off unless you turn on **Stand in for DXLab Commander** in **Settings, DXLab**. Don't start the real Commander at the same time: untick it in the DXLab Launcher. Windows only. Frequency and mode only: anything DXLab sends that would transmit is refused and written to the log. Tested here with DXKeeper 18.7.7, SpotCollector 10.4.3 and an IC-7300. See [Use DXLab](https://mm5agm.co.uk/Icom_Web_Control/how-to/dxlab/) in the manual.
- **A clicked spot goes into DXKeeper's Capture window**, with the callsign, frequency and mode, the way SpotCollector does it. Untick **Send a clicked spot's call to DXKeeper** if you don't want it.
- **A clicked spot's call goes into N3FJP's Call box**, and N3FJP looks it up. IWC never presses Enter in N3FJP, so nothing gets logged by mistake. Untick **Send a clicked spot's call to N3FJP** in **Settings, N3FJP Amateur Contact Log** if you don't want it.
- **Open your logger from IWC.** In **Application Setup**, **Logger Buttons** has a box each for **N1MM Logger+**, **DXLab**, **HRD Logbook** and **N3FJP ACL**. Tick **Show** and the logger gets a button at the top of Home and a lamp key in the top row of the Radio page. A button is green when the logger is running, red when it isn't, and grey when IWC can't find it at the command line given. All four are off until you tick them.

If you use DXLab or N3FJP, please say on GitHub how it goes, and send the log if something doesn't work.

---

### v1.7.1-pre22 (2026-12-11)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

Two fixes found in Yaesu Web Control by Rick W2JAZ, which IWC had too. Everything in v1.7.1-pre21 is included.

- **N3FJP Amateur Contact Log now shows the frequency and mode.** IWC was telling ACL about the radio in a way ACL only acts on when its own rig interface is on. Beside IWC that interface is off, because IWC holds the radio's port. IWC now asks ACL whether it has a rig interface. If it hasn't, IWC sets ACL's band, mode and frequency boxes directly. IWC never presses Enter in ACL, so nothing gets logged by mistake. The log says which way IWC is talking to ACL.
- **Spot callsigns on the Radio page.** The Radio page kept only the 40 newest spots from all bands, so on a busy cluster a spot on your band could drop off within minutes while the Classic page still showed it. The Radio page now keeps 500, as Classic does. Spots close together used to be drawn over each other; now each callsign goes in the first row where it fits, with up to 8 rows on a tall spectrum. The spectrum pop-out works the same way.

If you use N3FJP, please say on GitHub whether the band, mode and frequency now follow the radio.

---

### v1.7.1-pre21 (2026-12-10)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

Ham Radio Deluxe Logbook and N3FJP Amateur Contact Log, for testing. Everything in v1.7.1-pre20 is included.

- **Ham Radio Deluxe Logbook.** HRD Logbook gets the radio from HRD Rig Control, which needs the radio's CI-V port, and IWC already has it. IWC can now answer on Rig Control's port (7809) instead, so Logbook shows the frequency and mode and a clicked spot tunes the radio. Off unless you tick it in **Settings, Ham Radio Deluxe Logbook**, or on the setup wizard's logging page. Frequency and mode only: the port never transmits and presses no buttons. Anything else HRD asks for is written to the log. See [Use Ham Radio Deluxe Logbook](https://mm5agm.co.uk/Icom_Web_Control/how-to/hrd-logbook/) in the manual. *Ported from Yaesu Web Control.*
- **N3FJP Amateur Contact Log.** IWC connects to ACL's TCP API (port 1100) and tells it VFO A's frequency and mode, so ACL shows them without its own rig interface. A spot click or a frequency typed in ACL tunes the radio. Each QSO you log in WSJT-X goes into ACL's log too; untick **Send WSJT-X QSOs to N3FJP** if JTAlert or GridTracker already logs them. Off unless you tick **Connect to N3FJP** in **Settings, N3FJP Amateur Contact Log**, or on the setup wizard's logging page. Nothing from ACL can transmit. See [Use N3FJP Amateur Contact Log](https://mm5agm.co.uk/Icom_Web_Control/how-to/n3fjp/) in the manual. *Ported from Yaesu Web Control.*
- **Keyboard shortcuts:** with the **?** shortcut list open, the TX key still reaches the page, so it can always switch transmit off.

If you use HRD Logbook or N3FJP, please say on GitHub how it goes, and send the log if something doesn't work.

---

### v1.7.1-pre20 (2026-12-10)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

Screen readers on the Radio panel and the RTTY Contest page. Everything in v1.7.1-pre19 is included.

- **Screen readers on the Radio panel.** The Radio panel now works with a screen reader such as NVDA, JAWS or Narrator, as the Classic page already does. Each VFO is read as one item, for example "MAIN, 14.075 megahertz, upper sideband", and the S meter is read too. The dial, clarifier and turnable knobs work from the keyboard: the arrow keys move one step, Page Up and Page Down move ten, and Shift turns the outer ring of a double knob. Keys, band buttons and mode buttons say whether they are on. The screen reader tells you when the frequency changes (once the dial stops), when the mode changes, when the radio goes into transmit and back to receive (not in CW, as on the Classic page), when you select the other receiver, when split goes on or off, and when you tune out of band. *Shared with Yaesu Web Control.*
- **Screen readers on the RTTY Contest page.** The main page reads out the frequency, the mode, transmit, and changes of receiver tab, and its tabs and band keys say whether they are on. Parts you open in their own windows stay quiet, so you don't hear everything twice.
- **Frequency keypad.** The on-screen frequency keypad gains a **.** key (the digits typed before it are megahertz) and a **000** key that zeroes the last three digits, as in Yaesu Web Control.

If you use a screen reader, please say on GitHub what works and what doesn't.

---

### v1.7.1-pre19 (2026-12-10)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

A TX key on the Radio page. Everything in v1.7.1-pre18 is included.

- **TX key on the Radio page.** The Radio page now has a **TX** key, the same as the TX button on the Classic page: press it to transmit, press it again to go back to receive. It glows red while the radio transmits, whatever keyed it. In FM or AM it sends a steady carrier, for tuning an amplifier or an external tuner into a dummy load. In CW the radio goes into transmit but waits for your key, so no power comes out. Like every other way of keying from a web page, IWC drops back to receive if the page closes or loses its connection for 8 seconds, and after 10 minutes. It isn't there on a radio IWC is still testing. Tested on a dummy load with the IC-7300MK2. *Ported from Yaesu Web Control.*
- **Quieter log.** Each WSJT-X packet is no longer written to the log as a warning, so the log file stays small while WSJT-X runs.

---

### v1.7.1-pre18 (2026-12-10)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

Safety and security. Everything in v1.7.1-pre17 is included.

- **Transmit turns itself off.** If you key the radio from a web page and the page closes, the browser crashes or the network drops, IWC drops back to receive within about 10 seconds. A normal TX click stays keyed while the page is open, up to 10 minutes. After 10 minutes keyed, IWC drops back to receive however it was keyed, voice commands included. *Ported from Yaesu Web Control.*
- **WSJT-X packets from this PC only.** IWC now ignores WSJT-X packets sent from other computers on your network. If WSJT-X runs on a different PC, tick **WSJT-X runs on another PC** in Settings → Application Setup → WSJT-X UDP Settings, then restart IWC. *Ported from Yaesu Web Control.*
- **Only this PC can change what IWC runs.** The command lines IWC starts for other programs can now be changed only from a browser on the PC running IWC. *Ported from Yaesu Web Control.*
- **The user manual starts with "Your safety comes first"**: a short box on the first page listing what IWC does to keep you and your radio safe.

---

### v1.7.1-pre17 (2026-12-09)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **DX cluster password.** Settings → DX Cluster has a **Password** box, for clusters that ask for one after your callsign. Leave it blank if yours doesn't. IWC sends it after the callsign, and **Test cluster connection** sends it too. Once saved, the box stays empty and shows **Saved**: leave it blank to keep the password, type a new one to replace it, or tick **Clear saved password**. It is kept in its own file, never in settings exports, backups or logs. Cluster logins aren't encrypted, so don't reuse a password from anywhere else. *Ported from Yaesu Web Control.*

---

### v1.7.1-pre16 (2026-12-09)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **A new user manual.** The manual is now a small website in four parts: Getting started, How-to, Reference and Explanation, with a **Search** box on every page. **User Manual** in IWC opens it from your own PC, so it works with no internet. The same manual is online at [mm5agm.co.uk/Icom_Web_Control](https://mm5agm.co.uk/Icom_Web_Control/). Old links to the manual still go to the right section. The Radio panel, the Classic page and the Experimental UI each have a picture with numbered labels, and a list saying what every number does. *Ported from Yaesu Web Control.*
- **Web page password (optional).** In Settings → Network → Web Server, under Network Interface, you can now set a password for IWC's web pages. It is off until you set one. With a password set, each phone, tablet or other PC signs in once and stays signed in. The PC running IWC never asks. Scripts and other programs can use an API key instead. *Ported from Yaesu Web Control.*
- **Network Interface now works.** Settings → Network → Web Server → **Network Interface** was saved but ignored, so IWC always listened on every network. It now does what it says: **localhost** means this PC only. If the address you chose isn't on the PC any more, IWC uses localhost for that run and notes it in the log. To make sure nobody is locked out by a value saved long ago, this version resets a saved address to the default (all networks) once.
- **rigctld now listens to this PC only.** WSJT-X, loggers and other programs on the same PC work as before. If yours run on a different PC, tick **Allow WSJT-X and loggers on another PC** in Settings → Programs & Spots → WSJT-X and loggers (rigctld). *Ported from Yaesu Web Control.*
- **CW Paddle:** the key-port list was always empty. It now lists your COM ports again.
- **SWR off scale:** when the SWR is past the end of the meter, the reading shows **▲**, and screen readers say "off scale".
- **Setup wizard:** the WSJT-X and logger pages say plainly that IWC doesn't install those programs; you install them yourself. *Ported from Yaesu Web Control.*
- **SECURITY.md** says how to report a security problem privately.

---

### v1.7.1-pre15 (2026-12-09)

> **Testers urgently needed.** If you have an **IC-7300** (the original), an **IC-7100** or an **IC-9700**, please try this one. Press **Save radio menu to file** in Settings → Radio Menu, then load that file back, and tell us on [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) whether everything read and loaded. It has only been tried on an IC-7300MK2.

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Front panel save on every Icom.** Settings → Radio Menu → **Save radio menu to file** now works on the IC-7300, IC-7100 and IC-9700 as well as the IC-7300MK2. On those three it saves the front panel settings: RF GAIN, SQL, AGC, PREAMP, ATT, NB, NR, the notches, RF POWER, MIC GAIN, COMP, MONITOR, VOX GAIN, KEY SPEED, CW PITCH, BK-IN and so on. Load puts them back. The reminder to save, and the check when you close IWC, now work on those radios too. Each radio gets its own PREAMP and ATT settings from its CI-V manual (12 dB ATT on the IC-7100; 10 dB ATT and the external preamp on the IC-9700). The menu itself is still saved only on the IC-7300MK2. Saving only reads the radio; nothing that transmits is ever sent. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre15/USER_MANUAL.md#radio-menu))

---

### v1.7.1-pre14 (2026-12-09)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Import this one.** Settings → Backup & Restore now lists the backups in the `Backups` folder, newest first, with the date and size, and an **Import this one** key beside each. No more hunting for the folder in a file picker. **Import from another file…** is still there for a zip kept somewhere else. *Ported from Yaesu Web Control.* ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre14/USER_MANUAL.md#66-backup--restore))
- **Says why the radio isn't connected.** If another program (WSJT-X, a logger, HRD) has the radio's COM port, IWC now says plainly that the port *is in use by another program*, instead of "may be in use". A port that isn't there and a radio that isn't answering get their own messages too. IWC keeps trying every 3 seconds and connects as soon as the port is free, and the message now shows on the **Radio** page as well as the main page. Each reason goes in the log once, not every 3 seconds. *Ported from Yaesu Web Control.* ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre14/USER_MANUAL.md#142-common-problems))

---

### v1.7.1-pre13 (2026-12-08)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Chase CW and SSB with WSJT-X open.** Tuning away from FT8 (a spot click, a band button, the knob) no longer jumps back: IWC copies WSJT-X's frequency to the radio only when you change it in WSJT-X. And WSJT-X no longer turns the radio to a data mode behind you: when the radio is more than 5 kHz from where WSJT-X last tuned it, IWC keeps your mode, and the log says so. No need to close WSJT-X or set its Mode to None. *Ported from Yaesu Web Control, where Rick W2JAZ reported it.* ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre13/USER_MANUAL.md#91-wsjt-x))
- **Rotator problems in the log.** The log now says when the rotator controller stops answering or its COM port can't be opened, and when it comes back. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre13/USER_MANUAL.md#911-rotator))

---

### v1.7.1-pre12 (2026-12-08)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **WSJT-X with Hamlib 4.7: no more 20-second stall.** WSJT-X built on Hamlib 4.7 asks rigctld (port 4532) about the radio's lock around each mode change. IWC now answers at once, where WSJT-X used to wait 20 seconds. IWC also tells rigctld programs that it can set the data modes (PKTUSB, PKTLSB, PKTFM), and it answers `chk_vfo` the way Hamlib's own rigctld does. Nothing new transmits. *Ported from krisfail's fix for Yaesu Web Control.* ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre12/USER_MANUAL.md#91-wsjt-x))

**Fix:** closing Icom Web Control could show "Startup Error: A task was canceled". The voice keyer now always releases the radio on close, and a problem while closing is only logged.

---

### v1.7.1-pre11 (2026-12-08)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Stays open for WSJT-X.** IWC no longer closes itself 30 seconds after the last browser tab goes while WSJT-X, JS8Call, Log4OM or another program is connected through rigctld (port 4532). It closes about 30 seconds after the last of them disconnects. *As Paul VK2AHB found, when WSJT-X lost the radio in the middle of a WSPR session.* ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre11/USER_MANUAL.md#4-starting-the-application))
- **Radio panel: one press closes a group.** On the Radio panel, a key under the meter stays lit while anything it opened is showing, torn-off parts included. Press it then and they all close together; press it again and they all come back as you left them. A window opened in a browser window of its own with **⇱** stays open. *As Rick W2JAZ asked for Yaesu Web Control.* ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre11/USER_MANUAL.md#520-radio-panel))

---

### v1.7.1-pre10 (2026-12-07)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Setup wizard: old errors clear.** An error from pressing **Next** (a DX cluster or logger page that couldn't be saved, say) now goes as soon as you change a field, the callsign or the grid square, instead of staying under choices that have put it right. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre10/USER_MANUAL.md#31-setup-wizard))

---

### v1.7.1-pre9 (2026-12-07)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Setup wizard: About you and tick boxes.** After the band plan, **About you** asks your callsign and grid square, both optional. The DX cluster logs in with the callsign; the Spot Map, Callsign Lookup and Rotator pages use the grid square. Then **What else do you want to use?** has tick boxes for FT8 with WSJT-X, DX spots, a logging program (Log4OM, N1MM Logger+), CW, voice control and the rotator. Each ticked one gets a short page: DX spots and the logger save their settings there; the others explain what to do and link to the right page and manual section. Tick nothing and the wizard finishes as before. Nothing in the wizard transmits or turns the rotator. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre9/USER_MANUAL.md#31-setup-wizard))

---

### v1.7.1-pre8 (2026-12-07)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **The setup wizard is easy to find.** A green **Setup wizard** tab is the first thing in the tab row on **Settings**, and the tray icon has a **Setup wizard** item. When IWC can't reach the radio (no port chosen, the wrong port, or a port error), the message over the page offers **Run the setup wizard** beside **Open Settings**. The wizard asks for the radio, port, baud rate and band plan one at a time and tests the connection. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre8/USER_MANUAL.md#31-setup-wizard))

---

### v1.7.1-pre7 (2026-12-07)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **DX spot click: the right mode.** A spot that says its mode (CW, SSB, FT8, RTTY and so on, in the mode column or the comment) now sets that mode when you click it, in the DX Spots list and the DX Spots window. SSB means LSB below 10 MHz (USB on 60 m) and USB above. With no mode in the spot, the band plan picks it as before, and Region 2 now has CW on the US CW-only segments: 7.100-7.125, 14.099-14.150, 21.149-21.200 and 28.190-28.300 MHz. The Radio and Spectrum pop-out windows now use your band plan region too. Reported by Rick W2JAZ. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre7/USER_MANUAL.md#517-dx-spots-list))

---

### v1.7.1-pre6 (2026-12-06)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Log4OM: click a spot, and its call goes into Log4OM.** Switch on **Send a clicked spot's call to Log4OM** in **Settings, Programs, Log4OM** (off by default; `127.0.0.1`, port `2241`), and tick **Enable remote control** in Log4OM (Connections, Remote Control tab). Clicking a spot in DX Spots, on the spectrum or waterfall, or a callsign in the CW Reader tunes the radio and puts the call in Log4OM's callsign box. Log4OM already follows the frequency and mode through rigctld. Asked for by Rick W2JAZ. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre6/USER_MANUAL.md#93-log4om))
- **Rotator: turn the beam when I call a station.** A new tick box in **Settings, Rotator**, off by default. When it's ticked, calling a station from the Spot Map turns the beam to its short-path heading. A single click never turns it. The rotator has now been tested on a real one: Rick W2JAZ's Yaesu G-800DXA. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre6/USER_MANUAL.md#911-rotator))
- **Radio view: ATU and TUNE keys.** **ATU** puts the tuner in line or through; it doesn't transmit. **TUNE** transmits a carrier, so it takes two presses: the first lights it red with AGAIN for 4 seconds. Asked for on Discussion #51. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre6/USER_MANUAL.md#520-radio-panel))
- **Radio view: the scope in Fixed and Scroll mode** now shows the radio's range where it is (caption SCOPE FIX), instead of centring on the dial and drawing past the fixed edge as a flat line.

---

### v1.7.1-pre5 (2026-12-05)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Voice Keyer: one page, two places to keep messages.** The PC Voice Keyer and the radio's Voice Keyer are now one **Voice Keyer** page. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre5/USER_MANUAL.md#22-voice-keyer))
  - A switch at the top, **Messages kept in**, chooses **This computer** or **The radio (T1–T8)**. It opens on This computer and remembers your choice.
  - **This computer:** messages recorded in IWC and kept as .wav files on the shack PC. IWC keys the radio and plays them over its USB audio.
  - **The radio:** the messages in the radio's own Voice TX memories, played from the radio.
  - Open it with **Voice Keyer** in the Classic top bar, or **Menu → Voice → Voice Keyer** in the other views. The old PC Voice Keyer address opens the new page.
- **Voice Keyer: plays to the Icom's own sound device.** **Play to (the radio)** now finds the sound device inside the Icom by its USB connection. Before, it picked the first USB AUDIO CODEC it saw, which on a desk with a Yaesu as well could be the Yaesu's sound card, so the Icom transmitted with no sound.
- **Rotator in Settings.** The rotator's COM port and baud rate move to a new **Rotator** tab in Settings. In the Menu, Rotator moves to Setup. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre5/USER_MANUAL.md#911-rotator))
- **Settings in tabs.** Settings is split into tabs, like YWC: Overview, Radio, Spectrum, Programs & Spots, CW & RTTY, Voice & Accessibility, Rotator, Network, Backup and All settings.
- **Spot Map: Propagation and Lookup panels.** Propagation and Callsign Lookup open in panels over the Spot Map that you can drag, resize or pop out to their own window. They leave the Menu and the Classic nav bar. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre5/USER_MANUAL.md#96-spot-map-psk-reporter))
  - Right-click a station on the map, in the list or in Best DX to look it up.
  - The waiting notice says why spots can take a few minutes, and Propagation shows its figures in a table.
  - Keys and clicks in the Colours box and the panels no longer reach the map, and Colours always lists all six colours.

---

### v1.7.1-pre4 (2026-12-03)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Rotator control (testers wanted).** A new **Rotator** page shows where the beam points and turns it, through a Yaesu GS-232A/B rotator controller on a COM port, or a box that copies one (ERC and others). ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#911-rotator))
  - Choose the controller's COM port under **Setup**. Saving only reads the heading: **the rotator turns only when you press a Turn button**. STOP, or Esc, stops it at once.
  - Type a bearing or a callsign; short path and long path buttons for a callsign.
  - Once it is set up, the Callsign Lookup page gets **Turn rotator** buttons, each DX spot gets a compass button, and on the **Spot Map** a click on a station, or on any empty part of the map, gives **Turn rotator** and **Long path** buttons for that heading.
  - The Spot Map's hover text now shows the beam heading to each station, short and long path, with or without a rotator, and a click no longer has to be exactly on the dot.
  - It has been tested with a simulated controller, not yet with a real rotator. Please report how it goes on your rotator.
- **Propagation page.** Solar and band-condition figures from N0NBH's free feed at hamqsl.com, each with a few words on what it means. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#98-propagation))
- **Callsign Lookup page.** Type a callsign for its country, distance and beam heading, with no account needed. With a QRZ or HamQTH login it adds the name, grid and QTH. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#99-callsign-lookup))
- **QSO Recorder.** Records what the radio receives to .wav files on this PC. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#910-qso-recorder))
- **Setup wizard.** The first time IWC starts on a computer it opens a wizard that asks one question at a time: radio, port, baud rate, a connection test (nothing is transmitted) and band plan. Run it again from the link at the top of **Settings → Radio Connection**. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#31-setup-wizard))
- **N1MM Logger+: a clicked call stays on top.** When you click a call in the CW Reader, other spots close by no longer push it off N1MM's band map while the radio stays on that frequency. The Settings help now says **Edit Favorites**. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#97-n1mm-logger-click-a-call-and-n1mm-has-it))
- **Voice Setup link.** Right-click the Radio panel's **VOICE** key for the command list, with a link to Voice Setup at the top. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#178-voice-setup-test-your-words))
- **Mac, Linux and Pi: Settings accepts /dev serial ports.** Saving Settings no longer refuses `/dev/cu.*` and `/dev/ttyUSB*` ports. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/v1.7.1-pre4/USER_MANUAL.md#24-mac-linux-and-pi-the-usb-lines))

---

### v1.7.1-pre3 (2026-12-03)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Radio page: the mode opens the CW and RTTY windows.** ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#520-radio-panel))
  - Changing to CW or CW-R opens the CW window; changing to RTTY or RTTY-R opens the RTTY window.
  - Changing to any other mode closes that window again, so pressing USB while the RTTY window is open closes it and changes the mode.
  - It follows the radio's own mode, so the radio's mode key and voice control do the same.
- **Front panel reminder in plain words.** The reminder when you exit now says *Squelch changed from 47% to 31%* rather than *SQL*, and the same for every setting: *Automatic gain control*, *Noise blanker*, *Speech compressor*, *Break-in* and so on. Saved files are unchanged. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#radio-menu))
- **Radio page: the SCOPE light says it's a light.** Its hover text now says it shows whether the band scope is running, and that the scope's on / off switch is on the Classic page.

---

### v1.7.1-pre2 (2026-12-02)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Voice Setup: test every voice word with your own voice.** ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#178-voice-setup-test-your-words))
  - A new page, opened from **Settings → Voice Control → Open Voice Setup**. Every word voice control listens for is a big tile: tap it, say the word, and it goes green if IWC heard it, or red with what it heard instead.
  - **Test this page** goes through a page of tiles by itself, for switch and eye-gaze users. **Grid size** makes the tiles as big as you need. **Hear tries** plays back what the speech engine heard. **Not for me** takes out words you'll never say, so they can't be misheard.
  - Nothing is sent to the radio from this page.
- **Teach Windows your voice.** Settings and the manual now say how to run the Windows speech training. It takes about 15 minutes and makes a big difference, numbers in particular. ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#172-enabling-voice-control), step 7)
- **Voice words.**
  - Every mode in the mode list can be said: "mode ritty", "mode data lower", "mode c w lower" and so on. WFM ("wide f m") and DV ("d v") on the radios that have them.
  - "two metres" and "seventy centimetres" on the IC-7100 and IC-9700. On a radio without them, IWC says the band isn't on this radio.
  - Only whole MHz in the amateur bands can be said, so "fourteen" can no longer be heard as "forty". Say "zero", not "oh", after the point.
  - A voice pack saved by an older version gets the new words when IWC loads it. Your own words are kept.
- The voice phrase editor no longer warns about "off" being in more than one command.

---

### v1.7.1-pre1 (2026-12-02)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.7.0. Earlier versions are in the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md).

- **Original IC-7300: IWC checks the CI-V USB Port setting.** ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#157-i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently))
  - Each time it connects to an original IC-7300, IWC reads the radio's **CI-V USB Port** setting. It only reads it: the radio doesn't let it be changed over CI-V.
  - If the radio won't send the band scope and the setting is **Link to [REMOTE]**, the spectrum panel now says exactly that, instead of a list of things to check: set **Unlink from [REMOTE]** first, then **CI-V USB Baud Rate** to 115200, then 115200 in Settings.
  - It can't help when the baud rates don't match at all, because then the radio doesn't answer anything.
  - The MkII and the other radios aren't affected.
- **Voice control: 2 m and 70 cm, and MHz digit by digit.** ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#17-voice-control))
  - On radios that have them, such as the IC-9700, you can now say frequencies from 144 to 148 MHz and 430 to 450 MHz: "one four four", "one forty four" or "one hundred and forty four".
  - Whole megahertz can be said digit by digit on any band: "tune to one four point zero seven four" works as well as "tune to fourteen point zero seven four".
  - A voice pack saved by an older version gets the new words when IWC loads it. Your own words are kept.

---

### v1.7.0 (2026-12-01)

> **A full release.** Download `Icom_Web_Control_Setup.exe` below and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. It includes everything in the v1.7.0 pre-releases, whose notes are below this entry. Like v1.6.0 it is unsigned, and Edge or Defender may flag it; the README's Windows Security section says what to do.

**The headline is the IC-9700, a Spot Map for a second monitor, and N1MM Logger+.**

- **IC-9700.** IWC controls the Main band, with the 2 m and 70 cm segments, and an owner has confirmed receive and transmit. User Manual, [§15.10](USER_MANUAL.md#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid).
- **IC-7100** *(still being tested)*. It sends no band scope, so the spectrum panels stay empty. User Manual, [§15.9](USER_MANUAL.md#159-i-have-an-ic-7100-what-works-and-what-should-i-avoid).
- **Spot Map.** Who hears you and who you hear, live from PSK Reporter, on a world map with a list, made for a second monitor. The grey line, a UTC clock, **Best DX** and a **Bands** panel. Stations you decode appear within seconds, straight from WSJT-X, coloured for what they are doing, and a double-click calls one. State borders and grid squares as you zoom in. Lines follow the great circle, and **Path** picks the **Short** or **Long** way round, as asked for by Paul. User Manual, [§9.6](USER_MANUAL.md#96-spot-map-psk-reporter).
- **N1MM Logger+.** Click a call in the CW Reader and it goes to N1MM's band map as a spot (port 7373). Thanks to Rick W2JAZ. User Manual, [§9.7](USER_MANUAL.md#97-n1mm-logger-click-a-call-and-n1mm-has-it).
- **Transmit alerts.** A large red box on every page when the SWR, or the ALC in the data modes, goes over your limit, whichever program is transmitting. IWC only reads the meters. User Manual, [§6.9](USER_MANUAL.md#69-transmit-alerts-high-swr-high-alc).
- **The radio menu file saves the front panel too**, with a reminder to save when it changes. User Manual, [§6.6](USER_MANUAL.md#66-backup--restore).
- **Out of band** now uses your own IARU region, not always Region 1.
- **Radio panel and pages.** MOD IN on the Radio panel, a JS8Call launch button, a search box and an unsaved-changes bar in Settings, and a Diagnostics panel showing how busy the PC and IWC are. A new installation opens on Settings, so you choose the radio and its port first.
- **Spectrum.** Refine settles the noise floor, the **Sharp** look is the default (Classic is still there), the passband shading follows Twin PBT, and RTTY Contest has **SPOTS** and **WF BRIGHT**.
- **Mac, Linux and Raspberry Pi** *(test builds)*. A Mac app and a Docker image, radio control only. Off Windows, IWC won't open the radio port until you confirm the radio's USB lines are off. User Manual, [§2.2 to §2.4](USER_MANUAL.md#22-mac-test-build).
- **Safety.** Voice commands that transmit need "confirm", and "key transmitter" is no longer a phrase. A voice dry run stays dry when you let go. IWC keeps sending "stop transmitting" until the radio answers.
- **Fewer freezes and better reconnecting.** Several freezes are fixed: with the radio on, while the scope streams, and with a stuck USB driver. IWC reconnects by itself after losing the radio, no request queue builds up while the radio isn't answering, and the log says when the PC was busy or asleep. Faster start on a busy PC.
- **rigctld and loggers.** Log4OM shows the frequency, one-letter commands and `dump_state` match Hamlib, IWC explains why fldigi won't connect, and tuning from JS8Call or WSJT-X no longer drops out.
- **Fixed:** the version number and release date shown in IWC; launch buttons keep their names; span lists no longer show spans the radio refused.

---

### v1.7.0-pre35 (2026-11-29)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **N1MM Logger+: click a call in the CW Reader, and N1MM has it.** ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#97-n1mm-logger-click-a-call-and-n1mm-has-it))
  - Turn it on in **Settings → N1MM Logger+**. In N1MM's **Telnet** window, **Clusters** tab, **Edit List**, add `127.0.0.1:7373`, as for CW Skimmer, and click **Connect**.
  - Click a callsign in the CW Reader and it goes to N1MM as a spot on the radio's frequency and mode, into N1MM's band map. Double-click it there and N1MM puts it in the callsign box.
  - N1MM's Telnet window holds one connection, so the spot feed passes on the DX cluster's spots too (a tick box turns that off).
  - The calls are only clickable while the feed is on, and the feed never touches the radio.
  - The same feature as Yaesu Web Control v2.5.6-pre53. Thanks to Rick W2JAZ, who found it missing in CQ WW CW.

---

### v1.7.0-pre34 (2026-11-28)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Spot Map: stations you decode appear within seconds.** ([manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#96-spot-map-psk-reporter))
  - IWC takes every decode straight from WSJT-X (or WS, JTDX) over the UDP link, so a station you decode lands on the map a second or two after the period ends. Before, "I heard" waited for PSK Reporter, minutes later.
  - The top bar shows **WSJT-X decodes:** and a count.
- **Spot Map: what each station is doing.** A station you decoded is coloured by its last message for 2 minutes: yellow **CQ**, white **Calling you**, grey **In QSO**, turquoise **73 sent**. The list shows a tag too, so nothing depends on colour alone.
  - **Colours** at the top changes the colour of any kind of spot. **Standard colours** puts them back.
- **Spot Map: double-click a station to call it.** Double-click a station you decoded, on the map or in the list, and WSJT-X answers it, exactly as a double-click on its decode in WSJT-X would. WSJT-X may then transmit. A single click opens a popup with a **Call** button.
  - WSJT-X needs **File → Settings → Reporting → Accept UDP requests** ticked. Plain WSJT-X only answers stations calling CQ or QRZ this way.
- **Spot Map: states, provinces and grid squares.** Zoom in and state and province borders appear, with their abbreviations, then their names. **Grid** at the top shows the Maidenhead grid: FN, then FN31, then FN31pr as you zoom in.
- **Spot Map fixes.** ([#198](https://github.com/mm5agm/Icom_Web_Control/pull/198))
  - On a wide window, **World** now shows the whole world, south included.
  - With no spots in the last 24 hours, a **No spots yet** notice says so, instead of an empty world.
  - The Spot Map link opens **one** Spot Map window: clicking it again goes back to that window instead of opening another.
- Changes from v1.7.0-pre1 to pre33 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre33-2026-11-28).

### v1.7.0-pre33 (2026-11-28)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Spot Map: one whole world.** ([#196](https://github.com/mm5agm/Icom_Web_Control/pull/196), [manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#96-spot-map-psk-reporter))
  - The map opens with exactly **one world across the window**, centred on you, and keeps it fitted when you resize the window or the right-hand side.
  - The mouse wheel and the **+** and **−** buttons zoom in **small steps**, so you can get the view just right.
  - Pan or zoom, and the page **opens on that view** next time.
  - **World** at the top brings back the whole world.
- Changes from v1.7.0-pre1 to pre32 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre32-2026-11-28).

### v1.7.0-pre32 (2026-11-28)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Spot Map: clock, grey line and Best DX.** ([#194](https://github.com/mm5agm/Icom_Web_Control/pull/194), [manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#96-spot-map-psk-reporter))
  - A **UTC clock** in the top bar.
  - **The grey line:** the night side of the Earth is shaded on the map, with a thin yellow line where the sun is rising or setting, and a sun where it is overhead. It moves with the time. **Grey line** at the top hides or shows it.
  - **Best DX** at the top of the right-hand side: your furthest station each way, the one that heard you and the one you heard, with band, time and distance. It follows **Last** and a band picked in the band panel. Click one to go to it on the map. **Best DX** at the top hides or shows it.
- Changes from v1.7.0-pre1 to pre31 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre31-2026-11-28).

### v1.7.0-pre31 (2026-11-28)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Spot Map: band panel.** A panel above the spot list shows, for each band, how many stations **heard you** (orange bar) and how many **you heard** (blue bar), over the **Last** time you picked. The busiest band stands out at a glance. ([#192](https://github.com/mm5agm/Icom_Web_Control/pull/192), [manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#96-spot-map-psk-reporter))
  - A station heard on two bands counts on both, so the bands can add up to more than the totals at the top.
  - **Click a band** to show only that band on the map, in the list and in the totals. Click it again, or **All bands**, to see every band.
  - **Bands** at the top hides or shows the panel, and is remembered like **List**. Drag the bar beside the map to resize the right-hand side.
- Changes from v1.7.0-pre1 to pre30 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre30-2026-11-27).

### v1.7.0-pre30 (2026-11-27)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **The radio menu file now saves the front panel too.** **Save radio menu to file** (Settings, IC-7300MK2) also saves every front panel setting IWC can read except the volume (AF GAIN) and the frequency. That's 27 settings:
  - receive: RF GAIN, SQL, AGC, PREAMP, ATT, IP+, NB, NR, the notches, TWIN PEAK;
  - transmit: RF POWER, MIC GAIN, COMP, MONITOR, VOX GAIN, ANTI VOX;
  - CW: KEY SPEED, CW PITCH, BK-IN, BK-IN DELAY.

  AGC is saved for the mode you are in, and PREAMP, ATT and IP+ for the band you are on. A save never changes mode or band. After a save the page says how many front panel settings were saved, and names any the radio didn't answer. See [Radio Menu](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#radio-menu) in the manual. ([#188](https://github.com/mm5agm/Icom_Web_Control/pull/188), [#189](https://github.com/mm5agm/Icom_Web_Control/pull/189), [#190](https://github.com/mm5agm/Icom_Web_Control/pull/190))
- **Loading a file.** Front panel settings are listed with the rest. Receive settings start ticked. Transmit and CW settings are marked TX and start unticked. AGC, PREAMP, ATT and IP+ load only when the radio is on the mode or band they were saved for. Files from an older IWC still load as before.
- **Reminder to save.** When IWC starts, a banner asks you to save if:
  - there is no saved file yet;
  - the newest file is 30 days old;
  - a front panel setting differs from it, for example *MONITOR LEVEL changed from 50% to 40%*.

  **Save now** saves straight away. The tray's **Exit** offers to save first if a setting changed while IWC was running.
- Changes from v1.7.0-pre1 to pre29 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre29-2026-11-27).

---

### v1.7.0-pre29 (2026-11-27)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Tune from JS8Call or WSJT-X no longer drops out straight away.** When a program keyed the radio through rigctld, IWC could answer its next "are you transmitting?" with a reading taken a split second before the key-up. The program took that as "not keyed" and released about 0.15 seconds later, so the Tune button went red with no power out. For a second after a program keys or releases the radio, IWC now ignores readings that disagree with what was asked. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51), [#186](https://github.com/mm5agm/Icom_Web_Control/pull/186))
- **IWC keeps trying to take the radio off transmit.** If the radio doesn't answer "stop transmitting", IWC now keeps sending it until the radio answers, and sends it first when the connection comes back. Before, it tried once and gave up, and rigctld's three-minute safety timer was stopped as well. Now the timer keeps running until the radio is back on receive. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51), [#186](https://github.com/mm5agm/Icom_Web_Control/pull/186))
- **New: Spot Map.** Who hears you and who you hear, on a world map and in a list, live from PSK Reporter. Made for a second monitor. Open it from **Menu → Receive → Spot Map**. See [Spot Map](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#96-spot-map-psk-reporter) in the manual. ([#185](https://github.com/mm5agm/Icom_Web_Control/pull/185))
- Changes from v1.7.0-pre1 to pre28 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre28-2026-11-25).

---

### v1.7.0-pre28 (2026-11-25)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **IWC no longer freezes while the radio is on.** Each time the radio sent something, Windows set aside a worker thread to hand it to IWC, and those threads took turns, one at a time. When the radio sent faster than they could finish, they piled up. Over a few hours more than a thousand could be waiting, so web pages, the poll loop and rigctld clients such as JS8Call had no threads left, and IWC froze with the PC idle. Turning the radio off cleared it. IWC now reads the radio on one thread of its own, which never queues. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51), [#183](https://github.com/mm5agm/Icom_Web_Control/pull/183))
- Changes from v1.7.0-pre1 to pre27 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre27-2026-11-24).

---

### v1.7.0-pre27 (2026-11-24)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **IWC starts faster on a busy PC.** IWC read its settings file from disk every time any part of it needed a setting, about twice a second and more while pages loaded, one read at a time. Some parts waited for the read to finish. On a PC already at full load those reads queued up, and IWC could take minutes to start and to open pages. IWC now keeps the settings in memory and reads the file again only when it changes. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))
- Changes from v1.7.0-pre1 to pre26 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre26-2026-11-24).

---

### v1.7.0-pre26 (2026-11-24)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **IWC no longer freezes while the scope is streaming.** Each burst of data from the radio started its own little job to read it. When several jobs started together, all but the first found nothing left to read and sat waiting half a second for bytes that never came. With the band scope sending fast, those waiting jobs piled up until IWC had none free for anything else: the spectrum and the controls stopped until the radio went quiet. Now only one job reads the radio at a time, and the others leave straight away. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))
- Changes from v1.7.0-pre1 to pre25 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre25-2026-11-23).

### v1.7.0-pre25 (2026-11-23)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **A launch button can't lose its name.** On Application Setup, an empty Button Name box shows the default name in grey, so it looked filled in, and saving it gave a Home button with no text: a thin red line. An empty name now means the default (WSJT-X, JTAlert, Log4OM, GridTracker, Fldigi, JS8Call), and settings already saved that way are mended when IWC starts. (Found in YWC: [YWC #420](https://github.com/mm5agm/Yaesu_Web_Control/issues/420))
- **The release date is the day the build was made.** About and Diagnostics showed a date set by hand (2026-11-05) on every pre-release since then.
- Changes from v1.7.0-pre1 to pre24 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre24-2026-11-23).

### v1.7.0-pre24 (2026-11-23)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **PC and IWC load on the Diagnostics page.** A new panel under Band scope delivery shows how busy the PC is, IWC's own share, and how long IWC's work waits for its turn to run, every 2 seconds. Underneath is a list of every freeze, busy spell and sleep since IWC started, the same lines pre23 added to the log. **If IWC froze or went slow, click Copy to clipboard and paste it into the GitHub issue or discussion**, so there's no need to find the log. See [Diagnostics](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#11-diagnostics) in the user manual. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))
- **A stuck USB serial driver can't freeze IWC.** Opening the radio's COM port used to hold IWC's lock on the port for as long as Windows took, with no time limit, and a driver that didn't answer could also tie up threads IWC needs for everything else. Now opening and closing the port each run on a thread of their own, and if the port hasn't opened within 3 seconds IWC gives up, says so in the log ("the USB serial driver isn't answering") and tries again later. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))
- Changes from v1.7.0-pre1 to pre23 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre23-2026-11-23).

### v1.7.0-pre23 (2026-11-23)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **The log says why IWC froze.** In one log the Radio page froze for 17 minutes with no radio or USB errors at all: IWC itself wasn't getting time to run. IWC now checks every second, from a thread of its own, how long its work has to wait. When the wait passes 2 seconds the log says "thread pool is starved", with how busy the whole PC was, how much of that was IWC, and how many jobs were waiting. It says "running again" when it recovers, with how long it lasted. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))
- **The log says when the PC was busy or asleep.** "The PC has been busy" when the whole PC has been over 90% for 10 seconds, and "calm again" when it drops. "IWC didn't run at all for N s" when the PC was asleep or paused.
- **The poll-loop watchdog runs on its own thread.** It used to stop reporting when IWC was starved, which is when it was needed. Its "Poll loop has made no progress" line now also gives the thread-pool figures.
- Nothing else changes; this release only adds log lines. Changes from v1.7.0-pre1 to pre22 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre22-2026-11-22).

### v1.7.0-pre22 (2026-11-22)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **High SWR alert.** When the SWR stays over your limit for 0.4 s while the radio is transmitting, a large red box appears at the top centre of every IWC page, pop-out windows included, with the reading in big numbers. It pulses while the reading is over the limit. After the transmission it stays, showing the peak and the time, until you click **Dismiss** or five minutes pass. Dismissing closes it in every tab. See [Transmit alerts](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#69-transmit-alerts-high-swr-high-alc) in the user manual. ([YWC Discussion #257](https://github.com/mm5agm/Yaesu_Web_Control/discussions/257))
- **High ALC alert.** The same box for ALC, but only in the DATA modes (USB-D, LSB-D, FM-D, AM-D), where the audio comes from the PC and too much of it makes a wide signal. Not in RTTY, SSB or CW.
- It works when N1MM, WSJT-X or any other program keys the radio, because IWC reads the meters itself. It only reads; it never transmits or changes the power. The log has a line when an alert starts and when it ends.
- **Settings → Transmit alerts** switches each alert on or off and sets the limits: SWR 2.5 : 1 and ALC 50% to start with. The same alert as Yaesu Web Control v2.5.6-pre20.
- Changes from v1.7.0-pre1 to pre21 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre21-2026-11-22).

### v1.7.0-pre21 (2026-11-22)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Pages keep loading when the radio half-answers.** IWC talks to the radio one request at a time. When the radio was slow or answered only some requests, each one could hold the line for up to half a second, so requests from the browser and from rigctld programs queued behind each other. A browser opens only a few connections to one address, so a long enough queue left pages that wouldn't load at all. Now a request from the browser or rigctld waits at most 1.5 seconds for its turn. If it can't get one, it's treated as a radio that didn't answer. Only IWC's own radio poll still waits as long as it takes. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))
- **No queue while the radio isn't answering.** When the radio's last 4 requests went unanswered and it has sent nothing for 2 seconds, requests from the browser and rigctld get "no reply" straight away, without queueing. IWC's radio poll keeps asking, and the first answer lets everything through again. Switching the radio on from the page still works, because that request is always sent. The log says "The radio hasn't answered" when this starts and "answering again" when it ends.
- **The log shows the queue.** When a request waits a second or more for the radio, or gives up, the log says "Slow bus" with how many were waiting and the longest wait, at most once every 10 seconds. This shows whether a slow page was waiting for the radio.
- Changes from v1.7.0-pre1 to pre20 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre20-2026-11-22).

### v1.7.0-pre20 (2026-11-22)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Log4OM shows the radio's frequency.** Log4OM's CAT Status stayed OFFLINE with IWC's rigctld, so it never showed the radio's frequency. Log4OM asks in Hamlib's extended format: `;V ?` once, then `+\get_vfo_info` for VFO A and VFO B every 0.6 s. IWC answered all of them with an error, so Log4OM stopped asking. IWC now answers the extended format exactly as Hamlib's own rigctld does, and takes the VFO off the front of commands when the program uses VFO mode, as Log4OM does. Log4OM shows the frequency and mode and can tune VFO A. A command aimed at VFO B is refused rather than applied to A. The same fix as Yaesu Web Control v2.5.6-pre19. See [Log4OM](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#93-log4om) in the user manual. ([#18](https://github.com/mm5agm/Icom_Web_Control/issues/18))
- **rigctld's one-letter commands match Hamlib.** Some of IWC's one-letter rigctld commands meant something different from Hamlib's: `x`, `z`, `r` and `c` were split, split frequency, RIT and XIT here, and `s`, `S`, `i`, `I`, `j` and `J` were missing. Programs using Hamlib's NET rigctl send the Hamlib letters, so split and RIT commands from them failed. They now mean what they mean in Hamlib.
- Changes from v1.7.0-pre1 to pre19 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre19-2026-11-21).

### v1.7.0-pre19 (2026-11-21)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **IWC no longer freezes until you pull the USB cable.** On some PCs IWC could lock up, often just after changing the View: the page stopped answering, the radio stopped updating, and only unplugging the radio's USB cable brought it back. If the USB serial driver stopped taking data, one write to the radio held a lock that every page request and rigctld command waited on. Those waits used up all of IWC's worker threads. Now nothing waits on that lock, and a write the driver hasn't finished after 2 seconds is abandoned. IWC then shows the radio as disconnected and keeps answering, and the log says "CI-V write to COMx didn't finish". Found from Paul VK2AHB's logs.
- **The log says where the radio poll got stuck.** "Poll loop has made no progress" now names the step: reading the meters, the RX controls, the scope stream and so on, not just "polling".
- Changes from v1.7.0-pre1 to pre18 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre18-2026-11-20).

### v1.7.0-pre18 (2026-11-20)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Segments on 2 m and 70 cm.** On the IC-9700 the Segment drop-down now works on 2 m and 70 cm. It offers CW, FT8, SSB and FM at your region's calling frequencies. Before, it showed "--" on those bands. Japan has CW and FM only for now. See [Band and Segment Selection](USER_MANUAL.md#59-band-and-segment-selection).
- **Linux and Docker: `/dev/serial/by-id` ports work.** IWC turned a `/dev/serial/by-id/...` CI-V port away as "not present", because Linux's port list only has `ttyUSB` names. In Docker, with only the by-id path passed in, the list was empty. IWC now accepts any by-id path that exists, and the Settings port list shows them. Not yet tried on a real Linux radio.
- Changes from v1.7.0-pre1 to pre17 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre17-2026-11-20).

### v1.7.0-pre17 (2026-11-20)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **IWC says why fldigi won't connect.** If fldigi, or any program that uses Hamlib, has the radio's own model (IC-7300 and so on) as its Rig with `localhost:4532` as the device, it sends raw CI-V to IWC's rigctld port, gets no answer and hangs up after about 4 seconds with "not responding". IWC's log now says so and names the fix: choose **NET rigctl** as the Rig. Found from Paul VK2AHB's log. See "fldigi (or another program) says not responding" in section 14 of the [user manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#14-troubleshooting).
- **rigctld follows Hamlib's layout exactly.** IWC's answer to Hamlib's `dump_state` was missing the ITU region line, so Hamlib read the radio's first receive range as the region and left it out of the radio's list. Programs connected anyway; now Hamlib sees the radio's full receive range. A command that arrives split across two network packets is now put back together instead of being misread.
- **IWC no longer exits while a browser is still open.** With **Automatically exit when no browser is connected** on, IWC shut down 30 seconds after the last browser connection ended. That included a browser that was still open but went quiet for a while, for example while the PC stalled over a USB dropout. Now only a tab that is really closed starts the countdown. You can still quit at any time from the tray icon: right-click it and choose **Exit Icom Web Control**.
- Changes from v1.7.0-pre1 to pre16 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre16-2026-11-19).

### v1.7.0-pre16 (2026-11-19)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **The version number is right again.** v1.7.0-pre13, pre14 and pre15 all called themselves "pre12" on the About page, in the tray and in the log, and the update notice kept offering pre15 to people who already had it. The version now comes from the release itself, so it can't fall behind. Found by Paul VK2AHB.
- Nothing else has changed since pre15. Changes from v1.7.0-pre1 to pre15 still need testing: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre15-2026-11-19).

### v1.7.0-pre15 (2026-11-19)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **The passband shading follows Twin PBT.** On the Radio panel, the pop-out spectrum and the RTTY Contest page, the shaded passband now moves with the radio's Twin PBT. Turn both knobs the same way and it slides; turn them opposite ways and it narrows to the part you still hear. It follows the radio's own knobs as well as IWC's, within a couple of seconds, and the Radio panel's TWIN PBT knob now follows the radio's knobs too. Tested on an IC-7300MK2. See Twin PBT in section 5.7 of the [user manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#57-receiver-controls).
- **RTTY Auto says when it ticks Rev.** When **Auto** finds a station sending with mark and space swapped and ticks **Rev**, it now says so in a sentence of its own, and suggests checking the Rev setting in your sending program if it's your own signal. When it unticks Rev, it says the station is sending the normal way round. Asked for by Bruce VK2RT in YWC.
- Changes from v1.7.0-pre1 to pre14 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre14-2026-11-19).

### v1.7.0-pre14 (2026-11-19)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **IWC now reconnects by itself after it loses the radio (#128).** When the radio stopped answering, IWC dropped the link and then got stuck closing the serial port. It never tried to reconnect, sat at 0% CPU with the display frozen, and took 10 seconds to exit. Now the port is closed in the background, and IWC tries to reconnect every 3 seconds until the radio answers again. The log says "Link dropped; trying to reconnect". If IWC ever stops making progress for 20 seconds, the log now says so and names the step it is stuck on. Tested by unplugging an IC-7300MK2's USB cable while IWC was running: IWC picked the radio up again a second after the cable went back in.
- Changes from v1.7.0-pre1 to pre13 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre13-2026-11-18).

### v1.7.0-pre13 (2026-11-18)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Spectrum: a Sharp look.** Pick how the spectrum is drawn. **Sharp**, now the default, draws it the way the audio waterfall does: a thin line with no smoothing, and a black, blue, yellow, red and white waterfall whose colours cover the same levels as the trace. On the Classic page it is **Look** beside Bright, for each VFO. On the Radio panel it is **Look** in each spectrum's SCOPE panel. The RTTY Contest page has a **SHARP** key on its scope row. **Classic** is the smoothed trace with a shaded area under it, still there to pick. **When to use Classic:** Sharp shows each signal crisply, and strong and medium signals stand out far more. Classic smooths the noise and keeps it nearly black, so the very faintest traces stand out a little better there. If you're hunting a weak DX station that could be in the noise, try Classic. Its smoothed trace is also calmer for watching SSB.
- Changes from v1.7.0-pre1 to pre12 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre12-2026-11-17).

### v1.7.0-pre12 (2026-11-17)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0

- **Slow starts and "Waiting for data" until the radio was switched off and on (#128).** When IWC connects it tells the radio to send its scope picture to the PC, and it never told the radio to stop. After IWC was closed from Task Manager, the radio carried on sending until it was switched off. On a radio with **CI-V USB Port** set to **Link to [REMOTE]**, which ignores commands that arrive while it is sending, the next start lost most of its questions. Now IWC stops any scope data that is already flowing before it does anything else, and stops it when it closes. It doesn't transmit.
- **The IC-9700 is no longer marked "under test" (#137).** An owner has confirmed receive and transmit on 2m and 70cm. IWC controls the Main band only. See section 15.10 of the [user manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid).
- Changes from v1.7.0-pre1 to pre11 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre11-2026-11-16).

### v1.7.0-pre11 (2026-11-16)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. The Docker image and Mac apps are rebuilt with the same changes.

- **MOD IN on the Radio panel (#144).** Choose where transmit audio comes from without going into the radio's menu. A press reads **DATA OFF MOD** (used in SSB, AM and FM) and **DATA MOD** (used in USB-D and LSB-D) from the radio and lists them; the one in use now says **(IN USE NOW)** and each current choice has a ✓. Pick MIC, USB, ACC, MIC,USB, MIC,ACC or LAN, and IWC sets it and reads it back to check. The source in use shows under the key. On the IC-7300MK2, the original IC-7300 (no LAN choice) and the IC-9700. It doesn't transmit. See section 5.20 of the [user manual](https://github.com/mm5agm/Icom_Web_Control/blob/develop/USER_MANUAL.md#520-radio-panel).
- Changes from v1.7.0-pre1 to pre10 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre10-2026-11-16).

### v1.7.0-pre10 (2026-11-16)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. The Docker image and Mac apps are rebuilt with the same changes.

- **Out of band in your own region, not Region 1 (#137).** IWC never read the **Band Plan / IARU Region** setting when deciding which band you're on, so it always used Region 1. Outside Region 1 that showed OOB on frequencies you're allowed: above 146 MHz on 2 m and outside 430–440 MHz on 70 cm in Region 2, or above 3.8 MHz on 80 m. The band buttons and Segment list now follow your region. Found by an IC-9700 owner in Region 2.
- **pre9 called itself pre8.** The title bar, About page and logs of v1.7.0-pre9 said v1.7.0-pre8, although it was pre9. This one says pre10.
- Changes from v1.7.0-pre1 to pre9 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre9-2026-11-15).

### v1.7.0-pre9 (2026-11-15)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. The Docker image and Mac apps are rebuilt with the same changes.

- **IC-9700: transmit is allowed (#137).** An owner has confirmed receive works on a real IC-9700, so IWC now sends it TX, CW text and keyer memories, voice commands that transmit and DTR paddle keying, as it does an IC-7300. Transmit hasn't been tried on a real radio yet: the first time, use a dummy load or an antenna you know is good, start at low power, and check that the radio goes back to receive when you release TX. The IC-7100 still doesn't transmit. [§15.10](USER_MANUAL.md#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid)
- **IC-9700: P.AMP is the internal preamp only (#137).** The radio reports both preamps in one value, and IWC was reading it as the IC-7300's P.AMP1 and P.AMP2. Now P.AMP shows and switches the internal preamp, and leaves an external preamp on or off as the radio has it.
- **A JS8Call button.** In **Application Setup**, a sixth card, **Application 6**, starts JS8Call from the top bar and turns green while it's running. It's off until you tick **Show**. Asked for by Paul VK2AHB. [§9.5](USER_MANUAL.md#95-js8call)
- **Settings says when changes aren't saved.** Change anything and a yellow bar at the bottom says so, with its own Save button. Leaving the page before saving asks first. [§6](USER_MANUAL.md#6-settings-page)
- Changes from v1.7.0-pre1 to pre8 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre8-2026-11-14).

### v1.7.0-pre8 (2026-11-14)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. The Docker image and Mac apps are rebuilt with the same changes.

- **IC-9700 support, under test (#137).** Choose **IC-9700 (under test)** in Settings. It is written from Icom's CI-V reference and has not been tried on a real radio, so please stay on receive. IWC works on the Main band only: when it connects it selects the Main band and the Main scope, and leaves the Sub band and satellite mode to the radio. The band buttons are 2m, 70cm and 23cm, and 23cm is in the band plans. The radio's own memories aren't read or written yet. On the radio, set **CI-V USB Port** to **Unlink from [REMOTE]** and **CI-V Baud Rate** to **115200**. [§15.10](USER_MANUAL.md#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid)
- **RTTY Contest has a SPOTS button and WF BRIGHT.** SPOTS, beside DX SPOTS, opens IWC's DX Spots window. WF BRIGHT, in the scope row, brightens the waterfall only, from OFF to +60 dB in 6 dB steps, and is kept for each receiver with REF and RANGE. Both were asked for by Bruce VK2RT for YWC.
- **A span list no longer shows a span the radio refused.** After you pick a span, the list goes back to the span the radio is actually sending.
- **The update notice no longer ends with a line about notes "below"** that it doesn't show.
- Changes from v1.7.0-pre1 to pre7 still need testing too: see the [release history](https://github.com/mm5agm/Icom_Web_Control/blob/develop/RELEASE_HISTORY.md#v170-pre7-2026-11-12).

### v1.7.0-pre7 (2026-11-12)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. The Docker image and Mac apps are rebuilt with the same changes.

- **Refine settles the scope's noise floor** so weak signals stand out. Each sweep the radio sends has a rough floor; Refine averages the last few, from **Raw** (as the radio sends them) to **5**. The default, **3**, follows a new signal in about two-thirds of a second, and **5** in about a second. Tuning doesn't smear the trace. On an IC-7300 MkII on 20m FT8, signals stood about half as high again above the floor at 3, and twice as high at 5. It is a slider beside Bright on Classic, and a **REFINE** list beside the span on Radio, its pop-out spectrum and RTTY Contest; all of them share one setting, kept on the server. [§5.4](USER_MANUAL.md#54-spectrum-display)
- Everything listed for v1.7.0-pre1 to pre6 below still needs testing.

### v1.7.0-pre6 (2026-11-11)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. The Docker image and Mac apps are rebuilt with the same changes.

- **The log says why a radio isn't found (#128).** When connecting gets no answer, the log now gives the port, the speed, the CI-V address that was asked and the bytes that came back, on the first miss and then about once a minute. Find my radio logs one line for each port and speed it tries. Before this the log showed only "Connecting..." lines.
- **Find my radio asks more slowly on a port that echoes (#128).** If bytes come back from a port but nothing answers, Find my radio asks again one question at a time. With CI-V USB Echo Back on, an IC-7300MK2 was seen throwing away anything that arrived while it was answering. A port that sends nothing back is skipped as before, so Find my radio takes no longer.
- Everything listed for v1.7.0-pre1 to pre5 below still needs testing.

### v1.7.0-pre5 (2026-11-10)

> **A pre-release.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. The Docker image and Mac apps are rebuilt with the same changes.

- **IWC finds radios that ignore the broadcast ID question (#128).** An original IC-7300 was seen answering nothing on the CI-V broadcast address while answering at its own address, 94, so IWC said "No radio answered" although other programs worked on the same COM port. If nothing answers on broadcast, connecting and Find my radio now ask at each model's default address (`B6`, `94`, `88`), and if there's still no identity reply, read the frequency there and take the model from the address that answered. All of these only read from the radio. Not yet tried on a radio that needs it: if you had "No radio answered" before, please try this build and say on #128 how it went.
- **Settings search finds Dry run,** the box in the Test this pack window that stops voice commands reaching the radio.
- Everything listed for v1.7.0-pre1 to pre4 below still needs testing.

### v1.7.0-pre4 (2026-11-06)

> **A pre-release, and the first with Linux, Raspberry Pi and Mac builds.** On Windows, download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build.
>
> **Off Windows these are for testing, and they have not yet been run against a real radio.** Follow [the step-by-step instructions](https://github.com/mm5agm/Icom_Web_Control/blob/develop/docs/pi-docker-testing.md), which start with setting USB SEND and USB Keying to OFF on the radio.

- **Docker image for Linux and Raspberry Pi** (amd64 and arm64): `ghcr.io/mm5agm/icom_web_control:v1.7.0-pre4`, or `:testing` for the newest pre-release. A 64-bit OS is needed on a Pi.
- **Mac apps** in this release's assets: `macos-arm64` for Apple silicon, `macos-x64` for Intel. They are unsigned. There is no Dock or menu bar icon, and the app quits with its last browser tab.
- **Radio control only off Windows.** The Voice, CW and RTTY audio pages and Remote Audio are not in these builds, and neither is Find my radio.
- **Off Windows, IWC opens no radio port until you confirm in Settings that the USB lines are off.** Opening a port there raises DTR and RTS and software can't stop it, so a radio set to key from those lines would transmit. After opening, IWC asks whether the radio is transmitting and reads the items back. If the radio is transmitting, or an item isn't OFF, or an answer doesn't come, it closes the port and says why. The IC-7100's manual lists no such items, so have an antenna or dummy load connected and watch the radio the first time.
- **Nothing changes on Windows** from this work. The panel doesn't appear there and Find my radio stays.
- Everything listed for v1.7.0-pre1, pre2 and pre3 below still needs testing.

### v1.7.0-pre3 (2026-11-05)

> **A pre-release, for Windows.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build. Linux, macOS and Docker are not in this build.
>
> **What needs testing:** everything listed for v1.7.0-pre1 and pre2 below, and now the voice confirm step. Use the Test this pack window in Settings with Dry run ticked, so nothing reaches the radio.

- **Voice commands that transmit now wait for "confirm".** Testing showed that a score can't keep a wrong word off the air: "transmission" scored 0.92 as "transmit on". So "transmit on", "tune antenna" and any custom macro that keys the radio now ask *"Are you sure?"*, and only go ahead if you say "confirm" within 6 seconds. Any other command, or saying nothing, drops it and the radio stays on receive. Both need a score of 0.85 or better. "Stop transmitting" still works straight away.
- **"Key transmitter" is no longer a voice phrase,** including in phrases you have already saved. "Transmit on", "start transmitting" and "transmit now" remain.
- **The test window's Trace is easier to read.** No more "Heard heard", and a refused or unrecognised phrase no longer shows the previous phrase and score beside it.

### v1.7.0-pre2 (2026-11-05)

> **A pre-release, for Windows.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build.
>
> **What needs testing:** everything listed for v1.7.0-pre1 below, and now the voice test window:
>
> - **IC-7300 and IC-7300 MkII owners:** does everything still work as it did in v1.6.0?
> - **IC-7100 owners:** choose "IC-7100 (under test)" in Settings. Section 15.9 of the manual has the setup. Try connecting, tuning, band and mode changes, meters and reading memories. **Stay on receive. Don't press transmit, Tune or the CW keys on an IC-7100**, because those commands have never reached a real one.
> - **Voice control:** in Settings > Voice Control > Test this pack, leave Dry run ticked, hold Hold to speak and say a command. The Trace shows what was heard and how sure the recogniser was. Does "transmit on" need a clear phrase, without the other commands getting harder to use?

**This build fixes the voice test window. Everything else is as v1.7.0-pre1.**

- **Test this pack works.** Hold to speak did nothing, in every earlier version as well, so no phrase could be tried out there.
- **A dry run stays dry when you let go.** Letting go of the button used to end the dry run straight away, but the recogniser carries on with what it is still hearing. A command finishing just after you let go would have gone to the radio for real. The dead button meant this could not happen until now, and it is fixed before the button came back to life.
- **If the speech recogniser fails to start, the window says so** in the Trace, rather than claiming to be listening.

---

### v1.7.0-pre1 (2026-11-05)

> **A pre-release, for Windows.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The Download link at the top of the README still points at v1.6.0, which is the current full release, so you have to come to the releases page for this build.
>
> **What needs testing:**
>
> - **IC-7300 and IC-7300 MkII owners:** does everything still work as it did in v1.6.0? A lot changed underneath, so please say if anything has got worse.
> - **IC-7100 owners:** connecting, tuning, band and mode changes, meters and reading memories. **Stay on receive. Don't press transmit, Tune or the CW keys on an IC-7100, and don't use voice commands that transmit.** Those commands have never reached a real IC-7100.
> - **Voice control:** with Dry run on, do the commands that transmit now need a clear phrase, without getting in the way of the others?

**The headline is the IC-7100, under test.**

- **IC-7100 added to Settings, as "IC-7100 (under test)".** It is written from Icom's manual and has only run against a simulated radio. Nothing has been tried on a real IC-7100, so this build is a first look, not support for that radio. The Settings page lists what to check on the radio, and section 15.9 of the manual explains the rest.
- **What it does on an IC-7100:** its bands and modes including 2m and 70cm, the controls it has, and power, preamp and attenuator that follow the radio on each band. Controls it lacks are hidden. It reads the radio's memory channels (495 in 5 banks) but can't write them yet.
- **What it can't do:** the IC-7100 sends no band scope over CI-V, so the Spectrum panels stay empty. RTTY Contest and the other views built around the scope are still offered for now; sorting those out is later work.
- **Windows only.** This build is for Windows. Linux, macOS and Docker builds are being worked on and are not part of this release.

**Also in this build:**

- **Voice commands that transmit need a much clearer match.** Saying "transmit on", starting a tune, or a macro that keys the radio now needs far more confidence than other commands, so a misheard word is much less likely to put you on the air. If the match isn't clear enough you'll hear "Not transmitting, not heard clearly". Commands that stop transmitting are as easy as before. Dry run follows the same rule. The new level is a first estimate and hasn't been tried on the air, so tell me if it refuses too often.
- **A search box on the Settings page.** It finds a setting by its name, by words in its help text, or by a word you might try for it, and takes you straight to it. Each setting also has its own link.

---

### v1.6.0 (2026-11-03)

> **A full release.** Download `Icom_Web_Control_Setup.exe` below and install it over the top — nothing to uninstall first, and your settings, memories, calibration and voice phrases are all kept. It includes everything in the v1.6.0 pre-releases, whose notes are in [RELEASE_HISTORY.md](RELEASE_HISTORY.md). Like v1.5.0 it is unsigned, and Edge or Defender may flag it; the README's Windows Security section says what to do.

**The headline is RTTY Contest and the CW Paddle.**

- **RTTY Contest, a GUI for RTTY contesting** *(still being tested)*. Only what a contest RTTY operator uses, on one screen: the frequency, band keys that land on each band's RTTY spot, the radio's scope over its waterfall, and the RTTY tuner docked at the side with its decoded text. **MODE** holds the radio in the RTTY mode you choose and turns amber when it is in another. A tuning dial (outer ring for big steps, inner knob for small ones) shares a place with the decoded text. **MEM** lists your memories, **MONI** sets the monitor, **WIDTH** and **AUTO** set the filter, and **FIXED** holds the spectrum still and turns a page at the edge. **MENU** opens Settings and the other pages in a new tab, and the page has its own theme list. Each part pops out into a window of its own, and named layouts put every window back on its own monitor. It is the page from Yaesu Web Control, shared between the two apps, and much of it came from Bruce VK2RT's testing there. Receive only: transmit from your logger, or from MMTTY. User Manual, [§5.21](USER_MANUAL.md#521-rtty-contest).

- **CW Paddle** *(new and still being tested)*. Send CW from your own paddle when you operate the radio remotely. The paddle goes into a USB adapter that shows up as a MIDI device: a **HaliKey MIDI**, or an **ESP32-S3 board** that you program from the page with one button. The keyer and sidetone run in the browser, and IWC keys the radio by DTR: through the CI-V port on an original IC-7300, or the second USB port on an IC-7300MK2. It starts in dry run every time, so you can practise without transmitting; choosing a key line can put the radio in transmit at once. What you send shows in the CW Send log, on lines tagged *paddle*. **Enable HTTPS** in Settings lets a browser on another computer use the adapter. Tested in Yaesu Web Control on an FTdx101MP; it has not yet keyed an IC-7300, so please tell me how it goes. At the radio, plug the paddle into its KEY jack as usual. User Manual, [§21](USER_MANUAL.md#21-cw-paddle).

- **RTTY.** Settings → **RTTY mode** chooses RTTY-L, RTTY-U, DATA-L or DATA-U, and the tuner goes to that exact mode and holds it. In RTTY-R the tones are the right way up now; **Auto** never changes the radio's RTTY menu shift; **From radio** and **Auto** stay in the heading with **Tones only**; and the scope's arms straighten at the same dial setting. IWC keeps the tuner's last Mark and Shift. User Manual, [§20](USER_MANUAL.md#20-rtty).

- **Radio power at start and exit.** **Turn the radio on when Icom Web Control starts** (on by default) and **Turn the radio off when Icom Web Control closes** (off by default), in Settings.

- **Save in the CW Reader.** A **Save** button writes the text in the panel to a `.txt` file headed with the UTC time. Asked for by diane903 ([Discussion #86](https://github.com/mm5agm/Icom_Web_Control/discussions/86)). User Manual, [§18.5](USER_MANUAL.md#185-the-panel-controls).

- **X-Watch.** An **X-Watch** key beside the **Listening** badge, and an **X-WATCH** key on the Radio panel, switch cross-band watch on and off, so the peek no longer chops a QSO, and carry the peek interval. With X-Watch off the useless watch panel is hidden, and with it on and the VFOs on different bands the watch pane shows its trace without the empty waterfall. User Manual, [§5.4](USER_MANUAL.md#54-spectrum-display).

- **Radio panel.** A **VOICE** key for voice control. A corner grip scales the panel to any size, and the main dial spins like a weighted knob (the idea is from the tuning dial in Brian Clark's IC-7300-Scope). The pop-out spectrum window tunes on a click or the mouse wheel and has the **SCOPE** settings on each pane. The other VFO's passband has its real width, and the **FILTER** key shows the slot and its width. User Manual, [§5.20](USER_MANUAL.md#520-radio-panel).

- **Views and menus.** One **Views** list on every page, and IWC starts in the view you used last. The Experimental UI has a **Menu**, and Fabio Valente's (CS7CDC) dark look and panels from Yaesu Web Control. A shortcut can open IWC straight on a page, e.g. `Icom_Web_Control.exe rtty-contest`. User Manual, [§5.1](USER_MANUAL.md#51-top-bar), [§5.19](USER_MANUAL.md#519-experimental-ui).

- **The radio's own menu to a file, and back (IC-7300MK2).** Settings → **Radio Menu** saves all 270 items of the radio's SET menu to an `.ini` file and loads a file back, sending only the items you tick. Items that affect transmitting start unticked. **Export full backup** saves into a Backups folder. User Manual, [§6.6](USER_MANUAL.md#66-backup--restore).

- **Fixed:** a radio reply with an extra FE byte in front was thrown away; cross-band watch never ran from the Radio panel; a popped-out CW or RTTY window was drawn twice; in USB-D and LSB-D the Radio panel drew the passband centred on the dial; the readout under the mouse went stale while the dial moved; a pop-out window on a short screen never kept its size; the VOX and PROC buttons did not follow the radio.

### v1.6.0-pre9 (2026-11-02)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre8, pre7, pre6, pre5, pre4, pre3, pre2 and pre1 below.
>
> **What needs testing:** on RTTY Contest, the theme list and the MODE list.

- **RTTY Contest has its own theme list**, beside LAYOUT. It used to take the Radio panel's theme; it still starts from it, but a theme picked here is kept for this page alone. [§5.21](USER_MANUAL.md#521-rtty-contest).
- **The MODE list on RTTY Contest is labelled**, and turns amber when the radio is in a mode outside the four RTTY ones, such as CW from the last time it was used, so it is clear where to change it.

### v1.6.0-pre8 (2026-11-02)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre7, pre6, pre5, pre4, pre3, pre2 and pre1 below.
>
> **What needs testing:** on RTTY Contest, **MEM** and **MONI**, swapping the dial and the decoded text, and popping each out. IWC switching the radio on when it starts.

- **From Yaesu Web Control v2.5.4-pre13 and pre14, as Bruce VK2RT asked:** on RTTY Contest, a **MEM** key beside **BANDS** lists your memories, and a click tunes the VFO on screen; the list scrolls when there are more than fit. **MONI**, under INNER on the tuning dial, switches the radio's monitor on and off and sets its level. It is kept in the browser, on unless you turn it off, and put back each time the page opens. It doesn't transmit. User Manual, [§5.21](USER_MANUAL.md#521-rtty-contest).
- **The tuning dial and the decoded text share one place** under the tuner, with a **VFO WHEEL** heading. **DECODE** and **VFO WHEEL** swap them, each has its own **POP OUT**, and there is no DOCK left on the page. The dial speeds up when dragged fast and runs on when let go mid-spin. Its box reaches the bottom of the window. The tuner's key reads **RTTY TUNER**.
- **Radio power at start and exit.** Settings has **Turn the radio on when Icom Web Control starts** (on by default) and **Turn the radio off when Icom Web Control closes** (off by default).

### v1.6.0-pre7 (2026-10-31)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre6, pre5, pre4, pre3, pre2 and pre1 below.
>
> **What needs testing:** on RTTY Contest, the **MENU** key, a **WIDTH** you set being kept, **AUTO** beside WIDTH, the tuning dial, **FIXED** turning a page at the edge, and the tuner starting in the exact RTTY mode chosen in Settings.

- **More from Bruce VK2RT's testing on RTTY Contest.** A **MENU** key beside **VIEWS** opens Settings, the setup pages, the manual and About in a new tab. **FIXED** holds the spectrum until the passband reaches the edge of the screen. User Manual, [§5.21](USER_MANUAL.md#521-rtty-contest).
- **From Yaesu Web Control v2.5.4-pre8:** a **WIDTH** you set while the tuner is open is kept for that mode and not undone when it closes, and **AUTO** beside WIDTH goes back to the tuner's own width. IWC keeps the tuner's last Mark and Shift so every window starts from them. A shortcut can open IWC straight on a page, e.g. `Icom_Web_Control.exe rtty-contest`.
- **From Yaesu Web Control v2.5.4-pre9:** a tuning dial on RTTY Contest, under PWR and WIDTH: the outer ring tunes VFO A in big steps and the inner knob in small ones, each with its own step list. Tune off the edge of a FIXED spectrum and the passband comes back near the other edge, so you carry on tuning the same way.
- **The tuner starts in the exact RTTY mode you chose**, the other sideband included (RTTY-U to RTTY-L, DATA-U to DATA-L). [§20.9](USER_MANUAL.md#209-what-the-tuner-changes-on-your-radio).

### v1.6.0-pre6 (2026-10-29)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre5, pre4, pre3, pre2 and pre1 below.
>
> **What needs testing:** the CW Reader's **Save** button; the RTTY Contest view; and on the Radio panel, popping the CW or RTTY window out and pressing its key again.

- **Save in the CW Reader.** A **Save** button writes the text in the panel to a `.txt` file headed with the UTC time. In Chrome and Edge on the radio's PC it opens a Save dialog in the folder you used last time. For a whole session, IWC already writes every session to a transcript file as it decodes, in `%APPDATA%\MM5AGM\Icom Web Control\CW Transcripts\`. Asked for by diane903 ([Discussion #86](https://github.com/mm5agm/Icom_Web_Control/discussions/86)). User Manual, [§18.5](USER_MANUAL.md#185-the-panel-controls), [§18.9](USER_MANUAL.md#189-transcripts).
- **RTTY Contest, a GUI for RTTY contesting.** Only what a contest RTTY operator uses, on one screen: the frequency, band keys that land on each band's RTTY spot, the radio's scope over its waterfall, and the RTTY tuner docked at the side with its decoded text. Each part pops out into a window of its own, and named layouts put every window back on its own monitor. Receive only. Pick it from **Views**, or go to `/rtty-contest`. User Manual, [§5.21](USER_MANUAL.md#521-rtty-contest).
- **Choose your RTTY mode.** Settings → **RTTY mode** is RTTY-L, RTTY-U, DATA-L or DATA-U, and the tuner puts the radio in it and holds it there while it is open. [§6.8](USER_MANUAL.md#68-rtty-tuner).
- **RTTY fixes from testing:** RTTY-R had the tones the wrong way up; **Auto** no longer changes the radio's RTTY menu shift; **From radio** and **Auto** stay in the tuner heading with **Tones only**; the scope's arms no longer lean when on tune.
- **Radio panel:** a popped-out CW or RTTY window is no longer drawn a second time on the panel when you press its key; the key brings the window to the front. The duplicate ⇱ inside those windows has gone (use **⇱ WINDOW**), the panel close **×** is red, and the version is shown. User Manual, [§5.20](USER_MANUAL.md#520-radio-panel).

### v1.6.0-pre5 (2026-10-26)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre4, pre3, pre2 and pre1 below.
>
> **What needs testing:** the **Views** list, and IWC starting in the view you used last; and on an IC-7300MK2, saving the radio's menu to a file and loading it back.

- **One Views list on every page.** Classic, Experimental and Radio are now picked from a **Views** list in the top bar, the same on all three, with the one you are on highlighted. IWC starts in the view you opened last. User Manual, [§5.1](USER_MANUAL.md#51-top-bar).
- **A Menu on the Experimental UI.** Settings, Memories, the manual and the other pages are under **Menu**, each opening in a new tab so the workspace keeps running behind it. The Radio panel's **MENU** key lists the same pages. On the Classic page they stay as links along the top bar, which a screen reader now announces as **Site pages**.
- **Save the radio's own menu to a file, and load it back (IC-7300MK2).** In Settings, **Radio Menu**: **Save radio menu to file** reads all 270 items of the radio's SET menu into an `.ini` file that reads in Notepad. **Change radio settings…** changes items one at a time. **Load this one** shows what a saved file would change and sends only the items you tick, reading each one back. Items that affect transmitting start unticked, and the CI-V, network, date and time items are never loaded. This is not the same as **Backup & Restore**, which saves IWC's own settings; the manual has a table of the differences. User Manual, [§6.6](USER_MANUAL.md#66-backup--restore).
- **Export full backup saves into a Backups folder**, `%APPDATA%\MM5AGM\Icom Web Control\Backups`, and the page has **Open that folder** and **Download a copy**.
- **Fixed: a radio reply that started with an extra FE byte was thrown away.** IWC read the extra byte as the address, decided the reply was not for it, and the command timed out. It now ignores any extra FEs before a reply.

### v1.6.0-pre4 (2026-10-23)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre3, pre2 and pre1 below.
>
> **What needs testing:** the pop-out spectrum window: clicking and turning the mouse wheel on it, and the watch pane with X-Watch on and the VFOs on different bands.

- **The pop-out spectrum window tunes like the Radio panel.** Click it to tune there, and turn the mouse wheel to move the dial by the panel's **STEP** a notch. A line and a readout follow the mouse and show the frequency a click would send. Each pane has the panel's **SCOPE** settings beside **HOLD**, the window can be resized from its corner, and the text is larger and readable in every theme. User Manual, [§5.20](USER_MANUAL.md#520-radio-panel).
- **The cross-band watch shows its trace without the waterfall.** A watch VFO on another band only gets one scope sweep per X-Watch peek, so its waterfall was a near-empty box. With X-Watch on and the VFOs on different bands, that pane now shows its trace on its own, and in the pop-out window the other pane takes the room. While it waits for the next peek it says **Waiting for data** rather than that it is out of range. The Radio panel's main dial now shows **A** or **B** for the VFO it tunes.
- **The other VFO's passband has its real width.** The radio only reports the IF width of the VFO in use, so the other VFO's passband was a hairline until you selected it. IWC now learns each filter slot's width per mode, reads it during each cross-band peek, and, with X-Watch on and both VFOs on one band, borrows the receiver once for about a tenth of a second when it can't know it any other way. User Manual, [§5.20](USER_MANUAL.md#520-radio-panel).
- **The Radio panel's FILTER key shows the slot and its width**, and the labels under the keys are drawn in each key's own colour, so they can be read on the dark keys.
- **A corner grip scales the Radio panel.** Drag it to any size; the size picker lists it as a percentage and keeps it.
- **The manual explains the passband shading**: where the shaded passband sits for each mode, and why it can sit above or below the dial. User Manual, [§5.20](USER_MANUAL.md#520-radio-panel).
- **Fixed: in USB-D and LSB-D the Radio panel drew the passband centred on the dial**, where the pop-out window drew it on the correct side. Both now agree.
- **Fixed: the readout under the mouse went stale while the dial moved.** With the mouse held still over the spectrum, the readout now keeps showing the frequency under it as the trace moves, on the Radio panel and in the pop-out window.
- **Fixed: a pop-out window on a screen too short for it never kept its size**, and opened at the default size every time, which didn't fit either. It now keeps the size you gave it.

### v1.6.0-pre3 (2026-10-22)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre2 and v1.6.0-pre1 below.
>
> **What needs testing:** the X-Watch key with pseudo-dual on, especially switching it off and on during a QSO.

- **An X-Watch key switches cross-band watch, so the peek no longer chops a QSO.** With pseudo-dual on and VFO B on another band, IWC briefly retunes the receiver every few seconds to refresh the watch panel, and your audio dips each time. Switching that off used to mean a trip to Settings. Now there is an **X-Watch** key beside the **Listening** badge on the Classic page, on whichever panel you are hearing, and an **X-WATCH** key on the Radio panel. One click stops the peek within about a second, and another starts it again. The key shows the interval in use, such as **X-Watch 15 s**, or **X-Watch Off**. User Manual, [§5.4](USER_MANUAL.md#54-spectrum-display) and [§5.20](USER_MANUAL.md#520-radio-panel).
- **The peek interval is on the X-Watch key, and both settings have left Settings.** The arrow beside **X-Watch** (or the **X-WATCH** list on the Radio panel) offers 5 s to 60 s. **Allow cross-band watch** and **Cross-band peek interval** are no longer in Settings, and the values you had are kept.
- **With X-Watch off, the useless watch panel is hidden.** With cross-band watch off and the VFOs on different bands, the watch panel could only say *This VFO is outside the scope span*. Now only the VFO you are hearing is shown, on the Classic page, the Radio panel and its pop-out spectrum window. The watch panel comes back when you switch X-Watch on or put both VFOs on one band, and your own choice of view is kept. Same-band watch is unaffected.
- **Fixed: cross-band watch never ran from the Radio panel.** The watch spectrum on the Radio panel stayed at *off-screen* unless a Classic page happened to be open as well. It now refreshes from the Radio panel and its spectrum window too.

### v1.6.0-pre2 (2026-10-20)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build. It includes everything in v1.6.0-pre1 below.
>
> **What needs testing:** voice control from the Radio panel.

- **The Radio panel has a VOICE key for voice control.** Until now the only way to use voice control was the mic button on the Classic page. With voice control switched on, the Radio panel has a **VOICE** key next to **MONI**. Hold it down while you speak a command and let go when you have finished; the command works on the selected VFO. While it listens the key lights and shows **LISTENING**, then shows what it heard. User Manual, [§5.20](USER_MANUAL.md#520-radio-panel).

### v1.6.0-pre1 (2026-10-20)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top. You don't need to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.5.0, which is the current full release, so you have to go to the releases page for this build.
>
> **What needs testing:** the Experimental UI's new panels on your own radio. Please report anything that works on the Classic page but not here, and say which page you were on.

- **The Experimental UI gets Fabio Valente's (CS7CDC) dark look from Yaesu Web Control.** In v1.5.0, **Experimental UI** showed the light Classic controls in dock panels. It is now dark, and the panels are rebuilt the way Fabio laid them out for YWC:
  - The toolbar is a strip across the top.
  - **Levels** has POWER, MIC, PROC and MONI keys.
  - **VFO Actions** has A↔B, B→A, A→B, Split and +5k.
  - **Buttons** has ATU, Tune, FM Rep, VOX and the keys that open the CW, RTTY, DX and Voice panels.
  - **Linear Meters** shows PWR, SWR, COMP, ALC, IDD and VDD as bars beside the Spectrum.
  - **VFO A** and **VFO B** are three-column cards, each with a bar S-meter.

  They are still the Classic page's own controls underneath, so they behave as they do there, and the Classic page itself is unchanged. If you rearranged **Default** in v1.5.0, it starts again from the new arrangement. User Manual, [§5.19](USER_MANUAL.md#519-experimental-ui).
- **Fixed: the VOX and PROC buttons did not follow the radio.** Switching VOX or the speech processor on at the radio, or from another page, left IWC's buttons showing the old state. They now follow the radio, on Classic and in the Experimental UI.
- **The Windows Security section of this README explains the Defender warning.** Edge and Defender flagged v1.5.0 as `Trojan:Win32/Wacatac.B!ml`, which is a false positive, and it has been reported to Microsoft. That section now explains how to check the download and keep it. This build is unsigned in the same way and may be flagged too.

### v1.5.0 (2026-10-18)

> **A full release.** Download `Icom_Web_Control_Setup.exe` below and install it over the top — nothing to uninstall first, and your settings, memories, calibration and voice phrases are all kept.

**The headline is three ways to run the radio.** Classic is unchanged and is still where IWC opens; the Experimental UI and the Radio panel are new, and the top bar of each reaches the other two.

- **The Radio panel.** **Radio** in the top bar opens the IC-7300 laid out like the front of a transceiver, at `/radio`: meter and keys down the left, VFO-A and VFO-B over the radio's own band scope, the main dial and the knobs, and windows for CW, RTTY, memories, DX spots, meters and receive setup that drag, resize, tear off and pop out onto a second screen. **M▸VFO** and **VFO▸M** work with the radio's own 99 memory channels, the CW keyer's speed and pitch step with the mouse wheel, and there are six colour themes, including Night (red) for operating in the dark. It is the panel from Yaesu Web Control, shared between the two apps. User Manual, [§5.20](USER_MANUAL.md#520-radio-panel).

- **The Experimental UI.** The main page as a workspace of panels — Toolbar, Clarifier, Meters, Spectrum, VFO A and VFO B — that you can drag, dock side by side or as tabs, resize, hide and pop out, with named layouts saved in IWC. It is the Classic page's own controls rearranged, not a copy, so everything behaves as it does there. The workspace is Fabio Valente's (CS7CDC), from Yaesu Web Control. User Manual, [§5.19](USER_MANUAL.md#519-experimental-ui).

- **The RTTY panel decodes.** What was the RTTY Tuner is now one **RTTY** panel: the crossed-ellipse tuner beside a **Decode** pane printing the text. **Auto** listens for four seconds and reports the shift and speed it actually measured — not the nearest entry on the radio's short list — and refuses rather than guesses when what it heard does not add up; when it is confident it tunes the signal in. The panel sets the radio up for RTTY and puts your mode and filter back when you close it, and **RTTY Contest Mode** in Settings leaves just the tuner for use beside a logger. **Send** is greyed out and does not transmit. User Manual, [§20](USER_MANUAL.md#20-rtty).

- **CW Auto, and a CW Reader that prints less junk.** **Auto** in the CW Reader moves the dial so the station you are hearing sits on your pitch and sets the filter for the speed it is sending, through Reader Mode so **Stop** puts your filter back. The reader also splits characters the sender ran together, judges word gaps at the current speed, and no longer prints the stray E, I and T that noise produces between overs. User Manual, [§18.7](USER_MANUAL.md#auto-tune-the-station-in-for-you).

- **Keyboard shortcuts on the main page.** Single keys for tuning, bands, modes, IF width, filter slot, span and the panels, on Classic and the Experimental UI — the same keys as Yaesu Web Control. Press **?** for the list. User Manual, [§13](USER_MANUAL.md#13-keyboard-shortcuts).

- **"Set it up" buttons.** When the CW Reader has no audio device, or the DX Spots list has no cluster, the message now has a button that opens a small window for just that setting, instead of sending you off to find it in Settings. User Manual, [§18.3](USER_MANUAL.md#183-choosing-the-audio-device), [§5.17](USER_MANUAL.md#517-dx-spots-list).

- **A test log you can send me.** **Diagnostics → Start fresh test log**, do the test, then **Download test log**: you get just that test's part of the log, ready to drag into a GitHub issue. User Manual, [§11](USER_MANUAL.md#11-diagnostics).

- **Fixed: closing a pop-out could shut IWC down with the Radio panel still open.** IWC only counted pages that sent a regular "still here" signal, and the Radio panel did not send one — so with the Radio panel open and one pop-out window, closing the pop-out stopped the app 30 seconds later. Every open page now counts.

- **Fixed: the MIC gain slider did not follow a change made elsewhere.** Moving it on the Radio panel, or in another tab, left the Classic and Experimental sliders where they were. They now follow. The IC-7300's own MIC knob still does not reach IWC: nothing reads the radio's mic gain yet.

### v1.4.0 (2026-10-07)

> **A full release.** Download `Icom_Web_Control_Setup.exe` below and install it over the top — nothing to uninstall first, and your settings, memories, calibration and voice phrases are all kept.

**The headline is pop-out windows**: the panels you want to keep an eye on, on whatever screen you want them, at whatever size.

- **Pop-out windows for a second monitor.** The CW Reader, CW Send, RTTY Tuner, Twin PBT and DX Spots list each have a **↗** button that opens them in a browser window of their own. Drag that window to a second monitor, size it how you like, and the panel keeps working in it — a pop-out holds IWC open by itself, exactly as the main page does, so the app will not shut down just because the main tab is not the one you are looking at. **Reattach** brings the panel back into the page, and it comes back at the size you had made the window rather than snapping back to the old dialog size. User Manual, [§5.18](USER_MANUAL.md#518-pop-out-windows).

- **The CW Reader and RTTY Tuner get out of the way when the mode changes.** The reader closes itself outside CW, and the tuner outside RTTY, DATA and SSB — but only once the new mode has held for **two seconds**, so spinning through the band stack or passing through another mode on the way does not shut them. A panel that has been popped out **pauses instead of closing**, because closing somebody's second-monitor window out from under them is not a favour. User Manual, [§18](USER_MANUAL.md#18-cw-reader), [§20](USER_MANUAL.md#20-rtty).

- **The RTTY Tuner can be resized, and shrunk to almost nothing.** Drag it to whatever size suits, and **Tones only** hides the controls and the status line so the crossed ellipse alone is left — small enough to tuck into a corner of the screen and still tune by. User Manual, [§20](USER_MANUAL.md#20-rtty).

- **CW Send refuses to send in the wrong mode.** Ask it to send while the transmit VFO is in SSB and it says so plainly, **keeps the line you typed** in the box rather than throwing it away, and offers to switch the VFO to CW for you. User Manual, [§19.1](USER_MANUAL.md#191-sending-a-line).

- **The spectrum panel is no longer a fixed 280 pixels tall.** On a 4K monitor it was a stripe. Its control bar now has a **Height** setting from 50% to 300%, and there is a grip along the bottom edge that can be dragged — or driven with the arrow keys — to anything from 40 to 1000 pixels. The height is remembered per VFO. User Manual, [§5.4](USER_MANUAL.md#54-spectrum-display).

- **Movable windows now sit on top of the page, and the one you last touched is in front.** Dragging the CW reader or the RTTY tuner over the meters or the spectrum used to let parts of what was underneath show through it, and when two of them overlapped the one further down the page always won regardless of which you were using. Both are fixed: every movable window is drawn above the page, and clicking or opening one brings it to the front.

- **Fixed: folding the VFOs away with the Scope off stranded the page.** Fold the VFO panels, switch the **Scope** off, and you were left with no VFO panels and no button to bring them back — the **VFOs** button lives in the spectrum panel's header, which the Scope switch collapses along with everything else in it. The only way out was turning the Scope back on. The panels now return when the scope goes away, and reloading with the Scope already off starts with them showing.

- **Fixed: clicking a RTTY segment on 20, 15 or 10 m set RTTY-R instead of RTTY.** Reversed RTTY hands the radio's own decoder mark and space the wrong way round, so it decoded nothing at all on a signal that was tuned perfectly well. Twelve band-plan entries carried the wrong mode, across all four regions.

- **Fixed: the DX Spots list opened where you could not see it.** On the main page its remembered position was below the bottom of the window, and the page does not scroll that far — so pressing the button appeared to do nothing whatsoever. It now opens across the top of the window, and a position remembered from a larger screen is brought back into view. A click on the gap between the **All bands** switch and its label now flips the switch, too.

- **Fixed: the CW Reader's Tune switch was never remembered** and came back off on every page load. It now stays as you left it.

- **Fixed: the Twin PBT dialog went stale.** It showed where the radio's knobs were when it opened and never looked again, so turning them at the radio left the dialog describing something that was no longer true. It re-reads whenever you come back to it.

- **Fixed: a page left open but untouched could have the app shut down underneath it.** The About page, say, left open in a tab — after a quiet spell it stopped counting as connected, IWC shut itself down, and the next click gave *connection refused*. Every page now keeps its connection alive the same way, with longer timeouts at both ends.

- **Fixed: the spectrum's sliders and resize grip were hard to see.** The Range, Speed and Bright sliders had a faint track that all but vanished on the dark panel, and the keyboard focus ring on the resize grip disappeared against the VFO card beneath it. The sliders are now drawn like the Notch slider, and the grip is lighter, with a larger mark and an amber focus ring.

### v1.3.0 (2026-09-25)

> **A full release.** Download `Icom_Web_Control_Setup.exe` below and install it over the top — nothing to uninstall first, and your settings, memories, calibration and voice phrases are all kept. Everything that was in the v1.2.0-pre1 pre-release is in this build as well, so if you were waiting for the finished version, this is it.

**The headline is the RTTY Tuner**, and it is here in time for the CQ WW RTTY contest this weekend.

- **RTTY Tuner — the crossed ellipse, in the browser.** A **RTTY Tune** button on the main panel opens the classic crossed-ellipse tuning scope: two narrow filters listen to the radio's receive audio, one on the mark tone and one on the space tone, and each draws its own line. On tune you get a clean upright cross; off tune the arms lean and open out. It is a tuning aid and nothing else — it does not transmit, and it does not decode. **You already have a decoder**: the IC-7300 decodes RTTY on its own screen under **MENU » RTTY DECODE**, with no PC involved, and MMTTY and fldigi are tuned exactly the same way. What this gives you is the ability to put a signal on its tones from the browser without leaning over to watch the radio's own display. The scope itself is shared code with my Yaesu app, so both draw an identical figure from identical audio. User Manual, [§20](USER_MANUAL.md#20-rtty).

- **Mark and Shift stay in step with the radio, both ways round.** While the tuner is open it re-reads **SET » Function » RTTY Mark Frequency** and **RTTY Shift Width** every few seconds, so changing the shift on the radio changes the tuner with it. Change it in the tuner instead and the radio's menu follows, so its built-in decoder does not have to be set a second time by hand. The shifts the tuner offers — 170, 200 and 425 Hz — are exactly the ones the radio has, so a shift always goes across; mark is the looser of the two, since the menu holds 1275/1615/2125 Hz only, and a mark off those three is used by the tuner and left off the radio, with the status line saying which of the two it managed. **It follows, but it does not argue:** the moment you type your own Mark or Shift it stops replacing your figure, for the rest of the session and across a reload. A utility station on 425 Hz shift while the radio's menu still says 170 is the ordinary case, and a tuner that dragged you back every four seconds would be useless for exactly the signals this scope is best at.

- **There is no speed setting, and you have not missed it.** Amateur RTTY is 45.45 baud and utilities run 50 or 75, so it is a fair question — but two narrow filters listening for two tones do not care how fast the tones are being keyed. The radio does not offer speed either: its decoder is fixed at 45.45 baud and there is no CI-V command for it.

- **The app can be told to keep running with no browser open.** It has always shut itself down about 30 seconds after the last tab disconnected, which is right when closing the browser is how you finish — and wrong whenever something other than a browser is the reason it is up: WSJT-X or Log4OM driving the radio over the rigctld bridge, a DX cluster feed left collecting spots, or a shack PC you drive over RDP. Until now the only answer was to leave a tab open somewhere and remember not to close it. **Settings → Web Server** now has a switch. It is **on by default**, so nothing changes unless you go looking for it, and it takes effect immediately — no restart.

- **When the radio refuses to send scope data, the app now says so where you are actually looking.** IWC already knew exactly which radio setting was to blame — on the original IC-7300 it is nearly always the CI-V USB baud rate — but it said so only as text painted on the spectrum panel, which a screen reader cannot reach and which cannot be copied into a bug report. The **About** diagnostics block, the very thing the manual asks you to paste, could say no more than "no sweep has ever arrived": a mystery, and it produced one. The About block, the **Diagnostics** page panel and the spectrum badge now all name the cause and the menu item to change. Reported as [#47](https://github.com/mm5agm/Icom_Web_Control/issues/47). User Manual, [§11](USER_MANUAL.md#11-diagnostics).

- **The band scope recovers on its own when the radio stops sending waveform.** The trace could freeze and stay frozen until the app was restarted. IWC now notices the waveform stream has stopped and asks the radio for it again. The underlying reason the radio stops is still not known — if you see the trace freeze, please say what you were doing at the time.

- **A blank band scope now says why, where you are looking.** Opening the radio's own **SET** menu stops it sending scope data, which is the radio working as designed and not a fault — but IWC simply showed an empty panel. It now tells you plainly that the SET menu is what has stopped it, rather than leaving you to work out whether something is broken.

- **The automatic mode change when tuning can be switched off.** Clicking the spectrum or a DX spot sets the mode the band plan gives for that frequency, which is helpful until it is not: **RTTY has no band-plan segment of its own**, so 17m RTTY sits inside the FT8 segment and a click there answers with DATA-U and takes you straight out of RTTY. Contest weekends and 40m SSB around 7.050 have the same problem. **Settings → §6.1**, *Change mode automatically when tuning from the band plan*. Picking a named segment from a VFO band dropdown still sets that segment's mode either way. User Manual, [§5.4](USER_MANUAL.md#54-spectrum-display).

- **Fixed: the Radio & CAT dropdowns on the Settings page were sized to the page rather than to their contents**, so a long COM port description was cut off.

**Also in this release, first published in v1.2.0-pre1** and described in full under [that entry](#v120-pre1-2026-09-22): **Find my radio** and the COM-port list, so a first-time setup no longer asks you to know which port your radio is on; the **original IC-7300 menu checklist** on the Settings page, including the CI-V baud item that catches everybody; a **tuning step you can set**, 1 Hz to 1 MHz per VFO, set four different ways; **memory ordering** on the Memories page, which is how you choose which 99 go to the radio; and an **update banner that tells you what is in the release** and that keeps pre-release testers informed.

### v1.2.0-pre1 (2026-09-22)

> **A pre-release.** Download `Icom_Web_Control_Setup.exe` from this release and install it over the top — nothing to uninstall first, and your settings, memories, calibration and voice phrases are all kept. The ⬇ Download link at the top of this README still points at v1.1.0, which is the current full release; this build is a deliberate trip to the releases page.
>
> **What most needs testing:** everything below about the original IC-7300 has been reasoned from the manuals and built against a MkII. I do not have an original to test on. If you have one, this is the build to try — and please say whether **Find my radio** identified it, and whether the menu checklist matched the menus actually in front of you.

- **Setting IWC up for the first time no longer asks you to know which COM port your radio is on.** Settings → Radio & CAT used to be a text box you typed `COM3` into, with no way of finding out what to type — and it arrived pre-filled with `COM8`, which is my bench radio's port and almost certainly not yours, so a new install reported the wrong port rather than no port. It is now a **list of the COM ports your PC has**, and beside it a **Find my radio** button: switch the radio on, press it, and IWC tries every port at every CI-V speed until an Icom answers, then fills in the radio model, the port and the baud rate for you. It takes about two seconds. If a port is already held by another program — WSJT-X, Log4OM, another CAT application — it says so by name rather than reporting the radio as missing, because two programs cannot share one serial port. Nothing is saved until you press **Save Settings**, so it is safe to press as often as you like. A fresh install now starts with no port chosen and says so in plain words. User Manual, [§3](USER_MANUAL.md#3-first-time-setup) and [§6.1](USER_MANUAL.md#61-radio-connection).

- **If you have the original IC-7300, Settings now shows you the radio's own menu steps, in the order the radio will let you do them.** Choose **IC-7300** as the radio model and a checklist appears on the page: unlink the CI-V USB port from [REMOTE], set the USB baud rate to 115200, check Echo Back and USB Serial Function, and leave USB SEND alone. **It includes the step that catches people.** The baud item you can see in that menu — plain *CI-V Baud Rate*, offering 4800, 9600, 19200 and Auto — belongs to the round [REMOTE] socket on the back panel and does nothing whatever for a USB connection. The one you actually want, *CI-V USB Baud Rate*, is hidden until the USB port is unlinked. A first-time user quite reasonably concluded his radio did not offer 115200 at all, and since the radio connects perfectly well at 19200, nothing looks wrong until you notice the band scope is permanently blank. User Manual, [§15.7](USER_MANUAL.md#157-i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).

- **The Settings page opens on Radio & CAT when the radio is not connected**, instead of showing a read-only summary with the fields you need folded away under a heading. The start-up banner links straight there, and the summary card has a **Change** button. Reported as [#43](https://github.com/mm5agm/Icom_Web_Control/issues/43), where someone sent to Settings by the "port not found" message found nothing there they could edit.

- **The mouse wheel over the spectrum now moves whatever you tell it to.** It was a fixed 1 kHz — far too coarse for RTTY, and useless for zero-beating a CW signal. Each VFO now has its own tuning step, anywhere from **1 Hz to 1 MHz**, and there are four ways to set it: the **Step** box on the spectrum panel's control bar, a **right-click on the spectrum** (keyboard-navigable, current step ticked), **clicking the digit you want to move** on the frequency display, or the **voice nudge step** — dropdown or spoken, and 1 Hz is now offered there too. They are all views of one number per VFO, so setting it one way changes it everywhere, and it is remembered across reloads. Ported from Yaesu Web Control, where Bruce VK2RT [asked for it](https://github.com/mm5agm/Yaesu_Web_Control/discussions/168); the step itself is shared code, so nothing had to be written twice. **A 1 Hz step is confirmed working on the IC-7300 MkII** — but the radio's own display reads only seven digits, so it will not show the change unless you turn on the rig's **1 Hz step Fine Tuning function** by touching and holding the Hz digits on its screen. IWC reads the frequency back from the radio, so its display is right either way ([§15.8](USER_MANUAL.md#158-i-set-a-1-hz-tuning-step-and-the-radios-display-doesnt-change)). User Manual, [§5.4](USER_MANUAL.md#54-spectrum-display).

- **Put your memories in the order you want.** On the Memories page, click the **Label**, **Frequency** or **Mode** heading to sort the list, or use the row buttons to move one memory to the top, up or down, then Save. That order is the order of the Mem panel tiles and the order **Export to Radio** writes them in, so it is how you choose which 99 go to the radio. User Manual, [§8.1](USER_MANUAL.md#81-memories-editor).

- **The update banner now tells you what is in the release.** It only ever said "a newer version is available", which is not enough to decide whether to interrupt what you are doing — and the GitHub releases page was no better, because the release itself carried nothing but a pointer back to this README. Both now carry the actual notes: the banner lists what changed, and the releases page shows the full entry. Pre-releases get their notes too — and, as of the next item, testers now see them.

- **If you are testing a pre-release, the banner now keeps you up to date.** Until now it only ever announced full releases, to anybody — which is right for an operator who never asked for a test build, but left testers stranded: install v1.2.0-pre1 and IWC would say nothing at all until v1.2.0 itself shipped, however many pre-releases fixed things in between. That is how somebody ends up reporting a fault that was fixed three builds ago. **The banner now decides from the version you are running.** On a full release nothing has changed and there is no setting to change it — you will never be offered a test build. On a pre-release you are told when a newer pre-release or the finished version appears, it is labelled **Pre-release** so you know what you are being offered, and it lists what has changed. Nightly `unstable-` builds are never offered. Shared code, so Yaesu Web Control gets the same.

- **Fixed: loading a memory bank quietly dropped most of each memory.** Only the label, frequency, mode and clarifier came back; the IF width, NB, NR, AGC, power and notes that **Save to Mem** had captured were lost on load. Banks now load every field, and a bank saved by an older version still has them in the file, so they come back on its next load.

- **Fixed: every Save on the Memories page renumbered the memories from 1.** After deleting or moving a row, the Mem panel tiles below it pointed at the wrong memory until the panel happened to reload. Ids are kept across Save now — which is also what makes the new ordering safe to use.

### v1.1.0 (2026-09-17)

> **Upgrading from v1.0.6?** Download `Icom_Web_Control_Setup.exe` and install it
> over the top — nothing to uninstall first, and your settings, memories,
> calibration and voice phrases are all kept. This is the first release with the
> **CW Reader** and **CW Send** panels, so the version number moves to 1.1.

- **IWC now reads Morse.** A **CW Read** button on the main panel opens a reader that listens to the radio's own USB audio and prints what it hears as text, with a small spectrum and a tuning phasor so you can see the tone you are decoding. **Reader Mode** sets the radio up for it in one press — CW, a 250 Hz filter, the audio peak filter and AGC MID — and puts every one of those back when you leave it. **ZIN** zero-beats the signal for you; the IC-7300 has no CI-V command for that, so IWC measures the tone and moves the VFO itself. Confirmed contacts go to a **Log QSO** form that appends to an ADIF file Log4OM and GridTracker already watch. The decoder is the one my Yaesu app uses, unchanged — only the radio wiring is new — and the manual has a frank section on what a machine can and cannot copy ([§18](USER_MANUAL.md#18-cw-reader)).

  *Two bench findings are worth recording. Icom's "CW" is the lower-sideband case whatever the display name says, which decided the sign of the zero-in correction; and the reader now asks the radio for its sidetone pitch when it starts rather than trusting a cached 600 Hz, because a pitch set on the front panel had it building the detector around the wrong tone.*

- **And sends it.** **CW Send** is the other half: a box you type into, and the radio keys what you typed over CI-V, in 30-character pieces on word boundaries. **Stop** cuts in even mid-piece. Speed and break-in are the keyer's own and follow the radio's knob and BK-IN button, and the panel says "sidetone only" when break-in is off so you know nothing is going out. Like the keyer panel it has not yet been used on air by a CW operator — see the note in [§19](USER_MANUAL.md#19-cw-send).

- **Clicking a signal on the spectrum no longer knocks CW-R back to CW.** The click follows the band plan's mode, which is right for taking DATA-U to phone or phone to CW, but it also reset a reverse-sideband choice you had made to dodge QRM. The CW and RTTY reverse pairs are now left alone.

- **The two-panel spectrum stopped hopping when you only wanted one.** With the pseudo-dual receiver's cross-band peek on, the radio kept borrowing the receiver every 15 seconds to refresh VFO B's panel even after you had chosen **VFO A** only. The peek now runs only while a browser is actually showing the VFO B panel, and each tab reports its own choice, so several open tabs cannot argue about it.

- **"Band up" said "successful" and did nothing.** If a voice or button command landed during one of those borrows, it was applied to VFO B and undone when the receiver was handed back. Commands are now held for the fraction of a second the borrow lasts and then applied to your own VFO.

- **VFO B's panel showed your own band's trace between peeks.** A sweep the radio had already started before it retuned was being credited to VFO B along with the real one, so B sat on a stale 20 m trace with one big spike until the next peek. Only sweeps that really are on B's band reach B now.

- **Voice control hears you properly again.** The microphone gain control was setting itself from the *previous* 50 ms of audio, so the first loud syllable of every command went in clipped and the recogniser's confidence sat at 0.2–0.5 — right on the reject threshold. Gain now follows a peak envelope with a limiter behind it; the same microphone now scores 0.7–0.97. Separately, "set frequency to …" was being cut off at the breath after "frequency" and returned as the shorter "status frequency"; the engine now waits 1.5 s for the rest.

- **Windows resetting the microphone no longer kills voice control until a restart.** Toggling Voice Clarity, a sample-rate change or re-plugging the mic all re-initialise the device underneath the app, and every PTT after that heard nothing. IWC now notices on the next press and reopens the microphone itself. The manual's voice section has been brought up to date at the same time — it still described the Windows default-device dance from before IWC had its own **Microphone** and **Announcement speaker** pickers.

- **The log file is a fraction of the size.** Three messages — the band recalculation on every poll and a pair logged for every status fetch from every open tab — were 86 % of a 120,000-line day. A day's log was running to 17 MB; it should now be a couple of megabytes of things that actually happened. Seven days are kept, as before.

- **Draggable panels can no longer be dragged off the screen.** The CW Reader and CW Send headers are clamped to the viewport, below the navigation bar and above the bottom edge, so the grab handle is always reachable.

- **Under the hood:** the shared core's 131 tests now run on every pull request into `develop`, on Linux, which is also what proves the shared code has nothing Windows-only in it. The scope trace was measured over 40-sweep averages on two bands to check it does not carry the permanent centre spike the Yaesu app had (it does not, and could not — these are the radio's own bins), and two comments that claimed the sweep centre equals the VFO were corrected: in SSB the radio centres on the passband, 1.5 kHz off the carrier.

### v1.0.6 (2026-08-16)

> **Upgrading from v1.0.5?** Download `Icom_Web_Control_Setup.exe` and install it
> over the top — there is nothing to uninstall first, and your settings, memories,
> calibration and voice phrases are all kept. **This is the release to be on:** it
> is the first one in which upgrading reliably gives you the version you just
> installed, for the reason set out in the second item below. If you have been
> running one of the v1.0.6 pre-releases, this is the same code plus the transmit
> meter change.

- **The transmit meters now dim when you are not transmitting.** Power, SWR, ALC, Compression and Id sit at zero the whole time you are receiving, which is five needles drawing the eye to nothing. They now fade to about half strength on receive and come up to full the instant you key the radio. **Dimmed rather than hidden, deliberately:** hiding them would collapse the meter row and jump everything below it up the page on every press of PTT and back down on release, which for anyone who has zoomed in to read the screen is a good deal worse than five idle dials — and it would move the gauges out from under a screen reader and the voice control. Nothing moves; the needles simply come forward when they have something to say. **Vd is left at full strength**, because unlike the other five the radio reports the PA supply voltage on receive too, so that gauge is genuinely live. User Manual, Section 5.2.

- **Upgrading could leave you running the previous version's screen code, and the fixes you had just installed would not be there.** After installing over the top, the spectrum could come up wrong — or not at all — until you pressed **Ctrl+F5**. Anyone who did not know to do that carried on seeing the old behaviour and would have reported the fix as not working, which is the worst way for a bug fix to fail. **What was happening:** the browser caches IWC's screen code, and with nothing telling it otherwise it decides for itself how long to trust its copy — for a file that was already a few weeks old when it was first cached, that can be a day or more, during which it will not even ask whether the file has changed. Installing a new version replaces the file on disk and has no effect whatever on that decision. So you got the new page with the old code behind it. **This release fixes it in two ways:** every screen module is now requested under a URL that carries the version number, so a new version always fetches fresh code; and IWC now tells the browser to check with it before reusing anything, which costs nothing on a machine talking to itself and closes the hole for good. **You should never need Ctrl+F5 again** — and if you are coming from v1.0.5 or an earlier v1.0.6 pre-release, this is the build where the Fixed-mode spectrum fix and the Firefox meter fix below will actually reach you.

- **IWC now tells you *which* build you are running.** v1.0.6-pre1, pre2 and pre3 all displayed themselves as plain "v1.0.6" — in the title bar, on the About page, in the system tray and in the diagnostics you would paste into a bug report. There was no way for you to tell three different builds apart, and no way for me to tell from a report which one you were on. Pre-releases now show their full label — **v1.0.6-pre4** rather than v1.0.6 — everywhere the version appears: title bar, About page, system tray and diagnostics. The update banner understands the difference too, which is why anyone left on a v1.0.6 pre-release is offered this release rather than being told they already have it.

- **In the scope's Fixed mode, the spectrum was drawn in the wrong place.** Fixed mode is the one where the band stays still and your marker moves across it — the right view for watching a whole segment. IWC got the segment wrong. Tuned to 14.075 with the radio showing 14.000–14.350, the trace, the frequency scale, the band-plan markers, the DX spots and the guard rails were all shifted by about 100 kHz: the FT8 pile-up sat under a scale reading 14.16, spots pointed at the wrong signals, and clicking on a signal tuned you 100 kHz away from it. **What was happening:** IWC worked out the visible window itself, as *your VFO plus and minus half the span*, and ignored the window the radio states in every sweep. In Centre mode those two are the same thing, so it looked right for six releases; in Fixed mode they are not, and everything drawn on top inherited the error. **Fixed:** the window now comes from the sweep the radio sends, so Fixed mode shows the segment the radio is showing and Centre mode is unchanged. User Manual, Section 5.4.

- **The scope's Centre/Fixed control is a proper labelled button now, and Fixed sticks.** Until now the only way to change scope mode from IWC was to click the small **CENT**/**FIX** badge on the canvas — undiscoverable, and unreachable with a keyboard or a screen reader. There is now a labelled **Centre / Fixed** button beside **Hold** that does the same job; the badge still works for anyone who had found it. The button shows the mode the radio actually reports, so changing it on the radio's own screen moves the button too. **And your choice is remembered:** IWC asserts a scope mode when it connects, which is why the radio kept reverting to Centre every time you started the app — whichever mode you last chose *in IWC* is now the one it asserts, across restarts. Choosing Fixed on the radio's front panel is deliberately not remembered, because IWC has no way to tell a mode you meant from one the radio happened to be left in. User Manual, Section 5.4.

- **The VFO marker is findable again.** The line showing where you are tuned was drawn in nearly the same blue as the trace itself, at one pixel and half transparent, and then the band markers, guard rails and DX spots were painted over the top of it — so on a quiet band it was faint and on a busy one it was gone. Its frequency label, meanwhile, was pinned to the middle of the panel regardless of where the marker was, which in Fixed mode meant a label reading 14.075 sitting above 14.17. The marker is now **magenta**, drawn last so nothing covers it, with the frequency label attached to the line where it belongs. Tune outside the window the radio is showing and the label parks against the nearer edge with an arrow, so you can see which way you have gone off screen. User Manual, Section 5.4.

- **The baud-rate advice was wrong for the MkII, and so was the reason given for it** ([#2](https://github.com/mm5agm/Icom_Web_Control/issues/2)). IWC's Settings page and five places in the manual told every owner to match this app's baud rate to a **CI-V USB Baud Rate** menu on the radio. **The IC-7300 MkII has no such menu.** Its *CI-V Baud Rate* setting governs the [REMOTE] jack only — the manual says so — and does nothing to the USB port, so anyone hunting for it on a MkII was looking for something that does not exist, and anyone who found the [REMOTE] setting and "matched" it changed nothing. On a MkII, IWC's own box is the only thing that sets the rate: **leave it at 19200**. On the **original IC-7300** the old advice still holds, and 115200 is still the rate to use. The related claim that a higher baud rate would speed the band scope up has also gone, because it is not true: measured on a MkII with the scope streaming, 19200 and 115200 both deliver **4.1 sweeps per second**, identical to three decimal places. That is the rate the radio delivers over its USB port whatever you set the baud rate to, and it is why the trace cannot show CW keying — a dot at 20 WPM lasts 60 ms and the display redraws every 240. User Manual, Sections 6.1 and 14.2.

- **You can now see how fast the band scope is actually arriving** ([#2](https://github.com/mm5agm/Icom_Web_Control/issues/2)). "The spectrum looks slow" was impossible to answer without guessing, because nothing in IWC reported the rate. The **Diagnostics** page now opens with a **Band scope delivery** panel showing the sweeps per second reaching IWC, measured over the last three seconds, alongside the number of sweeps assembled and the number discarded since the app started. **About 4 sweeps per second is normal over USB and there is nothing to fix if that is what you see** — the radio splits each sweep into eleven CI-V segments and paces them out about 21 ms apart, which fills roughly 89% of the gap between sweeps, and no baud rate changes that. A rate near zero with the scope switched on, or a discard count climbing alongside the assembled count, are the two readings that point at a real fault. If you are reporting a scope problem, this panel is the number to quote — it now reads across as **Band scope delivery 4.1 sweeps/sec**, with the figure beside its heading rather than pushed out to the far right of the panel where it was easy to read straight past. User Manual, Section 11.

- **The last two voice commands that did nothing now work.** "Band up" / "band down" and "filter wider" / "filter narrower" were recognised by the speech engine but never reached the radio — earlier builds spoke an "isn't available yet" message rather than pretending to have worked. Both are now wired: **band up/down** moves one amateur band and lands on that band's default frequency, skipping bands your band plan does not include and stopping at the ends rather than wrapping, and **filter wider/narrower** moves the IF passband one step along the radio's own ladder and speaks the new width — "Filter narrower, 2400 hertz". The step is the radio's own, not a fixed number of hertz: 50 Hz below 500 Hz, 100 Hz above it, 200 Hz in AM. Both say when they have reached an end — "Already on the highest band", "Already at the narrowest, 50 hertz" — instead of repeating the ordinary read-back, and FM, which has no adjustable width, says so. **Every voice command IWC recognises now reaches the radio.** User Manual, Section 17.

- **The Windows *Apps & features* entry no longer repeats its version number.** It read "Icom Web Control 1.0.5" in the name column *and* 1.0.5 again in the version column. The name is now just **Icom Web Control**, which is also what makes searching for it behave. Upgrading tidies the old entry away.

- **Meter needles no longer smear or fly off their scale in Firefox** ([#2](https://github.com/mm5agm/Icom_Web_Control/issues/2)). On transmit — the moment the meter readings move fastest — a needle could appear to detach from its gauge, be drawn well past the end of its arc, or leave a small red fragment sitting above or to the left of the gauge for a fraction of a second. It cleared itself and came back, over and over, for as long as you were transmitting. This only ever happened in **Firefox**; Edge, Chrome and the other Chromium browsers were unaffected, which is why it went unnoticed for six releases. **What was happening:** each needle was drawn as a 400 ms sweep to its new position, but fresh readings arrive from the radio every 150 ms or so, so a new sweep started before the last one had finished — up to three overlapping at once. Chromium throws the superseded frames away; Firefox keeps them, and the leftovers smear into a needle that looks like it has run off the end of the dial. **Fixed by removing the animation altogether:** needles now go straight to each new reading. At six to seven updates a second there was nothing left for the animation to smooth, so the meters move exactly as before — just without the wreckage. Nothing to change and nothing to set. User Manual, Section 14.2.

  *Found because Steve (Albergsteve) photographed what he was seeing and stuck with the report until it was reproducible. It needed a Firefox install and a script that churned the meter values as fast as a transmit does — on a quiet receive screen the gauges look perfect.*

- **Under the hood: the first pieces of code shared with Yaesu Web Control.** IWC and its sibling [Yaesu Web Control](https://github.com/mm5agm/Yaesu_Web_Control) had grown two copies of several files that do nothing radio-specific — the DX cluster spot record, the ADIF log parser, the meter calibration maths. Those now live in one shared component, [Radio Web Control Core](https://github.com/mm5agm/Radio_Web_Control_Core), which both apps build against, so a fix reaches both instead of one. **Nothing you can see changes** — the files chosen to move first were the ones already identical in both apps, precisely so behaviour could not change. It is mentioned here only because this is the first build to carry it: if IWC fails to start, or the DX spots, the log lookup or the meter scaling misbehave in this release and did not in v1.0.5, that is worth reporting.

### v1.0.5 (2026-08-09)

- **RX Bass and Treble, alongside the audio filter.** The **RX Filter** button on each VFO panel is now **RX Tone**, and its dialog carries the whole of the radio's *SET > Tone Control > RX* menu: the HPF and LPF edges it already had, plus the **Bass** and **Treble** shelves (−5 to +5, 0 flat) it did not. Everything applies to the VFO's current mode, as it does on the radio. Bass and Treble exist for SSB, AM and FM only — in CW and RTTY the radio has the filter edges but no shelves, and in the DATA modes it disables tone control altogether — so the dialog greys out whatever does not apply and says why. A **Flat** button returns both shelves to 0. User Manual, Section 5.7.

- **The Start Menu entry is now where you would look for it.** It was being filed inside a folder named **MM5AGM**, so it sorted under **M** and searching Start for "Icom" found nothing — the shortcut was there, but effectively hidden. It now sits at the top level as **Icom Web Control**, and upgrading removes the old entry so you are not left with two. The desktop shortcut is unchanged. Also tidied at the same time: the Windows *Apps & features* entry is now written to the 64-bit part of the registry, where a 64-bit-only application belongs. Nothing you can see changes — Windows always showed it — and upgrading cleans up the old one. User Manual, Section 2.

- **The Power slider now follows the radio.** Turn the **RF POWER** knob on the radio's front panel and IWC's slider and label move with it, within about a second. Until now IWC only ever read the power setting back immediately after *it* had set it, so a change made at the radio never reached the app: the slider stayed where IWC had last put it and could disagree with the radio indefinitely — including on a freshly opened page, which showed the last value that computer had sent rather than the radio's actual setting. Opening IWC on a second computer or in another tab now shows the truth straight away. The slider will not move under your hand while you are dragging it. User Manual, Section 5.3.

- **Twin PBT explains what it is for.** The dialog's two sliders had shipped since the first release with no manual entry at all, and its help text described only half of what they do. Moving them in *opposite* directions narrows the receive filter, which is what the old text said; moving them *together*, to the same value, slides the whole passband sideways without narrowing it — an **IF Shift**, and the quickest way to push a strong neighbouring signal out of the passband. The dialog now says both. The manual adds three things the dialog cannot: Twin PBT works in SSB, CW, RTTY and AM but does nothing in FM; the radio remembers the setting per band; and changing the **IF Width** resets both shifts to centre, so set the width first. User Manual, Section 5.7.

### v1.0.4 (2026-08-09)

**Two faults that could each stop IWC working completely, on a radio and a PC with nothing wrong with them.** Between them they account for every "it won't connect" report received since launch.

**1. A radio that answered perfectly could be reported as not responding** ([#2](https://github.com/mm5agm/Icom_Web_Control/issues/2), [#5](https://github.com/mm5agm/Icom_Web_Control/issues/5)).

If the radio's **CI-V USB Echo Back** setting was on, IWC could not connect to it at all. The banner said *"Serial port COMx opened, but the radio isn't responding — is it powered on?"* — while the radio sat there in perfect health, and other CAT software talked to it on that very same port.

- **What was happening.** With echo back on, the radio repeats the PC's own commands back to it. IWC asks "is anyone there?" as its first question, and that question alone is broadcast to every address so that both the IC-7300 and the MkII will answer it. The echo of that broadcast came back looking enough like a reply to be mistaken for one — and IWC read the radio's CI-V address out of it, which gave it *the PC's* address instead. From that moment every command was addressed to the computer rather than to the radio. Nothing answered, and IWC reported exactly what it saw.
- **Fixed properly:** IWC now recognises its own echo and ignores it, so **this release connects whether echo back is on or off** and there is nothing to set.
- **On v1.0.4-pre1 or earlier?** You do not have to upgrade to get working — switch **CI-V USB Echo Back** off at **MENU → SET → Connectors → CI-V** (the MkII has an (A) and a (B); switch both off) and the version you already have will connect.
- The **Radio not connected** banner now also links straight to the list of COM ports your PC has, so a wrong port number can be spotted without going near Device Manager. The User Manual explains all three banner messages and what each one actually means (Section 14.2).

*Found because Steve stuck with it for a fortnight and mentioned, almost in passing, that N1MM could see his radio on the same port — which proved the fault was mine and not his. Gerry reported the same symptom independently. Reproduced on the bench by switching that one radio setting on.*

**2. IWC no longer needs an internet connection.** If your shack PC is online, this half of the release changes nothing you can see. If it is not, this is the one that makes IWC work at all.

- **The control panel could open with no meters, no icons and no value that ever changed.** Up to v1.0.3 the page fetched three files — the meter-gauge library, the icon font, and the library that carries live updates from the radio to the browser — from public servers on the internet rather than from your own PC. Without the last of those, the page's script stopped before it started: you got the layout and the buttons, but dead gauges, a frequency that never moved, and empty boxes where the icons should be.
  - This went unnoticed for four releases because it is invisible on any PC that has ever been online. Browsers keep their own copy of those files for a year, so once they had arrived they kept working — including with the network unplugged. Only a PC that had **never** been online saw the failure, which is a perfectly ordinary way to run a shack computer and one I had not thought about.
  - All three files now ship inside IWC and are served from your own PC. **Nothing on the page is fetched from the internet any more.**
- **What still uses the internet, and what happens without it.** Exactly two things, both optional and both already well-behaved offline: the **DX cluster** spot feed, which is off until you switch it on and simply shows *Disconnected* if it cannot reach the server, and the **update check**, which stays silent rather than complaining. Everything else — the radio link, meters, spectrum, voice control, the rigctld bridge for WSJT-X — is local and always was.
- **Documentation:** the User Manual now says plainly what needs an internet connection and what does not (Section 1), and the symptom above is in Troubleshooting (Section 14.2) for anyone still on an older build.

*Thanks to Steve for the screenshot that showed the page stuck on "Transferring data from cdn.jsdelivr.net…" — without it this would still be sitting there.*

**Also in this release**

- **Switching the scope off now gives you the screen space back.** The **Scope** switch stopped the trace but left the whole panel — header, span buttons, Range / Speed / Bright bar, spectrum and waterfall — sitting there as dead space. It now collapses, and everything below it moves up. The switch stays on screen with a reminder beside it, so the way back is never hidden. User Manual, Section 5.4.
- **A blank spectrum on the original IC-7300 now explains itself.** The original IC-7300 — not the MkII — only sends band scope data when its **CI-V USB Port** is set to **Unlink from [REMOTE]** *and* its **CI-V USB Baud Rate** is **115200**. Below that it refuses the command outright. Since IWC's default is 19200 and the radio's own default is *Auto* (which follows the PC down), a stock IWC talking to a stock IC-7300 gave a spectrum panel that sat on *"Waiting for the radio's band scope…"* for ever, while frequency, mode and every meter worked perfectly — with nothing on screen to suggest why. IWC used to swallow that refusal into a log line.
  - The panel now says **"The radio refused to send scope data"** and prints the reason underneath, naming the exact radio menu and the rate to set it to. The status badge reads **Scope blocked**.
  - **Settings warns you before it happens.** Choose **IC-7300** with anything below 115200 and the warning appears next to the Baud Rate box as you pick it, rather than after the fact.
  - MkII owners are unaffected — the MkII has no such restriction and never sees either message. User Manual, Sections 3, 6.1, 6.3 and 14.2.
- **The S-meter history strip is now shown by default.** The 30-second strip-chart to the left of the S-meter has been in IWC since the first release, but it shipped hidden behind the **S-hist** button in the toolbar, so almost nobody found it. It is now on when you first run IWC. It plots the signal trace, its peak hold and the noise floor over the last half-minute, which makes QSB, interference spikes and a noise source switching on visible at a glance in a way the needle alone cannot show. The **S-hist** button still hides it, and **if you had already turned it off, it stays off** — the new default only applies where no choice had been made. User Manual, Section 5.2.

### v1.0.3 (2026-08-05)

**The first full release since v1.0.0.** If you have been staying on full releases — which is what the ⬇ Download link and the in-app update banner give you — this is a large step: everything in the **v1.0.1** and **v1.0.2** pre-release notes below arrives with it. That includes the two operator bug fixes ([#1](https://github.com/mm5agm/Icom_Web_Control/issues/1), [#2](https://github.com/mm5agm/Icom_Web_Control/issues/2)), eleven more voice-controlled functions, region-aware band edges, and working voice macros. Read those two sections as part of this release.

Two changes are new since v1.0.2:

- **The "discuss this" links now land somewhere you can actually post.** The links on the **About** page, in **Settings**, and in the documentation pointed at a Discussions category that is announcement-only, so anyone following them found a page with no way to reply. They now open the right category with a new post ready to write.
- **Calibrations sent in by different operators are now combined instead of overwriting each other.** When you use **✉ Email calibration to developer**, your measurements used to replace whatever the previous contributor sent, so the shipped table was only ever as good as the last person's radio. Every contribution is now kept separately and the shipped table is the **median** across all of them, which is what turns several operators' measurements into a meter that reads correctly on an average radio rather than on one particular one. If two operators disagree sharply on a point, that disagreement is now visible rather than silently averaged away.
  - Nothing about this is visible in your copy of IWC and nothing you do changes — it is entirely on the development side. It is here because it is the reason **sending your calibration in is worth doing**: with one contributor per model the table is one radio's opinion, and with several it starts being the radio's.

### v1.0.2 (2026-08-04) — pre-release

The first two bug reports from operators, a much larger voice vocabulary, band-plan accuracy, a visible start-up, and the voice macros finally reaching the radio.

**If you reported [#1](https://github.com/mm5agm/Icom_Web_Control/issues/1) or [#2](https://github.com/mm5agm/Icom_Web_Control/issues/2), this is the build to try.** Please still send your log file (`%APPDATA%\MM5AGM\Icom Web Control\logs\`) — #1 fixes the dead end you hit, but not necessarily the reason your radio sent no scope data in the first place, and the log is what will tell us that.

- **The spectrum panel could vanish completely, taking the Scope switch with it** ([#1](https://github.com/mm5agm/Icom_Web_Control/issues/1)). If no scope sweep ever reached IWC — the scope switched off, or a radio not sending scope data at all — the whole spectrum card stayed hidden, and since the **Scope** on/off switch sits inside that card there was no way to switch it back on. You got a page with no spectrum, no waterfall and no explanation. The card now appears whenever the radio is connected, and tells you which of those it is: **Scope off**, **Waiting for the radio's band scope…**, or the live trace.
  - The **Scope** switch now also remembers its real position across a restart, and corrects itself the moment a sweep proves the scope is running. Previously it could show *off* over a live trace, and the next click would then turn the scope on by sending "off".
  - The **About** page's diagnostics block now reports the band scope directly — on or off, how many sweeps have arrived, how many were dropped, how long ago the last one was. That line replaces `SDR device`, which was left over from the Yaesu app IWC was cloned from and always read "(none configured)". Paste it into any report about a missing spectrum.
- **"Icom Web Control is already running" is no longer a dead end** ([#2](https://github.com/mm5agm/Icom_Web_Control/issues/2)). A copy that failed to exit blocked every attempt to start the app behind an OK-only dialog — with no window to close, Task Manager was the only way out. The dialog now names the stuck process and offers to **open** the running copy in your browser, or to **close** it and start a fresh one.
  - And the app is much less likely to get into that state: if it is still alive ten seconds after being asked to shut down, it now exits anyway rather than lingering invisibly and blocking the next start.
- **Voice control learned eleven more controls.** Attenuator, AGC, RF gain, squelch, noise reduction, noise blanker, notch, APF, TX power, mic gain and speech processor can all be set by voice now — "r f gain seventy", "squelch zero", "noise reduction on", "t x power twenty five", "a g c fast". Levels use a fixed vocabulary (zero, ten, twenty, twenty five, thirty, forty, fifty, sixty, seventy, seventy five, eighty, ninety, one hundred / maximum / full); see §17 of the [User Manual](USER_MANUAL.md) for the full list.
  - Those same controls also gained the accessibility label keys they had been advertising. The **Accessibility Labels** page listed 28 entries that matched nothing on screen, so renaming them for a screen reader did nothing. They are now attached to the real controls.
  - **Your saved phrase pack resets to defaults again** (pack schema 8 → 9). The bundled **US English** pack is rebuilt to match — an older one would silently fall back to the UK defaults on import.
- **Voice macros now actually work.** "Noise reduction on", "noise blanker off" and "copy a to b" were recognised, spoke a cheerful "successful" back at you, and did nothing at all — the six default macros still carried the *Yaesu* command strings IWC inherited when it was cloned, which an Icom radio has no idea what to do with. They now send proper CI-V commands, and the confirmation you hear is the truth.
  - **"Fine step up" / "fine step down" are gone.** They were the Yaesu microphone UP/DN keys and CI-V has no equivalent. "Tune up" / "tune down" with the step set to 10 Hz does the same job.
  - **Your saved phrase pack is replaced by the new defaults the first time you run this version** — its custom commands were in the old radio's format and could not be sent. The old pack is kept in **Show version history** if you need to look at it.
  - **Custom Commands are now written as CI-V hex** — `16 40 01;` is noise reduction on, straight out of the CI-V table in the IC-7300 manual. So a custom command can now reach anything in the radio's command set, not just the handful IWC has buttons for. See §17.6 of the [User Manual](USER_MANUAL.md).
- **Band buttons and the toolbar now use *your* band plan.** IWC had two sets of band edges and only one of them knew about your region: the display used a single hard-coded worldwide table, so a UK operator on 3.900 MHz was told "80m" even though that is outside the Region 1 allocation. Both now resolve against the **Band Plan** you chose in Settings.
  - **Behaviour change to expect:** on frequencies outside your region's allocation the band button no longer lights up normally — it turns **red**, on whichever band you were nearest to. Region 1 operators will see this above 3.800, above 7.200, and below 1.810 MHz, where the old table let those frequencies pass as in-band. That is the correct answer, not a fault.
  - DX-spot filtering and the spectrum's band shading are unaffected — they deliberately use worldwide envelopes.
- **The Segment dropdown now shows where you actually are.** It tracks the live frequency wherever it comes from (spectrum click, front-panel knob, on-screen keyboard), and it is bounded by the band edges: previously the highest segment kept claiming your frequency however far above the band you tuned. Out of band it reads **OOB** on red, and selecting it can no longer tune the radio.
- **A proper start-up screen.** The "Initialising" overlay was never actually styled — it rendered as a strip at the top of a half-built page. It is now a full-screen panel that stays up until the spectrum appears, so the layout stops rearranging itself under you. A **Continue anyway** button is there if you ever need it.
- **The spectrum appears sooner** when you open IWC in a new tab or reload the page. The panel was waiting for a periodic status broadcast that could be up to 29 sweeps away; a browser that connects now gets one on the next sweep.
- **The update banner is now guaranteed to ignore pre-releases.** It already only asked GitHub for the newest *full* release, but that was an unwritten assumption; it is now documented, guarded in code, and written into the project's rules so it can't drift. Nothing changes for you — pre-releases stay something you go and fetch on purpose.
- **The scope panel no longer says "No SDR".** IWC has no SDR — the trace is the radio's own band scope over CI-V — but the panel inherited its status wording from the Yaesu app it was cloned from. The badge now reads **Scope off**, and the message drawn on an empty panel tells you to switch the scope on rather than to go and install a driver that was never part of this application.
- **All sixteen spectrum span buttons can now have their labels edited** on the Accessibility Labels page. The page was offering four entries that matched nothing on screen, while the buttons that do exist were unreachable — so a screen-reader user could not rename any of them. Both VFOs' ±2.5k through ±500k buttons are now listed.
- **The VC Tune controls are gone.** They were a Yaesu preselector that no Icom radio has; the buttons were already hidden on every supported model and the commands behind them had been removed when IWC was carved out. Nothing you could reach has changed.

### v1.0.1 (2026-08-01) — pre-release

Meter-calibration fixes. Nothing here changes rig control; if v1.0.0 is working for you there is no urgency.

- **"Reload From File" now genuinely re-reads the file.** It was reloading from memory, so a calibration changed by anything other than the page itself — a hand edit, or a second copy of IWC sharing the same file — stayed invisible until you restarted the app. Reverting an edit could appear to work while the old values were still in force.
- **The ✉ Email calibration button no longer claims success when the copy failed.** Opening your mail app takes focus off the browser, which can make the clipboard copy fail; that failure was being swallowed and reported as "copied". It now says so plainly and tells you to paste the JSON from the email body instead.
- **Removed the inherited Yaesu default calibration tables.** They were unreachable from the Settings dropdown, and a blank or unrecognised Radio Model could seed a new install with FTdx101MP calibration data. The generic fallback is now the IC-7300 MkII table.
- Corrected the on-page help and the manual, which claimed development builds save calibration to the installation folder. Calibration has always saved to `%APPDATA%\MM5AGM\Icom Web Control\calibration.user.json`.

### v1.0.0 (2026-08-01)

First public release. Carved from Yaesu Web Control and re-fitted for Icom CI-V, targeting the **IC-7300 MkII** (CI-V over USB, default address `B6`).

- **Rig control:** frequency and mode per VFO (incl. DATA modes), band / VFO / split, RF power set, ATU, and radio power on/off.
- **Metering:** S-meter plus Po / SWR / ALC gauges, polled at ~10 Hz.
- **Spectrum scope over CI-V** (`27 00`, 475 points) — no external SDR needed. Two-stage smoothing and an **auto noise-floor** display: the floor is tracked per sweep and pinned near the bottom, with a single **Range** slider that scales the peaks. Span, on/off, and CENT/FIX controls.
- **RX DSP panel**, Twin PBT, and RX/TX tone controls mapped to CI-V.
- **Voice control** (a first-class feature for partially sighted operators) — hands-free tuning, mode, status queries and TX, via Windows SAPI.
- **rigctld bridge** so WSJT-X / JTAlert / Log4OM can share the radio.
- Memory-channel banks carried over from YWC (read/save without writing to the transceiver unless you choose to).
- Tested on IC-7300 MkII firmware: Main CPU 1.02, Front CPU 1.01, DSP Program 1.01, DSP Data 1.00, FPGA 1.01.

Known limitations: single radio / single operator tested; tablet testing limited; the **CW keyer is present but untested** — I don't operate CW, so I can't verify it, and feedback from CW operators is especially welcome; installer is unsigned (see the security-warning notes below).

---

## Fixes up to v1.6.0

The README's *Fixed since the last release* table, moved here unchanged at v1.6.0.

| Fixed | Issue | In build |
|---|---|---|
| A radio reply that started with an extra FE byte was thrown away: IWC read the extra byte as the address, decided the reply was not for it, and the command timed out. It now ignores any extra FEs before a reply. | — | v1.6.0 |
| In RTTY-R the tuner had the tones the wrong way up, **From radio** showed the wrong mark, and a click on RTTY Contest landed a shift away. | — | v1.6.0 |
| **Auto** in the RTTY tuner could change the radio's RTTY menu shift, which the radio transmits FSK on. It now leaves the menu alone and says when the station's shift is not the menu's. | — | v1.6.0 |
| Cross-band watch never ran from the Radio panel: its watch spectrum stayed *off-screen* unless a Classic page was open as well. | — | v1.6.0 |
| A popped-out CW or RTTY window was drawn a second time on the Radio panel when you pressed its key. The key now brings the window to the front. | — | v1.6.0 |
| In USB-D and LSB-D the Radio panel drew the passband centred on the dial, where the pop-out window drew it on the correct side. Both now agree. | — | v1.6.0 |
| The readout of the frequency under the mouse went stale while the dial moved. | — | v1.6.0 |
| A pop-out window on a screen too short for it never kept its size. | — | v1.6.0 |
| The VOX and PROC buttons did not follow the radio when switched at the radio or from another page. | — | v1.6.0 |
| Closing a pop-out window could shut IWC down with the Radio panel still open: only pages that sent a regular "still here" signal counted as open, and the Radio panel and its pop-outs never sent one. Every open page now counts. | — | v1.5.0 |
| The MIC gain slider on the Classic and Experimental pages did not move when the mic gain was changed on the Radio panel or in another tab. It now follows. | — | v1.5.0 |
| Folding the VFO panels away and then switching the **Scope** off left the main page with nothing on it and no way back: the **VFOs** button that unfolds them lives in the spectrum panel's header, and the Scope switch collapses that header, button and all. Switching the Scope back on was the only escape. The panels now come back when the scope goes away, and a reload with the Scope already off starts with them showing. | — | v1.4.0 |
| Clicking a RTTY segment on the spectrum on 20, 15 or 10 m set the radio to **RTTY-R** instead of plain RTTY, which hands the radio's own decoder mark and space the wrong way round — so it sat there decoding nothing on a signal that was tuned correctly. Twelve band-plan entries were affected, in all four regions. | — | v1.4.0 |
| The DX Spots list opened wherever it sat in the page's layout the first time, which on the main page was below the bottom of the window - and the page doesn't scroll that far, so pressing the button seemed to do nothing. It now opens across the top of the window, and a place remembered from a bigger screen is brought back into view. | — | v1.4.0 |
| In the DX Spots list, a click on the small gap between the **All bands** switch and its label did nothing. It now flips the switch. | — | v1.4.0 |
| The CW Reader's **Tune** switch was never remembered: it came back off every time the page was reloaded. It now stays as you left it. | — | v1.4.0 |
| The spectrum's Range, Speed and Bright sliders had a faint track that was hard to see on the dark panel, and the keyboard focus ring on the spectrum's resize grip all but vanished against the VFO card under it. The sliders are now drawn like the Notch slider, and the grip is lighter, with a larger mark and an amber focus ring. | — | v1.4.0 |
| A page left open but untouched - the About page, say - could stop counting as connected after a quiet spell, and IWC would then shut down underneath it, so the next click gave *connection refused*. Every page now keeps its connection alive the same way, with longer timeouts on both sides. | — | v1.4.0 |
| The Twin PBT dialog showed what the radio's knobs were set to when it opened and never looked again, so a turn of the knobs at the radio left it out of date. It now re-reads whenever you come back to it. | — | v1.4.0 |
| The spectrum panel was a fixed 280 pixels tall, on a 4K monitor as much as on a laptop. It now has a **Height** setting on its control bar, from 50% to 300% of that normal height, and a grip along the bottom of the panel that can be dragged (or driven from the keyboard) to anything from 40 to 1000 pixels, remembered per VFO ([§5.4](USER_MANUAL.md#54-spectrum-display)). | — | v1.4.0 |
| A movable window (CW reader, RTTY tuner, DX spots and the rest) dragged over the meters or the spectrum let parts of what was underneath show through it, and when two overlapped, the one further down the page always won. Every movable window now sits on top of the page, and the one you last clicked or opened comes to the front. | — | v1.4.0 |
| The app shut itself down about 30 seconds after the last browser tab disconnected, with no way to ask it not to — which is wrong whenever something other than a browser is the reason it is up: WSJT-X or Log4OM on the rigctld bridge, a DX cluster feed collecting spots, or a shack PC driven over RDP. **Settings → Web Server** now has a switch to keep it running. | — | v1.3.0 |
| When the radio refused to send scope data, IWC knew exactly which radio setting was to blame — and said so only as unselectable text painted on the spectrum, where a screen reader could not reach it and it could not be copied into a bug report. The **About** diagnostics block, the one the manual asks you to paste, could only say "no sweep has ever arrived". All three now name the cause and the menu to change. | [#47](https://github.com/mm5agm/Icom_Web_Control/issues/47) | v1.3.0 |
| The band scope could freeze and stay frozen until the app was restarted. IWC now notices the radio has stopped sending waveform data and asks for it again. | — | v1.3.0 |
| Opening the radio's own SET menu stops it sending scope data — by design, not a fault — but IWC just showed an empty panel with no explanation. It now says the SET menu is what has stopped it. | — | v1.3.0 |
| Clicking the spectrum near the FT8 segment answered with DATA-U and took you out of RTTY, which has no band-plan segment of its own. The automatic mode change can now be turned off in Settings → §6.1. | — | v1.3.0 |
| The Radio & CAT dropdowns on the Settings page were sized to the page rather than to their contents, cutting off long COM port descriptions. | — | v1.3.0 |
| A first-time user could not tell whether a failed connection was the wrong COM port, the wrong baud rate, a missing USB driver or a cable, and the app offered no way to find out. Settings now lists the ports, **Find my radio** identifies the radio and fills the settings in, and the start-up banner links straight to it. | [#43](https://github.com/mm5agm/Icom_Web_Control/issues/43) | v1.2.0-pre1 |
| A fresh install arrived set to COM8 — the developer’s own port — so on anyone else’s PC it reported that a port was missing rather than that none had been chosen yet. The port now starts blank, and the message says so. | [#43](https://github.com/mm5agm/Icom_Web_Control/issues/43) | v1.2.0-pre1 |
| Loading a memory bank kept only label, frequency, mode and clarifier, and silently dropped the IF width, NB, NR, AGC, power and notes that Save to Mem had captured. Banks now load every field; a bank saved by an older version still has them in the file and gets them back on its next load. | — | v1.2.0-pre1 |
| Every Save on the Memories page renumbered the memories from 1, so after deleting or moving a row the Mem panel tiles below it pointed at the wrong memory until the panel happened to reload. Ids are now kept across Save. | — | v1.2.0-pre1 |
| The Settings page hid the Radio Model and Serial Port fields under a collapsed heading beneath a read-only summary, so a new user sent there by the "port not found" banner could not see anything to change. Radio & CAT now opens itself while the radio is not connected, the banner link lands on it, and the summary card has a Change button. | [#43](https://github.com/mm5agm/Icom_Web_Control/issues/43) | v1.2.0-pre1 |
| Clicking a signal on the spectrum knocked CW-R back to CW (and RTTY-R to RTTY). | — | v1.1.0 |
| The two-panel spectrum kept borrowing the receiver for VFO B's panel even with **VFO A** only chosen. | — | v1.1.0 |
| "Band up" said "successful" and did nothing if it landed during a cross-band peek. | — | v1.1.0 |
| VFO B's panel showed your own band's trace between peeks. | — | v1.1.0 |
| Voice control clipped the first syllable of every command; confidence now 0.7–0.97, and "set frequency to …" is no longer cut off after "frequency". | — | v1.1.0 |
| Windows resetting the microphone killed voice control until a restart. | — | v1.1.0 |
| The log file was 17 MB a day; now a couple of megabytes. | — | v1.1.0 |
| Draggable panels could be dragged off the screen. | — | v1.1.0 |
