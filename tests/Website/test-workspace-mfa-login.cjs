const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const servedHtml = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/index.html'), 'utf8');
const servedSource = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js'), 'utf8');
assert.equal(html, servedHtml, 'API-served Workspace form must match Website form');
assert.equal(source, servedSource, 'API-served Workspace client must match Website client');
assert.match(html, /name="totpCode"[^>]*autocomplete="one-time-code"/);

const loginSource = source.match(/\$\('#login'\)\.addEventListener\('submit',[\s\S]*?\n/);
assert.ok(loginSource, 'Workspace login handler must exist');

async function submitLogin(loginResponse, profileResponse) {
  const elements = {
    '#login input[name=email]': { value: 'tester@example.invalid' },
    '#login input[name=password]': { value: 'fixture-password' },
    '#login input[name=totpCode]': { value: ' 123456 ' , focus() { this.focused = true; } },
    '#auth-msg': { textContent: '' },
    '#auth': { classList: { add() { this.hidden = true; }, remove() { this.hidden = false; } } },
    '#app': { classList: { add() { this.hidden = true; }, remove() { this.hidden = false; } } },
    '#identity-name': { textContent: '' }
  };
  let handler;
  const requests = [];
  const context = {
    elements,
    currentUser: null,
    currentRole: null,
    currentCapabilities: {},
    accessToken: null,
    refreshToken: null,
    safe: (el, value) => { el.textContent = value ?? ''; },
    FormData: class { get(name) { return elements[`#login input[name=${name}]`]?.value ?? null; } },
    fetch: async (url, options) => {
      requests.push({ url, options });
      return url === '/auth/login' ? loginResponse : profileResponse;
    },
    api: async () => profileResponse.json(),
    loadChannels: async () => {},
    loadProfile: async () => {},
    loadNews: async () => {},
    loadContacts: async () => {},
    document: { querySelector: selector => elements[selector] },
    $: selector => elements[selector],
    console
  };
  vm.runInNewContext(`const $ = selector => selector === '#login' ? { addEventListener(_name, fn) { globalThis.handler = fn; } } : globalThis.elements[selector];\nconst safe = globalThis.safe;\nlet accessToken=null,refreshToken=null,currentUser=null,currentRole=null,currentCapabilities={};\n${loginSource[0]}`, context);
  handler ??= context.handler;
  let prevented = false;
  await handler({ preventDefault() { prevented = true; }, currentTarget: {} });
  assert.equal(prevented, true);
  return { elements, requests, context };
}

const response = (status, body) => ({ status, ok: status >= 200 && status < 300, json: async () => body });

(async () => {
  const challenge = await submitLogin(response(401, { code: 'totp_required', message: 'Введите код TOTP.' }));
  const submitted = JSON.parse(challenge.requests[0].options.body);
  assert.equal(submitted.totpCode, '123456', 'login must trim and send the supplied MFA code');
  assert.equal(challenge.elements['#auth-msg'].textContent, 'Введите код TOTP.');
  assert.equal(challenge.elements['#login input[name=totpCode]'].focused, true, 'TOTP challenge should focus the code field');
  assert.equal(challenge.elements['#login input[name=password]'].value, 'fixture-password', 'challenge should preserve password for the retry');

  const success = await submitLogin(
    response(200, { accessToken: 'access-fixture', refreshToken: 'refresh-fixture' }),
    response(200, { userName: 'tester', roles: ['Member'], capabilities: {} })
  );
  assert.equal(success.elements['#login input[name=password]'].value, '', 'successful login clears the password');
  assert.equal(success.elements['#login input[name=totpCode]'].value, '', 'successful login clears the one-time code');
  assert.equal(success.elements['#app'].classList.hidden, false, 'successful login reveals Workspace');
  console.log('PASS Workspace MFA challenge, code submission, retry guidance, and successful field cleanup');
})().catch(error => { console.error(error); process.exitCode = 1; });
