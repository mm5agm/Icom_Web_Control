# Connect to the radio by network

*New in v1.7.2-pre16.* The IC-7300 MkII and the IC-9700 have a network socket. IWC can use it instead of the USB lead, so the radio and the computer only need to be on the same home network.

**What you gain:** the band scope is much faster. On my IC-7300 MkII it goes from about 4 sweeps a second over USB to about 30 over the network, with the radio's scope speed on FAST.

**What doesn't work over the network yet:**

- **Transmit.** IWC refuses to key the radio, even if the USB lead is in as well. That includes the TX button, TUNE, the voice keyer, the CW paddle, and WSJT-X or a logger through IWC.
- **WSJT-X's sound.** WSJT-X listens to a sound device, so it still needs the radio's USB lead.

**The radio's sound** comes over the network only with [Full network operation](#full-network-operation-no-usb-lead) switched on. With it off, Remote Audio, the CW and RTTY decoders and the recorder use the USB lead.

To transmit from IWC, connect the USB lead, switch **Full network operation** off, and set **Connect to the radio by** to **USB only**.

I have tried this on an IC-7300 MkII only. If you try it on an IC-9700, please tell me how it goes on the [Discussions page](https://github.com/mm5agm/Icom_Web_Control/discussions). The IC-7300 and IC-7100 have no network socket.

## 1. Set up the radio

1. Run a network lead from the radio to your router, or to a network switch or mesh unit.
2. On the IC-7300 MkII press **MENU**, then **SET → Network → Remote Settings**. On the IC-9700 the same items are in **SET → Network**.
3. Set **Network Control** to **ON**.
4. Open **Network User1** and give it an **ID** and a **Password**. The password must be 8 to 16 characters, and not all the same one.
5. **Switch the radio off and on again.** Until you do, Network Control stays off, whatever the menu says.

Leave the three port numbers as they are: 50001, 50002 and 50003.

**Give the radio a fixed address.** Your router normally hands out addresses and can change them. Most routers can keep one address for one device; look for *address reservation* or *static IP*. If the address does change, press **Find it on my network** again.

## 2. Set up IWC

![Settings → Radio Connection: Connect to the radio by, then the radio's network address with Find it on my network, the network user ID and password, the control port and Test network connection](../pictures/Settings_Radio_Network.png)

1. Open **Settings → Radio & CAT** on the computer that runs IWC.
2. Leave **Connect to the radio by** on **Network if available, otherwise USB**, or choose **Network only**.
3. Press **Find it on my network**. If your radio is found, its address is filled in. If not, type the address the radio shows in **SET → Network → IP Address**.
4. Type the **Network user ID** and **Network password** you gave the radio.
5. Press **Test network connection**. IWC signs in, reads the frequency and signs out. It transmits nothing.
6. Press **Save Settings**. There is no need to restart IWC.

## Full network operation (no USB lead)

*New in the next pre-release.* This switch is at the top of **Settings → Radio Connection**, for the IC-7300 MkII and IC-9700. It is **off** unless you turn it on, and with it off nothing changes.

**With it on**, IWC does everything it can over the network and never uses USB:

- control and the band scope
- the radio's receive sound, for the CW and RTTY decoders, the recorder and [Remote Audio](remote-audio.md)

It works on Windows, macOS and Linux, except that Remote Audio is Windows only. The **Audio input device** under CW Reader isn't used.

**This is for listening only so far:**

- **IWC doesn't transmit over the network yet**, so your microphone isn't sent either.
- The CW paddle needs the USB lead.
- WSJT-X can't hear the radio, unless you play Remote Audio's sound into a virtual audio cable and choose that cable in WSJT-X.

If the network fails, IWC says so and keeps trying. **It never changes to USB by itself.** If only the sound stops, you can still control the radio.

Switch it off and save, and IWC goes back to what you had chosen under **Connect to the radio by**.

!!! warning "New, and not yet tried on a real radio"
    The sound has been tested only with a simulated radio on the same computer. Please [say how it goes](https://github.com/mm5agm/Icom_Web_Control/discussions) with yours.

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
| Another program is connected | Close the other one, for example wfview or Icom's RS-BA1, and try again. |
| The radio isn't found, but its address is right | Check that the computer isn't on a guest Wi-Fi network, which usually can't reach your other devices. |

You can have the USB lead in as well. Another program can then use the radio's USB port while IWC uses the network.
