const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const files = [
  'sites/astatradon/src/control/control.css',
  'sites/astatradon/src/workspace/workspace.css',
  'src/AstatRadon.Server/wwwroot/control/control.css',
  'src/AstatRadon.Server/wwwroot/workspace/workspace.css',
];
for (const relative of files) {
  const css = fs.readFileSync(path.join(root, relative), 'utf8');
  assert.match(css, /(?:\.login-card|\.auth)\s+:focus-visible[\s\S]*?\.shell\s+:focus-visible\s*\{[^}]*outline:\s*2px solid #ff7849;[^}]*outline-offset:\s*3px;/,
    `${relative} should provide a visible keyboard focus ring for login and app controls`);
}
console.log('PASS Workspace and Control Center expose visible focus rings for keyboard users in both site and API-served CSS');
