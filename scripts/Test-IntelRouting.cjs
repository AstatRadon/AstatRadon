const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { spawnSync } = require('node:child_process');

const root = path.resolve(__dirname, '..');
const toolCandidates = [
  path.join(root, 'sites/astatradon/src/tools/tools.js'),
  path.join(root, 'website/tools/tools.js'),
];
const toolFile = toolCandidates.find(file => fs.existsSync(file));
assert.ok(toolFile, 'public tools client must exist');
const tools = fs.readFileSync(toolFile, 'utf8');
const api = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
const syntax = spawnSync(process.execPath, ['--check', toolFile], { encoding: 'utf8' });
assert.equal(syntax.status, 0, `public tools JavaScript must parse: ${syntax.stderr}`);
assert.ok(tools.includes("return await publicIntel('/intel/certificates','domain',host)"),
  'certificate search must use the shared API JSON POST client');
assert.doesNotMatch(tools, /https:\/\/crt\.sh|[?&]domain=/,
  'browser must not send domain values in an external or query-string URL');
assert.match(api, /MapMethods\("\/intel\/certificates",\["GET","POST"\]/,
  'certificate API must accept JSON POST while retaining GET compatibility');

console.log('PASS certificate search uses the shared API JSON POST route and public-tools script parses');
