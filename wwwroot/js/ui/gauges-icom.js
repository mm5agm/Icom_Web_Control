// gauges-icom.js - the meters an Icom has for the Gauges page (core/js/gauges-page),
// and how they read: the same calibration and scales as the Radio page.

import { calibrateNumeric, calibrateSMeterForGauge, loadFromBackend } from '/js/calibration/calibration-engine.js';
import { startGauges } from '/js/gauges-page/gauges-page.js';
import { sMeterText, txMeterFraction } from '/js/radio-panel/panel-math.js';

const MODE_LABEL = { 'CW-U': 'CW', 'CW-L': 'CW-R', 'RTTY-L': 'RTTY', 'RTTY-U': 'RTTY-R', 'DATA-L': 'LSB-D', 'DATA-U': 'USB-D', 'DATA-FM': 'FM-D' };

// Mic gain and the speech compressor act on speech only.
const VOICE = ['LSB', 'USB', 'AM', 'FM'], SSB = ['LSB', 'USB'];

/** cfg: { conn, model, txRanges: [{ LoHz, HiHz, MaxWatts }] } */
export function startIcomGauges(root, cfg) {
    // The radio reports power as a percent of the most it gives on the band.
    const fullPower = hz => cfg.txRanges.find(t => hz >= t.LoHz && hz <= t.HiHz)?.MaxWatts ?? 100;
    const along = v => (v - 10) / 6;
    const gauges = [
        {
            id: 's', name: 'S-meter', prop: 'SMeterA', peak: true,
            labels: ['S0', 'S1', 'S3', 'S5', 'S7', 'S9', '+20', '+40', '+60'], zones: [[0, 'g'], [0.625, 'r']],
            read: raw => ({ f: calibrateSMeterForGauge(raw) / 255, text: sMeterText(calibrateNumeric('SMETER', raw)) }),
        },
        {
            id: 'po', name: 'Power', prop: 'PowerMeter', tx: true, average: 4, rest: '0 W',
            note: ({ set }) => (set.Power > 0 ? `Set ${set.Power} W` : ''),
            labels: ({ hz }) => [0, 1, 2, 3, 4].map(i => i * fullPower(hz) / 4), zones: [[0, 'g'], [0.9, 'y']],
            read: (raw, { hz }) => {
                const part = Math.min(100, calibrateNumeric('PWR', raw)) / 100, w = part * fullPower(hz);
                return { f: part, text: (fullPower(hz) < 100 ? w.toFixed(1) : Math.round(w)) + ' W', value: part };
            },
        },
        {
            // With almost no power the reading means nothing: hold the last.
            id: 'swr', name: 'SWR', prop: 'SWRMeter', tx: true, average: 3, needs: { id: 'po', min: 0.01 },
            labels: ['1', '1.5', '2', '3', '∞'], zones: [[0, 'g'], [0.25, 'y'], [0.5, 'r']],
            read: raw => { const x = Math.max(1, calibrateNumeric('SWR', raw)); return { f: txMeterFraction('SWR', x), text: x.toFixed(1) }; },
        },
        {
            id: 'alc', name: 'ALC', prop: 'ALCMeter', tx: true, rest: '0 %',
            note: ({ set, mode }) => (VOICE.includes(mode) && set.MicGain != null ? `MIC ${set.MicGain}` : ''),
            labels: [0, 20, 40, 60, 80, 100], zones: [[0, 'g'], [0.8, 'y'], [0.95, 'r']],
            read: raw => { const p = Math.max(0, Math.min(100, calibrateNumeric('ALC', raw))); return { f: p / 100, text: Math.round(p) + ' %' }; },
        },
        {
            // Raw 0 is no reading, and one off the 10-16 V dial is a bad read.
            id: 'vdd', name: 'Voltage', prop: 'VDDMeter',
            labels: [10, 11, 12, 13, 14, 15, 16], zones: [[0, 'y'], [along(12.5), 'g'], [along(15), 'r']],
            read: raw => { const v = calibrateNumeric('VPA', raw); return raw > 0 && v >= 10 && v <= 16 ? { f: along(v), text: v.toFixed(1) + ' V' } : null; },
        },
        {
            id: 'id', name: 'Current', prop: 'IDDMeter',
            labels: [0, 5, 10, 15, 20, 25], zones: [[0, 'g'], [0.4, 'y'], [0.8, 'r']],
            read: raw => { const a = Math.max(0, calibrateNumeric('IDD', raw)); return { f: a / 25, text: a.toFixed(1) + ' A' }; },
        },
        {
            id: 'comp', name: 'Compression', prop: 'CompressionMeter', tx: true, rest: '0 dB',
            note: ({ set, mode }) => (!SSB.includes(mode) || set.ProcEnabled == null ? '' : set.ProcEnabled ? `COMP ${set.ProcLevel}` : 'COMP off'),
            labels: [0, 5, 10, 15, 20], zones: [[0, 'g'], [0.5, 'y']],
            read: raw => { const db = Math.max(0, Math.min(20, calibrateNumeric('Compression', raw))); return { f: db / 20, text: Math.round(db) + ' dB' }; },
        },
    ];
    loadFromBackend({ 'S-Meter': ['SMETER', 'SMETER_LABELS'] });
    startGauges(root, {
        conn: cfg.conn,
        keep: 'iwc.gauges',
        title: cfg.model,
        names: { A: 'A', B: 'B' },
        modeLabel: m => MODE_LABEL[m] ?? m,
        settings: ['Power', 'MicGain', 'ProcEnabled', 'ProcLevel'],
        gauges,
    });
}
