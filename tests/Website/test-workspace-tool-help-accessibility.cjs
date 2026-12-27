const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../..');
const sourceDir = path.join(root, 'sites/astatradon/src/workspace');
const serverDir = path.join(root, 'src/AstatRadon.Server/wwwroot/workspace');
const script = fs.readFileSync(path.join(sourceDir, 'workspace.js'), 'utf8');
const html = fs.readFileSync(path.join(sourceDir, 'index.html'), 'utf8');
const fn = script.slice(script.indexOf('let toolHelpSequence='), script.indexOf('function renderToolsCatalog('));
assert.ok(fn.includes('function showToolHelp('), 'Arsenal tool help handler must exist');
assert.match(fn, /setAttribute\('aria-labelledby',h\.id\)/, 'Help dialog must have a programmatic title');
assert.match(fn, /setAttribute\('aria-describedby',summary\.id\)/, 'Help dialog must expose its purpose');
assert.match(fn, /summary\.textContent=purpose/, 'Tool purpose must render as text');
assert.match(fn, /showModal\(\);close\.focus\(\)/, 'Initial focus must move into the modal');
assert.match(html, /workspace\.js\?v=20261215-dispatch-loading-r1/, 'Workspace cache key must change with the script');
for (const name of ['workspace.js', 'index.html'])
  assert.deepEqual(fs.readFileSync(path.join(sourceDir, name)), fs.readFileSync(path.join(serverDir, name)), `${name} must match API-served Workspace`);

class Element {
  constructor(tagName) { this.tagName = tagName; this.children = []; this.attributes = {}; this.listeners = {}; this.style = {}; }
  append(...children) { for (const child of children) child.parent = this; this.children.push(...children); }
  setAttribute(name, value) { this.attributes[name] = value; }
  addEventListener(name, callback) { (this.listeners[name] ??= []).push(callback); }
  showModal() { this.open = true; }
  close() { this.open = false; for (const callback of this.listeners.close ?? []) callback(); }
  remove() { this.removed = true; if (this.parent) this.parent.children = this.parent.children.filter(item => item !== this); }
  focus() { this.focused = true; }
  find(tagName) { if (this.tagName === tagName) return this; for (const child of this.children) { const result = child.find?.(tagName); if (result) return result; } return null; }
}

const body = new Element('body');
const context = {
  document: { createElement: tag => new Element(tag), body },
  displayTool: value => value,
  displayCategory: value => value,
  availabilityLabel: value => value,
  toolGuidance: {},
  window: {},
};
vm.createContext(context);
vm.runInContext(fn, context);
for (let index = 1; index <= 2; index++) {
  context.showToolHelp('OSINT', '<img src=x>', '<svg onload=alert(1)>', 'Coming Soon');
  const dialog = body.children.at(-1);
  assert.ok(dialog.open, 'Tool help should open modally');
  assert.equal(dialog.attributes['aria-labelledby'], `workspaceToolHelpTitle-${index}`);
  assert.equal(dialog.attributes['aria-describedby'], `workspaceToolHelpDescription-${index}`);
  assert.equal(dialog.find('h2').textContent, '<img src=x>');
  assert.ok(dialog.children.some(child => child.textContent === '<svg onload=alert(1)>'), 'Untrusted purpose must remain literal text');
  const close = dialog.children.find(child => child.tagName === 'button');
  assert.ok(close.focused, 'Initial focus must land on the close button');
  close.onclick();
  assert.ok(dialog.removed, 'Closing help should remove its modal');
}
assert.equal(body.children.length, 0, 'Closed help dialogs must leave no orphan nodes');
console.log('PASS Workspace Arsenal help is accessible, text-safe, and cleans up');
