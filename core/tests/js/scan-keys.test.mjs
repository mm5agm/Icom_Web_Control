// The SCAN key says why a scan stopped, unless the operator stopped it
// (Toine, IWC D#318: a bank scan stopped and the key said nothing).
import { test } from 'node:test';
import assert from 'node:assert/strict';

const store = new Map([['rwc.listScan.source', 'list']]);
globalThis.localStorage = { getItem: k => store.get(k) ?? null, setItem: (k, v) => store.set(k, String(v)) };
globalThis.document = { createElement: () => ({ dataset: {}, appendChild() {}, addEventListener() {} }) };
globalThis.Option = class {};
const { scanKeys } = await import('../../js/radio-panel/scan-keys.js');

async function subAfter(stoppedBy) {
    const answer = { scanning: true };
    globalThis.fetch = async url => ({
        ok: true,
        json: async () => String(url).includes('radio-support') ? { scanning: true }
            : answer.scanning ? { scanning: true, source: 'list' } : { scanning: false, source: 'list', stoppedBy },
    });
    let sub;
    const panel = { setKey: (id, s) => { if (id === 'scan' && 'sub' in s) sub = s.sub; } };
    await new Promise(done => {
        scanKeys(panel, { onStart: () => { answer.scanning = false; }, onStop: done });
    });
    return sub;
}

for (const [why, text] of [['signal', 'SIGNAL'], ['tuned', 'TUNED'], ['transmit', 'TX'],
    ['disconnected', 'NO RADIO'], ['error', 'FAILED'], ['radio', 'ENDED'], ['operator', '']]) {
    test(`stopped by ${why}: "${text}"`, async () => assert.equal(await subAfter(why), text));
}

// A scan started from the Memories window lights SCAN too, and its reason
// shows there (Toine, IWC D#318).
const listScan = await import('../../js/ui/list-scan.js');
function idlePanel() {
    const answer = { scanning: false, stoppedBy: 'none' }, seen = [];
    globalThis.fetch = async (url, opts) => {
        if (opts?.method === 'POST') answer.scanning = JSON.parse(opts.body).action === 'start';
        return { ok: true, json: async () => String(url).includes('radio-support') ? {} : { source: 'list', ...answer } };
    };
    const panel = { setKey: (id, s) => { if (id === 'scan' && 'sub' in s) seen.push(s); }, openKeyList() {} };
    return { answer, seen, panel };
}

test('a scan started by the Memories window lights SCAN and shows why it stopped', async () => {
    const { answer, seen, panel } = idlePanel();
    let starts = 0;
    const done = new Promise(res => scanKeys(panel, { onStart: () => starts++, onStop: res }));
    await listScan.startScan();
    assert.equal(seen.at(-1).on, true);
    answer.scanning = false; answer.stoppedBy = 'signal';
    await done;
    assert.equal(starts, 1);
    assert.deepEqual(seen.at(-1), { on: false, sub: 'SIGNAL' });
});

test('a scan started on another page is picked up', async () => {
    const { answer, seen, panel } = idlePanel();
    const lit = new Promise(res => scanKeys(panel, { onStart: res }));
    answer.scanning = true;
    const keep = setTimeout(() => {}, 5000);   // the follower's timer doesn't keep Node alive
    await lit;
    clearTimeout(keep);
    assert.equal(seen.at(-1).on, true);
    answer.scanning = false;
});

test("a scan the keys start themselves is counted once, on its own key", async () => {
    const { answer, panel } = idlePanel();
    const lit = [];
    panel.setKey = (id, s) => { if (s.on) lit.push(id); };
    let starts = 0;
    const keys = scanKeys(panel, { onStart: () => starts++ });
    await keys.startRadio('select', 'sscan');
    assert.equal(starts, 1);
    assert.deepEqual(lit, ['sscan']);
    await keys.stop();
});

test('SCAN offers "squelch opens" where the app can read it, and shows SQL while it runs', async () => {
    const { answer, seen, panel } = idlePanel();
    const idle = globalThis.fetch;
    let sent;
    globalThis.fetch = async (url, opts) => {
        if (opts?.method === 'POST') sent = JSON.parse(opts.body);
        if (String(url).includes('radio-support')) return { ok: true, json: async () => ({ squelchStop: true }) };
        if (String(url).includes('memorybank')) return { ok: true, json: async () => ['2m'] };
        return idle(url, opts);
    };
    let open;
    panel.openKeyList = (id, items) => open(items);
    const list = () => new Promise(res => { open = res; keys.press('scan'); });
    const keys = scanKeys(panel);
    const lit = new Promise(res => listScan.onScanStarted(res));
    (await list()).find(i => i.label?.endsWith('SQUELCH OPENS')).run();
    await lit;
    await new Promise(res => setTimeout(res, 20));
    assert.equal(sent.squelch, true);
    assert.deepEqual(seen.at(-1), { on: true, sub: 'SQL' });
    await keys.stop();
    assert.ok((await list()).some(i => i.group === 'SCAN A BANK, STOP WHEN SQUELCH OPENS'));
    answer.scanning = false;
    listScan.choose('5');
});
