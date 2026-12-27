const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../..');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/support/support.js'), 'utf8');
assert.match(source, /if\(!await signedIn\(\)\)throw Error\('Не удалось загрузить профиль\. Попробуйте войти снова\.'\)/,
  'login must show a clear message when profile loading fails after authentication');

const start = source.indexOf('async function signedIn(){');
const end = source.indexOf('\nfunction clearSession()', start);
assert.ok(start >= 0 && end > start, 'signedIn must remain a standalone status helper');

const removed = [];
const context = {
  access: 'issued-access-token', refresh: 'issued-refresh-token', currentUser: null,
  authSection: { hidden: true }, workspace: { hidden: false },
  api: async () => { throw new Error('profile request failed'); },
  loadTickets: async () => {},
  clearSession() { context.access = ''; context.refresh = ''; context.currentUser = null; context.authSection.hidden = false; context.workspace.hidden = true; removed.push('astat-access', 'astat-refresh'); },
  sessionStorage: { removeItem: key => removed.push(key) }
};
vm.runInNewContext(source.slice(start, end), context);

(async () => {
  assert.equal(await vm.runInNewContext('signedIn()', context), false,
    'failed profile load must return an explicit unsuccessful sign-in result');
  assert.equal(vm.runInNewContext('access', context), '', 'failed profile load must clear the access token');
  assert.equal(vm.runInNewContext('refresh', context), '', 'failed profile load must clear the refresh token');
  assert.equal(context.authSection.hidden, false, 'failed profile load must restore the login screen');
  assert.equal(context.workspace.hidden, true, 'failed profile load must hide protected content');
  assert.deepEqual(removed, ['astat-access', 'astat-refresh'], 'failed profile load must clear persisted session tokens');
  console.log('PASS Support login handles profile-load failure without a null-user exception');
})().catch(error => { console.error(error); process.exitCode = 1; });
