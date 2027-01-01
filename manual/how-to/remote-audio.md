# Set up Remote Audio

Remote Audio lets you hear the radio in a browser on another computer, tablet or phone, and talk through that browser's microphone. Use it on your own network or over a VPN such as WireGuard. *New in v1.7.2-pre1.* Windows only.

It comes from Fabio Valente's (CS7CDC) Remote Audio in Yaesu Web Control.

!!! warning "Still being tested"
    Receive has been tested on an IC-7300MK2, and speech has been transmitted into a dummy load, both from a browser on the radio's own PC. **It has not been tested on the air, or from another computer, tablet or phone.** Try it into a dummy load on low power first, and please [say how it goes](https://github.com/mm5agm/Icom_Web_Control/discussions).

## Set up the radio

The radio has to transmit the sound that comes in over USB. On the radio, set **DATA OFF MOD** to **USB**, or to **MIC,USB** so the radio's own microphone still works too: **MENU → SET → Connectors → MOD Input → DATA OFF MOD**. **MOD IN** on the [Radio panel](../reference/radio-panel.md#radio-panel) sets it as well.

You don't need this just to listen.

## Set up IWC

On the PC the radio is connected to:

1. Open **Settings**, **CW & RTTY** tab, **CW Reader**. In **Audio input device** choose the radio's USB sound: the entry called *Microphone (… USB Audio Device)*, as explained in [CW Reader settings](../reference/settings.md#cw-reader). Remote Audio and the CW Reader share this setting and can run together.
2. On the **Network** tab, open **Remote Audio** and tick **Enable Remote Audio**.
3. Press **Save Settings**.

**With no USB lead**, switch on [Full network operation](network-connection.md#full-network-operation-no-usb-lead) instead of choosing an audio input device. **Listen only** is ticked for you unless [Transmit over the network](network-connection.md#sending-sound-to-the-radio) is on as well (IC-7300 MkII only). With both on, your microphone goes to the radio over the network, and **DATA OFF MOD** has to be **LAN**.

IWC finds the radio's sound device for your voice by itself. To choose it, open the [Voice Keyer](voice-keyer.md) page, then **Setup**, **Play to (the radio)**. If IWC can't find one, Remote Audio still lets you listen, and says so on the page. It never sends your voice to the PC's own speakers instead.

## Set up HTTPS

Browsers only allow this kind of sound, and the microphone, on a secure page, even if you only want to listen. On the radio's own PC, `http://localhost:8080` is enough. From anywhere else, turn on HTTPS: the steps are in [HTTPS, for a browser on another computer](cw-paddle.md#https-for-a-browser-on-another-computer). Then open `https://` followed by the PC's address and `:8444`.

Anyone on your network who can open IWC can listen and transmit. Set a [web page password](../reference/settings.md#web-server-settings) if you share the network. Don't forward IWC's ports on your router: from outside the house, use a VPN.

## Use it

Open it in whichever place suits you:

- **On the Radio panel**, press **AUDIO** (the key with the headphones), with the other window keys under the meter. *New in v1.7.2-pre2.*
- **On the Classic page**, press **Audio**, beside **FM Rep**. *New in v1.7.2-pre2.*
- **From the menu**, choose **Remote Audio**. It opens in a browser tab of its own.

On the Radio panel and the Classic page it opens as a panel you can drag about, so you can see the meters while you talk. To move it to another screen, press **⇱** on the Radio panel or **Pop out** on Classic. **Reattach** puts it back. Moving it either way stops the sound, so press **Start audio** again. **Closing the panel, or leaving the page it is on, stops the audio too.**

**On a tablet or phone**, the [Controls page](tablet-or-phone.md#the-controls-page) has a **Listen** key beside its tuning dial.

**Just want to listen?** Tick **Listen only (no microphone)**, then press **Start audio**. The browser doesn't ask for a microphone, so you don't need to have one, and **TX** stays off. *New in v1.7.2-pre22.*

To talk as well:

1. Press **Start audio**, and allow the microphone when the browser asks.
2. Set **Radio volume** for comfortable listening.
3. With TX off, speak and watch **Microphone level**. Set **Microphone gain** so your loudest words stay out of the red.
4. Press **TX** to transmit, and press it again to stop. The label beside it shows which VFO will transmit.
5. **Set the ALC the first time, into a dummy load.** Watch the **ALC** meter while you talk normally, and turn **Microphone gain** down until your loudest words stay inside the ALC zone on the radio's own meter. Too much sounds distorted and can splatter. The right gain depends mostly on the microphone. On an IC-7300MK2, 40% was right in one test over USB, and a webcam microphone needed 335% over the network. **If you change to a microphone closer to your mouth, turn the gain down first** and set it again.
6. Press **Stop audio** when you have finished.

- **Your voice reaches the radio only while IWC is holding transmit.** If you key the radio with its own microphone, or WSJT-X keys it, your browser's microphone is not sent.
- **TX goes off** when you press **Stop audio**, when you close the panel, window or tab, and when the connection is lost. If the browser or the network stops without warning, IWC drops back to receive within about 10 seconds.
- **Mute microphone** and **Mute radio sound** do what they say and leave the connection running.
- **One at a time.** A second browser is told that Remote Audio is already open.
- **Microphone in this browser** chooses which microphone to use. A change takes effect the next time you press **Start audio**.

## Sound format

| | Opus | PCM |
|---|---|---|
| What it is | Compressed speech | Uncompressed sound |
| Data each way | About 32 kb/s | About 768 kb/s |
| Use it for | A VPN, Wi-Fi or a phone connection | A fast home network, or a browser without Opus |

Opus is used if your browser has it. The choice takes effect the next time you press **Start audio**.

**The delay looks after itself.** The browser holds a little sound back so that an uneven network isn't heard: about 80 ms to begin with. If Wi-Fi pauses for longer than that, you hear one gap, and from then on it holds enough to cover a pause of that length, up to half a second. When the network has been steady for a while the delay comes back down, a little at a time. There is nothing to set.

## If something is wrong

| What you see | What to do |
|---|---|
| *Remote Audio is off* | Turn it on in **Settings**, **Network** tab, then reload the page. |
| *Browsers only allow this on a secure page* | Open IWC at its `https://` address. See [Set up HTTPS](#set-up-https). |
| *The browser refused the microphone* | To listen, tick **Listen only**. To talk, allow the microphone for this page in the browser's site settings, then press **Start audio** again. |
| It connects, but **Radio level** doesn't move | Choose the other USB entry in **Audio input device**. The radio appears twice in Windows, and one of them is silent. |
| *Windows has the volume of … at …%*, or *has … muted* | Your voice goes to the radio through a Windows sound device, and its volume is at or under 10%, or muted. Turn it up in Windows under **Settings**, **System**, **Sound**. FT8 programs use the same volume, so note the old setting first. IWC only reads it and never changes it. *New in v1.7.2-pre2.* |
| TX works but there is no power on SSB | Look at **Microphone level** while you speak. If the bar hardly moves, turn **Microphone gain** up, past 100% if need be: a webcam's microphone is quiet. Then check **DATA OFF MOD**, and over USB the radio's volume in Windows' Sound settings. |
| *Remote Audio is already open in another window or browser* | Press **Stop audio** there first. |
| ALC is at full scale, or you are told you sound distorted | Turn **Microphone gain** down. If it is still too high at 20%, turn down the radio's volume in Windows' Sound settings, then check the ALC in your FT8 program, which uses the same volume. |
| The sound breaks up | A gap now and then in the first minutes is the delay finding its size. If it goes on, choose **Opus**. Use a network cable in place of Wi-Fi if you can. |
