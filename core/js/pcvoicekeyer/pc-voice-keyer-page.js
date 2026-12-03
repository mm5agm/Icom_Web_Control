// Radio Web Control - PC voice keyer page
// Copied into each app's wwwroot at build time - see js/README.md. Edit it
// here, in the core, never in a wwwroot copy.
//
// Voice messages kept as .wav files on the PC. Pressing a message TRANSMITS
// it: the app keys the radio and plays the sound to the radio's USB sound
// device. Nothing plays by itself: only a click on a message button sends
// one. STOP and Esc always stop. Recording uses a PC microphone and never
// transmits; a level bar shows the mic while recording.

import { statusWords, secondsText, levelNote, meter, recordClock } from './pc-voice-keyer-data.js';

const CSS = `
:root { color-scheme: dark; }
body { margin: 0; background: #111; color: #eee; font: 16px/1.4 system-ui, "Segoe UI", sans-serif; }
.pvk { max-width: 760px; margin: 0 auto; padding: 16px; }
.pvk h1 { font-size: 1.3rem; margin: 0 0 12px; }
.pvk h2 { font-size: 1rem; color: #aaa; margin: 18px 0 8px; font-weight: 600; }
.pvk .state { padding: 8px 12px; border-radius: 6px; background: #1d1d1d; border: 1px solid #333; margin-bottom: 12px; }
.pvk .state.tx { background: #5a1414; border-color: #c03030; }
.pvk .state.rec { background: #4a3a10; border-color: #d0a020; }
.pvk button { background: #1f4f8a; color: #eee; border: 1px solid #2d6bb5; border-radius: 8px; padding: 10px 12px; cursor: pointer; font: inherit; }
.pvk button:disabled { opacity: .45; cursor: default; }
.pvk button.play { width: 100%; text-align: left; font-size: 1.1rem; padding: 14px 12px; }
.pvk button.play.on { background: #a02020; border-color: #e04040; }
.pvk button.small { padding: 6px 10px; font-size: .9rem; background: #2a2a2a; border-color: #555; }
.pvk button.small.sure { background: #8a1f1f; border-color: #c03030; }
.pvk button.rec { background: #2a2a2a; border-color: #d0a020; color: #ffd060; }
.pvk button.rec.on { background: #d0a020; color: #111; }
.pvk button.stop { background: #8a1f1f; border-color: #c03030; width: 100%; margin-top: 14px; font-size: 1.4rem; padding: 18px; }
.pvk .list { display: flex; flex-direction: column; gap: 10px; }
.pvk .row { display: grid; grid-template-columns: 1fr auto; gap: 6px 10px; align-items: center; background: #181818; border: 1px solid #2a2a2a; border-radius: 8px; padding: 8px; }
.pvk .row .info { grid-column: 1 / -1; color: #aaa; font-size: .85rem; display: flex; gap: 10px; flex-wrap: wrap; align-items: center; }
.pvk .row .info .warn { color: #ff9a60; }
.pvk input, .pvk select { background: #1d1d1d; color: #ddd; border: 1px solid #444; border-radius: 6px; padding: 5px 8px; font: inherit; font-size: .9rem; }
.pvk .recbox { display: flex; flex-direction: column; gap: 8px; background: #181818; border: 1px solid #2a2a2a; border-radius: 8px; padding: 10px; }
.pvk .line { display: flex; gap: 8px; flex-wrap: wrap; align-items: center; }
.pvk .bar { position: relative; flex: 1; min-width: 160px; height: 16px; background: #222; border: 1px solid #444; border-radius: 5px; overflow: hidden; }
.pvk .bar > i { position: absolute; left: 0; top: 0; bottom: 0; background: #3a9a3a; transition: width 80ms linear; }
.pvk .bar.hot > i { background: #c03030; }
.pvk .bar.quiet > i { background: #777; }
.pvk .err { color: #ffcc33; margin-top: 10px; min-height: 1.4em; }
.pvk .foot { color: #888; font-size: .9rem; }
.pvk .empty { color: #888; font-style: italic; }
`;

function el(tag, attrs = {}, ...kids) {
    const e = document.createElement(tag);
    for (const [k, v] of Object.entries(attrs)) {
        if (v === undefined || v === null || v === false) continue;
        if (k === 'class') e.className = v;
        else if (k === 'text') e.textContent = v;
        else e.setAttribute(k, v === true ? '' : v);
    }
    e.append(...kids.filter(k => k !== null && k !== undefined));
    return e;
}

/**
 * Draws the PC voice keyer into root.
 * options.api  base of the app's API ('/api/pc-voice-keyer')
 * options.modHelp  one line on setting the radio to take audio from USB
 */
export function startPcVoiceKeyerPage(root, { api = '/api/pc-voice-keyer', modHelp = '' } = {}) {
    document.head.append(el('style', { text: CSS }));

    const state = el('div', { class: 'state', role: 'status', 'aria-live': 'polite', text: 'Connecting…' });
    const list = el('div', { class: 'list', id: 'pvkList' });
    const stop = el('button', { class: 'stop', type: 'button', id: 'pvkStop', text: 'STOP  (Esc)' });
    const err = el('div', { class: 'err', role: 'alert' });

    const recName = el('input', { id: 'pvkRecName', maxlength: '32', placeholder: 'name for the new message', 'aria-label': 'Name for the new message' });
    const recBtn = el('button', { type: 'button', class: 'rec', id: 'pvkRec', text: '● RECORD' });
    const fill = el('i');
    const bar = el('div', { class: 'bar quiet', id: 'pvkLevel', 'aria-hidden': 'true' }, fill);
    const clock = el('span', { id: 'pvkClock', text: '' });
    const importFile = el('input', { type: 'file', id: 'pvkImportFile', accept: '.wav,audio/wav', 'aria-label': 'A .wav file to add' });
    const importBtn = el('button', { type: 'button', class: 'small', id: 'pvkImport', text: 'Add .wav file' });

    const micSel = el('select', { id: 'pvkMic', 'aria-label': 'PC microphone' });
    const outSel = el('select', { id: 'pvkOut', 'aria-label': 'Radio USB sound device' });
    const devSave = el('button', { type: 'button', class: 'small', id: 'pvkDevSave', text: 'Save' });
    const devNote = el('span', { class: 'foot', id: 'pvkDevNote' });

    root.append(el('div', { class: 'pvk' },
        el('h1', { text: 'PC voice keyer' }),
        state,
        el('h2', { text: 'Messages' }),
        list,
        stop,
        err,
        el('h2', { text: 'Record a new message' }),
        el('div', { class: 'recbox' },
            el('div', { class: 'line' }, recName, recBtn),
            el('div', { class: 'line' }, el('span', { text: 'Mic' }), bar, clock),
            el('div', { class: 'line' }, importFile, importBtn)),
        el('h2', { text: 'Sound devices' }),
        el('div', { class: 'recbox' },
            el('label', { class: 'line' }, el('span', { text: 'Record from' }), micSel),
            el('label', { class: 'line' }, el('span', { text: 'Play to (the radio)' }), outSel),
            el('div', { class: 'line' }, devSave, devNote)),
        el('p', { class: 'foot', text:
            'Each message button TRANSMITS: the app keys the radio and plays the message to the radio’s USB sound device. ' +
            'Messages play only in LSB, USB, AM or FM. Recording uses the PC microphone and does not transmit. ' +
            'Every message is levelled to the same peak when it is saved. ' + modHelp })));

    let last = null;
    let timer = 0;
    let rows = '';
    const sure = new Set();

    const json = async (url, init) => {
        const r = await fetch(url, init);
        const body = await r.json().catch(() => ({}));
        if (!r.ok) throw new Error(body.error || `${r.status} ${r.statusText}`);
        return body;
    };
    const post = (path, body) => json(`${api}/${path}`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body ?? {}) });

    function buildRows(s) {
        list.replaceChildren();
        if (!s.messages.length) {
            list.append(el('p', { class: 'empty', text: 'No messages yet. Record one below, or add a .wav file.' }));
            return;
        }
        s.messages.forEach((m, i) => {
            const play = el('button', { type: 'button', class: 'play', id: `pvkPlay${i + 1}`, 'data-id': m.id, text: `${i + 1}  ${m.name}` });
            play.addEventListener('click', () => playMsg(m.id));
            const name = el('input', { maxlength: '32', value: m.name, 'aria-label': `Name for message ${i + 1}` });
            name.addEventListener('change', async () => {
                try { await post('rename', { id: m.id, name: name.value }); } catch (e) { err.textContent = e.message; }
                rows = ''; poll();
            });
            const del = el('button', { type: 'button', class: 'small', id: `pvkDel${i + 1}`, text: 'Delete' });
            del.addEventListener('click', async () => {
                if (!sure.has(m.id)) {
                    sure.add(m.id);
                    del.textContent = 'Sure? Delete';
                    del.classList.add('sure');
                    setTimeout(() => { sure.delete(m.id); del.textContent = 'Delete'; del.classList.remove('sure'); }, 4000);
                    return;
                }
                sure.delete(m.id);
                try { await post('delete', { id: m.id }); } catch (e) { err.textContent = e.message; }
                rows = ''; poll();
            });
            const note = levelNote(m.peakDb);
            list.append(el('div', { class: 'row' }, play, del,
                el('div', { class: 'info' }, name,
                    el('span', { text: secondsText(m.seconds) }),
                    el('span', { class: note.warn ? 'warn' : '', text: note.text }))));
        });
    }

    function show(s) {
        last = s;
        state.textContent = statusWords(s);
        state.classList.toggle('tx', !!(s && (s.playing || s.transmitting)));
        state.classList.toggle('rec', !!(s && s.recording));
        if (!s) return;
        const key = JSON.stringify(s.messages);
        if (key !== rows) { rows = key; buildRows(s); }
        const busy = !!(s.playing || s.recording);
        list.querySelectorAll('button.play').forEach(b => {
            b.disabled = !s.ready || busy;
            b.classList.toggle('on', b.dataset.id === s.playing);
        });
        recBtn.disabled = !!s.playing || s.transmitting || (!s.recording && s.messages.length >= s.maxMessages);
        recBtn.classList.toggle('on', !!s.recording);
        recBtn.textContent = s.recording ? '■ STOP AND KEEP' : '● RECORD';
        importBtn.disabled = busy;
        const m = meter(s.recording ? s.recordLevel : 0);
        fill.style.width = `${m.pct}%`;
        bar.classList.toggle('hot', m.hot);
        bar.classList.toggle('quiet', m.quiet);
        clock.textContent = s.recording ? recordClock(s.recordSeconds, s.maxSeconds) : '';
    }

    async function poll() {
        clearTimeout(timer);
        try { show(await json(`${api}/status`)); } catch { show(null); }
        // Fast while recording or playing, for the level bar and the button lights.
        timer = setTimeout(poll, last && (last.recording || last.playing || last.transmitting) ? 100 : 1000);
    }

    async function playMsg(id) {
        if (!last || !last.ready) return;
        err.textContent = '';
        try { await post('play', { id }); } catch (e) { err.textContent = e.message; }
        poll();
    }

    async function halt() {
        err.textContent = '';
        try {
            if (last && last.recording) await post('record/stop', { name: recName.value });
            else await post('stop');
            recName.value = last && last.recording ? '' : recName.value;
        } catch (e) { err.textContent = e.message; }
        rows = ''; poll();
    }

    recBtn.addEventListener('click', async () => {
        err.textContent = '';
        if (last && last.recording) return halt();
        try { await post('record'); } catch (e) { err.textContent = e.message; }
        poll();
    });

    importBtn.addEventListener('click', async () => {
        err.textContent = '';
        const f = importFile.files && importFile.files[0];
        if (!f) { err.textContent = 'Choose a .wav file first.'; return; }
        const form = new FormData();
        form.append('file', f);
        form.append('name', recName.value);
        try { await json(`${api}/import`, { method: 'POST', body: form }); importFile.value = ''; recName.value = ''; }
        catch (e) { err.textContent = e.message; }
        rows = ''; poll();
    });

    async function loadDevices() {
        try {
            const d = await json(`${api}/devices`);
            micSel.replaceChildren(el('option', { value: '', text: 'Windows default microphone' }),
                ...d.inputs.map(n => el('option', { value: n, text: n })));
            outSel.replaceChildren(el('option', { value: '', text: 'Find the USB Audio CODEC' }),
                ...d.outputs.map(n => el('option', { value: n, text: n })));
            micSel.value = d.inputs.includes(d.input) ? d.input : '';
            outSel.value = d.outputs.includes(d.output) ? d.output : '';
            devNote.textContent = d.outputInUse ? `Playing to: ${d.outputInUse}` : 'No radio USB sound device found.';
        } catch (e) { devNote.textContent = e.message; }
    }

    devSave.addEventListener('click', async () => {
        try { await post('devices', { input: micSel.value, output: outSel.value }); devNote.textContent = 'Saved.'; }
        catch (e) { devNote.textContent = e.message; }
        loadDevices(); poll();
    });

    stop.addEventListener('click', halt);
    document.addEventListener('keydown', e => { if (e.key === 'Escape') { e.preventDefault(); halt(); } });

    loadDevices();
    poll();
}
