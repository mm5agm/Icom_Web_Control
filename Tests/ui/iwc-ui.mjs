// Icom Web Control - browser checks for the pages and pop-outs
//
//   node Tests/ui/iwc-ui.mjs [--base http://localhost:8080] [--headed] [--only text]
//
// The app must already be running. Nothing here reaches the radio: every
// write is stubbed and recorded, and the mode / frequency the pages see comes
// from the test, not from the radio (see core/tests/ui/browser-harness.mjs).
// So it is safe to run with the radio connected, but it does not prove
// anything about CAT itself - only that the pages do the right thing with
// what the radio reports.

import { Browser, Suite, expect, sleep } from '../../core/tests/ui/browser-harness.mjs';

const args = process.argv.slice(2);
const arg = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : fallback; };
const BASE = arg('--base', 'http://localhost:8080').replace(/\/$/, '');
const ONLY = arg('--only', '');
const SETTLE = 2000 + 700; // core's MODE_SETTLE_MS, plus margin

const PAGES = [
    '/', '/About', '/feedback', '/ApplicationSetup', '/AudioFilter', '/Calibrations',
    '/Calibration/MeterCalibration',
    '/CwReader', '/CwSend', '/Diagnostics', '/DxSpots', '/Labels', '/Memories',
    '/Ports', '/RttyTuner', '/Settings', '/UserManual', '/radio', '/radio-s', '/controls', '/gauges', '/flexui',
    '/RadioSpectrum', '/RadioWindow?g=cw', '/RadioWindow?g=rtty', '/RadioWindow?g=mem',
    '/RadioWindow?g=meters', '/RadioWindow?g=rx', '/RadioWindow?g=catb',
];

const suite = new Suite(`Icom Web Control UI checks against ${BASE}`);
const test = (name, fn) => { if (!ONLY || name.toLowerCase().includes(ONLY.toLowerCase())) suite.test(name, fn); };

let browser;
const open = (path, opts) => browser.open(BASE + path, opts);
const modeA = (page, mode) => page.state('ModeA', mode);
const visible = (page, sel) => page.eval(`(() => { const e = document.querySelector(${JSON.stringify(sel)}); return !!e && !e.hidden && e.getClientRects().length > 0; })()`);
const text = (page, sel) => page.eval(`document.querySelector(${JSON.stringify(sel)})?.textContent ?? null`);

// Same-origin requests a page made that failed, minus ones that are about the
// radio's state rather than the page (a disconnected radio 5xx's some reads).
// KNOWN are faults that predate the pop-out work, reported as notes so a new
// one still fails. Remove a line when its fault is fixed.
const KNOWN = [
    // e.g. /^404 \/some\/old\.js/,   // why, and where it is tracked
];
const pageFaults = page => page.failed.filter(f => !/^5\d\d \/api\//.test(f) && !KNOWN.some(k => k.test(f)));
const knownFaults = page => [...new Set(page.failed.filter(f => KNOWN.some(k => k.test(f))))];

// ---------------------------------------------------------------- preflight

test('build serves the core modules and not the deleted local copies', async () => {
    const status = async p => (await fetch(BASE + p)).status;
    for (const p of ['/js/hub/hub-connection.js', '/js/dx/dx-spots-panel.js', '/js/popout/popout-mode-pause.js', '/js/modes/mode-panel-guard.js']) {
        expect(await status(p) === 200, `${p} is not served - is the app built from this branch?`);
    }
    for (const p of ['/js/ui/hub-connection.js', '/js/ui/dx-spots-panel.js']) {
        expect(await status(p) === 404, `${p} is still served - the app is running an older build`);
    }
});

test('/CwSend: the Break-in list sets the radio, follows it, and never sends', async () => {
    const page = await open('/CwSend');
    try {
        const value = () => page.eval(`document.getElementById('cwSendBreakInSelect').value`);
        await page.state('CwBreakIn', '0');
        expect(await value() === '0', 'does not follow the radio');
        await page.clearWrites();
        await page.eval(`(() => { const s = document.getElementById('cwSendBreakInSelect'); s.value = '1'; s.dispatchEvent(new Event('change')); })()`);
        await page.waitFor(`document.getElementById('cwSendBanner').hidden`, { what: 'the break-in-off banner going' });
        const ws = await page.writes();
        expect(ws.length === 1 && ws[0].path === '/api/cat/cw/breakin' && ws[0].body.mode === '1', `wrote ${JSON.stringify(ws)}`);
        expect(await value() === '1', 'the list went back');
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- every page

for (const path of PAGES) {
    test(`page loads cleanly: ${path}`, async note => {
        const page = await open(path, { settleMs: 2500 });
        try {
            const faults = pageFaults(page);
            for (const k of knownFaults(page)) note(`known, older than this branch: ${k}`);
            expect(faults.length === 0, `failed requests:\n${faults.join('\n')}`);
            expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
            const hub = await page.eval('({ started: __rwcTest.started, errors: __rwcTest.startErrors, handlers: __rwcTest.handlers.length })');
            expect(hub.errors.length === 0, `hub failed to start: ${hub.errors.join('; ')}`);
            if (hub.handlers && !hub.started) note('registered hub handlers but the hub had not connected after 2.5 s');
            const writes = await page.writes();
            if (writes.length) note(`writes on load (stubbed): ${writes.map(w => `${w.method} ${w.path}`).join(', ')}`);
            if (page.consoleErrors.length) note(`console errors: ${page.consoleErrors.slice(0, 3).join(' | ')}`);
        } finally { await page.close(); }
    });
}

test('Calibrations page shows the tables, not its loading text', async () => {
    const page = await open('/Calibrations');
    try {
        await page.waitFor(`!document.getElementById('calibration-app').textContent.includes('Loading')`,
            { timeoutMs: 5000, what: 'calibration-editor.js to replace the loading text' });
        const t = await text(page, '#calibration-app');
        expect(!t.includes('Failed'), `the page says: ${t.slice(0, 120)}`);
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- pop-outs

async function modePopoutChecks({ path, pausedSel, announceSel, name, good, bad, note }) {
    const page = await open(path);
    try {
        await modeA(page, good);
        await page.waitFor(`document.querySelector(${JSON.stringify(pausedSel)}).hidden`, { what: `${name} running in ${good}` });

        // A blip out and straight back never pauses it.
        await modeA(page, bad);
        await sleep(400);
        await modeA(page, good);
        await sleep(SETTLE);
        expect(!(await visible(page, pausedSel)), `${name} paused after a 400 ms blip to ${bad}`);

        // Settled in the wrong mode: pauses, says why, and says so aloud.
        await page.clearWrites();
        await modeA(page, bad);
        await sleep(1000);
        expect(!(await visible(page, pausedSel)), `${name} paused before the settle time`);
        await sleep(SETTLE - 1000);
        expect(await visible(page, pausedSel), `${name} did not pause after ${bad} settled`);
        const why = await text(page, pausedSel);
        expect(why.includes(bad), `paused text does not name ${bad}: "${why}"`);
        await page.waitFor(`document.querySelector(${JSON.stringify(announceSel)}).textContent === ${JSON.stringify(`${name} paused, mode is now ${bad}`)}`,
            { timeoutMs: 2000, what: 'pause announcement' });
        const onPause = await page.writes();

        // Back in its mode: running again at once, no settle wait.
        await page.clearWrites();
        await modeA(page, good);
        await sleep(300);
        expect(!(await visible(page, pausedSel)), `${name} did not resume at once on ${good}`);
        await page.waitFor(`document.querySelector(${JSON.stringify(announceSel)}).textContent === ${JSON.stringify(`${name} running again`)}`,
            { timeoutMs: 2000, what: 'resume announcement' });
        const onResume = await page.writes();

        expect(page.exceptions.length === 0, `exceptions: ${page.exceptions.join('; ')}`);
        return { onPause, onResume };
    } finally { await page.close(); }
}

test('CW Reader pop-out pauses outside CW and resumes in CW', async note => {
    await modePopoutChecks({ path: '/CwReader', pausedSel: '#cwReaderPaused', announceSel: '#cwReaderAnnounce',
        name: 'CW reader', good: 'CW-U', bad: 'USB', note });
});

test('RTTY Tuner pop-out pauses outside RTTY/DATA/SSB and resumes', async note => {
    const { onPause, onResume } = await modePopoutChecks({ path: '/RttyTuner', pausedSel: '#rttyTunerPaused', announceSel: '#rttyTunerAnnounce',
        name: 'RTTY panel', good: 'RTTY-L', bad: 'CW-U', note });
    expect(onPause.some(w => /\/api\/rtty\/tuner\/stop/.test(w.path)), `no tuner stop sent on pause (sent: ${onPause.map(w => w.path).join(', ') || 'nothing'})`);
    expect(onResume.some(w => /\/api\/rtty\/tuner\/start/.test(w.path)), `no tuner start sent on resume (sent: ${onResume.map(w => w.path).join(', ') || 'nothing'})`);
});

test('RTTY Tuner pop-out stays running in every mode it belongs to', async () => {
    const page = await open('/RttyTuner');
    try {
        for (const m of ['RTTY-L', 'RTTY-U', 'DATA-L', 'DATA-U', 'PSK', 'LSB', 'USB']) {
            await modeA(page, m);
        }
        await sleep(SETTLE);
        expect(!(await visible(page, '#rttyTunerPaused')), 'paused in one of its own modes');
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- main page dialogs

// DEEP's list of every station in the passband. The server is faked, so this
// is about the page: a line is asked for by its id, the list gives way to the
// text, and CW Send opens beside it without taking the keyboard or sending.
const fakeStations = state => `(() => {
    const line = (id, freqHz, text) => ({ id, freqHz, toneHz: 600, snrDb: 12, wpm: 22, text, quiet: false, sending: id === 7 });
    __rwcTest.getOverrides['/api/cw/poll'] = {
        running: true, audioDevicesOpen: true, cursor: 0, text: '', pitchHz: 600, filterWidthHz: 3000, mode: 'CW-U',
        decoder: 'deep', deep: { problem: null, keepingUp: true },
        allStations: { state: '${state}', limited: false, stations: '${state}' !== 'list' ? [] : [
            line(7, 14024100, 'CQ CQ DE AA9ZZZ AA9ZZZ K '.repeat(12)), line(3, 14025310, 'TU 5NN')] } };
})()`;

test('Index: a station chosen from the CW reader\'s list opens CW Send beside it, and sends nothing', async () => {
    const page = await open('/', { settleMs: 2500 });
    try {
        await modeA(page, 'CW-U');
        await sleep(SETTLE);
        await page.eval(fakeStations('list'));
        await page.eval(`document.getElementById('cwReaderDialog').open || window.cwReaderPanel.toggle()`);
        await page.eval(`document.getElementById('cwReaderDeepBtn').click()`);
        await page.waitFor(`document.querySelectorAll('#cwReaderStationLines .cwr-stn').length === 2`, { what: 'two station lines' });
        const box = await page.eval(`(() => {
            const r = s => { const b = document.querySelector(s).getBoundingClientRect(); return { l: b.left, r: b.right, h: b.height }; };
            const stn = '#cwReaderStationLines .cwr-stn';
            return { long: r(stn + ':nth-child(1)'), short: r(stn + ':nth-child(2)'), tail: r(stn + ':nth-child(1) .cwr-stn-tail'),
                     longText: r(stn + ':nth-child(1) .cwr-stn-tail > span'), shortTail: r(stn + ':nth-child(2) .cwr-stn-tail'),
                     shortText: r(stn + ':nth-child(2) .cwr-stn-tail > span') };
        })()`);
        expect(Math.abs(box.long.h - box.short.h) < 1, `a long line is taller: ${JSON.stringify(box)}`);
        expect(Math.abs(box.longText.r - box.tail.r) < 2, `the newest text is out of sight: ${JSON.stringify(box)}`);
        expect(Math.abs(box.shortText.l - box.shortTail.l) < 2, `short text is not at the left: ${JSON.stringify(box)}`);

        const look = await page.eval(`[...document.querySelectorAll('#cwReaderStationLines .cwr-stn')].map(b => ({
            dot: getComputedStyle(b.querySelector('.cwr-stn-now')).backgroundColor, dim: +getComputedStyle(b).opacity,
            snr: b.querySelector('.cwr-stn-snr').textContent, bar: getComputedStyle(b.querySelector('.cwr-stn-snr')).backgroundSize }))`);
        expect(look[0].dot === 'rgb(61, 220, 106)' && look[0].dim === 1 && look[1].dot !== look[0].dot && look[1].dim < 1,
            `the station sending does not stand out: ${JSON.stringify(look)}`);
        expect(look[0].snr === '12 dB' && look[0].bar.startsWith('48%'), `no strength: ${JSON.stringify(look)}`);

        // The harness answers a write with {}; this one needs the server's yes.
        await page.eval(`(() => { const f = window.fetch; window.fetch = async (u, i) => {
            const r = await f(u, i);
            return String(u).startsWith('/api/cw/allstations/select') ? new Response(JSON.stringify({ ok: true, message: 'Tuned.',
                allStations: { state: 'one', limited: false, stations: [] } })) : r; }; })()`);
        await page.clearWrites();
        await page.eval(fakeStations('one'));
        await page.eval(`(() => { const b = document.querySelectorAll('#cwReaderStationLines .cwr-stn')[1]; b.focus(); b.click(); })()`);
        await page.waitFor(`document.getElementById('cwReaderStations').hidden && !document.getElementById('cwReaderOut').hidden`, { what: 'the text back' });
        await page.waitFor(`document.getElementById('cwReaderAllBtn').textContent === 'Back to all stations'`, { what: 'the way back' });
        const asked = (await page.writes()).filter(w => w.path.startsWith('/api/cw/allstations/')).map(w => w.path);
        expect(asked.join() === '/api/cw/allstations/select?id=3', `asked: ${asked}`);
        const send = `document.getElementById('cwSendDialog')`;
        await page.waitFor(`${send}.open`, { what: 'CW Send open' });
        expect(await page.eval(`document.activeElement.id`) === 'cwReaderOut', 'the keyboard is not on the text');
        // Beside it, not over it: both have to be read at once.
        const at = await page.eval(`['cwReaderDialog', 'cwSendDialog'].map(id => { const b = document.getElementById(id).getBoundingClientRect();
            return { l: b.left, r: b.right, t: b.top, b: b.bottom }; }).concat({ w: innerWidth, h: innerHeight })`);
        const [rd, sd, win] = at;
        expect(sd.l >= rd.r || sd.r <= rd.l || sd.t >= rd.b || sd.b <= rd.t, `CW Send covers the reader: ${JSON.stringify(at)}`);
        expect(await page.eval(`(() => { const d = document.getElementById('cwReaderDialog'); return d.scrollWidth <= d.clientWidth; })()`), 'the reader is wider than its box');
        expect([rd, sd].every(b => b.l >= 0 && b.t >= 0 && b.r <= win.w), `a box is off the window: ${JSON.stringify(at)}`);

        // The same from the reader's own window, which tells this page.
        await page.eval(`${send}.close()`);
        await page.eval(`new BroadcastChannel('iwc-cw-station').postMessage({})`);
        await page.waitFor(`${send}.open`, { what: 'CW Send open for the pop-out' });
        const sent = (await page.writes()).filter(w => /\/cw\/send|\/tx|ptt|keyer/i.test(w.path));
        expect(sent.length === 0, `something was sent: ${JSON.stringify(sent)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('Index: M1 to M5 in CW Send send their text once, with the callsign filled in', async () => {
    const page = await open('/', { settleMs: 2500 });
    try {
        await modeA(page, 'CW-U');
        await sleep(SETTLE);
        await page.eval(`__rwcTest.getOverrides['/api/cat/cw/memories'] = { messages: ['CQ DE {CALL} K', 'TU 73', '', 'UR 5NN', 'DE {CALL}'], callsign: 'AA9ZZZ' }`);
        await page.eval(`window.cwSendPanel.show()`);
        await page.waitFor(`document.getElementById('cwSendMem1').textContent === 'M1 CQ DE AA9ZZZ K'`, { what: 'M1 with its text' });
        expect(await page.eval(`document.getElementById('cwSendMem3').disabled`), 'an empty message can be pressed');
        const wide = await page.eval(`(() => { const d = document.getElementById('cwSendDialog').getBoundingClientRect();
            return [1, 2, 3, 4, 5].every(n => { const b = document.getElementById('cwSendMem' + n).getBoundingClientRect(); return b.width > 60 && b.right <= d.right; }); })()`);
        expect(wide, 'the five keys do not fit the panel');
        await page.clearWrites();
        // Every write is held back by the harness: nothing reaches a radio.
        await page.eval(`document.getElementById('cwSendMem5').click()`);
        await page.waitFor(`document.querySelectorAll('#cwSendLog .cws-line').length === 1`, { what: 'the line in the log' });
        await page.waitFor(`__rwcTest.writes.some(w => w.path === '/api/cat/cw/send')`, { what: 'the text handed to the server' });
        const text = await page.eval(`document.querySelector('#cwSendLog .cws-text').textContent`);
        expect(text === 'DE AA9ZZZ', `sent: ${text}`);
        const writes = await page.writes();
        expect(writes.some(w => JSON.stringify(w).includes('AA9ZZZ')), `nothing asked to be sent: ${JSON.stringify(writes)}`);
        expect(!JSON.stringify(writes).includes('CALL'), `the placeholder went out: ${JSON.stringify(writes)}`);
        await page.eval(`window.cwSendPanel.stop()`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('Index: CW reader dialog closes when the mode settles outside CW, not on a blip', async () => {
    const page = await open('/', { settleMs: 2500 });
    try {
        await modeA(page, 'CW-U');
        await sleep(SETTLE);
        await page.eval(`document.getElementById('cwReaderDialog').open || window.cwReaderPanel.toggle()`);
        await page.waitFor(`document.getElementById('cwReaderDialog').open`, { what: 'CW reader dialog open' });

        await modeA(page, 'USB'); await sleep(400); await modeA(page, 'CW-U');
        await sleep(SETTLE);
        expect(await page.eval(`document.getElementById('cwReaderDialog').open`), 'closed on a 400 ms blip');

        await modeA(page, 'USB');
        await sleep(SETTLE);
        expect(!(await page.eval(`document.getElementById('cwReaderDialog').open`)), 'still open after USB settled');
    } finally { await page.close(); }
});

test('Index: RTTY tuner dialog closes when the mode settles in CW, stays in USB', async () => {
    const page = await open('/', { settleMs: 2500 });
    try {
        await modeA(page, 'RTTY-L');
        await sleep(SETTLE);
        await page.eval(`document.getElementById('rttyTunerDialog').open || window.rttyTuner.toggle()`);
        await page.waitFor(`document.getElementById('rttyTunerDialog').open`, { what: 'RTTY tuner dialog open' });

        await modeA(page, 'USB');
        await sleep(SETTLE);
        expect(await page.eval(`document.getElementById('rttyTunerDialog').open`), 'closed in USB, where it belongs');

        await modeA(page, 'CW-U');
        await sleep(SETTLE);
        expect(!(await page.eval(`document.getElementById('rttyTunerDialog').open`)), 'still open after CW settled');
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- DX spots

const SPOT_HZ = 14_025_000;    // CW in every region's band plan
const SPOT = { callsign: 'T3ST', frequencyHz: SPOT_HZ, spotter: 'MM5AGM', comment: 'ui test', receivedUtc: new Date().toISOString(), isWatched: false };
const freqWrites = ws => ws.filter(w => w.path.startsWith('/api/cat/frequency/a'));
const modeWrites = ws => ws.filter(w => w.path.startsWith('/api/cat/mode/a'));

async function indexWithSpot() {
    const page = await open('/', { settleMs: 2500, before: `try { localStorage.setItem('dxOnlyWatched', '0'); } catch {}` });
    await page.eval(`(() => {
        window.dxOnlyWatched = false;
        window.dxSpotsPanel.setVfoFrequency(14_200_000);
        window.dxSpotsPanel.addSpot(${JSON.stringify(SPOT)});
        window.dxSpotsPanel.show();
    })()`);
    await page.waitFor(`document.getElementById('dxSpotsDialog').open && document.querySelector('#dxSpotsTbody tr[data-hz="${SPOT_HZ}"]')`, { what: 'test spot row' });
    // The start-up overlay covers the whole page, and on this app it waits up
    // to 12 s for the first scope sweep - well past the settle time - so a
    // click before it goes lands on the overlay, not the dialog.
    await page.waitFor(`getComputedStyle(document.getElementById('initOverlay')).display === 'none'`,
        { timeoutMs: 16000, what: 'start-up overlay gone' });
    return page;
}

test('Index: DX Spots opens on screen the first time, with no saved place', async () => {
    const page = await open('/', { settleMs: 2500, before: `try { localStorage.removeItem('dxSpotsPanel'); } catch {}` });
    try {
        await page.eval(`window.dxSpotsPanel.show()`);
        const r = await page.eval(`(() => { const r = document.getElementById('dxSpotsDialog').getBoundingClientRect();
            return { top: Math.round(r.top), bottom: Math.round(r.bottom), vh: innerHeight, page: document.documentElement.scrollHeight }; })()`);
        expect(r.top >= 0 && r.top < r.vh - 40,
            `the dialog's top is at ${r.top} px in a ${r.vh} px window (page ${r.page} px tall) - the operator sees nothing open`);
    } finally { await page.close(); }
});

for (const auto of [true, false]) {
    test(`Index: clicking a DX spot ${auto ? 'changes' : 'does not change'} mode with auto-mode ${auto ? 'ON' : 'OFF'}`, async () => {
        const page = await indexWithSpot();
        try {
            await page.eval(`window.iwcAutoModeChangeOnTune = ${auto}`);
            await page.clearWrites();
            await page.click(`#dxSpotsTbody tr[data-hz="${SPOT_HZ}"]`);
            await sleep(500);
            const ws = await page.writes();
            const f = freqWrites(ws);
            expect(f.length === 1 && f[0].body.frequencyHz === SPOT_HZ, `expected one frequency write of ${SPOT_HZ}, got ${JSON.stringify(f)}`);
            const m = modeWrites(ws);
            if (auto) expect(m.length === 1 && m[0].body.mode === '3', `expected one mode write of CW-U ("3"), got ${JSON.stringify(m)}`);
            else expect(m.length === 0, `mode written with auto-mode off: ${JSON.stringify(m)}`);
        } finally { await page.close(); }
    });
}

for (const auto of [true, false]) {
    test(`DxSpots pop-out: clicking a spot ${auto ? 'changes' : 'does not change'} mode with auto-mode ${auto ? 'ON' : 'OFF'}`, async () => {
        const before = `
            try { localStorage.setItem('dxOnlyWatched', '0'); } catch {}
            __rwcTest.getOverrides['/api/dxcluster/spots'] = [${JSON.stringify(SPOT)}];
            __rwcTest.getOverrides['/DxSpots?handler=AutoMode'] = { autoModeChangeOnTune: ${auto} };`;
        const page = await open('/DxSpots', { before });
        try {
            await page.state('FrequencyA', 14_200_000);
            await page.waitFor(`document.querySelector('#dxSpotsTbody tr[data-hz="${SPOT_HZ}"]')`, { what: 'test spot row' });
            await page.clearWrites();
            await page.click(`#dxSpotsTbody tr[data-hz="${SPOT_HZ}"]`);
            await sleep(800);
            const ws = await page.writes();
            const f = freqWrites(ws);
            expect(f.length === 1 && f[0].body.frequencyHz === SPOT_HZ, `expected one frequency write of ${SPOT_HZ}, got ${JSON.stringify(f)}`);
            const m = modeWrites(ws);
            if (auto) expect(m.length === 1 && m[0].body.mode === '3', `expected one mode write of CW-U ("3"), got ${JSON.stringify(m)}`);
            else expect(m.length === 0, `mode written with auto-mode off: ${JSON.stringify(m)}`);
        } finally { await page.close(); }
    });
}

test('DxSpots pop-out shows a spot pushed over the hub', async () => {
    const page = await open('/DxSpots', { before: `__rwcTest.getOverrides['/api/dxcluster/spots'] = [];` });
    try {
        await page.state('FrequencyA', 14_200_000);
        await page.state('DxSpot', { ...SPOT, callsign: 'T3ST2', frequencyHz: 14_030_000 });
        await page.waitFor(`document.querySelector('#dxSpotsTbody tr[data-hz="14030000"]')`, { timeoutMs: 3000, what: 'pushed spot row' });
    } finally { await page.close(); }
});

// Reverse Beacon Network strip (core/js/dx/rbn-bar.js). The state is faked and
// the save is stubbed, so the app never connects to the network here.
const RBN_STATE = { enabled: true, continent: '', continentOfSkimmer: false, wwaOnly: false, nearMiles: 0, grid: '',
    callsign: 'AA9ZZZ', suggestedGrid: 'AB12', status: 'connected', detail: '', nearSkimmers: 0, knownSkimmers: 0 };
const rbnOpen = (path, state = {}) => open(path, { settleMs: 1500, before: `
    try { localStorage.setItem('dxOnlyWatched', '0'); localStorage.removeItem('rbnOnSpectrum'); } catch {}
    __rwcTest.getOverrides['/api/dxcluster/spots'] = [];
    __rwcTest.getOverrides['/api/dxcluster/rbn'] = ${JSON.stringify({ ...RBN_STATE, ...state })};` });

test('DxSpots pop-out: the RBN filters show only with RBN spots on', async () => {
    for (const enabled of [false, true]) {
        const page = await rbnOpen('/DxSpots', { enabled });
        try {
            await page.waitFor(`document.getElementById('rbnEnabledChk')?.checked === ${enabled}`, { what: 'the RBN switch' });
            const shown = await page.eval(`document.getElementById('rbnFilters').getClientRects().length > 0`);
            expect(shown === enabled, `switch ${enabled}, filters shown ${shown}`);
        } finally { await page.close(); }
    }
});

test('DxSpots pop-out: Near me saves the distance and the grid square WSJT-X gave', async () => {
    const page = await rbnOpen('/DxSpots');
    try {
        await page.waitFor(`document.getElementById('rbnEnabledChk')?.checked`, { what: 'the RBN switch' });
        await page.clearWrites();
        await page.click('#rbnNearChk');
        await page.waitFor(`__rwcTest.writes.length > 0`, { what: 'the save' });
        const w = (await page.writes()).filter(x => x.path === '/api/dxcluster/rbn');
        expect(w.length === 1 && w[0].method === 'PUT' && w[0].body.enabled && w[0].body.nearMiles === 100 && w[0].body.grid === 'AB12',
            `saved ${JSON.stringify(w)}`);
    } finally { await page.close(); }
});

test('DxSpots pop-out marks an RBN spot and keeps it apart from a cluster one', async () => {
    const page = await rbnOpen('/DxSpots');
    try {
        await page.state('FrequencyA', 14_200_000);
        await page.state('DxSpot', SPOT);
        await page.state('DxSpot', { ...SPOT, isRbn: true, spotter: 'AA9YYY-#' });
        await page.waitFor(`document.querySelectorAll('#dxSpotsTbody tr[data-hz="${SPOT_HZ}"]').length === 2`, { timeoutMs: 3000, what: 'both spots' });
        const tags = await page.eval(`[...document.querySelectorAll('#dxSpotsTbody tr[data-hz="${SPOT_HZ}"]')].filter(r => /RBN/.test(r.textContent)).length`);
        expect(tags === 1, `${tags} rows say RBN`);
    } finally { await page.close(); }
});

// Classic draws its labels on a canvas, the pop-out as elements: read both.
for (const path of ['/', '/RadioSpectrum'])
    test(`${path}: RBN spots are drawn on the spectrum, and go when switched off`, async () => {
        const spot = (call, hz, extra) => ({ ...SPOT, callsign: call, frequencyHz: hz, ...extra });
        const page = await open(path, { settleMs: path === '/' ? 2500 : 1500, before: `
            try { localStorage.setItem('dxOnlyWatched', '0'); localStorage.removeItem('rbnOnSpectrum'); } catch {}
            __rwcTest.getOverrides['/api/dxcluster/spots'] = ${JSON.stringify([spot('T3ST1', 14_070_000), spot('T3ST2', 14_080_000, { isRbn: true })])};
            window.__text = new Set();
            const ft = CanvasRenderingContext2D.prototype.fillText;
            CanvasRenderingContext2D.prototype.fillText = function (t, ...a) { window.__text.add(String(t)); return ft.call(this, t, ...a); };` });
        try {
            await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the spectrum hub handler' });
            await page.state('FrequencyA', 14_074_000);
            const seen = async () => {
                await page.eval(`window.__text.clear()`);
                await page.state('SdrStatus', { sdrId: 'A', status: 'streaming' });
                await page.state('SpectrumUpdate', { sdrId: 'A', bins: Array.from({ length: 475 }, () => -110), centreHz: 14_074_000, spanHz: 50_000, mode: 'Center' });
                await sleep(400);
                return page.eval(`['T3ST1', 'T3ST2'].filter(c => window.__text.has(c) || [...document.querySelectorAll('.rp-spectrum *')].some(e => e.textContent.trim().startsWith(c))).join()`);
            };
            const on = await seen();
            expect(on === 'T3ST1,T3ST2', `with RBN on the spectrum it drew "${on}"`);
            await page.eval(`import('/js/dx/rbn-spots.js').then(m => m.setRbnOnSpectrum(false))`);
            const off = await seen();
            expect(off === 'T3ST1', `switched off, it drew "${off}"`);
        } finally { await page.close(); }
    });

// The "set it up" pop-outs (core/js/dialogs/feature-setup.js). State is
// faked, so no test reads or writes the real settings.
const FS_STATE = {
    dxCluster: { enabled: false, host: '', port: 7300, callsign: '' },
    cwAudio: { rxDevice: 'Line (USB AUDIO  CODEC)', devices: [
        { key: 'Microphone (Webcam)', name: 'Microphone (Webcam)', likelyRadio: false },
        { key: 'Line (USB AUDIO  CODEC)', name: 'Line (USB AUDIO  CODEC)', likelyRadio: true },
    ] },
};
const fsOpen = path => open(path, { settleMs: 1500, before: `__rwcTest.getOverrides['/api/feature-setup/state'] = ${JSON.stringify(FS_STATE)};` });

for (const path of ['/', '/CwReader', '/DxSpots'])
    test(`${path}: provides the CW audio and DX cluster set-up pop-outs`, async () => {
        const page = await fsOpen(path);
        try {
            await page.waitFor(`!!window.radioFeatureSetup`, { timeoutMs: 8000, what: 'window.radioFeatureSetup' });
            expect(await page.eval(`radioFeatureSetup.provides('cw-audio') && radioFeatureSetup.provides('dx-cluster')`), 'a pop-out is missing');
        } finally { await page.close(); }
    });

test('CW audio pop-out: shows the current device, saves only the one picked', async () => {
    const page = await fsOpen('/CwReader');
    try {
        await page.waitFor(`!!window.radioFeatureSetup`, { timeoutMs: 8000, what: 'window.radioFeatureSetup' });
        await page.eval(`radioFeatureSetup.open('cw-audio')`);
        await page.waitFor(`document.getElementById('featureSetupDialog')?.open`, { what: 'the dialog' });
        const sel = await page.eval(`(() => { const s = document.getElementById('fsCwRx'); return { v: s.value, opts: [...s.options].map(o => o.textContent) }; })()`);
        expect(sel.v === 'Line (USB AUDIO  CODEC)', `selected "${sel.v}"`);
        expect(sel.opts.some(t => /CODEC\) \(looks like the radio\)/.test(t)), `options ${JSON.stringify(sel.opts)}`);
        await page.eval(`(() => { const s = document.getElementById('fsCwRx'); s.value = 'Microphone (Webcam)'; document.getElementById('featureSetupSave').click(); })()`);
        await page.waitFor(`__rwcTest.writes.length > 0`, { what: 'the save' });
        // Only the pop-out's own writes: the main page may also send a
        // load-time voice nudge-step sync (tuning-step.js), which is not ours.
        const w = (await page.writes()).filter(x => x.path.startsWith('/api/feature-setup/'));
        expect(w.length === 1 && w[0].path === '/api/feature-setup/audio-rx' && w[0].body.device === 'Microphone (Webcam)', `wrote ${JSON.stringify(w)}`);
    } finally { await page.close(); }
});

test('DX cluster pop-out: saves the four cluster fields', async () => {
    const page = await fsOpen('/');
    try {
        await page.waitFor(`!!window.radioFeatureSetup`, { timeoutMs: 8000, what: 'window.radioFeatureSetup' });
        await page.eval(`radioFeatureSetup.open('dx-cluster')`);
        await page.waitFor(`document.getElementById('featureSetupDialog')?.open`, { what: 'the dialog' });
        await page.eval(`(() => {
            document.getElementById('fsDxHost').value = 'dx.example.org';
            document.getElementById('fsDxCall').value = 'n0call';
            document.getElementById('featureSetupSave').click();
        })()`);
        await page.waitFor(`__rwcTest.writes.length > 0`, { what: 'the save' });
        // Only the pop-out's own writes: the main page may also send a
        // load-time voice nudge-step sync (tuning-step.js), which is not ours.
        const w = (await page.writes()).filter(x => x.path.startsWith('/api/feature-setup/'));
        expect(w.length === 1 && w[0].path === '/api/feature-setup/dx-cluster'
            && JSON.stringify(w[0].body) === JSON.stringify({ enabled: true, host: 'dx.example.org', port: 7300, callsign: 'n0call' }),
            `wrote ${JSON.stringify(w)}`);
    } finally { await page.close(); }
});

// Diagnostics "Start fresh test log": the mark goes to the server (stubbed
// here), the download links point at the log endpoint.
test('/Diagnostics: Start fresh test log marks the log, the download links fetch it', async () => {
    const page = await open('/Diagnostics', { settleMs: 1500 });
    try {
        const links = await page.eval(`[...document.querySelectorAll('a[href^="/api/diagnostics/log"]')].map(a => a.getAttribute('href'))`);
        expect(links.includes('/api/diagnostics/log') && links.includes('/api/diagnostics/log?full=true'), `links ${JSON.stringify(links)}`);
        await page.eval(`document.getElementById('diag-mark-log').click()`);
        await page.waitFor(`__rwcTest.writes.length > 0`, { what: 'the mark' });
        const w = await page.writes();
        expect(w.length === 1 && w[0].method === 'POST' && w[0].path === '/api/diagnostics/log/mark', `wrote ${JSON.stringify(w)}`);
        await page.waitFor(`/Fresh capture started/.test(document.getElementById('diag-mark-result').textContent)`, { what: 'the confirmation' });
    } finally { await page.close(); }
});

const dialogPos = page => page.eval(`(() => { const r = document.getElementById('dxSpotsDialog').getBoundingClientRect(); return { x: r.left, y: r.top }; })()`);
const allBands = page => page.eval(`document.getElementById('dxSpotsAllBandsChk').checked`);

test('Index: All bands switch toggles from its input and its label', async () => {
    const page = await indexWithSpot();
    try {
        const was = await allBands(page);
        await page.click('#dxSpotsAllBandsChk');
        expect(await allBands(page) === !was, 'clicking the switch itself did not toggle it');
        await page.click('label[for="dxSpotsAllBandsChk"]');
        expect(await allBands(page) === was, 'clicking the label did not toggle it');
    } finally { await page.close(); }
});

test('Index: a click on the All bands switch padding toggles it and does not drag', async note => {
    const page = await indexWithSpot();
    try {
        // A point inside the switch's div that is the div itself, not the
        // input or the label - the gap the README "Fixed since" row is about.
        const pt = await page.eval(`(() => {
            const div = document.getElementById('dxSpotsAllBandsChk').closest('.form-switch');
            const r = div.getBoundingClientRect();
            for (let y = r.top + 1; y < r.bottom; y += 2)
                for (let x = r.left + 1; x < r.right; x += 2)
                    if (document.elementFromPoint(x, y) === div) return { x, y };
            return null;
        })()`);
        if (!pt) { note('the switch div has no bare padding to click - every point is the input or label'); return; }
        const pos0 = await dialogPos(page);
        const was = await allBands(page);
        await page.drag(pt, { x: pt.x + 3, y: pt.y + 2 }, 2);   // a click with the slight wobble a real hand has
        const pos1 = await dialogPos(page);
        expect(Math.abs(pos1.x - pos0.x) < 1 && Math.abs(pos1.y - pos0.y) < 1, `the dialog moved by ${pos1.x - pos0.x}, ${pos1.y - pos0.y}`);
        expect(await allBands(page) === !was, `a click at (${pt.x}, ${pt.y}) on the switch padding did not toggle it`);
    } finally { await page.close(); }
});

// Keyboard shortcuts. Keys go in as keydown events on the document, which is
// what the shortcut listener sees; every write is stubbed.
const press = (page, key, code, mods = {}) => page.eval(`document.dispatchEvent(new KeyboardEvent('keydown',
    ${JSON.stringify({ key, code, bubbles: true, cancelable: true, ...mods })}))`);
const shortcutsPage = async () => {
    const page = await open('/', { settleMs: 2500 });
    await page.waitFor(`getComputedStyle(document.getElementById('initOverlay')).display === 'none'`,
        { timeoutMs: 16000, what: 'start-up overlay gone' });
    await page.state('FrequencyA', 14_200_000);
    await page.state('ModeA', 'LSB');
    await page.eval(`document.activeElement?.blur?.()`);
    await page.clearWrites();
    return page;
};

test('Keys: u sets USB and i tunes up 100 Hz on VFO A', async () => {
    const page = await shortcutsPage();
    try {
        // From what the page holds, not 14.2 MHz: a live radio's own
        // FrequencyA broadcast can land after the test's.
        const was = await page.eval(`window.radioControl._state.lastBackendFreq.A`);
        await press(page, 'u', 'KeyU');
        await press(page, 'i', 'KeyI');
        await sleep(400);
        const ws = await page.writes();
        const m = modeWrites(ws), f = freqWrites(ws);
        expect(m.length === 1 && m[0].body.mode === '2', `expected one mode write of USB ("2"), got ${JSON.stringify(m)}`);
        expect(f.length === 1 && f[0].body.frequencyHz === was + 100, `expected one frequency write of ${was + 100}, got ${JSON.stringify(f)}`);
    } finally { await page.close(); }
});

test('Keys: n switches the active VFO to B', async () => {
    const page = await shortcutsPage();
    try {
        await press(page, 'n', 'KeyN');
        await sleep(400);
        const v = writesTo(await page.writes(), '/api/cat/active-vfo/');
        expect(v.length === 1 && v[0].path.toLowerCase().endsWith('/b'), `expected one write to active-vfo/b, got ${JSON.stringify(v)}`);
    } finally { await page.close(); }
});

test('Keys: ? opens the list, keys do nothing while it is open, Esc closes it', async () => {
    const page = await shortcutsPage();
    try {
        await press(page, '?', 'Slash', { shiftKey: true });
        await page.waitFor(`document.getElementById('keyboardShortcutsDialog')?.open`, { timeoutMs: 2000, what: 'shortcuts dialog open' });
        const rows = await page.eval(`document.querySelectorAll('#keyboardShortcutsDialog tbody tr').length`);
        expect(rows > 20, `only ${rows} rows in the shortcuts list`);
        await press(page, 'u', 'KeyU');
        await press(page, 'i', 'KeyI');
        await sleep(400);
        const ws = await page.writes();
        expect(modeWrites(ws).length === 0 && freqWrites(ws).length === 0, `a key reached the radio under the help list: ${JSON.stringify(ws)}`);
        await press(page, 'Escape', 'Escape');
        await page.waitFor(`!document.getElementById('keyboardShortcutsDialog').open`, { timeoutMs: 2000, what: 'shortcuts dialog closed' });
    } finally { await page.close(); }
});

test('Keys: nothing fires while typing in a text field', async () => {
    const page = await shortcutsPage();
    try {
        await page.eval(`(() => { document.getElementById('dxWatchDialog').show(); document.getElementById('dxWatchNewInput').focus(); })()`);
        await press(page, 'u', 'KeyU');
        await sleep(400);
        expect(modeWrites(await page.writes()).length === 0, 'u in the DX Watch box changed the mode');
    } finally { await page.close(); }
});

test('Keys: the configured TX key is never a shortcut as well', async () => {
    const page = await shortcutsPage();
    try {
        await page.eval(`window.iwcTxToggleKey = 'u'`);
        await press(page, 'u', 'KeyU');
        await sleep(400);
        expect(modeWrites(await page.writes()).length === 0, 'u changed the mode while it is the TX key');
    } finally { await page.close(); }
});

test('Index: dragging the DX Spots title still moves the dialog', async () => {
    const page = await indexWithSpot();
    try {
        const from = await page.pointOf('#dxSpotsTitle');
        const pos0 = await dialogPos(page);
        await page.drag(from, { x: from.x + 120, y: from.y + 60 });
        const pos1 = await dialogPos(page);
        expect(Math.abs(pos1.x - pos0.x - 120) < 4 && Math.abs(pos1.y - pos0.y - 60) < 4,
            `expected a move of 120, 60; got ${pos1.x - pos0.x}, ${pos1.y - pos0.y}`);
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- /radio
// The shared radio panel with IWC's adapter. The radio "is" whatever these
// tests emit; every write is stubbed and checked for its URL and body.

// A button inside `scope` whose text (or, failing that, title) starts with `label`.
const clickButton = async (page, scope, label) => {
    const p = await page.eval(`(() => {
        const bs = [...document.querySelectorAll(${JSON.stringify(scope + ' button')})];
        const b = bs.find(b => b.textContent.trim() === ${JSON.stringify(label)})
            ?? bs.find(b => b.textContent.trim().startsWith(${JSON.stringify(label)}));
        if (!b) return null;
        b.scrollIntoView({ block: "nearest" });   // a long list scrolls, as an operator would
        const r = b.getBoundingClientRect();
        return { x: r.left + r.width / 2, y: r.top + r.height / 2 };
    })()`);
    if (!p) throw new Error(`no button "${label}" in ${scope}`);
    await page.click(p);
};
// The radio's own channels, as GET /api/memory/radio-channels gives them, so no
// test reads the real radio's memories.
const RADIO_CHANNELS = [
    { channel: 1, isEmpty: false, frequencyHz: 7_074_000, mode: 'USB', name: 'FT8 40' },
    { channel: 2, isEmpty: true, frequencyHz: 0, mode: '', name: '' },
    { channel: 3, isEmpty: false, frequencyHz: 14_025_000, mode: 'CW-U', name: '' },
];
const radioPage = async (channels = RADIO_CHANNELS, path = '/radio') => {
    const page = await open(path, {
        settleMs: 2000,
        before: `__rwcTest.getOverrides['/api/memory/radio-channels'] = ${JSON.stringify({ channels, misses: 0 })};`,
    });
    await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the adapter hub handler' });
    for (const [p, v] of [['IsConnected', true], ['RadioPowerOn', true], ['ActiveVfo', 0], ['FrequencyA', 14_074_000], ['BandA', '20m'],
        ['ModeA', 'USB'], ['IfWidthA', '2400'], ['SelectedFilterA', '1'], ['AgcA', '2'], ['AttA', '00'], ['IpoA', '1']])
        await page.state(p, v);
    await page.clearWrites();
    return page;
};
const writesTo = (ws, prefix) => ws.filter(w => w.path.toLowerCase().startsWith(prefix));
// Anything that keys the radio, or switches it off.
// atu/tune transmits a carrier; plain atu only puts the tuner in line or through.
const FORBIDDEN = /\/api\/cat\/(tx|vox|atu\/tune|cw\/send|radiopower)\b/i;

test('/radio: live state reaches the VFO box', async () => {
    const page = await radioPage();
    try {
        const freq = await text(page, '.rp-freq');
        expect(/14\.074/.test(freq), `frequency shows "${freq}"`);
        const chips = await page.eval(`[...document.querySelectorAll('.rp-chips')[0].children].map(c => c.textContent).join('|')`);
        expect(/USB/.test(chips) && /2\.4/.test(chips) && /MID/.test(chips), `VFO-A chips are "${chips}"`);
        const flags = chips;
        expect(/P\.AMP1/.test(flags), `preamp flag missing from "${flags}"`);
    } finally { await page.close(); }
});

test('/radio-s: has every control /radio has, none hidden or cut off', async () => {
    const controls = async path => {
        const page = await radioPage(RADIO_CHANNELS, path);
        try {
            await sleep(800);
            return await page.eval(`(() => {
                const board = document.querySelector('.rp-group').parentElement.parentElement.getBoundingClientRect();
                return [...document.querySelectorAll('button, select, input, a[href], [role=slider]')]
                    .filter(e => !e.closest('.rp-cknob, .rp-slider, .rp-clar svg') && e.getClientRects().length)
                    .map(e => {
                        const c = e.getBoundingClientRect();
                        const cut = e.closest('.rp-groups') && (c.bottom > board.bottom + 1 || c.right > board.right + 1);
                        return (e.getAttribute('aria-label') || e.querySelector('.rp-skey-label')?.textContent || e.textContent.trim() || e.title) + (cut ? ' (cut off)' : '');
                    });
            })()`);
        } finally { await page.close(); }
    };
    const radio = await controls('/radio'), left = await controls('/radio-s');
    expect(radio.length > 40, `only ${radio.length} controls found on /radio`);
    expect(!left.some(n => n.endsWith('(cut off)')), `cut off: ${left.filter(n => n.endsWith('(cut off)')).join(', ')}`);
    const missing = radio.filter(n => { const i = left.indexOf(n); if (i >= 0) left.splice(i, 1); return i < 0; });
    expect(missing.length === 0, `not on /radio-s: ${missing.join(', ')}`);
});

test('/radio: volume, RF gain and squelch are separate, and low RF gain shows a badge', async () => {
    const page = await radioPage(RADIO_CHANNELS, '/radio');
    try {
        for (const [p, v] of [['AfGainA', 100], ['RfGainA', 255], ['SquelchA', 0]]) await page.state(p, v);
        await sleep(800);
        const names = await page.eval(`[...document.querySelectorAll('.rp-group-A .rp-sl-name')].map(e => e.textContent).join('|')`);
        expect(names === 'RF GAIN|SQUELCH', `the sliders are ${names}`);
        const note = () => page.eval(`document.querySelector('.rp-group-A .rp-group-note').textContent`);
        expect(await note() === '', `RF gain full and squelch open, the badge says ${await note()}`);
        const press = async (el, key, sent) => {
            await page.clearWrites();
            await page.eval(`${el}.dispatchEvent(new KeyboardEvent('keydown', { key: '${key}', bubbles: true, cancelable: true }))`);
            await sleep(120);
            const got = (await page.writes()).map(w => w.path.toLowerCase() + ' ' + JSON.stringify(w.body ?? null));
            expect(got.length === 1 && got[0] === sent, `${el} sent ${JSON.stringify(got)}, expected ${sent}`);
        };
        const track = n => `document.querySelector('.rp-group-A .rp-sl-track[aria-label="${n}"]')`;
        await press(`[...document.querySelectorAll('.rp-group-A .rp-cknob')].find(k => /AF GAIN/.test(k.textContent))`, 'ArrowUp', '/api/cat/afgain/a 105');
        await press(track('RF GAIN'), 'ArrowLeft', '/api/cat/rfgain/a {"value":250}');
        await press(track('SQUELCH'), 'ArrowRight', '/api/cat/squelch/a {"value":5}');
        expect(await note() === 'SQL 2%', `squelch on, the badge says ${await note()}`);
        await sleep(800);
        await page.state('SquelchA', 0);
        await page.state('RfGainA', 51);
        expect(await note() === 'RF 20%', `RF gain at 20%, the badge says ${await note()}`);
        await page.state('RfGainA', 128);
        expect(await note() === '', `RF gain at half, the badge says ${await note()}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/radio-s: a slider for each small knob, and each sends its own setting', async () => {
    const page = await radioPage(RADIO_CHANNELS, '/radio-s');
    try {
        for (const [p, v] of [['AfGainA', 100], ['RfGainA', 200], ['SquelchA', 0], ['PbtInner', 128], ['PbtOuter', 128], ['ManualNotchFreqA', 128], ['NrLevelA', 100],
            ['MicGain', 50], ['ProcLevel', 30], ['Power', 50], ['MonitorLevelA', 20], ['CwSpeed', 20], ['CwPitch', 600]])
            await page.state(p, v);
        expect(await page.eval(`document.querySelectorAll('.rp-cknob').length`) === 0, 'the two-part knobs are still there');
        const names = await page.eval(`[...document.querySelectorAll('.rp-slider .rp-sl-name')].map(e => e.textContent).join('|')`);
        expect(names === 'CLARIFIER|AF GAIN|RF GAIN|SQUELCH|PBT INNER|PBT OUTER|NOTCH|NR LEVEL|MIC GAIN|COMP LEVEL|RF POWER|MONITOR|CW SPEED|CW PITCH', `sliders are ${names}`);
        expect(await page.eval(`document.querySelectorAll('.rp-slider.idle').length`) === 0, 'a slider with a known value is dimmed');
        await sleep(800);
        const up = async (name, sent) => {
            await page.clearWrites();
            const track = `[...document.querySelectorAll('.rp-sl-track')].find(t => t.getAttribute('aria-label') === ${JSON.stringify(name)})`;
            await page.eval(`${track}.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowRight', bubbles: true, cancelable: true }))`);
            await sleep(120);
            const got = (await page.writes()).map(w => w.path.toLowerCase() + ' ' + JSON.stringify(w.body));
            expect(got.length === 1 && got[0] === sent, `${name} sent ${JSON.stringify(got)}, expected ${sent}`);
        };
        await up('AF GAIN', '/api/cat/afgain/a 105');
        await up('RF GAIN', '/api/cat/rfgain/a {"value":205}');
        const note = () => page.eval(`document.querySelector('.rp-group-note').textContent`);
        expect(await note() === '', `squelch open, the badge says ${await note()}`);
        await up('SQUELCH', '/api/cat/squelch/a {"value":5}');
        expect(await note() === 'SQL 2%', `squelch at 5 of 255, the badge says ${await note()}`);
        await up('PBT INNER', '/api/cat/pbt/inner {"value":129}');
        await up('PBT OUTER', '/api/cat/pbt/outer {"value":129}');
        await up('NOTCH', '/api/cat/manualnotchfreq/a {"frequencyHz":129}');
        await up('NR LEVEL', '/api/cat/nrlevel/a {"level":105}');
        await up('MIC GAIN', '/api/cat/micgain {"value":51}');
        await up('COMP LEVEL', '/api/cat/proclevel {"value":40}');
        await up('RF POWER', '/api/cat/power/a {"Watts":51}');
        await up('MONITOR', '/api/cat/monitorlevel/a {"level":21}');
        await up('CW SPEED', '/api/cat/cw/speed {"speed":21}');
        await up('CW PITCH', '/api/cat/cwpitch {"hz":605}');
        await up('CLARIFIER', '/api/cat/clarifier {"vfo":"A","rxOn":false,"txOn":false,"offsetHz":10}');
        expect(!(await page.writes()).some(w => FORBIDDEN.test(w.path)), 'a slider keyed the radio');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/radio-s: a drag moves the handle with the pointer, and a press alone does nothing', async () => {
    const page = await radioPage(RADIO_CHANNELS, '/radio-s');
    try {
        await page.state('MicGain', 50);
        await page.clearWrites();
        const box = await page.eval(`(() => { const r = [...document.querySelectorAll('.rp-sl-track')].find(t => t.getAttribute('aria-label') === 'MIC GAIN').getBoundingClientRect(); return { x: r.left, y: r.top + r.height / 2, w: r.width }; })()`);
        const at = f => ({ x: box.x + box.w * f, y: box.y });
        await page.drag(at(0.9), at(0.9), 1);
        await sleep(200);
        expect((await page.writes()).length === 0, 'pressing the track moved the mic gain');
        await page.drag(at(0.5), at(0.7), 6);
        await sleep(300);
        const last = writesTo(await page.writes(), '/api/cat/micgain').at(-1)?.body.value;
        expect(Math.abs(last - 70) <= 2, `dragged from 50 a fifth of the way along, mic gain is ${last}`);
    } finally { await page.close(); }
});

// The sub text and lit state of a left-hand key.
const leftKey = (page, label) => page.eval(`(() => {
    const b = [...document.querySelectorAll('.rp-keys button')].find(b => b.children[1]?.textContent === ${JSON.stringify(label)});
    return b ? { sub: b.querySelector('.rp-sub').textContent, lit: b.getAttribute('aria-pressed') === 'true' } : null;
})()`);

test('/radio: CONNECT disconnects and connects, and follows the radio', async () => {
    const page = await radioPage();
    try {
        let k = await leftKey(page, 'CONNECT');
        expect(k?.lit && k.sub === 'ON', `connected, CONNECT is ${JSON.stringify(k)}`);
        await clickButton(page, '.rp-keys', 'CONNECT');
        await sleep(200);
        expect(writesTo(await page.writes(), '/api/cat/disconnect').length === 1, 'CONNECT did not ask to disconnect');
        await page.state('IsConnected', false);
        k = await leftKey(page, 'CONNECT');
        expect(!k.lit && k.sub === 'OFF', `disconnected, CONNECT is ${JSON.stringify(k)}`);
        await page.clearWrites();
        await clickButton(page, '.rp-keys', 'CONNECT');
        await sleep(200);
        expect(writesTo(await page.writes(), '/api/cat/connect').length === 1, 'CONNECT did not ask to connect');
    } finally { await page.close(); }
});

test('/radio: POWER takes two presses to switch off, one to switch on', async () => {
    const page = await radioPage();
    try {
        await page.state('RadioPowerOn', true);
        const power = async () => writesTo(await page.writes(), '/api/cat/radiopower');
        await clickButton(page, '.rp-keys', 'POWER');
        await sleep(200);
        expect((await power()).length === 0, 'one press switched the radio off');
        expect((await leftKey(page, 'POWER')).sub === 'AGAIN', 'the first press did not ask for another');
        await sleep(4300);
        expect((await leftKey(page, 'POWER')).sub === 'ON', 'POWER stayed armed');
        await clickButton(page, '.rp-keys', 'POWER');
        await clickButton(page, '.rp-keys', 'POWER');
        await sleep(200);
        let w = await power();
        expect(w.length === 1 && w[0].body.powerOn === false, `two presses sent ${JSON.stringify(w)}`);
        await page.state('RadioPowerOn', false);
        await page.state('IsConnected', false);
        const k = await leftKey(page, 'POWER');
        expect(!k.lit && k.sub === 'TURN ON', `off, POWER is ${JSON.stringify(k)}`);
        await page.clearWrites();
        await clickButton(page, '.rp-keys', 'POWER');
        await sleep(200);
        w = await power();
        expect(w.length === 1 && w[0].body.powerOn === true, `switching on sent ${JSON.stringify(w)}`);
    } finally { await page.close(); }
});

test('/radio: POWER says FAILED, and why, when nothing could be sent', async () => {
    const page = await radioPage();
    try {
        await page.eval(`(() => { const inner = window.fetch; window.fetch = async (input, init = {}) =>
            new URL(input.url ?? input, location.href).pathname !== '/api/cat/radiopower' ? inner(input, init)
                : new Response(JSON.stringify({ error: 'COM9 is in use' }), { status: 503, headers: { 'Content-Type': 'application/json' } }); })()`);
        await page.state('RadioPowerOn', false);
        await page.state('IsConnected', false);
        await clickButton(page, '.rp-keys', 'POWER');
        await sleep(200);
        const k = await leftKey(page, 'POWER');
        expect(!k.lit && k.sub === 'FAILED', `POWER is ${JSON.stringify(k)}`);
        expect(await page.eval(`!!document.querySelector('.rp-keys [title="COM9 is in use"]')`), 'the key does not say why');
    } finally { await page.close(); }
});

// Toine, IWC D#318: a touchpad user had to press through every size.
for (const path of ['/radio', '/radio-s']) test(`${path}: STEP opens a list of the steps, and + tunes by the one chosen`, async () => {
    const page = await radioPage(RADIO_CHANNELS, path);
    const items = `[...document.querySelectorAll('.rp-keylist:not([hidden]) .rp-menu-item')]`;
    const stepKey = `document.querySelectorAll('.rp-step .rp-key')[1]`;
    try {
        await page.state('ActiveVfo', 0);
        await page.state('FrequencyA', 14_074_000);
        await page.eval(`${stepKey}.scrollIntoView({ block: 'nearest' })`);
        await page.eval(`${stepKey}.click()`);
        await page.waitFor(`${items}.length === 7`, { what: 'the seven steps' });
        const seen = await page.eval(`${items}.map(b => { const c = b.getBoundingClientRect(); return b.textContent + (document.elementFromPoint(c.left + c.width / 2, c.top + c.height / 2) === b ? '' : ' (covered)'); }).join('|')`);
        expect(seen.replace('✓ ', '') === '10 Hz|50 Hz|100 Hz|500 Hz|1 kHz|5 kHz|10 kHz', `the list is ${seen}`);
        await page.clearWrites();
        await page.eval(`${items}.find(b => b.textContent.endsWith('50 Hz')).click()`);
        await page.waitFor(`${items}.length === 0 && /50 Hz/.test(${stepKey}.textContent)`, { what: '50 Hz on the key and the list closed' });
        await page.eval(`document.querySelectorAll('.rp-step .rp-key')[2].click()`);
        await page.waitFor(`__rwcTest.writes.some(w => /frequency/.test(w.path))`, { what: 'the frequency' });
        const w = (await page.writes()).filter(x => /frequency/.test(x.path));
        expect(w.length === 1 && w[0].body.frequencyHz === 14_074_050, `+ sent ${JSON.stringify(w)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally {
        await page.eval(`localStorage.removeItem('iwc.radioPanel.stepHz')`);
        await page.close();
    }
});

test('/radio: FM-D sets the FM data mode and lights for it', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-modes', 'FM-D');
        await sleep(200);
        const w = modeWrites(await page.writes());
        expect(w.length === 1 && JSON.stringify(w[0]).includes('DATA-FM'), `FM-D sent ${JSON.stringify(w)}`);
        await page.state('ModeA', 'DATA-FM');
        const lit = await page.eval(`[...document.querySelectorAll('.rp-modes button.on')].map(b => b.textContent).join()`);
        expect(lit === 'FM-D', `in FM-D, "${lit}" is lit`);
    } finally { await page.close(); }
});

test('/radio: FILTER key shows the slot and its width', async () => {
    const page = await radioPage();
    try {
        const sub = () => page.eval(`[...document.querySelectorAll('.rp-gkeys button')].find(b => /FILTER/.test(b.textContent))?.querySelector('.rp-sub')?.textContent ?? 'no key'`);
        let t = await sub();
        expect(/FIL1/.test(t) && /2\.4 kHz/.test(t), `FILTER key says "${t}"`);
        await page.state('SelectedFilterA', '2');
        await page.state('IfWidthA', '3600');
        t = await sub();
        expect(/FIL2/.test(t) && /3\.6 kHz/.test(t), `after FIL2 the key says "${t}"`);
    } finally { await page.close(); }
});

test('/radio: band, mode and receiver keys send IWC bodies', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-bands', '40');
        await clickButton(page, '.rp-modes', 'CW');
        await clickButton(page, '.rp-gkeys', 'ATT');
        await clickButton(page, '.rp-gkeys', 'P.AMP');
        await clickButton(page, '.rp-gkeys', 'AGC');
        await clickButton(page, '.rp-gkeys', 'FILTER');
        const ws = await page.writes();
        const one = (prefix, want) => {
            const w = writesTo(ws, prefix);
            expect(w.length === 1, `${prefix}: ${w.length} writes`);
            expect(JSON.stringify(w[0].body) === JSON.stringify(want), `${prefix} sent ${JSON.stringify(w[0].body)}, want ${JSON.stringify(want)}`);
        };
        one('/api/cat/band/a', { band: '40m' });
        one('/api/cat/mode/a', { mode: 'CW-U' });
        one('/api/cat/attenuator/a', { code: '20' });
        one('/api/cat/ipo/a', { code: '2' });
        one('/api/cat/agc/a', { code: '3' });
        one('/api/radio/filter/a', { fil: 2 });
    } finally { await page.close(); }
});

test('/radio: selecting VFO B moves the keys and settings to B', async () => {
    const page = await radioPage();
    try {
        await page.state('ActiveVfo', 1);
        const name = await text(page, '.rp-group-A .rp-group-name');
        expect(/VFO-B/.test(name), `receiver group says "${name}"`);
        await clickButton(page, '.rp-gkeys', 'ATT');
        const ws = await page.writes();
        expect(writesTo(ws, '/api/cat/attenuator/b').length === 1, `ATT wrote ${JSON.stringify(ws.map(w => w.path))}`);
        // A press on the VFO A/B key asks for A again.
        await page.clearWrites();
        await clickButton(page, '.rp-panel', 'VFO A / B');
        expect(writesTo(await page.writes(), '/api/cat/active-vfo/a').length === 1, 'VFO A / B did not select A');
    } finally { await page.close(); }
});

test('/radio: the width chip lists the IC-7300 widths and sets one', async () => {
    const page = await radioPage();
    try {
        await page.click('.rp-chips > span:nth-child(2)');
        const labels = await page.eval(`[...document.querySelectorAll('.rp-picker button')].map(b => b.textContent)`);
        expect(labels.length === 41, `${labels.length} SSB widths listed (want 41: 50 Hz - 3.6 kHz)`);
        expect(labels.includes('2.4 kHz') && labels.includes('50 Hz') && labels.includes('3.6 kHz'), `widths: ${labels.join(', ')}`);
        await clickButton(page, '.rp-picker', '1.8 kHz');
        const w = writesTo(await page.writes(), '/api/radio/ifwidth/a');
        expect(w.length === 1 && w[0].body.hz === 1800, `ifwidth wrote ${JSON.stringify(w)}`);
    } finally { await page.close(); }
});

test('/radio: scope frames light the lamp and are drawn', async () => {
    const page = await radioPage();
    try {
        const bins = Array.from({ length: 475 }, (_, i) => (i === 237 ? -40 : -110));
        await page.state('SdrStatus', { sdrId: 'A', status: 'streaming' });
        for (let i = 0; i < 5; i++) await page.state('SpectrumUpdate', { sdrId: 'A', bins, centreHz: 14_074_000, spanHz: 50_000, mode: 'Center' });
        const lamp = await page.eval(`[...document.querySelectorAll('.rp-lamp')].map(l => l.parentElement.textContent.trim() + ':' + l.className)`);
        expect(lamp.some(l => /SCOPE:.*\bon\b/.test(l)), `lamps: ${lamp.join(', ')}`);
    } finally { await page.close(); }
});

for (const path of ['/radio', '/RadioSpectrum'])
    test(`${path}: the arrows at the scope edges move the dial one span`, async () => {
        const page = await open(path, { settleMs: 1500 });
        try {
            await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the radio hub handler' });
            await page.state('FrequencyA', 14_100_000);
            const bins = Array.from({ length: 475 }, () => -110);
            await page.state('SdrStatus', { sdrId: 'A', status: 'streaming' });
            await page.state('SpectrumUpdate', { sdrId: 'A', bins, centreHz: 14_100_000, spanHz: 50_000, mode: 'Center' });
            const pane = path === '/radio' ? '.rp-specpane-A' : '[data-pane="A"]';
            const press = dir => page.eval(`document.querySelector('${pane} .rp-jump-${dir}').click()`);
            const wrote = async () => (await page.writes()).filter(x => x.path === '/api/cat/frequency/a').map(x => x.body?.frequencyHz);
            await press('up');
            await sleep(300);
            expect(JSON.stringify(await wrote()) === '[14150000]', `▶ wrote ${JSON.stringify(await wrote())}`);
            await press('dn');
            await press('dn');
            await sleep(300);
            expect((await wrote()).at(-1) === 14_050_000, `◀ twice wrote ${JSON.stringify(await wrote())}`);
            expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
        } finally { await page.close(); }
    });

// The cross-band peek only runs while some page reports the watch pane on
// screen; the board must report its spectrum tab, not only Classic.
test('/radio: the spectrum tabs tell the hub which panes are on screen', async () => {
    const page = await radioPage();
    try {
        await page.eval(`(() => {
            const conn = __rwcTest.handlers.find(h => h.name === 'radiostateupdate').conn;
            const invoke = conn.invoke;
            window.__panes = [];
            conn.invoke = function (name, ...args) {
                if (name === 'SpectrumPanels') window.__panes.push(args.join(','));
                return invoke.call(this, name, ...args);
            };
        })()`);
        const last = () => page.eval(`window.__panes[window.__panes.length - 1] ?? ''`);
        for (const [tab, want] of [['VFO-B', 'false,true'], ['Both', 'true,true'], ['VFO-A', 'true,false']]) {
            await clickButton(page, '.rp-viewtabs', tab);
            await sleep(1500);
            const got = await last();
            expect(got === want, `${tab} tab reported SpectrumPanels(${got}), want (${want})`);
        }
    } finally { await page.close(); }
});

// X-WATCH / X-Watch: cross-band watch and its peek interval, which are no
// longer in Settings. Only there with pseudo-dual on in Settings.
const XW_ON = { enabled: true, intervalSeconds: 15 }, XW_OFF = { enabled: false, intervalSeconds: 15 };
test('/radio: X-WATCH lists Off and the peek intervals and sets them', async note => {
    const page = await radioPage();
    try {
        const has = await page.eval(`[...document.querySelectorAll('.rp-keys button')].some(b => b.textContent.startsWith('X-WATCH'))`);
        if (!has) { note('no X-WATCH key: pseudo-dual is off in Settings'); return; }
        await page.state('CrossBandWatch', XW_ON);
        const sub = await page.eval(`[...document.querySelectorAll('.rp-keys button')].find(b => b.textContent.startsWith('X-WATCH')).textContent`);
        expect(/15 s/.test(sub), `the key says "${sub}" with it on at 15 s`);
        for (const [item, want] of [['Off', { enabled: false }], ['30 s', { enabled: true, intervalSeconds: 30 }]]) {
            await page.clearWrites();
            await clickButton(page, '.rp-keys', 'X-WATCH');
            await clickButton(page, '.rp-keylist', item);
            const w = writesTo(await page.writes(), '/api/radio/crossband-watch');
            expect(w.length === 1 && JSON.stringify(w[0].body) === JSON.stringify(want), `${item} wrote ${JSON.stringify(w)}, want ${JSON.stringify(want)}`);
        }
    } finally { await page.close(); }
});

test('/radio: with X-WATCH off and the VFOs on different bands, only the heard VFO shows', async note => {
    const page = await radioPage();
    try {
        const has = await page.eval(`[...document.querySelectorAll('.rp-keys button')].some(b => b.textContent.startsWith('X-WATCH'))`);
        if (!has) { note('no X-WATCH key: pseudo-dual is off in Settings'); return; }
        const view = () => page.eval(`[...document.querySelectorAll('.rp-viewtab.on')].map(t => t.textContent).join()`);
        await page.state('CrossBandWatch', XW_ON);
        await page.state('BandB', '6m');
        await clickButton(page, '.rp-viewtabs', 'Both');
        await page.state('CrossBandWatch', XW_OFF);
        expect(/VFO-A/.test(await view()), `with it off, the spectrum tab is "${await view()}", want VFO-A`);
        await page.state('CrossBandWatch', XW_ON);
        expect(/Both|both/.test(await view()), `with it back on, the spectrum tab is "${await view()}", want Both`);
        // Same band: the watch costs nothing, so it stays.
        await page.state('CrossBandWatch', XW_OFF);
        await page.state('BandB', '20m');
        expect(/Both|both/.test(await view()), `on one band, the spectrum tab is "${await view()}", want Both`);
    } finally { await page.close(); }
});

// The watch VFO gets one frame per peek, on one band or two, so its waterfall
// would crawl: the trace is shown without it.
test('/radio: the watch VFO shows its trace without the waterfall', async note => {
    const page = await radioPage();
    try {
        const has = await page.eval(`[...document.querySelectorAll('.rp-keys button')].some(b => b.textContent.startsWith('X-WATCH'))`);
        if (!has) { note('no X-WATCH key: pseudo-dual is off in Settings'); return; }
        const bare = () => page.eval(`['A', 'B'].filter(v => document.querySelector('.rp-specpane-' + v)?.classList.contains('no-wf')).join()`);
        await page.state('ActiveVfo', 0);
        await page.state('BandA', '20m');
        await page.state('CrossBandWatch', XW_ON);
        await page.state('BandB', '6m');
        await clickButton(page, '.rp-viewtabs', 'Both');
        expect(await bare() === 'B', `X-WATCH on, two bands: no waterfall on "${await bare()}", want B`);
        await page.state('ActiveVfo', 1);
        expect(await bare() === 'A', `listening on B: no waterfall on "${await bare()}", want A`);
        // One band too: the peeks still refresh it, so it would still crawl.
        await page.state('BandB', '20m');
        expect(await bare() === 'A', `one band: no waterfall on "${await bare()}", want A`);
        await page.state('ActiveVfo', 0);
        await page.state('CrossBandWatch', XW_OFF);
        expect(await bare() === 'B', `X-WATCH off, one band: no waterfall on "${await bare()}", want B`);
        await page.state('BandB', '6m');
    } finally { await page.close(); }
});

test('/radio: out of range with X-WATCH on says Waiting for data', async note => {
    const page = await radioPage();
    try {
        const has = await page.eval(`[...document.querySelectorAll('.rp-keys button')].some(b => b.textContent.startsWith('X-WATCH'))`);
        if (!has) { note('no X-WATCH key: pseudo-dual is off in Settings'); return; }
        const msg = () => page.eval(`document.querySelector('.rp-specpane-B .rp-spec-empty')?.textContent ?? 'none'`);
        await page.state('ActiveVfo', 0);
        await page.state('BandA', '20m');
        await page.state('BandB', '20m');
        await page.state('SdrStatus', { sdrId: 'B', status: 'outofrange' });
        await page.state('CrossBandWatch', XW_ON);
        expect(await msg() === 'Waiting for data', `X-WATCH on after the status: B says "${await msg()}"`);
        await page.state('CrossBandWatch', XW_OFF);
        expect(/outside the scope span/.test(await msg()), `X-WATCH off: B says "${await msg()}"`);
        await page.state('CrossBandWatch', XW_ON);
    } finally { await page.close(); }
});

test('Index: X-Watch switches cross-band watch, lists intervals, sits beside Listening', async note => {
    const page = await open('/', { settleMs: 2000 });
    try {
        const shown = await page.eval(`(document.getElementById('crossBandWatchGroup')?.style.display ?? 'none') !== 'none'`);
        if (!shown) { note('no X-Watch key: pseudo-dual is off in Settings'); return; }
        const key = () => text(page, '#crossBandWatchBtn');
        await page.state('CrossBandWatch', XW_OFF);
        expect(await key() === 'X-Watch Off', `key says "${await key()}" with it off`);
        await page.clearWrites();
        await page.eval(`document.getElementById('crossBandWatchBtn').click()`);
        let w = writesTo(await page.writes(), '/api/radio/crossband-watch');
        expect(w.length === 1 && w[0].body.enabled === true, `X-Watch wrote ${JSON.stringify(w)}`);
        expect(await key() === 'X-Watch 15 s', `key says "${await key()}" after the click`);
        await page.clearWrites();
        await page.eval(`[...document.querySelectorAll('#crossBandWatchIntervals button')].find(b => b.dataset.sec === '45').click()`);
        w = writesTo(await page.writes(), '/api/radio/crossband-watch');
        expect(w.length === 1 && w[0].body.intervalSeconds === 45, `Peek every 45 s wrote ${JSON.stringify(w)}`);
        for (const vfo of [1, 0]) {
            await page.state('ActiveVfo', vfo);
            const where = await page.eval(`document.getElementById('crossBandWatchGroup').previousElementSibling?.dataset.vfo`);
            expect(where === (vfo ? 'B' : 'A'), `listening on ${vfo ? 'B' : 'A'}, X-Watch is beside panel ${where}`);
        }
        await page.state('BandA', '20m');
        await page.state('BandB', '6m');
        await page.state('CrossBandWatch', XW_OFF);
        expect(await page.eval(`window.__iwcWatchCollapse()`) === true, 'off, on two bands: the watch panel is not collapsed');
        await page.state('CrossBandWatch', XW_ON);
        expect(await page.eval(`window.__iwcWatchCollapse()`) === false, 'on: the watch panel is still collapsed');
        expect(await page.eval(`window.__iwcWatchPeeks()`) === true, 'on, on two bands: the watch is not peeked');
        await page.state('BandB', '20m');
        expect(await page.eval(`window.__iwcWatchPeeks()`) === true, 'on, one band: the watch panel has its waterfall back');
    } finally { await page.close(); }
});

test('/radio: the main dial says which VFO it tunes, in the colour of that VFO', async () => {
    const page = await radioPage();
    try {
        const tag = () => page.eval(`(() => { const t = document.querySelector('.rp-dial-vfo'); return t ? t.textContent + ' ' + getComputedStyle(t).color : 'none'; })()`);
        await page.state('ActiveVfo', 0);
        const a = await tag();
        expect(a.startsWith('A '), `listening on A, the dial says "${a}"`);
        await page.state('ActiveVfo', 1);
        const b = await tag();
        expect(b.startsWith('B '), `listening on B, the dial says "${b}"`);
        expect(a.slice(2) !== b.slice(2), `A and B are the same colour (${a.slice(2)})`);
        await page.state('ActiveVfo', 0);
    } finally { await page.close(); }
});

test('/radio: the corner grip scales the board and keeps the size', async () => {
    const page = await radioPage();
    try {
        const got = await page.eval(`(() => {
            const g = document.querySelector('.rp-board-grip'), sizer = document.querySelector('.rp-sizer');
            if (!g) return 'no grip';
            const sel = [...document.querySelectorAll('select.rp-select')].find(s => s.title === 'Size');
            const before = sizer.getBoundingClientRect();
            const ev = (type, x, y) => g.dispatchEvent(new PointerEvent(type, { bubbles: true, pointerId: 1, clientX: x, clientY: y }));
            ev('pointerdown', before.right - 5, before.bottom - 5);
            ev('pointermove', before.right - 5, before.top + before.height * 0.6);
            ev('pointerup', 0, 0);
            const after = sizer.getBoundingClientRect();
            const size = sel.value, opt = sel.selectedOptions[0]?.textContent;
            return JSON.stringify({ shrank: after.height < before.height * 0.8, ratio: Math.abs(after.width / after.height - before.width / before.height) < 0.02,
                size, opt, saved: localStorage.getItem('iwc.radioPanel.size') });
        })()`);
        const r = JSON.parse(got.startsWith('{') ? got : '{}');
        expect(got.startsWith('{'), got);
        expect(r.shrank && r.ratio, `the board did not shrink in shape: ${got}`);
        expect(/^\d+$/.test(r.size) && r.opt === r.size + '%' && r.saved === r.size, `the size picker and store say ${got}`);
        await page.eval(`localStorage.setItem('iwc.radioPanel.size', 'fit')`);
    } finally { await page.close(); }
});

test('/radio: M.STORE saves the selected VFO to IWC memories', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-mem-keys', 'M.STORE');
        const w = writesTo(await page.writes(), '/api/memory/save-vfo/a');
        expect(w.length === 1, `M.STORE wrote ${w.length}`);
        await page.waitFor(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].some(s => s.textContent === 'SAVED')`, { what: 'SAVED on M.STORE' });
    } finally { await page.close(); }
});

// The radio-memory keys' labels (the arrow is U+25B8).
const M_TO_VFO = 'M\u25B8VFO', VFO_TO_M = 'VFO\u25B8M';
const keySub = (page, label) => page.eval(`(() => {
    const b = [...document.querySelectorAll('.rp-mem-keys button')].find(b => b.textContent.trim().startsWith(${JSON.stringify(label)}));
    return b?.querySelector('.rp-sub')?.textContent ?? null;
})()`);
const LIST_ITEMS = `document.querySelectorAll('.rp-keylist:not([hidden]) .rp-menu-item')`;
const keyListItems = page => page.eval(`[...${LIST_ITEMS}].map(b => b.textContent)`);
const waitForList = page => page.waitFor(`${LIST_ITEMS}.length > 0`, { what: 'the channel list' });

test('/radio: M>VFO lists the programmed radio channels and tunes to one', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-mem-keys', M_TO_VFO);
        await waitForList(page);
        const items = await keyListItems(page);
        expect(items.length === 3 && items[0] === 'READ AGAIN' && /^M01 .*7\.074 USB .*FT8 40/.test(items[1]) && /^M03 .*14\.025 CW-U/.test(items[2]),
            `listed ${JSON.stringify(items)} (the empty M02 should not be)`);
        await clickButton(page, '.rp-keylist', 'M03');
        const w = (await page.writes()).filter(x => /radio-channel/.test(x.path));
        expect(w.length === 1 && w[0].path === '/api/memory/radio-channel/3/to-vfo/a', `wrote ${JSON.stringify(w)}`);
        await page.waitFor(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].some(s => s.textContent === 'M03')`, { what: 'M03 on the key' });
    } finally { await page.close(); }
});

// The step keys (arrows U+25C2 and U+25B8). M02 is empty, so it is skipped.
const MCH_DOWN = '\u25C2M.CH', MCH_UP = 'M.CH\u25B8';
const stepTo = async (page, label, n) => {
    await page.clearWrites();
    await clickButton(page, '.rp-mem-keys', label);
    await page.waitFor(`__rwcTest.writes.some(w => /radio-channel/.test(w.path))`, { what: 'the step' });
    const w = (await page.writes()).filter(x => /radio-channel/.test(x.path));
    expect(w.length === 1 && w[0].path === `/api/memory/radio-channel/${n}/to-vfo/a`, `wrote ${JSON.stringify(w)}`);
};

test('/radio: M.CH steps up through the programmed radio channels, skipping empty ones, and wraps', async () => {
    const page = await radioPage();
    try {
        await stepTo(page, MCH_UP, 1);
        await page.waitFor(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].some(s => s.textContent === 'M01')`, { what: 'M01 on the key' });
        await stepTo(page, MCH_UP, 3);
        await stepTo(page, MCH_UP, 1);
        await stepTo(page, MCH_DOWN, 3);
    } finally { await page.close(); }
});

test('/radio: M.CH down from the start goes to the last programmed channel', async () => {
    const page = await radioPage();
    try {
        await stepTo(page, MCH_DOWN, 3);
        await stepTo(page, MCH_DOWN, 1);
    } finally { await page.close(); }
});

// A key's lamp and the small text under its label, by the label's own text.
const keyState = (page, scope, label) => page.eval(`(() => {
    const own = b => b.textContent.trim().slice(0, b.textContent.trim().length - (b.querySelector('.rp-sub')?.textContent.length ?? 0)).trim();
    const b = [...document.querySelectorAll(${JSON.stringify(scope + ' button')})].find(b => own(b) === ${JSON.stringify(label)});
    return b ? (b.getAttribute('aria-pressed') === 'true' ? 'lit ' : 'out ') + (b.querySelector('.rp-sub')?.textContent ?? '') : 'no such key';
})()`);

for (const path of ['/radio', '/radio-s']) test(`${path}: VFO and MEMO say NOT KNOWN until one is pressed, and the VFO A / B lamp is out when disconnected (D#318)`, async () => {
    const page = await radioPage(RADIO_CHANNELS, path);
    try {
        const is = async (scope, label, want) => { const got = await keyState(page, scope, label); expect(got === want, `${label} is "${got}", not "${want}"`); };
        await is('.rp-mem-keys', 'VFO', 'out NOT KNOWN');
        await is('.rp-mem-keys', 'MEMO', 'out NOT KNOWN');
        await is('', 'VFO A / B', 'lit VFO-A');
        const cut = await page.eval(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].filter(s => s.textContent === 'NOT KNOWN' && (s.scrollWidth > s.parentElement.clientWidth || s.offsetHeight > 20)).length`);
        expect(cut === 0, 'NOT KNOWN does not fit its key');
        await clickButton(page, '.rp-mem-keys', 'MEMO');
        await waitForPaths(page, 1, 'memory mode');
        await sleep(200);
        await is('.rp-mem-keys', 'VFO', 'out ');
        await is('.rp-mem-keys', 'MEMO', 'lit ');
        await page.state('IsConnected', false);
        await sleep(200);
        await is('.rp-mem-keys', 'VFO', 'out ');
        await is('.rp-mem-keys', 'MEMO', 'out ');
        await is('', 'VFO A / B', 'out VFO-A');
        await page.state('IsConnected', true);
        await sleep(200);
        await is('.rp-mem-keys', 'MEMO', 'out NOT KNOWN');
        await is('', 'VFO A / B', 'lit VFO-A');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

for (const path of ['/radio', '/radio-s']) test(`${path}: VFO lights once VFO A or B has been selected, but not if the radio refuses (D#318)`, async () => {
    const page = await radioPage(RADIO_CHANNELS, path);
    try {
        const is = async (label, want) => { const got = await keyState(page, '.rp-mem-keys', label); expect(got === want, `${label} is "${got}", not "${want}"`); };
        const press = async () => { await clickButton(page, '.rp-keys', 'VFO A / B'); await sleep(300); };
        await page.eval(`(() => {
            const sent = window.fetch;
            window.fetch = async (url, init) => {
                const res = await sent(url, init);
                return window.__refuseVfo && String(url).includes('/api/cat/active-vfo/') ? new Response('{}', { status: 504 }) : res;
            };
            window.__refuseVfo = true;
        })()`);
        await press();
        await is('VFO', 'out NOT KNOWN');
        await is('MEMO', 'out NOT KNOWN');
        await page.eval('window.__refuseVfo = false');
        await press();
        await is('VFO', 'lit ');
        await is('MEMO', 'out ');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// The radio's own memory mode and scans (IWC D#318). Writes are stubbed, so
// these check what the keys send, not what a radio does with it.
const memPaths = async page => (await page.writes()).map(w => w.path).filter(x => /radio-(mode|select|scan|bank|channel)/.test(x));
const waitForPaths = (page, n, what) => page.waitFor(
    `__rwcTest.writes.filter(w => /radio-(mode|select|scan|bank|channel)/.test(w.path)).length >= ${n}`, { what });

test('/radio: after MEMO the M.CH keys select the radio channel, and VFO puts them back to tuning the VFO', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-mem-keys', 'MEMO');
        await waitForPaths(page, 1, 'memory mode');
        await clickButton(page, '.rp-mem-keys', MCH_UP);
        await waitForPaths(page, 2, 'the channel select');
        let w = await memPaths(page);
        expect(JSON.stringify(w) === JSON.stringify(['/api/memory/radio-mode/memory', '/api/memory/radio-select/1']), `wrote ${JSON.stringify(w)}`);
        await page.clearWrites();
        await clickButton(page, '.rp-mem-keys', 'VFO');
        await waitForPaths(page, 1, 'VFO mode');
        await clickButton(page, '.rp-mem-keys', MCH_UP);
        await waitForPaths(page, 2, 'the step');
        w = await memPaths(page);
        expect(JSON.stringify(w) === JSON.stringify(['/api/memory/radio-mode/vfo', '/api/memory/radio-channel/3/to-vfo/a']), `wrote ${JSON.stringify(w)}`);
    } finally { await page.close(); }
});

test('/radio: the ENT keypad takes a memory channel number', async () => {
    const page = await radioPage();
    try {
        const lit = () => page.eval(`[...document.querySelectorAll('.rp-wbtns [aria-pressed="true"]')].map(b => b.textContent).join()`);
        const enter = async (first, want) => {
            await page.clearWrites();
            await page.click('.rp-vfo-head .rp-chip.ent:not(.hidden)');
            await page.waitFor(`document.querySelector('.rp-wentry')?.getClientRects().length > 0`, { what: 'the keypad' });
            expect(await lit() === first, `opened on "${await lit()}", not ${first}`);
            if (first === 'FREQ') await page.eval(`[...document.querySelectorAll('.rp-wbtns button')].find(b => b.textContent === 'CHANNEL').click()`);
            await page.eval(`(() => { const k = t => [...document.querySelectorAll('.rp-wpad button, .rp-wbtns button')].find(b => b.textContent === t).click(); k('1'); k('4'); k('ENTER'); })()`);
            await waitForPaths(page, 1, 'the channel');
            const w = await memPaths(page);
            expect(JSON.stringify(w) === JSON.stringify([want]), `wrote ${JSON.stringify(w)}`);
        };
        await enter('FREQ', '/api/memory/radio-channel/14/to-vfo/a');
        await clickButton(page, '.rp-mem-keys', 'MEMO');
        await waitForPaths(page, 2, 'memory mode');
        await enter('CHANNEL', '/api/memory/radio-select/14?check=true');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/radio: while M▸SCAN is in use the keypad counts in its list', async () => {
    const page = await radioPage();
    try {
        const place = o => page.eval(`__rwcTest.getOverrides['/api/memory/scan'] = ${JSON.stringify({ source: 'list', scanning: false, stoppedBy: 'signal', label: 'GB3XX', frequencyHz: 14_074_000, bank: 'Scan 6m', inUse: true, number: 3, count: 7, ...o })}`);
        const openPad = async () => {
            await page.clearWrites();
            await page.click('.rp-vfo-head .rp-chip.ent:not(.hidden)');
            await page.waitFor(`document.querySelector('.rp-wentry')?.getClientRects().length > 0`, { what: 'the keypad' });
            await sleep(300);
        };
        const lit = () => page.eval(`[...document.querySelectorAll('.rp-wbtns [aria-pressed="true"]')].map(b => b.textContent).join()`);
        const type5 = () => page.eval(`(() => { const k = t => [...document.querySelectorAll('.rp-wpad button, .rp-wbtns button')].find(b => b.textContent === t).click(); k('5'); k('ENTER'); })()`);
        await place({});
        await openPad();
        expect(await lit() === 'CHANNEL', `opened on ${await lit()}`);
        expect(/bank Scan 6m.*1 to 7/.test(await page.eval(`[...document.querySelectorAll('.rp-wnote')].map(n => n.textContent).join('|')`)), 'the list is not named');
        await type5();
        const goes = `__rwcTest.writes.map(w => w.path).filter(x => /memory\\/(scan\\/go|radio-)/.test(x))`;
        await page.waitFor(`${goes}.length > 0`, { what: 'the place in the list' });
        await page.waitFor(`/SCAN 3/.test(document.querySelectorAll('.rp-chips')[0].textContent)`, { what: 'the place in the VFO box' });
        const w = await page.eval(goes);
        expect(JSON.stringify(w) === JSON.stringify(['/api/memory/scan/go/5']), `wrote ${JSON.stringify(w)}`);
        await place({ inUse: false, number: 0, count: 0 });
        await openPad();
        expect(await lit() === 'FREQ', `no longer in use, opened on ${await lit()}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/radio: while M▸SCAN is in use the M.CH keys step through its list', async () => {
    const page = await radioPage();
    try {
        const place = o => page.eval(`__rwcTest.getOverrides['/api/memory/scan'] = ${JSON.stringify({ source: 'list', scanning: false, stoppedBy: 'signal', label: 'GB3XX', frequencyHz: 14_074_000, bank: 'Scan 6m', inUse: true, number: 7, count: 7, ...o })}`);
        const sent = `__rwcTest.writes.map(w => w.path).filter(x => /memory\\/(scan\\/go|radio-)/.test(x))`;
        const press = async (label, want) => {
            await page.clearWrites();
            await clickButton(page, '.rp-mem-keys', label);
            await page.waitFor(`${sent}.length > 0`, { what: want });
            const w = await page.eval(sent);
            expect(JSON.stringify(w) === JSON.stringify([want]), `wrote ${JSON.stringify(w)}, not ${want}`);
        };
        await place({});
        await press(MCH_UP, '/api/memory/scan/go/1');
        await page.waitFor(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].some(s => s.textContent === 'SCAN 1')`, { what: 'SCAN 1 on the key' });
        await press(MCH_DOWN, '/api/memory/scan/go/6');
        await place({ inUse: false, number: 0, count: 0 });
        await press(MCH_UP, '/api/memory/radio-channel/1/to-vfo/a');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// D#318: after flrig had the radio, IWC still took it to be on the channel.
test('/radio: a lost connection forgets memory mode and the channel a VFO was on', async () => {
    const page = await radioPage();
    try {
        const lit = () => page.eval(`[...document.querySelectorAll('.rp-mem-keys [aria-pressed="true"], .rp-mem-keys .on')].map(b => b.textContent).join('|')`);
        await clickButton(page, '.rp-mem-keys', 'MEMO');
        await waitForPaths(page, 1, 'memory mode');
        await clickButton(page, '.rp-mem-keys', MCH_UP);
        await waitForPaths(page, 2, 'the channel');
        await sleep(200);
        expect(/MEMO/.test(await lit()), `MEMO is not lit: ${await lit()}`);
        await page.state('IsConnected', false);
        await page.state('IsConnected', true);
        expect(!/MEMO|VFO/.test(await lit()), `after reconnecting, lit: ${await lit()}`);
        await page.clearWrites();
        await page.state('ActiveVfo', 1);
        await sleep(200);
        const chips = await page.eval(`document.querySelectorAll('.rp-chips')[0].textContent`);
        expect(!/MEMO/.test(chips), `VFO A says ${chips}`);
        await clickButton(page, '.rp-mem-keys', MCH_UP);
        await waitForPaths(page, 1, 'the step');
        const w = await memPaths(page);
        expect(/radio-channel\/\d+\/to-vfo\/b$/.test(w[0]), `M.CH wrote ${JSON.stringify(w)}, not a tune of the VFO`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/radio: the VFO box shows which place M▸SCAN is on, until the VFO leaves it', async () => {
    const page = await radioPage();
    try {
        const place = o => page.eval(`__rwcTest.getOverrides['/api/memory/scan'] = ${JSON.stringify({ source: 'list', scanning: true, stoppedBy: 'none', label: 'GB3XX', frequencyHz: 14_074_000, bank: 'Bank A', inUse: true, number: 3, count: 7 })}`);
        const chips = i => page.eval(`[...document.querySelectorAll('.rp-chips')[${i}].children].map(c => c.textContent).join('|')`);
        const chip = `[...document.querySelectorAll('.rp-chips')[0].querySelectorAll('.rp-chip')].some(c => c.textContent === 'SCAN 3')`;
        expect(!/SCAN/.test(await chips(0)), 'a number before any scan');
        await place();
        await clickButton(page, '.rp-mem-keys', 'M▸SCAN');
        await page.waitFor(chip, { what: 'SCAN 3 in the VFO box' });
        expect(!/SCAN/.test(await chips(1)), `the other VFO shows ${await chips(1)}`);
        await page.state('FrequencyA', 14_200_000);
        await page.waitFor(`!(${chip})`, { what: 'the number to go when the VFO is retuned' });
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/radio: a VFO left in memory mode goes back to its channel when it is selected again', async () => {
    const page = await radioPage();
    const paths = async () => (await page.writes()).map(w => w.path)
        .filter(x => /radio-(mode|select|channel)|active-vfo|copy-vfo/.test(x)).map(x => x.replace(/^\/api\/(memory|cat)\//, '').toLowerCase());
    const expectPaths = async (want, when) => {
        for (let i = 0; i < 40 && (await paths()).length < want.length; i++) await sleep(50);
        await sleep(150);
        const got = await paths();
        expect(JSON.stringify(got) === JSON.stringify(want), `${when}: wrote ${JSON.stringify(got)}`);
        await page.clearWrites();
    };
    const chipsB = i => page.eval(`document.querySelectorAll('.rp-chips')[${i}].textContent`);
    try {
        expect(await page.eval(`!!document.querySelector('.rp-mem-keys [data-group="mem"]') && !document.querySelector('.rp-pop-keys [data-group="mem"]')`),
            'the MEMORIES key is not in the Memory group');
        await clickButton(page, '.rp-mem-keys', 'MEMO');
        await expectPaths(['radio-mode/memory'], 'MEMO');
        await clickButton(page, '.rp-mem-keys', 'M.CH\u25B8');
        await expectPaths(['radio-select/1'], 'M.CH');
        await page.state('FrequencyA', 7_074_000);
        await clickButton(page, '.rp-keys', 'VFO A / B');
        await expectPaths(['active-vfo/b'], 'to B');
        await page.state('ActiveVfo', 1);
        expect(/MEMO (M|A-)0?1/.test(await chipsB(0)), `VFO A's box shows "${await chipsB(0)}" while B is selected`);
        await clickButton(page, '.rp-keys', 'VFO A / B');
        await expectPaths(['active-vfo/a', 'radio-mode/memory', 'radio-select/1'], 'back to A');
        await page.state('ActiveVfo', 0);
        // The VFO key ends it: A and B then switch as plain VFOs.
        await clickButton(page, '.rp-keys', 'VFO A / B');
        await expectPaths(['active-vfo/b'], 'to B again');
        await clickButton(page, '.rp-mem-keys', 'VFO');
        await expectPaths(['radio-mode/vfo'], 'VFO');
        expect(!/MEMO/.test(await chipsB(0)), `after VFO, VFO A's box shows "${await chipsB(0)}"`);
        await clickButton(page, '.rp-keys', 'VFO A / B');
        await expectPaths(['active-vfo/a'], 'to A after VFO');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// Only a radio with banks has the BANK key: run IWC with IWC_STUB_MODEL=IC-7100.
test('/radio: M.CH stays in the bank picked under BANK, and ALL BANKS lets it out (IC-7100)', async () => {
    const page = await radioPage([1, 5, 100, 105, 199].map(channel => (
        { channel, isEmpty: false, frequencyHz: 7_000_000 + channel * 1000, mode: 'USB', name: '' })));
    const memSub = label => page.eval(`[...document.querySelectorAll('.rp-mem-keys button')]
        .find(b => b.children[1]?.textContent === ${JSON.stringify(label)})?.querySelector('.rp-sub').textContent ?? null`);
    const step = async (key, want) => {
        await clickButton(page, '.rp-mem-keys', key);
        for (let i = 0; i < 40 && await memSub(key) !== want; i++) await sleep(50);
        expect(await memSub(key) === want, `${key} shows "${await memSub(key)}", not ${want}`);
    };
    const pick = async (label, want) => {
        await clickButton(page, '.rp-mem-keys', 'BANK');
        await page.waitFor(`${LIST_ITEMS}.length === 6`, { what: 'five banks and ALL BANKS' });
        await clickButton(page, '.rp-keylist', label);
        for (let i = 0; i < 40 && await memSub('BANK') !== want; i++) await sleep(50);
        expect(await memSub('BANK') === want, `BANK shows "${await memSub('BANK')}", not ${want}`);
    };
    const up = 'M.CH\u25B8', down = '\u25C2M.CH';
    try {
        if (await memSub('BANK') === null) { console.log('      (no banks on this radio: nothing to test)'); return; }
        // A bank starts at its channel 1, and the VFO box names the channel
        // while the frequency is that channel's.
        const chip = () => page.eval(`[...document.querySelectorAll('.rp-chips')[0].children[document.querySelectorAll('.rp-chips')[0].children.length - 1].children].map(c => c.textContent).find(t => /^[A-E]-\\d\\d$/.test(t)) ?? ''`);
        const chipIs = async (want, when) => {
            for (let i = 0; i < 40 && await chip() !== want; i++) await sleep(50);
            expect(await chip() === want, `${when} the VFO box shows "${await chip()}", not "${want}"`);
        };
        await pick('Bank B', 'B');
        await chipIs('', 'before the radio is on the channel');
        await page.state('FrequencyA', 7_100_000);
        await chipIs('B-01', 'in bank B');
        await page.state('FrequencyA', 7_100_500);
        await chipIs('', 'tuned off the channel');
        await step(up, 'B-06');
        await page.state('FrequencyA', 7_105_000);
        await chipIs('B-06', 'after M.CH');
        await clickButton(page, '.rp-mem-keys', 'VFO');
        await chipIs('', 'in VFO mode');
        await clickButton(page, '.rp-mem-keys', 'MEMO');
        await chipIs('B-06', 'back in memory mode');
        await step(up, 'B-01');
        await step(down, 'B-06');
        await pick('ALL BANKS', 'B \u00B7 ALL');
        await step(up, 'C-01');
        expect(await memSub('BANK') === 'C \u00B7 ALL', `after C-01 BANK shows "${await memSub('BANK')}"`);
        await step(up, 'A-01');
        await pick('Bank D', 'D');
        await step(up, 'NONE');
        const w = (await page.writes()).map(x => x.path).filter(x => /radio-bank/.test(x)).join(' ');
        expect(w === '/api/memory/radio-bank/2 /api/memory/radio-bank/all /api/memory/radio-bank/4', `bank requests ${w}`);
    } finally { await page.close(); }
});

// Only a radio with no scope has the view: run IWC with IWC_STUB_MODEL=IC-7100.
test('/radio: S-METER shows the signal history in place of the spectrum, on a radio with no scope (IC-7100)', async () => {
    const page = await radioPage();
    try {
        const tab = `[...document.querySelectorAll('.rp-viewtab')].find(b => b.textContent === 'S-meter')`;
        if (!await page.eval(`!!${tab}`)) {
            expect(await page.eval(`!document.getElementById('rpSMeterHistory')`), 'a history with no tab to show it');
            console.log('      (this radio has a scope: nothing to test)'); return;
        }
        const canvas = `document.getElementById('rpSMeterHistory')`;
        expect(await page.eval(`${canvas}.clientWidth`) === 0, 'the history shows before it is chosen');
        await page.eval(`${tab}.click()`);
        // The trace's own green, right of the middle: only there if readings are drawn.
        const green = `(() => { const c = ${canvas}, x = Math.floor(c.width * 0.6);
            const d = c.getContext('2d').getImageData(x, 0, c.width - x, c.height).data;
            let n = 0; for (let i = 0; i < d.length; i += 4) if (d[i] < 120 && d[i + 1] > 200 && d[i + 2] < 190) n++;
            return n; })()`;
        await page.state('SMeterA', 40);
        await page.state('SMeterA', 180);
        await page.waitFor(`${green} > 0`, { what: 'the trace' });
        const was = await page.eval(green);
        await page.waitFor(`${green} > ${was} + 5`, { what: 'the trace to move on with a steady signal', timeoutMs: 8000 });
        await page.eval(`localStorage.removeItem('iwc.radioPanel.screen')`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

const scanWrites = async page => (await page.writes())
    .filter(w => /\/api\/memory\/(scan|scan-resume)$/.test(w.path))
    .map(w => w.path.replace('/api/memory/', '') + ' ' + JSON.stringify(typeof w.body === 'string' ? JSON.parse(w.body) : w.body));
const waitForScanWrites = (page, n, what) => page.waitFor(
    `__rwcTest.writes.filter(w => /\\/api\\/memory\\/(scan|scan-resume)$/.test(w.path)).length >= ${n}`, { what });

test("/radio: RADIO SCAN lists the radio's own scans; one starts, a second press stops it", async () => {
    const page = await radioPage();
    try {
        // The start is answered by the harness, not the server, so the scan
        // watch is told the scan runs.
        await clickButton(page, '.rp-mem-keys', 'RADIO SCAN');
        await page.waitFor(`[...${LIST_ITEMS}].some(b => b.textContent.includes('Memory scan'))`, { what: "the radio's scans in the list" });
        const labels = await page.eval(`[...${LIST_ITEMS}].map(b => b.textContent.replace(/^✓ /, '').trim())`);
        for (const l of ['Memory scan', 'Select memory scan (SEL channels)', 'Programmed scan (edges P1 to P2)', 'ΔF scan ±5 kHz', 'Resume on'])
            expect(labels.some(x => x.startsWith(l)), `${l} missing from ${JSON.stringify(labels)}`);
        expect(!labels.some(x => x.startsWith('Mode select')), 'mode select scan offered on a radio without it');
        await page.eval(`__rwcTest.getOverrides['/api/memory/scan'] = { source: 'radio', kind: 'memory', scanning: true, stoppedBy: 'none', frequencyHz: 14074000 }`);
        await clickButton(page, '.rp-keylist', 'Memory scan');
        await waitForScanWrites(page, 1, 'the scan start');
        await page.waitFor(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].some(s => s.textContent === 'MEM')`, { what: 'MEM on RADIO SCAN' });
        await clickButton(page, '.rp-mem-keys', 'RADIO SCAN');
        await waitForScanWrites(page, 2, 'the scan stop');
        const w = await scanWrites(page);
        expect(w[0] === 'scan {"action":"start","source":"radio","kind":"memory"}', `start ${w[0]}`);
        expect(/^scan \{"action":"stop"/.test(w[1]), `stop ${w[1]}`);
    } finally { await page.close(); }
});

const MEM_SCAN_BOX = `[...document.querySelectorAll('.rp-wpanel')].find(b => b.querySelector('.rp-wpanel-title')?.textContent === 'M▸SCAN')`;
test('/radio: the MEMORIES window has a M▸SCAN panel, and the M▸SCAN key uses its settings', async () => {
    const page = await radioPage();
    try {
        await page.eval(`__rwcTest.getOverrides['/api/memorybank'] = ['Bank A', 'Bank B']`);
        await page.eval(`document.querySelector('.rp-mem-keys [data-group="mem"]').click()`);
        await page.waitFor(`${MEM_SCAN_BOX}?.querySelectorAll('.rp-wchoice:not([hidden]) select').length === 4`, { what: 'the four scan settings' });
        const set = (label, value) => page.eval(`(() => { const s = [...${MEM_SCAN_BOX}.querySelectorAll('.rp-wchoice')]
            .find(c => c.firstChild.textContent === ${JSON.stringify(label)}).querySelector('select');
            s.value = ${JSON.stringify(value)}; s.dispatchEvent(new Event('change')); return s.value; })()`);
        for (const [label, value] of [['WHAT TO SCAN', 'Bank B'], ['WHEN TO STOP', '7'], ['ON A SIGNAL', 'time']])
            expect(await set(label, value) === value, `${label} has no ${value}`);
        await waitForScanWrites(page, 1, 'the resume choice');
        await page.eval(`__rwcTest.getOverrides['/api/memory/scan'] = { source: 'list', scanning: true, waiting: true, resume: 'time', stoppedBy: 'none', bank: 'Bank B' }`);
        await clickButton(page, '.rp-mem-keys', 'M▸SCAN');
        await waitForScanWrites(page, 2, 'the scan start');
        const w = await scanWrites(page);
        expect(w[0] === 'scan {"action":"resume","resume":"time"}', `resume ${w[0]}`);
        const start = JSON.parse(w[1].slice(5));
        expect(start.source === 'list' && start.bank === 'Bank B' && start.resume === 'time' && start.thresholdRaw > 0, `start ${w[1]}`);
        await page.waitFor(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].some(s => s.textContent === 'SIGNAL')`, { what: 'SIGNAL on M▸SCAN while it waits' });
        await page.waitFor(`${MEM_SCAN_BOX}.textContent.includes('STOP SCAN')`, { what: 'STOP SCAN in the window' });
    } finally {
        await page.eval(`['bank', 'level', 'resume'].forEach(k => localStorage.removeItem('rwc.listScan.' + k))`);
        await page.close();
    }
});

test('/radio: S.SCAN starts the select memory scan, and RADIO SCAN sets resume on', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-mem-keys', 'RADIO SCAN');
        await page.waitFor(`${LIST_ITEMS}.length > 0`, { what: 'the radio scan list' });
        await clickButton(page, '.rp-keylist', 'Resume on');
        await waitForScanWrites(page, 1, 'resume on');
        await page.waitFor(`[...document.querySelectorAll('.rp-mem-keys .rp-sub')].some(s => s.textContent === 'RES ON')`, { what: 'RES ON on RADIO SCAN' });
        await clickButton(page, '.rp-mem-keys', 'S.SCAN');
        await waitForScanWrites(page, 2, 'the select scan');
        const w = await scanWrites(page);
        expect(w[0] === 'scan-resume {"value":"on"}', `resume ${w[0]}`);
        expect(w[1] === 'scan {"action":"start","source":"radio","kind":"select"}', `start ${w[1]}`);
    } finally { await page.close(); }
});

test('/radio: S.SCAN shows the channel it is on, and keeps the one it stops on', async () => {
    const page = await radioPage([
        { channel: 1, isEmpty: false, frequencyHz: 7_074_000, mode: 'USB', name: '', selected: true },
        { channel: 2, isEmpty: false, frequencyHz: 7_100_000, mode: 'USB', name: '', selected: false },
        { channel: 3, isEmpty: false, frequencyHz: 7_100_000, mode: 'USB', name: '', selected: true },
    ]);
    const has = (re, what) => page.waitFor(`${re}.test(document.querySelectorAll('.rp-chips')[0].textContent)`, { what });
    try {
        await page.state('ActiveVfo', 0);
        await page.state('FrequencyA', 7_074_000);
        await clickButton(page, '.rp-mem-keys', 'S.SCAN');
        await waitForScanWrites(page, 1, 'the select scan');
        await has('/(M|A-)01/', 'channel 1 in the VFO box');
        await page.state('FrequencyA', 7_100_000);
        await has('/(M|A-)03/', 'channel 3, the one marked SEL');
        await page.state('FrequencyA', 7_200_000);
        await has('/^(?!.*(M|A-)0[123])/', 'no channel on a frequency that has none');
        await page.state('FrequencyA', 7_100_000);
        await clickButton(page, '.rp-mem-keys', 'S.SCAN');
        await waitForScanWrites(page, 2, 'the stop');
        await sleep(2000);
        await has('/(M|A-)03/', 'channel 3 after the scan stopped');
        await page.state('FrequencyA', 7_074_000);
        await has('/^(?!.*(M|A-)0[123])/', 'no channel once tuned away after the scan');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// A channel stored at the radio's front panel is not in the list IWC keeps
// until READ AGAIN, which must ask for a fresh reading. Nothing is written.
for (const label of [M_TO_VFO, VFO_TO_M, 'M.CLR'])
    test(`/radio: READ AGAIN on ${label} reads the radio's channels afresh`, async () => {
        const page = await radioPage();
        try {
            const changed = [...RADIO_CHANNELS, { channel: 4, isEmpty: false, frequencyHz: 3_573_000, mode: 'USB', name: 'NEW' }];
            // The first match by prefix wins, so the fresh one goes in front.
            await page.eval(`__rwcTest.getOverrides = { '/api/memory/radio-channels?fresh=true': ${JSON.stringify({ channels: changed, misses: 0 })}, ...__rwcTest.getOverrides }`);
            await clickButton(page, '.rp-mem-keys', label);
            await waitForList(page);
            expect(!(await keyListItems(page)).some(i => /^M04/.test(i)), 'M04 was listed before READ AGAIN');
            await clickButton(page, '.rp-keylist', 'READ AGAIN');
            await page.waitFor(`[...${LIST_ITEMS}].some(b => /^M04 .*3\\.573 USB .*NEW/.test(b.textContent))`, { what: 'M04 in the list' });
            expect((await page.writes()).length === 0, 'something was written');
        } finally { await page.close(); }
    });

test('/radio: M>VFO pressed again closes its list', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-mem-keys', M_TO_VFO);
        await waitForList(page);
        await clickButton(page, '.rp-mem-keys', M_TO_VFO);
        expect(await page.eval(`document.querySelector('.rp-keylist').hidden`), 'the list is still open');
        expect((await page.writes()).length === 0, 'something was written');
    } finally { await page.close(); }
});

test('/radio: VFO>M writes only on a second press, naming what it saw', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-mem-keys', VFO_TO_M);
        await waitForList(page);
        const items = await keyListItems(page);
        expect(items.length === 4 && items[0] === 'READ AGAIN' && /^M02 .*\(empty\)/.test(items[2]), `listed ${JSON.stringify(items)}`);
        await clickButton(page, '.rp-keylist', 'M01');
        expect((await page.writes()).length === 0, 'picking a channel wrote at once');
        expect(await keySub(page, VFO_TO_M) === 'M01?', `key says "${await keySub(page, VFO_TO_M)}"`);
        await clickButton(page, '.rp-mem-keys', VFO_TO_M);
        await page.waitFor(`__rwcTest.writes.length > 0`, { what: 'the write' });
        const w = await page.writes();
        expect(w.length === 1 && w[0].path === '/api/memory/radio-channel/1/from-vfo/a', `wrote ${JSON.stringify(w)}`);
        expect(JSON.stringify(w[0].body) === JSON.stringify({ isEmpty: false, frequencyHz: 7_074_000, mode: 'USB' }), `sent ${JSON.stringify(w[0].body)}`);
    } finally { await page.close(); }
});

test('/radio: a VFO>M pick left for 4 s is dropped, not written', async () => {
    const page = await radioPage();
    try {
        await clickButton(page, '.rp-mem-keys', VFO_TO_M);
        await waitForList(page);
        await clickButton(page, '.rp-keylist', 'M02');
        await new Promise(r => setTimeout(r, 4300));
        expect(await keySub(page, VFO_TO_M) === '', `key still says "${await keySub(page, VFO_TO_M)}"`);
        await clickButton(page, '.rp-mem-keys', VFO_TO_M);
        await waitForList(page);
        expect((await page.writes()).length === 0, 'it wrote after the pick lapsed');
    } finally { await page.close(); }
});

// What counts is whether M99 can be seen: the panel's sizer clips at the
// panel's own bottom edge, which is above the window's when the panel is
// shorter than the window (Colin's bench, 2026-10-17: only M1-M12 reachable).
for (const size of ['fit', '50'])
    test(`/radio: all 99 radio channels can be scrolled to and seen (size ${size})`, async () => {
        const all = Array.from({ length: 99 }, (_, i) => ({ channel: i + 1, isEmpty: true, frequencyHz: 0, mode: '', name: '' }));
        const page = await radioPage(all);
        try {
            await page.eval(`(() => {
                const sel = [...document.querySelectorAll('select')].find(x => x.title === 'Size');
                sel.value = ${JSON.stringify(size)};
                sel.dispatchEvent(new Event('change'));
            })()`);
            await clickButton(page, '.rp-mem-keys', VFO_TO_M);
            await waitForList(page);
            const seen = await page.eval(`(() => {
                const kl = document.querySelector('.rp-keylist');
                kl.scrollTop = kl.scrollHeight;
                const items = [...kl.querySelectorAll('.rp-menu-item')];
                const at = el => { const r = el.getBoundingClientRect(); return document.elementFromPoint(r.left + r.width / 2, r.top + r.height / 2); };
                return { last: at(items.at(-1)) === items.at(-1), text: items.at(-1).textContent };
            })()`);
            expect(seen.last && /^M99/.test(seen.text), `"${seen.text}" is hidden after scrolling the list to the end`);
            // and the top of the list, scrolled back
            const top = await page.eval(`(() => {
                const kl = document.querySelector('.rp-keylist');
                kl.scrollTop = 0;
                const first = kl.querySelector('.rp-menu-item'), r = first.getBoundingClientRect();
                return document.elementFromPoint(r.left + r.width / 2, r.top + r.height / 2) === first;
            })()`);
            expect(top, 'M01 is hidden with the list scrolled to the top');
        } finally { await page.close(); }
    });

// TUNE (two presses, Paul VK2AHB D#51) and TX (port of YWC #613) are the
// keys that transmit, on purpose; the sweep leaves both alone. Every other
// key, clicked once, must write nothing that transmits; ATU alone (in line or
// through) does not transmit.
const TUNE_KEY = `[...document.querySelectorAll('button')].find(b => (b.title || '').startsWith('ATU TUNE'))`;
const TX_KEY = `[...document.querySelectorAll('button')].find(b => (b.title || '').startsWith('Transmit on / off'))`;
test('/radio: only TUNE and TX transmit, and nothing else clicked here wrote one', async () => {
    const page = await radioPage();
    try {
        const labels = await page.eval(`[...document.querySelectorAll('button')].map(b => b.textContent.trim())`);
        for (const bad of ['VOX', 'MOX', 'PTT'])
            expect(!labels.includes(bad), `a "${bad}" key is on the page`);
        // Every key but TUNE and TX, not the menus or view links (those navigate away).
        const keys = '.rp-gkeys button, .rp-top button.rp-key, .rp-mem-keys button, button.rp-key';
        const list = `[...document.querySelectorAll(${JSON.stringify(keys)})].filter(b => b !== ${TUNE_KEY} && b !== ${TX_KEY})`;
        const n = await page.eval(`${list}.length`);
        expect(n > 15, `only ${n} keys found`);
        for (let i = 0; i < n; i++)
            await page.eval(`${list}[${i}].click()`);
        const bad = (await page.writes()).filter(w => FORBIDDEN.test(w.path));
        expect(bad.length === 0, `transmit writes: ${JSON.stringify(bad)}`);
    } finally { await page.close(); }
});

test('/radio: TUNE sends nothing on the first press, the tune on the second (stubbed)', async note => {
    const page = await radioPage();
    try {
        if (!await page.eval(`!!${TUNE_KEY}`)) { note('no TUNE key: this model is under test'); return; }
        await page.clearWrites();
        await page.eval(`${TUNE_KEY}.click()`);
        expect(writesTo(await page.writes(), '/api/cat/atu/tune').length === 0, `one press wrote ${JSON.stringify(await page.writes())}`);
        expect(/AGAIN/.test(await page.eval(`${TUNE_KEY}.textContent`)), 'after one press the key does not say AGAIN');
        await page.eval(`${TUNE_KEY}.click()`);
        expect(writesTo(await page.writes(), '/api/cat/atu/tune').length === 1, `two presses wrote ${JSON.stringify(await page.writes())}`);
    } finally { await page.close(); }
});

test('/radio: VOICE key listens while held and shows what the recogniser is doing', async note => {
    const page = await radioPage();
    try {
        const sel = `[...document.querySelectorAll('button.rp-key')].find(b => b.textContent.includes('VOICE'))`;
        if (!await page.eval(`!!${sel}`)) { note('voice control is off in this install, so there is no VOICE key'); return; }
        const press = type => page.eval(`${sel}.dispatchEvent(new PointerEvent('${type}', { bubbles: true, button: 0, pointerId: 1 }))`);
        const look = () => page.eval(`(() => { const b = ${sel}; return b.querySelector('.rp-led').className + '|' + b.querySelector('.rp-sub').textContent; })()`);
        const voice = state => page.emit('VoiceStatusUpdate', { state, lastHeard: null, lastIntent: null, errorMessage: null, vfo: 'A' });
        await press('pointerdown');
        expect(writesTo(await page.writes(), '/api/voice/').map(w => w.path).join() === '/api/voice/start?vfo=A',
            `press sent ${JSON.stringify(await page.writes())}`);
        await voice('Listening');
        expect(await look() === 'rp-led on|LISTENING', `while listening the key shows "${await look()}"`);
        await press('pointerup');
        const paths = writesTo(await page.writes(), '/api/voice/').map(w => w.path);
        expect(paths.join() === '/api/voice/start?vfo=A,/api/voice/stop', `press and release sent ${paths.join(', ')}`);
        await voice('Idle');
        expect(await look() === 'rp-led|', `back at idle the key shows "${await look()}"`);
    } finally { await page.close(); }
});

test('/radio: band keys and mode keys each sit on one line, labels not clipped', async () => {
    const page = await radioPage();
    try {
        for (const row of ['.rp-bands', '.rp-modes']) {
            const r = await page.eval(`(() => {
                const bs = [...document.querySelectorAll('${row} button')];
                return { n: bs.length, tops: new Set(bs.map(b => Math.round(b.getBoundingClientRect().top))).size,
                    clipped: bs.filter(b => b.scrollWidth > b.clientWidth + 1).map(b => b.textContent) };
            })()`);
            expect(r.n > 0 && r.tops === 1, `${row}: ${r.n} keys on ${r.tops} lines`);
            expect(r.clipped.length === 0, `${row}: clipped labels ${r.clipped.join(', ')}`);
        }
    } finally { await page.close(); }
});

test('/radio: the mode key lights for the mode in use, labelled or not', async () => {
    const page = await radioPage();
    try {
        for (const [mode, label] of [['DATA-U', 'USB-D'], ['DATA-L', 'LSB-D'], ['CW-U', 'CW'], ['CW-L', 'CW-R'],
            ['RTTY-L', 'RTTY'], ['RTTY-U', 'RTTY-R'], ['USB', 'USB'], ['AM', 'AM']]) {
            await modeA(page, mode);
            const lit = await page.eval(`[...document.querySelectorAll('.rp-modes button.on')].map(b => b.textContent).join(',')`);
            expect(lit === label, `${mode}: lit keys "${lit}", want "${label}"`);
        }
    } finally { await page.close(); }
});

test('/radio: the segment chip follows the frequency wheel', async () => {
    const page = await radioPage();
    try {
        const seg = () => page.eval(`[...document.querySelectorAll('.rp-chips')[0].children].map(c => c.textContent).find(t => t.startsWith('SEG')) ?? ''`);
        expect(await seg() === 'SEG FT8', `on 14.074 the chip says "${await seg()}"`);
        // Down one 10 kHz digit to 14.064, in the CW segment. The radio's echo
        // lands while the wheel holds it off, so the chip has to follow the
        // wheel itself.
        await page.eval(`document.querySelector('.rp-freq [data-step="10000"]').dispatchEvent(new WheelEvent('wheel', { deltaY: 100, bubbles: true, cancelable: true }))`);
        await page.state('FrequencyA', 14_064_000);
        await sleep(100);
        expect(await seg() === 'SEG CW', `on 14.064 the chip says "${await seg()}"`);
    } finally { await page.close(); }
});

// The window keys (CW, RTTY, MEMORIES, DX, METERS, RX SETUP) and their windows.
const winShown = (page, id) => page.eval(`(() => {
    const f = document.querySelector('.rp-win[data-win="${id}"]');
    return !!f && !f.hidden && getComputedStyle(f).display !== 'none';
})()`);

test('/radio: every window key opens its window and its x shuts it', async () => {
    const page = await radioPage();
    try {
        const ids = await page.eval(`[...document.querySelectorAll('.rp-skey[data-group]')].map(b => b.dataset.group)`);
        expect(['cw', 'rtty', 'mem', 'dx', 'meters', 'rx'].every(id => ids.includes(id)), `window keys: ${ids.join(', ')}`);
        expect(await visible(page, '.rp-skey[data-group="audio"] .rp-skey-icon svg'), 'no headphones on the AUDIO key');
        // The page remembers windows an earlier test left open: shut those first.
        for (const id of ids) if (await winShown(page, id))
            await page.eval(`document.querySelector('.rp-win[data-win="${id}"] .rp-win-x').click()`);
        for (const id of ids) {
            await page.eval(`document.querySelector('.rp-skey[data-group="${id}"]').click()`);
            expect(await winShown(page, id), `${id} window did not open`);
            await page.eval(`document.querySelector('.rp-win[data-win="${id}"] .rp-win-x').click()`);
            expect(!(await winShown(page, id)), `${id} window did not shut`);
        }
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/radio: opening the CW window switches to CW, RTTY to RTTY-L', async () => {
    const page = await radioPage();
    try {
        await page.eval(`document.querySelector('.rp-skey[data-group="cw"]').click()`);
        let w = writesTo(await page.writes(), '/api/cat/mode/a');
        expect(w.length === 1 && w[0].body.mode === 'CW-U', `CW window wrote ${JSON.stringify(w)}`);
        await page.clearWrites();
        await page.eval(`document.querySelector('.rp-skey[data-group="rtty"]').click()`);
        w = writesTo(await page.writes(), '/api/cat/mode/a');
        expect(w.length === 1 && w[0].body.mode === 'RTTY-L', `RTTY window wrote ${JSON.stringify(w)}`);
    } finally { await page.close(); }
});

// The page remembers an open window, so the CW key is pressed only if the
// window is shut: pressed again it would close. Then wait until the keyer
// shows the speed the test set, or a click can land before the keys exist.
async function openKeyer(page) {
    if (!await winShown(page, 'cw'))
        await page.eval(`document.querySelector('.rp-skey[data-group="cw"]').click()`);
    await page.waitFor(`document.querySelector('[data-panel="keyer"] .rp-wrow')?.textContent.includes('20 wpm')`,
        { what: 'the CW keyer showing 20 wpm' });
}

test('/radio: the CW keyer sets speed and pitch, never sends', async () => {
    const page = await radioPage();
    try {
        await page.state('CwSpeed', 20);
        await page.state('CwPitch', 600);
        await openKeyer(page);
        await page.clearWrites();
        // The keyer's two "+" keys: speed first, then pitch.
        await page.eval(`[...document.querySelectorAll('[data-panel="keyer"] button')].filter(b => b.textContent.trim() === '+').forEach(b => b.click())`);
        const ws = await page.writes();
        const sp = writesTo(ws, '/api/cat/cw/speed'), pi = writesTo(ws, '/api/cat/cwpitch');
        expect(sp.length === 1 && sp[0].body.speed === 21, `speed wrote ${JSON.stringify(sp)}`);
        expect(pi.length === 1 && pi[0].body.hz === 610, `pitch wrote ${JSON.stringify(pi)}`);
        expect(!ws.some(w => FORBIDDEN.test(w.path)), `transmit writes: ${JSON.stringify(ws)}`);
    } finally { await page.close(); }
});

test('/radio: the CW keyer sets break-in, never sends', async () => {
    const page = await radioPage();
    try {
        await page.state('CwSpeed', 20);
        await page.state('CwBreakIn', '0');
        await openKeyer(page);
        await page.clearWrites();
        for (const [label, mode] of [['SEMI', '1'], ['FULL', '2'], ['OFF', '0']]) {
            await page.eval(`[...document.querySelectorAll('[data-panel="keyer"] button')].find(b => b.textContent.trim() === '${label}').click()`);
            const last = writesTo(await page.writes(), '/api/cat/cw/breakin').at(-1);
            expect(last?.body?.mode === mode, `${label} wrote ${JSON.stringify(last)}`);
        }
        await page.state('CwBreakIn', '1');
        expect((await text(page, '[data-panel="keyer"]')).includes('BREAK-INSEMI'), 'the row does not follow the radio');
        expect(!(await page.writes()).some(w => FORBIDDEN.test(w.path)), 'a transmit write');
    } finally { await page.close(); }
});

test('/radio: the mouse wheel steps the CW keyer speed and pitch', async () => {
    const page = await radioPage();
    try {
        await page.state('CwSpeed', 20);
        await page.state('CwPitch', 600);
        await openKeyer(page);
        await page.clearWrites();
        // Wheel up over SPEED, down over PITCH (rows 1 and 2 of the keyer).
        await page.eval(`(() => {
            const rows = [...document.querySelectorAll('[data-panel="keyer"] .rp-wrow')];
            const wheel = (el, dy) => el.dispatchEvent(new WheelEvent('wheel', { deltaY: dy, bubbles: true, cancelable: true }));
            wheel(rows[0], -100);
            wheel(rows[1], 100);
        })()`);
        const ws = await page.writes();
        const sp = writesTo(ws, '/api/cat/cw/speed'), pi = writesTo(ws, '/api/cat/cwpitch');
        expect(sp.length === 1 && sp[0].body.speed === 21, `speed wrote ${JSON.stringify(sp)}`);
        expect(pi.length === 1 && pi[0].body.hz === 590, `pitch wrote ${JSON.stringify(pi)}`);
        expect(!ws.some(w => FORBIDDEN.test(w.path)), `transmit writes: ${JSON.stringify(ws)}`);
    } finally { await page.close(); }
});

test('/radio: the meters window shows the S-meter', async () => {
    const page = await radioPage();
    try {
        await page.eval(`document.querySelector('.rp-skey[data-group="meters"]').click()`);
        await page.state('SMeterA', 120);
        const txt = await page.eval(`document.querySelector('.rp-win[data-win="meters"] .rp-wbar .txt')?.textContent ?? ''`);
        expect(txt && txt !== '--', `S bar reads "${txt}"`);
    } finally { await page.close(); }
});

test('/RadioWindow?g=meters: draws its panels and follows live state', async () => {
    const page = await open('/RadioWindow?g=meters', { settleMs: 1500 });
    try {
        await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the window hub handler' });
        const titles = await page.eval(`[...document.querySelectorAll('.rp-wpop .rp-wpanel-title')].map(t => t.textContent)`);
        expect(titles.join('|') === 'ALL METERS|S-METER HISTORY', `panels: ${titles.join('|')}`);
        expect(await page.eval('__rwcTest.started'), 'the hub was never started, so nothing live reaches the window');
        await page.state('ActiveVfo', 0);
        await page.state('SMeterA', 120);
        const txt = await page.eval(`document.querySelector('.rp-wbar .txt')?.textContent ?? ''`);
        expect(txt && txt !== '--', `S bar reads "${txt}"`);
    } finally { await page.close(); }
});

test('/RadioWindow: an unknown group says so', async () => {
    const page = await open('/RadioWindow?g=nonsense', { settleMs: 800 });
    try {
        expect(/No such window/.test(await text(page, '#radioWindow')), 'no "No such window" text');
    } finally { await page.close(); }
});

test('/RadioSpectrum: span picker sets the radio scope span (half-width)', async () => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the spectrum hub handler' });
        expect(await page.eval('__rwcTest.started'), 'the hub was never started');
        await page.state('FrequencyA', 14_074_000);
        const bins = Array.from({ length: 475 }, (_, i) => (i === 237 ? -40 : -110));
        await page.state('SpectrumUpdate', { sdrId: 'A', bins, centreHz: 14_074_000, spanHz: 50_000, mode: 'Center' });
        await page.eval(`(() => { const s = document.querySelector('[data-pane="A"] select.rp-spop-span') ?? document.querySelector('select.rp-spop-span');
            s.value = '100000'; s.dispatchEvent(new Event('change')); })()`);
        const w = writesTo(await page.writes(), '/api/cat/scopespan/a');
        expect(w.length === 1 && w[0].body === 50000, `scopespan wrote ${JSON.stringify(w)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/RadioSpectrum: a click tunes there, and the readout names it first', async () => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the spectrum hub handler' });
        await page.state('FrequencyA', 14_074_000);
        const bins = Array.from({ length: 475 }, () => -110);
        await page.state('SpectrumUpdate', { sdrId: 'A', bins, centreHz: 14_074_000, spanHz: 10_000, mode: 'Center' });
        // Three quarters of the way across a 10 kHz span on 14.074 is 14.0765.
        const read = await page.eval(`(() => {
            const el = document.querySelector('[data-pane="A"] .rp-spectrum');
            const rc = el.getBoundingClientRect(), x = rc.left + rc.width * 0.75, y = rc.top + rc.height / 2;
            el.dispatchEvent(new PointerEvent('pointermove', { bubbles: true, clientX: x, clientY: y }));
            const t = el.querySelector('.rp-xread').textContent;
            el.dispatchEvent(new MouseEvent('click', { bubbles: true, clientX: x, clientY: y }));
            return t;
        })()`);
        expect(read === '14.076.500', `the readout said "${read}"`);
        await sleep(300);
        const w = writesTo(await page.writes(), '/api/cat/frequency/a');
        expect(w.length === 1 && w[0].body?.frequencyHz === 14_076_500, `frequency wrote ${JSON.stringify(w)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/RadioSpectrum: the mouse wheel steps the dial by the board STEP', async () => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the spectrum hub handler' });
        await page.state('FrequencyA', 12_000_550);
        const bins = Array.from({ length: 475 }, () => -110);
        await page.state('SpectrumUpdate', { sdrId: 'A', bins, centreHz: 12_000_550, spanHz: 10_000, mode: 'Center' });
        await page.eval(`localStorage.setItem('iwc.radioPanel.stepHz', '1000')`);
        // Off the bands, so no DX spot is near to snap to. The pointer stays
        // mid-pane: the readout follows the trace as it slides.
        const reads = await page.eval(`(() => {
            const el = document.querySelector('[data-pane="A"] .rp-spectrum');
            const rc = el.getBoundingClientRect(), x = rc.left + rc.width / 2, y = rc.top + rc.height / 2;
            el.dispatchEvent(new PointerEvent('pointermove', { bubbles: true, clientX: x, clientY: y }));
            const before = el.querySelector('.rp-xread').textContent;
            el.dispatchEvent(new WheelEvent('wheel', { bubbles: true, cancelable: true, clientX: x, clientY: y, deltaY: -100 }));
            return [before, el.querySelector('.rp-xread').textContent];
        })()`);
        expect(reads[0] === '12.000.550' && reads[1] === '12.001.000', `the readout said ${JSON.stringify(reads)}`);
        await sleep(300);
        let w = writesTo(await page.writes(), '/api/cat/frequency/a');
        expect(w.length === 1 && w[0].body?.frequencyHz === 12_001_000, `a notch up wrote ${JSON.stringify(w)}`);
        await page.eval(`(() => {
            const el = document.querySelector('[data-pane="A"] .rp-waterfall');
            el.dispatchEvent(new WheelEvent('wheel', { bubbles: true, cancelable: true, deltaY: 100 }));
        })()`);
        await sleep(300);
        w = writesTo(await page.writes(), '/api/cat/frequency/a');
        expect(w.length === 2 && w[1].body?.frequencyHz === 12_000_000, `a notch down wrote ${JSON.stringify(w)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.eval(`localStorage.removeItem('iwc.radioPanel.stepHz')`).catch(() => {}); await page.close(); }
});

// The pop-out shows both panes even with pseudo-dual off (B then says the
// scope follows the selected VFO), so read the setting the page was given.
const pseudoDualOn = page => page.eval(`[...document.scripts].some(s => /pseudoDual:\\s*true/.test(s.textContent))`);

test('/RadioSpectrum: with X-WATCH off and the VFOs on different bands, only the heard VFO shows', async note => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the spectrum hub handler' });
        const shown = () => page.eval(`[...document.querySelectorAll('.rp-spop-body [data-pane]')].filter(h => h.style.display !== 'none').map(h => h.dataset.pane).join()`);
        if (!await pseudoDualOn(page)) { note('pseudo-dual is off in Settings'); return; }
        await page.eval(`[...document.querySelectorAll('.rp-spop-tab')].find(t => /both/i.test(t.textContent))?.click()`);
        expect(await shown() === 'A,B', `the Both view shows panes ${await shown()}`);
        await page.state('ActiveVfo', 0);
        await page.state('CrossBandWatch', { enabled: true, intervalSeconds: 15 });
        await page.state('BandA', '20m');
        await page.state('BandB', '6m');
        expect(await shown() === 'A,B', `X-WATCH on: panes ${await shown()}, want A,B`);
        await page.state('CrossBandWatch', { enabled: false, intervalSeconds: 15 });
        expect(await shown() === 'A', `X-WATCH off, two bands: panes ${await shown()}, want A`);
        await page.state('ActiveVfo', 1);
        expect(await shown() === 'B', `listening on B: panes ${await shown()}, want B`);
        await page.state('CrossBandWatch', { enabled: true, intervalSeconds: 15 });
        expect(await shown() === 'A,B', `X-WATCH back on: panes ${await shown()}, want A,B`);
        await page.state('CrossBandWatch', { enabled: false, intervalSeconds: 15 });
        await page.state('BandB', '20m');
        expect(await shown() === 'A,B', `one band: panes ${await shown()}, want A,B`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/RadioSpectrum: the watch pane shows its trace without the waterfall', async note => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the spectrum hub handler' });
        if (!await pseudoDualOn(page)) { note('pseudo-dual is off in Settings'); return; }
        await page.eval(`[...document.querySelectorAll('.rp-spop-tab')].find(t => /both/i.test(t.textContent))?.click()`);
        const shown = await page.eval(`[...document.querySelectorAll('.rp-spop-body [data-pane]')].filter(h => h.style.display !== 'none').map(h => h.dataset.pane).join()`);
        expect(shown === 'A,B', `the Both view shows panes ${shown}`);
        const bare = () => page.eval(`['A', 'B'].filter(v => document.querySelector('.rp-spop-body [data-pane="' + v + '"] .rp-pane')?.classList.contains('no-wf')).join()`);
        await page.state('ActiveVfo', 0);
        await page.state('BandA', '20m');
        await page.state('CrossBandWatch', XW_ON);
        await page.state('BandB', '6m');
        expect(await bare() === 'B', `X-WATCH on, two bands: no waterfall on "${await bare()}", want B`);
        // It gives up the room its waterfall had, rather than a tall empty trace.
        const tall = v => page.eval(`document.querySelector('.rp-spop-body [data-pane="${v}"]').getBoundingClientRect().height`);
        expect(await tall('B') < (await tall('A')) * 0.6, `the trace-only pane is ${await tall('B')}px high beside ${await tall('A')}px`);
        await page.state('ActiveVfo', 1);
        expect(await bare() === 'A', `listening on B: no waterfall on "${await bare()}", want A`);
        await page.state('BandB', '20m');
        expect(await bare() === 'A', `one band: no waterfall on "${await bare()}", want A`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/RadioSpectrum: out of range with X-WATCH on says Waiting for data', async note => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        await page.waitFor('__rwcTest.handlers.some(h => h.name === "radiostateupdate")', { what: 'the spectrum hub handler' });
        if (!await pseudoDualOn(page)) { note('pseudo-dual is off in Settings'); return; }
        await page.eval(`[...document.querySelectorAll('.rp-spop-tab')].find(t => /both/i.test(t.textContent))?.click()`);
        const shown = await page.eval(`[...document.querySelectorAll('.rp-spop-body [data-pane]')].filter(h => h.style.display !== 'none').map(h => h.dataset.pane).join()`);
        expect(shown === 'A,B', `the Both view shows panes ${shown}`);
        const msg = () => page.eval(`document.querySelector('.rp-spop-body [data-pane="B"] .rp-spec-empty')?.textContent ?? 'none'`);
        await page.state('ActiveVfo', 0);
        await page.state('BandA', '20m');
        await page.state('BandB', '20m');
        await page.state('CrossBandWatch', XW_OFF);
        await page.state('SdrStatus', { sdrId: 'B', status: 'outofrange' });
        expect(/outside the scope span/.test(await msg()), `X-WATCH off: B says "${await msg()}"`);
        await page.state('CrossBandWatch', XW_ON);
        expect(await msg() === 'Waiting for data', `X-WATCH on: B says "${await msg()}"`);
    } finally { await page.close(); }
});

test('/RadioSpectrum: the corner grip resizes the window', async () => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        const got = await page.eval(`(() => {
            const g = document.querySelector('.rp-spop-grip');
            if (!g) return 'no grip';
            const r = g.getBoundingClientRect();
            if (Math.abs(r.right - innerWidth) > 1 || Math.abs(r.bottom - innerHeight) > 1) return 'grip at ' + r.right + ',' + r.bottom;
            let to = null;
            window.resizeTo = (w, h) => { to = [w, h]; };
            g.setPointerCapture = () => {};
            const ev = (type, x, y) => g.dispatchEvent(new PointerEvent(type, { bubbles: true, pointerId: 1, screenX: x, screenY: y }));
            ev('pointerdown', 500, 500); ev('pointermove', 560, 470); ev('pointerup', 560, 470);
            const want = [outerWidth + 60, Math.max(300, outerHeight - 30)];
            ev('pointermove', 900, 900);
            return to && to[0] === want[0] && to[1] === want[1] ? 'ok' : 'resizeTo ' + JSON.stringify(to) + ', want ' + JSON.stringify(want);
        })()`);
        expect(got === 'ok', got);
    } finally { await page.close(); }
});

test('/RadioSpectrum: SCOPE opens Range and the rest, saved for the board', async () => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        const got = await page.eval(`(() => {
            const pane = document.querySelector('.rp-spop-body [data-pane="A"] .rp-pane');
            const key = pane && [...pane.querySelectorAll('.rp-spop-key')].find(b => b.textContent === 'SCOPE');
            if (!key) return 'no SCOPE key';
            const sets = pane.querySelector('.rp-spec-settings');
            if (getComputedStyle(sets).display !== 'none') return 'panel open before the click';
            key.click();
            if (getComputedStyle(sets).display === 'none' || !key.classList.contains('on')) return 'panel did not open';
            const r = sets.querySelector('input[data-set=range]');
            r.value = '42'; r.dispatchEvent(new Event('input'));
            const saved = JSON.parse(localStorage.getItem('iwc.radioPanel.spectrum.A') ?? '{}');
            if (saved.range !== 42) return 'saved ' + JSON.stringify(saved);
            if (r.closest('.rp-spec-row').querySelector('.rp-spec-val').textContent !== '42 dB') return 'readout not 42 dB';
            const untitled = [...sets.querySelectorAll('.rp-spec-row')].filter(x => !x.title).map(x => x.textContent);
            if (untitled.length) return 'no tooltip: ' + untitled.join();
            key.click();
            return getComputedStyle(sets).display === 'none' ? 'ok' : 'panel did not close';
        })()`);
        expect(got === 'ok', got);
    } finally { await page.close(); }
});

test('/RadioSpectrum: pane text is screen colour on the screen, in every theme', async () => {
    const page = await open('/RadioSpectrum', { settleMs: 1500 });
    try {
        const bad = await page.eval(`(async () => {
            const { THEMES, applyTheme } = await import('/js/radio-panel/radio-panel-themes.js');
            const rgb = c => (c.match(/[\d.]+/g) ?? []).slice(0, 3).map(Number);
            const lum = c => { const [r, g, b] = rgb(c).map(x => x / 255).map(x => x <= .03928 ? x / 12.92 : ((x + .055) / 1.055) ** 2.4); return .2126 * r + .7152 * g + .0722 * b; };
            const ratio = (a, b) => { const x = lum(a), y = lum(b); return (Math.max(x, y) + .05) / (Math.min(x, y) + .05); };
            const root = document.querySelector('.rp-spop');
            const pane = root.querySelector('.rp-pane');
            const out = [];
            for (const id of Object.keys(THEMES)) {
                if (id === 'night') continue; // dim on purpose
                applyTheme(root, id);
                const bg = getComputedStyle(pane).backgroundColor;
                for (const sel of ['.rp-pane-label', '.rp-axis']) {
                    const k = ratio(getComputedStyle(pane.querySelector(sel)).color, bg);
                    if (k < 4.5) out.push(id + ' ' + sel + ' ' + k.toFixed(1));
                }
                const sets = pane.querySelector('.rp-spec-settings');
                const k = ratio(getComputedStyle(sets).color, getComputedStyle(sets).backgroundColor);
                if (k < 4.5) out.push(id + ' SCOPE panel ' + k.toFixed(1));
            }
            return out.join('; ');
        })()`);
        expect(!bad, bad);
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- Experimental UI (/flexui)

// /flexui is Index moved into the shared dock (core/js/flex). These check the
// move, not the radio: the hub is stubbed as everywhere else in this file.
const flexWhere = (page, c) => page.eval(`(() => { const s = document.querySelector('[data-ywc-component="${c}"]'); if (!s) return 'gone'; return s.closest('#ywcFlexParking') ? 'parked' : s.closest('#ywcFlexHost') ? 'docked' : 'elsewhere'; })()`);
const openFlex = async () => {
    const page = await open('/flexui', { settleMs: 3500 });
    await page.eval(`document.querySelector('#initOverlay button')?.click()`);
    await sleep(500);
    return page;
};

test('flexui: every section is docked, with gauges sized', async () => {
    const page = await openFlex();
    try {
        for (const c of ['vfoActions', 'meters', 'spectrum', 'vfoA', 'vfoB']) {
            expect(await flexWhere(page, c) === 'docked', `${c} is ${await flexWhere(page, c)}, not docked`);
        }
        expect(await flexWhere(page, 'clarifier') === 'docked', 'clarifier is not in the dock');
        expect(!await page.eval(`document.body.classList.contains('iwc-flex-pending')`), 'the page is still marked pending');
        const unsized = await page.eval(`[...document.querySelectorAll('#ywcFlexHost [data-ywc-component="meters"] canvas')].filter(c => !c.width || !c.height).map(c => c.id)`);
        expect(unsized.length === 0, `meter canvases with no size: ${unsized.join(', ')}`);
        expect(await page.eval(`!!document.getElementById('vfoRow')?.dataset`), '#vfoRow (site.js reads the radio model from it) has gone');
    } finally { await page.close(); }
});

test('flexui: a hidden panel is parked and still gets live updates', async () => {
    const page = await openFlex();
    try {
        const toggle = () => page.eval(`[...document.querySelectorAll('#ywcFlexPanelsMenu a, #ywcFlexPanelsMenu button')].find(e => e.textContent.trim() === 'VFO B')?.click()`);
        await toggle(); await sleep(500);
        expect(await flexWhere(page, 'vfoB') === 'parked', 'VFO B was not parked when hidden');
        await page.state('FrequencyB', 7012345); await sleep(300);
        expect(await page.eval(`document.getElementById('vfoBCol').textContent.includes('7.012')`), 'parked VFO B did not take a frequency update');
        await toggle(); await sleep(600);
        expect(await flexWhere(page, 'vfoB') === 'docked', 'VFO B did not come back when shown');
    } finally { await page.close(); }
});

test('flexui: pop-out takes live updates and comes home with its canvases', async () => {
    const page = await openFlex();
    try {
        for (const [tab, el] of [['vfoA', 'vfoACol'], ['meters', 'meterCard']]) {
            await page.eval(`window.ywcFlex.model.doAction(window.FlexLayout.Actions.popoutTab('${tab}'))`);
            await page.waitFor(`document.getElementById('${el}')?.ownerDocument !== document`, { what: `${tab} to pop out` });
            await sleep(1500);   // the pop-out's listeners are attached once its window has loaded
            if (tab === 'vfoA') {
                await page.state('FrequencyA', 14074000); await sleep(300);
                expect(await page.eval(`document.getElementById('vfoACol').textContent.includes('14.074')`), 'popped-out VFO A did not take a frequency update');
            }
            await page.eval(`document.getElementById('${el}').ownerDocument.defaultView.close()`);
            await page.waitFor(`document.getElementById('${el}')?.ownerDocument === document && !!document.getElementById('${el}').closest('#ywcFlexHost')`, { what: `${tab} to dock again` });
        }
        const lost = await page.eval(`[...document.querySelectorAll('#ywcFlexHost canvas')].filter(c => c.getContext('2d')?.isContextLost?.()).map(c => c.id)`);
        expect(lost.length === 0, `canvases lost their context: ${lost.join(', ')}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('flexui: Save current as... writes the layout to /api/flexlayouts', async () => {
    const page = await openFlex();
    try {
        await page.eval(`window.prompt = () => 'ui test layout'`);
        await page.clearWrites();
        await page.eval(`[...document.querySelectorAll('#ywcFlexLayoutMenu a, #ywcFlexLayoutMenu button')].find(e => e.textContent.includes('Save current'))?.click()`);
        await sleep(600);
        const w = (await page.writes()).find(x => /^\/api\/flexlayouts/.test(x.path));
        expect(!!w, 'no write to /api/flexlayouts');
        expect(w.body?.name === 'ui test layout' && !!w.body?.layout?.layout, `unexpected body: ${JSON.stringify(w.body).slice(0, 200)}`);
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- MIC gain

test('Index: MIC gain slider follows a MicGain update', async () => {
    const page = await open('/', { settleMs: 1500 });
    try {
        await page.state('MicGain', 37);
        await page.waitFor(`document.getElementById('micGainSlider').value === '37' && document.getElementById('micGainValue').textContent === '37'`,
            { timeoutMs: 2000, what: 'slider and label at 37' });
        expect(writesTo(await page.writes(), '/api/cat/micgain').length === 0, 'the update was written back to the radio');
    } finally { await page.close(); }
});

// Fabio's dark theme. A Classic rule loaded after it, or an inline
// !important in Index.cshtml, puts a white key back on a dark page.
test('flexui: dark theme, and Classic keys inside it are dark too', async () => {
    const page = await openFlex();
    try {
        const r = await page.eval(`(() => {
            const bg = s => { const e = document.querySelector(s); return e ? getComputedStyle(e).backgroundColor : 'missing'; };
            const fg = s => { const e = document.querySelector(s); return e ? getComputedStyle(e).color : 'missing'; };
            return {
                theme: document.documentElement.dataset.bsTheme,
                body: bg('body'), nav: bg('.iwc-flex-nav'),
                band: bg('.band-radio-label:not(:has(input:checked))'),
                label: fg('.vfo-control-label'), saveMem: fg('#saveMemBtnA'),
            };
        })()`);
        const level = c => { const m = /rgba?\((\d+), (\d+), (\d+)/.exec(c); return m ? (+m[1] + +m[2] + +m[3]) / 3 : NaN; };
        const light = c => level(c) > 180;
        const dark = c => level(c) < 80;
        expect(r.theme === 'dark', `data-bs-theme is ${r.theme}`);
        expect(dark(r.body) && dark(r.nav) && dark(r.band), `light background: ${JSON.stringify(r)}`);
        expect(light(r.label) && light(r.saveMem), `dark text on dark: ${JSON.stringify(r)}`);
    } finally { await page.close(); }
});

// Fabio's bar meters. Each one is fed by MeterPanel mirroring its radial,
// so a bar that is drawn but never moves is the failure to catch.
test('flexui: Linear Meters panel shows, and each bar follows its radial', async () => {
    const page = await openFlex();
    try {
        const r = await page.eval(`(() => {
            const mp = window.meterPanel;
            mp.update('power', 50);
            mp.update('vdd', 13.8);
            updateMeterDomLabel('PowerMeter', { displayValue: { watts: 50, rawAvg: 0 } });
            const tab = [...document.querySelectorAll('.flexlayout__tab_button_content')].map(e => e.textContent.trim());
            return {
                tabs: tab,
                bars: ['power', 'swr', 'compression', 'alc', 'idd', 'vdd'].filter(k => !mp.getGauge(k + 'Linear')),
                width: document.getElementById('powerLinearCanvas')?.width ?? 0,
                power: mp.getGauge('powerLinear')?.gauge.value,
                vdd: mp.getGauge('vddLinear')?.gauge.value,
                chip: document.getElementById('powerLinearValue')?.textContent,
            };
        })()`);
        expect(r.tabs.includes('Linear Meters'), `no Linear Meters tab: ${r.tabs.join(', ')}`);
        expect(r.bars.length === 0, `no bar gauge for: ${r.bars.join(', ')}`);
        expect(r.width > 100, `power bar is ${r.width}px wide`);
        expect(r.power === 50 && r.vdd === 13.8, `bars did not follow: power ${r.power}, vdd ${r.vdd}`);
        expect(r.chip === '50 W', `power chip reads "${r.chip}"`);
    } finally { await page.close(); }
});

// Fabio's VFO cards: the Classic controls moved into his three columns, and
// a bar S-meter that follows the receiving VFO (one receiver on the IC-7300).
test('flexui: VFO cards are three columns, and the S bar follows the receiving VFO', async () => {
    const page = await openFlex();
    try {
        const layout = await page.eval(`(() => {
            const col = (v, c) => document.querySelector('#vfo' + v + 'Col .vfo-col--' + c);
            const has = (v, c, id) => !!col(v, c)?.querySelector('#' + id + v);
            const out = {};
            for (const v of ['A', 'B']) {
                out[v] = {
                    cols: [...document.querySelectorAll('#vfo' + v + 'Col .vfo-body-grid > .vfo-col')].length,
                    tune: ['freq', 'sMeterLinearCanvas', 'rfGainSlider', 'afGainSlider', 'bandRadioGroup', 'segmentSelect', 'modeSelect', 'saveMemBtn'].filter(id => !has(v, 'tune', id)),
                    band: ['ifWidthSelect', 'filGroup', 'ifShapeGroup', 'apfSelect', 'audioFilterBtn', 'rxFilterBtn'].filter(id => !has(v, 'band', id)),
                    keys: ['agcGroup', 'ipoGroup', 'attGroup', 'nrGroup', 'nbGroup', 'notchGroup', 'manualNotchFreq'].filter(id => !has(v, 'keys', id)),
                    leftover: !!document.querySelector('#vfo' + v + 'Col .receiver-controls-group'),
                    status: document.getElementById('vfo' + v + 'StatusLine')?.previousElementSibling?.className,
                    barWidth: document.getElementById('sMeterLinearCanvas' + v)?.width ?? 0,
                };
            }
            return out;
        })()`);
        for (const v of ['A', 'B']) {
            const l = layout[v];
            expect(l.cols === 3, `VFO ${v} has ${l.cols} columns`);
            expect(!l.tune.length && !l.band.length && !l.keys.length, `VFO ${v} misplaced: ${JSON.stringify(l)}`);
            expect(!l.leftover, `VFO ${v} still has the Classic controls group`);
            expect(l.status === 'vfo-body-grid', `VFO ${v} status line is not below the grid (after ${l.status})`);
            expect(l.barWidth > 100, `VFO ${v} S bar is ${l.barWidth}px wide`);
        }

        const read = () => page.eval(`(() => {
            const mp = window.meterPanel;
            const r = v => ({ value: mp.getGauge('smeterBar' + v)?.gauge.value,
                              chip: document.getElementById('sMeterLinearValue' + v)?.textContent,
                              grey: document.getElementById('sMeterLinearRow' + v)?.classList.contains('linear-smeter-inactive') });
            return { A: r('A'), B: r('B') };
        })()`);
        // The 500 ms status poll feeds the meter too (0 here, no radio), so
        // each reading is set and read back in one evaluation.
        const readWith = (raw) => page.eval(`(() => { updateSMeter('A', ${raw}); updateSMeter('B', 0); return 0; })()`).then(read);
        await page.state('ActiveVfo', 0); await sleep(200);
        let r = await readWith(120);
        expect(r.A.value > 0 && !r.A.grey && r.A.chip !== 'S0', `A receiving, A bar: ${JSON.stringify(r.A)}`);
        expect(r.B.value === 0 && r.B.grey && r.B.chip === 'S0', `A receiving, B bar: ${JSON.stringify(r.B)}`);
        // A/B alone moves the greying, before any new reading.
        await page.state('ActiveVfo', 1); await sleep(200);
        r = await read();
        expect(!r.B.grey && r.A.grey, `after A/B the grey bar did not swap: ${JSON.stringify(r)}`);
        r = await readWith(120);
        expect(r.B.value > 0 && !r.B.grey && r.B.chip !== 'S0', `B receiving, B bar: ${JSON.stringify(r.B)}`);
        expect(r.A.value === 0 && r.A.grey && r.A.chip === 'S0', `B receiving, A bar: ${JSON.stringify(r.A)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('flexui: Levels keys follow the radio and write through the Classic controls', async () => {
    const page = await openFlex();
    try {
        expect(await flexWhere(page, 'levels') === 'docked', 'Levels panel is not docked');
        const keys = await page.eval(`[...document.querySelectorAll('#levelsSection .toggle-dd__btn')].length`);
        expect(keys >= 4, `Levels has ${keys} keys, not 4`);
        // Radio -> key, silently.
        await page.state('ProcEnabled', true);
        await page.state('ProcLevel', 42);
        await page.state('MonitorLevelA', 17);
        await sleep(300);
        let s = await page.eval(`({ proc: window.procCycleButton.getState(), mon: window.monitorCycleButton.getState() })`);
        expect(s.proc.selectedId === '1' && s.proc.value === 42, `PROC key did not follow: ${JSON.stringify(s.proc)}`);
        expect(s.mon.value === 17, `MONI key did not follow: ${JSON.stringify(s.mon)}`);
        // Key -> Classic slider (whose change handler does the write).
        await page.eval(`window.powerCycleButton.setState({ value: 30 })`);
        await sleep(400);
        const w = await page.eval(`({ slider: document.getElementById('powerSlider').value, label: document.getElementById('powerValue').textContent })`);
        expect(w.slider === '30' && /30/.test(w.label), `POWER key did not reach the Classic slider: ${JSON.stringify(w)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('flexui: Buttons keys follow the Classic buttons and press them', async () => {
    const page = await openFlex();
    try {
        expect(await flexWhere(page, 'buttons') === 'docked', 'Buttons panel is not docked');
        const k = await page.eval(`(() => {
            const sec = document.getElementById('buttonsSection');
            const strip = document.querySelector('.iwc-flex-toolbar-row');
            return {
                labels: [...sec.querySelectorAll(':scope > .toggle-dd__btn .toggle-dd__label')].map(l => l.textContent),
                leftInStrip: ['atuBtn', 'atuTuneBtn', 'voxBtn', 'voiceBtn', 'dxSpotsOpenBtn'].filter(id => strip?.contains(document.getElementById(id))),
                classicHidden: !!document.getElementById('atuBtn')?.closest('.iwc-flex-buttons-classic[hidden]'),
            };
        })()`);
        const want = ['ATU', 'Tune', 'FM Rep', 'VOX', 'CW', 'CW Read', 'CW Send', 'RTTY', 'DX Spots', 'DX Watch', 'Voice'];
        expect(JSON.stringify(k.labels) === JSON.stringify(want), `keys: ${JSON.stringify(k.labels)}`);
        expect(!k.leftInStrip.length && k.classicHidden, `Classic buttons not parked: ${JSON.stringify(k)}`);
        // Radio -> LEDs. ATU, Tune and VOX are never pressed here: no TX.
        const leds = () => page.eval(`({ atu: document.querySelector('#atuBtnKey .toggle-dd__led').classList.contains('is-on'),
                                         vox: document.querySelector('#voxBtnKey .toggle-dd__led').classList.contains('is-on') })`);
        await page.state('AtuEnabled', true); await page.state('VoxOn', true); await sleep(300);
        let l = await leds();
        expect(l.atu && l.vox, `LEDs did not follow on: ${JSON.stringify(l)}`);
        await page.state('AtuEnabled', false); await page.state('VoxOn', false); await sleep(300);
        l = await leds();
        expect(!l.atu && !l.vox, `LEDs did not follow off: ${JSON.stringify(l)}`);
        // A key presses its Classic button: FM Rep opens the FM dialog.
        const open = await page.eval(`(() => {
            const key = [...document.querySelectorAll('#buttonsSection .toggle-dd__btn')].find(b => b.textContent.trim() === 'FM Rep');
            key.click();
            const d = document.getElementById('fmDialog'); const o = d.open; d.close(); return o;
        })()`);
        expect(open, 'FM Rep key did not open the FM dialog');
        const bad = (await page.writes()).filter(w => FORBIDDEN.test(w.path));
        expect(!bad.length, `transmit writes: ${JSON.stringify(bad)}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('flexui: toolbar is a strip above the dock, and VFO Actions is a panel', async () => {
    const page = await openFlex();
    try {
        const t = await page.eval(`(() => {
            const strip = document.querySelector('.iwc-flex-toolbar-row');
            const host = document.getElementById('ywcFlexHost');
            const inStrip = ids => ids.filter(id => !strip?.contains(document.getElementById(id)));
            const actions = document.querySelector('#ywcFlexHost [data-ywc-component="vfoActions"]');
            const vb = document.getElementById('vfoBToggleBtn');
            return {
                strip: !!strip,
                inDock: !!strip?.closest('#ywcFlexHost'),
                above: !!strip && strip.getBoundingClientRect().bottom <= host.getBoundingClientRect().top + 1,
                visible: !!strip && strip.getBoundingClientRect().height > 10,
                missing: inStrip(['utcClock', 'memBtn', 'sMeterHistoryToggleBtn', 'flexPanelsBtn', 'flexLayoutsBtn', 'flexLayoutScale', 'flexResetLayoutBtn', 'connectBtn', 'radioPowerBtn']),
                dockBeforeConnect: !!document.querySelector('.iwc-flex-toolbar-row .iwc-flex-toolbar + #connectBtn'),
                headerEmpty: !document.querySelector('.iwc-flex-nav .iwc-flex-toolbar'),
                notInActions: ['swapVfoBtn', 'copyBtoABtn', 'copyAtoBBtn', 'splitBtn', 'quickSplitBtn'].filter(id => !actions?.contains(document.getElementById(id))),
                vfoBHidden: !vb || getComputedStyle(vb).display === 'none',
            };
        })()`);
        expect(t.strip && !t.inDock, `toolbar strip: ${JSON.stringify(t)}`);
        expect(t.above && t.visible, `the strip is not shown above the dock: ${JSON.stringify(t)}`);
        expect(!t.missing.length, `not in the strip: ${t.missing.join(', ')}`);
        expect(t.dockBeforeConnect && t.headerEmpty, `dock controls not moved in front of Connect: ${JSON.stringify(t)}`);
        expect(!t.notInActions.length, `not in VFO Actions: ${t.notInActions.join(', ')}`);
        expect(t.vfoBHidden, 'the VFO-B show/hide key is still showing (the tab does that here)');
        const banner = () => page.eval(`document.getElementById('emptyChannelBanner').getBoundingClientRect().height`);
        await page.state('EmptyMemoryChannel', true);
        expect(await banner() > 10, 'the empty memory channel warning does not show here');
        await page.state('EmptyMemoryChannel', false);
        expect(await banner() === 0, 'the empty memory channel warning stays up');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// Settings search. Nothing here posts the form or changes a setting.
const typeSearch = (page, q) => page.eval(`(i => { i.value = ${JSON.stringify(q)}; i.dispatchEvent(new Event('input')); })(document.getElementById('settingsSearchInput'))`);
const resultNames = page => page.eval(`JSON.stringify(Array.from(document.querySelectorAll('#settingsSearchResults button')).map(b => b.dataset.target))`).then(JSON.parse);
const sectionState = (page, name) => page.eval(`(s => s.open + ' ' + getComputedStyle(s).display)(document.querySelector('details[data-setting="${name}"]'))`);

test('Settings search finds a setting by a word that is not on the page', async note => {
    const page = await open('/Settings');
    try {
        expect(await page.eval(`JSON.stringify(window.SettingsSearch.unknownKeywords())`) === '[]', `keywords for settings that have gone: ${await page.eval(`JSON.stringify(window.SettingsSearch.unknownKeywords())`)}`);
        expect(await page.eval(`!document.getElementById('settingsSearchInput').name && !document.getElementById('settingsSearchInput').form`), 'the search box must not be part of the settings form');

        const before = await page.eval(`JSON.stringify(Array.from(document.querySelectorAll('details.settings-section')).map(s => s.open))`);
        await typeSearch(page, 'sideband');
        const names = await resultNames(page);
        expect(names[0] === 'auto-mode-change-on-tune', `"sideband" found ${names.join(', ')}`);
        expect((await sectionState(page, 'radio-cat')).startsWith('true'), 'the section with the result did not open');
        expect((await sectionState(page, 'web-http')).endsWith('none'), 'a section with no result is still showing');
        expect(await page.eval(`document.querySelector('[data-setting="auto-mode-change-on-tune"]').classList.contains('settings-search-match')`), 'the match is not marked');
        note(`"sideband" -> ${names.join(', ')}`);

        const ptt = (await typeSearch(page, 'PTT'), await resultNames(page));
        expect(ptt.includes('tx-toggle-key') && ptt.includes('voice-control-enabled'), `"PTT" found ${ptt.join(', ')}`);

        // Dry run is inside the Test this pack window, which the search can't index.
        const dry = (await typeSearch(page, 'dry run'), await resultNames(page));
        expect(dry[0] === 'voice-test-pack', `"dry run" found ${dry.join(', ')}`);

        await typeSearch(page, 'zzzqqq');
        expect((await resultNames(page)).length === 0, 'nonsense found something');
        expect(await page.eval(`document.getElementById('settingsSearchResults').textContent.includes('No settings match')`), 'no message for no results');

        await typeSearch(page, '');
        expect(await page.eval(`JSON.stringify(Array.from(document.querySelectorAll('details.settings-section')).map(s => s.open))`) === before, 'clearing did not restore the open sections');
        expect(await page.eval(`document.querySelectorAll('.settings-search-filtered, .settings-search-match').length`) === 0, 'clearing left sections hidden or marked');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally {
        await page.close();
    }
});

test('Settings search result and deep link open the setting', async () => {
    let page = await open('/Settings');
    try {
        await typeSearch(page, 'sideband');
        await page.eval(`document.querySelector('#settingsSearchResults button[data-target="auto-mode-change-on-tune"]').click()`);
        expect(await page.eval(`document.getElementById('settingsSearchResults').hidden`), 'the list stayed open');
        expect(await page.eval(`document.activeElement.id`) === 'Settings_AutoModeChangeOnTune', `focus went to ${await page.eval(`document.activeElement.id`)}`);
        expect(await page.eval(`location.hash`) === '#auto-mode-change-on-tune', 'the address did not become a link to the setting');
    } finally {
        await page.close();
    }
    page = await open('/Settings#auto-mode-change-on-tune');
    try {
        expect((await sectionState(page, 'radio-cat')).startsWith('true'), 'the deep link did not open the section');
        expect(await page.eval(`document.querySelector('[data-setting="auto-mode-change-on-tune"]').classList.contains('settings-search-flash')`), 'the deep link did not highlight the setting');
        expect(await page.eval(`document.activeElement.id`) === 'Settings_AutoModeChangeOnTune', 'the deep link did not focus the setting');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally {
        await page.close();
    }
});

test('Saving during a settings search shows every section again', async () => {
    const page = await open('/Settings');
    try {
        await typeSearch(page, 'PTT');
        // Stopped after the search's own listener, so the form is never posted.
        await page.eval(`(() => {
            document.addEventListener('submit', e => { e.preventDefault(); e.stopPropagation(); }, true);
            document.getElementById('settingsForm').dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));
        })()`);
        expect(await page.eval(`document.querySelectorAll('.settings-search-filtered').length`) === 0, 'sections stayed hidden, so validation could not reach them');
    } finally {
        await page.close();
    }
});

// Nothing is saved.
test('Settings: Show and Hide beside every password box', async () => {
    const page = await open('/Settings#network-host');
    try {
        for (const id of ['NetworkPasswordInput', 'webAccessPassword', 'webAccessPassword2', 'DxClusterPasswordInput']) {
            const state = () => page.eval(`(i => i.type + ' ' + i.value + ' ' + document.getElementById('${id}Show').textContent)(document.getElementById('${id}'))`);
            await page.eval(`document.getElementById('${id}').value = 'typed-here'`);
            expect(await state() === 'password typed-here Show', `${id} did not start hidden`);
            await page.eval(`document.getElementById('${id}Show').click()`);
            expect(await state() === 'text typed-here Hide', `${id} was not shown`);
            await page.eval(`document.getElementById('${id}Show').click()`);
            expect(await state() === 'password typed-here Show', `${id} was not hidden again`);
        }
    } finally {
        await page.close();
    }
});

// The radio's network details. Nothing is saved.
test('Settings: the network details are on the Network tab, and full network operation offers the sound for WSJT-X', async () => {
    const page = await open('/Settings#network-host', { before: `__rwcTest.getOverrides['/api/audio/programs'] = { device: 'CABLE Input (VB-Audio Virtual C', playing: true, problem: null, gaps: 0 };` });
    const shown = id => visible(page, '#' + id);
    const set = (id, prop, value) => page.eval(`(e => { e.${prop} = ${JSON.stringify(value)}; e.dispatchEvent(new Event('change', { bubbles: true })); })(document.getElementById('${id}'))`);
    try {
        expect((await sectionState(page, 'radio-connection')).startsWith('true'), 'the deep link did not open Radio Connection');
        expect(await page.eval(`['Settings_NetworkHost','NetworkUserInput','NetworkPasswordInput','Settings_NetworkControlPort','Settings_ConnectionMode','Settings_FullNetwork'].every(i => document.getElementById(i).closest('details').id === 'radio-connection')`), 'a network setting is outside Radio Connection');
        expect(await page.eval(`document.getElementById('radio-connection').dataset.tab`) === 'network', 'Radio Connection is not on the Network tab');

        await set('Settings_RadioModel', 'value', 'IC-7300MK2');
        await set('Settings_FullNetwork', 'checked', false);
        await set('Settings_ConnectionMode', 'value', 'Auto');
        expect(await shown('connectionModeGroup') && await shown('radioNetworkGroup') && !(await shown('programSoundGroup')), 'wrong groups with full network operation off');

        await set('Settings_FullNetwork', 'checked', true);
        expect(!(await shown('connectionModeGroup')) && await shown('radioNetworkGroup') && await shown('programSoundGroup'), 'wrong groups with full network operation on');
        expect((await text(page, '#radioLinkNow')).includes('network only'), 'the Radio & CAT tab does not say network only');
        await page.waitFor(`document.getElementById('programSoundNow').textContent.includes('CABLE Input')`, { what: 'the line that says where the sound is going' });
        const offered = await page.eval(`[...document.querySelectorAll('#Settings_ProgramSoundDevice option')].map(o => o.value)`);
        expect(offered[0] === '' && !offered.some(o => /usb audio|codec|icom/i.test(o)), `a device that is not a cable is offered: ${offered.join(', ')}`);

        // WSJT-X's transmit sound, only with transmitting over the network switched on.
        if (await page.eval(`!!document.getElementById('programTransmitGroup')`)) {
            await set('Settings_NetworkTransmit', 'checked', false);
            expect(!(await shown('programTransmitGroup')), 'the transmit cable is offered with transmitting off');
            await page.eval(`__rwcTest.getOverrides = { '/api/audio/programs/transmit': { device: 'CABLE-A Output (VB-Audio Cable A)', listening: true, problem: null }, ...__rwcTest.getOverrides }`);
            await set('Settings_NetworkTransmit', 'checked', true);
            expect(await shown('programTransmitGroup'), 'the transmit cable is not offered');
            await page.waitFor(`document.getElementById('programTransmitNow').textContent.includes('CABLE-A Output')`, { what: 'the line about the transmit cable' });
            const from = await page.eval(`[...document.querySelectorAll('#Settings_ProgramTransmitSoundDevice option')].map(o => o.value)`);
            expect(from[0] === '' && !from.some(o => /usb audio|codec|icom|microphone/i.test(o)), `a device that is not a cable is offered: ${from.join(', ')}`);
        }

        await set('Settings_RadioModel', 'value', 'IC-7300');
        expect(!(await shown('fullNetworkGroup')) && !(await shown('programSoundGroup')), 'offered for a radio with no network socket');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// Transmitting over the network. The answers are faked, and nothing is saved or keyed.
test('Settings: transmitting over the network is offered for the IC-7300MK2 only, and the timer button asks first', async () => {
    const status = o => ({ onNetwork: true, proved: true, timerMinutes: 3, refusal: null, problem: null, ...o });
    const page = await open('/Settings#network-host', { before: `__rwcTest.getOverrides['/api/radio-network/transmit'] = ${JSON.stringify(status({ timerMinutes: 0, refusal: 'off' }))};` });
    const shown = id => visible(page, '#' + id);
    const model = m => page.eval(`(e => { e.value = '${m}'; e.dispatchEvent(new Event('change', { bubbles: true })); })(document.getElementById('Settings_RadioModel'))`);
    const says = t => page.waitFor(`document.getElementById('networkTransmitNow').textContent.includes(${JSON.stringify(t)})`, { what: `"${t}"`, timeoutMs: 12000 });
    try {
        await model('IC-9700');
        expect(!(await shown('networkTransmitGroup')) && await shown('networkTransmitNotHere'), 'the IC-9700 is offered it, or is not told why not');
        await model('IC-7300MK2');
        expect(await shown('networkTransmitGroup') && !(await shown('networkTransmitNotHere')), 'the IC-7300MK2 is not offered it');
        expect((await text(page, '#networkTransmitHelp')).replace(/\s+/g, ' ').includes('transmitting for up to 3 minutes'), 'the warning is missing');
        await says('until it is on');
        expect(await shown('networkTimerBtn'), 'no button to set the timer');
        expect((await page.writes()).length === 0, 'looking at the page changed something');

        await page.eval(`document.getElementById('networkTimerBtn').click()`);
        await page.waitFor(`__rwcTest.writes.length > 0`, { what: 'the timer request' });
        expect((await page.writes())[0].path === '/api/radio-network/transmit/set-timer', 'the button asked for something else');

        await page.eval(`__rwcTest.getOverrides['/api/radio-network/transmit'] = ${JSON.stringify(status({}))}`);
        await says('IWC can transmit over the network');
        expect(!(await shown('networkTimerBtn')), 'the timer button is still there');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// The page's own copy of fetch answers 409, so no request leaves the page.
test('A refused VOX or TUNE says why and does not light the key', async () => {
    const page = await open('/', { settleMs: 1500, before: `
        const inner = window.fetch;
        window.fetch = async (input, init = {}) => {
            const path = new URL(input.url ?? input, location.href).pathname;
            if (!/^\\/api\\/cat\\/(vox|atu\\/tune)$/.test(path)) return inner(input, init);
            __rwcTest.writes.push({ method: 'POST', path, body: init.body });
            return new Response(JSON.stringify({ error: 'Refused: ' + path }), { status: 409, headers: { 'Content-Type': 'application/json' } });
        };` });
    try {
        for (const [id, path] of [['voxOnBtn', '/api/cat/vox'], ['atuTuneBtn', '/api/cat/atu/tune']]) {
            const look = `document.getElementById('${id}').className + document.getElementById('${id}').getAttribute('aria-pressed')`;
            const before = await page.eval(look);
            await page.eval(`document.getElementById('${id}').click()`);
            await page.waitFor(`document.getElementById('txRefused')?.textContent === 'Refused: ${path}'`, { what: `why ${id} did nothing` });
            expect(await page.eval(look) === before, `${id} changed though it was refused`);
        }
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// Remote Audio without a microphone. The sound server is a fake inside the page, and
// asking for the microphone is counted and refused. TX is only looked at, never pressed.
const listenPage = (fullNetwork, ticked, networkTransmit = false) => open('/remote-audio', { settleMs: 1200, before: `
    localStorage.setItem('iwc.remoteAudio.listenOnly', '${ticked ? '1' : ''}');
    __rwcTest.getOverrides['/api/audio/status'] = { enabled: true, streaming: false, receiveDevice: 'x', transmitDevice: ${networkTransmit ? `'the radio, over the network'` : fullNetwork ? 'null' : `'Speakers (USB Audio CODEC)'`}, fullNetwork: ${fullNetwork}, networkTransmit: ${networkTransmit}, rxGain: 1, txGain: 1 };
    window.__mic = 0;
    navigator.mediaDevices.getUserMedia = async () => { window.__mic++; throw new DOMException('no', 'NotAllowedError'); };
    const Real = window.WebSocket;
    window.WebSocket = class extends EventTarget {
        static CONNECTING = 0; static OPEN = 1; static CLOSING = 2; static CLOSED = 3;
        constructor(url, ...rest) {
            if (!String(url).includes('audio')) return new Real(url, ...rest);
            super(); this.readyState = 0;
            setTimeout(() => { this.readyState = 1; this.onopen?.({}); this.dispatchEvent(new Event('open')); }, 20);
        }
        send(data) {
            const m = new Uint8Array(data); if (m[4] !== 0x10) return;
            const o = JSON.parse(new TextDecoder().decode(m.slice(9)));
            if (o.cmd !== 'hello') return;
            window.__hello = o;
            const p = new TextEncoder().encode(JSON.stringify({ cmd: 'ready', codec: 'pcm16', sampleRate: 48000 }));
            const b = new ArrayBuffer(9 + p.length), v = new DataView(b);
            v.setUint32(0, 5 + p.length); v.setUint8(4, 0x10); new Uint8Array(b, 9).set(p);
            setTimeout(() => this.onmessage?.({ data: b }), 20);
        }
        close() { this.readyState = 3; this.onclose?.({}); }
    };` });
for (const fullNetwork of [false, true]) {
    test(`Remote Audio listens without a microphone${fullNetwork ? ', and full network operation ticks it by itself' : ''}`, async () => {
        const page = await listenPage(fullNetwork, !fullNetwork);
        const is = (id, prop) => page.eval(`document.getElementById('${id}').${prop}`);
        try {
            expect(await is('raListenOnly', 'checked'), 'Listen only is not ticked');
            expect(await is('raListenOnly', 'disabled') === fullNetwork, 'Listen only can be changed when it should not be, or the other way round');
            await page.eval(`document.getElementById('raStart').click()`);
            await page.waitFor(`document.getElementById('raStatus').textContent === 'Connected'`, { what: 'the sound to connect' });
            expect(await page.eval('__hello.listenOnly') === true, 'IWC was not told it is listening only');
            expect(await page.eval('__mic') === 0, 'the browser was asked for the microphone');
            expect(await is('raTx', 'disabled') && await is('raMicMute', 'disabled') && !(await is('raRxMute', 'disabled')), 'the wrong keys are on');
            expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
        } finally { await page.close(); }
    });
}
for (const network of [false, true]) test(`Remote Audio still asks for the microphone when Listen only is not ticked${network ? ', also when transmitting over the network' : ''}`, async () => {
    const page = await listenPage(network, false, network);
    try {
        expect(!(await page.eval(`document.getElementById('raListenOnly').checked || document.getElementById('raListenOnly').disabled`)), 'Listen only is ticked or locked');
        await page.eval(`document.getElementById('raStart').click()`);
        await page.waitFor(`!document.getElementById('raProblem').hidden`, { what: 'the message that the microphone was refused' });
        expect(await page.eval('__mic') === 1 && !(await page.eval('__hello.listenOnly')), 'it did not ask for the microphone');
        expect((await text(page, '#raProblem')).includes('Listen only'), 'the message does not mention Listen only');
    } finally { await page.close(); }
});

// The unsaved-changes bar. Nothing is posted: the setting is changed back.
test('Settings shows a bar while a change is not saved, and hides it when changed back', async () => {
    const page = await open('/Settings');
    try {
        await page.waitFor(`window.SettingsUnsaved && window.SettingsUnsaved.ready()`, { what: 'the unsaved-changes check to start' });
        const bar = `(b => !!b && !b.hidden)(document.getElementById('settingsUnsavedBar'))`;
        expect(!(await page.eval(bar)), 'the bar shows before anything changed');
        const flip = `(c => { c.checked = !c.checked; c.dispatchEvent(new Event('change', { bubbles: true })); })(document.getElementById('Settings_AutoModeChangeOnTune'))`;
        await page.eval(flip);
        expect(await page.eval(bar), 'no bar after a change');
        expect(await page.eval(`window.SettingsUnsaved.isDirty()`), 'not marked unsaved');
        await page.eval(flip);
        expect(!(await page.eval(bar)), 'the bar stayed after the change was undone');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally {
        await page.close();
    }
});

test('Application Setup has the JS8Call card, and its status answers', async () => {
    const page = await open('/ApplicationSetup');
    try {
        expect(await page.eval(`!!document.getElementById('showApp6') && document.getElementById('App6Name').value === 'JS8Call'`), 'no Application 6 card for JS8Call');
        const status = await page.eval(`fetch('/api/js8call/status').then(r => r.json()).then(j => typeof j.running)`);
        expect(status === 'boolean', `js8call status gave ${status}`);
    } finally {
        await page.close();
    }
});

// Voice "Test this pack". The harness stubs the writes, so the recogniser never
// starts and nothing can reach the radio.
test('Test this pack: holding the button starts a dry run, letting go stops it', async () => {
    const page = await open('/Settings');
    try {
        await page.eval(`bootstrap.Modal.getOrCreateInstance(document.getElementById('voiceTestPackModal')).show()`);
        await page.waitFor(`document.getElementById('voiceTestPackModal').classList.contains('show')`, { what: 'the test window to open' });
        await sleep(500);
        expect(await page.eval(`document.getElementById('voiceTestDryRun').checked`), 'dry run should be on when the window opens');

        await page.clearWrites();
        const { x, y } = await page.pointOf('#voiceTestHoldBtn');
        await page.mouse('mouseMoved', x, y);
        await page.mouse('mousePressed', x, y);
        await page.waitFor(`document.getElementById('voiceTestTrace').textContent.includes('Listening')`, { what: 'the Trace to say Listening' });
        await page.mouse('mouseReleased', x, y);
        await sleep(300);

        const paths = (await page.writes()).map(w => w.path);
        expect(paths.some(p => p.includes('/api/voice/start?dryRun=true')), `no dry run start in: ${paths.join(', ')}`);
        expect(paths.some(p => p.includes('/api/voice/stop')), `no stop in: ${paths.join(', ')}`);
        expect(!paths.some(p => p.includes('dryRun=false')), `a live start was sent: ${paths.join(', ')}`);
    } finally {
        await page.close();
    }
});

test('Test this pack: the Trace says what happened to each phrase', async () => {
    const page = await open('/Settings');
    try {
        await page.eval(`bootstrap.Modal.getOrCreateInstance(document.getElementById('voiceTestPackModal')).show()`);
        await page.waitFor(`document.getElementById('voiceTestPackModal').classList.contains('show')`, { what: 'the test window to open' });
        await sleep(500);

        const { x, y } = await page.pointOf('#voiceTestHoldBtn');
        await page.mouse('mouseMoved', x, y);
        await page.mouse('mousePressed', x, y);
        await page.waitFor(`document.getElementById('voiceTestTrace').textContent.includes('Listening')`, { what: 'the test to start' });

        // What the service sends, played straight into the Trace's own handler.
        const trace = await page.eval(`(() => {
            const el = document.getElementById('voiceTestTrace');
            const lineFor = status => { window.voiceTestShowStatus(status); return el.lastElementChild.textContent; };
            return {
                heard: lineFor({ state: 'Heard', lastHeard: 'band up', lastIntent: 'BandUp', confidence: 0.91, dryRun: true }),
                ask: lineFor({ state: 'ConfirmNeeded', lastHeard: 'transmit on', lastIntent: 'TxOn', confidence: 0.92, dryRun: true }),
                refused: lineFor({ state: 'Unrecognised', lastHeard: 'transmit on', confidence: 0.57, dryRun: true, errorMessage: 'Not transmitting: needs 0.85' }),
                rejected: lineFor({ state: 'Unrecognised', dryRun: true }),
            };
        })()`);
        await page.mouse('mouseReleased', x, y);

        expect(trace.heard.includes('Heard \u201Cband up\u201D \u2192 BandUp (confidence 0.91)'), `heard line: ${trace.heard}`);
        expect(!/heard heard/i.test(trace.heard), `doubled word: ${trace.heard}`);
        expect(trace.ask.includes('Say confirm \u201Ctransmit on\u201D \u2192 TxOn'), `waiting line: ${trace.ask}`);
        expect(trace.refused.includes('Not transmitting: needs 0.85') && !trace.refused.includes('\u2192'), `refused line: ${trace.refused}`);
        expect(!trace.rejected.includes('\u2192') && !trace.rejected.includes('confidence') && !trace.rejected.includes('\u201C'), `rejected line: ${trace.rejected}`);
    } finally {
        await page.close();
    }
});

test('Every view says when there is a new release', async () => {
    // Answers as GitHub would, so this needs no network and no real release.
    const release = `{ tag_name: 'v99.0.0', html_url: 'https://example.invalid/', body: '', prerelease: false }`;
    const before = `{
        const real = window.fetch;
        window.fetch = (url, opts) => String(url).includes('api.github.com')
            ? Promise.resolve(new Response(JSON.stringify(String(url).includes('per_page') ? [${release}] : ${release}), { status: 200 }))
            : real(url, opts);
    }`;
    for (const path of ['/', '/flexui', '/radio', '/rtty-contest']) {
        const page = await open(path, { before });
        try {
            await page.waitFor(`!!document.getElementById('updateBanner')`, { what: `the update banner on ${path}`, timeoutMs: 10000 });
            const text = await page.eval(`document.getElementById('updateBanner').textContent`);
            expect(text.includes('v99.0.0'), `banner on ${path} says: ${text}`);
        } finally {
            await page.close();
        }
    }
});

// ---------------------------------------------------------------- the Controls page
// core/js/controls-page, shared with YWC: a dial for a phone or tablet.
const CONTROLS_STATE = [['IsConnected', true], ['ActiveVfo', 0], ['FrequencyA', 14200000], ['FrequencyB', 7100000], ['ModeA', 'USB'], ['ModeB', 'LSB'],
    ['BandA', '20m'], ['BandB', '40m'], ['AfGainA', 100], ['AfGainB', 50], ['RfGainA', 200], ['RfGainB', 255], ['SquelchA', 0], ['SquelchB', 0], ['IfWidthA', '2400'], ['IfWidthB', '2400'],
    ['NrA', '0'], ['NrB', '0'], ['NrLevelA', 100], ['NrLevelB', 100]];
async function openControls() {
    const page = await open('/controls', { settleMs: 1500 });
    await page.waitFor('__rwcTest.started > 0', { what: 'the hub' });
    for (const [p, v] of CONTROLS_STATE) await page.state(p, v);
    await page.clearWrites();
    return page;
}
const sent = async page => (await page.writes()).map(w => w.path.toLowerCase() + ' ' + JSON.stringify(w.body ?? null));
const vfoText = (page, v) => text(page, `#pkVfo${v} span`);
/** Turn the dial with a held pointer: `turns` of a full turn, + is clockwise. */
async function spinDial(page, turns, steps = 24) {
    const c = await page.pointOf('#pkDial'), rad = 70;
    const at = i => { const a = turns * 2 * Math.PI * i / steps; return [c.x + rad * Math.cos(a), c.y + rad * Math.sin(a)]; };
    await page.mouse('mouseMoved', ...at(0));
    await page.mouse('mousePressed', ...at(0));
    for (let i = 1; i <= steps; i++) await page.mouse('mouseMoved', ...at(i));
    await page.mouse('mouseReleased', ...at(steps));
    await sleep(200);
}

test('/controls: the dial tunes the selected VFO, and Lock and a lost radio stop it', async () => {
    const page = await openControls();
    try {
        expect(await vfoText(page, 'A') === '14.200.000', `A shows ${await vfoText(page, 'A')}`);
        await spinDial(page, 1);
        expect(await vfoText(page, 'A') === '14.200.600', `a full turn went to ${await vfoText(page, 'A')}`);
        let w = await page.writes();
        expect(w.length > 0 && w.every(x => x.path === '/api/cat/frequency/a'), `wrote ${JSON.stringify(w)}`);
        expect(w.at(-1).body.frequencyHz === 14200600, `last sent ${w.at(-1).body.frequencyHz}`);
        // The stubbed radio never moved, so once let go the page says where it still is.
        await sleep(1200);
        expect(await vfoText(page, 'A') === '14.200.000', `after a refused change it shows ${await vfoText(page, 'A')}`);
        await page.clearWrites();
        await page.click('#pkLock');
        await spinDial(page, 1);
        await page.click('#pkUp');
        expect((await page.writes()).length === 0, 'it tuned while locked');
        await page.click('#pkLock');
        await page.state('IsConnected', false);
        await spinDial(page, 1);
        expect((await page.writes()).length === 0, 'it tuned with no radio');
        await page.state('IsConnected', true);
        await page.state('ActiveVfo', 1);
        await page.click('#pkDown');
        const got = await sent(page);
        expect(got.length === 1 && got[0] === '/api/cat/frequency/b {"frequencyHz":7099990}', `B sent ${got}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/controls: Listen says why when Remote Audio is off, and sends the radio nothing', async () => {
    const page = await openControls();
    try {
        await page.click('#pkListen');
        await page.waitFor(`/Remote Audio is off/.test(document.querySelector('.pk-note').textContent)`, { what: 'the reason' });
        expect(await page.eval(`document.getElementById('pkListen').getAttribute('aria-pressed')`) === 'false', 'Listen stayed lit');
        expect((await page.writes()).length === 0, `wrote ${JSON.stringify(await page.writes())}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/controls: VFO, band, mode and levels send their own setting, and nothing transmits', async () => {
    const page = await openControls();
    try {
        const check = async (what, act, want) => {
            await page.clearWrites();
            await act();
            await sleep(150);
            const got = await sent(page);
            expect(got.length === 1 && got[0] === want, `${what} sent ${JSON.stringify(got)}, expected ${want}`);
        };
        const key = id => () => page.click(`.pk-side [data-id="${id}"]`);
        const level = (id, k) => () => page.eval(`document.querySelector('.rp-slider[data-id="${id}"] .rp-sl-track').dispatchEvent(new KeyboardEvent('keydown', { key: '${k}', bubbles: true, cancelable: true }))`);
        await check('40m', key('40m'), '/api/cat/band/a {"band":"40m"}');
        await check('CW-U', key('CW-U'), '/api/cat/mode/a {"mode":"CW-U"}');
        await check('Volume', level('af', 'ArrowRight'), '/api/cat/afgain/a 105');
        await check('RF gain', level('rf', 'ArrowLeft'), '/api/cat/rfgain/a {"value":195}');
        await check('Squelch', level('sql', 'ArrowRight'), '/api/cat/squelch/a {"value":5}');
        await check('Width', level('width', 'ArrowRight'), '/api/radio/ifwidth/a {"hz":2500}');
        const nrLit = () => page.eval(`document.querySelector('.pk-side [data-id="nr"]').getAttribute('aria-pressed')`);
        expect(await nrLit() === 'false', 'NR lit while off');
        await check('NR on', key('nr'), '/api/cat/nr/a {"code":"1"}');
        await page.state('NrA', '1');
        await page.state('NrB', '1');
        expect(await nrLit() === 'true', 'NR not lit while on');
        await check('NR off', key('nr'), '/api/cat/nr/a {"code":"0"}');
        await check('NR level', level('nrLevel', 'ArrowRight'), '/api/cat/nrlevel/a {"level":105}');
        await check('VFO B', () => page.click('#pkVfoB'), '/api/cat/active-vfo/b null');
        // One volume for the radio, whichever VFO is in use: it still shows A's level.
        await check('Volume on B', level('af', 'ArrowRight'), '/api/cat/afgain/b 105');
        expect(await nrLit() === 'true', 'NR is not shown on B');
        // A press on a volume track must not jump to where it was pressed.
        await sleep(800);
        await page.clearWrites();
        await page.click('.rp-slider[data-id="af"] .rp-sl-track');
        expect((await page.writes()).length === 0, 'a press on the volume changed it');
        // FM has no widths.
        await page.state('ModeB', 'FM');
        await page.clearWrites();
        await level('width', 'ArrowRight')();
        expect((await page.writes()).length === 0, 'Width sent something in FM');
        const words = await page.eval(`[...document.querySelectorAll('.pk button')].map(b => (b.getAttribute('aria-label') ?? b.textContent).trim())`);
        expect(!words.some(x => /^(tx|tune|mox|ptt|vox|atu|send)$/i.test(x)), `a transmit key: ${words}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/controls: fits a phone and a tablet, either way up', async () => {
    const page = await openControls();
    try {
        await page.state('IsTransmitting', true);   // the fullest heading
        for (const [w, h] of [[360, 740], [390, 844], [800, 1340], [1340, 800], [780, 360]]) {
            await page.cdp.send('Emulation.setDeviceMetricsOverride', { width: w, height: h, deviceScaleFactor: 1, mobile: true });
            await sleep(200);
            const s = await page.eval(`(() => { const d = document.getElementById('pkDial').getBoundingClientRect();
                const cut = [...document.querySelectorAll('.pk button')].filter(b => b.scrollWidth > b.clientWidth + 1).map(b => b.textContent);
                const head = [...document.querySelectorAll('.pk-head > *')].map(x => { const g = document.createRange(); g.selectNodeContents(x); return g.getBoundingClientRect(); });
                const lap = head.some((x, i) => head.some((y, j) => j > i && x.left < y.right && y.left < x.right && x.top < y.bottom && y.top < x.bottom));
                return { lap, over: document.documentElement.scrollWidth - innerWidth, bottom: d.bottom, size: d.width, round: Math.abs(d.width - d.height), cut }; })()`);
            expect(s.over <= 0, `${w}x${h}: ${s.over}px too wide`);
            expect(s.bottom <= h, `${w}x${h}: the dial ends at ${s.bottom}`);
            expect(s.size >= 200 && s.round < 1, `${w}x${h}: the dial is ${s.size}px, ${s.round}px out of round`);
            expect(!s.cut.length, `${w}x${h}: words cut off on ${s.cut}`);
            expect(!s.lap, `${w}x${h}: words overlap in the heading`);
        }
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- Quick settings
// core/js/ui/quick-settings.js, shared with the other app. The list is faked, so no test
// reads or writes the real settings.
const QUICK = [
    { id: 'auto-mode', label: 'Follow the band plan', hint: 'Why', on: true },
    { id: 'tx-alerts', label: 'Show transmit alerts', hint: 'Why', on: true },
];
const openQuick = path => open(path, { settleMs: 1500, before: `__rwcTest.getOverrides['/api/quick-settings'] = ${JSON.stringify(QUICK)};` });

for (const path of ['/', '/flexui', '/radio', '/radio-s', '/controls', '/rtty-contest'])
    test(`${path}: Quick settings opens, saves one switch and closes`, async () => {
        const page = await openQuick(path);
        try {
            await page.waitFor(`!!document.getElementById('quickSettingsBtn')`, { what: 'the key' });
            // Classic and Experimental start behind a cover that would take the click.
            await page.waitFor(`(o => !o || getComputedStyle(o).display === 'none')(document.getElementById('initOverlay'))`,
                { timeoutMs: 16000, what: 'start-up overlay gone' });
            await page.clearWrites();
            await page.click('#quickSettingsBtn');
            await page.waitFor(`!!document.getElementById('qs-tx-alerts')`, { what: 'the list' });
            const contest = path === '/rtty-contest';
            expect(await page.eval(`!!document.getElementById('qs-auto-mode')`) === !contest, 'the band plan switch is wrong for this page');
            const r = await page.eval(`(() => { const r = document.getElementById('quickSettings').getBoundingClientRect(); return { l: r.left, t: r.top, r: innerWidth - r.right, b: innerHeight - r.bottom }; })()`);
            expect(Math.min(r.l, r.t, r.r, r.b) >= 0, `the list runs off the page: ${JSON.stringify(r)}`);
            const id = contest ? 'tx-alerts' : 'auto-mode';
            await page.click('#qs-' + id);
            await page.waitFor(`__rwcTest.writes.some(w => w.path === '/api/quick-settings')`, { what: 'the save' });
            const w = await page.writes();
            expect(w.length === 1 && JSON.stringify(w[0].body) === JSON.stringify({ id, on: false }), `wrote ${JSON.stringify(w)}`);
            await page.waitFor(`!document.getElementById('qs-${id}').disabled`, { what: 'the switch coming back' });
            expect(!(await page.eval(`document.getElementById('qs-${id}').checked`)), 'the switch went back on');
            const flag = `window[document.documentElement.dataset.app + 'AutoModeChangeOnTune']`;
            expect((await page.eval(flag)) === false, 'clicks on this page would still follow the band plan');
            // Changed in another browser.
            await page.state('QuickSetting', { id: 'auto-mode', on: true });
            expect((await page.eval(flag)) === !contest, 'a change made elsewhere was not followed');
            await page.click('#quickSettingsBtn');
            expect(!(await page.eval(`!!document.getElementById('quickSettings')`)), 'the key did not close the list');
            expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
        } finally { await page.close(); }
    });

test('Quick settings: the app answers with its real list, and Settings follows a change', async () => {
    const page = await open('/Settings', { settleMs: 1500 });
    try {
        const list = await page.eval(`fetch('/api/quick-settings').then(r => r.json())`);
        for (const id of ['auto-mode', 'rtty-mode', 'rtty-centre', 'cw-apf', 'tx-alerts']) expect(list.some(s => s.id === id), `${id} is not listed`);
        expect(!list.some(s => /swr|inhibit/i.test(s.id)), 'a protection switch is in the list');
        const box = { 'auto-mode': 'Settings_AutoModeChangeOnTune', 'rtty-mode': 'rttyTunerSetMode', 'rtty-centre': 'rttyAutoCentreMark', 'cw-apf': 'cwReaderUseApf', 'tx-alerts': 'Settings_TxAlertEnabled' };
        for (const [id, el] of Object.entries(box)) for (const on of [false, true]) {
            await page.state('QuickSetting', { id, on });
            expect(await page.eval(`document.getElementById('${el}')?.checked`) === on, `${el} did not follow ${id}`);
        }
    } finally { await page.close(); }
});

// ---------------------------------------------------------------- the Gauges page
// core/js/gauges-page, shared with YWC: the radio's meters, large.
const gaugeText = (page, id) => page.eval(`document.querySelector('.gp-set [data-gauge="${id}"] .gp-value')?.textContent`);
const gaugesOn = page => page.eval(`[...document.querySelectorAll('.gp-set [data-gauge]')].map(b => b.dataset.gauge)`);
async function openGauges(path = '/gauges') {
    const page = await open(path, { settleMs: 1500 });
    await page.waitFor('__rwcTest.started > 0', { what: 'the hub' });
    for (const [p, v] of [['IsConnected', true], ['RadioPowerOn', true], ['IsTransmitting', false], ['ActiveVfo', 0], ['FrequencyA', 14200000], ['ModeA', 'USB']]) await page.state(p, v);
    await page.clearWrites();
    return page;
}

test('/gauges: five gauges follow the radio, and a lost radio shows no readings', async () => {
    const page = await openGauges();
    try {
        expect(JSON.stringify(await gaugesOn(page)) === '["s","po","swr","alc","vdd"]', `shows ${await gaugesOn(page)}`);
        await page.state('SMeterA', 0);
        await sleep(400);
        expect(await gaugeText(page, 's') === 'S0', `S-meter ${await gaugeText(page, 's')}`);
        await page.state('SMeterA', 200);
        await sleep(400);
        expect(/^S9\+\d+/.test(await gaugeText(page, 's')), `S-meter ${await gaugeText(page, 's')}`);
        expect(await gaugeText(page, 'swr') === '--', 'SWR on receive');
        expect((await text(page, '.gp-freq')).trim() === '14.200.000', `frequency ${await text(page, '.gp-freq')}`);
        await page.state('IsTransmitting', true);
        await page.state('PowerMeter', { value: 150, isTransmitting: true });
        await page.state('SWRMeter', 60);
        await sleep(900);
        expect(parseFloat(await gaugeText(page, 'po')) > 10, `power ${await gaugeText(page, 'po')}`);
        expect(parseFloat(await gaugeText(page, 'swr')) > 1, `SWR ${await gaugeText(page, 'swr')}`);
        expect(await page.eval(`document.querySelector('.gp').classList.contains('tx')`), 'no transmit border');
        await page.state('IsTransmitting', false);
        await sleep(400);
        expect(await gaugeText(page, 'po') === '0 W' && await gaugeText(page, 'swr') === '--', 'transmit gauges did not rest');
        await page.state('IsConnected', false);
        await sleep(300);
        expect(await gaugeText(page, 's') === '--', 'an old S-meter reading with no radio');
        expect(await text(page, '.gp-link') === 'Radio not connected', await text(page, '.gp-link'));
        expect((await page.writes()).length === 0, `it sent ${JSON.stringify(await page.writes())}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/gauges: choices change the gauges, are kept for each screen, and send nothing', async () => {
    const page = await openGauges();
    const press = sel => page.eval(`document.querySelector(${JSON.stringify(sel)}).click()`);
    try {
        await press('.gp-set [data-gauge="s"]');
        await press('#gpPick [data-v="comp"]');
        expect((await gaugesOn(page))[0] === 'comp', `first is ${await gaugesOn(page)}`);
        expect(!await page.eval(`document.getElementById('gpPick').open`), 'the list stayed open');
        await press('#gpSetup');
        for (const v of ['linear', 'lit', 'slow', '3']) await press(`#gpOpts [data-v="${v}"]:not([aria-label="Settings for"] *)`);
        expect((await gaugesOn(page)).length === 3, `${await gaugesOn(page)}`);
        expect(await page.eval(`document.querySelector('.gp').classList.contains('lit')`), 'not lit');
        await press('[aria-label="Settings for"] [data-v="2"]');
        expect((await gaugesOn(page)).length === 5, 'screen 2 took the settings of screen 1');
        expect(await page.eval('location.hash') === '#screen-2', await page.eval('location.hash'));
        expect((await page.eval(`document.getElementById('gpOwn').getAttribute('href')`)).endsWith('#screen-3'), 'own window');
        await press('[aria-label="Settings for"] [data-v="1"]');
        expect(JSON.stringify(await gaugesOn(page)) === '["comp","po","swr"]', `back on screen 1: ${await gaugesOn(page)}`);
        await press('#gpOptsDone');
        // Full screen: the buttons go, and the first press only brings them back.
        await page.click('#gpFull');
        await sleep(3500);
        expect(await page.eval(`document.querySelector('.gp').classList.contains('away')`), 'the buttons stayed');
        const at = await page.pointOf('.gp-set [data-gauge="comp"]');
        const tap = async () => { await page.cdp.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x: at.x, y: at.y }] }); await page.cdp.send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] }); await sleep(300); };
        await tap();
        expect(!await page.eval(`document.querySelector('.gp').classList.contains('away')`), 'the buttons did not come back');
        expect(!await page.eval(`document.getElementById('gpPick').open`), 'the first press changed a gauge');
        await tap();
        expect(await page.eval(`document.getElementById('gpPick').open`), 'the second press did not open the list');
        expect((await page.writes()).length === 0, `it sent ${JSON.stringify(await page.writes())}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.eval(`localStorage.removeItem('iwc.gauges')`); await page.close(); }
});

test('/gauges: each gauge shows the setting that goes with it', async () => {
    const page = await openGauges();
    const note = id => page.eval(`document.querySelector('.gp-set [data-gauge="${id}"] .gp-note')?.textContent`);
    try {
        await page.eval(`document.querySelector('.gp-set [data-gauge="s"]').click(); document.querySelector('#gpPick [data-v="comp"]').click()`);
        for (const [p, v] of [['Power', 50], ['MicGain', 37], ['ProcEnabled', true], ['ProcLevel', 19]]) await page.state(p, v);
        await sleep(300);
        expect(await note('po') === 'Set 50 W' && await note('alc') === 'MIC 37' && await note('comp') === 'COMP 19', `${await note('po')}, ${await note('alc')}, ${await note('comp')}`);
        expect(await note('swr') === '', `SWR ${await note('swr')}`);
        for (const style of ['round', 'linear']) {
            await page.eval(`document.querySelector('#gpOpts [data-v="${style}"]').click()`);
            await page.state('IsTransmitting', true);
            await page.state('PowerMeter', { value: 255, isTransmitting: true });
            await page.state('Power', 200);
            await page.state('ProcLevel', 100);
            await sleep(900);
            const lap = await page.eval(`[...document.querySelectorAll('.gp-set button')].filter(b => { const t = [...b.querySelectorAll('text')].filter(x => x.textContent).map(x => x.getBoundingClientRect()), n = b.querySelector('.gp-note').getBoundingClientRect();
                return n.width && t.filter(x => x.left < n.right - 1 && n.left < x.right - 1 && x.top < n.bottom - n.height / 2 && n.top < x.bottom - n.height / 2).length > 1; }).map(b => b.dataset.gauge)`);
            expect(lap.length === 0, `${style}: the setting runs into other words on ${lap}`);
        }
        await page.state('ProcEnabled', false);
        await sleep(300);
        expect(await note('comp') === 'COMP off', `off: ${await note('comp')}`);
        await page.state('ModeA', 'CW-U');
        await sleep(300);
        expect(await note('alc') === '' && await note('comp') === '' && await note('po') === 'Set 200 W', `CW: ${await note('alc')}, ${await note('comp')}`);
        await page.state('IsConnected', false);
        await sleep(300);
        expect(await note('po') === '', 'an old setting with no radio');
        expect((await page.writes()).length === 0, `it sent ${JSON.stringify(await page.writes())}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.eval(`localStorage.removeItem('iwc.gauges')`); await page.close(); }
});

test('/gauges: fits a phone, a tablet and a monitor', async () => {
    const page = await openGauges();
    try {
        for (const [w, h] of [[360, 740], [800, 1340], [1340, 800], [780, 360], [1920, 1080], [1000, 640]]) {
            await page.cdp.send('Emulation.setDeviceMetricsOverride', { width: w, height: h, deviceScaleFactor: 1, mobile: w < 1400 });
            await sleep(250);
            const s = await page.eval(`(() => { const b = [...document.querySelectorAll('.gp-set button')].map(x => x.getBoundingClientRect());
                return { over: document.documentElement.scrollWidth - innerWidth, down: document.documentElement.scrollHeight - innerHeight, small: Math.min(...b.map(x => Math.min(x.width, x.height))),
                    lap: b.some((x, i) => b.some((y, j) => j > i && x.left < y.right - 1 && y.left < x.right - 1 && x.top < y.bottom - 1 && y.top < x.bottom - 1)) }; })()`);
            expect(s.over <= 0 && s.down <= 0, `${w}x${h}: too big by ${s.over}, ${s.down}`);
            expect(s.small >= 70 && !s.lap, `${w}x${h}: smallest side ${s.small}px, overlapping ${s.lap}`);
        }
    } finally { await page.close(); }
});

const catButtonsStub = `
    window.__cat = { band: '20m', max: 34, banks: ['RTTY', 'SSB'], buttons: [
        { n: 1, name: 'Wide', commands: '16 40 00;', second: '', banks: ['SSB'], hasSecond: false, forBand: false, sendable: true },
        { n: 2, name: 'Narrow', commands: '16 40 01;', second: '16 40 00;', banks: ['RTTY', 'SSB'], hasSecond: true, forBand: false, sendable: true },
        { n: 3, name: 'Loose', commands: '26 00 01 01 01;', second: '', banks: [], hasSecond: false, forBand: false, sendable: true }] };
    window.__puts = [];
    const catWas = window.fetch;
    window.fetch = (input, init = {}) => {
        const url = String(input?.url ?? input);
        if (url !== '/api/cat-buttons') return catWas(input, init);
        if (init.method === 'PUT') {
            const sent = JSON.parse(init.body);
            window.__puts.push(sent);
            const kept = sent.filter(b => b.name).map((b, i) => ({ ...b, n: i + 1 }));
            window.__cat = { ...window.__cat, buttons: kept, banks: [...new Set(kept.flatMap(b => b.banks))].sort() };
        }
        return Promise.resolve(new Response(JSON.stringify(window.__cat), { status: 200, headers: { 'Content-Type': 'application/json' } }));
    };`;

test('CAT buttons: BANK shows one bank, and is remembered', async () => {
    const page = await open('/RadioWindow?g=catb', { settleMs: 1500, before: catButtonsStub });
    try {
        const names = () => page.eval(`JSON.stringify([...document.querySelectorAll('button')].map(b => b.firstChild?.textContent).filter(t => ['Wide', 'Narrow', 'Loose'].includes(t)))`);
        await page.waitFor(`!!document.querySelector('.rwc-cat-bank select option[value="SSB"]')`, { what: 'the BANK list' });
        expect(await visible(page, '.rwc-cat-bank'), 'BANK is not shown');
        expect(await names() === '["Wide","Narrow","Loose"]', `All shows ${await names()}`);
        const pick = v => page.eval(`(() => { const s = document.querySelector('.rwc-cat-bank select'); s.value = ${JSON.stringify(v)}; s.dispatchEvent(new Event('change')); })()`);
        await pick('RTTY');
        expect(await names() === '["Narrow"]', `RTTY shows ${await names()}`);
        expect(await page.eval(`localStorage.getItem('rwc.catButtons.bank')`) === 'RTTY', 'the bank was not kept');
        await pick('');
        expect(await names() === '["Wide","Narrow","Loose"]', `All again shows ${await names()}`);
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

test('/Settings: CAT button banks are made, renamed, deleted and saved', async () => {
    const page = await open('/Settings#catButtonsCard', { settleMs: 1500, before: catButtonsStub });
    try {
        await page.eval(`localStorage.setItem('rwc.catButtons.bank', 'SSB')`);
        const click = id => page.eval(`document.getElementById('${id}').click()`);
        const type = v => page.eval(`document.getElementById('catButtonsBankName').value = ${JSON.stringify(v)}`);
        const pick = v => page.eval(`(() => { const s = document.getElementById('catButtonsBank'); s.value = ${JSON.stringify(v)}; s.dispatchEvent(new Event('change')); })()`);
        const ticks = () => page.eval(`[...document.querySelectorAll('#catButtonsRows input[type=checkbox]')].slice(0, 4).map(c => c.checked ? 1 : 0).join('')`);
        const tickShown = () => visible(page, '#catButtonsRows input[type=checkbox]');
        const rowCount = await page.eval(`document.querySelectorAll('#catButtonsRows > .row').length`);
        expect(rowCount === 34, `${rowCount} rows`);
        expect(!(await tickShown()), 'ticks show with no bank chosen');
        await pick('SSB');
        expect(await tickShown(), 'no ticks with a bank chosen');
        expect(await ticks() === '1100', `SSB ticks ${await ticks()}`);
        await type('Phone');
        await click('catButtonsBankRename');
        await type('rtty');
        await click('catButtonsBankNew');
        expect(await page.eval(`document.getElementById('catButtonsBank').options.length`) === 3, 'a second bank called RTTY was made');
        await type('VarAC');
        await click('catButtonsBankNew');
        await page.eval(`document.querySelectorAll('#catButtonsRows input[type=checkbox]')[2].click()`);
        await type('Empty');
        await click('catButtonsBankNew');
        await pick('RTTY');
        await click('catButtonsBankDelete');
        await click('catButtonsSave');
        await sleep(300);
        const sent = await page.eval(`JSON.stringify(window.__puts.map(p => p.slice(0, 3).map(b => b.banks)))`);
        expect(sent === '[[["Phone"],["Phone"],["VarAC"]]]', `saved ${sent}`);
        const said = await text(page, '#catButtonsStatus');
        expect(/saved/.test(said) && /Empty/.test(said), `said ${said}`);
        expect(await page.eval(`localStorage.getItem('rwc.catButtons.bank')`) === 'Phone', 'the window did not follow the new name');
        expect(page.exceptions.length === 0, `uncaught exceptions:\n${page.exceptions.join('\n')}`);
    } finally { await page.close(); }
});

// ----------------------------------------------------------------

try {
    const up = await fetch(BASE + '/About').then(r => r.ok, () => false);
    if (!up) { console.error(`Nothing answering at ${BASE}. Start the app first.`); process.exit(2); }
    browser = await Browser.launch({ headless: !args.includes('--headed') });
    process.exitCode = await suite.run();
} finally {
    browser?.close();
}
