// scope-centre.js - where to centre a pane when the radio's scope is in Center
// mode, for the Radio page (radio-panel-icom.js) and the pop-out and RTTY
// panes (spectrum-feed-icom.js).
//
// An Icom doesn't centre its sweep on the dial: in SSB it is 1.5 kHz above it
// in USB and below in LSB (see CivScopeAssembler.cs). Centring the pane on the
// dial left 1.5 kHz at one edge flat and cut the same off the other, plain to
// see at 10 kHz (IC-7300MK2, 2026-12-25). So the pane is centred on the sweep.
//
// The sweep and the dial reach the page separately, so while tuning they
// disagree for a moment. The offset is only taken once both have held still,
// and until then the last one is kept, so the picture doesn't jump about.

export const SETTLE_MS = 500;

/**
 * One per VFO. Returns (dialHz, centreHz, spanHz, nowMs, hold) → the pane
 * centre's offset from the dial, in Hz. hold: the page's own tuning is in
 * flight, so the dial it knows may be old.
 */
export function scopeCentre() {
    let off = 0, seen = null;
    return (dialHz, centreHz, spanHz, nowMs, hold = false) => {
        const m = Math.round(centreHz - dialHz);
        const first = !seen;
        if (first || hold || seen.m !== m || seen.dial !== dialHz) seen = { m, dial: dialHz, at: nowMs };
        if (Math.abs(m) <= spanHz / 2 && !hold && (first || nowMs - seen.at >= SETTLE_MS)) off = m;
        return off;
    };
}
