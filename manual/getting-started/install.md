# Install

## Windows

1. Download the installer from the [GitHub Releases page](https://github.com/mm5agm/Icom_Web_Control/releases).
   > **Edge or Chrome leaves an "Unconfirmed 123456.crdownload" file instead of the installer?** The browser has held the download because the installer is not signed with a commercial certificate and a new release has not been downloaded by many people yet. You do not need to turn off the browser's download protection. Press **Ctrl+J** to open the Downloads list, choose **Keep** on the installer (hover over it, or use the **...** next to it), and if it warns again choose **Show more → Keep anyway**. The file is then renamed to the proper `.exe` and will run.

   > **Defender says the installer has a virus and deletes it?** With v1.5.0 it was `Trojan:Win32/Wacatac.B!ml`. A detection name ending in `!ml` comes from Defender's machine-learning classifier, and it is a false positive that hits many unsigned .NET programs. Open **Windows Security → Virus & threat protection → Protection history**, click the entry, choose **Actions → Allow on device**, then download the installer again. Choose *Allow* rather than *Restore*, or Defender may take it again at the next scan. To check the file is the genuine one, run `Get-FileHash Icom_Web_Control_Setup.exe` in PowerShell: the result should match the SHA-256 shown beside the file on the release page. Please post the detection name in a Discussion or an issue so it can be reported to Microsoft.
2. Run the installer. .NET 10 is bundled — you do not need to install it separately.
3. A desktop shortcut and a Start Menu entry are created automatically. Both are called **Icom Web Control**, so typing "icom" into Start finds the app.
   > **Upgrading from v1.0.4 or earlier?** Those versions filed the Start Menu entry inside a folder named **MM5AGM**, which sorts it under **M** rather than **I** and makes it invisible to anyone searching for "Icom". Installing v1.0.5 moves it out to the top level and removes the old one, so you end up with a single entry where you would expect it. If Windows Search does not find a brand-new shortcut immediately, give it a minute to index.
4. The first time you run the app, Windows may show a **Smart App Control** or **Unknown Publisher** warning. Click **More info → Run anyway** to proceed. This warning appears because the installer is not signed with a commercial certificate.

### Windows security warnings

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

![Smart App Control Screenshot](../pictures/SmartAppControl.png)

These are one-time steps — once the app is installed you won't see them again.

## Mac (test build)

The Mac app comes with each pre-release, not with the full releases, while it is being tested. It needs macOS on an Intel or an Apple silicon Mac. **Read [Mac, Linux and Pi: the USB lines](#mac-linux-and-pi-the-usb-lines) first**: it explains the radio settings to make before IWC opens the radio's USB port.

1. Open the newest pre-release on the [GitHub Releases page](https://github.com/mm5agm/Icom_Web_Control/releases) and download the DMG for your Mac: `macos-x64` for an Intel Mac, `macos-arm64` for Apple silicon (M1 and later). If you aren't sure, Apple menu → **About This Mac** shows **Chip: Apple** or **Processor: Intel**.
2. Open the DMG and drag **Icom Web Control** to **Applications**.
3. Open the app. It isn't signed by Apple, so macOS blocks it the first time and says it couldn't check it for malware. Open **System Settings → Privacy & Security**, scroll down to the message about Icom Web Control, and click **Open Anyway**. You only do this once.

   If macOS says instead that the app **is damaged and can't be opened**, or there is no **Open Anyway** button, open **Terminal** and type the line below, then open the app again:

   ```
   xattr -dr com.apple.quarantine "/Applications/Icom Web Control.app"
   ```

4. Your browser opens IWC's page. There is no Dock or menu bar icon, and the app quits when you close its last browser tab. If you have turned that off in Settings, quit it from Activity Monitor.
5. In **Settings**, choose the radio's port (the `/dev/cu.` one) and your radio model, and save. Then follow the **USB lines** panel ([Mac, Linux and Pi: the USB lines](#mac-linux-and-pi-the-usb-lines)).

Logs are in `~/Library/Application Support/MM5AGM/Icom Web Control`.

## Linux and Raspberry Pi with Docker (test build)

The Docker image comes with each pre-release, for 64-bit Intel/AMD Linux and a Raspberry Pi with a 64-bit OS. You need Docker with the compose plugin. **Read [Mac, Linux and Pi: the USB lines](#mac-linux-and-pi-the-usb-lines) first.**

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
4. In **Settings**, choose the serial port and your radio, and save. Then follow the **USB lines** panel ([Mac, Linux and Pi: the USB lines](#mac-linux-and-pi-the-usb-lines)).

To watch what it is doing: `docker logs -f iwc`. Settings and logs are in `./data/iwc`. To stop it: `docker compose down`. If the log says permission denied on the port, find the number with `getent group dialout` and start it with `IWC_DIALOUT_GID` set to that number. The port is 8081 so IWC can run beside Yaesu Web Control; set `IWC_HTTP_PORT` to use another.

Docker on a Mac can't reach USB devices, so use the Mac app there instead.

## Mac, Linux and Pi: the USB lines

On a Mac and on Linux, opening a USB serial port raises its DTR and RTS lines, and no software can stop that. If the radio is set to key from either line, it goes into transmit the moment IWC opens the port, and stays there. Windows doesn't have this problem.

So before you start, set these to **OFF** on the radio (Menu → SET → Connectors):

| Radio | Items that must be OFF |
| --- | --- |
| IC-7300 and IC-7300 MkII | USB SEND, USB Keying (CW), USB Keying (RTTY) |
| IC-9700 | USB SEND, USB Keying (CW), USB Keying (RTTY) |
| IC-7100 | Its manual lists no such items. Have an antenna or dummy load connected and watch the radio the first time. |

IWC won't open the port until you confirm in Settings that you've done this. Once the port is open, it asks the radio whether it is transmitting and reads those items back. If the radio is transmitting, an item isn't OFF, or an item can't be read, IWC closes the port and tells you why. That check can only happen after the port has opened, so it doesn't replace setting the items yourself.

**If you try one of these builds, please say how it went** in a [Discussion](https://github.com/mm5agm/Icom_Web_Control/discussions) or an issue: which radio, which computer and which build (the version is on the About page), whether the frequency and mode follow the radio, and whether changing them works.
