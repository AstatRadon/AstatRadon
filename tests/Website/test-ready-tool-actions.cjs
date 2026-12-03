const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const workspacePath = path.resolve(__dirname, '../../website/workspace/workspace.js');
const workspace = fs.readFileSync(workspacePath, 'utf8');
const html = fs.readFileSync(path.resolve(__dirname, '../../website/workspace/index.html'), 'utf8');
const catalogStart = workspace.indexOf('const catalog={');
const catalogEnd = workspace.indexOf("function renderToolsBase(filter='')", catalogStart);
assert.ok(catalogStart >= 0 && catalogEnd > catalogStart, 'Workspace tool catalog should be present');
const catalog = workspace.slice(catalogStart, catalogEnd);
const readyTools = [...catalog.matchAll(/\['([^']+)','[^']*','Ready'\]/g)].map((match) => match[1]);
const delegatedTools = new Set(['Entity Manager', 'Timeline Builder', 'Link Graph', 'Web Configuration Audit']);
const execution = workspace.slice(workspace.indexOf('async function runToolBase'));
const missing = readyTools.filter((name) => !delegatedTools.has(name) && !execution.includes(`name==='${name}'`));

assert.ok(readyTools.includes('URL Encoder'), 'URL Encoder should remain available');
assert.ok(readyTools.includes('IOC Lookup'), 'IOC Lookup should remain available');
assert.deepEqual(missing, [], 'Every enabled tool should have an execution branch or explicit UI delegate');
assert.match(execution, /name==='URL Encoder'.*encodeURIComponent/s, 'URL Encoder should support local URL component encoding');
assert.match(execution, /name==='URL Encoder'.*decodeURIComponent/s, 'URL Encoder should support local URL component decoding');
assert.match(execution, /name==='IOC Analyzer'\|\|name==='IOC Lookup'/, 'IOC Lookup should use the local IOC parser');
assert.match(execution, /внешняя репутация не запрашивалась/, 'IOC Lookup should state that it does not perform reputation lookups');
assert.match(workspace, /b\.disabled=status!=='Ready';if\(!b\.disabled\)b\.onclick=/, 'Unavailable tools should not expose active launch buttons');
assert.match(html, /workspace\.js\?v=20261203-role-labels-r1/, 'Workspace script URL should be bumped whenever the client bundle changes');
assert.ok(!workspace.includes('renderTools();\nasync function showProfile'), 'Workspace must not render Arsenal before the catalog initializes');
const initialRender=workspace.indexOf('renderToolFilters();renderTools();',catalogEnd);
assert.ok(initialRender>catalogEnd, 'Arsenal must render only after the catalog declaration');
assert.equal((workspace.match(/function renderTools\(/g)||[]).length,1, 'The recent/favorites wrapper must not collide with the base renderer');
assert.equal((workspace.match(/async function runTool\(/g)||[]).length,0, 'The tool runner must not collide with its recent-use wrapper');
assert.match(workspace, /function renderTools\(filter=''.*renderToolsBase/s, 'Favorites and recent-run wrapper should call the catalog renderer');
assert.match(workspace, /toolCategoryFilter===.*toolViewFilter/, 'Arsenal renderer should apply category and availability filters');
assert.match(workspace, /function showToolHelp\(category,name,purpose,status\)/, 'Arsenal should provide contextual tool help');
assert.match(html, /id="tool-filter-controls"/, 'Workspace should expose the catalog filter mount point');
const serverWorkspace=path.resolve(__dirname,'../../src/AstatRadon.Server/wwwroot/workspace');
for(const asset of ['workspace.js','index.html','workspace.css'])assert.deepEqual(fs.readFileSync(path.join(serverWorkspace,asset)),fs.readFileSync(path.resolve(__dirname,'../../website/workspace',asset)), 'API-served '+asset+' must match the Website');

console.log(`PASS all ${readyTools.length} enabled Workspace tools have an action or explicit delegate`);
