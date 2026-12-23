const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const siteControl = path.join(root, 'sites/astatradon/src/control');
const apiControl = path.join(root, 'src/AstatRadon.Server/wwwroot/control');
const html = fs.readFileSync(path.join(siteControl, 'index.html'), 'utf8');
const script = fs.readFileSync(path.join(siteControl, 'control.js'), 'utf8');
const serverScript = fs.readFileSync(path.join(apiControl, 'control.js'), 'utf8');
const backend = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
const snapshotModel = fs.readFileSync(path.join(root, 'src/AstatRadon.Core/Models/AdminSecurityPolicySnapshot.cs'), 'utf8');
const desktop = fs.readFileSync(path.join(root, 'src/AstatRadon.Desktop/MainWindow.cs'), 'utf8');

assert.equal(serverScript, script, 'embedded API and canonical Website Control Center scripts must match');
assert.match(html, /data-view="security-policies" hidden/, 'security navigation must stay hidden before capabilities load');
assert.match(html, /id="view-security-policies"/, 'Control Center must provide the Security Policies view');
assert.match(html, /control\.js\?v=20261218-admin-security-policies-r2/, 'security policy UI must invalidate the script cache');
assert.match(script, /capabilities\.canManageSecurity === true/, 'navigation must require the server capability');
assert.match(script, /api\('\/account\/admin\/security-policies'\)/, 'security view must load live server policy');
assert.match(script, /snapshot\.totpEncryptionConfigured === true/, 'the UI must display MFA encryption configuration');
assert.match(script, /snapshot\.authenticationRateLimitedEndpoints/, 'the UI must display the protected authentication routes');
assert.match(script, /element\('li', '', route\)/, 'server-provided route names must be inserted as text');
assert.match(backend, /app\.MapGet\("\/account\/admin\/security-policies"[\s\S]*?PlatformPermission\.ManageSecurity[\s\S]*?CacheControl = "no-store"/, 'the endpoint must enforce ManageSecurity and disable caching');
assert.match(snapshotModel, /bool TotpEncryptionConfigured,[\s\S]*bool ConfiguredOwnerIdentityPresent,[\s\S]*IReadOnlyList<string> AuthenticationRateLimitedEndpoints/, 'the endpoint must return only the documented non-secret policy fields');
assert.doesNotMatch(snapshotModel, /TotpEncryptionKey|SecretKey|Password|Token/i, 'the response model must never contain secret values');
assert.match(desktop, /BuildAdminSecurityPoliciesAsync/, 'native Desktop must provide the corresponding security policy view');
assert.match(desktop, /CanManageSecurity != true/, 'native Desktop must gate the view on ManageSecurity');
console.log('PASS Security Policies are capability-gated across Control Center and Desktop and expose no secrets');
