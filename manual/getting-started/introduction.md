# What IWC is

Icom Web Control — **IWC** for short — is a web-based control panel for the Icom IC-7300 and IC-7300 MkII HF/50 MHz transceivers and the IC-9700 VHF/UHF transceiver. On the IC-9700 IWC controls the Main band: see [I have an IC-9700: what works, and what should I avoid?](../reference/radios.md#i-have-an-ic-9700-what-works-and-what-should-i-avoid). Support for the IC-7100 is being added and is under test: see [I have an IC-7100: what works, and what should I avoid?](../reference/radios.md#i-have-an-ic-7100-what-works-and-what-should-i-avoid).

> **Windows, with test builds for Mac, Linux and Raspberry Pi.** The full releases run on Windows 10 or 11 (64-bit). Since v1.7.0-pre4 each pre-release also has a Mac app, for Intel and for Apple silicon, and a Docker image for Linux and a 64-bit Raspberry Pi. Those builds do radio control only, without the Voice, CW and RTTY audio pages or Remote Audio, and they haven't been tried on a real radio yet. See [Mac (test build)](install.md#mac-test-build) and [Linux and Raspberry Pi with Docker (test build)](install.md#linux-and-raspberry-pi-with-docker-test-build). Whichever computer runs IWC, you can use the page from any device on your home network: a tablet, a phone or another computer.

> **No internet connection needed.** IWC reaches the radio over a serial cable and serves its own web page from your own PC, so the whole of it works on a shack computer that has never been online. Only three things reach out to the internet, and none is required: the **DX cluster** spot feed ([DX Cluster](../reference/dx-spots.md#dx-cluster)), **RBN spots** ([Reverse Beacon Network spots](../reference/dx-spots.md#reverse-beacon-network-spots)), both off until you switch them on, and the **update check** that tells you when a new version is available. With no connection the cluster badge simply reads *Disconnected* and the update banner never appears. Everything else — meters, spectrum, tuning, voice control, WSJT-X and the rest — is entirely local.
>
> **This was not quite true up to and including v1.0.3.** The page fetched three files — the meter-gauge library, the icon font and the library that carries live updates from the radio to the browser — from public servers on the internet instead of from your PC. Almost nobody noticed, because a browser that had loaded them once kept its own copy for a year afterwards. On a PC that had never been online they never arrived at all, and the page opened with no meters and no value that ever changed. All three now ship inside IWC. **If your shack PC has no internet, use v1.0.4 or later — the v1.0.4 pre-releases carry the fix too.**

Supported radios:

| Model | Power | Receiver | Interface | CI-V address |
|-------|-------|----------|-----------|--------------|
| IC-7300 MkII | 100 W | Single (VFO A / VFO B) | CI-V over USB Type-C | `B6` (default) |
| IC-7300 (original) | 100 W | Single (VFO A / VFO B) | CI-V over USB Type-B | `94` |
| IC-7100 (under test) | 100 W HF and 6m, 50 W 4m and 2m, 35 W 70cm | Single (VFO A / VFO B) | CI-V over USB | `88` |
| IC-9700 | 100 W 2m, 75 W 70cm, 10 W 23cm | IWC uses the Main band only | CI-V over USB | `A2` |

The MkII is the radio IWC is developed and bench-tested on. The original IC-7300 speaks near-identical CI-V and is **confirmed working by two owners independently** (most recently on v1.0.6); it needs a few settings the MkII does not, and they are collected in one place in [I have the original IC-7300, not the MkII — what do I need to set differently?](../reference/radios.md#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently) — the short version is Icom's USB driver installed, **CI-V USB Port** unlinked from **[REMOTE]**, and the baud rate at **115200** — see also [First-time setup](first-setup.md) and [Radio Connection](../reference/settings.md#radio-connection). The CI-V address needs no setting on either radio; IWC detects it.

The IC-7100 is **under test**: one owner uses it for receive, and IWC does not transmit on it yet. It has no band scope over CI-V, so it does not have everything the sentence below describes. Read [I have an IC-7100: what works, and what should I avoid?](../reference/radios.md#i-have-an-ic-7100-what-works-and-what-should-i-avoid) before using IWC with one. The IC-9700 is confirmed on a real radio, receive and transmit, on 2m and 70cm. IWC controls its Main band only: read [I have an IC-9700: what works, and what should I avoid?](../reference/radios.md#i-have-an-ic-9700-what-works-and-what-should-i-avoid) for what is different.

IWC connects to the radio over its CI-V computer-control interface, carried on the radio's single USB cable. No extra hardware is required — the spectrum scope, meters, and all controls come over that one connection.

The app runs as a small application on your shack PC and is accessed through any web browser — on the same PC, a tablet, or any device on your home network.

The application was written for operators who want a large, clean, touchscreen-friendly display alongside their existing logging software, and for those who find the physical controls on the radio difficult to read or reach. **Voice control and spoken announcements are first-class features** for partially sighted operators.

**Key features:**

- Large, readable frequency display with digit-by-digit mouse-wheel tuning and an on-screen frequency keyboard
- VFO A / VFO B control (the IC-7300 is a single-receiver radio; the app presents and switches both VFOs)
- Live S-meter, power, SWR, ALC, and compression meters
- Real-time two-way sync — changes on the radio front panel appear immediately in the app, and vice versa
- Band and segment selectors for fast QSY to CW, FT8, SSB, or RTTY
- **IF passband width** control with a FIL1 / FIL2 / FIL3 filter-slot selector — pick any width the radio supports for the current mode, straight from the app
- Full receive controls: AGC, Preamp, Attenuator, NR, NB, Auto Notch, Manual Notch, **RF Gain**, **Squelch**
- CW keyer with speed, break-in, delay, **sidetone pitch**, and five programmable memory messages
- **CW Reader** — decodes the Morse you are hearing into text, with a one-press **Reader Mode** that sets the radio up for decoding and restores it afterwards, a **ZIN** zero-beat button and a **Log QSO** form that writes ADIF ([CW Reader](../reference/cw-reader.md))
- **CW Send** — type a line and the radio keys it over CI-V, with Stop, at the keyer's own speed ([CW Send](../reference/cw-send.md))
- **RTTY** — the classic crossed-ellipse tuning scope, drawn from the radio's receive audio, for putting a RTTY signal exactly on its tones, with the decoded text beside it ([RTTY tuner and reader](../reference/rtty.md))
- TX monitor on/off toggle and level control
- Radio memory channels — recall saved frequencies and modes at a click; save and load named memory banks for different operating scenarios (e.g. Daily, Contest)
- Real-time spectrum display and waterfall using the **IC-7300's built-in band scope**, delivered over CI-V — no external SDR or IF tap needed
- **Pseudo-dual receiver** — an optional second spectrum panel for VFO B, cropped from the same sweep when both VFOs share a band, or refreshed by a brief cross-band peek when they do not, which the **X-Watch** key switches off for a QSO ([Spectrum Display](../reference/spectrum.md#spectrum-display))
- **DX cluster spots** overlaid on the spectrum — click a callsign to QSY straight to that frequency; user-selectable cluster server with live connection-status badge
- **DX watch list** — get a popup alert and a beep when watched callsigns or prefixes appear in the cluster feed (e.g. `P29*` for a DXpedition); persisted across app restarts
- **TX timeout warning** — visible red banner + audible tone if TX has been on too long (configurable threshold), as a safety net against open mics, stuck PTTs and VOX false-triggers
- **Per-VFO status line** inside each VFO panel — at-a-glance summary of band, mode, frequency, power and split state, banner-coloured to match the receiver
- **Voice announcements** — optional spoken cues for band/mode/TX changes, DX alerts and TX timeout, using your browser's built-in text-to-speech (handy for partially sighted operators)
- **Voice control** — press-and-hold a mic button and say "band up", "set frequency to fourteen point zero seven four", "filter narrower" and a couple of dozen other commands; recognised locally by Windows, nothing leaves the PC, and the phrase list is yours to edit ([Control IWC by voice](../how-to/voice-control.md))
- Integration with WSJT-X, JTAlert, and Log4OM
- Built-in rigctld server so WSJT-X can control the radio through the app
- Four IARU band plans: Region 1 (Europe, Africa, Middle East), Region 2 (Americas), Region 3 (Asia-Pacific), and Japan (JARL)
- Full screen reader support — compatible with NVDA and Windows Narrator
- Windows High Contrast mode support for all gauge displays
- Customisable accessible labels (band names, meter names, control names) for any language
