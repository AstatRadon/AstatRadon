const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../..');
const map = fs.readFileSync(path.join(root, 'sites/astatradon/src/intelligence/map.js'), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/intelligence/index.html'), 'utf8');
const styles = fs.readFileSync(path.join(root, 'sites/astatradon/src/intelligence/map.css'), 'utf8');
const helper = map.split(/\r?\n/).find(line => line.startsWith('function confirmMapAction('));
assert.ok(helper, 'local map confirmation helper must exist');
assert.doesNotMatch(map, /(?:^|[^.$\w])(?:window\.)?confirm\s*\(/, 'local map must not use a blocking browser confirmation');
assert.match(map, /remove\.onclick=async\(\)=>\{if\(!await confirmMapAction\(/, 'entity deletion must use the accessible confirmation dialog');
assert.match(map, /if\(!await confirmMapAction\('Заменить локальную карту'/, 'map replacement must explain its destructive effect');
assert.ok(map.includes("$('#clear').onclick=async()=>{if(!await confirmMapAction('Очистить локальную карту'"), 'clearing all map data must require the accessible confirmation dialog');
assert.match(helper, /aria-labelledby/);
assert.match(helper, /aria-describedby/);
assert.match(html, /map\.js\?v=20261215-accessible-confirm-r1/);
for (const selector of ['.mapConfirmDialog::backdrop', '.mapConfirmActions', '.mapConfirmDialog :focus-visible'])
  assert.ok(styles.includes(selector), `map confirmation dialog must style ${selector}`);

class Element {
  constructor(tagName) { this.tagName = tagName; this.children = []; this.attributes = {}; this.listeners = {}; }
  append(...children) { for (const child of children) child.parent = this; this.children.push(...children); }
  setAttribute(name, value) { this.attributes[name] = value; }
  addEventListener(name, callback) { (this.listeners[name] ??= []).push(callback); }
  showModal() { this.open = true; }
  close(value) { this.returnValue = value; this.open = false; for (const callback of this.listeners.close ?? []) callback(); }
  remove() { this.removed = true; if (this.parent) this.parent.children = this.parent.children.filter(item => item !== this); }
  focus() { this.focused = true; }
}

(async () => {
  const body = new Element('body');
  const context = { document: { createElement: tag => new Element(tag), body, }, Promise };
  vm.createContext(context);
  vm.runInContext(`let mapConfirmSequence=0;\n${helper}`, context);
  let pending = context.confirmMapAction('Очистить карту', 'Удалятся все сведения.', 'Очистить');
  let dialog = body.children[0];
  assert.ok(dialog.open && dialog.attributes['aria-labelledby'] && dialog.attributes['aria-describedby']);
  const [cancel, accept] = dialog.children[2].children;
  assert.ok(cancel.focused, 'initial focus should be placed on the safe cancel action');
  cancel.onclick();
  assert.equal(await pending, false);
  assert.ok(dialog.removed, 'cancel should remove the temporary dialog');

  pending = context.confirmMapAction('Заменить карту', 'Старая карта будет заменена.', 'Заменить');
  dialog = body.children[0];
  dialog.close('cancel');
  assert.equal(await pending, false, 'Escape-like close should resolve as cancellation');

  pending = context.confirmMapAction('Удалить сущность', 'Связи будут удалены.', 'Удалить');
  dialog = body.children[0];
  dialog.children[2].children[1].onclick();
  assert.equal(await pending, true, 'explicit confirmation should resolve true');
  assert.ok(dialog.removed && body.children.length === 0, 'all confirm dialogs should clean up');
  console.log('PASS local map destructive actions use accessible, cancellable confirmations');
})().catch(error => { console.error(error); process.exitCode = 1; });
