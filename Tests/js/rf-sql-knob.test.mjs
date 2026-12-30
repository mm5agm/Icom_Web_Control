// The Radio page's RF·SQL ring: RF gain, then squelch (rf-sql-knob.js).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { rfSqlStep, rfSqlFraction, rfSqlPosition, rfSqlTo } from '../../wwwroot/js/ui/rf-sql-knob.js';

test('below full RF gain it turns the RF gain', () => {
    assert.deepEqual(rfSqlStep(100, 0, 1, true), { knob: 'rf', to: 105 });
    assert.deepEqual(rfSqlStep(100, 0, -1, true), { knob: 'rf', to: 95 });
    assert.equal(rfSqlStep(0, 0, -1, true), null);
});

test('it stops at full RF gain until rested, then raises the squelch', () => {
    assert.equal(rfSqlStep(255, 0, 1, false), null);
    assert.deepEqual(rfSqlStep(255, 0, 1, true), { knob: 'sql', to: 5 });
    assert.deepEqual(rfSqlStep(255, 5, 1, false), { knob: 'sql', to: 10 });
    assert.equal(rfSqlStep(255, 255, 1, true), null);
});

test('turning down opens the squelch first, stops, then lowers the RF gain', () => {
    assert.deepEqual(rfSqlStep(255, 5, -1, false), { knob: 'sql', to: 0 });
    assert.equal(rfSqlStep(255, 0, -1, false), null);
    assert.deepEqual(rfSqlStep(255, 0, -1, true), { knob: 'rf', to: 250 });
});

test('levels not read yet are never written', () => {
    assert.equal(rfSqlStep(null, 0, 1, true), null);
    assert.equal(rfSqlStep(255, null, 1, true), null);
    assert.deepEqual(rfSqlStep(100, null, 1, true), { knob: 'rf', to: 105 });
});

test('the ring points to the middle at full RF gain with the squelch open', () => {
    assert.equal(rfSqlFraction(null, 0), null);
    assert.equal(rfSqlFraction(0, 0), 0);
    assert.equal(rfSqlFraction(255, 0), 0.5);
    assert.equal(rfSqlFraction(255, 255), 1);
});

test('as one slider: RF gain left of the centre, squelch right', () => {
    assert.equal(rfSqlPosition(null, 0), null);
    assert.equal(rfSqlPosition(255, 0), 0);
    assert.equal(rfSqlPosition(100, 0), -155);
    assert.equal(rfSqlPosition(100, 40), 40);
    assert.equal(rfSqlPosition(100, null), -155);
});

test('the slider sends only what changes', () => {
    assert.deepEqual(rfSqlTo(-55, 255, 0), { rf: 200 });
    assert.deepEqual(rfSqlTo(20, 255, 0), { sql: 20 });
    assert.deepEqual(rfSqlTo(20, 200, 0), { rf: 255, sql: 20 });
    assert.deepEqual(rfSqlTo(30, 200, 20), { sql: 30 });
    assert.deepEqual(rfSqlTo(-5, 255, 20), { rf: 250, sql: 0 });
    assert.deepEqual(rfSqlTo(0, 255, 0), {});
    assert.deepEqual(rfSqlTo(30, 255, null), {});
});
