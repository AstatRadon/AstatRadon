const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const webControl = fs.readFileSync(path.join(root, 'sites/astatradon/src/control/control.js'), 'utf8');
const serverControl = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/control/control.js'), 'utf8');
const api = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
const profile = fs.readFileSync(path.join(root, 'src/AstatRadon.Core/Models/ProfileResponse.cs'), 'utf8');

if (webControl !== serverControl) throw new Error('Website and Server Control Center JavaScript must stay byte-for-byte synchronized.');
for (const [label, pattern, source] of [
  ['role hierarchy endpoint is authenticated and permission gated', /MapGet\("\/account\/admin\/role-hierarchy"[\s\S]*?ReadAdminActor\(db, ctx, ct\)[\s\S]*?RolePermissions\.HasAsync\([\s\S]*?ModerateCommunity[\s\S]*?CacheControl = "no-store"/, api],
  ['role priorities come from the persisted server catalog', /SELECT role_key,priority FROM astatradon\.platform_roles ORDER BY priority DESC,role_key/, api],
  ['Control Center keeps the server role key and loads actual hierarchy', /currentRoleKey = data\.currentRole[\s\S]*?api\('\/account\/admin\/role-hierarchy'\)[\s\S]*?rolePriorities = new Map\(/, webControl],
  ['role assignment uses the server catalog and assignable priorities', /candidate\.assignable === true[\s\S]*?candidate\.priority < actorRank[\s\S]*?candidate\.priority !== targetRank/, webControl],
  ['channel policies load role and professional-status catalogs', /api\('\/community\/role-catalog'\)[\s\S]*?api\('\/community\/professional-status-catalog'\)[\s\S]*?candidate\.assignable[\s\S]*?statusCatalog[\s\S]*?selectedOptions/, webControl],
  ['moderation uses server role priorities and server-computed capabilities', /rolePriorities\.get\(item\.role\)[\s\S]*?activeCapabilities\.canManageAccounts[\s\S]*?activeCapabilities\.canModerateCommunity/, webControl],
  ['profile exposes the server-computed ManageAccounts capability', /bool CanManageAccounts = false/, profile],
]) if (!pattern.test(source)) throw new Error(`Missing dynamic RBAC behavior: ${label}`);

if (/const ranks\s*=\s*\{\s*Owner:|Object\.entries\(ranks\)|new\[\]\s*\{\s*"Admin"\s*,\s*"Moderator"/.test(webControl))
  throw new Error('Administrative role hierarchy must not use a client-side hard-coded role list.');

console.log('PASS Control Center role hierarchy and assignable roles are loaded from the shared backend catalog');
