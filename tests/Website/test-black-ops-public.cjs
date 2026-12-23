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
  assert.match(html, /not yet implemented|ещё не реализованы/i);
  assert.match(html, /class="bo-titleWide"/);
  assert.match(html, /class="bo-titleNarrow"/);
  assert.doesNotMatch(html, /password\s*=|api[_-]?key\s*=|BEGIN (?:RSA |OPENSSH )?PRIVATE KEY/i);
}

assert.equal((moduleCatalog.match(/^\| \d{2} \|/gm) || []).length, 25, 'GitHub module catalog must contain exactly 25 entries');
const moduleNames = [...moduleCatalog.matchAll(/^\| \d{2} \| ([^|]+) \|/gm)].map(match => match[1].trim());
for (const name of moduleNames) {
  assert.ok(ruPage.includes(`<h3>${name}</h3>`), `Russian page is missing ${name}`);
  assert.ok(enPage.includes(`<h3>${name}</h3>`), `English page is missing ${name}`);
}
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
assert.match(ruPage, /другой участник[^<]+может одобрить или отклонить/i, 'Russian page must describe the separate reviewer');
assert.match(enPage, /another member may approve or reject/i, 'English page must describe the separate reviewer');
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
assert.match(ruPage, /разбор пассивного DNS-наблюдения \(4 шага\)[\s\S]*DNS-наблюдение остаётся зацепкой/i, 'Russian page must describe the audited passive DNS triage workflow');
assert.match(enPage, /passive DNS observation triage \(4 steps\)[\s\S]*remains a lead/i, 'English page must describe the audited passive DNS triage workflow');
assert.match(moduleCatalog, /разбор пассивного DNS-наблюдения \(4 шага\)/i, 'Russian GitHub catalog must describe the passive DNS triage workflow');
assert.match(read('BLACK_OPS.en.md'), /passive DNS-observation triage \(4 steps\)/i, 'English GitHub catalog must describe the passive DNS triage workflow');
assert.match(ruPage, /сохранять серверные версии с порядковым номером, временем, причиной и SHA-256/i, 'Russian page must describe server-versioned reports and their integrity metadata');
assert.match(enPage, /numbered server versions with time, reason, and SHA-256/i, 'English page must describe server-versioned reports and their integrity metadata');
assert.match(ruPage, /участникам доступны последние 20 версий/i, 'Russian page must disclose the server report history limit');
assert.match(enPage, /export the latest 20 as Markdown/i, 'English page must disclose the server report history limit');
assert.match(ruPage, /не подтверждает полноту или юридическую силу/i, 'Russian page must disclose the limits of report hashes');
assert.match(enPage, /does not prove completeness or legal validity/i, 'English page must disclose the limits of report hashes');

console.log('PASS BLACK OPS public pages: 25 modules per language, announcement article pages, metadata, homepage entry, and sitemap/robots');
