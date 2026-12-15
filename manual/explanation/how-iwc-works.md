# How IWC works

## Three parts

1. **The host.** A small program on the PC the radio is plugged into. On Windows it sits in the system tray by the clock; on a Mac it's in the menu bar; on Linux and a Raspberry Pi it runs in Docker. It is the only thing that talks to the radio.
2. **The radio.** The host talks to it over the radio's USB cable using Icom's **CI-V** commands: it reads the frequency, mode and meters many times a second and sends your changes.
3. **The browser.** Every IWC page is a web page served by the host. Open it on the same PC, on a tablet, a phone or another computer on your network. Several browsers can be open at once and they all stay in step.

Turn the radio's dial and every open page follows within a fraction of a second. Click a key on a page and the radio follows.

## No internet needed

All three parts are on your own PC and network. IWC works on a shack computer that has never been online, and so does this manual, which is built into it. Only two things reach out to the internet, and neither is required: the DX cluster spot feed, which is off until you switch it on, and the check for a new version.

## Sharing the radio with other programs

The radio has one CI-V port on its USB cable, and only one program can open it. So IWC opens it, and other programs talk to IWC instead of to the radio:

- **WSJT-X, JS8Call, GridTracker, Log4OM, fldigi and most other programs** use IWC's built-in Hamlib server (**NET rigctl**, port 4532), as if IWC were the radio.
- **N1MM Logger+** takes calls you click in the CW Reader from IWC's spot feed (port 7373).

That is why the [how-to guides](../how-to/other-programs.md) ask you to point each program at IWC rather than at the radio's COM port.

## The band scope

The IC-7300, IC-7300 MkII and IC-9700 send their own band scope over CI-V, on the same USB cable as everything else, so IWC's spectrum and waterfall need no extra hardware. It is the radio's own scope: the span, the reference level and Centre or Fixed mode are the radio's settings. The IC-7100 has no scope over CI-V. See the [Spectrum display](../reference/spectrum.md) reference.

## What IWC won't do on its own

IWC never transmits by itself. It keys the radio only when you press a transmit control, or when a program you've connected (WSJT-X, a logger, a CW macro) asks it to.
