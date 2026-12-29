'use strict';
const { spawnSync } = require('node:child_process');
const path = require('node:path');
const fs = require('node:fs');

function stop(message) {
  throw Object.assign(Error(message), { manual: true });
}

function localCommits(cwd, state, save) {
  function git(...args) {
    const result = spawnSync('git', ['--literal-pathspecs', ...args], {
      cwd, windowsHide: true, encoding: 'utf8', timeout: 120000, maxBuffer: 8 * 1024 * 1024
    });
    if (result.status !== 0) {
      const detail = result.stderr || result.stdout || result.error?.message || 'Git failed.';
      throw Error(detail.trim().slice(0,1800));
    }
    return result.stdout;
  }
  const dirty = () => git('status','--porcelain=v1','-z','--no-renames','-uall')
    .split('\0').filter(Boolean).map(record => record.slice(3));
  const staged = () => git('diff','--cached','--name-only','--no-renames','-z').split('\0').filter(Boolean);
  const branch = () => git('branch','--show-current').trim();
  const head = () => git('rev-parse','HEAD').trim();
  const lower = name => name.toLowerCase();

  if (!state.git) {
    if (!branch().startsWith('codex/')) stop('Start from a codex/ branch.');
    if (staged().length) stop('Index already contains changes. Preserved for review.');
    state.git = { branch: branch(), head: head(), protected: dirty() };
    save(state);
  }
  const start = state.git;
  const protectedPaths = new Set(start.protected.map(lower));
  function guard() {
    if (!start.branch.startsWith('codex/') || branch() !== start.branch || head() !== start.head)
      stop('Branch or HEAD changed. Review before resuming on a codex/ branch.');
    if (staged().length) stop('Index already contains changes. Preserved for review.');
    if (git('config','--default','','--get','core.hooksPath').trim() !== '.githooks' ||
        !fs.existsSync(path.join(cwd, '.githooks', 'pre-commit')))
      stop('Runner pre-commit hook is not configured.');
  }
  guard();

  return result => {
    guard();
    const files = [...new Set(result.files)];
    const current = dirty();
    const extra = current.filter(f => !protectedPaths.has(lower(f)) && !files.includes(f));
    if (extra.length) throw Error('Review unlisted changes before committing: ' + extra.slice(0,3).join(', '));
    if (!files.length) {
      if (state.repair || result.commit) throw Error('A repair requires a checked commit and its exact paths.');
      return;
    }
    if (!/^(fix|feat|refactor|test|docs|chore)(\([a-z0-9-]+\))?: [^\r\n]{3,80}$/.test(result.commit))
      throw Error('Use one short Conventional Commit subject.');
    if (!result.checks?.trim()) throw Error('Run the relevant tests and report the result.');
    for (const file of files) {
      const valid = /^(Runner\/Assets\/(Codebase|Tests|Scenes|Resources|Materials|Models)\/|docs\/|README\.md$)/.test(file);
      if (!valid || path.posix.normalize(file) !== file || /[\\\x00-\x1f:]/.test(file) ||
          protectedPaths.has(lower(file)) || !current.includes(file))
        stop('Path is pre-existing, unchanged or outside the automatic commit scope: ' + file);
    }
    // Never stage the whole working tree. Undo only our own staging on failure.
    try {
      git('add','--',...files);
      const index = staged();
      if (!index.length || index.some(f => !files.includes(f))) stop('Unexpected staged changes.');
      git('commit','-m',result.commit);
    } catch (error) {
      if (head() === start.head && staged().every(f => files.includes(f)))
        git('restore','--staged','--',...files);
      throw error;
    }
    start.head = head();
    save(state);
    return start.head.slice(0,12);
  };
}

module.exports = { localCommits };
