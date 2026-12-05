const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const workspacePath = path.join(root, 'sites/astatradon/src/workspace/workspace.js');
const htmlPath = path.join(root, 'sites/astatradon/src/workspace/index.html');
const source = fs.readFileSync(workspacePath, 'utf8');
const html = fs.readFileSync(htmlPath, 'utf8');
const toolsJs = fs.readFileSync(path.join(root, 'sites/astatradon/src/tools/tools.js'), 'utf8');
const toolsHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/tools/index.html'), 'utf8');
const catalogIndex = source.indexOf('const catalog={');
const rendererIndex = source.indexOf("function renderToolsCatalog(filter='')");
const firstRenderIndex = source.indexOf('renderTools();');

assert.ok(catalogIndex >= 0 && rendererIndex > catalogIndex, 'Arsenal catalog renderer should follow its data');
assert.ok(firstRenderIndex > catalogIndex, 'Arsenal should not render before the catalog is initialized');
assert.match(source, /function renderTools\(filter=''\)\{renderToolsCatalog\(filter\);decorateToolCards\(\);renderToolShortcuts\(\)\}/, 'Rendering should decorate the catalog and shortcuts');
assert.match(source, /showToolHelp\(name,tool,purpose,effectiveStatus\)/, 'Each catalog row should open tool guidance');
assert.match(source, /const implementedWorkspaceTools=new Set\(/, 'Only tools with a real web implementation should be launchable');
assert.match(source, /effectiveStatus=status==='Ready'&&!hasWorkspaceToolAction\(tool\)\?'Coming Soon':status/, 'Catalog entries without a real web handler should not advertise launch availability');
const availableBlock = source.match(/const implementedWorkspaceTools=new Set\(\[([^\]]+)\]\)/)?.[1];
const guidanceBlock = source.match(/const toolGuidance=\{([\s\S]*?)\};\nfunction showToolHelp/)?.[1];
assert.ok(availableBlock && guidanceBlock, 'Availability and detailed help registries should be readable');
const availableNames = [...availableBlock.matchAll(/'([^']+)'/g)].map(([, name]) => name);
const guidanceNames = [...guidanceBlock.matchAll(/'([^']+)':\{input:/g)].map(([, name]) => name);
for (const name of availableNames) assert.ok(guidanceNames.includes(name), `${name} needs detailed Russian input/output/privacy guidance`);
for (const name of ['Cookie Security','IOC Analyzer','Log Analyzer','System Logs','File Inspector','File Signature Inspector','File Hash Analyzer','Evidence Integrity Check']) {
  assert.ok(availableNames.includes(name), `${name} should be launchable when its handler exists`);
}
for (const field of ['Что ввести','Пример','Что покажет результат','Ограничения','Интернет / интеграция','Обработка данных']) {
  assert.ok(source.includes(field), `Tool guidance should explain ${field.toLowerCase()}`);
}
assert.match(source, /'Cookie Security':\{input:/, 'Previously hidden working tools need actionable guidance');
assert.match(source, /\['Certificate Intelligence',[^\]]*'Ready'\]/, 'The backend-backed crt.sh lookup should be available without a fictitious API-key gate');
assert.match(source, /async function runTool\(category,name\)\{recordToolRun\(category,name\);/, 'Launching an enabled tool should continue recording its local history');
assert.match(source, /b\.disabled=effectiveStatus!=='Ready'/, 'Unavailable tools should remain disabled');
assert.match(html, /workspace\.js\?v=20261205-arsenal-guidance-r1/, 'Cache key should refresh the fixed Workspace script');
assert.match(toolsJs, /new URLSearchParams\(location\.search\)\.get\('tool'\)/, 'The Tools page should select an allow-listed tool from the route');
assert.match(toolsHtml, /tools\.js\?v=20261204-workspace-routing/, 'Cache key should refresh tool routing behavior');

console.log('PASS Workspace initializes Arsenal after loading the catalog and provides tool guidance');
