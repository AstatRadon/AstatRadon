const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../../sites/astatradon/src');
const html = fs.readFileSync(path.join(root, 'releases/index.html'), 'utf8');
const script = fs.readFileSync(path.join(root, 'releases/releases.js'), 'utf8');
const controlHtml = fs.readFileSync(path.join(root, 'control/index.html'), 'utf8');
const controlScript = fs.readFileSync(path.join(root, 'control/control.js'), 'utf8');
const releaseScript = script;
const controlApiScript = fs.readFileSync(path.resolve(__dirname, '../../src/AstatRadon.Server/wwwroot/control/control.js'), 'utf8');
const serverEndpoints = fs.readFileSync(path.resolve(__dirname, '../../src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
assert.match(html, /<option>Alpha<\/option>/, 'public release filter must expose the Alpha channel supported by the API');
const safeReleaseUrlSource = controlScript.match(/^function safeReleaseDownloadUrl\(value\)\{.*\}$/m)?.[0];
assert.ok(safeReleaseUrlSource, 'owner release links must pass through the URL sanitizer');
const urlContext = { URL, location: { origin: 'https://astatradon.online' } };
vm.runInNewContext(`${safeReleaseUrlSource}; globalThis.safeReleaseDownloadUrl=safeReleaseDownloadUrl;`, urlContext);
for (const value of ['javascript:alert(1)', 'data:text/html,hi', 'http://example.com/file', '//evil.example/file', 'https://user:pass@example.com/file', '/download/%2e%2e/control/']) {
  assert.equal(urlContext.safeReleaseDownloadUrl(value), null, `unsafe release URL must be rejected: ${value}`);
}
assert.equal(urlContext.safeReleaseDownloadUrl('/download/app.zip?x=1'), '/download/app.zip?x=1');
assert.equal(urlContext.safeReleaseDownloadUrl('https://downloads.example/app.zip'), 'https://downloads.example/app.zip');
const publicReleaseUrlSource = releaseScript.match(/^function safeReleaseDownloadUrl\(value\)\s*\{[\s\S]*?^\}/m)?.[0];
assert.ok(publicReleaseUrlSource, 'public release links must pass through a bounded URL validator');
const publicUrlContext = { URL, location: { origin: 'https://astatradon.online' } };
vm.runInNewContext(`${publicReleaseUrlSource}; globalThis.safeReleaseDownloadUrl=safeReleaseDownloadUrl;`, publicUrlContext);
for (const value of ['javascript:alert(1)', 'http://downloads.example/app.zip', '//evil.example/app.zip', 'https://user:pass@downloads.example/app.zip', '/download/%2e%2e/control/', '/download/archive%2f..%2fcontrol', '/download/app.zip with-space', `https://downloads.example/${'a'.repeat(2048)}`]) {
  assert.equal(publicUrlContext.safeReleaseDownloadUrl(value), null, `public release URL must be rejected: ${value.slice(0, 100)}`);
}
assert.deepEqual(JSON.parse(JSON.stringify(publicUrlContext.safeReleaseDownloadUrl('/download/app.zip?x=1'))), { href: '/download/app.zip?x=1', host: null, external: false });
assert.deepEqual(JSON.parse(JSON.stringify(publicUrlContext.safeReleaseDownloadUrl('https://downloads.example:8443/app.zip'))), { href: 'https://downloads.example:8443/app.zip', host: 'downloads.example:8443', external: true });
assert.match(releaseScript, /Ссылка на загрузку отсутствует или небезопасна/,'unsafe public release URLs must render as disabled text');
assert.match(controlScript, /Ссылка недоступна/,'unsafe stored release URLs must render as disabled text instead of a link');
assert.match(controlScript, /link\.textContent='Скачать · '\+new URL\(safeUrl,location\.origin\)\.host/, 'owner release downloads must disclose the validated destination host');
assert.equal(controlApiScript, controlScript, 'the API-served Control Center client must match the Website source byte-for-byte');
assert.match(html, /releases\.js\?v=20261214-download-host-r1/, 'public Releases script must have a fresh cache key');
assert.match(controlHtml, /control\.js\?v=20261218-admin-security-policies-r4/, 'Control Center script must have a fresh cache key');
assert.match(controlHtml, /<form id="release-form"[^>]*>[\s\S]*?<input name="id" type="hidden"[\s\S]*?<button id="release-submit"[^>]*>[\s\S]*?<button id="release-cancel" type="button"/, 'owner release editor must support selecting and cancelling edits');
assert.match(controlScript, /api\(id\?`\/account\/admin\/releases\/\$\{encodeURIComponent\(id\)\}`:'\/account\/admin\/releases',{method:id\?'PUT':'POST'/, 'release editor must update the selected row and keep create behavior');
assert.match(controlScript, /edit\.disabled=!!r\.withdrawnAt/, 'withdrawn releases must not offer active edit controls');
assert.match(serverEndpoints, /MapPut\("\/account\/admin\/releases\/{id:long}"[\s\S]*?IsOwner\([\s\S]*?release\.updated[\s\S]*?Results\.Conflict/, 'release edits must be Owner-only, audited, and reject version conflicts');
assert.match(serverEndpoints, /INSERT INTO astatradon\.admin_audit\(actor,target,action,reason\) VALUES\(\$1,NULL,'release\.updated',\$2\)[\s\S]*release:\{id\}/, 'release audit must store the release identifier in its reason while leaving the UUID target null');
assert.match(html, /id="catalog-status"[^>]*role="status"[^>]*aria-live="polite"/, 'catalog comparison must be announced accessibly');
const homepageClient = fs.readFileSync(path.join(root, 'site.js'), 'utf8');
const homepageHtml = fs.readFileSync(path.join(root, 'index.html'), 'utf8');
assert.match(homepageHtml, /<button id="get" class="primary" disabled>/, 'homepage download must start disabled before catalog verification');
assert.match(homepageClient, /fetch\('\/download\/release\.json'/, 'homepage must load the package manifest');
assert.match(homepageClient, /fetch\('\/releases'/, 'homepage must load the API release catalog');
assert.match(homepageClient, /published\.channel!==manifest\.channel/, 'homepage must compare release channels');
assert.match(homepageClient, /published\.sizeBytes!==manifest\.size/, 'homepage must compare release sizes');
assert.match(homepageClient, /published\.sha256\.toLowerCase\(\)!==manifest\.sha256\.toLowerCase\(\)/, 'homepage must compare release checksums');
assert.match(homepageClient, /button\.disabled=verifiedReleaseVersion===null/, 'homepage must keep downloads disabled unless the latest manifest was verified');

class Element {
  constructor(tag = 'div') {
    this.tagName = tag;
    this.children = [];
    this.classList = { add: (...names) => { this.className = `${this.className || ''} ${names.join(' ')}`.trim(); } };
    this.files = [];
  }
  append(...nodes) { this.children.push(...nodes); }
  replaceChildren(...nodes) { this.children = [...nodes]; }
  setAttribute(name, value) { this[name] = value; }
  addEventListener() {}
}

async function run(apiResult, manifestResult, channelValue = 'all') {
  const elements = {
    '#items': new Element(),
    '#channel': new Element('select'),
    '#catalog-status': new Element('p'),
  };
  elements['#channel'].value = channelValue;
  const fetch = async (url) => {
    const result = url === '/releases' ? apiResult : manifestResult;
    if (result instanceof Error) throw result;
    return { ok: true, json: async () => result };
  };
  const context = {
    document: { querySelector: (selector) => elements[selector], createElement: (tag) => new Element(tag) },
    fetch,
    window: {},
    Intl,
    Date,
    navigator: {},
    crypto: {},
    globalThis: {},
    URL,
    location: { origin: 'https://astatradon.online' },
  };
  vm.runInNewContext(script, context);
  for (let i = 0; i < 10; i++) await Promise.resolve();
  return { status: elements['#catalog-status'], items: elements['#items'] };
}

(async () => {
  const api = [{ version: '0.5.0', channel: 'Beta', sha256: 'abc', sizeBytes: 123, downloadUrl: '/download/astatradon.zip', publishedAt: '2026-12-05T00:00:00Z' }];
  const manifest = { version: '0.5.0', channel: 'Beta', sha256: 'ABC', size: 123 };
  let result = await run(api, manifest);
  assert.match(result.status.textContent, /согласованы/);
  assert.equal(result.status.className, 'catalogStatus checked');
  assert.equal(result.items.children[0].children[5].href, '/download/astatradon.zip');

  result = await run([{ ...api[0], downloadUrl: 'https://downloads.example/app.zip' }], manifest);
  assert.equal(result.items.children[0].children[5].href, 'https://downloads.example/app.zip');
  assert.equal(result.items.children[0].children[5].target, '_blank');
  assert.equal(result.items.children[0].children[5].rel, 'noopener noreferrer');
  assert.match(result.items.children[0].children[5].textContent, /downloads\.example/, 'external download links must disclose the destination host');

  result = await run([{ ...api[0], downloadUrl: 'javascript:alert(1)' }], manifest);
  assert.equal(result.items.children[0].children[5].href, undefined, 'unsafe download URL must not create an active link');
  assert.equal(result.items.children[0].children[5]['aria-disabled'], 'true');
  assert.equal(result.items.children[0].children[7].disabled, false, 'local integrity verification remains available for a catalog-matched package');

  result = await run([...api, { ...api[0], version: '0.5.1', channel: 'Alpha' }], manifest, 'Alpha');
  assert.equal(result.items.children.length, 1, 'selected Alpha filter must retain only Alpha releases');
  assert.match(result.items.children[0].children[0].textContent, /^Alpha ·/);

  result = await run(api, { ...manifest, sha256: 'different' });
  assert.match(result.status.textContent, /Расхождение/);
  assert.match(result.status.textContent, /Загрузка отключена/);
  assert.equal(result.items.children[0].children[5].href, undefined, 'mismatched release must not link to a potentially different package');
  assert.equal(result.items.children[0].children[5]['aria-disabled'], 'true');
  assert.equal(result.items.children[0].children[7].disabled, true, 'hash verification must be disabled until catalogs agree');

  result = await run(api, { ...manifest, version: '0.6.0' });
  assert.match(result.status.textContent, /отсутствует в официальном API-каталоге/);
  assert.equal(result.items.children[0].children[5].href, undefined);

  result = await run(new Error('HTTP 502'), manifest);
  assert.match(result.status.textContent, /Сверка недоступна/);
  assert.match(result.items.textContent, /Не удалось загрузить список выпусков/);
  console.log('PASS release API and download manifest consistency states');
})().catch((error) => { console.error(error); process.exitCode = 1; });
