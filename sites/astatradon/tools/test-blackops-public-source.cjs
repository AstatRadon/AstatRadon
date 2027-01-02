const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '..', 'src');
const ru = fs.readFileSync(path.join(root, 'black-ops', 'index.html'), 'utf8');
const en = fs.readFileSync(path.join(root, 'black-ops', 'en', 'index.html'), 'utf8');
const ruAnnouncement = fs.readFileSync(path.join(root, 'black-ops', 'announcement', 'index.html'), 'utf8');
const enAnnouncement = fs.readFileSync(path.join(root, 'black-ops', 'en', 'announcement', 'index.html'), 'utf8');
const css = fs.readFileSync(path.join(root, 'black-ops', 'black-ops.css'), 'utf8');
const sitemap = fs.readFileSync(path.join(root, 'sitemap.xml'), 'utf8');
const robots = fs.readFileSync(path.join(root, 'robots.txt'), 'utf8');

for (const [label, html, lang, modules] of [
  ['Russian', ru, 'ru', ['ASTAT BLACK OPS', 'bo-module', 'A/AAAA/CNAME/MX/NS/TXT', 'ThreatFox', 'URLhaus', 'точно совпадает', 'отдельное право Communicate', 'четыре изолированные комнаты', 'отдельного подтверждения', 'аудит операции']],
  ['English', en, 'en', ['ASTAT BLACK OPS', 'bo-module', 'A/AAAA/CNAME/MX/NS/TXT', 'ThreatFox', 'URLhaus', 'exactly matches', 'separate Communicate capability', 'four isolated rooms', 'separate consent', 'operation audit history']],
]) {
  if (!html.includes(`<html lang="${lang}">`)) throw new Error(`${label} BLACK OPS language metadata is incorrect`);
  if (!html.includes('EXPERIMENT') || !html.includes('closed functions')) {
    if (label === 'English' && !html.includes('experimental')) throw new Error(`${label} BLACK OPS page does not disclose experimental status`);
  }
  const moduleCount = (html.match(/class="bo-module"/g) || []).length;
  if (moduleCount !== 25) throw new Error(`${label} BLACK OPS page has ${moduleCount} module cards; expected 25`);
  for (const phrase of modules) if (!html.includes(phrase)) throw new Error(`${label} page is missing ${phrase}`);
  console.log(`PASS ${label} BLACK OPS page: metadata and 25 module cards`);
}
if (!ru.includes('<small>17</small><span class="bo-status bo-partial">Частично</span></header><h3>ASTAT Tactical AI</h3>') ||
    !ru.includes('Проверка структуры и ссылок не подтверждает истинность выводов') ||
    !en.includes('<small>17</small><span class="bo-status bo-partial">Partial</span></header><h3>ASTAT Tactical AI</h3>') ||
    !en.includes('Structure and reference checks do not verify claims') ||
    !en.includes('explicit local Ollama inference')) throw new Error('Tactical AI public status must disclose local structure checking and its verification limits');
if (!ru.includes('<small>24</small><span class="bo-status bo-partial">Частично</span></header><h3>ASTAT HYDRA</h3><p>Desktop позволяет редактировать, импортировать и сохранять локальные JSON-сценарии из 2–12 шагов') || !ru.includes('JSON не исполняется. Сценарии не синхронизируются с операциями')) throw new Error('Russian page does not disclose the local ASTAT HYDRA JSON editor and its limits');
if (!en.includes('<small>24</small><span class="bo-status bo-partial">Partial</span></header><h3>ASTAT HYDRA</h3><p>Desktop can edit, import, and save local JSON scenarios with 2–12 steps') || !en.includes('JSON is never executed. Scenarios are not synchronized with operations')) throw new Error('English page does not disclose the local ASTAT HYDRA JSON editor and its limits');
const blackOpsRuDoc = fs.readFileSync(path.resolve(__dirname, '..', '..', '..', 'BLACK_OPS.md'), 'utf8');
const blackOpsEnDoc = fs.readFileSync(path.resolve(__dirname, '..', '..', '..', 'BLACK_OPS.en.md'), 'utf8');
if (!blackOpsRuDoc.includes('Локальный ограниченный YARA 4.6.0 частично работает') || !blackOpsEnDoc.includes('The bounded local YARA 4.6.0 scanner is partially implemented')) throw new Error('BLACK OPS documentation must distinguish the integrated local YARA scanner from planned integrations');
if (!ru.includes('метаданные Evidence Vault в JSON') || !ru.includes('исходный путь не включается') || !ru.includes('не подтверждает их текущую целостность') || !en.includes('Evidence Vault metadata manifest as JSON') || !en.includes('excludes source paths') || !en.includes('does not open files or verify their current integrity')) throw new Error('BLACK OPS public status must disclose the local evidence manifest fields and verification limits');
if (!blackOpsRuDoc.includes('ASTAT Tool Engine реализован частично') || !blackOpsRuDoc.includes('Arsenal-операции, возвращающие результат') || !blackOpsRuDoc.includes('без исходного ввода') || !blackOpsRuDoc.includes('Общий Tool Engine предварительно проверяет обязательность ввода') || !blackOpsEnDoc.includes('The ASTAT Tool Engine is partially implemented') || !blackOpsEnDoc.includes('Arsenal operations that return a result') || !blackOpsEnDoc.includes('without the source input') || !blackOpsEnDoc.includes('The shared Tool Engine now pre-validates required input')) throw new Error('BLACK OPS documentation must distinguish implemented Arsenal result exports from remaining shared capabilities');
if (!ru.includes('версионированный JSON без исходного ввода') || !ru.includes('лимит 2 000 000 символов') || !ru.includes('индикатор активности') || !en.includes('versioned JSON without the source input') || !en.includes('not authorization of a network scope') || !en.includes('an activity indicator appears')) throw new Error('BLACK OPS public site must document the implemented Arsenal result export and its remaining limits');
if (!blackOpsRuDoc.includes('После явного подтверждения пользователь может сохранить отчёт в активную операцию как гипотезу') || !blackOpsEnDoc.includes('After separate confirmation, the report may be submitted to an active operation as a hypothesis')) throw new Error('BLACK OPS documentation does not disclose the explicit YARA report-only operation link');
if (!blackOpsRuDoc.includes('Другой участник с правом `ReviewMatrix` может один раз принять или отклонить независимую проверку ожидающей рассмотрения сущности или связи') || !blackOpsEnDoc.includes('A different member with the `ReviewMatrix` capability may accept or reject a pending entity or link in a one-time independent review')) throw new Error('BLACK OPS documentation does not disclose independent review for both Target Matrix entities and links');
if (!ru.includes('Другой участник с правом ReviewMatrix может один раз принять или отклонить независимую проверку сущности или связи с причиной') || !en.includes('A different member with the ReviewMatrix capability may accept or reject an entity or link in a one-time independent review with a reason')) throw new Error('BLACK OPS public pages do not disclose the same independent Target Matrix entity and link review');
if (!ru.includes('Desktop подсвечивает соседние узлы и направленные связи') || !en.includes('Desktop highlights neighboring nodes and directed links') || !blackOpsRuDoc.includes('Desktop показывает интерактивный граф с подсветкой соседних узлов') || !blackOpsEnDoc.includes('Desktop highlights neighboring nodes and directed links on selection')) throw new Error('Target Matrix graph focus must be documented');
if (!ru.includes('Desktop показывает схему зависимостей до 60 задач') || !en.includes('Desktop displays dependencies for up to 60 tasks') || !blackOpsRuDoc.includes('Desktop показывает схему зависимостей до 60 задач') || !blackOpsEnDoc.includes('Desktop displays dependencies for up to 60 tasks')) throw new Error('Operation Workflow graph must be documented');
if (!ru.includes('<small>25</small><span class="bo-status bo-partial">Частично</span></header><h3>ASTAT NEMESIS</h3><p>Lead-only последовательность из пяти аудируемых задач')) throw new Error('Russian page does not disclose the partial ASTAT NEMESIS workflow');
if (!en.includes('<small>25</small><span class="bo-status bo-partial">Partial</span></header><h3>ASTAT NEMESIS</h3><p>A lead-only five-task audited workflow')) throw new Error('English page does not disclose the partial ASTAT NEMESIS workflow');
if (!ru.includes('Desktop проверяет WindowsSandbox.exe') || !en.includes('Desktop checks for WindowsSandbox.exe')) throw new Error('BLACK OPS public status does not disclose CERBERUS local Windows Sandbox availability detection');
if (!ru.includes('local-folder-sha256:&lt;SHA-256 выбранной папки&gt;') || !ru.includes('без него и одобрения операции команда не выполняется') || !en.includes('local-folder-sha256:&lt;SHA-256 of the selected folder&gt;') || !en.includes('commands do not run without the token and operation approval') || !ru.includes('корень всё ещё существует и не стал ссылкой') || !en.includes('selected root still exists and has not become a reparse point') || !ru.includes('SHA-256 — до 100 МиБ потоковым чтением с фактическим пределом') || !en.includes('SHA-256 up to 100 MiB with streaming byte limits')) throw new Error('BLACK OPS public status does not describe approved local-folder scope authorization for ASTAT Terminal accurately');
if (!ru.includes('Desktop проверяет WindowsSandbox.exe') || !ru.includes('гостевой наблюдатель фиксирует изменения до 512 процессов') || !ru.includes('до 256 файлов верхнего уровня') || !ru.includes('точного ввода RUN внутри Sandbox') || !ru.includes('10 000 событиями') || !en.includes('Desktop checks for WindowsSandbox.exe') || !en.includes('a guest monitor samples changes in up to 512 processes') || !en.includes('up to 256 top-level files') || !en.includes('exact RUN input inside Sandbox') || !en.includes('10,000 events')) throw new Error('BLACK OPS public status does not disclose bounded guest-only CERBERUS monitoring and its explicit launch gate');

const decodeCode = html => html.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&amp;/g, '&');
for (const page of [ru, en]) {
  const prose = page.replace(/<script[\s\S]*?<\/script>/g, '');
  if (prose.includes(String.fromCharCode(96))) throw new Error('Public HTML must use code elements instead of Markdown backticks');
}

for (const route of ['/black-ops/', '/black-ops/en/', '/black-ops/announcement/', '/black-ops/en/announcement/']) {
  if (!sitemap.includes(`https://astatradon.online${route}</loc>`)) throw new Error(`Sitemap is missing ${route}`);
}
if (!robots.includes('Sitemap: https://astatradon.online/sitemap.xml')) throw new Error('robots.txt is missing the canonical sitemap URL');
console.log('PASS sitemap and robots.txt include BLACK OPS routes');

for (const [label, html, skipText] of [
  ['Russian landing', ru, 'Перейти к содержимому'],
  ['English landing', en, 'Skip to content'],
  ['Russian announcement', ruAnnouncement, 'Перейти к содержимому'],
  ['English announcement', enAnnouncement, 'Skip to content'],
]) {
  if (!html.includes(`class="bo-skipLink" href="#main">${skipText}</a>`)) throw new Error(`${label} is missing its localized keyboard skip link`);
  if (!html.includes('<main id="main" tabindex="-1">')) throw new Error(`${label} does not provide a focusable main landmark`);
  const cssVersion = 'css-' + require('node:crypto').createHash('sha256').update(fs.readFileSync(path.join(root, 'black-ops', 'black-ops.css'))).digest('hex').slice(0, 12);
  if (!html.includes('black-ops.css?v=' + cssVersion)) throw new Error(`${label} is missing the current responsive stylesheet version`);
}
if (!css.includes('.bo-skipLink:focus{left:8px}') || !css.includes('.blackOpsPage :focus-visible{outline:3px solid #ffb36b')) throw new Error('BLACK OPS pages are missing visible keyboard focus styling');
if (!css.includes('.bo-section h2{overflow-wrap:anywhere}')) throw new Error('BLACK OPS section headings can overflow narrow mobile viewports');
if (!ru.includes('ID ключа шифрования каждого вложения') || !en.includes('encryption-key ID for each attachment')) throw new Error('BLACK OPS public status does not describe per-attachment encryption-key IDs');
if (!ru.includes('Перед добавлением события сервер проверяет всю цепочку и блокирует запись при нарушении целостности') || !en.includes('Before each new event, the server verifies the complete chain and blocks the write if integrity validation fails')) throw new Error('BLACK OPS public status does not describe fail-closed custody chain verification');
if (!ru.includes('при чтении сервер повторно вычисляет хеш содержимого и прекращает выдачу всей истории при несовпадении') || !en.includes('on read, the server recomputes each content hash and stops the entire history response on mismatch')) throw new Error('BLACK OPS public status does not describe fail-closed report-version integrity verification');
if (!ru.includes('Материалы, задачи, сущности, активы и согласования имеют стабильные ID') || !ru.includes('у каждого события журнала есть ID записи') || !ru.includes('Desktop предупреждает о ссылках, отсутствующих в текущей выгрузке') || !ru.includes('ID связывает вывод с записью, но не подтверждает её достоверность') || !en.includes('Materials, tasks, entities, assets, and approvals carry stable IDs') || !en.includes('each audit event includes its record ID') || !en.includes('Desktop warns about citations absent from the current snapshot') || !en.includes('An ID links a finding to a record but does not validate its accuracy')) throw new Error('Operation Report public status must disclose stable record references and their limits');
if (!ru.includes('Подтверждаемые DNS- и Certificate Transparency снимки домена из точной области операции') || !ru.includes('Серверный мониторинг DNS и CT включается отдельно с согласия на 24 часа') || !en.includes('Explicitly confirmed DNS and Certificate Transparency snapshots for an exact in-scope domain') || !en.includes('Desktop can separately enable and stop server DNS or CT monitoring for 24 hours with consent')) throw new Error('BLACK OPS public status does not accurately describe the partial ASTAT SHADOW implementation and its limits');
if (!ru.includes('не более 256 потоков и 16 КиБ на поток') || !ru.includes('пропуски останавливают разбор потока, а повторы и перекрывающиеся сегменты игнорируются') || !en.includes('limits of 256 streams and 16 KiB per stream') || !en.includes('gaps stop analysis of that flow, while retransmitted and overlapping segments are ignored')) throw new Error('SPECTRE public status must disclose bounded TCP reassembly and gap/overlap handling');
if (!ru.includes('семь серверных последовательностей') || !ru.includes('подготовка ответственной передачи (5)') || !ru.includes('Автоматической внешней отправки нет') || !ru.includes('статический разбор образца (5)') || !ru.includes('Статический разбор не запускает образец и не отправляет его внешним сервисам') || !ru.includes('он не собирает данные с устройств и не подтверждает происхождение или юридическую допустимость') || !en.includes('seven audited server-side sequences') || !en.includes('responsible handoff preparation (5)') || !en.includes('No external message is sent automatically') || !en.includes('static sample triage (5)') || !en.includes('Static triage does not execute or externally submit samples') || !en.includes('it does not acquire device data or establish provenance or legal admissibility')) throw new Error('BLACK OPS public status does not describe all seven implemented Operation Workflow templates and their limits');
if (!ru.includes('лимит 2 000 000 символов') || !ru.includes('проверка формата, а не разрешённой сетевой области') || !en.includes('2,000,000-character ceiling') || !en.includes('not authorization of a network scope')) throw new Error('Public Tool Engine validation disclosure is missing or overstates network-scope authorization');
if (!ru.includes('Nmap не включён в portable-поставку') || !ru.includes('Npcap') || !en.includes('Nmap is not bundled') || !en.includes('separate Npcap permission') || !blackOpsRuDoc.includes('без специального разрешения') || !blackOpsEnDoc.includes('special permission')) throw new Error('Public Nmap availability and redistribution limits are missing');
console.log('PASS localized skip links, main landmarks, visible keyboard focus, and narrow-screen heading wrapping on all four public pages');

if (!ru.includes('Проверка лицензий инструментов') || !en.includes('Tool license review') || !blackOpsRuDoc.includes('матрице интеграции') || !blackOpsEnDoc.includes('integration matrix')) throw new Error('Public BLACK OPS pages and documentation must link the preliminary Stage 5 license review');

if (!ru.includes('официальный подписанный релиз VirusTotal') || !ru.includes('совпадение SHA-256 извлечённого исполняемого файла') || !en.includes('official signed VirusTotal release') || !en.includes('extracted executable match to the bundled binary')) throw new Error('Public YARA provenance disclosure is missing');
console.log('PASS YARA signed-release and binary-match provenance disclosure');

if (!ru.includes('Пользователь оценивает срочность и нарушение работы') ||
    !ru.includes('При импорте подтверждения и решение сбрасываются') ||
    !en.includes('records a ready option and rationale') ||
    !en.includes('Import clears confirmations and decisions for fresh review') ||
    !blackOpsRuDoc.includes('ручное ранжирование, выбор с основанием') ||
    !blackOpsEnDoc.includes('manual ranking, a decision with rationale'))
  throw new Error('NEMESIS public descriptions must disclose manual decisions and import limits');
console.log('PASS NEMESIS manual decision and import disclosure');
if (!ru.includes('Для решения нужны подтверждения полномочий и восстановления и ссылка на доказательство') ||
    !en.includes('A decision requires authority and recovery confirmations and an evidence reference'))
  throw new Error('NEMESIS public pages must disclose evidence requirements for decisions');
console.log('PASS NEMESIS decision evidence disclosure');
if (!ru.includes('результат ручной повторной проверки') || !en.includes('manual follow-up review') ||
    !ru.includes('4000 символов') || !en.includes('4,000-character limit'))
  throw new Error('NEMESIS must disclose manual follow-up results and transfer size limit');
console.log('PASS NEMESIS follow-up review disclosure');

if (!ru.includes("системные поля XML событий Windows без EventData") ||
    !en.includes("Windows event XML system fields without EventData") ||
    !ru.includes("результаты по домену и типу, до 1000 снимков") ||
    !en.includes("results by domain and type, up to 1,000 snapshots"))
  throw new Error("Digital Forensics and SHADOW public capabilities must match current implementation");
console.log("PASS forensic imports and SHADOW audit disclosure");

const homeBlackOps = fs.readFileSync(path.join(root, "index.html"), "utf8");
if (!homeBlackOps.includes('href="/black-ops/announcement/"') || !homeBlackOps.includes('href="/black-ops/"')) throw new Error("Homepage must link directly to the BLACK OPS announcement and division");
console.log("PASS homepage BLACK OPS discovery links");

if (!/\.bo-modules\s+\.bo-moduleGrid\s*\{[^}]*grid-column\s*:\s*1\s*\/\s*-1/.test(css) ||
    !/\.bo-modules\s+\.bo-module\s*\{[^}]*min-width\s*:\s*0/.test(css)) {
  throw new Error("Module cards must span the full section and be allowed to shrink");
}
for (const html of [ru, en]) {
  const section = html.match(/<section id="modules"[\s\S]*?<\/section>/)?.[0];
  if (!section || !/<div class="bo-moduleGrid">/.test(section) ||
      !/black-ops\.css\?v=/.test(html)) throw new Error("Module grid or stylesheet version missing");
}
console.log("PASS full-width module grid and versioned stylesheet in both languages");

// Compare the actual cards, not just their count, across both translations.
function moduleInventory(html) {
  const cards = [...html.matchAll(/<article class="bo-module">([\s\S]*?)<\/article>/g)];
  return cards.map(([, card], index) => {
    const number = card.match(/<small>(\d+)<\/small>/)?.[1];
    const status = card.match(/class="bo-status (bo-[a-z]+)"/)?.[1];
    const title = card.match(/<h3>([^<]+)<\/h3>/)?.[1];
    if (number !== String(index + 1).padStart(2, '0') ||
        !['bo-partial', 'bo-planned'].includes(status) || !title)
      throw new Error(`Invalid BLACK OPS module card at position ${index + 1}`);
    return { number, status, title };
  });
}
const ruInventory = moduleInventory(ru);
const enInventory = moduleInventory(en);
if (ruInventory.length !== 25 || JSON.stringify(ruInventory) !== JSON.stringify(enInventory))
  throw new Error("BLACK OPS module names, order and implementation status must match in RU and EN");
console.log("PASS matching BLACK OPS module inventory in RU and EN");

if (!ru.includes('Desktop проверяет согласованность экспортированного отчёта') ||
    !en.includes('Desktop checks exported reports for consistency') ||
    !blackOpsRuDoc.includes('без удостоверения происхождения') ||
    !blackOpsEnDoc.includes('without authenticating provenance'))
  throw new Error('Tactical AI export verification must disclose its provenance limits');

for (const [label, text, phrase] of [
  ["RU page", ru, "Проверка графа и отчёта отклоняет некорректные статусы"],
  ["EN page", en, "Graph and report analysis rejects invalid statuses"],
  ["RU documentation", blackOpsRuDoc, "Проверка графа и отчёта отклоняет некорректные статусы"],
  ["EN documentation", blackOpsEnDoc, "Graph and report analysis rejects invalid statuses"]
]) {
  if (!text.includes(phrase)) throw new Error(label + ": workflow validation disclosure missing");
}
console.log("PASS workflow input validation disclosure in both languages");
