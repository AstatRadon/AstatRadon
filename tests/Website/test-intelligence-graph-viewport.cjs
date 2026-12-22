const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');

const context = vm.createContext({ window: {}, Number, Math, Object, TypeError });
vm.runInContext(fs.readFileSync('sites/astatradon/src/intelligence/graph-viewport.js', 'utf8'), context);
const viewport = context.window.astatGraphViewport;
assert.ok(viewport, 'the graph viewport policy should be exposed to the client');

const base = { x: 0, y: 0, width: 1000, height: 620 };
assert.deepEqual(JSON.parse(JSON.stringify(viewport.reset(base))), base);
const zoomed = viewport.zoom(base, 2, base, 0.25, 0.75);
assert.deepEqual(JSON.parse(JSON.stringify(zoomed)), { x: 125, y: 232.5, width: 500, height: 310 });
assert.equal(viewport.percent(zoomed, base), 200);
assert.equal(viewport.percent(viewport.zoom(zoomed, 99, base), base), 300, 'zoom-in should clamp at 300%');
assert.equal(viewport.percent(viewport.zoom(base, 0.01, base), base), 50, 'zoom-out should clamp at 50%');
assert.deepEqual(JSON.parse(JSON.stringify(viewport.pan(zoomed, 9000, 9000, base))),
  { x: 500, y: 310, width: 500, height: 310 }, 'panning should stop at the graph edge');
assert.deepEqual(JSON.parse(JSON.stringify(viewport.pan(zoomed, -9000, -9000, base))),
  { x: 0, y: 0, width: 500, height: 310 }, 'panning should stop at the opposite graph edge');
assert.deepEqual(JSON.parse(JSON.stringify(viewport.zoom(zoomed, Number.NaN, base))), base,
  'invalid zoom input should reset safely instead of producing invalid SVG coordinates');
assert.throws(() => viewport.reset({ ...base, width: Number.POSITIVE_INFINITY }), /finite and positive/);

const html = fs.readFileSync('sites/astatradon/src/intelligence/index.html', 'utf8');
const client = fs.readFileSync('sites/astatradon/src/intelligence/map.js', 'utf8');
assert.match(html, /id="graphZoomIn"[^>]*aria-label="Увеличить масштаб графа"/);
assert.match(html, /id="graphZoomOut"[^>]*aria-label="Уменьшить масштаб графа"/);
assert.match(html, /id="graphZoomReset"[^>]*aria-label="Сбросить масштаб графа"/);
assert.match(html, /id="graphZoomLevel"[^>]*aria-live="polite"/);
assert.match(html, /graph-viewport\.js\?v=20261214-graph-zoom-r1/);
assert.match(client, /graphViewport\.zoom\(/, 'zoom buttons and Ctrl+wheel should use bounded viewport math');
assert.match(client, /graphViewport\.pan\(/, 'drag panning should remain within graph bounds');
assert.match(client, /addEventListener\('pointerdown'/);
assert.match(client, /addEventListener\('wheel'/);
assert.match(client, /renderGraphLayout/);

console.log('PASS graph zoom limits, cursor anchoring, edge-bounded pan, accessible controls, and responsive layout wiring');
