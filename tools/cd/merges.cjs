'use strict';
const { execFileSync } = require('node:child_process');
const fs = require('node:fs');
const { join } = require('node:path');
const repo = 'Refraktometr1/Runner';
const remote = 'https://github.com/' + repo + '.git';
const sha = /^[0-9a-f]{40}$/;

async function listMerges(request = fetch) {
  const pulls = [];
  const url = new URL('https://api.github.com/repos/' + repo + '/pulls');
  url.search = new URLSearchParams({ state:'closed', base:'main', head:'Refraktometr1:dev',
    sort:'updated', direction:'desc', per_page:100 });
  for (let page = 1; ; page++) {
    url.searchParams.set('page', page);
    const response = await request(url, {
      headers: { 'User-Agent':'Runner-Mobile-Builds', Accept:'application/vnd.github+json' },
      redirect:'error', signal:AbortSignal.timeout(30000)
    });
    if (!response.ok) {
      const error = new Error('GitHub returned HTTP ' + response.status);
      const retry = response.headers.get('retry-after');
      const reset = response.headers.get('x-ratelimit-remaining') === '0'
        ? Number(response.headers.get('x-ratelimit-reset')) * 1000 : 0;
      const after = Number.isFinite(+retry) ? Date.now() + Number(retry) * 1000 : Date.parse(retry);
      error.retryAt = Math.max(reset || 0, after || 0);
      throw error;
    }
    const batch = await response.json();
    if (!Array.isArray(batch)) throw Error('Unexpected GitHub response');
    pulls.push(...batch.filter(isRelease));
    if (batch.length < 100) return pulls;
  }
}

function isRelease(pr) {
  return pr.state === 'closed' && Number.isSafeInteger(pr.number) && pr.number > 0 &&
    pr.head?.repo?.full_name === repo && pr.base?.repo?.full_name === repo &&
    pr.head.ref === 'dev' && pr.base.ref === 'main' &&
    Number.isFinite(Date.parse(pr.merged_at)) && sha.test(pr.merge_commit_sha);
}

// The first-parent chain is newest first. An edited PR's update time and
// number cannot tell us when its result actually reached main.
function selectMerge(pulls, history, baseline) {
  const boundary = history.indexOf(baseline);
  if (boundary < 0) throw Error('Recorded commit is no longer on main. Check branch history.');
  const candidates = new Map(pulls.filter(isRelease).map(pr => [pr.merge_commit_sha, pr.number]));
  const commit = history.slice(0,boundary).find(id => candidates.has(id));
  return commit ? { commit, pr:candidates.get(commit) } : null;
}

function git(cwd, ...args) {
  return execFileSync('git', ['-c','credential.helper=', '-c','core.longpaths=true', ...args], {
    cwd, encoding:'utf8', windowsHide:true, timeout:600000, maxBuffer:16 * 1024 * 1024,
    env:{ ...process.env, GIT_TERMINAL_PROMPT:'0' }
  }).trim();
}

function mainHistory(root) {
  const src = join(root,'source');
  if (!fs.existsSync(src)) {
    git(root,'clone','--no-checkout','--filter=blob:none','--no-tags','--single-branch','--branch','main',remote,src);
  } else {
    if (git(src,'remote','get-url','origin') !== remote) throw Error('Unexpected build clone origin');
    git(src,'fetch','--no-tags','origin','refs/heads/main:refs/remotes/origin/main');
  }
  return git(src,'rev-list','--first-parent','refs/remotes/origin/main').split(/\r?\n/);
}

function hasBuilders(root, commit) {
  if (!sha.test(commit)) throw Error('Invalid merge commit');
  const files = git(join(root,'source'),'ls-tree','-r','--name-only',commit,
    'Runner/Assets/Codebase/Editor','tools').split(/\r?\n/);
  return ['AndroidDevelopment','AndroidBuild','AndroidRelease','IosExport','MobileScenes'].every(
    name => files.includes('Runner/Assets/Codebase/Editor/' + name + '.cs')) &&
    files.includes('tools/stage-android.cjs') && files.includes('tools/check.cjs');
}

function checkout(root, commit) {
  if (!sha.test(commit)) throw Error('Invalid merge commit');
  const src = join(root,'source');
  git(src,'checkout','--detach',commit);
  if (git(src,'rev-parse','HEAD') !== commit || git(src,'status','--porcelain'))
    throw Error('Expected a clean build checkout');
  return src;
}

module.exports = { listMerges, selectMerge, mainHistory, hasBuilders, checkout };
