# Notes for each radio

## I have the original IC-7300, not the MkII — what do I need to set differently?

A handful of things, and they are all one-off. IWC supports both radios, and the whole of the rest of this manual applies to yours unchanged — the spectrum, CW, memories, voice control, WSJT-X and rigctld all behave identically. It is only getting connected that differs.

Settings shows this same list on the page the moment you choose **IC-7300** as your radio model, so you do not have to work from the manual with the radio in front of you — there is a picture of it in [Radio Connection](settings.md#radio-connection).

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

**Digital modes.** If you run FT8, FT4, RTTY or PSK through the radio's USB audio, there is one more radio-side item — **DATA MOD**, set to **USB** — and it is covered in [WSJT-X transmits but the radio shows no TX audio (or zero power output) in DATA-U / DATA-L mode](../how-to/faq.md#wsjt-x-transmits-but-the-radio-shows-no-tx-audio-or-zero-power-output-in-data-u--data-l-mode). It has nothing to do with getting IWC connected, and it applies to the MkII equally.

**You do not need to set a CI-V address anywhere.** Your radio's default is `94` where the MkII's is `B6`, but IWC never assumes either: at connect it asks for the radio's identity on the CI-V *broadcast* address and then uses whatever address answers. So the address is detected, not configured, and there is no box for it in Settings. Some original IC-7300s don't answer the broadcast question at all (IWC #128). For those, IWC then asks at `94` directly, and finds the radio as long as its address is still the factory `94`. If you see *"The radio isn't answering on COMx"*, the address is not the reason; see [Common problems](../how-to/troubleshooting.md#common-problems).

Once those four are done there is nothing further to do differently, and nothing to keep in mind while using the app.

> **On testing.** IWC is developed against a MkII, so everything above comes from owners of the original model reporting what worked for them rather than from my own bench. It is confirmed by two people independently, and has been working since v1.0.6. If you hit something this section does not cover, please open an issue ([Reporting a bug](../how-to/troubleshooting.md#reporting-a-bug)) — reports from original-IC-7300 owners are the only way this part of the manual improves.

## I have an IC-7100: what works, and what should I avoid?

**The IC-7100 is under test.** I don't have one, so it is written from Icom's manual and tested with a simulated radio. One owner uses it on a real IC-7100, for receive, and has reported that the memory keys and the scans work. The rest is still unproven.

**IWC doesn't transmit on an IC-7100 yet.** Those commands have never reached a real radio, so nobody knows yet that they do only what they should. For now, IWC refuses them: TX, Tune, CW text from CW Send and keyer memories, voice commands that transmit, and paddle keying by DTR. The radio's own PTT, mic and key still work as normal. The log says "Transmit refused" each time. Tuning, changing band and mode, the meters and the memories are the things to try.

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

## I have an IC-9700: what works, and what should I avoid?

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
