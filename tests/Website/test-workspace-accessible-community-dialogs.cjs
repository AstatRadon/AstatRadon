const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const root = path.resolve(__dirname, '../..');
const sourcePath = path.join(root, 'sites/astatradon/src/workspace');
const serverPath = path.join(root, 'src/AstatRadon.Server/wwwroot/workspace');
const workspace = fs.readFileSync(path.join(sourcePath, 'workspace.js'), 'utf8');
const dialog = fs.readFileSync(path.join(sourcePath, 'community-dialogs.js'), 'utf8');
const html = fs.readFileSync(path.join(sourcePath, 'index.html'), 'utf8');
const styles = fs.readFileSync(path.join(sourcePath, 'workspace.css'), 'utf8');

for (const filename of ['workspace.js', 'community-dialogs.js', 'index.html', 'workspace.css']) {
  const source = fs.readFileSync(path.join(sourcePath, filename));
  const served = fs.readFileSync(path.join(serverPath, filename));
  if (!source.equals(served)) throw new Error(`Workspace source/server asset mismatch: ${filename}`);
}
if (/(?<![\w$.])(?:prompt|confirm)\s*\(/.test(workspace))
  throw new Error('Workspace community actions must not use blocking native prompt/confirm dialogs.');
for (const [label, pattern] of [
  ['native modal references a unique accessible heading and explicitly labels input', /createElement\('dialog'\)[\s\S]*?setAttribute\('aria-labelledby', `communityActionTitle-\$\{dialogId\}`\)[\s\S]*?heading\.textContent = title[\s\S]*?setAttribute\('aria-describedby', hint\.id\)[\s\S]*?fieldLabel\.textContent = label/],
  ['text entry uses the supplied bounds and native validation', /field\.minLength = minLength[\s\S]*?field\.maxLength = maxLength[\s\S]*?form\.reportValidity\(\)/],
  ['Escape and cancel resolve without submitting and remove temporary values', /resolve\(confirm \? dialog\.returnValue === 'confirm' : dialog\.returnValue === 'submit' \? field\.value : null\)[\s\S]*?dialog\.remove\(\)/],
  ['dialog is modal and focuses the requested field', /dialog\.showModal\(\)[\s\S]*?if \(field\) field\.focus\(\)/],
  ['report reason is bounded to 3–500 characters', /title:'Пожаловаться на сообщение',label:'Причина жалобы'[\s\S]*?minLength:3,maxLength:500/],
  ['edited message is bounded to 4,000 characters', /title:'Изменить сообщение',label:'Текст сообщения'[\s\S]*?minLength:1,maxLength:4000/],
  ['message deletion and user blocking require labelled confirmation', /Сообщение будет удалено из канала[\s\S]*?Снять блокировку с \$\{username\}\?[\s\S]*?Заблокировать/],
  ['Dispatch deletion explains the effect and labels its destructive action', /Удалить публикацию\?[\s\S]*?Официальная публикация будет удалена/],
  ['dialog module loads before Workspace handlers', /community-dialogs\.js\?v=20261215-community-dialogs-r2[\s\S]*?workspace\.js\?v=20261215-community-dialogs-r1/],
]) {
  const source = label.includes('bounded') || label.includes('deletion') ? workspace : label.includes('module') ? html : dialog;
  if (!pattern.test(source)) throw new Error(`Missing accessible Workspace dialog behavior: ${label}`);
}
for (const selector of ['.communityActionDialog::backdrop', '.communityActionDialogActions', '.communityActionDialog :focus-visible']) {
  if (!styles.includes(selector)) throw new Error(`Missing Workspace dialog styling: ${selector}`);
}
class FakeElement {
  constructor(tagName) { this.tagName = tagName; this.children = []; this.listeners = {}; this.attributes = {}; this.open = false; this.valid = true; }
  append(...nodes) { for (const node of nodes) node.parent = this; this.children.push(...nodes); }
  addEventListener(name, callback) { (this.listeners[name] ??= []).push(callback); }
  setAttribute(name, value) { this.attributes[name] = value; }
  remove() { this.removed = true; if (this.parent) this.parent.children = this.parent.children.filter(child => child !== this); }
  showModal() { this.open = true; }
  close(value = '') { this.returnValue = value; this.open = false; for (const callback of this.listeners.close ?? []) callback(); }
  focus() { this.focused = true; }
  reportValidity() { this.validated = true; return this.valid; }
  click() { for (const callback of this.listeners.click ?? []) callback(); }
  find(tagName) { if (this.tagName === tagName) return this; for (const child of this.children) { const result = child.find?.(tagName); if (result) return result; } return null; }
}
function dialogButtons(root) {
  const result = [];
  const visit = node => { if (node.tagName === 'button') result.push(node); for (const child of node.children) visit(child); };
  visit(root);
  return result;
}

(async () => {
  const body = new FakeElement('body');
  const window = {};
  vm.runInNewContext(dialog, { document: { createElement: tag => new FakeElement(tag), body }, window, Promise });
  let pending = window.astatCommunityDialogs.text({ title: 'Изменить сообщение', description: 'Введите новый текст.', label: 'Текст сообщения', initialValue: 'Старый текст', minLength: 1, maxLength: 4000 });
  let modal = body.children.at(-1);
  let textarea = modal.find('textarea');
  if (!modal.open || modal.attributes['aria-labelledby'] !== modal.find('h2').id || modal.attributes['aria-describedby'] !== modal.find('p').id || textarea.value !== 'Старый текст' || textarea.minLength !== 1 || textarea.maxLength !== 4000 || !textarea.focused)
    throw new Error('Workspace text dialog did not open with its label, bounds, initial value, and focus.');
  textarea.value = 'Новый текст';
  modal.find('form').valid = false;
  dialogButtons(modal)[1].click();
  if (!modal.open || !modal.find('form').validated) throw new Error('Invalid Workspace input closed without native validation.');
  modal.find('form').valid = true;
  dialogButtons(modal)[1].click();
  if (await pending !== 'Новый текст' || !modal.removed || body.children.length !== 0)
    throw new Error('Workspace text submission did not return the value and remove the dialog.');

  pending = window.astatCommunityDialogs.text({ title: 'Жалоба', label: 'Причина', minLength: 3, maxLength: 500 });
  modal = body.children.at(-1);
  modal.close(''); // Simulates Escape or another native cancellation path.
  if (await pending !== null || !modal.removed) throw new Error('Workspace text cancellation must return null and remove entered values.');

  pending = window.astatCommunityDialogs.confirm('Удалить сообщение?', 'Сообщение будет удалено.', 'Удалить');
  modal = body.children.at(-1);
  dialogButtons(modal)[0].click();
  if (await pending !== false || !modal.removed) throw new Error('Workspace confirmation cancellation did not resolve safely.');

  pending = window.astatCommunityDialogs.confirm('Удалить сообщение?', 'Сообщение будет удалено.', 'Удалить');
  modal = body.children.at(-1);
  dialogButtons(modal)[1].click();
  if (await pending !== true || !modal.removed || body.children.length !== 0)
    throw new Error('Workspace destructive confirmation did not resolve or clean up.');
  console.log('PASS Workspace community dialogs validate input, focus fields, cancel safely, confirm actions, and clean up');
})().catch(error => { console.error(error); process.exitCode = 1; });
