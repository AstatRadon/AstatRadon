const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const root = path.resolve(__dirname, '../..');
const website = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const apiServed = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js'), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const apiHtml = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/index.html'), 'utf8');
const control = fs.readFileSync(path.join(root, 'sites/astatradon/src/control/control.js'), 'utf8');
const controlApi = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/control/control.js'), 'utf8');
const confirmScript = fs.readFileSync(path.join(root, 'sites/astatradon/src/confirm.js'), 'utf8');
const apiConfirmScript = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/confirm.js'), 'utf8');
const resetScript = fs.readFileSync(path.join(root, 'sites/astatradon/src/reset/reset.js'), 'utf8');
const apiResetScript = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/reset/reset.js'), 'utf8');
const server = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
if (html !== apiHtml || !/workspace\.js\?v=[\w-]+/.test(html)) throw new Error('Workspace must cache-bust the current script in both site and API clients');
if (website !== apiServed) throw new Error('Workspace session handling must match the API-served client');
if (!/accessToken=s\.accessToken;refreshToken=s\.refreshToken;\$\('#login input\[name=password\]'\)\.value='';/.test(website)) throw new Error('Workspace must clear the password field as soon as login succeeds');
if (!/\$\('#login input\[name=totpCode\]'\)\.value='';/.test(website)) throw new Error('Workspace must clear the one-time code after login and session cleanup');
if (!/function clearSession\(message\)[\s\S]*?accessToken=refreshToken=null;currentUser=currentRole=null;currentCapabilities=\{\};\$\('#login input\[name=password\]'\)\.value='';\$\('#login input\[name=totpCode\]'\)\.value='';\$\('#app'\)\.classList\.add\('hidden'\);\$\('#auth'\)\.classList\.remove\('hidden'\);/.test(website)) throw new Error('Workspace must hide protected content and clear session state after logout or expiry');
if (!/name="totpCode" type="text" inputmode="numeric" autocomplete="one-time-code"/.test(html)) throw new Error('Workspace login must offer a one-time authenticator or recovery code');
if (!/body:JSON\.stringify\(\{email:f\.get\('email'\),password:f\.get\('password'\),totpCode:totpCode\|\|null\}\)/.test(website)) throw new Error('Workspace login must send the optional MFA code to the shared API');
if (!/detail\.code==='totp_required'[\s\S]*?\$\('#login input\[name=totpCode\]'\)\.focus\(\)/.test(website)) throw new Error('Workspace must guide MFA users to enter a code when the API requests one');
if (!/if\(response\.status===401&&accessToken\)[\s\S]*?const renewed=await renewSession\(\);if\(renewed\)response=await request\(\);if\(response\.status===401\)clearSession\(/.test(website)) throw new Error('Workspace must clear the signed-in view when refresh fails or the retried request remains unauthorized');
if (/catch\{accessToken=refreshToken=null;toast\('Сессия завершена/.test(website)) throw new Error('Workspace stream expiry must use the shared session cleanup path');
if (!/async function renewSession\(\)\{if\(refreshInFlight\)return refreshInFlight;/.test(website)) throw new Error('Workspace must serialize concurrent refresh attempts');
console.log('PASS Workspace clears protected session state on expiry/logout, serializes refresh, and matches API client');
if (confirmScript !== apiConfirmScript || resetScript !== apiResetScript) throw new Error('Confirmation and reset scripts must match their API-served copies');
for (const [name, script, route] of [['confirmation', confirmScript, '/auth/confirm'], ['password reset', resetScript, '/auth/reset']]) {
  if (!/const token\s*=\s*location\.hash\.slice\(1\)\s*;\s*history\.replaceState\(null\s*,\s*['"]{2}\s*,\s*location\.pathname\)/.test(script))
    throw new Error(`${name} must read a one-time token from the URL fragment and remove it from browser history before use`);
  if (!new RegExp(`fetch\\(['"]${route}['"]`).test(script) || !/body:\s*JSON\.stringify\(\{\s*token/.test(script))
    throw new Error(`${name} must send its one-time token in the request body, not the URL`);
}
const confirmationEmail = server.slice(server.indexOf('async Task<bool> SendConfirmation'), server.indexOf('async Task<bool> SendPasswordReset'));
const resetEmail = server.slice(server.indexOf('async Task<bool> SendPasswordReset'));
if (!confirmationEmail.includes('/confirm#"+token') || /\/confirm\?[^"\n]*token/.test(confirmationEmail) ||
    !resetEmail.includes('/reset#"+token') || /\/reset\?[^"\n]*token/.test(resetEmail))
  throw new Error('One-time confirmation and reset tokens must stay in URL fragments, outside server access logs');
console.log('PASS confirmation and password-reset tokens stay out of request URLs and match API-served scripts');

function functionSource(name, nextName) {
  const declaration = name === 'clearSession' ? `function ${name}(` : `async function ${name}(`;
  const start = website.indexOf(declaration);
  const end = website.indexOf(`\n${nextName}`, start);
  if (start < 0 || end < 0) throw new Error(`Could not isolate ${name} for behavior checks.`);
  return website.slice(start, end);
}

function sessionContext(fetchImpl) {
  const elements = {
    '#login input[name=password]': { value: 'old-password' },
    '#login input[name=totpCode]': { value: '123456' },
    '#news-list': { replaceChildren() { this.cleared = true; } },
    '#news-count': { textContent: '2' },
    '#new-news': { classList: { add(name) { this.hidden = name === 'hidden'; } } },
    '#app': { classList: { add() { this.hidden = true; }, remove() { this.hidden = false; } } },
    '#auth': { classList: { add() { this.hidden = true; }, remove() { this.hidden = false; } } },
    '#auth-msg': { textContent: '' }
  };
  const context = {
    elements,
    safe: (element, value) => { element.textContent = value; },
    fetch: fetchImpl,
    Headers,
    window: { astatApiError: async response => `HTTP ${response.status}` },
    clearInterval,
    clearTimeout,
    setInterval,
    setTimeout
  };
  context.$ = selector => elements[selector];
  const declarations = `let accessToken='old-access',refreshToken='old-refresh',currentUser='user',currentRole='Member',currentCapabilities={},chatStreamController=null,chatStreamGeneration=0,messageReloadTimer=null,chatFallbackTimer=null,refreshInFlight=null,newsLoadGeneration=0;`;
  const source = [declarations, functionSource('clearSession', 'async function renewSession'), functionSource('renewSession', 'async function api'), functionSource('api', 'function toast')].join('\n');
  vm.runInNewContext(source, context);
  return context;
}

function response(status, body = {}) {
  return { status, ok: status >= 200 && status < 300, json: async () => body };
}

(async () => {
  let expiredRefreshCalls = 0;
  const expired = sessionContext(async url => {
    if (url === '/auth/refresh') { expiredRefreshCalls++; return response(401); }
    return response(401);
  });
  await assert.rejects(vm.runInNewContext("api('/private')", expired), /HTTP 401/);
  assert.equal(expiredRefreshCalls, 1, 'expired refresh must be attempted once');
  assert.equal(vm.runInNewContext('accessToken', expired), null, 'expired access token must be cleared');
  assert.equal(vm.runInNewContext('refreshToken', expired), null, 'expired refresh token must be cleared');
  assert.equal(expired.elements['#app'].classList.hidden, true, 'protected app must be hidden');
  assert.equal(expired.elements['#auth'].classList.hidden, false, 'login view must be shown');
  assert.equal(expired.elements['#login input[name=password]'].value, '', 'password input must be cleared');
  assert.equal(expired.elements['#login input[name=totpCode]'].value, '', 'one-time code input must be cleared');
  assert.equal(expired.elements['#news-list'].cleared, true, 'revoked sessions must clear cached Dispatch cards');
  assert.equal(expired.elements['#news-count'].textContent, '', 'revoked sessions must clear the unread news count');
  assert.equal(expired.elements['#new-news'].classList.hidden, true, 'revoked sessions must hide owner-only news controls');
  assert.equal(vm.runInNewContext('newsLoadGeneration', expired), 1, 'revoked sessions must invalidate pending news responses');

  let refreshCalls = 0;
  let protectedCalls = 0;
  const parallel = sessionContext(async url => {
    if (url === '/auth/refresh') {
      refreshCalls++;
      await new Promise(resolve => setTimeout(resolve, 10));
      return response(200, { accessToken: 'new-access', refreshToken: 'new-refresh' });
    }
    protectedCalls++;
    return protectedCalls <= 2 ? response(401) : response(200, { ok: true });
  });
  const results = await vm.runInNewContext("Promise.all([api('/private/a'),api('/private/b')])", parallel);
  assert.equal(refreshCalls, 1, 'parallel 401 responses must share one token refresh');
  assert.equal(protectedCalls, 4, 'both protected requests must retry once');
  assert.deepEqual(JSON.parse(JSON.stringify(results)), [{ ok: true }, { ok: true }]);
  assert.equal(vm.runInNewContext('accessToken', parallel), 'new-access');
  console.log('PASS Workspace runtime expiry hides protected view and parallel 401s share one refresh');

if (control !== controlApi) throw new Error('Control Center session handling must match the API-served client');
if (!/function clearControlSession\(message[\s\S]*?accessToken\s*=\s*refreshToken\s*=\s*null;[\s\S]*?login\.classList\.remove\('hidden'\);[\s\S]*?app\.classList\.add\('hidden'\);[\s\S]*?\$\('#login-form'\)\.reset\(\)/.test(control))
  throw new Error('Control Center expiry must clear tokens and hide previously loaded administrative content');
if (!/if \(!accessToken\) return;/.test(control.slice(control.indexOf('async function showApp'), control.indexOf('function renderOverview'))))
  throw new Error('Control Center must not reveal the admin shell after its profile request expires the session');

function controlFunctionSource(name, nextName) {
  const asyncStart = control.indexOf(`async function ${name}(`);
  const start = asyncStart >= 0 ? asyncStart : control.indexOf(`function ${name}(`);
  const end = control.indexOf(`\n${nextName}`, start);
  if (start < 0 || end < 0) throw new Error(`Could not isolate Control Center ${name}.`);
  return control.slice(start, end);
}
function controlSessionContext(fetchImpl) {
  const elements = {
    '#login': { classList: { add() { this.hidden = true; }, remove() { this.hidden = false; } } },
    '#app': { classList: { add() { this.hidden = true; }, remove() { this.hidden = false; } } },
    '#login-form': { reset() { this.resetCalled = true; } },
    '#identity': { textContent: 'Admin · Owner' },
    '#login-error': { textContent: '' }
  };
  const context = {
    elements, fetch: fetchImpl, Headers,
    window: { astatApiError: async response => `HTTP ${response.status}` },
    $: selector => elements[selector]
  };
  const declarations = `let accessToken='old-access',refreshToken='old-refresh',refreshInFlight=null;const login=$('#login'),app=$('#app');`;
  const source = [declarations,
    controlFunctionSource('clearControlSession', 'async function renewControlSession'),
    controlFunctionSource('renewControlSession', 'async function apiResponse'),
    controlFunctionSource('apiResponse', 'async function api'),
    controlFunctionSource('api', 'async function showApp')].join('\n');
  vm.runInNewContext(source, context);
  return context;
}
const expiredControl = controlSessionContext(async url => response(url === '/auth/refresh' ? 401 : 401));
await assert.rejects(vm.runInNewContext("api('/account/admin/audit')", expiredControl), /Сессия завершена/);
assert.equal(vm.runInNewContext('accessToken', expiredControl), null);
assert.equal(vm.runInNewContext('refreshToken', expiredControl), null);
assert.equal(expiredControl.elements['#app'].classList.hidden, true, 'expired admin session must hide loaded panels');
assert.equal(expiredControl.elements['#login'].classList.hidden, false, 'expired admin session must return to login');
assert.equal(expiredControl.elements['#login-form'].resetCalled, true, 'expired session must clear credentials from the form');
assert.equal(expiredControl.elements['#identity'].textContent, '', 'expired session must clear the prior account identity');

let retryRefreshCalls = 0;
const unauthorizedRetryControl = controlSessionContext(async url => {
  if (url === '/auth/refresh') {
    retryRefreshCalls++;
    return response(200, { accessToken: 'rotated-access', refreshToken: 'rotated-refresh' });
  }
  return response(401);
});
await assert.rejects(vm.runInNewContext("api('/account/admin/audit')", unauthorizedRetryControl), /Сессия завершена/);
assert.equal(retryRefreshCalls, 1, 'a successful refresh followed by another 401 must end the session once');
assert.equal(vm.runInNewContext('accessToken', unauthorizedRetryControl), null, 'second 401 must clear renewed tokens');
assert.equal(unauthorizedRetryControl.elements['#app'].classList.hidden, true, 'second 401 must hide previously loaded admin views');
assert.equal(unauthorizedRetryControl.elements['#identity'].textContent, '', 'second 401 must clear the stale account identity');

let controlRefreshCalls = 0, controlProtectedCalls = 0;
const concurrentControl = controlSessionContext(async (url, options = {}) => {
  if (url === '/auth/refresh') {
    controlRefreshCalls++;
    await new Promise(resolve => setTimeout(resolve, 10));
    return response(200, { accessToken: 'new-access', refreshToken: 'new-refresh' });
  }
  controlProtectedCalls++;
  return options.headers.get('Authorization') === 'Bearer new-access' ? response(200, { ok: true }) : response(401);
});
const controlResults = await vm.runInNewContext("Promise.all([api('/account/admin/audit'),api('/account/admin/users')])", concurrentControl);
assert.equal(controlRefreshCalls, 1, 'parallel Control Center 401 responses must share one token refresh');
assert.equal(controlProtectedCalls, 4, 'both Control Center requests must retry once with the renewed session');
assert.deepEqual(JSON.parse(JSON.stringify(controlResults)), [{ ok: true }, { ok: true }]);
console.log('PASS Control Center expiry hides protected panels and parallel requests share one refresh');

let attachmentRefreshCalls = 0, attachmentRequests = 0;
const controlAttachment = controlSessionContext(async (url, options = {}) => {
  if (url === '/auth/refresh') {
    attachmentRefreshCalls++;
    return response(200, { accessToken: 'new-access', refreshToken: 'new-refresh' });
  }
  attachmentRequests++;
  return options.headers.get('Authorization') === 'Bearer new-access' ? response(200) : response(401);
});
const attachmentResponse = await vm.runInNewContext("apiResponse('/support/tickets/1/attachments/2')", controlAttachment);
assert.equal(attachmentResponse.status, 200);
assert.equal(attachmentRefreshCalls, 1, 'attachment downloads must renew an expired Control Center session');
assert.equal(attachmentRequests, 2, 'attachment request must retry once with the renewed access token');
assert.ok(control.includes('apiResponse(`/support/tickets/${ticket.id}/attachments/${m.attachmentId}`)'),
  'support attachment downloads must use the shared authenticated response handler');
console.log('PASS Control Center attachment downloads use shared expiry and refresh handling');
})().catch(error => { console.error(error); process.exitCode = 1; });
