const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const read = file => fs.readFileSync(path.join(root, file), 'utf8');
const api = read('src/AstatRadon.Server/CommunityEndpoints.cs');
const schema = read('src/AstatRadon.Server/Program.cs');
const desktopApi = read('src/AstatRadon.Desktop/CommunityApiClient.cs');
const desktop = read('src/AstatRadon.Desktop/MainWindow.cs');
const web = read('sites/astatradon/src/workspace/direct-messages.js');
const html = read('sites/astatradon/src/workspace/index.html');
const css = read('sites/astatradon/src/workspace/direct-messages.css');
const integration = read('scripts/Test-CommunityApi.ps1');

for (const route of [
  'app.MapGet("/community/dialogs"',
  'app.MapPost("/community/dialogs"',
  'app.MapGet("/community/dialogs/{id:long}/messages"',
  'app.MapPost("/community/dialogs/{id:long}/messages"',
]) assert.ok(api.includes(route), `Missing direct-message API route: ${route}`);

assert.match(schema, /CREATE TABLE IF NOT EXISTS astatradon\.community_dialogs[\s\S]*UNIQUE \(participant_low, participant_high\)/,
  'Dialog pairs must be unique and stored in the shared PostgreSQL database');
assert.match(schema, /CREATE TABLE IF NOT EXISTS astatradon\.community_direct_messages[\s\S]*CHECK \(length\(body\) BETWEEN 1 AND 4000\)/,
  'Direct messages need bounded database-enforced bodies');
assert.match(api, /participant_low=\$1 OR d\.participant_high=\$1/, 'Dialog list must be scoped to the authenticated participant');
assert.match(api, /d\.participant_low=\$2 OR d\.participant_high=\$2/, 'History reads must enforce participant membership');
assert.match(api, /NOT EXISTS\(SELECT 1 FROM astatradon\.chat_user_blocks/, 'Direct messages must respect reciprocal account blocks');
assert.match(api, /Headers\.CacheControl = "no-store"/, 'Private dialog responses must not be cached');
assert.match(api, /request\.Body\.Trim\(\)\.Length is < 1 or > 4000/, 'Send endpoint must enforce the message size bound');

for (const name of ['GetDirectDialogsAsync', 'OpenDirectDialogAsync', 'GetDirectMessagesAsync', 'SendDirectMessageAsync'])
  assert.ok(desktopApi.includes(name), `Desktop API client is missing ${name}`);
assert.match(desktop, /OpenDirectDialogAsync\(astatId\)/, 'Desktop UI must open a dialog by ASTAT ID');
assert.match(desktop, /GetDirectMessagesAsync\(dialogId/, 'Desktop UI must retrieve direct history through the shared API');
assert.match(desktop, /SendDirectMessageAsync\(dialogId/, 'Desktop UI must send through the shared API');

assert.match(html, /id="direct-section"/, 'Workspace should provide a distinct personal-dialog section');
assert.match(html, /id="direct-recipient"/, 'Workspace should allow recipient ASTAT ID entry');
assert.match(html, /direct-messages\.js\?v=20261214-chronological-r1/, 'Workspace must use the cache-busted chronological direct-message renderer');
assert.match(web, /api\('\/community\/dialogs'/, 'Workspace should negotiate dialog support with the authenticated API');
assert.match(web, /textContent = message\.body/, 'Private message bodies must be rendered as text');
assert.match(web, /for\s*\(const message of rows\.slice\(\)\.reverse\(\)\)/, 'Private history returned newest-first by the API must render chronologically');
assert.match(web, /currentDirectDialogId !== null/, 'Workspace should switch composer/history behavior for private dialogs');
assert.match(web, /chatStreamController\?\.abort\(\)/, 'Opening a direct dialog should stop the public-channel event stream');
assert.match(css, /@media\(max-width:800px\)/, 'Personal dialog controls need a narrow-screen layout');

for (const check of [
  'denies non-participant access',
  'cannot read direct history',
  'cannot send direct message',
  'direct message body bound',
]) assert.ok(integration.includes(check), `Missing isolated API integration assertion: ${check}`);

console.log('PASS Nexus direct messages are shared across API, Desktop, and Workspace with participant, block, cache, and input guards');
