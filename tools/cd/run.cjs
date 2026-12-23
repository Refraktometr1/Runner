'use strict';
const fs = require('node:fs');
const { join, resolve } = require('node:path');
const { spawnSync } = require('node:child_process');
const { initialize, openState, save, tick } = require('./builds.cjs');
const { listMerges, mainHistory, hasBuilders, checkout } = require('./merges.cjs');

const id = 'com.refraktometrstudios.miloandpip';

function stage(log, cwd, command, args, label) {
  fs.writeSync(log, new Date().toISOString() + ' ' + label + '\n');
  const result = spawnSync(command, args, { cwd, windowsHide:true, stdio:['ignore',log,log] });
  if (result.error || result.status !== 0)
    throw Error(label + ' failed. See the local build log.');
}

function build(root, job) {
  const dir = join(root,'logs');
  fs.mkdirSync(dir,{recursive:true});
  const log = fs.openSync(join(dir,job.code + '.log'),'a');
  let stepName = 'checkout';
  const write = phase => save(join(dir,job.code + '.json'),{ ...job,applicationId:id,phase,step:stepName });
  try {
    write('checking');
    const src = checkout(root, job.commit);
    stepName = 'quality';
    write('checking');
    stage(log,src,process.execPath,['tools/check.cjs','--commit',job.commit],'Check merged code');
    const args = ['-Work',job.work,'-VersionCode',String(job.code),'-ApplicationId',id];
    for (const step of ['export','package']) {
      stepName = step;
      write(step);
      const extra = step === 'export' ? ['-Source',src] : [];
      stage(log,root,'pwsh.exe',['-NoProfile','-NonInteractive','-File',
        join(__dirname,step + '.ps1'),...args,...extra],step);
    }
    write('validated');
  } catch (error) {
    write('failed');
    fs.writeSync(log, error.message.split(/\r?\n/)[0] + '\n');
    throw error;
  } finally { fs.closeSync(log); }
}

async function run(root, destination, command, floor, services = {}) {
  const historyOfMain = services.mainHistory ?? mainHistory;
  if (command === 'setup') {
    const history = historyOfMain(root);
    const state = initialize(root,history[0],Number(floor));
    return 'Tracking merges after ' + state.baseline;
  }
  if (!['check','retry'].includes(command)) throw Error('Expected setup, check or retry');
  let waiting = false;
  async function poll() {
    const history = historyOfMain(root);
    const { baseline,job } = openState(root);
    if (history[0] === (job?.commit ?? baseline)) return { history,pulls:[] };
    const pulls = await (services.listMerges ?? listMerges)();
    return { history, pulls };
  }
  function ready(commit) {
    waiting = !hasBuilders(root,commit);
    return !waiting;
  }
  let retry = command === 'retry';
  for (;;) {
    const completed = await tick({ root,destination,poll,ready,retry,
      build:job => (services.build ?? build)(root,job) });
    if (!completed) {
      const {job,retryAt} = openState(root);
      if (retryAt > Date.now()) return 'GitHub retry after ' + new Date(retryAt).toISOString();
      if (waiting) return 'Waiting for the mobile builders on main';
      if (job?.phase === 'failed') return 'Manual retry available for PR #' + job.pr;
      return 'Up to date';
    }
    fs.mkdirSync(join(root,'logs'),{ recursive:true });
    save(join(root,'logs',completed.code + '.json'),{ ...completed,applicationId:id });
    console.log('Saved', completed.folder);
    retry = false;
  }
}

if (require.main === module) {
  const [command,home,target,floor] = process.argv.slice(2);
  const root = resolve(home);
  function status(message) {
    save(join(root,'status.json'),{ time:new Date().toISOString(),message });
    console.log(message);
  }
  run(root,resolve(target),command,floor).then(status).catch(error=>{
    process.exitCode = 1;
    status(error.message.split(/\r?\n/)[0]);
  });
}

module.exports = { run };
