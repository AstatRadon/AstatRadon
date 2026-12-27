const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '..');
const source = fs.readFileSync(path.join(root, 'src/localization/ru-RU.js'), 'utf8');
const translatedText = { nodeValue: 'Overview', parentElement: { tagName: 'H1' } };
const option = {
  tagName: 'OPTION',
  value: '',
  hasAttribute: (name) => name === 'value' ? false : false
};
const channelText = { nodeValue: 'Stable', parentElement: option };
const placeholder = {
  attributes: { placeholder: 'Username' },
  hasAttribute(name) { return Object.hasOwn(this.attributes, name); },
  getAttribute(name) { return this.attributes[name]; },
  setAttribute(name, value) { this.attributes[name] = value; }
};
const nodes = [translatedText, channelText];
const body = { nodeType: 1, querySelectorAll: () => [placeholder], hasAttribute: () => false };
let observeMutations;
const document = {
  body,
  title: 'ASTAT Control Center',
  createTreeWalker: (root) => {
    if (root !== body) return { nextNode: () => null };
    let index = 0;
    return { nextNode: () => nodes[index++] ?? null };
  },
  querySelectorAll: () => [placeholder]
};
const window = {};
class MockMutationObserver {
  constructor(callback) { observeMutations = callback; }
  observe(target, options) { this.target = target; this.options = options; }
}
vm.runInNewContext(source, { document, NodeFilter: { SHOW_TEXT: 4 }, MutationObserver: MockMutationObserver, window });
assert.equal(translatedText.nodeValue, 'Обзор');
assert.equal(channelText.nodeValue, 'Стабильный');
assert.equal(option.value, 'Stable', 'visible option translation must preserve its API value');
assert.equal(placeholder.attributes.placeholder, 'Имя пользователя');
assert.equal(window.astatText('Alpha'), 'Альфа');
assert.equal(window.astatRole('Admin'), 'Администратор');
for (const [rank, russian] of Object.entries({
  Recruit: 'Новобранец', Intern: 'Стажёр', Operator: 'Оператор', Researcher: 'Исследователь',
  Analyst: 'Аналитик', SeniorAnalyst: 'Старший аналитик', Specialist: 'Специалист',
  Expert: 'Эксперт', LeadExpert: 'Ведущий эксперт', Master: 'Мастер',
  EliteSpecialist: 'Элитный специалист', Legend: 'Легенда ASTAT'
})) assert.equal(window.astatText(rank), russian, `rank ${rank} should have a Russian label`);
for (const [rank, russian] of Object.entries({ Ghost: 'Призрак', Elite: 'Элита', Phantom: 'Фантом' }))
  assert.equal(window.astatText(rank), russian, `legacy rank ${rank} should remain localized for older APIs`);
assert.equal(window.astatText('Normal'), 'Обычный');
assert.equal(window.astatText('Dispatch'), 'Новости');
assert.equal(window.astatText('Nexus'), 'Nexus');
assert.equal(window.astatText('ASTAT Nexus'), 'ASTAT Nexus');
assert.equal(window.astatText('◉　Nexus'), '◉　Nexus');
assert.equal(window.astatText('ASTAT NEXUS / MODERATION'), 'ASTAT NEXUS / МОДЕРАЦИЯ');
assert.equal(window.astatText('⌘　Arsenal'), '⌘　Арсенал');
assert.equal(window.astatText('ASTATRADON / PLATFORM'), 'ASTATRADON / ПЛАТФОРМА');
assert.equal(window.astatLocale, 'ru-RU');
assert.equal(window.astatText('OSINT Fundamentals'), 'Основы OSINT');
assert.equal(window.astatText('ASTATRADON / ARSENAL'), 'ASTATRADON / АРСЕНАЛ');
assert.match(fs.readFileSync(path.join(root, 'src/demo.js'), 'utf8'), /demoLocation\.textContent\s*=\s*'ASTATRADON \/ ARSENAL'/,
  'the homepage demo location label should stay aligned with the shared translation');
assert.equal(window.astatText('PUBLIC GEO OBSERVATIONS'), 'ПУБЛИЧНЫЕ ГЕОГРАФИЧЕСКИЕ НАБЛЮДЕНИЯ');
assert.equal(window.astatText('Intelligence World Map'), 'Карта мировой сетевой инфраструктуры');
assert.equal(window.astatText('Markers show the reported location of network infrastructure only; they never represent a threat actor\'s physical location.'),
  'Маркеры показывают только указанное расположение сетевой инфраструктуры и никогда не обозначают физическое местоположение злоумышленника.');
const intelligenceMapSource = fs.readFileSync(path.join(root, 'src/intelligence/map.js'), 'utf8');
for (const label of ['PUBLIC GEO OBSERVATIONS', 'Intelligence World Map', 'Markers show the reported location of network infrastructure only; they never represent a threat actor\\\'s physical location.']) {
  assert.ok(intelligenceMapSource.includes(label), `map UI localization fixture should remain aligned with ${label}`);
  assert.notEqual(window.astatText(label.replaceAll("\\'", "'")), label.replaceAll("\\'", "'"), `dynamic map label needs Russian localization: ${label}`);
}
assert.equal(window.astatText('Authentication Log: Source Address'), 'Журнал аутентификации: адрес источника');
assert.equal(window.astatText('Easy'), 'Простой');
const repositoryRoot = path.resolve(root, '../..');
const achievementDisplay = fs.readFileSync(path.join(repositoryRoot, 'src/AstatRadon.Core/Models/AchievementDisplayText.cs'), 'utf8');
const achievementTitles = achievementDisplay.match(/Titles\s*=\s*new Dictionary[\s\S]*?\n    };/)?.[0] ?? '';
assert.notEqual(achievementTitles, '', 'the shared achievement title catalog should be discoverable');
for (const [, title] of achievementTitles.matchAll(/\["([^"]+)"\]\s*=\s*"[^"]+"/g)) {
  assert.notEqual(window.astatText(title), title, `website must localize achievement title ${title}`);
}
const achievementsClient = fs.readFileSync(path.join(root, 'src/achievements/achievements.js'), 'utf8');
assert.match(achievementsClient, /window\.astatText\?\.\(item\.title\)/, 'achievement catalog titles should use the shared locale');
assert.match(achievementsClient, /window\.astatText\?\.\(item\.rarity\)/, 'achievement rarity labels should use the shared locale');
const profileClient = fs.readFileSync(path.join(root, 'src/profile/profile.js'), 'utf8');
assert.match(profileClient, /window\.astatRole\?\.\(p\.role\)/, 'public profile role labels should use the shared locale');
assert.match(profileClient, /window\.astatText\?\.\(p\.rank\)/, 'public profile rank labels should use the shared locale');
const workspaceClient = fs.readFileSync(path.join(root, 'src/workspace/workspace.js'), 'utf8');
assert.match(workspaceClient, /function displayRole\(role\)\{return window\.astatRole\?\.\(role\)\|\|role\}/, 'Workspace role labels should use the shared Russian locale while preserving unknown role values');
assert.match(workspaceClient, /role\.textContent=displayRole\(m\.role\)/, 'community message roles should be localized for display');
assert.match(workspaceClient, /\$\('#identity-name'\),`\$\{currentUser\} · \$\{displayRole\(currentRole\)\}`/, 'signed-in identity should display a localized role');
assert.match(workspaceClient, /\$\{displayRole\(m\.role\)\} · \$\{m\.channel\}/, 'community search results should display localized roles');
assert.match(workspaceClient, /'API Required':'Требуется API'/, 'workspace catalog should localize API-gated tool status');
assert.match(workspaceClient, /'Coming Soon':'Скоро'/, 'workspace catalog should localize unavailable tool status');
assert.match(workspaceClient, /const effectiveStatus=status==='Ready'&&!hasWorkspaceToolAction\(tool\)\?'Coming Soon':status;/, 'workspace catalog should downgrade unavailable placeholder tools');
assert.match(workspaceClient, /b\.textContent=availabilityLabel\(effectiveStatus\)/, 'workspace catalog should localize the effective tool status');
const intelligenceMap = fs.readFileSync(path.join(root, 'src/intelligence/map.js'), 'utf8');
assert.match(intelligenceMap, /'Требуется API'/, 'threat map should localize provider API requirements');
const homepage = fs.readFileSync(path.join(root, 'src/index.html'), 'utf8');
assert.match(homepage, /ПУБЛИЧНЫЕ ИСТОЧНИКИ · ЗАГРУЗКА/, 'threat map preview should localize its loading label');
assert.match(homepage, /для URLhaus и ThreatFox необходимы серверные API-ключи/i, 'homepage should explain API-key requirements in Russian');
assert.equal(document.title, 'Центр управления ASTAT');
const dynamicText = { nodeType: 3, nodeValue: 'Users', parentElement: { tagName: 'H2' } };
observeMutations([{ type: 'childList', addedNodes: [dynamicText] }]);
assert.equal(dynamicText.nodeValue, 'Пользователи', 'newly rendered backend-driven UI text should be translated');
const dynamicRank = { nodeType: 3, nodeValue: 'Recruit', parentElement: { tagName: 'SPAN' } };
observeMutations([{ type: 'childList', addedNodes: [dynamicRank] }]);
assert.equal(dynamicRank.nodeValue, 'Новобранец', 'server-provided rank labels should use Russian display text');

function htmlFiles(directory) {
  return fs.readdirSync(directory, { withFileTypes: true }).flatMap((entry) => {
    // Dedicated BLACK OPS RU/EN pages are validated by tests/Website/test-black-ops-public.cjs.
    if (directory === path.join(root, 'src') && entry.isDirectory() && ['terms', 'privacy', 'black-ops', 'docs', 'about', 'trust', 'mission', 'security', 'pricing', 'legal', 'transparency', 'downloads', 'faq'].includes(entry.name)) return [];
    if (directory === path.join(root, 'src/status') && entry.isDirectory() && entry.name === 'en') return [];
    const target = path.join(directory, entry.name);
    return entry.isDirectory() ? htmlFiles(target) : entry.name === 'index.html' ? [target] : [];
  });
}

const pages = htmlFiles(path.join(root, 'src'));
const achievementsPage = fs.readFileSync(path.join(root, 'src/achievements/index.html'), 'utf8');
for (const label of ['Академия', 'Сообщество', 'РАНГ ASTAT', '<h1>Достижения</h1>', 'решения владельца']) {
  assert.ok(achievementsPage.includes(label), `achievement page static interface should be Russian: ${label}`);
}
const expectedPages = [
  'index.html', 'academy/index.html', 'achievements/index.html', 'control/index.html',
  'forum/index.html', 'intelligence/index.html', 'map/index.html', 'profile/index.html',
  'moderation-appeals/index.html', 'releases/index.html', 'reset/index.html', 'roadmap/index.html', 'status/index.html',
  'support/index.html', 'tools/index.html', 'workspace/index.html'
];
assert.deepEqual(pages.map((page) => path.relative(path.join(root, 'src'), page).replaceAll(path.sep, '/')).sort(),
  expectedPages.sort(), 'localization inventory must cover every public website entry page');
for (const page of pages) {
  const html = fs.readFileSync(page, 'utf8');
  assert.match(html, /<html\s+lang="ru"/i, `${path.relative(root, page)} must default to Russian`);
  assert.match(html, /<script src="\/localization\/ru-RU\.js(?:\?[^\"]*)?"(?: defer)?><\/script>/, `${path.relative(root, page)} must load the shared locale resource`);
}
const resetHtml = fs.readFileSync(path.join(root, 'src/reset/index.html'), 'utf8');
assert.match(resetHtml, /<script src="\/localization\/ru-RU\.js(?:\?[^\"]*)?" defer><\/script>/,
  'reset page localization must wait until document.body exists');
const staticUiWhitelist = new Set(['A', 'AR', 'AR  /  RADON', 'ASTAT', 'AstatRadon', 'Nexus', 'ASTAT Nexus', '◉　Nexus', 'API', '● API', 'IP', 'CISA KEV', 'NIST NVD', 'PostgreSQL', 'SHA-256', 'GitHub ↗', 'astatradon.online', 'BLACK OPS', 'EXPOSE THE THREAT.', 'FOLLOW THE EVIDENCE.']);
const staticLabels = new Set();
for (const page of pages) {
  const html = fs.readFileSync(page, 'utf8')
    .replace(/<script\b[^>]*>[\s\S]*?<\/script>/gi, '')
    .replace(/<style\b[^>]*>[\s\S]*?<\/style>/gi, '');
  for (const match of html.matchAll(/<[^>]+>([^<>]+)</g)) {
    const label = match[1].replace(/&amp;/gi, '&').replace(/&(?:[a-z]+|#\d+);/gi, ' ').trim();
    if (/[A-Za-z]/.test(label) && !/[А-Яа-яЁё]/.test(label) && label.length < 100) staticLabels.add(label);
  }
}
const untranslated = [...staticLabels].filter((label) => window.astatText(label) === label && !staticUiWhitelist.has(label));
assert.deepEqual(untranslated, [], `static user-facing English labels need Russian mappings: ${untranslated.join(' | ')}`);
const statusClient = fs.readFileSync(path.join(root, 'src/status/status.js'), 'utf8');
assert.match(statusClient, /title\.textContent\s*=\s*tr\(item\.name\)/, 'health component names should be localized for display');
assert.match(statusClient, /state\.textContent\s*=\s*tr\(item\.state\)/, 'health state labels should be localized for display');
assert.match(statusClient, /state\.dataset\.state\s*=\s*item\.state/, 'health state keys must remain stable for styling and API semantics');
const releaseClient = fs.readFileSync(path.join(root, 'src/releases/releases.js'), 'utf8');
assert.match(releaseClient, /astatText\?\.\(item\.channel\)/, 'release channel names should be localized at render time');
assert.match(releaseClient, /МиБ/, 'release sizes should use Russian unit labels');
const roadmapClient = fs.readFileSync(path.join(root, 'src/roadmap/roadmap.js'), 'utf8');
assert.match(roadmapClient, /heading\.textContent=tr\(status\)/, 'roadmap statuses should be localized without changing filter keys');
const academyClient = fs.readFileSync(path.join(root, 'src/academy/academy.js'), 'utf8');
assert.match(academyClient, /astatText\?\.\(c\.title\)/, 'CTF titles should be localized at render time');
assert.match(academyClient, /astatText\?\.\(c\.difficulty\)/, 'composed CTF difficulty labels should be localized before rendering');
assert.match(academyClient, /ctfDifficultyLabels\[c\.difficulty\]\?\?window\.astatText/, 'CTF-specific difficulty labels should take precedence over generic translations');
assert.match(academyClient, /courseLevelLabel\(c\.level\)/, 'course levels should be localized in the catalog and lesson header');
assert.match(academyClient, /astatText\?\.\(progression\.rank\)/, 'Academy progression rank should use the shared Russian locale');
assert.match(academyClient, /astatText\?\.\(row\.rank\)/, 'Academy leaderboard ranks should use the shared Russian locale');
assert.match(academyClient, /astatText\?\.\(data\.rank\)/, 'CTF completion feedback should localize the server rank');
assert.equal(window.astatText('Recruit'), 'Новобранец', 'server rank keys should render as Russian labels');
const courses = JSON.parse(fs.readFileSync(path.join(root, 'src/academy/courses.json'), 'utf8'));
const ctf = JSON.parse(fs.readFileSync(path.join(root, 'src/academy/ctf.json'), 'utf8'));
for (const course of courses) assert.notEqual(window.astatText(course.title), course.title, `course title needs a Russian label: ${course.title}`);
for (const course of courses) {
  const displayLevel = course.level.replace(/^INTRO\b/, 'ВВЕДЕНИЕ').replace(/^SANDBOX\b/, 'ПЕСОЧНИЦА');
  assert.doesNotMatch(displayLevel, /\b(?:INTRO|SANDBOX)\b/, `course level needs Russian display text: ${course.level}`);
}
for (const challenge of ctf) {
  assert.notEqual(window.astatText(challenge.title), challenge.title, `CTF title needs a Russian label: ${challenge.title}`);
  assert.notEqual(window.astatText(challenge.difficulty), challenge.difficulty, `CTF difficulty needs a Russian label: ${challenge.difficulty}`);
}
console.log(`PASS centralized Russian localization runtime, option value preservation, and ${pages.length} page entry points`);
