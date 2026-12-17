# Icom Web Control: Quick Start

This page gets you from download to working the radio. Everything else is in the rest of this manual.

## Install

- **Windows:** download **Icom_Web_Control_Setup.exe** from the [latest release](https://github.com/mm5agm/Icom_Web_Control/releases/latest) and run it. Windows may warn you, because the installer isn't signed. Click **More info, Run anyway**. If your antivirus quarantines the file, see [Windows security warnings](install.md#windows-security-warnings).
- **Mac:** use the DMG from the same release ([Mac (test build)](install.md#mac-test-build)).
- **Raspberry Pi or Linux:** use Docker ([Linux and Raspberry Pi with Docker (test build)](install.md#linux-and-raspberry-pi-with-docker-test-build)).

## Connect the radio

Plug the radio into the PC with a USB cable and switch the radio on.

- **IC-7300 MkII:** the USB Type-C socket. Windows creates the COM port by itself.
- **Original IC-7300:** the USB Type-B socket. Install Icom's USB driver first, or Windows creates no port at all. Then set the radio's CI-V menu as in [Notes for each radio](../reference/radios.md#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).
- **IC-9700:** set **CI-V USB Port** to **Unlink from [REMOTE]** and **CI-V Baud Rate** to **115200** on the radio.

For FT8 and other data modes, the radio must take its transmit audio from USB. Without it, WSJT-X keys the radio but no power comes out: see [WSJT-X transmits but the radio shows no TX audio](../how-to/faq.md#wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode).

## Run the setup wizard

Start IWC from its desktop shortcut. The first time, the browser opens on the setup wizard. It asks one thing at a time:

1. **Which radio?**
2. **Which port?** On Windows, **Find my radio** finds it for you.
3. **Which baud rate?** It suggests the right one for your radio.
4. **Test the connection.** Press **Save and test**. Nothing is transmitted.
5. **Which band plan?** Region 1 (Europe, Africa), Region 2 (the Americas), Region 3 (Asia-Pacific) or Japan.
6. **Stop on high SWR?** IWC turns transmit off above the SWR you choose. I suggest **3.0**.
7. **About you.** Your callsign and grid square. Both optional.
8. **What else do you want to use?** Tick FT8, DX spots, a logger, CW, voice control or the rotator, and the wizard shows a short page for each. Or tick nothing and finish.

If the test fails, press **Back** and try another port or rate. You can run the wizard again later from the green **Setup wizard** tab on **Settings** or the tray icon. All the steps are described in [Setup wizard](first-setup.md#setup-wizard).

## Open the Radio panel

When the wizard finishes, open the **Radio** panel. **Start there.** It looks like the front of a radio: the meter and keys on the left, the VFOs and the radio's band scope in the middle, the dial on the right and the knobs along the bottom. Click a key or turn a knob and the radio follows.

Bookmark it: **http://localhost:8080/radio** (if 8080 was taken, hover over the tray icon to see the port IWC chose). Next time, IWC opens on the view you used last.

IWC has other views. You don't need them to start:

| Page | Who it's for |
|---|---|
| **Radio** | **Everyone, to start with.** |
| **Classic** | Screen readers, voice control and large text. Everything on one long page. Pick this one instead of Radio if you're partially sighted ([Use a screen reader](../how-to/screen-readers.md)). |
| **Experimental** | Panels you can drag, dock and pop out onto a second monitor. Optional. |
| **RTTY Contest** | RTTY contesting only. Optional, and still being tested. |

All of them control the same radio, and you can have several open at once.

## Later, when you want them

All in **Settings**, and none of them needed to start:

- **DX spots** from a DX cluster, shown on the band scope.
- **WSJT-X, Log4OM, N1MM Logger+ and other programs** sharing the radio through IWC ([Use other programs with IWC](../how-to/other-programs.md)).
- **Voice control** (Windows only, [Control IWC by voice](../how-to/voice-control.md)).

## Stuck?

- **The test fails:** check the port and the baud rate in [Setting up by hand](first-setup.md#setting-up-by-hand), and the [Troubleshooting](../how-to/troubleshooting.md) page.
- **Anything else:** ask in [Discussions](https://github.com/mm5agm/Icom_Web_Control/discussions) or the [Facebook group](https://www.facebook.com/groups/yaesuicomwebcontrol).

To close IWC, right-click its tray icon by the clock and choose **Exit Icom Web Control**.
