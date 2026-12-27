const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../..');
const source = path.join(root, 'sites/astatradon/src/workspace');
const server = path.join(root, 'src/AstatRadon.Server/wwwroot/workspace');
const script = fs.readFileSync(path.join(source, 'workspace.js'), 'utf8');
const html = fs.readFileSync(path.join(source, 'index.html'), 'utf8');
const css = fs.readFileSync(path.join(source, 'workspace.css'), 'utf8');
const profileFunction = script.split(/\r?\n/).find(line => line.startsWith('async function showProfile('));
assert.ok(profileFunction, 'Workspace profile preview handler must exist');
assert.doesNotMatch(profileFunction, /\balert\s*\(/, 'profile preview must not use a blocking browser alert');
assert.match(profileFunction, /setAttribute\('aria-labelledby',heading\.id\)/, 'profile preview dialog must have an accessible name');
assert.match(profileFunction, /about\.textContent=p\.about/, 'server-provided biography must render as text');
assert.match(profileFunction, /displayRole\(p\.role\)/, 'profile role must use the localized role label');
assert.match(html, /workspace\.js\?v=20261215-dispatch-loading-r1/, 'Workspace script cache key must be refreshed');
for (const selector of ['.profilePreviewDialog dl', '.profilePreviewDialog dt', '.communityActionDialog :focus-visible'])
  assert.ok(css.includes(selector), `profile preview must style ${selector}`);
for (const filename of ['workspace.js', 'workspace.css', 'index.html'])
  assert.deepEqual(fs.readFileSync(path.join(source, filename)), fs.readFileSync(path.join(server, filename)), `${filename} must match the API-served copy`);

class Element {
  constructor(tagName) { this.tagName = tagName; this.children = []; this.attributes = {}; this.listeners = {}; }
  append(...children) { for (const child of children) child.parent = this; this.children.push(...children); }
  setAttribute(name, value) { this.attributes[name] = value; }
  addEventListener(name, callback) { (this.listeners[name] ??= []).push(callback); }
  showModal() { this.open = true; }
  close() { this.open = false; for (const callback of this.listeners.close ?? []) callback(); }
  remove() { this.removed = true; if (this.parent) this.parent.children = this.parent.children.filter(item => item !== this); }
  focus() { this.focused = true; }
  find(tagName) { if (this.tagName === tagName) return this; for (const child of this.children) { const result = child.find?.(tagName); if (result) return result; } return null; }
}

(async () => {
  const body = new Element('body');
  const context = {
    document: { createElement: tag => new Element(tag), body },
    api: async route => { assert.equal(route, '/profiles/name'); return { username: 'name', displayName: '<b>Имя</b>', astatId: 7, role: 'Member', about: '<img src=x onerror=alert(1)>' }; },
    displayRole: role => role === 'Member' ? 'Участник' : role,
    toast: message => { throw new Error(message); },
    encodeURIComponent,
  };
  vm.createContext(context);
  vm.runInContext(`let profilePreviewSequence=0;\n${profileFunction}`, context);
  await context.showProfile('name');
  const dialog = body.children[0];
  assert.ok(dialog.open, 'profile preview should open modally');
  assert.equal(dialog.attributes['aria-labelledby'], 'workspaceProfileTitle-1');
  assert.equal(dialog.find('h2').textContent, '<b>Имя</b>');
  assert.ok(dialog.children.some(child => child.textContent === '<img src=x onerror=alert(1)>'), 'profile biography must remain literal text');
  const close = dialog.children.find(child => child.tagName === 'button');
  assert.ok(close.focused, 'initial keyboard focus should land on the close button');
  close.onclick();
  assert.ok(dialog.removed && body.children.length === 0, 'closing the profile preview should remove its dialog');
  console.log('PASS Workspace profile preview is accessible, text-safe, localized, and cleans up on close');
})().catch(error => { console.error(error); process.exitCode = 1; });
