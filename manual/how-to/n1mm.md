# Use N1MM Logger+

## N1MM Logger+: click a call, and N1MM has it

*New in v1.7.0-pre35, for testing. Off unless you turn it on.*

In a contest, N1MM users pick calls from the band map: a click puts the call in the call-frame above the callsign box, and a double-click puts it in the callsign box. Now a call you click in the **CW Reader** ([CW Reader](../reference/cw-reader.md)) goes to N1MM's band map too. N1MM takes no callsign from other programs, but it does take spots, the way it takes them from CW Skimmer. So Icom Web Control can run a small spot feed for N1MM:

1. In Icom Web Control, open **Settings**, then **N1MM Logger+**. Tick **Turn on the spot feed for N1MM** and click **Save Settings**. The port is **7373** unless you change it. It starts within a few seconds, with no restart.
2. In N1MM, open the **Telnet** window and go to its **Clusters** tab. Click **Edit Favorites** and add `127.0.0.1:7373`, the host and port separated by a colon, as you would add `127.0.0.1:7300` for CW Skimmer. Put your callsign in **Logon with**. Choose `127.0.0.1:7373` from the list and click **Connect**. The Telnet window shows *Hello* with your call, and then the spots.
3. In the **CW Reader**, click a callsign. It goes to N1MM as a spot on the radio's frequency and mode, and the reader's status line says **Sent AA9ZZZ to N1MM**. It's in N1MM's band map: **double-click** it there and N1MM puts the call in the callsign box.

If N1MM also knows the radio's frequency, the call goes straight into the call-frame just above the callsign box, and the **space bar** pulls it in, with no double-click.

The calls are only clickable while the spot feed is on, and nothing is ever sent without your click. N1MM's Telnet window connects to one cluster at a time, so with **Pass on the DX cluster's spots too** ticked, the spots from the DX cluster in Settings ([DX Cluster](../reference/dx-spots.md#dx-cluster)) come through the feed as well. Untick it if you don't use IWC's DX cluster. The feed only sends text to N1MM: it never touches the radio. **Allow N1MM on another PC** opens the spot feed to the network too: in N1MM use this PC's address instead of `127.0.0.1`.

If a spot shows in N1MM's Telnet window greyed out, N1MM's own filters stopped it: check the **Filters** and **Bands/Modes** tabs of the Telnet window (for example **Show only spots that are in call history**, or a mode or spot origin filter).
