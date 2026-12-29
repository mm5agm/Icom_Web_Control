import test from 'node:test';
import assert from 'node:assert/strict';
import { bankOf, channelsAt, nextChannel } from '../../wwwroot/js/ui/channel-step.js';

// A-01, A-05, B-01, B-99, C-02
const used = [1, 5, 100, 198, 200].map(channel => ({ channel }));
const go = (at, dir, bank) => nextChannel(used, at, dir, bank)?.channel ?? null;

test('channels number through the banks', () => {
    assert.deepEqual([1, 99, 100, 198, 199, 495].map(bankOf), [1, 1, 2, 2, 3, 5]);
});

test('with no bank, a step goes through them all and round the ends', () => {
    assert.equal(go(5, 1), 100);
    assert.equal(go(200, 1), 1);
    assert.equal(go(1, -1), 200);
    assert.equal(go(0, 1), 1);
});

test('with a bank, a step stays inside it', () => {
    assert.equal(go(5, 1, 1), 1);
    assert.equal(go(1, -1, 1), 5);
    assert.equal(go(198, 1, 2), 100);
    assert.equal(go(100, -1, 2), 198);
});

test('just after picking a bank, or from another bank, a step starts at its ends', () => {
    assert.equal(go(99, 1, 2), 100);
    assert.equal(go(99, -1, 2), 198);
    assert.equal(go(5, 1, 3), 200);
});

test('an empty bank gives nothing', () => {
    assert.equal(go(0, 1, 4), null);
    assert.equal(nextChannel([], 0, 1), null);
});

test('a scan is found on its channel by frequency, SEL mark and bank', () => {
    const ch = (channel, frequencyHz, selected = false) => ({ channel, frequencyHz, selected });
    const list = [ch(1, 145e6), ch(5, 145e6, true), ch(6, 146e6), ch(100, 145e6, true), ch(101, 147e6), ch(7, 148e6, true), ch(8, 148e6, true)];
    const at = (hz, o) => channelsAt(list, hz, o).map(c => c.channel);
    assert.deepEqual(at(145e6, { select: true, bank: 1 }), [5]);
    assert.deepEqual(at(145e6, { select: true, bank: 2 }), [100]);
    assert.deepEqual(at(145e6, { bank: 1 }), [1, 5]);
    assert.deepEqual(at(146e6, { select: true, bank: 1 }), [6]);   // SEL set on the radio since
    assert.deepEqual(at(147e6, { bank: 1 }), [101]);               // bank changed on the radio
    assert.deepEqual(at(148e6, { select: true, bank: 1 }), [7, 8]);
    assert.deepEqual(at(149e6), []);
    assert.deepEqual(at(0), []);
    assert.deepEqual(channelsAt(null, 145e6), []);
});
