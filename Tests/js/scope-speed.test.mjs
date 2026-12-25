// The SPEED list: shows the radio's own speed, sends a change, and goes back if it is refused.
import { test } from 'node:test';
import assert from 'node:assert/strict';

const el = () => ({
    style: {}, options: [], value: '', disabled: false, on: {}, children: [],
    append(o) { (o.text ? this.options : this.children).push(o); },
    addEventListener(t, f) { (this.on[t] ??= []).push(f); },
    setAttribute() {}, querySelector() { return null; }, blur() { if (document.activeElement === this) document.activeElement = null; },
});
globalThis.Option = class { constructor(text, value) { this.text = text; this.value = value; } };
globalThis.document = { hidden: false, activeElement: null, createElement: el };
const radio = { available: true, speed: 'slow' };
let refuse = false;
const posts = [];
globalThis.fetch = async (url, o) => {
    if (o?.method === 'POST') {
        const s = url.split('/').pop();
        posts.push(s);
        if (refuse) return { ok: false, status: 502 };
        radio.speed = s;
    }
    return { ok: true, json: async () => ({ ...radio }) };
};
const { mock } = await import('node:test');
mock.timers.enable({ apis: ['setTimeout'] });
const settle = async () => { for (let i = 0; i < 10; i++) await Promise.resolve(); };
const poll = async () => { mock.timers.tick(5000); await settle(); };

const { addScopeSpeedTo, bindScopeSpeed } = await import('../../wwwroot/js/ui/scope-speed.js');
const strip = el();
const a = addScopeSpeedTo(strip, 'x');
const b = el(), group = el();
bindScopeSpeed(b, { group });

test('hidden until the radio is asked, then on the radio\'s speed', async () => {
    assert.equal(a.style.display, 'none');
    assert.equal(group.style.display, 'none');
    await poll();
    assert.deepEqual(a.options.map(o => o.text), ['SPEED FAST', 'SPEED MID', 'SPEED SLOW']);
    assert.deepEqual([a.value, b.value, a.style.display, group.style.display], ['slow', 'slow', '', '']);
});

test('a choice is sent once and every list follows', async () => {
    a.value = 'fast';
    a.on.change[0]();
    await settle();
    assert.deepEqual(posts, ['fast']);
    assert.equal(b.value, 'fast');
});

test('a change made on the radio shows, but not in a list the operator has open', async () => {
    document.activeElement = b;
    radio.speed = 'mid';
    await poll();
    assert.deepEqual([a.value, b.value], ['mid', 'fast']);
    document.activeElement = null;
    await poll();
    assert.equal(b.value, 'mid');
});

test('a refused change goes back to what the radio has', async () => {
    refuse = true;
    a.value = 'slow';
    a.on.change[0]();
    await settle();
    assert.equal(a.value, 'mid');
});

test('no answer from the radio greys the list; a radio without a speed hides it', async () => {
    radio.speed = null;
    await poll();
    assert.equal(a.disabled, true);
    radio.available = false;
    await poll();
    assert.deepEqual([a.style.display, group.style.display], ['none', 'none']);
});
