const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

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
const allCatalogTools = [...catalog.matchAll(/\['([^']+)','[^']*','(?:Ready|API Required|Coming Soon)'\]/g)].map((match) => match[1]);
const toolLabelsBody = workspace.match(/const toolLabels=\{([^}]*)\}/)?.[1];
assert.ok(toolLabelsBody, 'Workspace tool display labels should be defined');
const toolLabels = new Set([...toolLabelsBody.matchAll(/'([^']+)':/g)].map((match) => match[1]));
const missingRussianToolLabels = [...new Set(allCatalogTools)].filter((name) => !toolLabels.has(name));
assert.deepEqual(missingRussianToolLabels, [], 'Every catalog tool should have a Russian display label while retaining its stable key');
const categoryLabels = workspace.match(/const categoryLabels=\{([^}]*)\}/)?.[1];
assert.ok(categoryLabels, 'Workspace category display labels should be defined');
for (const category of ['OSINT', 'Investigation', 'Network', 'Web Security', 'Forensics', 'Threat Intelligence', 'Utilities', 'System Security']) {
  const key = category.includes(' ') ? `'${category}':` : `${category}:`;
  assert.ok(categoryLabels.includes(key), `${category} should retain its internal category key`);
}
assert.match(workspace, /const displayTool=name=>toolLabels\[name\]\|\|name/);


const implementationSet = workspace.match(/const implementedWorkspaceTools=new Set\(\[([^\]]*)\]\)/)?.[1];
assert.ok(implementationSet, 'Workspace must keep an explicit set of tools with real actions');
const implementedTools = new Set([...implementationSet.matchAll(/'([^']+)'/g)].map((match) => match[1]));
const renderStart = workspace.indexOf('function renderToolsCatalog(');
const runStart = workspace.indexOf('async function runTool(');
assert.ok(renderStart >= 0 && runStart > renderStart, 'Tool rendering and execution must be present');
const render = workspace.slice(renderStart, runStart);
const execution = workspace.slice(runStart);
assert.ok(implementedTools.has('ASTAT Public Profile'), 'ASTAT public profile lookup should be a real Workspace action');
const profileViewStart = workspace.indexOf('function publicAstatProfileView(');
const profileViewEnd = workspace.indexOf('\n', profileViewStart);
assert.ok(profileViewStart >= 0 && profileViewEnd > profileViewStart, 'Public profile projection should be isolated for focused privacy tests');
const publicProfileView = vm.runInNewContext(workspace.slice(profileViewStart, profileViewEnd) + ';publicAstatProfileView');
const publicProfile = JSON.parse(JSON.stringify(publicProfileView({username:'analyst',astatId:42,role:'Member',createdAt:'2026-01-01',email:'private@example.test',about:'should remain hidden',github:'https://example.test/user',visibility:{about:false,github:true}})));
assert.deepEqual(publicProfile, {username:'analyst',astatId:42,role:'Member',createdAt:'2026-01-01',github:'https://example.test/user'}, 'Only base fields and explicitly visible profile fields should be rendered; unrelated server fields stay excluded');

assert.match(execution, /api\('\/profiles\/'\+encodeURIComponent\(v\),\{signal:controller\.signal\}\)/, 'ASTAT profile lookup should use the existing server-filtered endpoint and support cancellation');
assert.match(render, /effectiveStatus=status==='Ready'&&!hasWorkspaceToolAction\(tool\)\?'Coming Soon':status/,
  'Catalog tools without real actions must be presented as Coming Soon');
assert.match(render, /b\.disabled=effectiveStatus!=='Ready'/,
  'Unavailable tools must not expose active launch buttons');

const delegatedTools = new Set(['Entity Manager', 'Timeline Builder', 'Link Graph', 'Web Configuration Audit']);
const missingActions = [...implementedTools].filter((name) =>
  !delegatedTools.has(name) && !execution.includes(`name==='${name}'`));
assert.deepEqual(missingActions, [], 'Every tool advertised as implemented must have an execution branch or explicit delegate');
for (const name of ['URL Analyzer', 'URL Encoder', 'IOC Analyzer', 'IOC Lookup', 'Password Generator', 'Hash Generator', 'Evidence Integrity Check']) {
  assert.ok(implementedTools.has(name), `${name} should remain backed by a real action`);
}
assert.match(execution, /name==='URL Analyzer'\|\|name==='Source Verification'/,
  'URL analysis must be handled locally with explicit scope');
assert.match(execution, /name==='IOC Analyzer'/,
  'IOC analysis must have a real local parser');
assert.match(execution, /name==='URL Encoder'.*transformUrlComponent\(v,ui\.mode\.value\)/,
  'URL Encoder must use its bounded local component helper');
assert.match(execution, /name==='IOC Lookup'.*Репутация IOC не проверялась.*внешние источники не запрашивались/,
  'IOC Lookup must not imply a reputation result or make an external lookup');
assert.match(workspace, /function extractLocalIocs\(text\).*text\.length>1048576/,
  'IOC extraction must have an explicit input bound');
const helperStart = workspace.indexOf('function transformUrlComponent(');
assert.ok(helperStart >= 0 && runStart > helperStart, 'Local URL and IOC helpers should be present');
const helpersSource = workspace.slice(helperStart, runStart);
const batchHelperStart = workspace.indexOf('function validateLocalFileBatch(');
const batchHelperEnd = workspace.indexOf('function inspectJpegExif(', batchHelperStart);
assert.ok(batchHelperStart >= 0 && batchHelperEnd > batchHelperStart, 'Local file limits should be isolated in a testable helper');
const batchHelperSource = workspace.slice(batchHelperStart, batchHelperEnd);
const helpers = vm.runInNewContext(`(()=>{${helpersSource};${batchHelperSource};return {transformUrlComponent,extractLocalIocs,validateLocalFileBatch}})()`);
assert.equal(helpers.transformUrlComponent('hello world', 'encode'), 'hello%20world');
assert.equal(helpers.transformUrlComponent('hello%20world', 'decode'), 'hello world');
assert.throws(() => helpers.transformUrlComponent('x'.repeat(1048577), 'encode'), /1 МиБ/);
const iocs = JSON.parse(JSON.stringify(helpers.extractLocalIocs(
  'example.org 8.8.8.8 d41d8cd98f00b204e9800998ecf8427e https://example.net/path'
)));
assert.deepEqual(iocs.map(({ type }) => type), ['domain', 'ip', 'hash', 'url']);
assert.throws(() => helpers.extractLocalIocs('x'.repeat(1048577)), /1 МиБ/);
assert.equal(helpers.validateLocalFileBatch([{ size: 100 * 1024 * 1024 }, { size: 100 * 1024 * 1024 }]), true,
  'Local file analysis should accept batches within the documented 100 MiB per-file and 200 MiB total limits');
assert.throws(() => helpers.validateLocalFileBatch([]), /Выберите файл/);
assert.throws(() => helpers.validateLocalFileBatch(Array.from({ length: 21 }, () => ({ size: 1 }))), /не более 20 файлов/);
assert.throws(() => helpers.validateLocalFileBatch([{ size: 100 * 1024 * 1024 + 1 }]), /100 МиБ/);
assert.throws(() => helpers.validateLocalFileBatch(Array.from({ length: 3 }, () => ({ size: 70 * 1024 * 1024 }))), /200 МиБ/);
const exifStart = workspace.indexOf('function inspectJpegExif(');
const exifEnd = workspace.indexOf('function readExifTiff(', exifStart);
const exifImplementation = workspace.slice(exifStart, exifEnd);
assert.ok(exifStart >= 0 && exifEnd > exifStart && exifImplementation.indexOf('file.size>20*1024*1024') < exifImplementation.indexOf('readFileArrayBuffer(file,signal,onProgress)'),
  'EXIF size limit must be checked before allocating the file buffer');
assert.match(execution, /validateLocalFileBatch\(files\).*readFileArrayBuffer\(f,controller\.signal/,
  'Multi-file forensic checks must enforce aggregate bounds before reading file contents');
assert.match(html, /workspace\.js\?v=[\w-]+/, 'Workspace script URL should be versioned for browser cache refresh');
const dialogStart = workspace.indexOf('function toolDialog(');
const dialogEnd = workspace.indexOf('function inspectJpegExif(', dialogStart);
assert.ok(dialogStart >= 0 && dialogEnd > dialogStart, 'Tool dialog factory should be present');
const dialog = workspace.slice(dialogStart, dialogEnd);
const textLimitStart = workspace.indexOf('function toolTextLimit(');
const textLimitEnd = workspace.indexOf('function toolDialog(', textLimitStart);
assert.ok(textLimitStart >= 0 && textLimitEnd > textLimitStart, 'Tool input limits should be isolated in a testable helper');
const toolTextLimit = vm.runInNewContext(`${workspace.slice(textLimitStart, textLimitEnd)};toolTextLimit`);
assert.equal(toolTextLimit('JSON Formatter'), 1024 * 1024, 'Regular text tools should be limited to 1 MiB');
assert.equal(toolTextLimit('Base64'), 2 * 1024 * 1024, 'Base64 should keep its explicit 2 MiB allowance');
assert.match(dialog, /input\.setAttribute\('aria-label',`Ввод для инструмента/, 'Tool input should have a programmatic accessible name');
assert.match(dialog, /const limit=toolTextLimit\(title\);input\.maxLength=limit/, 'The tool form should enforce the tested per-tool input limit');
assert.match(dialog, /Максимальный размер ввода:.*МиБ/, 'The tool input limit should be visible to users');
assert.match(execution, /ui\.input\.maxLength>0&&v\.length>ui\.input\.maxLength/, 'Tool execution should recheck the input bound before parsing or hashing');
assert.match(dialog, /out\.setAttribute\('role','status'\)/, 'Tool results should be a status region');
assert.match(dialog, /out\.setAttribute\('aria-live','polite'\)/, 'Tool progress and results should be announced politely');
assert.match(dialog, /const cancel=document.createElement\('button'\).*Отменить/s, 'Tool dialogs should provide an explicit cancel action');
assert.match(dialog, /const progress=document.createElement\('progress'\).*aria-label','Ход выполнения'/s, 'Tool dialogs should expose accessible progress');
assert.match(workspace, /ui\.cancel\.onclick=\(\)=>\{if\(ui\.controller\).*controller\.abort\(\)/, 'Running tools should be cancellable');
assert.match(workspace, /const controller=ui\.controller=new AbortController\(\)/, 'Every tool run should own an abort controller');
assert.match(workspace, /readFileArrayBuffer\(f,controller\.signal/, 'File reads should be cancellable and report progress');
assert.match(workspace, /sharedIntel\([^;]*controller\.signal/, 'Shared API requests should receive the run cancellation signal');
assert.match(workspace, /function runRegexSafely\(pattern,text,signal=null\)/, 'Regex Worker should accept the run cancellation signal');
assert.match(execution, /runRegexSafely\(v\.slice\(0,cut\),v\.slice\(cut\+1\),controller\.signal\)/, 'Regex execution should pass its cancellation signal');
const regexStart = workspace.indexOf('function runRegexSafely(');
const regexEnd = workspace.indexOf('async function sharedIntel(', regexStart);
let regexWorker;
let regexUrlRevoked = false;
class MockRegexWorker { constructor() { regexWorker = this; } postMessage() {} terminate() { this.terminated = true; } }
const regexUrl = { createObjectURL: () => 'blob:regex-test', revokeObjectURL: () => { regexUrlRevoked = true; } };
const runRegex = vm.runInNewContext(`${workspace.slice(regexStart, regexEnd)};runRegexSafely`, {
  Blob: class {}, URL: regexUrl, Worker: MockRegexWorker, setTimeout, clearTimeout, DOMException
});
const regexAbort = new AbortController();
const cancelledRegex = runRegex('a', 'a', regexAbort.signal);
regexAbort.abort();
cancelledRegex.then(() => assert.fail('cancelled Regex Worker should reject'), (error) => {
  assert.equal(error.name, 'AbortError', error.stack);
  assert.equal(regexWorker.terminated, true, 'cancelling Regex should immediately terminate its Worker');
  assert.equal(regexUrlRevoked, true, 'cancelling Regex should release its Worker URL');
});

console.log(`PASS ${readyTools.length} canonical Ready entries, ${implementedTools.size} real actions, Website/API source parity`);
