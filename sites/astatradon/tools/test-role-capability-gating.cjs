const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '..');
const control = fs.readFileSync(path.join(root, 'src/control/control.js'), 'utf8');
const controlHtml = fs.readFileSync(path.join(root, 'src/control/index.html'), 'utf8');
const workspace = fs.readFileSync(path.join(root, 'src/workspace/workspace.js'), 'utf8');
const endpoints = fs.readFileSync(path.join(root, '../../src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const program = fs.readFileSync(path.join(root, '../../src/AstatRadon.Server/Program.cs'), 'utf8');
const profile = fs.readFileSync(path.join(root, '../../src/AstatRadon.Core/Models/ProfileResponse.cs'), 'utf8');

assert.match(profile, /bool CanManageAcademy = false/);
assert.match(program, /CanManageAcademy:\s*await RolePermissions\.HasAsync\([^\n]*PlatformPermission\.ManageAcademy/);
assert.match(endpoints, /PlatformPermission\.PublishNews/);
assert.match(endpoints, /PlatformPermission\.ManageAcademy/);
assert.match(control, /document\.querySelector\('\[data-view="academy"\]'\)\.hidden\s*=\s*capabilities\.canManageAcademy\s*!==\s*true/);
assert.match(control, /document\.querySelector\('\[data-view="newsroom"\]'\)\.hidden\s*=\s*capabilities\.canPublishNews\s*!==\s*true/);
assert.match(control, /document\.querySelector\('\[data-view="support"\]'\)\.hidden\s*=\s*capabilities\.canManageSupport\s*!==\s*true/);
assert.match(control, /if\s*\(capabilities\.canPublishNews\s*===\s*true\)\s*loadNewsroom\(\)/);
assert.match(control, /if\s*\(capabilities\.canManageSupport\s*===\s*true\)\s*loadSupport\(\)/);
assert.match(control, /capabilities\.canPublishNews\s*===\s*true/);
assert.match(control, /capabilities\.canManageSupport\s*===\s*true/);
assert.match(control, /if\s*\(!accessToken\)\s*return;/);
const profileProjection = control.indexOf("capabilities = (await api('/account/profile')).capabilities || {};");
const protectedViewFiltering = control.indexOf("document.querySelector('[data-view=\"roles\"]').hidden = !canManageRoles;");
const appReveal = control.indexOf("login.classList.add('hidden'); app.classList.remove('hidden');");
assert.ok(profileProjection >= 0 && profileProjection < protectedViewFiltering && protectedViewFiltering < appReveal,
  'the console must stay hidden until server capabilities are applied to protected navigation');
assert.match(workspace, /currentCapabilities\.canPublishNews\s*===\s*true/);
assert.match(workspace, /currentCapabilities\.canModerateCommunity\s*===\s*true/);
assert.doesNotMatch(workspace, /\['Owner','Admin','Moderator'\]\.includes\(currentRole\)/);

assert.match(control, /document\.querySelector\('#academy-progression-panel'\)\.hidden\s*=\s*!isOwner/);
assert.match(controlHtml, /id="academy-progression-panel"/);
assert.match(controlHtml, /право ManageAcademy перед сохранением/);
assert.match(controlHtml, /control\.js\?v=20261218-admin-security-policies-r1/);

console.log('PASS Website admin controls follow server-computed news, Academy, and moderation capabilities');
