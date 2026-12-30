# Use radio memories

The app maintains its own list of memory channels, independent of the radio's built-in memories. You can store as many channels as you like, organised with labels, and recall any of them at a click from the floating Mem panel (see [Memory Panel](#memory-panel)).

## What the radio keeps, and what IWC keeps

**A memory saved in the radio holds only part of your setup. A memory saved in IWC holds much more.** This matters when you choose where to save, and when you export to the radio: everything in the second list below stays on your PC and never reaches the radio.

**The radio's own memory channel** holds:

| Kept in the radio | Notes |
|---|---|
| Frequency | |
| Mode | Including the DATA setting |
| Filter | FIL1, FIL2 or FIL3 - the filter number, not a width |
| Split, with its transmit frequency and mode | |
| Tone settings | Repeater tone and tone squelch, for FM |
| Name | |

**Export to Radio writes only part of that:** the name (from the label), the frequency and the mode. It always writes FIL1, split off and tone off.

**An IWC memory** - saved with **Save to Mem**, the Memories editor or a memory bank - holds:

| Kept in IWC | |
|---|---|
| Label | Up to 12 characters, shown on the tile |
| Frequency and mode | |
| Clarifier offset, and RX and TX clarifier on or off | The radio's memory channels have no room for these |
| IF Width | The filter width itself |
| Noise blanker | On or off, and its level |
| Noise reduction | Off, NR1 or NR2 |
| AGC | Off, Fast, Mid, Slow or Auto |
| Transmit power | In watts |
| CTCSS tones, repeater shift and offset | For FM *(new in v1.7.2-pre22)* |
| Notes | Free text, up to 100 characters |
| Its place in the list | The order of the tiles, and the order Export uses |

Clicking an IWC memory sets the radio's frequency and mode and, on an FM memory, its tone and repeater shift if you have filled them in ([Tones and repeater shift](#tones-and-repeater-shift)). **IWC doesn't send the clarifier, IF width, NB, NR, AGC or power to the radio yet**: they are kept with the memory for you to read. Memory banks keep every field too ([Memory Banks](#memory-banks)).

So:

- **Export to Radio** sends only the label, frequency and mode. The clarifier, IF width, NB, NR, AGC, power, tones, shift and notes stay in IWC.
- **Import from the radio** brings in the name, frequency and mode and, for FM channels, the tones, shift and offset *(new in v1.7.2-pre22)*. The other fields of an imported memory are empty until you fill them in, or until you save the same frequency again with **Save to Mem**.
- To keep a note of a full setup - "20 m FT8, 2.4 kHz filter, NR2, AGC Slow, 25 W" - save it in IWC, not in the radio.

## Memory Panel

The **Mem** button in the toolbar (bold black text) opens a floating memory panel showing all your saved memory channels as clickable tiles. Each tile shows the label, frequency, and mode. **Click a tile to QSY VFO A to that frequency** and mode. An FM memory's tone and repeater shift are sent too, if it has them ([Tones and repeater shift](#tones-and-repeater-shift)). Everything else on the radio is left as it is.

*On the IC-7100, IWC can read the radio's own memory channels (495 channels in 5 banks, though not its scan edges or call channels) but can't write them yet ([I have an IC-7100: what works, and what should I avoid?](../reference/radios.md#i-have-an-ic-7100-what-works-and-what-should-i-avoid)).*

![Floating memory panel with the Banks dropdown open — tile grid on the left, banks list on the right, plus the Import and Export buttons across the top](../pictures/Memories_Floating_Panel.png)

The panel is non-modal — it stays open while you use the rest of the app. Drag the title bar to reposition it anywhere on screen. Its position is remembered between sessions. Press **Esc** to close it.

**The toolbar at the top of the floating panel** carries:

- **Import (Replace)**, **Import (Add)**, **Export to Radio** and **Export to Radio (Add)**: the same as the buttons on the Memories page. Buttons your radio can't use are hidden; the IC-7100, for example, has no Export.
- **Scan**: tunes to each memory in your list and stops on the first with a signal; press it again (**Stop scan**) to stop. The list beside it sets the stop level. See [Scanning Your Memories](#scanning-your-memories).
- **Save VFO-A** and **Save VFO-B**: save that VFO as a new memory.
- **Save to Bank…**: saves the memories you have now as a bank. Type a name; if a bank already has that name you are asked before it is replaced.
- **New bank…** and **Edit bank…**: make or change a bank by ticking the channels to have in it. See [Making a bank by ticking channels](#making-a-bank-by-ticking-channels).
- The **Banks** dropdown.

The messages after an Import or Export appear at the right of the toolbar, and wrap onto a second line when they are long.

![Floating memory panel toolbar — Import, Export to Radio, Save VFO, Save to Bank and the Banks dropdown](../pictures/Memories_Banks_Bar.png)

**Right-click any tile** to get a context menu with **Recall**, **Rename**, **Change Mode** and **Delete** — quick edits without having to open the full editor:

![Right-click context menu on a memory tile showing Recall, Rename, Change Mode and Delete options](../pictures/Memories_Tile_Closeup.png)

**Save to Mem button** — A **Save to Mem** button appears below the S-meter on both the VFO A and VFO B panels. Click it to save the current VFO frequency, mode and all advanced settings as a new memory. A label input box appears — type a name (up to 12 characters) and press Enter or click Save. The new memory appears immediately in the floating panel.

![The Save to Mem button on a VFO panel, sitting next to the Segment dropdown](../pictures/Memories_Save_To_Mem_Button.png)

**Banks dropdown** — a **Banks** dropdown sits in the floating panel's toolbar alongside the Import and Export buttons. The first entry is always **📥 IWC Starter Bank (built-in)** — the bundled set of common watering-hole memories shipped with the app ([Memory Banks](#memory-banks)). Below that, any banks you've saved yourself appear ([Exporting to the Radio](#exporting-to-the-radio)). Select any entry and you are asked first, because loading a bank replaces the memories you have now with the bank's. Say yes and the tiles refresh. The dropdown resets to its placeholder after loading.

**Same controls everywhere.** The Memories window on the Radio page (`/radio`) has the same controls: Import and Export to the radio (the **RADIO** card; each button needs two presses, the second one marked **SURE?**), saving each VFO, Save to Bank and loading a bank. The RTTY Contest page's **MEM** key only tunes to a memory and opens the editor.

For full memory management — editing labels and frequencies, reordering, importing from and exporting to the radio, and memory banks — see [Use radio memories](#).

## Memories Editor

Access the full memories editor from **Memories** in the navigation bar.

![The full Memories editor page — Memory Banks bar at the top, Radio Channels bar, ADIF import card, advanced-fields toggle, and the editable memory table](../pictures/Memories_Editor_Page.png)

The editor shows all your saved memories in a table. For each memory you can edit:

| Field | Description |
|-------|-------------|
| Label | Name shown on the memory tile (up to 12 characters) |
| Frequency (MHz) | Frequency in MHz, e.g. 14.074 or 145.2125. VHF and UHF work here too, up to 1300 MHz *(new in v1.7.2-pre22; before that, one memory above 75 MHz stopped **Add Memory**, **Save** and the trash icon from working)* |
| Mode | Operating mode (LSB, USB, CW-U, DATA-U, FM, etc.) |
| Clarifier (Hz) | Clarifier offset in Hz |
| RX Clar | Whether the RX clarifier is enabled |
| TX Clar | Whether the TX clarifier is enabled |

**Advanced fields** — tick the **Show advanced fields** toggle at the top of the editor to reveal extra columns:

| Field | Description |
|-------|-------------|
| IF Width | The desired filter width |
| NB | Noise blanker on/off |
| NB Lvl | Noise blanker level, 1–20 |
| NR | Noise reduction (Off / NR1 / NR2) |
| AGC | AGC mode (Off / Fast / Mid / Slow / Auto) |
| Power | Transmit power in watts |
| Tone TX (Hz) | The CTCSS tone to send, 67.0 to 254.1. Put 0 for none *(new in v1.7.2-pre22)* |
| Tone RX (Hz) | The CTCSS tone to listen for. The receiver stays quiet until it hears it. Put 0 for none *(new in v1.7.2-pre22)* |
| Shift | Simplex, minus or plus *(new in v1.7.2-pre22)* |
| Offset (MHz) | How far the transmit frequency is from the receive one, e.g. 0.6 *(new in v1.7.2-pre22)* |
| Notes | Free-text notes, up to 100 characters |

**Only the tones, shift and offset are sent to the radio when you click the memory**, and only the ones you have filled in. IF Width, NB, NR, AGC and Power are kept with the memory, but IWC doesn't send them to the radio yet.

> **Important:** Advanced fields are kept **in IWC only**. They are stored in `memories.json` on your PC. The radio's own memory channels (used by the Import/Export buttons) have no room for them, so **Export to Radio** writes just the label, frequency and mode of each memory; the advanced fields stay in the app. See [What the radio keeps, and what IWC keeps](#what-the-radio-keeps-and-what-iwc-keeps).

### Tones and repeater shift

*New in v1.7.2-pre22.* Tick **Show advanced fields** to see these boxes. They are for FM and DATA-FM memories; in any other mode they are ignored.

- **Tone to open a repeater:** fill in **Tone TX** only. The receiver stays open.
- **Tone both ways:** put the same tone in **Tone TX** and **Tone RX**. The receiver opens only when it hears that tone.
- **Two different tones:** an Icom can't send one CTCSS tone and listen for another, so IWC sends the **Tone TX** one and leaves the receiver open.
- **Empty boxes** leave the radio's tone or shift as it is. Put **0** in a tone box, or choose **Simplex**, if the memory should switch it off.
- **A shift needs an offset.** With a shift and no offset, IWC leaves the shift alone.

IWC reads the tone back from the radio before switching it on. If the radio didn't take it, the tone is left off.

**What each radio does with the shift:**

| Radio | Shift |
|---|---|
| IC-7100 | Uses the radio's own duplex, DUP− or DUP+, with the offset |
| IC-7300, IC-7300MK2 | These have no repeater shift, so IWC uses split. **It overwrites the other VFO** with the transmit frequency, then switches split on. If the radio was showing one of its own memory channels, it goes to the VFO first. A **Simplex** memory switches split off |
| IC-9700 | Not sent yet, neither tone nor shift |

After a memory with a shift, the split or duplex stays on until you switch it off or click a **Simplex** memory. Check it before you transmit somewhere else.

- **Import** fills these boxes from the radio's FM channels. DTCS codes aren't read.
- **Save to Mem** doesn't fill them, and **Export to Radio** doesn't send them.
- **Scanning your memory list** sets only the frequency and mode, so tones and shift aren't changed as it goes round.

Click **Save** to save all changes. Click **Add Memory** to append a blank row. Click the **trash** icon on any row to delete that memory.

**Putting the list in order.** The order of the rows in the editor is the order everywhere else: the Mem panel tiles on the main page, and the order memories go to the radio ([Exporting to the Radio](#exporting-to-the-radio) - **Export to Radio** writes the first 99 in list order, so if your list is longer than the radio this is how you choose which 99 it gets). Two ways to change it:

- Click the **Label**, **Frequency** or **Mode** column heading to sort the whole list by that column; click it again to reverse the sort. Sorting by Mode keeps each mode's memories in frequency order.
- The three buttons at the right of each row move that memory **to the top**, **up one** or **down one**.

Either way the row numbers change as you go and the message above the table says what you did - and reminds you that the new order is only kept when you press **Save**. Reload without saving and the list goes back to how it was.

The **Pop Out** button opens the Memories page in a new browser tab — useful if you want to edit memories on a second monitor while the main control panel is open in the first.

**Save to Mem button** — When you click "Save to Mem" on a VFO panel, the app captures the **full live state** of that VFO at the moment you clicked it: frequency, mode, IF width, NB/NR/AGC, and power. The memory is added with the applicable advanced fields populated. Edit the label later from the Memories page.

## Importing from the Radio

The radio's built-in memory channels can be read into the app using the **Import** buttons at the top of the Memories page.

| Button | What it does |
|--------|-------------|
| **Import (Replace)** | Reads the radio's memory channels (001–099; on the IC-7100, all five banks A–E) and replaces ALL app memories with what is found. Your existing app memories are lost. |
| **Import (Add)** | Reads the radio's memory channels and adds them to your existing app memories without deleting anything. A channel whose frequency and mode are already in your list is left out, so pressing it twice doesn't make a second copy. The message after the import says how many were left out. |

Import reads up to 99 channels and takes up to 30 seconds; on the IC-7100 it reads all 495 (five banks of 99), which takes longer. A progress indicator is shown while it runs. Channels that are empty on the radio are skipped automatically.

> **Note:** Importing does not affect the radio — it only reads from it.

## Importing from ADIF

If you already keep a list of favourite frequencies in Log4OM (or any other logger that exports ADIF), you can bring them into IWC as memories without retyping. On the Memories page there is an **ADIF import** card with a single **Import from ADIF…** button.

![The ADIF import card on the Memories page](../pictures/Memories_ADIF_Import.png)

**What gets imported.** IWC reads every QSO record in the file and creates one memory per **unique combination** of frequency and mode. So if you've logged a thousand QSOs on 14.074 MHz FT8, you get just one memory called "14.074 DATA-U" — not a thousand duplicates.

**How modes are translated.** ADIF stores modes as a flat list (FT8, FT4, CW, SSB, RTTY, USB, LSB, AM, FM, etc.) but doesn't always specify upper/lower sideband for CW, RTTY or digital modes. IWC picks the convention most operators use:

| ADIF mode | IWC mode |
|---|---|
| USB / LSB / AM / FM | same |
| CW | CW-U |
| RTTY | RTTY-L |
| FT8 / FT4 / PSK / PSK31 / JT65 / JT9 / JS8 / MFSK / DATA / DIGITALVOICE | DATA-U |
| anything else | USB |

If a record has no frequency it's skipped silently — most loggers always include FREQ, but some legacy ADIF dumps don't.

**Duplicates are skipped.** Each new memory gets a label like `14.074 DATA-U` (frequency in MHz to three decimal places, then the mode). Before saving, IWC checks the existing memory list — if a memory with the same label already exists, the import skips it. This means **re-importing the same ADIF file is safe**: nothing is duplicated.

**Advanced fields are not imported.** ADIF doesn't carry IF Width, AGC, NB level, power, antenna selection, etc. Imported memories leave those fields empty, so clicking one of them tunes the radio and sets the mode but otherwise leaves the radio's current settings untouched. You can edit imported memories afterwards to add advanced fields if you want.

**Typical use case:** export your last six months of QSOs from Log4OM as ADIF, import here, get a memory bank of every frequency you've actually used recently — great as a starting point for a new contest list or as a personal "watering holes I care about" set.

## Exporting to the Radio

| Button | What it does |
|--------|-------------|
| **Export to Radio** | Writes your app memories to the radio starting at channel 001, overwriting ALL existing radio channels. |
| **Export to Radio (Add)** | Scans the radio for empty channels and writes your app memories into those slots only. Existing radio channels are not touched. A memory the radio already has, with the same frequency and mode, is not written again, so Import followed by Export to Radio (Add) doesn't make a second copy of every channel. The message after the export says how many were left out. |

> **Warning:** Export to Radio (Replace) overwrites all 99 radio memory channels. Make sure you have imported or backed up anything you want to keep first.

The radio has only 99 channels and the app can hold more, so if your list is longer than the radio, **Export to Radio** writes the first 99 in list order and stops. To choose which 99 go, put them at the top of the list first - sort by a column heading or use the row buttons ([Memories Editor](#memories-editor)) - and press **Save** before you export.

## Scanning Your Memories

**Scan** (on the Memory Panel toolbar, on the Classic page) and **M▸SCAN** (on the new radio panel) scan your memory list in IWC. IWC tunes the radio to each memory in turn, listens for a second (or the time you choose), and stops on the first memory with a signal. Press the button again (**Stop scan**, or **M▸SCAN**) to stop. Scanning only receives; it never transmits.

On the new radio panel the settings are in the **MEMORIES** window, in a part of its own called **M▸SCAN**: **WHAT TO SCAN**, **WHEN TO STOP**, **LISTEN FOR** and **ON A SIGNAL**, with **START SCAN** above them. The **M▸SCAN** key on the main display starts and stops the same scan with the same settings, so once they are set you don't need the window open. The lists described below are the same ones *(new in v1.7.2-pre22; before that they were under the **SCAN** and **RESUME** keys)*.

- **The stop level.** The list beside the button sets how strong a signal must be to stop the scan, from **S1** to **S9+20**. IWC reads the S-meter, so the radio's squelch doesn't matter for these. Set it above the band noise: if the scan stops on noise, choose a higher level. Your [S-meter calibration](calibrate-meters.md#calibrating-the-s-meter-receive) is used, so the level matches the meter you see.
- **Stop when the squelch opens.** The last choice in that list uses the radio's squelch instead of the S-meter, which suits FM repeaters and simplex channels *(new in v1.7.2-pre18)*. Set the squelch on the radio so that it is closed when there is no signal: if it is open all the time, the scan stops on the first memory. It follows the noise or S-meter squelch, not the tone squelch, so a signal without the right tone stops the scan too. If the radio doesn't answer when IWC asks about its squelch, the scan stops and says something went wrong.
- **One reading isn't enough.** The signal has to reach the level, or the squelch has to be open, on two readings in a row, so a burst of static doesn't stop the scan.
- **How long it listens.** The next list sets how long IWC listens on each memory: **half a second**, or **1, 2, 3** or **5** seconds *(new in v1.7.2-pre21; half a second is new in v1.7.2-pre22)*. It starts at 1 second. Half a second gets round a long list sooner, but may miss a signal. Choose a longer time if the scan goes past signals because the radio's squelch is slow to open. The scan then takes longer to go round: 20 memories at 3 seconds take over a minute. You can change it while a scan is running. On the radio panel it is **LISTEN FOR**. It doesn't affect the radio's own scans.
- **Frequency and mode only.** Each step sets the frequency and the mode on the VFO you're using, as clicking a memory does.
- **What happens on a signal.** The next list chooses it, for your list and for a bank *(new in v1.7.2-pre18)*. **Stop on a signal** ends the scan there, as before. **Go on after 5 s** stays five seconds, then moves on. **Go on when the signal has gone** stays until there has been no signal for about 3 seconds, so gaps in speech don't move it on. You can change it while a scan is running. On the radio panel it is **ON A SIGNAL**. It is separate from the radio's own **Scan resume** below.
- **To carry on**, press **Scan** again. The scan starts from the memory after the one where it stopped.
- **The scan stops by itself** if the radio transmits, if you tune the radio away from the memory, or if the radio disconnects. The message under the buttons says why it stopped.
- The scan uses your list in IWC, not the memory channels on the radio, and you need at least two memories with a frequency.

### Scanning a bank

The scan doesn't have to use the memories you have now: it can scan one of your saved [memory banks](#memory-banks) instead, without loading it. Your memories stay as they are. This is handy when your list runs from 80 m to 6 m and holds SSB, data and AM channels, but you only want to scan a few of them: make a bank for each set you scan, such as "Scan HF" and "Scan 6m" *(new in v1.7.2-pre12)*.

1. Make the bank: press **New bank…**, tick the channels to scan, and save it. See [Making a bank by ticking channels](#making-a-bank-by-ticking-channels).
2. Choose it in the list beside **Scan**: **Scan my memory list**, or **Scan bank:** and the bank's name. Until you have saved a bank, the list says that none is saved yet. On the radio panel, the banks are in the **MEMORIES** window, in the **M▸SCAN** part, under **WHAT TO SCAN**.
3. Press **Scan** (**M▸SCAN** on the radio panel). The message says **Scanning bank** and the bank's name.

Everything else works as for the memory list: the stop level or squelch, two readings in a row, and carrying on from where it stopped. A bank holds copies of memories, so changing a memory in your list doesn't change its copy in the bank: add it to the bank again.

### Going to a memory by its number

*New in v1.7.2-pre29.* On the new radio panel you can go straight to a memory in the list that **M▸SCAN** is using. Press **ENT** in the box of the VFO you're using. The keypad opens on **CHANNEL** and names the list, for example "M▸SCAN is using bank Scan 6m. Type a place in it, 1 to 7." Type the number and press **ENTER**.

- **What the number counts.** It is the memory's place in your memory list, or in the bank being scanned, counting only memories that have a frequency. So 5 is the fifth one the scan visits.
- **The scan stops there.** Press **M▸SCAN** to carry on from the memory after it.
- **When it applies.** It works while the scan is running, and after it stops until you tune away. After **MEMO**, **VFO** or **BANK**, a number is one of [the radio's own channels](../reference/radio-panel.md#channel-on-the-ent-keypad) again.
- **Step through the list.** **◂M.CH** and **M.CH▸** go to the memory before or after the one you are on, and round again at the ends. The scan stops there. To step through the radio's own channels again, press **MEMO**, **VFO** or **BANK**, or tune away. *New in v1.7.2-pre31: before that, these keys always went to the radio's own channels.*
- **See the number.** While the scan runs, and after it stops, the VFO box shows the place it is on, such as **SCAN 3**. It is the same number you can type *(new in v1.7.2-pre30)*.
- To type a frequency instead, press **FREQ** first.

### The radio's own scans

On the IC-7300, IC-7300MK2 and IC-7100 the stop-level list also has the radio's own scans, under **The radio's own scan**. Choose one and press **Scan**. They are the same scans as on the radio's SCAN screen *(new in v1.7.2-pre11)*:

- **Memory scan** scans the radio's memory channels. **Select memory scan (SEL channels)** only visits the channels marked SEL on the radio; the radio won't start it until at least 2 channels are marked. IWC puts the radio in memory mode first.
- **Mode select scan** (IC-7100 only) scans the memory channels set to the same mode as the one the radio is on.
- **Programmed scan (edges P1 to P2)** sweeps between the scan edges stored in channels P1 and P2. **Fine programmed scan** does the same, slowing down on a signal. IWC puts the radio on the VFO first.
- **ΔF scan ±5 kHz** to **±1 MHz** sweeps either side of the frequency the radio is on, by the span you choose. **Fine ΔF scan** uses the span already set on the radio. These work from the VFO or a memory channel.

The **Scan resume** list beside it sets what the radio does when it finds a signal: **Resume on** pauses about 10 seconds and then moves on; **Resume off** stops on the signal. The radio can't be asked which it is set to, so the list shows what IWC last set.

- **The radio decides where to stop**, using its squelch. With the squelch open every channel counts as a signal, so a memory scan with resume on moves on about every 10 seconds.
- **The message under the buttons** shows the frequency as the radio scans.
- Press **Stop scan** to stop. If the radio transmits or disconnects, IWC marks the scan stopped. The radio doesn't report its scan, so one that stops by itself, or is stopped on the radio's front panel, isn't seen: press **Stop scan** to clear it. The radio stays where the scan stopped.
- Classic, Experimental and the new radio panel all have these scans. On the radio panel they are under the **RADIO SCAN** key, and what they do on a signal is at the bottom of the same list ([Radio Panel](../reference/radio-panel.md)).
- The IC-9700 has none of these yet: IWC doesn't send it scan commands.

## Memory Banks

Memory banks let you save the current memory list under a name and reload it later. This is useful if you use different sets of memories for different operating scenarios — for example a "Daily" bank for regular operating and a "Contest" bank with contest-specific frequencies.

The **Memory Banks** bar appears at the top of the Memories page.

**Saving a bank:**

1. Set up your memories as you want them (add, edit, import from radio, etc.) and click **Save** on the editor form.
2. Click **Save As…** in the Memory Banks bar.
3. Type a name for the bank (e.g. "Contest") and click OK.
4. If a bank with that name already exists, you are asked to confirm overwrite.

The bank is saved immediately. Your current working memories are unchanged.

A bank holds every field of every memory, advanced fields included. Before the fix on 2026-09-20 loading a bank kept only label, frequency, mode and the clarifier settings, so the IF width, NB, NR, AGC, power and notes captured by **Save to Mem** were quietly dropped every time a bank was loaded. A bank saved with an older version still has those fields in the file - they were saved, just not loaded - so loading it again with the current version brings them back.

**Loading a bank:**

1. Select a bank from the dropdown.
2. Click **Load**.
3. Confirm the prompt — the current memory list is replaced with the bank contents and the page reloads.

### Making a bank by ticking channels

This is the easy way to make a bank for scanning. It works in the **Memory Panel** (Classic and Experimental) and in the **MEMORIES** window of the radio panel.

1. Press **New bank…**.
2. Type a name for the bank.
3. Tick the channels to have in it. You can press anywhere on a line. **Tick all** and **Untick all** are there for long lists.
4. Press **Save**. If a bank already has that name, you are asked before it is replaced.

The bank is then in the list beside **Scan**.

To change a bank later, press **Edit bank…**. Its channels are at the top of the list, already ticked, with the rest of your memories below. Untick what you don't want, tick what you do, and press **Save**. On the radio panel, choose the bank under **BANK** first.

The same window also does these:

- **Rename the bank:** type a new name over the old one, then press **Save**. A name another bank already has is refused.
- **Put it in frequency order:** tick **Put the bank in frequency order**, then press **Save**. The scan follows the bank's order. Channels you add later go on the end, so tick it again after adding some. This one works for a new bank as well.
- **Delete the bank:** press **Delete bank**, then **Yes, delete it**. It can't be undone.

If a bank is being scanned when you rename or delete it, the scan stops. Start it again.

Neither one loads the bank or changes your memories.

### Adding one memory to a bank

You can copy a single memory into a bank without loading the bank:

- In the **Memory Panel**, right-click a memory, choose **Add to bank…**, and pick the bank.
- In the **MEMORIES** window of the radio panel, right-click a memory under **CHANNELS** (or press **CHANGE…**, then the memory), choose **Add to a bank…**, and pick the bank.

The copy goes on the end of the bank. If it is the bank you have loaded, it is added to your memories as well.

### Taking one memory out of a bank

In the Memory Panel, open the **Banks…** list, choose **Show a bank's entries…**, and pick the bank. Its memories are listed without loading it; press **✕** beside one to take it out of the bank. If it is the bank you have loaded, the matching memory in your list goes too.

**Renaming a bank:**

1. Select the bank from the dropdown.
2. Click **Rename…**, type the new name and click OK.

**Deleting a bank:**

1. Select the bank from the dropdown.
2. Click **Delete** and confirm.

Deleting a bank does not affect your current working memories.

Banks are stored in `%APPDATA%\MM5AGM\Icom Web Control\memory-banks.json` and are not affected by importing from or exporting to the radio.

## IWC Starter Bank

IWC ships with a built-in **starter bank** of common watering-hole memories — pre-populated, region-aware, and ready to load with one click. New users get a useful set of memories without having to type in every FT8 frequency by hand; experienced users can pick and choose which entries to keep.

![Floating Mem panel with the IWC Starter Bank loaded — every common watering-hole frequency for the current region in one bank](../pictures/Memories_Starter_Bank_Loaded.png)

**What's in it (typical entry counts vary slightly per region):**

- FT8 calling frequencies on every band from 160m to 6m (plus 4m in Region 1)
- FT4 calling frequencies for all bands where FT4 is active
- 60m channels — five fixed USA channels for Region 2, or the WRC-15 secondary allocation for Region 1
- SSB DX windows and general SSB calling — region-specific (Region 1 uses 14.195 for DX, Region 2 uses 14.230, etc.)
- CW DX windows on every band
- RTTY centres
- The NCDXF/IBP beacon sub-band on 10m
- 10m FM (29.600) and 6m SSB

Each entry has suggested values, kept with the memory but not sent to the radio, for AGC, NB, NR, and power — for example, FT8 entries set AGC to **Slow**, NB **off**, NR **off**, Power **25 W**. SSB entries use AGC **Mid** and 100 W; CW uses AGC **Fast**. The IF Width field is deliberately left blank so your own filter preference takes effect.

**Loading the starter bank.** The starter bank appears as a permanent entry at the top of the **Banks** dropdown — labelled **📥 IWC Starter Bank (built-in)** — both on the main page (in the floating Mem panel) and on the full Memories editor page. Loading it works exactly like any other Memory Bank ([Exporting to the Radio](#exporting-to-the-radio)): selecting it loads the bank's contents into your working memory list, replacing whatever is there. The new entries then appear in the Mem panel as clickable tiles — click any tile to QSY VFO A to that frequency and mode, or use the Memories editor to change labels, edit fields, delete entries you don't want, etc.

On the **Memories editor page** a confirmation dialog appears before the load (same as for other banks). On the **floating Mem panel** the load happens immediately on dropdown change (also the same as for other banks).

**The built-in starter bank cannot be deleted** — its **Delete** button on the Memories editor is greyed out when the starter bank is selected. If you accidentally delete some of its entries from your working memories, just select the starter bank again from the dropdown and reload — your missing entries come back. (Any other customisations you've made since the previous load are replaced too, so save your work as a named bank with **Save As…** first if you want to preserve it.)

**Region awareness** — the starter bank entry shows the same name regardless of region, but the data loaded depends on the Band Plan in **Settings → [Radio Connection](../reference/settings.md#radio-connection)**. Setting it to Region 1 loads `starter-bank-region1.json` (40 entries including 4 m), Region 2 loads the Americas bank with the five USA 60m channels, and so on. To switch regions, change the Band Plan in Settings, click **Save Settings**, then return to the Memories page or Mem panel and reload the starter bank — you'll get the new region's data.

**Editing freely** — once a starter entry is in your memory list, it's just an ordinary memory. Edit the label, change the power, add notes, delete it — anything you can do with a Save-to-Mem memory you can do with a starter entry. The starter bank file itself is read-only and shipped with the app, so your edits never affect what other users see; you can always click **Add Missing** to restore the original entry if you change your mind.

**Where the files live** — the starter banks are in `wwwroot/data/starter-bank-*.json` inside the install folder. They're plain JSON; if you want to look at the source data or contribute corrections, the format is one object per entry with frequency in Hz, mode, and the same advanced-field set the in-app memories use.

**Splitting the starter bank into themed banks.** The full starter bank is a mixed bag — FT8, SSB, CW, RTTY, FM and beacons all in one list. If you'd rather have **separate banks per mode** so you can load just FT8 frequencies on a contest weekend, or just CW for a quiet evening, click **Create themed banks…** on the Memory Banks bar. IWC reads the current region's starter bank and writes the contents out as up to six named banks:

![Create themed banks confirmation dialog — names the six banks that will be created (FT8 / FT4 / CW / SSB / RTTY / FM) and confirms existing banks of the same name are left alone](../pictures/Memories_Create_Themed_Banks_Dialog.png)

| Bank | Contains |
|---|---|
| **FT8** | Every entry whose label includes "FT8" — typically 1.840 / 3.573 / 5.357 / 7.074 / 10.136 / 14.074 / 18.100 / 21.074 / 24.915 / 28.074 / 50.313 MHz, plus 70.154 MHz in Region 1 |
| **FT4** | Every "FT4" entry on the bands where FT4 is active |
| **CW** | Every entry whose mode is CW-U or CW-L (the band-edge CW DX windows, plus the 10m beacons sub-band) |
| **SSB** | Every USB/LSB entry that isn't already in FT8/FT4 (i.e. the voice SSB calling and DX windows) |
| **RTTY** | Every RTTY-L / RTTY-U entry |
| **FM** | Every FM entry (typically 10m FM at 29.600 MHz) |

Themes that come out empty for your region are quietly skipped. If any of the themed names clash with banks you've already created (e.g. you've hand-built your own "FT8" bank), IWC asks before overwriting them — say "no" and your custom bank is left alone.

Once created, these banks appear in the **Banks** dropdown just like any user-saved bank. Loading "FT8" replaces your working memories with the FT8 entries; loading "SSB" replaces them with the SSB entries; etc. You can edit, rename, or delete them like any other bank, and re-running **Create themed banks…** is safe — it won't touch anything that already exists unless you tell it to.

## A one-click "FT8 setup" (or any mode) workflow

The IC-7300 has its own **Preset** function — on the radio, **MENU → SET → Preset** (second page of the Set menu) opens a list of five preset memories. Two come pre-programmed from the factory (**Normal** and **FT8**); memories 3, 4 and 5 are blank for you to fill. Loading a preset re-applies a saved bundle of connector and mode-related settings on the radio itself — for example, the **FT8** preset sets the radio up for data operation in one step. Those presets live in the radio and are managed from the radio's front panel; IWC doesn't drive them over CI-V.

IWC's own **memory channels** take you to a frequency and mode from the browser with one click. The two work together: use the radio's Preset for its connector and audio settings, and an IWC memory for the frequency and mode.

If you want a browser-side "one click for FT8" (or SSB, CW, RTTY…) workflow:

1. Tune to your favourite frequency on the radio and set the mode.
2. Click **Save to Mem** on the VFO panel.
3. Optionally edit the label and notes from the Memories page (e.g. "20m FT8").

Next time, click that memory tile in the floating Mem panel and you're back on that frequency and mode. The IF width, NR, NB, AGC and power are saved with the memory too, but IWC doesn't send them to the radio yet.
