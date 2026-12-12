const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');

const source = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/support/support.js'), 'utf8');
const formStart = source.indexOf("textarea.placeholder='Ответ…'");
const formEnd = source.indexOf("section.append(form)", formStart);
assert.ok(formStart >= 0 && formEnd > formStart, 'Support reply form should exist');
const form = source.slice(formStart, formEnd);

assert.match(source, /textarea\.required=false;textarea\.maxLength=8000/, 'reply text must be optional so an attachment can be sent by itself');
assert.match(form, /if\(!textarea\.value\.trim\(\)&&!file\.files\[0\]\)throw Error\('Введите ответ или выберите файл\.'\)/,
  'an empty reply without an attachment must still be rejected');
assert.ok(form.indexOf("if(!['txt','log','csv','json'].includes(extension)||selected.size>131072)") <
  form.indexOf("if(textarea.value.trim())await api('/support/tickets/'+ticket.id+'/messages'"),
  'file validation must run before any reply text is submitted');

console.log('PASS Support allows attachment-only replies, rejects empty submissions, and validates files before sending text');
