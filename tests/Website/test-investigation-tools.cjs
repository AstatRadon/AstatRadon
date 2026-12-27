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
const source = path.resolve(__dirname, '../../sites/astatradon/src/workspace/investigation-tools.js');
vm.runInContext(fs.readFileSync(source, 'utf8'), context);

function normalized(value) { return JSON.parse(JSON.stringify(value)); }

async function main() {
  const store = context.astatInvestigationTools;
  assert.ok(store, 'investigation tools store should load');
  assert.deepEqual(normalized(store.list()), { version: 1, cases: [], notes: [], entities: [], links: [], events: [] });

  store.upsertCase({ title: 'DNS review', summary: 'Track verified observations.' });
  let data = normalized(store.list());
  const caseId = data.cases[0].id;
  store.upsertNote({ title: 'Initial note', body: 'Keep source provenance.', caseId });
  data = normalized(store.list());
  assert.equal(data.notes[0].caseId, caseId, 'notes should link to an existing case');

  store.upsertEntity({ type: 'domain', label: 'example.org', notes: 'Primary domain' });
  store.upsertEntity({ type: 'ip', label: '203.0.113.8' });
  data = normalized(store.list());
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
  assert.equal(data.cases.length, 1);
  assert.equal(data.notes.length, 1);
  assert.equal(data.links.length, 1);
  assert.equal(data.events.length, 1);

  const invalid = structuredClone(backup); invalid.entities[0].label = 'x'.repeat(1000);
  assert.throws(() => store.mergeBackup(invalid), /некорректная сущность/);
  assert.equal(normalized(store.list()).entities.length, 2, 'invalid import must not change local data');
  store.removeCase(caseId);
  data = normalized(store.list());
  assert.equal(data.cases.length, 0);
  assert.equal(data.notes.length, 1);
  assert.equal(data.notes[0].caseId, '', 'removing a case should preserve and detach its notes');
  store.removeNote(data.notes[0].id);
  assert.equal(normalized(store.list()).notes.length, 0);
  store.removeEntity(ip.id);
  data = normalized(store.list());
  assert.equal(data.entities.length, 1);
  assert.equal(data.links.length, 0, 'removing an entity should remove only linked edges');
  assert.equal(data.events.length, 1);

  for (let index = 0; index < store.limits.cases; index++) {
    store.upsertCase({ title: `Preserved case ${index}` });
  }
  const beforeOverflowImport = values.get('astat.local.investigations.v1');
  const overflowCase = {
    id: 'f0000000-0000-4000-8000-000000000001', title: 'Imported overflow', status: 'open', summary: '',
    createdAt: '2026-12-14T00:00:00.000Z', updatedAt: '2026-12-14T00:00:00.000Z',
  };
  assert.throws(() => store.mergeBackup({ version: 1, cases: [overflowCase], notes: [], entities: [], links: [], events: [] }),
    /Импорт превысит допустимое количество локальных записей/,
    'merging an additional case beyond the local count limit should be rejected');
  assert.equal(values.get('astat.local.investigations.v1'), beforeOverflowImport,
    'a rejected over-limit merge must leave all previously saved local records byte-for-byte unchanged');

  const ui = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/workspace/investigation-tools-ui.js'), 'utf8');
  for (const name of ['Entity Manager', 'Timeline Builder', 'Link Graph']) assert.match(ui, new RegExp(name.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')), `${name} should be wired into Workspace`);
  assert.match(ui, /function localDialog\(title, description\)/, 'Workspace tools should use the shared native dialog');
  assert.match(ui, /dialog\.setAttribute\('aria-labelledby', heading\.id\)/, 'Tool dialog should expose its title to assistive technology');
  assert.match(ui, /dialog\.setAttribute\('aria-describedby', hint\.id\)/, 'Tool dialog should expose its privacy and purpose description');
  assert.match(ui, /dialog\.showModal\(\);\s*heading\.focus\(\)/, 'Opening a tool dialog should focus its named heading');
  assert.match(ui, /function confirmLocalDeletion\(message\)/, 'Local record deletion should use an in-app confirmation dialog');
  assert.match(ui, /aria-labelledby/, 'Deletion dialog should have an accessible title');
  assert.match(ui, /aria-describedby/, 'Deletion dialog should describe the action');
  assert.doesNotMatch(ui, /\bconfirm\(/, 'Local record deletion should not use browser-native confirmation');
  for (const action of ['removeCase', 'removeNote', 'removeEntity', 'removeEvent', 'removeLink'])
    assert.match(ui, new RegExp(`await confirmLocalDeletion\\([\\s\\S]{0,180}?${action}`), `${action} should wait for explicit confirmation`);
  assert.match(ui, /экспорт локальной копии/i);
  assert.match(ui, /Объединить копию/);
  assert.match(ui, /svg\.setAttribute\('viewBox'/, 'Link Graph should render a vector graph');
  assert.match(ui, /не зашифрованы/, 'backup export should disclose that JSON copies are unencrypted');
  const workspace = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/workspace/workspace.js'), 'utf8');
  const recordBranch = workspace.match(/else if\(name==='Case Manager'\|\|name==='Research Notes'\)\{([\s\S]*?)\}else if\(name==='Evidence Vault'\)/);
  assert.ok(recordBranch, 'Case Manager and Research Notes should have a local record handler');
  const runRecordTool = new Function('name', 'v', 'localStorage', `let result='';${recordBranch[1]};return result;`);
  const isolatedValues = new Map([['astat.local.cases', JSON.stringify([{ text: 'existing case' }])]]);
  const isolatedStorage = {
    getItem(key) { return isolatedValues.has(key) ? isolatedValues.get(key) : null; },
    setItem(key, value) { isolatedValues.set(key, String(value)); },
  };
  const caseResult = JSON.parse(runRecordTool('Case Manager', 'new case', isolatedStorage));
  const notesResult = JSON.parse(runRecordTool('Research Notes', 'new note', isolatedStorage));
  assert.deepEqual(caseResult.map(item => item.text), ['existing case', 'new case'], 'existing case records should remain available');
  assert.deepEqual(notesResult.map(item => item.text), ['new note'], 'new research notes should not include case records');
  assert.deepEqual(JSON.parse(isolatedValues.get('astat.local.cases')).map(item => item.text), ['existing case', 'new case']);
  assert.deepEqual(JSON.parse(isolatedValues.get('astat.local.research-notes')).map(item => item.text), ['new note']);
  const maxCases = Array.from({ length: 1000 }, (_, index) => ({ text: 'case ' + index }));
  isolatedValues.set('astat.local.cases', JSON.stringify(maxCases));
  const beforeCountLimit = isolatedValues.get('astat.local.cases');
  assert.throws(() => runRecordTool('Case Manager', 'must not be saved', isolatedStorage), /не больше 1000 локальных записей/);
  assert.equal(isolatedValues.get('astat.local.cases'), beforeCountLimit, 'count limit must preserve the existing local records');
  const nearByteLimit = [];
  while (new TextEncoder().encode(JSON.stringify(nearByteLimit)).length < 999000) nearByteLimit.push({ text: 'x'.repeat(1000), createdAt: '2026-12-14T00:00:00.000Z' });
  assert.ok(nearByteLimit.length < 1000, 'byte-limit fixture must remain below the record-count cap');
  isolatedValues.set('astat.local.research-notes', JSON.stringify(nearByteLimit));
  const beforeByteLimit = isolatedValues.get('astat.local.research-notes');
  assert.throws(() => runRecordTool('Research Notes', 'y'.repeat(2000), isolatedStorage), /лимита 1 МБ/);
  assert.equal(isolatedValues.get('astat.local.research-notes'), beforeByteLimit, 'byte limit must preserve the existing local records');
  assert.throws(() => runRecordTool('Research Notes', 'y'.repeat(2001), isolatedStorage), /ограничена 2000 символами/);
  assert.equal(isolatedValues.get('astat.local.research-notes'), beforeByteLimit, 'per-entry limit must preserve the existing local records');
  for (const name of ['Link Graph', 'Timeline Builder', 'Entity Manager']) assert.match(workspace, new RegExp(`\\['${name}',[^\\]]*,'Ready'\\]`), `${name} should be enabled in the catalog`);
  const serverWorkspaceRoot = path.resolve(__dirname, '../../src/AstatRadon.Server/wwwroot/workspace');
  const serverWorkspace = fs.readFileSync(path.join(serverWorkspaceRoot, 'workspace.js'), 'utf8');
  assert.equal(serverWorkspace, workspace, 'API-served tool catalog should match canonical Website source');
  for (const name of ['Link Graph', 'Timeline Builder', 'Entity Manager']) assert.match(serverWorkspace, new RegExp(`\\['${name}',[^\\]]*,'Ready'\\]`), `API-served ${name} should be enabled in the catalog`);
  for (const asset of ['investigation-tools.js', 'investigation-tools-ui.js']) assert.ok(fs.existsSync(path.join(serverWorkspaceRoot, asset)), `API-served Workspace should include ${asset}`);
  assert.equal(fs.readFileSync(path.join(serverWorkspaceRoot, 'investigation-tools-ui.js'), 'utf8'), ui, 'API-served tool dialogs should match the Website source');
  assert.ok(fs.existsSync(path.resolve(serverWorkspaceRoot, '../localization/ru-RU.js')), 'API-served Russian localization bundle should exist');
  const html = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/workspace/index.html'), 'utf8');
  assert.equal(fs.readFileSync(path.join(serverWorkspaceRoot, 'index.html'), 'utf8'), html,
    'API-served Workspace HTML should match canonical Website source');
  assert.match(html, /workspace\.js\?v=20261215-dispatch-loading-r1/, 'Workspace script cache key should change when the script is updated');
  assert.match(html, /investigation-tools-ui\.js\?v=20261215-error-notice-r1/, 'Workspace should load the updated accessible tool dialog');
  assert.doesNotMatch(ui, /\balert\s*\(/, 'investigation tool errors must not block behind a native browser alert');
  assert.match(ui, /notice\.setAttribute\('role', 'alert'\)[\s\S]*?notice\.textContent = error\.message/, 'fallback tool errors should be announced safely as text');
  assert.ok(html.indexOf('src="investigation-tools.js') < html.indexOf('src="workspace.js'), 'local data store should load before catalog actions');
  assert.match(html, /src="investigation-tools-ui\.js[^>]+defer>/, 'investigation UI wrapper should load after the Workspace tools');
  assert.doesNotMatch(fs.readFileSync(source, 'utf8'), /\bfetch\s*\(/, 'investigation record storage must not make network requests');
  const deletionDialogSource = ui.match(/(let deletionDialogSequence = 0;[\s\S]*?)\n  function renderCaseManager\(/);
  assert.ok(deletionDialogSource, 'deletion confirmation implementation should be available for behavioral checks');
  class DialogElement {
    constructor(tag) { this.tagName = tag; this.children = []; this.attributes = new Map(); this.listeners = new Map(); this.style = {}; this.open = false; this.removed = false; }
    append(...items) { this.children.push(...items); }
    setAttribute(name, value) { this.attributes.set(name, value); }
    addEventListener(name, listener) { this.listeners.set(name, listener); }
    showModal() { this.open = true; }
    focus() { document.activeElement = this; }
    close(value = '') { this.returnValue = value; this.open = false; this.listeners.get('close')?.(); }
    remove() { this.removed = true; document.body.children = document.body.children.filter(item => item !== this); }
  }
  const document = { body: { children: [], append(item) { this.children.push(item); } }, activeElement: null, createElement(tag) { return new DialogElement(tag); } };
  const make = (tag, text, className) => { const element = document.createElement(tag); if (text !== undefined) element.textContent = text; if (className) element.className = className; return element; };
  const actionButton = (label, action, className = 'secondary') => { const button = make('button', label, className); button.type = 'button'; button.onclick = action; return button; };
  const getConfirm = new Function('document', 'make', 'actionButton', `${deletionDialogSource[1]}; return confirmLocalDeletion;`);
  const confirmLocalDeletion = getConfirm(document, make, actionButton);
  const cancelled = confirmLocalDeletion('Удалить локальную запись?');
  const cancelDialog = document.body.children.at(-1), cancelActions = cancelDialog.children[2];
  assert.equal(document.activeElement, cancelActions.children[0], 'Cancel should receive initial keyboard focus');
  assert.equal(cancelDialog.attributes.get('aria-labelledby'), cancelDialog.children[0].id, 'dialog title should be programmatically named');
  assert.equal(cancelDialog.attributes.get('aria-describedby'), cancelDialog.children[1].id, 'dialog description should be programmatically associated');
  cancelActions.children[0].onclick();
  assert.equal(await cancelled, false, 'Cancel must deny deletion');
  assert.equal(cancelDialog.removed, true, 'cancelled dialog should be removed');
  const confirmed = confirmLocalDeletion('Удалить локальную запись?');
  const confirmDialog = document.body.children.at(-1);
  confirmDialog.children[2].children[1].onclick();
  assert.equal(await confirmed, true, 'explicit Delete must authorize deletion');
  const escaped = confirmLocalDeletion('Удалить локальную запись?');
  const escapeDialog = document.body.children.at(-1);
  escapeDialog.close();
  assert.equal(await escaped, false, 'native Escape close must deny deletion');
  const outsideClick = confirmLocalDeletion('Удалить локальную запись?');
  const outsideDialog = document.body.children.at(-1);
  outsideDialog.listeners.get('click')({ target: outsideDialog });
  assert.equal(await outsideClick, false, 'outside click must deny deletion');
  console.log('PASS Workspace cases, notes, entities, links, timeline, cascades, and non-destructive backup merge');
}

main().catch(error => { console.error(error); process.exitCode = 1; });
