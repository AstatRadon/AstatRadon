const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/forum.js'), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/index.html'), 'utf8');
function functionSource(name, nextName) {
  const start = source.indexOf(`async function ${name}(`);
  const end = source.indexOf(`\n${nextName}(`, start);
  if (start < 0 || end < 0) throw new Error(`Could not isolate Forum ${name}.`);
  return source.slice(start, end);
}

assert.match(html, /forum\.js\?v=20261214-profile-preview-localization-r1/,
  'Forum should use a fresh cache key after the session refresh fix');
assert.equal((source.match(/fetch\(['"]\/auth\/refresh/g) || []).length, 1,
  'only the shared refresh helper may call the refresh endpoint');

function response(status, body = {}) {
  return { status, ok: status >= 200 && status < 300, json: async () => body };
}

let refreshCalls = 0;
let protectedCalls = 0;
const saved = new Map([['astat-access', 'old-access'], ['astat-refresh', 'old-refresh']]);
const context = {
  fetch: async (url, options = {}) => {
    if (url === '/auth/refresh') {
      refreshCalls++;
      assert.deepEqual(JSON.parse(options.body), { token: 'old-refresh' });
      await new Promise(resolve => setTimeout(resolve, 10));
      return response(200, { accessToken: 'new-access', refreshToken: 'new-refresh' });
    }
    protectedCalls++;
    return options.headers.Authorization === 'Bearer new-access'
      ? response(200, { ok: true })
      : response(401);
  },
  sessionStorage: {
    getItem: key => saved.get(key) || null,
    setItem: (key, value) => saved.set(key, value),
    removeItem: key => saved.delete(key)
  }
};

vm.runInNewContext(`
  let access='old-access',refresh='old-refresh',refreshInFlight=null;
  function clearSession(){access='';refresh='';sessionStorage.removeItem('astat-access');sessionStorage.removeItem('astat-refresh')}
  ${functionSource('renewSession', 'function clearSession')}
  ${functionSource('api', 'function profileLink')}
`, context);

(async () => {
  const results = await vm.runInNewContext("Promise.all([api('/forum/topics'),api('/account/profile'),api('/forum/topics/1/posts')])", context);
  assert.equal(refreshCalls, 1, 'parallel Forum requests must share one rotating refresh token');
  assert.equal(protectedCalls, 6, 'each unauthorized request must retry once with the renewed access token');
  assert.deepEqual(JSON.parse(JSON.stringify(results)), [{ ok: true }, { ok: true }, { ok: true }]);
  assert.equal(vm.runInNewContext('access', context), 'new-access');
  assert.equal(vm.runInNewContext('refresh', context), 'new-refresh');
  assert.equal(saved.get('astat-refresh'), 'new-refresh', 'rotated token must replace the saved token');
  console.log('PASS Forum requests share one concurrent rotating-token refresh');
})().catch(error => { console.error(error); process.exitCode = 1; });
