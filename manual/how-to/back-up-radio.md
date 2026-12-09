# Back up and restore the radio

## Backup & Restore

**Two different saves.** The Settings page has two ways to save, and they save different things:

| | Backup & Restore | Radio Menu |
|---|---|---|
| **What it saves** | IWC's own settings: COM port, band plan, memories, DX cluster, per-band memory and the rest | The radio's own menu settings: what you see when you press **MENU** and touch **SET** on the radio |
| **Where those settings live** | On this PC, in `%APPDATA%\MM5AGM\Icom Web Control` | Inside the radio |
| **Button** | **Export full backup** | **Save radio menu to file** |
| **File** | `iwc-backup-YYYYMMDD-HHMMSS.zip`, in `%APPDATA%\MM5AGM\Icom Web Control\Backups` | `IWC radio menu <model> <date> <time>.ini`, in `%APPDATA%\MM5AGM\Icom Web Control\Radio menus` |
| **Open it with** | Unzip it; the files inside are JSON | Notepad, or any text editor |
| **Putting it back** | **Import this one** (or **Import from another file…**), then restart IWC | **Load this one** or **Load from another file…**, then tick what to send |
| **Changing one setting** | Change it on the Settings page | **Change radio settings…**, pick the new value, then send |
| **Does it change the radio?** | No | Saving only reads the radio. Loading changes only the items you tick |

Use **Backup & Restore** to move IWC to a new PC or undo a change to IWC's settings. Use **Radio Menu** to keep a record of how the radio itself is set up, for example before a factory reset or a firmware update, or to keep one file for contesting and another for everyday use. Neither save includes the other: the backup zip has no radio menu settings in it, and the radio menu file has none of IWC's settings.

### Backup & Restore

At the bottom of the Settings page (below the Save Settings button) are two buttons for exporting and importing your complete IWC user data as a **single zip file**. This rolls up everything you've customised across the app into one file:

| File in the zip | What it contains |
|---|---|
| `appsettings.user.json` | Radio model, COM port, baud rate, band plan, SDR settings, DX cluster login and watch list, CW memory messages, external app paths, per-band Width/Shift/Mode/Antenna memory, RF Gain, Squelch, antenna selections |
| `memories.json` | Your radio memory channels (with all advanced fields) |
| `memory-banks.json` | Saved memory banks (named sets) |
| `calibration.user.json` | Meter calibration overrides (if you've adjusted any meter scales) |
| `labels.user.json` | Accessible-label customisations (if you've translated or renamed any controls) |

Plus a small `README.txt` recording when the backup was taken and which IWC version produced it.

**Live radio state** (current frequency, mode, etc.) is deliberately **not** backed up — that's transient state that resets to whatever the radio reports the next time you connect.

**Export full backup**

Click **Export full backup** to save a single file named `iwc-backup-YYYYMMDD-HHMMSS.zip` in `%APPDATA%\MM5AGM\Icom Web Control\Backups`. The page shows where it went. **Open that folder** opens it in Explorer on the PC that runs IWC, and **Download a copy** fetches the zip to the browser you are using, which helps when that is another PC. Copy it somewhere safe as well — OneDrive, a USB stick, or your shack laptop — because a backup on the same PC is lost with that PC. Re-export occasionally as your setup evolves.

**Import this one** (*new in v1.7.1-pre14*)

Under the export buttons, **Saved backups** lists every zip in the `Backups` folder, newest first, with the date it was saved and its size. Press **Import this one** beside the backup you want and confirm the replacement. There is no need to find the folder in a file picker.

**Import from another file…** is for a zip kept somewhere else, such as one copied from another PC or a USB stick: pick it and confirm the replacement.

Either way, each replaced file is preserved as a `.bak` Each replaced file is preserved as a `.bak` in `%APPDATA%\MM5AGM\Icom Web Control\` so you can recover if the import causes problems. If anything goes wrong mid-import, every file written so far is rolled back automatically.

**You must restart IWC after importing.** Most services (radio connection, DX cluster, SDR streaming, rigctld server) only read their files at startup, so changes only take full effect after a restart. The app displays a reminder when the import completes.

**Typical use cases:**

- **New PC** — install IWC, copy your exported zip across, import. You're up and running in under a minute with all bands, memories and DX watch list intact.
- **Before a Windows rebuild or major update** — export, then re-import after the rebuild.
- **Sharing setup with a friend** — export and email them the file. They get a working starting point (though they'll want to change the callsign and possibly the COM port).
- **Experimenting safely** — export before trying something risky; import the file to revert if it goes wrong.

The files inside the zip are plain JSON; you can extract and inspect or hand-edit them if needed. They live at `%APPDATA%\MM5AGM\Icom Web Control\` and are also accessible directly without going through the export.

### Radio Menu

**Change radio settings…**

The quickest way to change one of the radio's menu items is **Change radio settings…** in the **Radio Menu** section. IWC reads every item from the radio, several seconds, and lists them, grouped as the radio's menu is, each with its value now:

- Pick a new value from the item's list. Every list holds only the settings the radio offers. The keyer's **Present Number** has too many settings for a list, so type the number instead; if the value is not one the radio takes, the Note column says so and nothing can be sent.
- **My Call** is a box to type in: up to 10 letters, numbers and `/ @ . -`. **NTP Server Address** takes up to 64 characters.
- Type in **Find an item** to show only matching items, for example `TX Delay` or `Beep`. Tick **Show only what I have changed** to check your changes before sending.
- Each changed item is highlighted and its Note says what it was. **Undo my changes** puts them all back. Items marked **TX** change how or when the radio transmits.
- The CI-V and network items, and the date and time, are shown but cannot be changed here. A wrong CI-V or network setting would cut IWC off from the radio, and the clock is set on the radio or by NTP.
- A few items cannot be changed here. The colours can be edited in a saved file and loaded (below). The scope's fixed edges and the FM split offsets are changed on the radio; a saved file can only put them back as they were.

**Nothing is sent until you press Send my changes to the radio** and confirm the list. IWC sends each change, reads it back, and shows **Sent and read back** or what went wrong. Then it saves a new radio menu file (below), so you have a record of the radio after the change. **Read the radio again** refreshes the list, for example after changing something on the radio itself.

**Save radio menu to file**

Click **Save radio menu to file** in the **Radio Menu** section of the Settings page. IWC reads every item of the radio's menu, 270 items, then the front panel settings the menu does not hold, about ten seconds in all, and writes the file. The menu is saved for the IC-7300MK2.

On the **IC-7300, IC-7100 and IC-9700** the same key saves the **front panel settings only**: IWC does not hold those radios' menus yet, so the file has the `[File]` lines and the `[Front panel]` section and nothing else. Loading, the reminder to save and the check when you close IWC work the same way. **Change radio settings…** stays IC-7300MK2 only. These three are new in v1.7.1-pre15 and have not been tried on a radio yet. The commands come from each radio's CI-V manual. Which settings each radio keeps per mode or per band is assumed to be the same as on the IC-7300MK2, so please tell us if one doesn't load back.

The file goes in `%APPDATA%\MM5AGM\Icom Web Control\Radio menus`, with IWC's other files, on the PC that runs IWC. The page shows the full path after each save, and **Open that folder** opens it in Explorer. If you use IWC from a browser on another PC, pick the file under **Saved files** and click **Download a copy** to get it on that PC.

The file is grouped the way the radio's menu is. Each line shows the item and its value as the radio's screen shows it. After the `;` come the 1A 05 menu number and what the radio answered:

```ini
[SET > Tone Control/TBW > TX > SSB]
TBW (MID) = 300-2700 Hz                  ; 00 15 = 14  [TX]

[SET > Function]
Beep Level = 50%                         ; 00 22 = 01 28
```

- **`[TX]`** marks items that change how or when the radio transmits. Load leaves these unticked.
- **`(no answer)`** means the radio did not reply for that item, usually because it does not apply to the radio's current setup. On the IC-7300MK2, *Display Language* and *Japanese Morse Decode* may show this.
- Save as many files as you like and rename them for how you use the radio, for example `IWC radio menu contest.ini`.

At the end of the file, a **Front panel** section holds the settings you make with the knobs and buttons rather than in the SET menu. That is every one IWC can read, 27 in all, except the volume (AF gain) and the frequency:

- **Receive:** RF GAIN, SQL, AGC, PREAMP, ATT, IP+, NB and NB LEVEL, NR and NR LEVEL, AUTO NOTCH, MANUAL NOTCH with its NOTCH POSITION and NOTCH WIDTH, and TWIN PEAK.
- **Transmit:** RF POWER, MIC GAIN, COMP and COMP LEVEL, MONITOR and MONITOR LEVEL, VOX GAIN and ANTI VOX. VOX itself (on or off) is never saved or loaded.
- **CW:** KEY SPEED, CW PITCH, BK-IN (OFF, SEMI or FULL) and BK-IN DELAY.

The IC-7300MK2 keeps most of these as one setting for every mode and band. Four it keeps separately: **AGC for each mode** (USB, LSB and FM share one; CW, AM and the others have their own), and **PREAMP, ATT and IP+ for each band**. IWC saves those for the mode and band the radio is on when you save, and shows which in brackets:

```ini
[Front panel]
RF GAIN = 100%                           ; CI-V 14 02
AGC (USB) = MID                          ; CI-V 16 12
PREAMP (20m) = P.AMP1                    ; CI-V 16 02
NB = OFF                                 ; CI-V 16 22
RF POWER = 25%                           ; CI-V 14 0A  [TX]
MIC GAIN = 50%                           ; CI-V 14 0B  [TX]
KEY SPEED = 20 WPM                       ; CI-V 14 0C  [TX]
```

To keep AGC for another mode, or PREAMP for another band, put the radio on it and save another file.

The other radios differ in a few settings:

| Radio | PREAMP | ATT | IP+ |
|---|---|---|---|
| IC-7300MK2, IC-7300 | OFF, P.AMP1, P.AMP2 | OFF, 20dB | yes |
| IC-7100 | OFF, P.AMP1, P.AMP2 (on 2 m and 70 cm, P.AMP1 is the radio's ON) | OFF, 12dB | no |
| IC-9700 | OFF, P.AMP, EXT P.AMP, P.AMP+EXT (the built-in preamp and an external one) | OFF, 10dB | not saved: the radio can set it but not report it |

On the IC-7100 and IC-9700 the bands in brackets include **2m**, **70cm** and **23cm**. On the IC-9700 IWC reads the band you are using (MAIN).

Saving only reads the radio. Nothing on the radio changes.

**Reminders to save**

IWC reminds you to save when it looks worth doing. When IWC starts, a banner at the top of the page says so if:

- the radio's settings have never been saved;
- a front panel setting is not what your newest file holds, for example *Mic gain changed from 50% to 30%*. The message spells each setting out in words, such as *Squelch* for SQL and *Automatic gain control* for AGC; the file keeps the names the radio uses. AGC, PREAMP, ATT and IP+ are only compared when the radio is on the mode or band they were saved for;
- your newest file is 30 days old or more;
- your newest file was saved before IWC saved the front panel settings.

**Save now** saves straight away. **Not now** hides the banner for 7 days. The same line always shows under **Save radio menu to file** on the Settings page, whatever you chose in the banner. Changes made in the radio's own SET menu are not checked, because reading the whole menu takes several seconds; the 30-day reminder covers them.

When you stop IWC from the tray icon, it reads the front panel settings again. If one has changed since your newest file, it asks whether to save first.

**Loading a file**

Pick a file from **Saved files** and click **Load this one**, or click **Load from another file…** to pick a file from anywhere else, such as one a friend emailed you. IWC reads the radio again and shows a table of what would change: the item, its value on the radio now, and its value in the file. **Nothing is sent at this point.**

- Items that would change have a tick box. Items marked **TX** start unticked; tick them only if you want them.
- Items already the same are hidden. Tick **Show items that are already the same** to see them.
- Items that cannot be loaded say why in the Note column, for example a value the radio does not offer.
- **The CI-V and network items are never loaded**, because a wrong one would cut IWC off from the radio, and nor are the date and time. Change them on the radio if you need to.
- The **front panel settings** are listed first. The receive ones start ticked; the transmit and CW ones are marked **TX** and start unticked.
- **AGC, PREAMP, ATT and IP+ load only on the mode or band they were saved for.** On any other, the Note column says where they were saved, for example *Saved for 20m; the radio is on 40m now*. Go there and load the file again to set them.
- **A file saved by an older IWC still loads**, with whatever front panel settings it has. A file saved before IWC saved any puts the menu back as before, and the page notes that the file has no front panel settings.

Press **Send ticked items to the radio** and confirm. IWC sends each ticked item, reads it back, and shows **Sent and read back** or what went wrong.

**Editing the file.** You can change a value in Notepad before loading it. Change the text after `=`, as the radio's screen would show it, and leave the part after `;` alone. For example, to set the HF TX Delay to 20 ms:

```ini
[SET > Function > TX Delay]
HF = 20 ms                               ; 00 29 = 00  [TX]
```

The value after `=` is what counts; the numbers after `;` are only used when you have not changed the value. Capitals, spaces and a leading `+` do not matter, and you can leave the unit off (`20` works as well as `20 ms`). The value must be one the radio offers: `ON` is not, because this item's settings are OFF, 10, 15, 20, 25 and 30 ms. If you type something the radio does not offer, the Note column says so and lists what the item takes. A colour is written `R 255 G 128 B 0`, each from 0 to 255. The scope's fixed edges and the FM split offsets can only be put back as they were saved, not edited.
