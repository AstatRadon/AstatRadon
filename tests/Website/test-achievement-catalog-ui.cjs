const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const definitions = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/AchievementProgression.cs'), 'utf8');
const endpoints = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const adminHtml = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/control/index.html'), 'utf8');
const adminJs = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/control/control.js'), 'utf8');
const websiteAdminHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/control/index.html'), 'utf8');
const websiteAdminJs = fs.readFileSync(path.join(root, 'sites/astatradon/src/control/control.js'), 'utf8');
const catalogJs = fs.readFileSync(path.join(root, 'website/achievements/achievements.js'), 'utf8');
const catalogHtml = fs.readFileSync(path.join(root, 'website/achievements/index.html'), 'utf8');
const profileJs = fs.readFileSync(path.join(root, 'website/profile/profile.js'), 'utf8');
const profileHtml = fs.readFileSync(path.join(root, 'website/profile/index.html'), 'utf8');
const profileCss = fs.readFileSync(path.join(root, 'website/profile/profile.css'), 'utf8');

for (const rarity of ['Common', 'Uncommon', 'Rare', 'Epic', 'Legendary', 'Mythic', 'Unique']) {
  assert.match(definitions, new RegExp(`"${rarity}"`), `server catalog should include ${rarity}`);
  assert.ok(catalogJs.includes(`${rarity}:`), `website catalog should render ${rarity}`);
  assert.ok(profileJs.includes(`${rarity}:`), `public profiles should render ${rarity}`);
}
assert.match(definitions, /Limited:\s*true/i);
assert.match(definitions, /AchievementMetric\.HelpfulVotes/);
assert.match(definitions, /AchievementMetric\.WinterCourse/);
assert.match(endpoints, /hidden_\{index\+1:00\}/, 'unearned hidden awards should receive opaque public identifiers');
assert.match(endpoints, /achievement_awarded/);
assert.match(endpoints, /IsOwner\(actor\.Value\.Id,actor\.Value\.Role,ownerAccountId\)/);
for (const code of ['early_access', 'bug_hunter']) {
  assert.ok(adminHtml.includes(`value="${code}"`), `owner award selector should expose ${code}`);
}
assert.match(adminHtml, /id="achievement-form"[\s\S]*?name="target"[\s\S]*?UUID аккаунта/, 'award form must collect the UUID expected by its API route');
assert.match(adminJs, /achievement-form[\s\S]*?d\.get\('target'\)/, 'award handler must read the form target field');
assert.match(adminJs, /account\/admin\/achievements\/\$\{encodeURIComponent\(target\)\}/, 'award handler must send the target UUID to the API');
assert.match(websiteAdminHtml, /id="achievement-form"[\s\S]*?name="target"[\s\S]*?pattern="\[0-9a-fA-F\]\{8\}/, 'Website award form must validate its UUID field');
assert.match(websiteAdminJs, /achievement-form[\s\S]*?d\.get\('target'\)[\s\S]*?button\.disabled=true/, 'Website award handler must read its UUID and prevent repeat submission');
assert.doesNotMatch(adminHtml, /value="founder"/, 'Founder must remain system assigned');
assert.match(catalogJs, /item\.limited \|\| item\.available === false/);
assert.match(catalogHtml, /achievements\.js\?v=20261202-server-progress/);
assert.match(profileJs, /items\.slice\(0,100\)/, 'profile should show the full 67-entry achievement catalog');
assert.match(profileJs, /if\(item\.earnedAt\)/, 'public profile should show award dates');
for (const label of ['Обычное', 'Необычное', 'Редкое', 'Эпическое', 'Легендарное', 'Мифическое', 'Уникальное']) {
  assert.ok(profileJs.includes(label), `public profiles should localize ${label} rarity`);
}
assert.match(profileCss, /achievementBadge\.mythic/);
assert.match(profileCss, /achievementBadge\.unique/);
assert.match(profileHtml, /profile\.js\?v=20261202-achievement-catalog/);

console.log('PASS server verified achievement catalog, hidden metadata, owner controls, rarity rendering, and full public profile badges');
