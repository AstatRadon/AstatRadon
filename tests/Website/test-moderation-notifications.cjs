const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const read = relative => fs.readFileSync(path.join(root, relative), 'utf8');
const server = read('src/AstatRadon.Server/Program.cs');
const community = read('src/AstatRadon.Server/CommunityEndpoints.cs');
const website = read('sites/astatradon/src/support/support.js');
const desktopUi = read('src/AstatRadon.Desktop/MainWindow.cs');
const desktopClient = read('src/AstatRadon.Desktop/CommunityApiClient.cs');
const integration = read('scripts/Test-CommunityApi.ps1');

assert.match(server, /ALTER TABLE astatradon\.support_notifications ALTER COLUMN ticket DROP NOT NULL/,
  'Existing notification tables should migrate without deleting support notices');

const moderationStart = server.indexOf('app.MapPost("/account/admin/moderation"');
const moderationEnd = server.indexOf('app.MapPost("/account/admin/reset"', moderationStart);
assert.ok(moderationStart >= 0 && moderationEnd > moderationStart, 'Moderation endpoint should exist');
const moderation = server.slice(moderationStart, moderationEnd);
assert.match(moderation, /INSERT INTO astatradon\.support_notifications\(account,ticket,event_key,summary\)[\s\S]*VALUES \(\$1,NULL,\$2,\$3\)/,
  'Sanctions should create account-only notifications');
assert.ok(moderation.indexOf('INSERT INTO astatradon.support_notifications') < moderation.indexOf('await transaction.CommitAsync(ct)'),
  'Notification must commit atomically with the sanction');

assert.match(community, /LEFT JOIN astatradon\.support_tickets t ON t\.id=n\.ticket/,
  'Notification feed should retain ticket notices and include account notices');
assert.match(community, /type=hasTicket\?"support":hasOperation\?"black_ops":"account"/,
  'Notification response should identify its category');
assert.match(community, /ticketId=hasTicket\?rd\.GetInt64\(1\):0L/,
  'Account-only notices should preserve the existing non-null ticketId contract for older clients');
assert.match(community, /ctx\.Response\.Headers\.CacheControl="no-store"/,
  'Private notification responses should not be cached');
assert.match(website, /item\.type==='black_ops'[\s\S]*Отметить прочитанным/,
  'Website should render and acknowledge metadata-only BLACK OPS notifications safely');
assert.match(desktopClient, /SupportNotificationDto\(long Id,long TicketId[\s\S]*string Subject/,
  'Desktop notification contract should accept account-only notices');
assert.match(desktopUi, /accountNotice[\s\S]*Отметить прочитанным/,
  'Desktop notification center should allow acknowledging account-only notices');
assert.match(integration, /Applied warning was not delivered to the affected account notification feed/,
  'API integration suite should verify warning delivery to the target account');

console.log('PASS moderation notices are persisted atomically and shown in Website/Desktop account notifications');
