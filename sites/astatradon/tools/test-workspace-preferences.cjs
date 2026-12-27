const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const sourcePath = path.resolve(__dirname, '../src/workspace/preferences.js');
const source = fs.readFileSync(sourcePath, 'utf8');

function makeStorage(seed = new Map(), options = {}) {
  return {
    values: seed,
    getItem(key) {
      if (options.denyRead) throw new Error('storage denied');
      return this.values.has(key) ? this.values.get(key) : null;
    },
    setItem(key, value) {
      if (options.denyWrite) throw new Error('quota exceeded');
      this.values.set(key, String(value));
    },
  };
}

function createPreferences(storage) {
  const window = {};
  vm.runInNewContext(source, { window, TextEncoder, JSON, Array, String, Number, Object, RegExp });
  return window.createAstatWorkspacePreferences(() => storage);
}
function plain(value) { return JSON.parse(JSON.stringify(value)); }

const storage = makeStorage();
const preferences = createPreferences(storage);
assert.deepEqual(plain(preferences.getFavorites()), []);
assert.deepEqual(plain(preferences.toggleFavorite('JSON Formatter', 'Utilities')), { ok: true, favorite: true });
assert.equal(preferences.isFavorite('JSON Formatter'), true);
assert.deepEqual(plain(preferences.toggleFavorite('JSON Formatter', 'Utilities')), { ok: true, favorite: false });
assert.equal(preferences.isFavorite('JSON Formatter'), false);

for (let index = 0; index < 12; index++) assert.equal(preferences.recordRecent('Utilities', `Tool ${index}`), true);
assert.equal(preferences.getRecents().length, 8);
assert.equal(preferences.getRecents()[0].name, 'Tool 11');

const malformed = '{broken';
storage.values.set('astat.favorites', malformed);
assert.deepEqual(plain(preferences.getFavorites()), []);
assert.deepEqual(plain(preferences.toggleFavorite('Hash Generator', 'Utilities')), { ok: false, favorite: false });
assert.equal(storage.values.get('astat.favorites'), malformed, 'malformed prior data must remain untouched');

const oversized = ' '.repeat(16 * 1024 + 1);
storage.values.set('astat.recents', oversized);
assert.deepEqual(plain(preferences.getRecents()), []);
assert.equal(preferences.recordRecent('Utilities', 'UUID Generator'), false);
assert.equal(storage.values.get('astat.recents'), oversized, 'oversized prior data must remain untouched');

const deniedRead = createPreferences(makeStorage(new Map(), { denyRead: true }));
assert.deepEqual(plain(deniedRead.getFavorites()), [], 'denied storage reads must not stop page initialization');
assert.deepEqual(plain(deniedRead.toggleFavorite('JSON Formatter', 'Utilities')), { ok: false, favorite: false });
const deniedWrite = createPreferences(makeStorage(new Map(), { denyWrite: true }));
assert.deepEqual(plain(deniedWrite.toggleFavorite('JSON Formatter', 'Utilities')), { ok: false, favorite: true });

const workspace = fs.readFileSync(path.resolve(__dirname, '../src/workspace/workspace.js'), 'utf8');
for (const name of ['isFavorite', 'toggleFavorite', 'getFavorites', 'getRecents', 'recordRecent'])
  assert.ok(workspace.includes(`astatWorkspacePreferences.${name}`), `Workspace should use guarded ${name}`);
assert.doesNotMatch(workspace, /JSON\.parse\(localStorage\.getItem\('astat\.(?:favorites|recents)'/, 'favorites and recents must not be parsed without storage guards');
const html = fs.readFileSync(path.resolve(__dirname, '../src/workspace/index.html'), 'utf8');
assert.ok(html.indexOf('src="preferences.js') < html.indexOf('src="workspace.js'), 'guarded storage module must load before Workspace');
const serverRoot = path.resolve(__dirname, '../../../src/AstatRadon.Server/wwwroot/workspace');
assert.equal(fs.readFileSync(path.join(serverRoot, 'preferences.js'), 'utf8'), source, 'API-served preferences module must match Website source');
assert.equal(fs.readFileSync(path.join(serverRoot, 'workspace.js'), 'utf8'), workspace, 'API-served Workspace script must match Website source');
assert.equal(fs.readFileSync(path.join(serverRoot, 'index.html'), 'utf8'), html, 'API-served Workspace HTML must match Website source');
console.log('PASS Workspace favorites and recents fail safely on malformed, oversized, unavailable, and quota-limited storage');
