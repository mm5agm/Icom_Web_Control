// controls-icom.js - what an Icom has for the Controls page (core/js/controls-page): its
// bands, modes and filter widths, and how its endpoints take them.

import { startControls } from '/js/controls-page/controls-page.js';
import { BAND_EDGES } from '/js/ui/band-plan.js';
import { MODES } from '/js/ui/spectrum-tune-icom.js';

const MODE_LABEL = { 'CW-U': 'CW', 'CW-L': 'CW-R', 'RTTY-L': 'RTTY', 'RTTY-U': 'RTTY-R', 'DATA-L': 'LSB-D', 'DATA-U': 'USB-D', 'DATA-FM': 'FM-D' };
const widthLabel = hz => hz < 1000 ? hz + ' Hz' : (hz % 1000 ? hz / 1000 : (hz / 1000).toFixed(1)) + ' kHz';

/** cfg: { conn, model, minHz, maxHz, bandPlan, bands, extraModes } */
export function startIcomControls(root, cfg) {
    const modes = [...MODES, ...(cfg.extraModes ?? []).filter(m => !MODES.includes(m))];
    // 4 m only where the region has it.
    const edges = BAND_EDGES[cfg.bandPlan] || BAND_EDGES.Region1;
    const bands = cfg.bands.filter(b => b !== '4m' || edges.some(e => e.name === '4m'));
    startControls(root, {
        conn: cfg.conn,
        title: cfg.model,
        names: { A: 'A', B: 'B' },
        canSelect: true,
        minHz: cfg.minHz,
        maxHz: cfg.maxHz,
        bands: bands.map(b => ({ id: b, label: b })),
        modes: modes.map(m => ({ id: m, label: MODE_LABEL[m] ?? m })),
        modeBody: id => ({ mode: id }),
        hasLevels: true,
        // One volume, RF gain and squelch for the radio, whichever VFO is in use.
        oneSetOfLevels: true,
        // IWC's sound capture arrives 50 ms at a time, as on the Remote Audio page.
        jitter: { maxFrames: 16, prefillFrames: 8 },
        squelchMax: 255,
        nr: { label: 'NR', levelLabel: 'NR level', min: 0, max: 255, step: 5, fmt: v => Math.round(v / 255 * 100) + '%' },
        widths: mode => window.IfWidth.widthsForMode(mode)?.map(hz => ({ value: hz, label: widthLabel(hz) })) ?? null,
        widthIndex: (list, hz) => list.findIndex(o => o.value === Number(hz)),
        widthWrite: (rx, hz) => ({ url: `/api/radio/ifwidth/${rx}`, body: { hz } }),
    });
}
