// scope-speed.js - the radio's own scope SPEED (CI-V 27 1A): FAST, MID or SLOW.
//
// How often the radio sends a sweep. It is not the waterfall Speed in the
// SCOPE panel, which only sets how fast IWC scrolls what it is given. On an
// IC-7300MK2: 30, 10 and 4 sweeps a second over the network, and 3 to 4 over
// USB whatever it is set to.
//
// The radio has one scope and keeps the speed itself, so IWC saves nothing and
// every list on every page shows what the radio says. It can be changed on the
// radio too, so one question every few seconds, shared by the page's lists,
// keeps them right. Nothing is asked while the page is hidden.
//
//   GET  /api/cat/scopespeed        -> {available, speed: 'fast'|'mid'|'slow'|null}
//   POST /api/cat/scopespeed/fast
//
// Every view has it, beside Refine; a test fails for one that doesn't.

const API = '/api/cat/scopespeed';
const POLL_MS = 5000;
const SPEEDS = ['fast', 'mid', 'slow'];

export const SPEED_TITLE =
    "Sweep speed - how often the radio sends a new sweep: the SPEED key on the radio's own scope. " +
    'FAST is only much faster over the network; over USB there is little difference. ' +
    'The waterfall has its own speed.';

const lists = [];     // { sel, box } of every bound list
let timer = null;
let sending = 0;      // a change on its way: what the radio said before it is stale
let changes = 0;

function show(info) {
    for (const { sel, box } of lists) {
        box.style.display = info.available ? '' : 'none';
        // Not while the operator has it open.
        if (info.speed && document.activeElement !== sel) sel.value = info.speed;
        sel.disabled = !info.speed;
    }
}

async function refresh() {
    const before = changes;
    try {
        const r = await fetch(API);
        const info = r.ok ? await r.json() : null;
        if (info && !sending && before === changes) show(info);
    } catch { /* asked again shortly */ }
}

async function poll() {
    if (!document.hidden) await refresh();
    timer = setTimeout(poll, POLL_MS);
}

async function send(sel) {
    const speed = sel.value;
    changes++;
    sending++;
    sel.blur();
    try {
        const r = await fetch(`${API}/${speed}`, { method: 'POST' });
        if (!r.ok) console.warn('Scope speed not set:', r.status);
    } catch (err) {
        console.warn('Scope speed not set:', err);
    }
    sending--;
    await refresh();   // what the radio has now, so a refused change goes back
}

/**
 * Fills a list the page has drawn and keeps it on the radio's speed. Hidden
 * until the radio is known to have one.
 * @param {HTMLSelectElement|null} sel
 * @param {{group?:HTMLElement|null, prefix?:string}} [o]  group: what to show and hide, if not the list
 */
export function bindScopeSpeed(sel, { group = null, prefix = '' } = {}) {
    if (!sel) return;
    for (const s of SPEEDS) sel.append(new Option(prefix + s.toUpperCase(), s));
    const box = group ?? sel;
    box.style.display = 'none';
    sel.addEventListener('change', () => send(sel));
    lists.push({ sel, box });
    if (timer === null) timer = setTimeout(poll, 0);   // after the page's other lists are bound
}

/**
 * The radio-panel views: a SPEED list in a tool strip, before `before` if
 * given and present, else at the end. Does nothing without a strip.
 */
export function addScopeSpeedTo(strip, className, before = null) {
    if (!strip) return null;
    const sel = document.createElement('select');
    sel.className = className + ' iwc-scope-speed';
    sel.title = SPEED_TITLE;
    sel.setAttribute('aria-label', "Scope sweep speed, on the radio");
    // A click here is not a click on the spectrum (click-to-tune).
    for (const ev of ['pointerdown', 'click', 'wheel']) sel.addEventListener(ev, e => e.stopPropagation());
    bindScopeSpeed(sel, { prefix: 'SPEED ' });
    const at = before && strip.querySelector(before);
    if (at) strip.insertBefore(sel, at); else strip.append(sel);
    return sel;
}
