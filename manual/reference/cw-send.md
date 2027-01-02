# CW Send

The **CW Send** button on the main control panel opens the other half of the CW Reader: a box you type into, and the radio keys what you typed. Read in one panel, answer in the other. It needs nothing beyond the CI-V connection — no key, no keyer interface, no extra audio.

> **Note:** like the CW Keyer panel, this has not been used on air by a CW operator. A typed line has been sent twice into a dummy load on an IC-7300 MkII, over the network; both times it was sent to the end and the radio went back to receive promptly. What is said below about break-in and about the gap between pieces is what the CI-V reference and the memory keyer's behaviour lead me to expect. Feedback from CW operators is especially welcome.

![The CW Send panel: Stop, Clear log and close across the top; the log showing one line tagged sent and a second line part-way through with the character under the key highlighted; the type-here box and Clear button below; the Speed slider at 23 wpm; and the status line reading Sending](../pictures/CW-Send.png)

If you have never sent CW, start at [Practising without transmitting](#practising-without-transmitting) and [What to actually send](#what-to-actually-send). You can get everything wrong there with the radio on your bench and nobody else hearing a thing.

## Sending a line

Type into the box and press **Enter**. Nothing leaves the radio until you press Enter, so you can type ahead, correct yourself, and paste. Each line you send appears in the log above the box with the time, and a tag on the right that follows it through: **queued**, **sending part 2 of 3**, then **sent** — or **sidetone only** if break-in was off (see below).

You can press Enter again while a line is still going out; the next line is queued and starts as soon as the first finishes, and the status line says how many are waiting.

**The transmit VFO must be in CW** (CW-U or CW-L). The IC-7300's CI-V reference describes the radio sending the text as CW in CW mode, and says nothing about what it does in any other mode, so CW Send checks first rather than leave you looking at a line marked sent when nothing went out. If the transmit VFO is in USB, say, a banner says *"VFO A is in USB, so the radio won't send CW"* and the line is not sent; it stays in the box, ready to send once you have changed mode. The **Switch VFO A to CW** button beside the banner puts that VFO into CW-U. The mode is changed only when you press it, never behind your back.

The keyer takes **A–Z, 0–9, space, and `/ ? . - , : ' ( ) = + " @ ^`**. Anything else is dropped before sending, and lower case is sent as upper. `^` is the IC-7300's prosign join: `^AR` keys AR as one character, `^SK` likewise. A line with nothing sendable in it is refused with a message rather than silently keying nothing. The **Speed** slider sets the radio's keyer speed (6–48 wpm) and is the same setting as the one on the CW Keyer panel — move either and the other follows. The **Ratio** slider beside it is the radio's dot/dash ratio, the same setting as **Ratio** on the CW Keyer panel; the panel uses it to time each piece, so a long ratio no longer makes the next piece start too soon. It is hidden on a radio IWC can't read it from.

**Break-in decides whether it goes out**, exactly as it does for M1–M5 ([CW Keyer Panel](receive-transmit.md#cw-keyer-panel)). With Break-in **Semi** or **Full** the line is transmitted. With Break-in **Off** the radio plays it to the sidetone and no RF leaves the set — a yellow banner across the top of the panel says so while that is the case, and each line is tagged **sidetone only** rather than **sent**.

Set it with the **Break-in** list in the panel. It is the radio's own setting, the same one as on the CW Keyer panel, and changing it sends nothing. *New in v1.7.2-pre22.*

## M1 to M5

The five keys under the typing box are your saved messages, the same five as on the CW Keyer panel. A press sends the message exactly as if you had typed it and pressed Enter, so the mode check, the log, the queue and **Stop** all work the same. Each key shows the start of its text; hold the mouse over it to see all of it. `{CALL}` in a message is replaced by the callsign on the **Settings** page. A key is grey when its message is empty, or when it needs a callsign and none is set. *New in v1.7.2-pre38.*

With [All stations](cw-reader.md#all-stations) this is enough for a whole contact: click a station, press a key or type, and read the answer beside it. [Work CW from start to finish](../how-to/working-cw.md) goes through one.

## Practising without transmitting

That last paragraph is the beginner's whole first evening, so it deserves saying plainly:

**Set Break-in to Off, turn the radio's MONI level up, and everything you type is keyed to your own ears and nowhere else.** The yellow banner on the panel tells you that is the state you are in, and every line in the log is tagged **sidetone only** rather than **sent**, so there is no way to be transmitting and think you are not.

That is worth an hour before you call anybody:

- Type a call — `CQ CQ DE MM5AGM MM5AGM K` — and listen to what it sounds like at 15 wpm, then at 22, then at 30. Pick the speed you can actually copy back at, not the one that sounds impressive; whoever answers will reply at roughly the speed you called at.
- Send your own callsign a dozen times until you know its rhythm. You will be hearing it in noise soon enough, and the one thing you must never miss is your own call.
- Leave **CW Read** ([CW Reader](cw-reader.md)) running alongside with its Tune display on, and you have a closed loop: type it, hear it, watch it decode.

When you are ready to be heard, set Break-in to **Semi** and the banner disappears. Nothing else changes.

Since this panel has never been used on air (see the note above), that first session with break-in off is also the safest way to find out whether it behaves for you as described — and I would be glad to hear either way.

## What to actually send

A CW contact is shorter and more formulaic than it looks from outside. Most of what goes past on a busy band is these two exchanges, and nothing else.

**Answering someone calling CQ.** Say you hear `CQ CQ DE AA9ZZZ AA9ZZZ K`:

| You type | What it means |
|---|---|
| `AA9ZZZ DE MM5AGM MM5AGM K` | Calling them, twice, so they can catch it through a fade. |
| `AA9ZZZ DE MM5AGM GM TNX FER CALL UR RST 599 599 NAME COLIN COLIN QTH SCOTLAND SCOTLAND HW? AA9ZZZ DE MM5AGM K` | The exchange: report, name, location. Important things go twice. `HW?` asks how you are copying. |
| `AA9ZZZ DE MM5AGM TNX FER QSO 73 ES GL AA9ZZZ DE MM5AGM SK` | The close. `ES` is "and", `GL` good luck, `SK` end of contact. You can key `SK` as a true prosign by typing `^SK`. |

**Calling CQ yourself:** `CQ CQ CQ DE MM5AGM MM5AGM MM5AGM K`, then listen. Someone answering sends their call; reply as in the second row above with their call in place of yours.

Substitute your own callsign, name and QTH throughout. Three points of etiquette that matter more than the exact words:

- **Send at a speed you can receive at.** The reply comes back at about the speed you called.
- **If they send `PSE QRS`, slow down.** `QRQ` means speed up. Both are polite requests, not complaints.
- **`?` on its own means "say again".** It is normal and nobody minds sending it or receiving it.

Anything you send more than occasionally belongs in a memory instead of your fingers — but note the IC-7300's keyer memories hold only **24 characters** each ([CW Memory Messages (M1–M5)](settings.md#cw-memory-messages-m1m5)), so `CQ CQ DE {CALL}` fits and a full exchange does not. Long lines belong here in CW Send, which has no such limit.

## Stopping

**Stop** (or **Escape** with the cursor in the box) stops the radio at once — the IC-7300 has a real stop command (`17 FF`), unlike a Yaesu — and drops everything that has not started. Queued lines are tagged **not sent**; a line part way through is tagged **stopped in part 2 of 3**, and the characters that were never keyed stay struck through.

For a beginner that is worth knowing as reassurance: a line sent by mistake, or a callsign you typed wrong and spotted half way through, can be abandoned there and then. Nothing commits you to the rest of it.

**Escape** with nothing sending simply empties the box (as does the **Clear** button beside it) — handy after a paste that was never meant for the keyer. **Clear log** empties the sent-lines log.

## The panel

The panel is non-modal: it can stay open while you work the rest of the page, and the CW Reader can be open beside it. That pairing is the normal way to use it — read in one, answer in the other, with nothing to switch between. Drag the title bar to move it; drag the bottom-right corner to resize it, and the log grows to fill whatever height you give it. Both are remembered between sessions. Close it with **×**; a line already going out finishes on its own.

**In a window of its own.** The **↗** button in the title bar opens CW Send in a separate window, which can go beside a popped-out CW Reader on a second monitor ([Pop-out windows](main-panel.md#pop-out-windows)). The lines waiting to go out belong to the page you typed them in, so **↗** waits while a line from the main page is still being sent, and in the window **Reattach** waits while one is going out from there - press **Stop** if you don't want to wait. Closing the window mid-line asks first.

Opening the panel reads the keyer speed and break-in setting from the radio, so a change made on the front panel since the page loaded is not sent at the wrong speed.

## Troubleshooting

| Symptom | What to try |
|---|---|
| Lines are tagged **sidetone only** and nothing is transmitted | Break-in is **Off**. Set **Break-in** to **Semi** or **Full** in the panel. The yellow banner on the panel says the same. If you meant to practise, that is the setting you want ([Practising without transmitting](#practising-without-transmitting)). |
| I can't hear the sending | With break-in off the radio plays to the sidetone, so turn the radio's **MONI** level up. |
| The gap between pieces is long, or the next piece starts before the last has finished | The wait between pieces is worked out from the keyer speed, so a slider that disagrees with the radio gets it wrong. The dot/dash **Ratio** counts too: a long ratio makes every dash longer. Close and reopen the panel to re-read speed and ratio from the radio, or nudge the **Speed** or **Ratio** slider and it is written to the radio. |
| Nothing is sent, and a banner says *"VFO A is in USB, so the radio won't send CW"* (or another mode) | Press **Switch VFO A to CW** on the banner, or change the mode yourself, and press Enter again - the line is still in the box. |
| A line is tagged **failed** | The radio did not take the command — the status line has the reason. Check the connection on the Diagnostics page; a line that failed part way through is abandoned rather than sent with a hole in it. |
| Characters missing from what was sent | Only the characters listed in [Sending a line](#sending-a-line) are keyed. The rest are dropped before the line is sent. |
| Nobody comes back to my CQ | Check you are actually transmitting — the banner and the **sent** tag both tell you. Then check the radio: power, antenna, and whether the ATU has tuned on that band. |
