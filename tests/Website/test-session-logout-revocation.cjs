const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const cases = [
  ['Forum', 'sites/astatradon/src/forum/forum.js', 'tell'],
  ['Support', 'sites/astatradon/src/support/support.js', 'message']
];

(async () => {
for (const [name, relativePath, notifyName] of cases) {
  const source = fs.readFileSync(path.join(root, relativePath), 'utf8');
  const start = source.indexOf("$('#logout').onclick=");
  const end = source.indexOf('\n', start);
  assert.ok(start >= 0 && end > start, `${name} logout handler should be present`);
  const handler = source.slice(start, end);
  assert.match(handler, /fetch\('\/auth\/logout'/, `${name} should call server logout`);
  assert.match(handler, /cache:'no-store'/, `${name} logout should bypass response caches`);
  assert.match(handler, /revoked=response\.ok/, `${name} should report only confirmed server revocation`);
  assert.match(handler, /clearSession\(\)/, `${name} must always clear the local session`);
  assert.match(handler, /серверный отзыв сессии не подтверждён/, `${name} should disclose failed or unavailable revocation`);

  for (const outcome of ['success', 'rejected', 'offline']) {
    let request = null;
    let cleared = 0;
    let notice = null;
    const button = {};
    const thread = { hidden: false };
    const context = {
      access: 'access-token',
      refresh: 'refresh-token',
      fetch: async (url, options) => {
        request = { url, options };
        if (outcome === 'offline') throw new Error('offline');
        return { ok: outcome === 'success' };
      },
      clearSession() { context.access = ''; context.refresh = ''; cleared++; },
      tell(text, error) { notice = { text, error }; },
      message(text, error) { notice = { text, error }; },
      $(selector) { return selector === '#logout' ? button : thread; }
    };
    vm.runInNewContext(handler, context);
    await button.onclick();
    assert.equal(cleared, 1, `${name} must clear local tokens for ${outcome}`);
    assert.equal(context.access, '');
    assert.equal(context.refresh, '');
    assert.equal(request.url, '/auth/logout');
    assert.equal(request.options.method, 'POST');
    assert.equal(request.options.cache, 'no-store');
    assert.deepEqual(JSON.parse(request.options.body), { token: 'refresh-token' });
    assert.equal(notice.error, outcome !== 'success');
    assert.match(notice.text, outcome === 'success' ? /серверная сессия отозвана/ : /серверный отзыв сессии не подтверждён/);
    if (name === 'Support') assert.equal(thread.hidden, true, 'Support should also hide the open ticket thread after logout');
  }
}

console.log('PASS Forum and Support logout revoke sessions or clearly report local-only logout');
})().catch(error => { console.error(error); process.exitCode = 1; });
