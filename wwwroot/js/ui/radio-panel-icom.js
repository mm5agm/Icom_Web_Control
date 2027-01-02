// radio-panel-icom.js - IWC's adapter for the shared radio panel
// (core/js/radio-panel/radio-panel.js, served at /js/radio-panel/).
//
// The panel is radio-agnostic; everything Icom lives here: which hub
// properties drive which setters, the IC-7300's filter widths, its meter
// scales and its own band scope. YWC's adapter (radio-panel-yaesu.js) is the
// same shape, so a change to one is usually owed to the other.
//
// The IC-7300 has one receiver and two VFOs. Every receiver write goes to the
// active VFO whatever the URL says (the server routes it), so the one key
// group follows the selected VFO, and only the selected VFO box's chips take
// settings. Click a VFO to select it.
//
// The scope is the radio's own (CI-V 27), RF-ordered and centred on the
// operating VFO. Without pseudo-dual it is always sent as 'A', so it is drawn
// in the selected VFO's pane; with pseudo-dual the server tags each pane.
//
// TUNE is the one key here that transmits: it takes two presses, as YWC's
// Radio view does, and a press while tuning stops it (Paul VK2AHB asked for
// it on D#51, 2026-12-06). It is left off on a model under test. ATU only
// puts the tuner in line or through. No VOX key: Classic has it. No WSJT-X / JTAlert / Log4OM launcher links:
// Colin's call on 2026-10-13, Classic keeps them. The logger buttons are the
// exception (Rick W2JAZ asked in YWC, Colin agreed 2026-12-10); each is hidden
// until ticked Show. Screen-reader speech and
// labels come from core's radio-panel.js and sr-announce.js (Colin, 2026-11-22).

import { mountRadioPanel } from '/js/radio-panel/radio-panel.js';
import { addRefineTo } from '/js/radio-panel/spectrum-refine.js';
import { addScopeSpeedTo } from './scope-speed.js';
import { scanKeyDefs, scanKeys } from '/js/radio-panel/scan-keys.js';
import { scanPlace, goToPlace, stepPlace, samePlace } from '/js/ui/list-scan.js';
import { scopeCentre } from '/js/ui/scope-centre.js';
import { rfSqlStep, rfSqlFraction, REST_MS } from '/js/ui/rf-sql-knob.js';
import { alignBins, txMeterFraction, rangeLegends, pbtShiftHz } from '/js/radio-panel/panel-math.js';
import { BAND_PLANS, BAND_EDGES, nearestBandForHz, loadBandPlanFromServer, getSegments, segmentForHz } from '/js/ui/band-plan.js';
import { calibrateNumeric, loadFromBackend } from '/js/calibration/calibration-engine.js';
import { SMeterHistoryPanel } from '/js/guages/smeter-history-panel.js';
import { ICOM_WINDOWS, startIcomWindows } from '/js/ui/radio-panel-icom-windows.js';
import { PopoutHost } from '/js/popout/popout.js';
import { reportSpectrumPanes } from '/js/ui/spectrum-panes-report.js';
import { MODES, spectrumTarget as clickTarget } from '/js/ui/spectrum-tune-icom.js';
import { SpectrumSpotList } from '/js/dx/rbn-spots.js';
import { CHANNELS_PER_BANK, bankOf, channelsAt, nextChannel } from '/js/ui/channel-step.js';

const BANDS = ['160m', '80m', '60m', '40m', '30m', '20m', '17m', '15m', '12m', '10m', '6m', '4m'];
// The IC-7300's modes as IWC shows them (CW-L is CW-R, RTTY-U is RTTY-R,
// DATA-U / DATA-L / DATA-FM are USB-D / LSB-D / FM-D). The mode endpoint takes these names.
const MODE_LABEL = { 'CW-U': 'CW', 'CW-L': 'CW-R', 'RTTY-L': 'RTTY', 'RTTY-U': 'RTTY-R', 'DATA-L': 'LSB-D', 'DATA-U': 'USB-D', 'DATA-FM': 'FM-D' };
const AGC = { '1': 'FAST', '2': 'MID', '3': 'SLOW' };
const AGC_NEXT = { '1': '2', '2': '3', '3': '1' };
const PREAMP = { '0': 'OFF', '1': 'P.AMP1', '2': 'P.AMP2' };
const PREAMP_NEXT = { '0': '1', '1': '2', '2': '0' };
const APF = ['OFF', 'WIDE', 'MID', 'NAR'];
const NOTCH_WIDTH = ['WIDE', 'MID', 'NAR'];
// How to work a concentric knob, appended to each knob's tooltip.
const U = ' - mouse wheel or drag: on the middle for the inner knob, on the ring for the outer';
const POWER_TITLE = 'Switch the radio on, or press twice to switch it off';
const STEPS_HZ = [10, 50, 100, 500, 1000, 5000, 10000];
const STEP_KEY = 'iwc.radioPanel.stepHz';
// The scope's spans, full width; the radio takes the ± half-width.
const SPANS_HZ = [5e3, 10e3, 20e3, 50e3, 100e3, 200e3, 500e3, 1e6];
const SPOT_MAX_AGE_MS = 30 * 60 * 1000;
// Spots kept for the spectrum, newest first, all bands: 40 lost a spot on the
// band in view within minutes on a busy cluster (Rick W2JAZ, 2026-12-11).
// Classic keeps 500 too.
const SPOTS_KEPT = 500;
const WSJTX_POLL_MS = 3000;
// Opening the CW or RTTY window puts the radio in that mode, as on YWC.
const WINDOW_MODE = { cw: { mode: 'CW-U', is: /^CW/ }, rtty: { mode: 'RTTY-L', is: /^RTTY/ } };

const on = v => v === true || v === 'true' || v === 1 || (typeof v === 'string' && v !== '' && v !== '0' && v !== '00' && v !== 'false');
const num = v => { const n = Number(v); return Number.isFinite(n) ? n : 0; };
const stepText = hz => (hz >= 1000 ? hz / 1000 + ' kHz' : hz + ' Hz');
const pct = x => (x == null ? '--' : Math.round(x / 2.55) + '%');

function post(url, body) {
    const init = { method: 'POST' };
    if (body !== undefined) { init.headers = { 'Content-Type': 'application/json' }; init.body = JSON.stringify(body); }
    return fetch(url, init)
        .then(res => { if (!res.ok) console.warn('radio panel:', url, res.status); return res; })
        .catch(e => console.warn('radio panel:', url, e));
}

// The IC-7300's filter widths per mode, from ic7300-if-width.js (loaded by
// the page before this module), so there is one table.
const widthsForMode = mode => window.IfWidth?.widthsForMode?.(mode) ?? null;
const VOICE_TITLE = 'Voice control: hold while you speak a command, release when you have finished. Right-click for the list of commands and Voice Setup';
// Cross-band watch only: same-band watch reads the one sweep and never retunes.
const XWATCH_TITLE = 'Cross-band watch: a press lists Off and how often to peek. On, the watch VFO on another band is refreshed by briefly retuning the receiver, which dips your audio. Switch it off for a QSO';
const XWATCH_SECONDS = [5, 10, 15, 20, 30, 45, 60];
const XWATCH_OFF_TEXT = 'Cross-band watch is off: X-WATCH switches it on';
const MODIN_TITLE = 'MOD input: where transmit audio comes from (MIC, USB, ACC...). A press lists DATA OFF MOD, used in the voice modes, and DATA MOD, used in USB-D, LSB-D and FM-D. Choosing one does not transmit';
const widthLabel = hz => (hz < 1000 ? hz + ' Hz' : (hz / 1000).toFixed(hz % 1000 ? (hz % 100 ? 2 : 1) : 1) + ' kHz');

/**
 * @param {HTMLElement} root
 * @param {object} cfg  { conn, model, maxPowerW, maxHz, bandPlan, pseudoDual, autoModeChangeOnTune, voice, hasModInput, views, menu }
 */
export function startIcomRadioPanel(root, cfg) {
    const model = cfg.model;
    const maxPowerW = num(cfg.maxPowerW) || 100;
    const txRanges = cfg.txRanges ?? [];
    const attDb = num(cfg.attDb) || 20;
    // The most power on the band the selected VFO is on.
    function wattsHere() {
        const hz = r.freq[r.sel];
        return txRanges.find(t => hz >= t.LoHz && hz <= t.HiHz)?.MaxWatts ?? maxPowerW;
    }
    // Some bands on some radios have one preamp rather than two.
    function onePreampHere() {
        return num(cfg.onePreampFromHz) > 0 && r.freq[r.sel] >= num(cfg.onePreampFromHz);
    }
    const maxHz = num(cfg.maxHz) || 74_800_000;
    const pseudoDual = !!cfg.pseudoDual;
    // band-plan.js reads this to decide whether a spectrum click may change mode.
    if (cfg.autoModeChangeOnTune === false) globalThis.iwcAutoModeChangeOnTune = false;
    // ...and this for the region: Region 2 keeps the US CW-only slices in CW.
    if (cfg.bandPlan) globalThis.bandPlan = cfg.bandPlan;
    const edges = () => BAND_EDGES[cfg.bandPlan] || BAND_EDGES.Region1;
    // 4 m only where the region has it.
    const bands = (cfg.bands ?? BANDS).filter(b => b !== '4m' || edges().some(e => e.name === '4m'));
    const modes = [...MODES, ...(cfg.extraModes ?? [])];

    // The Radio-S view: a slider for each half of the two-part knobs, with the
    // knobs' own ids, steps and limits (knobTurn).
    const pcText = x => pct(x), offText = x => (x > 128 ? '+' : '') + (x - 128);
    const sliders = !cfg.sliders ? null : {
        rx: [
            { id: 'afrf:inner', label: 'AF GAIN', third: true, min: 0, max: 255, step: 5, fmt: pcText, title: 'AF gain (volume)' },
            { id: 'rf', label: 'RF GAIN', third: true, min: 0, max: 255, step: 5, fmt: pcText, title: 'RF gain' },
            { id: 'sql', label: 'SQUELCH', third: true, min: 0, max: 255, step: 5, fmt: pcText, title: 'Squelch: 0 is open. Any higher silences the receiver until a signal is strong enough' },
            { id: 'pbt:inner', label: 'PBT INNER', min: 0, max: 255, step: 1, mid: 128, fmt: offText, title: 'Twin PBT, inner filter. The centre is no shift' },
            { id: 'pbt:outer', label: 'PBT OUTER', min: 0, max: 255, step: 1, mid: 128, fmt: offText, title: 'Twin PBT, outer filter. The centre is no shift' },
            { id: 'notchnr:inner', label: 'NOTCH', min: 0, max: 255, step: 1, mid: 128, fmt: offText, title: 'Manual notch position; the MN key switches the notch on' },
            { id: 'notchnr:outer', label: 'NR LEVEL', min: 0, max: 255, step: 5, fmt: pcText, title: 'Noise reduction level; the NR key switches it on' },
        ],
        shared: [
            { id: 'micproc:inner', label: 'MIC GAIN', min: 0, max: 100, step: 1, fmt: String, title: 'Microphone gain' },
            { id: 'micproc:outer', label: 'COMP LEVEL', min: 0, max: 100, step: 10, fmt: String, title: 'Speech compressor level' },
            { id: 'powermon:inner', label: 'RF POWER', min: 5, max: maxPowerW, step: 1, fmt: x => x + ' W', title: 'Transmit power. Setting it does not transmit' },
            { id: 'powermon:outer', label: 'MONITOR', min: 0, max: 100, step: 1, fmt: String, title: 'Monitor level: how loud you hear your own transmit audio' },
            { id: 'speedpitch:inner', label: 'CW SPEED', min: 6, max: 48, step: 1, fmt: x => x + ' wpm', title: 'CW keyer speed' },
            { id: 'speedpitch:outer', label: 'CW PITCH', min: 300, max: 900, step: 5, fmt: x => x + ' Hz', title: 'CW pitch' },
        ],
        // The track is the 1 kHz either side that is used; the keys go on to the radio's limit.
        clar: { id: 'clar', label: 'CLARIFIER', min: -1000, max: 1000, step: 10, mid: 0, lo: -9990, hi: 9990, fmt: x => (x >= 0 ? '+' : '') + x + ' Hz', title: 'RIT / ΔTX offset. − and + and the wheel go on past 1 kHz' },
    };

    let win = null;             // the windows; those restored from last time report during mount
    const windowShown = {};     // group -> panels of it shown on the board
    const panel = mountRadioPanel(root, {
        brandShort: 'IWC',
        brandName: 'Icom Web Control',
        model,
        dual: false,
        views: cfg.views ?? [],
        menu: cfg.menu ?? [],
        lamps: [
            { id: 'cat', label: 'CI-V', click: true, title: "The radio's CI-V link: click to disconnect or connect, as the CONNECT key" },
            { id: 'sdr', label: 'SCOPE', title: "Light, not a switch: green while the radio's band scope is sending, amber while it starts, red for a fault. The scope is in the middle of the panel; its on / off switch is on the Classic page" },
            { id: 'dx', label: 'DX' },
        ],
        statusChips: [{ id: 'wsjtx', label: 'WSJT-X TX', title: 'Lit while WSJT-X is transmitting through IWC' }],
        keys: [
            { id: 'mainsub', label: 'VFO A / B', title: 'Select VFO A or VFO B: the keys, knobs and rows act on the selected VFO' },
            { id: 'proc', label: 'COMP', title: 'Speech compressor on / off (transmit audio only)' },
            { id: 'moni', label: 'MONI', title: 'Monitor on / off: hear your own transmit audio. It does not transmit' },
            { id: 'atu', label: 'ATU', title: 'Antenna tuner in line (ON) or through (THRU). It does not transmit' },
            ...(cfg.txBlocked ? [] : [{ id: 'tune', label: 'TUNE', title: 'ATU TUNE - transmits a carrier: press twice. Pressed while tuning, it stops' }]),
            // Classic's TX button: one press keys, the next unkeys. The page loads
            // tx-keepalive.js, so the server unkeys 8 s after this page goes away.
            ...(cfg.txBlocked ? [] : [{ id: 'ptt', label: 'TX', title: 'Transmit on / off: press to transmit, press again to return to receive. In FM or AM this sends a steady carrier, for tuning; in CW or SSB nothing goes out until you key or speak. IWC turns transmit off by itself if this page closes or loses its connection for 8 seconds, or after 10 minutes' }]),
            // Classic's mic button, as a key: held while speaking, released to
            // end the command. Only with Settings > Voice Control on.
            ...(cfg.voice ? [{ id: 'voice', label: 'VOICE', hold: true, title: VOICE_TITLE }] : []),
            ...(pseudoDual ? [{ id: 'xwatch', label: 'X-WATCH', title: XWATCH_TITLE }] : []),
            ...(cfg.hasModInput ? [{ id: 'modin', label: 'MOD IN', title: MODIN_TITLE }] : []),
            // Asked for by Toine (IWC D#318); the CI-V lamp did the same as
            // CONNECT, but nothing said so.
            { id: 'connect', label: 'CONNECT', title: "Connect to the radio, or disconnect so another program can use the COM port. It doesn't switch the radio off" },
            { id: 'power', label: 'POWER', title: POWER_TITLE },
        ],
        sharedSliders: sliders?.shared,
        clarSlider: sliders?.clar,
        rxGroups: {
            sliders: sliders?.rx,
            knobs: [
                { id: 'afrf', label: 'AF / RF·SQL', turn: true, title: 'Inner: AF gain (volume). Outer: RF gain in the lower half, then squelch. It stops where they meet: pause, then turn on' + U },
                { id: 'pbt', label: 'TWIN PBT', turn: true, title: 'Inner: PBT inner. Outer: PBT outer. Centre on both is no shift' + U },
                { id: 'notchnr', label: 'NOTCH / NR', turn: true, title: 'Inner: manual notch position. Outer: noise reduction level' + U },
            ],
            keys: [
                { id: 'preamp', label: 'P.AMP', title: 'Preamp: each press steps OFF, P.AMP1, P.AMP2' },
                { id: 'att', label: 'ATT', title: `Attenuator ${attDb} dB on / off` },
                { id: 'agc', label: 'AGC', title: 'AGC: each press steps FAST, MID, SLOW' },
                { id: 'fil', label: 'FILTER', title: 'Filter: each press steps FIL1, FIL2, FIL3' },
                { id: 'nb', label: 'NB', title: 'Noise blanker on / off' },
                { id: 'nr', label: 'NR', title: 'Noise reduction on / off; the NOTCH / NR outer ring sets its level' },
                { id: 'anf', label: 'AN', title: 'Auto notch on / off' },
                { id: 'notch', label: 'MN', title: 'Manual notch on / off; the NOTCH / NR knob sets its position. Each press while on steps its width' },
                ...(cfg.hasApf === false ? [] : [{ id: 'apf', label: 'APF', title: 'CW audio peak filter: each press steps OFF, WIDE, MID, NAR' }]),
            ],
        },
        sharedKnobs: [
            { id: 'micproc', label: 'MIC / COMP', turn: true, title: 'Inner: mic gain. Outer: compressor level' + U },
            { id: 'powermon', label: 'POWER / MONI', turn: true, title: 'Inner: RF power. Outer: monitor level' + U },
            { id: 'speedpitch', label: 'SPEED / PITCH', turn: true, title: 'Inner: CW keyer speed. Outer: CW pitch' + U },
        ],
        clarTurn: true,
        meters: ['PO', 'SWR', 'ALC', 'COMP', 'IDD', 'VDD'],
        meterTitles: { IDD: 'Drain current (Id)', VDD: 'Supply voltage (Vd)' },
        meterScales: {
            PO: ['0', '25', '50', '75', '100'],
            ALC: ['0', '', '', '', 'MAX'],
            IDD: ['0', '', '12.5', '', '25'],
            VDD: rangeLegends(10, 16),
        },
        liveMeters: ['VDD'],
        vfoKeys: [
            { id: 'ab', label: 'A▸B', title: 'Copy VFO A to VFO B' }, { id: 'ba', label: 'B▸A', title: 'Copy VFO B to VFO A' },
            { id: 'swap', label: 'A⇄B', title: 'Swap VFO A and VFO B' },
            { id: 'split', label: 'SPLIT', title: 'Split on / off: receive on one VFO, transmit on the other' },
            { id: 'qsplit', label: 'Q.SPLIT', title: 'Quick split: set the other VFO 5 kHz up and turn split on' },
        ],
        vfoKeyColumns: 3,
        memKeys: [
            { id: 'mstore', label: 'M.STORE', title: "Add the selected VFO to IWC's memory list (the Memories page). It does not write to the radio's own memories" },
            // The radio's own 99 channels. The IC-7300 cannot say which one it
            // is on, so each key lists them and the operator picks.
            { id: 'mtovfo', label: 'M▸VFO', title: "Pick one of the radio's own memory channels and tune the selected VFO to it" },
            { id: 'vfotom', label: 'VFO▸M', title: "Pick one of the radio's own memory channels, then press again to write the selected VFO over it (not IWC's Memories)" },
            { id: 'mclr', label: 'M.CLR', title: "Pick one of the radio's own memory channels, then press again to empty it (not IWC's Memories)" },
            // Like turning the radio's M-CH knob. In VFO mode the VFO tunes; after
            // MEMO the radio itself moves to the channel (IWC D#318).
            { id: 'mchdn', label: '\u25C2M.CH', title: "The radio's previous programmed memory channel (empty ones are skipped). In VFO mode the selected VFO tunes to it; after MEMO the radio selects it. While M▸SCAN's list is in use, the memory before this one in the list" },
            { id: 'mchup', label: 'M.CH\u25B8', title: "The radio's next programmed memory channel (empty ones are skipped). In VFO mode the selected VFO tunes to it; after MEMO the radio selects it. While M▸SCAN's list is in use, the memory after this one in the list" },
            // The radio's own memory mode and scans (CI-V 07, 08, 0E): IC-7100 and IC-7300 family.
            ...(cfg.hasMemoryMode ? [
                { id: 'vfomode', label: 'VFO', title: 'Put the radio in VFO mode' },
                { id: 'memomode', label: 'MEMO', title: "Put the radio in memory mode, on its own memory channels. The M.CH keys then step the radio's channels" },
            ] : []),
            ...(cfg.hasMemoryMode && cfg.memoryBanks ? [
                { id: 'bank', label: 'BANK', title: 'Pick memory bank A to E: the radio goes to memory mode, and the M.CH keys stay in that bank. ALL BANKS lets them go through all five. The letter is the bank IWC last used' },
            ] : []),
            // The MEMORIES window's key, with the other memory keys (D#318).
            { window: 'mem' },
            // M▸SCAN scans IWC's memories or a bank, RADIO SCAN lists the radio's
            // own scans (core scan-keys.js, as YWC). S.SCAN is a one-press select memory scan.
            ...scanKeyDefs({ radioScan: !!cfg.hasRadioScan }),
            ...(cfg.hasRadioScan ? [
                { id: 'sscan', label: 'S.SCAN', title: "Start the radio's select memory scan: only channels marked SEL on the radio. Press again to stop" },
            ] : []),
        ],
        // CLR zeroes the offset and leaves RIT / ΔTX as they are.
        clarKeys: [
            { id: 'rxclar', label: 'RIT', title: 'RIT on / off: offsets the receive frequency' },
            ...(cfg.hasDeltaTx === false ? [] : [{ id: 'txclar', label: 'ΔTX', title: 'ΔTX on / off: offsets the transmit frequency' }]),
            { id: 'clrclar', label: 'CLR', title: 'Clear the RIT / ΔTX offset to zero' },
        ],
        bands: bands.map(b => ({ id: b, label: b.endsWith('cm') ? b : b.replace('m', '') })),
        modes: modes.map(m => ({ id: m, label: MODE_LABEL[m] ?? m })),
        spectrumPanes: [{ id: 'A', tab: 'VFO-A', name: 'VFO-A · SCOPE' }, { id: 'B', tab: 'VFO-B', name: 'VFO-B · SCOPE' }],
        // A radio with no scope can show its S-meter history there instead (D#318).
        screenViews: cfg.hasScope === false ? [{ id: 'smeter', label: 'S-meter' }] : [],
        spectrumSpans: SPANS_HZ.map(hz => ({ hz })),
        frequencyEntry: true,
        windows: ICOM_WINDOWS,
        onWindowPanel: (g, p, shown) => { win?.onShow(g, p, shown); windowMode(g, p, shown); },
        onWindowPopout: (g, p) => { win?.popout(g, p); windowMode(g, p, true, true); },
        onWindowLaunch: g => win?.launch(g) ?? false,
        // The spectrum's own window, for a second screen: /RadioSpectrum.
        onSpectrumPopout: () => {
            if (!specHost.open()) alert('The browser blocked the spectrum window. Allow pop-ups for this page and press the key again.');
        },
        onSpectrumBack: () => specHost.recall(),
        clock: true,
        fullscreenKey: true,
        vfoChips: ['seg'],
        onAction: (kind, id, vfo, dir) => act(kind, id, vfo, dir),
        spectrumTuneTo: (hz, vfo) => spectrumTarget(vfo, hz).to,
        choices: (kind, vfo) => choices(kind, vfo),
        storagePrefix: 'iwc.radioPanel.',
        fontBase: '/lib/fonts',
    });
    // While the spectrum is in its own window the board stops drawing it.
    let specAway = false;
    const specHost = new PopoutHost({
        name: 'radio-spectrum',
        url: '/RadioSpectrum',
        defaultSize: { width: 1100, height: 700 },
        onChange: open => { specAway = open; panel.setSpectrumAway(open); },
    }).start();
    // REFINE beside SPAN: how much the scope is averaged (spectrum-refine.js).
    for (const id of ['A', 'B']) addRefineTo(panel.spectrumTools(id), id, 'rp-select rp-spec-span', '.rp-spec-hold');
    // SPEED: how often the radio sends a sweep (scope-speed.js).
    for (const id of ['A', 'B']) addScopeSpeedTo(panel.spectrumTools(id), 'rp-select rp-spec-span', '.rp-spec-hold');

    // ---- the slice of radio state the panel derives things from ----------
    const r = {
        freq: { A: 0, B: 0 }, mode: { A: '', B: '' }, widthHz: { A: null, B: null }, fil: { A: '', B: '' },
        band: { A: '', B: '' },
        att: '00', preamp: '0', nb: '0', nr: '0', anf: '0', notch: '0', notchWidth: 1, apf: 0, agc: '',
        rxClar: false, txClar: false, clarHz: { A: 0, B: 0 },
        notchPos: null, nrLevel: null, pbtIn: null, pbtOut: null,
        af: null, rf: null, sql: null,
        xwatch: false, xwatchSec: 15,
        forcedView: null,      // { was, now }: the spectrum tab collapseWatch chose, and the one it replaced
        mic: null, procl: null, power: null, mon: null, speed: null, pitch: null,
        tx: false, txMeterRaw: {}, sel: 'A', split: 0, proc: false, moni: false, atu: false, atuTuning: false, catOn: false, powerOn: false,
    };
    let stepHz = (() => { try { return num(localStorage.getItem(STEP_KEY)); } catch { return 0; } })();
    if (!STEPS_HZ.includes(stepHz)) stepHz = 100;
    panel.setStep(stepText(stepHz));
    panel.setSelected('A');

    win = startIcomWindows(panel.windows, {
        maxPowerW, maxHz, post, wattsHere,
        selected: () => r.sel,
        freq: vfo => r.freq[vfo] ?? 0,
        channel: cfg.hasRadioMemories ? {
            // later: M▸SCAN works on the selected VFO, and another page may have started it.
            state: v => ({ on: v === r.sel && memMode === true, now: memText(v), bank: cfg.memoryBanks ? 'ABCDE'[(bank || 1) - 1] : '',
                later: v === r.sel ? scanPlace() : null }),
            go: channelEntered,
        } : undefined,
    });

    // ---- the CW and RTTY windows bring their mode -------------------------
    // Opening either one (its key, or a ⇱ window of its own) puts the
    // selected VFO in that mode, as the radio's own keys do. A VFO already in
    // it is left alone - CW-R stays CW-R - and windows reopened as the page
    // loads change nothing.
    function windowMode(g, p, shown, popout = false) {
        const want = WINDOW_MODE[g];
        if (!want) return;
        const set = windowShown[g] ??= new Set();
        const was = set.size;
        if (shown) set.add(p); else set.delete(p);
        if (!win || !shown || (was && !popout)) return;
        const v = r.sel;
        if (!want.is.test(r.mode[v])) post(`/api/cat/mode/${v.toLowerCase()}`, { mode: want.mode });
    }

    // And the other way: the selected VFO changing into CW or RTTY (CW-R and
    // RTTY-R too), from a mode key, the radio or a voice command, opens that
    // window, and changing out of it closes the window. Torn-off pieces and
    // windows of their own are left as they are. The first mode read as the
    // page loads, and a change of selected VFO, open and close nothing.
    function modeWindows(vfo, was, now) {
        if (vfo !== r.sel || !was || was === now || !win) return;
        for (const [g, want] of Object.entries(WINDOW_MODE)) {
            const before = want.is.test(was), after = want.is.test(now);
            if (after && !before) panel.windows.open(g);
            else if (before && !after && panel.windows.isOpen(g)) panel.windows.close(g);
        }
    }

    // ---- WSJT-X TX light ----------------------------------------------------
    async function pollWsjtx() {
        let d = null;
        try {
            const res = await fetch('/api/wsjtx/status', { cache: 'no-store' });
            if (res.ok) d = await res.json();
        } catch { /* app restarting: leave it dim */ }
        const title = !d ? 'WSJT-X status unavailable'
            : !d.running ? 'WSJT-X is not running'
            : d.transmitting ? `WSJT-X is transmitting${d.mode ? ' (' + d.mode + ')' : ''}`
            : `WSJT-X is running${d.mode ? ' (' + d.mode + ')' : ''}, not transmitting`;
        panel.setStatusChip('wsjtx', !!d?.transmitting, title);
    }
    pollWsjtx();
    setInterval(pollWsjtx, WSJTX_POLL_MS);

    // ---- Radio not connected: port busy, missing or no answer (YWC #460) ------
    // IWC keeps trying every 3 s in the background; this says why the radio
    // isn't connected and goes as soon as it connects.
    const portNote = document.createElement('div');
    portNote.id = 'rpPortNote';
    portNote.setAttribute('role', 'status');
    portNote.style.cssText = 'position:fixed;left:50%;top:10px;transform:translateX(-50%);z-index:1000;max-width:min(720px,94vw);'
        + 'display:none;padding:10px 14px;border-radius:6px;background:#3a2a00;border:1px solid #c89b00;'
        + 'color:#fff;font:14px/1.4 system-ui,sans-serif;box-shadow:0 4px 18px rgba(0,0,0,.5)';
    document.body.append(portNote);
    async function pollPort() {
        let d = null;
        try {
            const res = await fetch('/api/status/init', { cache: 'no-store' });
            if (res.ok) d = await res.json();
        } catch { /* the next poll tries again */ }
        const show = !!d && d.status !== 'complete' && !!d.detail;
        if (show && portNote.textContent !== d.detail) portNote.textContent = d.detail;
        portNote.style.display = show ? 'block' : 'none';
    }
    pollPort();
    setInterval(pollPort, 3000);

    // Classic's Segment select: the chip names the segment the VFO is in, and
    // picking one sets its mode and then tunes to it.
    function refreshSeg(vfo) {
        refreshMemChip();
        const segs = getSegments(cfg.bandPlan, r.band[vfo]);
        const hz = r.freq[vfo];
        if (!segs || !hz) return panel.setChip(vfo, 'seg', '');
        const k = segmentForHz(cfg.bandPlan, r.band[vfo], hz);
        panel.setChip(vfo, 'seg', k ? 'SEG ' + (segs[k]?.label ?? k) : 'SEGMENT');
    }
    async function segmentJump(vfo, key) {
        const sg = getSegments(cfg.bandPlan, r.band[vfo])?.[key];
        if (!sg) return;
        const rx = vfo.toLowerCase();
        if (modes.includes(sg.mode) && sg.mode !== r.mode[vfo]) await post(`/api/cat/mode/${rx}`, { mode: sg.mode });
        return post(`/api/cat/frequency/${rx}`, { frequencyHz: sg.freq });
    }

    const scopeCentres = { A: scopeCentre(), B: scopeCentre() };

    // ---- the concentric knobs: values (turned in knobTurn) -----------------
    const val = x => (x == null ? '--' : String(x));
    const frac = (x, max) => (x == null ? null : Math.max(0, Math.min(1, x / max)));
    const pbtText = x => (x == null ? '--' : (x >= 128 ? '+' : '') + (x - 128));
    // The Radio-S sliders, which show the same values; no-ops on Radio.
    function refreshSliders() {
        const rx = { 'afrf:inner': r.af, rf: r.rf, sql: r.sql, 'pbt:inner': r.pbtIn, 'pbt:outer': r.pbtOut,
            'notchnr:inner': r.notchPos, 'notchnr:outer': r.nrLevel };
        for (const [id, x] of Object.entries(rx)) panel.setSlider('A', id, x);
        const tx = { 'micproc:inner': r.mic, 'micproc:outer': r.procl, 'powermon:outer': r.mon, 'speedpitch:inner': r.speed, 'speedpitch:outer': r.pitch };
        for (const [id, x] of Object.entries(tx)) panel.setSlider('shared', id, x);
        panel.setSlider('shared', 'powermon:inner', r.power, { max: wattsHere() });
    }
    // One receiver, one group ('A'), showing the selected VFO.
    function refreshRxKnobs() {
        if (sliders) refreshSliders();
        panel.setGroupNote('A', r.sql > 0 ? `SQL ${Math.max(1, Math.round(r.sql / 2.55))}%` : '', 'Squelch is on: weak signals and band noise are silent. Set it to 0 to hear everything');
        panel.setGroupKnob('A', 'afrf', {
            inner: frac(r.af, 255), outer: rfSqlFraction(r.rf, r.sql),
            text: pct(r.af) + ' · ' + (r.sql > 0 ? 'SQL' + pct(r.sql).replace('%', '') : pct(r.rf)),
            title: `AF ${pct(r.af)} (inner) · RF ${pct(r.rf)} (outer) · SQL ${pct(r.sql)}` + U,
        });
        refreshEdges();
        panel.setGroupKnob('A', 'pbt', {
            inner: frac(r.pbtIn, 255), outer: frac(r.pbtOut, 255), text: pbtText(r.pbtIn) + ' · ' + pbtText(r.pbtOut),
            title: `PBT inner ${pbtText(r.pbtIn)} · outer ${pbtText(r.pbtOut)} (steps from centre)` + U,
        });
        panel.setGroupKnob('A', 'notchnr', {
            inner: frac(r.notchPos, 255), outer: frac(r.nrLevel, 255),
            text: val(r.notchPos) + ' · ' + pct(r.nrLevel),
            title: `Manual notch ${on(r.notch) ? 'on' : 'off'}, position ${val(r.notchPos)} of 255, width ${NOTCH_WIDTH[r.notchWidth] ?? '--'} (inner) · NR level ${pct(r.nrLevel)} (outer)` + U,
        });
    }
    function refreshSharedKnobs() {
        if (sliders) refreshSliders();
        panel.setGroupKnob('shared', 'micproc', {
            inner: frac(r.mic, 100), outer: frac(r.procl, 100),
            text: val(r.mic) + ' · ' + val(r.procl),
            title: `Mic gain ${val(r.mic)} (inner) · compressor level ${val(r.procl)} (outer)` + U,
        });
        panel.setGroupKnob('shared', 'powermon', {
            inner: frac(r.power, wattsHere()), outer: frac(r.mon, 100),
            text: (r.power == null ? '--' : r.power + ' W') + ' · ' + val(r.mon),
            title: `RF power ${r.power == null ? '--' : r.power + ' W'} (inner) · monitor ${val(r.mon)} (outer)` + U,
        });
        panel.setGroupKnob('shared', 'speedpitch', {
            inner: r.speed == null ? null : (r.speed - 6) / 42, outer: r.pitch == null ? null : (r.pitch - 300) / 600,
            text: val(r.speed) + ' · ' + val(r.pitch),
            title: `Key speed ${val(r.speed)} wpm (inner) · CW pitch ${r.pitch == null ? '--' : r.pitch + ' Hz'} (outer)` + U,
        });
    }

    // The receiver settings are the radio's, not a VFO's: the flags show in
    // the selected VFO's box, where a click on one switches it.
    // The radio channel each VFO box is on, as a chip: B-05, or M05 without
    // banks. The radio doesn't say, so it is the channel IWC last put there,
    // shown only while the frequency is still that channel's. One the radio
    // itself was sent to (radio: true) needs memory mode and the selected VFO.
    const memHeld = { A: null, B: null };     // { ch, hz, radio }
    let memShown = '|';
    // While the radio's own memory scan runs the channel is looked up from the
    // frequency, in the list IWC keeps (D#318). scanLook: the scan's kind.
    let scanLook = null;
    const scanFound = () => (scanLook ? channelsAt(chCache, r.freq[r.sel], { select: scanLook === 'select', bank: cfg.memoryBanks ? bank : 0 }) : []);
    // The place in the list or bank M▸SCAN is on, or stopped on (D#318).
    let listPlace = null;
    function memText(v) {
        if (listPlace && v === r.sel && samePlace(listPlace, r.freq[v])) return listPlace.text;
        if (scanLook) {
            const found = v === r.sel && memMode === true ? scanFound() : [];
            // Two on the same frequency are both named; more say nothing useful.
            return found.length <= 2 ? found.map(c => chName(c.channel)).join(' / ') : '';
        }
        const m = memHeld[v];
        return m && m.hz > 0 && m.hz === r.freq[v] && (!m.radio || (memMode === true && v === r.sel)) ? chName(m.ch) : '';
    }
    function refreshMemChip() {
        if (memText('A') + '|' + memText('B') !== memShown) refreshFlags();
    }
    function holdMem(v, ch, hz, radio = false) {
        scanLook = null;
        memHeld[v] = ch ? { ch, hz, radio } : null;
        refreshMemChip();
    }

    // A VFO left while the radio was in memory mode goes back to its channel
    // when it is selected again (D#318). Selecting a VFO (07 00/01) puts
    // the radio in VFO mode, so IWC sends it back. ch 0: the channel isn't
    // known, and the radio returns to the one it last used.
    const memKeep = { A: null, B: null };     // { ch, hz }
    const keepText = v => (memKeep[v] && v !== r.sel ? 'MEMO' + (memKeep[v].ch ? ' ' + chName(memKeep[v].ch) : '') : '');
    function forgetKeep(...vfos) {
        if (!vfos.some(v => memKeep[v])) return;
        for (const v of vfos) memKeep[v] = null;
        refreshFlags();
    }
    // The radio has gone, or is about to go, from memory mode to a VFO.
    function leaveMemory(from) {
        if (memMode !== true) return;
        const found = scanFound();
        const m = found.length === 1 ? { ch: found[0].channel, hz: found[0].frequencyHz } : memHeld[from]?.radio ? memHeld[from] : null;
        scanLook = null;
        memKeep[from] = { ch: m?.ch ?? 0, hz: m?.hz ?? 0 };
        memMode = false;
        scanStopped();
        showMemMode();
    }
    function showSelected(sel) {
        r.sel = sel;
        panel.setSelected(r.sel);
        panel.setBand(r.band[r.sel]);
        refreshFlags();
        showModIn();
        refreshClar();
        showIdlePane();
        collapseWatch();
        readPbt();
    }
    let vfoBusy = false;
    async function selectVfo(to) {
        if (vfoBusy) return;
        vfoBusy = true;
        try {
            const from = r.sel, wasMemory = memMode === true;
            const back = memKeep[to];
            leaveMemory(from);
            const res = await post(`/api/cat/active-vfo/${to}`);
            if (!res?.ok) {
                // Still where it was.
                if (wasMemory && r.catOn) { memKeep[from] = null; memMode = true; showMemMode(); }
                return;
            }
            showSelected(to);
            // 07 00/01 leaves memory mode, so the mode is known now, even if it
            // wasn't before (D#318).
            memMode = false;
            showMemMode();
            if (!back) return;
            memKeep[to] = null;
            if (!await setMemMode(true)) return;
            if (back.ch) {
                if (!(await post(`/api/memory/radio-select/${back.ch}`))?.ok) return memKeySays('memomode', 'FAILED', true);
                chAt = back.ch;
                if (cfg.memoryBanks) { bank = bankOf(back.ch); showBank(); }
                holdMem(to, back.ch, back.hz, true);
            }
        } finally {
            vfoBusy = false;
            refreshFlags();
        }
    }

    function refreshFlags() {
        const f = [];
        if (r.preamp && r.preamp !== '0') f.push({ id: 'preamp', label: PREAMP[r.preamp] ?? 'P.AMP' });
        if (on(r.att)) f.push({ id: 'att', label: 'ATT' });
        if (on(r.nb)) f.push({ id: 'nb', label: 'NB' });
        if (on(r.nr)) f.push({ id: 'nr', label: 'NR' });
        if (on(r.anf)) f.push({ id: 'anf', label: 'AN' });
        if (on(r.notch)) f.push({ id: 'notch', label: 'MN' });
        if (r.apf) f.push({ id: 'apf', label: 'APF ' + APF[r.apf] });
        const other = r.sel === 'A' ? 'B' : 'A';
        memShown = memText('A') + '|' + memText('B');
        panel.setFlags(r.sel, [memText(r.sel), ...f].filter(Boolean));
        panel.setFlags(other, [keepText(other) || memText(other)].filter(Boolean));
        panel.setAgc(r.sel, r.agc);
        panel.setAgc(other, '');
        refreshKeys();
        refreshRxKnobs();
    }

    function refreshKeys() {
        panel.setKey('preamp', { on: r.preamp !== '0', sub: onePreampHere() ? (r.preamp !== '0' ? 'P.AMP' : 'OFF') : PREAMP[r.preamp] ?? '' }, 'A');
        panel.setKey('att', { on: on(r.att), sub: on(r.att) ? `${attDb} dB` : 'OFF' }, 'A');
        panel.setKey('agc', { on: !!r.agc, sub: r.agc }, 'A');
        panel.setKey('fil', { on: !!r.fil[r.sel], sub: filText(r.sel) }, 'A');
        panel.setKey('nb', { on: on(r.nb) }, 'A');
        panel.setKey('nr', { on: on(r.nr) }, 'A');
        panel.setKey('anf', { on: on(r.anf) }, 'A');
        panel.setKey('notch', { on: on(r.notch), sub: on(r.notch) ? NOTCH_WIDTH[r.notchWidth] ?? '' : '' }, 'A');
        panel.setKey('apf', { on: r.apf > 0, sub: r.apf > 0 ? APF[r.apf] : '' }, 'A');
        showVfoKey();
    }
    // Lit only while connected: a lit lamp says the radio is there (D#318).
    function showVfoKey() { panel.setKey('mainsub', { on: r.catOn, sub: 'VFO-' + r.sel }); }

    function refreshWidth(vfo) {
        panel.setWidth(vfo, r.widthHz[vfo]);
        refreshEdges();
        if (vfo === r.sel) refreshKeys();
    }

    // The passband box follows Twin PBT on the selected VFO, the one the
    // knobs act on; the other VFO's box is drawn unshifted.
    function refreshEdges() {
        for (const v of ['A', 'B'])
            panel.setPassbandEdges(v, v === r.sel ? pbtShiftHz(r.pbtIn, r.pbtOut, r.widthHz[v], r.mode[v]) : null);
    }

    // The slot and the width it holds, so a press shows which width it chose.
    function filText(vfo) {
        if (!r.fil[vfo]) return '';
        const hz = r.widthHz[vfo];
        return 'FIL' + r.fil[vfo] + (hz ? ' \u00b7 ' + widthLabel(hz) : '');
    }

    // ---- writes ----------------------------------------------------------
    // Receiver writes go to the active VFO whatever the URL says, so only the
    // selected VFO's box takes settings (boxLive).
    const boxLive = vfo => vfo === r.sel;

    function choices(kind, vfo) {
        if (!boxLive(vfo)) return null;
        switch (kind) {
            case 'mode':
                return modes.map(m => ({ id: m, label: MODE_LABEL[m] ?? m, on: m === r.mode[vfo] }));
            case 'width': {
                const list = widthsForMode(r.mode[vfo]);
                return list?.map(hz => ({ id: String(hz), label: widthLabel(hz), on: hz === r.widthHz[vfo] })) ?? null;
            }
            case 'agc':
                return ['1', '2', '3'].map(c => ({ id: c, label: AGC[c], on: AGC[c] === r.agc }));
            case 'seg': {
                const segs = getSegments(cfg.bandPlan, r.band[vfo]);
                if (!segs) return null;
                const cur = segmentForHz(cfg.bandPlan, r.band[vfo], r.freq[vfo]);
                return Object.entries(segs).map(([k, sg]) => ({ id: k, label: sg.label ?? k, on: k === cur }));
            }
        }
        return null;
    }

    let mstoreTimer = 0;
    function mstoreSays(text) {
        clearTimeout(mstoreTimer);
        panel.setKey('mstore', { on: !!text, sub: text }, 'mem');
        if (text) mstoreTimer = setTimeout(() => mstoreSays(''), 4000);
    }

    // ---- the radio's own memory channels ---------------------------------
    // Reading them all takes a few seconds, so the key says READING meanwhile.
    // VFO▸M is two presses: pick a channel from the list, then press VFO▸M
    // again within 4 s. The server re-reads the channel and refuses if it no
    // longer holds what the list showed.
    const memSays = {}, MODE_KEYS = ['vfomode', 'memomode'];
    function memKeySays(id, text, lit = !!text, holdMs = 4000) {
        clearTimeout(memSays[id]);
        panel.setKey(id, { on: lit, sub: text }, 'mem');
        if (text && holdMs) memSays[id] = setTimeout(() => (MODE_KEYS.includes(id) ? showMemMode() : memKeySays(id, '')), holdMs);
    }
    // With banks, channel 100 is the first of bank B: B-01.
    const chName = ch => (cfg.memoryBanks
        ? 'ABCDE'[bankOf(ch) - 1] + '-' + String((ch - 1) % 99 + 1).padStart(2, '0')
        : 'M' + String(ch).padStart(2, '0'));
    const chLine = c => (c.isEmpty ? `${chName(c.channel)}  (empty)`
        : `${chName(c.channel)}  ${(c.frequencyHz / 1e6).toFixed(3)} ${c.mode}${c.name ? '  ' + c.name : ''}`);
    let memReading = false;
    // IWC reads the channels soon after the radio connects and keeps them, so
    // this is quick unless that is still going on, or fresh reads them again.
    async function radioChannels(id, fresh = false) {
        if (memReading) return null;
        memReading = true;
        memKeySays(id, 'READING', true, 0);
        try {
            const res = await fetch('/api/memory/radio-channels' + (fresh ? '?fresh=true' : ''));
            if (!res.ok) { memKeySays(id, res.status === 503 ? 'NO RADIO' : res.status === 409 ? 'NOT YET' : 'FAILED'); return null; }
            memKeySays(id, '');
            return (await res.json())?.channels ?? [];
        } catch {
            memKeySays(id, 'FAILED');
            return null;
        } finally {
            memReading = false;
        }
    }
    const who = rx => 'VFO-' + rx.toUpperCase();
    // The first line of every channel list. A channel changed on the radio
    // itself is not in the kept list until it is read again.
    const readAgain = reopen => ({
        label: 'READ AGAIN', title: "Read the radio's channels again, if you have changed them on the radio",
        run: () => { chCache = null; panel.closeKeyList(); return reopen(true); },
    });
    // A second press closes the open list without reading the radio again.
    function closeIfListed(id) {
        const kl = root.querySelector('.rp-keylist');
        if (!kl || kl.hidden || kl.dataset.for !== 'mem:' + id) return false;
        panel.closeKeyList();
        return true;
    }

    // ---- MOD input: DATA OFF MOD and DATA MOD (IWC #144) ------------------
    // Two SET-menu items, read when the list opens. The one in use is DATA MOD
    // when the transmit VFO is in a data mode. The key's second line shows the
    // source in use.
    const modIn = { choices: null, dataOff: null, data: null };
    const txVfo = () => (r.split ? (r.sel === 'A' ? 'B' : 'A') : r.sel);
    const modInDataNow = () => /^DATA/.test(r.mode[txVfo()]);
    function showModIn() {
        if (!cfg.hasModInput || !modIn.choices) return;
        const v = modInDataNow() ? modIn.data : modIn.dataOff;
        panel.setKey('modin', { sub: v == null ? '' : modIn.choices[v] });
    }
    async function readModIn() {
        if (!cfg.hasModInput) return false;
        const res = await fetch('/api/radio/mod-input').catch(() => null);
        if (!res?.ok) return false;
        const j = await res.json().catch(() => null);
        if (!j?.available) return false;
        Object.assign(modIn, { choices: j.choices, dataOff: j.dataOff, data: j.data });
        showModIn();
        return true;
    }
    async function modInList() {
        const kl = root.querySelector('.rp-keylist');
        if (kl && !kl.hidden && kl.dataset.for === ':modin') return panel.closeKeyList();
        if (!await readModIn()) return panel.setKey('modin', { sub: 'NO READ' });
        const inData = modInDataNow();
        const items = [];
        for (const [data, name, where] of [[false, 'DATA OFF MOD', 'the voice modes'], [true, 'DATA MOD', 'USB-D, LSB-D and FM-D']]) {
            items.push({ group: name + (data === inData ? ' (IN USE NOW)' : '') });
            const now = data ? modIn.data : modIn.dataOff;
            modIn.choices.forEach((c, i) => items.push({
                label: (i === now ? '✓ ' : '') + c, on: i === now,
                title: `${name}: transmit audio from ${c} in ${where}. It does not transmit`,
                run: () => post('/api/radio/mod-input', { data, choice: i }).then(readModIn),
            }));
        }
        panel.openKeyList('modin', items);
    }

    async function memoryToVfo(rx, fresh = false) {
        if (closeIfListed('mtovfo')) return;
        const list = await radioChannels('mtovfo', fresh);
        if (!list) return;
        const used = list.filter(c => !c.isEmpty);
        chCache = used.length ? used : null;
        const items = [readAgain(f => memoryToVfo(rx, f)), { group: `TUNE ${who(rx)} TO A RADIO CHANNEL` }];
        for (const c of used) {
            items.push({
                label: chLine(c),
                title: `Tune ${who(rx)} to ${chName(c.channel)}`,
                run: () => post(`/api/memory/radio-channel/${c.channel}/to-vfo/${rx}`)
                    .then(res => {
                        if (res?.ok) { chAt = c.channel; holdMem(rx.toUpperCase(), c.channel, c.frequencyHz); memKeySays('mchup', ''); memKeySays('mchdn', ''); }
                        if (res?.status === 409) chCache = null;   // emptied since the list was read
                        memKeySays('mtovfo', res?.ok ? chName(c.channel) : res?.status === 409 ? 'CHANGED' : 'FAILED');
                    }),
            });
        }
        if (!used.length) items.push({ group: list.length ? 'NO CHANNELS PROGRAMMED ON THE RADIO' : 'THE RADIO DID NOT ANSWER' });
        panel.openKeyList('mtovfo', items, 'mem');
    }

    // ◂M.CH / M.CH▸ step the selected VFO through the radio's programmed
    // channels, skipping empty ones, and wrap at the ends (IWC D#318).
    // The list is fetched on the first press and kept; opening M▸VFO renews it.
    // VFO▸M and M.CLR drop it, as does a channel that turns out to be empty. Each step tunes the VFO
    // as M▸VFO does, so the radio stays in VFO mode.
    let chCache = null, chAt = 0, chStepping = false;
    // memMode is what IWC last put the radio in: the radio doesn't say, and
    // a turn of its own VFO/MEMO key goes unseen, so VFO and MEMO are always
    // there to set it again. null means not known yet, and both keys say so
    // while the radio is connected (D#318).
    let memMode = null;
    function showMemMode() {
        for (const id of MODE_KEYS) clearTimeout(memSays[id]);
        const sub = cfg.hasMemoryMode && r.catOn && memMode === null ? 'NOT KNOWN' : '';
        panel.setKey('vfomode', { on: memMode === false, sub }, 'mem');
        panel.setKey('memomode', { on: memMode === true, sub }, 'mem');
        showBank();
        refreshMemChip();
    }
    // The radio doesn't say which bank it is in, so this is the one IWC last
    // used, kept on the server. allBanks: M.CH goes through every bank.
    let bank = num(cfg.memoryBank), allBanks = cfg.memoryAllBanks !== false;
    function showBank() {
        if (!cfg.hasMemoryMode || !cfg.memoryBanks) return;
        const letter = 'ABCDE'[bank - 1] ?? '';
        memKeySays('bank', allBanks && letter ? letter + ' · ALL' : letter, memMode === true && !!letter, 0);
    }
    showBank();
    // The connection dropped. Another program or the front panel may move the
    // radio before it is back, so nothing IWC remembers of its memory mode
    // holds any more (D#318: MEMO A-01 on VFO A after using flrig).
    function forgetMemory() {
        memMode = null;
        scanLook = null;
        for (const v of ['A', 'B']) memHeld[v] = memKeep[v] = null;
        memKeySays('mchup', ''); memKeySays('mchdn', '');
        showMemMode();
        refreshFlags();
    }
    async function setMemMode(memory) {
        const res = await post(`/api/memory/radio-mode/${memory ? 'memory' : 'vfo'}`);
        if (res?.ok) { memMode = memory; scanLook = null; scanStopped(); showMemMode(); }
        else memKeySays(memory ? 'memomode' : 'vfomode', res?.status === 503 ? 'NO RADIO' : 'FAILED', false);
        return !!res?.ok;
    }
    // The radio's memory, select and mode select scans put it in memory
    // mode, programmed scans in VFO mode; ΔF scans leave it as it was.
    const MEMORY_SCANS = ['memory', 'select', 'mode-select'];
    const VFO_SCANS = ['programmed', 'fine-programmed'];
    const scan = scanKeys(panel, {
        onPlace: p => { listPlace = p; refreshMemChip(); },
        onStart: kind => {
            memHeld.A = memHeld.B = null;
            scanLook = MEMORY_SCANS.includes(kind) ? kind : null;
            if (scanLook) loadChannels().then(refreshMemChip);
            if (MEMORY_SCANS.includes(kind)) memMode = true;
            else if (VFO_SCANS.includes(kind)) memMode = false;
            showMemMode();
        },
        // The channel it stopped on stays in the box, and M.CH goes on from it.
        // A moment later, so the last frequency has arrived.
        onStop: () => {
            const kind = scanLook;
            if (kind) setTimeout(() => {
                if (scanLook !== kind || scan.running) return;
                const found = scanFound();
                if (found.length !== 1) { scanLook = null; return refreshMemChip(); }
                const c = found[0];
                chAt = c.channel;
                memKeySays('mchup', ''); memKeySays('mchdn', '');
                holdMem(r.sel, c.channel, c.frequencyHz, true);
            }, 1500);
        },
    });
    // A mode, channel or bank change stops the radio's scan (IWC tells the
    // server, and the scan watch clears the key; this clears it at once).
    function scanStopped() {
        if (!scan.running) return;
        panel.setKey(scan.running, { on: false, sub: '' }, 'mem');
        panel.setKey('rscan', { on: false, sub: '' }, 'mem');
    }
    function bankFailed() {
        memKeySays('bank', 'FAILED', false, 0);
        memSays.bank = setTimeout(showBank, 4000);
    }
    function bankList() {
        if (closeIfListed('bank')) return;
        const items = [{ group: 'MEMORY BANK' }];
        [...'ABCDE'].forEach((b, i) => items.push({
            label: 'Bank ' + b, on: !allBanks && bank === i + 1, title: `Memory mode, bank ${b}, channel 1. The M.CH keys stay in the bank`,
            run: async () => {
                if (!await setMemMode(true)) return;
                const res = await post(`/api/memory/radio-bank/${i + 1}`);
                if (!res?.ok) return bankFailed();
                bank = i + 1;
                allBanks = false;
                showBank();
                // The server starts the bank at its channel 1; 0 is a radio that
                // took the bank and not the channel.
                const first = i * CHANNELS_PER_BANK + 1;
                const at = (await res.json().catch(() => null))?.channel ?? first;
                chAt = at || first - 1;
                memKeySays('mchup', ''); memKeySays('mchdn', '');
                holdMem(r.sel, 0);
                if (at) holdMem(r.sel, at, await channelHz(at), true);
            },
        }));
        items.push({ group: 'M.CH KEYS' }, {
            label: 'ALL BANKS', on: allBanks, title: 'The M.CH keys go through all five banks. The radio stays where it is',
            run: async () => {
                if (!(await post('/api/memory/radio-bank/all'))?.ok) return bankFailed();
                allBanks = true;
                showBank();
            },
        });
        panel.openKeyList('bank', items, 'mem');
    }

    // A channel's frequency from the list IWC keeps; 0 if it is empty or not
    // read. Nothing on the keys says READING for this.
    async function loadChannels() {
        try {
            if (!chCache) {
                const res = await fetch('/api/memory/radio-channels');
                const list = res.ok ? (await res.json())?.channels ?? [] : [];
                if (list.length) chCache = list.filter(c => !c.isEmpty);
            }
        } catch { /* no list: no chip */ }
    }
    async function channelHz(ch) {
        await loadChannels();
        return num(chCache?.find(c => c.channel === ch)?.frequencyHz);
    }

    async function memoryStep(rx, dir) {
        const id = dir > 0 ? 'mchup' : 'mchdn', other = dir > 0 ? 'mchdn' : 'mchup';
        if (chStepping || memReading) return;
        chStepping = true;
        try {
            // While M▸SCAN's list is in use the keys step through that instead.
            // MEMO, VFO or BANK, or tuning away, goes back to the radio's channels.
            const v = rx.toUpperCase();
            const step = v === r.sel ? await stepPlace(dir) : null;
            if (step) {
                memKeySays(other, '');
                if (!step.res.ok) return memKeySays(id, 'FAILED');
                forgetKeep(v);
                holdMem(v, 0, 0);
                scanStopped();
                scan.look();
                return memKeySays(id, 'SCAN ' + step.n, true);
            }
            if (!chCache) {
                const list = await radioChannels(id);
                if (!list) return;
                chCache = list.filter(c => !c.isEmpty);
            }
            const c = nextChannel(chCache, chAt, dir, cfg.memoryBanks && !allBanks ? bank : 0);
            if (!c) return memKeySays(id, 'NONE');
            // In memory mode the radio itself moves to the channel; a scan stops there.
            const onRadio = memMode === true && cfg.hasMemoryMode;
            const res = await post(onRadio ? `/api/memory/radio-select/${c.channel}`
                : `/api/memory/radio-channel/${c.channel}/to-vfo/${rx}`);
            if (onRadio && res?.ok) scanStopped();
            if (onRadio && res?.ok && cfg.memoryBanks) { bank = bankOf(c.channel); showBank(); }
            memKeySays(other, '');
            if (res?.ok) { chAt = c.channel; holdMem(onRadio ? r.sel : rx.toUpperCase(), c.channel, c.frequencyHz, onRadio); return memKeySays(id, chName(c.channel), true, 0); }
            if (res?.status === 409) chCache = null;   // emptied on the radio since the list was read
            memKeySays(id, res?.status === 409 ? 'CHANGED' : 'FAILED');
        } finally {
            chStepping = false;
        }
    }

    // A channel number typed on the keypad, in the bank in use. As the M.CH
    // keys: in memory mode the radio goes to it, otherwise the VFO tunes to it.
    // inList: the keypad was showing the list M▸SCAN is using, so n is a place in it.
    async function channelEntered(v, n, inList) {
        if (inList) {
            const res = await goToPlace(n);
            if (res.ok) { forgetKeep(v); holdMem(v, 0, 0); scanStopped(); scan.look(); }
            return res;
        }
        const ch = cfg.memoryBanks ? ((bank || 1) - 1) * CHANNELS_PER_BANK + n : n;
        const onRadio = memMode === true && cfg.hasMemoryMode && v === r.sel;
        if (v !== r.sel) forgetKeep(v);
        const res = await post(onRadio ? `/api/memory/radio-select/${ch}?check=true`
            : `/api/memory/radio-channel/${ch}/to-vfo/${v.toLowerCase()}`);
        if (!res?.ok) return res;
        if (onRadio) {
            scanStopped();
            if (cfg.memoryBanks) { bank = bankOf(ch); showBank(); }
        }
        chAt = ch;
        memKeySays('mchup', ''); memKeySays('mchdn', '');
        holdMem(v, ch, num((await res.json().catch(() => null))?.frequencyHz), onRadio);
        return res;
    }

    let vfoToMemArm = null;
    function vfoToMemDisarm() {
        vfoToMemArm = null;
        memKeySays('vfotom', '');
    }
    async function vfoToMemory(rx, fresh = false) {
        if (cfg.canWriteMemories === false) return memKeySays('vfotom', 'NOT YET');
        if (vfoToMemArm) {
            const { c, rx: armedRx } = vfoToMemArm;
            vfoToMemDisarm();
            const res = await post(`/api/memory/radio-channel/${c.channel}/from-vfo/${armedRx}`,
                { isEmpty: !!c.isEmpty, frequencyHz: c.frequencyHz, mode: c.mode });
            if (res?.ok) chCache = null;
            return memKeySays('vfotom', res?.ok ? 'WROTE ' + chName(c.channel) : res?.status === 409 ? 'CHANGED' : 'FAILED');
        }
        if (closeIfListed('vfotom')) return;
        const list = await radioChannels('vfotom', fresh);
        if (!list) return;
        const items = [readAgain(f => vfoToMemory(rx, f)), { group: `WRITE ${who(rx)} OVER A RADIO CHANNEL` }];
        for (const c of list) {
            items.push({
                label: chLine(c),
                title: c.isEmpty ? `Choose ${chName(c.channel)}` : `Choose ${chName(c.channel)} - what it holds now will be lost`,
                run: () => {
                    vfoToMemArm = { c, rx };
                    // Lit and asking; the hold timer disarms it.
                    clearTimeout(memSays.vfotom);
                    panel.setKey('vfotom', { on: true, sub: chName(c.channel) + '?' }, 'mem');
                    memSays.vfotom = setTimeout(vfoToMemDisarm, 4000);
                },
            });
        }
        if (!list.length) items.push({ group: 'THE RADIO DID NOT ANSWER' });
        panel.openKeyList('vfotom', items, 'mem');
    }

    // M.CLR empties one of the radio's channels, two presses like VFO▸M.
    // The IC-7300's memory screen closes too fast to clear one there.
    let memClrArm = null;
    function memClrDisarm() {
        memClrArm = null;
        memKeySays('mclr', '');
    }
    async function memoryClear(fresh = false) {
        if (cfg.canWriteMemories === false) return memKeySays('mclr', 'NOT YET');
        if (memClrArm) {
            const c = memClrArm;
            memClrDisarm();
            const res = await post(`/api/memory/radio-channel/${c.channel}/clear`,
                { isEmpty: false, frequencyHz: c.frequencyHz, mode: c.mode });
            if (res?.ok) {
                chCache = null;
                for (const v of ['A', 'B']) if (memHeld[v]?.ch === c.channel) holdMem(v, 0);
            }
            return memKeySays('mclr', res?.ok ? 'CLEARED ' + chName(c.channel) : res?.status === 409 ? 'CHANGED' : 'FAILED');
        }
        if (closeIfListed('mclr')) return;
        const list = await radioChannels('mclr', fresh);
        if (!list) return;
        const used = list.filter(c => !c.isEmpty);
        const items = [readAgain(memoryClear), { group: 'EMPTY A RADIO CHANNEL' }];
        for (const c of used) {
            items.push({
                label: chLine(c),
                title: `Choose ${chName(c.channel)} - press M.CLR again to empty it`,
                run: () => {
                    memClrArm = c;
                    clearTimeout(memSays.mclr);
                    panel.setKey('mclr', { on: true, sub: chName(c.channel) + '?' }, 'mem');
                    memSays.mclr = setTimeout(memClrDisarm, 4000);
                },
            });
        }
        if (!used.length) items.push({ group: list.length ? 'NO CHANNELS PROGRAMMED ON THE RADIO' : 'THE RADIO DID NOT ANSWER' });
        panel.openKeyList('mclr', items, 'mem');
    }

    function act(kind, id, vfo, dir) {
        if (kind === 'entry') return win.entry(id);
        // The digit wheel, the dial and the spectrum panes tune either VFO.
        if (vfo && !['tune', 'dial', 'spectrum', 'span'].includes(kind) && !boxLive(vfo)) return;
        const v = vfo || r.sel, rx = v.toLowerCase();
        const flip = x => (on(x) ? '0' : '1');
        // Tuning the VFO that is waiting to go back to its channel: it stays where it is put.
        if (['tune', 'dial', 'spectrum'].includes(kind) && v !== r.sel) forgetKeep(v);
        switch (kind) {
            case 'width':
                return post(`/api/radio/ifwidth/${rx}`, { hz: parseInt(id, 10) });
            case 'agc':
                return post(`/api/cat/agc/${rx}`, { code: String(id) });
            case 'seg':
                return segmentJump(v, id);
            case 'tune':
                return wheelTune(v, num(id));
            case 'knob':
                return knobTurn(id, v, dir > 0 ? 1 : -1);
            case 'slide':       // Radio-S: the value itself, in `dir`
                return knobTurn(id, v, 0, dir);
            case 'dial':
                return dialTune(v, id === 'up' ? 1 : -1);
            case 'vfo':
                return id !== r.sel ? selectVfo(id) : undefined;
            case 'span':
                // One scope: whichever pane's span key, it sets the radio's.
                return post('/api/cat/scopespan/a', Math.round(num(id) / 2));
            case 'spectrum':
                return spectrumTune(v, num(id));
            case 'band':
                return post(`/api/cat/band/${rx}`, { band: id });
            case 'mode':
                return modes.includes(id) ? post(`/api/cat/mode/${rx}`, { mode: id }) : undefined;
            case 'step':
                if (id === 'cycle') {
                    return panel.openKeyList('step', STEPS_HZ.map(hz => ({
                        label: (hz === stepHz ? '✓ ' : '') + stepText(hz), on: hz === stepHz,
                        run: () => {
                            stepHz = hz;
                            try { localStorage.setItem(STEP_KEY, String(hz)); } catch { /* private window */ }
                            panel.setStep(stepText(hz));
                        },
                    })));
                }
                return tuneBy(id === 'up' ? stepHz : -stepHz);
            case 'keyDown':
                if (id === 'voice') return post('/api/voice/start?vfo=' + r.sel);
                return;
            case 'keyUp':
                if (id === 'voice') return post('/api/voice/stop');
                return;
            case 'key':
                switch (id) {
                    case 'mainsub': return act('vfo', r.sel === 'A' ? 'B' : 'A');
                    case 'xwatch': return panel.openKeyList('xwatch', [
                        { label: 'Off', title: 'No cross-band peeks: your audio is never dipped', on: !r.xwatch, run: () => post('/api/radio/crossband-watch', { enabled: false }) },
                        { group: 'Peek every' },
                        ...XWATCH_SECONDS.map(sec => ({
                            label: sec + ' s', on: r.xwatch && r.xwatchSec === sec,
                            run: () => post('/api/radio/crossband-watch', { enabled: true, intervalSeconds: sec }),
                        })),
                    ]);
                    case 'preamp': return post(`/api/cat/ipo/${rx}`, { code: onePreampHere() ? (r.preamp === '0' ? '1' : '0') : PREAMP_NEXT[r.preamp] ?? '0' });
                    case 'att': return post(`/api/cat/attenuator/${rx}`, { code: on(r.att) ? '00' : '20' });
                    case 'agc': return post(`/api/cat/agc/${rx}`, { code: AGC_NEXT[r.agcCode] ?? '2' });
                    case 'fil': {
                        const next = (num(r.fil[v]) % 3) + 1;
                        return post(`/api/radio/filter/${rx}`, { fil: next });
                    }
                    case 'nb': return post(`/api/cat/noiseblanker/${rx}`, { enabled: flip(r.nb) });
                    case 'nr': return post(`/api/cat/nr/${rx}`, { code: flip(r.nr) });
                    case 'anf': return post(`/api/cat/autonotch/${rx}`, { code: flip(r.anf) });
                    // Off > on > each press steps the width > off after NAR.
                    case 'notch':
                        if (!on(r.notch)) return post(`/api/cat/manualnotch/${rx}`, { enabled: '1' });
                        if (r.notchWidth < 2) return post(`/api/cat/manualnotchwidth/${rx}`, { code: String(r.notchWidth + 1) });
                        return post(`/api/cat/manualnotchwidth/${rx}`, { code: '0' })
                            .then(() => post(`/api/cat/manualnotch/${rx}`, { enabled: '0' }));
                    case 'apf': return post(`/api/cat/apf/${rx}`, { width: (r.apf + 1) % 4 });
                    case 'proc': return post('/api/cat/proc', { enabled: !r.proc });
                    case 'moni': return post('/api/cat/monitoron', { on: !r.moni });
                    case 'atu': return post('/api/cat/atu', { enabled: !r.atu });
                    case 'tune': return tunePress();
                    case 'ptt': return post('/api/cat/tx', { transmit: !r.tx }).then(res => { if (res) window.showTxRefused?.(res); return res; });
                    case 'modin': return modInList();
                    case 'connect': return connectPress();
                    case 'power': return powerPress();
                }
                return;
            case 'lamp':
                if (id === 'cat') return connectPress();
                return;
            case 'vfoKey':
                switch (id) {
                    case 'split': return post(`/api/cat/split/${r.split ? 0 : 1}`);
                    case 'qsplit': return post('/api/cat/split/2');
                    case 'ab': forgetKeep('A', 'B'); return post('/api/cat/copy-vfo/ab');
                    case 'ba': forgetKeep('A', 'B'); return post('/api/cat/copy-vfo/ba');
                    case 'swap': forgetKeep('A', 'B'); return post('/api/cat/swap-vfo');
                    case 'rxclar': return post('/api/cat/clarifier', { vfo: v, rxOn: !r.rxClar, txOn: r.txClar, offsetHz: r.clarHz[v] });
                    case 'txclar': return post('/api/cat/clarifier', { vfo: v, rxOn: r.rxClar, txOn: !r.txClar, offsetHz: r.clarHz[v] });
                    case 'clrclar':
                        if (!r.clarHz[v]) return;
                        r.clarHz[v] = 0;
                        refreshClar();
                        return post('/api/cat/clarifier', { vfo: v, rxOn: r.rxClar, txOn: r.txClar, offsetHz: 0 });
                }
                return;
            case 'memKey':
                if (id === 'mstore')
                    return post(`/api/memory/save-vfo/${rx}`, { label: '' }).then(res => mstoreSays(res?.ok ? 'SAVED' : 'FAILED'));
                if (id === 'mtovfo') return memoryToVfo(rx);
                if (id === 'vfotom') return vfoToMemory(rx);
                if (id === 'mclr') return memoryClear();
                if (id === 'mchup') return memoryStep(rx, 1);
                if (id === 'mchdn') return memoryStep(rx, -1);
                if (id === 'vfomode') { forgetKeep('A', 'B'); return setMemMode(false); }
                if (id === 'memomode') return setMemMode(true);
                if (id === 'bank') return bankList();
                if (scan.press(id)) return;
                if (id === 'sscan') return scan.startRadio('select', 'sscan');
        }
    }

    // ---- CONNECT and POWER -----------------------------------------------
    // Switching off takes two presses, as TUNE does: the first arms it for 4 s.
    // `says` is a word under a key for a few seconds: WAIT, or why not.
    let powerArmed = false, powerTimer = null;
    const says = { connect: null, power: null }, saysTimer = {};
    function refreshLink() {
        panel.setKey('connect', { on: r.catOn, sub: says.connect ?? (r.catOn ? 'ON' : 'OFF') });
        // Not connected, IWC can't tell whether the radio is on, so the key
        // says what a press does.
        panel.setKey('power', { on: r.powerOn, tx: powerArmed, sub: powerArmed ? 'AGAIN' : says.power ?? (r.powerOn ? 'ON' : 'TURN ON') });
    }
    function linkSays(id, text, ms) {
        says[id] = text;
        clearTimeout(saysTimer[id]);
        if (text) saysTimer[id] = setTimeout(() => { says[id] = null; refreshLink(); }, ms);
        refreshLink();
    }
    function disarmPower() { powerArmed = false; clearTimeout(powerTimer); }
    async function connectPress() {
        const off = r.catOn;
        linkSays('connect', 'WAIT', 15000);
        const res = await post(off ? '/api/cat/disconnect' : '/api/cat/connect');
        const ok = res?.ok && (await res.json().catch(() => null))?.success;
        if (!ok) return linkSays('connect', off && r.tx ? 'ON TX' : 'FAILED', 4000);
        // The key follows the radio's own state, which the hub sends.
        if (r.catOn !== off) linkSays('connect', null);
    }
    async function powerPress() {
        if (r.powerOn && !powerArmed) {
            powerArmed = true;
            clearTimeout(powerTimer);
            powerTimer = setTimeout(() => { powerArmed = false; refreshLink(); }, 4000);
            return refreshLink();
        }
        const powerOn = !r.powerOn;
        disarmPower();
        // A radio takes some seconds to start, and is connected again once it answers.
        linkSays('power', 'WAIT', powerOn ? 15000 : 4000);
        const res = await post('/api/cat/radiopower', { powerOn });
        if (!res?.ok) {
            const why = (await res?.json().catch(() => null))?.error;
            panel.setKey('power', { title: why || POWER_TITLE });
            return linkSays('power', 'FAILED', 4000);
        }
        panel.setKey('power', { title: POWER_TITLE });
        if (!powerOn || r.catOn) linkSays('power', null);
    }

    // ---- ATU and TUNE ----------------------------------------------------
    // The IC-7300 reports a tune in progress (CI-V 1C 01 02), so the key shows
    // the radio's own state. The first press only arms it for 4 s; the second
    // sends the tune. While tuning, a press stops it.
    let tuneArmed = false, tuneArmTimer = null;
    function disarmTune() { tuneArmed = false; clearTimeout(tuneArmTimer); }
    function refreshAtu() {
        panel.setKey('atu', { on: r.atu, sub: r.atu ? 'ON' : 'THRU' });
        panel.setKey('tune', { tx: tuneArmed || r.atuTuning, sub: r.atuTuning ? 'STOP' : tuneArmed ? 'AGAIN' : '' });
    }
    function tunePress() {
        if (r.atuTuning) return post('/api/cat/atu/tune');
        if (!tuneArmed) {
            tuneArmed = true;
            clearTimeout(tuneArmTimer);
            tuneArmTimer = setTimeout(() => { tuneArmed = false; refreshAtu(); }, 4000);
            refreshAtu();
            return;
        }
        disarmTune();
        refreshAtu();
        return post('/api/cat/atu/tune').then(res => { if (res) window.showTxRefused?.(res); return res; });
    }

    // ---- the turned knobs ----------------------------------------------
    // Each notch moves the value one step from where the last notch left it,
    // shown at once; writes are folded, so a fast spin sends only the value it
    // stops on. RF power uses Classic's slider endpoint (never radiopower,
    // which switches the radio off).
    const knobQ = {};
    function knobFrom(key, now) {
        const q = knobQ[key];
        return q && (q.busy || Date.now() < q.until) ? q.to : now;
    }
    async function knobSend(key, value, send) {
        const q = knobQ[key] ??= { to: null, busy: false, until: 0 };
        q.to = value;
        q.until = Date.now() + 700;
        if (q.busy) return;
        q.busy = true;
        try {
            let sent = null;
            while (q.to !== sent) { sent = q.to; await send(sent); }
        } finally { q.busy = false; }
    }
    const clampTo = (x, lo, hi) => Math.max(lo, Math.min(hi, x));
    // The RF·SQL ring: RF gain, then squelch (rf-sql-knob.js).
    let rfSqlLast = { dir: 0, at: 0 };
    function rfSqlTurn(rx, dir) {
        const now = Date.now();
        const rested = dir !== rfSqlLast.dir || now - rfSqlLast.at >= REST_MS;
        rfSqlLast = { dir, at: now };
        const next = rfSqlStep(knobFrom('rf', r.rf), knobFrom('sql', r.sql), dir, rested);
        if (!next) return;
        r[next.knob] = next.to;
        refreshRxKnobs();
        const path = next.knob === 'rf' ? 'rfgain' : 'squelch';
        return knobSend(next.knob, next.to, x => post(`/api/cat/${path}/${rx}`, { value: x }));
    }
    // One notch in `dir`, or straight to `at` when a slider gives it.
    function knobTurn(id, v, dir, at) {
        const rx = v.toLowerCase();
        // key, current value, step, low, high, show it, send it
        const turn = (key, now, step, lo, hi, show, send) => {
            if (now == null) return;
            const from = knobFrom(key, now);
            const to = clampTo(at ?? Math.round((from + dir * step) / step) * step, lo, hi);
            if (to === from) return;
            show(to);
            return knobSend(key, to, send);
        };
        switch (id) {
            case 'afrf:inner':
                return turn('af', r.af, 5, 0, 255, x => { r.af = x; refreshRxKnobs(); },
                    x => post(`/api/cat/afgain/${rx}`, x));
            case 'afrf:outer':
                return rfSqlTurn(rx, dir);
            case 'rf':          // Radio-S has these two apart
                return turn('rf', r.rf, 5, 0, 255, x => { r.rf = x; refreshRxKnobs(); },
                    x => post(`/api/cat/rfgain/${rx}`, { value: x }));
            case 'sql':
                return turn('sql', r.sql, 5, 0, 255, x => { r.sql = x; refreshRxKnobs(); },
                    x => post(`/api/cat/squelch/${rx}`, { value: x }));
            case 'pbt:inner':
                return turn('pbtin', r.pbtIn, 1, 0, 255, x => { r.pbtIn = x; refreshRxKnobs(); },
                    x => post('/api/cat/pbt/inner', { value: x }));
            case 'pbt:outer':
                return turn('pbtout', r.pbtOut, 1, 0, 255, x => { r.pbtOut = x; refreshRxKnobs(); },
                    x => post('/api/cat/pbt/outer', { value: x }));
            case 'notchnr:inner':
                return turn('notchpos', r.notchPos, 1, 0, 255, x => { r.notchPos = x; refreshRxKnobs(); },
                    x => post(`/api/cat/manualnotchfreq/${rx}`, { frequencyHz: x }));
            case 'notchnr:outer':
                return turn('nrlevel', r.nrLevel, 5, 0, 255, x => { r.nrLevel = x; refreshRxKnobs(); },
                    x => post(`/api/cat/nrlevel/${rx}`, { level: x }));
            case 'micproc:inner':
                return turn('mic', r.mic, 1, 0, 100, x => { r.mic = x; refreshSharedKnobs(); },
                    x => post('/api/cat/micgain', { value: x }));
            case 'micproc:outer':
                return turn('procl', r.procl, 10, 0, 100, x => { r.procl = x; refreshSharedKnobs(); },
                    x => post('/api/cat/proclevel', { value: x }));
            case 'powermon:inner':
                return turn('power', r.power, 1, 5, wattsHere(), x => { r.power = x; refreshSharedKnobs(); },
                    x => post(`/api/cat/power/${r.sel.toLowerCase()}`, { Watts: x }));
            case 'powermon:outer':
                return turn('mon', r.mon, 1, 0, 100, x => { r.mon = x; refreshSharedKnobs(); },
                    x => post('/api/cat/monitorlevel/a', { level: x }));
            case 'speedpitch:inner':
                return turn('speed', r.speed, 1, 6, 48, x => { r.speed = x; refreshSharedKnobs(); },
                    x => post('/api/cat/cw/speed', { speed: x }));
            case 'speedpitch:outer':
                return turn('pitch', r.pitch, 5, 300, 900, x => { r.pitch = x; refreshSharedKnobs(); },
                    x => post('/api/cat/cwpitch', { hz: x }));
            case 'clar':
                return turn('clar' + v, r.clarHz[v], 10, -9990, 9990, x => { r.clarHz[v] = x; refreshClar(); },
                    x => post('/api/cat/clarifier', { vfo: v, rxOn: r.rxClar, txOn: r.txClar, offsetHz: x }));
        }
    }

    // Twin PBT is read at start and when the mode (and with it the radio's
    // passband) changes, so the knobs show it at once; the hub's PbtInner
    // and PbtOuter keep it up to date between, the radio's own knobs too.
    let pbtTimer = 0;
    function readPbt() {
        clearTimeout(pbtTimer);
        pbtTimer = setTimeout(() => {
            fetch('/api/cat/pbt').then(x => (x.ok ? x.json() : null)).then(d => {
                if (!d) return;
                if (!knobQ.pbtin?.busy) r.pbtIn = num(d.inner ?? d.Inner);
                if (!knobQ.pbtout?.busy) r.pbtOut = num(d.outer ?? d.Outer);
                refreshRxKnobs();
            }).catch(() => { /* not connected: stays -- */ });
        }, 400);
    }

    // Sets a frequency the panel already shows. If the radio refuses it, the
    // panel goes back to the one the radio is still on.
    async function sendFreq(v, hz) {
        const res = await post(`/api/cat/frequency/${v.toLowerCase()}`, { frequencyHz: hz });
        if (res?.status !== 409) return res;
        const still = num((await res.json().catch(() => null))?.frequencyHz);
        if (still > 0) {
            r.freq[v] = still;
            panel.setFrequency(v, still);
            checkBand(v);
            refreshSeg(v);
        }
        return res;
    }

    // ---- click-to-tune on the scope ---------------------------------------
    // The rule is in spectrum-tune-icom.js, shared with the pop-out spectrum.
    const spectrumTarget = (v, hz) => clickTarget(hz);
    function spectrumTune(v, hz) {
        if (!(hz > 0)) return;
        const { mode, to } = spectrumTarget(v, hz);
        r.freq[v] = to;
        panel.setFrequency(v, to);
        checkBand(v);
        refreshSeg(v);
        sendFreq(v, to);
        if (mode && mode !== r.mode[v]) post(`/api/cat/mode/${v.toLowerCase()}`, { mode });
    }

    // ---- out of band ------------------------------------------------------
    function checkBand(v) {
        const hz = r.freq[v];
        if (!hz) return;
        const inside = edges().some(b => hz >= b.lo && hz <= b.hi);
        const near = inside ? null : nearestBandForHz(hz, edges());
        panel.setOutOfBand(v, inside ? null : 'Outside every amateur band' + (near ? ' - nearest ' + near : ''));
    }
    function publishBandMarks() {
        const ticks = [];
        for (const band of Object.values(BAND_PLANS[cfg.bandPlan] ?? {}))
            for (const [k, sg] of Object.entries(band ?? {}))
                if (sg && typeof sg.freq === 'number') ticks.push({ hz: sg.freq, label: sg.label || k });
        panel.setBandMarks({ edges: edges().flatMap(b => [b.lo, b.hi]), ticks });
    }
    publishBandMarks();
    loadBandPlanFromServer().then(() => { publishBandMarks(); for (const v of ['A', 'B']) { checkBand(v); refreshSeg(v); } });

    function tuneBy(deltaHz) {
        const v = r.sel;
        const cur = r.freq[v];
        if (!cur) return;
        const next = deltaHz > 0 ? Math.floor(cur / stepHz) * stepHz + stepHz : Math.ceil(cur / stepHz) * stepHz - stepHz;
        r.freq[v] = next;
        panel.setFrequency(v, next);
        checkBand(v);
        refreshSeg(v);
        sendFreq(v, next);
    }

    // The dial: one STEP per notch, on the step grid.
    function dialTune(vfo, dir) {
        const cur = wheel[vfo].to ?? r.freq[vfo];
        if (!cur) return;
        const next = dir > 0 ? Math.floor(cur / stepHz) * stepHz + stepHz : Math.ceil(cur / stepHz) * stepHz - stepHz;
        return wheelTune(vfo, next - cur);
    }

    // The wheel over a frequency digit. Notches that come while a write is in
    // flight are folded into the next write; the radio's echo is held off
    // until it has caught up.
    const wheel = { A: { to: null, busy: false, until: 0 }, B: { to: null, busy: false, until: 0 } };
    async function wheelTune(vfo, deltaHz) {
        const w = wheel[vfo];
        const from = w.to ?? r.freq[vfo];
        if (!from || !deltaHz) return;
        const to = from + deltaHz;
        if (to < 30000 || to > maxHz) return;
        w.to = to;
        w.until = Date.now() + 700;
        r.freq[vfo] = to;
        panel.setFrequency(vfo, to);
        checkBand(vfo);
        // The radio's echo is held off while the wheel turns, so the segment
        // chip follows the dial from here, as it does in tuneBy and spectrumTune.
        refreshSeg(vfo);
        if (w.busy) return;
        w.busy = true;
        try {
            let sent = null;
            while (w.to !== sent) {
                sent = w.to;
                const res = await sendFreq(vfo, sent);
                if (res?.status === 409) { w.to = null; w.until = 0; break; }
            }
        } finally {
            w.busy = false;
            setTimeout(() => { if (!w.busy && Date.now() >= w.until) w.to = null; }, 700);
        }
    }
    const wheelHolds = vfo => wheel[vfo].busy || Date.now() < wheel[vfo].until;

    function refreshClar() {
        const hz = r.clarHz[r.sel];
        const txt = (hz >= 0 ? '+' : '') + hz + ' Hz';
        panel.setClarifier(r.rxClar || r.txClar ? txt : 'OFF ' + txt, 0.5 + hz / 19980);
        panel.setSlider('clar', 'clar', hz);
        panel.setKey('rxclar', { on: r.rxClar });
        panel.setKey('txclar', { on: r.txClar });
    }

    // The radio's meter scales: PO as a percent of the band's most power, Id to 25 A, Vd 10-16 V.
    function refreshTxMeters() {
        const raw = r.txMeterRaw;
        const clamp = x => Math.max(0, Math.min(1, x));
        panel.setTxMeter('PO', clamp(calibrateNumeric('PWR', num(raw.PO)) / 100));
        panel.setTxMeter('SWR', txMeterFraction('SWR', calibrateNumeric('SWR', num(raw.SWR))));
        panel.setTxMeter('ALC', clamp(calibrateNumeric('ALC', num(raw.ALC)) / 100));
        panel.setTxMeter('COMP', txMeterFraction('COMP', Math.max(0, Math.min(20, calibrateNumeric('Compression', num(raw.COMP))))));
        panel.setTxMeter('IDD', clamp(calibrateNumeric('IDD', num(raw.IDD)) / 25));
    }

    // ---- the scope ---------------------------------------------------------
    const scopeState = { A: '', B: '' };
    let noScope = false;   // the radio has none, so both panes say that
    const SCOPE_MSG = {
        streaming: null, connecting: 'Scope starting…', unconfigured: 'Scope switched off',
        disconnected: 'Radio not connected', blocked: 'The radio is not sending scope data',
        outofrange: 'This VFO is outside the scope span',
        noscope: 'No spectrum scope on this radio: try S-METER, below',
    };
    const WAITING_TEXT = 'Waiting for data';
    function refreshScopeLamp() {
        const sts = Object.values(scopeState);
        panel.setLamp('sdr', sts.includes('streaming') ? 'on' : sts.includes('connecting') ? 'warn'
            : sts.every(x => x === '' || x === 'unconfigured' || x === 'noscope') ? 'off' : 'bad');
    }
    // Without pseudo-dual the server tags everything 'A' and the sweep is
    // centred on the selected VFO, so it goes to the selected VFO's pane, and
    // the other pane says why it is empty.
    const paneFor = id => (pseudoDual ? id : r.sel);
    function showIdlePane() {
        if (pseudoDual || noScope) return;
        const other = r.sel === 'A' ? 'B' : 'A';
        panel.clearSpectrum(other);
        panel.setSpectrumSource({ label: 'SCOPE', status: 'The scope follows the selected VFO (pseudo-dual is off in Settings)' }, other);
    }
    // With cross-band watch off, a watch VFO on another band can only ever say
    // it is outside the scope span, so the spectrum shows the VFO you hear
    // instead (as pseudo-dual off does), and goes back to your own tab when the
    // bands meet or X-WATCH comes back on. Same-band watch reads the one
    // sweep, so it stays.
    const watchVfo = () => (r.sel === 'A' ? 'B' : 'A');
    const crossBand = () => pseudoDual && !!r.band.A && !!r.band.B && r.band.A !== r.band.B;
    const watchCollapsed = () => crossBand() && !r.xwatch && !noScope;
    // The VFO you are not hearing is refreshed only by the peeks, on one band
    // or two, one waterfall row each: its pane shows the trace alone.
    const watchPeeked = () => (pseudoDual ? watchVfo() : null);
    function collapseWatch() {
        if (!pseudoDual) return;
        for (const v of ['A', 'B']) panel.setWaterfall(v, v !== watchPeeked());
        const view = panel.spectrumView();
        if (watchCollapsed()) {
            if (!r.forcedView) {
                if (view !== r.sel) { r.forcedView = { was: view, now: r.sel }; panel.setSpectrumView(r.sel); }
            } else if (view === r.forcedView.now && view !== r.sel) {
                // Listening moved to the other VFO: follow it.
                r.forcedView.now = r.sel;
                panel.setSpectrumView(r.sel);
            }
            panel.clearSpectrum(watchVfo());
            panel.setSpectrumSource({ label: 'SCOPE', status: XWATCH_OFF_TEXT }, watchVfo());
        } else if (r.forcedView) {
            // Unless the operator has picked a tab since.
            if (view === r.forcedView.now) panel.setSpectrumView(r.forcedView.was);
            r.forcedView = null;
        }
    }
    function scopeStatus(id, st, detail) {
        const pane = paneFor(id);
        scopeState[pseudoDual ? id : 'A'] = st;
        refreshScopeLamp();
        const hadNoScope = noScope;
        noScope = st === 'noscope';
        if (noScope) {
            for (const v of ['A', 'B']) panel.setSpectrumSource({ label: 'SCOPE', status: SCOPE_MSG.noscope }, v);
            return;
        }
        if (hadNoScope) showIdlePane();
        // Out of the sweep with X-WATCH on, the next peek fills it.
        const text = watchCollapsed() && pane === watchVfo() ? XWATCH_OFF_TEXT
            : st === 'outofrange' && r.xwatch ? WAITING_TEXT
            : detail || (st in SCOPE_MSG ? SCOPE_MSG[st] : st);
        panel.setSpectrumSource({ label: 'SCOPE', status: text }, pane);
    }

    const spots = new SpectrumSpotList(list => panel.setSpots(list), { maxAgeMs: SPOT_MAX_AGE_MS, keep: SPOTS_KEPT });
    setInterval(() => spots.publish(), 60_000);

    // Amber, not the panel's own banner, which is transmit red. Clicks go through it.
    const emptyChannelNote = document.createElement('div');
    emptyChannelNote.id = 'emptyChannelNote';
    emptyChannelNote.setAttribute('role', 'alert');
    emptyChannelNote.style.cssText = 'display:none;position:fixed;top:8px;left:50%;transform:translateX(-50%);z-index:99999;' +
        'padding:8px 16px;border-radius:8px;background:#ffc107;color:#000;font:600 18px system-ui,sans-serif;' +
        'box-shadow:0 6px 24px rgba(0,0,0,.6);pointer-events:none';
    document.body.append(emptyChannelNote);

    // ---- S-meter history in the spectrum's place, on a radio with no scope --
    let sHistory = null;
    const sSlot = panel.screenSlot('smeter');
    if (sSlot) {
        const canvas = document.createElement('canvas');
        canvas.id = 'rpSMeterHistory';
        // Clear of the view tabs in the bottom corner.
        canvas.style.cssText = 'position:absolute;left:0;top:0;width:100%;height:calc(100% - 36px);display:block';
        canvas.setAttribute('role', 'img');
        canvas.setAttribute('aria-label', 'S-meter history: the last 60 seconds');
        sSlot.append(canvas);
        sHistory = new SMeterHistoryPanel(canvas.id, { windowMs: 60000, repeatMs: 500, fontPx: 16 });
    }
    const historyLive = () => sHistory?.setLive(r.catOn && !r.tx);

    // ---- one hub, one router ---------------------------------------------
    // The receiver-wide settings arrive as A and B with the same value (the
    // server mirrors them), so the A copy is the one read.
    const handlers = {
        CrossBandWatch: v => {
            r.xwatch = !!v?.enabled;
            r.xwatchSec = num(v?.intervalSeconds) || r.xwatchSec;
            panel.setKey('xwatch', { on: r.xwatch, sub: r.xwatch ? r.xwatchSec + ' s' : 'OFF' });
            collapseWatch();
            // Out of range says Waiting for data or not by X-WATCH, which can
            // arrive after it.
            for (const id of ['A', 'B']) if (scopeState[id] === 'outofrange') scopeStatus(id, 'outofrange');
        },
        IsConnected: v => {
            r.catOn = on(v);
            panel.setLamp('cat', r.catOn ? 'on' : 'bad');
            linkSays('connect', null);
            historyLive();
            showVfoKey();
            if (r.catOn) { linkSays('power', null); readPbt(); readModIn(); showMemMode(); }
            else forgetMemory();
        },
        // Connected, but with no frequency to give: the one shown is the last it had.
        EmptyMemoryChannel: v => {
            emptyChannelNote.textContent = on(v)
                ? 'The radio is on an empty memory channel. Choose another channel, or put the radio in VFO mode.' : '';
            emptyChannelNote.style.display = on(v) ? '' : 'none';
        },
        RadioPowerOn: v => {
            r.powerOn = on(v);
            disarmPower();
            refreshLink();
        },
        FrequencyA: v => { if (wheelHolds('A')) return; r.freq.A = num(v); panel.setFrequency('A', r.freq.A); checkBand('A'); refreshSeg('A'); },
        FrequencyB: v => { if (wheelHolds('B')) return; r.freq.B = num(v); panel.setFrequency('B', r.freq.B); checkBand('B'); refreshSeg('B'); },
        BandA: v => { if (v !== r.band.A) { r.band.A = v; panel.clearSpectrum('A'); } panel.setBand(r.band[r.sel]); refreshSeg('A'); collapseWatch(); },
        BandB: v => { if (v !== r.band.B) { r.band.B = v; panel.clearSpectrum('B'); } panel.setBand(r.band[r.sel]); refreshSeg('B'); collapseWatch(); },
        ModeA: v => { const m = String(v ?? ''), was = r.mode.A; if (m !== was && r.sel === 'A') readPbt(); r.mode.A = m; panel.setMode('A', MODE_LABEL[m] ?? m); refreshWidth('A'); showModIn(); modeWindows('A', was, m); },
        ModeB: v => { const m = String(v ?? ''), was = r.mode.B; if (m !== was && r.sel === 'B') readPbt(); r.mode.B = m; panel.setMode('B', MODE_LABEL[m] ?? m); refreshWidth('B'); showModIn(); modeWindows('B', was, m); },
        IfWidthA: v => { r.widthHz.A = v === '' || v == null ? null : num(v); refreshWidth('A'); },
        IfWidthB: v => { r.widthHz.B = v === '' || v == null ? null : num(v); refreshWidth('B'); },
        SelectedFilterA: v => { r.fil.A = String(v ?? ''); refreshKeys(); },
        SelectedFilterB: v => { r.fil.B = String(v ?? ''); refreshKeys(); },
        AgcA: v => { r.agcCode = String(v); r.agc = AGC[String(v)] ?? ''; refreshFlags(); },
        ActiveVfo: v => {
            const sel = num(v) === 1 ? 'B' : 'A';
            // Selected from somewhere else: the radio left memory mode there
            // too, and this page doesn't put it back.
            if (sel !== r.sel && !vfoBusy) { leaveMemory(r.sel); memKeep[sel] = null; }
            showSelected(sel);
        },
        IpoA: v => { r.preamp = String(v); refreshFlags(); },
        AttA: v => { r.att = String(v); refreshFlags(); },
        NbA: v => { r.nb = String(v); refreshFlags(); },
        NrA: v => { r.nr = String(v); refreshFlags(); },
        NrLevelA: v => { r.nrLevel = num(v); refreshRxKnobs(); },
        AutoNotchA: v => { r.anf = String(v); refreshFlags(); },
        ManualNotchA: v => { r.notch = String(v); refreshFlags(); },
        ManualNotchFreqA: v => { r.notchPos = num(v); refreshRxKnobs(); },
        ManualNotchWidthA: v => { r.notchWidth = num(v); refreshKeys(); refreshRxKnobs(); },
        ApfWidthA: v => { r.apf = num(v); refreshFlags(); },
        SplitMode: v => { r.split = num(v); panel.setSplit(r.split !== 0); panel.setKey('split', { on: r.split !== 0 }); showModIn(); },
        RxClarOn: v => { r.rxClar = on(v); refreshClar(); },
        TxClarOn: v => { r.txClar = on(v); refreshClar(); },
        ClarifierOffsetA: v => { r.clarHz.A = num(v); refreshClar(); },
        ClarifierOffsetB: v => { r.clarHz.B = num(v); refreshClar(); },
        IsTransmitting: v => { r.tx = on(v); panel.setTx(r.tx); panel.setKey('ptt', { tx: r.tx }); historyLive(); },
        ProcEnabled: v => { r.proc = on(v); panel.setKey('proc', { on: r.proc }); refreshSharedKnobs(); },
        MonitorOn: v => { r.moni = on(v); panel.setKey('moni', { on: r.moni }); },
        AtuEnabled: v => { r.atu = on(v); refreshAtu(); },
        AtuTuning: v => { r.atuTuning = on(v); if (r.atuTuning) disarmTune(); refreshAtu(); },
        AfGainA: v => { r.af = num(v); refreshRxKnobs(); },
        RfGainA: v => { r.rf = knobFrom('rf', num(v)); refreshRxKnobs(); },
        PbtInner: v => { r.pbtIn = knobFrom('pbtin', num(v)); refreshRxKnobs(); },
        PbtOuter: v => { r.pbtOut = knobFrom('pbtout', num(v)); refreshRxKnobs(); },
        SquelchA: v => { r.sql = knobFrom('sql', num(v)); refreshRxKnobs(); },
        CwPitch: v => { r.pitch = num(v); refreshSharedKnobs(); },
        CwSpeed: v => { r.speed = num(v); refreshSharedKnobs(); },
        Power: v => { r.power = num(v); refreshSharedKnobs(); },
        MicGain: v => { r.mic = num(v); refreshSharedKnobs(); },
        ProcLevel: v => { r.procl = num(v); refreshSharedKnobs(); },
        MonitorLevelA: v => { r.mon = num(v); refreshSharedKnobs(); },
        SMeterA: v => { panel.setSMeter(r.sel, calibrateNumeric('SMETER', num(v))); sHistory?.push(num(v)); },
        PowerMeter: v => { r.txMeterRaw.PO = typeof v === 'object' && v ? v.value : v; refreshTxMeters(); },
        SWRMeter: v => { r.txMeterRaw.SWR = v; refreshTxMeters(); },
        ALCMeter: v => { r.txMeterRaw.ALC = v; refreshTxMeters(); },
        CompressionMeter: v => { r.txMeterRaw.COMP = v; refreshTxMeters(); },
        IDDMeter: v => { r.txMeterRaw.IDD = v; refreshTxMeters(); },
        // Raw 0 is no reading; a Vd off the 10-16 V dial is a bad read.
        VDDMeter: v => {
            const raw = num(v);
            if (raw <= 0) return;
            const volts = calibrateNumeric('VPA', raw);
            if (volts >= 10 && volts <= 16) panel.setTxMeter('VDD', txMeterFraction('VDD', volts, { min: 10, max: 16 }));
        },
        SdrStatus: v => {
            const id = v?.sdrId;
            if (id !== 'A' && id !== 'B') return;
            scopeStatus(id, String(v.status ?? ''));
        },
        SdrError: v => {
            const id = v?.sdrId;
            if ((id === 'A' || id === 'B') && v.detail) scopeStatus(id, 'blocked', String(v.detail));
        },
        SpectrumUpdate: v => {
            const id = v?.sdrId;
            if ((id !== 'A' && id !== 'B') || !v.bins?.length) return;
            const pane = paneFor(id);
            const span = num(v.spanHz);
            const key = pseudoDual ? id : 'A';
            if (scopeState[key] !== 'streaming') { scopeState[key] = 'streaming'; refreshScopeLamp(); }
            // CENT: the sweep's own centre sits in the middle, in SSB 1.5 kHz
            // from the dial (scope-centre.js). FIX and the SCROLL modes: the
            // radio shows a range of its own, so it is drawn where it is and
            // the dial line moves across it, as on the radio's screen. Shifting
            // it to centre the dial left part of the pane flat (Paul VK2AHB,
            // D#51: the trace stopped at 14.100, the top of 20 m's fixed range).
            const mode = String(v.mode ?? 'CENT');
            const fixed = mode !== 'CENT' && mode !== '?';
            panel.setSpectrumSource({ label: fixed ? 'SCOPE ' + mode : 'SCOPE', spanHz: span, status: null }, pane);
            let bins = v.bins;
            const dial = r.freq[pane];
            const centre = num(v.centreHz);
            if (dial > 0 && centre > 0) {
                if (fixed) panel.setViewOffset(pane, centre - dial);
                else {
                    const off = scopeCentres[pane](dial, centre, span, Date.now());
                    panel.setViewOffset(pane, off);
                    bins = alignBins(bins, centre - dial - off, span);
                }
            }
            if (!specAway) panel.pushSpectrum(bins, pane);
        },
        DxSpot: sp => spots.add(sp),
        DxSpotsChanged: () => spots.load(),
        DxClusterStatus: v => {
            const st = String(v?.status ?? '').toLowerCase();
            panel.setLamp('dx', st === 'connected' ? 'on' : st === 'connecting' ? 'warn' : st === 'off' || !st ? 'off' : 'bad');
        },
    };

    loadFromBackend({ 'S-Meter': ['SMETER', 'SMETER_LABELS'] });
    spots.load();
    fetch('/api/dxcluster/status').then(x => (x.ok ? x.json() : null)).then(s => { if (s) handlers.DxClusterStatus(s); }).catch(() => {});
    showIdlePane();
    refreshLink();
    readPbt();

    const conn = cfg.conn ?? window.rwcHubConnection('/radioHub');
    conn.on('RadioStateUpdate', msg => {
        const fn = handlers[msg?.property];
        if (fn) try { fn(msg.value); } catch (e) { console.warn('radio panel:', msg.property, e); }
        win.onRadioState(msg);
    });
    if (cfg.voice) {
        // Right-click the VOICE key for the command list, with its Voice Setup
        // link, as on Classic's mic buttons (voice-control.js draws it). Not
        // while the key is held: a long touch is a hold, and the browser can
        // raise a context menu for it.
        const voiceKey = [...root.querySelectorAll('.rp-key')]
            .find(b => b.children[1]?.textContent === 'VOICE');
        voiceKey?.addEventListener('contextmenu', e => {
            e.preventDefault();
            if (!voiceKey.classList.contains('held')) window.iwcVoice?.help();
        });
        conn.on('VoiceStatusUpdate', showVoice);
        fetch('/api/voice/status').then(x => (x.ok ? x.json() : null)).then(s => { if (s) showVoice(s); }).catch(() => {});
    }
    conn.onreconnecting(() => panel.setLamp('cat', 'warn'));
    conn.onclose(() => panel.setLamp('cat', 'bad'));
    panel.setLamp('cat', 'warn');
    conn.start().catch(() => panel.setLamp('cat', 'bad'));
    // The scope tab chosen (VFO-A, VFO-B or Both), while the spectrum is the
    // view on screen and has not gone to its own window, which reports its own.
    reportSpectrumPanes(conn, () => {
        const on = !specAway && panel.screenView() === 'sdr';
        const v = panel.spectrumView();
        return { A: on && (v === 'A' || v === 'both'), B: on && (v === 'B' || v === 'both') };
    });

    addLoggerKeys(root, cfg.loggers ?? []);
    return panel;

    // The VOICE key follows the recogniser, as Classic's mic button does: lit
    // while listening or acting, red on an error, and what it heard underneath.
    function showVoice(st) {
        const heard = st.lastHeard ? String(st.lastHeard) : '';
        const short = heard.length > 14 ? heard.slice(0, 13) + '…' : heard;
        const title = st.state === 'Error' && st.errorMessage ? 'Voice error: ' + st.errorMessage
            : heard ? VOICE_TITLE + '\nLast heard: ' + heard : VOICE_TITLE;
        switch (st.state) {
            case 'Listening':    panel.setKey('voice', { on: true, sub: 'LISTENING', title }); break;
            case 'Heard':
            case 'Executing':    panel.setKey('voice', { on: true, sub: short, title }); break;
            case 'Unrecognised': panel.setKey('voice', { sub: '???', title }); break;
            case 'ConfirmNeeded': panel.setKey('voice', { on: true, sub: 'CONFIRM?', title: 'Say confirm to go ahead' }); break;
            case 'Error':        panel.setKey('voice', { tx: true, sub: 'ERROR', title }); break;
            case 'Idle':         panel.setKey('voice', { sub: '', title }); break;
        }
    }
}

// Logger buttons (Rick W2JAZ's idea in YWC, 2026-12-10): one lamp key per
// logger ticked Show in Application Setup > Logger Buttons, beside the lamps.
// /js/apps/logger-apps.js (loaded by the page) colours the lamp and opens
// the logger: green running, red not running, dark not set up.
const LOGGER_SHORT = { n1mm: 'N1MM', dxlab: 'DXLab', hrdlog: 'HRD', aclog: 'N3FJP' };
function addLoggerKeys(root, loggers) {
    const lamps = root.querySelector('.rp-lamps');
    if (!lamps) return;
    for (const { id, name } of loggers) {
        const b = document.createElement('button');
        b.type = 'button';
        b.className = 'rp-lampkey';
        b.dataset.loggerApp = id;
        b.dataset.loggerName = name;
        b.title = `Open ${name}`;
        b.setAttribute('aria-label', `Open ${name}`);
        const dot = document.createElement('span');
        dot.className = 'rp-lamp';
        b.append(dot, document.createTextNode(LOGGER_SHORT[id] ?? name));
        lamps.append(b);
    }
}
