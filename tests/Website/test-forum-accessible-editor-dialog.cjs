const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const script = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/forum.js'), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/index.html'), 'utf8');
const styles = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/forum.css'), 'utf8');

for (const [label, pattern] of [
  ['native dialog has an accessible heading and labelled form', /<dialog id="forumEditor"[^>]*aria-labelledby="forumEditorTitle"[\s\S]*?<form id="forumEditorForm"[\s\S]*?<h2 id="forumEditorTitle"><\/h2>/],
  ['fields are created with text labels and bounded native validation', /label\.textContent=field\.label[\s\S]*?control\.maxLength=field\.maxLength[\s\S]*?control\.minLength=field\.minLength[\s\S]*?forumEditorForm\.reportValidity\(\)/],
  ['editor supports native Escape and cancel-button closure', /onCancel=\(\)=>forumEditor\.close\('cancel'\)[\s\S]*?forumEditor\.showModal\(\)/],
  ['opening resets the dialog result so Escape cannot reuse a prior submission', /forumEditor\.returnValue=''[\s\S]*?forumEditor\.showModal\(\)/],
  ['editor removes submitted values from the dialog when it closes', /onClose=\(\)=>\{[\s\S]*?forumEditorFields\.replaceChildren\(\)[\s\S]*?forumEditor\.addEventListener\('close',onClose\)/],
  ['topic editing uses one multiline accessible editor', /async function editTopic\(t\)\{const values=await requestForumFields\([\s\S]*?name:'title'[\s\S]*?name:'body'[\s\S]*?name:'tags'/],
  ['reply editing, reports, and moderation use bounded editor fields', /async function editPost[\s\S]*?maxLength:8000[\s\S]*?Причина жалобы \(3–500 символов\)[\s\S]*?maxLength:500[\s\S]*?Причина \(3–500 символов\)/],
  ['moderation deletion explains its effect before confirmation', /label==='Удалить'\?'Удалить тему\?'/],
]) {
  if (!pattern.test(label.startsWith('native dialog') ? html : script))
    throw new Error(`Missing Forum editor behavior: ${label}`);
}
if (/\bprompt\(/.test(script)) throw new Error('Forum editing and reason collection must not use blocking native prompt dialogs.');
for (const selector of ['.forumDialog::backdrop', '.forumDialogActions', '.forumDialog textarea:focus-visible']) {
  if (!styles.includes(selector)) throw new Error(`Missing Forum dialog styling: ${selector}`);
}
console.log('PASS Forum editing, reporting, and moderation reasons use accessible bounded dialogs');
