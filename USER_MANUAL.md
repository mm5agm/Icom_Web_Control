# Icom Web Control — User Manual

> 🔍 **Searching this manual:** press **Ctrl + F** (Windows / Linux) or **⌘ + F** (Mac) to open your browser's find-in-page box. Type any term — a band name like "60m", a control like "Speech Processor", an error message you've hit — to jump straight to the relevant section.

## Table of Contents

1. [Introduction](#1-introduction)
2. [Installation](#2-installation)
   - 2.1 [Windows](#21-windows)
   - 2.2 [Mac (test build)](#22-mac-test-build)
   - 2.3 [Linux and Raspberry Pi with Docker (test build)](#23-linux-and-raspberry-pi-with-docker-test-build)
   - 2.4 [Mac, Linux and Pi: the USB lines](#24-mac-linux-and-pi-the-usb-lines)
3. [First-Time Setup](#3-first-time-setup)
   - 3.1 [Setup wizard](#31-setup-wizard)
   - 3.2 [Setting up by hand](#32-setting-up-by-hand)
4. [Starting the Application](#4-starting-the-application)
5. [Main Control Panel](#5-main-control-panel)
   - 5.1 [Top Bar](#51-top-bar)
   - 5.2 [Meters](#52-meters)
   - 5.3 [Power, Mic Gain and Speech Processor](#53-power-mic-gain-and-speech-processor)
   - 5.4 [Spectrum Display](#54-spectrum-display)
   - 5.5 [VFO Panels](#55-vfo-panels)
   - 5.6 [Frequency Display and Tuning](#56-frequency-display-and-tuning)
   - 5.7 [Receiver Controls](#57-receiver-controls)
   - 5.8 [IF Width, IF Shape, Filter Slot, and AF Gain](#58-if-width-if-shape-filter-slot-and-af-gain)
   - 5.9 [Band and Segment Selection](#59-band-and-segment-selection)
   - 5.10 [Transmit Controls](#510-transmit-controls)
   - 5.11 [VOX Panel](#511-vox-panel)
   - 5.12 [CW Keyer Panel](#512-cw-keyer-panel)
   - 5.13 [FM Repeater Panel](#513-fm-repeater-panel)
   - 5.14 [DX Watch Panel](#514-dx-watch-panel)
   - 5.15 [Memory Panel](#515-memory-panel)
   - 5.16 [Voice Announcements](#516-voice-announcements)
   - 5.17 [DX Spots List](#517-dx-spots-list)
   - 5.18 [Pop-out windows](#518-pop-out-windows)
   - 5.19 [Experimental UI](#519-experimental-ui)
   - 5.20 [Radio panel](#520-radio-panel)
   - 5.21 [RTTY Contest](#521-rtty-contest)
6. [Settings Page](#6-settings-page)
   - 6.1 [Radio Connection](#61-radio-connection)
   - 6.2 [Web Server Settings](#62-web-server-settings)
   - 6.3 [Spectrum Scope](#63-spectrum-scope)
   - 6.4 [CW Memory Messages](#64-cw-memory-messages-m1m5)
   - 6.5 [DX Cluster](#65-dx-cluster)
   - 6.6 [Backup &amp; Restore](#66-backup--restore)
   - 6.7 [CW Reader](#67-cw-reader)
   - 6.8 [RTTY Tuner](#68-rtty-tuner)
   - 6.9 [Transmit alerts (high SWR, high ALC)](#69-transmit-alerts-high-swr-high-alc)
7. [Application Setup](#7-application-setup)
   - 7.1 [External App Buttons](#71-external-app-buttons)
   - 7.2 [WSJT-X UDP Settings](#72-wsjt-x-udp-settings)
8. [Radio Memories](#8-radio-memories)
   - 8.1 [Memories Editor](#81-memories-editor)
   - 8.2 [Importing from the Radio](#82-importing-from-the-radio)
   - 8.3 [Importing from ADIF](#83-importing-from-adif)
   - 8.4 [Exporting to the Radio](#84-exporting-to-the-radio)
   - 8.5 [Memory Banks](#85-memory-banks)
   - 8.6 [IWC Starter Bank](#86-iwc-starter-bank)
   - 8.7 [A one-click "FT8 setup" (or any mode) workflow](#87-a-one-click-ft8-setup-or-any-mode-workflow)
9. [External Applications](#9-external-applications)
   - 9.1 [WSJT-X](#91-wsjt-x)
   - 9.2 [JTAlert](#92-jtalert)
   - 9.3 [Log4OM](#93-log4om)
   - 9.4 [GridTracker](#94-gridtracker)
   - 9.5 [JS8Call](#95-js8call)
   - 9.6 [Spot Map (PSK Reporter)](#96-spot-map-psk-reporter)
   - 9.7 [N1MM Logger+: click a call, and N1MM has it](#97-n1mm-logger-click-a-call-and-n1mm-has-it)
   - 9.8 [Propagation](#98-propagation)
   - 9.9 [Callsign Lookup](#99-callsign-lookup)
   - 9.10 [QSO Recorder](#910-qso-recorder)
   - 9.11 [Rotator](#911-rotator)
10. [Meter Calibration](#10-meter-calibration)
    - 10.1 [Calibrating the S-Meter (receive)](#101-calibrating-the-s-meter-receive)
    - 10.2 [Calibrating the Power meter (transmit)](#102-calibrating-the-power-meter-transmit)
    - 10.3 [Other meters](#103-other-meters)
11. [Diagnostics](#11-diagnostics)
12. [Using the App on a Tablet or Phone](#12-using-the-app-on-a-tablet-or-phone)
13. [Keyboard Shortcuts](#13-keyboard-shortcuts)
14. [Troubleshooting](#14-troubleshooting)
    - 14.1 [Reporting a bug](#141-reporting-a-bug)
    - 14.2 [Common problems](#142-common-problems)
15. [Frequently Asked Questions](#15-frequently-asked-questions)
    - 15.1 [WSJT-X has no TX audio in DATA modes](#151-wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode)
    - 15.2 [Can I use VSPE / OmniRig / com0com?](#152-can-i-use-vspe-omnirig-com0com-or-a-similar-virtual-com-port-sharer)
    - 15.3 [Why was Alexa voice control dropped in favour of the built-in microphone?](#153-why-was-alexa-voice-control-dropped-in-favour-of-the-built-in-microphone-method)
    - 15.4 [What is the TX button for?](#154-what-is-the-tx-button-for-when-i-press-it-the-radio-goes-into-tx-mode-but-theres-no-audio-from-my-microphone)
    - 15.5 [WSJT-X is very slow to key the radio (long PTT / Tune delay)](#155-wsjt-x-is-very-slow-to-key-the-radio-1020-second-delay-on-ptt--tune)
    - 15.6 [Can I hear the radio from another room?](#156-can-i-hear-the-radio-from-another-room-i-have-iwc-working-downstairs-but-theres-no-sound)
    - 15.7 [I have the original IC-7300, not the MkII — what do I need to set differently?](#157-i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently)
    - 15.8 [I set a 1 Hz tuning step and the radio's display doesn't change](#158-i-set-a-1-hz-tuning-step-and-the-radios-display-doesnt-change)
    - 15.9 [I have an IC-7100: what works, and what should I avoid?](#159-i-have-an-ic-7100-what-works-and-what-should-i-avoid)
    - 15.10 [I have an IC-9700: what works, and what should I avoid?](#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid)
16. [Accessibility and Screen Readers](#16-accessibility-and-screen-readers)
    - 16.1 [Making Everything Bigger](#161-making-everything-bigger)
    - 16.2 [Windows High Contrast Mode](#162-windows-high-contrast-mode)
    - 16.3 [Screen Reader Support](#163-screen-reader-support)
    - 16.4 [NVDA](#164-nvda)
    - 16.5 [Windows Narrator](#165-windows-narrator)
    - 16.6 [Customising Accessible Labels](#166-customising-screen-reader-labels)
    - 16.7 [Frequency tuning by keyboard or buttons](#167-frequency-tuning-by-keyboard-or-buttons)
17. [Voice Control](#17-voice-control)
    - 17.1 [What you can say](#171-what-you-can-say)
    - 17.2 [Enabling voice control](#172-enabling-voice-control)
    - 17.3 [Using the mic button](#173-using-the-mic-button)
    - 17.4 [Troubleshooting](#174-troubleshooting)
    - 17.5 [Privacy](#175-privacy)
    - 17.6 [Adding your own commands](#176-adding-your-own-commands)
    - 17.7 [More languages](#177-more-languages)
    - 17.8 [Voice Setup: test your words](#178-voice-setup-test-your-words)
18. [CW Reader](#18-cw-reader)
    - 18.1 [If CW is new to you](#181-if-cw-is-new-to-you)
    - 18.2 [What to expect from a machine reading Morse](#182-what-to-expect-from-a-machine-reading-morse)
    - 18.3 [Choosing the audio device](#183-choosing-the-audio-device)
    - 18.4 [Your first session, step by step](#184-your-first-session-step-by-step)
    - 18.5 [The panel controls](#185-the-panel-controls)
    - 18.6 [The Tune display](#186-the-tune-display)
    - 18.7 [Reader Mode](#187-reader-mode)
    - 18.8 [ZIN - zero in on the signal](#188-zin---zero-in-on-the-signal)
    - 18.9 [Transcripts](#189-transcripts)
    - 18.10 [Logging a QSO](#1810-logging-a-qso)
    - 18.11 [Troubleshooting](#1811-troubleshooting)
19. [CW Send](#19-cw-send)
    - 19.1 [Sending a line](#191-sending-a-line)
    - 19.2 [Practising without transmitting](#192-practising-without-transmitting)
    - 19.3 [What to actually send](#193-what-to-actually-send)
    - 19.4 [What the radio is actually doing](#194-what-the-radio-is-actually-doing)
    - 19.5 [Stopping](#195-stopping)
    - 19.6 [The panel](#196-the-panel)
    - 19.7 [Troubleshooting](#197-troubleshooting)
20. [RTTY](#20-rtty)
    - 20.1 [What the figure is telling you](#201-what-the-figure-is-telling-you)
    - 20.2 [Mark, Shift, Speed and Rev](#202-mark-shift-speed-and-rev)
    - 20.3 [Auto: working out what you are listening to](#203-auto-working-out-what-you-are-listening-to)
    - 20.4 [Your first session, step by step](#204-your-first-session-step-by-step)
    - 20.5 [Decoding the text](#205-decoding-the-text)
    - 20.6 [Sending](#206-sending)
    - 20.7 [Running it alongside the CW Reader](#207-running-it-alongside-the-cw-reader)
    - 20.8 [Troubleshooting](#208-troubleshooting)
    - 20.9 [What the tuner changes on your radio](#209-what-the-tuner-changes-on-your-radio)
    - 20.10 [Contest Mode: the tuner on its own](#2010-contest-mode-the-tuner-on-its-own)
21. [CW Paddle](#21-cw-paddle)
    - 21.1 [What you need](#211-what-you-need)
    - 21.2 [The HaliKey MIDI](#212-the-halikey-midi)
    - 21.3 [An ESP32-S3 board as the adapter](#213-an-esp32-s3-board-as-the-adapter)
    - 21.4 [Keyer and sidetone](#214-keyer-and-sidetone)
    - 21.5 [Keying the radio](#215-keying-the-radio)
    - 21.6 [Troubleshooting](#216-troubleshooting)
    - 21.7 [HTTPS for a browser on another computer](#217-https-for-a-browser-on-another-computer)
22. [Voice Keyer](#22-voice-keyer)
    - 22.1 [Where the messages are kept](#221-where-the-messages-are-kept)
    - 22.2 [This computer: setting up the radio](#222-this-computer-setting-up-the-radio)
    - 22.3 [This computer: recording a message](#223-this-computer-recording-a-message)
    - 22.4 [This computer: sending a message](#224-this-computer-sending-a-message)
    - 22.5 [This computer: the sound device](#225-this-computer-the-sound-device)
    - 22.6 [This computer: checking the level](#226-this-computer-checking-the-level)
    - 22.7 [This computer: where the messages are kept](#227-this-computer-where-the-messages-are-kept)
    - 22.8 [The radio: messages in its Voice TX memories](#228-the-radio-messages-in-its-voice-tx-memories)

---

![Icom Web Control main screen](pictures/DevelopScreen.png)

---

## 1. Introduction

Icom Web Control — **IWC** for short — is a web-based control panel for the Icom IC-7300 and IC-7300 MkII HF/50 MHz transceivers and the IC-9700 VHF/UHF transceiver. On the IC-9700 IWC controls the Main band: see [§15.10](#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid). Support for the IC-7100 is being added and is under test: see [§15.9](#159-i-have-an-ic-7100-what-works-and-what-should-i-avoid).

> **Windows, with test builds for Mac, Linux and Raspberry Pi.** The full releases run on Windows 10 or 11 (64-bit). Since v1.7.0-pre4 each pre-release also has a Mac app, for Intel and for Apple silicon, and a Docker image for Linux and a 64-bit Raspberry Pi. Those builds do radio control only, without the Voice, CW and RTTY audio pages or Remote Audio, and they haven't been tried on a real radio yet. See [§2.2](#22-mac-test-build) and [§2.3](#23-linux-and-raspberry-pi-with-docker-test-build). Whichever computer runs IWC, you can use the page from any device on your home network: a tablet, a phone or another computer.

> **No internet connection needed.** IWC reaches the radio over a serial cable and serves its own web page from your own PC, so the whole of it works on a shack computer that has never been online. Only two things reach out to the internet, and neither is required: the **DX cluster** spot feed (Section 6.5), which is off until you switch it on, and the **update check** that tells you when a new version is available. With no connection the cluster badge simply reads *Disconnected* and the update banner never appears. Everything else — meters, spectrum, tuning, voice control, WSJT-X and the rest — is entirely local.
>
> **This was not quite true up to and including v1.0.3.** The page fetched three files — the meter-gauge library, the icon font and the library that carries live updates from the radio to the browser — from public servers on the internet instead of from your PC. Almost nobody noticed, because a browser that had loaded them once kept its own copy for a year afterwards. On a PC that had never been online they never arrived at all, and the page opened with no meters and no value that ever changed. All three now ship inside IWC. **If your shack PC has no internet, use v1.0.4 or later — the v1.0.4 pre-releases carry the fix too.**

Supported radios:

| Model | Power | Receiver | Interface | CI-V address |
|-------|-------|----------|-----------|--------------|
| IC-7300 MkII | 100 W | Single (VFO A / VFO B) | CI-V over USB Type-C | `B6` (default) |
| IC-7300 (original) | 100 W | Single (VFO A / VFO B) | CI-V over USB Type-B | `94` |
| IC-7100 (under test) | 100 W HF and 6m, 50 W 4m and 2m, 35 W 70cm | Single (VFO A / VFO B) | CI-V over USB | `88` |
| IC-9700 | 100 W 2m, 75 W 70cm, 10 W 23cm | IWC uses the Main band only | CI-V over USB | `A2` |

The MkII is the radio IWC is developed and bench-tested on. The original IC-7300 speaks near-identical CI-V and is **confirmed working by two owners independently** (most recently on v1.0.6); it needs a few settings the MkII does not, and they are collected in one place in [§15.7](#157-i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently) — the short version is Icom's USB driver installed, **CI-V USB Port** unlinked from **[REMOTE]**, and the baud rate at **115200** — see also [§3](#3-first-time-setup) and [§6.1](#61-radio-connection). The CI-V address needs no setting on either radio; IWC detects it.

The IC-7100 has **not yet been tried on a real radio**, and it has no band scope over CI-V, so it does not have everything the sentence below describes. Read [§15.9](#159-i-have-an-ic-7100-what-works-and-what-should-i-avoid) before using IWC with one. The IC-9700 is confirmed on a real radio, receive and transmit, on 2m and 70cm. IWC controls its Main band only: read [§15.10](#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid) for what is different.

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
- Full receive controls: AGC, Preamp, Attenuator, NR, NB, Auto Notch, Manual Notch, **RF Gain**, **Squelch** (FM mode)
- CW keyer with speed, break-in, delay, **sidetone pitch**, and five programmable memory messages
- **CW Reader** — decodes the Morse you are hearing into text, with a one-press **Reader Mode** that sets the radio up for decoding and restores it afterwards, a **ZIN** zero-beat button and a **Log QSO** form that writes ADIF ([§18](#18-cw-reader))
- **CW Send** — type a line and the radio keys it over CI-V, with Stop, at the keyer's own speed ([§19](#19-cw-send))
- **RTTY** — the classic crossed-ellipse tuning scope, drawn from the radio's receive audio, for putting a RTTY signal exactly on its tones, with the decoded text beside it ([§20](#20-rtty))
- TX monitor on/off toggle and level control
- Radio memory channels — recall saved frequencies and modes at a click; save and load named memory banks for different operating scenarios (e.g. Daily, Contest)
- Real-time spectrum display and waterfall using the **IC-7300's built-in band scope**, delivered over CI-V — no external SDR or IF tap needed
- **Pseudo-dual receiver** — an optional second spectrum panel for VFO B, cropped from the same sweep when both VFOs share a band, or refreshed by a brief cross-band peek when they do not, which the **X-Watch** key switches off for a QSO ([§5.4](#54-spectrum-display))
- **DX cluster spots** overlaid on the spectrum — click a callsign to QSY straight to that frequency; user-selectable cluster server with live connection-status badge
- **DX watch list** — get a popup alert and a beep when watched callsigns or prefixes appear in the cluster feed (e.g. `P29*` for a DXpedition); persisted across app restarts
- **TX timeout warning** — visible red banner + audible tone if TX has been on too long (configurable threshold), as a safety net against open mics, stuck PTTs and VOX false-triggers
- **Per-VFO status line** inside each VFO panel — at-a-glance summary of band, mode, frequency, power and split state, banner-coloured to match the receiver
- **Voice announcements** — optional spoken cues for band/mode/TX changes, DX alerts and TX timeout, using your browser's built-in text-to-speech (handy for partially sighted operators)
- **Voice control** — press-and-hold a mic button and say "band up", "set frequency to fourteen point zero seven four", "filter narrower" and a couple of dozen other commands; recognised locally by Windows, nothing leaves the PC, and the phrase list is yours to edit ([§17](#17-voice-control))
- Integration with WSJT-X, JTAlert, and Log4OM
- Built-in rigctld server so WSJT-X can control the radio through the app
- Four IARU band plans: Region 1 (Europe, Africa, Middle East), Region 2 (Americas), Region 3 (Asia-Pacific), and Japan (JARL)
- Full screen reader support — compatible with NVDA and Windows Narrator
- Windows High Contrast mode support for all gauge displays
- Customisable accessible labels (band names, meter names, control names) for any language

---

## 2. Installation

### 2.1 Windows

1. Download the installer from the [GitHub Releases page](https://github.com/mm5agm/Icom_Web_Control/releases).
   > **Edge or Chrome leaves an "Unconfirmed 123456.crdownload" file instead of the installer?** The browser has held the download because the installer is not signed with a commercial certificate and a new release has not been downloaded by many people yet. You do not need to turn off the browser's download protection. Press **Ctrl+J** to open the Downloads list, choose **Keep** on the installer (hover over it, or use the **...** next to it), and if it warns again choose **Show more → Keep anyway**. The file is then renamed to the proper `.exe` and will run.

   > **Defender says the installer has a virus and deletes it?** With v1.5.0 it was `Trojan:Win32/Wacatac.B!ml`. A detection name ending in `!ml` comes from Defender's machine-learning classifier, and it is a false positive that hits many unsigned .NET programs. Open **Windows Security → Virus & threat protection → Protection history**, click the entry, choose **Actions → Allow on device**, then download the installer again. Choose *Allow* rather than *Restore*, or Defender may take it again at the next scan. To check the file is the genuine one, run `Get-FileHash Icom_Web_Control_Setup.exe` in PowerShell: the result should match the SHA-256 shown beside the file on the release page. Please post the detection name in a Discussion or an issue so it can be reported to Microsoft.
2. Run the installer. .NET 10 is bundled — you do not need to install it separately.
3. A desktop shortcut and a Start Menu entry are created automatically. Both are called **Icom Web Control**, so typing "icom" into Start finds the app.
   > **Upgrading from v1.0.4 or earlier?** Those versions filed the Start Menu entry inside a folder named **MM5AGM**, which sorts it under **M** rather than **I** and makes it invisible to anyone searching for "Icom". Installing v1.0.5 moves it out to the top level and removes the old one, so you end up with a single entry where you would expect it. If Windows Search does not find a brand-new shortcut immediately, give it a minute to index.
4. The first time you run the app, Windows may show a **Smart App Control** or **Unknown Publisher** warning. Click **More info → Run anyway** to proceed. This warning appears because the installer is not signed with a commercial certificate.

#### Windows security warnings

Because the installer is not code-signed, Windows and third-party antivirus tools treat it as an unknown, newly downloaded executable and may warn about it or block it. This is expected — the file is not malware. The installer is built by GitHub Actions directly from the source in this repository, and GitHub shows a SHA-256 digest beside each file on the release page — run `Get-FileHash Icom_Web_Control_Setup.exe` in PowerShell and the two should match. Follow whichever of these matches what you see:

**Microsoft Edge or Defender blocks the download, or Defender quarantines it, and says it contains a virus or "This program is dangerous and executes commands from an attacker"**
This is Defender's cloud/machine-learning classifier (the detection name ends in `!ml` — with v1.5.0 it was `Trojan:Win32/Wacatac.B!ml` on the installer itself, caught by Edge while it was still downloading). It is a false positive that hits many unsigned .NET applications, and it can appear on a build that scanned clean the day before. To recover:

- **If Edge blocked the download:** open Downloads (**Ctrl+J**), click **…** on the Icom Web Control entry, choose **Keep**, then **Show more → Keep anyway**.
- **If Defender quarantined it:** open **Windows Security → Virus & threat protection → Protection history**, click the entry, choose **Actions → Allow on device**, then download the installer again (or simply start IWC again if it was the installed program that was taken). Choose *Allow*, not just *Restore* — Restore puts the file back but Defender may take it again at the next scan.

Don't switch Defender off — allowing this one file is enough. If this happens to you, please post the detection name shown in Protection history in a [Discussion](https://github.com/mm5agm/Icom_Web_Control/discussions) or an issue; I report each one to Microsoft as a false positive, and that is what makes it stop happening for the next person.

**"Windows protected your PC" (SmartScreen) or an Unknown Publisher prompt when you run the installer**
Click **More info → Run anyway**.

**Norton (or other antivirus) flags the file as malware**
This is the same false positive, caused by the executable being unsigned and newly downloaded. In Norton, go to **Security → History**, find the quarantined file, and choose **Restore & Exclude** (or the equivalent Allow option in your antivirus).

**Right-click → Properties → Unblock**
Windows marks files downloaded from the internet as untrusted. Before running the installer, right-click the file, choose **Properties**, and if you see an **Unblock** checkbox at the bottom of the General tab, tick it and click OK.

**"This app can't run on your PC" — Smart App Control**
If Smart App Control is enabled it will block unsigned apps entirely. Go to **Settings → Privacy & Security → Windows Security → App & Browser Control → Smart App Control** and switch it to **Off**, then restart your PC and try again.

The screenshot below shows the Smart App Control setting:

![Smart App Control Screenshot](pictures/SmartAppControl.png)

These are one-time steps — once the app is installed you won't see them again.

### 2.2 Mac (test build)

The Mac app comes with each pre-release, not with the full releases, while it is being tested. It needs macOS on an Intel or an Apple silicon Mac. **Read [§2.4](#24-mac-linux-and-pi-the-usb-lines) first**: it explains the radio settings to make before IWC opens the radio's USB port.

1. Open the newest pre-release on the [GitHub Releases page](https://github.com/mm5agm/Icom_Web_Control/releases) and download the DMG for your Mac: `macos-x64` for an Intel Mac, `macos-arm64` for Apple silicon (M1 and later). If you aren't sure, Apple menu → **About This Mac** shows **Chip: Apple** or **Processor: Intel**.
2. Open the DMG and drag **Icom Web Control** to **Applications**.
3. Open the app. It isn't signed by Apple, so macOS blocks it the first time and says it couldn't check it for malware. Open **System Settings → Privacy & Security**, scroll down to the message about Icom Web Control, and click **Open Anyway**. You only do this once.

   If macOS says instead that the app **is damaged and can't be opened**, or there is no **Open Anyway** button, open **Terminal** and type the line below, then open the app again:

   ```
   xattr -dr com.apple.quarantine "/Applications/Icom Web Control.app"
   ```

4. Your browser opens IWC's page. There is no Dock or menu bar icon, and the app quits when you close its last browser tab. If you have turned that off in Settings, quit it from Activity Monitor.
5. In **Settings**, choose the radio's port (the `/dev/cu.` one) and your radio model, and save. Then follow the **USB lines** panel ([§2.4](#24-mac-linux-and-pi-the-usb-lines)).

Logs are in `~/Library/Application Support/MM5AGM/Icom Web Control`.

### 2.3 Linux and Raspberry Pi with Docker (test build)

The Docker image comes with each pre-release, for 64-bit Intel/AMD Linux and a Raspberry Pi with a 64-bit OS. You need Docker with the compose plugin. **Read [§2.4](#24-mac-linux-and-pi-the-usb-lines) first.**

1. Plug in the radio and turn it on. Find its port:

   ```
   ls -l /dev/serial/by-id/ /dev/ttyUSB* /dev/ttyACM*
   ```

   A radio with two USB serial ports shows two. CI-V is normally the first (`ttyUSB0`).

2. Get the compose file and start IWC, using your port:

   ```
   mkdir -p ~/iwc && cd ~/iwc
   curl -fsSLO https://raw.githubusercontent.com/mm5agm/Icom_Web_Control/develop/docker-compose.yml
   export IWC_SERIAL_DEVICE=/dev/ttyUSB0
   docker compose pull
   docker compose up -d --no-build
   ```

3. From any computer on your network, open `http://<address of the Linux PC or Pi>:8081`.
4. In **Settings**, choose the serial port and your radio, and save. Then follow the **USB lines** panel ([§2.4](#24-mac-linux-and-pi-the-usb-lines)).

To watch what it is doing: `docker logs -f iwc`. Settings and logs are in `./data/iwc`. To stop it: `docker compose down`. If the log says permission denied on the port, find the number with `getent group dialout` and start it with `IWC_DIALOUT_GID` set to that number. The port is 8081 so IWC can run beside Yaesu Web Control; set `IWC_HTTP_PORT` to use another.

Docker on a Mac can't reach USB devices, so use the Mac app there instead.

### 2.4 Mac, Linux and Pi: the USB lines

On a Mac and on Linux, opening a USB serial port raises its DTR and RTS lines, and no software can stop that. If the radio is set to key from either line, it goes into transmit the moment IWC opens the port, and stays there. Windows doesn't have this problem.

So before you start, set these to **OFF** on the radio (Menu → SET → Connectors):

| Radio | Items that must be OFF |
| --- | --- |
| IC-7300 and IC-7300 MkII | USB SEND, USB Keying (CW), USB Keying (RTTY) |
| IC-9700 | USB SEND, USB Keying (CW), USB Keying (RTTY) |
| IC-7100 | Its manual lists no such items. Have an antenna or dummy load connected and watch the radio the first time. |

IWC won't open the port until you confirm in Settings that you've done this. Once the port is open, it asks the radio whether it is transmitting and reads those items back. If the radio is transmitting, an item isn't OFF, or an item can't be read, IWC closes the port and tells you why. That check can only happen after the port has opened, so it doesn't replace setting the items yourself.

**If you try one of these builds, please say how it went** in a [Discussion](https://github.com/mm5agm/Icom_Web_Control/discussions) or an issue: which radio, which computer and which build (the version is on the About page), whether the frequency and mode follow the radio, and whether changing them works.

---

## 3. First-Time Setup

Before the app can communicate with your radio you need to tell it which serial port the radio is connected to and what baud rate to use.

### 3.1 Setup wizard

The first time IWC starts on a computer, the browser opens on the **setup wizard** (`/setup`). It asks one question at a time:

1. **Which radio?** Pick your model from the list: IC-7300 MkII, IC-7300, IC-7100 (under test) or IC-9700.
2. **Which port?** Pick the radio's USB serial port. If you have used IWC before, the port you saved is chosen. Press **Refresh** after plugging the radio in. On Windows, **Find my radio** tries each port at each speed until an Icom answers, then fills in the radio, port and baud rate for you. On the original IC-7300 install Icom's USB driver first, or there is no port to choose (see step 4 of [§3.2](#32-setting-up-by-hand)).
3. **Which baud rate?** The wizard suggests the rate for your radio: 19200 on the IC-7300 MkII and IC-7100, 115200 on the original IC-7300 and the IC-9700. The note under the list says what to set on the radio; the table in [§3.2](#32-setting-up-by-hand) has the details.
4. **Test the connection.** Switch the radio on and press **Save and test**. This saves the radio, port and baud rate, reconnects, and asks the radio for its ID. Nothing is transmitted. If the test fails, press **Back** and try another port or rate, or press **Next (skip the test)** to carry on and fix it later. On a Mac, Linux or a Pi, IWC won't open a new port until you confirm the radio's USB lines are off ([§2.4](#24-mac-linux-and-pi-the-usb-lines)), so the wizard says so instead of testing: finish it, then confirm in **Settings → Radio & CAT**.
5. **Which band plan?** Region 1, 2, 3 or Japan.
6. **About you.** Your callsign and grid square, both optional. The DX cluster logs in with the callsign; the Spot Map, Callsign Lookup and Rotator pages use the grid square for distances and beam headings.
7. **What else do you want to use?** Tick boxes: FT8 with WSJT-X, DX spots, a logging program (Log4OM, N1MM Logger+), CW, voice control and the rotator. Leave them all unticked to finish now. Ticking one adds a short page for it: the settings that matter, saved when you press **Next**, the steps to do in the other program, and links to its page and its part of this manual. The FT8, CW, voice and rotator pages only point you to the right place: WSJT-X needs nothing switched on in IWC, and the others need choices the wizard can't make for you. Nothing in the wizard transmits or turns the rotator. *About you and the tick boxes: new in v1.7.1-pre9.*

The last page shows what was saved, with a button to open the radio page. Everything else (audio, the DX cluster, the band scope and so on) is in **Settings**. You can run the wizard again at any time from the green **Setup wizard** tab at the start of the tabs on **Settings**, the tray icon's **Setup wizard** item, the link at the top of **Settings → Radio Connection**, or by going to `/setup`. If IWC can't reach the radio (no port chosen, the wrong port, or a port error), the message over the page has a **Run the setup wizard** link as well as **Open Settings**. *Tray item and links: new in v1.7.1-pre8.* If you change the radio model on a computer where IWC was already set up, the wizard asks you to restart IWC from its tray icon so every page uses the new radio. *New in v1.7.1-pre4.*

The radio steps save the radio model, serial port, baud rate and band plan. The steps below do the same job by hand in Settings.

### 3.2 Setting up by hand

**Required — radio connection:**

1. Open a browser and go to **http://localhost:8080**. If port 8080 was already in use on your PC (e.g. Plex, Jenkins, MiniTool ShadowMaker), IWC will have automatically picked the next free port from 8081–8089. **Hover over the IWC tray icon** down by the Windows clock to see the actual URL — or simply double-click the tray icon to have IWC open the right URL in your default browser.
2. Click the **Settings** link in the navigation bar.
3. Set **Radio Model** to your transceiver: **IC-7300 MkII** (HF + 6m + 4m EU) or **IC-7300** (HF + 6m). Both are 100 W, single-receiver. **IC-9700** (2m, 70cm and 23cm, Main band only) is explained in [§15.10](#1510-i-have-an-ic-9700-what-works-and-what-should-i-avoid), and **IC-7100 (under test)** in [§15.9](#159-i-have-an-ic-7100-what-works-and-what-should-i-avoid).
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

   **Why the original needs 115200:** it will not send band scope data at any lower rate. At 19200 everything else works perfectly — the radio connects, the meters move, the controls respond — and only the spectrum display stays permanently empty, which makes it look like a missing feature rather than a setting. Two owners have hit this independently, so if you have the original model, set 115200 now and save yourself the hunt. See [§15.7](#157-i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently) for everything else that differs.
6. Select your **Band Plan**: Region 1 (Europe/Africa/Middle East, includes 4m), Region 2 (Americas), Region 3 (Asia-Pacific), or Japan.
7. If you run digital modes (FT8, FT4, RTTY, PSK) via USB audio, see the FAQ (§15) for a one-time radio menu change needed on the radio itself — it's not configurable from IWC.
8. Click **Save Settings**, then **Test Connection**. A green tick means the app is talking to the radio.

If you see a red cross, check in this order — it is roughly how often each one is to blame:

1. **The USB cable, at both ends.** A cable that has worked its way out of the radio looks exactly like every other fault. This is the single commonest cause.
2. **The radio is switched on.**
3. **The COM port.** Press **Find my radio**: if it finds the radio, the port was wrong and it has just been corrected for you. If it reports that a port is *in use by another program*, close whatever else talks to the radio (WSJT-X, Log4OM, another CAT program) and press it again — two programs cannot share one COM port.
4. **The baud rate**, if you have the original IC-7300 and set it by hand — Find my radio reports the speed the radio actually answered at.

**Optional — extras you can set up later in Settings:**

- **DX cluster** (Section 6.5) — connect to a DX cluster server to overlay live DX spots on the spectrum.
- **CW memory messages** (Section 6.4) — pre-fill the M1–M5 CW keyer memories.

None of these are required for basic operation. Get the radio connection working first; come back for the extras when you want them.

---

## 4. Starting the Application

Double-click the **Icom Web Control** shortcut on your desktop. The app starts in the background and your default browser opens automatically to whichever port IWC managed to bind (usually `http://localhost:8080`, but IWC will fall back to 8081–8089 if 8080 was already in use on your PC). The very first time IWC starts on a computer, the browser opens on the **setup wizard** ([§3.1](#31-setup-wizard)), so you can choose your radio and its port before anything else. If YWC is installed, IWC copies your callsign and other shared settings from it, but you still choose the Icom's port. Once your settings are saved, IWC opens on its usual page from then on.

A small **IWC tray icon** appears in the Windows system tray (down by the clock, possibly under the **Show hidden icons ︿** arrow). The tray icon is your "the app is running" indicator and gives you a clean way to manage it without juggling Task Manager:

- **Hover** over the icon — a tooltip confirms the version and the actual URL (e.g. `http://localhost:8080` or `http://localhost:8081`). If you ever wonder which port IWC ended up on, this is the fastest way to check.
- **Double-click** the icon — opens IWC in your default browser (handy if you've closed all browser tabs and need to get back to the app).
- **Right-click** the icon — opens a menu:

| Menu item | What it does |
|---|---|
| Open Icom Web Control | Opens IWC in your default browser. |
| Setup wizard | Opens the setup wizard ([§3.1](#31-setup-wizard)), to choose the radio, port, baud rate and band plan again. |
| About — version vX.Y.Z | Shows version, release date, and licence. The browser About page (top nav bar) has full details and a Copy diagnostics button. |
| Open user data folder | Opens `%APPDATA%\MM5AGM\Icom Web Control\` in File Explorer — handy for grabbing the backup zip after export, or inspecting/editing JSON files. |
| Exit Icom Web Control | Confirms then shuts the app down cleanly. WSJT-X / Log4OM / JTAlert / GridTracker / Fldigi lose their CAT connection until you restart IWC. If a front panel setting (MIC GAIN, NB, AGC and so on) has changed since you last saved the radio's settings, it offers to save them first: **Yes** saves then stops, **No** stops without saving, **Cancel** keeps IWC running. See [Radio Menu](#radio-menu). |

![IWC tray icon with right-click menu open, showing Open / About / Open user data folder / Exit](pictures/SystemTrayIcon.png)

If the radio is powered on and the serial connection is correct, a full-screen **start-up panel** with a spinner covers the page while the app gets going. It reports what it is waiting for:

- **"Initializing radio, please wait…"** — IWC is opening the serial port and reading the radio's current state.
- **"Starting spectrum scope, please wait…"** — the radio is talking; IWC is now waiting for the first spectrum sweep.

The panel clears when the spectrum appears, so the page you are handed is finished rather than still rearranging itself. On a healthy start with the radio already on this takes about a second and you may barely see it.

If the scope cannot produce a sweep — switched off at the radio, or a fault on the CI-V bus — the panel gives up after about 12 seconds and hands you the rest of the app anyway. There is also a **Continue anyway** button: you should never need it, but the panel covers the whole page, so it is there to make sure nothing can lock you out.

Once it clears, all controls reflect the current state of the radio. This includes frequencies, mode, AGC, NB level, ATU state, VOX settings, FM repeater settings, CW keyer speed and break-in mode, IF width, and more — no software defaults are applied.

If the radio is switched **off**, the panel clears straight away and leaves you on the main page so you can turn the radio on with the power button. If the serial port is wrong or missing, the panel says so and offers a link to Settings rather than spinning indefinitely.

**Closing the app:** Three ways:
1. **Right-click the tray icon → Exit Icom Web Control.** Cleanest — confirms first, then shuts the server down properly.
2. **Close the browser tab and walk away.** The app detects no browser is connected and begins a 30-second countdown; if no browser reconnects within 30 seconds it exits automatically. It stays open while WSJT-X, JS8Call or a logger is connected through rigctld (port 4532), and closes about 30 seconds after the last of them disconnects *(new in v1.7.1-pre11)*.
3. **Force-quit** via Task Manager (Ctrl+Shift+Esc → find `Icom_Web_Control.exe` → End Task). Use this only if something has hung.

**Accessing the app from another device:** If you set **Network Interface** to `0.0.0.0 (all interfaces)` in Settings (the default), the app is also accessible from any device on your local network. The Settings page shows the full URL for each network interface — bookmark one of these on your tablet or phone.

---

## 5. Main Control Panel

### 5.1 Top Bar

The top bar contains navigation links, external application buttons, and the radio power button. The app name and current version number (e.g., **Icom Web Control v1.7.0**) are shown in the top-left corner.

**Views** in the top bar chooses how you work the radio: **Classic** (this page), **Experimental** ([§5.19](#519-experimental-ui)) or **Radio** ([§5.20](#520-radio-panel)). The same **Views** list is on all three, and the one you are on is highlighted. IWC remembers the view you opened last and starts in it next time, from the desktop shortcut or the tray icon.

The other pages (Settings, Application Setup, Memories, the User Manual and the rest) are links along the Classic page's top bar, which a screen reader announces as **Site pages**. On the Experimental UI they are under **Menu**, and on the Radio panel under its **MENU** key; from there each opens in a new tab, so the view keeps running behind it.

**Update notification** — on startup the app silently checks GitHub for a newer version. If one is available, a small banner appears listing what has changed, with a **Download** link that opens the releases page in your browser, and a **Dismiss** button. No banner appears if you are already on the newest version or if the internet is not available.

**What it offers you depends on which build you are running, and on nothing else.**

- **On a full release** — for example **v1.1.0** — the banner only ever tells you about another **full release**. Pre-releases are deliberately left out: if you want to try one you go and fetch it yourself from the [releases page](https://github.com/mm5agm/Icom_Web_Control/releases), rather than being nudged towards a less-tested build while you're operating. There is no setting that changes this.
- **On a pre-release** — anything with a `-pre` in its name, such as **v1.2.0-pre1** — the banner also tells you about newer pre-releases, and marks them **Pre-release** so you can see what you are being offered. You chose to test, so leaving you on an old test build helps nobody; if you report something that three pre-releases ago fixed, neither of us finds out. When the finished version arrives you are offered that instead.

Either way the banner never offers you a nightly `unstable-` build, and dismissing it is remembered for that version.

**External app buttons** (WSJT-X, JTAlert, Log4OM, GridTracker, Fldigi) appear if they are enabled in Application Setup. The colour of each button indicates status:

| Colour | Meaning |
|--------|---------|
| Green | Application is running and connected |
| Yellow | Application is running but waiting for UDP data (WSJT-X only) |
| Red | Application is not running |

Click a button to launch the application. If it is already running, it is brought to the front.

The **WSJT-X** button also shows a red **TX** badge when WSJT-X is currently transmitting.

**POWER button** (top right) turns the radio on or off. The button is green when the radio is on and red when it is off.

**UTC clock** — a yellow `HH:MM:SS Z` clock sits just left of the Buy Me a Coffee button. Amateur radio operates on UTC for logging, contests and beacon schedules, so the time is always visible regardless of your PC's local time zone.

> **Where the time comes from.** The clock reads your **PC's system clock**, converted to UTC. There is no separate network time source — IWC trusts whatever Windows says the time is. Hovering the clock gives a one-line reminder; **clicking it** opens a popover with a full explanation and step-by-step instructions for verifying Windows time-sync.
>
> **Why this matters beyond just the clock display.** The same PC time is also used for:
>
> - The **Age** and **Time UTC** columns in the DX Spots list (§5.17)
> - The **15-minute spot age-out** (§5.4)
> - The **TX timeout warning** countdown (§5.10)
> - QSO timestamps in any external logger you're using (Log4OM, JTAlert)
>
> If the PC clock is wrong, all of those misbehave.
>
> **For users with constant internet**, Windows syncs against `time.windows.com` typically once a week or whenever the connection comes back. Your clock stays within a second of UTC without effort.
>
> **For users who operate offline a lot**, a typical PC clock drifts seconds-to-minutes per week. Fine for SSB casual logging, problematic for FT8 and contests. Re-sync whenever you reconnect to the internet (Windows Settings → Time & Language → Date & time → Sync now).

**Status line** — each VFO panel has its own compact one-line summary directly below the IF Width row, banner-coloured to match the panel (blue for VFO A, green for VFO B):

```
VFO A:  40m / USB / 7.100.000 / 100W
VFO B:  17m / USB / 18.110.000
```

The line shows the current band, mode and frequency, with transmit power appended on the VFO A line. When split mode is active the VFO A line ends with **SPLIT  RX** and the VFO B line ends with **TX**, making the transmit-vs-receive role obvious at a glance. The line updates live whenever any of these values change.

---

### 5.2 Meters

A scrollable row of meters is displayed above the VFO panels. Leftmost is the 30-second S-meter history strip (see below — it can be hidden), then the S-meter itself. To the right of the S-meter come the transmit-related meters. The IC-7300 is a single-receiver radio, so there is one S-meter (VFO A):

| Meter | What it shows |
|-------|--------------|
| S-meter | Receive signal strength — always live |
| Power | Output power (Po) — only active during transmit |
| SWR | Standing wave ratio on the antenna — only active during transmit |
| ALC | Automatic Level Control — only active during transmit |
| Compression | Speech compression — only active during transmit |
| Id | PA drain current in amps — only active during transmit |
| Vd | PA supply voltage in volts — read slowly in both RX and TX |

The IC-7300 has **no PA temperature meter over CI-V**, so there is no Temp gauge. Each meter is read with its own CI-V `15`-family query (S-meter `15 02`, Po `15 11`, SWR `15 12`, ALC `15 13`, COMP `15 14`, Vd `15 15`, Id `15 16`).

All meters update in real time at approximately 10 times per second. The TX meters automatically read zero when the radio is receiving; the S-meter is always live and is zeroed while transmitting (it has no meaning on transmit).

**The transmit meters dim when you are not transmitting.** Power, SWR, ALC, Compression and Id fade back to about half strength on receive and come up to full the moment you key the radio, so the meter row is not competing for your attention with five needles that are reading nothing. They stay exactly where they are — dimmed, not hidden — so nothing on the page moves when you transmit, and the gauges remain in the same place for a screen reader and for voice control. The S-meter is unaffected, and so is **Vd**: the radio reports the PA supply voltage on receive as well as transmit, so that gauge stays at full strength throughout.

The meter scales are calibrated to show meaningful units rather than raw CI-V values. See Section 10 (Meter Calibration) if you want to adjust the calibration for your radio.

**S-meter history strip.** A small 30-second strip-chart sits to the left of the S-meter gauge in the top meter row. It is shown by default; click the **S-hist** button in the top toolbar to hide it, and again to bring it back. The choice is remembered between sessions, so if you have previously turned the strip off it stays off. The strip shows three things at once:

- **Green line** — the actual S-meter trace over the last 30 seconds. Lets you see QSB fading patterns and brief interference spikes that the analog needle barely registered.
- **Yellow dashed line** — the peak hold for the window, useful for noting a station's actual peak signal during an over without staring at the needle.
- **Red dashed line** — the noise-floor reference (the 10th-percentile reading in the window). When the line jumps up suddenly, a noise source has switched on — often a useful diagnostic when QRM appears.

The vertical axis is calibrated in S-units (S1, S5, S9, S9+30, S9+60) using the same calibration table as the analog gauge. The horizontal axis runs from **-30s** on the left to **now** on the right. The strip is purely a visual aid — none of the information is sent to the radio.

---

### 5.3 Power, Mic Gain and Speech Processor

**Power slider** — Sets the IC-7300's transmit power. The IC-7300 puts out up to 100 W (up to 25 W in AM). The slider drives the radio's RF Power setting; the current value is shown to the right of the slider.

The radio is the source of truth for RF Power, and **IWC follows it continuously**. The Power setting is read from the radio (CI-V `14 0A`) about once a second, so turning the radio's own **RF POWER** knob moves the slider and the label in IWC within a second or so — you do not have to touch anything in the app, and a page you left open does not go stale. Opening IWC on a second computer or another browser tab shows the radio's real setting straight away rather than the last value that computer happened to send.

The slider will not move under your hand: while you are actually dragging it, updates from the radio are held back until you let go.

> **Before v1.0.5 this was not true.** IWC only read the Power setting back immediately after *it* had set it, so a change made on the radio's front panel never reached the app — the slider stayed where the app had last put it, and could disagree with the radio indefinitely. If you are on an earlier version, the value shown is what IWC last sent, not necessarily what the radio is set to.

The slider snaps to 5 W steps for ease of dragging, but the numerical label shows the radio's **exact** value. If the radio is set to an odd value like 73 W or 91 W via the front-panel knob, the label reads `73 W` or `91 W` even though the slider visually sits at the nearest 5 W mark. Moving the slider yourself sends the chosen 5 W step to the radio, overwriting the odd value.

**MIC Gain / Data Out Gain slider** — Sets the microphone gain (0–100). When the radio is in a data mode (DATA-U, DATA-L, PSK, RTTY, or DATA-FM), the label changes to **Data Out Gain** automatically.

**PROC button** — Toggles the speech processor on and off. The button is amber when the processor is active and grey when off. The speech processor increases the average power of your transmitted audio, which can improve readability at the other end — particularly useful for SSB DX and pile-ups.

**PROC Level slider** — Sets the speech processor compression level (0–100). A typical starting point is around 50. Higher values increase average power further but can make the audio sound over-processed and harder to copy. Monitor the compression meter while speaking and aim for 6–10 dB of compression. Both the PROC on/off state and the level are saved and restored when the app restarts.

---

### 5.4 Spectrum Display

*The IC-7100 sends no band scope over CI-V, so on that radio the spectrum and waterfall stay empty ([§15.9](#159-i-have-an-ic-7100-what-works-and-what-should-i-avoid)).*

The spectrum comes from the **IC-7300's own built-in band scope**, streamed to the app over CI-V — there is no external SDR and nothing extra to plug in. It shows a real-time spectrum and scrolling waterfall of the band around the current VFO A frequency, and appears automatically once the radio is connected.

![The spectrum panel: span buttons, Hold and status badges along the header, the Range / Speed / Bright / Step bar below it, then the spectrum trace with DX spots, band-plan markers and guard rails, and the waterfall underneath](pictures/Spectrum_Scope.png)

**Scope switch** — a small **Scope** switch sits above the panel. Turning it off tells the radio to stop producing scope data altogether (CI-V `27 11`) and the trace goes quiet; turning it back on resumes it. It is there for three reasons: to give the screen space back to the rest of the control panel, to stop the display when you don't want it, and as the quick A/B test if you ever suspect the scope stream itself is adding noise to your receive audio — switch it off, listen, switch it back on.

**Switching the scope off collapses the panel**, so the spectrum, waterfall, span buttons and the Range / Speed / Bright / Step bar all fold away and everything below them moves up. The switch itself stays put on its own row, with the reminder *"Spectrum hidden — switch Scope on to show it"* beside it, so the way back is always on screen. Your choice is remembered between sessions.

If the scope stops streaming for any other reason — it is off at the radio, or no sweep has arrived yet — the panel stays on screen and says what is happening instead ("Band scope is off — switch it on above the panel", or "Waiting for the radio's band scope…"). Only the switch collapses the panel; nothing the radio does can take the way of switching it back on off the screen.

**Span buttons** — eight buttons in the panel header set the visible bandwidth, from **±2.5k** (narrowest — a single QSO fills the screen) through **±5k**, **±10k**, **±25k**, **±50k**, **±100k**, **±250k** to **±500k** (widest — a 1 MHz-wide view). The figure is the *half*-width either side of centre, matching the way the IC-7300 labels its own scope, so **±500k** shows a megahertz across the screen. Clicking one sets the radio's scope span, so the radio's front panel changes too; equally, changing the span on the radio lights the matching button in IWC, because the active button is re-synced from every incoming sweep.

**Click to tune** — Click anywhere on the spectrum **or the waterfall** to tune VFO A to that frequency. A click on a signal trail in the waterfall QSYs to the frequency of that column, which is the natural way to chase an interesting signal you can see slowly drifting down the screen. **The mode also changes automatically** to match the segment of the band you clicked into — CW below the digital sub-band, DATA-U around the FT8/FT4/RTTY watering holes, USB/LSB in the phone segment, FM at the top of 10m and on 2m/4m. If you click somewhere outside the recognised amateur bands the mode is left as-is. **You can turn the automatic mode change off** in **Settings → §6.1** (*Change mode automatically when tuning from the band plan*) — see the note below.

> **When the automatic mode change gets in the way.** The band plan is where most people
> operate, not where everyone operates, and on a contest weekend it is not where anyone
> operates. RTTY runs well above 14.100; 40m SSB is used around 7.050. In both cases the
> mode you want is not the mode the band plan gives, so every click puts the radio back
> where you did not want it.
>
> **RTTY has no segment of its own in the band plan at all**, so it gets the worst of it:
> 17m RTTY sits squarely inside the FT8/data segment, and a click there answers with
> **DATA-U** and takes you straight out of RTTY.
>
> This is worth more than the annoyance it looks like. **MENU → SET → Connectors → MOD Input**
> names the transmit audio source separately either side of the Data switch — **DATA OFF MOD**
> (SSB, AM and FM; default **MIC, USB**) and **DATA MOD** (the data modes; default **USB**).
> At the factory settings both admit USB audio, but setting DATA OFF MOD to **MIC** only is
> the usual cure for Windows sounds going out on SSB, and with that set a mode change you
> did not ask for quietly cuts your data software out of the transmit path. Receive audio is
> produced in every mode, so you will not notice until you transmit and nothing goes out.
>
> Untick **Change mode automatically when tuning from the band plan** in
> **Settings → §6.1** and IWC leaves the mode entirely to you. Clicking the spectrum and
> clicking a DX spot row then tune only. Picking a named segment — CW, FT8, SSB, RTTY —
> from a VFO’s band dropdown still sets that segment’s mode either way, because that is a
> choice you made rather than a guess from a frequency.

**Mouse wheel to tune** — Scroll the mouse wheel over the spectrum to tune that panel's VFO up or down by one **tuning step**. The step starts at 1 kHz and is remembered per VFO across browser reloads. Four things set it, and they all set the same thing:

- **The Step box** on the spectrum's control bar, beside Bright — anything from 1 Hz to 1 MHz.
- **Right-click on the spectrum** for the same list as a pop-up menu, with the current step ticked. Escape or a click elsewhere closes it, and the arrow keys, Home and End move through it.
- **Click a digit in the frequency display** — the digit you pick becomes the wheel step, so clicking the 100 Hz digit gives you a 100 Hz wheel. This is usually the quickest route, because you are already pointing at the digit you want to work in.
- **The Voice Nudge Step Size** for that VFO, from its dropdown or by voice. The wheel and the voice nudge share one step per VFO, so changing either moves the other.

Every change is announced to screen readers. 1 Hz is offered everywhere, including the voice nudge — 1 kHz is far too coarse for chasing RTTY, and no use at all for zero-beating CW. The feature came from Yaesu Web Control, where Bruce VK2RT [asked for it](https://github.com/mm5agm/Yaesu_Web_Control/discussions/168).

**A 1 Hz step works, but the radio's own display will not show it.** The IC-7300's front panel normally reads seven digits, down to 10 Hz, so a 1 Hz step moves IWC's frequency display and leaves the radio's looking untouched. The radio has taken the command — IWC reads the frequency back from the rig rather than assuming it, so the eighth digit on screen is the VFO's real setting. To see that digit on the radio too, **touch the Hz digits on the radio's screen and hold for one second** to turn on its **1 Hz step Fine Tuning function**; hold them again to turn it back off. On the **original IC-7300** that function is offered in SSB, CW and RTTY only; the **MkII** sets no such restriction.

**Look** — beside Bright. **Sharp** (the default) draws the spectrum the way the audio waterfall does: a thin line with no smoothing and no shading, and a black, blue, yellow, red and white waterfall whose colours cover the same levels as the trace, so a signal's colour matches its height. **Classic** is the smoothed trace with a shaded area under it. **When to use Classic:** Sharp shows each signal crisply, and strong and medium signals stand out far more. Classic smooths the noise and keeps it nearly black, so the very faintest traces stand out a little better there. If you're hunting a weak DX station that could be in the noise, try Classic. Its smoothed trace is also calmer for watching SSB. Set per VFO and remembered by the browser.

**Frequency crosshair** — Move the mouse over the spectrum to see the exact RF frequency at the cursor position displayed above the waterfall.

**Panel height** — the whole spectrum panel can be made taller. There are two ways, and they set the same thing:

- **The Height box** on the control bar, after Step — **50%**, **75%**, **100%**, **150%**, **200%** or **300%**, where 100% is the normal height (280 pixels). This is the one to use if you just want it bigger without fiddling, and it is always on screen however tall the panel has become.
- **The grip along the bottom of the panel** — a full-width strip with a dotted marker in the middle. Drag it down for more, up for less. Anything between 40 and 1000 pixels is allowed, so you are not limited to the six presets — when you drag to a size that is not one of them the Height box shows that size as a percentage, such as **137%**. **Double-click the grip** to go straight back to the default height.
- **At the short end the frequency scale drops out.** Below about 80 pixels there is no room for both the labels and the trace, so the labels go and the trace keeps the space — which is the point of a short panel. The Height box does not go that low; dragging the grip does, and at the 40-pixel floor the whole card is about 135 pixels tall, most of which is the title bar and the control bar above the trace.

  The grip also takes the keyboard. Tab to it (or click it once) and use **up and down arrows** to change the height 10 pixels at a time, **Shift** with them for 50, **Page Up / Page Down** for 100, and **Home** / **End** for the smallest and largest sizes. It works with a finger on a tablet too.

The height is remembered per VFO across browser reloads, and A and B are independent, so you can run a tall VFO A and a short VFO B if that suits how you operate. The split between the trace and the waterfall (below) is kept as a proportion, so both grow together when you make the panel taller. It came over from Yaesu Web Control, where Bruce VK2RT asked for it.

> A very tall panel is more work for your browser to draw, because the waterfall has to be redrawn in full on every frame and there is simply more of it. On a desktop PC you will not notice. On a Raspberry Pi, or any low-powered machine, come down a size or two if the waterfall starts to stutter.

**Resize spectrum vs waterfall** — Hover the horizontal boundary between the spectrum trace (top) and the waterfall (bottom); the cursor becomes a vertical-resize arrow. Drag up to give the spectrum more vertical room — useful when you're hunting weak signals close to the noise floor. Drag down to give the waterfall more history. The ratio is remembered per VFO across browser reloads, so the next time you open IWC the panel is back the way you left it. Two short grey grip-bars at the centre of the boundary mark the handle; they turn cyan while you're dragging.

**Centre / Fixed** — The button beside **Hold** shows which scope mode the radio is in and switches it. In **Centre** mode the frequency you are tuned to stays in the middle of the screen and the band slides past underneath as you tune; in **Fixed** mode the band stays where it is and your marker moves across it, which is the better view for watching a whole segment. The button carries the mode the radio actually reports — change it on the radio's own screen and the button follows — and it stays greyed out reading *Cent/Fix* until the first sweep arrives, because until then IWC does not know which mode you are in.

**Fixed mode turns the button amber.** That is simply how the two modes are told apart at a glance — it is not a warning. IWC draws the display from the window the radio reports in the sweep itself, so in Fixed mode the trace, the frequency scale, the band-plan markers and any DX spots all line up on the band segment the radio is showing, and your VFO marker moves across it as you tune.

**The VFO marker** — a magenta vertical line marks where VFO A is sitting in the window, with the frequency in a boxed label at the top of the trace. In Centre mode it sits in the middle, because that is where the radio puts it; in Fixed mode it travels across the segment as you tune. Magenta is used because everything else on the panel is already spoken for — the trace and the persistent cursor are blue and cyan, the band-plan markers cyan, the DX spots and the Fixed badge amber, the band-edge guard rails red — so the marker stays findable on a busy sweep. If you tune outside the window the radio is showing (easy to do in Fixed mode), the label parks against the nearer edge of the panel with an arrow pointing the way, so you can always see how far off the display you have gone and in which direction.

**IWC asserts a scope mode when it connects**, which is why the radio may go back to Centre when you start the app or reconnect. Whichever mode you last chose *in IWC* — from this button or from the badge on the canvas — is the one it asserts, and that choice is now remembered between sessions. Choosing a mode on the radio's own screen is not remembered, so if you want Fixed to stick, set it from IWC.

**Hold** — Freezes the spectrum and waterfall on the frame that was on screen when you clicked, so you can study a fleeting signal without it scrolling away — or grab a screenshot of a particular moment. Three things show it is frozen: the button turns amber, the status badge changes to a yellow **Hold**, and a small `HOLD` banner appears in the top-left of the canvas. Click **Hold** again to resume live streaming. Hold affects only what is drawn — the radio keeps sweeping, and frequency, mode and meters carry on updating as normal. The state is per panel, so you can freeze one and leave the other running.

**Persistent cursor — bookmark a frequency** — **Shift-click** anywhere on the panel to drop a persistent cyan cursor at that frequency, with the frequency in a small boxed label beside it. It stays put as you tune around with ordinary clicks, so you can mark a station to come back to. To remove it, **Shift-click on or near it** (within about 10 pixels).

#### The Range / Speed / Bright / Step bar

The sliders under the panel header shape the display. Range, Speed and Bright are per-VFO, Refine is one setting for both, and all four are saved **on the server**, not just in your browser, so they follow you to a phone or tablet as well as surviving a reload. The **Step** box at the end of the bar is not a display control — it sets how far the mouse wheel tunes, and it is kept in your browser rather than on the server.

**Range** — the height of the vertical scale, in dB (5–140). This is a gain control for the trace: a *smaller* Range makes peaks taller, a *larger* one flattens everything out. It does **not** move the noise floor. IWC measures the noise floor on every sweep and pins it just above the bottom edge of the panel automatically, so the noise stays where you put it no matter how you set Range, and no matter how far you zoom the span in or out. Wind Range down until weak signals stand clear of the grass, and up again if strong signals are running off the top.

**Speed** — how fast the waterfall scrolls, from **Full** down to **1/128**. Drag it left if signal trails are scrolling past faster than you can read them. The spectrum trace above the waterfall keeps updating live regardless of this setting.

**Bright** — lifts the waterfall's colour mapping by up to 60 dB, bringing weak signals further up the colour scale so they show as blue-green rather than near-black. **Off** (0) is the unmodified mapping. Like Speed, it affects only the waterfall; the spectrum trace above it is untouched. The change applies to new rows as they scroll in — the history already on screen keeps the colours it was drawn with.

**Refine** — how much the radio's scope sweeps are averaged before they are drawn, from **Raw** to **5**. Each sweep the IC-7300 sends is a separate snapshot, about three a second, and the noise floor in it is rough. Averaging a few lets the floor settle into a thin line, so a weak signal stands up out of it instead of hiding in the grass. **Raw** is the sweeps exactly as the radio sends them. Each step up is calmer but slower to follow a signal that comes and goes: at **5** a new signal takes about a second to reach full height. The default, **3**, takes about two-thirds of a second. Tuning does not smear the trace, because the average moves with the dial; a band change, a new span or a big jump starts it again from the next sweep. Refine changes the trace and the waterfall alike, and it is one setting for the radio, not per VFO: there is one scope, so a pseudo-dual watch panel shows the same averaged sweeps. It is saved on the server, so every view and every browser sees the same trace.

On 20 m FT8 with the filters wide open I measured how far the floor jumps from one sweep to the next: about 6 dB raw, under 3 dB at step 3 and under 2 dB at step 5, and the FT8 signals stood about half as high again out of the floor at step 3, and twice as high at step 5.

**Step** — how far one mouse-wheel notch over this panel moves the dial, from 1 Hz to 1 MHz. It is the same number as the right-click menu, the selected digit on the frequency display and that VFO's voice nudge step; see **Mouse wheel to tune** above.

#### The three badges

**Scope mode** (top-left of the canvas) — shows the scope mode the radio is actually in, read from the sweep data itself: **CENT**, **FIX**, **SCROLL-C** or **SCROLL-F**. **CENT** is green and the other three are amber, so you can see at a glance whether the display is following your VFO or holding a fixed segment; the frequency axis is correct either way. **Clicking the badge switches the radio between Centre and Fixed** — it does exactly what the **Centre / Fixed** button in the panel header does, so use whichever is nearer. The button is the one to reach for with a keyboard or a screen reader.

**Scope status** (right-hand end of the panel header) — **Scope off** (no sweeps; the scope is switched off, or the radio isn't up yet), **Connecting…**, **Live** (green — sweeps are arriving), **Hold** (yellow — frozen, see above), **Disconnected**, **Off-screen** (amber — the watch panel described below is pointed at a frequency the single scope cannot currently show; with **X-Watch** off and the VFOs on different bands the watch panel is hidden instead), or **Scope blocked** (red — the radio understood the request for scope data and refused it; the panel prints the reason and what to change, see §14.2).

**DX cluster** (top-right of the canvas) — the cluster connection state: green for *connected*, amber for *connecting*, red for *disconnected*, grey for *off*. See Section 6.5 for cluster setup and troubleshooting.

#### Overlays

**DX cluster spots** — If you have configured a DX cluster server in Settings (see §6.5), incoming spots are overlaid as small yellow callsign labels along the top of the spectrum at each spot's frequency. Clicking on a spot (within a few pixels of its marker) tunes VFO A exactly to that frequency. Spots outside the current span are not drawn; spots older than the configured age (default 15 minutes) are removed automatically.

**How spots are filtered for display** — the spectrum panel shows any spot whose frequency falls inside the currently visible window (VFO A ± half the span). When you change band, VFO A moves and the spectrum recentres, so the visible spots change automatically to match the new band. There is no explicit band filter — just a "is this spot inside the visible window?" check. In practice this means you see only the current band, because amateur bands have large gaps between them. At the widest span (±500 kHz) you'd technically see a wider chunk, but adjacent bands rarely overlap that window.

The cluster feed itself is not band-filtered by IWC — spots arrive for every band the cluster carries. They are all kept client-side; only the ones inside the visible window get drawn. To reduce traffic at the source (for example, to receive only 20 m and 40 m spots), add a line like `set/filter band 20 or band 40` to **Settings → DX Cluster → Post-login commands**. That filter runs on the cluster server and cuts down on spots before they reach IWC.

On crowded bands (the lower end of 20m on a contest weekend, for example) labels are stacked across up to five rows to avoid overlap. If even five rows can't fit everything in a tight cluster of nearby frequencies, **the app drops the spots that don't fit rather than letting labels overlap and become illegible**. The dropped spots are still in the underlying spot list — they just aren't drawn. Zooming the spectrum to a narrower span (e.g. ±100k or ±50k) spreads spots out and reveals the ones that were hidden.

**Decluttering with the watch list** — if cluster traffic is making the spectrum unreadable, open the DX Watch popup (§5.14) and tick **Show only watched callsigns**. Every yellow (non-watched) spot disappears from the spectrum and the DX Spots list, leaving only the red watched-list matches. Toast / beep / voice alerts still fire as normal on watched spots; the toggle only changes what's drawn. Untick to bring all spots back. Setting is remembered per browser.

**Band-plan markers** — small cyan tick marks at the bottom of the spectrum show the standard activity frequencies for the currently visible band: CW, FT8, RTTY, SSB DX window etc. The exact frequencies come from your selected IARU region (§6.1 Band Plan). The markers update automatically as you change band or zoom the spectrum; only segments whose frequency falls inside the visible window are drawn. Where two markers would overlap (e.g. FT8 at 14.074 and RTTY at 14.080 — only 6 kHz apart), the labels stack vertically so both remain readable. They're a quick orientation aid — especially helpful when visiting an unfamiliar band — and they don't interact with anything; nothing happens if you click them.

**Band-edge guard rails** — dashed red vertical lines drawn at the lower and upper edges of every amateur band that falls inside the visible window. They make it immediately obvious when you've tuned outside the amateur allocation (e.g. clicking 14.396 MHz on the spectrum lands you above the 20m upper edge at 14.350 — the red line is right there, telling you why no DX cluster spots are appearing and why the mode hasn't auto-changed). The edges use the worldwide amateur envelopes (the broadest limits across all regions), so a Region 1 operator may see a guard rail slightly beyond their own legal limit on a few bands — never the other way round.

#### Two panels — the pseudo-dual receiver

By default IWC shows **one** spectrum panel, for VFO A. The IC-7300 has a single receiver and a single scope, so that is the honest picture.

Switching on **Enable pseudo-dual receiver** in **Settings → Spectrum Display** adds a second panel for VFO B — a *watch* panel — by time-sharing the one scope between them. On the **same band** both panels update live and your audio is never interrupted, because the single sweep covers both frequencies. Watching a **different** band is only possible by briefly borrowing the receiver: that is *cross-band watch*. With it on, IWC retunes for a moment every few seconds and your listening audio dips for about 0.4 s per peek. It is set with the **X-Watch** key beside the **Listening** badge, on whichever panel you are hearing, and with **X-WATCH** on the Radio panel ([§5.20](#520-radio-panel)); it is not in Settings. Click **X-Watch** to switch it on or off in one go, for instance when a QSO starts: the peek stops within about a second. The arrow beside it lists **Peek every 5 s** to **Peek every 60 s** (default 15 s); larger means fewer audio dips but a staler watch trace, and picking one also switches it on. The key reads **X-Watch 15 s** when on and **X-Watch Off** when off. With cross-band watch off and the VFOs on different bands, the watch panel could only say it was out of range, so it is hidden and the panel you are hearing shows alone; it comes back when you switch X-Watch on or put both VFOs on one band, and your Single/Dual choice is kept. Same-band watch carries on whatever X-Watch says, because it never retunes. The peek only runs while a browser is actually showing the watch panel, on the Classic page, the Radio panel ([§5.20](#520-radio-panel)) or its spectrum window: show only your own VFO's panel, switch the Radio panel to another view, minimise the page, or switch the scope off, and the retuning stops until the watch panel is back on screen. Commands you send during a peek — a voice **Band up**, a click on the spectrum, a memory recall — are held for the fraction of a second the receiver is borrowed and then applied to your own VFO, never to the one being watched.

![Both spectrum panels side by side — VFO A listening, VFO B as the silent watch panel, each with its own tuning step: 1 Hz on A, 1 kHz on B](pictures/Spectrum_Scope_Both.png)

**Listen / Listening** — with two panels up, the one you are hearing carries a green **Listening** badge and the other carries a **Listen** button. Click **Listen** to move the radio's audio to that VFO; the badge and button swap over. The badge follows the radio, so switching VFOs on the front panel moves it too.

**Layout toggles** — two small button groups appear above the panels (only when both are showing):

- **Stacked** / **Side by side** — panels one above the other, or splitting the width between them.
- **VFO A** / **VFO B** / **Both** — show just one panel, or both.

Both choices are remembered in your browser.

**The watch panel's span buttons** — because there is only one scope with one span, VFO B can never show a *wider* view than VFO A. **Settings → Spectrum Display → Watch panel (VFO B) span buttons** decides what B's buttons do:

- **Zoom in independently** (default) — B's buttons crop its own view tighter in software, leaving VFO A and the radio alone.
- **Share one span** — B's buttons drive the one physical span exactly as A's do, and both panels' buttons light up together.
- **Hide** — B has no span buttons at all; only VFO A controls the shared span.

---

### 5.5 VFO Panels

There are two VFO panels side by side:

- **VFO A** (blue border) — the operating VFO.
- **VFO B** (green border) — the second VFO. The IC-7300 has **one physical receiver**, so VFO B is a frequency / mode slot through which that single receiver is steered; it is not a second, independently-listening receiver.

**Greying behaviour.** Because there is only one receiver, only the VFO the radio is currently operating on can be edited:

- **Normal mode** (split off): the **active** VFO panel is fully usable; the **inactive** VFO's card body is greyed. Mode, IF Width, Notch, and the rest still display their stored values for reference, but cannot be edited — those values only take effect when you make that VFO active via the **A↔B** button. The card header stays normal colour.
- **Split mode**: the **receive** VFO is fully usable; the **transmit** VFO's card body is greyed — opposite of normal mode for which panel is inactive. The TX panel's **frequency field is still editable** so you can set the TX frequency from IWC without un-splitting first — click a digit and scroll the mouse wheel, or use the keyboard icon next to MHz to type one in. Everything else in that card body stays read-only. The card header stays normal, so the TX button and SPLIT badge on the transmit panel remain full-colour and clearly active.

**S-meter location — not in the VFO panels.** The S-meter and its 30-second history strip live in the **top meter row** (just below the toolbar), not inside the VFO A / VFO B panels. There is a single S-meter, since the IC-7300 has one physical receiver.

**Antenna selector.** The IC-7300 has a single antenna connector, so no antenna selector is shown.

Both panels have identical controls — changing a control on the active (fully usable) panel writes to the radio immediately; changing a control on the inactive panel's greyed body does nothing (apart from the TX frequency in split, as noted).

**VFO-B toggle** — the **VFO-B** button in the toolbar shows or hides the VFO B panel. The last state is remembered across sessions.

**A↔B Swap** — the **A↔B** button in the toolbar swaps the frequencies and modes between VFO A and VFO B in one click.

**B→A Copy** — the **B→A** button copies VFO B's frequency and mode into VFO A. **VFO B is left unchanged.** This is the right control to use when you want to transmit on VFO B's settings without enabling split — after the copy, VFO A holds the same frequency and mode as VFO B and the radio transmits normally on VFO A. Different from swap (which exchanges both VFOs), and different from split (which leaves the VFOs alone but uses VFO B as the TX frequency only while in RX/TX mode).

**A→B Copy** — the **A→B** button is the mirror operation: copies VFO A's frequency and mode into VFO B with VFO A left unchanged. Useful for seeding VFO B from your current operating frequency before nudging one of the two (e.g. to set up split manually).

**Split** — enables split operation: VFO A is the receive frequency, VFO B is the transmit frequency. The button turns red and shows **Split ON** when active. Pressing it again turns split off. **No frequencies are changed** — whatever VFO B is currently set to becomes the TX frequency. Use this button whenever you want to transmit on a different frequency from your receive frequency, including cross-band split (e.g. listening on 20m, transmitting on 6m) or any arbitrary TX offset.

**+5k (Quick Split)** — a DX pile-up convenience button. It always sets VFO B to **VFO A + 5 kHz** and enables split in one click. Use this when a DX station says "listening 5 up". It is not a general-purpose split button — it will overwrite whatever VFO B was set to. For any split scenario other than +5 kHz, set VFO B to the desired TX frequency first and then press **Split**.

> **Example — cross-band split (6m TX, 20m RX):**
> 1. Tune VFO A to your 20m listening frequency
> 2. Tune VFO B to your 6m transmit frequency
> 3. Press **Split** — you are now receiving on 20m and transmitting on 6m
> 4. Do **not** press +5k, as that would move VFO B back to 20m + 5 kHz

---

### 5.6 Frequency Display and Tuning

The frequency display shows the current VFO frequency in MHz to 1 Hz resolution (e.g., **14.074.000**).

**Digit tuning with the mouse wheel:**

1. Click on any digit in the frequency display. The selected digit is highlighted.
2. Roll the mouse wheel up to increase that digit, or down to decrease it.
3. Carry-over is automatic — for example, scrolling 9 → 0 on the kHz digit also increments the 10 kHz digit.
4. The new frequency is sent to the radio approximately 200 ms after you stop scrolling.
5. Click anywhere outside the frequency display to deselect.

**Clicking a digit also sets the spectrum wheel step.** Whichever digit you select becomes the step the mouse wheel uses over that VFO's spectrum panel — click the 10 Hz digit and the spectrum tunes in 10 Hz. The step is latched when you click, so it survives deselecting. See [§5.4](#54-spectrum-display) for the other three ways to set it.

**On a tablet or phone**, tap a digit to select it, then use the **▲** and **▼** buttons that appear below the display to adjust it.

---

**On-screen frequency keyboard:**

A numeric entry button (**⑁**) appears to the right of the **MHz** label on each VFO panel. Click or tap it to open a floating on-screen number pad for typing in a frequency directly.

The keyboard pre-fills with the current VFO frequency when it opens. The display shows the frequency as **XX.YYYYYY MHz** with the current digit position highlighted in blue.

You can enter digits by clicking the on-screen buttons **or by typing on your physical keyboard** — whichever is more convenient.

| Key | Action |
|-----|--------|
| **0–9** | Enter a digit at the cursor position and advance the cursor one place to the right |
| **◀ / ▶** | Move the cursor left or right without changing any digit |
| **⌫** | Zero the digit at the cursor and move the cursor left |
| **CLR** | Reset all digits to zero |
| **↵ Enter** | Validate and send the frequency to the radio, then close the keyboard |
| **✕** (title bar) | Close the keyboard without changing the frequency |
| **Esc** | Close the keyboard without changing the frequency |

The same actions are available from the physical keyboard: digit keys type digits; **← →** move the cursor; **Backspace** zeros the current digit; **Delete** clears all digits; **Enter** sends the frequency; **Esc** closes the keyboard.

If you enter a frequency outside the radio's range (0.030–75.000 MHz) an error message appears and the frequency is not sent.

**Moving and resizing the keyboard:** Drag the title bar to move the keyboard anywhere on screen (touch drag is also supported on tablets). Drag the bottom-right corner to resize it. The position and size are saved automatically and restored the next time you open the keyboard.

All keys have accessible labels for screen readers.

---

### 5.7 Receiver Controls

Each VFO panel has a row of dropdowns for the main receiver settings. All are two-way — if you change a setting on the radio's front panel, the dropdown updates automatically.

**Mode** — Select the operating mode. The IC-7300 modes are:
LSB, USB, CW-U, CW-L, FM, AM, RTTY-L, RTTY-U, DATA-L, DATA-U, DATA-FM

(DATA-L / DATA-U are the radio's data-mode variants of LSB / USB, used for FT8, FT4, PSK and similar via USB audio.)

**Antenna** — The IC-7300 has a single antenna connector, so there is no antenna selector to show. On radios with more than one antenna jack the selector would appear here.

**Control column** (the grid of controls to the right). Each is a set of segmented buttons or a slider, and all are two-way — they update when you change the corresponding setting on the radio:

| Control | Options |
|---------|---------|
| AGC | FAST, MID, SLOW |
| Preamp | OFF, P.AMP1, P.AMP2 |
| ATT | OFF, 20 dB |
| NR | OFF, ON |
| NR Lvl | Slider 0–15 (noise-reduction depth; matches the radio's own scale) |
| NB | OFF, ON |
| NB Level | Slider 0–100% (noise-blanker depth) |
| Notch | OFF, AN (auto notch), MN (manual notch) |
| MN Width | WIDE, MID, NAR — width of the manual notch (relevant when Notch is set to MN) |
| Notch Pos | Slider 0–255 — manual-notch position (0 = low, 128 = centre, 255 = high; relevant when Notch is set to MN) |
| RF Gain | Slider 0–255. At 255 (maximum) sensitivity is highest; reducing RF Gain helps when a strong nearby signal is overloading the front end. |
| Squelch | Slider 0–255. Only shown when the VFO is in FM mode. 0 = squelch fully open (hear everything); higher values cut off weaker signals. |

All of these settings are read from the radio when the app connects.

The IF filter controls (**IF Shape**, the **FIL1 / FIL2 / FIL3** slot selector, and **IF Width**) also sit in this control grid — they are described in [§5.8](#58-if-width-if-shape-filter-slot-and-af-gain).

**Twin PBT** — The first of the two buttons at the end of the VFO panel's button row opens the **Twin PBT** (Digital Passband Tuning) dialog. This is the radio's `TWIN PBT CLR` pair of knobs, brought out as two sliders.

PBT works on the **IF** passband, not the audio, and it is the strongest interference tool the radio has. Each slider shifts one edge of the passband — **PBT1** the inner, **PBT2** the outer — and the label beside it reads **Centre** at no shift, or a signed offset either side.

Two ways to use it, both worth knowing:

- **Shift the two sliders in *opposite* directions** and the passbands overlap less, so the filter narrows. This is how you squeeze an interfering signal out of one side without retuning.
- **Set both sliders to the *same* value** and the passband keeps its width but moves bodily. That is an **IF Shift**, and it is how you slide a whole crowded passband off an adjacent carrier.

**Clear PBT** returns both to centre — the same as holding the radio's `TWIN PBT CLR` knob for a second.

Things the radio does that the dialog cannot show you:

- **PBT applies to SSB, CW, RTTY and AM only.** FM has no adjustable IF passband, so the sliders will do nothing there.
- **The radio memorises PBT per band**, so a setting you leave on 40 m is still there when you come back to it.
- **Changing IF Width resets both PBT shifts to centre.** That is the radio's behaviour, not the app's. If the dialog happens to be open when you change the width, close and reopen it to see the reset — it reads the radio when it opens.
- On the radio's own display, a dot **·** appears on the passband indicator whenever PBT is shifting the width.
- **The spectrum's passband shading follows PBT** on the Radio panel, the pop-out spectrum and the RTTY Contest page, for the selected VFO. Turn both knobs the same way and the shading slides; turn them opposite ways and it narrows. It follows the radio's own knobs too, within a couple of seconds. Each knob can move its edge by up to half the filter width, in the radio's own steps, so on a 250 Hz CW filter a small turn may not move it at all.

The sliders are read from the radio when you open the dialog, and again whenever you come back to it - click on the dialog, or switch back to the browser window - rather than polled continuously. So a change made at the radio's knobs shows up as soon as you return to the dialog.

**In a window of its own.** The **↗** button in the dialog's title bar opens Twin PBT in a separate window, which can go on a second monitor ([§5.18](#518-pop-out-windows)). Each VFO button has its own window, though on the single-receiver IC-7300 both move the same passband. **Reattach** puts it back in the main page.

**RX Tone** — The second button opens the **RX Tone Control** dialog. This is the radio's own *SET > Tone Control > RX* menu group, brought out where you can reach it: the audio filter edges plus the bass and treble shelves. It shapes the **receive audio only** — it does not touch the IF filter, and it has no effect on what you transmit.

Everything in the dialog belongs to the VFO's **current mode**. The radio stores these settings per mode, not per VFO, so the values you see are whatever that mode is set to, and changing them changes them for that mode everywhere. Switch mode with the dialog open and it re-reads for the new mode.

| Control | Range | Notes |
|---------|-------|-------|
| HPF | Through, 100 Hz – 2000 Hz | High-pass: cuts the **low** edge of the receive audio. "Through" = no cut. |
| LPF | 500 Hz – 2400 Hz, Through | Low-pass: cuts the **high** edge. "Through" = no cut. |
| Bass | −5 to +5 | Low-frequency shelf, 0 = flat. |
| Treble | −5 to +5 | High-frequency shelf, 0 = flat. |

**Widest** sets both filter edges to Through. **Flat** returns Bass and Treble to 0.

> **Changing HPF or LPF resets Bass and Treble to 0.** That is the radio's own behaviour, not the app's — it treats the filter edges and the shelves as alternative ways of shaping the same audio. The dialog re-reads and shows the new zeros, so set the filter edges first and the shelves afterwards.

Not every mode has every control, and the dialog greys out what does not apply, with a line of text saying so:

- **SSB, AM, FM** — all four controls.
- **CW and RTTY** — HPF and LPF only. The radio has no Bass or Treble for these modes.
- **DATA modes (DATA-U / DATA-L)** — none of them. The radio disables RX Tone Control entirely in the data modes, so that the audio reaching WSJT-X and friends is unshaped.

A common use: on a crowded SSB band, set HPF to 300 Hz and LPF to 2400 Hz to tighten the audio around speech, then lift Treble a little for intelligibility. On AM, open both edges to Through and the audio widens out again.

---

### 5.8 IF Width, IF Shape, Filter Slot, and AF Gain

The IC-7300 gives each mode three selectable IF filter presets — **FIL1**, **FIL2**, **FIL3** — and for each one you choose a **passband width** and a filter **shape**. IWC exposes all three of these directly on the VFO panel, so you can set the filter you want without stepping through the radio's own FIL popup. Every control here is two-way: change it on the radio and the app updates, and vice versa.

**IF Width** — Sets the IF passband width for the currently selected filter slot.

The dropdown is **mode-aware** — it is rebuilt whenever you change mode and shows the actual widths (in Hz / kHz) the IC-7300 supports for that mode:

- **SSB and CW** (LSB, USB, CW-U/-L, and the DATA variants) — 50 Hz to 500 Hz in 50 Hz steps, then 600 Hz up to **3.6 kHz** in 100 Hz steps.
- **RTTY** — 50 Hz to 500 Hz in 50 Hz steps, then 600 Hz up to **2.7 kHz** in 100 Hz steps.
- **AM** — 200 Hz up to **10 kHz** in 200 Hz steps.
- **FM** — the IF Width row is hidden. FM has no adjustable IF width on the IC-7300.

The current width is read back from the radio, so the dropdown always reflects the width the radio is actually on. Pick a value and it is sent immediately. If you pick a width the radio can't land on exactly it snaps to the nearest supported step, and the dropdown updates to show what the radio settled on.

> Changing the width **resets Twin PBT to centre** — the radio does this itself. Set the width first, then the PBT shifts, or you will lose them. See Twin PBT in [§5.7](#57-receiver-controls).

**Filter slot (FIL1 / FIL2 / FIL3)** — Selects which of the mode's three filter presets is active. Each slot remembers its own width and shape, so you can set, for example, FIL1 wide for rag-chewing, FIL2 medium, and FIL3 narrow for digging a weak signal out of QRM — then switch between them with a single click. Selecting a slot switches the radio to it, and the IF Width dropdown above updates to show that slot's stored width.

**IF Shape (SHARP / SOFT)** — Sets the filter shape for the current slot. **SHARP** gives steeper skirts for maximum adjacent-signal rejection; **SOFT** gives gentler skirts that many operators find easier on the ear for SSB and AM listening.

**AF Gain** — Sets the audio output level (0–255). Drag the slider and release to send the new value to the radio. It sits on the frequency row of each VFO panel.

---

### 5.9 Band and Segment Selection

**Band buttons** — Click a band button (160m, 80m, 40m, etc.) to switch the VFO to that band. The radio tunes to the last-used frequency on that band. You can also navigate between band buttons with the keyboard: **Tab** moves focus into the band group, then the **left/right arrow keys** move between bands and activate the selected one immediately.

Available bands depend on your band plan setting:

| Band Plan | Bands |
|-----------|-------|
| IARU Region 1 (Europe, Africa, Middle East) | 160m, 80m, 60m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m, **4m** |
| IARU Region 2 (Americas) | 160m, 80m, 60m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m |
| IARU Region 3 (Asia-Pacific) | 160m, 80m, 60m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m |
| Japan (JARL) | 160m, 80m, 40m, 30m, 20m, 17m, 15m, 12m, 10m, 6m |

Region 1 is the only plan that includes the 4m (70 MHz) band. Japan has no 60m secondary allocation.

**Out of band — the red band button.** The band buttons use the band plan you selected, not a generic worldwide table. If you tune outside every allocation in your own region, no band button lights up normally; instead the button for the band you were **nearest to** turns **red** with bold black text. If voice announcements are on, the band is spoken as **"out of band"**.

This matters most in Region 1, where several allocations are narrower than the worldwide envelope: 80m ends at 3.800 (not 4.000), 40m ends at 7.200 (not 7.300), and 160m starts at 1.810 (not 1.800). Tuning to 3.900 MHz as a Region 1 operator is out of band, and IWC now says so.

The red marker answers "which band were you aiming at" — it is **not** a licence check and it is not permission to transmit. Your own licence conditions are narrower than the IARU allocation in many countries. Check your licence, not this button.

If your national allocation differs from the IARU default, you can edit the band edges yourself without waiting for an IWC release — see [Updating the band plan without an IWC release](#updating-the-band-plan-without-an-iwc-release) in section 6.3.

**Segment dropdown** — After selecting a band, a dropdown appears above the frequency display showing common operating segments for that band. Select a segment to jump directly to its standard frequency and set the appropriate mode:

| Segment | Example (20m) | Mode set |
|---------|--------------|---------|
| CW | 14.025 MHz | CW-U |
| FT8 | 14.074 MHz | DATA-U |
| SSB | 14.150 MHz | USB |
| RTTY | 14.080 MHz | RTTY-U |

On **2 m** and **70 cm** the segments are CW, FT8, SSB and FM, at your region's calling frequencies: in Region 1 SSB 144.300 / 432.200 and FM 145.500 / 433.500, in Region 2 SSB 144.200 / 432.100 and FM 146.520 / 446.000, in Region 3 (VK as the reference) SSB 144.100 / 432.100 and FM 146.500 / 439.000. Japan has CW and FM (145.00 / 433.00) only for now. If your country uses other spots, edit `bandplan.default.json` in the install folder. *(New in v1.7.0-pre18.)*

The last segment you used on each band is remembered, so when you return to a band the dropdown re-selects your previous segment.

**Auto-sync to current frequency** — the Segment dropdown also follows your actual tuning. When you change frequency by any means (clicking the spectrum, turning the radio's front-panel knob, typing on the on-screen frequency keyboard), the dropdown updates to show the segment that contains your new frequency. If you tune into a gap between segments (e.g. 14.150 — between FT8 at 14.074 and SSB at 14.225 on 20m), the dropdown shows the closest segment at or below your frequency. This keeps the dropdown's display honest — it always tells you where you actually are, not where you last clicked.

**Out of band — OOB.** Segments describe activity centres and have no upper edge of their own, so they stop at the band edge. Tune outside your region's allocation and the dropdown goes **red and reads OOB**, matching the red band button. It is disabled while it says OOB — there is no segment to select, and choosing one cannot retune the radio. Tune back into the band and it returns to the correct segment for wherever you now are.

This is different from **`--`**, which means the band you are on has no segments defined in the band plan (4m outside Region 1, for example). `--` says "no plan for this band"; **OOB** says "you are outside the band".

**Per-band frequency and mode memory** — When you switch away from a band the app saves the frequency and mode you were last using on that band. When you return to the band it takes you back to that spot instead of a fixed default. Settings are saved per-VFO (VFO A and VFO B are independent) and persist between sessions.

**60m — Region 1 and Region 3:** Shows FT8 (5.357 MHz) and USB (5.362 MHz) segments, covering the WRC-15 secondary allocation (5351.5–5366.5 kHz). Access to 60m varies by country within these regions.

**60m — Region 2 (Americas):** Shows the five FCC-designated channels (5.331, 5.347, 5.357, 5.372, 5.404 MHz).

**60m — Japan:** No 60m secondary allocation; the 60m band does not appear for the Japan plan.

---

### 5.10 Transmit Controls

**TX button** — Appears on whichever VFO is currently the transmit VFO. Click to start transmitting; click again to return to receive. The button turns red and the label changes to **TX** while transmitting.

**Radio POWER button** — Turns the radio on or off. The button shows green (on) or red (off).

**Connect button** — Manually connects or disconnects the CAT serial link to the radio. The button reflects the actual serial port state when the page loads:

- **Connected** (green) — the serial port is open and the radio is communicating
- **Disconnected** (red) — the serial port is closed or the radio is not responding

The button updates automatically — if the radio is powered off or stops responding, it switches to red/Disconnected within a few seconds without any action needed.

Click the button to toggle the connection. While connecting, it briefly shows "Connecting…". On reconnect the app re-reads all radio settings so the controls reflect the current radio state. Useful if the radio was powered on after the app started, or after a USB cable was unplugged and re-plugged.

**ATU and Tune buttons** — Control the IC-7300's internal automatic antenna tuner (CI-V `1C 01`).

- **ATU** toggles the tuner between **ATU On** (green) and **ATU Off** (grey). On = the tuner network is engaged in the signal path; Off = bypassed.
- **Tune** starts the radio's auto-tune cycle. The ATU button turns red and shows **Tuning…** while the radio searches for a low-SWR match — typically 2-7 seconds — and the Tune button becomes **Stop**. Press **Stop** (or the red ATU button) to end the cycle early; the app then re-reads the tuner from the radio, so whatever state the interrupted cycle left behind is what you see. When the cycle finishes on its own the buttons go back to **ATU On** and **Tune**.
- **Long press the ATU button (≥500 ms)** does the same as the Tune button. This is how the radio's own front-panel TUNER key works, so it is kept for anyone used to it — but it is no longer the only way in. A long press cannot be announced by a screen reader or performed by voice, and for a while the Tune function was advertised in a tooltip alone.

Both are also on voice control: "tuner on", "tuner off", and "tune antenna" to start or stop a cycle — see [§17](#17-voice-control).

The IC-7300 has a single tuner state (there is no separate per-VFO ATU setting), so the buttons reflect the same state whichever VFO is active.

**Mon button** — Toggles the TX monitor (sidetone) on and off. The button is amber when the monitor is active and grey when off. Click to toggle.

**Mon level slider** — Sets the TX monitor volume (0–100). Controls how much of the transmitted audio you hear in the headphones during TX. Drag and release to apply. Both the on/off state and the level are read from the radio when the app connects.

**TX timeout warning** — If the radio has been transmitting continuously for longer than a configurable threshold (default **120 seconds**), a red banner appears across the top of the page reading *"TX has been ON for more than N seconds — check your microphone, keyer or VOX!"* and a tone beeps every three seconds until the warning is cleared. The warning triggers regardless of how TX was started (app button, hardware PTT, VOX, CAT) and automatically clears the moment the radio returns to receive.

Click **Dismiss** on the banner to silence it without stopping TX (useful for a long deliberate transmission). Click **Change timeout…** to set a different threshold (5–3600 seconds); the new value is remembered between sessions for that browser. The warning exists as a safety net against open mics, stuck PTTs and VOX false-triggers — it doesn't stop the transmission itself.

**VOX button** — Opens the **VOX Settings** panel. The button shows **VOX: On** (green) or **VOX: Off** (grey) based on the current VOX state.

**CW button** — Opens the **CW Keyer** panel. See Section 5.12.

**CW Read** and **CW Send buttons** — sit beside it: the reader that decodes what you hear ([§18](#18-cw-reader)) and the box that keys what you type ([§19](#19-cw-send)).

**FM Rep button** — Opens the **FM Repeater** panel. See Section 5.13.

All of these panels can be open at the same time and can be dragged anywhere on screen by their title bar.

![VOX, CW Keyer and FM Repeater panels open simultaneously](pictures/Screen%20popups.png)

**MIC Gain** — Drag the slider to set the microphone gain (0–100). The value is sent to the radio as you release.

**PROC** — Speech processor toggle. Shows **Proc On** (green) or **Proc Off** (grey).

**PROC Level** — Speech processor level slider (0–100).

---

### 5.11 VOX Panel

Click the **VOX** button to open the VOX pop-up panel.

| Control | Description |
|---------|-------------|
| VOX toggle | Enables or disables VOX. Shows **VOX: On** (green) or **VOX: Off** (grey) |
| Gain | VOX sensitivity (0–100). Higher values trigger TX more easily |
| Delay | VOX hang time (0–2500 ms). Time TX stays active after audio stops |
| Anti-VOX | Anti-VOX level (0–100). Suppresses the receiver audio from triggering VOX |

![VOX panel showing Gain, Delay and Anti-VOX sliders](pictures/Vox-Control.png)

Close the panel by clicking the **×** button in its title bar. Drag the title bar to reposition the panel anywhere on screen. Its position is remembered between sessions.

---

### 5.12 CW Keyer Panel

Click the **CW** button to open the CW Keyer pop-up panel.

> **Note:** the CW Keyer panel is wired to the IC-7300's CI-V keyer — memory send, speed, pitch, break-in and break-in delay all map to real CI-V commands. It is, however, **untested on air**: I don't operate CW, so this is the one panel in IWC that has never been exercised by someone who would notice it misbehaving. Feedback from CW operators is especially welcome.

| Control | Description |
|---------|-------------|
| Speed | Keyer speed in WPM (6–48) |
| *(no ZIN here)* | The IC-7300 has no CI-V command to zero-beat a signal for you — that is a Yaesu feature, and earlier versions of this manual described it here in error. IWC works the correction out itself instead, from the tone the CW reader is hearing, and offers it as the **ZIN** button in the CW Reader panel (see [§18.8](#188-zin---zero-in-on-the-signal)). |
| Break-in | **Off** (keyer only), **Semi** (semi break-in), or **Full** (QSK full break-in) |
| Delay | Semi break-in delay (0–2500 ms) — only relevant in Semi mode |
| Pitch | CW sidetone pitch frequency (300–1050 Hz in 10 Hz steps). Also sets the CW receive offset so the radio zero-beats at this tone. Read from the radio on connect. |
| M1–M5 buttons | Sends the corresponding stored CW memory message |
| Stop | Halts a message part way through (CI-V `17 FF`) |

To send text you type rather than a stored message, use the **CW Send** panel ([§19](#19-cw-send)). Its **Speed** slider is the same setting as this one, and the M1–M5 buttons are unavailable while it is keying a line.

**CW memory messages** are configured on the **Settings** page (see Section 6.4). Each message can be up to 24 characters. Use `{CALL}` as a placeholder — it is sent literally (the radio does not expand it; configure your callsign in the message text directly for CW use).

![CW Keyer panel with Speed, Break-in, Delay, Pitch and M1–M5 memory buttons](pictures/CW-Keyer.png)

Close the panel by clicking the **×** button in its title bar. Drag the title bar to reposition the panel anywhere on screen. Its position is remembered between sessions.

---

### 5.13 FM Repeater Panel

Click the **FM Rep** button to open the FM Repeater pop-up panel. These settings apply when using FM mode.

| Control | Description |
|---------|-------------|
| Shift | **None**, **Positive** (+), **Negative** (−), or **Split** |
| Offset | Repeater offset in kHz. Common values: 600 kHz (2m), 1600 kHz (70cm) |
| CTCSS Mode | **Off**, **Encoder**, **Decoder**, or **Encoder + Decoder** |
| CTCSS Tone | Select the required CTCSS sub-tone from the standard set (67.0 Hz – 254.1 Hz) |
| Apply button | Sends all FM repeater settings to the radio in one operation |

![FM Repeater panel showing Shift, Offset, CTCSS Mode and CTCSS Tone controls](pictures/FM-Repeater.png)

Close the panel by clicking the **×** button in its title bar. Drag the title bar to reposition the panel anywhere on screen. Its position is remembered between sessions.

---

### 5.14 DX Watch Panel

Click the **DX Watch** button on the toolbar to open the watched-callsign panel. This is where you tell the app which callsigns or callsign prefixes you want to be alerted on when they show up in the DX cluster feed.

Use it for chasing a particular DXpedition (`P29VR`), staying on top of a contest call (`G4ABC/P`), or watching a whole prefix run (`VK*` for any Australian station).

![DX Watch panel — add and remove callsigns or prefixes to alert on](pictures/DX-Watch.png)

**Adding a watched call:**

1. Type the callsign or prefix in the input field (e.g. `G4ABC` or `VK*`).
2. Click **Add** or press Enter.
3. The entry appears in the list below.

**Removing a watched call:**

Click the red **×** to the right of any entry. The entry is removed immediately and the change is persisted.

**Wildcard matching:**

- Plain callsign — exact match, case-insensitive (`G4ABC` matches only `G4ABC`)
- Trailing `*` — prefix match (`G4*` matches `G4ABC`, `G4XYZ`, `G4ABC/P`, etc.)

**Show only watched callsigns.** Below the input field is a toggle labelled **Show only watched callsigns**. When ticked, the spectrum overlay and the DX Spots list (§5.17) hide every spot that doesn't match an entry in your watch list — useful on a busy band where dozens of yellow labels make the spectrum hard to read. The watched spots remain visible (still drawn in red on the spectrum), and toast/beep alerts still fire as normal. Untick to bring all spots back. The setting is remembered per browser.

**What happens when a watched call is spotted:**

- A small red **alert toast** appears with the callsign, frequency, spotter and any comment from the spot. The toast fades after about 8 seconds. **Click the toast to QSY VFO A directly to that frequency.**
- A short two-tone **beep** plays (only after you've interacted with the page — browsers block audio until the user has clicked something on the page first).
- On the spectrum panel, the watched callsign is drawn in **bright red** instead of the usual yellow, so you can see it at a glance.

![DX Alert toast — shown when a watched callsign appears in the cluster feed](pictures/DX-Alert-PopUp.png)

**Moving the alert toast.** The toast appears in the bottom-right of the page by default, but you can **drag it anywhere on screen** by pressing and holding on it and moving the mouse. The new position is remembered between sessions, so the next alert appears in the same place. (Click without dragging still QSYs as normal — the app distinguishes the two by checking whether the pointer actually moved by more than a few pixels.)

The list of watched calls is saved across app restarts in your user settings file. You don't need to re-enter it after a reboot. Close the watch panel with the **×** button in its title bar; drag the title bar to reposition the panel anywhere on screen — the position is remembered between sessions.

---

### 5.15 Memory Panel

The **Mem** button in the toolbar (bold black text) opens a floating memory panel showing all your saved memory channels as clickable tiles. Each tile shows the label, frequency, and mode. **Click a tile to QSY VFO A to that frequency** — and any of the memory's saved advanced settings (mode, AGC, NB, NR, power, IF Width) are sent to the radio at the same time. Fields that aren't set in the memory are left as-is on the radio.

*On the IC-7100, IWC can read the radio's own memory channels (495 channels in 5 banks, though not its scan edges or call channels) but can't write them yet ([§15.9](#159-i-have-an-ic-7100-what-works-and-what-should-i-avoid)).*

![Floating memory panel with the Banks dropdown open — tile grid on the left, banks list on the right, plus the four Load-from-Rig / Save-to-Rig action buttons across the top](pictures/Memories_Floating_Panel.png)

The panel is non-modal — it stays open while you use the rest of the app. Drag the title bar to reposition it anywhere on screen. Its position is remembered between sessions. Press **Esc** to close it.

**The toolbar at the top of the floating panel** carries the four rig-transfer actions and the Banks dropdown:

![Floating memory panel toolbar — Load from Rig (Replace all / Add new), Save to Rig (Replace all / Add new), and Banks dropdown](pictures/Memories_Banks_Bar.png)

**Right-click any tile** to get a context menu with **Recall**, **Rename**, **Change Mode** and **Delete** — quick edits without having to open the full editor:

![Right-click context menu on a memory tile showing Recall, Rename, Change Mode and Delete options](pictures/Memories_Tile_Closeup.png)

**Save to Mem button** — A **Save to Mem** button appears below the S-meter on both the VFO A and VFO B panels. Click it to save the current VFO frequency, mode and all advanced settings as a new memory. A label input box appears — type a name (up to 12 characters) and press Enter or click Save. The new memory appears immediately in the floating panel.

![The Save to Mem button on a VFO panel, sitting next to the Segment dropdown](pictures/Memories_Save_To_Mem_Button.png)

**Banks dropdown** — a **Banks** dropdown sits in the floating panel's toolbar alongside the Save to Rig buttons. The first entry is always **📥 IWC Starter Bank (built-in)** — the bundled set of common watering-hole memories shipped with the app (§8.5). Below that, any banks you've saved yourself appear (§8.4). Select any entry to switch — the memory list is replaced with that bank's contents and the tiles refresh automatically. The dropdown resets to its placeholder after loading.

For full memory management — editing labels and frequencies, reordering, importing from and exporting to the radio, and memory banks — see Section 8.

---

### 5.16 Voice Announcements

> **Where's the on/off toggle?** It is **not** on the Settings page. The master switch for voice announcements lives in the **Voice** dialog — click the **Voice** button in the main-page toolbar (in the same row as **DX Watch** and **DX Spots**) and untick **Enable voice announcements** to turn them off (or tick to turn them on). The dialog also has the voice picker, rate, volume, per-category toggles and a Test button.
>
> Not the same as **Voice Control** (§17): voice *announcements* are the app **speaking to you** (band changes, mode changes, DX alerts), while voice *control* is **you speaking to the app** (press-and-hold mic button to issue commands). They are independent features with separate on/off switches.

Voice announcements make the app speak when key things change — useful for partially sighted operators, or for anyone who wants to be told what the radio is doing without having to look at the screen.

The feature uses your browser's built-in text-to-speech engine (Web Speech API), so any SAPI 5 voices already installed on Windows are available in the Voice picker.

> **If you use a screen reader (NVDA, JAWS, etc.) leave this OFF.** The app already announces important events via standard `aria-live` regions which your screen reader picks up — turning on the Voice panel as well would give you double announcements.

**Controls in the panel:**

| Control | Description |
|---------|-------------|
| Enable voice announcements | Master on/off. When off, nothing is spoken |
| Voice | Pick which TTS voice to use — populated from your OS |
| Rate | Speech rate, 0.5×–2.0× normal speed |
| Volume | Speech volume, 0–100% |
| Test voice | Speak a sample phrase — use this to confirm your voice and rate are right |
| Stop talking | Cancel any in-progress speech immediately |

**What's announced (each can be toggled separately):**

- **Band changes** — "forty metres" when you change band on VFO A. Tune outside every allocation in your region and it says **"out of band"** instead of a band name (see §5.9).
- **Mode changes** — "upper sideband", "C W upper", "data lower", etc.
- **TX / RX state** — "transmit" when you key up, "receive" when you stop
- **Manual frequency entry** — confirmation after typing a frequency on the on-screen keyboard
- **DX watched-callsign alerts** — spelled-out callsign and frequency when a watched call appears in the DX cluster feed (in addition to the existing toast + beep)
- **TX timeout warning** — "Warning. Transmit timeout. Check microphone."

**Initial load is silent.** When you open the app the current band, mode and frequency are loaded from the radio's state but **not** spoken — the first announcement for each category fires on the next *change*. So opening the app doesn't read out the whole state.

**Multiple announcements are queued in order.** A single band-button press often triggers several changes back-to-back — the band changes, then the per-band saved mode and IF settings are restored. The app speaks each enabled announcement in full before moving on to the next, so you'll hear (for example) "forty metres" followed shortly by "upper sideband" rather than one cutting the other off. Use **Stop talking** to clear the queue immediately if you've heard enough.

**Persistence.** All settings (master enable, voice name, rate, volume, category checkboxes) are saved to localStorage per browser. Different devices remember their own preferences.

**Position.** The panel is draggable like the other popups (VOX, CW, FM Repeater, DX Watch) and its on-screen position is remembered between sessions.

---

### 5.17 DX Spots List

Click the **DX Spots** button on the toolbar to open a list of DX cluster spots filtered to the current band. This complements the spectrum overlay — and unlike the overlay, it works **whether or not you have an SDR connected**.

If no DX cluster is set up yet, the empty list has a **Set up the DX cluster** button. It asks for the cluster's host and port and your login callsign, switches the cluster on and saves those four settings, without leaving the page. Everything else about the cluster stays on the Settings page.

| Column | What it shows |
|---|---|
| Callsign | The spotted station. Watched callsigns (from §5.14) appear in **bright red**. |
| Freq kHz | Spot frequency in kHz |
| Mode | Mode parsed from the comment (FT8, CW, SSB, RTTY, etc.) or inferred from the frequency segment if not in the comment |
| Time UTC | Absolute time the spot was received, in `HH:MM` UTC |
| Age | Relative age — "<1m", "3m", "12m" |
| Spotter | The station that reported the spot |
| Comment | Free-text comment from the spotter |

**Click any row** to QSY VFO A to that spot's frequency **and switch mode**. If the spot says its mode (CW, SSB, FT8, RTTY and so on, in the mode column or the comment), that mode is used; SSB means LSB below 10 MHz (USB on 60 m) and USB above. Otherwise the mode comes from the band-plan segment the frequency falls into (FT8 → DATA-U, CW → CW-U, phone segments → USB or LSB as appropriate, etc.); in Region 2 that includes the US CW-only segments such as 7.100–7.125 MHz. This matches the click-to-tune behaviour on the spectrum panel — so clicking an FT8 spot from a phone segment flips the radio to DATA-U in one step rather than leaving you on the wrong mode. It also obeys the same **Settings → §6.1** switch: with *Change mode automatically when tuning from the band plan* unticked, clicking a spot tunes without touching the mode (§5.4).

**Click any column header** to sort by that column; click again to reverse the sort direction. The current sort is shown by a ▲ or ▼ next to the column name.

![DX Spots list filtered to the current band — the default view](pictures/DX-Spots-Single-Band.png)

**All bands toggle** — by default the list filters to spots on your current band (so changing band changes what you see). Tick **All bands** in the title bar to see every spot in the buffer regardless of frequency — useful when chasing a rare DXpedition wherever it pops up.

![DX Spots list with the All bands toggle on — shows spots from every band](pictures/DX-Spots-All-Bands.png)

**Watch-list filter** — the DX Spots list also honours the **Show only watched callsigns** toggle in the DX Watch popup (§5.14). When that toggle is ticked, the list hides every spot whose callsign doesn't match the watch list. The count at the top of the panel reflects the filtered view ("3 shown / 78 total"), so it's obvious how aggressively the list is being filtered. The two toggles — All bands and Show only watched — combine orthogonally: e.g. with both on, you'd see only your watched callsigns across every band in the cluster.

**Why this is useful alongside the spectrum overlay:**

- The spectrum overlay drops callsign labels on crowded bands (§5.4). The list shows them all.
- The list shows comments, spotter info and exact time — the overlay only has room for the callsign.
- The list is fully accessible to screen readers; canvas-rendered text in the overlay is not.
- On phones and tablets, tapping a list row is easier than tapping a tiny spectrum label.

**Age-out** — spots older than the configured age (default 15 min, set in Settings → DX Cluster) are dropped automatically. The list re-renders every 30 seconds to remove stale rows even when no new spots arrive.

**Position and persistence** — drag the title bar to move the panel anywhere on screen. Panel position, size, sort column, sort direction, and the All bands setting are all saved per browser so the panel returns to where you left it next session.

**Empty state** — if you see "No spots on this band", either no spots are in the buffer yet (cluster just connected, give it a few seconds), or the DX cluster feature isn't configured at all (see §6.5).

**In a window of its own.** The **↗** button in the list's title bar opens it in a separate window, which can go on a second monitor ([§5.18](#518-pop-out-windows)). The window starts with every spot the cluster already has and keeps up as new ones arrive, follows VFO A's band, and keeps the same sort and **All bands** choices. Clicking a row tunes VFO A just as it does in the main page. **Reattach** puts the list back.

### 5.18 Pop-out windows

A panel on the main page can be dragged around and resized, but it can't leave the browser window it's in. To put one on a second monitor, open it in a window of its own. At the moment the **CW Reader** ([§18](#18-cw-reader)), **CW Send** ([§19](#19-cw-send)), the **RTTY** panel ([§20](#20-rtty)), **Twin PBT** ([§5.7](#57-receiver-controls)) and the **DX Spots** list ([§5.17](#517-dx-spots-list)) can do this.

- **To pop a panel out**, press the **↗** button in its title bar. The panel closes in the main page and opens in its own window. Its button on the main page changes to show that it's popped out, for example **CW Read (pop-out)**, and pressing that button brings the window to the front instead of opening a second copy.
- **To put it back**, press **Reattach** in the pop-out window. The window closes and the panel opens in the main page again. Closing the window with **×** also works, but leaves the panel closed.
- **Size and position are remembered.** The next time you pop the panel out, IWC asks the browser for the same size and place. The first time, the CW Reader opens at a quarter of the screen (half its width by half its height), so its edges are easy to grab and drag to the size you want.
- **Reattach keeps the size you chose.** Size the **CW Reader**, **CW Send** or the **RTTY Tuner** window how you like it and press **Reattach**: the panel comes back into the main page at that size, rather than snapping back to the size it had before. If the window was larger than the browser window it is coming home to, it is brought down to fit. **Twin PBT** and the **DX Spots** list are not resized this way — they return at their usual size.
- **Second monitor.** The first time, the window opens on the same monitor as the main page, so drag it across. Chrome and Edge only let a page put a window on a *different* monitor if you give it permission to place windows, so on a computer with more than one monitor the pop-out window shows a bar asking for it. Press **Allow**, then **Allow** again when the browser asks, and the window should reopen on the monitor you left it on. Press **Not now** and the bar doesn't come back; the window then reopens on the main page's monitor and you drag it across each time. Firefox doesn't ask, and places the window itself.
- **It goes behind the main page.** On the same monitor, clicking or scrolling the main page brings the main page to the front and covers the pop-out window, as with any two windows. A browser can't keep a window on top, so the pop-out is at its best on a second monitor. Press the panel's button on the main page, for example **CW Read (pop-out)**, to bring it back to the front, or use **Alt+Tab**.
- **A blocked pop-up.** If your browser blocks the window, IWC says so. Allow pop-ups for IWC's address (usually `http://localhost:8080`) and press **↗** again.
- **Reloading the main page** while a panel is popped out is fine. The main page still knows the window is open.
- **A pop-out keeps IWC running.** IWC shuts down about 30 seconds after the last browser page closes (unless you have told it not to, [§6.2](#62-web-server-settings)). A pop-out window counts as a page, so closing the main tab and keeping only, say, the CW Reader window open on a second monitor does not shut the app down underneath it.
- **Pop-out windows belong to this computer.** A tablet or a second PC using IWC at the same time keeps its own panels and doesn't see your pop-out.

### 5.19 Experimental UI

**Experimental** under **Views** in the top bar ([§5.1](#51-top-bar)) opens a second way of working the radio, at `http://localhost:8080/flexui`. Its dockable workspace was designed by Fabio Valente (CR7CDC) for Yaesu Web Control, and IWC uses the same one. The Classic page described in the rest of §5 is unchanged; **Classic** under **Views** in the Experimental UI's top bar takes you back, and both can be open in different tabs at once. The other pages are under **Menu**, each opening in a new tab.

![The Experimental UI: the toolbar strip across the top, then the Levels, VFO Actions, Buttons and Clarifier panels, Linear Meters beside the Spectrum, and the VFO A and VFO B cards along the bottom](pictures/IWC_Experimental.png)

The Experimental UI has a dark look, also Fabio's. Its controls are the Classic page's own controls, rearranged: every button, slider and readout behaves exactly as it does on the Classic page; only where it sits and how it looks are different. Underneath the toolbar strip it has these panels:

- **The toolbar strip** runs across the top, under the menu bar, and is not a panel. It holds the UTC clock, **Mem**, **S-hist**, the logger buttons and **Connect** / **POWER**. The dock's own controls are in front of Connect: **Panels**, the layouts menu, the UI size and **Reset**.
- **Levels** — **POWER**, **MIC**, **PROC** and **MONI** keys. Each one shows its current setting and follows the radio.
- **VFO Actions** — **A↔B**, **B→A**, **A→B**, **Split** and **+5k**.
- **Buttons** — **ATU**, **Tune**, **FM Rep** and **VOX**, plus the keys that open the CW, CW Reader, CW Send, RTTY, DX Spots, DX Watch and Voice panels. ATU works as it does on Classic: tap it to switch the tuner in or out, and hold it to start a tune.
- **Clarifier** — the same as on the Classic page.
- **Linear Meters** — PWR, SWR, COMP, ALC, IDD and VDD as bars in a narrow column beside the Spectrum. Each bar reads the same as the dial meter on the **Meters** tab behind it. The IC-7300 doesn't report temperature over CI-V, so there is no TEMP bar.
- **Spectrum** — the radio's band scope, as on the Classic page.
- **VFO A** and **VFO B** — one card per VFO, in three columns:
  - Tuning: frequency, a bar S-meter, RF and AF gain, band, mode and Save to Mem.
  - Filter: IF width, filter slot, IF shape, APF, Twin PBT and RX Tone.
  - Keys: the voice mic button, AGC, preamp, ATT, NR, NB and notch.

  The IC-7300 has one receiver, so only the VFO you are listening on shows a reading. The other S-meter shows S0, greyed out. Showing and hiding VFO B is done with its tab, so the Classic VFO-B key is hidden here.

- **Arranging panels.** Drag a panel by its tab to move it. Drop it on the edge of another panel to dock it beside it, or in the middle to put the two together as tabs. Drag the dividers between panels to resize them.
- **Popping a panel out.** The pop-out button at the right of a panel's tab bar moves the panel into a window of its own, which you can put on another screen. It keeps working there, meters and scope included. Close the window to bring the panel back into the main page.
- **Showing and hiding panels.** The **Panels** menu shows or hides each one, so a panel you have closed can be brought back. A hidden panel keeps up with the radio, so it is current the moment you show it again.
- **UI size.** The size box (X-Small to Large) changes the size of the text and controls without moving the panels.
- **Layouts.** The layouts menu, which shows the name of the layout in use, holds named arrangements. **Save current as…** saves what is on screen under a name, and **Manage layouts…** renames or deletes them. Layouts are saved in IWC itself (`flex-layouts.json`, in the same folder as your settings), not in the browser, so another browser or PC using the same IWC sees the same list. Once a named layout is chosen, changes to it are saved as you make them. **Default** is the built-in arrangement and is never overwritten: changes made to it are kept by this browser only, until you save them under a name.
- **Reset** puts the panels back where the Default arrangement has them.
- **Coming from v1.5.0.** If you rearranged **Default** in v1.5.0, those changes are set back the first time you open this version, because the old **Toolbar** panel has gone. Your named layouts are still in the layouts menu, but they were saved before the new panels existed. Add the new panels from the **Panels** menu, or press **Reset** and save the new arrangement under a name.

It is called experimental because it is new. If something works on the Classic page and not here, please report it and say which page you were on.

### 5.20 Radio panel

![The Radio panel on 14.018.998 MHz CW: the frequency display and meters along the top, the scope and waterfall in the middle with a DX spot, and the front-panel style knobs and keys around them](pictures/Radio_GUI.png)

**Radio** under **Views**, on both the Classic page and the Experimental UI, opens a third way of working the radio, at `http://localhost:8080/radio`. It is laid out like the front of a transceiver: the meter and the keys down the left, a screen in the middle with the VFOs, the band scope and the band and mode keys, the main dial on the right, and a row of knobs along the bottom. **Views** in its top strip moves between the three, and they can all be open in different tabs at once.

The panel itself is shared with Yaesu Web Control; what is on it is the IC-7300's. Everything on it works the radio: the keys, the knobs, the main dial and the windows opened from the keys under the meter.

**The screen.**

- **VFO-A** and **VFO-B** show each VFO's frequency, mode, IF width, AGC and filter, and anything switched on, such as P.AMP, ATT, NB, NR, AN, MN or APF. **SPLIT** appears beside VFO-A when split is on. The **SEG** chip shows the band segment, and clicking it gives a list to change it. **ENT** opens a keypad for typing in a frequency.
- **The band scope** is the radio's own scope, the same one as the spectrum on the Classic page ([§5.4](#54-spectrum-display)), with the passband shaded, the band edges and band-plan marks, the frequency along the bottom and DX cluster spots ([§5.17](#517-dx-spots-list)) marked on it. **OUT OF BAND** appears when the dial is outside the band. The **VFO-A**, **VFO-B** and **Both** tabs choose which VFO's scope you see. With pseudo-dual on, VFO-B on another band is the cross-band watch, and it is kept fresh while its tab (or **Both**) is showing, as on the Classic page ([§5.4](#54-spectrum-display)). **X-WATCH** (below) switches it; with it off, only the VFO you are hearing is shown until X-WATCH comes back on or the VFOs share a band; with pseudo-dual off in Settings ([§6.3](#63-spectrum-scope)) the scope follows the selected VFO. If the radio has stopped sending scope data, the scope says why. With the radio's scope in **Fixed** (or a **Scroll** mode), the panel shows the radio's own range, the same as the radio's screen, and the dial line moves across it; the scope's caption says **SCOPE FIX**. In **Centre** the dial stays in the middle.
  - **Click** to tune there, or turn the **mouse wheel** to tune one step a notch. A thin line and a readout follow the mouse and show exactly the frequency a click would send. While the dial moves under a still mouse, the readout keeps showing the frequency now under it.
  - **Shift+click** drops a marker; Shift+click on it again to clear it. Markers are not saved.
  - **Why the passband is not centred on the dial.** The dial shows the carrier frequency, not the middle of what you hear. In **USB** and **USB-D** the radio passes the band just above the dial, so the shading starts 100 Hz above the dial and runs upward for the IF width. On 14.074 with a 3 kHz width it covers roughly 14.0741 to 14.0771, which is where the FT8 signals are, and a signal 1,500 Hz above the dial comes out of the speaker as a 1,500 Hz tone. **LSB** and **LSB-D** are the mirror image, with the shading just below the dial. **CW**, **RTTY**, **AM** and **FM** are shaded evenly either side of the dial. The 100 Hz gap is drawn as the usual low edge of a voice filter, not read from the radio. The span (5 kHz, 10 kHz and so on) is the width of the whole display, not the passband.
  - In the scope's bottom-left corner are the **span** list, **REFINE**, **HOLD**, and **SCOPE**, which sets the range, speed, brightness, passband shading and **Look**: **Sharp** (the default) or **Classic** ([§5.4](#54-spectrum-display)), for each spectrum. **REFINE** is how much the radio's sweeps are averaged before they are drawn, from **RAW** to **5**; see **Refine** in [§5.4](#54-spectrum-display). The pop-out spectrum has the same list beside its span.
  - **The other VFO's span on the same band.** There is one scope, centred on the VFO you are hearing. When the other VFO is on the same band, its scope is cut from that one sweep: the widest window, centred on that VFO, that fits inside the sweep. So its caption can show a span the list does not offer, such as **SPAN 7 kHz**, and the nearer the two VFOs are to each other, the wider it is. The caption is the true width. The span list shows the nearest span the radio has, and choosing one sets the radio's scope, so both VFOs' scopes change.
  - **The other VFO's passband.** The radio only reports the IF width of the VFO in use, so IWC works out the other VFO's width:
    - Each filter slot (FIL1, FIL2, FIL3) in each mode has one width, whichever VFO uses it. IWC can read the other VFO's mode and slot without switching, so if VFO A has used the same mode and slot, VFO B shows that width.
    - With **X-Watch** on and the VFOs on different bands, each peek also reads the other VFO's width.
    - With **X-Watch** on and both VFOs on the same band, if the width is still not known (just after switching X-Watch on, or after the other VFO moved to a new mode or slot), IWC switches to the other VFO once to read it. You hear a dip of about a tenth of a second.
    - Otherwise the other VFO shows no width and no passband shading until it is selected.
  - The **⇱** key opens the scope in a browser window of its own, for a second screen. It works as the scope on the panel does: **click** to tune there, and turn the **mouse wheel** to move the dial by the panel's **STEP** a notch. The line and readout follow the mouse there too.
- **The top strip** has lamps for the radio's CI-V link (**CI-V**), the band scope (**SCOPE**) and the DX cluster (**DX**): green is working, amber is connecting, red is a fault. **SCOPE** only shows the state: the scope itself is in the middle of the panel, and its on / off switch is on the Classic page ([§5.4](#54-spectrum-display)). **Click CI-V** to disconnect from the radio, and again to connect, as **Connect** does on the Classic page; while it is disconnected IWC lets go of the COM port, so another program can use it. Beside the lamps are WSJT-X's transmit state and a UTC clock. **F** fills the screen with the panel; Esc goes back. **MENU**, at the right-hand end, drops down IWC's other pages: Settings, Application Setup, Memories, Labels, Meter Calibration and Diagnostics, then the User Manual and About. Each opens in a new tab, so the panel keeps running behind it.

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
- **COMP** switches the speech compressor, which only affects transmit audio. **MONI** switches the monitor on and off; it does not transmit. With pseudo-dual on, **X-WATCH** sets cross-band watch ([§5.4](#54-spectrum-display)): it lists **Off** and the peek intervals, **5 s** to **60 s**, and shows the one in use (or **OFF**) under its label. On, the other VFO on another band is refreshed by briefly retuning the receiver, which dips your audio; pick **Off** for a QSO. With it off and the VFOs on different bands, the scope (and its pop-out spectrum window) shows only the VFO you are hearing, and goes back to the tab you had when X-Watch comes on again.
- **ATU** puts the radio's antenna tuner in line (**ON**) or through (**THRU**). It does not transmit. **TUNE** starts a tune, and it **transmits a carrier**, so it takes two presses: the first lights it red and shows **AGAIN**, and a second press within four seconds starts the tune. Left alone, it goes back after four seconds and nothing is sent. While the radio is tuning the key shows **STOP**, and a press stops it. TUNE isn't there on a radio IWC is still testing. *As asked for on Discussion #51.*
- **MOD IN** chooses where transmit audio comes from: the radio's **MOD Input** menu items, so you don't have to go into the radio's menu. A press reads both from the radio and lists them. **DATA OFF MOD** is used in SSB, AM and FM, and **DATA MOD** in USB-D and LSB-D. The one the transmit VFO uses now says **(IN USE NOW)**, and the current choice in each has a ✓. Pick **MIC**, **USB**, **ACC**, **MIC,USB**, **MIC,ACC** or **LAN** to set it; IWC reads it back to check the radio took it. The source in use shows under the key's label. Choosing one doesn't transmit. The key is there for the IC-7300MK2, the original IC-7300 (which has no LAN choice) and the IC-9700. *As asked for in issue #144.*
- **VOICE** is voice control's mic button ([§17](#17-voice-control)). It is only there when voice control is switched on. Hold it down while you speak a command and let go when you have finished; the command works on the selected VFO. While it listens the key lights and shows **LISTENING**, then shows what it heard, **???** if it didn't recognise it, or **ERROR** in red if something went wrong. Right-click it for the list of voice commands, with a link to **Voice Setup** ([§17.8](#178-voice-setup-test-your-words)) at the top.
- **A▸B**, **B▸A**, **A⇄B** and **SPLIT** copy, swap and split the VFOs. **Q.SPLIT** puts the other VFO 5 kHz up and turns split on.
- **M.STORE** adds the selected VFO to IWC's memory list, the one on the Memories page ([§8](#8-radio-memories)), and shows **SAVED** under it. It does not write to the radio's own memories.
- **M▸VFO** and **VFO▸M** work with the radio's own 99 memory channels. The IC-7300 cannot tell IWC which channel it is on, so both keys drop down a list to pick from. **M▸VFO** lists the channels that have something in them; click one and the selected VFO tunes to it. **VFO▸M** lists all 99, empty ones included; click one, and the key names it, such as **M013?**. Press **VFO▸M** again within four seconds to write the selected VFO over that channel, or leave it and nothing is written. This writes to the radio's memory, not to IWC's memory list.

**Bands and modes.** The band keys under the scope change band on the selected VFO, and the mode keys change its mode; the lit mode key is the one it is in.

**The meter.** On receive, the needle shows the S-meter. On transmit, the **PO**, **SWR**, **ALC**, **COMP** and **IDD** buttons under it choose what the lower scale and the needle show. **VDD**, the supply voltage, is read all the time.

**The windows.** The keys under the meter open windows on top of the panel. Drag a window by its title bar and resize it from its corner. Each part of a window can be closed (**×**), or torn off into a window of its own and put back into its group again. A key is lit while anything it opened is showing, torn-off parts included; press it then to close them all at once *(new in v1.7.1-pre11)*. Press it again and they all come back, anything you closed with **×** too, and torn-off parts come back torn off. A window opened in a browser window of its own with **⇱** stays open. Where each window was, and which were open, is remembered by this browser.

- **CW** (switches to CW): the keyer, the CW Reader ([§18](#18-cw-reader)) and CW Send ([§19](#19-cw-send)). The keyer's **SPEED** and **PITCH** step with their **−** / **+** keys or with the mouse wheel over them — 1 WPM, or 10 Hz, a notch.
- **RTTY** (switches to RTTY): the RTTY tuner and reader ([§20](#20-rtty)). Its send part only explains why sending is not offered yet.
- **MEMORIES**: IWC's own memories and banks ([§8](#8-radio-memories)), not the radio's channels.
- **DX**: the DX spots list and the watch list ([§5.17](#517-dx-spots-list)).
- **METERS**: all the meters, and the S-meter history.
- **RX SETUP**: Twin PBT and the receive levels.

**The mode opens the CW and RTTY windows too.** Changing the selected VFO to CW or CW-R opens the CW window, and changing it to RTTY or RTTY-R opens the RTTY window, whether the change comes from a mode key, the radio's own controls or a voice command. Changing to any other mode closes the window again, so pressing **USB** while the RTTY window is open closes it and changes the mode. Pieces torn off into windows of their own, and a window opened with **⇱ WINDOW**, are left as they are.

**⇱ WINDOW** in the title bar of the CW and RTTY windows opens the whole window in a browser window of its own, and the DX spots have a **⇱** key that does the same for them. Unlike a window on the panel, that one can go on another screen. While it is open, the window's key under the meter brings it to the front instead of opening a second copy on the panel. CW Send's Send key and keyer memories make the radio transmit, and are marked in red.

**Theme and size.** The two boxes at the right of the top strip choose the colours and the size. **Dark console** is the usual look; **Night (red)**, **Silver classic**, **Daylight**, **Green display** and **High contrast** are the others, and **Match computer** follows Windows' light or dark setting. **Fit** makes the whole panel fit the window; the percentages fix its size and let you scroll. Or drag the grip in the panel's bottom-right corner to any size; the size box then lists it as a percentage and keeps it. Both are remembered by this browser, so a tablet and a PC can each have their own.

The Radio panel has none of the screen-reader or voice-control work of the Classic page, and no launch buttons for WSJT-X or other programs. Those stay on the Classic page.

### 5.21 RTTY Contest

*New in v1.6.0, and still being tested.*

![The RTTY Contest screen on the German weather station DDK9: the spectrum over the waterfall with the two tones, the RTTY tuner docked at the side with a sharp cross at Mark 2448, Shift 450, 50 baud, reversed, and decoded text giving the callsign, the frequencies and a gale warning for the German Bight](pictures/RTTY_DDK9_RTTY_Contest.png)

*The German weather station DDK9 on 10.1008 MHz. The decoded text is the station giving its callsign and frequencies, then a gale warning. The picture is from YWC, the Yaesu program, so its band keys and receiver names differ a little from IWC.*

**RTTY Contest** has only what a contest RTTY operator uses, on one screen: the frequency, the radio's band scope over its waterfall, and the RTTY tuner docked at the side. Pick it from **Views** on the Radio panel ([§5.20](#520-radio-panel)), or go to `http://localhost:8080/rtty-contest`. **VIEWS** beside the title on the page itself goes back to the other GUIs, and **MENU** beside it has Settings, the other setup pages, the manual and About, each opening in a new tab so RTTY Contest keeps running. It is the RTTY Contest page from Yaesu Web Control, shared between the two apps. It receives only: nothing on it transmits. Transmit from your logger, or from MMTTY.

While it is open, its tuner keeps the radio in the mode chosen in **MODE** (below). If something else changes the mode, CW Reader Mode or a band change, the tuner puts it back, so close the page, or use another GUI, for CW.

**The top strip**

- **The frequency** of the VFO on screen. Click it to type a frequency: `14.08` and `14080` and `14080000` all mean 14.080 MHz. Enter tunes there and Esc leaves it as it was. Hold the mouse over a digit and turn the wheel to move that digit up or down, as on the Radio panel.
- **MODE** is a list of RTTY, RTTY-R, LSB-D and USB-D, as the radio's screen names them (IWC's RTTY-L, RTTY-U, DATA-L and DATA-U). LSB-D or USB-D is for AFSK, where your RTTY software makes the tones. A pick is kept (it is the same setting as **RTTY mode** in Settings, [§6.8](#68-rtty-tuner)), the tuner holds the radio in it, and the band keys use it. A mode outside the four, CW say, shows as itself in amber, so you can see at a glance that the radio isn't in RTTY: open the list to pick one. Then the tuner's **MARK / SHIFT**, then **RX** or **TX**.
- **Meters:** S, and PO, SWR and ALC while transmitting. **METERS** hides or shows them.
- **VFO-A / VFO-B** chooses which VFO is on screen. The IC-7300's scope follows the selected VFO, so this selects it on the radio, as the VFO keys on the Radio panel do, and a VFO change on the radio moves the page with it.
- **DX SPOTS** switches the spot tags on the spectrum on and off.
- **SPAN** is a list in the label at the top of the spectrum, beside the frequency, and sets the scope's span.
- **REFINE**, beside SPAN, is how much the radio's sweeps are averaged before they are drawn, from **RAW** to **5**: higher settles the noise floor so weak signals stand out, but follows a signal that comes and goes more slowly. It is the same setting as on the other pages; see **Refine** in [§5.4](#54-spectrum-display).
- **LAYOUT** saves and recalls named layouts (below).
- **The theme list**, beside LAYOUT, is this page's colour theme, the same themes as the Radio panel. Until you pick one here the page follows the Radio panel's theme; once you have, the two are separate. The page's windows follow it, and it is kept in this browser, not in a layout.

The frequency, the MODE list and the keys keep their colours readable in every Radio panel theme; the page takes its theme from the Radio panel.

**The band keys**

Under the strip is a row of band keys. A key tunes the radio to the RTTY part of the band and puts it in the mode chosen in **MODE**. The spot comes from your band plan's RTTY segment where it has one. Where it doesn't, the keys use 1.838, 3.580, 7.040, 10.140, 14.080, 18.105, 21.080, 24.925, 28.080 and 50.300 MHz. The band plan the other GUIs use is not changed. **60 m and 4 m** have no RTTY spot here: their keys go to the radio's own band memory, as the band keys on the other GUIs do, and then to that mode. The key for the band you are on is lit, however you got there.

**BANDS**, in the scope row, opens a box with a tick for each band key. Untick the bands you don't work and their keys go. The choices are kept in this browser; they are not part of a layout.

**MEM**, next to BANDS, opens a list of your memories, the same ones the Memories page keeps ([§8](#8-radio-memories)). Click one to tune the VFO on screen, A or B, to it. The list stays open while you work, so you can hop between your spots. **EDIT** opens the Memories page in a new tab, to add, change or delete them; the list catches up when you come back. **×**, Escape or MEM again closes it. With more memories than fit on the screen, the list scrolls. *As Bruce VK2RT asked for Yaesu Web Control.*

**The scope row**

- **REF** moves the bottom of the trace up or down from the noise floor. **AUTO** lets the floor follow the noise; off, it stays where it is.
- **RANGE** is how many dB the trace covers. **FIT** sets it so the strongest signal of the last few seconds just fits, as does a double-click on the bar between the spectrum and the waterfall.
- **WF ON TOP** puts the waterfall above the spectrum.
- **SHARP** / **CLASSIC** shows the spectrum look and switches it, one setting for the page. **SHARP** (lit, the default) is a thin line with no smoothing and the audio waterfall's colours. **CLASSIC** is the filled trace; the faintest traces in the noise stand out a little better there, so try it when hunting weak DX ([§5.4](#54-spectrum-display)).
- **FIXED** holds the spectrum still while the dial moves. Click a signal and only the passband and the dial line move, so the stations stay where you saw them. The spectrum moves on only when the passband goes past the edge of the screen, or you change the span or the band. Tuning past an edge turns the page: the next stretch of band comes up with the passband near the opposite edge, so tuning up the band carries on from left to right. A jump of more than a screen width, such as a band change or a typed frequency, centres the passband instead. Off, the spectrum stays centred on the dial. The IC-7300 sends its scope centred on the dial, so with FIXED on, a strip at one edge can be blank, as wide as the dial has moved from the middle.
- **STEP** is how far one notch of the mouse wheel moves the dial over the spectrum, 1 Hz to 1 kHz.
- **TRACE** is how thick the spectrum's line is.
- **BANDS** chooses the band keys (above).
- **MEM** lists your memories, to tune to one (above).
- **POP OUT** opens the spectrum, the waterfall, or both, in a window of their own.

**Tuning**

Click a signal on the spectrum or on the waterfall to tune to it. The **arrows** at the left and right edges of the spectrum move the dial down or up by one span, to look along the band a screen at a time. The page never changes the mode when you click, whatever the band plan says about that part of the band.

Click between a station's two traces. In **RTTY** and **RTTY-R** alike the IC-7300's dial shows the higher of the two tones, so the dial goes half the shift above where you clicked, and the pair lands on the tuner's Mark and Shift. That was checked on DDK9 on 10.1008 MHz in both modes. In **LSB-D** and **USB-D** the dial is the carrier, so the dial goes the tuner's Mark/Shift midpoint away from the click: with the software on Mark 1415 / 170, as MMTTY has them, 1500 Hz above the signal in LSB-D and 1500 Hz below it in USB-D.

**The tuner**

The RTTY tuner ([§20](#20-rtty)) is docked at the right, as in Contest Mode ([§20.10](#2010-contest-mode-the-tuner-on-its-own)), with **From radio**, **Auto** and **Clear** on it. The keys on its bar:

- **DECODE** puts the decoded text in the tuning dial's place, under the tuner, and starts the decoder. The key then reads **VFO WHEEL**: press it to put the dial back, which stops the decoder. The text box has its own **POP OUT** (see *The tuning dial* below for how the two windows behave).
- **RTTY TUNER** moves the tuner into a window of its own, the same window every GUI pops its tuner out to. It sits under the **POP OUT** keys for the spectrum and waterfall.
- **ON TOP** puts it in a small window that stays above other programs, such as your logger, where the browser allows it (Chrome and Edge do).

The docked tuner starts small; its grabs make it bigger. Under it is a box with **PWR**, 5 W to the radio's maximum, and **WIDTH**, the radio's IF widths for the mode. There is no SHIFT, because the IC-7300 has Twin PBT instead of an IF shift, and the tuner keeps PBT centred while it is open ([§20.9](#209-what-the-tuner-changes-on-your-radio)). A slider writes to the radio when you let go of it, or a moment after the last notch of the mouse wheel over it.

**WIDTH is kept.** A width you set while the tuner is open is kept for that mode (RTTY-L, RTTY-U, DATA-L or DATA-U), and the tuner uses it each time it starts in that mode instead of working one out. The status line says *"IF filter 350 Hz, as you set it."* Closing the tuner leaves the width where you put it, rather than putting back the one from before. Until now the tuner worked out its own width each time it started.

**AUTO**, at the end of the WIDTH row, is lit while the tuner works the width out itself, and dark while a width you set is kept; hold the mouse over it to see which width and mode. Press it to go back to the tuner's own width for the mode VFO A is in: the kept width is forgotten, the tuner sizes the filter again straight away if it is open, and closing it puts back the width from before it opened. Setting WIDTH by hand while the tuner is open keeps a width again. AUTO is only for VFO A, because the tuner only sets VFO A.

**The tuning dial.** Under those controls is the Radio panel's tuning dial, made smaller, in a box headed **VFO WHEEL**. Both parts tune VFO A: the outer ring in big steps and the inner knob in small ones. Turn the mouse wheel over a part, or drag it round. Pick each part's step in the lists beside the dial, **OUTER** (100 Hz to start with) and **INNER** (10 Hz). The steps are kept in this browser. Dragged fast it speeds up, and runs on when let go mid-spin, as the Radio panel's dial does (section 5.20). The box reaches down to the bottom of the window.

The dial and the decoded text share that place, one at a time: **DECODE** on the tuner's bar shows the text, and **VFO WHEEL** shows the dial again. Each has its own **POP OUT**, so either can go to a window of its own, on another monitor if you like, and the other then has the place to itself. A window stays out whichever is showing on the page. **DOCK** in a window puts it back on the page if its place is showing there; if the other one is showing, DOCK just closes the window. The decoder runs while the text is showing, on the page or in its window. *As Bruce VK2RT asked.*

**MONI**, under PWR in the box below the tuner, switches the radio's monitor on and off and sets its level, so you can keep your own transmit audio quieter than the receiver and never wonder which you are hearing. It doesn't transmit. Your choice is kept in this browser: MONI is on each time the page opens unless you turned it off, and the level you last set is put back. The radio has one monitor, for VFO A and VFO B alike. It stays on the page while the tuner is in a window of its own, as PWR does. *As Bruce VK2RT asked for Yaesu Web Control.*

**Starting on RTTY Contest.** Add the page's name after the program in a desktop shortcut's **Target**, and IWC opens on it:

    "C:\Program Files\MM5AGM\Icom Web Control\Icom_Web_Control.exe" rtty-contest

`radio`, `classic`, `experimental` and `settings` work the same way. With no name, IWC opens the view you used last, as before. If IWC is already running, choosing **Yes** in the *Already Running* box opens the named page.

**The Mark and Shift** are kept by IWC itself, not just by the browser, and every window's tuner starts from the last ones used. Each browser, and each address (localhost or the PC's name), keeps its own, so before this a window that had never had its Mark set could start the tuner on 2125. If the Mark ever changes when you didn't change it, IWC's log has a line starting *RTTY tuner tones now mark* that names the page that changed it.

**Sizes, windows and layouts**

Drag the right edge, the bottom edge or the bottom-right corner of the spectrum, or of the docked tuner, to size it. A box you haven't sized fills the room it has. Each part that pops out leaves the page, and comes back with **DOCK** in its window, or when its window closes.

**LAYOUT** saves all of this by name, on the computer running IWC: the sizes, the choices above, which parts are in windows of their own, and where each window is. Recalling a layout puts every window back where it was, so each can go on its own monitor. If the browser blocks some of the windows, a bar says so with a key for each: one click opens one window.

---

## 6. Settings Page

Access Settings from the navigation bar or by clicking the settings icon. Changes take effect only after clicking **Save Settings**.

**Tabs** (*new in v1.7.1-pre5*). A row of tabs along the top groups the settings: **Overview**, **Radio**, **Spectrum**, **Programs & Spots**, **CW & RTTY**, **Voice & Accessibility**, **Rotator**, **Network** and **Backup**. Click a tab to see just that group. **All settings** shows the whole page in one list, as it was before the tabs. The arrow keys move between tabs too, and the page opens on the tab you used last. A link such as `/Settings#tab-rotator` opens a tab directly. **Save Settings** shows on every tab.

**Unsaved changes.** Once you change anything on the page, a yellow bar at the bottom says the changes are not saved yet, with its own **Save Settings** button. If you try to leave the page before saving, the browser asks first. Changing a setting back to what it was makes the bar go away. A page that was already open in another tab (the main page, for example) keeps the old setting until you reload it.

**Finding a setting.** The search box at the top of the page finds a setting by its name, by words in its help text, or by a word you might try for it, such as *sideband* or *PTT*. Matching settings are listed under the box, from every tab, and the sections with no match are hidden while you search. Choose a result to open its section and jump to it; press Esc to clear the search and put the page back as it was. Each setting also has its own link, such as `/Settings#band-plan` added to your IWC address, which you can bookmark or send to someone.

At the top of the page, the **Network Access URLs** card lists the addresses you can use to reach IWC from this PC and from other devices on the LAN; the **Current Configuration** card on the right shows a one-line summary of what IWC is using right now (radio model, serial port, baud rate, network interface, web port, SDR device). The web port shown here is whichever port IWC actually managed to bind — usually 8080 but possibly 8081–8089 if 8080 was already in use on your PC.

![Top of the Settings page — Network Access URLs and Current Configuration cards](pictures/Settings_Network_Config.png)

#### Changes that need a full app restart

Most settings take effect the moment you click **Save Settings**. A few — radio model, network interface, and HTTP port — need a full IWC restart to apply cleanly because they affect how the app is bound to the operating system, or because they change what the server renders into the HTML of every open browser tab. When you change one of these, the Settings page shows a yellow **"Restart Icom Web Control to apply your changes"** banner above the rest of the page with a one-click **Restart Now** button:

![Restart Required banner — appears above the rest of the page when a setting that needs a restart is changed; the Restart Now button stops and restarts IWC](pictures/Settings_Restart_Required.png)

Clicking **Restart Now** stops IWC and (when running as the installed exe) automatically relaunches it. The browser briefly shows a "Icom Web Control has stopped" overlay during the restart; just reload the tab once IWC is back. When running from source via `dotnet run`, the auto-relaunch is skipped — you'll need to start `dotnet run` again manually.

### 6.1 Radio Connection

![Settings → Radio Connection with IC-7300 MkII chosen: the Radio Model dropdown, the Serial Port dropdown with its Refresh and Find my radio buttons, and the Baud Rate box set to 19200](pictures/Settings_Radio_Connection_7300MK2.png)

*With **IC-7300 MkII** chosen — three fields, and nothing to set on the radio.*

The [setup wizard](#31-setup-wizard) sets the same three fields and the band plan one step at a time, and tests the connection.

**Choose IC-7300 instead, and the page tells you what the original model needs:**

![The same section with IC-7300 chosen: a blue five-step checklist of the radio's own CI-V menu items appears above the Serial Port field, and a yellow warning below the Baud Rate box explains that the band scope needs 115200](pictures/Settings_Radio_Connection_7300.png)

*The blue checklist and the yellow band-scope warning appear for the original model only, because it is the only one that needs them. The steps are in the order the radio will let you do them — see [§15.7](#157-i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).*

| Setting | Description |
|---------|-------------|
| Radio Model | **IC-7300 MkII** (100 W, HF + 6m + 4m EU) or **IC-7300** (100 W, HF + 6m). Both are single-receiver with a built-in CI-V band scope. |
| Serial Port | COM port the IC-7300 presents over its USB cable (Type-C on the MkII, Type-B on the original). The box lists every port your PC has right now; **Refresh** re-reads the list if you plug the radio in while the page is open, and **Other…** lets you type a port the list cannot see. If you don't know which port is the radio, press **Find my radio** (below). **Diagnostics → COM Ports** shows the same list. |
| Find my radio | Asks IWC to look for the radio instead of you. It opens each COM port in turn and asks any Icom on it to identify itself, at 19200 first, then 115200, then the remaining speeds; the first radio that answers wins, and its model, port and baud rate are filled into this page for you to **Save**. Nothing is saved or changed on the radio. If a port is held open by another program (WSJT-X, Log4OM, another CAT program) it says so rather than guessing — close that program and press it again. A radio that is switched off, or whose USB cable is out, cannot answer and will not be found. |
| Baud Rate | The rate IWC opens the serial port at. Default: **19200**. If you used **Find my radio**, this is already the rate the radio answered at. **IC-7300 MkII:** leave it at 19200 — the MkII has no **CI-V USB Baud Rate** menu, and its **CI-V Baud Rate** item applies to the **[REMOTE]** socket only, so there is nothing to match and raising this will not speed the band scope up (measured: the same ~4 sweeps per second at 19200 and at 115200). **Original IC-7300 (not MkII): use 115200** — the original will not send band scope data at any lower rate. Settings warns you if you choose a combination that disables the scope. |
| Turn the radio on when Icom Web Control starts | On by default. If the radio is switched off when IWC starts, IWC switches it on and connects once it has booted, about 4 seconds later. It does this once, at start; if you switch the radio off while IWC is running, IWC leaves it off. *New in v1.6.0.* |
| Turn the radio off when Icom Web Control closes | Off by default. Switches the radio off when IWC closes, whether you choose **Exit** from the tray icon or IWC closes itself after the last browser has gone. **Restart Now** on this page leaves the radio on. *New in v1.6.0.* |
| Band Plan | **IARU Region 1** (Europe, Africa, Middle East — includes 4m), **IARU Region 2** (Americas), **IARU Region 3** (Asia-Pacific), or **Japan** (JARL). Affects which bands and segment frequencies are shown. UK is Region 1; USA, Canada, and South America are Region 2; Australia, New Zealand, and most of Asia (except Japan) are Region 3. |
| Change mode automatically when tuning from the band plan | On by default. Clicking the spectrum or a DX spot also sets the mode the band plan gives for that frequency. Turn it **off** for contest or off-band-plan work — RTTY above 14.100 and 40m SSB around 7.050 both fight the automatic change, RTTY has no band-plan segment of its own, and an unwanted change can move transmit audio away from your data software (**SET → Connectors → MOD Input**). Picking a named segment from a VFO band dropdown still sets that segment’s mode either way. See §5.4. |

IWC talks to the radio using the CI-V protocol over that single USB serial connection. It identifies itself as controller `E0`, and works out the radio's own CI-V address at connect rather than assuming one — so `B6` (the MkII's default), `94` (the original IC-7300's) and any address you have set by hand all work with nothing to configure. After changing the serial port or baud rate, click **Test Connection** to verify the radio responds. A green tick confirms success. On a fresh installation the serial port is deliberately left blank until you choose one — IWC will not guess a port number for you, except on a PC that has exactly one COM port, where it takes that one and saves it.

> **Running WSJT-X / FT8 via USB audio?** The IC-7300 needs its **USB SEND / audio** menu items set up before it will transmit digital audio from a PC. This is a one-time radio setup — see FAQ §15.

> **CI-V transceive:** leave the radio's **CI-V Transceive** setting **ON** (the default) so that changes made on the radio's front panel are reported back to IWC and the display stays in sync.

> **CI-V USB Echo Back:** IWC works with this **on or off**, so you can leave it alone. If you are on **v1.0.4-pre1 or earlier**, switch it **OFF** — on those versions echo back stops IWC connecting at all. It is under **MENU → SET → Connectors → CI-V**; the IC-7300 MkII has two entries, **CI-V USB (A) Echo Back** and **(B)**, and the original IC-7300 has one. All of them default to **OFF**. See §14.2 if you are seeing *"The radio isn't answering on COMx"*.

---

### 6.2 Web Server Settings

| Setting | Description |
|---------|-------------|
| Network Interface | `localhost` (this PC only) or `0.0.0.0` (all interfaces, including LAN). Choose `0.0.0.0` to access the app from a tablet or phone |

> **Note:** After changing the network interface, save settings and restart the application.

The Settings page also shows the full URL for each detected network interface so you can bookmark the correct address on your tablet.

---

### 6.3 Spectrum Scope

The spectrum comes from the **IC-7300's own built-in band scope**, streamed to the app over the CI-V connection. There is **no external SDR, no IF tap, and no extra hardware or drivers** — once the radio is connected the spectrum and waterfall appear on the main page automatically.

> **Original IC-7300 owners: the scope needs 115200 baud.** The original model only sends scope data when the radio's **CI-V USB Port** is **Unlink from [REMOTE]** and its **CI-V USB Baud Rate** is **115200**, with 115200 also set in Settings (§6.1). At any lower rate the radio refuses, and the panel says so — everything else, including the radio connection itself, carries on working normally. The **IC-7300 MkII has no such restriction** and streams the scope at any baud rate.
 Span, Range, waterfall Speed, Brightness and Refine are all driven from the panel itself; see Section 5.4 for those. This section covers the handful of settings that decide **how many panels you get**.

The radio has one receiver and one scope, so a second panel can only ever be made by time-sharing that one scope. These settings control whether IWC does that. Cross-band watch and how often it peeks are set on the **X-Watch** key ([§5.4](#54-spectrum-display)), not here, so they can be changed mid-QSO:

| Setting | Default | What it does |
|---------|---------|--------------|
| **Enable pseudo-dual receiver (two spectrum panels)** | Off | Adds a second, *watch* panel for VFO B, with a **Listen** button on each panel to choose which one you hear. Off gives the plain single-panel layout. |
| **Watch panel (VFO B) span buttons** | Zoom in independently | Whether VFO B's span buttons crop its own view in software, share the one physical span with VFO A, or are hidden entirely. VFO B can never be *wider* than VFO A. |

Section 5.4 shows what each of these looks like in use.

#### Updating the band plan without an IWC release

The band-plan data (activity-centre markers like CW / FT8 / SSB, plus the red band-edge guard rails) lives in a JSON file inside IWC's install folder:

```
<IWC install folder>\wwwroot\bandplan.default.json
```

If a regulator (RSGB, FCC, JARL, etc.) tweaks a band plan and the change matters to you, download an updated copy of `bandplan.default.json` from the IWC GitHub release page and drop it in over the existing file. Restart IWC and the new values take effect — no need to wait for a full app release. The hardcoded JS defaults shipped inside the app are used as a fallback if the JSON file is missing or corrupt, so a botched edit can't permanently break anything; just delete the file and IWC reverts to the built-in defaults.

---

### 6.4 CW Memory Messages (M1–M5)

Enter up to five CW message memories. These are available from the CW Keyer panel (see Section 5.12) via the M1–M5 buttons.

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

Note: `{CALL}` is a reminder placeholder — the radio's KY command does not perform variable substitution. Replace `{CALL}` with your actual callsign.

---

### 6.5 DX Cluster

Connect to a DX cluster server to overlay live DX spots on the SDR spectrum display. Spots appear as small yellow callsign labels at each spot's frequency on the spectrum panel; clicking a spot tunes VFO A exactly to that frequency. See Section 5.4 for how the overlay behaves on crowded bands.

There is **no default cluster server** — pick one you have access to. The connection is only made when you tick the **Enable** switch below.

This is one of only two parts of IWC that need an **internet connection** (the other is the update check). On a shack PC with no internet, leave the **Enable** switch off — if you switch it on anyway, nothing breaks: the status badge sits at *Disconnected* and IWC keeps retrying quietly in the background. Nothing else in the app is affected.

| Setting | Description |
|---------|-------------|
| Enable DX cluster connection | Master on/off. When off, no connection is made and no spots are received |
| Cluster host | Hostname or IP of the DX cluster, e.g. `dxspider.co.uk` |
| Port | TCP port. Most clusters use 7300, 23, or 8000 |
| Login callsign | Your amateur callsign — sent to the cluster when it prompts for login. Most clusters require a valid licensed call |
| Spot age-off (minutes) | Spots older than this are removed automatically. Typical 15–30 minutes |
| Post-login commands | DXSpider commands to send after the callsign is accepted (one per line). See subsection below. |

**Common cluster servers** (the app does not endorse any particular one — these are starting points; cluster servers come and go, so if one stops responding try another):

- `dxspider.co.uk` port 7300 (DXSpider, UK — G6NHU-2 in Essex, RBN-fed, low latency from the UK)
- `ei7mre.ath.cx` port 7300 (DXSpider, Ireland)
- `cluster.f1led.fr` port 7300 (DXSpider, France)
- `dxfun.com` port 8000 (DXSpider, Spain)
- `ve7cc.net` port 23 (AR-Cluster, Canada — globally connected, higher latency but very stable)

**Post-login commands** — many DXSpider clusters ask you to set your location and other details once you've logged in. Rather than typing those commands into the cluster on every connect, list them in this textarea (one per line) and the app sends them automatically each time. Lines beginning with `#` are ignored, and a leading `/` is stripped (so you can paste DXSpider help syntax verbatim).

Common things to put in this textarea:

```
set/qra YOUR-GRID         # your Maidenhead grid square, e.g. AB12CD — improves your spot list
set/name YOUR-NAME        # your name as it appears to other users
set/skimmer               # enable RBN/Skimmer spots on clusters that have an RBN feed (e.g. G6NHU-2)
set/filter ...            # whatever spot filters you prefer
```

Use your own callsign, grid square and name. The cluster uses these details to identify you.

The app uses a generous parser that accepts spot lines from AR-Cluster, CC-Cluster, and DXSpider format servers. The cluster connection sends the configured callsign 1.5 seconds after the TCP socket opens — this handles servers whose login prompt has no newline (which would otherwise cause our reader to hang silently).

**Test cluster connection** — a yellow **Test cluster connection** button appears below the Post-login commands textarea. Click it and the app opens a TCP connection to the host/port/callsign you've typed into the form (**without** saving them first), sends your callsign, reads about ten seconds of output, then shows the full transcript in a popup so you can see exactly what the cluster said back. Use it to verify a new cluster before committing to it, to confirm a working cluster is still up after a network change, or to diagnose a connection problem.

![Successful Test cluster connection against dxspider.co.uk:7300 — the modal shows the full login transcript including the cluster's welcome banner, and the button below has turned solid green with the "Cluster connection successful" label](pictures/Settings_Test_Cluster.png)

Outcomes:

- 🟢 **Green button + "Cluster connection successful"** — the cluster accepted the connection and sent data. Safe to Save Settings.
- 🟡 **Yellow button stays, red error in the popup** — connection failed. The popup's status line explains why: *host unreachable* (DNS or firewall), *connection refused* (host alive but nothing on that port), or *connected but no data within 10 seconds* (port answered but isn't speaking the cluster protocol — probably wrong port).

The button resets to yellow on every click, so retesting after editing the host gives a fresh visual cue rather than carrying over a stale result.

**Status badge on the spectrum panel** — top-right corner of the spectrum canvas shows the live cluster connection state:

- 🟢 green **DX: connected** — connected and receiving
- 🟡 amber **DX: connecting** — opening the TCP socket
- 🔴 red **DX: disconnected** — connection dropped or initial connect failed
- ⚫ grey **DX: off** — feature disabled or settings incomplete

If the badge stays red, hit `http://localhost:8080/api/dxcluster/status` in a browser — the `detail` field shows the underlying error message (e.g. "No such host is known").

**Diagnostic log** — every line received from the cluster is written to:

```
%APPDATA%\MM5AGM\Icom Web Control\dx-cluster.log
```

The file is rewritten on each new connection so it never grows large. Open it in any text editor to see the raw protocol exchange — useful for troubleshooting or just to watch what the cluster is sending. There is also an HTTP endpoint `http://localhost:8080/api/dxcluster/recent` that returns the last 100 lines as plain text in a browser.

If the connection drops, the app reconnects automatically after 15 seconds. Disabling the toggle in Settings stops reconnection attempts.

> **Note on registering to send spots:** Most clusters accept connections from any callsign for *receiving* spots, but require a one-off email registration before they accept spots you upload (the cluster will tell you the address). IWC only receives spots — it does not send any — so you can ignore that prompt.

---

### 6.6 Backup & Restore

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

#### Backup & Restore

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

#### Radio Menu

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

---

### 6.7 CW Reader

Three settings, all of them for the CW Reader described in [Section 18](#18-cw-reader).

| Setting | What it does |
|---|---|
| **Audio input device** | The Windows recording device the reader listens to — normally the IC-7300's own USB codec. Nothing decodes until this is set. **Pick the entry called "Microphone (… USB Audio Device)", not "Line (… USB AUDIO CODEC)"** — see below. |
| **Reader Mode filter width** | The IF width the **Reader Mode** button asks for. 250 Hz by default. |
| **Switch APF on as well** | Whether Reader Mode also turns the audio peak filter on. |

**The codec appears twice, and one of them is silent.** The IC-7300's USB codec shows up as two recording endpoints: one Windows labels **"Microphone (… USB Audio Device)"** and one it labels **"Line (… USB AUDIO CODEC)"**. The radio's receive audio arrives on the **"Microphone"** one; the "Line" one carries nothing. Pick "Line" and the reader opens it happily, reports no error, and shows `no signal` against a band you can plainly hear — it is listening to digital silence. There is no physical microphone involved; "Microphone" is just the generic name Windows gives that endpoint. If in doubt, `Win+R` → `mmsys.cpl` → **Recording** shows a moving green level bar beside the live one. The playback side has the same duplicate-endpoint trap, which is why WSJT-X can key the radio and make no power — see [§15.1](#151-wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode).

**About the device list.** The reader opens the device *shared*, so your logging or digital-mode software can keep using the same codec at the same time — you do not have to choose between them. This is tested, not assumed: two programs holding the same USB codec at once both kept receiving audio.

**Names in the list may look cut off.** The Windows interface IWC uses to enumerate recording devices reports at most 31 characters of a name, so a long one arrives already truncated — `Digital Audio Interface (USB Au` rather than the full name Windows itself shows you. That is Windows, not a display bug here, and picking the truncated entry works normally.

Your choice is stored by **name** rather than by its position in the list, because Windows renumbers recording devices whenever anything USB is plugged in or unplugged. Stored by position, an unrelated USB device appearing one morning would silently point the reader at something else entirely. Stored by name, if the radio is switched off the reader tells you the device is missing instead.

For the same reason, if the device you picked is not present when you open the Settings page it still appears in the list and stays selected. Saving the page with the radio switched off will not quietly clear it.

Windows itself truncates recording device names to 31 characters, so a long name may look cut off here. That is the name Windows gives us, not something IWC has shortened.

**About the filter widths.** Every width offered — 50 to 500 Hz — is one the IC-7300 actually has: its CW filter ladder runs in 50 Hz steps to 500 Hz, then in 100 Hz steps above that. Whatever you pick is what you get.

---

### 6.8 RTTY Tuner

Two switches, both for the RTTY tuner described in [Section 20](#20-rtty),
and both on by default. They exist because the tuner's figure and its **Auto**
measurement are only as good as the audio the receiver hands them, and neither
has any way of knowing that the audio is wrong.

| Setting | What it does |
|---|---|
| **Set RTTY mode when the tuner starts** | Puts VFO A into the **RTTY mode** below if it was in any other mode, and keeps it in that kind of mode while the tuner is open, and opens the IF filter if it is too narrow to carry both of your tones. Your mode and filter are put back when the tuner stops. |
| **RTTY mode** | **RTTY-L** (the radio's RTTY, the default) or **RTTY-U** (RTTY-R) for the radio's own FSK, or **DATA-L** or **DATA-U** if your software sends AFSK through the radio's audio. The **MODE** list on RTTY Contest ([§5.21](#521-rtty-contest)) is the same setting, and its band keys use it. |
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
[§20.9](#209-what-the-tuner-changes-on-your-radio) is the operating side of the
same ground.

---

### 6.9 Transmit alerts (high SWR, high ALC)

A large red box at the top of the page when you transmit into a high SWR, or overdrive a data mode. It is there for the times when another program is keying the radio (N1MM, WSJT-X, a logger) and you are not watching the meters. It shows on every Icom Web Control page and pop-out window, whichever program put the radio into transmit, as long as one of those pages is open.

While the reading is over your limit the box pulses and shows the reading. When it drops back, or you stop transmitting, the box stays with the peak and the time, so you can still see what happened if you were looking away. **Dismiss** closes it in every open tab; the next high reading opens a new one. An alert you don't dismiss goes by itself after five minutes. Each alert is also written to the log as a warning.

Icom Web Control only reads the meters. It never stops the transmission or changes the power: what to do about the alert is up to you.

| Setting | Description |
|---------|-------------|
| Show transmit alerts | Default **on**. Turns both alerts off together. |
| SWR alert above | Default **2.5 : 1**, from 1.5 to 5.0. In every mode. IWC reads the SWR meter through your meter calibration ([§10](#10-meter-calibration)), so the figure in the box is the one on the SWR gauge. |
| Alert on high ALC in DATA modes | Default **on**. Only in the DATA modes (USB-D, LSB-D, FM-D, AM-D), where the PC's audio drives the radio and ALC means the audio is too high. Not in RTTY, where the radio makes the tones itself, and not in SSB, where some ALC on voice peaks is normal. |
| ALC alert above | Default **50%** of the meter, from 10 to 100. For a clean data signal, turn the audio from the PC down until the ALC barely moves. |

The reading has to stay over the limit for 0.4 seconds before the box appears, so the brief kick an amplifier or tuner can give at the start of a transmission doesn't set it off.

---

## 7. Application Setup

Access Application Setup from the navigation bar. This page configures the external application buttons and the WSJT-X UDP connection.

### 7.1 External App Buttons

Up to six buttons can appear in the top bar to launch external applications. For each button you can set:

- **Show / Hide** — whether the button appears on the main page
- **Button Name** — the label shown on the button (e.g., "WSJT-X")
- **Command Line** — the full path to the executable, including any arguments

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

#### Path quoting — important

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

---

### 7.2 WSJT-X UDP Settings

| Setting | Default | Description |
|---------|---------|-------------|
| UDP Address | 239.255.0.1 | Multicast address WSJT-X sends status packets to |
| UDP Port | 2237 | UDP port number |

These must match WSJT-X's **Settings → Reporting → UDP Server** settings. See Section 9.1 for full WSJT-X setup instructions.

---

## 8. Radio Memories

The app maintains its own list of memory channels, independent of the radio's built-in memories. You can store as many channels as you like, organised with labels, and recall any of them at a click from the floating Mem panel (see Section 5.15).

### 8.1 Memories Editor

Access the full memories editor from **Memories** in the navigation bar.

![The full Memories editor page — Memory Banks bar at the top, Radio Channels bar, ADIF import card, advanced-fields toggle, and the editable memory table](pictures/Memories_Editor_Page.png)

The editor shows all your saved memories in a table. For each memory you can edit:

| Field | Description |
|-------|-------------|
| Label | Name shown on the memory tile (up to 12 characters) |
| Frequency (MHz) | Frequency in MHz, e.g. 14.074 |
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
| Notes | Free-text notes, up to 100 characters |

**Each advanced field is applied on recall only if you have set a value.** Leave any field blank and the radio's current value for that setting is left alone. This means you can save a memory that only changes frequency and mode (the simple use case), or one that fully configures the radio (e.g. "20m FT8" with IF Width 2.4 kHz, NR2, 50 W, AGC Auto).

> **Important:** Advanced fields are **app-side only**. They are stored in `memories.json` on your PC. The radio's own memory channels (used by the Import/Export buttons) hold only a channel name, frequency and mode, so **Export to Radio** writes just the label, frequency and mode of each memory; the advanced fields stay in the app.

Click **Save** to save all changes. Click **Add Memory** to append a blank row. Click the **trash** icon on any row to delete that memory.

**Putting the list in order.** The order of the rows in the editor is the order everywhere else: the Mem panel tiles on the main page, and the order memories go to the radio (§8.4 - **Export to Radio** writes the first 99 in list order, so if your list is longer than the radio this is how you choose which 99 it gets). Two ways to change it:

- Click the **Label**, **Frequency** or **Mode** column heading to sort the whole list by that column; click it again to reverse the sort. Sorting by Mode keeps each mode's memories in frequency order.
- The three buttons at the right of each row move that memory **to the top**, **up one** or **down one**.

Either way the row numbers change as you go and the message above the table says what you did - and reminds you that the new order is only kept when you press **Save**. Reload without saving and the list goes back to how it was.

The **Pop Out** button opens the Memories page in a new browser tab — useful if you want to edit memories on a second monitor while the main control panel is open in the first.

**Save to Mem button** — When you click "Save to Mem" on a VFO panel, the app captures the **full live state** of that VFO at the moment you clicked it: frequency, mode, IF width, NB/NR/AGC, and power. The memory is added with the applicable advanced fields populated. Edit the label later from the Memories page.

---

### 8.2 Importing from the Radio

The radio's built-in memory channels can be read into the app using the **Import** buttons at the top of the Memories page.

| Button | What it does |
|--------|-------------|
| **Import (Replace)** | Reads channels 001–099 from the radio and replaces ALL app memories with what is found. Your existing app memories are lost. |
| **Import (Add)** | Reads channels 001–099 from the radio and adds them to your existing app memories without deleting anything. |

Import reads up to 99 channels and takes up to 30 seconds. A progress indicator is shown while it runs. Channels that are empty on the radio are skipped automatically.

> **Note:** Importing does not affect the radio — it only reads from it.

---

### 8.3 Importing from ADIF

If you already keep a list of favourite frequencies in Log4OM (or any other logger that exports ADIF), you can bring them into IWC as memories without retyping. On the Memories page there is an **ADIF import** card with a single **Import from ADIF…** button.

![The ADIF import card on the Memories page](pictures/Memories_ADIF_Import.png)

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

**Advanced fields are not imported.** ADIF doesn't carry IF Width, AGC, NB level, power, antenna selection, etc. Imported memories leave those fields empty, so recalling one of them tunes the radio and sets the mode but otherwise leaves the radio's current settings untouched. You can edit imported memories afterwards to add advanced fields if you want.

**Typical use case:** export your last six months of QSOs from Log4OM as ADIF, import here, get a memory bank of every frequency you've actually used recently — great as a starting point for a new contest list or as a personal "watering holes I care about" set.

---

### 8.4 Exporting to the Radio

| Button | What it does |
|--------|-------------|
| **Export to Radio** | Writes your app memories to the radio starting at channel 001, overwriting ALL existing radio channels. |
| **Export to Radio (Add)** | Scans the radio for empty channels and writes your app memories into those slots only. Existing radio channels are not touched. |

> **Warning:** Export to Radio (Replace) overwrites all 99 radio memory channels. Make sure you have imported or backed up anything you want to keep first.

The radio has only 99 channels and the app can hold more, so if your list is longer than the radio, **Export to Radio** writes the first 99 in list order and stops. To choose which 99 go, put them at the top of the list first - sort by a column heading or use the row buttons (§8.1) - and press **Save** before you export.

---

### 8.5 Memory Banks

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

**Deleting a bank:**

1. Select the bank from the dropdown.
2. Click **Delete** and confirm.

Deleting a bank does not affect your current working memories.

Banks are stored in `%APPDATA%\MM5AGM\Icom Web Control\memory-banks.json` and are not affected by importing from or exporting to the radio.

---

### 8.6 IWC Starter Bank

IWC ships with a built-in **starter bank** of common watering-hole memories — pre-populated, region-aware, and ready to load with one click. New users get a useful set of memories without having to type in every FT8 frequency by hand; experienced users can pick and choose which entries to keep.

![Floating Mem panel with the IWC Starter Bank loaded — every common watering-hole frequency for the current region in one bank](pictures/Memories_Starter_Bank_Loaded.png)

**What's in it (typical entry counts vary slightly per region):**

- FT8 calling frequencies on every band from 160m to 6m (plus 4m in Region 1)
- FT4 calling frequencies for all bands where FT4 is active
- 60m channels — five fixed USA channels for Region 2, or the WRC-15 secondary allocation for Region 1
- SSB DX windows and general SSB calling — region-specific (Region 1 uses 14.195 for DX, Region 2 uses 14.230, etc.)
- CW DX windows on every band
- RTTY centres
- The NCDXF/IBP beacon sub-band on 10m
- 10m FM (29.600) and 6m SSB

Each entry has sensible defaults for AGC, NB, NR, and power — for example, FT8 entries set AGC to **Slow**, NB **off**, NR **off**, Power **25 W**. SSB entries use AGC **Mid** and 100 W; CW uses AGC **Fast**. The IF Width field is deliberately left blank so your own filter preference takes effect.

**Loading the starter bank.** The starter bank appears as a permanent entry at the top of the **Banks** dropdown — labelled **📥 IWC Starter Bank (built-in)** — both on the main page (in the floating Mem panel) and on the full Memories editor page. Loading it works exactly like any other Memory Bank (§8.4): selecting it loads the bank's contents into your working memory list, replacing whatever is there. The new entries then appear in the Mem panel as clickable tiles — click any tile to QSY VFO A to that frequency with all its saved settings, or use the Memories editor to change labels, edit fields, delete entries you don't want, etc.

On the **Memories editor page** a confirmation dialog appears before the load (same as for other banks). On the **floating Mem panel** the load happens immediately on dropdown change (also the same as for other banks).

**The built-in starter bank cannot be deleted** — its **Delete** button on the Memories editor is greyed out when the starter bank is selected. If you accidentally delete some of its entries from your working memories, just select the starter bank again from the dropdown and reload — your missing entries come back. (Any other customisations you've made since the previous load are replaced too, so save your work as a named bank with **Save As…** first if you want to preserve it.)

**Region awareness** — the starter bank entry shows the same name regardless of region, but the data loaded depends on the Band Plan in **Settings → §6.1**. Setting it to Region 1 loads `starter-bank-region1.json` (40 entries including 4 m), Region 2 loads the Americas bank with the five USA 60m channels, and so on. To switch regions, change the Band Plan in Settings, click **Save Settings**, then return to the Memories page or Mem panel and reload the starter bank — you'll get the new region's data.

**Editing freely** — once a starter entry is in your memory list, it's just an ordinary memory. Edit the label, change the power, add notes, delete it — anything you can do with a Save-to-Mem memory you can do with a starter entry. The starter bank file itself is read-only and shipped with the app, so your edits never affect what other users see; you can always click **Add Missing** to restore the original entry if you change your mind.

**Where the files live** — the starter banks are in `wwwroot/data/starter-bank-*.json` inside the install folder. They're plain JSON; if you want to look at the source data or contribute corrections, the format is one object per entry with frequency in Hz, mode, and the same advanced-field set the in-app memories use.

**Splitting the starter bank into themed banks.** The full starter bank is a mixed bag — FT8, SSB, CW, RTTY, FM and beacons all in one list. If you'd rather have **separate banks per mode** so you can load just FT8 frequencies on a contest weekend, or just CW for a quiet evening, click **Create themed banks…** on the Memory Banks bar. IWC reads the current region's starter bank and writes the contents out as up to six named banks:

![Create themed banks confirmation dialog — names the six banks that will be created (FT8 / FT4 / CW / SSB / RTTY / FM) and confirms existing banks of the same name are left alone](pictures/Memories_Create_Themed_Banks_Dialog.png)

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

---

### 8.7 A one-click "FT8 setup" (or any mode) workflow

The IC-7300 has its own **Preset** function — on the radio, **MENU → SET → Preset** (second page of the Set menu) opens a list of five preset memories. Two come pre-programmed from the factory (**Normal** and **FT8**); memories 3, 4 and 5 are blank for you to fill. Loading a preset re-applies a saved bundle of connector and mode-related settings on the radio itself — for example, the **FT8** preset sets the radio up for data operation in one step. Those presets live in the radio and are managed from the radio's front panel; IWC doesn't drive them over CI-V.

IWC's own approach is the app's **memory channels**, which give you the same "one click and I'm configured" result from the browser without touching the radio's Preset slots. The two are complementary — use the radio's Preset for its connector/audio bundles, and IWC memories for per-frequency "take me back to exactly here" recall.

If you want a browser-side "one click for FT8" (or SSB, CW, RTTY…) workflow:

1. Tune to your favourite frequency on the radio and set everything the way you like it — mode, IF width, NR, NB, AGC, power.
2. Click **Save to Mem** on the VFO panel.
3. Optionally edit the label and notes from the Memories page (e.g. "20m FT8").

Next time, click that memory tile in the floating Mem panel and you're back exactly where you left off — the saved advanced fields are re-applied to the radio, and nothing is locked out. Memories store per-frequency-and-mode-and-everything-else, so you can have as many one-click profiles as you like.

---

## 9. External Applications

### 9.1 WSJT-X

The app integrates with WSJT-X in two ways:

1. **CAT control via rigctld** — the app runs a rigctld-compatible server on TCP port 4532. WSJT-X connects to this to control the radio (frequency, mode, PTT).
2. **UDP status sync** — WSJT-X sends status packets (frequency, mode, TX state) to the app via UDP. The app uses these to keep VFO A in sync.

**Chasing CW or SSB with WSJT-X open** *(new in v1.7.1-pre13)*: tune away as you like, with a spot click, a band button or the knob. You don't need to close WSJT-X or set its Mode to None. IWC copies WSJT-X's frequency to the radio only when you change it in WSJT-X, not while WSJT-X is still catching up with the radio. When WSJT-X asks for a data mode (PKTUSB) while the radio is more than 5 kHz from where WSJT-X last tuned it, IWC keeps your mode, and the log says so. Change band in WSJT-X, or tune back near its frequency, and the data mode comes back as before. Other programs on the rigctld port, such as Log4OM setting CW for a spot, are not affected.

**Configuring WSJT-X for use with this app:**

The default command line (`--rig-name=WebApp`) causes WSJT-X to use a separate configuration profile called "WebApp". You must configure this profile once:

1. Launch WSJT-X from the app's button (so it starts in the WebApp profile).
2. In WSJT-X, go to **File → Settings**.

**Radio tab:**
- Rig: **Hamlib NET rigctl**
- Network Server: `localhost:4532`
- PTT Method: **CAT**
- Split Operation: **Fake It**
- Click **Test CAT** — it should show green.
- Click OK.

![WSJT-X Radio tab settings](pictures/WSJT-X_Radio.png)

**Reporting tab:**
- UDP Server: `239.255.0.1`
- UDP Server port: `2237`
- Outgoing Interfaces: `loopback_0` (or leave blank for all interfaces)
- Multicast TTL: `1`
- Tick: **Accept UDP requests**, **Notify on accepted UDP request**
- Click OK.

![WSJT-X Reporting tab settings](pictures/WSJT-X_Reporting_UDP.png)

These settings are saved in the WebApp profile and used every time WSJT-X is launched from the app button.

> **Important:** If you already use WSJT-X with a direct serial connection to the radio, the `--rig-name=WebApp` keeps those settings separate. Your normal WSJT-X profile is not affected.

**If you do not want a separate profile**, remove `--rig-name=WebApp` from the WSJT-X command line in Application Setup. WSJT-X will then use its default configuration — make sure that configuration points to rigctld on port 4532.

---

### 9.2 JTAlert

JTAlert monitors WSJT-X activity and displays alerts for callsigns of interest. It can also send QSO data to Log4OM via UDP multicast.

The JTAlert button in the top bar launches JTAlert and shows green when it is running.

**Configuring JTAlert to log to Log4OM:**

In JTAlert, go to **Settings → Logging → Log4OM V2** and set:

- **Enable Log4OM V2 Logging:** ticked
- **Send WSJT-X DX Call to Log4OM:** ticked
- **IP Address:** `127.0.0.1`
- **ADif_MESSAGE Port:** `2236`
- **Control Port:** `2241`
- **Log Type:** *Use SQLite File Log* (or whichever matches your Log4OM database)

![JTAlert Log4OM V2 settings](pictures/JTAlert_Settings_For_Log4OM.png)

---

### 9.3 Log4OM

Log4OM can receive QSO data from WSJT-X and JTAlert via UDP multicast, log QSOs with the correct frequency automatically, and show the radio's live frequency and mode through IWC's rigctld bridge.

**Do not use Omni-rig.** Icom Web Control owns the serial port. If Omni-rig is also configured for the same radio it will conflict with the app and one will fail.

**Live frequency in Log4OM (since v1.7.0-pre20):** with the Hamlib settings in Step 3, Log4OM's **CAT Status** goes green and its frequency and mode follow the radio. Before v1.7.0-pre20 it stayed **OFFLINE**: Log4OM asks rigctld in Hamlib's *extended* format (`;V ?`, then `+\get_vfo_info VFOA` and `VFOB` every 0.6 s), and IWC answered those with an error, so Log4OM gave up. If yours still says OFFLINE, update IWC and restart Log4OM. Only VFO A can be tuned from Log4OM; it can read VFO B. ([#18](https://github.com/mm5agm/Icom_Web_Control/issues/18); the same fix as Yaesu Web Control [#387](https://github.com/mm5agm/Yaesu_Web_Control/issues/387))

![Log4OM 2 connected to IWC through the rigctld bridge: CAT is green in the bottom bar, VFO A shows 10.137.820 CW and VFO B 7.110.400, read from the IC-7300 MkII](pictures/Log4OM_CAT_IWC.png)

![Log4OM Hamlib settings (taken before v1.7.0-pre20, so CAT Status still shows OFFLINE)](pictures/Log4OM_Hamlib.png)

To make this concrete, here is the full logging chain end-to-end. At the end of a QSO, WSJT-X pops up its **Log QSO** confirmation dialog with all the QSO details (callsign, mode, band, grid, reports, start/end times) — clicking OK is the only manual step the operator takes:

![WSJT-X Log QSO confirmation dialog — the single click that kicks off the chain that ends with the QSO in Log4OM](pictures/Log4OM_Confirm_Log.png)

Once confirmed, the QSO immediately appears **in progress** in Log4OM. (This screenshot is from before v1.7.0-pre20, so the CAT indicator top-left is a red OFFLINE; the QSO panel is filled from the ADIF stream either way.)

![Log4OM showing a QSO in progress with CAT OFFLINE — proof the ADIF logging path works independently of the missing live freq display](pictures/Log4OM_QSO_in_progress.png)

And here's the **same QSO after it's logged**, appearing at the top of the Recent QSOs list with the correct frequency, band and mode populated — no manual entry, despite CAT OFFLINE:

![Log4OM showing the QSO landed in the Recent QSOs list with all fields populated correctly](pictures/Log4OM_Final_Logged.png)

Open the logged QSO for editing and **every field is captured** — callsign, name, band, mode, exact frequency (18101.222 kHz here), grid square, country, ITU/CQ zones, DXCC entity, QSO start/end times and signal reports. Nothing has to be typed by hand:

![Log4OM Edit QSO dialog showing every field populated from the ADIF stream — frequency, band, mode, grid, country, ITU/CQ, DXCC, timestamps and reports all captured automatically](pictures/Log4OM_Shows_All_Logging_Fields_Filled_In.png)

#### Step 1 — UDP inbound connections

Go to **Software Integration → Connections** and select the **UDP** tab. Add two UDP INBOUND connections. When both are configured the list should look like this:

![Log4OM Connections screen showing two UDP inbound entries — WSJT-X on port 2237 and JTALERT on port 2236](pictures/Log4OM_UDP_Inbound.png)

**For WSJT-X** (receives QSO data directly from WSJT-X):
- Connection name: `WSJT-X`
- Port: `2237`
- Service type: **JT_MESSAGE**
- Multicast: **ticked**
- Multicast source IP: `239.255.0.1`
- Parameters: SAVE_NEW_QSO, USE_EXTERNAL_DATA, UPLOAD_QSO, UPDATE_CQ_ITUZONE

![Log4OM UDP Inbound detail for WSJT-X](pictures/Log4OM_WSJT-X_UDP_Inbound.png)

**For JTAlert** (receives QSO data from JTAlert):
- Connection name: `JTALERT`
- Port: `2236`
- Service type: **JT_MESSAGE**
- Multicast: **ticked**
- Multicast source IP: `239.255.0.1`
- Parameters: SAVE_NEW_QSO, USE_EXTERNAL_DATA, UPLOAD_QSO, UPDATE_CQ_ITUZONE

![Log4OM UDP Inbound detail for JTAlert](pictures/Log4OM_UDP_Inbound_JTALERT.png)

#### Step 2 — Remote control

Still in the Connections screen, select the **Remote Control** tab and set:

- **Remote control port:** `2241`
- **Enable remote control:** ticked
- **Send to specific IP address/port:** `127.0.0.1`

This allows JTAlert to exchange control messages with Log4OM bidirectionally.

![Log4OM Remote Control settings](pictures/Log4OM_Remote_Control.png)

**Click a spot, and its call goes into Log4OM** *(new in v1.7.1-pre6)*. With Remote control enabled as above, IWC can fill Log4OM's callsign box for you. In IWC's **Settings, Programs, Log4OM**, switch on **Send a clicked spot's call to Log4OM** (address `127.0.0.1` and port `2241` unless Log4OM is on another PC), then Save. Now clicking a spot in the DX Spots list, on any spectrum or waterfall, or a callsign in the CW Reader tunes the radio and puts the call in Log4OM. Log4OM already follows the frequency and mode through rigctld (Step 3), so it shows the station, frequency and mode together. The mode changes to suit the spot as long as **Change mode automatically when tuning from the band plan** is on in IWC's Settings (it is by default). Not the Spot Map: for FT8, WSJT-X gives Log4OM the call. If you typed a callsign into Log4OM by hand, Log4OM keeps it and ignores the click, so clear the box first. **Check connection** says "listening, no answer" unless **Enable data output through UDP** is ticked in Log4OM; that's normal. Asked for by Rick W2JAZ.

#### Step 3 — CAT interface (Hamlib)

Configure Log4OM's CAT interface to point at IWC's rigctld bridge. This shows the live radio frequency and mode in Log4OM (v1.7.0-pre20 or later).

Go to **Hardware Configuration → CAT interface → Settings**:

- CAT Engine: **Hamlib**

![Log4OM CAT Management — Settings tab with CAT Engine set to Hamlib](pictures/Log4OM_Cat_Management.png)

Then switch to the **Hamlib** tab inside CAT Management and set:

- **RIG Model:** *Hamlib NET rigctl Stable*
- **Network connected radio:** ticked
- **VFO MODE (supports dual VFO):** ticked
- **Connect to active HAMLIB instance:** ticked
- **ADDRESS:** `127.0.0.1`
- **Port:** `4532`

(See `Log4OM_Hamlib.png` above for what this panel looks like.)

#### Step 4 — ADIF Output (so QSOs reach Log4OM)

The WSJT-X → Log4OM logging path uses the ADIF auto-export file. Go to **User Configuration → ADIF Functions → ADIF Output** and set:

- **Enable ADIF output:** ticked
- **ADIF file:** the path WSJT-X / GridTracker write to (default `Documents\LOG4OM2\auto_export.adi`)

Log4OM watches this file and imports new QSOs as they're appended.

![Log4OM ADIF Functions Output — note the warning about a 1–2 minute random delay before the file is written](pictures/Log4OM_ADIF_Functions_Output.png)

> **Tip — the 1–2 minute write delay is normal.** Log4OM intentionally delays writing the ADIF output so you can edit or remove a misclicked QSO before it leaves Log4OM. This is documented in the yellow notice in the screenshot. Don't panic if a QSO you just logged isn't in the ADIF file *immediately* — give it up to two minutes.

#### Startup order

Always start applications in this order:

1. **Icom Web Control** (must be running before anything connects to rigctld)
2. **WSJT-X**
3. **JTAlert**
4. **Log4OM**
5. **GridTracker** (if used)

---

### 9.4 GridTracker

GridTracker is a separate desktop app that draws a live world map of WSJT-X grid contacts and worked-stations data. It is **not** a web app — it runs as its own window — but IWC will launch it for you and show whether it's currently running.

**Setup:**

1. Install GridTracker 2 from [gridtracker.org](https://gridtracker.org/) (the v2 Electron rewrite has a single Windows installer — the older v1 with MariaDB is no longer required).
2. In IWC, open **Application Setup**.
3. In the **Application 4** card, set the **Command Line** to your installed path (default: `C:\Program Files\GridTracker2\GridTracker2.exe`).
4. Tick **Show** and click **Save**.
5. A **GridTracker** button appears in the top bar. Green = running, red = not running. Click it to launch.

**How it works with WSJT-X:** GridTracker reads WSJT-X's UDP feed independently — IWC doesn't forward anything to it. Make sure WSJT-X is set to **multicast** UDP (default `239.255.0.1:2237`) so IWC, JTAlert, and GridTracker can all subscribe to the same feed at once. If WSJT-X is set to unicast (`127.0.0.1:2237`), only one of the three apps will receive packets — this is a WSJT-X limitation, not a IWC one.

**No CAT integration is needed.** GridTracker is a passive listener; it doesn't talk to the radio at all. IWC still controls the radio, WSJT-X still drives QSOs, and GridTracker just paints the picture.

**GridTracker General settings** — the **Receive UDP Messages** block on the top-left of the General tab should be set to multicast `239.255.0.1` on port `2237`, matching WSJT-X.

![GridTracker General settings — multicast 239.255.0.1, port 2237 matching WSJT-X](pictures/Gridtracker_General_Settings.png)

**GridTracker Logging settings** — the **Logging** tab shows where GridTracker forwards finished QSOs. The default *App Log(s)* feed (`wsjtx_log.adi`) is enough for the WSJT-X → Log4OM ADIF path documented in §9.3 — no additional logger needs to be configured here unless you also want GridTracker to push QSOs to QRZ, ClubLog, HRDLOG, etc.

![GridTracker Logging tab](pictures/Gridtracker_Logging.png)

### 9.5 JS8Call

JS8Call controls the radio through IWC the same way WSJT-X does, so IWC keeps the COM port and JS8Call goes through it.

**Setup:**

1. Install JS8Call from [js8call.com](http://js8call.com/).
2. In IWC, open **Application Setup**. In the **Application 6** card, check the **Command Line** matches where JS8Call is installed (default: `"C:\Program Files\js8call\bin\js8call.exe"`), tick **Show** and click **Save**.
3. A **JS8Call** button appears in the top bar. Green = running, red = not running. Click it to launch.
4. In JS8Call, open **File → Settings → Radio** and set **Rig: Hamlib NET rigctl**, **Network Server: localhost:4532** and **PTT Method: CAT**. Click **Test CAT**; it should go green.
5. Under **Settings → Audio**, set **Input** and **Output** to the radio's **USB Audio CODEC**. IWC doesn't carry the audio: JS8Call sends it straight to the radio.

**No transmit audio?** Check that JS8Call's **Output** is still the USB Audio CODEC (a reinstall or a Windows update can change it), that the CODEC isn't muted or at zero in Windows **Sound settings**, and on the radio that **DATA MOD** is **USB** and **USB MOD Level** is above 0. Watch the ALC meter while transmitting.

### 9.6 Spot Map (PSK Reporter)

*New in v1.7.0-pre29.*

The Spot Map shows who hears you, and who you hear, on a world map and in a list, live from [PSK Reporter](https://pskreporter.info). It is made for a second monitor. Open it from **Menu → Receive → Spot Map** in any view, or **Spot Map** in the Classic page's menu bar; it opens in a new window.

![The Spot Map: a dark world map with the grey line shaded and Maidenhead grid squares, stations coloured for CQ, calling you, in QSO and 73 sent, lines back to your location, a Best DX box, the Bands panel, and a list of callsigns with band, SNR, distance and UTC time](pictures/Spot_Map.png)

**Your callsign and grid** come from WSJT-X (or WS, JTDX) over the UDP link in [9.1](#91-wsjt-x), so there is nothing to set up. If WSJT-X isn't running, the page asks for them once and remembers them in that browser. **Change callsign** at the top changes them. If you start WSJT-X after opening the page, or change its callsign, the page follows within 15 seconds.

**Your program must send spots to PSK Reporter.** In WSJT-X that is **Settings, Reporting, Enable PSK Reporter Spotting**. The map can show only what PSK Reporter has been told.

**The map:**

- **Orange**: stations that heard you. **Blue**: stations you heard. **Yellow**: you. Stations you decoded can also take a colour for what they are doing (below). **Colours** at the top changes any of them.
- Each station shows once, at its latest spot, with a line from you. Spots from the last 3 minutes are drawn bigger.
- **Short or long path** (*new in v1.7.0*): each line follows the great circle, the way a signal really travels, so on the flat map it curves. **Path** at the top draws them the **Short** way round the Earth (the start) or the **Long** way. PSK Reporter doesn't say which way a signal went, so pick the one you think it took. With **Long**, the tooltip also gives the long path distance; the list and Best DX stay short path.
- Hold the mouse over a dot for the callsign, band, mode, SNR and how long ago.
- **The grey line** (*new in v1.7.0-pre32*): the night side of the Earth is shaded, with a thin yellow line where the sun is rising or setting. Grey-line paths often open up along it. The ☀ marks where the sun is overhead. It moves with the time, and **Grey line** at the top hides or shows it.
- **States and provinces** (*new in v1.7.0-pre34*): zoom in and the borders of the US states, Canadian provinces, Australian states and the regions of Russia, Brazil, China, India, Indonesia and South Africa appear, with their abbreviations (TX, ON, NSW), then their full names as you zoom in further. **States** at the top hides or shows them.
- **Grid squares** (*new in v1.7.0-pre34*): **Grid** at the top shows the Maidenhead grid: fields (FN, IO) on the whole map, squares (FN31) as you zoom in, then subsquares (FN31pr) when zoomed right in. It starts off; the page remembers your choice.
- **One whole world** (*new in v1.7.0-pre33*): the map opens with exactly one world across the window, centred on you, and keeps it fitted when you resize the window or the right-hand side. On a very wide window, such as a wide second monitor, it zooms out a little so that everything from Svalbard down to Cape Horn fits top to bottom, so South Africa, Australia and South America are never cut off (*v1.7.0-pre34*). The map then repeats at the left and right edges, spots included. The mouse wheel and the **+** and **−** buttons zoom in small steps. Pan or zoom, and the page opens on that view next time. **World** at the top brings back the whole world.
- **No spots yet** (*new in v1.7.0-pre34*): while the page waits for the first spots, a notice on the map says so and why it can take a few minutes: stations that hear you send their spots to PSK Reporter in batches, usually every 5 minutes, and PSK Reporter allows one history query every 5 minutes, so **Heard me** loads first and **I heard** about 5 minutes later. If PSK Reporter has nothing for your callsign in the last 24 hours, the notice says that too, instead of leaving an empty world. Spots appear as soon as they arrive: **Heard me** when someone hears you transmit, **I heard** as soon as WSJT-X decodes a station whose grid is known (see **How quickly spots appear** below). PSK Reporter's history sometimes runs behind: it may know when you were last heard but send no spots. If it gives that time, the notice shows it.

**The list** (right-hand side): **Who**, **Band**, **SNR**, **Distance** and **Time UTC**, newest first. Click a column heading to sort by it, and again to reverse it. Click a row to go to that station on the map. **List** at the top hides or shows it.

**Best DX** (top of the right-hand side, *new in v1.7.0-pre32*): your furthest station each way, the one that heard you and the one you heard, with band, time and distance. It follows **Last** and a band picked in the band panel. Click one to go to it on the map. **Best DX** at the top hides or shows it. It needs your grid square, from WSJT-X or typed in.

**The band panel** (above the list, *new in v1.7.0-pre31*): how many stations heard you, and how many you heard, on each band, over the **Last** time you picked. The orange and blue bars make the busiest band easy to spot. A station heard on two bands counts on both, so the bands can add up to more than the totals at the top. Click a band to show only that band on the map, in the list and in the totals; click it again, or **All bands**, to see every band. **Bands** at the top hides or shows the panel.

Drag the bar between the map and the right-hand side to resize them.

**At the top:** the **UTC clock** (*new in v1.7.0-pre32*) shows the time from your PC's clock. **Show** picks both kinds, or only one. **Last** picks how far back (5 minutes to 24 hours). **Path** draws the lines the short or the long way. **km**/**miles** sets the distance units. All of these are remembered.

**How quickly spots appear** (*new in v1.7.0-pre34*):

- **I heard: within seconds.** IWC gets every decode from WSJT-X (or WS, JTDX) over the UDP link, so a station you decode goes on the map a second or two after the end of the period, without waiting for PSK Reporter. The top bar counts them, for example "WSJT-X decodes: 12". IWC needs the station's grid square to place it on the map. A station sends its grid in its CQ ("CQ K1ABC FN42") or in its first reply to someone ("W9XYZ K1ABC FN42"), and IWC remembers it. A station heard only in the middle of a QSO ("W9XYZ K1ABC -10") goes on straight away at an **approximate position**: the middle of its country, worked out from the callsign (JY4CH goes in the middle of Jordan). It is drawn as a **hollow, dashed ring** with a dashed line, its tooltip says "approximate position (from the callsign)", and the list shows its distance with a **~** in front. As soon as its real grid is known, from a PSK Reporter spot (for example, if it also heard you) or when IWC hears its grid later, it moves there and turns into a normal dot. Approximate stations never count for **Best DX**, because the middle of a big country says little about how far the signal went. This works only when the callsign comes from WSJT-X, not when you typed one in.
- **Heard me: in bursts, every few minutes.** Only PSK Reporter knows who heard you. Each station that hears you sends its spots to PSK Reporter in a batch, usually every 5 minutes, and the live feed passes them on within seconds. So orange dots arrive in bursts, with quiet gaps of a minute or more. That's normal, and pskreporter.info and other sites have the same delay.
- **Why another site can look faster.** Some sites, such as HamSpots, also take your decodes straight from your PC (through JTAlert or their own uploader) and mark them separately: HamSpots shows them as **S** and PSK Reporter's spots as **P**. Their **P** spots are as late as IWC's.
- **Only the WSJT modes are instant.** The instant "I heard" comes from WSJT-X's decodes: FT8, FT4 and the other WSJT modes. CW, RTTY and PSK31 spots reach the map only through PSK Reporter, from programs such as fldigi and CW skimmers that report to it, with the same batch delay. IWC's own CW and RTTY decoders don't add anything to the map, because a CW or RTTY signal doesn't say where the station is.
- With **Last** set to 5 minutes, the map thins out just before each burst. 15 minutes gives a steadier picture.

**What each station is doing** (*new in v1.7.0-pre34*): a station you decoded takes a colour for its last message, for 2 minutes after it. Then it goes back to blue.

| Colour | Shown as | Its last message |
|---|---|---|
| Yellow | **CQ** | CQ or QRZ: free to call |
| White | **Calling you** | your callsign is in it |
| Grey | **In QSO** | a QSO with someone else: wait for its 73 |
| Turquoise | **73 sent** | RR73, RRR or 73: free to call |

The list shows a short tag after the callsign (**CQ**, **You**, **QSO**, **73**), and the tooltip says who it is working, for example "In QSO with DL1ABC", so nothing depends on the colour alone. This needs WSJT-X (or WS, JTDX) connected over the UDP link; PSK Reporter doesn't say what a station was doing.

**Colours** (*new in v1.7.0-pre34*): click **Colours** at the top to change the colour of any kind of spot. Your colours are kept in that browser. **Standard colours** puts them back. All six colours are always listed. The four for what decoded stations are doing (calling CQ, calling you, in a QSO, sent 73) only show on the map when your callsign comes from WSJT-X; until then the box says so. The standard colours were picked to stay apart for people with red-green or blue-yellow colour blindness, as well as for normal sight.

**Calling a station** (*new in v1.7.0-pre34*): **double-click** a station you decoded, on the map or in the list, to call it straight away. A single click opens its popup with a **Call** button, which does the same. Either way, it does the same as double-clicking that station's last decode in WSJT-X's Band Activity: WSJT-X sets up the QSO and, if **Enable Tx** is on (or its settings turn it on), **starts transmitting** on the next period. If the station is **In QSO**, the button says "Call anyway": it's better manners to wait for its 73. A double-click calls an In QSO station too, so check its colour first. WSJT-X can answer only a decode still in its Band Activity window, and IWC won't send a call for a decode older than 30 minutes. If WSJT-X doesn't start calling, double-click the station in WSJT-X instead. Stations seen only through PSK Reporter have no Call button.

**Propagation and Lookup on the map** (*new in v1.7.1-pre5*): **Propagation** and **Lookup** at the top open those pages ([9.8](#98-propagation), [9.9](#99-callsign-lookup)) in a panel over the map, so they no longer need windows of their own. Drag a panel by its title to move it, and drag its bottom right corner to resize it. **Close** hides it. **Pop out** moves it to a window of its own, for another monitor; **Back to Spot Map** in that window puts it back in the panel. The page remembers which panels were open and where.

**Station details** (*new in v1.7.1-pre5*): **right-click** a station, on the map, in the list or in Best DX, and the **Lookup** panel opens with that station looked up: name, QTH, grid, distance and beam heading. If Lookup is popped out, its window looks the station up and comes to the front.

**Rotator setup** (*new in v1.7.1-pre5*): **Rotator setup** at the top opens the **Rotator** tab of Settings, to choose the rotator's COM port ([9.11](#911-rotator)). Once a rotator is set up, click a station for the **Turn rotator** buttons.

**Notes:**

- **History:** when the page opens it loads the last 24 hours. PSK Reporter allows one query about every 5 minutes, so "heard me" loads at once and "I heard" about 5½ minutes later.
- The page needs the internet for the map and the spots. It never touches the radio itself. The **Call** button asks WSJT-X to answer a station, and WSJT-X may then transmit.
- Left open on its own, the Spot Map keeps IWC running, like the main page does.
- Data from PSK Reporter by Philip Gladstone. Live spots come from mqtt.pskreporter.info, run by Tom Fanning M0LTE.

---

### 9.7 N1MM Logger+: click a call, and N1MM has it

*New in v1.7.0-pre35, for testing. Off unless you turn it on.*

In a contest, N1MM users pick calls from the band map: a click puts the call in the call-frame above the callsign box, and a double-click puts it in the callsign box. Now a call you click in the **CW Reader** ([§18](#18-cw-reader)) goes to N1MM's band map too. N1MM takes no callsign from other programs, but it does take spots, the way it takes them from CW Skimmer. So Icom Web Control can run a small spot feed for N1MM:

1. In Icom Web Control, open **Settings**, then **N1MM Logger+**. Tick **Turn on the spot feed for N1MM** and click **Save Settings**. The port is **7373** unless you change it. It starts within a few seconds, with no restart.
2. In N1MM, open the **Telnet** window and go to its **Clusters** tab. Click **Edit Favorites** and add `127.0.0.1:7373`, the host and port separated by a colon, as you would add `127.0.0.1:7300` for CW Skimmer. Put your callsign in **Logon with**. Choose `127.0.0.1:7373` from the list and click **Connect**. The Telnet window shows *Hello* with your call, and then the spots.
3. In the **CW Reader**, click a callsign. It goes to N1MM as a spot on the radio's frequency and mode, and the reader's status line says **Sent DL1ABC to N1MM**. It's in N1MM's band map: **double-click** it there and N1MM puts the call in the callsign box.

If N1MM also knows the radio's frequency, the call goes straight into the call-frame just above the callsign box, and the **space bar** pulls it in, with no double-click.

The calls are only clickable while the spot feed is on, and nothing is ever sent without your click. N1MM's Telnet window connects to one cluster at a time, so with **Pass on the DX cluster's spots too** ticked, the spots from the DX cluster in Settings ([§6.5](#65-dx-cluster)) come through the feed as well. Untick it if you don't use IWC's DX cluster. The feed only sends text to N1MM: it never touches the radio. **Allow N1MM on another PC** opens the spot feed to the network too: in N1MM use this PC's address instead of `127.0.0.1`.

If a spot shows in N1MM's Telnet window greyed out, N1MM's own filters stopped it: check the **Filters** and **Bands/Modes** tabs of the Telnet window (for example **Show only spots that are in call history**, or a mode or spot origin filter).

### 9.8 Propagation

*New in v1.7.1-pre4.*

The Propagation page shows the solar and band-condition figures from N0NBH's free feed at [hamqsl.com](https://www.hamqsl.com/solar.html), the numbers behind the familiar solar banner. It is made for a second monitor or a quick look. Open it from **Propagation** at the top of the **Spot Map** ([9.6](#96-spot-map-psk-reporter)); it opens in a panel over the map, and **Pop out** moves it to a window of its own. (*v1.7.1-pre5: it is no longer in the Menu or the Classic menu bar.*)

**The figures table** shows each figure, its value now, and a few words on what it means:

- **Solar flux (SFI)**: higher is better for the high bands. Under 80, 10 m and 12 m are mostly closed; over 170, 10 m and even 6 m F2 are possible.
- **K index** and **A index**: how disturbed the Earth's magnetic field is. Low is quiet; a K of 5 or more is a storm (G1 to G5), which hurts HF, especially on polar paths.
- **X-ray**: the sun's X-ray class. An M or X flare can black out HF on the daylit side for minutes to hours.
- **Sunspots**, **Solar wind** (km/s), **Bz** (nT; strongly southward, below −5, makes storms likelier) and **Noise** (N0NBH's estimate of the band noise, in S units).
- **MUF**, when the feed has a figure.

**HF band conditions** gives N0NBH's Good, Fair or Poor for each group of bands, by day and by night. **VHF** says whether aurora or sporadic E is open. These are N0NBH's estimate for the whole world, not for your path, so treat them as a guide. The words are always written out as well as coloured.

**How fresh it is:** the line under the title gives the time N0NBH updated the figures and when IWC fetched them. N0NBH updates the feed every few hours. IWC fetches it at most once an hour, however many windows are open, and the page checks for new figures every 15 minutes. **Refresh** at the bottom asks again straight away, but you still get the hour-old copy until the hour is up.

**Notes:**

- The PC running IWC needs the internet. If it can't reach hamqsl.com, the page says so, keeps showing the last figures it had, and tries again.
- The page never touches the radio. Left open on its own, it keeps IWC running, like the main page does.
- Figures by Paul Herrman N0NBH, hamqsl.com.

### 9.9 Callsign Lookup

*New in v1.7.1-pre4.*

The Callsign Lookup page tells you who a station is and where to point the beam. Open it from **Lookup** at the top of the **Spot Map** ([9.6](#96-spot-map-psk-reporter)); it opens in a panel over the map, and **Pop out** moves it to a window of its own. **Right-click** a station on the Spot Map to look it up straight away. (*v1.7.1-pre5: it is no longer in the Menu or the Classic menu bar.*)

Type a callsign and press **Look up** (or Enter). You always get, with no account and no internet:

- the **country**, from the callsign's prefix (AD1C's cty.dat, the same table the Spot Map uses);
- the **distance** and the **beam heading**, short path and long path, from your grid square.

With a callbook set up you also get the operator's **name**, **QTH**, state and county, **grid square**, **CQ and ITU zones**, **QSL via**, and whether they use **LoTW** and **eQSL**. The distance and heading then use the station's own grid instead of the middle of its country, and the page says which it used. Street addresses, e-mail addresses and photos are left out on purpose.

The last ten callsigns you looked up are listed under the box; click one to look it up again. Another page can open a lookup straight away with `/lookup?call=G4ABC`.

**Setting up a callbook:** open **Callbook login** at the bottom of the page. Choose **HamQTH** or **QRZ.com**, type your user name and password for that site, and press **Save and test**. The page says whether the callbook accepted the login.

- **HamQTH** is free: sign up at [hamqth.com](https://www.hamqth.com/).
- **QRZ.com** gives the full record only with its XML Logbook Data subscription. Without one it gives only the name and country, and the page says so.
- To change only the callbook or the user name, leave the password blank: the saved one is kept for the same callbook and user. Choose **None** to stop using a callbook; that forgets the login.

**Your grid** (also under **Callbook login**) is where the distance and heading are measured from. If you leave it blank, IWC uses the grid from WSJT-X if it is running, or the station you typed on the Spot Map.

**Notes:**

- The login is kept on this PC in a file of its own (callsign-lookup.json in IWC's settings folder) and is only ever sent to the callbook you chose. The page never shows the password again.
- Each answer is kept for a day, so looking the same station up twice asks the callbook once. IWC asks the callbook one question at a time.
- If the PC can't reach the callbook, the page says so and still shows the country, distance and heading.
- The page never touches the radio. Left open on its own, it keeps IWC running, like the main page does.

### 9.10 QSO Recorder

*New in v1.7.1-pre4.*

The QSO Recorder records what the radio receives to .wav files on this PC. Open it from **Menu → Receive → QSO Recorder**, or **Recorder** in the menu bar; it opens in a new window.

Type the other station's call in **Their call** if you like, and press **Record**. The page shows the time so far and the received audio level. Press **Stop** when the QSO is over.

- The level bar should sit in the middle, marked **good**. **quiet** or **no audio** means the radio's USB audio level is too low or the audio isn't reaching the PC; **clipping** means it is too loud. The radio's USB audio output level sets it, the same level WSJT-X uses.
- It listens to the same recording device as the CW Reader, the **Audio input device** in Settings → CW Reader ([§6.7](#67-cw-reader)). If that isn't set, the page says so when you press Record. The CW Reader and the RTTY tuner can run while you record.
- It records only what you receive, never your own transmit audio.

Each file is named from when it started, the frequency, the mode and the call, for example `2026-12-03_143205Z_14.205MHz_USB_G4ABC.wav`. A call with a slash is saved with a dash (EA8-G4ABC), because file names can't hold a slash.

Your recordings are listed under the Record button, newest first. Play one in the page, **Download** it, or **Delete** it: click **Delete**, then click again within four seconds to make sure. The recording in progress can be played but not deleted.

**Notes:**

- The files are in **Music\Icom Web Control Recordings**, shown at the bottom of the page. They stay on this PC.
- A recording stops by itself after 2 hours, or if the disk fills.
- When the folder passes 5 GB, IWC deletes the oldest recordings when you start a new one. Move any you want to keep somewhere else.
- The files are mono, 48 kHz, 16-bit: about 5.5 MB a minute.
- Another page can fill in the call with `/recorder?call=G4ABC`.
- Left open on its own, the page keeps IWC running, like the main page does.

### 9.11 Rotator

*New in v1.7.1-pre4. Tested by Rick W2JAZ on a Yaesu G-800DXA (2026-12-06).*

The Rotator page shows where your beam points and turns it, through a **Yaesu GS-232A or GS-232B** rotator controller on a COM port, or a box that copies one (ERC and many other rotator interfaces). Open it from **Menu → Setup → Rotator** in any view (*moved in v1.7.1-pre5*), or **Rotator** in the Classic page's menu bar; it opens in a new window.

**Setting it up:** open **Settings** and its **Rotator** tab (*new in v1.7.1-pre5*), or press **Rotator setup** on the Spot Map, or the **Settings, Rotator** link under **Setup** on the Rotator page. Choose the controller's **COM port** and **baud rate** (GS-232 is usually 9600) and press **Save rotator port**. It saves at once; you don't need **Save Settings**. Close PSTRotator, HRD Rotator or any other program using that port first. The radio's own CAT port is greyed out and can't be chosen. Then type **Your grid** under **Setup** on the Rotator page, for headings to a callsign; it is shared with the Callsign Lookup page.

Saving only reads the heading. **The rotator turns only when you press a Turn button**, or when you call a station with **Turn the beam when I call a station** ticked (below).

- The compass shows the beam heading as a white needle, and where it is turning to as a dashed orange line. The heading is read once a second.
- **Turn to**: type a bearing (0-359, or a compass point such as NE) and press **Turn**, or press one of the eight compass point buttons.
- **STOP** (or the Esc key anywhere on the page) stops the rotator at once.
- **Point at a station**: type a callsign and press **Find heading**. The page shows the country and distance, and two buttons: **short path** and **long path**. Press one to turn. With a callbook set up ([§9.9](#99-callsign-lookup)) the heading uses the station's own grid; without one, the middle of its country.

Once a rotator is set up:

- The Callsign Lookup page has **Turn rotator** and **Long path** buttons on each result.
- Each DX spot in the DX Spots list has a small compass button beside the callsign. It opens the Rotator page with that station's headings; press short or long path there to turn.
- On the **Spot Map**, click a station's dot for **Turn rotator** and **Long path** buttons. Its hover text shows the beam heading, short and long path, with or without a rotator.
- Click any empty part of the Spot Map for the same buttons, with the heading to that spot on the map. Use it for a station that isn't on the map, or to aim at the right part of a big country when a station only has an approximate position (a dashed ring).
- **Turn the beam when I call a station** *(new in v1.7.1-pre6)*: a tick box in **Settings, Rotator**, off by default. When it's ticked, calling a station from the Spot Map (a double-click on the map or in the list, or the popup's **Call** button) turns the beam to the short-path heading once the call has gone to WSJT-X. The status line says "Turning the beam to N° X." A single click never turns it.

**Notes:**

- IWC sends only three GS-232 commands: **C** (read the heading), **M** (turn to a heading) and **S** (stop).
- The port and baud rate are kept in rotator.json in IWC's settings folder. Choose **None** to turn rotator control off and free the port.
- *(New in v1.7.1-pre13)* IWC's log says when the controller stops answering or the port can't be opened, and when it answers again. If the Rotator page stops showing a heading, look there: usually another program (a logger's rotor control, HRD Rotator, PSTRotator) has taken the COM port.
- If the controller doesn't answer, the page says so: check it is switched on, the cable, and the baud rate.
- On a 450° rotator, a heading in the overlap is shown as the compass heading it points at.
- Another page can open the Rotator page for a station with `/rotator?call=G4ABC`. It shows the headings; it never turns by itself.

## 10. Meter Calibration

The calibration page lets you adjust the scale of each meter gauge to match your radio's actual output. This is useful if the meter readings seem inaccurate.

Access calibration from **Meter Calibration** in the navigation bar.

![The Meter Calibration page: a live gauge and its raw-to-display point table for each meter](pictures/Calibration.png)

Each meter gets its own column — a live gauge at the top, then the table of calibration points below it. The **Raw:** and **Calibrated:** readings above each table show what the radio is sending right now and what your table turns it into, so you can watch the effect of a change as you make it. The path to the file your work is saved in is shown at the top of the page.

**How calibration works:**

Each meter has a table of calibration points. Each point maps a **raw value** (the number the radio sends) to a **display value** (what is shown on the gauge).

For example, the S-meter might have points like:
- Raw 0 → S0
- Raw 120 → S9
- Raw 200 → S9+20dB

The gauge interpolates between points to produce smooth readings.

> **Important — where each number comes from.** The gauges and value badges on the calibration page (the needle, the **Power Out X.XW** badge, the S-unit label, and so on) are the app's *output*: it produces them by running the raw value through the **current** calibration curve. They are **not** the numbers you record. To make a calibration point you pair two things:
>
> - the **raw value** — read from the **`Raw:`** indicator on the page (the number the radio sends, before any calibration); and
> - the **true value** — read from the **radio's own meter or display** (or an external reference, such as a wattmeter into a dummy load).
>
> Copying the page's own gauge reading back into the table calibrates the app against itself and achieves nothing. Always take the true value from the radio, never from IWC's gauge.

**Editing calibration:**

1. To add a point: click **Add Point**, then enter the raw and display values.
2. To delete a point: click the **×** button next to it.
3. To test: click the **TX** button on the calibration page to transmit a test signal and watch the meters respond in real time.
4. Click **Save Calibration** when finished.
5. Click **Reload From File** to discard unsaved changes.

Calibration is saved to `%APPDATA%\MM5AGM\Icom Web Control\calibration.user.json`.

**Per-model defaults:** IWC ships a default calibration table for each supported radio (`calibration.default.IC-7300.json`, `calibration.default.IC-7300MK2.json`) in the installation folder. On first launch your `calibration.user.json` is created by copying the default for whichever radio you have configured. These defaults are starting points typed by hand, not measurements; if you calibrate your own radio (especially the S-Meter) and would like to help, please share your `calibration.user.json` on [Discussion #3](https://github.com/mm5agm/Icom_Web_Control/discussions/3), or use the **✉ Email calibration to developer** button on the Meter Calibration page. Contributions are folded into the per-model defaults shipped with future releases: every operator's measurements are kept separately and the shipped table is the **median** across all of them, so one unusual radio cannot drag the default off, and the more people who send theirs in the better the starting point gets for everybody.

> **Changing radio model later:** if you switch to a different radio in Settings, your existing calibration is **not** automatically reset to the new model's defaults — your custom values stay in place. If you want a fresh start tuned for the new radio, open the **Meter Calibration** page and click the **Reset to Defaults** button. It rebuilds your calibration from the shipped defaults for whichever radio you currently have configured.

### 10.1 Calibrating the S-Meter (receive)

The shipped default is a starting point. Your individual radio may differ by 1–3 S-units. Here is how to calibrate it against your own rig without needing test equipment.

**Before you start — three things to check:**

1. **The RF/SQL control must be acting as RF Gain — not Squelch.** The IC-7300's [RF/SQL] control can be configured to act as RF Gain, Squelch, or an auto blend of the two. The S-meter responds to **RF Gain** (which actually attenuates the received signal); it does NOT respond to squelch (which only changes the audio-gating threshold). **If you try to calibrate while the control is acting as squelch, IWC's reading will not track the rig's display and the calibration will be wrong.**

    Set it via **MENU → SET → Function → RF/SQL Control → "RF"** so the control is RF Gain in all modes.

2. **Use the RF GAIN control.** The IC-7300's [AF·RF/SQL] is a single concentric knob — the outer ring is AF (audio level) and the inner ring is RF/SQL. Turn the **inner RF/SQL ring** to vary RF Gain while calibrating; leave the outer AF ring alone.

3. **Provide a steady signal.** Easiest: connect a **dummy load** to the antenna socket — the receiver picks up internal background noise which is stable and predictable. Alternatively, tune to a strong stable broadcast station or beacon.

**The procedure:**

1. Open the **Meter Calibration** page on IWC. Watch the **Raw** indicator above the S-Meter row — it updates live.
2. Turn the RF GAIN (inner RF/SQL ring) **fully clockwise** — maximum RF gain. The rig's S-meter will read its highest value with this signal source. Note the IWC Raw value and the S-unit the rig is showing. Click **Edit** on the matching row in the calibration table (or **Add Point** if no row matches) and enter the raw value alongside the S-unit the rig displays.
3. **Slowly turn the control anti-clockwise.** Both the rig's S-meter AND IWC's Raw value will drop together — that's RF Gain actually attenuating the signal in the RF/IF stages, not just changing what's shown.
4. When the rig's S-meter reaches each labelled S-unit boundary (S9 → S7 → S5 → S3 → S1 → S0), pause and update the corresponding row in the calibration table with the IWC Raw value at that point.
5. Repeat down to S0 (or as far as the control will go).
6. Click **Save Calibration**.
7. **Look at the gauge.** The needle should now move to the correct S-unit position as you adjust the signal. Walk the control through one more time to verify IWC tracks the rig at each S-unit.
8. After you're finished, return the control to fully clockwise (max RF gain) for normal listening.

**Sharing your data.** If your calibration result is meaningfully different from the shipped default, please copy your `calibration.user.json` to [Discussion #3](https://github.com/mm5agm/Icom_Web_Control/discussions/3). Multiple submissions per model are averaged into improved shipped defaults in future releases.

### 10.2 Calibrating the Power meter (transmit)

The power meter on IWC reads the radio's transmitted RF power. To calibrate it, you transmit at known power levels and record the raw values IWC sees.

![The Power panel on the Meter Calibration page. The live Raw indicator (ringed) is the whole number you read while transmitting; the Raw Value column below it is where you type that number, with the known watts going in the Radio Value column alongside.](pictures/Calibration-Power-Annotated.png)

**Before you start:**

- Have a **dummy load** connected — not an antenna, since you'll be transmitting briefly at various power levels.
- Decide the band and mode you want to calibrate on — CW gives the cleanest carrier for short test transmits; SSB into a dummy load with mic gain low also works.

**The procedure:**

1. Open the **Meter Calibration** page on IWC. The Power row's **Raw** indicator (just above the Raw Value column) updates only during transmit, and is always a **whole number**.
2. Set the radio's RF Power to a low value (e.g. 5 W) via the radio's RF POWER control or IWC's slider.
3. Press the PTT or use IWC's TX button briefly — long enough for the meter to stabilise (about a second).
4. Note the whole-number **Raw** value IWC shows. Release PTT. In the calibration table, type that number into the **Raw Value** box and the known power into the **Radio Value** box (for example `Raw Value = 83`, `Radio Value = 25`).
5. Increase RF Power to the next test point (e.g. 10 W → 25 W → 50 W → 100 W for the IC-7300).
6. Repeat brief transmits at each level and record the raw values.
7. Click **Save Calibration**.

> **Get the two columns the right way round.** The **Raw Value** is the whole number IWC reports; the **Radio Value** is the watts you set on the rig. Don't put watts in the Raw box.
>
> **Every higher power must give a higher Raw.** More output always drives the meter reading up, so your raw numbers must *increase* with the power. If 25 W ever shows a *lower* raw than 10 W, two readings have got crossed — redo that pair. This is the single most common power-calibration mistake, and it makes the gauge read backwards.

For a quick sanity check after saving: transmit at a known power and watch IWC's power gauge — the needle should sit on the correct watts label.

### 10.3 Other meters

The same general approach applies to the other meters (SWR, ALC, Compression, Id, Vd), but the techniques differ:

- **SWR**: vary the antenna mismatch in known steps (a known-load or a controllable mismatch box).
- **ALC**: speak into the mic and adjust MIC GAIN to walk the ALC reading through known points.
- **Compression**: enable the Speech Processor and walk the COMP level.
- **Id / Vd**: PA drain current and supply voltage vary with RF power output and band — calibrate alongside Power.

These are lower-priority for most users than the S-Meter and Power calibrations. (The IC-7300 has no PA temperature meter over CI-V, so there is nothing to calibrate there.)

---

## 11. Diagnostics

Access the Diagnostics page from the navigation bar. It is primarily used when something is not working as expected.

**Start fresh test log / Download test log** — if I have asked you for a log, click **Start fresh test log**, do the test on the radio, then click **Download test log**. You get just the part of the log written since you clicked Start — not the whole day — as a file you can drag straight into the GitHub issue or discussion. **Download the full log**, underneath, gives you everything.

**Band scope delivery** — the panel at the top of the page, always visible. It shows how many spectrum sweeps per second are actually reaching IWC from the radio, measured over the last three seconds, along with the number of sweeps assembled and discarded since the app started.

If the radio has *refused* to send scope data, the panel reads **Blocked** instead of a rate and prints the reason in place of the counters — which in that state are all zero and tell you nothing. On the original IC-7300 that reason is nearly always the baud rate; see §15.7.

About **4 sweeps per second is normal over USB**, and there is nothing to fix if that is what you see. The radio does not send a sweep as one block — it splits it into 11 CI-V segments and paces them roughly 21 ms apart, which occupies about 89% of the time between sweeps. The CI-V baud-rate setting makes no difference to this; 19200 and 115200 measure the same.

That figure is the answer to a question operators ask often: **why the radio's own waterfall shows CW when IWC's does not.** The radio draws its scope internally with no cable in the way. IWC gets about four frames a second, and a dot at 20 WPM lasts around 60 ms, so it can fall between sweeps entirely. It is a sampling limit, not smoothing.

A rate well below 4/sec, or a discard count climbing steadily, is worth reporting — that is bus contention rather than the normal pacing.

**PC and IWC load** — the panel under Band scope delivery, always visible. **PC** is how busy the whole computer is, and **IWC** is IWC's own share. **Wait** is how long IWC's work waits for its turn to run: a few milliseconds is normal. Over 2 seconds means IWC isn't getting time to run, and pages freeze, even though the radio and the cable are fine. Underneath is a list of every freeze, busy spell (the PC over 90% for 10 seconds) and sleep since IWC started, with the time of each, and every time IWC's radio poll got stuck. **If IWC froze or went slow, click Copy to clipboard and paste it into the GitHub issue or discussion.** The same lines are in the log. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))

**COM Ports button** — Opens a list of all serial ports currently detected on your PC. Use this if you are unsure which port the radio is connected to.

**CAT Status JSON button** — Opens a live JSON view of every radio parameter the app knows about. Useful when reporting a bug.

**Live Meter Readings table** — Shows the most recent raw value (0–255) received from the radio for each meter, alongside the CAT command used to request it and the time it was last updated. Rows flash yellow when a new value arrives. High SWR raw values are highlighted in orange.

**SignalR Event Log** — A scrolling log of every radio state update received over the websocket connection, with millisecond timestamps. Use the filter dropdown to narrow the log to a single property (e.g., SWR, Power, S-Meter). The **Pause** button freezes the log so you can read it; **Clear** empties it; **Save…** downloads the current log as a text file.

**About-page Diagnostics block** — the **About** page in the navigation bar has a separate Diagnostics block with a one-click **Copy diagnostics** button. The block lists IWC version, radio model, COM port, browser, .NET runtime, operating system, plus the **CPU model + logical core count** and **total physical memory** of the host PC. Paste the block when reporting a bug so it's clear whether you're running on hardware that can comfortably drive radio polling + the CI-V scope + spectrum render, or whether resource pressure might be a factor.

---

## 12. Using the App on a Tablet or Phone

The app is designed to work well on tablets and phones.

1. Make sure the **Network Interface** in Settings is set to `0.0.0.0 (all interfaces)`.
2. Note the network URL shown on the Settings page (e.g., `http://192.168.1.42:8080`).
3. Open that URL in the browser on your tablet or phone.
4. For the best experience on a tablet, use the browser's **Add to Home Screen** option to create a shortcut.

**Touch-friendly frequency tuning:**

On touch devices, tap a digit in the frequency display to select it (it highlights). Two buttons appear — **▲** (increase) and **▼** (decrease) — which you can tap to adjust that digit.

---

## 13. Keyboard Shortcuts

### Main page shortcuts

The main page — Classic and the Experimental UI — answers single keys, so the radio can be run without the mouse. Press **?** (or **h**) for the full list on screen. The keys are the same as Yaesu Web Control's, so moving between the two apps keeps the same fingers. Shortcuts are ignored while you are typing in a text field, and browser chords such as Ctrl+F are never taken over. If you have set a **transmit key** in Settings, no shortcut acts on that key.

| Key | What it does |
|---|---|
| **g** | Open the frequency keypad for the active VFO |
| **j / ←** and **i / →** | Frequency down / up 100 Hz (**Shift**: 1 kHz, **Alt**: 10 kHz) |
| **[ / ]** | Frequency down / up 1 Hz (**Shift**: 50 Hz) |
| **Shift + Alt + j / i** | Tune to the previous / next DX spot |
| **n** | Switch the active VFO (A ↔ B) |
| **N** | Copy VFO A to B |
| **m** | Open / close the memories panel |
| **b / B** | Previous / next band |
| **l**, **u**, **c**, **a**, **q**, **d** | LSB, USB, CW, AM, FM, DATA-U |
| **C** (or **Alt + c**), **Alt + d** | CW-R, DATA-L |
| **p / P** | Narrower / wider IF width, one step |
| **/** | Next filter slot (FIL1 → FIL2 → FIL3) |
| **z / Z** (or **> / <**) | Narrower / wider spectrum span (**Alt**: narrowest / widest) — while the scope is showing |
| **w / W** | Spectrum vertical range −/+ 1 dB (**Alt**: 10 dB) |
| **s** / **S** | Hold / release the spectrum; reset the vertical range to 60 dB |
| **D** / **@** | Open / close the DX Spots list; open the DX Watch list |
| **x** / **y** | Show / hide the VFO B panel; the S-meter history strip |
| **f / F** | Full screen |
| **? or h** / **Esc** | Open the shortcut list / close it, a dialog, or full screen |

### Mouse and other keys

| Key / Action | Result |
|---|---|
| **F** | Enter full-screen mode |
| **Esc** | Exit full-screen mode |
| Mouse wheel (on spectrum) | Tune that panel's VFO by the current tuning step (1 kHz until you change it — see §5.4) |
| Right-click (on spectrum) | Open the tuning-step menu, 1 Hz to 1 MHz, current step ticked |
| Click on spectrum | Tune VFO A to the clicked frequency |
| **Tab** (in band buttons) | Move focus into the band button group |
| **← / →** (in band buttons) | Move to the previous/next band and switch immediately |
| Numeric entry button (**⑁**) next to MHz | Open the on-screen frequency keyboard for that VFO |
| **0–9** (frequency keyboard open) | Type the digit at the cursor position |
| **← →** (frequency keyboard open) | Move the cursor left or right |
| **Backspace** (frequency keyboard open) | Clear the current digit and move cursor back |
| **Delete** (frequency keyboard open) | Clear all digits |
| **↵ Enter** (frequency keyboard open) | Send the entered frequency to the radio |
| **Esc** (frequency keyboard open) | Close the keyboard without changing frequency |
| **Esc** (Memory panel open) | Close the Memory panel |

**Frequency display — changing the value digit by digit.** Every VFO frequency display is a "digit-pickable" control. You select a digit (it highlights yellow), then step it up or down. Three input methods reach the same set of actions, so pick whichever suits you:

| Input | Action | What happens |
|---|---|---|
| **Click** a digit | Select | That digit highlights yellow. The next step / arrow / button action acts on it, and that digit also becomes the spectrum mouse-wheel tuning step for this VFO (§5.4). |
| **Mouse wheel** over a digit | Select + step | Wheels up = +1, wheels down = −1 on the digit under the cursor. |
| **Tab** into the freq display | Focus the display | A blue outline appears around the whole display. Now the keyboard keys below act on it. |
| **ArrowUp** / **ArrowDown** | Step selected digit by ±1 | If no digit is currently highlighted, the first press just highlights the kHz digit (4th from the right) — a second press then steps it. This avoids accidentally changing a digit you can't see is selected. |
| **PageUp** / **PageDown** | Step selected digit by ±10 | Carries propagate up — "9 + 1" rolls over into the next digit left. |
| **ArrowLeft** / **ArrowRight** | Move the selection cursor | Highlights the digit to the left / right. Does not change the frequency. |
| **Home** | Jump to the most-significant digit | Selection moves to the **leftmost** digit (tens of MHz). |
| **End** | Jump to the least-significant digit | Selection moves to the **rightmost** digit (Hz). |
| **▲ / ▼** buttons | Step the selected digit by ±1 | Only visible if Settings → Accessibility → **Show frequency up/down arrow buttons** is on. A click does the same as one ArrowUp / ArrowDown. If no digit is selected, the first click auto-selects the kHz digit and steps it in one go (buttons are a deliberate action — unlike the keyboard, they don't need a "show me the cursor" first press). **Press and hold to repeat** the same step every 500 ms until released — mouse, touch, and keyboard (Enter/Space) all work. |
| Click anywhere outside the display + arrow buttons | Deselect | The selection is cleared; the next ArrowUp will start over with the "first press picks the kHz digit" behaviour. |

A few extra notes:

- **Click-tuned changes are debounced** — when you stop wheeling / pressing for ~600 ms, the new frequency is sent to the radio. Holding ArrowUp for a sustained step (autorepeat) works fine; it sends one CAT command per ~600 ms of stillness rather than one per keystroke.
- **Selection persists** across polling cycles — you can press ArrowUp repeatedly and the selection stays on the same digit. The radio's confirmation of one step doesn't blow your selection away.
- **The selected digit highlights yellow** when an actual digit is selected. The whole display also gains a blue focus ring when it has keyboard focus (e.g. you tabbed into it).

**Browser zoom — make everything bigger or smaller.** IWC is a web page, so it honours your browser's standard zoom keyboard shortcuts. This is the easiest way to make controls more readable on a high-resolution monitor or to fit more on a small tablet screen:

| Key | Result |
|---|---|
| **Ctrl + +** (Ctrl and plus / equals) | Zoom in — make the whole page larger |
| **Ctrl + −** (Ctrl and minus) | Zoom out — make the whole page smaller |
| **Ctrl + 0** (Ctrl and zero) | Reset to 100% — back to the default size |
| **Ctrl + mouse wheel** | Smooth zoom in or out (over the page anywhere except the spectrum, which uses the wheel for tuning) |

The browser remembers your zoom level per site, so once you've set it, every IWC session opens at that size until you change it. Worth setting once if the default text is too small (or too large) for you — and especially worth knowing about for partially-sighted operators who don't otherwise know browsers can do this.

---

## 14. Troubleshooting

### 14.1 Reporting a bug

The fastest way to get a bug fixed is a good report. IWC has three features that work together to make this easy.

**1. The Diagnostics block on the About page.** Click **About** in the top navigation bar. The page shows app information, useful resource links, and a **Diagnostics** block — a single small text block listing:

- IWC version and release date
- Radio model and selected band plan
- Serial port and baud rate
- Current radio connection state
- Band scope state — whether it is on, how many sweeps have arrived, how many were dropped, and how long ago the last one was
- DX cluster host and your cluster login callsign (if configured)
- Browser and version
- .NET runtime version and Windows version
- The firmware versions of my bench radio (so you can compare against yours — see below)

That gives me everything needed to reproduce your setup — including a callsign so I know who I'm talking to.

**If you are on a pre-release, the version tells me so.** A pre-release shows its full label — `1.0.6-pre4` rather than just `1.0.6` — in the Diagnostics block, in the title bar and on the system tray icon. Earlier pre-releases did not: pre1, pre2 and pre3 all called themselves "1.0.6", so a report could not say which of the three it came from. Quote the version exactly as it appears.

**Radio firmware versions worth knowing.** Above the Diagnostics block on the About page there's a section titled **Developer's tested radio firmware** that lists my bench radio firmware values. Some IWC behaviours can depend on the radio's firmware version, because Icom has both added CI-V commands and changed the behaviour of existing ones between firmware releases. If you're hitting a CI-V-related bug, comparing your firmware against the listed values quickly tells you whether a firmware difference might be involved. To read your own firmware on an IC-7300 MkII: **MENU → SET → Others → Information → Version** on the radio's front panel. Include any firmware mismatch in your bug report.

This is what my radio was on when v1.1.0 was released (the About page always shows the values for the version you are running):

| Component | Developer's IC-7300 MkII |
|---|---|
| Main CPU | 1.02 |
| Front CPU | 1.01 |
| DSP Program | 1.01 |
| DSP Data | 1.00 |
| FPGA | 1.01 |

If yours is behind, updating the radio is the first thing to try — the firmware is on Icom's support site (IC-7300MK2 → Firmware) and goes in via the SD card; back your settings up to the card first. A firmware update can reset the radio's CI-V settings, so if the scope stops streaming afterwards, re-check **CI-V USB Port** and **CI-V USB Baud Rate** — the CI-V address itself needs no attention, as IWC detects it. If yours is *ahead* of this table, say so in the report: it means Icom has released something I have not tested against yet.

![The About page — version + release date at top, Resources section, Diagnostics block with the user's environment summary, and the Copy diagnostics + Report a bug buttons that send everything straight into a GitHub bug-report form](pictures/AboutPage.png)

**2. Report a bug button** *(recommended)*. Right below the Diagnostics block. Clicking it opens a pre-filled bug-report form on GitHub in a new browser tab. The new tab takes a second or two to load while it negotiates with GitHub — be patient, don't keep clicking. Once it lands you'll see the form with the Diagnostics section already populated; you only need to type a description of what went wrong and, ideally, the steps to reproduce. Submit when ready.

![GitHub new-issue page after clicking the Report-a-bug button — the bug-report template is selected and the Diagnostics section is pre-filled](pictures/GitHubCreateIssue.png)

If you're not already signed in to GitHub, you'll be asked to sign in first — GitHub then brings you back to the form with the diagnostics still intact. You'll need a (free) GitHub account; new operators can sign up at https://github.com/signup in about a minute.

**3. Copy diagnostics button**. The alternative path for anyone who'd rather paste the diagnostics somewhere else — an email to me (mm5agm@outlook.com), a GitHub Discussion, etc. Clicking it puts the same diagnostics block onto your clipboard; you can then paste with Ctrl+V into wherever you're writing.

**Going to GitHub manually?** When you click **New issue** on the GitHub Issues page, you'll be offered a template picker — pick **Bug report** and the new-issue editor pre-fills with a structured skeleton: *Describe the bug · Steps to reproduce · Expected behaviour · Actual behaviour · Diagnostics · Screenshots / logs · Anything else*. Fill in each section as best you can. Paste the diagnostics block into the **Diagnostics** section. (The **Report a bug** button does all of this automatically — recommended.)

If you've got an F12 → Console error message, paste that into the **Screenshots / logs** section too — JavaScript errors are often the smoking gun for UI bugs that don't reproduce in the backend logs.

**Attaching a log file.** For anything involving the radio connection, CAT commands, or rigctld (WSJT-X, Log4OM, etc.), the backend log is usually more useful than a screenshot. IWC writes one log file per day to `%APPDATA%\MM5AGM\Icom Web Control\logs\iwc-YYYYMMDD.log` — paste that path into Windows Explorer's address bar, find the file covering when the problem happened, and attach it to your GitHub report in the **Screenshots / logs** section. GitHub's attachment picker doesn't always accept a `.log` extension — if the upload fails, rename it to `.txt` or zip it first.

A **Feature request** template is also available for ideas / improvements rather than bugs.

> Please report on **GitHub**. GitHub Issues stay open until fixed and closed when resolved, with the conversation preserved — far easier to track than an email thread. See the [Issues page](https://github.com/mm5agm/Icom_Web_Control/issues).

### 14.2 Common problems

**Start-up panel stays on "Initializing radio, please wait…"**

The radio is not answering on CI-V. IWC keeps retrying, so it clears itself the moment the link comes up.

- **Check the USB cable at both ends.** A cable that has worked loose at the radio is the commonest cause of all, and it looks identical to every other fault.
- Check that the radio is powered on.
- Check the COM port in Settings. The **Open Settings to choose the port or find the radio** link in the "Radio not connected" banner takes you straight to the port list; **Find my radio** there will locate the radio and correct the port and speed for you. **Diagnostics → COM Ports** shows the same list.
- Check the baud rate in Settings. On the **original IC-7300** it must match the radio's **MENU → SET → Connectors → CI-V → CI-V USB Baud Rate** — that is the USB port's own setting, and the plain **CI-V Baud Rate** below it belongs to the round [REMOTE] socket and has no effect on a USB connection. (If that item offers you only 4800/9600/19200/Auto, it *is* the [REMOTE] one — see [§15.7](#157-i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).) Easier: press **Find my radio**, which reports the speed the radio actually answered at. The **MkII has no CI-V USB Baud Rate menu at all**, so there is nothing to match: set Settings to **19200** and ignore the radio's **CI-V Baud Rate**, which is the [REMOTE] socket's.
- **The CI-V address is not something to check** — IWC detects it, by asking on the CI-V broadcast address at connect and using whichever address replies. Some radios ignore the broadcast question, so if nothing answers IWC asks again at each model's default address (`B6` for the MkII, `94` for the original IC-7300, `88` for the IC-7100, `A2` for the IC-9700). There is no box for it in Settings.
- Click **Test Connection** in Settings.
- If IWC knows *why* it cannot connect — a COM port that is not present, for instance — the panel says so and offers a link to Settings instead of spinning.

**"Radio not connected" — what the banner is telling you**

When IWC cannot reach the radio it shows a yellow banner across the top of the main page with the reason. It is worth reading the exact wording, because the three messages mean quite different things:

| The banner says | What it means | What to do |
|---|---|---|
| *"COMx **isn't there**. … Ports available now: …"* | Windows has no such port: the radio is off, its USB cable is out, or the port number is wrong. The list that follows is what your PC actually has. | Pick one of the listed ports in Settings. If the list is empty or has nothing radio-shaped in it, install Icom's USB driver — the original IC-7300 needs it before Windows creates a port at all. |
| *"COMx **is in use by another program**"* | The port exists, but Windows refused it because another program has it open. | Close whatever else is talking to the radio — WSJT-X in direct CAT mode, Ham Radio Deluxe, N1MM, Omni-rig, or a second copy of IWC. See §15.2 on port sharers. |
| *"The radio **isn't answering** on COMx"* | The port is fine. The radio is not answering on it, most often because it is switched off. | See the next entry. |

Whichever it is, you don't need to restart IWC: it tries again every 3 seconds and connects as soon as the port is free, appears, or the radio answers. The same message shows on the **Radio** page too (*new in v1.7.1-pre14*). Each reason is written to the log once, not every 3 seconds.

**"The radio isn't answering on COMx"**

The port opened cleanly, so the driver, the cable and the port number are all correct. Something is stopping the radio from answering.

- **If you are on v1.0.4-pre1 or earlier, check CI-V USB Echo Back first.** With that setting on, those versions cannot connect *at all* — the radio is answering perfectly and IWC is failing to listen. Switch it off at **MENU → SET → Connectors → CI-V** (the MkII has **CI-V USB (A) Echo Back** and **(B)** — switch both off; the original IC-7300 has one). **v1.0.4-pre2 and later work either way**, so on current versions you can skip this.
- **Do not go hunting for a CI-V address setting** — there isn't one. IWC asks for the radio's identity on the CI-V broadcast address at connect and adopts whichever address answers. If nothing answers that, it asks at each model's default address: `B6` (MkII), `94` (original IC-7300), `88` (IC-7100) and `A2` (IC-9700). The one case this can't cover is a radio that ignores the broadcast question *and* has had its address changed from the factory default, so if you have changed it, set it back.
- Check the baud rate in Settings. On the **original IC-7300** it must match **CI-V USB Baud Rate** on the radio — not the plain **CI-V Baud Rate**, which is the [REMOTE] socket's setting; if that is on **Auto**, set both ends to **19200** while you are diagnosing. On the **MkII** there is no USB baud menu, so just set Settings to **19200**.
- **On the IC-7300 MkII, make sure you are on the right port.** The radio presents *two* USB serial ports and only one of them carries CI-V — the one Windows names **"IC-7300MK2 Serial Port A (CI-V)"**. Port B will open happily and never answer.
- A quick sanity check: if another program — N1MM, WSJT-X, Ham Radio Deluxe — can talk to the radio on that same port, then the port and radio are definitely fine and the fault is in how IWC is addressing it. Say so in your bug report (§14.1); it narrows things down enormously.

**Start-up panel stays on "Starting spectrum scope, please wait…"**

The radio is talking, but no spectrum sweep has arrived. The panel gives up after about 12 seconds and hands you the rest of the app, so this is never permanent.

- Check the **Scope** switch above the spectrum display is on.
- Check the scope is switched on at the radio itself.
- Everything except the spectrum works normally in the meantime — use **Continue anyway** if you do not want to wait out the 12 seconds.

**Spectrum panel is empty, or says "Waiting for the radio's band scope…"**

The panel is on screen and the radio is connected, but no sweep is arriving. The status badge at the right-hand end of the panel header says the same thing in one word (**Scope off**, **Connecting…**, **Live**, **Scope blocked**).

- Check the **Scope** switch above the panel, and the scope on the radio's own screen.
- Open **About** and read the **Band scope** line in the Diagnostics block. If it begins **"BLOCKED by the radio"** the rest of the line tells you exactly which radio setting is refusing and what to change it to — do that and nothing else here applies. "on, but NO sweep has ever arrived" means the radio is not sending scope data and has not said why; a large discard count means sweeps are arriving but being broken up by bus traffic — try a higher CI-V baud rate. The **Band scope delivery** panel on the Diagnostics page (§11) shows the same counters live, plus the measured sweeps-per-second.
- Include that Diagnostics block in any bug report about a missing spectrum (§14.1).

**The spectrum freezes while you are using the radio's own menus**

Expected, and not a fault. **The IC-7300 stops sending scope data while its SET
menu is open on the front panel**, and starts again a moment after you leave it
— which the radio does by itself after a few idle seconds if you touch nothing.
The trace picks up where it left off. Measured on a MkII on 2026-09-24, four
times over.

It matters more than it sounds because the RTTY Tuner ([§20](#20-rtty))
invites you into exactly that menu to set Mark and Shift. If you would rather
not lose the trace at all, set the tones from the tuner instead — it writes them
to the radio for you, with no trip to the front panel.

IWC also watches for this. If the sweeps do not come back within about eight
seconds it quietly re-sends the two commands that start them, which is what
brings the trace back on the rare occasion the radio does not restart the stream
by itself. You should never see that happen; it is in the log if you go looking.

**Spectrum panel says "The radio refused to send scope data" (badge: Scope blocked)**

The radio understood the command to start sending scope data and declined it. That is not a bus fault — everything else is working — so the panel prints the reason underneath. On the original IC-7300 the reason is almost always the baud rate: the original model only sends scope data when its **CI-V USB Port** is **Unlink from [REMOTE]** and its **CI-V USB Baud Rate** is **115200**. The MkII has no such restriction.

- On the radio: **MENU → SET → Connectors → CI-V**, set **CI-V USB Port** to **Unlink from [REMOTE]** and **CI-V USB Baud Rate** to **115200**.
- In IWC: **Settings → Radio & CAT → Baud Rate**, set **115200** and save.
- Restart IWC so it reopens the port at the new rate.

**The page opens, but there are no meters and no value ever changes** (v1.0.3 and earlier)

The layout, the buttons and the band selectors are all there, but the gauges are missing, the frequency never moves, and the icons show as empty boxes. The browser's status bar may sit on "Transferring data from cdn.jsdelivr.net…" while the page loads.

Up to and including v1.0.3, the page fetched three files from public servers on the internet. A PC that had been online at some point kept its own copy of them and worked fine; a PC that had never been online got nothing, and without the library that carries live updates the rest of the page's script stopped before it started. See the note in Section 1.

- **Upgrade to v1.0.4 or later** (its pre-releases carry the fix too). All three files now ship inside IWC and nothing is fetched from the internet. There is no setting to change and no workaround on older versions.

**Frequency display shows 0 or does not update**

- The radio may not be responding to CAT commands. Test the connection from the Settings page.
- Check that no other software (e.g., another instance of the app, Ham Radio Deluxe, WSJT-X in direct CAT mode, Omni-rig) is using the same COM port. If you use Log4OM with Omni-rig, see Section 9.3 — Omni-rig is not needed and will conflict with this app.

**WSJT-X does not show as connected**

- Make sure you have configured WSJT-X's **WebApp** profile (see Section 8.1). This must be done once after a fresh install.
- Check that the UDP address in Application Setup (default 239.255.0.1) matches WSJT-X's **Settings → Reporting → UDP Server** address.
- Check that the UDP port (default 2237) also matches.
- If WSJT-X was already running when you started the app, restart WSJT-X from the app button.

**WSJT-X cannot control the radio (CAT fails)**

- Make sure WSJT-X's Radio settings are:
  - Rig: Hamlib NET rigctl
  - Network Server: localhost, port 4532
- The rigctld server starts automatically when this app starts. Check the app is running.

**fldigi (or another program) says "not responding" and won't stay connected**

- The program's **Rig** must be **NET rigctl** from the Hamlib list, not your radio's own model. In fldigi that is **Configure → Config dialog → Rig Control → Hamlib**: Rig **NET rigctl**, Device `localhost:4532`, then tick **Use Hamlib** and click **Initialize**. Leave RigCAT and flrig unticked.
- If the Rig is left on **IC-7300** (or any Icom model) with `localhost:4532` as the device, the program talks raw CI-V to IWC instead of rigctl. IWC can't answer that, so the program gives up after about 4 seconds and says the radio is not responding. IWC's log then says "This program is sending Icom CI-V, not rigctl commands".
- The audio is separate: fldigi's **Soundcard** stays on the radio's **USB Audio CODEC**. IWC only carries the CAT side.

**Spectrum display is blank or never appears**

The scope comes from the radio over CI-V, so there is no SDR, driver or device setting to check — if the rest of the app is talking to the radio, the scope should follow.

- **Original IC-7300 (not the MkII): check the baud rate first.** The original model refuses to send scope data unless the radio's **CI-V USB Port** is **Unlink from [REMOTE]** and its **CI-V USB Baud Rate** is **115200**, with 115200 set in IWC's Settings to match. At IWC's default of 19200 the rest of the app works perfectly and the spectrum never appears. IWC now says so in the panel itself, and warns in Settings the moment you pick the combination.
- Check the panel's **scope on/off** toggle hasn't been left off. Switching it off is remembered for the rest of the session — IWC won't quietly switch the scope back on under you if the radio drops and reconnects — so it stays off until you switch it back on or restart the app.
- Confirm the radio itself is connected — if the meters are dead and the frequency isn't tracking the VFO knob, fix the CI-V connection first (see the two entries at the top of this section).
- The scope shares the CI-V bus with everything else. At the default 19200 baud a sweep takes a noticeable slice of the link, and IWC deliberately slows its meter polling while the scope streams. If the trace is ragged rather than absent, a higher rate leaves more headroom: on the **original IC-7300** set **115200** on the radio (**MENU → SET → Connectors → CI-V → CI-V USB Baud Rate**) and in Settings; on the **MkII** just raise **Settings → Baud Rate**, as the radio has no USB baud menu to match.

**Why the trace updates so slowly, and why you cannot read CW on it.** IWC receives about **four sweeps per second** from the radio over CI-V. That is what the radio delivers over its USB port, not a limit IWC imposes and not something the baud rate changes — measured on a MkII, 19200 and 115200 give an identical ~4 sweeps per second. (The radio splits each sweep into eleven CI-V segments on the USB path and paces them out one after another; IWC draws the sweep as soon as the last one lands.) At that rate the display simply cannot show keying: a dot at 20 WPM lasts about 60 milliseconds, and the trace only redraws every 240. The radio's own screen is quicker because it draws the scope internally, with no serial link in the way, and nothing sent down CI-V will ever match it. Turning the averaging down (§5.4) makes the trace livelier but does not add sweeps.

**Meter needles smear, detach, or shoot past the end of the scale — in Firefox** (v1.0.5 and earlier)

While transmitting, a needle appears to come away from its gauge, is drawn well beyond the end of its arc, or leaves a small red fragment above or to the left of the gauge for a fraction of a second before tidying itself up. It happens repeatedly for as long as you are transmitting and is worst when the readings are moving fastest. Reloading the page does not help.

This affects **Firefox only**. Edge, Chrome and other Chromium-based browsers never showed it. It is purely a drawing fault in the browser — the readings themselves are correct, and nothing is wrong with the radio or the CI-V link.

Up to and including v1.0.5, each needle was animated: told to sweep to its new position over 400 milliseconds. But readings arrive from the radio roughly every 150 milliseconds, so a new sweep began before the previous one had finished — up to three running at once. Chromium discards the frames that have been superseded; Firefox keeps them on the canvas, and the leftovers merge into what looks like one needle running off the end of the dial. On receive, with a steady signal, the needles barely move and the fault does not appear at all.

- **Upgrade to v1.0.6 or later.** The animation has been removed, so needles move straight to each new reading — which at six to seven updates a second looks the same, without the artefacts. There is no setting to change.
- **Staying on an older version?** Use Edge or Chrome for IWC and the gauges draw cleanly. There is no workaround within Firefox itself.

**Meters appear to show incorrect values**

- The meters use a default calibration that may not exactly match every individual radio. See Section 10 to adjust the calibration.

**App will not start — "Icom Web Control is already running"**

Only one instance can run at a time, so a copy that is still running — even one you cannot see, because it never opened a window or is sitting in the system tray — blocks the next start. The dialog names the process ID and gives you three choices:

- **Yes** — open the running copy in your browser. Use this when you simply lost the tab.
- **No** — close the running copy and start a fresh one. Use this when the running copy is stuck.
- **Cancel** — do nothing.

If **No** cannot shift it, the app says so and asks you to end `Icom_Web_Control.exe` in Task Manager (Ctrl+Shift+Esc).

**App shuts down unexpectedly after closing the browser**

- This is normal behaviour. When the last browser tab is closed, the app waits 30 seconds for a reconnection before exiting, so closing the last tab closes the app.
- IWC stays open while WSJT-X, JS8Call, Log4OM or another program is connected through rigctld (port 4532), even with no browser open. It closes about 30 seconds after the last of them disconnects *(new in v1.7.1-pre11)*.
- If you want it to keep running with nothing connected at all, while a DX cluster feed is up, say, turn off **Automatically exit when no browser is connected** in **Settings → Web Server**, and quit it from the system tray instead. The change takes effect straight away; no restart needed. Otherwise, just leave any one tab open.
- If you need to force-quit immediately without waiting, open Windows Task Manager (**Ctrl+Shift+Esc**), find **Icom_Web_Control.exe**, and click **End Task**.

**Cannot access the app from a tablet**

- Check that **Network Interface** in Settings is set to `0.0.0.0 (all interfaces)`, not `localhost`.
- Check that Windows Firewall allows inbound connections on port 8080. You may see a firewall prompt the first time you use the app.
- Make sure the tablet is on the same Wi-Fi network as the shack PC.

---

## 15. Frequently Asked Questions

### 15.1 WSJT-X transmits but the radio shows no TX audio (or zero power output) in DATA-U / DATA-L mode

This is the most common digital-mode setup pitfall and it's not an IWC problem — it's a one-time radio menu setting that has to be done on the radio itself. Until the IC-7300 is told to take its DATA-mode audio from the USB codec that WSJT-X feeds, DATA-mode TX produces silence (the radio keys but no RF comes out).

**Fix on the radio menu:**

Set `MENU → SET → Connectors → MOD Input → DATA MOD` to **USB**, and set `USB MOD Level` to roughly **30–50%**. With DATA MOD left on MIC or ACC (a common factory default), the radio keys but ignores the USB audio, so you get no power out.

The radio remembers this across power cycles, so it's a once-only change. You can also set it from the Radio panel: press **MOD IN** and pick **USB** under **DATA MOD** ([§5.20](#520-radio-panel)). USB MOD Level is still set on the radio.

**Windows gotcha — WSJT-X pointed at the wrong "Speakers" endpoint.** Even with the radio set correctly, TX can still produce zero power if WSJT-X is sending audio to the wrong playback device. The IC-7300's USB codec can appear **twice** in Windows' Playback list (`Win+R → mmsys.cpl → Playback`) as two identically-named entries — e.g. two **"Speakers (2- USB Audio Device)"** rows, one flagged *Default Device* and one just *Ready*. Only one of them is actually wired to the radio's modulator. If WSJT-X's **Output** (Settings → Audio → Output) is set to the wrong one, its Tune tone drives that endpoint to full scale (you'll see the green bar move in `mmsys.cpl`) yet the radio makes no power — the audio is going nowhere useful.

The tell-tale sign: the radio makes power when its own voice synth speaks (internal audio) but never from WSJT-X's tone. To fix, switch WSJT-X → Settings → Audio → **Output** to the *other* identically-named entry. If you can't tell the two apart in the WSJT-X dropdown, right-click the wrong one (the one that goes full-scale but gives no RF) in `mmsys.cpl → Playback` and **Disable** it, leaving only the working endpoint to choose. While you're there, open the working endpoint's **Properties → Levels** tab and confirm it isn't muted and the slider is well up.

---

### 15.2 Can I use VSPE, OmniRig, com0com or a similar virtual COM port sharer?

Short answer: **not reliably, and we'd suggest avoiding it**. IWC's CI-V layer talks directly to the IC-7300 over a regular Windows COM port. Virtual-port sharers sit between IWC and the real port, and even when they're configured correctly they introduce timing and forwarding behaviours that IWC isn't tested against.

Symptoms when there's a port sharer in the chain:

- **"Test Connection" fails** with a "COM port opened but the radio did not respond to a CI-V probe" error.
- Or worse — the port opens, IWC reports connected, but the frequency/mode displays never follow the radio's actual state. CI-V chatter is being swallowed somewhere between IWC and the radio.

Why this happens in practice:

- **VSPE** (Virtual Serial Port Emulator) doesn't always forward client-side port settings (baud rate, parity) through to the underlying physical port. If another app set up the chain at a different baud rate previously, IWC's 19200 setting is applied at the virtual layer only and the physical port stays at whatever rate it was last given. The radio hears garbled bytes and silently drops them.
- **OmniRig** is designed as a CAT/CI-V *abstraction* layer for multiple apps to share a radio. Apps that want OmniRig support are expected to use OmniRig's COM-server interface, not pretend to talk to a generic virtual COM port underneath. IWC speaks raw CI-V, not OmniRig.
- **com0com** creates virtual port pairs but doesn't talk to physical ports on its own — you need a separate bridge program (like hub4com) to connect the virtual pair to a real COM port. The chain is easy to misconfigure.

**Recommended setup:** plug the IC-7300's USB Type-C cable in, see what COM port Windows assigns (Device Manager → Ports), set that COM port directly in IWC Settings. If you also want WSJT-X, JTAlert, Log4OM, etc. to control the same radio, point them at IWC's rigctld interface on **localhost:4532** rather than letting them open the COM port themselves. IWC then acts as the single owner of the radio's COM port and serves CAT to every other app over the network.

If you must use a virtual port sharer (e.g. you've already built a working setup around one), the easiest test is to point IWC at the real physical COM port directly while everything else stays on the sharer's virtual ports — and only re-add the sharer to IWC's path if a specific need forces it.

---

### 15.3 Why was Alexa voice control dropped in favour of the built-in microphone method?

Earlier development branches explored using Amazon Alexa to control IWC — you'd say "Alexa, set frequency to fourteen point zero seven four" to your Echo device and the command would route through Amazon's cloud, hit a custom skill, and arrive at IWC over a Cloudflare tunnel. That work reached a fully-working end-to-end prototype, but **the setup overhead made it impractical for anyone who isn't already comfortable with Cloudflare tunnels and the Amazon Developer Console**.

The current voice control uses **Windows' built-in speech recognition (SAPI 5)** with a press-and-hold microphone button beside each VFO panel. No cloud round-trip, no external accounts, no public endpoint, and your audio never leaves your computer.

| What's needed | Alexa method | Built-in microphone method |
| --- | :---: | :---: |
| A public domain name | ✅ Required | ❌ Not required |
| Cloudflare account &amp; tunnel | ✅ Required | ❌ Not required |
| Amazon Developer account | ✅ Required | ❌ Not required |
| SMAPI command-line install | ✅ Required | ❌ Not required |
| Skill build in Alexa Developer Console | ✅ Required | ❌ Not required |
| An Echo device (or Alexa app on a phone) | ✅ Required | ❌ Not required |
| Internet connection (for every command) | ✅ Required | ❌ Not required |
| Audio sent to a cloud service | ✅ Yes (Amazon) | ❌ Stays on your PC |
| Hands-free wake-word ("Alexa, …") | ✅ Yes | ❌ No — press-and-hold mic button |
| Works from anywhere in the house | ✅ Yes | ❌ Only at the PC |
| Typical setup time | ~30–60 minutes | ~2 minutes |

The Alexa code **isn't deleted** — it lives on a parked branch and can be revived if Amazon ever simplifies the developer experience, or if a contributor wants to package the cloud side as a one-click installer. For now, the built-in microphone method gives most of the same usefulness at a small fraction of the setup complexity, and it works equally well for users on a restricted home network where opening a Cloudflare tunnel isn't viable.

---

### 15.4 What is the TX button for? When I press it the radio goes into TX mode but there's no audio from my microphone.

The TX button in IWC sends the CI-V PTT command, which puts the radio into transmit mode (PTT engaged) but **does not route any audio into the radio**. With nothing modulating the carrier, what actually goes on-air depends on the current mode:

- **CW** — an unmodulated carrier (a steady tone). Useful for tune-up, SWR measurement, or driving an external tuner / amplifier into its tune cycle.
- **SSB / AM / FM** — the TX path is open but no audio is being injected, so the on-air signal is effectively silent.
- **DATA / digital modes** — the same as SSB until something else (WSJT-X via USB audio) is feeding audio in.

In short, the TX button is "key the radio for testing", not "open the mic". The radio's microphone input is only routed to the TX path when the mic's own **PTT button** (or footswitch, or VOX) triggers TX. IWC doesn't intercept or route audio at all — that side is between your mic and the radio.

What people use it for in practice:

1. **Tune-up.** Switch to CW, click TX, watch your SWR or let your ATU find a match.
2. **Driving an external amplifier or antenna tuner** into its auto-tune cycle.
3. **Digital-mode keying tests.** When WSJT-X (or similar) is feeding audio in over USB, the TX button gives you a CI-V-driven way to verify the keying side of the path without starting a real QSO.

To transmit voice from your microphone, press the PTT button on the mic itself.

---

### 15.5 WSJT-X is very slow to key the radio (10–20 second delay on PTT / Tune)

If pressing **Test PTT** or **Tune** in WSJT-X takes ten to twenty seconds before the radio actually transmits — and sometimes seems to stay in transmit afterwards — the delay is almost certainly **not** in IWC.

When this was traced from an operator's logs — in the sister project, [Yaesu Web Control issue #73](https://github.com/mm5agm/Yaesu_Web_Control/issues/73), which shares IWC's rigctld server — the app was keying the radio within about 40 *milliseconds* of receiving each PTT command, so the wait was happening *before* the command ever reached it. WSJT-X talks to IWC's rigctld server over the local loopback address (`127.0.0.1`), and on some Windows machines that loopback path can be bottlenecked by legacy networking.

The fix that resolved it for that operator: **disable NetBIOS over TCP/IP**. It's a legacy protocol that can slow down local loopback traffic. To disable it:

1. Open **Network Connections** (press **Win + R**, type `ncpa.cpl`, press Enter).
2. Right-click your active network adapter → **Properties**.
3. Select **Internet Protocol Version 4 (TCP/IPv4)** → **Properties**.
4. Click **Advanced…**, then open the **WINS** tab.
5. Under *NetBIOS setting*, choose **Disable NetBIOS over TCP/IP**, then **OK** out.

This is a machine-specific networking quirk rather than an IWC bug, so it won't affect most setups — but if you're seeing long PTT delays with an otherwise-working WSJT-X ↔ IWC link, it's the first thing to try.

As a safety backstop, IWC will force the radio back to receive if a program keys it through rigctld and never sends the matching release, so a stuck transmit can't be left keyed indefinitely — but that's a safety net, not a cure for the delay. The loopback fix above is the real solution.

---

### 15.6 Can I hear the radio from another room? I have IWC working downstairs but there's no sound.

No — and nothing is wrong with your setup.

IWC carries **no radio audio at all**. It is a *control* application: it speaks CI-V to the radio over the USB cable and moves its controls, and that is the whole of what travels over your network. The receive audio never leaves the shack. So on a second computer you get a complete, fully working control panel and complete silence, which is the app behaving as built.

**Is audio coming?** It is being worked on, in the sister application first. IWC has a twin — [Yaesu Web Control](https://github.com/mm5agm/Yaesu_Web_Control), the same app for Yaesu radios — and a contributor there is building browser-to-radio audio streaming over the USB connection, receive and transmit. It is in development and not finished, so there is no date for it. If it proves out in YWC, bringing it across to IWC is the obvious next step.

**What gets you sound today.** Two approaches people already use:

| Approach | How it works | Trade-off |
|---|---|---|
| **Remote Desktop** | Connect to the shack PC from the other room. Windows carries that PC's sound back down the connection, so you hear the radio and see IWC on the shack machine's screen. | Simplest by far if the shack PC runs Windows — nothing extra to install. You are driving a remote screen rather than using IWC natively in your own browser. |
| **Audio over IP** (e.g. [Mumble](https://www.mumble.info/)) | A server on the shack PC takes the radio's USB audio input and streams it; a client in the other room plays it. Run IWC in your own browser alongside it. | More to set up, and you are configuring two things rather than one. In exchange you use IWC properly, in the browser, on the machine in front of you. |

For either route, the radio's audio device on the shack PC is the **USB Audio CODEC** input that appears when the IC-7300 is connected — the same device WSJT-X uses (see §15.1).

> **One caution.** IWC has **no password on it**. That is deliberate: it is designed for your own home network. Reaching it from your own house is exactly what it's for, but if you ever want it from *outside* the house, use a VPN back into your own network rather than forwarding port 8080 to the internet.

### 15.7 I have the original IC-7300, not the MkII — what do I need to set differently?

A handful of things, and they are all one-off. IWC supports both radios, and the whole of the rest of this manual applies to yours unchanged — the spectrum, CW, memories, voice control, WSJT-X and rigctld all behave identically. It is only getting connected that differs.

Settings shows this same list on the page the moment you choose **IC-7300** as your radio model, so you do not have to work from the manual with the radio in front of you — there is a picture of it in [§6.1](#61-radio-connection).

| | What to set | Where |
|---|---|---|
| **1. USB driver** | Install Icom's USB driver **before** plugging the radio in. The MkII does not need it; yours does. Until it is installed Windows creates no COM port at all, so IWC's port list will not show the radio and **Find my radio** cannot see it either. | Icom's support site, under the IC-7300's downloads |
| **2. Serial port** | The port that appears once the driver is in and the **USB Type-B** cable is connected. Easiest is to press **Find my radio** and let IWC fill it in. | IWC **Settings → Radio & CAT → Serial Port** |
| **3. CI-V USB Port** | **Unlink from [REMOTE]**. Do this **before** item 4 — see below. | **Menu → Set → Connectors → CI-V** |
| **4. CI-V USB Baud Rate** | **115200**, and **115200** in IWC too so they match. | radio **Menu → Set → Connectors → CI-V → CI-V USB Baud Rate**; IWC **Settings → Baud Rate** |
| **5. CI-V USB Echo Back** | **OFF** — which is the factory setting, so this is only worth checking if you have been through these menus before. With it ON the radio sends your own commands back at you and IWC can mistake the echo for a reply. | **Menu → Set → Connectors → CI-V** |
| **6. USB Serial Function** | **CI-V** — again the factory setting. If it has been changed to one of the other options, the port exists but nothing on it answers. | **Menu → Set → Connectors → CI-V** |
| **7. USB SEND / USB Keying (CW)** | Leave **OFF** unless another program keys the radio through those lines. IWC never asserts DTR or RTS, deliberately — on this radio they can be wired to PTT, and opening a port should never put a transmitter on the air. | **Menu → Set → Connectors → USB SEND/Keying** |

> **The trap in item 4, and why item 3 comes first.** The **CI-V USB Baud Rate** item only becomes settable once **CI-V USB Port** is **Unlink from [REMOTE]**. Until then the only baud item you can get at is the plain **CI-V Baud Rate** — which offers just 4800, 9600, 19200 and Auto, belongs to the round **[REMOTE]** socket on the back, and does nothing at all for a USB connection. If you are looking at a list without 115200 in it, you are in that item: leave it as you found it, go and unlink the USB port, and come back.
>
> **Auto is not enough.** The USB item's factory setting is **Auto**, which follows whatever speed the PC opens the port at. That is why the radio connects perfectly on IWC's default of 19200 with nothing changed on the radio — and also why the band scope stays blank, because the *scope* is the one thing the original model will not send below 115200. Both ends have to be at 115200 explicitly.

**Items 3 and 4 are only about the spectrum scope, and that is exactly what makes them worth doing up front.** The original IC-7300 refuses to send band scope data unless both are right. Get them wrong and IWC still connects, the meters still move, every control still works — and the spectrum display simply never appears, which looks far more like a missing feature than a setting. Two owners found this independently before it was documented, which is why it is called out here rather than left in troubleshooting. IWC now warns you in Settings the moment you pick a combination that disables the scope, and the spectrum panel prints the reason rather than staying blank.

**IWC checks item 3 for you.** Each time it connects to an original IC-7300, IWC reads the radio's **CI-V USB Port** setting. It only reads it: Icom made that item read-only over CI-V. If the radio refuses the scope and the setting is **Link to [REMOTE]**, the spectrum panel says so in plain words, instead of a list of things to check. It can't help when the baud rates don't match at all, because then the radio doesn't answer anything.

**Digital modes.** If you run FT8, FT4, RTTY or PSK through the radio's USB audio, there is one more radio-side item — **DATA MOD**, set to **USB** — and it is covered in [§15.1](#151-wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode). It has nothing to do with getting IWC connected, and it applies to the MkII equally.

**You do not need to set a CI-V address anywhere.** Your radio's default is `94` where the MkII's is `B6`, but IWC never assumes either: at connect it asks for the radio's identity on the CI-V *broadcast* address and then uses whatever address answers. So the address is detected, not configured, and there is no box for it in Settings. Some original IC-7300s don't answer the broadcast question at all (IWC #128). For those, IWC then asks at `94` directly, and finds the radio as long as its address is still the factory `94`. If you see *"The radio isn't answering on COMx"*, the address is not the reason; see [§14.2](#142-common-problems).

Once those four are done there is nothing further to do differently, and nothing to keep in mind while using the app.

> **On testing.** IWC is developed against a MkII, so everything above comes from owners of the original model reporting what worked for them rather than from my own bench. It is confirmed by two people independently, and has been working since v1.0.6. If you hit something this section does not cover, please open an issue ([§14.1](#141-reporting-a-bug)) — reports from original-IC-7300 owners are the only way this part of the manual improves.

---

### 15.8 I set a 1 Hz tuning step and the radio's display doesn't change

Nothing is wrong. The IC-7300's front panel normally shows seven digits — megahertz down to **10 Hz** — so a 1 Hz change has nowhere to appear on it. IWC's own frequency display shows eight, which is why the two look out of step.

The radio really has moved. IWC does not assume the frequency it just sent; it reads the VFO back from the radio several times a second, so the eighth digit on screen is what the rig is actually on. Tune 1 Hz at a time on a steady carrier and you can hear the beat note shift while the radio's display sits still.

**To make the radio show it,** touch the **Hz digits** on the radio's own screen and hold for about a second. That turns on the **1 Hz step Fine Tuning function** and the eighth digit appears; holding them again turns it off. On the **original IC-7300** this is available in SSB, CW and RTTY only — in AM and FM there is no Fine Tuning to turn on, though IWC can still set the frequency to the hertz. The **MkII** places no restriction on it.

It is worth turning on whenever you are zero-beating CW or chasing a drifting RTTY signal, which is what the 1 Hz step is there for in the first place ([§5.4](#54-spectrum-display)).

### 15.9 I have an IC-7100: what works, and what should I avoid?

**The IC-7100 is under test.** It is written from Icom's manual and has only been run against a simulated radio. Nothing has been tried on a real IC-7100 yet, so please treat every part of it as unproven.

**IWC doesn't transmit on an IC-7100 yet.** Those commands have never reached a real radio, so nobody knows yet that they do only what they should. Until an owner has confirmed receive works, IWC refuses them: TX, Tune, CW text from CW Send and keyer memories, voice commands that transmit, and paddle keying by DTR. The radio's own PTT, mic and key still work as normal. The log says "Transmit refused" each time. Tuning, changing band and mode, reading the meters and reading memories are the things to try.

**To set it up:**

1. Install Icom's USB driver from their support site before plugging the radio in.
2. On the radio, under **Menu → Set → Connectors → CI-V**, leave **CI-V Baud Rate** on **Auto** and **CI-V Address** on **88h**. Those are its defaults.
3. In Settings, set **Radio Model** to **IC-7100 (under test)** and **Baud Rate** to **19200**, and save.

**What is different from an IC-7300:**

- **No band scope.** The radio sends no spectrum over CI-V, so the Spectrum panels stay empty. Views built around the scope, such as RTTY Contest, are still offered for now.
- **Memories are read-only.** IWC reads the 495 channels in 5 banks, but can't write them, and doesn't read the scan edges or call channels.
- **Controls it lacks are hidden.** That includes the voice keyer, APF, delta TX and the 20 dB attenuator. Its attenuator is 12 dB.
- **Power, preamp and attenuator follow the radio** on each band, because the IC-7100's values vary across its bands.

If you have an IC-7100 and would like to help, please open an issue on GitHub and say what worked and what didn't.

### 15.10 I have an IC-9700: what works, and what should I avoid?

**The IC-9700 is supported from v1.7.0.** It is written from Icom's CI-V reference, and an owner has confirmed it on a real IC-9700 (issue #137): frequency, mode, tuning, the band scope on all three bands, ATT, filter and AGC, and transmit on 2m and 70cm with the PWR, SWR and ALC meters reading correctly. Transmit on 23cm hasn't been tried yet.

IWC sends TX, CW text from CW Send and keyer memories, voice commands that transmit, and paddle keying by DTR, as it does for an IC-7300. CW Send and paddle keying haven't yet been tried on an IC-9700, so the first time, use a dummy load or an antenna you know is good. The 9700 has no antenna tuner, so there is no Tune.

**To set it up:**

1. Install Icom's USB driver from their support site before plugging the radio in.
2. On the radio, under **Menu → Set → Connectors → CI-V**, set **CI-V USB Port** to **Unlink from [REMOTE]** and **CI-V Baud Rate** to **115200**. Leave **CI-V Address** on **A2h**, its default.
3. In Settings, set **Radio Model** to **IC-9700** and **Baud Rate** to **115200**, and save.

**What is different from an IC-7300:**

- **IWC works on the Main band only.** When it connects, IWC selects the Main band and the Main scope. Leave the Sub band, Dualwatch and satellite mode to the radio. VFO A and VFO B in IWC are the Main band's two VFOs.
- **Bands are 2m, 70cm and 23cm.** The HF band buttons aren't shown.
- **Memories aren't read or written yet.** The IC-9700 keeps its memories by band, a layout IWC doesn't read yet. IWC's own memory list works.
- **Controls it lacks are hidden.** That includes APF, delta TX and the antenna tuner. Its attenuator is 10 dB, and it has one preamp. **P.AMP** switches only the radio's internal preamp. It shows whether the internal preamp is on, and it leaves an external (mast-head) preamp on or off as the radio has it. Switch the external preamp at the radio.
- **Power follows the band:** 100 W on 2m, 75 W on 70cm and 10 W on 23cm.
- **The swap button doesn't swap.** On this radio the command for it swaps the Main and Sub bands, so IWC doesn't send it.

If you have an IC-9700 and something doesn't work, or you've tried 23cm or CW, please comment on [issue #137](https://github.com/mm5agm/Icom_Web_Control/issues/137) and say what worked and what didn't. The log file (Diagnostics) helps a lot.

---

## 16. Accessibility and Screen Readers

### 16.1 Making Everything Bigger

The single quickest way to make IWC more readable: **press Ctrl and the plus key** to zoom the whole page in. Each press makes everything bigger. **Ctrl and minus** zooms back out; **Ctrl and 0** resets to 100%. Your browser remembers the zoom level per site, so once you've set it, every future IWC session opens at the same size. See §13 Keyboard Shortcuts for the full list.

---

### 16.2 Windows High Contrast Mode

When a Windows High Contrast theme is active, the gauge displays automatically adjust:

- Gauge needles are shown in bright **yellow** so they remain clearly visible against dark backgrounds.
- Gauge plate backgrounds become transparent, preserving the half-circle appearance.

To enable a High Contrast theme: **Windows Settings → Accessibility → Contrast themes**, choose a theme, and click **Apply**. No changes to the app are needed — it detects the theme automatically.

---

### 16.3 Screen Reader Support

All interactive controls in the app have accessible labels that screen readers announce when you hover over or focus on them:

| Element | What is announced |
|---------|------------------|
| Band buttons | Full band name — e.g., "20 metres, radio button" |
| Band button group | Announced as a radio group; arrow keys move between bands |
| Meter gauges | Meter name and current reading — e.g., "S meter, VFO A: S5", "Amplifier supply voltage meter: 50.2 V" |
| Frequency display | "VFO A frequency" with current value in MHz |
| Sliders, dropdowns, buttons | Their purpose — e.g., "Transmit power", "VFO A mode" |

**Announcements interrupt rather than queue.** The ARIA live region used for hover and value-change announcements is set to `assertive`, meaning each new announcement cancels whatever was previously being read out. Combined with longer debounces on rapid-fire events (mouse-wheel frequency changes wait 500 ms after the last tick before announcing; sweeping the mouse across a row of controls only announces controls you pause on for ≥400 ms), this stops the screen reader from reading every passed-over button on the way to the one you actually wanted.

---

### 16.4 NVDA

NVDA (NonVisual Desktop Access) is a free, open-source screen reader for Windows.

**Download:** [https://www.nvaccess.org/download/](https://www.nvaccess.org/download/)

NVDA works with Edge, Chrome, and Firefox. Install it, then open the app in Edge as normal.

**Essential NVDA keys:**

| Key | Action |
|-----|--------|
| `Insert + N` | Open the NVDA menu |
| `Insert + Q` | Quit NVDA |
| `Insert + M` | Toggle mouse tracking on/off |

**How meter announcements work:**

The app does **not** rely on NVDA's built-in mouse tracking for meter gauges. Instead, the meter canvases are intentionally hidden from NVDA's accessibility tree (`aria-hidden`). An ARIA live region — a standard web accessibility technique — handles all meter announcements directly.

When you move the mouse over a meter gauge, the app reads:

1. The meter's accessible label from your saved labels (see Section 16.6)
2. The current reading at that moment (e.g., "S5", "50.2 V", "1.5:1")

It then writes *both* into the live region, and NVDA announces them as a single phrase — for example: **"Amplifier supply voltage meter: 50.2 V"**.

Because the live region is always active, meter values are announced whether or not NVDA's mouse tracking is enabled. The label used is always your custom label, not a title generated by the gauge library.

**Behaviour on startup:**

When the app loads, NVDA does not automatically read through the page. Two design decisions achieve this:

- The main control panel uses `role="application"`, which tells NVDA to stay in forms/interaction mode rather than reading the page from top to bottom in browse mode.
- The navigation bar at the top of the page is hidden from the accessibility tree so it is not announced when the page loads or when you return to the tab.

**Band navigation:** When Tab moves focus into a band button group, NVDA announces *"Band — use arrow keys to change band, group"*. Press the **left/right arrow keys** to move between bands. Each band change is announced immediately (e.g., "20 metres, radio button, checked").

> **Note:** NVDA reads abbreviations aloud. "SWR" is read as three separate letters ("S W R"). "PA" may be expanded to "Power Amplifier". The default labels in this app are written to avoid ambiguous abbreviations.

---

### 16.5 Windows Narrator

Narrator is the screen reader built into Windows 11 — no download required.

**Toggle Narrator on/off:** `Win + Ctrl + Enter`

Once running, Narrator reads aloud the element that has keyboard focus. To navigate the app with Narrator:

- Use `Tab` to move between interactive controls (buttons, sliders, dropdowns).
- Narrator announces the control's label and current value as focus moves to it.
- In **Scan mode** (`Caps Lock + Space`): use the arrow keys to move through all elements on the page, including non-interactive text and meter labels.

---

### 16.6 Customising Screen Reader Labels

Every control in the app — band buttons, meters, VFO controls, the on-screen frequency keyboard, spectrum span buttons, and the navigation bar home link — has a text label that screen readers announce. You can change any of these labels through the built-in **Accessibility Labels** editor.

**Editing labels:**

1. Click **Accessibility Labels** in the navigation bar.
2. The page shows all labels grouped by section. Edit the text in any **Label** field.
3. Click **Save Labels**.
4. Switch back to the main page — the new labels take effect automatically without needing to reload.

To restore all labels to their factory defaults, click **Reset to Defaults** at the bottom of the page.

---

**What can be customised:**

| Section | Controls covered |
|---------|-----------------|
| Band Buttons | Band buttons — 160m through 4m |
| Meters | All meter gauges (S-meter, SWR, Power, etc.) |
| VFO Controls | Frequency displays, up/down buttons, mode selector |
| Radio Controls | AGC, Preamp, ATT, NR, NB, Notch, AF gain, IF width, IF shape, filter slot, RF gain, TX power, Mic gain |
| Frequency Keyboard | On-screen frequency keyboard — all buttons including digits 0–9 |
| Spectrum Display | Spectrum scope canvas |
| Navigation | Application name / home link |

---

**Complete French translation:**

On the Accessibility Labels page, replace each label value with the French equivalent below. The section names (Band Buttons, Meters, etc.) and internal keys are not editable — only the label values shown in the input boxes.

| Section | Key | French label |
|---------|-----|-------------|
| Band Buttons | 160m | 160 mètres |
| Band Buttons | 80m | 80 mètres |
| Band Buttons | 60m | 60 mètres |
| Band Buttons | 40m | 40 mètres |
| Band Buttons | 30m | 30 mètres |
| Band Buttons | 20m | 20 mètres |
| Band Buttons | 17m | 17 mètres |
| Band Buttons | 15m | 15 mètres |
| Band Buttons | 12m | 12 mètres |
| Band Buttons | 10m | 10 mètres |
| Band Buttons | 6m | 6 mètres |
| Band Buttons | 4m | 4 mètres |
| Meters | S meter — VFO A | Indicateur S, VFO A |
| Meters | S meter — VFO B | Indicateur S, VFO B |
| Meters | Power output meter | Indicateur de puissance |
| Meters | SWR meter | Indicateur ROS |
| Meters | ALC meter | Indicateur ALC |
| Meters | Compression meter | Indicateur de compression |
| Meters | Amplifier temperature meter | Indicateur de température ampli |
| Meters | Drain current meter | Indicateur de courant de drain |
| Meters | Amplifier supply voltage meter | Indicateur de tension d'alimentation |
| VFO Controls | VFO A — frequency display | Fréquence VFO A en mégahertz |
| VFO Controls | VFO B — frequency display | Fréquence VFO B en mégahertz |
| VFO Controls | VFO A — frequency up button | VFO A fréquence plus haute |
| VFO Controls | VFO A — frequency down button | VFO A fréquence plus basse |
| VFO Controls | VFO B — frequency up button | VFO B fréquence plus haute |
| VFO Controls | VFO B — frequency down button | VFO B fréquence plus basse |
| VFO Controls | VFO A — mode selector | Mode VFO A |
| VFO Controls | VFO B — mode selector | Mode VFO B |
| Frequency Keyboard | Open keyboard — VFO A | Ouvrir le clavier de fréquence pour VFO A |
| Frequency Keyboard | Open keyboard — VFO B | Ouvrir le clavier de fréquence pour VFO B |
| Frequency Keyboard | Close keyboard | Fermer le clavier de fréquence |
| Frequency Keyboard | Digit key: 0 | Zéro |
| Frequency Keyboard | Digit key: 1 | Un |
| Frequency Keyboard | Digit key: 2 | Deux |
| Frequency Keyboard | Digit key: 3 | Trois |
| Frequency Keyboard | Digit key: 4 | Quatre |
| Frequency Keyboard | Digit key: 5 | Cinq |
| Frequency Keyboard | Digit key: 6 | Six |
| Frequency Keyboard | Digit key: 7 | Sept |
| Frequency Keyboard | Digit key: 8 | Huit |
| Frequency Keyboard | Digit key: 9 | Neuf |
| Frequency Keyboard | Move cursor left | Déplacer le curseur à gauche |
| Frequency Keyboard | Move cursor right | Déplacer le curseur à droite |
| Frequency Keyboard | Backspace — clear digit and move left | Retour arrière — effacer le chiffre et reculer |
| Frequency Keyboard | Clear all digits | Effacer tous les chiffres |
| Frequency Keyboard | Confirm frequency entry | Saisir la fréquence |
| Spectrum Display | Spectrum canvas | Affichage du spectre RF |
| Spectrum Display | Span 250 kHz button | Largeur de bande 250 kHz |
| Spectrum Display | Span 500 kHz button | Largeur de bande 500 kHz |
| Spectrum Display | Span 1 MHz button | Largeur de bande 1 MHz |
| Spectrum Display | Span 2 MHz button | Largeur de bande 2 MHz |
| Navigation | Application name / home link | Accueil Icom Web Control |

---

**Complete Danish translation:**

| Section | Key | Danish label |
|---------|-----|-------------|
| Band Buttons | 160m | 160 meter |
| Band Buttons | 80m | 80 meter |
| Band Buttons | 60m | 60 meter |
| Band Buttons | 40m | 40 meter |
| Band Buttons | 30m | 30 meter |
| Band Buttons | 20m | 20 meter |
| Band Buttons | 17m | 17 meter |
| Band Buttons | 15m | 15 meter |
| Band Buttons | 12m | 12 meter |
| Band Buttons | 10m | 10 meter |
| Band Buttons | 6m | 6 meter |
| Band Buttons | 4m | 4 meter |
| Meters | S meter — VFO A | S-måler, VFO A |
| Meters | S meter — VFO B | S-måler, VFO B |
| Meters | Power output meter | Udgangseffektmåler |
| Meters | SWR meter | SWR-måler |
| Meters | ALC meter | ALC-måler |
| Meters | Compression meter | Kompressionsmåler |
| Meters | Amplifier temperature meter | Forstærkertemperaturmåler |
| Meters | Drain current meter | Drænstrømmåler |
| Meters | Amplifier supply voltage meter | Forsyningsspændingsmåler |
| VFO Controls | VFO A — frequency display | VFO A frekvens i megahertz |
| VFO Controls | VFO B — frequency display | VFO B frekvens i megahertz |
| VFO Controls | VFO A — frequency up button | VFO A frekvens op |
| VFO Controls | VFO A — frequency down button | VFO A frekvens ned |
| VFO Controls | VFO B — frequency up button | VFO B frekvens op |
| VFO Controls | VFO B — frequency down button | VFO B frekvens ned |
| VFO Controls | VFO A — mode selector | VFO A tilstand |
| VFO Controls | VFO B — mode selector | VFO B tilstand |
| Frequency Keyboard | Open keyboard — VFO A | Åbn frekvenstastaturt for VFO A |
| Frequency Keyboard | Open keyboard — VFO B | Åbn frekvenstastaturt for VFO B |
| Frequency Keyboard | Close keyboard | Luk frekvenstastaturt |
| Frequency Keyboard | Digit key: 0 | Nul |
| Frequency Keyboard | Digit key: 1 | En |
| Frequency Keyboard | Digit key: 2 | To |
| Frequency Keyboard | Digit key: 3 | Tre |
| Frequency Keyboard | Digit key: 4 | Fire |
| Frequency Keyboard | Digit key: 5 | Fem |
| Frequency Keyboard | Digit key: 6 | Seks |
| Frequency Keyboard | Digit key: 7 | Syv |
| Frequency Keyboard | Digit key: 8 | Otte |
| Frequency Keyboard | Digit key: 9 | Ni |
| Frequency Keyboard | Move cursor left | Flyt markør til venstre |
| Frequency Keyboard | Move cursor right | Flyt markør til højre |
| Frequency Keyboard | Backspace — clear digit and move left | Tilbage — slet ciffer og flyt til venstre |
| Frequency Keyboard | Clear all digits | Ryd alle cifre |
| Frequency Keyboard | Confirm frequency entry | Indtast frekvens |
| Spectrum Display | Spectrum canvas | RF-spektrum visning |
| Spectrum Display | Span 250 kHz button | Spændvidde 250 kHz |
| Spectrum Display | Span 500 kHz button | Spændvidde 500 kHz |
| Spectrum Display | Span 1 MHz button | Spændvidde 1 MHz |
| Spectrum Display | Span 2 MHz button | Spændvidde 2 MHz |
| Navigation | Application name / home link | Icom Web Control startside |

---

### 16.7 Frequency tuning by keyboard or buttons

If you can't use a mouse wheel — head-tracking input, on-screen keyboard users, reduced-dexterity operators — the VFO frequency display is fully keyboard-driven. You can also enable two on-screen ▲ / ▼ buttons that step the selected digit by one.

**Enable the on-screen ▲ / ▼ buttons (off by default):** Settings → Accessibility → tick **Show frequency up/down arrow buttons** → Save. Two small buttons appear next to each VFO's frequency display.

**The full keyboard / button reference is in §13 Keyboard Shortcuts** under "Frequency display — changing the value digit by digit". The short version:

- **Tab** into the frequency display to focus it (blue outline appears).
- **ArrowUp / ArrowDown** step the selected digit by ±1.
- **PageUp / PageDown** step by ±10.
- **ArrowLeft / ArrowRight** move the selection cursor sideways.
- **Home / End** jump the selection to the **leftmost** (most significant — tens of MHz) or **rightmost** (least significant — Hz) digit.
- The first arrow press when nothing is selected just highlights the kHz digit — a second press then steps it. This protects against an accidental ArrowUp changing the radio without you realising a digit was selected.

**The spectrum's tuning step is keyboard-reachable too.** The mouse wheel over a spectrum panel tunes by a settable step ([§5.4](#54-spectrum-display)), and while right-clicking the spectrum is one way to pick that step, it is not the only one: the **Step** box on the spectrum's control bar, beside Bright, is an ordinary dropdown you can Tab to and change from the keyboard. Selecting a digit in the frequency display sets the same step, so if you tune by ArrowUp / ArrowDown you are setting it as you go.
- Click the ▲ / ▼ buttons to step the selected digit by ±1 (one button click = one ArrowUp / ArrowDown). Press and hold to repeat that step every 500 ms until released.
- Clicking outside the display deselects.

---

## 17. Voice Control

> **Not the same as Voice Announcements (§5.16).** Voice *control* (this section) is **you speaking to the app** — a press-and-hold mic button that lets you issue spoken commands. Voice *announcements* (§5.16) is **the app speaking to you** — automatic spoken cues for band, mode, TX state, DX alerts, etc., useful as an accessibility feature. They are independent features with separate on/off switches. If you're looking for the toggle to silence IWC's automatic speech, you want §5.16.

IWC includes hands-free voice control of common operating actions. Hold the **mic button** on the main Index page — next to the VFO's band/mode controls — and speak a command. The IC-7300 has a **single receiver**, so there's one mic button; commands act on the operating VFO. Recognition happens entirely on your PC via Windows' built-in speech engine — your audio never leaves your computer. See [§15.3](#153-why-was-alexa-voice-control-dropped-in-favour-of-the-built-in-microphone-method) for the reasoning behind this approach and the Alexa method that was considered and dropped.

Voice control is **off by default** — it has to be turned on in Settings before the mic button appears (see [§17.2](#172-enabling-voice-control)).

> **You must teach Windows your voice before Voice Control will work well.** Windows' speech engine has to learn how you speak, and it learns by having you read sentences aloud in its training wizard. This takes about 15 minutes, so set the time aside. Without it, numbers in particular get misheard or ignored. It's step 7 in [§17.2](#172-enabling-voice-control).

### 17.1 What you can say

Every command below acts on the operating VFO. The phrases are the built-in English (UK) defaults; they're editable (see [§17.6](#176-adding-your-own-commands)), so if your installation has custom phrases, "Settings → Voice Control → Voice Phrases" is the definitive list, not this table.

Everything in the table is wired to the IC-7300 over CI-V and works today.

| Command family | Say | What happens |
| --- | --- | --- |
| Set frequency | "tune to fourteen point zero seven four megahertz", "set frequency to fourteen megahertz" | Tunes to that frequency. Whole MHz, one decimal, or three decimals; "megahertz" is optional |
| Change band | "go to twenty metres", "switch to forty metres" | Jumps to that band's default (usually FT8) frequency. Bands: 160, 80, 60, 40, 30, 20, 17, 15, 12, 10, 6 and 4 metres, plus "two metres" and "seventy centimetres" on a radio that has them (*new in v1.7.1-pre2*). The band name alone works too — a bare "forty metres" is the same as "go to forty metres" |
| Step up / down | "tune up" / "step up" / "nudge up"; "tune down" / "step down" / "nudge down" | Moves by the configured step size (see Set step size; default 10 kHz) |
| Band up / down | "band up" / "band down" | Moves one amateur band up or down and lands on that band's default frequency — the same place "go to \<band\> metres" would put you, and the confirmation says which band. It stops at the ends rather than wrapping round: at 10 m "band up" says "Already on the highest band" instead of dropping you on 160 m. Bands your band plan doesn't include are skipped, so 4 m isn't in the sequence outside Region 1 |
| Set step size | "set step ten kilohertz", "step size one hertz" | Sets the step size: 1 Hz, 10 Hz, 100 Hz, 1 kHz, 10 kHz, or 100 kHz. The step word alone works too ("ten kilohertz"). Same value as the step dropdown by the mic button — either one updates the other, and it is the same step the spectrum mouse wheel uses ([§5.4](#54-spectrum-display)) |
| Set mode | "mode U S B", "set mode L S B", "mode ritty", "mode data lower" (every mode in the mode list: C W, C W lower, A M, F M, data upper, data F M and so on — spell mode letters out one at a time; "wide f m" and "d v" on radios that have them) | Switches mode |
| Swap VFOs | "swap V F O", "swap A and B" | Exchanges VFO A and B contents |
| Set preamp | "set preamp off", "preamp one" (also two) | Preamp off / amp 1 / amp 2 (IC-7300 has two preamp stages) |
| Set attenuator | "attenuator off", "attenuator on" / "attenuator twenty d b" | The IC-7300's attenuator is a single 20 dB pad — on or off |
| Set AGC | "set a g c fast" (also mid, slow) | AGC speed. The IC-7300 has fast/mid/slow only — there is no off or auto |
| Set AF gain | "set a f gain fifty" / "audio gain fifty" (0–100 in the steps listed in the phrase editor, or "mute" / "maximum") | Sets the AF (volume) level |
| Set RF gain | "r f gain seventy", "set r f gain one hundred" | Sets RF gain, 0–100 |
| Set squelch | "squelch thirty", "set squelch zero" | Sets the squelch threshold, 0–100 |
| Noise reduction | "noise reduction off", "noise reduction on", "n r forty" | Off, on, or on at that level (0–100) in one command — a level turns NR on as well as setting it |
| Noise blanker | "noise blanker off", "n b on", "noise blanker fifty" | Same pattern as NR: off, on, or on at a level |
| Notch filter | "notch off", "notch auto", "notch manual" | Selects auto notch, manual notch, or neither. Each choice sets both notches, so one can't be left running under the other |
| Audio peak filter | "a p f off", "audio peak filter narrow" (also wide, medium) | CW audio peak filter width |
| Set TX power | "transmit power fifty", "set power one hundred" | Sets transmit power as a percentage — 100 is full power (100 W SSB/CW/FM, 25 W AM) |
| Set mic gain | "mic gain fifty", "microphone gain sixty" | Sets microphone gain, 0–100 |
| Speech processor | "processor off", "speech processor on", "compressor forty" | Off, on, or on at that compression level |
| Transmit | "start transmitting" / "transmit on"; "stop transmitting" / "go to receive" | Radio keys up once you say "confirm" (see below) / drops back to receive straight away |
| Split | "split on" / "enable split"; "split off" / "simplex" | Split operation toggles |
| Antenna tuner | "tuner on" / "antenna tuner on"; "tuner off" / "bypass tuner" | Puts the internal tuner in line or bypasses it |
| Auto-tune | "tune antenna" / "start tuner" / "match antenna" | Starts an auto-tune cycle. Say it again while one is running and it stops — the spoken confirmation says which of the two it did ("Tuning antenna" or "Stopping antenna tuner"). Starting a cycle needs a clear match (see below); stopping one does not. Note there is no bare "tune": that word belongs to "tune up" / "tune down" |
| Custom commands (macros) | "copy a to b" / "copy b to a" | Sends the CI-V command attached to that phrase. Those two ship as defaults; you can add your own for anything in the IC-7300's CI-V command set — see [§17.6](#176-adding-your-own-commands) |
| IF filter width | "filter wider" / "filter narrower" | Moves the IF passband one step along the radio's own filter ladder and **speaks the new width in hertz** — "Filter narrower, 2400 hertz". The step size is the radio's, not a fixed number of hertz: 50 Hz below 500 Hz, 100 Hz above it, and 200 Hz in AM. It stops at the ends of the ladder rather than wrapping, and says so — at the narrowest setting, "filter narrower" answers **"Already at the narrowest, 50 hertz"** instead of repeating the ordinary read-back. In FM there is no adjustable width and IWC says so |
| Status read-back | "what frequency", "what mode", "what band" | IWC speaks the current value out loud — nothing is sent to the radio |
| Help | "help", "what can I say" | IWC speaks a short list of the available command categories |

> ℹ️ **Every voice command is now wired to the radio.** Earlier builds had two — band up/down and filter wider/narrower — that the speech engine recognised but that changed nothing on the radio; they spoke an "isn't available yet" message rather than a false confirmation. Both now work, and this section no longer has a second table.

A few notes on phrasing:

- **Spell out mode letters.** Say "U S B" (three letters), not "USB" as a word — the speech engine handles letter-by-letter spelling much more reliably for short acronyms.
- **Fractional frequencies are spoken digit-by-digit** after "point". "Fourteen point zero seven four" parses as 14.074, not "fourteen point seventy-four". Say "zero", not "oh": "oh" was taken out in v1.7.1-pre2 because the speech engine confused it with "two".
- **"megahertz" is optional.** Both "set frequency to fourteen point zero seven four megahertz" and "tune to fourteen point zero seven four" work — say it or skip it.
- **MHz only — no kHz.** The grammar recognises frequencies in whole-or-decimal **megahertz**, on HF, 6 m and 4 m, plus 144 to 148 MHz (2 m) and 430 to 450 MHz (70 cm) on radios that have them, such as the IC-9700 (*new in v1.7.1-pre1*). **Only whole MHz in or at the edge of an amateur band can be said**: 1, 2, 3, 4, 5, 7, 10, 14, 18, 21, 24, 28, 29, 50 to 54 and 70, plus 144 to 148 and 430 to 450 (*new in v1.7.1-pre2*). The speech engine mixes up "-teen" and "-ty" words (fifteen and fifty, thirteen and thirty), so the in-between MHz are left out: "tune to fifteen point two" isn't a command, and "fourteen" can't turn into "forty". For a frequency outside the ham bands, use the keyboard or the mouse. Whole megahertz can also be said digit by digit: "tune to one four point zero seven four" works as well as "tune to fourteen point zero seven four", and 2 m and 70 cm can be "one four four", "one forty four" or "one hundred and forty four". A voice pack saved by an older version gets the new words when IWC loads it; your own words are kept. It does **not** recognise kilohertz input. If you say something the grammar can't parse — e.g. "tune to thirty kilohertz" — the engine will fuzzy-match to the nearest valid phrase (perhaps "tune to three point eight") and act on that instead. **Listen to the spoken confirmation** that follows every command: it tells you exactly what got recognised, which is the safety net against misrecognition. For sub-MHz tuning (LF, MF, down to the IC-7300's 30 kHz lower limit), use the mouse or the keyboard-driven frequency display instead — see §16.7.
- **Levels come from a fixed list, not any number you like.** The controls that take a 0–100 level — AF gain, RF gain, squelch, NR, NB, TX power, mic gain, processor — recognise **zero, ten, twenty, twenty five, thirty, forty, fifty, sixty, seventy, seventy five, eighty, ninety** and **one hundred** (also "maximum" or "full"). A number that isn't in that list will be fuzzy-matched to the nearest one that is, so listen to the spoken confirmation. The full list per command is in the phrase editor, and you can add or remove values there.
- **Bands supported:** 160, 80, 60, 40, 30, 20, 17, 15, 12, 10, 6 and 4 metres, plus 2 m and 70 cm on a radio that tunes them (the IC-7100 and IC-9700). On a radio without them, "two metres" does nothing. The default frequency picked for each band is roughly the FT8 / digital hangout — adjust with a follow-up "set frequency to …" or "tune up" / "tune down".
- **"Fine step up" / "fine step down" are gone.** They were shortcuts for the microphone UP/DN keys on the Yaesu radio IWC grew out of, and CI-V has no equivalent command. "Tune up" / "tune down" with the step size set to 10 Hz does the same job. If you are upgrading, your saved phrase pack is replaced by the new defaults the first time you run this version — the noise-reduction and noise-blanker macros it carried are now proper commands with their own phrases, and the two would have competed for the same words. The previous pack is snapshotted into **Show version history** the next time you save.
- **The antenna-tuner commands were added later, and your saved pack keeps up.** If you already have a phrase pack — including a translated or customised one — the three tuner commands are added to it on first run of this version, in English, with everything you had left untouched. They show up in the phrase editor like any other command, so you can reword or translate them there.
- **Scots variants** are accepted where they're in the default phrase list — e.g. "tune tae fourteen point zero seven four" works the same as "tune to …". Add your own in the phrase editor (§17.6) for any command you like.

**After every command, IWC speaks a short confirmation** through the PC's default audio output:

- *"Move to fourteen point zero seven four megahertz, successful"* — for SetFrequency.
- *"Move to 20 metres, successful"* — for SetBand.
- *"Mode U S B, successful"* — for SetMode.
- *"Swap V F O, successful"* — for SwapVFO.
- *"Tune up, successful"* / *"Tune down, successful"* — for nudge.
- If the command was rejected (e.g. frequency out of range), the suffix is *"unsuccessful"* instead.

This is a primary accessibility feature: a partially-sighted operator can drive the radio without watching the screen and hear exactly what happened to each command. The confirmation also doubles as the safety net for misrecognition — if you said "tune to fourteen" but heard *"Move to eighteen megahertz, successful"*, the spoken readback tells you the engine misheard and you can issue the command again. Disable in **Settings → Voice Control → Speak confirmation after each voice command** if you find it chatty.

### 17.2 Enabling voice control

1. Open **Settings** in the IWC top navbar.
2. Scroll to the **Voice Control** section.
3. Tick **Enable voice control**, then click **Save**.
4. **Restart IWC.** The speech engine is loaded once at startup; the toggle takes effect on the next launch.
5. Confirm the **Windows speech recognition pack for your active language** is installed. Open Windows → Settings → Time &amp; Language → Speech and check the installed-languages list. The active language defaults to English (United Kingdom) — if it isn't listed, install it from there (most UK Windows installs already have it). The **Active language** dropdown in the Voice Control section lets you switch to any other installed language pack (see [§17.7](#177-more-languages)).
6. **Pick the microphone and speaker.** In the same Voice Control section, **Microphone** chooses which recording device the recogniser listens to and **Announcement speaker** chooses where the spoken confirmations play. Both take effect immediately, and neither changes your Windows defaults, so WSJT-X and other apps are undisturbed. Leave either on *Windows default* to follow the system setting.

   > ⚠️ **IC-7300 USB gotcha.** Connecting the IC-7300 by USB adds a **"USB Audio CODEC"** device to both the recording and playback lists, and Windows often makes it the default. If voice control is left on *Windows default* when that happens, it ends up "listening" to the radio's received audio instead of your microphone (so nothing you say is recognised), and the spoken confirmations get routed into the radio's USB input instead of your speakers. Picking your real microphone and speakers in the two dropdowns sidesteps this entirely.

   > **Windows "Voice Clarity" and other microphone enhancements.** IWC works with them on or off — the recogniser only needs a clean level, and IWC sets that itself. Clarity's noise suppression can help in a noisy shack but is tuned for calls and can soften consonants, so if you want to try it, use **Test this pack** (§17.6) with a few commands each way and keep whichever is rejected less. Whatever you choose, **don't toggle it while IWC is running** if you can help it: Windows re-initialises the microphone underneath the app, and the next press of the mic button spends a moment reopening it (you'll see *"stopped delivering audio — reopening it"* in the log) before it can listen.

7. **Teach Windows your voice. This is required, and takes about 15 minutes.** Windows' speech engine doesn't know your voice until you train it: the training wizard has you read sentences aloud and learns how you speak. Voice Control uses that engine, so without training it mishears words (fifteen as thirteen, for example) or isn't sure enough to act on them. Allow about 15 minutes to do it in one go. Use the microphone you'll use for Voice Control, in the room you'll use it in.

   - **Windows 11**: the wizard is still there, but Settings no longer links to it. Press **Win + R**, paste this line and press Enter:

     `C:\Windows\System32\Speech\SpeechUX\SpeechUXWiz.exe UserTraining`

     Or press **Win + R**, type `control /name Microsoft.SpeechRecognition` and press Enter, then click **Train your computer to better understand you**. If it asks you to set up the microphone first, do that.
   - **Windows 10, 8.1 and 7**: **Control Panel → Ease of Access → Speech Recognition → Train your computer to better understand you**.

   You can run it more than once; each run adds to what it has learned. A new microphone or a different room may need another run. When it's done, test your words on the **Voice Setup** page (§17.8).

   **Mac and Linux**: Voice Control runs on the Windows host only, so there's nothing to train on a Mac. On a Mac or Linux host, Voice Control isn't available; it needs IWC running on a Windows PC.

After restart, you should see a **mic button on the Index page beside the VFO panel**, next to the band/mode controls. The Radio panel has a **VOICE** key next to **MONI** that does the same job ([§5.20](#520-radio-panel)). If you don't see either, jump to [§17.4 Troubleshooting](#174-troubleshooting).

### 17.3 Using the mic button

The mic button is a **press-and-hold** control — it doesn't latch. Hold it to listen, release to process. The **VOICE** key on the Radio panel works the same way.

1. **Press and hold** the mic button. The button colour changes to indicate the speech engine is listening.
2. **Speak the command clearly** at a normal volume.
3. **Release** the button. The engine processes what it heard.
4. If the phrase matched the grammar, the radio responds within a fraction of a second. The button returns to its idle colour.
5. Bold text under the button shows the **last phrase recognised** and which command it matched — useful for spotting misrecognitions ("set frequency to forty metres" instead of "go to forty metres", say).

**Right-click** the mic button, or the Radio panel's **VOICE** key, for the list of commands you can say. The **Voice Setup** link at the top of that list opens the page where you test each word with your own voice (§17.8).

If you change your mind mid-phrase, just release the button without speaking. Nothing is sent to the radio unless a full grammar match is found.

**Low-confidence matches are rejected.** If you say something the engine isn't sure about — a phrase outside the grammar, background noise during PTT, an ambient TV in the room — the recognition is dropped rather than fitted to the closest rule. This stops random audio from accidentally firing a "set mode" or "go to band" command that would change the radio's state without you intending it. The "Last heard" hint under the mic button shows what the engine almost picked up; the Diagnostics block on the Settings page logs it as "Low-confidence match".

**Commands that transmit have to be confirmed.** The recogniser always picks its closest phrase, so ordinary speech can be taken for a command: in testing, the word "transmission" matched "transmit on" with a high score. So "transmit on" and the other transmit phrases, "tune antenna", and any custom macro that keys the radio never act straight away. You hear *"Are you sure?"* and the voice status shows that it's waiting. Say **"confirm"** within 6 seconds and the command runs. You can keep holding the button or let go and press it again. If you say any other command, or say nothing, the radio stays on receive and the transmit command is dropped. The question doesn't contain the word "confirm", so that the app can't hear itself through your speakers and answer its own question.

The transmit command and "confirm" must each score 0.85 or better, where other commands need 0.5. Below that the radio stays on receive, and if spoken confirmations are on you hear *"Not transmitting, not heard clearly"*. A distant or low-quality microphone may rarely reach 0.85: if so, those commands will need repeating, or use the button on screen. Commands that stop transmitting aren't affected: "stop transmitting" needs only the normal score and no "confirm", as does "tune antenna" while a tuning cycle is running.

The Settings page → Voice Control section has a **Diagnostics** block that shows the current state of the engine, the last phrase heard, the last intent matched, and any error message. Open it in another browser tab if you want a live view of what voice control is doing.

### 17.4 Troubleshooting

**No mic button on the Index page.**
- Did you tick "Enable voice control" in Settings *and* restart IWC? The toggle only takes effect on next launch.
- The IC-7300 is a single-receiver radio, so there's one mic button beside the VFO panel — that's expected, not a fault.
- Open the Settings page → Voice Control → Diagnostics. If the **State** is anything other than `Idle`, there's an engine error — read the **Last error** line.
- If Diagnostics shows the active language's Windows speech pack isn't installed, install it (Windows → Settings → Time &amp; Language → Speech → Add a language) — see [§17.2](#172-enabling-voice-control).

**Mic button is there but commands don't do anything.**
- Open the **Diagnostics page** (`http://localhost:8080/Diagnostics`), click the **Voice Control Log** button at the top, then click **Refresh**. This shows the recent voice events (start / stop / heard / rejected / dispatched) from today's log without you having to find or parse the raw log file. Click **Copy to clipboard** to grab them for a bug report.
- You should see `SAPI recogniser ready` shortly after IWC startup and a `Rejected (best alt: '…')` line for each unmatched press. The "best alt" is the engine's best guess at what you said — if it's wildly wrong, the mic itself may have a problem (try Windows Sound settings → Input → speak and see if the level meter responds).
- **Check the microphone.** If the `Rejected` line is empty or nonsense every time, the recogniser is probably listening to the wrong device — most often the IC-7300's **"USB Audio CODEC"**, which grabs the Windows default slot when you plug the radio in, so the engine is hearing the radio's receive audio, not you. Pick your real microphone in Settings → Voice Control → **Microphone** (see [§17.2](#172-enabling-voice-control)).
- **No spoken confirmation?** If commands work but you hear nothing, the announcements are going to the wrong output (again, often the radio's "USB Audio CODEC") — pick your speakers/headset in Settings → Voice Control → **Announcement speaker**.
- If the log shows `Rejected (best alt: '<your phrase>')` and your phrase looks correct, the grammar wording isn't matching what you said. Try one of the alternative phrasings listed in [§17.1](#171-what-you-can-say), or open a [GitHub discussion](https://github.com/mm5agm/Icom_Web_Control/discussions/new?category=ideas) and propose a new phrasing.
- The raw log file lives at `%APPDATA%\MM5AGM\Icom Web Control\logs\iwc-YYYYMMDD.log` if you ever need the unfiltered version (e.g. CAT command traffic, SDR worker status, etc.), but the Diagnostics page is the right tool for voice-specific issues.

**"Tune up" doesn't seem to do much.**
- The step size is shown (and changeable) in the dropdown next to the mic button, default **10 kHz**. If it's set small (e.g. 1 Hz or 10 Hz) the movement can be easy to miss. Change it with the dropdown or by voice: "set step ten kilohertz". This is the same per-VFO step the spectrum mouse wheel uses ([§5.4](#54-spectrum-display)), so setting it here changes the wheel too.
- If you need bigger jumps use "set frequency to …" or "go to … metres" instead.

**Speech engine works for a while then stops responding.**
- The usual cause is Windows re-initialising the microphone underneath the app — toggling Voice Clarity or another enhancement, a sample-rate change, or the mic being unplugged and plugged back. IWC notices on the next mic-button press and reopens the microphone itself (the log shows *"stopped delivering audio — reopening it"*), so press again and it should be back. If it isn't, check the **Microphone** dropdown in Settings still names your mic — after a re-plug Windows can renumber devices — and if it still won't respond, restart IWC and report it on GitHub with the log.

### 17.5 Privacy

- All speech recognition happens **locally on your PC** through the Windows SAPI 5 engine. No audio is uploaded to Anthropic, Microsoft, Amazon, or anyone else.
- Recognised phrases are written to IWC's log file (`iwc-YYYYMMDD.log`) so that misrecognitions can be diagnosed. If that's a concern, set the log retention / rotation in Settings, or simply disable voice control when not in use.
- Nothing leaves the PC except the CI-V commands going to the radio over the serial port.

### 17.6 Adding your own commands

The voice command grammar is **data, not code** — it lives at `%APPDATA%\MM5AGM\Icom Web Control\Grammars\<culture>\Commands.<culture>.json` and is edited live from **Settings → Voice Control → Voice Phrases**:

- **Voice Phrases editor.** Every command family from the [§17.1](#171-what-you-can-say) table is listed with its trigger phrases in an editable grid — add, remove, or reword phrases, one or more per row, comma-separated. **Save phrases** writes immediately and takes effect with no restart; **Validate** checks for empty/duplicate entries before you save; **Reset to defaults** restores the built-in English (UK) set.
- **Test this pack.** A dry-run tester — speak a command and see what's recognised without sending anything to the radio, useful for checking a reworded phrase actually matches before trusting it live. In the window, hold **Hold to speak**, say the command and let go; the **Trace** shows what was heard and how sure the recogniser was. **Dry run** is ticked when the Settings page loads. If you untick it, commands really go to the radio. A command that transmits shows **Say confirm** in the Trace and goes no further until you say "confirm", dry run or not.
- **Version history.** Every save (and every pack import) snapshots the previous version — up to the last 5 — so a bad edit or import can be undone from **Show version history**.
- **Export / import as a language pack.** **Export language pack** bundles the current phrases, a generated `.srgs` reference copy, and author/description metadata into `IWC-VoicePack-<culture>-vN.zip` — share it on the [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) group. **Preview import** lets you inspect another pack's contents before installing it.
- **Open user grammars folder** jumps straight to the `Grammars\` folder in Explorer if you'd rather hand-edit the JSON or inspect the generated `.srgs` file (a human-readable reference copy, not what the engine actually loads).
- **Custom Commands.** The one place you can add a command IWC has no built-in intent for. A row is a name, the phrases that trigger it, and the **CI-V command** to send, written as hex bytes — command, sub-command, data — exactly as they appear in the CI-V reference in the IC-7300 manual. `16 40 01;` is noise reduction on; chain commands with `;`, e.g. `16 40 01;16 22 01;` for NR on *and* NB on in one phrase. (NR and NB have built-in commands of their own now — the example is here because it shows the syntax, and because chaining is the thing only a custom command can do.) Spaces are optional (`164001;` is the same command). IWC adds the framing and the radio's address itself, so a Custom Command chooses *which* command is sent and nothing more. The Category column is free text — type a new name to start a new group.
- **Advanced mode** (off by default) allows a Custom Command to use any CI-V command, not just the command bytes the built-in Core Commands already send. The radio's power command (`18`) is one of the ones it unlocks — worth knowing before you turn it on, because over the IC-7300's USB CI-V link a power-off drops the serial port with it, and the radio can't then be switched back on remotely. Only enable Advanced mode if you trust the source of any pack you import.

If there's a particular command or phrasing you'd like added to the *built-in* defaults (as opposed to your own local edit), please file it as a GitHub issue or discussion.

### 17.7 More languages

Only **English (UK)** ships as the built-in default, but the language pack system itself is already multi-language. An **English (US)** pack is also available — same commands and phrases as the UK default, with US spelling ("meters" instead of "metres"). Get it from `/voice-packs/IWC-VoicePack-en-US-v3.zip` on your running IWC instance and install it via **Preview import** below.

1. **The Windows speech pack for the target language must be installed** on the operator's PC (Windows → Settings → Time &amp; Language → Speech → Add a language). Microsoft ships full recognition packs for US English, French, German, Spanish, Italian, Japanese, Mandarin Chinese, Brazilian Portuguese and Australian English (the list shifts between Windows releases). Some languages only ship voice synthesis, not recognition — those can't be used for voice control regardless of what IWC does.
2. **A phrase pack for that culture.** The **Active language** dropdown in Settings → Voice Control lists every culture with an installed pack (a ✓ or ⚠ shows whether Windows also has a matching recogniser). Installing a new one means either importing a `IWC-VoicePack-<culture>-vN.zip` someone else has authored and shared (**Preview import** → **Install**), or hand-authoring `Commands.<culture>.json` and dropping it into `Grammars\<culture>\` via **Open user grammars folder** — the semantic keys (intent names, parameter vocab) stay identical to the English defaults, only the phrases change.
3. **Switching locale takes effect immediately** — no restart needed, unlike the initial enable toggle.

The **Voice Phrases editor** itself currently only edits the **en-GB** pack in place; editing an *installed non-English pack* through the same in-app grid isn't wired up yet — for now, translate by hand-editing that culture's JSON file directly, or ask a fluent speaker to export their pack after editing it locally. If you'd like a particular language prioritised for a built-in default, or want the editor to support editing other locales directly, please open a GitHub discussion or issue and mention it.

### 17.8 Voice Setup: test your words

(*new in v1.7.1-pre2*)

**Voice Setup** shows every voice word as a big tile, so you can test each one with your own voice, your own mic and your own room. Open it from **Settings → Voice Control → Open Voice Setup**, from the link at the top of the voice command list (right-click a mic button or the Radio panel's **VOICE** key), or go to `/voice-setup`. Voice control must be turned on, and the Windows speech pack for the active language installed (§17.2). **Teach Windows your voice first** (§17.2, step 7): untrained, most number words fail.

**Nothing is sent to the radio from this page.** It only listens and shows what it heard, so it's safe to test any word.

**Testing a word**

1. Click (or tab to and press Space on) a tile. A big **Say "fourteen"** appears, with a beep.
2. Say the word. You get three tries in a row, each up to 8 seconds. After each one the screen shows **✓ Heard**, **✗ Not heard**, **~ Nearly**, or the word it heard instead.
3. The tile then shows the result:
   - **Green ✓ Works**: all three tries were heard, and none was heard as a different word.
   - **Red ✗ Not heard**: at least one try was missed, or heard as another word. If it heard another word, the tile shows it ("heard: forty").
   - **Orange ~ Nearly**: the speech engine's best guess was the right word, but it wasn't sure enough to act on it (the tile shows how sure, for example "nearly (35%)"). Live voice control would ignore a try like that. Say the word a little more clearly or closer to the mic, or train Windows to your voice (below).
   - **Orange, Not tested**: not tried yet with this mic and language.

   The three dots on a tile are the last three tries: green for heard, orange for nearly, red for missed.

Each try is heard against all the words in the group, not just the one on the tile. That's how a near miss shows up: if you say "fourteen" and it hears "forty", you know those two sound too alike for this mic.

**The groups**

- **Numbers**: the words every frequency is made of: the whole MHz you can say (only those in the ham bands your radio tunes, see §17.1: no 144 or 430 MHz words on the IC-7300MK2), the digit words after the point ("zero" to "nine"), the decimal word ("point"), "megahertz" and the start words ("tune to"). "Twenty one" has no tile of its own: once "twenty" and "one" work, it does too.
- **Whole frequencies**: a few full frequencies said in one go, such as "tune to fourteen point zero seven four megahertz". Words that work alone can still fail in a run. If one fails, check the red Numbers tiles first. 2 m and 70 cm examples appear only on radios that tune those bands.
- **Modes**: one tile per mode word, in the same order as the mode list on the main page. Each tile is headed with the mode as the list names it (**DATA-U**, **RTTY-L**, **CW-L**), with the word to say underneath, such as "data upper" or "ritty". A mode with two words has two tiles. **WFM** appears only on the IC-7100, and **DV** on the IC-7100 and IC-9700.
- **Bands**: the words for each band, and the start word. Bands your radio can't tune are left out: "two metres" and "seventy centimetres" show only on a radio with 2 m and 70 cm, such as the IC-7100 or IC-9700. The IC-9700 has no HF, so its band tiles are 2 m and 70 cm only.

The tiles come from the active voice pack, so if you change a phrase in the **Voice Phrases** editor, or switch language, the tiles change too.

**The bar under the tiles**

- **Back** and **Next** move between pages. **Page 2 of 4** says where you are.
- **Test this page** tests every tile on the page that isn't green, one after another, so a switch user doesn't need to pick each tile. When the whole page is green it tests them all again. **Stop testing** (or **Stop** on the big panel, or Esc) stops after the current try; a word stopped part-way isn't saved.
- **Grid size** sets the number of columns and rows, each 1 to 6. 3 × 3 suits a tablet across the room; 5 × 5 suits a big monitor. The word text grows and shrinks with the tiles, and the page tells you if it's getting too small to read. The size is saved with your settings.
- **Hear tries** plays back what the speech engine heard on a tile's last try. Tap **Back to testing** when done.
- **Not for me** is for words you'll never say. Tap it, then tap each tile you won't use, such as "one seven metres" if you always say "seventeen metres". The tile goes, and the word leaves your voice words, so the speech engine stops listening for it and can't mishear something else as it. Tap **Back to testing** when done. See **Words you won't say** below.
- **Undo** brings back the last tile you hid, and its words.
- **Show hidden (3)** brings back every hidden tile and its words (tap twice to confirm).
- **Clear results** wipes the results for this language and mic (tap twice to confirm). Your voice words are not changed.

**Words you won't say**

You only need to test the words you'll use. **Not for me** takes a word out of your voice words only where something else still says the same thing, so every mode, band and frequency can always be said:

- **Modes and Bands**: the word leaves your voice words, unless it's the only word for that mode or band, or the only start word. Then the tile is only hidden, and a message says why.
- **Numbers**: the digit words, "point" and "megahertz" are in every frequency, so those tiles are only hidden. Other number words leave the frequency names that use them, where the number keeps another name: hiding "hundred" takes out "one hundred and forty four" but keeps "one forty four".
- **Whole frequencies**: only hidden.

Hidden tiles are kept per language, in `%APPDATA%\MM5AGM\Icom Web Control\Voice\setup-hidden.json`. To bring a word back by hand, add it again in the **Voice Phrases** editor.

Results are kept per language and per microphone, in `%APPDATA%\MM5AGM\Icom Web Control\Voice\setup-progress.json`, so a new mic starts a fresh set. No recordings are kept.

**If a word keeps failing**, try it a little louder or closer to the mic, or try a quieter room. You can add other words for it in the **Voice Phrases** editor (for example "niner" for nine) and test those. A later version will suggest other words on the page itself.

**If words still come up ~ Nearly or Not heard**, run the Windows voice training again ([§17.2](#172-enabling-voice-control), step 7). Each run adds to what it has learned. Then test the failed words again here.

---

## 18. CW Reader

The **CW Read** button on the main control panel opens a reader that listens to the radio's receive audio and prints the Morse it hears as text. It also offers a **Reader Mode** button that sets the radio up for decoding and puts your settings back afterwards, a **ZIN** button that tunes the signal onto your pitch, a transcript of everything it decoded, and a form that turns a contact into a line in an ADIF log.

Nothing here transmits. The reader only listens. To answer the station you are reading, use **CW Send** ([§19](#19-cw-send)).

If you move VFO A out of CW (to RTTY or SSB, say) and it stays there for two seconds, the panel closes itself and a screen reader hears "CW reader closed, mode is now ...". Only the panel closes. The reader keeps running, as it does when you close it with **×**, so your copy is still there when you open it again. A brief change, such as a band change or a memory recall passing through another mode, does not close it.

The **↗** button in the panel's title bar opens the reader in a window of its own, which you can put on a second monitor ([§5.18](#518-pop-out-windows)). That window doesn't close when the mode changes. Instead it says it is paused, and carries on as soon as VFO A is back in CW. **Log QSO** stays on the main page and isn't in the pop-out window.

The decoder itself is shared with my Yaesu app, so the two read Morse identically — what differs is only how each radio is asked for a narrow filter.

![The CW Reader panel: Stop, Clear, Reader Mode ON, ZIN and Log QSO across the top with the Follow and Tune switches; decoded text on the left with callsigns, CQ and 5NN picked out in colour; the tone-finder spectrum and the phasor circle on the right; the signal line along the bottom reading tone 679 Hz, pitch 700 Hz, filter 250 Hz, 24 wpm, SNR 15 dB](pictures/CW-Reader.png)

If CW is new to you, read [§18.1](#181-if-cw-is-new-to-you) and [§18.2](#182-what-to-expect-from-a-machine-reading-morse) first. They are short, and between them they save most of the disappointment people have with machine copy.

### 18.1 If CW is new to you

The panel uses a handful of words that are second nature on the CW bands and mean nothing off them. None of it is hard, but the controls make a great deal more sense once you know what they refer to.

| Word | What it means here |
|---|---|
| **Pitch** | The note a CW signal comes out as. A receiver does not reproduce a Morse carrier — it beats against it to make an audible tone, and the tone you get depends on exactly where you tune. Pitch is the note you have asked for, set in the CW Keyer panel ([§5.12](#512-cw-keyer-panel)), 300–1050 Hz. Pick one, learn it, and leave it alone: 600–700 Hz suits most ears, and a lower pitch tires you less over a long session. It is also the note the reader listens for — so every station you want to copy has to be tuned onto it. |
| **Zero beat / on pitch** | Tuned so the station sings at exactly your pitch. **ZIN** ([§18.8](#188-zin---zero-in-on-the-signal)) finishes that job for you once you are close. |
| **WPM** | Words per minute — the sending speed. As a rule of thumb, 12–18 is learner speed, 20–25 ordinary QSO speed, 30 and up contest speed. The reader reports the speed it has locked onto, which is a useful check on whether you are ready to answer. |
| **Break-in** | Whether the keyer actually puts you on the air. **Off** means the radio keys its own sidetone and transmits nothing — the practice setting. **Semi** transmits and drops back to receive after the Delay time. **Full** (also called QSK) lets you hear the band in the gaps between your own dots. |
| **CW-U / CW-L** | Which side of the signal the tone is taken from. Both copy the same station equally well and the reader is happy with either; the difference is which way the dial reads, and which side interference falls on. Stay on **CW-U** until you have a reason not to. |
| **IF width** | How wide a slice of the band reaches the audio. SSB uses about 2.4 kHz; CW wants 250–500 Hz. A wide filter on a busy CW band puts half a dozen stations into the decoder at once, and it will read none of them. On the IC-7300 the CW ladder runs in 50 Hz steps to 500 Hz, so whatever you pick is what you get — see [§5.8](#58-if-width-if-shape-filter-slot-and-af-gain). |
| **FIL1 / FIL2 / FIL3** | The IC-7300's three filter slots. Each one remembers its own width and shape, and the radio is always using one of them. This is the thing to understand before Reader Mode surprises you: **narrowing the filter writes the new width into whichever slot is currently selected**, over whatever was in it. Keep FIL3 as your narrow slot and select it before you start reading, and Reader Mode only ever disturbs the one you had set aside for the job. |
| **IF Shape** | SHARP or SOFT skirts, per slot. SHARP for digging a signal out; SOFT is easier on the ear. The decoder is happier on SHARP. |
| **APF** | Audio Peak Filter — a sharp resonance at the CW note, on top of the IF filter. On the IC-7300 it is a four-way selector — **Off / Wide / Mid / Nar** — not a switch with a frequency, so there is nothing to tune. Reader Mode picks **Mid**, for the reason in [§18.7](#187-reader-mode). |
| **AGC** | How fast the receiver's gain recovers. It matters more for CW decoding than anyone expects — see [§18.7](#187-reader-mode). Reader Mode sets **MID** and puts yours back afterwards. |
| **RST, 599, 5NN** | The signal report: readability 1–5, strength 1–9, tone 1–9. On CW almost everyone sends **599** regardless, and often abbreviates it to **5NN**, because `N` is a shortened `9`. The reader recognises both. |
| **DE, CQ, K, TU, 73, QRZ?** | The standard shorthand. `CQ` is a general call, `DE` means "from" and is followed by the caller's own callsign, `K` invites the other station to transmit, `TU` is thank you, `73` is best wishes and ends the contact, `QRZ?` asks who is calling. The reader tints these in the decoded text, so you can find the shape of a QSO at a glance. |

**No roofing filters here.** If you have read about roofing filters, or used a superhet like the Yaesu my other app drives, you will look for that control and not find it. There isn't one: the IC-7300 is a direct-sampling SDR, so the only filter between the antenna and the decoder is the DSP IF filter above. That is one less thing to get right — narrow the **IF Width** and you have narrowed everything there is to narrow.

**The five things the reader needs, in the order they are usually the problem:**

1. **IWC can hear the radio.** Pick the radio's USB codec under **Settings → CW Reader** — and pick the right one of the two entries Windows shows, because the wrong one is silent and reports no error at all. [§18.3](#183-choosing-the-audio-device) is about nothing else, and it is the single most common first-time failure.
2. **The radio is in CW.**
3. **The station is on your pitch.** Not merely audible — on your pitch. This is the most common reason a perfectly readable signal prints nothing.
4. **The filter is narrow.** **Reader Mode** ([§18.7](#187-reader-mode)) does this for you in one click.
5. **Your expectations are calibrated.** [§18.2](#182-what-to-expect-from-a-machine-reading-morse) covers that, and it matters more than the other four.

### 18.2 What to expect from a machine reading Morse

I want to be straight about this before describing the controls, because it is the thing that surprises people.

On a strong, clean, machine-sent signal the reader is close to perfect. On a marginal one it prints plausible-looking rubbish that looks exactly the same as good copy — the same confident letters, the same spacing. It has no way of knowing the difference, and neither has the screen. My own measurements have had it report full confidence on nearly six hundred characters of complete junk.

Two consequences are worth taking on board early:

- **The reader is an aid to your ears, not a replacement for them.** Operators who copy by ear use it to catch the callsign they missed. It is not a route to working CW without learning it, and if you try to run a QSO purely from the screen you will eventually send `TU 73` to a station that was calling somebody else.
- **Hand-sent Morse is much harder for it than machine-sent.** A good fist reads well; a poor one may not read at all even when a human copies it comfortably. That is the decoder's limit, not your receiver's.

That is why the **status line** under the text matters as much as the text. It tells you which of the two you are looking at:

| What it says | What it means |
|---|---|
| `signal` / `no signal` | Whether there is a keyed tone in the passband at all. |
| `nothing readable - the tone is breaking up, not keying` | Something is there but it is not Morse — QSB, splatter, a chopped-up signal. The reader deliberately prints nothing rather than guessing. |
| `nothing readable - more than one signal in the passband` | Two or more stations are inside your filter. Narrow it, or move. |
| `tone 612 Hz` / `pitch 600 Hz` | The note it is tracking, and the CW pitch you have the radio set to. |
| `off pitch - tune +120 Hz` | The signal is not on your pitch. Tune, or press **ZIN** ([§18.8](#188-zin---zero-in-on-the-signal)). This is worth watching: a station that reads as very weak is often just sitting on the skirt of a narrow filter. |
| `filter 500 Hz` / `filter unknown` | The IF width the radio reported. Unknown means the reader is using a default search window rather than your passband — usually because the radio is in FM. |
| `search +/-250 Hz` | How far either side of your pitch it will hunt for a tone. It is half the filter width, clamped to between 100 and 500 Hz — so widening a 2.4 kHz filter further will **not** widen the search, and narrowing below 200 Hz will not narrow it. |
| `22 wpm` | Only shown once it has genuinely locked onto the keying. If it is absent, it does not know. |
| `SNR 14 dB` | Signal-to-noise in the audio passband. |
| `N frames dropped` | The PC could not keep up with the audio. See [§18.11](#1811-troubleshooting). |

Colour in the decoded text marks what *looks like* QSO traffic — procedural signals (`CQ`, `DE`, `73`), signal reports, and callsigns, with a callsign heard more than once shown brighter than one heard only once. Nothing is hidden and nothing is corrected: the colour is a hint about what the reader thinks it saw, laid over exactly what it decoded.

A reading that says `signal`, carries a `wpm` figure, shows an SNR in double figures and prints text you can make words out of is copy you can act on. Anything else, treat the text as a guess.

### 18.3 Choosing the audio device

The reader opens a Windows recording device directly — normally the radio's own USB codec, the same device WSJT-X or Fldigi use. Pick it under **Settings → CW Reader** ([§6.7](#67-cw-reader)) before you start.

**Pick "Microphone (… USB Audio Device)", not "Line (… USB AUDIO CODEC)".** The IC-7300's codec appears twice in the Windows list and only one of them carries the receive audio. Choose the wrong one and the reader opens it happily, reports no error at all, and shows `no signal` against a band you can plainly hear. There is no physical microphone involved — "Microphone" is simply the name Windows gives that endpoint. This catches nearly everybody once; [§6.7](#67-cw-reader) has the full explanation and how to confirm it in `mmsys.cpl`.

It is opened **shared**, so your logging or digital-mode software can hold the same device at the same time. You do not have to close WSJT-X to read CW. I have tested this directly rather than assuming it: two separate programs opened the same USB codec at once and both received audio throughout.

If no device is chosen, or the one you chose has been unplugged, the reader says so in words on the status line rather than sitting there printing nothing — with a **Set it up** button beside the message. It opens a small window listing your recording devices, marks the one that looks like the radio, and saves just that one choice, so you do not have to go and find the field in Settings.

### 18.4 Your first session, step by step

This is the whole thing from cold, on a band you have never listened to in CW. It takes a couple of minutes.

1. **Pick the audio device — once.** Settings → CW Reader → the **Microphone** entry for the radio's USB codec ([§18.3](#183-choosing-the-audio-device)). You only ever do this once.
2. **Set your pitch — once.** Open the CW Keyer panel with the **CW** button and set **Pitch** to 600 or 700 Hz. This is a decision, not a per-station adjustment — leave it there from now on.
3. **Select the filter slot you are willing to lose.** Reader Mode narrows whichever slot is selected, so pick **FIL3** on the VFO panel and let that be your CW slot. Skip this and it will narrow FIL1 instead, and your wide slot is gone until you set it back.
4. **Go to a CW segment.** 7.020 or 14.020 MHz will nearly always have something on a weekday evening. Set the mode to **CW-U**.
5. **Open the reader** with **CW Read**.
6. **Press Reader Mode.** The radio goes to a 250 Hz filter with APF Mid and AGC MID. Everything it changes is put back when you stop ([§18.7](#187-reader-mode)).
7. **Find a station.** Tune by ear, or click the signal on the spectrum display. Get it roughly right — ZIN finishes the job, it does not find the station for you.
8. **Press ZIN.** If it says `Moved +120 Hz` or `Already on pitch`, you are set. If it refuses, tune closer by hand and try again ([§18.8](#188-zin---zero-in-on-the-signal)).
9. **Press Start.** Watch the status line before you watch the text. You want `signal`, a tone within a few Hz of your pitch, and after a few seconds a `wpm` figure.
10. **If nothing prints**, read the status line and do what it says. `off pitch` means press **ZIN** again. `nothing readable - more than one signal` means you are sitting on top of two stations, so move. `no signal` means you are not on a station at all — or that you picked the silent "Line" device in step 1.

Once it is reading, turn **Tune** on for a minute ([§18.6](#186-the-tune-display)) even if you do not need it. It is the quickest way to get a feel for what "on pitch" actually looks like, and after a few stations you will be tuning by eye without thinking about it.

**Start it before you understand the band, not after.** The reader costs nothing to leave running and it writes a transcript, so if a callsign goes past while you were reaching for the mouse it is still on disk ([§18.9](#189-transcripts)).

Set your CW pitch in the CW Keyer panel ([§5.12](#512-cw-keyer-panel)) and tune the station onto it. The reader decodes at the pitch you are using, because that is the tone you have tuned the signal to — hunting for a note you are not listening to is not much use to either of you.

### 18.5 The panel controls

Along the top of the panel are seven buttons and two switches. The switches — **Follow** and **Tune** — are easy to miss because they do not look like the buttons beside them, and both are worth knowing about.

| Control | What it does |
|---|---|
| **Start / Stop** | Runs the decoder. Stop also restores your radio settings if Reader Mode is on. |
| **Clear** | Empties the on-screen text. The transcript file on disk is not touched, so this is safe to press when you move to a new station. |
| **Save** | Saves the text in the panel to a `.txt` file, headed with the UTC time. In Chrome and Edge on the PC running IWC it opens a Save dialog in the folder you saved to last time; in other browsers, or from another PC, the file goes to your browser's download folder. The panel keeps the last 20,000 characters, so for a whole session use the transcript ([§18.9](#189-transcripts)), which IWC writes for you. |
| **Reader Mode** | Sets the radio up for decoding, and puts your settings back afterwards — see [§18.7](#187-reader-mode). |
| **ZIN** | Tunes the signal onto your CW pitch — see [§18.8](#188-zin---zero-in-on-the-signal). |
| **Auto** | Moves the dial onto a station keying in your filter and sets the filter for its speed — see [Auto](#auto-tune-the-station-in-for-you) in §18.7. |
| **Log QSO** | Opens the log form — see [§18.10](#1810-logging-a-qso). |
| **Follow** *(switch, on by default)* | Keeps the newest text in view. See below. |
| **Tune** *(switch, off to start with)* | Shows the tuning display beside the text — see [§18.6](#186-the-tune-display). Once you have turned it on it stays on, including after a page reload, until you turn it off again. |
| **×** | Closes the panel. It does **not** stop the reader — see [§18.7](#187-reader-mode). |

**Follow** is the one to understand first, because the situation it exists for comes up in your first hour.

Leave it **on** and the text pane scrolls itself, so the character arriving right now is always the one at the bottom of the box. That is what you want nearly all the time, which is why it starts on.

Turn it **off** when you want to read back without being dragged forward. The moment that matters: the other station is part way through a long over and you want to check the callsign he sent thirty seconds ago before you answer. With Follow on, every new character yanks you back to the bottom and you never get to read it. With Follow off, the text stays exactly where you put it while decoding carries on underneath — nothing is lost, and turning Follow back on jumps you to the newest text again.

So the habit is: Follow off to read back, Follow on to carry on. The setting is remembered in that browser between sessions, so if you find you prefer it off, it stays off.

### 18.6 The Tune display

Turn **Tune** on and two small displays appear to the right of the decoded text. Between them they answer the two questions a beginner actually has: *is there anything there?* and *am I on it?*

**The passband spectrum** (the upper one) draws the slice of audio the reader is searching, with a fixed marker at your pitch. A signal shows as a peak. The tuning error is simply the horizontal gap between the peak and the marker — no number to interpret, no beat note to judge. A second marker shows where the reader believes the tone is, so if it has locked onto the wrong thing you can see that rather than guess at it. The axis deliberately does not move as you tune, because a scale that slides under you while you are turning the dial is worse than no display at all.

The caption beneath says the same thing in words: `On pitch (600 Hz)`, `Tone 140 Hz above the marker`, or `No signal. Marker at 600 Hz - a peak away from it means the dial is off.`

**The X-Y figure** (the lower one) is the zero-beat display, an idea borrowed from RTTY tuning indicators. It resolves the received audio against the pitch you asked for:

| What the figure does | What it means |
|---|---|
| Holds still | You are on pitch. This is what you are tuning for. |
| Walks anticlockwise | The station is high — one turn per second for every Hz off. |
| Walks clockwise | The station is low. |
| Smears into a ring | A long way off. Use the spectrum above it to see which way to go. |

Its caption gives the same thing numerically — `12 Hz high - turning anticlockwise, 12 turns a second`.

The two are complementary, which is why both are on screen. The figure is precise but blind: it only ever looks at the one frequency the reader is watching, so when it says nothing you cannot tell whether the band is empty or your dial is simply in the wrong place. The spectrum sees the whole search window and answers exactly that.

The Tune display is also the quickest way to understand why **ZIN** sometimes refuses. If the spectrum shows two peaks, or the reader's tone marker is sitting on something other than the obvious signal, ZIN is right to decline — moving the VFO then would take the station you *were* listening to straight out of a 250 Hz filter.

### 18.7 Reader Mode

**Reader Mode** is one button that sets the radio the way the decoder wants it, and remembers what you had so it can put it back:

- **CW mode** — if the radio is already on CW-U or CW-L it stays on the one you were using.
- **A narrow IF filter** — 250 Hz by default, configurable in [§6.7](#67-cw-reader). This is written into **whichever filter slot is currently selected**, so select FIL3 first if you would rather not lose your wide FIL1.
- **APF on**, at MID width, unless you have turned that off in settings.
- **AGC MID.** FAST recovers between the elements of a strong signal, and the decoder reads the pumping as gaps; SLOW smears a weak one. MID is the setting that is never wrong for CW.

Press it again, or press **Stop**, and your mode, filter width, APF and AGC go back exactly as they were.

This matters more than any amount of tinkering with the decoding itself. What a decoder is fed is most of the result, and a 2.4 kHz passband full of adjacent signals will defeat any decoder there is.

If you are new to CW, use it. Narrowing the filter is the single biggest improvement you can make to machine copy, and this is one button instead of four controls you have not learned yet. The one thing it may surprise you with is how much quieter the band suddenly gets — that is the filter doing its job, not a fault.

Several details worth knowing:

- **APF is set to MID, not NAR.** On SHARP, NAR is about 80 Hz wide. Morse keying puts real energy either side of the tone — at 20 wpm a dit is 60 ms, so the sidebands run to roughly ±17 Hz, and faster sending spreads them further. A filter that narrow starts rounding the very edges the decoder is timing. MID keeps nearly all of the rejection without doing that.
- **It leaves NB and NR alone.** If you have them on, you have them on for a reason, and each would be one more thing to put back. Turn them off yourself if the decoder is struggling — both chop the timing the decoder relies on.
- **It restores on Stop, not when you close the panel.** Closing the reader deliberately leaves it running — you can put the panel away and come back to it. Stop is when you have actually finished reading, so that is when the radio goes back to how you had it. A filter that quietly re-opened to 2.4 kHz in the middle of a QSO would be the worse surprise.
- **It survives a page reload.** IWC remembers your previous settings on the PC running it, not in the browser tab, so if you reload the page — or open IWC in a second browser — the button still knows what to put back. That is the whole reason it is a server-side feature rather than three quick commands from the page.
- **It does not survive quitting IWC.** The remembered settings live in the running app, so if you close IWC (or it restarts) while Reader Mode is on, the radio stays on the narrow filter with APF on and AGC MID, and the next IWC will not know what to put back. Press **Stop** before you quit, or put the filter, APF and AGC back on the radio yourself. The radio's own filter slot keeps the width Reader Mode wrote until you change it.
- **Starting from a non-CW mode.** From FM, SSB or DATA, Reader Mode switches to CW and puts your mode back on Stop, but the 250 Hz it wrote into the selected CW filter slot stays there — it has no earlier CW width to restore. If that slot was something other than 250 Hz, set it again by hand.

Reader Mode only touches VFO A.

#### Auto: tune the station in for you

**Auto** does for a CW station what the RTTY Tuner's Auto does for RTTY ([§20.3](#203-auto-working-out-what-you-are-listening-to)). Press it with a station keying somewhere in your filter, and it moves the dial so the station's tone sits on your CW pitch, then sets the filter for the speed it is sending. The status line says what it did, for example *Auto: 17 wpm, moved the dial -347 Hz onto pitch, filter 250 Hz, APF on.* If the reader is not running, Auto starts it.

It works in one or two steps:

1. **If the station can't be read yet** — well off pitch in a wide filter, with neighbours either side — Auto moves onto the tone and closes the filter to 500 Hz. That is usually what lets the reader start copying.
2. **Once it is copying**, Auto makes the final small move onto pitch and sets the width for the speed: your Reader Mode width (250 Hz unless you changed it in [§6.7](#67-cw-reader)) at most speeds, opening up to 500 Hz for fast CW, which a narrow filter would smear.

A station that is already readable when you press it gets only the second step, so a filter you had already narrowed for it is not opened to 500 Hz on the way.

The filter and APF go through Reader Mode, so **Stop** puts your own back. Auto leaves AGC as it is. The dial stays where Auto put it: that is the station, and moving back would take you off it.

Auto changes nothing when it can't be sure. With no steady tone for 10 seconds — a bare carrier, noise, or two stations of equal strength — it says so and leaves the radio alone. It only works in CW-U or CW-L, never while transmitting, and like Reader Mode it only touches VFO A. If it found the station but it still isn't readable after the first step, it says so; press **Auto** again once text is appearing.

### 18.8 ZIN - zero in on the signal

**ZIN** moves the VFO so that the tone the reader is hearing lands on your configured CW pitch. It is the same idea as the Yaesu's ZI button, but the IC-7300 has no CI-V command for it, so IWC works the correction out from the decoded tone and sets the frequency itself.

It refuses more often than it acts, and that is deliberate. It will tell you:

| Reply | What it means |
|---|---|
| `Moved +120 Hz.` | It tuned the radio by that much. |
| `Already on pitch.` | You are within 25 Hz. Below that it is the tone tracker's own jitter, not mistuning. |
| `Not sure enough of the tone to move the VFO. Tune closer by hand.` | It is either unsure what note it is hearing, or the correction is bigger than it is willing to make blind. Both usually mean it has locked onto the wrong signal, and moving the VFO would take the station you *were* listening to out of the filter. |
| `The reader is not running.` / `The radio is not connected.` | As they say. |

So ZIN is for finishing the job once you have the station roughly tuned, not for finding it. Tune by ear or by the spectrum first, then let ZIN put it exactly on pitch — which is worth doing, because a signal on the skirt of a 250 Hz filter reads as far weaker than it is.

ZIN only moves VFO A.

### 18.9 Transcripts

Every session writes a plain-text transcript, so nothing you decoded is lost because you did not think to save it at the time.

They go in `%APPDATA%\MM5AGM\Icom Web Control\CW Transcripts\`.

Files are named for when the session started — `cw-20260902-143000.txt` — with a header line recording the frequency, mode and pitch, and each line stamped with the time it began. A session that decodes nothing leaves no file at all, so the folder does not fill up with empties.

The text is written as it arrives rather than held until you close the reader, because the thing a transcript most needs to survive is a crash, and a crash happens while something is arriving. You can open a transcript in a text editor while the reader is still running.

If you are learning to copy by ear, the transcript is the most useful part of the whole panel. Run the reader while you practise, and afterwards you have both your copy and the machine's to compare. The machine's is not ground truth — see [§18.2](#182-what-to-expect-from-a-machine-reading-morse) — but where the two agree you can be reasonably confident, and where they disagree is exactly where to listen again.

Transcripts are never deleted automatically. They are small — a long session is a few kilobytes — but they are yours to tidy up.

### 18.10 Logging a QSO

**Log QSO** opens a short form under the decoded text and appends a confirmed contact to `%APPDATA%\MM5AGM\Icom Web Control\iwc-log.adi`.

Log4OM and GridTracker both watch ADIF files, so this reaches those programs with nothing else to set up (see [§9.3](#93-log4om) and [§9.4](#94-gridtracker)).

One rule shapes the whole form, and it follows directly from [§18.2](#182-what-to-expect-from-a-machine-reading-morse):

> **A field the radio or the clock knows is filled in. A field the *decoder* thinks it knows is offered, and left empty until you pick it.**

So the frequency, band, mode and UTC time are simply shown as a line of facts — they come from the rig and the system clock, and they will be written whatever you do. The callsign, report, name and QTH come from the copy, and the copy can be confidently wrong. Those boxes start **empty**, with suggestions beside them as buttons. Each button carries the reason it was suggested — *follows DE*, *sent 3 times* — on its face, so you can weigh it. One click fills the box.

That costs you a single click when the copy was good, and saves you a wrong log entry when it was not. A callsign silently pre-filled from junk is worse than an empty box, because you have no reason to look twice at a field that already has something in it.

| Field | Where it comes from |
|---|---|
| Callsign | Suggested from the copy. Required — the form will not save without one. |
| RST rcvd | Suggested from the copy. `5NN` and `599` are both recognised. |
| RST sent | Pre-filled with `599`, because it is what you decided, not something in the copy. |
| Name, QTH | Suggested from the copy. |
| Comment | Yours to type. |
| Frequency, band, mode, time, your callsign | From the radio, the clock and your DX cluster login callsign. Shown on the facts line. |

**Re-read copy** asks the reader again. This is worth a button of its own — you usually open the form when the other station starts sending their details, and the name and QTH arrive after that.

After a save the QSO fields clear but **RST sent** and the facts line stay, ready for the next contact on the same frequency.

If a suggestion box says *nothing in the copy*, that is a result rather than a failure: the reader found no candidate it was willing to put its name to, and you should type the field yourself.

### 18.11 Troubleshooting

| Symptom | What to try |
|---|---|
| `No CW audio device has been chosen` | Pick the radio's USB codec under **Settings → CW Reader** ([§6.7](#67-cw-reader)), then press **Stop** and **Start** — the reader stays running after a failed start so it can show you this message, and Start alone will not retry. |
| `The chosen CW audio device is not present` | The radio is switched off or unplugged, or Windows has renamed the device. Plug it back in, or pick it again. |
| `no signal` against a band you can hear, SNR stuck under 10 dB | You have picked the **"Line"** endpoint of the radio's codec, which is silent. Pick **"Microphone (… USB Audio Device)"** instead ([§6.7](#67-cw-reader)), then Stop and Start. This is the commonest first-time fault by a distance. |
| Nothing prints, but the status line looks healthy | Read the status line properly — `nothing readable` means the reader is deliberately refusing to guess. `no signal` means there is no keyed tone in the passband. |
| Status shows `off pitch - tune ±N Hz` | The station is not on your CW pitch. Tune, or press **ZIN** ([§18.8](#188-zin---zero-in-on-the-signal)). |
| ZIN says it is not sure enough to move | Get the signal closer by hand first. ZIN finishes the tuning; it does not find the station. Turn **Tune** on ([§18.6](#186-the-tune-display)) and you can usually see why it declined. |
| Text is confident but wrong | That is the normal failure mode on a marginal signal. Narrow the filter (**Reader Mode**), and check the SNR and `wpm` readings before trusting a callsign. |
| A human copies it easily and the reader cannot | Almost always a hand-sent fist the decoder cannot follow. Nothing to fix — see [§18.2](#182-what-to-expect-from-a-machine-reading-morse). |
| The text keeps jumping to the bottom while I am reading back | Turn **Follow** off ([§18.5](#185-the-panel-controls)). |
| My wide filter setting has gone | Reader Mode narrowed the slot that was selected at the time. Set that slot's width back, and next time select FIL3 before you start ([§18.7](#187-reader-mode)). |
| `filter unknown` | The radio is in a mode with no IF width — FM. Go to CW. |
| Widening the filter did not widen the search | It is clamped to ±500 Hz. See the `search` row in [§18.2](#182-what-to-expect-from-a-machine-reading-morse). |
| `N frames dropped` | The PC could not keep up with the audio. Close other panels — particularly the spectrum display — and any other heavy software. |
| Reader Mode did not restore my filter | Press it again, or press **Stop**; if a command failed part way it will retry. Reader Mode only touches VFO A. |
| The log file is not where I expected | The exact path is shown in the form's status line after a save. |

The reader decodes from the receive audio, so anything you can hear is something it can be given — but equally, if you cannot hear it, neither can it.

---

## 19. CW Send

The **CW Send** button on the main control panel opens the other half of the CW Reader: a box you type into, and the radio keys what you typed. Read in one panel, answer in the other. It needs nothing beyond the CI-V connection — no key, no keyer interface, no extra audio.

> **Note:** like the CW Keyer panel, this is wired to real CI-V commands and has not been used on air by a CW operator. What is said below about break-in and about the gap between pieces is what the CI-V reference and the memory keyer's behaviour lead me to expect, not something I have measured. Feedback from CW operators is especially welcome.

![The CW Send panel: Stop, Clear log and close across the top; the log showing one line tagged sent and a second line part-way through with the character under the key highlighted; the type-here box and Clear button below; the Speed slider at 23 wpm; and the status line reading Sending](pictures/CW-Send.png)

If you have never sent CW, start at [§19.2](#192-practising-without-transmitting) and [§19.3](#193-what-to-actually-send). You can get everything wrong there with the radio on your bench and nobody else hearing a thing.

### 19.1 Sending a line

Type into the box and press **Enter**. Nothing leaves the radio until you press Enter, so you can type ahead, correct yourself, and paste. Each line you send appears in the log above the box with the time, and a tag on the right that follows it through: **queued**, **sending part 2 of 3**, then **sent** — or **sidetone only** if break-in was off (see below).

You can press Enter again while a line is still going out; the next line is queued and starts as soon as the first finishes, and the status line says how many are waiting.

**The transmit VFO must be in CW** (CW-U or CW-L). The IC-7300's CI-V reference describes the radio sending the text as CW in CW mode, and says nothing about what it does in any other mode, so CW Send checks first rather than leave you looking at a line marked sent when nothing went out. If the transmit VFO is in USB, say, a banner says *"VFO A is in USB, so the radio won't send CW"* and the line is not sent; it stays in the box, ready to send once you have changed mode. The **Switch VFO A to CW** button beside the banner puts that VFO into CW-U. The mode is changed only when you press it, never behind your back.

The keyer takes **A–Z, 0–9, space, and `/ ? . - , : ' ( ) = + " @ ^`**. Anything else is dropped before sending, and lower case is sent as upper. `^` is the IC-7300's prosign join: `^AR` keys AR as one character, `^SK` likewise. A line with nothing sendable in it is refused with a message rather than silently keying nothing. The **Speed** slider sets the radio's keyer speed (6–48 wpm) and is the same setting as the one on the CW Keyer panel — move either and the other follows.

**Break-in decides whether it goes out**, exactly as it does for M1–M5 ([§5.12](#512-cw-keyer-panel)). With Break-in **Semi** or **Full** the line is transmitted. With Break-in **Off** the radio plays it to the sidetone and no RF leaves the set — a yellow banner across the top of the panel says so while that is the case, and each line is tagged **sidetone only** rather than **sent**.

### 19.2 Practising without transmitting

That last paragraph is the beginner's whole first evening, so it deserves saying plainly:

**Set Break-in to Off on the CW Keyer panel, turn the radio's MONI level up, and everything you type is keyed to your own ears and nowhere else.** The yellow banner on the panel tells you that is the state you are in, and every line in the log is tagged **sidetone only** rather than **sent**, so there is no way to be transmitting and think you are not.

That is worth an hour before you call anybody:

- Type a call — `CQ CQ DE MM5AGM MM5AGM K` — and listen to what it sounds like at 15 wpm, then at 22, then at 30. Pick the speed you can actually copy back at, not the one that sounds impressive; whoever answers will reply at roughly the speed you called at.
- Send your own callsign a dozen times until you know its rhythm. You will be hearing it in noise soon enough, and the one thing you must never miss is your own call.
- Leave **CW Read** ([§18](#18-cw-reader)) running alongside with its Tune display on, and you have a closed loop: type it, hear it, watch it decode.

When you are ready to be heard, set Break-in to **Semi** and the banner disappears. Nothing else changes.

Since this panel has never been used on air (see the note above), that first session with break-in off is also the safest way to find out whether it behaves for you as described — and I would be glad to hear either way.

### 19.3 What to actually send

A CW contact is shorter and more formulaic than it looks from outside. Most of what goes past on a busy band is these two exchanges, and nothing else.

**Answering someone calling CQ.** Say you hear `CQ CQ DE DL1ABC DL1ABC K`:

| You type | What it means |
|---|---|
| `DL1ABC DE MM5AGM MM5AGM K` | Calling them, twice, so they can catch it through a fade. |
| `DL1ABC DE MM5AGM GM TNX FER CALL UR RST 599 599 NAME COLIN COLIN QTH SCOTLAND SCOTLAND HW? DL1ABC DE MM5AGM K` | The exchange: report, name, location. Important things go twice. `HW?` asks how you are copying. |
| `DL1ABC DE MM5AGM TNX FER QSO 73 ES GL DL1ABC DE MM5AGM SK` | The close. `ES` is "and", `GL` good luck, `SK` end of contact. You can key `SK` as a true prosign by typing `^SK`. |

**Calling CQ yourself:** `CQ CQ CQ DE MM5AGM MM5AGM MM5AGM K`, then listen. Someone answering sends their call; reply as in the second row above with their call in place of yours.

Substitute your own callsign, name and QTH throughout. Three points of etiquette that matter more than the exact words:

- **Send at a speed you can receive at.** The reply comes back at about the speed you called.
- **If they send `PSE QRS`, slow down.** `QRQ` means speed up. Both are polite requests, not complaints.
- **`?` on its own means "say again".** It is normal and nobody minds sending it or receiving it.

Anything you send more than occasionally belongs in a memory instead of your fingers — but note the IC-7300's keyer memories hold only **24 characters** each ([§6.4](#64-cw-memory-messages-m1m5)), so `CQ CQ DE <yourcall>` fits and a full exchange does not. Long lines belong here in CW Send, which has no such limit.

### 19.4 What the radio is actually doing

The IC-7300 has a CI-V command that keys text directly (`17`), up to 30 characters at a time. CW Send cuts your line into pieces of up to 30 characters at word boundaries and sends them one after another, each when the previous one has had time to finish.

Two things follow from that:

**There may be a short gap between pieces.** The radio does not report when a piece has finished, so the panel works it out from the standard Morse timing at the keyer speed — a dot is one unit, a dash three, three between letters, seven between words, and a unit is 1200 ÷ wpm milliseconds — and sends the next piece a fraction of a second after that. A line of a sentence or two is at most two or three pieces, and the pause between them is small.

**The highlight follows the keying.** As a piece plays, the character being sent is lit in the log and the ones already gone turn white. It runs on the same textbook timing from the moment the command went, so it is a display of where the radio should be, not a measurement of where it is. The log scrolls itself so the character under the key stays in view.

### 19.5 Stopping

**Stop** (or **Escape** with the cursor in the box) stops the radio at once — the IC-7300 has a real stop command (`17 FF`), unlike a Yaesu — and drops everything that has not started. Queued lines are tagged **not sent**; a line part way through is tagged **stopped in part 2 of 3**, and the characters that were never keyed stay struck through.

For a beginner that is worth knowing as reassurance: a line sent by mistake, or a callsign you typed wrong and spotted half way through, can be abandoned there and then. Nothing commits you to the rest of it.

**Escape** with nothing sending simply empties the box (as does the **Clear** button beside it) — handy after a paste that was never meant for the keyer. **Clear log** empties the sent-lines log.

### 19.6 The panel

The panel is non-modal: it can stay open while you work the rest of the page, and the CW Reader can be open beside it. That pairing is the normal way to use it — read in one, answer in the other, with nothing to switch between. Drag the title bar to move it; drag the bottom-right corner to resize it, and the log grows to fill whatever height you give it. Both are remembered between sessions. Close it with **×**; a line already going out finishes on its own.

**In a window of its own.** The **↗** button in the title bar opens CW Send in a separate window, which can go beside a popped-out CW Reader on a second monitor ([§5.18](#518-pop-out-windows)). The lines waiting to go out belong to the page you typed them in, so **↗** waits while a line from the main page is still being sent, and in the window **Reattach** waits while one is going out from there - press **Stop** if you don't want to wait. Closing the window mid-line asks first.

Opening the panel reads the keyer speed and break-in setting from the radio, so a change made on the front panel since the page loaded is not sent at the wrong speed.

### 19.7 Troubleshooting

| Symptom | What to try |
|---|---|
| Lines are tagged **sidetone only** and nothing is transmitted | Break-in is **Off**. Set it to **Semi** or **Full** on the CW Keyer panel ([§5.12](#512-cw-keyer-panel)). The yellow banner on the panel says the same. If you meant to practise, that is the setting you want ([§19.2](#192-practising-without-transmitting)). |
| I can't hear the sending | With break-in off the radio plays to the sidetone, so turn the radio's **MONI** level up. |
| The gap between pieces is long, or the next piece starts before the last has finished | The wait between pieces is worked out from the keyer speed, so a slider that disagrees with the radio gets it wrong. Close and reopen the panel to re-read the speed from the radio, or nudge the **Speed** slider and it is written to the radio. |
| Nothing is sent, and a banner says *"VFO A is in USB, so the radio won't send CW"* (or another mode) | Press **Switch VFO A to CW** on the banner, or change the mode yourself, and press Enter again - the line is still in the box. |
| A line is tagged **failed** | The radio did not take the command — the status line has the reason. Check the connection on the Diagnostics page; a line that failed part way through is abandoned rather than sent with a hole in it. |
| Characters missing from what was sent | Only the characters listed in [§19.1](#191-sending-a-line) are keyed. The rest are dropped before the line is sent. |
| Nobody comes back to my CQ | Check you are actually transmitting — the banner and the **sent** tag both tell you. Then check the radio: power, antenna, and whether the ATU has tuned on that band. |

---

## 20. RTTY

The **RTTY** button on the main control panel opens one panel with three parts in it: the **decoded text** and a **send** box down the left, and the **tuning scope** and its settings in a column on the right. One panel, because tuning a RTTY signal and reading it are the same job — you watch the cross and the text together, and what you change on one side you see on the other.

The scope is the crossed ellipse that RTTY operators have tuned by since the days of mechanical teleprinters. It listens to the radio's receive audio, picks out the two RTTY tones, and draws one against the other. When the signal is exactly on frequency the figure is a clean upright cross. When it is not, the arms lean and open out.

Drag the panel narrower than about 640 pixels and the two columns fold into one, scope on top, so it still works on a phone or squeezed into a corner of the screen.

Nothing here transmits. It does change three things on the receiver, all of them so that the figure can be believed, and all of them undone when you close it:

- **It puts the radio into your RTTY mode** (Settings, [§6.8](#68-rtty-tuner): RTTY by default, or a DATA mode for AFSK) if it was in a mode of another kind, holds it there while it is open, and puts your mode back afterwards ([§20.9](#209-what-the-tuner-changes-on-your-radio)).
- **It opens the IF filter** if the filter is too narrow to carry both tones. How wide is wide enough depends on where your tones sit in the audio and not only on the shift, because this radio centres its RTTY passband midway between the tones of its own RTTY menu — so a station on another shift has a tone off to one side, and a 450 Hz station with the menu on 170 needs about 1 kHz of filter rather than the 550 Hz the usual rule-of-thumb suggests. If even the widest filter cannot reach both tones the status line says so and asks you to move the dial, which is the only thing that can fix it. Once Auto has centred a signal, in RTTY it narrows the filter to fit.
- **Auto moves the dial** to bring the signal onto the tones, when it is sure of what it heard, and says so ([§20.3](#203-auto-working-out-what-you-are-listening-to)).

When you type a Mark or Shift, or pick one, it also puts the radio's own **RTTY Mark Frequency** and **Shift Width** menu in step, so its built-in decoder does not have to be set twice ([§20.2](#202-mark-shift-speed-and-rev)). **Auto never does**: the radio transmits FSK on that shift, and a 425 written for a station you were only listening to would go out on your next call. Both of the automatic changes can be turned off on the Settings page, and fine-tuning by hand works exactly as it always did.

It **does** decode RTTY into text — that is the Decode pane, and [§20.5](#205-decoding-the-text) is all of it. The decoder has no Mark, Shift, Speed or Rev of its own: it uses the ones in the Tune column beside it, so getting the cross upright is the whole of putting the decoder on the signal. **Sending is not built** — the Send box is there so you can see where it will go, and [§20.6](#206-sending) says why it is empty.

**You have a second decoder, in the radio.** The IC-7300 decodes RTTY by itself, with no PC and no software. Press **MENU » RTTY DECODE** on the radio and the decoded text appears on its screen, along with the radio's own tuning indicator and a waterfall. It will also log what it copies to the SD card, and it can send from eight stored messages. That is worth having as well as this one, and not only as a spare: when the two agree you can believe the copy, and when they disagree you are looking at a marginal signal and should trust neither very far. What the browser gives you is both the figure and the text in front of you, instead of leaning over to watch the radio's own display. PC software such as MMTTY or fldigi is tuned exactly the same way.

The scope and the decoder are both shared with my Yaesu app, so the two draw an identical figure and read identical text from identical audio. What differs is only where the audio comes from.

Opening the panel in CW, AM or FM puts the radio into **RTTY-L** instead of refusing — that is the mode switch above, and §20.9 has the whole of it. The panel closes itself if VFO A *later* leaves the modes it works in and stays out for two seconds, which is what happens when you change mode yourself while it is open. It stays open in RTTY-L, RTTY-U, the DATA modes, LSB and USB, because in the DATA modes and SSB the tones come from your RTTY software. A screen reader hears "RTTY panel closed, mode is now ...". Closing the panel does not stop the decoder — it keeps running on the server, and the text is still there when you open it again.

**Size, tones only and its own window.** Drag the tuner's bottom-right corner to make it bigger or smaller; the scope stays square and fills the space, and the size is remembered. Once **Mark** is set, the **Tones only** button in the title bar hides the settings, the buttons, the status lines and the whole decode-and-send column, leaving just the scope, so the panel can be made very small. Press it again to bring them back. The **↗** button opens the tuner in a window of its own, which you can put on a second monitor ([§5.18](#518-pop-out-windows)). That window doesn't close when the mode changes. It says it is paused, lets go of the audio, and starts again when you go back to RTTY, DATA, LSB or USB.

The tuner can be open in more than one place at once, for example the main page and a pop-out window, or a PC and a tablet. Closing it in one leaves it running in the others, and the audio is let go only when the last one closes.

### 20.1 What the figure is telling you

Two narrow filters listen to the receive audio, one parked on the **mark** tone and one on the **space** tone. Mark drives the figure sideways and space drives it up, so each tone draws its own line:

![The RTTY Tuner dialog on a real signal: Mark 2125, Shift 170, Rev unticked, and a clean upright cross — a horizontal MARK ellipse crossing a vertical SPACE ellipse — with the status line reading "Mark 2125 Space 2295 Hz M -34 S -32 in -27 dBFS" and "Both tones in their filters - fine-tune for the thinnest cross (RTTY-L)"](pictures/RTTY-Tuner.png)

That is the real thing: an amateur RTTY signal on 80m, 3598.3 kHz, standard 170 Hz shift with **Rev** unticked, caught with the radio's IF at 1800 Hz. Note the two figures are within 2 dB of each other in the status line — `M -34 S -32`. **Equal arms are the test.** One tone sitting steady while the other stays down is not RTTY at all, however bright the line looks; it is a single carrier, and a data mode such as PSK63 will do exactly that on a band full of RTTY.

| What you see | What it means |
|---|---|
| **A clean upright cross** | On tune. Both tones are landing squarely in their filters. This is what you are aiming for. |
| **Arms leaning over** | Off tune. The whole figure tilts towards the side that is too strong. Tune towards upright. |
| **Arms opening into a fat X or an ellipse** | Still off tune, and far enough out that the tones are catching the skirts of the wrong filters. Keep going the same way the lean is pointing. |
| **One strong line and one weak one** | Only one tone is arriving. Either the shift is wrong ([§20.2](#202-mark-shift-speed-and-rev)), or **Auto** ([§20.3](#203-auto-working-out-what-you-are-listening-to)) will tell you what it should be, or you are tuned so far off that only one tone is inside the filter. |
| **A blur with no shape** | No RTTY there — noise, an SSB signal, or the wrong audio device. Check the line under the figure is showing a signal level at all. |

On tune, mark lies flat and space stands upright at the same dial setting. Until v1.6.0 each arm leaned about 4 degrees even on tune, so straightening mark and then space could put the dial in two places about 50 Hz apart (Bruce VK2RT found it). The filters are now shaped so the other tone no longer tilts them.

The line under the figure reports what the two filters are actually hearing, in dB, along with the overall input level. It is the quickest way to tell "nothing is arriving" from "something is arriving and it is not RTTY".

### 20.2 Mark, Shift, Speed and Rev

Four controls, and for ordinary amateur RTTY you will not touch any of them. If
you would rather not set them by hand at all, **Auto** will work all four out
from the signal ([§20.3](#203-auto-working-out-what-you-are-listening-to)).

> **The speed box is not the radio's speed, and the radio has none.** The
> IC-7300's built-in decoder is fixed at **45.45 baud**, which is what amateur
> RTTY uses, and nothing can change it: **SET > Function** has exactly two RTTY
> items, Mark Frequency and Shift Width, the **RTTY DECODE SET** screen has
> none, and there is no CI-V command for speed. That limit is the radio's, not
> IWC's.
>
> **The scope does not need a speed either.** It is two narrow filters listening
> for two tones, and tones do not care how fast they are being keyed; the figure
> crosses just as cleanly on a 75-baud utility station as on amateur RTTY. The
> box is there because this dialog is where you say what you are listening to —
> it is what **Auto** measures, and it is what IWC's own decoding works from. So
> a 50-baud weather station is ordinary listening here, even though the radio's
> screen cannot read it.
>
> If you went looking on the Settings page and found **Baud Rate** there, that is
> the CI-V serial port between the PC and the radio ([§6.1](#61-radio-connection)).
> Different thing entirely, and changing it will not affect RTTY.

**Mark** — the mark tone's pitch in the receive audio, in Hz. **2125** is the near-universal amateur standard and the IC-7300's own default, so leave it there unless you know your setup says otherwise. The radio offers 1275, 1615 and 2125 Hz in **SET > Function > RTTY Mark Frequency**. You do not have to copy it across by hand in either direction: in RTTY the tuner and that menu are kept in step for you while the window is open.

**Shift** — how far apart the two tones are. **170 Hz** is standard amateur RTTY. Outside the amateur bands you will meet **200 Hz** on some military circuits, **425 Hz** on weather and press services, **450 Hz** on the German DWD weather stations, and **850 Hz** on military and aviation traffic. All five are offered, and so is anything **Auto** measures that is none of them.

> **Two of those shifts the radio cannot be set to, and it does not matter.** The radio's own menu stops at 170, 200 and 425. Pick 450 or 850 and the tuner uses it, the radio keeps its own setting, and the status line says so — because the tuner is two filters and IWC's decoding is arithmetic, and neither goes anywhere near that menu. The only thing that cannot be told about a 450 Hz station is the radio's *built-in* decoder, and nothing here depends on it.

**Speed** — how fast the station is sending. **45.45 baud** is amateur RTTY; **50** is most European weather and commercial traffic, with **75** and **100** on faster circuits. As above, the scope does not use this — it is for decoding, and for **Auto** to fill in.

**Rev** — for when **the other station** is sending reversed. Leave it unticked otherwise.

> **A figure in a box labelled “measured”** is one **Auto** worked out that is on no list — 452 Hz rather than 450, or 56.9 baud on a press circuit. It is used exactly as a standard one is. There is nothing to correct; it is what the station is actually doing, and rounding it to a familiar number would be the error.

#### Keeping the radio in step, and the **From radio** button

**In RTTY, Mark and Shift are kept in step with the radio both ways round.**

*Radio to tuner:* while the tuner window is open it re-reads **SET > Function > RTTY Mark Frequency** and **RTTY Shift Width** every few seconds, so changing the shift on the radio changes the tuner with it and the two never quietly disagree. There is no CI-V message for a SET-menu change, so re-reading is the only way to notice; it costs two short reads every four seconds, and only while the window is open.

*Tuner to radio:* change Mark or Shift here and the radio's menu changes with you, so its built-in decoder does not have to be set a second time by hand. Three of the five shifts the tuner offers are ones the radio has; pick **450** or **850** and the tuner uses it while the radio keeps its own, and the status line tells you which. Mark is looser still: the menu holds 1275, 1615 and 2125 Hz only, so a mark you have typed off those three has nowhere to go — the tuner goes on using it, the radio's menu is left alone, and the status line says which of the two it could set. **Rev writes nothing**, because it is a statement about the station you are listening to and the radio has no setting for it.

**It follows, but it does not argue.** The moment you type your own Mark or Shift, the tuner stops replacing it and leaves your figure alone — for the rest of the session and across a page reload. That matters more than it sounds. The radio's menu describes the radio's own decoder, and it is routinely the wrong description of what you are listening to: a utility station on 425 Hz shift while the menu still says 170 is the ordinary case, not an exotic one, and a tuner that dragged you back to 170 every four seconds would be useless for exactly the signals this scope is best at.

**From radio** is how you hand control back. Press it and the tuner takes the radio's numbers again, and goes on following from there. (Typing a figure of your own is not undone by this — it is written to the radio, but the *following* stops until you press the button.) It tells you what it read, and says so when the two already match. It is also the only way to read the menu in an AFSK mode, where nothing is synced for you.

Two things about the reading itself are worth knowing:

- **It only describes FSK.** Those menu items belong to the radio's own RTTY mode. If you are running AFSK — DATA-L, DATA-U, LSB or USB, with MMTTY or fldigi making the tones — the radio's menu has nothing to do with what is arriving, which is why nothing is synced automatically in those modes and **nothing is written to the radio there either**. Those items also govern how the radio *transmits* RTTY, and a receive-side tuning aid has no business changing that on behalf of someone who is not using it. Pressing the button there is not refused: it reports the radio's values along with a note that you are not in FSK, and leaves the decision to you.
- **It reads the menu, not the air.** When the radio's *own* decoder is running (**MENU » RTTY DECODE**) it uses 2125 Hz and 170 Hz whatever the menu says — that is in Icom's manual, not a quirk of IWC. So on the rare setup with the menu set to something else, the tuner shows the menu and the radio is actually using the standard pair. Both are worth knowing; neither is worth guessing on your behalf.

**Rev is not read from the radio**, and that is deliberate. The obvious candidate, **RTTY Keying Polarity** in the same menu, is not the same thing at all: it sets whether a key closure from an external terminal unit means mark or space, which is a *transmit* setting. Which way up a received signal is depends on the mode, and the tuner already follows that.

> **Rev is not the RTTY-R switch, and ticking it for RTTY-R will break your copy.** The tuner reads the radio's mode for itself and works out which side of mark the space tone lands on, so putting the radio into RTTY-R is already allowed for. Tick Rev on top of that and you have reversed it twice, which puts the filters back exactly the wrong way round on a normal signal. Rev is the extra flip, for a station whose own tones are the wrong way up — common enough, and the reason the box is there.
>
> So: change mode on the radio and leave Rev alone; reach for Rev only when a signal will not resolve and you suspect the station rather than your own setup.
>
> **A name to watch out for**, since you will have both in front of you:
>
> | The radio's screen | IWC's mode dropdown | What it is |
> |---|---|---|
> | **RTTY** | **RTTY-L** | Normal |
> | **RTTY-R** | **RTTY-U** | Reverse |
>
> Both are handled for you. The table is here so that a disagreement between the two displays does not look like a fault.
>
> Nothing is wrong when they disagree — they are the same mode under two naming conventions, and CW does exactly the same thing (the radio's **CW-R** is IWC's **CW-L**). The suffixes are names rather than a statement about which sideband you are on; see [§18.1](#181-if-cw-is-new-to-you) for the CW version of the same caution. If you are ever unsure which you are in, the radio's own display is the one to believe.

> **Which way round is it on this radio?** With the IC-7300 in plain **RTTY**, the space tone arrives **above** mark in the audio — 2125 and 2295 Hz at the standard 170 Hz shift — which is what **Rev unticked** expects. That is not guesswork: it was measured on an IC-7300 MkII by tuning a steady carrier, sweeping the tuner's own mark filter to find it at 2125 Hz, then moving the dial up 500 Hz and watching the tone move up 500 Hz with it. Audio that rises as the dial rises is the lower-sideband case, and it puts space above mark.
>
> The same measurement settled something else worth knowing: **in RTTY the dial reads the mark frequency.** Put the dial on a station's mark and you are on it.
>
> **In RTTY-R the dial shows the higher tone too**, and that is the tone which arrives at the top of the pair: 2295 Hz with the menu at 2125 / 170, because the radio's menu mark is the lower tone of the pair in both modes. So in RTTY-R the tuner's **Mark** reads 2295, **From radio** shows 2295, and typing 2295 writes 2125 to the radio's menu. Checked on DDK9 on 2026-10-28, where the tone the dial was on came out at 2126 Hz in RTTY and 2552 Hz in RTTY-R with the menu at 2125 / 425. Before then the tuner put RTTY-R's tones the wrong way up, and a click on RTTY Contest landed a shift away.
>
> If you are running AFSK instead — DATA-L, DATA-U, LSB or USB, where your software makes the tones and the radio is just an SSB transceiver — the same 2125 / 2295 defaults apply, because that is what RTTY software uses. The radio's RTTY MARK menu plays no part there.

### 20.3 Auto: working out what you are listening to

Press **Auto** and the tuner listens for about four seconds, then fills in all
four settings from the signal itself — the two tones, the shift between them,
which way round they are, and the speed. It is the quickest way onto an
unfamiliar station, and it is the only practical way onto one whose parameters
you have no way of knowing, which outside the amateur bands is most of them.

It needs the signal tuned in well enough that both tones are inside the
receiver's audio, and not much better than that. It does **not** need a signal
strong enough to read: it is measuring the timing of the keying, not copying the
text, so a station too weak and ragged for a decoder is usually still well within
its reach. A narrow IF helps, for the same reason it helps the figure — 300 to
500 Hz on a 170 Hz shift, wider for a wide shift, because 2125 and 2575 Hz will
not both fit through a 500 Hz filter.

**If it cannot make sense of what it hears, it says so and changes nothing.**
That is deliberate, and it is the behaviour to rely on: you press Auto exactly
when you cannot tell what you are listening to, which is when a confident-looking
wrong answer would do the most harm — it would overwrite the settings you had and
leave you nothing to go back to. So pressing it on an empty band, on SSB, or on a
data mode that is not RTTY costs you nothing but the four seconds.

There are three different kinds of doubt, and the status line distinguishes them
because they call for different things:

| What it says | What to do |
|---|---|
| It could not make sense of it | Nothing was changed. Tune the signal in better, narrow the IF, and try again. If it keeps refusing, what you are hearing is probably not RTTY — PSK and the FT modes will never satisfy it. |
| It says **only one of the two tones was in range** | Nothing was changed. You are tuned so far off that one tone has fallen outside the audio the measurement works in, so there is no pair to measure. If it moved the dial towards the signal, press **Auto** again and it will measure it properly; otherwise tune closer first. |
| It gives you figures, and adds that **which tone is mark is a guess** | The speed and both tones are measured; only which of the two is mark is uncertain. Try it, and if the text does not come out, tick **Rev**. |
| It gives you figures with no warning | Use them. |

> **How it does it, for the curious.** Every RTTY character ends with a stop
> element one and a half bits long, and that element is always mark. So runs of
> *space* are always a whole number of bits and runs of mark never quite are — and
> that one asymmetry gives up both answers at once. Measuring which yardstick
> divides the space runs most exactly gives the speed, to about a percent; whether
> the tones have to be swapped to make that work gives which one is mark. A
> station that sends a one-bit stop element instead is still measured correctly for
> speed, but the asymmetry it leans on is then simply absent, and that is the case
> where it warns you about mark.

> **Why one tone out of range gets its own answer.** It is the one failure that
> does not look like one. With both tones present, a signal Auto cannot read
> gives a low score and is refused. With only one tone present, it measures that
> tone against the loudest thing left beside it — which is a piece of the same
> tone's own skirt — and the keying in it fits a speed beautifully, so the answer
> comes back *confident* and wrong: on the bench a true 450 Hz shift at 50 baud
> was reported as 115 Hz at 100 baud, and scored 0.92 out of 1. It used to
> overwrite your shift and speed with that. It no longer writes anything at all
> in this case, and says which case it is, because the dial correction it makes
> from the tone it can hear is usually enough that a second press gets it right.

Auto measures rather than choosing from a list, so a station on no standard shift
or speed is reported as it is, shown in the box labelled *measured*, and used
that way. It will also tick or untick **Rev** for you. It does **not** write the
mark or shift to the radio's own RTTY menu, as typing them does: the radio
transmits FSK on that shift, so a 425 written for a utility station you were
listening to would go out on your next contest call. When a station's shift is
not the menu's, the status line says so — *"This signal is 451 Hz shift and the
radio's RTTY menu is 170 Hz…"* — and the filter is opened to cover both tones.
Set the menu yourself, by typing the shift, if you want the radio's own
decoder on it. From radio puts the tuner back on the menu's figures.

**And when it is sure of what it heard, it tunes the signal in.** The dial moves
so that the mark tone arrives on the tuner's **Mark** — 2125 Hz unless you have
changed it — and the status line says which way it went and by how much:
*"Moved the dial 66 Hz down to put the mark on 2125 Hz - it was arriving at
2191 Hz."* The figure then redraws upright, because the signal is now where the
filters are.

This is the most useful thing Auto does, and it is not only about saving you the
tuning. A signal sitting off-centre in the receiver's filter arrives with one
tone quieter than the other, and the speed cannot be measured from keying whose
two halves are unequal — which is why a badly tuned station can give a steady,
correct shift and a different speed on every press. Putting the signal in the
middle of the filter fixes the figure, the speed and anything decoding it, all at
once.

What it will not do: move the mark further than your **IF filter is wide**, and
never less than **500 Hz** whatever the filter is set to — beyond the passband it
is more likely a different station than a mistuning. The limit used to be a flat
500 Hz, which refused a correction of 599 Hz on a signal sitting plainly inside a
1200 Hz filter; it is the filter you are listening through that decides what
counts as the same station. It will not move at all unless it is sure, or if the
answer is within about 25 Hz, which is the limit of what it can measure; move
while you are transmitting; or move the dial in **LSB, USB or the DATA modes**,
where your own RTTY software is making the tones and has its own tuning
indicator. The exception is a DATA mode the tuner itself is holding the radio
in (**RTTY mode** in Settings, or **MODE** on RTTY Contest): there Auto moves
the dial so the mark lands on the tuner's **Mark**, the same place a click puts
it, so set the Mark to match your RTTY software (1415 for MMTTY). Turn it off altogether with *Auto also tunes the signal in* on the
Settings page.

### 20.4 Your first session, step by step

1. **Set the audio device first.** The tuner uses the CW Reader's audio-device setting on the Settings page — there is only one, and on a USB-connected IC-7300 it is the radio's own USB codec. If the CW Reader works, so will this. See [§18.3](#183-choosing-the-audio-device).
2. **Tune roughly onto a signal.** RTTY lives just below the FT8 frequencies on most bands — 14.080–14.099 on 20m is the usual hunting ground. You do not have to put the radio in RTTY first: pressing **RTTY** puts it in your RTTY mode (Settings, [§6.8](#68-rtty-tuner)) and puts your mode back when you close the tuner ([§20.9](#209-what-the-tuner-changes-on-your-radio)).
3. **The filter looks after itself, within reason.** The tuner opens the IF if it is too narrow for the shift you are set to, and in RTTY it narrows it to fit once **Auto** has centred a signal. Until then it will not narrow a wide one — a 2.4 kHz filter puts half the band into the tuner at once and the figure will never settle, so narrow it yourself to something like 300–500 Hz, or press **Auto** ([§5.8](#58-if-width-if-shape-filter-slot-and-af-gain)).
4. **Press RTTY.** The figure starts drawing within a second or so.
5. **If you do not know the station's shift or speed, press Auto** and let it work them out ([§20.3](#203-auto-working-out-what-you-are-listening-to)). On amateur RTTY you can skip this — the defaults are already right.
6. **Tune slowly** — 10 Hz steps are about right — until the cross stands upright. On a strong signal this is unmistakable; on a weak one, aim for the most upright you can get and the most equal arm lengths. If you pressed **Auto** and it was sure, this is already done: it moves the dial itself and tells you it has.
7. **Press Start in the Decode pane** and read the text ([§20.5](#205-decoding-the-text)). You can do this at any point — before tuning, even — but it has the best chance once the cross is upright.
8. **Close the dialog when you are done.** The tuner lets go of the audio device a couple of seconds later, and it also stops on its own if the page stops asking it for sweeps.

The dialog can be dragged by its title bar, like the other panels.

### 20.5 Decoding the text

The **Decode** pane prints what the software is making of the two tones. Press
**Start** and the text begins to arrive; press **Stop** and it stops. It keeps
running while the panel is closed, so shutting the panel and opening it again
does not lose the copy, and a second browser or a tablet sees the same text.

There is no Mark, Shift, Speed or Rev in the Decode pane, and that is
deliberate. It uses the ones in the **Tune** column next to it. Get the cross
upright, or press **Auto** and let it work them out
([§20.3](#203-auto-working-out-what-you-are-listening-to)), and the decoder
is already listening in the right place. Change the radio's mode between
**RTTY** and **RTTY-R** and it follows that too, with nothing for you to press.
One set of settings is one thing to get right, instead of two that can disagree.

| Control | What it does |
|---|---|
| **Start / Stop** | Starts and stops the decoder. |
| **Clear** | Empties the pane. It does not stop the decoder. |
| **Figures** | Which table to use for the figures case — **ITA2**, the international one, which is what amateur RTTY uses, or **US TTY**, the American variant. The letters are identical in both; only some punctuation differs. So if the numbers come out right and the punctuation is nonsense, try the other one. |
| **Auto-scroll** | Keeps the newest text in view. Turn it off to read back without being dragged to the bottom twice a second. |

Two lines sit under the pane. The first is a readout:

```
mark 2125  space 2295 Hz   45.45 baud   rev   signal 0.82
```

Those are the tuner's figures read back from the decoder itself, so the line is
the proof that the two are in step — and `rev` appears there when the tones are
being taken the other way round, so the figure and the decoder can never quietly
disagree about which is which.

**`signal` is the figure to watch.** About **0.8** or above is a real signal;
**a third or so is hiss**.

The second line is the status, and it says one of four things: *Stopped.*,
*Decoding.*, *Listening — nothing in the tones yet.* (the squelch is holding;
there is audio, but not enough of it in the two tones to be worth printing, and
that is the decoder declining to invent text rather than a fault), or the reason
the audio device could not be opened.

Those are two lines rather than one for a reason worth knowing if you use a
screen reader: the readout changes twice a second and is **not** announced,
while the status line is, so you are told when the decoder starts copying
without having the signal figure read out over the top of the text.

**What the text is worth.** This is a machine reading tones out of noise. On a
clean signal it is close to perfect. On a marginal one it prints
plausible-looking rubbish, and there is nothing in the text itself to tell you
which of the two you are looking at — which is exactly why the signal figure is
on screen next to it. A callsign copied once at `signal 0.35` is a guess; the
same callsign three times at 0.85 is a callsign.

If the copy is poor, the fix is almost always in the Tune column rather than
here: get the cross upright, narrow the IF filter to 300–500 Hz so a neighbour
is not getting in, and check **Rev**.

**Decoding does not touch the radio.** Mode, filter and dial belong to the tuner
([§20.9](#209-what-the-tuner-changes-on-your-radio)); pressing Start and Stop
changes nothing at all on the receiver.

### 20.6 Sending

The **Send** box is in the panel so you can see where it is going to go. **It is
not built, and it does not transmit** — the text box and the button are greyed
out, with a note on them saying so.

That is not laziness about the markup. Sending CW from this app is one CI-V
command: you hand the radio a string and it keys it for you
([§19](#19-cw-send)). **There is no equivalent for RTTY** — CI-V `17` is CW
only, and the IC-7300 has no send-this-text command for FSK. Transmitting RTTY
from the PC means driving the radio's USB keying line in step with the bits, in
real time, for every character of every line. That is a different piece of work
from anything else in here, and getting it slightly wrong puts a malformed
signal on the air rather than simply not working, so it waits until it can be
done properly and tested.

Meanwhile the radio will send RTTY on its own: **MENU » RTTY DECODE** holds
eight stored messages, which covers a contest exchange.

### 20.7 Running it alongside the CW Reader

Three things now listen to the receive audio — the tuning scope, the RTTY decoder and the **CW Reader** — and all three can run at once, off the one device. This is worth saying because it did not come free: IWC opens one recording device, and until the tuner arrived the CW Reader owned it outright — whoever stopped last would have closed it under the other one, leaving a reader that looked perfectly healthy and simply never decoded another letter. The device is now shared properly and stays open until the last panel using it has finished with it.

Tuning and decoding together is the normal way to use the RTTY panel. Running the CW Reader as well you will rarely want, since the radio can only be in one mode at a time — it matters when you are switching back and forth across a band.

### 20.8 Troubleshooting

| Symptom | What to try |
|---|---|
| The figure never appears and the status line mentions the audio device | The recording device could not be opened. Check the CW Reader's audio-device setting on the Settings page ([§18.3](#183-choosing-the-audio-device)); the same causes and cures apply to both panels. |
| A blur with no shape, and the input level is near silence | Nothing is reaching the sound card. Check the radio's USB audio output level, and that Windows has not muted or switched the input. |
| A blur with a healthy input level | There is audio, but it is not RTTY at those tones. Check you are actually on a RTTY signal, then check **Shift** matches it. |
| Only one arm draws | The shift is wrong, or you are tuned far enough off that only one tone is in the filter. Press **Auto** and let it measure the shift, or try the others by hand; 170 is standard amateur, the rest are utility stations. |
| **Auto** keeps saying it cannot make sense of it | It changed nothing, so you have lost nothing. Narrow the IF, centre the signal better and try again. If it still refuses, what you are hearing is most likely not RTTY — PSK and the FT modes have no mark and space for it to find. See [§20.3](#203-auto-working-out-what-you-are-listening-to). |
| **Auto** filled in a shift or speed that is not one of the standard figures | That is what it measured, and it is being used as measured — the box says *measured* to make clear nobody chose it from a list. Stations drift off the published figure, and some never used one. |
| It only crosses with **Rev** ticked, on a plain amateur RTTY signal | That station is sending reversed — common enough, and exactly what Rev is for. |
| *Every* signal needs **Rev**, including ones you know are normal | Something has been reversed twice. Untick Rev and change the radio's mode instead (**RTTY** ↔ **RTTY-R**) — the tuner follows the mode by itself, so Rev is not how you tell it about the radio. |
| The figure is restless and will not settle on a strong signal | The IF filter is too wide and a neighbour is getting in. Narrow it to 300–500 Hz ([§5.8](#58-if-width-if-shape-filter-slot-and-af-gain)). |
| It stops by itself after a while | It stops when nothing is asking it for sweeps — a minimised or backgrounded tab will do it. Bring the page back to the front and press **RTTY** again. |
| **The radio changed mode, or the filter widened, when I opened the tuner** | That is meant to happen, and it is put back when you close the tuner. [§20.9](#209-what-the-tuner-changes-on-your-radio) says exactly what it does and how to turn it off. |
| **Auto** moved my dial | Also meant to happen, when it is sure of the signal: it puts the mark tone onto the tuner's Mark so the figure stands upright and the speed can be measured. It says what it moved. Turn it off with *Auto also tunes the signal in* on the Settings page ([§20.3](#203-auto-working-out-what-you-are-listening-to)). |
| **Auto** changed the tuner's shift but the radio's menu still says 170 | Meant to happen. Auto never writes the radio's RTTY menu, because the radio transmits FSK on it ([§20.3](#203-auto-working-out-what-you-are-listening-to)). Type the shift if you want it there. |
| **Auto** said the figures but did not move the dial | It only moves in **RTTY-L** or **RTTY-U**, or in a DATA mode the tuner is holding the radio in — never in SSB, or in DATA you chose yourself, where your own software owns the tuning — and only when it is sure, the correction is more than about 25 Hz, no further than your IF filter is wide (and never less than 500 Hz), and you are not transmitting. |
| **The decoder prints nothing, and the status line says *nothing to decode*** | The squelch is holding because the two tones are not strong enough to be worth printing. Check the `signal` figure: a third or so is hiss. Tune for the cross, and narrow the IF filter so a neighbour is not sharing the passband. |
| **The decoder prints, but it is gibberish** | Something is wrong in the Tune column rather than the Decode pane. In order of likelihood: the cross is not upright, **Rev** is wrong (try it both ways — reversed RTTY is common), or the shift does not match. Press **Auto** and let it measure. A `signal` figure below about 0.5 will produce rubbish whatever the settings. |
| **Numbers decode correctly but punctuation does not** | Wrong figures table. Switch **Figures** between **ITA2** and **US TTY** ([§20.5](#205-decoding-the-text)). |
| **The Send box is greyed out** | Sending is not built. [§20.6](#206-sending) says why. |
| The *spectrum* freezes while you are setting the tones on the radio | Expected. The radio stops sending scope data while its SET menu is open, and resumes a moment after you leave it — see [§14.2](#142-common-problems). Setting Mark and Shift here instead writes them to the radio without the trip to the front panel. |

### 20.9 What the tuner changes on your radio

The figure is drawn from whatever audio the receiver happens to be passing, and
it has no way of knowing that the audio is wrong. In CW with a 250 Hz filter it
will draw a perfectly convincing cross out of one tone and the *skirt* of the
other, and there is nothing in the picture to tell you so. That is worth knowing
because it cost a bench session: in CW mode on a narrow filter, **Auto** measured
a 450 Hz station's shift as about 100 Hz, confidently, and it was not wrong — it
was answering honestly about the only audio it was given.

So the tuner sets up what it needs, and puts it back:

| | |
|---|---|
| **Mode** | When the tuner starts, VFO A goes to your **RTTY mode** (Settings, [§6.8](#68-rtty-tuner)) from any other mode, the other sideband included. While it is open it puts it back if a band change or anything else moves it to another kind of mode, but a change to the other sideband (RTTY-U for RTTY-L, DATA-U for DATA-L) is left as you set it. Until now the other sideband was left alone when the tuner started too. The default is RTTY-L. |
| **Twin PBT** | Centred, because every width decision assumes the passband is where the noise sweep measured it. |
| **IF filter** | Widened if it is too narrow to have carried the pair, judged from the middle of the radio's passband ([§6.8](#68-rtty-tuner) says where that is). In RTTY, once **Auto** has found a signal and centred it, narrowed to the narrowest that carries it; before that, and always in DATA, only ever widened. |
| **The radio's RTTY menu** | Written when you type or pick a Mark or Shift in an FSK mode, so the radio's own decoder agrees. **Never by Auto**, and never restored, because it is yours: the radio transmits FSK on it. |
| **Putting it back** | Mode, filter and PBT, when the tuner stops (not a filter width you set by hand while it was open, until you press **AUTO** beside WIDTH, [§5.21](#521-rtty-contest)) — closing the dialog, closing the tab, or the app shutting down. It is held on the server rather than in the browser, so reloading the page does not lose the record of what you had. |
| **Turning it off** | *Set RTTY mode when the tuner starts*, on the Settings page under **RTTY Tuner**. |

Whatever it changes, it tells you in the status line under the figure — *"Mode set
to RTTY-L. IF width 250 Hz was too narrow for 450 Hz shift; widened to 550 Hz."*
If you were already in RTTY with a sensible filter, it says nothing, because
nothing happened.

Auto's dial move is the third thing it changes, and it has its own switch:
[§20.3](#203-auto-working-out-what-you-are-listening-to).

### 20.10 Contest Mode: the tuner on its own

If you are contesting, you almost certainly have a decoder already — MMTTY,
2Tone, or the one built into your logger — and the thing those cannot draw is
the crossed figure. **RTTY Contest Mode**, on the Settings page under **RTTY
Tuner**, gives you just that: the tone controls, the scope and its two readout
lines, in a narrow panel, with **Decode** and **Send** left out.

Two things come with it:

- **The panel stops changing size.** The two lines under the figure are the
  status line and the readouts, and their text changes length as the tuner
  reports — *"Stopped."* one moment and *"Auto: shift 450, 45.45 baud, moved
  −599 Hz"* the next. Each change used to reflow the panel and shift the scope
  under the mouse that was tuning it. In Contest Mode both lines keep two
  lines' worth of height whatever they say.
- **The decoder stops.** Hiding the **Decode** pane hides its **Stop** button
  with it, so turning Contest Mode on stops the decoder rather than leaving it
  running where nothing can stop it. Turn Contest Mode off and press **Start**
  again to get it back.

Everything else is unchanged: **Auto** and **From radio** are still there,
**Tones only** still shrinks it to the figure alone, and the panel still pops
out into a window of its own ([§5.18](#518-pop-out-windows)) at whatever size
you leave it. The same switch, under the same name, is in Yaesu Web Control —
where there is no decode pane to leave out, so it hides the hint text and
steadies the two lines.

---

## 21. CW Paddle

Send CW with your own paddle. The paddle goes into a small USB adapter that shows up as a MIDI device, and the adapter plugs into the computer the browser runs on. That can be the shack PC, or a laptop somewhere else in the house. The keyer and the sidetone run in the browser, so what you hear never waits on the network. IWC on the shack PC gets the keying and plays it on DTR of the radio's USB COM port, which keys the radio.

**It is for operating away from the radio.** If you sit at the radio, plug the paddle into the radio's KEY jack and use its own keyer: that has no delay and needs nothing from IWC. CW Paddle is for when the radio is somewhere else, such as a remote station, the shack at the bottom of the garden, or a laptop in another room, and you still want to send with a paddle.

Open it with **CW Paddle** in the Classic top bar, or **Menu → CW → CW Paddle** in the other views (**MENU** on the Radio panel and RTTY Contest). The address is `/CwPaddle`.

> **New in v1.6.0, and still being tested.** It came from Yaesu Web Control, where it has been tested on an FTdx101MP with an ESP32-S3 adapter. It has not yet keyed an IC-7300 or IC-7300MK2. Please tell us how it works with your paddle and radio.

### 21.1 What you need

- **A paddle.** Any iambic paddle, or a single-lever paddle.
- **A paddle-to-MIDI adapter**, one of these two:
  - a **HaliKey MIDI** ([§21.2](#212-the-halikey-midi)). It is hard to get outside the USA.
  - an **ESP32-S3 board** that you program from this page ([§21.3](#213-an-esp32-s3-board-as-the-adapter)). The boards are cheap and sold everywhere, and you need no tools beyond the browser and three wires.

  You can have both plugged in at once, for example while you make an ESP32 adapter for a friend. Each one appears in **Device** once connected. Pick one, or leave *All MIDI inputs* and either paddle keys.
- **Chrome or Edge.** Firefox and Safari have no Web MIDI.
- **HTTPS if the browser is on another computer.** Browsers allow MIDI only on `https://` pages and on `localhost`. Set up HTTPS as in [§21.7](#217-https-for-a-browser-on-another-computer) and open `https://<shack-PC>:8444/CwPaddle`.
- **The radio's USB cable to the shack PC**, the one IWC already uses for CI-V. The keying goes over the same cable.

### 21.2 The HaliKey MIDI

Plug the HaliKey in, press **Connect paddle**, and let the browser use MIDI devices. It sends note 20 for dit and note 21 for dah, which are the page's defaults, so it works straight away. **Device** can stay on *All MIDI inputs*, or be set to the HaliKey if you have other MIDI devices.

### 21.3 An ESP32-S3 board as the adapter

**Which boards.** An **ESP32-S3** board whose native USB port is on a socket. On boards with two USB sockets, such as the ESP32-S3-DevKitC-1 and its many copies, the native one is marked **USB** and the other is marked **COM** or **UART**. Original ESP32 boards (ESP-WROOM-32, such as ELEGOO's) and ESP32-C3 boards can't be adapters. Their USB socket is a serial chip only, and they can't be a MIDI device.

**Wiring.** Connect the dit contact to **GPIO4**, the dah contact to **GPIO5**, and the paddle's common to **GND**. You need no resistors, because the board's own pull-ups are used. A 3.5 mm socket wired the same way lets you unplug the paddle.

**Programming it.**

1. Plug the board in by its **USB** socket.
2. On the CW Paddle page, press **Install / Update** in the *Paddle adapter firmware* box.
3. A panel says the browser will ask about MIDI devices. Press **Continue**, then **Allow** in the browser.
4. A second panel says the browser will list the ESP32 boards. Press **Continue**, choose **USB JTAG/serial debug unit**, and press **Connect**. The list shows only ESP32 boards, never the radio's COM ports.
5. Programming takes about a minute. Don't unplug the board. When it is done, the board restarts, and the page says *Done: YWC Paddle Adapter is running firmware 1.0.*

A new board goes straight to step 4. If the list is empty, press **Cancel** in the list. Then hold the board's **BOOT** button while you plug it in, let go, and press **Install / Update** again.

**Updates.** **Check adapter** asks the adapter which firmware it has, and says whether IWC carries a newer one. To update, press **Install / Update** again. The adapter restarts itself for the update, so BOOT isn't needed.

Once programmed, the board is the MIDI device **YWC Paddle Adapter**. The firmware is shared with Yaesu Web Control and keeps that name; an adapter programmed from either app works with both. It sends the same notes as a HaliKey (20 and 21), so **Connect paddle** works with it straight away.

### 21.4 Keyer and sidetone

| Setting | What it does |
|---|---|
| **WPM** | Keyer speed, 5 to 50 words per minute. |
| **Iambic** | **Mode B** (the default) or **Mode A**: what happens when you let go of both paddles while squeezing. |
| **Swap paddles** | For left-handed operators, or a paddle wired the other way round. |
| **Paddle stuck after** | A paddle held down this long (5 s by default) is treated as let go until it is released, so a paddle knocked over doesn't key the radio forever. |
| **Sidetone, Pitch, Volume** | The tone made in the browser, with no delay. If the radio's monitor is on as well, you will hear the radio's own monitor a moment later, so most operators turn one of them off. |
| **Dit note, Dah note, Channel** | The MIDI notes the adapter sends. Leave them at 20 and 21 unless you use some other MIDI adapter. |

The settings are kept in the browser.

What you send appears in the page's **What the keyer sent** box, and in the **CW Send** log on the main page ([section 19](#19-cw-send)), so the log shows both what you typed and what you keyed. Paddle lines are tagged *paddle*, or *paddle, dry run* while no key line is chosen. A pause of 3 seconds starts a new line.

### 21.5 Keying the radio

**The page starts in dry run every time IWC starts.** In dry run the keyer and the sidetone work, and nothing reaches the radio. With **Send to the shack PC** ticked, IWC writes the keying to its log but keys nothing. That is the place to practise, and to check the link over the network.

To go on the air:

1. **On the radio:** set **USB Keying (CW)** to **DTR**. On the IC-7300 it is under **MENU → SET → Connectors → USB SEND/Keying**; check your radio's manual if the menu differs.
2. Put the radio in **CW**.
3. Tick **Send to the shack PC**.
4. In **Key line**, choose the COM port the radio keys from:
   - **IC-7300:** the radio has one USB COM port, which IWC already uses for CI-V. It is listed as *the CI-V port*. Choose it: IWC raises DTR on the port it already has open, so CI-V carries on as before.
   - **IC-7300MK2:** the radio has two USB COM ports. Choose the one its USB Keying (CW) menu names. That may be the CI-V port, or the other one.

> ⚠️ **Choosing a COM port in Key line may transmit at once.** With USB Keying (CW) set to DTR the radio can go to transmit as soon as DTR is raised, whatever break-in is set to. Connect a dummy load, or be ready to be on the air. Choose **Dry run: log only** to stop keying.

**The delay.** IWC holds the keying for 150 ms before playing it, so that network hiccups don't chop up your Morse. The radio therefore follows your sidetone by about 150 ms plus the network time. That doesn't matter for sending, but with full break-in you hear the band later by the same amount. The log under the page shows how much of the 150 ms the network used. *Some keying played late* means the network needed more than 150 ms.

### 21.6 Troubleshooting

| Symptom | What to try |
|---|---|
| *This browser has no Web MIDI* | Use Chrome or Edge, and open the page on `https://`, or on `localhost` on the shack PC. |
| The browser never asks about MIDI, or says it is blocked | Click the icon left of the address, set **MIDI devices** to **Allow**, and reload the page. |
| The DIT and DAH lamps don't light | Check **Device** and the notes. For an ESP32 adapter, check the wiring to GPIO4, GPIO5 and GND, and that the board is plugged in by its **USB** socket, not COM. |
| *No paddle adapter found over MIDI* on a new board | A new board has no adapter firmware yet. Go straight to **Install / Update**. |
| The board list is empty when installing | Hold **BOOT** while you plug the board in, let go, and press **Install / Update** again. If it is still empty, try another USB cable: some cables carry power only. |
| *The board did not answer* | Unplug the board, plug it back in, and press **Install / Update** again. If that fails, use BOOT as above. |
| The adapter stops answering after sitting idle | Unplug it and plug it back in. If it keeps happening, turn off USB selective suspend in the Windows power plan. |
| Keying arrives but the radio doesn't transmit | Set **USB Keying (CW) = DTR** on the radio, check that the radio is in CW, and on an IC-7300MK2 try the other COM port. |
| *... is in use by another program* | WSJT-X or a logger may have the port open for PTT. Close it, or choose another port. |
| Morse on the air is choppy | The log says when the network went over the 150 ms buffer. Use a wired connection or a closer Wi-Fi access point. |

### 21.7 HTTPS for a browser on another computer

Browsers allow MIDI only on a secure page: `https://`, or `http://localhost` on the shack PC itself. To use CW Paddle from another computer, turn on IWC's HTTPS:

1. Open **Settings**. Under the **HTTP Port**, tick **Enable HTTPS**. The **HTTPS Port** is 8444 by default (Yaesu Web Control uses 8443, so both can run on one PC).
2. In **Certificate SAN hostnames / IPs**, type the address you will use in the other computer's browser, such as the shack PC's name or its LAN or VPN address, one per line. `localhost` is always included.
3. Press **Generate self-signed certificate**, then **Save Settings**, and restart IWC.
4. On the other computer, open `https://<shack-PC>:8444/CwPaddle`. The browser warns that the certificate isn't trusted, because IWC made it itself. Choose to continue; the browser remembers that for the address.

HTTP carries on as before on the HTTP port, so nothing else changes. If the HTTPS port is in use when IWC starts, or no certificate has been generated, IWC stays HTTP-only and says so in its log. The line beside the generate button says whether HTTPS is listening now.

If you change the addresses, generate the certificate again and restart.

---

## 22. Voice Keyer

*New in v1.7.1-pre5.*

Voice messages sent at a click: CQ calls, your call sign, a contest exchange. Open it with **Voice Keyer** in the Classic top bar, or **Menu → Voice → Voice Keyer** in the other views (**MENU** on the Radio panel and RTTY Contest). It opens in a window of its own. The address is `/voice-keyer`; the old `/pc-voice-keyer` address opens it too.

**Pressing a message button transmits.** Try it into a dummy load first.

### 22.1 Where the messages are kept

The switch at the top of the page, **Messages kept in**, chooses where the recordings are. The page remembers your choice.

| | **This computer** | **The radio (T1–T8)** |
|---|---|---|
| The recordings are | .wav files on the PC IWC runs on | the radio's Voice TX memories, on its SD card |
| You record them | in IWC, with a microphone on the computer or tablet you're using | on the radio's own screen |
| How many | up to 50, up to 60 seconds each | 8 |
| When you press a button | IWC keys the radio and plays the file into its USB sound device | IWC tells the radio "play T1", and the radio plays it |
| Without IWC | not available | play them from the radio's VOICE screen |
| Works on | Windows | every computer IWC runs on |

The two sets are separate. A message recorded on the computer can't be copied into the radio, and the radio's memories don't appear on the computer side.

Choose **This computer** if you operate remotely or want more than eight messages. Choose **The radio** if you already have messages recorded in it, or want them to go portable with the radio.

![The Voice Keyer page, This computer side: the switch at the top (Messages kept in: This computer or The radio), then the Name box, Record (after the beep) and Stop in one row, with the level bar and Edit names / delete beside them, twelve example messages below as blue buttons five to a row, each with its number, name and length, and Setup folded away at the bottom](pictures/pc-voice-keyer.png)

### 22.2 This computer: setting up the radio

The radio has to transmit the sound that comes in over USB. On the radio, set **DATA OFF MOD** to **USB**, or to **MIC,USB** so the microphone still works too: **MENU → SET → Connectors → MOD Input → DATA OFF MOD**. **MOD IN** on the Radio panel sets it as well.

On an IC-7300, IC-7300MK2 and IC-9700, IWC reads DATA OFF MOD before every message and refuses to transmit unless it includes USB.

### 22.3 This computer: recording a message

First choose which microphone, under **Setup** at the bottom of the page. Setup stays open or shut as you left it.

![The Voice Keyer page, This computer side, with Setup open: under the messages, three boxes. Record with: This computer's microphone or The shack PC's microphone, and Microphone here. Shack PC sound devices: Shack PC microphone, Play to (the radio) and Save. Add a .wav file: Choose File and Add .wav file. The help text is underneath](pictures/pc-voice-keyer2.png)

- **This computer's microphone** uses a microphone on the computer or tablet the page is open on, and sends the recording to the shack PC. Use it when operating remotely. Choose the microphone in **Microphone here**. The first time, the browser asks to use the microphone: allow it.
- **The shack PC's microphone** uses a microphone plugged into the PC IWC runs on. Choose it in **Shack PC microphone** and press **Save**. Left on *First microphone found*, IWC uses the first one it finds.

The radio's own sound device (on the IC-7300MK2 Windows calls it *USB Audio Device*; on other radios *USB Audio CODEC*) is never offered as a microphone, on either side: it is the radio's receiver, so it would record the band rather than your voice. Nor is any *USB Audio CODEC*, which may be another radio's.

A browser can only use a microphone over HTTPS, or on the shack PC itself (`http://localhost`). From another computer, open IWC by its `https://` address: setting that up is in [21.7](#217-https-for-a-browser-on-another-computer). Until then the page records with the shack PC's microphone.

Then:

1. Type a name for the message, up to 15 characters, such as *CQ contest*.
2. Press **● Record (after the beep)**. Wait for the short beep, then speak: recording starts just after the beep, so the beep isn't in the message, and you don't need to key the microphone. The level bar beside **■ Stop** shows the level: it should reach about the middle on your loudest words and never turn red.
3. Press **■ Stop and keep**, or **■ Stop**, or Esc. Recording stops by itself after 60 seconds.

Recording never transmits. Every message is levelled to the same peak when it is saved, so they all drive the radio the same. A message that clipped, or was very quiet, says so on its button: record it again.

To use a recording you already have, type a name, then choose the file under **Setup**, **Add a .wav file**, and press **Add .wav file** (mono or stereo, any sample rate, up to 60 seconds).

The messages are buttons, 5 to a row, each with its number, name and length. The Name box, **● Record** and **■ Stop** sit in one row above them and stay at the top while you scroll. A small label beside them appears only while a message is sending or recording, or when a message can't be sent, for example when the radio is in CW. To rename or delete, tick **Edit names / delete** above the messages: a name box and **Delete** appear under each button. **Delete** asks *Sure?* first: press it again within four seconds. Untick it to put them away.

### 22.4 This computer: sending a message

Press the message's button. IWC keys the radio, waits 150 ms, and plays the message. The button turns red and **■ Stop** lights up while it transmits.

- **■ Stop** (or Esc) stops it and unkeys at once.
- The radio is unkeyed when the message ends, if the sound fails, after the message's length plus 3 seconds whatever happens, and when IWC closes.
- Only one message plays at a time.

IWC won't transmit a message when:

- the transmit VFO is not in LSB, USB, AM or FM (in split, the transmit VFO is the one that counts);
- the radio is not connected, or is already transmitting;
- no radio sound device is found: IWC never plays a message to the PC's speakers;
- DATA OFF MOD does not include USB.

A yellow label at the end of the top row says which one.

### 22.5 This computer: the sound device

IWC plays messages to the sound device inside the Icom. Windows tells IWC which one that is: it sits on the same USB hub, inside the radio, as the radio's COM ports. On the IC-7300MK2 it is called *USB Audio Device*. Leave **Play to (the radio)** on *Find the radio's sound device* and IWC finds it, even with another radio's *USB Audio CODEC* plugged in beside it. If IWC can't find it, it refuses to send rather than guess: choose the device under **Play to (the radio)** and press **Save**. If the one you saved is unplugged, IWC refuses rather than playing to another.

### 22.6 This computer: checking the level

Into a dummy load, send a message and watch the radio's ALC meter. If the ALC goes past the top of its zone, turn down **USB MOD Level** (**MENU → SET → Connectors**). The messages are all saved at the same level, so once one is right, they all are.

### 22.7 This computer: where the messages are kept

In `%AppData%\MM5AGM\Icom Web Control\voice-messages`: one .wav per message, and `messages.json` for the names and order. Copy the folder to keep them, or to move them to another computer.

Messages kept on this computer work on Windows only for now. On a Mac, Linux or Raspberry Pi the **This computer** button is greyed out.

### 22.8 The radio: messages in its Voice TX memories

> **The recordings are in the radio, not in IWC.** The radio keeps its Voice TX memories on its SD card. IWC holds only the button names, and pressing a button just tells the radio "play T1". So:
>
> - Record the messages on the radio before you use the Voice Keyer.
> - No SD card, a different card, or a card formatted since you recorded means there is nothing to play, and the page says the radio didn't accept the message.
> - Taking the radio out portable is fine: the recordings go with it on the card, and you can play them from the radio's own VOICE screen without IWC. The names you typed in IWC stay in the browser on the computer.

- There is a button for each of the radio's eight Voice TX memories, T1 to T8. Type a name in the box under a button (for example "CQ contest") and the button shows it. The names are kept in this browser.
- **STOP**, or the **Esc** key, stops a message that is playing.
- The line at the top says which VFO will transmit and its mode, or why the buttons are greyed out.
- Messages play only when the transmit VFO is in **LSB**, **USB**, **AM** or **FM**. In CW, RTTY, a data mode (USB-D and so on), DV or WFM the buttons are greyed out, so a click can't put a voice message on a data frequency.
- If a memory is empty, or there is no SD card in the radio, the radio refuses it and the page says so.

**Recording the messages.** Record them on the radio itself. On the IC-7300MK2: **MENU → VOICE**, open the record screen, choose a memory (T1 to T8), and use the screen's **REC** and **STOP** controls while you speak into the mic. Don't press the mic's PTT: on that screen it transmits rather than records. The screen's play control lets you listen back without transmitting. Other radios have the same steps in their operating manual. IWC only plays the messages.

**Notes:**

- IWC plays a memory with the CI-V command 28 00 01 to 28 00 08 and stops it with 28 00 00.
- Left open on its own, the page keeps IWC running.

---

*Icom Web Control is written and maintained by mm5agm@outlook.com. For bug reports and feedback, please use the [GitHub issues page](https://github.com/mm5agm/Icom_Web_Control/issues) or the [GitHub Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions).*
