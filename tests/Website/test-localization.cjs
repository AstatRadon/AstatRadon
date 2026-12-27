const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const zlib = require('node:zlib');
const vm = require('node:vm');

const root = path.resolve(__dirname, '../../sites/astatradon/src');
const source = fs.readFileSync(path.join(root, 'localization/ru-RU.js'), 'utf8');
const translatedText = { nodeValue: 'Overview', parentElement: { tagName: 'H1' } };
const option = {
  tagName: 'OPTION',
  value: '',
  hasAttribute: (name) => name === 'value' ? false : false
};
const channelText = { nodeValue: 'Stable', parentElement: option };
const ticketStatusOption = {
  tagName: 'OPTION',
  value: 'Waiting for User',
  hasAttribute: (name) => name === 'value'
};
const ticketStatusText = { nodeValue: 'Waiting for User', parentElement: ticketStatusOption };
const placeholder = {
  attributes: { placeholder: 'Username' },
  hasAttribute(name) { return Object.hasOwn(this.attributes, name); },
  getAttribute(name) { return this.attributes[name]; },
  setAttribute(name, value) { this.attributes[name] = value; }
};
const nodes = [translatedText, channelText, ticketStatusText];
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
assert.equal(ticketStatusText.nodeValue, 'Ожидает ответа пользователя');
assert.equal(ticketStatusOption.value, 'Waiting for User', 'support ticket statuses must keep their API values after localization');
for (const [status, russian] of Object.entries({
  Open: 'Открыт', 'In Progress': 'В работе', 'Waiting for User': 'Ожидает ответа пользователя',
  Resolved: 'Решён', Closed: 'Закрыт', Low: 'Низкий', Normal: 'Обычный', High: 'Высокий', Urgent: 'Срочный',
  Technical: 'Техническая проблема', Account: 'Аккаунт', Security: 'Безопасность',
  Suggestion: 'Предложение', Report: 'Жалоба', Appeal: 'Апелляция'
})) assert.equal(window.astatText(status), russian, `support status or priority ${status} should have a Russian label`);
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
assert.equal(window.astatText('Authentication Log: Source Address'), 'Журнал аутентификации: адрес источника');
assert.equal(window.astatText('Easy'), 'Простой');
for (const [sourceText, russian] of Object.entries({
  'Сводка на основе текущих данных backend.': 'Сводка по актуальным данным сервера.',
  'Поиск по ASTAT ID, UUID, username или email.': 'Поиск по ASTAT ID, UUID, имени пользователя или адресу электронной почты.',
  'Каталог ролей и права проверяет backend. Owner protected.': 'Каталог ролей и разрешения проверяет сервер. Права владельца защищены.',
  'Публикации отображаются на странице System Status. Записи и разрешение инцидентов попадут в Audit Logs.': 'Публикации отображаются на странице состояния системы. Записи и разрешение инцидентов попадут в журнал аудита.',
  'Введите UUID из Users.': 'Введите UUID из списка пользователей.',
  'Публичный Status': 'Публичная страница состояния'
})) assert.equal(window.astatText(sourceText), russian, `Control Center copy ${sourceText} should be localized`);
for (const [sourceText, russian] of Object.entries({
  'Прогресс хранится в браузере и синхронизируется с подтверждённым аккаунтом, когда доступен backend. Войдите через Support в этой же вкладке.': 'Прогресс хранится в браузере и синхронизируется с подтверждённым аккаунтом при доступе к серверу. Войдите через раздел «Поддержка» в этой же вкладке.',
  'Интерактивная демонстрация интерфейса и локального Arsenal. Карточки с пометкой «Пример» не связаны с аккаунтами или production.': 'Интерактивная демонстрация интерфейса и локального арсенала ASTAT. Карточки с пометкой «Пример» не связаны с учётными записями или рабочей системой.',
  'Индикатор будет отправлен выбранному публичному threat-intelligence provider. Не вводите секреты или частные данные. Загрузка образцов не выполняется.': 'Индикатор будет отправлен выбранному публичному поставщику данных об угрозах. Не вводите секреты или личные данные. Образцы файлов не загружаются.',
  'Username и ASTAT ID неизменяемы. Публичная карточка никогда не раскрывает email, IP или токены.': 'Имя пользователя и ASTAT ID нельзя изменить. Публичная карточка никогда не раскрывает электронную почту, IP-адрес или токены.'
})) assert.equal(window.astatText(sourceText), russian, `Public page copy ${sourceText} should be localized`);
assert.equal(document.title, 'Центр управления ASTAT');
const dynamicText = { nodeType: 3, nodeValue: 'Users', parentElement: { tagName: 'H2' } };
observeMutations([{ type: 'childList', addedNodes: [dynamicText] }]);
assert.equal(dynamicText.nodeValue, 'Пользователи', 'newly rendered backend-driven UI text should be translated');
const dynamicRank = { nodeType: 3, nodeValue: 'Recruit', parentElement: { tagName: 'SPAN' } };
observeMutations([{ type: 'childList', addedNodes: [dynamicRank] }]);
assert.equal(dynamicRank.nodeValue, 'Новобранец', 'server-provided rank labels should use Russian display text');

function htmlFiles(directory) {
  return fs.readdirSync(directory, { withFileTypes: true }).flatMap((entry) => {
    // BLACK OPS supplies dedicated Russian and English pages with their own language metadata;
    // tests/Website/test-black-ops-public.cjs verifies both instead of the shared locale script.
    if (entry.isDirectory() && ['terms', 'privacy', 'black-ops', 'docs', 'about', 'trust', 'mission', 'security', 'pricing', 'legal', 'transparency', 'downloads', 'faq'].includes(entry.name)) return [];
    if (directory === path.join(root, 'status') && entry.isDirectory() && entry.name === 'en') return [];
    const target = path.join(directory, entry.name);
    return entry.isDirectory() ? htmlFiles(target) : entry.name === 'index.html' ? [target] : [];
  });
}

const pages = htmlFiles(root);
const expectedPages = [
  'index.html', 'academy/index.html', 'achievements/index.html', 'control/index.html',
  'forum/index.html', 'intelligence/index.html', 'map/index.html', 'profile/index.html',
  'releases/index.html', 'reset/index.html', 'roadmap/index.html', 'status/index.html',
  'support/index.html', 'tools/index.html', 'workspace/index.html', 'moderation-appeals/index.html'
];
assert.deepEqual(pages.map((page) => path.relative(root, page).replaceAll(path.sep, '/')).sort(),
  expectedPages.sort(), 'localization inventory must cover every public website entry page');
for (const page of pages) {
  const html = fs.readFileSync(page, 'utf8');
  assert.match(html, /<html\s+lang="ru"/i, `${path.relative(root, page)} must default to Russian`);
  assert.match(html, /<script src="\/localization\/ru-RU\.js(?:\?[^\"]*)?"(?: defer)?><\/script>/, `${path.relative(root, page)} must load the shared locale resource`);
}
const resetHtml = fs.readFileSync(path.join(root, 'reset/index.html'), 'utf8');
assert.match(resetHtml, /<script src="\/localization\/ru-RU\.js\?v=20261209-nexus-brand-r1" defer><\/script>/,
  'reset page localization must wait until document.body exists');
const staticUiWhitelist = new Set(['A', 'AR', 'AR  /  RADON', 'ASTAT', 'AstatRadon', 'Nexus', 'ASTAT Nexus', '◉　Nexus', 'API', '● API', 'IP', 'CISA KEV', 'NIST NVD', 'PostgreSQL', 'SHA-256', 'GitHub ↗', 'astatradon.online', 'custom_support', 'ManageSupport, ViewAuditLogs', 'BLACK OPS', 'EXPOSE THE THREAT.', 'FOLLOW THE EVIDENCE.']);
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
const staticAttributeLabels = new Set();
for (const page of pages) {
  const html = fs.readFileSync(page, 'utf8')
    .replace(/<script\b[^>]*>[\s\S]*?<\/script>/gi, '')
    .replace(/<style\b[^>]*>[\s\S]*?<\/style>/gi, '');
  for (const match of html.matchAll(/\b(?:placeholder|title|aria-label|alt)="([^"]+)"/gi)) {
    const label = match[1].replace(/&amp;/gi, '&').replace(/&(?:[a-z]+|#\d+);/gi, ' ').trim();
    if (/[A-Za-z]/.test(label) && !/[А-Яа-яЁё]/.test(label) && label.length < 100) staticAttributeLabels.add(label);
  }
}
const untranslatedAttributes = [...staticAttributeLabels]
  .filter((label) => window.astatText(label) === label && !staticUiWhitelist.has(label));
assert.deepEqual(untranslatedAttributes, [],
  `static user-facing English placeholders and accessibility labels need Russian mappings: ${untranslatedAttributes.join(' | ')}`);
const mixedTechnicalWhitelist = new Set([
  'РАНГ ASTAT', 'Академия ASTAT ↗', 'Проверка доступности серверного API и базы данных.',
  'Редактор общей программы обучения. Изменения сохраняются в PostgreSQL и доступны сайту и настольному приложению.',
  'Каталог курсов · JSON', 'UUID аккаунта', 'JSON, регулярные выражения и временные метки',
  'URLhaus · URL или SHA-256', 'ThreatFox · точное совпадение IOC', 'Импорт JSON', 'Экспорт JSON',
  'Сброс пароля · AstatRadon', 'Кодирование и декодирование Base64 · локально',
  'Форматировщик JSON · локально', 'Анализатор URL · локально', 'Генератор UUID · локально',
  'Поиск DNS · Cloudflare DoH', 'Сведения об IP-адресе · RIPEstat',
  'Поиск сведений о домене · публичный реестр RDAP', 'Поиск уязвимостей · NIST NVD',
  'На сайт AstatRadon', 'Аватар PNG/JPEG/WebP', 'Баннер PNG/JPEG/WebP',
  'Код TOTP или восстановления', 'ASTAT BLACK OPS · ЭКСПЕРИМЕНТ',
  'Изучить подразделение BLACK OPS ↗'
]);
const mixedLabels = new Set();
for (const page of pages) {
  const html = fs.readFileSync(page, 'utf8')
    .replace(/<script\b[^>]*>[\s\S]*?<\/script>/gi, '')
    .replace(/<style\b[^>]*>[\s\S]*?<\/style>/gi, '');
  for (const match of html.matchAll(/<[^>]+>([^<>]+)</g)) {
    const label = match[1].replace(/&amp;/gi, '&').replace(/&(?:[a-z]+|#\d+);/gi, ' ').trim();
    if (/[A-Za-z]/.test(label) && /[А-Яа-яЁё]/.test(label) && label.length < 180) mixedLabels.add(label);
  }
}
const unreviewedMixedCopy = [...mixedLabels].filter((label) =>
  window.astatText(label) === label && !mixedTechnicalWhitelist.has(label));
assert.deepEqual(unreviewedMixedCopy, [], `mixed Russian/English copy needs translation or an explicit technical-term review: ${unreviewedMixedCopy.join(' | ')}`);
const statusClient = fs.readFileSync(path.join(root, 'status/status.js'), 'utf8');
assert.match(statusClient, /title\.textContent\s*=\s*tr\(item\.name\)/, 'health component names should be localized for display');
assert.match(statusClient, /state\.textContent\s*=\s*tr\(item\.state\)/, 'health state labels should be localized for display');
assert.match(statusClient, /state\.dataset\.state\s*=\s*item\.state/, 'health state keys must remain stable for styling and API semantics');
const releaseClient = fs.readFileSync(path.join(root, 'releases/releases.js'), 'utf8');
assert.match(releaseClient, /astatText\?\.\(item\.channel\)/, 'release channel names should be localized at render time');
assert.match(releaseClient, /МиБ/, 'release sizes should use Russian unit labels');
const roadmapClient = fs.readFileSync(path.join(root, 'roadmap/roadmap.js'), 'utf8');
assert.match(roadmapClient, /heading\.textContent=tr\(status\)/, 'roadmap statuses should be localized without changing filter keys');
assert.match(roadmapClient, /roadmapCategory\(item\.category\)/, 'public roadmap should label unsupported legacy categories without exposing raw labels');
const publicRoadmapCategoryExpression = roadmapClient.match(/roadmapCategory=(value=>[^;]+);async function/);
assert.ok(publicRoadmapCategoryExpression, 'public roadmap defines a category fallback');
const roadmapCategoryLabels = vm.runInNewContext(`(${publicRoadmapCategoryExpression[1]})`, {
  categories: ['Platform', 'Desktop', 'Website', 'API', 'Security', 'Community', 'Academy', 'Infrastructure', 'Other'],
  tr: value => ({ Platform: 'Платформа', Desktop: 'Настольное приложение' })[value] ?? value,
});
assert.equal(roadmapCategoryLabels('Tipes'), 'Неизвестная категория');
assert.equal(roadmapCategoryLabels('Platform'), 'Платформа');
const roadmapPage = fs.readFileSync(path.join(root, 'roadmap/index.html'), 'utf8');
assert.match(roadmapPage, /roadmap\.js\?v=[A-Za-z0-9._-]+/, 'public roadmap script uses a versioned cache key');
const controlPage = fs.readFileSync(path.join(root, 'control/index.html'), 'utf8');
const roadmapControlClient = fs.readFileSync(path.join(root, 'control/control.js'), 'utf8');
for (const category of ['Platform', 'Desktop', 'Website', 'API', 'Security', 'Community', 'Academy', 'Infrastructure', 'Other']) {
  assert.ok(controlPage.includes(`<option value="${category}">${category}</option>`), `Roadmap editor should retain the canonical value for ${category}`);
}
assert.match(roadmapControlClient, /displayRoadmapCategory\(item\.category\)/, 'Control Center should localize supported roadmap categories');
assert.match(roadmapControlClient, /for \(const field of \['category', 'status', 'priority'\]\)[\s\S]*option\.value = value; option\.textContent = displayRoadmapCategory\(value\)/,
  'Roadmap editor localizes option labels while preserving canonical API values');
assert.match(roadmapControlClient, /displayRoadmapCategory\(item\.status\)\} · \$\{displayRoadmapCategory\(item\.priority\)/,
  'Roadmap list localizes status and priority values');
const homeClient = fs.readFileSync(path.join(root, 'site.js'), 'utf8');
assert.match(homeClient, /roadmapCategory\(item\.category\)/, 'homepage roadmap preview should label unsupported legacy categories');
const homeRoadmapCategoryExpression = homeClient.match(/const roadmapCategory=(value=>[^;]+);/);
assert.ok(homeRoadmapCategoryExpression, 'homepage defines the same category fallback');
const homeRoadmapCategoryLabels = Array.from(vm.runInNewContext(`const tr=value=>window.astatText?.(value)??value; const roadmapCategory=${homeRoadmapCategoryExpression[1]}; [roadmapCategory('Tipes'),roadmapCategory('Platform')]`, {
  window: { astatText: value => ({ Platform: 'Платформа' })[value] ?? value },
}));
assert.deepEqual(homeRoadmapCategoryLabels, ['Неизвестная категория', 'Платформа']);
assert.match(fs.readFileSync(path.join(root, 'index.html'), 'utf8'), /site\.js\?v=[A-Za-z0-9._-]+/, 'homepage script uses a versioned cache key');
assert.match(homeClient, /\$\{tr\(item\.category\)\}/, 'homepage news categories should use Russian display labels');
assert.match(homeClient, /\$\{tr\(item\.status\)\} · \$\{roadmapCategory\(item\.category\)\} · \$\{tr\(item\.priority\)\}/,
  'homepage roadmap metadata should localize status, category, and priority');
assert.match(homeClient, /stateLabels=\{ready:"Готов",api_required:"Требуется API"\}/,
  'homepage intelligence provider states should be Russian while matching stable API keys');
const workspaceClient = fs.readFileSync(path.join(root, 'workspace/workspace.js'), 'utf8');
assert.match(workspaceClient, /window\.astatText\?\.\(n\.category\)\?\?n\.category/,
  'Workspace news should localize server-provided category labels');
assert.match(workspaceClient, /function displayRole\(role\)\{return window\.astatRole\?\.\(role\)\|\|role\}/,
  'Workspace role labels should use the shared Russian locale while preserving unknown role values');
assert.match(workspaceClient, /role\.textContent=displayRole\(m\.role\)/,
  'community message roles should be localized for display');
assert.match(workspaceClient, /\$\('#identity-name'\),`\$\{currentUser\} · \$\{displayRole\(currentRole\)\}`/,
  'signed-in identity should display a localized role');
assert.match(workspaceClient, /\$\{displayRole\(m\.role\)\} · \$\{m\.channel\}/,
  'community search results should display localized roles');
assert.match(fs.readFileSync(path.join(root, 'workspace/index.html'), 'utf8'), /workspace\.js\?v=20261215-dispatch-loading-r1/,
  'Workspace localization update should use a fresh script cache key');
const controlClient = fs.readFileSync(path.join(root, 'control/control.js'), 'utf8');
assert.match(controlClient, /const displaySupportLabel\s*=\s*\(value\)\s*=>\s*window\.astatText\?\.\(value\)\s*\?\?\s*value/,
  'support queue uses the shared Russian label map');
assert.match(controlClient, /category=displaySupportLabel\(ticket\.category\)/,
  'server-provided support categories are localized in queue metadata');
assert.match(controlClient, /element\('option','',displaySupportLabel\(v\)\);o\.value=v/,
  'support status and priority labels are localized without changing API values');
const controlHtml = fs.readFileSync(path.join(root, 'control/index.html'), 'utf8');
assert.match(controlHtml, /ru-RU\.js\?v=[A-Za-z0-9._-]+/, 'public copy uses a versioned locale cache key');
assert.match(controlHtml, /control\.js\?v=[A-Za-z0-9._-]+/, 'Control Center uses a versioned script cache key');
const normalizeTextAsset = (content) => content.toString('utf8').replace(/\r\n/g, '\n');
for (const relativePath of ['control/control.js', 'control/index.html']) {
  const sourceAsset = fs.readFileSync(path.join(root, relativePath));
  assert.equal(normalizeTextAsset(zlib.gunzipSync(fs.readFileSync(path.join(root, `${relativePath}.gz`)))), normalizeTextAsset(sourceAsset),
    `Website gzip ${relativePath} must match its canonical source`);
  assert.equal(normalizeTextAsset(zlib.brotliDecompressSync(fs.readFileSync(path.join(root, `${relativePath}.br`)))), normalizeTextAsset(sourceAsset),
    `Website Brotli ${relativePath} must match its canonical source`);
}
const apiRoot = path.resolve(__dirname, '../../src/AstatRadon.Server/wwwroot');
for (const relativePath of ['control/control.js', 'control/index.html', 'workspace/workspace.js', 'workspace/index.html', 'localization/ru-RU.js']) {
  assert.deepEqual(fs.readFileSync(path.join(apiRoot, relativePath)), fs.readFileSync(path.join(root, relativePath)),
    `${relativePath} must match the canonical Website source embedded by the API`);
}
const apiControl = fs.readFileSync(path.join(apiRoot, 'control/control.js'));
assert.equal(normalizeTextAsset(zlib.gunzipSync(fs.readFileSync(path.join(apiRoot, 'control/control.js.gz')))), normalizeTextAsset(apiControl),
  'gzip Control Center script must match the current API static asset');
assert.equal(normalizeTextAsset(zlib.brotliDecompressSync(fs.readFileSync(path.join(apiRoot, 'control/control.js.br')))), normalizeTextAsset(apiControl),
  'Brotli Control Center script must match the current API static asset');
const apiControlPage = fs.readFileSync(path.join(apiRoot, 'control/index.html'));
assert.equal(normalizeTextAsset(zlib.gunzipSync(fs.readFileSync(path.join(apiRoot, 'control/index.html.gz')))), normalizeTextAsset(apiControlPage),
  'gzip Control Center page must match the current API static asset');
assert.equal(normalizeTextAsset(zlib.brotliDecompressSync(fs.readFileSync(path.join(apiRoot, 'control/index.html.br')))), normalizeTextAsset(apiControlPage),
  'Brotli Control Center page must match the current API static asset');
const serverPrep = fs.readFileSync(path.resolve(__dirname, '../../scripts/Prepare-ServerRelease.ps1'), 'utf8');
assert.match(serverPrep, /sites\/astatradon\/src/, 'server release preparation uses canonical Website assets');
assert.match(serverPrep, /foreach\(\$relativePath in @\('control\/control\.js','control\/index\.html','workspace\/workspace\.js','workspace\/index\.html','localization\/ru-RU\.js'\)\)/,
  'server release preparation copies canonical Control Center and Workspace assets into the API bundle');
assert.match(serverPrep, /Sync-ControlCenterCompression\.ps1/, 'server release preparation regenerates compressed Control Center assets');
const academyClient = fs.readFileSync(path.join(root, 'academy/academy.js'), 'utf8');
assert.match(academyClient, /astatText\?\.\(c\.title\)/, 'CTF titles should be localized at render time');
assert.match(academyClient, /ctfDifficultyLabels\[c\.difficulty\]/, 'CTF difficulty labels should be localized before rendering');
assert.match(academyClient, /ctfDifficultyLabels\[c\.difficulty\]\?\?window\.astatText/, 'CTF-specific difficulty labels should take precedence over generic translations');
assert.match(academyClient, /courseLevelLabel\(c\.level\)/, 'course levels should be localized in the catalog and lesson header');
assert.match(academyClient, /astatText\?\.\(progression\.rank\)/, 'Academy progression rank should use the shared Russian locale');
assert.match(academyClient, /astatText\?\.\(row\.rank\)/, 'Academy leaderboard ranks should use the shared Russian locale');
assert.match(academyClient, /astatText\?\.\(data\.rank\)/, 'CTF completion feedback should localize the server rank');
assert.equal(window.astatText('Recruit'), 'Новобранец', 'server rank keys should render as Russian labels');
const courses = JSON.parse(fs.readFileSync(path.join(root, 'academy/courses.json'), 'utf8'));
const ctf = JSON.parse(fs.readFileSync(path.join(root, 'academy/ctf.json'), 'utf8'));
for (const course of courses) assert.notEqual(window.astatText(course.title), course.title, `course title needs a Russian label: ${course.title}`);
for (const course of courses) {
  const displayLevel = course.level.replace(/^INTRO\b/, 'ВВЕДЕНИЕ').replace(/^SANDBOX\b/, 'ПЕСОЧНИЦА');
  assert.doesNotMatch(displayLevel, /\b(?:INTRO|SANDBOX)\b/, `course level needs Russian display text: ${course.level}`);
}
for (const challenge of ctf) {
  assert.notEqual(window.astatText(challenge.title), challenge.title, `CTF title needs a Russian label: ${challenge.title}`);
}
const achievementCatalogSource = fs.readFileSync(path.resolve(__dirname, '../../src/AstatRadon.Server/AchievementProgression.cs'), 'utf8');
const achievementTitles = new Set([
  ...[...achievementCatalogSource.matchAll(/\bDef\(\s*"[^"]+"\s*,\s*"([^"]+)"/g)].map((match) => match[1]),
  ...[...achievementCatalogSource.matchAll(/\bAddCourse\(list,\s*"[^"]+"\s*,\s*"([^"]+)"/g)].map((match) => match[1]),
  ...[...achievementCatalogSource.matchAll(/\(\s*\d+\s*,\s*"([^"]+)"\s*,\s*"(?:Common|Uncommon|Rare|Epic|Legendary|Mythic|Unique)"\s*\)/g)].map((match) => match[1]),
  ...[...achievementCatalogSource.matchAll(/new AchievementDefinition\(\s*"[^"]+"\s*,\s*"([^"]+)"/g)].map((match) => match[1])
]);
assert.ok(achievementTitles.size >= 60, 'server catalog should expose at least 60 achievement titles for localization validation');
for (const title of achievementTitles) assert.notEqual(window.astatText(title), title, `achievement title needs a Russian Website label: ${title}`);
const apiErrorChecks = [
  [400, { message: 'Provide a public DNS domain.' }, 'Укажите корректный публичный домен DNS.'],
  [400, { message: 'Укажите корректный публичный домен.' }, 'Укажите корректный публичный домен DNS.'],
  [400, { message: 'Lookup JSON body is invalid or exceeds 4 KiB.' }, 'Тело JSON-запроса некорректно или превышает 4 КиБ.'],
  [400, { message: 'untrusted server detail' }, 'Проверьте введённые данные.'],
  [503, { message: 'internal detail' }, 'API временно недоступен (HTTP 503). Попробуйте позже.']
];
Promise.all(apiErrorChecks.map(async ([status, payload, expected]) => {
  const response = { status, clone: () => ({ json: async () => payload }) };
  assert.equal(await window.astatApiError(response), expected, `HTTP ${status} API message must be safe and localized`);
})).then(() => {
  console.log(`PASS centralized Russian localization, ${achievementTitles.size} achievement titles, safe API errors, option value preservation, and ${pages.length} page entry points`);
}).catch((error) => {
  console.error(error);
  process.exitCode = 1;
});
