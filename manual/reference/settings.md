# Settings

Access Settings from the navigation bar or by clicking the settings icon. Changes take effect only after clicking **Save Settings**.

**Tabs** (*new in v1.7.1-pre5*). A row of tabs along the top groups the settings: **Overview**, **Radio**, **Spectrum**, **Programs & Spots**, **CW & RTTY**, **Voice & Accessibility**, **Rotator**, **Network** and **Backup**. Click a tab to see just that group. **All settings** shows the whole page in one list, as it was before the tabs. The arrow keys move between tabs too, and the page opens on the tab you used last. A link such as `/Settings#tab-rotator` opens a tab directly. **Save Settings** shows on every tab.

**Unsaved changes.** Once you change anything on the page, a yellow bar at the bottom says the changes are not saved yet, with its own **Save Settings** button. If you try to leave the page before saving, the browser asks first. Changing a setting back to what it was makes the bar go away. A page that was already open in another tab (the main page, for example) keeps the old setting until you reload it.

**Finding a setting.** The search box at the top of the page finds a setting by its name, by words in its help text, or by a word you might try for it, such as *sideband* or *PTT*. Matching settings are listed under the box, from every tab, and the sections with no match are hidden while you search. Choose a result to open its section and jump to it; press Esc to clear the search and put the page back as it was. Each setting also has its own link, such as `/Settings#band-plan` added to your IWC address, which you can bookmark or send to someone.

At the top of the page, the **Network Access URLs** card lists the addresses you can use to reach IWC from this PC and from other devices on the LAN; the **Current Configuration** card on the right shows a one-line summary of what IWC is using right now (radio model, serial port, baud rate, network interface, web port, SDR device). The web port shown here is whichever port IWC actually managed to bind — usually 8080 but possibly 8081–8089 if 8080 was already in use on your PC.

![Top of the Settings page — Network Access URLs and Current Configuration cards](../pictures/Settings_Network_Config.png)

### Changes that need a full app restart

Most settings take effect the moment you click **Save Settings**. A few — radio model, network interface, and HTTP port — need a full IWC restart to apply cleanly because they affect how the app is bound to the operating system, or because they change what the server renders into the HTML of every open browser tab. When you change one of these, the Settings page shows a yellow **"Restart Icom Web Control to apply your changes"** banner above the rest of the page with a one-click **Restart Now** button:

![Restart Required banner — appears above the rest of the page when a setting that needs a restart is changed; the Restart Now button stops and restarts IWC](../pictures/Settings_Restart_Required.png)

Clicking **Restart Now** stops IWC and (when running as the installed exe) automatically relaunches it. The browser briefly shows a "Icom Web Control has stopped" overlay during the restart; just reload the tab once IWC is back. When running from source via `dotnet run`, the auto-relaunch is skipped — you'll need to start `dotnet run` again manually.

## Quick settings

*New in v1.7.2.* Some switches are worth changing while you operate. **Quick settings** in the top bar lists them, each with an **ON** / **OFF** button, so you don't have to open Settings. It is on Classic, the Experimental UI, RTTY Contest and the Controls page, and on Radio and Radio-S it is the **QUICK** key beside **MENU**. A change takes effect and is saved at once, with no **Save Settings** to press, and other open pages follow it.

- Follow the band plan: the same as **Change mode automatically when tuning from the band plan**.
- RTTY tuner sets and holds the mode. Switch it off with the tuner open and the radio stays in whatever mode you choose next.
- RTTY Auto tunes the signal in.
- CW Reader mode uses APF.
- Show transmit alerts, and the high ALC alert.
- Send a clicked spot's call to N3FJP or DXKeeper, if you have that logger switched on.

They are the same switches as on the Settings page. RTTY Contest leaves out Follow the band plan, because it never follows it. The switches that protect the radio, such as **Stop transmitting on a high SWR**, are only on the Settings page, so they can't be switched off by a slip.

## Radio Connection

![Settings → Radio Connection with IC-7300 MkII chosen: the Radio Model dropdown, the Serial Port dropdown with its Refresh and Find my radio buttons, and the Baud Rate box set to 19200](../pictures/Settings_Radio_Connection_7300MK2.png)

*With **IC-7300 MkII** chosen over USB: a port and a baud rate, and nothing to set on the radio.*

The [setup wizard](../getting-started/first-setup.md#setup-wizard) sets the radio, the port, the baud rate and the band plan one step at a time, and tests the connection.

**Choose IC-7300 instead, and the page tells you what the original model needs:**

![The same section with IC-7300 chosen: a blue five-step checklist of the radio's own CI-V menu items appears above the Serial Port field, and a yellow warning below the Baud Rate box explains that the band scope needs 115200](../pictures/Settings_Radio_Connection_7300.png)

*The blue checklist and the yellow band-scope warning appear for the original model only, because it is the only one that needs them. The steps are in the order the radio will let you do them — see [I have the original IC-7300, not the MkII — what do I need to set differently?](radios.md#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).*

| Setting | Description |
|---------|-------------|
| Radio Model | **IC-7300 MkII** (100 W, HF + 6m + 4m EU) or **IC-7300** (100 W, HF + 6m). Both are single-receiver with a built-in CI-V band scope. |
| How IWC connects | Says whether IWC uses USB or the network. To choose, and to enter the radio's network details, follow the link to the **Network** tab: [Radio Connection](#radio-connection-usb-or-network). |
| Serial Port | COM port the IC-7300 presents over its USB cable (Type-C on the MkII, Type-B on the original). The box lists every port your PC has right now; **Refresh** re-reads the list if you plug the radio in while the page is open, and **Other…** lets you type a port the list cannot see. If you don't know which port is the radio, press **Find my radio** (below). **Diagnostics → COM Ports** shows the same list. |
| Find my radio | Asks IWC to look for the radio instead of you. It opens each COM port in turn and asks any Icom on it to identify itself, at 19200 first, then 115200, then the remaining speeds; the first radio that answers wins, and its model, port and baud rate are filled into this page for you to **Save**. Nothing is saved or changed on the radio. If a port is held open by another program (WSJT-X, Log4OM, another CAT program) it says so rather than guessing — close that program and press it again. A radio that is switched off, or whose USB cable is out, cannot answer and will not be found. |
| Baud Rate | The rate IWC opens the serial port at. Default: **19200**. If you used **Find my radio**, this is already the rate the radio answered at. **IC-7300 MkII:** leave it at 19200 — the MkII has no **CI-V USB Baud Rate** menu, and its **CI-V Baud Rate** item applies to the **[REMOTE]** socket only, so there is nothing to match and raising this will not speed the band scope up (measured: the same ~4 sweeps per second at 19200 and at 115200). **Original IC-7300 (not MkII): use 115200** — the original will not send band scope data at any lower rate. Settings warns you if you choose a combination that disables the scope. |
| Turn the radio on when Icom Web Control starts | On by default. If the radio is switched off when IWC starts, IWC switches it on and connects once it has booted, about 4 seconds later. It does this once, at start; if you switch the radio off while IWC is running, IWC leaves it off. Windows only: on Linux, macOS and Docker, press **POWER** instead. *New in v1.6.0.* |
| Turn the radio off when Icom Web Control closes | Off by default. Switches the radio off when IWC closes, whether you choose **Exit** from the tray icon or IWC closes itself after the last browser has gone. **Restart Now** on this page leaves the radio on. *New in v1.6.0.* |
| Stop the radio transmitting while Icom Web Control is closed (TX Inhibit) | IC-7300 MkII only, off by default. Switches the radio's own TX Inhibit on when IWC closes, and off when it next connects. To transmit without IWC, switch the radio off and on. See [More than one radio](../how-to/more-than-one-radio.md). *New in v1.7.2-pre25.* |
| Band Plan | **IARU Region 1** (Europe, Africa, Middle East — includes 4m), **IARU Region 2** (Americas), **IARU Region 3** (Asia-Pacific), or **Japan** (JARL). Affects which bands and segment frequencies are shown. UK is Region 1; USA, Canada, and South America are Region 2; Australia, New Zealand, and most of Asia (except Japan) are Region 3. |
| Change mode automatically when tuning from the band plan | On by default. Clicking the spectrum or a DX spot also sets the mode the band plan gives for that frequency. Turn it **off** for contest or off-band-plan work — RTTY above 14.100 and 40m SSB around 7.050 both fight the automatic change, RTTY has no band-plan segment of its own, and an unwanted change can move transmit audio away from your data software (**SET → Connectors → MOD Input**). Picking a named segment from a VFO band dropdown still sets that segment’s mode either way. See [Spectrum Display](spectrum.md#spectrum-display). |

IWC talks to the radio using the CI-V protocol, over the USB lead or the network. It identifies itself as controller `E0`, and works out the radio's own CI-V address at connect rather than assuming one — so `B6` (the MkII's default), `94` (the original IC-7300's) and any address you have set by hand all work with nothing to configure. After changing the serial port or baud rate, click **Test Connection** to verify the radio responds. A green tick confirms success. On a fresh installation the serial port is deliberately left blank until you choose one — IWC will not guess a port number for you, except on a PC that has exactly one COM port, where it takes that one and saves it.

> **Running WSJT-X / FT8 via USB audio?** The IC-7300 needs its **USB SEND / audio** menu items set up before it will transmit digital audio from a PC. This is a one-time radio setup — see FAQ [Frequently asked questions](../how-to/faq.md).

> **CI-V transceive:** leave the radio's **CI-V Transceive** setting **ON** (the default) so that changes made on the radio's front panel are reported back to IWC and the display stays in sync.

> **CI-V USB Echo Back:** IWC works with this **on or off**, so you can leave it alone. If you are on **v1.0.4-pre1 or earlier**, switch it **OFF** — on those versions echo back stops IWC connecting at all. It is under **MENU → SET → Connectors → CI-V**; the IC-7300 MkII has two entries, **CI-V USB (A) Echo Back** and **(B)**, and the original IC-7300 has one. All of them default to **OFF**. See [Common problems](../how-to/troubleshooting.md#common-problems) if you are seeing *"The radio isn't answering on COMx"*.

## Radio connection: USB or network

On the **Network** tab, under **Radio Connection**. *Before v1.7.2-pre22 these were on the Radio & CAT tab.*

| Setting | Description |
|---------|-------------|
| Full network operation (no USB lead) | Off by default, and shown only for the IC-7300 MkII and IC-9700. On: control, the band scope and the receive sound all come over the network, and USB is never used. IWC doesn't send sound to the radio this way yet. See [Full network operation](../how-to/network-connection.md#full-network-operation-no-usb-lead). *New in v1.7.2-pre22.* |
| Send it to | Shown with Full network operation on. Plays the radio's receive sound into a virtual audio cable, so WSJT-X and other programs can hear the radio with no USB lead. Off by default, Windows only, and only virtual cables are listed. See [WSJT-X and other programs](../how-to/network-connection.md#wsjt-x-and-other-programs). *New in v1.7.2-pre22.* |
| Connect to the radio by | **Network if available, otherwise USB** (the default), **USB only** or **Network only**. The network is for the IC-7300 MkII and IC-9700. IWC uses USB until you save the radio's address, user ID and password. See [Connect to the radio by network](../how-to/network-connection.md). *New in v1.7.2-pre16.* |
| Radio's network address | The radio's address on your own network, such as `192.168.1.50`. **Find it on my network** looks for an Icom and fills it in. |
| Network user ID, Network password | The ones you set on the radio under **Network User1**. Kept encrypted on this computer, never shown again, and left out of exports, backups and logs. |
| Control port | **50001**, unless you have changed it on the radio. IWC uses the next port up for CI-V, and the one after that for sound. |
| Transmit over the network | Off by default, IC-7300 MkII only. If the network fails while you are transmitting, the radio could go on transmitting for up to 3 minutes, so IWC refuses unless the radio's CI-V Time-Out Timer is on. **Set the timer for me** sets it to 3 minutes. See [Transmitting over the network](../how-to/network-connection.md#transmitting-over-the-network). *New in v1.7.2-pre22.* |
| Test network connection | Signs in with what is on the page, reads the frequency and signs out. Nothing is transmitted or saved. |

## Radio setup check

*New in v1.7.2-pre22.* **Settings → Radio → Radio Setup Check** looks at the few settings in the radio's own menus that WSJT-X and IWC need, so you don't have to find them in the radio's menus. Press **Check the radio**. Checking only reads the radio. Each setting shows what the radio has now, and one that needs changing has a **Set it for me** button. IWC sets it, reads it back, and tells you if the radio didn't take it. The same list is on the last page of the setup wizard.

| Setting | Radios | What it's for |
|---|---|---|
| **DATA MOD** | IC-7300, IC-7300 MkII, IC-9700 | Where the transmit sound comes from in the data modes. WSJT-X needs **USB** |
| **Filter width in the data mode** | All | WSJT-X needs a wide filter, because it decodes everything in about 3000 Hz at once. Under 2400 Hz needs changing. Pick the width from the list, 2400 to 3600 Hz: it starts on the widest, and you can change it when it's already OK too. The radio keeps a width for each mode, and IWC can only see the width of the mode it is in. In any other mode, **Set it for me** changes the radio to USB-D, sets the filter, and leaves it in USB-D, so you can pick another width |
| **DATA OFF MOD** | IC-7300, IC-7300 MkII, IC-9700 | Optional. The Voice Keyer and Remote Audio need USB in it. IWC sets **MIC,USB**, so the microphone still works |
| **Network Control** | IC-7300 MkII | Optional, for connecting by network. Afterwards, switch the radio off and on again, and type a network user ID and password on the radio: IWC can't set those |

With **Full network operation** on, the two MOD settings are left out, because the USB sound isn't used. If **Transmit over the network** is on as well, they are checked for **LAN** instead. On the IC-7100, IWC can only check the filter.

IWC never sets **USB SEND**, **USB Keying** or the CI-V settings here: a wrong one can make the radio transmit, or cut IWC off from it. Nothing is set while the radio is transmitting.

## Web Server Settings

| Setting | Description |
|---------|-------------|
| Network Interface | `0.0.0.0` (all interfaces, the default) lets a tablet or phone on your network use IWC. `localhost` (this PC only) shuts everything else out: choose it if you only use IWC on this PC. A specific IP listens on that one network adapter only. *Before v1.7.1-pre16 this setting was ignored and IWC always listened on every interface; on the first start of pre16 a saved value other than `0.0.0.0` is reset once to `0.0.0.0`, so nobody loses access, and after that your choice is used.* If a specific IP is no longer on this PC (a new DHCP lease, say), IWC uses `localhost` for that run so you can still open Settings. |
| Web page password | Off until you set one. With a password set, a tablet, phone or other PC must sign in once before it can use IWC; tick **Keep me signed in** on the sign-in page to stay signed in on that device for 30 days. A browser on this PC goes straight in unless you turn on **A browser on this PC must sign in too**. **Turn password off** removes it, and changing it signs every device out. **Make a new key** gives scripts and add-ons (for example an ESP32 display) a key to send as an `X-Api-Key` header; it is shown once. Forgotten the password? Close IWC, delete `web-access.json` from the IWC user-data folder and start IWC again. The password is never saved in backups. Applies straight away, no restart. It is a second lock, not a reason to forward IWC's port on your router: from outside the house, use a VPN. |

> **Note:** After changing the network interface, save settings and restart the application.

The Settings page also shows the full URL for each detected network interface so you can bookmark the correct address on your tablet.

## Remote Audio

| Setting | Description |
|---------|-------------|
| Enable Remote Audio | Off by default. Lets a browser on your network hear the radio and talk through its microphone, from the **Remote Audio** page. It uses the **Audio input device** under [CW Reader](#cw-reader) and the radio's sound device from the [Voice Keyer](../how-to/voice-keyer.md) page. With **Full network operation** on, the sound comes over the network and the microphone isn't sent. To hear the radio without a microphone, tick **Listen only** on the page. See [Set up Remote Audio](../how-to/remote-audio.md). *New in v1.7.2-pre1.* |

## CW Memory Messages (M1–M5)

Enter up to five CW message memories. These are available from the CW Keyer panel (see [CW Keyer Panel](receive-transmit.md#cw-keyer-panel)) via the M1–M5 buttons.

- Maximum 24 characters per message
- Messages are saved in application settings and persist between sessions
- Use the M1–M5 buttons in the CW panel to send a message

**Example messages:**

| Slot | Default message |
|------|----------------|
| M1 | CQ CQ DE {CALL} |
| M2 | TU 73 |
| M3 | QRZ? |
| M4 | UR 5NN |
| M5 | DE {CALL} |

`{CALL}` is replaced by your callsign when the message is sent. Set it in **Login callsign** under DX Cluster on this page. *New in v1.7.2-pre38*; before that it went out as the word CALL.

## CW Reader

Three settings, all of them for the CW Reader described in [CW Reader](cw-reader.md).

| Setting | What it does |
|---|---|
| **Audio input device** | The Windows recording device the reader listens to — normally the IC-7300's own USB codec. Nothing decodes until this is set. **Pick the entry called "Microphone (… USB Audio Device)", not "Line (… USB AUDIO CODEC)"** — see below. |
| **Reader Mode filter width** | The IF width the **Reader Mode** button asks for. 250 Hz by default. |
| **Switch APF on as well** | Whether Reader Mode also turns the audio peak filter on. |

**The codec appears twice, and one of them is silent.** The IC-7300's USB codec shows up as two recording endpoints: one Windows labels **"Microphone (… USB Audio Device)"** and one it labels **"Line (… USB AUDIO CODEC)"**. The radio's receive audio arrives on the **"Microphone"** one; the "Line" one carries nothing. Pick "Line" and the reader opens it happily, reports no error, and shows `no signal` against a band you can plainly hear — it is listening to digital silence. There is no physical microphone involved; "Microphone" is just the generic name Windows gives that endpoint. If in doubt, `Win+R` → `mmsys.cpl` → **Recording** shows a moving green level bar beside the live one. The playback side has the same duplicate-endpoint trap, which is why WSJT-X can key the radio and make no power — see [WSJT-X transmits but the radio shows no TX audio (or zero power output) in DATA-U / DATA-L mode](../how-to/faq.md#wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode).

**About the device list.** The reader opens the device *shared*, so your logging or digital-mode software can keep using the same codec at the same time — you do not have to choose between them. This is tested, not assumed: two programs holding the same USB codec at once both kept receiving audio.

**Names in the list may look cut off.** The Windows interface IWC uses to enumerate recording devices reports at most 31 characters of a name, so a long one arrives already truncated — `Digital Audio Interface (USB Au` rather than the full name Windows itself shows you. That is Windows, not a display bug here, and picking the truncated entry works normally.

Your choice is stored by **name** rather than by its position in the list, because Windows renumbers recording devices whenever anything USB is plugged in or unplugged. Stored by position, an unrelated USB device appearing one morning would silently point the reader at something else entirely. Stored by name, if the radio is switched off the reader tells you the device is missing instead.

For the same reason, if the device you picked is not present when you open the Settings page it still appears in the list and stays selected. Saving the page with the radio switched off will not quietly clear it.

Windows itself truncates recording device names to 31 characters, so a long name may look cut off here. That is the name Windows gives us, not something IWC has shortened.

**About the filter widths.** Every width offered — 50 to 500 Hz — is one the IC-7300 actually has: its CW filter ladder runs in 50 Hz steps to 500 Hz, then in 100 Hz steps above that. Whatever you pick is what you get.

## RTTY Tuner

Two switches, both for the RTTY tuner described in [RTTY tuner and reader](rtty.md),
and both on by default. They exist because the tuner's figure and its **Auto**
measurement are only as good as the audio the receiver hands them, and neither
has any way of knowing that the audio is wrong.

| Setting | What it does |
|---|---|
| **Set RTTY mode when the tuner starts** | Puts VFO A into the **RTTY mode** below if it was in any other mode, and keeps it in that kind of mode while the tuner is open, and opens the IF filter if it is too narrow to carry both of your tones. Your mode and filter are put back when the tuner stops. |
| **RTTY mode** | **RTTY-L** (the radio's RTTY, the default) or **RTTY-U** (RTTY-R) for the radio's own FSK, or **DATA-L** or **DATA-U** if your software sends AFSK through the radio's audio. The **MODE** list on RTTY Contest ([RTTY Contest](rtty-contest.md#rtty-contest)) is the same setting, and its band keys use it. |
| **Auto also tunes the signal in** | When **Auto** is sure of what it heard, the dial moves so the mark tone arrives on the tuner's **Mark**, and the status line says which way it went and by how much. |

**What the first one will not do.** It only switches between kinds. With
**RTTY-L** or **RTTY-U** chosen, either of the radio's two FSK modes is left as
it is, and anything else (CW, SSB, DATA, AM, FM) is switched to your choice.
With **DATA-L** or **DATA-U** chosen, either DATA mode is left as it is, and
RTTY is switched. Which sideband is right depends on the station, and the
tuner's **Rev** is for that. If your software makes the tones, choose a DATA
mode here, or the tuner will take the radio out of DATA.

**How wide it asks for.** The radio centres its RTTY passband midway between
the two tones of **its own menu**, SET > Function > RTTY Mark Frequency and
Shift Width: 2125 + 85 = 2210 Hz at the default 2125 / 170, in RTTY and RTTY-R
alike. That was measured with a noise sweep, and again on DDK9 on 2026-10-28.
A signal of the menu's shift sits in the middle, and the filter can come right
down. A signal of another shift does not: at 2125 / 170 the space tone of a
450 Hz station is 365 Hz from the middle, and on the bench a 550 Hz filter put
it 33 dB down and decoded nothing at all, while 1200 Hz read it cleanly. So the
width it asks for is twice the distance from the middle to the further tone,
plus a little for the keying, and it reads the width back afterwards so the
figure you are shown is the one the radio actually took. If the pair sits too
far from the middle for even the widest filter, it tells you and asks you to
move the dial.

**When it narrows.** Before **Auto** has found a signal, the filter is only
ever widened: a filter sized for where the dialog thinks the tones are can hide
the station Auto is about to look for. Once Auto has found the signal and moved
the dial so the pair is in the middle, in RTTY the filter comes down to the
narrowest that carries it. In DATA it is only ever widened, because the DATA
passband's centre (about 1500 Hz) is measured but its width does not follow
the setting.

**What the second one will not do.** It will not move the mark further than your
IF filter is wide, and never less than 500 Hz whatever the filter — past the
passband it is more likely a different station than a mistuning — will not move at
all for a correction under about 25 Hz, which is the limit of what the analyser
can resolve, will not move while you are transmitting, and will not move the dial
in SSB or the DATA modes, where your software owns the tuning and has its own
indicator.

Turning either off leaves the tuner exactly as it behaved before: it draws the
figure, it follows the radio's mode, and the dial is yours.
[What the tuner changes on your radio](rtty.md#what-the-tuner-changes-on-your-radio) is the operating side of the
same ground.

## High SWR stop

*New in v1.7.2-pre6.* IWC turns transmit off when the SWR goes over your limit. It works in every mode, whichever program keyed the radio (WSJT-X, N1MM, a logger, IWC itself), and whether or not an IWC page is open. It is on, at 3.0 : 1, unless you change it, including after updating from an older version. The setup wizard asks for it too.

When it stops a transmission it sends transmit off to the radio, tells WSJT-X to halt, and ends a voice message being sent from the PC. A red box at the top of the page gives the SWR, your limit and the time. Check the antenna, tuner and feeder before you transmit again.

| Setting | Description |
|---------|-------------|
| Stop transmitting on a high SWR | Default **on**. |
| Stop transmitting above | Default **3.0 : 1**, from 1.5 to 5.0. It uses the same figure as the SWR gauge, so your meter calibration counts ([Calibrate the meters](../how-to/calibrate-meters.md)). If your antenna is normally near 3 : 1 on a band you use, set it higher. |

The SWR has to be over the limit for about half a second in total. Gaps between words or CW characters hardly count against that, so it works on voice and CW too, but takes a little longer.

It leaves two cases alone, because both start with a bad match:

- **The radio's antenna tuner**, when the tune is started from IWC, until the tune ends (20 seconds at most). A tune started on the radio's own **TUNER** button may be stopped if the match is poor for long enough.
- **Power set to 10 W or less**, so you can tune up by hand. See [why](#why-10-w-or-less-is-left-alone).

**What it can't do:**

- It can't release a microphone PTT, a footswitch or a keying line you are holding on. If the radio is still transmitting a second later, the box says so and IWC keeps sending transmit off, but you have to let go.
- It needs the radio connected to IWC.
- It isn't fast enough to replace the radio's own protection, or an amplifier's.

### Why 10 W or less is left alone

With a manual tuner you transmit at low power into a bad match, and adjust the tuner until the SWR comes down. If the stop worked at that power, it would cut you off before you got there. At 10 W the power coming back is also small for a radio built to give 100 W.

- It goes by the power the radio is **set** to, not the power on the meter. A radio that is protecting itself from a high SWR cuts its output, so a 100 W radio might show only 8 W. The stop still works then.
- **If you always run 10 W or less, the stop never acts.** The [high SWR alert](#transmit-alerts-high-swr-high-alc) still tells you, if it's switched on.
- **On 23 cm with the IC-9700** the most the radio gives is 10 W, so the stop never acts on that band.
- **If you drive an amplifier with 10 W or less, the stop doesn't act either**, however much the amplifier puts out. The radio only sees the SWR at the amplifier's input, so rely on the amplifier's own protection.
- 10 W is a figure I chose. It doesn't come from the radio's manual, and you can't change it.

## Transmit alerts (high SWR, high ALC)

A large red box at the top of the page when you transmit into a high SWR, or overdrive a data mode. It is there for the times when another program is keying the radio (N1MM, WSJT-X, a logger) and you are not watching the meters. It shows on every Icom Web Control page and pop-out window, whichever program put the radio into transmit, as long as one of those pages is open.

While the reading is over your limit the box pulses and shows the reading. When it drops back, or you stop transmitting, the box stays with the peak and the time, so you can still see what happened if you were looking away. **Dismiss** closes it in every open tab; the next high reading opens a new one. An alert you don't dismiss goes by itself after five minutes. Each alert is also written to the log as a warning.

The alerts only tell you. They don't stop the transmission or change the power; the [High SWR stop](#high-swr-stop) turns transmit off.

| Setting | Description |
|---------|-------------|
| Show transmit alerts | Default **on**. Turns both alerts off together. |
| SWR alert above | Default **2.5 : 1**, from 1.5 to 5.0. In every mode. IWC reads the SWR meter through your meter calibration ([Calibrate the meters](../how-to/calibrate-meters.md)), so the figure in the box is the one on the SWR gauge. |
| Alert on high ALC in DATA modes | Default **on**. Only in the DATA modes (USB-D, LSB-D, FM-D, AM-D), where the PC's audio drives the radio and ALC means the audio is too high. Not in RTTY, where the radio makes the tones itself, and not in SSB, where some ALC on voice peaks is normal. |
| ALC alert above | Default **50%** of the meter, from 10 to 100. For a clean data signal, turn the audio from the PC down until the ALC barely moves. |

The reading has to stay over the limit for 0.4 seconds before the box appears, so the brief kick an amplifier or tuner can give at the start of a transmission doesn't set it off.

## WSJT-X and loggers (rigctld)

WSJT-X, Log4OM and other programs control the radio through IWC's rigctld port (Hamlib NET rigctl, port `4532`). This section is on the **Programs** tab of Settings.

| Setting | Description |
|---------|-------------|
| Allow WSJT-X and loggers on another PC *(new in v1.7.1-pre16)* | Default **off**: only programs on the PC running IWC can connect. rigctld can key the transmitter, so leave it off unless WSJT-X or your logger runs on another PC; then point that program at the IWC PC's address instead of `localhost`. Takes effect for the next connection, no restart needed. In Docker it has no effect: connections from the host always get in. Before v1.7.1-pre16 any PC on your network could connect; if you used rigctld from another PC, tick this after updating. |

## Application Setup

Access Application Setup from the navigation bar. This page configures the external application buttons and the WSJT-X UDP connection.

## External App Buttons

Up to six buttons can appear in the top bar to launch external applications. For each button you can set:

- **Show / Hide** — whether the button appears on the main page
- **Button Name** — the label shown on the button (e.g., "WSJT-X")
- **Command Line** — the full path to the executable, including any arguments. You can only change it in a browser on the PC running IWC. On a phone, tablet or other PC the box is read-only, and importing settings from one of those keeps the paths already saved. The launch buttons still work from any device.

Default command lines:

| App | Default |
|-----|---------|
| WSJT-X | `C:\WSJT\wsjtx\bin\wsjtx.exe --rig-name=WebApp` |
| JTAlert | `C:\HamApps\JTAlert\JTAlert.exe` |
| Log4OM | `"C:\Program Files (x86)\Log4OM 2\Log4OM.exe"` |
| GridTracker | `"C:\Program Files\GridTracker2\GridTracker2.exe"` |
| Fldigi | `"C:\Program Files\Fldigi-4.2.11\fldigi.exe"` (version may differ) |
| JS8Call | `"C:\Program Files\js8call\bin\js8call.exe"` |

Adjust these to match where you have installed each program. GridTracker, Fldigi and JS8Call are **off by default** — tick the **Show** box for each once you've installed it and confirmed the command line is correct. The Fldigi process detection uses the `fldigi.exe` task-manager name, and JS8Call's uses `js8call.exe`. A button turns green only for the program its slot is made for, so if you put a different program in a slot, the button starts it but doesn't turn green.

### Logger buttons

*New in v1.7.1-pre23, Rick W2JAZ's idea.* Below the six application buttons, **Logger Buttons** has one box each for **N1MM Logger+**, **DXLab**, **HRD Logbook** and **N3FJP ACL**. Tick **Show** and the logger gets a button at the top of Home and a lamp key in the top row of the [Radio page](radio-panel.md). All four are **off** until you tick them.

| Logger | Default command line |
|--------|----------------------|
| N1MM Logger+ | `"C:\Program Files (x86)\N1MM Logger+\N1MMLogger.net.exe"` |
| DXLab | `"C:\DXLab\Launcher\DXLabLauncher.exe"` |
| HRD Logbook | `"C:\Program Files (x86)\HRD Software LLC\Ham Radio Deluxe\HRDLogbook.exe"` |
| N3FJP ACL | `"C:\Program Files (x86)\Affirmatech\N3FJP Software\ACLog\ACLog.exe"` |

The DXLab button starts the DXLab Launcher, which opens DXKeeper, Commander and whichever other DXLab programs you set it to start. If DXKeeper is already open, the button brings it to the front. With the Commander stand-in on ([Use DXLab](../how-to/dxlab.md)), untick Commander in the Launcher, as IWC takes its place.

A logger button is green when the logger is running, red when it isn't, and grey when IWC can't find the program at that command line. (On the Radio page the lamp beside the name shows the same: green, red, or dark for not set up.) Clicking a grey button offers to open Application Setup in a new tab so you can fix the path, or untick **Show** to hide it. The command lines follow the same rules as the six application buttons: they can only be changed in a browser on the PC running IWC, and paths with spaces need double quotes (see below).

The buttons only open the logger. Connecting it to the radio and to IWC's spots is set up separately, in **Settings, Programs & Spots** (see [Other programs](../how-to/other-programs.md)).

### Path quoting — important

IWC parses each command-line entry into two parts: the **path to the executable** and any **arguments** to pass to it.

- If your **path contains spaces** (anything under `C:\Program Files`, `C:\Program Files (x86)`, etc.), the path **must be wrapped in double quotes** so IWC knows where the path ends and arguments begin.
- If your path has no spaces, quotes are optional.
- Anything after the closing quote (or, for unquoted paths, after the first space) is passed to the program as command-line arguments.

Examples:

| Entry | What gets launched |
|-------|--------------------|
| `C:\HamApps\JTAlert\JTAlert.exe` | `JTAlert.exe` with no arguments — no spaces in path, no quotes needed |
| `"C:\Program Files (x86)\HamApps\JTAlertV2\JTAlertV2.exe" /wsjtx` | `JTAlertV2.exe` with the argument `/wsjtx` — path has spaces so the quotes are required; everything after the closing quote is passed as arguments |
| `C:\Program Files (x86)\HamApps\JTAlertV2\JTAlertV2.exe /wsjtx` | Will **fail to launch** — without quotes, IWC takes everything up to the first space (`C:\Program`) as the path |
| `"C:\Program Files (x86)\Log4OM 2\Log4OM.exe"` | `Log4OM.exe` with no arguments — quotes required because the path contains spaces |

The four defaults above already follow this rule. If you've upgraded from an earlier release that allowed unquoted paths with spaces, IWC will automatically add the quotes the first time it reads your settings, so existing setups continue to work. If you add command-line arguments later, double-check that the quotes still surround **only the path**, not the whole string.
