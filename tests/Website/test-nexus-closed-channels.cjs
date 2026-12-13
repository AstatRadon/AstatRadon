const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const read = file => fs.readFileSync(path.join(root, file), 'utf8');
const api = read('src/AstatRadon.Server/CommunityEndpoints.cs');
const schema = read('src/AstatRadon.Server/Program.cs');
const website = read('sites/astatradon/src/workspace/workspace.js');
const admin = read('sites/astatradon/src/control/control.js');
const adminCss = read('sites/astatradon/src/control/control.css');
const apiAdminCss = read('src/AstatRadon.Server/wwwroot/control/control.css');
const integration = read('scripts/Test-CommunityApi.ps1');
const serverChecks = read('tests/AstatRadon.ServerChecks/ServerChecks.cs');

assert.match(schema, /ADD COLUMN IF NOT EXISTS is_closed boolean NOT NULL DEFAULT false/,
  'Existing channels must migrate additively to the open default');
assert.match(schema, /CREATE TABLE IF NOT EXISTS astatradon\.chat_channel_members[\s\S]*PRIMARY KEY\(channel,account\)/,
  'Channel membership must be unique and stored in PostgreSQL');
assert.match(api, /NOT c\.is_closed OR EXISTS\(SELECT 1 FROM astatradon\.chat_channel_members/,
  'Channel reads must require membership when a channel is closed');
assert.match(api, /app\.MapGet\("\/account\/admin\/community\/channels"/,
  'Administrators need a closed-channel management list');
assert.match(api, /app\.MapGet\("\/account\/admin\/community\/channels\/\{slug\}\/members"/,
  'Administrators need to list channel members');
assert.match(api, /app\.MapPut\("\/account\/admin\/community\/channels\/\{slug\}\/members\/\{astatId:long\}"/,
  'Administrators need to grant membership by ASTAT ID');
assert.match(api, /app\.MapDelete\("\/account\/admin\/community\/channels\/\{slug\}\/members\/\{astatId:long\}"/,
  'Administrators need to revoke membership by ASTAT ID');
assert.match(api, /is_closed=COALESCE\(\$3,is_closed\)/,
  'Closed-channel policy changes must preserve existing state when omitted');
assert.match(api, /CacheControl="no-store"/,
  'Administrative membership and channel catalogs must not be cached');
assert.match(website, /c\.isClosed\?'🔒 '/,
  'Workspace should label closed channels');
assert.match(admin, /account\/admin\/community\/channels/);
assert.match(admin, /isClosed:closed\.checked/,
  'Control Center should persist the closed-channel state');
assert.ok(admin.includes('const loadMembers = async () => { const members=await api(`/account/admin/community/channels/'),
  'Control Center should load the authorized member list');
assert.match(admin, /members\/\$\{id\}.*method:'PUT'/,
  'Control Center should add channel members by ASTAT ID');
assert.match(admin, /members\/\$\{member\.astatId\}.*method:'DELETE'/,
  'Control Center should revoke channel membership');
assert.ok(adminCss.includes('.channel-members') && adminCss.includes('.channel-member-form'),
  'Control Center should style closed-channel membership controls');
assert.equal(adminCss.replace(/\r\n/g, '\n'), apiAdminCss.replace(/\r\n/g, '\n'),
  'API-served Control Center styles should stay synchronized with the website source');
for (const check of [
  'Closed-channel history denied to non-member',
  'Closed-channel event stream denied to non-member',
  'Closed-channel send denied to non-member',
  'closed-channel outsider found a message through search',
  'Removed closed-channel member loses history access immediately',
]) assert.ok(integration.includes(check), `Missing isolated closed-channel integration assertion: ${check}`);
assert.ok(serverChecks.includes('Nexus channel reads, events, sends, search, and closed-membership administration fail closed without PostgreSQL'),
  'Closed-channel routes must fail closed when PostgreSQL is unavailable');

console.log('PASS Nexus closed channels use additive storage, administrative membership, and server-side access checks');
