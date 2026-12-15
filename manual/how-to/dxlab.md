# Use DXLab (DXKeeper and SpotCollector)

*New in v1.7.1-pre23, for testing. Off unless you turn it on. Windows only.*

DXLab's DXKeeper and SpotCollector take the radio's band, mode and frequency only from DXLab Commander, and a spot clicked in SpotCollector tunes the radio through Commander. Commander can't open the radio's COM port while Icom Web Control has it, so without it DXKeeper logs a QSO on whatever band and mode its Capture window last had. With the Commander stand-in on, IWC answers DXLab as Commander would, through Windows DDE, the same way the real Commander talks to the other DXLab programs.

## Set it up

1. Close Commander. In the **DXLab Launcher**, untick Commander so it doesn't start with the others. IWC won't stand in while Commander is running, and Settings says so.
2. In IWC, open **Settings**, then **DXLab (DXKeeper, SpotCollector)**, and tick **Stand in for DXLab Commander**. Click **Save Settings**.
3. Start DXKeeper and SpotCollector. They link up within about 10 seconds, whichever starts first, and the Settings section shows how many DXLab links are open.

## What it does

- DXKeeper's Capture window follows the radio's frequency, band and mode, so a QSO logs on the band and mode the radio is on.
- **Let DXLab tune the radio** (on by default): a spot clicked in SpotCollector or DXView tunes the radio and sets its mode, through the same checks as IWC's own tuning. DXLab can never make the radio transmit through IWC; a transmit request is refused and logged.
- **Send a clicked spot's call to DXKeeper** (on by default): click a spot anywhere in IWC (the DX Spots list, a spectrum or waterfall, the CW Reader) and its call goes into DXKeeper's Capture window, which looks it up. Nothing is logged until you log it in DXKeeper.

Every DXLab link, request and command is written to IWC's log, starting "DXLab", so a log shows what DXLab asked for if something doesn't follow.

**WSJT-X QSOs:** IWC doesn't pass WSJT-X QSOs to DXKeeper. Use JTAlert or GridTracker for that ([Use JTAlert](jtalert.md)).
