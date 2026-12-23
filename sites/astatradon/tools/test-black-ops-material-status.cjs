const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..', 'src', 'black-ops');
const ru = fs.readFileSync(path.join(root, 'index.html'), 'utf8');
const en = fs.readFileSync(path.join(root, 'en', 'index.html'), 'utf8');
for (const [label, html, required] of [
  ['Russian', ru, ['Intelligence Transfer', 'bo-partial', 'SHA-256', 'Файлы не загружаются', 'ссылки автоматически не открываются', 'синтетическая задача на применимость версии ПО', 'не реализованы']],
  ['English', en, ['Intelligence Transfer', 'bo-partial', 'SHA-256', 'Files are not uploaded', 'references are not fetched', 'synthetic software-version applicability exercise', 'are not implemented yet']],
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
  ['Russian', ru, ['Target Matrix', 'факт', 'гипотеза', 'автоматического обогащения']],
  ['English', en, ['Target Matrix', 'fact, hypothesis, or lead', 'no automatic enrichment']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate Target Matrix status: ${phrase}`);
}
for (const [label, html, required] of [
  ['Russian', ru, ['Vulnerability Hunter', 'точный CPE', 'сохранить ограниченную сводку как гипотезу', 'не подтверждает наличие уязвимой конфигурации']],
  ['English', en, ['Vulnerability Hunter', 'exact CPE', 'saved as an operation material classified as a hypothesis', 'does not prove that the vulnerable configuration is installed']],
]) {
  for (const phrase of required) if (!html.includes(phrase)) throw new Error(`${label} BLACK OPS page is missing accurate Vulnerability Hunter status: ${phrase}`);
}
console.log('PASS BLACK OPS Intelligence Transfer public status describes metadata-only records and file-transfer limits in RU/EN');
