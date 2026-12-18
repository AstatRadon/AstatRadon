const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/support/support.js'), 'utf8');
function functionSource(name, nextName) {
  const start = source.indexOf(`async function ${name}(`);
  const end = source.indexOf(`\nasync function ${nextName}(`, start);
  if (start < 0 || end < 0) throw new Error(`Could not isolate Support ${name}.`);
  return source.slice(start, end);
}

assert.match(source, /async function api\(path,options=\{\}\)\{\s*const response=await authorizedFetch\(path,options\)/,
  'Support API requests must share the same authorized fetch helper');
assert.match(source, /downloadAttachment\(ticketId,item\)\{try\{const response=await authorizedFetch\(/,
  'Support attachment downloads must use the shared authorized fetch helper');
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
  ${functionSource('renewSession', 'authorizedFetch')}
  ${functionSource('authorizedFetch', 'api')}
  ${functionSource('api', 'signedIn')}
`, context);

(async () => {
  const results = await vm.runInNewContext("Promise.all([api('/support/tickets'),api('/account/notifications'),authorizedFetch('/support/tickets/1/attachments/2')])", context);
  assert.equal(refreshCalls, 1, 'parallel Support requests must share a single rotating refresh token');
  assert.equal(protectedCalls, 6, 'each unauthorized request must retry once with the renewed access token');
  assert.deepEqual(JSON.parse(JSON.stringify(results.slice(0, 2))), [{ ok: true }, { ok: true }]);
  assert.equal(vm.runInNewContext('access', context), 'new-access');
  assert.equal(vm.runInNewContext('refresh', context), 'new-refresh');
  assert.equal(saved.get('astat-refresh'), 'new-refresh', 'rotated token must replace the saved token');
  console.log('PASS Support API and attachment requests share one concurrent rotating-token refresh');
})().catch(error => { console.error(error); process.exitCode = 1; });
