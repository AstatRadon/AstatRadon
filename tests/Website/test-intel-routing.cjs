const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const workspace = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/workspace/workspace.js'), 'utf8');
const api = fs.readFileSync(path.resolve(__dirname, '../../src/AstatRadon.Server/Program.cs'), 'utf8');
const publicTools = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/tools/tools.js'), 'utf8');
const map = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/intelligence/map.js'), 'utf8');
const mapHtml = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/intelligence/index.html'), 'utf8');

assert.ok(workspace.includes("if(name==='Domain Intelligence'){const domain=new URL('https://'+v).hostname;const data=await sharedIntel('/intel/rdap/domain','domain',domain,{},controller.signal)"),
  'domain lookup must use the shared RDAP API');
assert.doesNotMatch(workspace, /https:\/\/rdap\.org\/domain\//,
  'browser must not send domain values directly in a third-party URL');
assert.ok(workspace.includes("const request={method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(payload)"),
  'shared intelligence lookups must submit identifiers in JSON POST bodies');
assert.ok(workspace.includes("response.status===405&&path==='/intel/certificates'"),
  'Workspace must fall back only when the legacy production API rejects certificate POST');
assert.match(workspace, /legacy\.searchParams\.set\(name,String\(item\)\);\s*response=await fetch\(legacy,\{method:'GET'/,
  'Workspace certificate fallback must use same-origin GET query parameters');
assert.match(api, /MapMethods\("\/intel\/rdap\/domain",\["GET","POST"\]/,
  'the shared API must expose a POST-compatible domain RDAP route');
assert.match(api, /"rdap-domain:"\+host/,
  'domain RDAP responses must use the bounded shared response cache');

assert.ok(publicTools.includes("response.status===405&&path==='/intel/certificates'"),
  'Certificate Intelligence must retain a legacy GET fallback for older live APIs');
assert.ok(publicTools.includes('fallback=await fetch(legacy'),
  'the 405 compatibility path must retry the shared API, not a third-party host');

const safeReferenceSource = map.match(/^function safeExternalHttpsUrl\(value\)\s*\{[\s\S]*?^\}/m)?.[0];
assert.ok(safeReferenceSource, 'map references from external feeds must pass through an HTTPS URL parser');
assert.ok(map.includes('const reference = safeExternalHttpsUrl(geo.reference);'),
  'the map must store only a validated external reference URL');
assert.match(map, /Геоданные: \$\{record\.source\} · \$\{new URL\(record\.reference\)\.hostname\}/,
  'geolocation popup links must disclose the validated reference hostname');
assert.match(mapHtml, /map\.js\?v=[A-Za-z0-9._-]+/, 'the map page must request a cache-versioned sanitizer script');
const urlContext = { URL };
require('node:vm').runInNewContext(`${safeReferenceSource}; globalThis.safeExternalHttpsUrl=safeExternalHttpsUrl;`, urlContext);
for (const value of ['javascript:alert(1)', 'http://example.test/', '//example.test/', 'https://trusted.example@evil.test/path', 'https://user:pass@example.test/', 'https://example.test/with space', 'https://example.test/\u0000']) {
  assert.equal(urlContext.safeExternalHttpsUrl(value), null, `unsafe feed reference must be rejected: ${JSON.stringify(value)}`);
}
assert.equal(urlContext.safeExternalHttpsUrl('https://rdap.example/registry'), 'https://rdap.example/registry');

assert.ok(workspace.includes("name==='Certificate Intelligence'){const domain=new URL('https://'+v).hostname;const data=await sharedIntel('/intel/certificates','domain',domain,{},controller.signal)"),
  'certificate lookup must use the shared JSON POST API');
assert.match(api, /MapMethods\("\/intel\/certificates",\["GET","POST"\]/,
  'certificate API must accept JSON POST');

console.log('PASS domain and certificate lookups use JSON POST, with same-origin 405 compatibility for older APIs');
