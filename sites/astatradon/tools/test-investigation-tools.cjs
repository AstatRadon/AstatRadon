const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { webcrypto } = require('node:crypto');

const values = new Map();
const localStorage = {
  getItem(key) { return values.has(key) ? values.get(key) : null; },
  setItem(key, value) { values.set(key, String(value)); },
};
const context = vm.createContext({ TextEncoder, crypto: webcrypto, localStorage, Date, JSON, Set, Map, Error, String, Number, Array, Object, RegExp });
const source = path.resolve(__dirname, '../src/workspace/investigation-tools.js');
vm.runInContext(fs.readFileSync(source, 'utf8'), context);

function normalized(value) { return JSON.parse(JSON.stringify(value)); }

async function main() {
  const store = context.astatInvestigationTools;
  assert.ok(store, 'investigation tools store should load');
  assert.deepEqual(normalized(store.list()), { version: 1, cases: [], notes: [], entities: [], links: [], events: [] });

  store.upsertCase({ title: 'Initial review', status: 'open', summary: 'Review public references' });
  let local = normalized(store.list());
  const caseId = local.cases[0].id;
  store.upsertNote({ title: 'Source note', body: 'Check the primary record.', caseId });
  assert.equal(normalized(store.list()).notes[0].caseId, caseId);
  assert.throws(() => store.upsertNote({ title: 'Bad reference', body: 'Should fail', caseId: 'missing-case' }), /дело больше не существует/);
  store.upsertCase({ id: caseId, title: 'Initial review', status: 'paused', summary: 'Review public references' });
  assert.equal(normalized(store.list()).cases[0].status, 'paused', 'cases should support persisted status updates');

  const legacyValues = new Map([['astat.local.investigations.v1', JSON.stringify({ version: 1, entities: [], links: [], events: [] })]]);
  const legacyContext = vm.createContext({ TextEncoder, crypto: webcrypto, localStorage: { getItem(key) { return legacyValues.get(key) ?? null; }, setItem(key, value) { legacyValues.set(key, String(value)); } }, Date, JSON, Set, Map, Error, String, Number, Array, Object, RegExp });
  vm.runInContext(fs.readFileSync(source, 'utf8'), legacyContext);
  assert.deepEqual(normalized(legacyContext.astatInvestigationTools.list()), { version: 1, cases: [], notes: [], entities: [], links: [], events: [] }, 'existing v1 browser data should load with additive empty case/note collections');

  store.upsertEntity({ type: 'domain', label: 'example.org', notes: 'Primary domain' });
  store.upsertEntity({ type: 'ip', label: '203.0.113.8' });
  let data = normalized(store.list());
  const [domain, ip] = data.entities;
  store.addLink({ fromId: domain.id, toId: ip.id, label: 'resolved-to', notes: 'Observed in DNS record' });
  store.upsertEvent({ occurredAt: '2026-11-30T12:00', title: 'DNS observation', source: 'Resolver output', notes: 'Manually recorded' });
  data = normalized(store.list());
  assert.equal(data.links.length, 1);
  assert.equal(data.events.length, 1);
  assert.equal(data.links[0].fromId, domain.id);
  assert.equal(data.links[0].toId, ip.id);

  assert.throws(() => store.addLink({ fromId: domain.id, toId: domain.id, label: 'self' }), /разные сущности/);
  assert.throws(() => store.addLink({ fromId: domain.id, toId: ip.id, label: 'resolved-to' }), /уже добавлена/);
  assert.throws(() => store.upsertEvent({ occurredAt: 'not-a-date', title: 'Bad date' }), /корректные дату/);

  const backup = normalized(store.list());
  store.upsertEntity({ id: domain.id, type: 'domain', label: 'changed-local.org' });
  store.mergeBackup(backup);
  data = normalized(store.list());
  assert.equal(data.entities.find(item => item.id === domain.id).label, 'changed-local.org', 'merge import must preserve current same-ID local records');
  assert.equal(data.entities.length, 2);
  assert.equal(data.links.length, 1);
  assert.equal(data.events.length, 1);

  const olderBackup = structuredClone(backup); delete olderBackup.cases; delete olderBackup.notes;
  store.mergeBackup(olderBackup);
  assert.equal(normalized(store.list()).cases.length, 1, 'older version 1 backup imports must preserve current case data');

  const invalid = structuredClone(backup); invalid.entities[0].label = 'x'.repeat(1000);
  assert.throws(() => store.mergeBackup(invalid), /некорректная сущность/);
  assert.equal(normalized(store.list()).entities.length, 2, 'invalid import must not change local data');
  store.removeCase(caseId);
  data = normalized(store.list());
  assert.equal(data.cases.length, 0);
  assert.equal(data.notes.length, 1, 'removing a case must preserve its notes');
  assert.equal(data.notes[0].caseId, '', 'notes are detached when their case is removed');
  store.removeEntity(ip.id);
  data = normalized(store.list());
  assert.equal(data.entities.length, 1);
  assert.equal(data.links.length, 0, 'removing an entity should remove only linked edges');
  assert.equal(data.events.length, 1);

  const ui = fs.readFileSync(path.resolve(__dirname, '../src/workspace/investigation-tools-ui.js'), 'utf8');
  for (const name of ['Case Manager', 'Research Notes', 'Entity Manager', 'Timeline Builder', 'Link Graph']) assert.match(ui, new RegExp(name.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')), `${name} should be wired into Workspace`);
  assert.match(ui, /экспорт локальной копии/i);
  assert.match(ui, /Объединить копию/);
  assert.match(ui, /svg\.setAttribute\('viewBox'/, 'Link Graph should render a vector graph');
  assert.match(ui, /локальные данные и JSON-резервные копии не зашифрованы/i, 'Workspace should disclose that local records and JSON copies are unencrypted');
  const workspace = fs.readFileSync(path.resolve(__dirname, '../src/workspace/workspace.js'), 'utf8');
  for (const name of ['Case Manager', 'Research Notes', 'Link Graph', 'Timeline Builder', 'Entity Manager']) assert.match(workspace, new RegExp(`\\['${name}',[^\\]]*,'Ready'\\]`), `${name} should be enabled in the catalog`);
  const serverWorkspaceRoot = path.resolve(__dirname, '../../../src/AstatRadon.Server/wwwroot/workspace');
  const serverWorkspace = fs.readFileSync(path.join(serverWorkspaceRoot, 'workspace.js'), 'utf8');
  for (const name of ['Case Manager', 'Research Notes', 'Link Graph', 'Timeline Builder', 'Entity Manager']) assert.match(serverWorkspace, new RegExp(`\\['${name}',[^\\]]*,'Ready'\\]`), `API-served ${name} should be enabled in the catalog`);
  for (const asset of ['investigation-tools.js', 'investigation-tools-ui.js']) assert.ok(fs.existsSync(path.join(serverWorkspaceRoot, asset)), `API-served Workspace should include ${asset}`);
  for (const asset of ['investigation-tools.js', 'investigation-tools-ui.js']) assert.equal(fs.readFileSync(path.join(serverWorkspaceRoot, asset), 'utf8'), fs.readFileSync(path.resolve(__dirname, `../src/workspace/${asset}`), 'utf8'), `API-served ${asset} should match the Website source`);
  assert.ok(fs.existsSync(path.resolve(serverWorkspaceRoot, '../localization/ru-RU.js')), 'API-served Russian localization bundle should exist');
  const html = fs.readFileSync(path.resolve(__dirname, '../src/workspace/index.html'), 'utf8');
  assert.ok(html.indexOf('src="investigation-tools.js') < html.indexOf('src="workspace.js'), 'local data store should load before catalog actions');
  assert.match(html, /src="investigation-tools-ui\.js[^>]+defer>/, 'investigation UI wrapper should load after the Workspace tools');
  assert.doesNotMatch(fs.readFileSync(source, 'utf8'), /\bfetch\s*\(/, 'investigation record storage must not make network requests');
  console.log('PASS Workspace cases, research notes, entities, links, timeline, legacy data compatibility, and non-destructive backup merge');
}

main().catch(error => { console.error(error); process.exitCode = 1; });
