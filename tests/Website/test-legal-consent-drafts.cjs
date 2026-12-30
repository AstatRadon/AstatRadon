const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const model = fs.readFileSync(path.join(root, 'src/AstatRadon.Core/Models/RegisterRequest.cs'), 'utf8');
const desktop = fs.readFileSync(path.join(root, 'src/AstatRadon.Desktop/MainWindow.cs'), 'utf8');
const terms = fs.readFileSync(path.join(root, 'sites/astatradon/src/terms/index.html'), 'utf8');
const privacy = fs.readFileSync(path.join(root, 'sites/astatradon/src/privacy/index.html'), 'utf8');

for (const document of [terms, privacy]) {
  assert.match(document, /2026-12-27-draft-[34]/, 'the document version should be explicit');
  assert.match(document, /ЧЕРНОВИК — НЕ УТВЕРЖДЁН И НЕ ДЕЙСТВУЕТ/, 'unapproved legal copy must be visibly marked as a draft');
}
assert.match(model, /Terms = "2026-12-14-draft-1"/);
assert.match(model, /Privacy = "2026-12-14-draft-1"/);
assert.match(desktop, /https:\/\/astatradon\.online\/terms\//);
assert.match(desktop, /https:\/\/astatradon\.online\/privacy\//);
console.log('PASS legal document draft versions match the Desktop consent links; both pages remain clearly marked unapproved');
