# Use the voice keyer

*New in v1.7.1-pre5.*

Voice messages sent at a click: CQ calls, your call sign, a contest exchange. Open it with **Voice Keyer** in the Classic top bar, or **Menu → Voice → Voice Keyer** in the other views (**MENU** on the Radio panel and RTTY Contest). It opens in a window of its own. The address is `/voice-keyer`; the old `/pc-voice-keyer` address opens it too.

**Pressing a message button transmits.** Try it into a dummy load first.

## Where the messages are kept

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

![The Voice Keyer page, This computer side: the switch at the top (Messages kept in: This computer or The radio), then the Name box, Record (after the beep) and Stop in one row, with the level bar and Edit names / delete beside them, twelve example messages below as blue buttons five to a row, each with its number, name and length, and Setup folded away at the bottom](../pictures/pc-voice-keyer.png)

## This computer: setting up the radio

The radio has to transmit the sound that comes in over USB. On the radio, set **DATA OFF MOD** to **USB**, or to **MIC,USB** so the microphone still works too: **MENU → SET → Connectors → MOD Input → DATA OFF MOD**. **MOD IN** on the Radio panel sets it as well. With no USB lead, on an IC-7300 MkII, it has to be **LAN** instead: see [Sending sound to the radio](network-connection.md#sending-sound-to-the-radio).

On an IC-7300, IC-7300MK2 and IC-9700, IWC reads DATA OFF MOD before every message and refuses to transmit unless it includes USB.

## This computer: recording a message

First choose which microphone, under **Setup** at the bottom of the page. Setup stays open or shut as you left it.

![The Voice Keyer page, This computer side, with Setup open: under the messages, three boxes. Record with: This computer's microphone or The shack PC's microphone, and Microphone here. Shack PC sound devices: Shack PC microphone, Play to (the radio) and Save. Add a .wav file: Choose File and Add .wav file. The help text is underneath](../pictures/pc-voice-keyer2.png)

- **This computer's microphone** uses a microphone on the computer or tablet the page is open on, and sends the recording to the shack PC. Use it when operating remotely. Choose the microphone in **Microphone here**. The first time, the browser asks to use the microphone: allow it.
- **The shack PC's microphone** uses a microphone plugged into the PC IWC runs on. Choose it in **Shack PC microphone** and press **Save**. Left on *First microphone found*, IWC uses the first one it finds.

The radio's own sound device (on the IC-7300MK2 Windows calls it *USB Audio Device*; on other radios *USB Audio CODEC*) is never offered as a microphone, on either side: it is the radio's receiver, so it would record the band rather than your voice. Nor is any *USB Audio CODEC*, which may be another radio's.

A browser can only use a microphone over HTTPS, or on the shack PC itself (`http://localhost`). From another computer, open IWC by its `https://` address: setting that up is in [21.7](cw-paddle.md#https-for-a-browser-on-another-computer). Until then the page records with the shack PC's microphone.

Then:

1. Type a name for the message, up to 15 characters, such as *CQ contest*.
2. Press **● Record (after the beep)**. Wait for the short beep, then speak: recording starts just after the beep, so the beep isn't in the message, and you don't need to key the microphone. The level bar beside **■ Stop** shows the level: it should reach about the middle on your loudest words and never turn red.
3. Press **■ Stop and keep**, or **■ Stop**, or Esc. Recording stops by itself after 60 seconds.

Recording never transmits. Every message is levelled to the same peak when it is saved, so they all drive the radio the same. A message that clipped, or was very quiet, says so on its button: record it again.

To use a recording you already have, type a name, then choose the file under **Setup**, **Add a .wav file**, and press **Add .wav file** (mono or stereo, any sample rate, up to 60 seconds).

The messages are buttons, 5 to a row, each with its number, name and length. The Name box, **● Record** and **■ Stop** sit in one row above them and stay at the top while you scroll. A small label beside them appears only while a message is sending or recording, or when a message can't be sent, for example when the radio is in CW. To rename or delete, tick **Edit names / delete** above the messages: a name box and **Delete** appear under each button. **Delete** asks *Sure?* first: press it again within four seconds. Untick it to put them away.

## This computer: sending a message

Press the message's button. IWC keys the radio, waits 150 ms, and plays the message. The button turns red and **■ Stop** lights up while it transmits.

- **■ Stop** (or Esc) stops it and unkeys at once.
- The radio is unkeyed when the message ends, if the sound fails, after the message's length plus 3 seconds whatever happens, and when IWC closes.
- Only one message plays at a time.

IWC won't transmit a message when:

- the transmit VFO is not in LSB, USB, AM or FM (in split, the transmit VFO is the one that counts);
- the radio is not connected, or is already transmitting;
- [another radio is connected](more-than-one-radio.md);
- no radio sound device is found: IWC never plays a message to the PC's speakers;
- DATA OFF MOD does not include USB.

A yellow label at the end of the top row says which one.

## This computer: the sound device

IWC plays messages to the sound device inside the Icom. Windows tells IWC which one that is: it sits on the same USB hub, inside the radio, as the radio's COM ports. On the IC-7300MK2 it is called *USB Audio Device*. Leave **Play to (the radio)** on *Find the radio's sound device* and IWC finds it, even with another radio's *USB Audio CODEC* plugged in beside it. If IWC can't find it, it refuses to send rather than guess: choose the device under **Play to (the radio)** and press **Save**. If the one you saved is unplugged, IWC refuses rather than playing to another.

## This computer: checking the level

Into a dummy load, send a message and watch the radio's ALC meter. If the ALC goes past the top of its zone, turn down **USB MOD Level** (**MENU → SET → Connectors**). The messages are all saved at the same level, so once one is right, they all are.

## This computer: where the messages are kept

In `%AppData%\MM5AGM\Icom Web Control\voice-messages`: one .wav per message, and `messages.json` for the names and order. Copy the folder to keep them, or to move them to another computer.

Messages kept on this computer work on Windows only for now. On a Mac, Linux or Raspberry Pi the **This computer** button is greyed out.

## The radio: messages in its Voice TX memories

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
