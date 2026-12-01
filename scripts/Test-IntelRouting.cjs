const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { spawnSync } = require('node:child_process');

const root = path.resolve(__dirname, '..');
const toolCandidates = [
  path.join(root, 'sites/astatradon/src/tools/tools.js'),
  path.join(root, 'website/tools/tools.js'),
];
const toolFile = toolCandidates.find(file => fs.existsSync(file));
assert.ok(toolFile, 'public tools client must exist');
const tools = fs.readFileSync(toolFile, 'utf8');
const workspaceFile = path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js');
const workspace = fs.readFileSync(workspaceFile, 'utf8');
const api = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
const syntax = spawnSync(process.execPath, ['--check', toolFile], { encoding: 'utf8' });
assert.equal(syntax.status, 0, `public tools JavaScript must parse: ${syntax.stderr}`);
assert.ok(tools.includes("return await publicIntel('/intel/certificates','domain',host)"),
  'certificate search must use the shared API JSON POST client');
assert.doesNotMatch(tools, /^(?:Warning: truncated output|Total output lines:)/m,
  'public tools source must not contain captured console output');
assert.doesNotMatch(tools, /https:\/\/crt\.sh|[?&]domain=/,
  'browser must not send domain values in an external or query-string URL');
assert.match(api, /MapMethods\("\/intel\/certificates",\["GET","POST"\]/,
  'certificate API must accept JSON POST while retaining GET compatibility');

assert.ok(workspace.includes("name==='Certificate Intelligence'"),
  'Workspace catalog tool must have a working Certificate Intelligence handler');
assert.ok(workspace.includes("sharedIntel('/intel/certificates','domain',domain)"),
  'Workspace certificate handler must use the shared certificate API');
assert.ok(workspace.includes("response.status===405&&path==='/intel/certificates'"),
  'Workspace must fall back only when the legacy API rejects certificate POST');
assert.ok(workspace.includes("legacy.searchParams.set(name,String(item));response=await fetch(legacy,{method:'GET'"),
  'Workspace fallback must retry the same-origin API using GET query fields');
const workspaceSyntax = spawnSync(process.execPath, ['--check', workspaceFile], { encoding: 'utf8' });
assert.equal(workspaceSyntax.status, 0, `Workspace JavaScript must parse: ${workspaceSyntax.stderr}`);

async function verifyWorkspaceFallback() {
  const start = workspace.indexOf('async function sharedIntel(');
  const end = workspace.indexOf('async function runTool(', start);
  assert.ok(start >= 0 && end > start, 'Workspace API client must be extractable for isolated verification');
  const calls = [];
  const lookup = vm.runInNewContext(`(${workspace.slice(start, end).trim()})`, {
    location: { origin: 'https://astatradon.online' }, URL, AbortSignal,
    fetch: async (url, options) => {
      calls.push({ url: new URL(url), options });
      return calls.length === 1
        ? { ok: false, status: 405, json: async () => ({}) }
        : { ok: true, status: 200, json: async () => ({ state: 'ready' }) };
    },
  });
  const result = await lookup('/intel/certificates', 'domain', 'example.com', { types: 'A' });
  assert.equal(result.state, 'ready');
  assert.equal(calls.length, 2);
  assert.equal(calls[0].options.method, 'POST');
  assert.equal(calls[0].url.origin, 'https://astatradon.online');
  assert.equal(calls[1].options.method, 'GET');
  assert.equal(calls[1].url.origin, 'https://astatradon.online');
  assert.equal(calls[1].url.searchParams.get('domain'), 'example.com');
  assert.equal(calls[1].url.searchParams.get('types'), 'A');
  console.log('PASS public tools and Workspace certificate search use JSON POST with same-origin 405 compatibility');
}

verifyWorkspaceFallback().catch(error => { console.error(error); process.exitCode = 1; });
