const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const root = path.resolve(__dirname, '../..');
const sourcePath = path.join(root, 'sites/astatradon/src/control');
const serverPath = path.join(root, 'src/AstatRadon.Server/wwwroot/control');
const control = fs.readFileSync(path.join(sourcePath, 'control.js'), 'utf8');
const dialog = fs.readFileSync(path.join(sourcePath, 'action-dialogs.js'), 'utf8');
const html = fs.readFileSync(path.join(sourcePath, 'index.html'), 'utf8');
const styles = fs.readFileSync(path.join(sourcePath, 'control.css'), 'utf8');

for (const filename of ['control.js', 'action-dialogs.js', 'index.html', 'control.css']) {
  if (!fs.readFileSync(path.join(sourcePath, filename)).equals(fs.readFileSync(path.join(serverPath, filename))))
    throw new Error(`Control Center source/server asset mismatch: ${filename}`);
}
if (/(?:^|[^.$\w])(?:window\.)?(?:prompt|confirm)\s*\(/.test(control)) throw new Error('Control Center must not use blocking native prompt or confirmation dialogs.');
for (const [label, pattern, source] of [
  ['native dialog uses unique accessible title and description IDs', /setAttribute\('aria-labelledby', heading\.id\)[\s\S]*?setAttribute\('aria-describedby', hint\.id\)/, dialog],
  ['reasons use the server limit and multiline fields', /minLength:3,maxLength:500,type:'textarea'/, control],
  ['reauthentication requests password and MFA proof', /window\.astatControlDialogs\.reauthentication\([\s\S]*?credentials\.totpCode/, control],
  ['password helper renders a password input', /password: options => openDialog\(\{ \.\.\.options, type: 'password' \}\)/, dialog],
  ['account deletion requires exact bounded username and password confirmation', /Введите username \$\{user\.userName\}[\s\S]*?maxLength:32/ , control],
  ['dialog script loads before privileged action handlers', /action-dialogs\.js\?v=20261218-admin-reauth-r6[\s\S]*?control\.js\?v=20261218-admin-reauth-r6/, html],
]) if (!pattern.test(source)) throw new Error(`Missing Control Center dialog behavior: ${label}`);
for (const selector of ['.controlActionDialog::backdrop', '.controlActionDialogActions', '.controlActionDialog :focus-visible'])
  if (!styles.includes(selector)) throw new Error(`Missing Control Center dialog styling: ${selector}`);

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
  submit() {
    const event = { defaultPrevented: false, preventDefault() { this.defaultPrevented = true; } };
    for (const callback of this.listeners.submit ?? []) callback(event);
    return event;
  }
  click() {
    for (const callback of this.listeners.click ?? []) callback();
    if (this.tagName === 'button' && this.type === 'submit') {
      let form = this.parent;
      while (form && form.tagName !== 'form') form = form.parent;
      form?.submit();
    }
  }
  find(tagName) { if (this.tagName === tagName) return this; for (const child of this.children) { const result = child.find?.(tagName); if (result) return result; } return null; }
}
function buttons(root) { const result = []; const visit = node => { if (node.tagName === 'button') result.push(node); for (const child of node.children) visit(child); }; visit(root); return result; }

(async () => {
  const body = new FakeElement('body');
  const window = {};
  vm.runInNewContext(dialog, { document: { createElement: tag => new FakeElement(tag), body }, window, Promise });
  let pending = window.astatControlDialogs.password({ title: 'Проверка', label: 'Пароль', minLength: 1, maxLength: 256 });
  let modal = body.children.at(-1);
  const password = modal.find('input');
  if (!modal.open || password.type !== 'password' || password.maxLength !== 256 || !password.focused)
    throw new Error('Control Center reauthentication dialog did not open with a focused bounded password field.');
  password.value = 'temporary-password';
  buttons(modal)[1].click();
  if (await pending !== 'temporary-password' || password.value !== '' || !modal.removed)
    throw new Error('Control Center password value was not returned once and cleared on close.');

  pending = window.astatControlDialogs.text({ title: 'Причина', label: 'Введите причину', minLength: 3, maxLength: 500 });
  modal = body.children.at(-1);
  const reason = modal.find('input');
  const reasonForm = modal.find('form');
  reason.value = 'ок';
  reasonForm.valid = false;
  const invalidSubmit = reasonForm.submit();
  if (!invalidSubmit.defaultPrevented || !modal.open || !reasonForm.validated)
    throw new Error('Invalid modal submission was not prevented and kept open for correction.');
  reason.value = 'ошибка';
  reasonForm.valid = true;
  const enterSubmit = reasonForm.submit();
  if (!enterSubmit.defaultPrevented || await pending !== 'ошибка' || !modal.removed)
    throw new Error('Enter submission did not validate, stay in the dialog, and return the reason safely.');

  pending = window.astatControlDialogs.confirm('Удалить аккаунт?', 'Это действие необратимо.', 'Удалить');
  modal = body.children.at(-1);
  buttons(modal)[0].click();
  if (await pending !== false || !modal.removed) throw new Error('Control Center confirmation cancel did not resolve safely.');

  pending = window.astatControlDialogs.confirm('Удалить аккаунт?', 'Это действие необратимо.', 'Удалить');
  modal = body.children.at(-1);
  buttons(modal)[1].click();
  if (await pending !== true || !modal.removed || body.children.length !== 0)
    throw new Error('Control Center explicit confirmation did not resolve or clean up.');
  console.log('PASS Control Center action dialogs validate, reauthenticate, confirm, and clear sensitive values');
})().catch(error => { console.error(error); process.exitCode = 1; });
