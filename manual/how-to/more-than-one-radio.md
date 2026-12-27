# Use more than one radio

*Changed in v1.7.2-pre24.*

You can set up Icom Web Control for as many radios as you have, but **only one copy of Icom Web Control or Yaesu Web Control can run at a time**. With two running, two transmitters could be on at once, and that can destroy a radio.

Each radio can have a **profile**: its own settings, memories, logs and recordings. You start the program with the profile's name, as you do in WSJT-X.

!!! danger "Transmitting on one radio can destroy the receiver of another"
    Power from one radio can get into the others through their aerials, even when only one radio is connected to the PC. IWC and YWC can't detect or prevent that.

    - Never join two radios to one aerial with a plain T or splitter. Use a switch that disconnects the radio not in use, or a proper transmit/receive changeover unit.
    - Separate aerials close together can also pass enough power to do damage.
    - If you are not sure, disconnect the aerial from the radio you are not using.

## Give a radio its own profile

Leave your first radio as it is: with no name, everything stays where it has always been. For each other radio, make a shortcut:

1. Copy the Icom Web Control shortcut on your desktop, and rename the copy, for example *Icom Web Control IC-7100*.
2. Right-click the copy and choose **Properties**.
3. At the end of **Target**, after the closing quote, add a space and `--rig-name=` with a name for the radio:

    ```
    "C:\Program Files\MM5AGM\Icom Web Control\Icom_Web_Control.exe" --rig-name=IC-7100
    ```

4. Click **OK**, then start IWC with the new shortcut. The new profile starts with nothing set, so choose the radio and its COM port as you did the first time.

The name can have up to 40 letters, digits, spaces, hyphens, underscores and full stops. Put quotes round a name with a space in it: `--rig-name="IC-7300 shack"`. `-r IC-7100` works too. You can add a page name as well, for example `--rig-name=IC-7100 rtty-contest`.

The name is shown in the browser tab, in the icon by the clock and in the name of a backup file. **Restart** in Settings comes back to the same profile.

A profile's files are in a folder of their own beside the usual one: `%APPDATA%\MM5AGM\Icom Web Control - IC-7100`. Deleting a shortcut doesn't delete them.

On macOS and Linux, add `--rig-name=IC-7100` to the command that starts IWC.

## Change to another radio

1. Start the shortcut for the radio you want.
2. A red window warns you that another copy is running, and asks which one you want.
3. Click **Close it and start ...**. The running copy stops transmitting and closes, and then the new one starts.

**Keep ...** leaves the running copy as it was and opens its page. Closing the red window does the same.

It works the same way between Icom Web Control and Yaesu Web Control, and if you start the same radio twice.

Check that WSJT-X, your logger and your other programs are set for the radio you are about to use. IWC doesn't change them.

If the running copy doesn't close within 15 seconds, it is ended and you are told to **check that its radio isn't transmitting**. If it is an older version, or belongs to someone else signed in to the PC, IWC can't close it: close it yourself, with **Exit** on its icon by the clock.

## What this can't stop

- The aerial danger above: a radio that no program is using is still on its aerial.
- The radio's own microphone, key, foot switch and TUNE button, and VOX or break-in that is switched on in the radio.
- Another program connected straight to a radio on its own COM port.
- IWC or YWC on another PC or in Docker. **Containers can't see each other.**

There is a second safeguard. If two copies ever do have a radio connected at the same time, neither will transmit, and every page shows **RECEIVE ONLY: more than one radio is connected**. Close one of them. If IWC says it **couldn't check whether another radio is connected**, it won't transmit either: the message names a folder that IWC must be able to write to.

Some radios have a setting of their own that blocks transmitting. The manuals describe **TX Inhibit** on the IC-7300, IC-7300 MkII and IC-7610, **PTT Lock** on the IC-705, and **TX INHIBIT** on the FT-710 and FTX-1. See your radio's manual for where it is. IWC doesn't set it for you, and I haven't tried any of them.

!!! note "What has been tried"
    Changing between copies on Windows, with simulated radios. Not yet with real radios, and not on macOS or Linux.
