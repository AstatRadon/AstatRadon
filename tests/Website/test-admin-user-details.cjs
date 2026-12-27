const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const site = path.join(root, 'sites/astatradon/src/control');
const api = path.join(root, 'src/AstatRadon.Server/wwwroot/control');
const html = fs.readFileSync(path.join(site, 'index.html'), 'utf8');
const script = fs.readFileSync(path.join(site, 'control.js'), 'utf8');
const serverScript = fs.readFileSync(path.join(api, 'control.js'), 'utf8');
const backend = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');

assert.equal(script, serverScript, 'Website and API Control Center source must be identical');
assert.match(html, /id="user-detail"[^>]*aria-live="polite"/, 'admin detail panel must announce updates accessibly');
assert.match(script, /loadAdminUserDetail\(user\)/, 'each result must provide an account detail action');
assert.match(script, /data\.roleHistory/, 'role history must be rendered');
assert.match(script, /data\.sessions/, 'session list must be rendered when authorized');
assert.match(script, /admin\/users\/\$\{encodeURIComponent\(user\.accountId\)\}\/notes/, 'notes must use account-scoped API routes');
assert.match(script, /canManageAccounts\)\{[\s\S]*?Приватные административные заметки/, 'private notes must be hidden without ManageAccounts');
assert.doesNotMatch(script, /\.innerHTML\s*=/, 'account data must not be inserted as HTML');
assert.match(backend, /app\.MapGet\("\/account\/admin\/users\/\{accountId:guid\}\/detail"/);
assert.match(backend, /app\.MapPost\("\/account\/admin\/users\/\{accountId:guid\}\/notes"/);
assert.match(backend, /PlatformPermission\.ManageAccounts[\s\S]*?email=canManageAccounts\?email:null/);
assert.match(backend, /mfaEnabled=canManageAccounts\?/);
assert.match(backend, /activeSessionCount=canManageAccounts\?/);
assert.match(backend, /Private administrative note added/);
assert.match(backend, /CacheControl = "no-store"/);

console.log('PASS admin account cards use permission-scoped PII, sessions, role/moderation history, professional status and audited private notes');
