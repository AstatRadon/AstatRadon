const fs = require('node:fs');
const path = require('node:path');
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
  ['native modal has an accessible heading and explicit text label', /createElement\('dialog'\)[\s\S]*?setAttribute\('aria-labelledby', 'communityActionTitle'\)[\s\S]*?heading\.textContent = title[\s\S]*?fieldLabel\.textContent = label/],
  ['text entry uses the supplied bounds and native validation', /field\.minLength = minLength[\s\S]*?field\.maxLength = maxLength[\s\S]*?form\.reportValidity\(\)/],
  ['Escape and cancel resolve without submitting and remove temporary values', /resolve\(confirm \? dialog\.returnValue === 'confirm' : dialog\.returnValue === 'submit' \? field\.value : null\)[\s\S]*?dialog\.remove\(\)/],
  ['dialog is modal and focuses the requested field', /dialog\.showModal\(\)[\s\S]*?if \(field\) field\.focus\(\)/],
  ['report reason is bounded to 3–500 characters', /title:'Пожаловаться на сообщение',label:'Причина жалобы'[\s\S]*?minLength:3,maxLength:500/],
  ['edited message is bounded to 4,000 characters', /title:'Изменить сообщение',label:'Текст сообщения'[\s\S]*?minLength:1,maxLength:4000/],
  ['message deletion and user blocking require labelled confirmation', /Сообщение будет удалено из канала[\s\S]*?Снять блокировку с \$\{username\}\?[\s\S]*?Заблокировать/],
  ['Dispatch deletion explains the effect and labels its destructive action', /Удалить публикацию\?[\s\S]*?Официальная публикация будет удалена/],
  ['dialog module loads before Workspace handlers', /community-dialogs\.js[\s\S]*?workspace\.js\?v=20261215-community-dialogs-r1/],
]) {
  const source = label.includes('bounded') || label.includes('deletion') ? workspace : label.includes('module') ? html : dialog;
  if (!pattern.test(source)) throw new Error(`Missing accessible Workspace dialog behavior: ${label}`);
}
for (const selector of ['.communityActionDialog::backdrop', '.communityActionDialogActions', '.communityActionDialog :focus-visible']) {
  if (!styles.includes(selector)) throw new Error(`Missing Workspace dialog styling: ${selector}`);
}
console.log('PASS Workspace community editing, reporting, blocking, and deletion use accessible dialogs');
