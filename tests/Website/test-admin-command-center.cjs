const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const site = path.join(root, 'sites/astatradon/src/control');
const server = path.join(root, 'src/AstatRadon.Server/wwwroot/control');
const html = fs.readFileSync(path.join(site, 'index.html'), 'utf8');
const script = fs.readFileSync(path.join(site, 'control.js'), 'utf8');
const api = fs.readFileSync(path.join(server, 'control.js'), 'utf8');
const backend = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');

assert.equal(api, script, 'Website and API Control Center source must be identical');
assert.match(html, /control\.js\?v=20261218-admin-audit-details-r1/, 'dashboard client must use a fresh cache key');
for (const id of ['user-state', 'user-role', 'user-sort', 'user-pagination']) {
  assert.match(html, new RegExp(`id="${id}"`), `user directory must expose ${id}`);
}
assert.match(script, /X-Total-Count/, 'user directory must display server-backed pagination totals');
assert.match(script, /state:.*role:.*sort:.*direction:/, 'user directory filters must be sent to the server');
assert.match(backend, /X-Current-Page/, 'user endpoint must return pagination metadata');
for (const key of ['openReports', 'openSupportTickets', 'activeModerationCases', 'recentWarningsLast30Days']) {
  assert.match(html, new RegExp(`data-overview-stat="${key}"`), `overview must expose ${key} from the server`);
  assert.ok(script.includes(`'${key}'`), `overview must display ${key}`);
}
assert.match(script, /eventsPanel\.hidden = !Array\.isArray\(data\.recentAdminEvents\)/, 'audit activity must stay hidden when the user has no audit grant');
assert.match(script, /api\('\/status\/health'\)/, 'service state must come from the live public health endpoint');
assert.match(script, /item\.message \? ` · \$\{item\.message\}` : ''/, 'service detail must use the live health message');
assert.match(backend, /CASE WHEN \$1::boolean THEN \(SELECT count\(\*\)::bigint FROM astatradon\.chat_reports WHERE resolved_at IS NULL\)/, 'report counts must be permission-gated and database-backed');
assert.match(backend, /CASE WHEN \$2::boolean THEN \(SELECT count\(\*\)::bigint FROM astatradon\.support_tickets WHERE status IN/, 'support counts must be permission-gated and database-backed');
assert.match(backend, /recentAdminEvents = recentEvents/, 'recent audit events must be returned only from the authorized audit query');
console.log('PASS Command Center dashboard uses live role-scoped reports, support, moderation, audit and service-health data');
