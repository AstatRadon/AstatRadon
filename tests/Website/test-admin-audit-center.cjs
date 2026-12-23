const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const control = path.join(root, 'sites/astatradon/src/control');
const api = path.join(root, 'src/AstatRadon.Server/wwwroot/control');
const html = fs.readFileSync(path.join(control, 'index.html'), 'utf8');
const script = fs.readFileSync(path.join(control, 'control.js'), 'utf8');
const apiScript = fs.readFileSync(path.join(api, 'control.js'), 'utf8');
const backend = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');

assert.equal(script, apiScript, 'Website and API Control Center source must be identical');
assert.match(html, /id="audit-query"[^>]*maxlength="120"/, 'audit search must have a bounded query');
assert.match(html, /id="audit-action"/, 'audit view must provide an action filter');
assert.match(html, /id="audit-source"[\s\S]*professional_status_catalog/, 'audit view must provide a category filter for every audit source');
assert.match(html, /id="audit-previous"[\s\S]*id="audit-next"/, 'audit view must provide paging');
assert.match(html, /audit-export-csv[\s\S]*audit-export-json/, 'audit view must offer CSV and JSON exports');
assert.match(script, /СВЕДЕНИЯ/, 'audit table should include a details action column');
assert.ok(script.includes("setAttribute('aria-label', `Подробнее о событии:"), 'audit details action should have a descriptive accessible name');
assert.ok(script.includes("window.astatControlDialogs.info('Сведения о событии аудита'"), 'audit rows must open an accessible full event details card');
assert.match(script, /\['Результат', 'Успешно:[\s\S]*?\['Предыдущее значение'[\s\S]*?\['Новое значение'/, 'audit details should include operation result and before/after values');
assert.match(fs.readFileSync(path.join(control, 'action-dialogs.js'), 'utf8'), /info: \(title, lines\) => openInfo/, 'audit details should use the accessible native dialog helper');
assert.match(script, /apiResponse\(`\/account\/admin\/audit\?\$\{params\}`\)/, 'audit page must use the authorized no-store API response');
assert.match(script, /params\.set\('source',\s*\$\('#audit-source'\)\.value\)/, 'audit source selection must be sent to the server');
assert.match(script, /X-Total-Count[\s\S]*X-Page-Size/, 'audit page must display server pagination metadata');
assert.match(script, /replaceAll\('\"', '\"\"'\)/, 'CSV export must escape embedded quotes');
assert.match(script, /const fields = \['id','createdAt','source','actor','target','action','reason','oldValue','newValue'\]/, 'CSV export must preserve event ID and category with the visible event data');
assert.match(script, /\^\[=\+\\-@\\t\\r\]/, 'CSV export must prevent spreadsheet formula injection');
assert.match(backend, /app\.MapGet\("\/account\/admin\/audit"[\s\S]*PlatformPermission\.ViewAuditLogs/, 'audit reads must retain the backend permission check');
assert.match(backend, /query\.Length > 120 \|\| actionFilter\.Length > 80 \|\| sourceFilter\.Length > 80/, 'audit filters must be bounded');
assert.match(backend, /\(\$3='' OR source=\$3\)/, 'audit category filtering must remain parameterized on the server');
assert.match(backend, /LIMIT \$4 OFFSET \$5[\s\S]*X-Total-Count[\s\S]*X-Page-Size/, 'audit reads must use bounded server pagination and totals');
assert.match(backend, /audit\.old_role,audit\.new_role/, 'role audit must expose previous and new role values');
assert.match(backend, /professional_status_catalog_audit[\s\S]*professional_status_' \|\| audit\.action/, 'custom professional-status catalog changes must appear in the searchable central audit feed');
assert.match(backend, /audit\.snapshot->'before'->>'title'[\s\S]*audit\.snapshot->'after'->>'title'/, 'status catalog audit must show before and after labels');
assert.match(backend, /CacheControl = "no-store"|CacheControl = "no-store"/, 'audit responses must not be cached');

console.log('PASS Audit Center search, action filters, paging, exports, permission gate, and role-change details');
