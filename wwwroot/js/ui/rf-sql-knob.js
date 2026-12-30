// rf-sql-knob.js - the Radio page's RF·SQL ring, which works as the radio's
// own knob does when it is set to RF+SQL: the lower half is the RF gain, and
// turning up past full RF gain raises the squelch (Toine, IWC D#318).
//
// There is a stop where the two meet. A spin that reaches it waits there until
// the knob has rested for REST_MS, so turning the RF gain right up doesn't
// run on into the squelch and mute the receiver.

export const REST_MS = 400;
const STEP = 5, MAX = 255;
const step = (x, dir) => Math.max(0, Math.min(MAX, Math.round((x + dir * STEP) / STEP) * STEP));

/**
 * One notch. rf and sql are 0-255; sql null is not known yet, so the ring is
 * RF gain only. Returns { knob: 'rf'|'sql', to }, or null for no change.
 */
export function rfSqlStep(rf, sql, dir, rested) {
    if (rf == null) return null;
    const to = (knob, now) => { const v = step(now, dir); return v === now ? null : { knob, to: v }; };
    if (sql > 0) return to('sql', sql);
    if (rf >= MAX && !rested) return null;
    if (rf >= MAX && dir > 0) return sql == null ? null : to('sql', sql);
    return to('rf', rf);
}

/**
 * The same control as one slider (Radio-S), -255 to 255: RF gain left of the
 * centre, squelch right of it, 0 for full RF gain and no squelch.
 */
export const rfSqlPosition = (rf, sql) => (rf == null ? null : sql > 0 ? Math.min(MAX, sql) : Math.min(MAX, rf) - MAX);

/**
 * What to send when that slider moves to `to`: { rf?, sql? }, only what
 * changes. An unknown squelch is left alone. Going up into the squelch from
 * the RF gain half opens the RF gain fully first; moving within the squelch
 * half leaves the RF gain as it is.
 */
export function rfSqlTo(to, rf, sql) {
    const out = {};
    const wantRf = to <= 0 ? MAX + to : sql > 0 ? rf : MAX;
    if (wantRf !== rf) out.rf = wantRf;
    if (sql != null && Math.max(0, to) !== sql) out.sql = Math.max(0, to);
    return out;
}

/** Where the ring points, 0-1: RF gain to the middle, squelch above it. */
export function rfSqlFraction(rf, sql) {
    if (rf == null) return null;
    return sql > 0 ? 0.5 + Math.min(1, sql / MAX) / 2 : Math.max(0, Math.min(1, rf / MAX)) / 2;
}
