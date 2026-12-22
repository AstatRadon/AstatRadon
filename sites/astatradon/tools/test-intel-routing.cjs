const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const workspace = fs.readFileSync(path.resolve(__dirname, '../src/workspace/workspace.js'), 'utf8');
const api = fs.readFileSync(path.resolve(__dirname, '../../../src/AstatRadon.Server/Program.cs'), 'utf8');
const publicTools = fs.readFileSync(path.resolve(__dirname, '../src/tools/tools.js'), 'utf8');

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

assert.ok(workspace.includes("name==='Certificate Intelligence'){const domain=new URL('https://'+v).hostname;const data=await sharedIntel('/intel/certificates','domain',domain,{},controller.signal)"),
  'certificate lookup must use the shared JSON POST API');
assert.match(api, /MapMethods\("\/intel\/certificates",\["GET","POST"\]/,
  'certificate API must accept JSON POST');
assert.match(api, /MapGet\("\/black-ops\/operations\/\{operationId:guid\}\/recon\/certificates"/,
  'BLACK OPS must expose an operation-scoped Certificate Transparency route');
assert.match(api, /authorizedScope\.Split\(\[',',';','\\n','\\r'\][\s\S]{0,180}Contains\(domain,StringComparer\.OrdinalIgnoreCase\)/,
  'scoped certificate lookup must require an exact declared scope entry');
assert.ok(api.includes("'scoped_certificate_transparency_lookup'"),
  'successful scoped certificate lookups must be recorded in operation audit history');
assert.ok(api.includes('ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{domain,source="Certificate Transparency · crt.sh"'),
  'scoped certificate results must be returned with private no-store headers');

console.log('PASS domain and certificate lookups use JSON POST, with same-origin 405 compatibility for older APIs');
