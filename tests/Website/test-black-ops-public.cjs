const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const read = relative => fs.readFileSync(path.join(root, relative), 'utf8');
const ruPage = read('sites/astatradon/src/black-ops/index.html');
const enPage = read('sites/astatradon/src/black-ops/en/index.html');
const home = read('sites/astatradon/src/index.html');
const moduleCatalog = read('BLACK_OPS.md');
const sitemap = read('sites/astatradon/src/sitemap.xml');
const robots = read('sites/astatradon/src/robots.txt');
const ruAnnouncement = read('sites/astatradon/src/black-ops/announcement/index.html');
const enAnnouncement = read('sites/astatradon/src/black-ops/en/announcement/index.html');

for (const [language, html] of [['Russian', ruPage], ['English', enPage]]) {
  assert.match(html, new RegExp(`<html lang="${language === 'Russian' ? 'ru' : 'en'}">`));
  assert.match(html, /name="description"/);
  assert.match(html, /property="og:title"/);
  assert.match(html, /application\/ld\+json/);
  assert.match(html, /hreflang="ru"/);
  assert.match(html, /hreflang="en"/);
  assert.equal((html.match(/class="bo-module"/g) || []).length, 25, `${language} page must describe all 25 modules`);
  assert.match(html, /CVE/);
  assert.match(html, /authorized|разрешён/i);
  assert.match(html, /PRIVATE FEATURES PARTIALLY AVAILABLE|ЗАКРЫТЫЕ ФУНКЦИИ ДОСТУПНЫ ЧАСТИЧНО/);
  assert.match(html, /class="bo-titleWide"/);
  assert.match(html, /class="bo-titleNarrow"/);
  assert.doesNotMatch(html, /password\s*=|api[_-]?key\s*=|BEGIN (?:RSA |OPENSSH )?PRIVATE KEY/i);
}

assert.match(ruPage, /ЗАКРЫТЫЕ ФУНКЦИИ ДОСТУПНЫ ЧАСТИЧНО/);
assert.match(enPage, /PRIVATE FEATURES PARTIALLY AVAILABLE/);
assert.doesNotMatch(ruPage, /ЗАКРЫТЫЕ ФУНКЦИИ ЕЩЁ НЕ РЕАЛИЗОВАНЫ/);
assert.doesNotMatch(enPage, /PRIVATE FEATURES NOT YET IMPLEMENTED/);
assert.equal((moduleCatalog.match(/^\| \d{2} \|/gm) || []).length, 25, 'GitHub module catalog must contain exactly 25 entries');
assert.match(ruPage, /Web Attack Simulator<\/h3><p>[^<]*локальное сохранение прогресса и повтор ошибок/);
assert.match(enPage, /Web Attack Simulator<\/h3><p>[^<]*save progress locally and retry mistakes/);
assert.match(moduleCatalog, /\| 12 \| Web Attack Simulator[^\n]*локальное сохранение прогресса и повтор ошибок/);
assert.ok(ruPage.includes('Локальная частотная энтропия описывает наблюдаемые символы'));
assert.match(enPage, /character-frequency entropy describes observed symbols/);
assert.match(read('BLACK_OPS.en.md'), /Local observed character-frequency entropy/);
assert.match(moduleCatalog, /\u0447\u0430\u0441\u0442\u043e\u0442\u043d\u043e\u0439 \u044d\u043d\u0442\u0440\u043e\u043f\u0438\u0438/);
const moduleNames = [...moduleCatalog.matchAll(/^\| \d{2} \| ([^|]+) \|/gm)].map(match => match[1].trim());
for (const name of moduleNames) {
  assert.ok(ruPage.includes(`<h3>${name}</h3>`), `Russian page is missing ${name}`);
  assert.ok(enPage.includes(`<h3>${name}</h3>`), `English page is missing ${name}`);
}
assert.match(ruPage, /ASTAT SPECTRE[\s\S]*classic PCAP 2\.4 и PCAP-NG 1\.x до 100 МиБ[\s\S]*содержимое пакетов не сохраняется и не показывается[\s\S]*перехват трафика/);
assert.match(enPage, /ASTAT SPECTRE[\s\S]*classic PCAP 2\.4 and PCAP-NG 1\.x files up to 100 MiB[\s\S]*packet contents are not stored or displayed[\s\S]*traffic capture/);
assert.match(moduleCatalog, /\| 22 \| ASTAT SPECTRE[\s\S]*classic PCAP 2\.4 и PCAP-NG 1\.x до 100 МиБ/);
assert.match(moduleCatalog, /\| 22 \| ASTAT SPECTRE[\s\S]*фильтровать по TCP, UDP, ICMPv4 или ICMPv6[\s\S]*точному IP-адресу и\/или порту/);
assert.match(read('BLACK_OPS.en.md'), /\| 22 \| ASTAT SPECTRE[\s\S]*filtered during the scan by TCP, UDP, ICMPv4, or ICMPv6[\s\S]*exact IP address and\/or port/);
assert.match(ruPage, /<small>24<\/small><span class="bo-status bo-partial">Частично<\/span><\/header><h3>ASTAT HYDRA<\/h3><p>Desktop позволяет редактировать, импортировать и сохранять локальные JSON-сценарии из 2–12 шагов[\s\S]*JSON не исполняется[\s\S]*реальные системы и телеметрия не оцениваются/);
assert.match(enPage, /<small>24<\/small><span class="bo-status bo-partial">Partial<\/span><\/header><h3>ASTAT HYDRA<\/h3><p>Desktop can edit, import, and save local JSON scenarios with 2–12 steps[\s\S]*JSON is never executed[\s\S]*real systems and telemetry are not assessed/);
assert.match(moduleCatalog, /\| 24 \| ASTAT HYDRA[\s\S]*редактировать, импортировать и сохранять локальные JSON-сценарии/);
assert.match(read('BLACK_OPS.en.md'), /\| 24 \| ASTAT HYDRA[\s\S]*edit, import, and save local JSON scenarios/);
assert.match(ruPage, /<small>25<\/small><span class="bo-status bo-partial">Частично<\/span><\/header><h3>ASTAT NEMESIS<\/h3><p>Lead-only последовательность из пяти аудируемых задач[\s\S]*Автоизоляции, блокировки или отправки данных нет/);
assert.match(enPage, /<small>25<\/small><span class="bo-status bo-partial">Partial<\/span><\/header><h3>ASTAT NEMESIS<\/h3><p>A lead-only five-task audited workflow[\s\S]*No automatic isolation, blocking, or data sending/);
assert.match(moduleCatalog, /\| 25 \| ASTAT NEMESIS[\s\S]*Частично: отдельный lead-only серверный шаблон[\s\S]*Автоизоляции, блокировки/);
assert.match(moduleCatalog, /\| 21 \| ASTAT SHADOW[\s\S]*DNS и Certificate Transparency доступны после подтверждения[\s\S]*Серверный DNS-мониторинг включается с согласия/);
assert.match(ruPage, /ASTAT SHADOW[\s\S]*Серверный мониторинг DNS и CT включается отдельно с согласия на 24 часа/);
assert.match(enPage, /ASTAT SHADOW[\s\S]*Desktop can separately enable and stop server DNS or CT monitoring for 24 hours/);
assert.match(moduleCatalog, /Статус «Частично» описывает только перечисленные возможности и не означает готовность всего модуля или подразделения/);
assert.match(read('BLACK_OPS.en.md'), /\| 22 \| ASTAT SPECTRE[\s\S]*classic PCAP 2\.4 and PCAP-NG 1\.x files up to 100 MiB/);
assert.match(ruPage, /ASTAT SPECTRE[\s\S]*до 20 направленных пар адресов\/портов/);
assert.match(enPage, /ASTAT SPECTRE[\s\S]*up to 20 directed address\/port pairs/);
assert.match(ruPage, /ASTAT SPECTRE[\s\S]*минимальную длину UDP-заголовка и датаграммы[\s\S]*полный TCP-заголовок с допустимым data offset/);
assert.match(enPage, /ASTAT SPECTRE[\s\S]*minimum UDP header\/datagram length[\s\S]*complete TCP headers with a valid data offset/);
assert.match(ruPage, /Vulnerability Hunter[\s\S]*CVE ID в FIRST EPSS[\s\S]*каталога CISA KEV[\s\S]*отсутствие в каталоге не доказывает безопасность/);
assert.match(ruPage, /Vulnerability Hunter[\s\S]*контекстом приоритизации/);
assert.match(enPage, /Vulnerability Hunter[\s\S]*CVE IDs to FIRST EPSS[\s\S]*CISA KEV catalog[\s\S]*absence from the catalog is not proof of safety/);
assert.match(enPage, /Vulnerability Hunter[\s\S]*prioritization context only/);
assert.match(ruPage, /DNS question и коды ответов, HTTP method\/Host и коды ответов, TLS ClientHello SNI/);
assert.match(enPage, /DNS questions and response codes, HTTP method\/Host and response status, and TLS ClientHello SNI/);
assert.match(ruPage, /IPv6 extension headers; непервые фрагменты IPv4\/IPv6 не интерпретируются как транспортные заголовки/);
assert.match(enPage, /IPv6 extension headers receive bounded parsing, and non-initial IPv4 and IPv6 fragments are not interpreted as transport headers/);
assert.match(ruPage, /Проверяются заявленные границы IP-пакетов/);
assert.match(enPage, /Declared IP packet boundaries are validated/);
assert.match(ruPage, /После независимого одобрения и активации операции[\s\S]*точное совпадение scope-reference[\s\S]*DNS-наблюдения[\s\S]*Автоматическое сканирование ещё не реализовано/);
assert.match(enPage, /independent approval and activation[\s\S]*exact match[\s\S]*Passive DNS observations[\s\S]*Automated scanning remains unimplemented/);
assert.match(moduleCatalog, /после независимого одобрения и активации операции[\s\S]*точное совпадение scope-reference[\s\S]*Сетевые сканеры и автоматическая проверка активов не реализованы/);
assert.match(home, /href="\/black-ops\/"/);
assert.match(home, /name="description"/);
assert.match(home, /application\/ld\+json/);
assert.match(home, /black-ops\/home-promo\.css/);
assert.match(sitemap, /https:\/\/astatradon\.online\/black-ops\//);
assert.match(sitemap, /https:\/\/astatradon\.online\/black-ops\/en\//);
assert.match(robots, /Sitemap: https:\/\/astatradon\.online\/sitemap\.xml/);
assert.match(ruAnnouncement, /<html lang="ru">[\s\S]*<title>[^<]+<\/title>/);
assert.match(enAnnouncement, /<html lang="en">[\s\S]*<title>[^<]+<\/title>/);
assert.match(ruAnnouncement, /href="\.\.\/black-ops\.css(?:\?[^\"]*)?"/);
assert.match(enAnnouncement, /href="\.\.\/\.\.\/black-ops\.css(?:\?[^\"]*)?"/);
assert.match(ruAnnouncement, /"@type":"NewsArticle"/);
assert.match(enAnnouncement, /"@type":"NewsArticle"/);
assert.match(ruAnnouncement, /2026-12-22/);
assert.match(enAnnouncement, /2026-12-22/);
assert.match(ruPage, /href="\/black-ops\/announcement\/"/);
assert.match(enPage, /href="\/black-ops\/en\/announcement\/"/);
assert.match(sitemap, /black-ops\/announcement\//);
assert.match(sitemap, /black-ops\/en\/announcement\//);
assert.match(ruPage, /другой участник[^<]+может один раз принять или отклонить независимую проверку сущности или связи с причиной/i, 'Russian page must describe the separate reviewer');
assert.match(enPage, /a different member with the ReviewMatrix capability may accept or reject an entity or link in a one-time independent review with a reason/i, 'English page must describe the separate reviewer');
assert.match(ruPage, /для активации требуется последнее одобрение отдельного участника/i, 'Russian module catalog must state that activation requires the latest independent approval');
assert.match(ruPage, /новый отказ отменяет более раннее одобрение/i, 'Russian module catalog must disclose that a newer rejection supersedes an older approval');
assert.match(ruPage, /одновременно может ожидать только одно решение/i, 'Russian module catalog must disclose the single-pending-review rule');
assert.match(enPage, /latest independent review must approve activation/i, 'English module catalog must state that activation requires the latest independent review');
assert.match(enPage, /newer rejection supersedes an older approval/i, 'English module catalog must disclose that a newer rejection supersedes an older approval');
assert.match(enPage, /only one review can be pending/i, 'English module catalog must disclose the single-pending-review rule');
assert.match(ruPage, /отзыв полномочия ждёт уже авторизованный запрос; ожидающий отзыва запрос проверяется повторно и получает отказ/i, 'Russian page must describe serialization and denial after capability revocation');
assert.match(enPage, /Revocation waits for an already-authorized request; a request waiting on revocation is rechecked and denied after it commits/i, 'English page must describe serialization and denial after capability revocation');
assert.match(moduleCatalog, /ожидающий завершения отзыва, проверяется повторно и получает отказ/i, 'Russian GitHub description must disclose revocation ordering');
assert.match(read('BLACK_OPS.en.md'), /waiting on revocation is rechecked and denied after it commits/i, 'English GitHub description must disclose revocation ordering');
assert.match(ruPage, /задачи могут зависеть от других задач/i, 'Russian module catalog must disclose task sequencing');
assert.match(ruPage, /начать работу можно только после завершения всех предпосылок/i, 'Russian module catalog must disclose the prerequisite execution gate');
assert.match(enPage, /tasks can depend on other tasks/i, 'English module catalog must disclose task sequencing');
assert.match(enPage, /task cannot start until every prerequisite is completed/i, 'English module catalog must disclose the prerequisite execution gate');
assert.match(ruPage, /разбор пассивного DNS-наблюдения \((?:4 шага|4)\)[\s\S]*DNS-наблюдение остаётся зацепкой/i, 'Russian page must describe the audited passive DNS triage workflow');
assert.match(enPage, /passive DNS observation triage \((?:4 steps|4)\)[\s\S]*remains a lead/i, 'English page must describe the audited passive DNS triage workflow');
assert.match(moduleCatalog, /разбор пассивного DNS-наблюдения \((?:4 шага|4)\)/i, 'Russian GitHub catalog must describe the passive DNS triage workflow');
assert.match(read('BLACK_OPS.en.md'), /passive DNS-observation triage \((?:4 steps|4)\)/i, 'English GitHub catalog must describe the passive DNS triage workflow');
assert.match(ruPage, /трёх синтетических событий по T1566, T1078 и T1059[\s\S]*реальная телеметрия не используются/i, 'Russian page must describe the partial offline Red Team tabletop and its limits');
assert.match(enPage, /three synthetic events mapped to T1566, T1078, and T1059[\s\S]*real telemetry is inspected/i, 'English page must describe the partial offline Red Team tabletop and its limits');
assert.match(moduleCatalog, /синтетических событий[\s\S]*T1566, T1078 и T1059[\s\S]*реальную телеметрию/i, 'Russian GitHub catalog must describe the offline Red Team tabletop');
assert.match(read('BLACK_OPS.en.md'), /three synthetic events mapped to T1566, T1078, and T1059[\s\S]*real telemetry/i, 'English GitHub catalog must describe the offline Red Team tabletop');
assert.match(ruPage, /сохранять серверные версии с порядковым номером, временем, причиной и SHA-256/i, 'Russian page must describe server-versioned reports and their integrity metadata');
assert.match(enPage, /numbered server versions with time, reason, and SHA-256/i, 'English page must describe server-versioned reports and their integrity metadata');
assert.match(ruPage, /участникам доступны просмотр и экспорт последних 20 версий/i, 'Russian page must disclose report preview, export, and the server history limit');
assert.match(enPage, /members can preview and export the latest 20 versions/i, 'English page must disclose report preview, export, and the server history limit');
assert.match(ruPage, /не подтверждает полноту или юридическую силу/i, 'Russian page must disclose the limits of report hashes');
assert.match(enPage, /Hash checks do not prove completeness or legal validity/i, 'English page must disclose the limits of report hashes');
assert.match(ruPage, /при чтении сервер повторно вычисляет хеш содержимого и прекращает выдачу всей истории при несовпадении/i, 'Russian page must describe fail-closed read-time integrity verification');
assert.match(enPage, /on read, the server recomputes each content hash and stops the entire history response on mismatch/i, 'English page must describe fail-closed read-time integrity verification');

const cssBytes = fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops/black-ops.css'));
const cssVersion = 'css-' + require('node:crypto').createHash('sha256').update(cssBytes).digest('hex').slice(0, 12);
for (const relative of ['index.html', 'en/index.html', 'announcement/index.html', 'en/announcement/index.html']) {
  const page = read('sites/astatradon/src/black-ops/' + relative);
  const cssLink = page.match(/href="[^"]*black-ops\.css\?v=([^"]+)"/);
  assert.equal(cssLink?.[1], cssVersion, 'BLACK OPS stylesheet cache version must match content: ' + relative);
}

const moduleCss = read('sites/astatradon/src/black-ops/black-ops.css');
assert.match(moduleCss, /\.bo-modules \.bo-moduleGrid\{[^}]*grid-column:1 \/ -1;[^}]*width:100%;[^}]*grid-template-columns:repeat\(auto-fit,minmax\(min\(100%,280px\),1fr\)\)/,
  'Module catalog must span both section columns and retain a readable minimum card width');
for (const page of [ruPage, enPage]) {
  assert.match(page, /class="bo-section bo-modules"[\s\S]*class="bo-moduleGrid"/,
    'Module catalog must use the spanning section grid in both languages');
}
console.log('PASS BLACK OPS public pages: 25 modules per language, announcement article pages, metadata, homepage entry, and sitemap/robots');

assert.match(ruPage, /ссылаться на сообщения по ID[\s\S]*версий требуют соответствующих прав на типы ссылок, включая Communicate для MESSAGE/i);
assert.match(enPage, /message ID citations[\s\S]*versions requires the corresponding permission for each cited resource, including Communicate for MESSAGE/i);
assert.match(moduleCatalog, /ссылки MESSAGE[\s\S]*соответствующие права на типы ссылок/i);
assert.match(read('BLACK_OPS.en.md'), /MESSAGE citations[\s\S]*requires the corresponding resource permissions/i);
