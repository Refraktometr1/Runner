'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const { join } = require('node:path');
const { tmpdir } = require('node:os');
const { tick, initialize, save, openState, names } = require('./builds.cjs');

function fixture(t) {
  const root = fs.mkdtempSync(join(tmpdir(),'runner state '));
  t.after(() => fs.rmSync(root,{ recursive:true,force:true }));
  const destination = join(root,'builds');
  const repo = { full_name:'Refraktometr1/Runner' };
  const history = ['a'.repeat(40)], pulls = [];
  initialize(root,history[0],40);
  function merge(number) {
    history.unshift(number.toString(16).padEnd(40,'0'));
    pulls.push({ number, head:{ repo,ref:'dev' }, base:{ repo,ref:'main' },
      state:'closed', merged_at:'2026-12-22T12:00Z', merge_commit_sha:history[0] });
  }
  function build(job) {
    const dir = join(job.work,'ready');
    fs.mkdirSync(dir,{ recursive:true });
    for (const name of names) fs.writeFileSync(join(dir,name),job.commit);
  }
  const run = overrides => tick({ root,destination,poll:()=>({ history,pulls }),build,...overrides });
  return { root, destination, run, merge, build };
}

test('newer pending work wins and removing an output never triggers a rebuild', async t => {
  const { root, merge, run } = fixture(t);
  assert.equal(await run(),null);
  merge(42);
  merge(43);
  const job = await run();
  assert.equal(job.pr,43);
  assert.equal(job.code,41);
  fs.rmSync(job.folder,{ recursive:true });
  initialize(root,'ignored',0);
  assert.equal(await run(),null);
  merge(44);
  assert.equal((await run()).code,42);
});

test('failures require manual retry with the same code, or a newer merge', async t => {
  const { run, merge, build, root } = fixture(t);
  merge(43);
  const fail = { build:job => { build(job); fs.truncateSync(join(job.work,'ready',names[1])); } };
  await assert.rejects(run(fail),/invalid/);
  assert.equal(await run(),null);
  assert.equal((await run({ retry:true })).code,41);
  merge(44);
  await assert.rejects(run(fail));
  merge(45);
  assert.equal((await run()).code,43);
  assert.equal(openState(root).job.pr,45);
});

test('a full disk preserves every previous build, including more than five', async t => {
  const { run, merge, destination } = fixture(t);
  for (let i=22;i<=28;i++) { merge(i); await run(); }
  const before = fs.readdirSync(destination);
  assert.equal(before.length,7);
  merge(29);
  await assert.rejects(run({ build:()=>{ throw Error('ENOSPC'); } }),/ENOSPC/);
  assert.deepEqual(fs.readdirSync(destination),before);
});

test('resume an interrupted job after checking for newer work', async t => {
  const { run, merge, root } = fixture(t);
  merge(44);
  await assert.rejects(run({ build:()=>{ throw Error('interrupted'); } }));
  const state = openState(root);
  state.job.phase = 'running';
  save(join(root,'state.json'),state);
  await assert.rejects(run({ poll:()=>{ throw Error('offline'); } }));
  assert.equal(openState(root).job.phase,'running');
  const job = await run();
  assert.notEqual(job.work,state.job.work);
  assert.equal(job.code,state.job.code);
});

test('a restart before or after moving files finishes publication exactly once', async t => {
  const { run, merge, root } = fixture(t);
  merge(44);
  const job = await run();
  const state = openState(root);
  state.job.phase = 'publishing';
  for (const before of [true,false]) {
    if (before) fs.renameSync(job.folder,join(job.work,'ready'));
    save(join(root,'state.json'),state);
    assert.equal((await run()).phase,'complete');
    assert.equal(await run(),null);
    assert.equal(fs.readdirSync(job.folder).length,3);
  }
});

test('a newer merge without builders blocks retrying an earlier failed merge', async t => {
  const { run, merge, root } = fixture(t);
  merge(42);
  await assert.rejects(run({ build:()=>{ throw Error('Unity'); } }));
  merge(43);
  assert.equal(await run({ retry:true,ready:()=>false }),null);
  assert.equal(openState(root).lastCode,41);
  assert.equal((await run()).pr,43);
});

test('an API backoff survives restart and preserves the merge and counter', async t => {
  const { run, merge, root } = fixture(t);
  merge(42);
  const job = await run();
  const retryAt = Date.now() + 60000;
  const poll = () => { throw Object.assign(Error('HTTP 429'), { retryAt }); };
  await assert.rejects(run({ poll }), /HTTP 429/);
  assert.equal(openState(root).retryAt,retryAt);
  merge(43);
  assert.equal(await run({ poll:()=>assert.fail('polled too soon') }),null);
  assert.deepEqual(openState(root).job,job);
  assert.equal(openState(root).lastCode,job.code);
});
