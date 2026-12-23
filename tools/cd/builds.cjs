'use strict';
const fs = require('node:fs');
const { join, dirname } = require('node:path');
const { randomUUID } = require('node:crypto');
const { selectMerge } = require('./merges.cjs');
const names = ['Runner-dev.apk','Runner-unsigned.aab','Runner-iOS.zip'];

function save(path, value) {
  const temp = path + '.' + randomUUID();
  fs.writeFileSync(temp, JSON.stringify(value,null,2), { flag:'wx', flush:true });
  fs.renameSync(temp, path);
}

function openState(root) {
  return JSON.parse(fs.readFileSync(join(root,'state.json'),'utf8'));
}

function version(code) {
  if (!Number.isSafeInteger(code) || code < 0 || code > 2100000000)
    throw Error('Invalid or exhausted Android version code');
  return code;
}

function initialize(root, baseline, floor) {
  const path = join(root,'state.json');
  const state = fs.existsSync(path) ? openState(root) : { baseline, lastCode:0 };
  state.lastCode = Math.max(version(state.lastCode), version(floor));
  save(path, state);
  return state;
}

function outputs(folder) {
  if (fs.lstatSync(folder).isSymbolicLink() || fs.readdirSync(folder).length !== names.length)
    throw Error('Unexpected build folder');
  return names.map(name => {
    const info = fs.lstatSync(join(folder,name));
    if (!info.isFile() || !info.size) throw Error('Missing or invalid ' + name);
    return info.size;
  });
}

function finish(root, state) {
  const job = state.job;
  const ready = join(job.work,'ready');
  const final = job.folder;
  // The durable publishing record precedes the rename. A power loss on
  // either side of the move must not consume another Android version.
  if (fs.existsSync(ready)) {
    if (fs.existsSync(final)) throw Error('Refusing to overwrite ' + final);
    fs.mkdirSync(dirname(final),{ recursive:true });
    fs.renameSync(ready,final);
  }
  if (String(outputs(final)) !== String(job.sizes)) throw Error('Unexpected saved files');
  job.phase = 'complete';
  save(join(root,'state.json'),state);
  return job;
}

async function tick({ root, destination, poll, build, retry = false, ready = () => true }) {
  const file = join(root,'state.json');
  const state = openState(root);
  const last = state.job;
  if (last?.phase === 'publishing') return finish(root,state);
  if (state.retryAt > Date.now()) return null;
  let next;
  try {
    const { pulls, history } = await poll();
    next = selectMerge(pulls,history,last?.commit ?? state.baseline);
    const resuming = last?.phase === 'running' || (retry && last?.phase === 'failed');
    if (!ready(next?.commit ?? (resuming ? last.commit : history[0]))) return null;
    if (!next && !resuming) return null;
  } catch (error) {
    if (error.retryAt) save(file,{ ...state,retryAt:error.retryAt });
    throw error;
  }
  const { pr, commit } = next || last;
  const code = next ? version(state.lastCode + 1) : last.code;
  const folder = join(destination,'PR-' + pr + '-' + commit.slice(0,12));
  const work = join(root,'work',randomUUID().slice(0,12));
  const job = { pr, commit, code, folder, work, phase:'running' };
  state.job = job;
  state.lastCode = Math.max(code,state.lastCode);
  save(file,state);
  try {
    if (fs.existsSync(folder)) throw Error('Build folder already exists: ' + folder);
    await build(job);
    job.sizes = outputs(join(work,'ready'));
  } catch (error) {
    job.phase = 'failed';
    save(file,state);
    throw error;
  }
  job.phase = 'publishing';
  save(file,state);
  return finish(root,state);
}

module.exports = { initialize, openState, save, tick, names };
