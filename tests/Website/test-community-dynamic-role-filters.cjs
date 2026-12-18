const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const server = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const websiteHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const website = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const desktop = fs.readFileSync(path.join(root, 'src/AstatRadon.Desktop/MainWindow.cs'), 'utf8');
const desktopApi = fs.readFileSync(path.join(root, 'src/AstatRadon.Desktop/CommunityApiClient.cs'), 'utf8');

assert.match(server, /MapGet\("\/community\/role-catalog"/);
assert.match(server, /ResolveCommunityRoleFilterAsync/);
assert.match(server, /filter\.StartsWith\("role:"/);
assert.match(server, /WHERE role_key=\$1\)"\)/);
assert.match(website, /api\('\/community\/role-catalog'\)/);
assert.match(website, /option\.value=`role:\$\{role\.key\}`/);
assert.match(websiteHtml, /id="role-filter"/);
assert.doesNotMatch(websiteHtml, /<option value="(?:Owner|Admin|Moderator|Member)">/);
assert.match(desktopApi, /GetCommunityRoleCatalogAsync/);
assert.match(desktopApi, /"community\/role-catalog"/);
assert.match(desktop, /api\.GetCommunityRoleCatalogAsync\(\)/);
assert.match(desktop, /Tag = \$"role:\{role\.Key\}"/);
assert.doesNotMatch(desktop, /\("Владелец", "Owner"\).*\("Участник", "Member"\)/s);

console.log('PASS Website and Desktop role filters load the shared catalog and accept validated custom role keys');
