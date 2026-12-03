// Radio Web Control - PC voice keyer, the page's words and numbers.
// Pure functions, no DOM: tested in tests/js/pc-voice-keyer-data.test.mjs.

/** The status line: where it will transmit, what it's doing, or why it can't. */
export function statusWords(s) {
    if (!s) return 'Can’t reach the app';
    if (s.recording) return 'Recording · speak into the PC mic · press STOP to keep it (does not transmit)';
    if (s.playing) return `Transmitting a message · VFO ${s.vfo} · ${s.mode}`;
    if (s.transmitting) return `Transmitting · VFO ${s.vfo} · ${s.mode}`;
    if (!s.ready) return s.reason || 'Not ready';
    return `Ready · VFO ${s.vfo} · ${s.mode}`;
}

/** "4.2 s" */
export function secondsText(sec) {
    const v = Number(sec);
    return Number.isFinite(v) ? `${v.toFixed(1)} s` : '';
}

/**
 * A note on how the message was recorded. The app levels every message to
 * the same peak, but only by up to 20 dB, so a very quiet one stays quiet,
 * and one that clipped keeps its distortion.
 */
export function levelNote(peakDb) {
    const v = peakDb === null || peakDb === undefined || peakDb === '' ? NaN : Number(peakDb);
    if (!Number.isFinite(v)) return { text: '', warn: false };
    if (v >= -0.3) return { text: 'clipped when recorded: record it again a little further from the mic', warn: true };
    if (v < -23) return { text: 'very quiet when recorded: record it again closer to the mic', warn: true };
    return { text: 'level OK', warn: false };
}

/** Live mic level, 0-1, to a bar: width in %, and whether it's near clipping. */
export function meter(level) {
    const v = Math.max(0, Math.min(1, Number(level) || 0));
    // dB scale from -50 dBFS to 0, so speech sits mid-bar rather than at the left.
    const db = v > 0 ? 20 * Math.log10(v) : -120;
    const pct = Math.round(Math.max(0, Math.min(100, (db + 50) * 2)));
    return { pct, hot: db > -1, quiet: db < -35 };
}

/** "12 s of 60" while recording. */
export function recordClock(sofar, max) {
    const a = Math.max(0, Math.floor(Number(sofar) || 0));
    return `${a} s of ${Math.round(Number(max) || 60)}`;
}
