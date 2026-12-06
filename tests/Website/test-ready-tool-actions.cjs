const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const websiteRoot = path.join(root, 'sites/astatradon/src/workspace');
const apiRoot = path.join(root, 'src/AstatRadon.Server/wwwroot/workspace');
const workspacePath = path.join(websiteRoot, 'workspace.js');
const htmlPath = path.join(websiteRoot, 'index.html');
const workspace = fs.readFileSync(workspacePath, 'utf8');
const html = fs.readFileSync(htmlPath, 'utf8');
const apiWorkspace = fs.readFileSync(path.join(apiRoot, 'workspace.js'), 'utf8');
const apiHtml = fs.readFileSync(path.join(apiRoot, 'index.html'), 'utf8');

assert.equal(apiWorkspace, workspace, 'API-served Workspace JavaScript must match canonical Website source');
assert.equal(apiHtml, html, 'API-served Workspace HTML must match canonical Website source');

const catalogStart = workspace.indexOf('const catalog={');
const catalogEnd = workspace.indexOf('function renderToolsCatalog(', catalogStart);
assert.ok(catalogStart >= 0 && catalogEnd > catalogStart, 'Canonical Workspace tool catalog should be present');
const catalog = workspace.slice(catalogStart, catalogEnd);
const readyTools = [...catalog.matchAll(/\['([^']+)','[^']*','Ready'\]/g)].map((match) => match[1]);
assert.ok(readyTools.length > 0, 'Workspace should expose implemented tools');
assert.equal(new Set(readyTools).size, readyTools.length, 'Tool names should be unique within the catalog');

const implementationSet = workspace.match(/const implementedWorkspaceTools=new Set\(\[([^\]]*)\]\)/)?.[1];
assert.ok(implementationSet, 'Workspace must keep an explicit set of tools with real actions');
const implementedTools = new Set([...implementationSet.matchAll(/'([^']+)'/g)].map((match) => match[1]));
const renderStart = workspace.indexOf('function renderToolsCatalog(');
const runStart = workspace.indexOf('async function runTool(');
assert.ok(renderStart >= 0 && runStart > renderStart, 'Tool rendering and execution must be present');
const render = workspace.slice(renderStart, runStart);
const execution = workspace.slice(runStart);
assert.match(render, /effectiveStatus=status==='Ready'&&!hasWorkspaceToolAction\(tool\)\?'Coming Soon':status/,
  'Catalog tools without real actions must be presented as Coming Soon');
assert.match(render, /b\.disabled=effectiveStatus!=='Ready'/,
  'Unavailable tools must not expose active launch buttons');

const delegatedTools = new Set(['Entity Manager', 'Timeline Builder', 'Link Graph', 'Web Configuration Audit']);
const missingActions = [...implementedTools].filter((name) =>
  !delegatedTools.has(name) && !execution.includes(`name==='${name}'`));
assert.deepEqual(missingActions, [], 'Every tool advertised as implemented must have an execution branch or explicit delegate');
for (const name of ['URL Analyzer', 'IOC Analyzer', 'Password Generator', 'Hash Generator', 'Evidence Integrity Check']) {
  assert.ok(implementedTools.has(name), `${name} should remain backed by a real action`);
}
assert.match(execution, /name==='URL Analyzer'\|\|name==='Source Verification'/,
  'URL analysis must be handled locally with explicit scope');
assert.match(execution, /name==='IOC Analyzer'/,
  'IOC analysis must have a real local parser');
assert.match(html, /workspace\.js\?v=[^"']+/, 'Workspace script URL should be versioned for browser cache refresh');

console.log(`PASS ${readyTools.length} canonical Ready entries, ${implementedTools.size} real actions, Website/API source parity`);
