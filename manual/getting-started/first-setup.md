# First-time setup

Before the app can communicate with your radio you need to tell it which serial port the radio is connected to and what baud rate to use.

## Setup wizard

The first time IWC starts on a computer, the browser opens on the **setup wizard** (`/setup`). It asks one question at a time:

1. **Which radio?** Pick your model from the list: IC-7300 MkII, IC-7300, IC-7100 (under test) or IC-9700.
2. **Which port?** Pick the radio's USB serial port. If you have used IWC before, the port you saved is chosen. Press **Refresh** after plugging the radio in. On Windows, **Find my radio** tries each port at each speed until an Icom answers, then fills in the radio, port and baud rate for you. On the original IC-7300 install Icom's USB driver first, or there is no port to choose (see step 4 of [Setting up by hand](#setting-up-by-hand)). If an IC-7300 MkII or IC-9700 is on your network and not on USB, choose **Network (LAN)**, finish the wizard, then enter its address, user ID and password in Settings: see [Connect to the radio by network](../how-to/network-connection.md).
3. **Which baud rate?** The wizard suggests the rate for your radio: 19200 on the IC-7300 MkII and IC-7100, 115200 on the original IC-7300 and the IC-9700. The note under the list says what to set on the radio; the table in [Setting up by hand](#setting-up-by-hand) has the details.
4. **Test the connection.** Switch the radio on and press **Save and test**. This saves the radio, port and baud rate, reconnects, and asks the radio for its ID. Nothing is transmitted. If the test fails, press **Back** and try another port or rate, or press **Next (skip the test)** to carry on and fix it later. On a Mac, Linux or a Pi, IWC won't open a new port until you confirm the radio's USB lines are off ([Mac, Linux and Pi: the USB lines](install.md#mac-linux-and-pi-the-usb-lines)), so the wizard says so instead of testing: finish it, then confirm in **Settings → Radio & CAT**.
5. **Which band plan?** Region 1, 2, 3 or Japan.
6. **Stop on high SWR?** IWC turns transmit off if the SWR goes over the figure you choose. I suggest **3.0**; you can have 1.5 to 5.0, or turn it off. See [High SWR stop](../reference/settings.md#high-swr-stop). *New in v1.7.2-pre6.*
7. **About you.** Your callsign and grid square, both optional. The DX cluster logs in with the callsign; the Spot Map, Callsign Lookup and Rotator pages use the grid square for distances and beam headings.
8. **What else do you want to use?** Tick boxes: FT8 with WSJT-X, DX spots, a logging program (Log4OM, N1MM Logger+), CW, voice control and the rotator. Leave them all unticked to finish now. Ticking one adds a short page for it: the settings that matter, saved when you press **Next**, the steps to do in the other program, and links to its page and its part of this manual. The FT8, CW, voice and rotator pages only point you to the right place: WSJT-X needs nothing switched on in IWC, and the others need choices the wizard can't make for you. Nothing in the wizard transmits or turns the rotator. *About you and the tick boxes: new in v1.7.1-pre9.*

The last page shows what was saved, with a button to open the radio page. From the next pre-release it also checks the few settings in the radio's own menus that WSJT-X needs, with a button to set each one that's wrong ([Radio setup check](../reference/settings.md#radio-setup-check)). Everything else (audio, the DX cluster, the band scope and so on) is in **Settings**. You can run the wizard again at any time from the green **Setup wizard** tab at the start of the tabs on **Settings**, the tray icon's **Setup wizard** item, the link at the top of **Settings → Radio Connection**, or by going to `/setup`. If IWC can't reach the radio (no port chosen, the wrong port, or a port error), the message over the page has a **Run the setup wizard** link as well as **Open Settings**. *Tray item and links: new in v1.7.1-pre8.* If you change the radio model on a computer where IWC was already set up, the wizard asks you to restart IWC from its tray icon so every page uses the new radio. *New in v1.7.1-pre4.*

The radio steps save the radio model, serial port, baud rate, band plan and high SWR stop. The steps below do the same job by hand in Settings.

## Setting up by hand

**Required — radio connection:**

1. Open a browser and go to **http://localhost:8080**. If port 8080 was already in use on your PC (e.g. Plex, Jenkins, MiniTool ShadowMaker), IWC will have automatically picked the next free port from 8081–8089. **Hover over the IWC tray icon** down by the Windows clock to see the actual URL — or simply double-click the tray icon to have IWC open the right URL in your default browser.
2. Click the **Settings** link in the navigation bar.
3. Set **Radio Model** to your transceiver: **IC-7300 MkII** (HF + 6m + 4m EU) or **IC-7300** (HF + 6m). Both are 100 W, single-receiver. **IC-9700** (2m, 70cm and 23cm, Main band only) is explained in [I have an IC-9700: what works, and what should I avoid?](../reference/radios.md#i-have-an-ic-9700-what-works-and-what-should-i-avoid), and **IC-7100 (under test)** in [I have an IC-7100: what works, and what should I avoid?](../reference/radios.md#i-have-an-ic-7100-what-works-and-what-should-i-avoid).
4. Set **Serial Port**. The box is a list of every COM port your PC has at that moment, so you choose rather than type. **If you don't know which one is the radio, switch the radio on and press "Find my radio"** — IWC tries each port at each speed until an Icom answers, then fills in the Radio Model, Serial Port and Baud Rate for you, and tells you what it found. It takes a couple of seconds, longer if the radio is on an unusual speed. Nothing is saved until you press **Save Settings**, so it is safe to press as often as you like.

   The port is the USB serial port the radio presents when you plug its USB cable in. **On the MkII that is the USB Type-C socket, and Windows creates the port by itself. On the original IC-7300 it is the USB Type-B socket, and you must install Icom's USB driver first** — until you do, Windows creates no port at all, so the list will not have it and Find my radio cannot see it either. The driver is on Icom's support site under the radio's downloads. **Diagnostics → COM Ports** shows the same list if you want to check it elsewhere.
5. Set **Baud Rate** — and this is the one place the two radios genuinely differ, so follow the row for the model you picked in step 3. Settings shows a warning if you choose a combination that will not work.

   | Your radio | In IWC's Settings | On the radio itself |
   |---|---|---|
   | **IC-7300 MkII** | **19200** | Nothing to change. The MkII has no **CI-V USB Baud Rate** menu, and the **CI-V Baud Rate** item under **Menu → Set → Connectors → CI-V** governs the round **[REMOTE]** socket only — leave it on "Auto". IWC's box alone decides the rate. |
   | **IC-7300 (original)** | **115200** | **Menu → Set → Connectors → CI-V**: set **CI-V USB Port** to **Unlink from [REMOTE]** *first*, then **CI-V USB Baud Rate** to **115200**. The order matters — see the warning below. |
   | **IC-7100** | **19200** | **Menu → Set → Connectors → CI-V**: leave **CI-V Baud Rate** on **Auto**, its default. 19200 is the fastest it offers. |
   | **IC-9700** | **115200** | **Menu → Set → Connectors → CI-V**: set **CI-V USB Port** to **Unlink from [REMOTE]**, and **CI-V Baud Rate** to **115200**. The radio sends its scope over USB only with both. |

   > **If the only speeds you are offered are 4800, 9600, 19200 and Auto, you are in the wrong menu item.** That one is **CI-V Baud Rate**, which belongs to the round **[REMOTE]** socket on the back panel and has no effect on a USB connection. Leave it alone. The item you want is **CI-V USB Baud Rate**, and it only becomes settable once **CI-V USB Port** is set to **Unlink from [REMOTE]** — which is why that has to be done first. This has caught a first-time user, who quite reasonably concluded their radio did not offer 115200 at all.

   **Why the original needs 115200:** it will not send band scope data at any lower rate. At 19200 everything else works perfectly — the radio connects, the meters move, the controls respond — and only the spectrum display stays permanently empty, which makes it look like a missing feature rather than a setting. Two owners have hit this independently, so if you have the original model, set 115200 now and save yourself the hunt. See [I have the original IC-7300, not the MkII — what do I need to set differently?](../reference/radios.md#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently) for everything else that differs.
6. Select your **Band Plan**: Region 1 (Europe/Africa/Middle East, includes 4m), Region 2 (Americas), Region 3 (Asia-Pacific), or Japan.
7. If you run digital modes (FT8, FT4, RTTY, PSK) via USB audio, see the FAQ ([Frequently asked questions](../how-to/faq.md)) for a one-time radio menu change needed on the radio itself — it's not configurable from IWC.
8. Click **Save Settings**, then **Test Connection**. A green tick means the app is talking to the radio.

If you see a red cross, check in this order — it is roughly how often each one is to blame:

1. **The USB cable, at both ends.** A cable that has worked its way out of the radio looks exactly like every other fault. This is the single commonest cause.
2. **The radio is switched on.**
3. **The COM port.** Press **Find my radio**: if it finds the radio, the port was wrong and it has just been corrected for you. If it reports that a port is *in use by another program*, close whatever else talks to the radio (WSJT-X, Log4OM, another CAT program) and press it again — two programs cannot share one COM port.
4. **The baud rate**, if you have the original IC-7300 and set it by hand — Find my radio reports the speed the radio actually answered at.

**Optional — extras you can set up later in Settings:**

- **DX cluster** ([DX Cluster](../reference/dx-spots.md#dx-cluster)) — connect to a DX cluster server to overlay live DX spots on the spectrum.
- **CW memory messages** ([CW Memory Messages (M1–M5)](../reference/settings.md#cw-memory-messages-m1m5)) — pre-fill the M1–M5 CW keyer memories.

None of these are required for basic operation. Get the radio connection working first; come back for the extras when you want them.
