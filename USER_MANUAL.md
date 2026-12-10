# Icom Web Control — User Manual

> **The manual has moved.** It is now a website with search, split into Getting started, How-to guides, Reference and Explanation:
> **[https://mm5agm.co.uk/Icom_Web_Control/](https://mm5agm.co.uk/Icom_Web_Control/)**
>
> The same manual is built into Icom Web Control. Choose **User Manual** in IWC and it opens from your own PC, with no internet needed.
>
> This page keeps the old section list so old links still work. Each section below links to its new page.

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
   - 9.12 [Ham Radio Deluxe Logbook](#912-ham-radio-deluxe-logbook)
   - 9.13 [N3FJP Amateur Contact Log](#913-n3fjp-amateur-contact-log)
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

## 1. Introduction

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/introduction.html](https://mm5agm.co.uk/Icom_Web_Control/getting-started/introduction.html)

## 2. Installation

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html)

### 2.1 Windows

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#windows](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#windows)

#### Windows security warnings

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#windows-security-warnings](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#windows-security-warnings)

### 2.2 Mac (test build)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#mac-test-build](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#mac-test-build)

### 2.3 Linux and Raspberry Pi with Docker (test build)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#linux-and-raspberry-pi-with-docker-test-build](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#linux-and-raspberry-pi-with-docker-test-build)

### 2.4 Mac, Linux and Pi: the USB lines

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#mac-linux-and-pi-the-usb-lines](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#mac-linux-and-pi-the-usb-lines)

## 3. First-Time Setup

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/first-setup.html](https://mm5agm.co.uk/Icom_Web_Control/getting-started/first-setup.html)

### 3.1 Setup wizard

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/first-setup.html#setup-wizard](https://mm5agm.co.uk/Icom_Web_Control/getting-started/first-setup.html#setup-wizard)

### 3.2 Setting up by hand

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/first-setup.html#setting-up-by-hand](https://mm5agm.co.uk/Icom_Web_Control/getting-started/first-setup.html#setting-up-by-hand)

## 4. Starting the Application

Now at: [https://mm5agm.co.uk/Icom_Web_Control/getting-started/starting.html](https://mm5agm.co.uk/Icom_Web_Control/getting-started/starting.html)

## 5. Main Control Panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html)

### 5.1 Top Bar

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#top-bar](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#top-bar)

### 5.2 Meters

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#meters](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#meters)

### 5.3 Power, Mic Gain and Speech Processor

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#power-mic-gain-and-speech-processor](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#power-mic-gain-and-speech-processor)

### 5.4 Spectrum Display

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#spectrum-display](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#spectrum-display)

#### The Range / Speed / Bright / Step bar

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#the-range--speed--bright--step-bar](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#the-range--speed--bright--step-bar)

#### The three badges

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#the-three-badges](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#the-three-badges)

#### Overlays

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#overlays](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#overlays)

#### Two panels — the pseudo-dual receiver

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#two-panels--the-pseudo-dual-receiver](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#two-panels--the-pseudo-dual-receiver)

### 5.5 VFO Panels

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#vfo-panels](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#vfo-panels)

### 5.6 Frequency Display and Tuning

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#frequency-display-and-tuning](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#frequency-display-and-tuning)

### 5.7 Receiver Controls

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#receiver-controls](https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#receiver-controls)

### 5.8 IF Width, IF Shape, Filter Slot, and AF Gain

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#if-width-if-shape-filter-slot-and-af-gain](https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#if-width-if-shape-filter-slot-and-af-gain)

### 5.9 Band and Segment Selection

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#band-and-segment-selection](https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#band-and-segment-selection)

### 5.10 Transmit Controls

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#transmit-controls](https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#transmit-controls)

### 5.11 VOX Panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#vox-panel](https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#vox-panel)

### 5.12 CW Keyer Panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#cw-keyer-panel](https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#cw-keyer-panel)

### 5.13 FM Repeater Panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#fm-repeater-panel](https://mm5agm.co.uk/Icom_Web_Control/reference/receive-transmit.html#fm-repeater-panel)

### 5.14 DX Watch Panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-watch-panel](https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-watch-panel)

### 5.15 Memory Panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#memory-panel](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#memory-panel)

### 5.16 Voice Announcements

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#voice-announcements](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#voice-announcements)

### 5.17 DX Spots List

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-spots-list](https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-spots-list)

### 5.18 Pop-out windows

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#pop-out-windows](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#pop-out-windows)

### 5.19 Experimental UI

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#experimental-ui](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#experimental-ui)

### 5.20 Radio panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/radio-panel.html#radio-panel](https://mm5agm.co.uk/Icom_Web_Control/reference/radio-panel.html#radio-panel)

### 5.21 RTTY Contest

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty-contest.html#rtty-contest](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty-contest.html#rtty-contest)

## 6. Settings Page

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html)

#### Changes that need a full app restart

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#changes-that-need-a-full-app-restart](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#changes-that-need-a-full-app-restart)

### 6.1 Radio Connection

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#radio-connection](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#radio-connection)

### 6.2 Web Server Settings

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#web-server-settings](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#web-server-settings)

### 6.3 Spectrum Scope

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#spectrum-scope](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#spectrum-scope)

#### Updating the band plan without an IWC release

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#updating-the-band-plan-without-an-iwc-release](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#updating-the-band-plan-without-an-iwc-release)

### 6.4 CW Memory Messages (M1–M5)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#cw-memory-messages-m1m5](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#cw-memory-messages-m1m5)

### 6.5 DX Cluster

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-cluster](https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-cluster)

### 6.6 Backup & Restore

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/back-up-radio.html#backup--restore](https://mm5agm.co.uk/Icom_Web_Control/how-to/back-up-radio.html#backup--restore)

#### Backup & Restore

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/back-up-radio.html#backup--restore_1](https://mm5agm.co.uk/Icom_Web_Control/how-to/back-up-radio.html#backup--restore_1)

#### Radio Menu

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/back-up-radio.html#radio-menu](https://mm5agm.co.uk/Icom_Web_Control/how-to/back-up-radio.html#radio-menu)

### 6.7 CW Reader

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#cw-reader](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#cw-reader)

### 6.8 RTTY Tuner

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#rtty-tuner](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#rtty-tuner)

### 6.9 Transmit alerts (high SWR, high ALC)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#transmit-alerts-high-swr-high-alc](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#transmit-alerts-high-swr-high-alc)

## 7. Application Setup

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#application-setup](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#application-setup)

### 7.1 External App Buttons

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#external-app-buttons](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#external-app-buttons)

#### Path quoting — important

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#path-quoting--important](https://mm5agm.co.uk/Icom_Web_Control/reference/settings.html#path-quoting--important)

### 7.2 WSJT-X UDP Settings

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/wsjt-x.html#wsjt-x-udp-settings](https://mm5agm.co.uk/Icom_Web_Control/how-to/wsjt-x.html#wsjt-x-udp-settings)

## 8. Radio Memories

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html)

### 8.1 Memories Editor

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#memories-editor](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#memories-editor)

### 8.2 Importing from the Radio

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#importing-from-the-radio](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#importing-from-the-radio)

### 8.3 Importing from ADIF

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#importing-from-adif](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#importing-from-adif)

### 8.4 Exporting to the Radio

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#exporting-to-the-radio](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#exporting-to-the-radio)

### 8.5 Memory Banks

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#memory-banks](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#memory-banks)

### 8.6 IWC Starter Bank

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#iwc-starter-bank](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#iwc-starter-bank)

### 8.7 A one-click "FT8 setup" (or any mode) workflow

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#a-one-click-ft8-setup-or-any-mode-workflow](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html#a-one-click-ft8-setup-or-any-mode-workflow)

## 9. External Applications

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/other-programs.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/other-programs.html)

### 9.1 WSJT-X

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/wsjt-x.html#wsjt-x](https://mm5agm.co.uk/Icom_Web_Control/how-to/wsjt-x.html#wsjt-x)

### 9.2 JTAlert

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/jtalert.html#jtalert](https://mm5agm.co.uk/Icom_Web_Control/how-to/jtalert.html#jtalert)

### 9.3 Log4OM

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#log4om](https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#log4om)

#### Step 1 — UDP inbound connections

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-1--udp-inbound-connections](https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-1--udp-inbound-connections)

#### Step 2 — Remote control

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-2--remote-control](https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-2--remote-control)

#### Step 3 — CAT interface (Hamlib)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-3--cat-interface-hamlib](https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-3--cat-interface-hamlib)

#### Step 4 — ADIF Output (so QSOs reach Log4OM)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-4--adif-output-so-qsos-reach-log4om](https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#step-4--adif-output-so-qsos-reach-log4om)

#### Startup order

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#startup-order](https://mm5agm.co.uk/Icom_Web_Control/how-to/log4om.html#startup-order)

### 9.4 GridTracker

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/gridtracker.html#gridtracker](https://mm5agm.co.uk/Icom_Web_Control/how-to/gridtracker.html#gridtracker)

### 9.5 JS8Call

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/js8call.html#js8call](https://mm5agm.co.uk/Icom_Web_Control/how-to/js8call.html#js8call)

### 9.6 Spot Map (PSK Reporter)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/spot-map.html#spot-map-psk-reporter](https://mm5agm.co.uk/Icom_Web_Control/reference/spot-map.html#spot-map-psk-reporter)

### 9.7 N1MM Logger+: click a call, and N1MM has it

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/n1mm.html#n1mm-logger-click-a-call-and-n1mm-has-it](https://mm5agm.co.uk/Icom_Web_Control/how-to/n1mm.html#n1mm-logger-click-a-call-and-n1mm-has-it)

### 9.8 Propagation

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/propagation.html#propagation](https://mm5agm.co.uk/Icom_Web_Control/reference/propagation.html#propagation)

### 9.9 Callsign Lookup

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/callsign-lookup.html#callsign-lookup](https://mm5agm.co.uk/Icom_Web_Control/reference/callsign-lookup.html#callsign-lookup)

### 9.10 QSO Recorder

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/qso-recorder.html#qso-recorder](https://mm5agm.co.uk/Icom_Web_Control/reference/qso-recorder.html#qso-recorder)

### 9.11 Rotator

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/rotator.html#rotator](https://mm5agm.co.uk/Icom_Web_Control/how-to/rotator.html#rotator)

### 9.12 Ham Radio Deluxe Logbook

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/hrd-logbook.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/hrd-logbook.html)

### 9.13 N3FJP Amateur Contact Log

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/n3fjp.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/n3fjp.html)

## 10. Meter Calibration

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html)

### 10.1 Calibrating the S-Meter (receive)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html#calibrating-the-s-meter-receive](https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html#calibrating-the-s-meter-receive)

### 10.2 Calibrating the Power meter (transmit)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html#calibrating-the-power-meter-transmit](https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html#calibrating-the-power-meter-transmit)

### 10.3 Other meters

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html#other-meters](https://mm5agm.co.uk/Icom_Web_Control/how-to/calibrate-meters.html#other-meters)

## 11. Diagnostics

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/diagnostics.html](https://mm5agm.co.uk/Icom_Web_Control/reference/diagnostics.html)

## 12. Using the App on a Tablet or Phone

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/tablet-or-phone.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/tablet-or-phone.html)

## 13. Keyboard Shortcuts

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/keyboard-shortcuts.html](https://mm5agm.co.uk/Icom_Web_Control/reference/keyboard-shortcuts.html)

### Main page shortcuts

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/keyboard-shortcuts.html#main-page-shortcuts](https://mm5agm.co.uk/Icom_Web_Control/reference/keyboard-shortcuts.html#main-page-shortcuts)

### Mouse and other keys

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/keyboard-shortcuts.html#mouse-and-other-keys](https://mm5agm.co.uk/Icom_Web_Control/reference/keyboard-shortcuts.html#mouse-and-other-keys)

## 14. Troubleshooting

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/troubleshooting.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/troubleshooting.html)

### 14.1 Reporting a bug

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/troubleshooting.html#reporting-a-bug](https://mm5agm.co.uk/Icom_Web_Control/how-to/troubleshooting.html#reporting-a-bug)

### 14.2 Common problems

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/troubleshooting.html#common-problems](https://mm5agm.co.uk/Icom_Web_Control/how-to/troubleshooting.html#common-problems)

## 15. Frequently Asked Questions

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html)

### 15.1 WSJT-X transmits but the radio shows no TX audio (or zero power output) in DATA-U / DATA-L mode

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode](https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode)

### 15.2 Can I use VSPE, OmniRig, com0com or a similar virtual COM port sharer?

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#can-i-use-vspe-omnirig-com0com-or-a-similar-virtual-com-port-sharer](https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#can-i-use-vspe-omnirig-com0com-or-a-similar-virtual-com-port-sharer)

### 15.3 Why was Alexa voice control dropped in favour of the built-in microphone method?

Now at: [https://mm5agm.co.uk/Icom_Web_Control/explanation/voice-control-choices.html#why-was-alexa-voice-control-dropped-in-favour-of-the-built-in-microphone-method](https://mm5agm.co.uk/Icom_Web_Control/explanation/voice-control-choices.html#why-was-alexa-voice-control-dropped-in-favour-of-the-built-in-microphone-method)

### 15.4 What is the TX button for? When I press it the radio goes into TX mode but there's no audio from my microphone.

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#what-is-the-tx-button-for-when-i-press-it-the-radio-goes-into-tx-mode-but-theres-no-audio-from-my-microphone](https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#what-is-the-tx-button-for-when-i-press-it-the-radio-goes-into-tx-mode-but-theres-no-audio-from-my-microphone)

### 15.5 WSJT-X is very slow to key the radio (10–20 second delay on PTT / Tune)

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#wsjt-x-is-very-slow-to-key-the-radio-1020-second-delay-on-ptt--tune](https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#wsjt-x-is-very-slow-to-key-the-radio-1020-second-delay-on-ptt--tune)

### 15.6 Can I hear the radio from another room? I have IWC working downstairs but there's no sound.

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#can-i-hear-the-radio-from-another-room-i-have-iwc-working-downstairs-but-theres-no-sound](https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#can-i-hear-the-radio-from-another-room-i-have-iwc-working-downstairs-but-theres-no-sound)

### 15.7 I have the original IC-7300, not the MkII — what do I need to set differently?

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently](https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently)

### 15.8 I set a 1 Hz tuning step and the radio's display doesn't change

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#i-set-a-1-hz-tuning-step-and-the-radios-display-doesnt-change](https://mm5agm.co.uk/Icom_Web_Control/how-to/faq.html#i-set-a-1-hz-tuning-step-and-the-radios-display-doesnt-change)

### 15.9 I have an IC-7100: what works, and what should I avoid?

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-an-ic-7100-what-works-and-what-should-i-avoid](https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-an-ic-7100-what-works-and-what-should-i-avoid)

### 15.10 I have an IC-9700: what works, and what should I avoid?

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-an-ic-9700-what-works-and-what-should-i-avoid](https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-an-ic-9700-what-works-and-what-should-i-avoid)

## 16. Accessibility and Screen Readers

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html)

### 16.1 Making Everything Bigger

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#making-everything-bigger](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#making-everything-bigger)

### 16.2 Windows High Contrast Mode

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#windows-high-contrast-mode](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#windows-high-contrast-mode)

### 16.3 Screen Reader Support

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#screen-reader-support](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#screen-reader-support)

### 16.4 NVDA

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#nvda](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#nvda)

### 16.5 Windows Narrator

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#windows-narrator](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#windows-narrator)

### 16.6 Customising Screen Reader Labels

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#customising-screen-reader-labels](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#customising-screen-reader-labels)

### 16.7 Frequency tuning by keyboard or buttons

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#frequency-tuning-by-keyboard-or-buttons](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#frequency-tuning-by-keyboard-or-buttons)

## 17. Voice Control

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html)

### 17.1 What you can say

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#what-you-can-say](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#what-you-can-say)

### 17.2 Enabling voice control

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#enabling-voice-control](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#enabling-voice-control)

### 17.3 Using the mic button

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#using-the-mic-button](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#using-the-mic-button)

### 17.4 Troubleshooting

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#troubleshooting](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#troubleshooting)

### 17.5 Privacy

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#privacy](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#privacy)

### 17.6 Adding your own commands

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#adding-your-own-commands](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#adding-your-own-commands)

### 17.7 More languages

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#more-languages](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#more-languages)

### 17.8 Voice Setup: test your words

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#voice-setup-test-your-words](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html#voice-setup-test-your-words)

## 18. CW Reader

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html)

### 18.1 If CW is new to you

Now at: [https://mm5agm.co.uk/Icom_Web_Control/explanation/machine-morse.html#if-cw-is-new-to-you](https://mm5agm.co.uk/Icom_Web_Control/explanation/machine-morse.html#if-cw-is-new-to-you)

### 18.2 What to expect from a machine reading Morse

Now at: [https://mm5agm.co.uk/Icom_Web_Control/explanation/machine-morse.html#what-to-expect-from-a-machine-reading-morse](https://mm5agm.co.uk/Icom_Web_Control/explanation/machine-morse.html#what-to-expect-from-a-machine-reading-morse)

### 18.3 Choosing the audio device

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#choosing-the-audio-device](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#choosing-the-audio-device)

### 18.4 Your first session, step by step

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#your-first-session-step-by-step](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#your-first-session-step-by-step)

### 18.5 The panel controls

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#the-panel-controls](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#the-panel-controls)

### 18.6 The Tune display

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#the-tune-display](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#the-tune-display)

### 18.7 Reader Mode

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#reader-mode](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#reader-mode)

#### Auto: tune the station in for you

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#auto-tune-the-station-in-for-you](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#auto-tune-the-station-in-for-you)

### 18.8 ZIN - zero in on the signal

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#zin---zero-in-on-the-signal](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#zin---zero-in-on-the-signal)

### 18.9 Transcripts

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#transcripts](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#transcripts)

### 18.10 Logging a QSO

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#logging-a-qso](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#logging-a-qso)

### 18.11 Troubleshooting

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#troubleshooting](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html#troubleshooting)

## 19. CW Send

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html)

### 19.1 Sending a line

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#sending-a-line](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#sending-a-line)

### 19.2 Practising without transmitting

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#practising-without-transmitting](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#practising-without-transmitting)

### 19.3 What to actually send

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#what-to-actually-send](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#what-to-actually-send)

### 19.4 What the radio is actually doing

Now at: [https://mm5agm.co.uk/Icom_Web_Control/explanation/cw-send-radio.html#what-the-radio-is-actually-doing](https://mm5agm.co.uk/Icom_Web_Control/explanation/cw-send-radio.html#what-the-radio-is-actually-doing)

### 19.5 Stopping

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#stopping](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#stopping)

### 19.6 The panel

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#the-panel](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#the-panel)

### 19.7 Troubleshooting

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#troubleshooting](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html#troubleshooting)

## 20. RTTY

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html)

### 20.1 What the figure is telling you

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#what-the-figure-is-telling-you](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#what-the-figure-is-telling-you)

### 20.2 Mark, Shift, Speed and Rev

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#mark-shift-speed-and-rev](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#mark-shift-speed-and-rev)

#### Keeping the radio in step, and the **From radio** button

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#keeping-the-radio-in-step-and-the-from-radio-button](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#keeping-the-radio-in-step-and-the-from-radio-button)

### 20.3 Auto: working out what you are listening to

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#auto-working-out-what-you-are-listening-to](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#auto-working-out-what-you-are-listening-to)

### 20.4 Your first session, step by step

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#your-first-session-step-by-step](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#your-first-session-step-by-step)

### 20.5 Decoding the text

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#decoding-the-text](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#decoding-the-text)

### 20.6 Sending

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#sending](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#sending)

### 20.7 Running it alongside the CW Reader

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#running-it-alongside-the-cw-reader](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#running-it-alongside-the-cw-reader)

### 20.8 Troubleshooting

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#troubleshooting](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#troubleshooting)

### 20.9 What the tuner changes on your radio

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#what-the-tuner-changes-on-your-radio](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#what-the-tuner-changes-on-your-radio)

### 20.10 Contest Mode: the tuner on its own

Now at: [https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#contest-mode-the-tuner-on-its-own](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html#contest-mode-the-tuner-on-its-own)

## 21. CW Paddle

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html)

### 21.1 What you need

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#what-you-need](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#what-you-need)

### 21.2 The HaliKey MIDI

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#the-halikey-midi](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#the-halikey-midi)

### 21.3 An ESP32-S3 board as the adapter

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#an-esp32-s3-board-as-the-adapter](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#an-esp32-s3-board-as-the-adapter)

### 21.4 Keyer and sidetone

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#keyer-and-sidetone](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#keyer-and-sidetone)

### 21.5 Keying the radio

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#keying-the-radio](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#keying-the-radio)

### 21.6 Troubleshooting

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#troubleshooting](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#troubleshooting)

### 21.7 HTTPS for a browser on another computer

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#https-for-a-browser-on-another-computer](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html#https-for-a-browser-on-another-computer)

## 22. Voice Keyer

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html)

### 22.1 Where the messages are kept

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#where-the-messages-are-kept](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#where-the-messages-are-kept)

### 22.2 This computer: setting up the radio

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-setting-up-the-radio](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-setting-up-the-radio)

### 22.3 This computer: recording a message

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-recording-a-message](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-recording-a-message)

### 22.4 This computer: sending a message

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-sending-a-message](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-sending-a-message)

### 22.5 This computer: the sound device

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-the-sound-device](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-the-sound-device)

### 22.6 This computer: checking the level

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-checking-the-level](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-checking-the-level)

### 22.7 This computer: where the messages are kept

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-where-the-messages-are-kept](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#this-computer-where-the-messages-are-kept)

### 22.8 The radio: messages in its Voice TX memories

Now at: [https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#the-radio-messages-in-its-voice-tx-memories](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-keyer.html#the-radio-messages-in-its-voice-tx-memories)
