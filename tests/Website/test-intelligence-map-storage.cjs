const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const { TextEncoder } = require('node:util');

const context = vm.createContext({ TextEncoder, Date, Set, String, Number, Math, Error, Object, Array });
vm.runInContext(fs.readFileSync('sites/astatradon/src/intelligence/map-storage.js', 'utf8'), context);
const api = context.astatIntelligenceMapStorage;
assert.ok(api, 'local map storage module should be exposed');

function memoryStorage(initial) {
  const values = new Map(initial ? [['astat-intelligence-map-v1', initial]] : []);
  return {
    values,
    getItem(key) { return values.has(key) ? values.get(key) : null; },
    setItem(key, value) { values.set(key, String(value)); },
  };
}
const storage = memoryStorage();
const store = api.createStore(storage);
assert.deepEqual(JSON.parse(JSON.stringify(store.load())), { entities: [], links: [] });
const one = { id: 'one', name: 'example.org', type: 'Domain', source: 'manual', confidence: 50 };
store.save({ entities: [one], links: [] });
const before = storage.values.get('astat-intelligence-map-v1');
assert.equal(JSON.parse(before).entities.length, 1);

const tooManyEntities = Array.from({ length: 501 }, (_, i) => ({ id: 'e' + i, name: 'entity' + i }));
assert.throws(() => store.save({ entities: tooManyEntities, links: [] }), /количество сущностей/);
assert.equal(storage.values.get('astat-intelligence-map-v1'), before, 'entity-count overflow must preserve the previous map');

const entityRows = Array.from({ length: 500 }, (_, i) => ({ id: 'id' + i, name: 'n'.repeat(120), source: 's'.repeat(500), type: 'Domain' }));
const linkRows = Array.from({ length: 1500 }, (_, i) => ({ id: 'l' + i, from: 'id0', to: 'id1', label: 'r'.repeat(80), note: 'n'.repeat(300) }));
assert.throws(() => store.save({ entities: entityRows, links: linkRows }), /лимита 1 МБ/);
assert.equal(storage.values.get('astat-intelligence-map-v1'), before, 'byte overflow must preserve the previous map');

const rawInvalid = JSON.stringify({ entities: tooManyEntities, links: [] });
const corruptStorage = memoryStorage(rawInvalid);
const corruptStore = api.createStore(corruptStorage);
assert.deepEqual(JSON.parse(JSON.stringify(corruptStore.load())), { entities: [], links: [] });
assert.match(corruptStore.issue, /количество сущностей/);
assert.equal(corruptStore.raw, rawInvalid, 'the exact invalid stored value should remain available for recovery export');
assert.throws(() => corruptStore.save({ entities: [], links: [] }), /не загружена/);
assert.equal(corruptStorage.values.get('astat-intelligence-map-v1'), rawInvalid, 'invalid stored data must not be overwritten by ordinary edits');
corruptStore.save({ entities: [one], links: [] }, true);
assert.equal(corruptStore.issue, '', 'an explicitly confirmed restore should clear the recovery warning');
assert.equal(JSON.parse(corruptStorage.values.get('astat-intelligence-map-v1')).entities.length, 1);

const quotaStorage = memoryStorage(before);
quotaStorage.setItem = () => { throw new Error('quota'); };
const quotaStore = api.createStore(quotaStorage);
quotaStore.load();
assert.throws(() => quotaStore.save({ entities: [{ id: 'two', name: 'safe.org' }], links: [] }), /Предыдущие записи не изменены/);
assert.equal(quotaStorage.values.get('astat-intelligence-map-v1'), before, 'a failed browser write must preserve the previous map');
const deniedStorage = { getItem() { throw new Error('denied'); }, setItem() { throw new Error('denied'); } };
const deniedStore = api.createStore(deniedStorage);
assert.deepEqual(JSON.parse(JSON.stringify(deniedStore.load())), { entities: [], links: [] });
assert.match(deniedStore.issue, /запретил доступ/);
assert.throws(() => deniedStore.save({ entities: [], links: [] }), /не загружена/);

assert.equal(api.limits.entities, 500);
assert.equal(api.limits.links, 1500);
assert.equal(api.limits.totalBytes, 1_000_000);

const client = fs.readFileSync('sites/astatradon/src/intelligence/map.js', 'utf8');
const html = fs.readFileSync('sites/astatradon/src/intelligence/index.html', 'utf8');
assert.match(html, /map-storage\.js\?v=20261214-safe-map-storage-r1/);
assert.ok(html.indexOf('map-storage.js') < html.indexOf('map.js?'), 'map storage should load before map actions');
assert.match(client, /mapStore\.save\(next,replaceInvalid\)/);
assert.match(client, /mapStore\.raw!==null/);
assert.match(client, /astat-intelligence-map-recovery\.json/);
assert.match(client, /save\(checked,true\)/, 'confirmed import should recover malformed prior state');
assert.match(client, /save\(\{entities:\[\],links:\[\]\},true\)/, 'confirmed clear should recover malformed prior state');
console.log('PASS intelligence map count and byte limits, atomic saves, damaged-store preservation, and explicit restore');
