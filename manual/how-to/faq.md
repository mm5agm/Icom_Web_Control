# Frequently asked questions

## WSJT-X transmits but the radio shows no TX audio (or zero power output) in DATA-U / DATA-L mode

This is the most common digital-mode setup pitfall and it's not an IWC problem — it's a one-time radio menu setting that has to be done on the radio itself. Until the IC-7300 is told to take its DATA-mode audio from the USB codec that WSJT-X feeds, DATA-mode TX produces silence (the radio keys but no RF comes out).

**Fix on the radio menu:**

Set `MENU → SET → Connectors → MOD Input → DATA MOD` to **USB**, and set `USB MOD Level` to roughly **30–50%**. With DATA MOD left on MIC or ACC (a common factory default), the radio keys but ignores the USB audio, so you get no power out.

The radio remembers this across power cycles, so it's a once-only change. You can also set it from the Radio panel: press **MOD IN** and pick **USB** under **DATA MOD** ([Radio panel](../reference/radio-panel.md#radio-panel)). From the next pre-release, **Settings → Radio → Radio Setup Check** checks it and sets it for you ([Radio setup check](../reference/settings.md#radio-setup-check)). USB MOD Level is still set on the radio.

**Windows gotcha — WSJT-X pointed at the wrong "Speakers" endpoint.** Even with the radio set correctly, TX can still produce zero power if WSJT-X is sending audio to the wrong playback device. The IC-7300's USB codec can appear **twice** in Windows' Playback list (`Win+R → mmsys.cpl → Playback`) as two identically-named entries — e.g. two **"Speakers (2- USB Audio Device)"** rows, one flagged *Default Device* and one just *Ready*. Only one of them is actually wired to the radio's modulator. If WSJT-X's **Output** (Settings → Audio → Output) is set to the wrong one, its Tune tone drives that endpoint to full scale (you'll see the green bar move in `mmsys.cpl`) yet the radio makes no power — the audio is going nowhere useful.

The tell-tale sign: the radio makes power when its own voice synth speaks (internal audio) but never from WSJT-X's tone. To fix, switch WSJT-X → Settings → Audio → **Output** to the *other* identically-named entry. If you can't tell the two apart in the WSJT-X dropdown, right-click the wrong one (the one that goes full-scale but gives no RF) in `mmsys.cpl → Playback` and **Disable** it, leaving only the working endpoint to choose. While you're there, open the working endpoint's **Properties → Levels** tab and confirm it isn't muted and the slider is well up.

## Can I use VSPE, OmniRig, com0com or a similar virtual COM port sharer?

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

## What is the TX button for? When I press it the radio goes into TX mode but there's no audio from my microphone.

The TX button in IWC sends the CI-V PTT command, which puts the radio into transmit mode (PTT engaged) but **does not route any audio into the radio**. With nothing modulating the carrier, what actually goes on-air depends on the current mode:

- **CW** — an unmodulated carrier (a steady tone). Useful for tune-up, SWR measurement, or driving an external tuner / amplifier into its tune cycle.
- **SSB / AM / FM** — the TX path is open but no audio is being injected, so the on-air signal is effectively silent.
- **DATA / digital modes** — the same as SSB until something else (WSJT-X via USB audio) is feeding audio in.

As a safety net, IWC turns transmit off by itself if the page that keyed it closes or loses its connection for 8 seconds, when the last browser closes, or after 10 minutes of transmitting.

In short, the TX button is "key the radio for testing", not "open the mic". The radio's microphone input is only routed to the TX path when the mic's own **PTT button** (or footswitch, or VOX) triggers TX. IWC doesn't intercept or route audio at all — that side is between your mic and the radio.

What people use it for in practice:

1. **Tune-up.** Switch to CW, click TX, watch your SWR or let your ATU find a match.
2. **Driving an external amplifier or antenna tuner** into its auto-tune cycle.
3. **Digital-mode keying tests.** When WSJT-X (or similar) is feeding audio in over USB, the TX button gives you a CI-V-driven way to verify the keying side of the path without starting a real QSO.

To transmit voice from your microphone, press the PTT button on the mic itself.

## WSJT-X is very slow to key the radio (10–20 second delay on PTT / Tune)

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

## Can I hear the radio from another room? I have IWC working downstairs but there's no sound.

Yes, on Windows: use **Remote Audio**. It plays the radio in your browser on another computer, tablet or phone. It is off until you turn it on, so if you have a working control panel and silence, that is why. See [Set up Remote Audio](remote-audio.md).

IWC takes the sound from the radio's USB lead. On an IC-7300 MkII or IC-9700 it can come over the network instead: see [Full network operation](network-connection.md#full-network-operation-no-usb-lead).

If IWC runs on macOS or Linux, Remote Audio isn't available. You can stream the radio's **USB Audio CODEC** input from that computer with an audio program such as [Mumble](https://www.mumble.info/).

> **One caution.** Out of the box IWC has **no password on it**. That is deliberate: it is designed for your own home network. If other people share your network, set a **web page password** under **Settings, Network** so other devices must sign in first. Reaching it from your own house is exactly what it's for, but if you ever want it from *outside* the house, use a VPN back into your own network rather than forwarding port 8080 to the internet.

## I set a 1 Hz tuning step and the radio's display doesn't change

Nothing is wrong. The IC-7300's front panel normally shows seven digits — megahertz down to **10 Hz** — so a 1 Hz change has nowhere to appear on it. IWC's own frequency display shows eight, which is why the two look out of step.

The radio really has moved. IWC does not assume the frequency it just sent; it reads the VFO back from the radio several times a second, so the eighth digit on screen is what the rig is actually on. Tune 1 Hz at a time on a steady carrier and you can hear the beat note shift while the radio's display sits still.

**To make the radio show it,** touch the **Hz digits** on the radio's own screen and hold for about a second. That turns on the **1 Hz step Fine Tuning function** and the eighth digit appears; holding them again turns it off. On the **original IC-7300** this is available in SSB, CW and RTTY only — in AM and FM there is no Fine Tuning to turn on, though IWC can still set the frequency to the hertz. The **MkII** places no restriction on it.

It is worth turning on whenever you are zero-beating CW or chasing a drifting RTTY signal, which is what the 1 Hz step is there for in the first place ([Spectrum Display](../reference/spectrum.md#spectrum-display)).
