'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { spawnSync } = require('node:child_process');
const fs = require('node:fs');
const { join } = require('node:path');
const { tmpdir } = require('node:os');

function run(script, cwd = __dirname) {
  return spawnSync('pwsh', ['-NoProfile', '-NonInteractive', '-Command',
    "$ErrorActionPreference='Stop'; " + script], {
    encoding: 'utf8', cwd, env: { ...process.env, CD_TEST_TOOLS: __dirname }
  });
}

test('PowerShell build scripts parse, including the manual signer', () => {
  const result = run([
    '$files = Get-ChildItem -Path ./*.ps1, ../build-play.ps1',
    'foreach ($f in $files) { $null = [scriptblock]::Create([IO.File]::ReadAllText($f.FullName)) }'
  ].join('; '));
  assert.equal(result.status, 0, result.stderr);
});

test('the launcher refuses an overlapping manual retry', t => {
  const cwd = fs.mkdtempSync(join(tmpdir(),'runner worker '));
  t.after(() => fs.rmSync(cwd,{ recursive:true,force:true }));
  fs.mkdirSync(join(cwd,'bin'));
  fs.copyFileSync(join(__dirname,'invoke.ps1'),join(cwd,'bin','invoke.ps1'));
  fs.writeFileSync(join(cwd,'state.json'),'{}');
  const result = run([
    '$lock = [IO.File]::Open("$pwd/worker.lock", "OpenOrCreate", "ReadWrite", "None")',
    'try { & ./bin/invoke.ps1 retry; throw "Second worker started" }',
    'catch [IO.IOException] { "Busy" } finally { $lock.Dispose() }'
  ].join('\n'),cwd);
  assert.equal(result.status,0,result.stderr);
  assert.match(result.stdout,/Busy/);
});

test('Xcode check requires both native targets and the exported payload', t => {
  const cwd = fs.mkdtempSync(join(tmpdir(), 'runner zip '));
  t.after(() => fs.rmSync(cwd, { recursive:true, force:true }));
  for (const name of ['Classes', 'Data', 'Libraries', 'Il2CppOutputProject', 'Unity-iPhone.xcodeproj']) {
    fs.mkdirSync(join(cwd, 'src', name), { recursive:true });
    fs.writeFileSync(join(cwd, 'src', name, 'project.pbxproj'), 'PBXNativeTarget');
  }
  const archive = name => run('. "$env:CD_TEST_TOOLS/xcode.ps1"; ' +
    'Export-XcodeArchive "$pwd/src" "$pwd/' + name + '.zip" "$pwd/' + name + '"', cwd);
  const valid = archive('ok');
  assert.equal(valid.status, 0, valid.stderr);
  assert.ok(fs.existsSync(join(cwd, 'ok', 'Data', 'project.pbxproj')));
  fs.truncateSync(join(cwd, 'src', 'Data', 'project.pbxproj'));
  const invalid = archive('incomplete');
  assert.notEqual(invalid.status, 0);
  assert.match(invalid.stderr, /Incomplete Xcode export/);
});

test('previously signed bundles are rejected before launching signing tools', t => {
  const cwd = fs.mkdtempSync(join(tmpdir(), 'runner aab '));
  t.after(() => fs.rmSync(cwd, { recursive:true, force:true }));
  fs.mkdirSync(join(cwd,'Tools'));
  fs.writeFileSync(join(cwd,'Tools','bundletool-all-test.jar'), '');
  fs.mkdirSync(join(cwd,'signed','META-INF'), { recursive:true });
  fs.writeFileSync(join(cwd,'signed','META-INF','CERT.RSA'), 'test');
  const result = run('. "$env:CD_TEST_TOOLS/bundle.ps1"; ' +
    '[IO.Compression.ZipFile]::CreateFromDirectory("$pwd/signed","$pwd/app.aab"); ' +
    'Test-PlayBundle "$pwd/app.aab" "$pwd" bad 1', cwd);
  assert.notEqual(result.status, 0);
  assert.match(result.stderr, /Expected an unsigned bundle/);
});
