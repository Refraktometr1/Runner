'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const { join } = require('node:path');
const { tmpdir } = require('node:os');
const { execFileSync, spawnSync } = require('node:child_process');

test('check the staged snapshot, boundaries and limits on an isolated Git index', t => {
  const cwd = fs.mkdtempSync(join(tmpdir(), 'runner-quality-'));
  t.after(() => fs.rmSync(cwd, { recursive: true, force: true }));
  const env = Object.fromEntries(Object.entries(process.env).filter(([k]) => !k.startsWith('GIT_')));
  const opts = { cwd, env, encoding: 'utf8' };
  const git = (...args) => execFileSync('git', args, opts);
  const check = () => spawnSync(process.execPath, [join(__dirname,'check.cjs'), '--staged'], opts);
  const stage = (name,text) => {
    fs.writeFileSync(join(cwd,name), text);
    git('add','--',name);
  };
  git('init','-q');
  git('config','core.autocrlf','false');
  // A caller's SDK policy must not select the compiler for the repository's checker.
  fs.writeFileSync(join(cwd, 'global.json'), JSON.stringify({ sdk: { version: '99.0.100', rollForward: 'disable' } }));
  const dir = 'Runner/Assets/Codebase/Logic/';
  fs.mkdirSync(join(cwd,dir), { recursive:true });
  const file = dir + 'Car.cs';
  const meta = 'fileFormatVersion: 2\nguid: ' + 'a'.repeat(32) + '\n';
  stage(file, '\uFEFFclass Car { /* PlayerPrefs */ }\n');
  assert.match(check().stderr, /matching .meta/);
  stage(file + '.meta',meta);
  fs.writeFileSync(join(cwd,file), 'broken working copy');
  const ok = check();
  assert.equal(ok.status,0,ok.stderr);
  stage(dir + 'Copy.cs.meta',meta);
  assert.match(check().stderr,/Duplicate GUID/);
  git('rm','--quiet','--cached','--',dir + 'Copy.cs.meta');
  stage(file, 'class Car { void Save() { PlayerPrefs.Save(); } }\n');
  assert.match(check().stderr,/save service/);
  stage(file, 'class Car {\n' + Array.from({length:199},(_,i) => 'int v'+i+';\n').join('') + '}\n');
  assert.match(check().stderr,/201 .*limit 200/);
  stage(file, '// line\n'.repeat(401));
  assert.match(check().stderr,/401 changed code lines/);
});
