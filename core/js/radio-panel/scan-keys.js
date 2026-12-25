// Radio Web Control – the radio panel's scan keys, shared by YWC and IWC.
// SCAN opens a list of every scan the app offers for this radio: the list
// scan's stop levels (the app tunes its own memory list) and the radio's own
// scans (memory, select memory, VFO, programmed, ΔF, PMS: whichever the radio
// has, from radio-support radioScans). A press while any scan runs stops it.
// RESUME lists the radio's scan resume choices (radio-support scanResume).
// Everything goes through list-scan.js, so the Memories window, the Memory
// Panel and these keys start, stop and report the same scans.

import * as listScan from '../ui/list-scan.js';

// Short names for the key's second line.
const SHORT = {
    'memory': 'MEM', 'select': 'SEL', 'mode-select': 'MODE', 'vfo-up': 'VFO ▴', 'vfo-down': 'VFO ▾',
    'pms': 'PMS', 'programmed': 'PROG', 'fine-programmed': 'F.PROG', 'fine-df': 'F.ΔF',
    'df-5k': 'ΔF 5k', 'df-10k': 'ΔF 10k', 'df-20k': 'ΔF 20k', 'df-50k': 'ΔF 50k',
    'df-100k': 'ΔF 100k', 'df-500k': 'ΔF 500k', 'df-1m': 'ΔF 1M',
};
// Why a scan stopped, when the operator didn't stop it.
export const STOP_SHORT = {
    signal: 'SIGNAL', tuned: 'TUNED', transmit: 'TX', disconnected: 'NO RADIO', error: 'FAILED', radio: 'ENDED',
};
const FOLLOW_MS = 2000;   // how often to look for a scan started elsewhere
const RESUME_SHORT = { off: 'OFF', on: 'ON', pause: 'PAUSE', time: '5 S' };

// The key definitions for a panel's memKeys. hasResume: the radio has a scan
// resume setting the app reaches (radio-support scanResume not empty).
export function scanKeyDefs(hasResume) {
    return [
        { id: 'scan', label: 'SCAN', title: "Pick a scan: your memory list (stops on a signal, the way you pick) or one of the radio's own scans. Press again to stop. It only receives" },
        ...(hasResume ? [{ id: 'resume', label: 'RESUME', title: "What the radio's own scan does when it finds a signal" }] : []),
    ];
}

// panel: the mounted radio panel. Options:
//   onStart(kind)  a scan started: kind is the radio scan's id, or null for the list scan
//   onStop()       it stopped
// Returns { press(id) → true if it was a scan key, startRadio(kind, keyId) }.
export function scanKeys(panel, { onStart, onStop } = {}) {
    let support = null, running = '', unwatch = null, sayTimer = 0, starting = false;
    const getSupport = async () => {
        if (support) return support;
        try { const r = await fetch('/api/memory/radio-support'); if (r.ok) support = await r.json(); } catch { /* none */ }
        if (support) listScan.fillChoices(document.createElement('select'), support);
        return support;
    };
    const show = (id, on, sub) => panel.setKey(id, { on, sub }, 'mem');
    const say = (id, text) => {
        clearTimeout(sayTimer);
        show(id, false, text);
        sayTimer = setTimeout(() => show(id, false, ''), 4000);
    };
    const stopped = st => {
        const id = running;
        running = '';
        if (unwatch) { unwatch(); unwatch = null; }
        if (!id) return;
        show(id, false, STOP_SHORT[st?.stoppedBy] ?? '');
        if (id !== 'scan') show('scan', false, '');
        onStop?.();
    };
    const watch = () => {
        if (unwatch) unwatch();
        unwatch = listScan.watchScan(st => { if (st && !st.scanning) stopped(st); });
    };
    const started = (keyId, kind) => {
        clearTimeout(sayTimer);
        running = keyId;
        show(keyId, true, kind ? (SHORT[kind] ?? 'RADIO') : listScan.stopChoice().short);
        onStart?.(kind);
        watch();
    };
    const failText = (kind, r) => !r?.error ? 'FAILED'
        : /not connected/i.test(r.error) ? 'NO RADIO'
        : kind === 'select' && /SEL/.test(r.error) ? 'NO SEL'
        : 'REFUSED';

    async function stop() {
        const r = await listScan.stopScan();
        if (r.ok) stopped(r.data);
        else say(running || 'scan', 'FAILED');
    }

    // These keys' own starts light their own key, so the follower below skips them.
    async function ownStart(send) {
        starting = true;
        try { return await send(); } finally { starting = false; }
    }

    async function start(keyId) {
        const kind = listScan.radioChosen();
        const r = await ownStart(() => listScan.startScan());
        if (r.ok) started(keyId, kind);
        else say(keyId, failText(kind, r));
        if (!r.ok && r.error) panel.setKey(keyId, { title: r.error }, 'mem');
    }

    async function startRadio(kind, keyId) {
        if (running) return stop();
        await getSupport();
        const r = await ownStart(() => listScan.startRadioScan(kind));
        if (r.ok) started(keyId, kind);
        else say(keyId, failText(kind, r));
    }

    async function scanList() {
        if (running) return stop();
        const s = await getSupport();
        const kinds = listScan.radioKinds(s);
        const chosen = listScan.radioChosen();
        const level = listScan.getLevel();
        let banks = null;
        try { const r = await fetch('/api/memorybank'); if (r.ok) banks = await r.json(); } catch { /* list only */ }
        const noBanks = Array.isArray(banks) && !banks.length;
        if (!Array.isArray(banks)) banks = [];
        const bank = listScan.bankChoice(banks, listScan.getBank());
        const items = [{ group: listScan.stopChoices().length > listScan.LEVELS.length ? 'SCAN MY MEMORY LIST, STOP AT OR WHEN' : 'SCAN MY MEMORY LIST, STOP AT' }];
        for (const l of listScan.stopChoices()) items.push({
            label: (!chosen && !bank && l.v === level ? '✓ ' : '') + l.text, on: !chosen && !bank && l.v === level,
            title: `Scan your memory list and stop on the first memory ${l.when}`,
            run: () => { listScan.setBank(''); listScan.choose(String(l.v)); start('scan'); },
        });
        // Scan banks (Bruce VK2RT): a saved bank, scanned without loading it,
        // stopping the way last chosen.
        const how = listScan.stopChoice();
        if (banks.length) {
            items.push({ group: `SCAN A BANK, ${how.v === listScan.SQUELCH ? 'STOP WHEN SQUELCH OPENS' : 'STOP AT ' + how.text}` });
            for (const n of banks) items.push({
                label: (!chosen && bank === n ? '✓ ' : '') + n, on: !chosen && bank === n,
                title: `Scan the bank ${n} without loading it, and stop on the first memory ${how.when}`,
                run: () => { listScan.setBank(n); listScan.choose(String(level)); start('scan'); },
            });
        }
        // Say why no bank is listed, so the bank scan doesn't look missing.
        if (noBanks) items.push({ group: 'SCAN A BANK: NONE YET. MAKE ONE WITH NEW BANK… IN MEMORIES' });
        if (kinds.length) {
            items.push({ group: "THE RADIO'S OWN SCAN" });
            for (const k of kinds) items.push({
                label: (chosen === k ? '✓ ' : '') + listScan.radioLabel(k), on: chosen === k,
                title: `Start the radio's ${listScan.radioLabel(k).toLowerCase()}. It only receives`,
                run: () => { listScan.choose('radio:' + k); start('scan'); },
            });
        }
        panel.openKeyList('scan', items, 'mem');
    }

    async function resumeList() {
        const s = await getSupport();
        const ids = (s?.scanResume ?? []).filter(k => listScan.RESUME_CHOICES[k]);
        if (!ids.length) return say('resume', 'NONE');
        const now = await listScan.readResume();
        const items = [{ group: 'SCAN RESUME' }];
        for (const k of ids) items.push({
            label: (k === now ? '✓ ' : '') + listScan.RESUME_CHOICES[k], on: k === now,
            run: async () => {
                const r = await listScan.setResume(k);
                if (r.ok) show('resume', false, RESUME_SHORT[k] ?? k.toUpperCase());
                else say('resume', /not connected/i.test(r.error ?? '') ? 'NO RADIO' : 'FAILED');
            },
        });
        panel.openKeyList('resume', items, 'mem');
    }

    // SCAN follows a scan it didn't start (Toine, IWC D#318): at once when the
    // Memories window on this page started it, within FOLLOW_MS when another
    // page or device did, and one already running when the page opens.
    const follow = kind => { if (!running && !starting) started('scan', kind); };
    const lookForScan = async () => {
        if (running || starting) return;
        const st = await listScan.scanStatus();
        if (st?.scanning) follow(st.source === 'radio' ? (listScan.radioChosen() ?? 'memory') : null);
    };
    listScan.onScanStarted(follow);
    getSupport().then(async s => {
        if (s?.scanning) await lookForScan();
        setInterval(lookForScan, FOLLOW_MS).unref?.();   // unref: Node, in the tests
        if (s?.scanResume?.length) {
            const v = await listScan.readResume();
            if (v) show('resume', false, RESUME_SHORT[v] ?? '');
        }
    });

    return {
        press(id) {
            if (id === 'scan') { scanList(); return true; }
            if (id === 'resume') { resumeList(); return true; }
            return false;
        },
        startRadio,
        stop,
        get running() { return running; },
    };
}
