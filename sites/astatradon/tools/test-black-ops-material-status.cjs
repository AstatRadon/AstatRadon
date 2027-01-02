const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..', 'src', 'black-ops');
const ru = fs.readFileSync(path.join(root, 'index.html'), 'utf8');
const en = fs.readFileSync(path.join(root, 'en', 'index.html'), 'utf8');
for (const [label, html, required] of [
  ['Russian', ru, ['Intelligence Transfer', 'bo-partial', 'SHA-256', 'атрибутированные комментарии', 'неизменяема', 'Обсуждение не является цепочкой хранения', 'Ссылки не извлекаются', 'сертифицированное хранение не реализованы', 'синтетическая задача на применимость версии ПО', 'не реализованы']],
  ['English', en, ['Intelligence Transfer', 'bo-partial', 'SHA-256', 'attributed comments', 'append-only', 'separate from evidence custody', 'References are not fetched automatically', 'synthetic software-version applicability exercise', 'are not implemented yet']],
]) {
  for (const phrase of required) {
    if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate material status: ${phrase}`);
  }
}
for (const [label, html, required] of [
  ['Russian', ru, ['Reverse Engineering Lab', 'PE-время/тип/subsystem', 'Файл не запускается', 'не отправляется на сервер', 'статус отзыва сертификата не проверяется']],
  ['English', en, ['Reverse Engineering Lab', 'PE timestamp/type/subsystem', 'Files are not executed', 'or uploaded', 'revocation status is not checked']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate Reverse Engineering Lab status: ${phrase}`);
}
for (const [label, html, required] of [
  ['Russian', ru, ['Target Matrix', 'факт', 'гипотеза', 'ReviewMatrix', 'принять или отклонить независимую проверку сущности или связи', 'Автоматическое обогащение не реализовано']],
  ['English', en, ['Target Matrix', 'fact, hypothesis, or lead', 'ReviewMatrix', 'entity or link in a one-time independent review', 'Automated enrichment is not implemented']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate Target Matrix status: ${phrase}`);
}
for (const [label, html, required] of [
  ['Russian', ru, ['Vulnerability Hunter', 'точному CPE 2.3', 'FIRST EPSS', 'каталога CISA KEV', 'отсутствие в каталоге не доказывает безопасность', 'Ограниченную сводку можно сохранить как гипотезу', 'Совпадение CPE не доказывает наличие уязвимой конфигурации']],
  ['English', en, ['Vulnerability Hunter', 'exact CPE 2.3', 'FIRST EPSS', 'CISA KEV catalog', 'absence from the catalog is not proof of safety', 'A bounded summary can be saved as a hypothesis', 'does not prove the vulnerable configuration is installed']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate Vulnerability Hunter status: ${phrase}`);
}
for (const [label, html, required] of [
  ['Russian', ru, ['Attack Surface Analyzer', 'ревизию с прежними и новыми значениями', 'Автоматическое сканирование']],
  ['English', en, ['Attack Surface Analyzer', 'auditable revision containing the prior and new values', 'Automated scanning']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate Attack Surface revision status: ${phrase}`);
}
for (const [label, html, required, stale] of [
  ['Russian', ru, ['UseTools', 'ThreatFox', 'URLhaus', 'точный scope', 'журнал операции', 'Активное сканирование'], ['исполняемых инструментов и аудита запуска пока нет']],
  ['English', en, ['UseTools', 'ThreatFox', 'URLhaus', 'exact operation scope', 'operation history', 'Active scanning'], ['tool-run audit are implemented']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate passive tool access status: ${phrase}`);
  for (const phrase of stale) if (html.includes(phrase)) throw new Error(`${label} BLACK OPS page contains stale tool status: ${phrase}`);
}
for (const [label, html, required] of [
  ['Russian', ru, ['локальную базу и зашифрованные материалы', 'того же пользователя Windows', 'резервирование серверного хранилища']],
  ['English', en, ['local database and encrypted evidence', 'same Windows user', 'server vault backups']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} missing local archive limitation: ${phrase}`);
}
console.log('PASS BLACK OPS Intelligence Transfer public status distinguishes encrypted attachment, append-only discussion, evidence custody and remaining limits in RU/EN');

for (const [label, html, required] of [
  ['Russian', ru, ['ASTAT HYDRA', 'Сравнение экспортируется в Markdown', 'SHA-256 сценария и обеих оценок']],
  ['English', en, ['ASTAT HYDRA', 'Comparison exports include SHA-256 hashes', 'saved Markdown is checked against the original reviews']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(label + ' HYDRA disclosure missing: ' + phrase);
}
console.log('PASS HYDRA comparison export disclosure in RU/EN');

for (const [label, html, checks] of [
  ['RU', ru, [[16, '\u0446\u0435\u043f\u043e\u0447\u043a\u0443 \u043d\u0435\u0437\u0430\u0432\u0435\u0440\u0448'], [18, '\u043d\u0435\u0437\u0430\u0432\u0438\u0441\u0438\u043c\u043e\u0435 \u043f\u0440\u0438\u043d\u044f\u0442\u0438\u0435'], [19, '\u043f\u043e\u0440\u044f\u0434\u043a\u0430 \u043a\u043b\u044e\u0447\u0435\u0439']]],
  ['EN', en, [[16, 'longest remaining prerequisite chain'], [18, 'verifies custody integrity and independent acceptance'], [19, 'duplicate backup summaries regardless of key order']]],
]) {
  for (const [number, phrase] of checks) {
    const article = html.match(new RegExp('<article[^>]*><header><small>' + number + '</small>[^]*?</article>'));
    if (!article || !article[0].includes(phrase)) throw new Error(label + ' module disclosure missing: ' + number);
  }
}
console.log('PASS workflow, communications and vault disclosures in RU/EN');
