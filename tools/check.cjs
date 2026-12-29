'use strict';
const { spawnSync } = require('node:child_process');
const path = require('node:path');
const limits = { encoding: 'utf8', maxBuffer: 64 * 1024 * 1024, windowsHide: true };

function git(...args) {
  const result = spawnSync('git', args, limits);
  if (result.status !== 0) throw Error(result.stderr || 'Git failed');
  return result.stdout;
}

function check(commit) {
  // Always read the index or commit, including when a file is only partly staged.
  const files = commit ? git('ls-tree','-r','-z',commit) : git('ls-files','--stage','-z');
  const objects = new Map();
  for (const record of files.split('\0').filter(Boolean)) {
    const tab = record.indexOf('\t');
    const [mode, second, third] = record.slice(0,tab).split(' ');
    if (!commit && third !== '0') throw Error('Resolve merge conflicts before committing.');
    if (mode !== '160000') objects.set(record.slice(tab+1), commit ? third : second);
  }
  const diff = commit ? ['diff-tree','-r','--root','--no-commit-id',commit] : ['diff','--cached'];
  const stats = git(...diff,'--numstat','--no-renames','-z').split('\0').filter(Boolean);
  const changed = new Set();
  let lines = 0;
  for (const record of stats) {
    const [added, removed, ...name] = record.split('\t');
    const file = name.join('\t');
    changed.add(file);
    if (/\.(cs|cjs|js|ts|ps1|sh|py|cmd|shader|cginc)$/i.test(file) &&
        !file.startsWith('Runner/Assets/Plugins/') && added !== '-') {
      lines += Number(added) + Number(removed);
    }
  }
  if (lines > 400) throw Error(lines + ' changed code lines. Split the commit into steps of 400 or fewer.');
  if (lines > 200) console.warn('Large change. Aim for 200 code lines or fewer (' + lines + ').');

  const assets = 'Runner/Assets/';
  const blobs = [...objects].filter(([file]) => file.startsWith(assets) &&
    (file.endsWith('.meta') || (/\.cs$/i.test(file) && !file.startsWith(assets + 'Plugins/'))));
  const sources = {}, guids = new Map();
  // Batch Git reads to avoid starting a process for every Unity metadata file.
  const data = spawnSync('git',['cat-file','--batch'], {
    ...limits, encoding: null, input: blobs.map(([,id]) => id + '\n').join('')
  });
  if (data.status !== 0) throw Error('Unable to read staged Unity files.');
  let at = 0;
  for (const [file,id] of blobs) {
    const end = data.stdout.indexOf(10,at);
    const [sha,type,size] = data.stdout.toString('ascii',at,end).split(' ');
    if (sha !== id || type !== 'blob') throw Error('Missing Git object for ' + file);
    const text = data.stdout.toString('utf8',end+1,end+1+Number(size));
    at = end + 2 + Number(size);
    if (file.endsWith('.meta')) {
      const guid = /^guid:\s*([a-f0-9]{32})\s*$/im.exec(text)?.[1].toLowerCase();
      if (!guid) throw Error('Missing Unity GUID in ' + file);
      if (guids.has(guid)) throw Error('Duplicate GUID in ' + file + ' and ' + guids.get(guid));
      guids.set(guid,file);
    } else sources[file] = text;
  }
  for (const file of changed) {
    if (!file.startsWith(assets)) continue;
    const asset = file.endsWith('.meta') ? file.slice(0,-5) : file;
    if (objects.has(asset) && !objects.has(asset + '.meta'))
      throw Error('Include the matching .meta for ' + asset);
  }
  // Keep Git in the caller's repo, but resolve the SDK from the checker's global.json.
  const run = spawnSync('dotnet',['run','--project',path.join(__dirname,'Quality','Quality.csproj'),
    '--configuration','Release','--no-launch-profile'], {
    ...limits, cwd: __dirname, input: JSON.stringify(sources), stdio: ['pipe','inherit','inherit']
  });
  if (run.status !== 0) throw Error(run.error?.message || 'C# quality checks failed.');
  console.log('Checked ' + lines + ' changed code lines, ' + Object.keys(sources).length +
    ' C# files and ' + guids.size + ' Unity GUIDs.');
}

if (require.main === module) {
  try {
    const [, , mode, sha] = process.argv;
    if (mode === '--staged') check();
    else if (mode === '--commit' && /^[a-f0-9]{40,64}$/.test(sha)) check(sha);
    else throw Error('Use --staged or --commit <full SHA>.');
  } catch (e) { console.error(e.message); process.exitCode = 1; }
}
module.exports = { check };
