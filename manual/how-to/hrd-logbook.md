# Use Ham Radio Deluxe Logbook

*New in v1.7.1-pre21, for testing. Off unless you turn it on.*

HRD Logbook doesn't talk to the radio itself: it asks **HRD Rig Control**, through Rig Control's network port (7809). Rig Control needs the radio's CI-V port, and Icom Web Control already has it. So Icom Web Control can answer on that port in Rig Control's place. HRD Logbook then shows the radio's frequency and mode, and a spot you double-click in its DX cluster pane tunes the radio. No port splitter or virtual COM port is needed, and Rig Control isn't used.

**In Icom Web Control:** open **Settings**, then **Ham Radio Deluxe Logbook**. Tick **Turn on the port for HRD Logbook** and click **Save Settings**. The port is **7809**, Rig Control's own, unless you change it. It starts within a few seconds, with no restart. You can also tick it in the setup wizard, on the **A logging program** page.

**In HRD:** close HRD Rig Control (it would take port 7809 first, and the IWC log then says the port is busy). Start Icom Web Control, then HRD Logbook. Logbook looks for Rig Control on this PC, at `localhost` port 7809, and finds Icom Web Control there. These are Logbook's defaults, on the **Connection** tab of its Radio pane settings (Address `localhost`, Port 7809, **Automatically connect** ticked). If Logbook doesn't connect, check those three.

**What HRD Logbook can do through this port:**

- Read the radio's name, VFO A and B frequencies and mode.
- Set the frequency and the mode, including for a spot you double-click in the DX cluster pane *(spots from HRD Logbook v6: new in v1.7.2-pre31)*.

That's all. The port has no buttons, sliders or transmit: if HRD asks to press a button (TX, Tune or anything else), it's refused and the log says so. Anything else it asks that Icom Web Control doesn't know gets an empty answer, and the log lists each one once. If something you expect doesn't work, send the log so the missing command can be added.

**Logging WSJT-X contacts in HRD Logbook:** WSJT-X keeps using Icom Web Control's rigctld port ([WSJT-X](wsjt-x.md#wsjt-x)) for the radio. For logging, HRD Logbook can take WSJT-X's logged contacts over UDP:

1. In WSJT-X, **File, Settings, Reporting**, under **Secondary UDP Server**, tick **Enable logged contact ADIF broadcast**, server `127.0.0.1`, port `2333`.
2. In HRD Logbook, open its **QSO Forwarding** settings and, under **UDP Receive**, tick the N1MM Logger+ broadcasts option on port `2333`.

That route doesn't involve Icom Web Control at all.

**Notes:**

- **HRD Logbook on another PC:** tick **Allow HRD Logbook on another PC**, and in Logbook use this PC's address instead of `localhost`. Leave it off otherwise.
- Other programs that speak HRD's protocol may connect too, with the same limits: frequency and mode only.
