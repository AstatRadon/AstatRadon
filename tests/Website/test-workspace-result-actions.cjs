const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const websitePath = path.join(root, 'sites/astatradon/src/workspace/workspace.js');
const serverPath = path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js');
const workspace = fs.readFileSync(websitePath, 'utf8');
const serverWorkspace = fs.readFileSync(serverPath, 'utf8');

assert.equal(serverWorkspace, workspace, 'Website and API Workspace actions must stay in sync');
assert.match(workspace, /Копировать результат/, 'tool dialogs should provide explicit result copying');
assert.match(workspace, /Скачать результат/, 'tool dialogs should provide result export');
assert.match(workspace, /Сохранить заметкой/, 'tool dialogs should offer explicit local investigation saving');
assert.match(workspace, /navigator\.clipboard\.writeText\(result\)/, 'copy action should copy the displayed result');
assert.match(workspace, /new Blob\(\[result\],\{type:'text\/plain;charset=utf-8'\}\)/, 'export should download the exact text result');
assert.match(workspace, /astatInvestigationTools\.upsertNote\(\{title:/, 'save action should use the existing local investigation store');
assert.match(workspace, /Результат длиннее 4 000 символов/, 'oversized results must not be silently truncated when saved');
assert.match(workspace, /clearToolResultActions\(ui\)/, 'old-result actions should be disabled before every run');
assert.match(workspace, /ui\.cancel\.onclick=\(\)=>/, 'tool runs should expose a cancellation action');
assert.match(workspace, /ui\.progress\.hidden=false/, 'tool runs should expose progress while executing');
assert.match(workspace, /enableToolResultActions\(ui,name,result\)/, 'actions should be enabled only after a successful result');
assert.match(workspace, /button\.disabled=true/, 'result actions should begin disabled');
assert.match(workspace, /const visLabels=\{displayName:'Отображаемое имя'/, 'Workspace profile editor should expose the display-name privacy preference');
assert.match(workspace, /input\.checked=p\.visibility\?\.\[input\.dataset\.visibility\]===true/, 'Workspace should load the server-backed profile visibility state');
assert.match(workspace, /visibility\[i\.dataset\.visibility\]=i\.checked/, 'Workspace should persist every exposed visibility preference');

console.log('PASS Workspace copy, export, local-save actions and stale-result guard');
