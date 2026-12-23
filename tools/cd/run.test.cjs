'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const { join } = require('node:path');
const { tmpdir } = require('node:os');
const { execFileSync } = require('node:child_process');
const { openState, names } = require('./builds.cjs');
const { checkout } = require('./merges.cjs');
const { run } = require('./run.cjs');

test('waits for builders, checks out exact results and catches up after a build', async t => {
  // Do not let the parent pre-commit hook address its own index in this fixture.
  for (const key of Object.keys(process.env)) if (key.startsWith('GIT_')) delete process.env[key];
  const root = fs.mkdtempSync(join(tmpdir(),'runner loop '));
  t.after(() => fs.rmSync(root,{ recursive:true,force:true }));
  const git = (...args) => execFileSync('git',args,{ cwd:root,encoding:'utf8' }).trim();
  git('init','-q','-b','main','origin');
  const origin = join(root,'origin');
  const editor = join(origin,'Runner/Assets/Codebase/Editor');
  fs.mkdirSync(editor,{ recursive:true });
  fs.mkdirSync(join(origin,'tools'));
  const repo = { full_name:'Refraktometr1/Runner' };
  const commits = [], pulls = [], built = [];
  function commit(number) {
    fs.writeFileSync(join(origin,'version'),String(number));
    git('-C',origin,'add','.');
    git('-C',origin,'-c','user.name=Test','-c','user.email=test@example.com','commit','-qm','fixture');
    commits.unshift(git('-C',origin,'rev-parse','HEAD'));
    pulls.push({ number,head:{repo,ref:'dev'},base:{repo,ref:'main'},state:'closed',
      merged_at:'2026-12-22T20:00Z',merge_commit_sha:commits[0] });
  }
  commit(40);
  for (const name of ['AndroidDevelopment','AndroidBuild','AndroidRelease','IosExport','MobileScenes'])
    fs.writeFileSync(join(editor,name + '.cs'),'');
  for (const name of ['stage-android','check']) fs.writeFileSync(join(origin,'tools',name + '.cjs'),'');
  commit(41);
  commit(42);
  commit(43);
  commit(44);
  git('clone','-q','--no-checkout',origin,'source');

  let count = 1, requests = 0;
  const services = {
    mainHistory:()=>commits.slice(-count),
    listMerges:()=>{ requests++; return pulls.slice(0,count); },
    build(home,job) {
      const source = checkout(home,job.commit);
      assert.equal(fs.readFileSync(join(source,'version'),'utf8'),String(job.pr));
      built.push(job.pr);
      count = 4;
      const ready = join(job.work,'ready');
      fs.mkdirSync(ready,{ recursive:true });
      for (const name of names) fs.writeFileSync(join(ready,name),'ok');
    }
  };
  const call = cmd => run(root,join(root,'files'),cmd,9,services);
  await call('setup');
  assert.match(await call('check'),/Waiting/);
  assert.equal(requests,0);
  count = 2;
  await call('setup');
  assert.equal(await call('check'),'Up to date');
  assert.equal(await call('check'),'Up to date');
  assert.deepEqual(built,[41,43]);
  assert.equal(requests,2);
  assert.equal(openState(root).lastCode,11);
  assert.equal(fs.readdirSync(join(root,'files')).length,2);
});
