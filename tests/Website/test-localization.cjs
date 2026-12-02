const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../../website');
const source = fs.readFileSync(path.join(root, 'localization/ru-RU.js'), 'utf8');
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
const workspaceClient = fs.readFileSync(path.join(root, 'workspace/workspace.js'), 'utf8');
const controlClient = fs.readFileSync(path.join(root, 'control/control.js'), 'utf8');
for (const usage of ['roleLabel(currentRole)', 'roleLabel(m.role)', 'roleLabel(p.role)']) assert.ok(workspaceClient.includes(usage), 'Workspace role label usage ' + usage + ' must be translated');
assert.match(controlClient, /roleLabel\(user\.role\).*roleLabel\(role\)/s, 'Control role labels must be translated');
assert.equal(window.astatAcademyLevel('INTRO · 8 МИН'), 'ВВЕДЕНИЕ · 8 МИН');
assert.equal(window.astatAcademyLevel('SANDBOX · 6 МИН'), 'ПРАКТИКУМ · 6 МИН');
assert.equal(window.astatAcademyLevel('ADVANCED · 10 МИН'), 'ADVANCED · 10 МИН', 'unknown future course levels should remain visible');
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
assert.equal(window.astatText('Nexus'), 'Нексус');
assert.equal(window.astatText('⌘　Arsenal'), '⌘　Арсенал');
assert.equal(window.astatText('ASTATRADON / PLATFORM'), 'ASTATRADON / ПЛАТФОРМА');
assert.equal(window.astatLocale, 'ru-RU');
assert.equal(window.astatText('OSINT Fundamentals'), 'Основы OSINT');
assert.equal(window.astatText('Authentication Log: Source Address'), 'Журнал аутентификации: адрес источника');
assert.equal(window.astatText('Easy'), 'Простой');
assert.equal(document.title, 'Центр управления ASTAT');
const dynamicText = { nodeType: 3, nodeValue: 'Users', parentElement: { tagName: 'H2' } };
observeMutations([{ type: 'childList', addedNodes: [dynamicText] }]);
assert.equal(dynamicText.nodeValue, 'Пользователи', 'newly rendered backend-driven UI text should be translated');
const dynamicRank = { nodeType: 3, nodeValue: 'Recruit', parentElement: { tagName: 'SPAN' } };
observeMutations([{ type: 'childList', addedNodes: [dynamicRank] }]);
assert.equal(dynamicRank.nodeValue, 'Новобранец', 'server-provided rank labels should use Russian display text');

function htmlFiles(directory) {
  return fs.readdirSync(directory, { withFileTypes: true }).flatMap((entry) => {
    const target = path.join(directory, entry.name);
    return entry.isDirectory() ? htmlFiles(target) : entry.name === 'index.html' ? [target] : [];
  });
}

const pages = htmlFiles(root);
const expectedPages = [
  'index.html', 'academy/index.html', 'achievements/index.html', 'control/index.html',
  'forum/index.html', 'intelligence/index.html', 'map/index.html', 'profile/index.html',
  'releases/index.html', 'reset/index.html', 'roadmap/index.html', 'status/index.html',
  'support/index.html', 'tools/index.html', 'workspace/index.html'
];
assert.deepEqual(pages.map((page) => path.relative(root, page).replaceAll(path.sep, '/')).sort(),
  expectedPages.sort(), 'localization inventory must cover every public website entry page');
for (const page of pages) {
  const html = fs.readFileSync(page, 'utf8');
  assert.match(html, /<html\s+lang="ru"/i, `${path.relative(root, page)} must default to Russian`);
  assert.match(html, /<script src="\/localization\/ru-RU\.js(?:\?[^\"]*)?"(?: defer)?><\/script>/, `${path.relative(root, page)} must load the shared locale resource`);
}
const resetHtml = fs.readFileSync(path.join(root, 'reset/index.html'), 'utf8');
assert.match(resetHtml, /<script src="\/localization\/ru-RU\.js" defer><\/script>/,
  'reset page localization must wait until document.body exists');
const staticUiWhitelist = new Set(['A', 'AR', 'AR  /  RADON', 'ASTAT', 'AstatRadon', 'API', '● API', 'IP', 'CISA KEV', 'NIST NVD', 'PostgreSQL', 'SHA-256', 'GitHub ↗', 'astatradon.online']);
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
const statusClient = fs.readFileSync(path.join(root, 'status/status.js'), 'utf8');
assert.match(statusClient, /title\.textContent\s*=\s*tr\(item\.name\)/, 'health component names should be localized for display');
assert.match(statusClient, /state\.textContent\s*=\s*tr\(item\.state\)/, 'health state labels should be localized for display');
assert.match(statusClient, /state\.dataset\.state\s*=\s*item\.state/, 'health state keys must remain stable for styling and API semantics');
const releaseClient = fs.readFileSync(path.join(root, 'releases/releases.js'), 'utf8');
assert.match(releaseClient, /astatText\?\.\(item\.channel\)/, 'release channel names should be localized at render time');
assert.match(releaseClient, /МиБ/, 'release sizes should use Russian unit labels');
const releasePage = fs.readFileSync(path.join(root, 'releases/index.html'), 'utf8');
assert.match(releasePage, /releases\.js\?v=20261202-catalog-bridge-r1/, 'release catalog changes should bypass stale browser-cached scripts');
const roadmapClient = fs.readFileSync(path.join(root, 'roadmap/roadmap.js'), 'utf8');
assert.match(roadmapClient, /heading\.textContent=tr\(status\)/, 'roadmap statuses should be localized without changing filter keys');
const academyClient = fs.readFileSync(path.join(root, 'academy/academy.js'), 'utf8');
assert.match(academyClient, /astatText\?\.\(c\.title\)/, 'CTF titles should be localized at render time');
assert.match(academyClient, /astatText\?\.\(c\.difficulty\)/, 'composed CTF difficulty labels should be localized before rendering');
assert.match(academyClient, /astatAcademyLevel\?\.\(c\.level\)/, 'course cards and lesson headings should render translated levels');
const academyPage = fs.readFileSync(path.join(root, 'academy/index.html'), 'utf8');
assert.match(academyPage, /academy\.js\?v=20261202-academy-l10n-r1/, 'Academy localization changes should bypass stale cached scripts');
const courses = JSON.parse(fs.readFileSync(path.join(root, 'academy/courses.json'), 'utf8'));
const ctf = JSON.parse(fs.readFileSync(path.join(root, 'academy/ctf.json'), 'utf8'));
for (const course of courses) assert.notEqual(window.astatText(course.title), course.title, `course title needs a Russian label: ${course.title}`);
for (const challenge of ctf) {
  assert.notEqual(window.astatText(challenge.title), challenge.title, `CTF title needs a Russian label: ${challenge.title}`);
  assert.notEqual(window.astatText(challenge.difficulty), challenge.difficulty, `CTF difficulty needs a Russian label: ${challenge.difficulty}`);
}
console.log(`PASS centralized Russian localization runtime, option value preservation, and ${pages.length} page entry points`);
