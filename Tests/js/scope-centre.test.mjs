// Where the pane is centred on an Icom's Center-mode sweep (scope-centre.js).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { scopeCentre, SETTLE_MS } from '../../wwwroot/js/ui/scope-centre.js';

const D = 14_074_000, SPAN = 10_000;

test('the first sweep centres the pane on the sweep: +1.5 kHz in USB, -1.5 in LSB, 0 on the dial', () => {
    assert.equal(scopeCentre()(D, D + 1500, SPAN, 0), 1500);
    assert.equal(scopeCentre()(D, D - 1500, SPAN, 0), -1500);
    assert.equal(scopeCentre()(D, D, SPAN, 0), 0);
});

test('while the dial and the sweep disagree in tuning, the offset stays as it was', () => {
    const c = scopeCentre();
    c(D, D + 1500, SPAN, 0);
    assert.equal(c(D, D + 1600, SPAN, 1000), 1500);        // the sweep moved first
    assert.equal(c(D, D + 1600, SPAN, 1033), 1500);
    assert.equal(c(D + 100, D + 1600, SPAN, 1300), 1500);  // the dial caught up
    assert.equal(c(D + 100, D + 1600, SPAN, 9000), 1500);
});

test('a change of sideband is taken once it has held still', () => {
    const c = scopeCentre();
    c(D, D + 1500, SPAN, 0);
    assert.equal(c(D, D - 1500, SPAN, 1000), 1500);
    assert.equal(c(D, D - 1500, SPAN, 1000 + SETTLE_MS), -1500);
});

test('not taken while the page is tuning, nor with the dial off the sweep', () => {
    const c = scopeCentre();
    c(D, D + 1500, SPAN, 0);
    assert.equal(c(D, D + 3000, SPAN, 1000, true), 1500);
    assert.equal(c(D, D + 3000, SPAN, 5000, true), 1500);
    assert.equal(c(D, D + 90_000, SPAN, 6000), 1500);
    assert.equal(c(D, D + 90_000, SPAN, 9000), 1500);
});
