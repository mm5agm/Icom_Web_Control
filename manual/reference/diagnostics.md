# Diagnostics

Access the Diagnostics page from the navigation bar. It is primarily used when something is not working as expected.

**Start fresh test log / Download test log** — if I have asked you for a log, click **Start fresh test log**, do the test on the radio, then click **Download test log**. You get just the part of the log written since you clicked Start — not the whole day — as a file you can drag straight into the GitHub issue or discussion. **Download the full log**, underneath, gives you everything.

**Band scope delivery** — the panel at the top of the page, always visible. It shows how many spectrum sweeps per second are actually reaching IWC from the radio, measured over the last three seconds, along with the number of sweeps assembled and discarded since the app started.

If the radio has *refused* to send scope data, the panel reads **Blocked** instead of a rate and prints the reason in place of the counters — which in that state are all zero and tell you nothing. On the original IC-7300 that reason is nearly always the baud rate; see [I have the original IC-7300, not the MkII — what do I need to set differently?](radios.md#i-have-the-original-ic-7300-not-the-mkii--what-do-i-need-to-set-differently).

About **4 sweeps per second is normal over USB**, and there is nothing to fix if that is what you see. The radio does not send a sweep as one block — it splits it into 11 CI-V segments and paces them roughly 21 ms apart, which occupies about 89% of the time between sweeps. The CI-V baud-rate setting makes no difference to this; 19200 and 115200 measure the same.

**Over the network it is much faster:** about 30 sweeps a second on an IC-7300 MkII with the scope speed on FAST, 10 on MID and 4 on SLOW. See [Connect to the radio by network](../how-to/network-connection.md).

That figure is the answer to a question operators ask often: **why the radio's own waterfall shows CW when IWC's does not.** The radio draws its scope internally with no cable in the way. IWC gets about four frames a second, and a dot at 20 WPM lasts around 60 ms, so it can fall between sweeps entirely. It is a sampling limit, not smoothing.

Over USB, a rate well below 4/sec, or a discard count climbing steadily, is worth reporting — that is bus contention rather than the normal pacing.

**PC and IWC load** — the panel under Band scope delivery, always visible. **PC** is how busy the whole computer is, and **IWC** is IWC's own share. **Wait** is how long IWC's work waits for its turn to run: a few milliseconds is normal. Over 2 seconds means IWC isn't getting time to run, and pages freeze, even though the radio and the cable are fine. Underneath is a list of every freeze, busy spell (the PC over 90% for 10 seconds) and sleep since IWC started, with the time of each, and every time IWC's radio poll got stuck. **If IWC froze or went slow, click Copy to clipboard and paste it into the GitHub issue or discussion.** The same lines are in the log. ([Discussion #51](https://github.com/mm5agm/Icom_Web_Control/discussions/51))

**COM Ports button** — Opens a list of all serial ports currently detected on your PC. Use this if you are unsure which port the radio is connected to. If IWC is set to use the network, it says so here, and how good the link is.

**CAT Status JSON button** — Opens a live JSON view of every radio parameter the app knows about. Useful when reporting a bug.

**Live Meter Readings table** — Shows the most recent raw value (0–255) received from the radio for each meter, alongside the CAT command used to request it and the time it was last updated. Rows flash yellow when a new value arrives. High SWR raw values are highlighted in orange.

**SignalR Event Log** — A scrolling log of every radio state update received over the websocket connection, with millisecond timestamps. Use the filter dropdown to narrow the log to a single property (e.g., SWR, Power, S-Meter). The **Pause** button freezes the log so you can read it; **Clear** empties it; **Save…** downloads the current log as a text file.

**About-page Diagnostics block** — the **About** page in the navigation bar has a separate Diagnostics block with a one-click **Copy diagnostics** button. The block lists IWC version, radio model, COM port, browser, .NET runtime, operating system, plus the **CPU model + logical core count** and **total physical memory** of the host PC. Paste the block when reporting a bug so it's clear whether you're running on hardware that can comfortably drive radio polling + the CI-V scope + spectrum render, or whether resource pressure might be a factor.
