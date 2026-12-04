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
assert.match(source, /const runToolBase=\(category,name\)=>\{const route=workspaceToolRoutes\[name\]/, 'Tool dispatch should not recurse into itself');
assert.match(source, /effectiveStatus=status==='Ready'&&!hasWorkspaceToolAction\(tool\)\?'Coming Soon':status/, 'Catalog entries without a real web handler should not advertise launch availability');
assert.match(source, /Данные и конфиденциальность/);
assert.match(source, /Не вводите пароли, ключи API или чужие персональные данные/);
assert.match(source, /b\.disabled=effectiveStatus!=='Ready'/, 'Unavailable tools should remain disabled');
assert.match(html, /workspace\.js\?v=20261204-nexus-reactions/, 'Cache key should refresh the fixed Workspace script');
assert.match(toolsJs, /new URLSearchParams\(location\.search\)\.get\('tool'\)/, 'The Tools page should select an allow-listed tool from the route');
assert.match(toolsHtml, /tools\.js\?v=20261204-workspace-routing/, 'Cache key should refresh tool routing behavior');

console.log('PASS Workspace initializes Arsenal after loading the catalog and provides tool guidance');
