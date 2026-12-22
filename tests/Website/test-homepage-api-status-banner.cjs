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

const availabilitySource = source.match(/async function checkPlatformAvailability\(\)\{[\s\S]*?checkPlatformAvailability\(\);window\.setInterval\(checkPlatformAvailability,30000\);/)?.[0];
assert.ok(availabilitySource, 'availability check should be retried while the page remains open');
async function run(fetchImpl) {
  const banner = { hidden: true };
  let retry;
  let interval;
  const context = {
    document: { querySelector: selector => selector === '#platformOutage' ? banner : null },
    fetch: fetchImpl,
    AbortSignal,
    window: { setInterval: (callback, milliseconds) => { retry = callback; interval = milliseconds; } },
  };
  vm.runInNewContext(availabilitySource, context);
  await new Promise(resolve => setImmediate(resolve));
  return { banner, retry, interval };
}
(async () => {
  let healthChecks = 0;
  const recovering = await run(async () => ++healthChecks === 1
    ? ({ ok: false })
    : ({ ok: true, json: async () => ({ status: 'ready' }) }));
  assert.equal(recovering.banner.hidden, false, 'banner should appear when API returns an error');
  assert.equal(recovering.interval, 30000, 'page should recheck service status every 30 seconds');
  await recovering.retry();
  assert.equal(healthChecks, 2, 'retry should make a fresh API request');
  assert.equal(recovering.banner.hidden, true, 'banner should clear when API recovers while the page is open');
  assert.equal((await run(async () => ({ ok: true, json: async () => ({ status: 'ready' }) }))).banner.hidden, true, 'banner should stay hidden when API reports ready');
  assert.equal((await run(async () => ({ ok: true, json: async () => ({ status: 'degraded' }) }))).banner.hidden, false, 'banner should appear when API is not ready');
})().catch(error => { console.error(error); process.exitCode = 1; });
