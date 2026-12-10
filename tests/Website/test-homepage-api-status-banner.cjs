const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/index.html'), 'utf8');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/site.js'), 'utf8');
const css = fs.readFileSync(path.join(root, 'sites/astatradon/src/style.css'), 'utf8');
const bannerMarkup = html.match(/<aside id="platformOutage"[^>]*>[\s\S]*?<\/aside>/)?.[0];
assert.ok(bannerMarkup, 'homepage should include the outage status banner');
assert.match(bannerMarkup, /role="status"/);
assert.match(bannerMarkup, /aria-live="polite"/);
assert.match(bannerMarkup, /\shidden(?:\s|>)/, 'banner should start hidden until API status is checked');
assert.match(bannerMarkup, /локальные инструменты остаются доступны/i);
assert.match(bannerMarkup, /href="\/status\/"/);
assert.match(css, /\.platformOutage\[hidden\]\s*\{\s*display:\s*none/);

const functionSource = source.match(/async function checkPlatformAvailability\(\)\{[\s\S]*?\ncheckPlatformAvailability\(\);/)?.[0].replace(/\ncheckPlatformAvailability\(\);$/, '');
assert.ok(functionSource, 'availability check should remain a small independently testable function');
async function run(fetchImpl) {
  const banner = { hidden: true };
  const context = {
    document: { querySelector: selector => selector === '#platformOutage' ? banner : null },
    fetch: fetchImpl,
    AbortSignal,
  };
  vm.runInNewContext(`(${functionSource})()`, context);
  await new Promise(resolve => setImmediate(resolve));
  return banner.hidden;
}
(async () => {
  assert.equal(await run(async () => ({ ok: false })), false, 'banner should appear when API returns an error');
  assert.equal(await run(async () => ({ ok: true, json: async () => ({ status: 'ready' }) })), true, 'banner should stay hidden when API reports ready');
  assert.equal(await run(async () => ({ ok: true, json: async () => ({ status: 'degraded' }) })), false, 'banner should appear when API is not ready');
})().catch(error => { console.error(error); process.exitCode = 1; });
