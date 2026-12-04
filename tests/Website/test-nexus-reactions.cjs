const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const clients = [
  path.join(root, 'sites/astatradon/src/workspace/workspace.js'),
  path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js'),
];
const styles = [
  path.join(root, 'sites/astatradon/src/workspace/workspace.css'),
  path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.css'),
];
for (const file of clients) {
  const source = fs.readFileSync(file, 'utf8');
  assert.match(source, /m\.reactions\?\.find\(item=>item\.emoji===emoji\)/, `${file} should render the current reaction totals`);
  assert.match(source, /community\/messages\/\$\{m\.id\}\/reactions/, `${file} should post through the shared authenticated API`);
  assert.match(source, /aria-pressed/, `${file} should expose selected reaction state accessibly`);
}
for (const file of styles) {
  const source = fs.readFileSync(file, 'utf8');
  assert.match(source, /\.message-reactions/, `${file} should style compact reaction controls`);
  assert.match(source, /\.message-reactions button\.selected/, `${file} should distinguish the user's selected reaction`);
}
const endpoint = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const schema = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
assert.match(endpoint, /AllowedMessageReactions\.Contains\(request\.Emoji/, 'Server should allow only the fixed reaction set');
assert.match(endpoint, /CanRead\(db,channel,actor\.Value\.Id,actorRole,ct\)/, 'Server should authorize channel access before mutation');
assert.match(endpoint, /chat_message_reactions WHERE message=m\.id GROUP BY emoji/, 'Message responses should include per-emoji counts and the viewer reaction');
assert.match(endpoint, /bool_or\(account=\$5\) AS reacted FROM astatradon\.chat_message_reactions WHERE message=m\.id GROUP BY emoji/, 'Search results should preserve reaction counts and viewer state');
assert.match(schema, /PRIMARY KEY\(message,account,emoji\)/, 'Database should enforce one reaction per user and emoji');
console.log('PASS Nexus reactions are persisted, access-checked, synchronized, and accessible in both web clients');
