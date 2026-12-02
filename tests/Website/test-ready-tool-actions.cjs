const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const workspacePath = path.resolve(__dirname, '../../website/workspace/workspace.js');
const workspace = fs.readFileSync(workspacePath, 'utf8');
const html = fs.readFileSync(path.resolve(__dirname, '../../website/workspace/index.html'), 'utf8');
const catalogStart = workspace.indexOf('const catalog={');
const catalogEnd = workspace.indexOf("function renderTools(filter='')", catalogStart);
assert.ok(catalogStart >= 0 && catalogEnd > catalogStart, 'Workspace tool catalog should be present');
const catalog = workspace.slice(catalogStart, catalogEnd);
const readyTools = [...catalog.matchAll(/\['([^']+)','[^']*','Ready'\]/g)].map((match) => match[1]);
const delegatedTools = new Set(['Entity Manager', 'Timeline Builder', 'Link Graph', 'Web Configuration Audit']);
const execution = workspace.slice(workspace.indexOf('async function runTool'));
const missing = readyTools.filter((name) => !delegatedTools.has(name) && !execution.includes(`name==='${name}'`));

assert.ok(readyTools.includes('URL Encoder'), 'URL Encoder should remain available');
assert.ok(readyTools.includes('IOC Lookup'), 'IOC Lookup should remain available');
assert.deepEqual(missing, [], 'Every enabled tool should have an execution branch or explicit UI delegate');
assert.match(execution, /name==='URL Encoder'.*encodeURIComponent/s, 'URL Encoder should support local URL component encoding');
assert.match(execution, /name==='URL Encoder'.*decodeURIComponent/s, 'URL Encoder should support local URL component decoding');
assert.match(execution, /name==='IOC Analyzer'\|\|name==='IOC Lookup'/, 'IOC Lookup should use the local IOC parser');
assert.match(execution, /внешняя репутация не запрашивалась/, 'IOC Lookup should state that it does not perform reputation lookups');
assert.match(workspace, /b\.disabled=status!=='Ready';if\(!b\.disabled\)b\.onclick=/, 'Unavailable tools should not expose active launch buttons');
assert.match(html, /workspace\.js\?v=20261202-ready-tool-audit/, 'Workspace script URL should be versioned to refresh browser caches');

console.log(`PASS all ${readyTools.length} enabled Workspace tools have an action or explicit delegate`);
