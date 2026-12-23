'use strict';
const { test } = require('node:test');
const assert = require('node:assert/strict');
const { selectMerge, listMerges } = require('./merges.cjs');
const repo = { full_name:'Refraktometr1/Runner' };
const history = ['f','e','d','c','b','a'].map(letter => letter.repeat(40));
const baseline = history[4];

function pull(index, number = 42) {
  return { state:'closed', number, head:{repo,ref:'dev'}, base:{repo,ref:'main'},
    merged_at:'2026-12-22T19:33:00Z', merge_commit_sha:history[index] };
}

test('selects the exact merged result even after a direct push', () => {
  const result = selectMerge([pull(1,7), pull(2,81)], history, baseline);
  assert.deepEqual(result, { commit:history[1], pr:7 });
  assert.equal(selectMerge([pull(1,7), pull(2,81)], history, result.commit), null);
});

test('skips forks, other branches, old merges, direct pushes and closed or open PRs', () => {
  const pr = pull(1);
  const skip = [pull(4), pull(5), {...pr, state:'open'}, {...pr, merged_at:null},
    {...pr, head:{repo,ref:'Dev'}}, {...pr, base:{repo,ref:'dev'}},
    {...pr, head:{repo:{full_name:'someone/Runner'},ref:'dev'}}, {...pr, head:null},
    {...pr, merge_commit_sha:'a'.repeat(39)+'0'}, {...pr, merge_commit_sha:'--help'}];
  assert.equal(selectMerge(skip,history,baseline),null);
  assert.throws(() => selectMerge([pr],history,'missing'), /no longer on main/);
});

test('uses GitHub’s resulting SHA, never the PR head, for merge, squash or rebase', () => {
  const head = {...pull(1).head,sha:'1'.repeat(40)};
  for (const [pr,chain] of [
    [pull(3), [history[3],baseline]],
    [pull(2), [history[2],baseline]],
    [pull(1), [history[1],history[2],history[3],baseline]]
  ]) {
    assert.equal(selectMerge([{...pr,head}],chain,baseline).commit,pr.merge_commit_sha);
  }
});

test('lists all pages, even if the first contains no eligible merge', async () => {
  const seen = [];
  const pulls = await listMerges(async url => {
    seen.push(url.searchParams.get('page'));
    assert.equal(url.searchParams.get('base'),'main');
    assert.equal(url.searchParams.get('head'),'Refraktometr1:dev');
    return Response.json(seen.length === 1 ? Array(100).fill({...pull(0),merged_at:null}) : [pull(2)]);
  });
  assert.deepEqual(seen,['1','2']);
  assert.deepEqual(pulls,[pull(2)]);
});

test('a rate limit or incomplete response cannot appear to be an empty queue', async () => {
  const now = Date.now();
  await assert.rejects(listMerges(async () => new Response(null,
    { status:429,headers:{'retry-after':'600'} })), ex => ex.retryAt >= now + 600000);
  await assert.rejects(listMerges(async () => Response.json({})),/Unexpected/);
});
