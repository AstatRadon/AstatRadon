const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const read = relative => fs.readFileSync(path.join(root, relative), 'utf8');
const html = read('sites/astatradon/src/support/index.html');
const website = read('sites/astatradon/src/support/support.js');
const desktopUi = read('src/AstatRadon.Desktop/MainWindow.cs');
const desktopClient = read('src/AstatRadon.Desktop/CommunityApiClient.cs');
const api = read('src/AstatRadon.Server/CommunityEndpoints.cs');
const integration = read('scripts/Test-CommunityApi.ps1');

assert.match(html, /<label>Приоритет<select id="priority">[\s\S]*?value="Normal">Обычный[\s\S]*?value="Low">Низкий[\s\S]*?value="High">Высокий[\s\S]*?value="Urgent">Срочный/,
  'Website ticket form should expose all supported priorities in Russian');
assert.match(html, /support\.js\?v=20261218-account-notifications-r1/,
  'Website should use a new cache key for the changed Support client');
assert.match(website, /priority:\$\('#priority'\)\.value/,
  'Website ticket creation should send the selected priority');
const resources = read('src/AstatRadon.Desktop/Localization/Strings.resx');
for (const [key, label] of [['PriorityNormal','Normal'], ['PriorityLow','Low'], ['PriorityHigh','High'], ['PriorityUrgent','Urgent']]) {
  assert.ok(desktopUi.includes('(DesktopText.Get("Support.' + key + '"), "' + label + '")'));
  assert.ok(resources.includes('name="Support.' + key + '" xml:space="preserve"><value>'));
}
assert.match(desktopUi, /CreateTicketAsync\([\s\S]*priorityPicker\.SelectedItem/,
  'Desktop ticket creation should send the selected priority');
assert.match(desktopClient, /CreateTicketAsync\(string category, string subject, string body, CancellationToken ct = default, string priority = "Normal"/,
  'Desktop API client should preserve its positional CancellationToken and Normal default');

const start = api.indexOf('app.MapPost("/support/tickets"');
const end = api.indexOf('app.MapGet("/support/tickets/{id:long}/messages"', start);
assert.ok(start >= 0 && end > start, 'Support ticket create endpoint should exist');
const route = api.slice(start, end);
assert.match(route, /string\[\] priorities = \["Low","Normal","High","Urgent"\]/,
  'Server should allowlist the database-supported priority values');
assert.match(route, /var priority = request\.Priority \?\? "Normal"/,
  'Server should apply the Normal default for older clients');
assert.match(route, /!priorities\.Contains\(priority, StringComparer\.Ordinal\)/,
  'Server should reject unknown priority values');
assert.match(route, /INSERT INTO astatradon\.support_tickets\(owner,category,subject,priority\)/,
  'Server should persist the requested priority');
assert.match(api, /SupportTicketRequest\(string Category,string\? Subject,string\? Body,string\? Priority=null\)/,
  'Request contract should allow older clients to omit priority');
assert.match(integration, /priority='Critical'[\s\S]*Support ticket creation rejects unknown priorities/,
  'API integration suite should reject invalid priorities');
assert.match(integration, /priority='High'[\s\S]*priority -eq 'High'/,
  'API integration suite should verify the selected priority is persisted and returned');
assert.match(integration, /priority -eq 'Normal'[\s\S]*Second account support ticket did not default an omitted priority to Normal/,
  'API integration suite should verify omitted priority defaults to Normal');

console.log('PASS Website and Desktop support priority selection, server allowlist, backward-compatible default, and integration assertions');
