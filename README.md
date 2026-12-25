# Icom Web Control

![Status](https://img.shields.io/badge/Status-released-brightgreen?style=flat-square)
![Licence](https://img.shields.io/badge/Licence-GPL--3.0-blue?style=flat-square)
![Latest release](https://img.shields.io/badge/Download-v1.7.1-brightgreen?style=flat-square)
![Downloads](https://img.shields.io/github/downloads/mm5agm/Icom_Web_Control/latest/Icom_Web_Control_Setup.exe?label=Downloads&style=flat-square)

> **v1.7.1 — current release.** **[Download the latest installer](https://github.com/mm5agm/Icom_Web_Control/releases/latest)** | [User manual](https://mm5agm.co.uk/Icom_Web_Control/) | [Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) | [Website](https://mm5agm.co.uk) | [Facebook group](https://www.facebook.com/groups/yaesuicomwebcontrol)

Icom Web Control (IWC) runs an **Icom IC-7300** or **IC-7300 MkII** from a browser on your PC, tablet or phone: frequency and mode, meters, PTT, band, VFO and split, the RX DSP, the CI-V spectrum scope, the ATU, CW, RTTY and voice control. It is free and open source, it runs on your own PC, and it needs no SDR because the radio streams its scope over CI-V. It is the sister program to my [Yaesu Web Control](https://github.com/mm5agm/Yaesu_Web_Control) (YWC). The two are separate programs: YWC stays Yaesu-only, and IWC stays Icom-only.

![The Radio panel](pictures/Radio_GUI.png)

## Why this application exists

I can't see my radio's controls without a magnifying glass, and Icom has tucked a lot of the IC-7300's controls away on touchscreen menu pages. I find getting to the page I want a bit hit-and-miss. The Classic page was written specifically with partially sighted operators in mind, so that they can operate the radio with a screen reader and voice control.

![The Classic page: meters, the radio's scope and waterfall for VFO A and VFO B, and a card for each VFO](pictures/Classic.png)

## What it does

**Four views of the radio**

- **[Classic](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html)**: everything on one page, made for [NVDA and Windows Narrator](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html), with [voice control](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html) and [spoken announcements](https://mm5agm.co.uk/Icom_Web_Control/how-to/screen-readers.html#voice-announcements).
- **[Radio panel](https://mm5agm.co.uk/Icom_Web_Control/reference/radio-panel.html#radio-panel)**: laid out like the front of a radio, with working keys, knobs and a main dial, in several themes.
- **[Experimental UI](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#experimental-ui)**: a workspace of dockable panels, designed by Fabio Valente (CS7CDC) for Yaesu Web Control.
- **[RTTY Contest](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty-contest.html#rtty-contest)**: only what a contest RTTY operator uses, on one screen. *Still being tested.*

**See the band**

- **[The radio's scope and waterfall](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#spectrum-display)** in the browser, for VFO A and VFO B even on different bands. X-Watch looks at the other band every few seconds, and one click turns it off during a QSO. **[Refine](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#spectrum-display)** averages the radio's sweeps so the noise floor settles and weak signals stand out.
- **[Sharp look](https://mm5agm.co.uk/Icom_Web_Control/reference/spectrum.html#spectrum-display)** for the scope, the default: a crisp thin trace and a waterfall that shows far more. **Classic**, the smoothed trace, is a click away. The very faintest traces stand out a little better there, so try it when you're hunting weak DX.
- **[DX spots](https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-spots-list)** on the spectrum, and a [watch list](https://mm5agm.co.uk/Icom_Web_Control/reference/dx-spots.html#dx-watch-panel) that alerts you when a callsign or prefix appears.

**Operate**

- **[CW Reader](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-reader.html)** prints the Morse in the radio's receive audio as text, with no extra hardware. On a strong, clean signal it is close to perfect. On a marginal one it prints plausible rubbish, and the status line says what it is actually hearing.
- **[CW Send](https://mm5agm.co.uk/Icom_Web_Control/reference/cw-send.html)**: type a line, press Enter, and the radio keys it. Stop or Escape halts it at once. It has yet to be exercised on air by a CW operator, so feedback is welcome.
- **[CW Paddle](https://mm5agm.co.uk/Icom_Web_Control/how-to/cw-paddle.html)** sends from your own paddle when the radio is somewhere else, through a HaliKey MIDI or an ESP32-S3 board and three wires. *Still being tested: it has not yet keyed an IC-7300, so please tell me how it goes.*
- **[RTTY tuner](https://mm5agm.co.uk/Icom_Web_Control/reference/rtty.html)**: a crossed-ellipse tuning scope and text decode, and Auto measures shift and speed. RTTY is receive only: transmit from your logger, or from MMTTY.
- **[Loggers](https://mm5agm.co.uk/Icom_Web_Control/how-to/other-programs.html)**: Log4OM, Ham Radio Deluxe Logbook, N3FJP and DXKeeper follow the radio with no COM port splitter.
- **[Rotator](https://mm5agm.co.uk/Icom_Web_Control/how-to/rotator.html)**: turn the beam from a bearing, a callsign or the [Spot Map](https://mm5agm.co.uk/Icom_Web_Control/reference/spot-map.html), through a Yaesu GS-232 controller.
- **[Voice control](https://mm5agm.co.uk/Icom_Web_Control/how-to/voice-control.html)**: say the band, mode or frequency. Recognition runs locally, with no cloud service.
- **[Memory banks](https://mm5agm.co.uk/Icom_Web_Control/how-to/memories.html)**, **[pop-out windows](https://mm5agm.co.uk/Icom_Web_Control/reference/main-panel.html#pop-out-windows)** for a second monitor, **[the radio's own menu to a file and back](https://mm5agm.co.uk/Icom_Web_Control/how-to/back-up-radio.html#backup--restore)** on the MkII, and a **[rigctld bridge](https://mm5agm.co.uk/Icom_Web_Control/how-to/other-programs.html)** so WSJT-X and IWC share the radio.

## Release notes

**v1.7.1 connects your logger and your rotator, and is safer to leave running.** Ham Radio Deluxe Logbook, N3FJP, DXKeeper and SpotCollector follow the radio with no COM port splitter. IWC turns a rotator through a GS-232 controller, and transmit turns itself off if the page goes away. A setup wizard gets you started, the Radio panel works with a screen reader, and there is a new user manual you can search.

[All of v1.7.1](RELEASE_HISTORY.md#v171-2026-12-15) | [Every earlier version](RELEASE_HISTORY.md) | [Installers](https://github.com/mm5agm/Icom_Web_Control/releases)

## Supported radios

**`v1.7.1` is the current release**. Development and bench testing has been on one IC-7300 MkII, and an owner of an original IC-7300 has confirmed it on their radio. That is still only two radios, so if anything behaves unexpectedly on either, please report it.

- **IC-7300 MkII**: CI-V over USB Type-C, default address `B6`.
- **IC-7300** (original): CI-V over USB Type-B, default address `94`. It only streams its scope with **CI-V USB Port** set to **Unlink from [REMOTE]** and **CI-V USB Baud Rate** at **115200**. Confirmed by Gerry M9YKD ([#5](https://github.com/mm5agm/Icom_Web_Control/issues/5)). See [Notes for each radio](https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).

**IC-9700** support is in v1.7.0: IWC controls the Main band, and an owner has confirmed receive and transmit on 2 m and 70 cm. See [Notes for each radio](https://mm5agm.co.uk/Icom_Web_Control/reference/radios.html#i-have-an-ic-9700-what-works-and-what-should-i-avoid).

Other Icom CI-V radios (IC-705, IC-7610 and so on) share the same protocol family, and I'll add one if someone with the radio will test it. That means operating it and telling me what happens, not programming.

## Feedback and updates

Please post anything you find, or a look you'd like to see, on [Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) or the [issues page](https://github.com/mm5agm/Icom_Web_Control/issues). Tablet testing has been limited, so feedback from tablet users is particularly welcome.

There's also a [Yaesu & Icom Web Control group on Facebook](https://www.facebook.com/groups/yaesuicomwebcontrol) for release news and tips. Problems are still best reported here on GitHub, where the details and logs stay together.

The [Download link](https://github.com/mm5agm/Icom_Web_Control/releases/latest) always gives you the newest full release, and IWC shows a banner the first time you run it after one. Pre-releases on the [releases page](https://github.com/mm5agm/Icom_Web_Control/releases) have had less testing, and your feedback is what turns one into a full release. The banner only offers a pre-release if you are already running one.

**Mac, Linux and Raspberry Pi (test builds).** Each pre-release also has a Mac app, for Intel and Apple silicon, and a Docker image for Linux and a 64-bit Pi. They do radio control only, and they haven't been tried on a real radio yet. **Before you use one, set the radio's USB SEND and USB Keying items to OFF**, or the radio may go into transmit when the port opens. Steps are in [the manual](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html#mac-test-build).

To hear about a release outside the app, pre-releases included, choose **Watch**, **Custom**, **Releases** on [the repository page](https://github.com/mm5agm/Icom_Web_Control), or subscribe to [the releases feed](https://github.com/mm5agm/Icom_Web_Control/releases.atom).

## ⚠️ Windows Security Warnings on First Install

The installer is not code-signed, so Windows and antivirus tools may warn about it or block it. It is built by GitHub Actions from the source in this repository, and the release page shows a SHA-256 digest for each file that you can compare with `Get-FileHash`.

- **Edge blocks the download:** press **Ctrl+J**, click **…** on the entry, choose **Keep**, then **Show more → Keep anyway**.
- **Defender says it contains a virus or "This program is dangerous":** a false positive. Open **Windows Security → Protection history**, click the entry and choose **Actions → Allow on device**, not just Restore. Then download again, or start IWC again.
- **Norton or another antivirus flags it:** the same false positive. Choose **Restore & Exclude**, or its equivalent.
- **"Windows protected your PC":** click **More info → Run anyway**.
- **"This app can't run on your PC":** that is Smart App Control, which has to be switched off.

These are one-time steps. The full detail is in [Install](https://mm5agm.co.uk/Icom_Web_Control/getting-started/install.html).

## ⚠️ Warning

**IWC keys your transmitter.** It has been developed and bench-tested against a single IC-7300 MkII by one operator, with one original IC-7300 confirmed working by its owner — yours may be the third radio it has ever seen. It uses only the official Icom CI-V commands as documented, but no software is bug-free and **you use it entirely at your own risk.**

- **Test into a dummy load first.** Confirm transmit, power, and mode behave before you put a signal on air.
- **Always verify transmit frequency, power level, and mode** before transmitting — do not assume the app and the radio agree.
- **If Voice control is enabled it keys the radio.** A misheard command can start a transmission; keep an eye (and ear) on the radio's TX state.
- **Memory operations can overwrite your transceiver's memories.** Read the Settings and the memory functions carefully before saving to the radio.

If something looks wrong, stop transmitting and check the radio's own display. Please report anything you find on the [GitHub issues page](https://github.com/mm5agm/Icom_Web_Control/issues).

## Privacy

Icom Web Control runs on your own PC and does not send your data anywhere. It makes only these network connections:

- Between your browser and the PC it runs on, on your own network, for the web interface.
- From your browser to GitHub (api.github.com), to see whether a newer release exists. It reads the release list; nothing about you or your station is sent. See [GitHub's privacy statement](https://docs.github.com/site-policy/privacy-policies/github-general-privacy-statement).
- To a DX cluster, only if you turn DX spots on and enter a cluster yourself. It logs in with the callsign you enter, as every DX cluster requires.
- To hamqsl.com, only while a Propagation page is open, for N0NBH's solar and band-condition figures. IWC fetches them at most once an hour and sends nothing about you or your station.
- To hamqth.com or xmldata.qrz.com, only if you choose a callbook on the Callsign Lookup page and look a callsign up. IWC sends your callbook login and the callsign you looked up, and nothing else. The login is kept in a file on your PC and never shown back in the browser.

The QSO Recorder's recordings stay on your PC, in the Icom Web Control Recordings folder in your Music folder. They are never uploaded.

## Licence

GPL-3.0, the same as YWC. See [LICENSE](LICENSE).

The network connection code is based on [wfview](https://wfview.org) (GPL-3.0) by Elliott H. Liggett W6EL, Phil E. Taylor M0VSE and others. [What was taken](Services/Civ/Lan/PORTED-FROM.md).

---

*Colin Campbell, MM5AGM*
