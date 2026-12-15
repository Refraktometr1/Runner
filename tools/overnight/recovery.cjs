'use strict';
const fs = require('node:fs');
const path = require('node:path');
const { spawnSync } = require('node:child_process');

function notifyTelegram() {
  const exe = path.join(process.env.SystemRoot, 'System32', 'WindowsPowerShell', 'v1.0', 'powershell.exe');
  const result = spawnSync(exe, ['-NoProfile', '-NonInteractive', '-File',
    path.join(__dirname, 'telegram.ps1'), '-Mode', 'Notify'],
  { windowsHide: true, timeout: 20000, stdio: 'ignore' });
  if (result.status === 2) return 'Telegram is not configured. Run Setup alerts.cmd.';
  return result.status === 0 ? 'Telegram alert sent.' : 'Telegram delivery failed. See Repairs.md.';
}

function cell(text) {
  return String(text || '').replace(/\s+/g, ' ').replace(/\|/g, '/').trim().slice(0, 120);
}

function note(directory, status, why, change, check) {
  const file = path.join(directory, 'Repairs.md');
  if (!fs.existsSync(file)) {
    fs.writeFileSync(file, '| UTC | Status | Why | Change | Check |\n|---|---|---|---|---|\n');
  }
  const row = [new Date().toISOString().slice(0,16), status, why, change, check];
  fs.appendFileSync(file, '| ' + row.map(cell).join(' | ') + ' |\n');
}

// A rejection and its follow-up turns are one incident, including across restarts.
function recovery({ directory, state, save, log, commit, notify = notifyTelegram }) {
  function unresolved(why, change, check) {
    if (!state.alertAttempted) {
      note(directory, 'Blocked', why, change, check);
      // Persist before sending. An interrupted request must not spam the recipient.
      state.alertAttempted = true;
      save(state);
      try { log(notify()); } catch { log('Telegram delivery failed. See Repairs.md.'); }
    }
    return { status: 'blocked', summary: cell(why) + ' See Repairs.md.' };
  }

  function review(result) {
    const { status, cause, change, checks } = result;
    if (status === 'blocked') {
      if (!state.repair && !cause) return result; // An ordinary decision is not an error.
      return unresolved(cause || state.repair.failure, change || 'No safe fix', checks || result.summary);
    }
    if (state.repair && (!cell(cause) || !cell(change) || !cell(checks))) {
      return rejected('Provide the cause, change and rerun result for this repair.', result);
    }
    let hash;
    try {
      hash = commit(result);
    } catch (error) {
      if (error.manual) return unresolved(error.message, 'Work preserved for review', 'Commit stopped');
      return rejected(error.message, result);
    }
    if (state.repair || cause) note(directory, 'Fixed', cause, change, checks);
    delete state.repair;
    delete state.alertAttempted;
    if (hash) {
      state.lastCommit = hash;
      log('Committed ' + hash + ' ' + result.commit);
    }
    save(state);
    return result;
  }

  function rejected(message, result) {
    const attempt = state.repair?.attempt || 0;
    log('Check failed. ' + cell(message));
    if (attempt >= 2) {
      return unresolved(result.cause || message, result.change || 'Two attempts failed', message);
    }
    state.repair = { attempt: attempt + 1, failure: message.slice(0, 1800) };
    save(state);
    log('Repair attempt ' + state.repair.attempt + ' of 2.');
    return null;
  }
  return { review, unresolved };
}
module.exports = { recovery, note, notifyTelegram };
