'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const { join } = require('node:path');
const { tmpdir } = require('node:os');
const { spawnSync } = require('node:child_process');

test('the scheduled launcher builds and runs the worker without a Windows console', t => {
  const root = fs.mkdtempSync(join(tmpdir(),'runner launcher '));
  t.after(() => fs.rmSync(root,{ recursive:true,force:true }));
  const bin = join(root,'bin');
  const publish = spawnSync('dotnet',[
    'publish',join(__dirname,'Launcher','RunnerMobile.csproj'),'-c','Release',
    '--artifacts-path',join(root,'compiler'),'-o',bin,'--nologo'
  ],{ encoding:'utf8',windowsHide:true });
  assert.equal(publish.status,0,publish.stdout + publish.stderr);
  if (process.platform !== 'win32') return;

  const exe = join(bin,'RunnerMobile.exe');
  const image = fs.readFileSync(exe);
  // The Windows PE subsystem field must be IMAGE_SUBSYSTEM_WINDOWS_GUI (2).
  const optionalHeader = image.readUInt32LE(0x3c) + 24;
  assert.equal(image.readUInt16LE(optionalHeader + 68),2);
  fs.writeFileSync(join(bin,'invoke.ps1'), [
    "$ErrorActionPreference = 'Stop'",
    "Add-Type -Name Native -Namespace RunnerTest -MemberDefinition '" +
      '[System.Runtime.InteropServices.DllImport("kernel32.dll")] ' +
      "public static extern System.IntPtr GetConsoleWindow();'",
    'if ([RunnerTest.Native]::GetConsoleWindow() -ne [IntPtr]::Zero) { exit 99 }',
    'exit 37'
  ].join('\r\n'));
  const result = spawnSync(exe,[],{ cwd:root,windowsHide:true,timeout:30000 });
  assert.equal(result.status,37,'Expected a console-free worker and its exact exit code');
});
