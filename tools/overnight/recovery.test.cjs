'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { mkdtempSync, readFileSync, existsSync, rmSync } = require('node:fs');
const { tmpdir } = require('node:os');
const { join } = require('node:path');
const { recovery } = require('./recovery.cjs');

const initial = { status: 'continue', summary: 'Ready to check' };
const fixed = { ...initial, cause: 'Mixed UI with logic', change: 'Separated view', checks: 'HUD passed' };
function fixture(t, failures, onNotify) {
  const directory = mkdtempSync(join(tmpdir(), 'runner-repair-'));
  t.after(() => rmSync(directory, { recursive: true, force: true }));
  const calls = [];
  let saved = {};
  const opts = {
    directory, save: s => { saved = structuredClone(s); }, log: () => {},
    commit: () => { if (failures-- > 0) throw Error('HUD failed'); return 'abc123'; },
    notify: (...args) => { calls.push(args); onNotify?.(); return 'sent'; }
  };
  const load = () => recovery({ ...opts, state: structuredClone(saved) });
  const file = join(directory, 'Repairs.md');
  return { calls, load, read: () => existsSync(file) ? readFileSync(file, 'utf8') : '' };
}

test('first failure is repaired locally, including after a restart', t => {
  const f = fixture(t, 1);
  assert.equal(f.load().review(initial), null);
  assert.equal(f.calls.length, 0);
  assert.equal(f.load().review(fixed).status, 'continue');
  assert.match(f.read(), /Fixed \| Mixed UI with logic \| Separated view \| HUD passed/);
  assert.equal(f.calls.length, 0);
});

test('only one fixed-text alert after two unsuccessful repair attempts', t => {
  const f = fixture(t, 10);
  assert.equal(f.load().review(initial), null);
  assert.equal(f.load().review(fixed), null);
  assert.equal(f.calls.length, 0);
  assert.equal(f.load().review(fixed).status, 'blocked');
  assert.equal(f.load().review(fixed).status, 'blocked');
  assert.deepEqual(f.calls, [[]]);
  assert.equal(f.read().trim().split('\n').length, 3);
});

test('ordinary decisions and successful steps are silent', t => {
  const f = fixture(t, 0);
  f.load().review({ status: 'blocked', summary: 'Which color?' });
  f.load().review(initial);
  assert.equal(f.calls.length, 0);
  assert.equal(f.read(), '');
});

test('an unfixable error survives failed alert delivery and stays local', t => {
  const f = fixture(t, 0, () => { throw Error('No connection'); });
  const out = f.load().review({ ...fixed, status: 'blocked', cause: 'A | B\nC' });
  assert.equal(out.status, 'blocked');
  assert.match(f.read(), /Blocked \| A \/ B C/);
  assert.equal(f.calls.length, 1);
});
