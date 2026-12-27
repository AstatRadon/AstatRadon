const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const server = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const websiteHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const website = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const desktop = fs.readFileSync(path.join(root, 'src/AstatRadon.Desktop/MainWindow.cs'), 'utf8');
const desktopApi = fs.readFileSync(path.join(root, 'src/AstatRadon.Desktop/CommunityApiClient.cs'), 'utf8');
const apiIntegration = fs.readFileSync(path.join(root, 'scripts/Test-CommunityApi.ps1'), 'utf8');

assert.match(server, /MapGet\("\/community\/role-catalog"/);
assert.match(server, /ResolveCommunityRoleFilterAsync/);
assert.match(server, /filter\.StartsWith\("role:"/);
assert.match(server, /WHERE role_key=\$1\)"\)/);
assert.match(server, /filter\.StartsWith\("status:"/);
assert.match(server, /professional_statuses WHERE status_key=\$1/);
assert.match(website, /api\('\/community\/role-catalog'\)/);
assert.match(website, /api\('\/community\/professional-status-catalog'\)/);
assert.match(website, /option\.value=`role:\$\{role\.key\}`/);
assert.match(website, /option\.value=`status:\$\{status\.key\}`/);
assert.doesNotMatch(website, /AdminModerator|AdminGroup|\['Аналитики \(профильный статус\)'/);
assert.match(apiIntegration, /roleFilter=status%3AAnalyst/);
assert.match(apiIntegration, /status%3A\$customStatusKey/);
assert.match(apiIntegration, /status%3Ano_such_status/);
assert.match(websiteHtml, /id="role-filter"/);
assert.doesNotMatch(websiteHtml, /<option value="(?:Owner|Admin|Moderator|Member)">/);
assert.match(desktopApi, /GetCommunityRoleCatalogAsync/);
assert.match(desktopApi, /"community\/role-catalog"/);
assert.match(desktop, /api\.GetCommunityRoleCatalogAsync\(\)/);
assert.match(desktop, /api\.GetProfessionalStatusCatalogAsync\(\)/);
assert.match(desktop, /Tag = \$"role:\{role\.Key\}"/);
assert.match(desktop, /Tag = \$"status:\{status\.Key\}"/);
assert.doesNotMatch(desktop, /AdminModerator|AdminGroup|Аналитики \(профильный статус\)/);
assert.doesNotMatch(desktop, /\("Владелец", "Owner"\).*\("Участник", "Member"\)/s);

console.log('PASS Website and Desktop role filters load the shared catalog and accept validated custom role keys');
