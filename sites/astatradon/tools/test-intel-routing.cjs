const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const workspace = fs.readFileSync(path.resolve(__dirname, '../src/workspace/workspace.js'), 'utf8');
const api = fs.readFileSync(path.resolve(__dirname, '../../../src/AstatRadon.Server/Program.cs'), 'utf8');
const publicTools = fs.readFileSync(path.resolve(__dirname, '../src/tools/tools.js'), 'utf8');
const accountClient = fs.readFileSync(path.resolve(__dirname, '../../../src/AstatRadon.Infrastructure/Networking/AccountClient.cs'), 'utf8');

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
for (const route of ['dns', 'rdap/domain', 'certificates', 'ripe/ip']) {
  assert.match(api, new RegExp(`MapPost\\("/black-ops/operations/\\{operationId:guid\\}/recon/${route.replace('/', '\\/')}"`),
    `BLACK OPS ${route} lookups must submit identifiers in JSON POST bodies`);
}
assert.doesNotMatch(api, /MapGet\("\/black-ops\/operations\/\{operationId:guid\}\/recon\//,
  'BLACK OPS must not retain query-string GET aliases for scoped identifiers');
assert.match(accountClient, /LookupBlackOperationsScopedDnsAsync[\s\S]{0,300}HttpMethod\.Post, path, JsonContent\.Create\(new \{ domain, type \}\)/,
  'Desktop scoped DNS must keep the domain and record type out of the request URL');
assert.match(accountClient, /LookupBlackOperationsScopedDomainRdapAsync[\s\S]{0,300}HttpMethod\.Post, path, JsonContent\.Create\(new \{ domain \}\)/,
  'Desktop scoped RDAP must keep the domain out of the request URL');
assert.match(accountClient, /LookupBlackOperationsScopedRipeIpAsync[\s\S]{0,300}HttpMethod\.Post, path, JsonContent\.Create\(new \{ address \}\)/,
  'Desktop scoped RIPEstat must keep the IP out of the request URL');
assert.match(accountClient, /LookupBlackOperationsScopedCertificatesAsync[\s\S]{0,300}HttpMethod\.Post, path, JsonContent\.Create\(new \{ domain \}\)/,
  'Desktop scoped CT must keep the domain out of the request URL');
assert.match(api, /MapPost\("\/black-ops\/operations\/\{operationId:guid\}\/ioc\/threatfox"[\s\S]{0,1800}BlackOperationsScope\.Contains\(authorizedScope, ioc(?:, caseSensitive: !isHash)?\)/,
  'operation-scoped ThreatFox must require exact scope membership before querying the provider');
assert.match(accountClient, /LookupBlackOperationsThreatFoxAsync[\s\S]{0,300}HttpMethod\.Post, path, JsonContent\.Create\(new \{ ioc, confirmedExternalLookup = true \}\)/,
  'Desktop scoped ThreatFox must keep the IOC out of the request URL and carry explicit external-query confirmation');
assert.ok(api.includes("'scoped_ioc_lookup'"), 'successful scoped IOC lookups must be recorded in operation audit history');
assert.match(api, /MapPost\("\/black-ops\/operations\/\{operationId:guid\}\/ioc\/urlhaus"[\s\S]{0,2200}BlackOperationsScope\.Contains\(authorizedScope, ioc(?:, caseSensitive: !isHash)?\)/,
  'operation-scoped URLhaus must require exact scope membership before querying the provider');
assert.match(accountClient, /LookupBlackOperationsUrlhausAsync[\s\S]{0,320}HttpMethod\.Post, path, JsonContent\.Create\(new \{ ioc, confirmedExternalLookup = true \}\)/,
  'Desktop scoped URLhaus must keep IOC values out of the request URL and carry consent');
assert.match(api, /BlackOperationsScope\.Contains\(authorizedScope, domain\)/,
  'scoped certificate lookup must require an exact declared scope entry');
assert.ok(api.includes("'scoped_certificate_transparency_lookup'"),
  'successful scoped certificate lookups must be recorded in operation audit history');
assert.ok(api.includes('ctx.Response.Headers.CacheControl="no-store";return Results.Ok(new{domain,source="Certificate Transparency · crt.sh"'),
  'scoped certificate results must be returned with private no-store headers');

console.log('PASS shared and BLACK OPS intelligence inputs use JSON POST; BLACK OPS recon routes require active exact scope and audit');
