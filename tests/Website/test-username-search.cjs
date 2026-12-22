const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const workspace = fs.readFileSync(
  path.resolve(__dirname, '../../sites/astatradon/src/workspace/workspace.js'),
  'utf8',
);

assert.match(
  workspace,
  /\['Username Research','Публичный поиск профилей по ссылкам; отправка только после выбора источника\.','Ready'\]/,
  'Username Research should be available as a manual public search helper',
);

const start = workspace.indexOf("if(name==='Username Research'){");
const end = workspace.indexOf("else if(name==='Domain Intelligence')", start);
assert.ok(start >= 0 && end > start, 'Username Research should have an execution branch');
const branch = workspace.slice(start, end);
assert.match(branch, /v\.length>80/, 'search input should be bounded');
assert.match(branch, /URLSearchParams/, 'search terms should be query-encoded');
assert.match(branch, /github\.com\/search/);
assert.match(branch, /gitlab\.com\/search/);
assert.match(branch, /reddit\.com\/search/);
assert.match(branch, /AstatRadon не запрашивает профили и не проверяет совпадения/);
assert.match(workspace, /'Username Research':\{[^}]*при нажатии на ссылку запрос и имя пользователя получает выбранная площадка/i,
  'privacy guidance should disclose the destination before a user opens a provider');
assert.match(branch, /link\.target='_blank'/);
assert.match(branch, /link\.rel='noopener noreferrer'/);
assert.doesNotMatch(branch, /fetch\(/, 'the tool must not automatically transmit the username');

console.log('PASS Username Research safely prepares opt-in public search links');
