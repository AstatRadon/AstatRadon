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
const catalogJs = fs.readFileSync(path.join(root, 'sites/astatradon/src/achievements/achievements.js'), 'utf8');
const catalogHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/achievements/index.html'), 'utf8');
const profileJs = fs.readFileSync(path.join(root, 'sites/astatradon/src/profile/profile.js'), 'utf8');
const profileHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/profile/index.html'), 'utf8');
const profileCss = fs.readFileSync(path.join(root, 'sites/astatradon/src/profile/profile.css'), 'utf8');
const localization = fs.readFileSync(path.join(root, 'sites/astatradon/src/localization/ru-RU.js'), 'utf8');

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
assert.match(catalogJs, /item\.limited \|\| item\.seasonal \|\| item\.availableUntil/,
  'catalog should distinguish time-limited and seasonal awards');
assert.match(catalogJs, /Доступность завершена/);
assert.match(catalogJs, /Intl\.DateTimeFormat\('ru-RU'/, 'availability dates should be rendered in Russian using UTC');
assert.match(catalogHtml, /achievements\.js\?v=20261206-rarity-colors-r1/);
assert.match(catalogHtml, /achievements\.css\?v=20261206-rarity-colors-r1/, 'catalog rarity styles should use a cache-busted URL');
assert.match(profileJs, /items\.slice\(0,100\)/, 'profile should retain a 100-award render limit for future catalog growth');
assert.match(profileJs, /item\.earnedAt/, 'public profile should show server-provided award dates');
assert.match(profileJs, /Intl\.DateTimeFormat\('ru-RU'/, 'award dates should be rendered in Russian using UTC');
for (const label of ['Обычная', 'Необычная', 'Редкая', 'Эпическая', 'Легендарная', 'Мифическая', 'Уникальная']) {
  assert.ok(localization.includes(label), `public profiles should localize ${label} rarity`);
}
assert.match(catalogJs, /Uncommon: '#32D583'.*Mythic: '#A78BFA'.*Unique: '#FF4D0D'/);
assert.match(profileJs, /Uncommon:'#32D583'.*Mythic:'#A78BFA'.*Unique:'#FF4D0D'/);
assert.match(catalogHtml, /achievements\.js\?v=20261206-rarity-colors-r1/);
assert.match(profileCss, /achievementBadge\.mythic/);
assert.match(profileCss, /achievementBadge\.unique/);
assert.match(profileCss, /achievementBadge \.earnedAt/);
assert.match(profileHtml, /profile\.js\?v=20261206-rarity-colors-r1/);
assert.match(profileHtml, /profile\.css\?v=20261206-rarity-colors-r1/);

console.log('PASS server verified achievement catalog, hidden metadata, owner controls, rarity rendering, and full public profile badges');
