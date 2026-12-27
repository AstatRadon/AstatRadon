const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../..');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const apiSource = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js'), 'utf8');
assert.equal(apiSource, source, 'API-served Workspace source must match the canonical Website source');
const start = source.indexOf('function runRegexSafely(');
const end = source.indexOf('async function', start);
assert.ok(start >= 0 && end > start, 'Regex worker helper should be present');
const helper = source.slice(start, end);

async function runWithWorker(WorkerImpl) {
  const revoked = [];
  const terminated = { count: 0 };
  class TrackedWorker extends WorkerImpl {
    terminate() { terminated.count++; super.terminate?.(); }
  }
  const context = vm.createContext({
    Blob,
    Error,
    Worker: TrackedWorker,
    URL: {
      createObjectURL: () => 'blob:regex-test',
      revokeObjectURL: (url) => revoked.push(url)
    },
    setTimeout,
    clearTimeout
  });
  vm.runInContext(helper, context);
  return { result: await context.runRegexSafely('(cat)', 'cat scatter'), revoked, terminated };
}

(async () => {
  class SuccessfulWorker {
    postMessage() { this.onmessage({ data: { rows: [{ match: 'cat' }] } }); }
    terminate() {}
  }
  const success = await runWithWorker(SuccessfulWorker);
  assert.equal(success.result[0].match, 'cat');
  assert.deepEqual(success.revoked, ['blob:regex-test'], 'Successful execution should revoke its Blob URL');
  assert.equal(success.terminated.count, 1, 'Successful execution should terminate its worker');

  class BlockedWorker { constructor() { throw new Error('Blocked by policy'); } }
  const blockedContext = (() => {
    const revoked = [];
    const context = vm.createContext({
      Blob,
      Error,
      Worker: BlockedWorker,
      URL: { createObjectURL: () => 'blob:blocked-test', revokeObjectURL: (url) => revoked.push(url) },
      setTimeout,
      clearTimeout
    });
    vm.runInContext(helper, context);
    return { context, revoked };
  })();
  await assert.rejects(blockedContext.context.runRegexSafely('cat', 'cat'), /Не удалось запустить Regex Worker/);
  assert.deepEqual(blockedContext.revoked, ['blob:blocked-test'], 'Blocked worker startup should still revoke its Blob URL');

  console.log('PASS Regex worker success and blocked-start cleanup revoke Blob URLs and terminate workers');
})().catch((error) => { console.error(error); process.exitCode = 1; });
