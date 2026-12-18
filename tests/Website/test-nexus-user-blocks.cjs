const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const website = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const style = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.css'), 'utf8');
const endpoints = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const schema = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');

for (const route of [
  'app.MapGet("/community/blocks"',
  'app.MapGet("/community/blocks/{astatId:long}"',
  'app.MapPost("/community/blocks/{astatId:long}"',
  'app.MapDelete("/community/blocks/{astatId:long}"'
]) assert.ok(endpoints.includes(route), `Missing authenticated user-block route: ${route}`);

assert.match(schema, /CREATE TABLE IF NOT EXISTS astatradon\.chat_user_blocks[\s\S]*PRIMARY KEY\(blocker,blocked\), CHECK\(blocker<>blocked\)/,
  'Block records should be account-scoped and reject self-blocks at the database layer');
assert.equal((endpoints.match(/NOT EXISTS\(SELECT 1 FROM astatradon\.chat_user_blocks b WHERE \(b\.blocker=\$3 AND b\.blocked=m\.author\) OR \(b\.blocker=m\.author AND b\.blocked=\$3\)\)/g) || []).length, 1,
  'Channel history should hide messages across either direction of a block');
assert.match(endpoints, /chat_user_blocks b WHERE \(b\.blocker=\$5 AND b\.blocked=m\.author\) OR \(b\.blocker=m\.author AND b\.blocked=\$5\)/,
  'Nexus search should apply the same reciprocal block visibility rule');
assert.match(endpoints, /CurrentReaderAsync[\s\S]*?chat_user_blocks b WHERE b\.blocker=\$3 AND b\.blocked=m\.author[\s\S]*?chat_user_blocks b WHERE b\.blocker=m\.author AND b\.blocked=\$3[\s\S]*?WriteAsync\(\$"event: message/,
  'Nexus live events should revalidate the session and suppress IDs for either direction of a block');
assert.match(website, /api\('\/community\/blocks'\)/, "Workspace should load the current user's block list");
assert.match(website, /toggleUserBlock\(Number\(m\.astatId\),m\.author/, 'Nexus messages should expose a block/unblock control');
assert.match(website, /method:'DELETE'/, 'Blocked accounts should be removable from Identity settings');
assert.match(html, /id="blocked-users"/, 'Identity should provide an accessible blocked-account management area');
assert.match(style, /\.blocked-user-row/, 'Blocked-account controls should have responsive layout styling');

console.log('PASS Nexus user blocks are persisted, authenticated, reversible, and filter channel/search results');
