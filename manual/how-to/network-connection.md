# Connect to the radio by network

*New in v1.7.2-pre16.* The IC-7300 MkII and the IC-9700 have a network socket. IWC can use it instead of the USB lead, so the radio and the computer only need to be on the same home network.

**What you gain:** the band scope is much faster. On my IC-7300 MkII it goes from about 4 sweeps a second over USB to about 30 over the network, with the radio's scope speed on FAST.

**What doesn't work over the network yet:**

- **Transmitting, on an IC-9700.** On the IC-7300 MkII it works if you switch it on: see [Transmitting over the network](#transmitting-over-the-network). *New in the next pre-release;* up to v1.7.2-pre21 IWC doesn't transmit over the network at all.
- **Sound to the radio, unless you switch on both** [Full network operation](#full-network-operation-no-usb-lead) **and** [Transmit over the network](#transmitting-over-the-network). Otherwise your microphone, recorded messages and WSJT-X's tones go through the USB lead.
- **The CW paddle.** It keys the radio through the USB lead, and needs **USB only**.
- **WSJT-X's sound, unless you add a virtual audio cable.** WSJT-X listens to a sound device, and the radio's own one comes with the USB lead. Without the lead, see [WSJT-X and other programs](#wsjt-x-and-other-programs).

**The radio's sound** comes over the network only with [Full network operation](#full-network-operation-no-usb-lead) switched on. With it off, Remote Audio, the CW and RTTY decoders and the recorder use the USB lead.

To use none of this and transmit as before, connect the USB lead, switch **Full network operation** off, and set **Connect to the radio by** to **USB only**.

I have tried this on an IC-7300 MkII only. If you try it on an IC-9700, please tell me how it goes on the [Discussions page](https://github.com/mm5agm/Icom_Web_Control/discussions). The IC-7300 and IC-7100 have no network socket.

## 1. Set up the radio

1. Run a network lead from the radio to your router, or to a network switch or mesh unit.
2. On the IC-7300 MkII press **MENU**, then **SET → Network → Remote Settings**. On the IC-9700 the same items are in **SET → Network**.
3. Set **Network Control** to **ON**. *New in the next pre-release:* on the IC-7300 MkII, with the USB lead in, IWC can do this step for you: **Settings → Radio → Radio Setup Check** ([Radio setup check](../reference/settings.md#radio-setup-check)). Step 4 can only be done on the radio.
4. Open **Network User1** and give it an **ID** and a **Password**. The password must be 8 to 16 characters, and not all the same one.
5. **Switch the radio off and on again.** Until you do, Network Control stays off, whatever the menu says.

Leave the three port numbers as they are: 50001, 50002 and 50003.

**Give the radio a fixed address.** Your router normally hands out addresses and can change them. Most routers can keep one address for one device; look for *address reservation* or *static IP*. If the address does change, press **Find it on my network** again.

## 2. Set up IWC

![Settings → Network → Radio Connection: Connect to the radio by, then the radio's network address with Find it on my network, the network user ID and password, the control port and Test network connection](../pictures/Settings_Radio_Network.png)

1. On the computer that runs IWC, open **Settings**, **Network** tab, **Radio Connection**.
2. Leave **Connect to the radio by** on **Network if available, otherwise USB**, or choose **Network only**.
3. Press **Find it on my network**. If your radio is found, its address is filled in. If not, type the address the radio shows in **SET → Network → IP Address**.
4. Type the **Network user ID** and **Network password** you gave the radio. Press **Show** beside the password to see what you type (*new in the next pre-release*).
5. Press **Test network connection**. IWC signs in, reads the frequency and signs out. It transmits nothing.
6. Press **Save Settings**. There is no need to restart IWC.

## Full network operation (no USB lead)

*New in the next pre-release.* This switch is at the top of **Settings → Network → Radio Connection**, for the IC-7300 MkII and IC-9700. It is **off** unless you turn it on, and with it off nothing changes.

**With it on**, IWC does everything it can over the network and never uses USB:

- control and the band scope
- the radio's receive sound, for the CW and RTTY decoders, the recorder and [Remote Audio](remote-audio.md)

It works on Windows, macOS and Linux, except that Remote Audio is Windows only. The **Audio input device** under CW Reader isn't used.

**What to know:**

- **It only receives unless you switch on transmitting too.** On an IC-7300 MkII, see [Transmitting over the network](#transmitting-over-the-network).
- The CW paddle needs the USB lead.
- WSJT-X needs a virtual audio cable to hear the radio: see [WSJT-X and other programs](#wsjt-x-and-other-programs).

If the network fails, IWC says so and keeps trying. **It never changes to USB by itself.** If only the sound stops, you can still control the radio.

Switch it off and save, and IWC goes back to what you had chosen under **Connect to the radio by**.

I ran it for over an hour on my IC-7300 MkII with the USB lead out, and no sound was lost. Please [say how it goes](https://github.com/mm5agm/Icom_Web_Control/discussions) with yours.

## WSJT-X and other programs

*New in the next pre-release.* Windows only.

WSJT-X can only listen to a sound device, and with no USB lead there isn't one. A **virtual audio cable** is a small program that adds one: what IWC plays into one end, WSJT-X hears at the other.

[VB-CABLE](https://vb-audio.com/Cable/) is one that works this way. It is donationware: free to use, and its author asks for a donation if you find it useful. It isn't part of IWC, so download it from its own site.

1. Install VB-CABLE and restart the computer.
2. In IWC, open **Settings**, **Network** tab, **Radio Connection**, and switch **Full network operation** on.
3. Under **The radio's sound for WSJT-X and other programs**, set **Send it to** to **CABLE Input**, which is marked **choose this one**, and press **Save Settings**. VB-CABLE may also add **CABLE In 16ch**: you don't need that one. The line below the box says whether the sound is going.
4. In WSJT-X, open **File → Settings → Audio** and set **Soundcard Input** to **CABLE Output**.

If the level in WSJT-X is too high or low, change it with WSJT-X's own slider or the cable's volume in Windows.

- **This cable is for receiving.** To transmit from WSJT-X you need a second one: see [Sending sound to the radio](#sending-sound-to-the-radio). Until then, leave **Enable Tx** off in WSJT-X.
- **Only virtual cables are listed.** The radio's USB sound device is left out on purpose, because sound played into it could be transmitted.
- VoiceMeeter and Virtual Audio Cable are listed too, if you have them.
- Several programs can listen to **CABLE Output** at once.
- If the computer's own sound goes quiet after you install the cable, Windows has made the cable its main output. Choose your speakers again in Windows under **Settings → System → Sound**.

- **If the sound is quiet or the waterfall is narrow, check the IF filter.** The radio keeps a separate filter width for each mode, and WSJT-X usually changes the mode to USB-D. If the filter for USB-D was left narrow, WSJT-X only hears part of the band. Set it to about 3000 Hz.

!!! note "What has been tried"
    Receive only, on an IC-7300MK2 with no USB lead, through VB-CABLE: decoding on 80, 40 and 20 m for about 20 minutes, with no sound lost on the network.

## Transmitting over the network

*New in the next pre-release.* For the IC-7300 MkII only. It is **off** unless you switch it on.

!!! warning "If the network fails while you are transmitting"
    The radio doesn't notice that it has lost IWC. **It could go on transmitting for up to 3 minutes**, and nothing in IWC can stop it. The same is true if the computer stops. Only switch this on if you can accept that at your station.

    On my own IC-7300 MkII, into a dummy load, I pulled out the network lead while it was transmitting. With the radio's **Time-Out Timer (CI-V)** off, it was still transmitting two minutes later. With the timer at 3 minutes, it stopped by itself after 3.

So IWC won't transmit over the network unless that timer is on. It asks the radio each time, just before it transmits.

1. Open **Settings**, **Network** tab, **Radio Connection**, and switch **Transmit over the network** on. Press **Save Settings**.
2. Look at the line under the switch. If it says the timer is OFF, press **Set the timer for me (3 minutes)**. This changes the setting in the radio, and it stays changed.
3. When the line says **IWC can transmit over the network**, try it first into a dummy load, at low power.

**What you can use:**

| | Network, with the USB lead in as well | Full network operation (no USB lead) |
|---|---|---|
| TX button and TUNE | Yes | Yes |
| CW text and CW memories | Yes | Yes |
| The radio's own voice memories | Yes | Yes |
| IWC's recorded messages, Remote Audio microphone, WSJT-X | Yes, their sound goes through the USB lead | Yes, once set up: see [below](#sending-sound-to-the-radio) |
| VOX | No | No |
| CW paddle | No, choose **USB only** | No |

- **The timer probably limits a normal over too.** I haven't tested that yet, so keep each over shorter than the time you choose. A longer time gives longer overs, but the radio could also go on transmitting for longer if the network fails.
- **IWC switches the radio's VOX off** before it transmits, and refuses to switch it on.
- If the connection comes back while the radio is still transmitting, the first thing IWC does is put it back to receive.
- If IWC refuses, it says why.

### Sending sound to the radio

With **Full network operation** and **Transmit over the network** both on, IWC can also send sound to an IC-7300 MkII: your voice from [Remote Audio](remote-audio.md), IWC's recorded messages, and WSJT-X's tones. It sends sound only while IWC or WSJT-X is holding the radio in transmit.

!!! warning "Not tried on the air yet"
    On an IC-7300 MkII into a dummy load, the **TX** button, a typed CW line, a recorded message and speech from Remote Audio all worked over the network. **WSJT-X's transmit sound has only been tested with a simulated radio.** Try it into a dummy load first, at low power, and please [say how it goes](https://github.com/mm5agm/Icom_Web_Control/discussions).

**First, tell the radio to take its transmit sound from the network.** Press **MOD IN** on the Radio panel:

- **DATA MOD** to **LAN**, for WSJT-X and the other data modes.
- **DATA OFF MOD** to **LAN**, for your voice and recorded messages in SSB, AM and FM. **The radio's own microphone doesn't work while it is on LAN.**

The [Radio Setup Check](../reference/settings.md#radio-setup-check) looks at both and can set them for you. Set them back if you go back to the USB lead.

**For WSJT-X you need a second virtual audio cable** (Windows only). With one cable, the radio would transmit what it was receiving, so IWC refuses to use the same one twice. VB-Audio, who make VB-CABLE, have more cables on [their site](https://vb-audio.com/Cable/).

1. Install the second cable and restart the computer.
2. In WSJT-X, open **File → Settings → Audio** and set **Soundcard Output** to the second cable's **Input**.
3. In IWC, under **The radio's sound for WSJT-X and other programs**, set **Take WSJT-X's transmit sound from** to the second cable's **Output**. Press **Save Settings**, and check the line below the box.
4. WSJT-X must key the radio through IWC's **rigctld** port. IWC sends WSJT-X's sound only while WSJT-X holds transmit that way.

- Sound over the network arrives a little late. WSJT-X's tones start a fraction of a second later than over USB, and the very end of what you say may be cut off when you let go of TX.
- If the network can't keep up, there will be gaps in what you transmit. A lead is better than Wi-Fi.

## 3. Set the sweep speed

The radio decides how often it sends a sweep, with the **SPEED** key on its own scope. The network is only much faster than USB when SPEED is on **FAST**.

| SPEED | Over the network | Over USB |
|---|---|---|
| **FAST** | about 30 a second | about 4 |
| **MID** | about 10 | about 3 |
| **SLOW** | about 4 | about 3 |

*Sweeps a second, measured on my IC-7300 MkII.*

**In IWC:** choose **SPEED FAST** in the list beside **REFINE**, on the Radio page, its pop-out spectrum or RTTY Contest. On the Classic page and the Experimental UI the same list is called **Sweep**, because **Speed** there is the waterfall's.

**On an IC-7300 MkII:**

1. Press **MENU**, then touch **SCOPE**.
2. Touch **< 1 >** to show MENU 2.
3. Touch **SPEED** until it shows **FAST**. A small box shows the speed you have picked for a second.

It is one setting, kept in the radio. Change it in either place and the other follows, within about five seconds. **Diagnostics** shows the rate you are getting.

## Which connection does it use?

| Connect to the radio by | What IWC does |
|---|---|
| **Network if available, otherwise USB** (default) | Uses USB until you have saved an address, user ID and password. After that it asks the radio on the network first, and uses USB if there is no answer in about a second. Once connected, it stays on that connection until you restart IWC or change these settings. |
| **USB only** | Never uses the network. |
| **Network only** | Never uses USB for control. The radio's sound still comes from its USB lead. |

With **Full network operation** on, this choice is hidden, and IWC uses only the network for control and sound.

**About** says which one is in use. So does the **COM Ports** panel on **Diagnostics**.

If the radio refuses the user ID or password, IWC says so and doesn't change to USB, so a wrong password isn't hidden.

## Your user ID and password

- They are kept encrypted on the computer that runs IWC. IWC never shows them again, and leaves them out of settings exports, backups and logs.
- They are sent only to the address you saved them for, and only if it is on your own network. If you change the address, IWC asks for them again.
- Type them in on the computer that runs IWC. IWC's pages are not encrypted on your network unless you use HTTPS.
- To remove them, tick **Clear the saved user ID and password** and save.

**Don't open the radio to the internet through your router.** To use IWC from away, connect to your home network with a VPN.

## If it doesn't connect

| What you see | What to do |
|---|---|
| **No Icom answered**, or no answer from the radio | Check that the radio is on and its network lead is in. Check that Network Control is ON, and that you have switched the radio off and on since. |
| **The radio refused the network user ID or password** | Type both again, exactly as they are on the radio. |
| It worked, then IWC or the computer stopped suddenly, and now it won't connect | The radio can hold on to the old connection for a minute or two. IWC keeps trying. |
| It connects, but there is no sound with **Full network operation** on | **Settings**, the decoder or Remote Audio says why. Check that nothing on the computer or network blocks UDP port 50003, and that the radio's audio port is 50003. |
| WSJT-X hears nothing with **Full network operation** on | Look at the line under **Send it to** in **Settings → Network → Radio Connection**. If the cable isn't listed, restart the computer. In WSJT-X the input is **CABLE Output**, not CABLE Input. |
| Another program is connected | Close the other one, for example wfview or Icom's RS-BA1, and try again. |
| The radio isn't found, but its address is right | Check that the computer isn't on a guest Wi-Fi network, which usually can't reach your other devices. |

You can have the USB lead in as well. Another program can then use the radio's USB port while IWC uses the network.
