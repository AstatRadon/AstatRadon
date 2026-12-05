const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../../sites/astatradon/src');
const html = fs.readFileSync(path.join(root, 'releases/index.html'), 'utf8');
const script = fs.readFileSync(path.join(root, 'releases/releases.js'), 'utf8');
assert.match(html, /id="catalog-status"[^>]*role="status"[^>]*aria-live="polite"/, 'catalog comparison must be announced accessibly');

class Element {
  constructor(tag = 'div') {
    this.tagName = tag;
    this.children = [];
    this.classList = { add: (...names) => { this.className = `${this.className || ''} ${names.join(' ')}`.trim(); } };
    this.files = [];
  }
  append(...nodes) { this.children.push(...nodes); }
  replaceChildren(...nodes) { this.children = [...nodes]; }
  setAttribute() {}
  addEventListener() {}
}

async function run(apiResult, manifestResult) {
  const elements = {
    '#items': new Element(),
    '#channel': new Element('select'),
    '#catalog-status': new Element('p'),
  };
  elements['#channel'].value = 'all';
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
  };
  vm.runInNewContext(script, context);
  for (let i = 0; i < 10; i++) await Promise.resolve();
  return { status: elements['#catalog-status'], items: elements['#items'] };
}

(async () => {
  const api = [{ version: '0.5.0', channel: 'Beta', sha256: 'abc', sizeBytes: 123, publishedAt: '2026-12-05T00:00:00Z' }];
  const manifest = { version: '0.5.0', channel: 'Beta', sha256: 'ABC', size: 123 };
  let result = await run(api, manifest);
  assert.match(result.status.textContent, /согласованы/);
  assert.equal(result.status.className, 'catalogStatus checked');

  result = await run(api, { ...manifest, sha256: 'different' });
  assert.match(result.status.textContent, /Расхождение/);
  assert.match(result.status.textContent, /Не загружайте/);

  result = await run(api, { ...manifest, version: '0.6.0' });
  assert.match(result.status.textContent, /отсутствует в официальном API-каталоге/);

  result = await run(new Error('HTTP 502'), manifest);
  assert.match(result.status.textContent, /Сверка недоступна/);
  assert.match(result.items.textContent, /Не удалось загрузить список выпусков/);
  console.log('PASS release API and download manifest consistency states');
})().catch((error) => { console.error(error); process.exitCode = 1; });
