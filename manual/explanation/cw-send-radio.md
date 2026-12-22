# What the radio does when IWC sends CW

## What the radio is actually doing

The IC-7300 has a CI-V command that keys text directly (`17`), up to 30 characters at a time. CW Send cuts your line into pieces of up to 30 characters at word boundaries and sends them one after another, each when the previous one has had time to finish.

Two things follow from that:

**There may be a short gap between pieces.** The radio does not report when a piece has finished, so the panel works it out from the standard Morse timing at the keyer speed — a dot is one unit, a dash three (or whatever the radio's dot/dash ratio is set to, read from the radio; if it can't be read the panel allows for the longest, 4.5), three between letters, seven between words, and a unit is 1200 ÷ wpm milliseconds — and sends the next piece a fraction of a second after that. A line of a sentence or two is at most two or three pieces, and the pause between them is small.

**The highlight follows the keying.** As a piece plays, the character being sent is lit in the log and the ones already gone turn white. It runs on the same textbook timing from the moment the command went, so it is a display of where the radio should be, not a measurement of where it is. The log scrolls itself so the character under the key stays in view.
