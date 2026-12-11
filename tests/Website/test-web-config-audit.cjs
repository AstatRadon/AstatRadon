const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const sourceRoot = path.resolve(__dirname, '../../sites/astatradon/src/workspace');
const staticHtmlCache = fs.readFileSync(path.resolve(__dirname, '../../docs/nginx/astatradon-static-html-cache.conf'), 'utf8');
assert.match(staticHtmlCache, /location\s+~\*\s+\\\.html\$/,
  'HTML responses should be matched explicitly for revalidation');
assert.match(staticHtmlCache, /add_header\s+Cache-Control\s+"no-cache"\s+always/,
  'HTML documents should revalidate and pick up current versioned scripts');
assert.match(staticHtmlCache, /include\s+\/etc\/nginx\/snippets\/astatradon-security-headers\.conf/,
  'the HTML cache location must preserve the shared security headers');
const context = vm.createContext({ Map, Set, Object, Array, String, Number, RegExp, Error, JSON });
vm.runInContext(fs.readFileSync(path.join(sourceRoot, 'web-config-audit.js'), 'utf8'), context);
const audit = context.astatWebConfigAudit;

const complete = [
  'HTTP/1.1 200 OK',
  'Strict-Transport-Security: max-age=31536000; includeSubDomains',
  "Content-Security-Policy: default-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'none'",
  'X-Content-Type-Options: nosniff',
  'X-Frame-Options: DENY',
  'Referrer-Policy: strict-origin-when-cross-origin',
  "Permissions-Policy: camera=(), microphone=()",
].join('\n');

const good = audit.analyze(complete);
assert.equal(good.headersCount, 6);
assert.equal(good.findings.filter(item => item.severity === 'warning').length, 0);
assert.ok(good.findings.some(item => item.code === 'csp' && item.severity === 'ok'));
assert.match(good.note, /Запросов к домену не выполнялось/);

const missing = audit.analyze('Server: example\nX-Content-Type-Options: nosniff');
assert.ok(missing.findings.some(item => item.code === 'csp' && item.severity === 'warning'));
assert.ok(missing.findings.some(item => item.code === 'hsts' && item.severity === 'warning'));
assert.ok(missing.findings.some(item => item.code === 'referrer' && item.severity === 'warning'));

const duplicate = audit.analyze('X-Test: one\nX-Test: two');
assert.ok(duplicate.findings.some(item => item.code === 'duplicates' && item.severity === 'warning'));
assert.throws(() => audit.analyze('NoColonHeader'), /разобрать строку/);
assert.throws(() => audit.analyze('X-Test: safe\nBad Header: value'), /недопустимые символы/);
assert.throws(() => audit.analyze('X-Test: value\n\tcontinued'), /разобрать строку/);
assert.throws(() => audit.analyze('x'.repeat(65537)), /64 КиБ/);
const json = audit.analyze(JSON.stringify({ 'X-Content-Type-Options': 'nosniff', 'X-Frame-Options': 'SAMEORIGIN' }));
assert.equal(json.headersCount, 2);

const risks = audit.analyze([
  'Referrer-Policy: unsafe-url',
  'Access-Control-Allow-Origin: *',
  'Access-Control-Allow-Credentials: true',
  'Set-Cookie: session=abc; SameSite=None',
  'Set-Cookie: preference=dark; Secure; HttpOnly; SameSite=Lax',
].join('\n'));
assert.ok(risks.findings.some(item => item.code === 'referrer' && item.severity === 'warning'));
assert.ok(risks.findings.some(item => item.code === 'cors' && item.severity === 'warning'));
assert.ok(risks.findings.some(item => item.code === 'cookie' && item.severity === 'warning' && /session/.test(item.title)));
assert.ok(risks.findings.some(item => item.code === 'cookie' && item.severity === 'ok' && /preference/.test(item.title)));
const cookieReport = audit.analyzeCookies('Set-Cookie: session=abc; SameSite=None\nprefs=dark; Secure; HttpOnly; SameSite=Lax');
assert.equal(cookieReport.length, 2);
assert.ok(cookieReport[0].detail.includes('Secure для SameSite=None'));
assert.equal(cookieReport[1].severity, 'ok');
assert.ok(audit.analyzeCookies('session')[0].detail.includes('допустимым именем'));

const ui = fs.readFileSync(path.join(sourceRoot, 'web-config-audit-ui.js'), 'utf8');
const workspace = fs.readFileSync(path.join(sourceRoot, 'workspace.js'), 'utf8');
const html = fs.readFileSync(path.join(sourceRoot, 'index.html'), 'utf8');
assert.match(workspace, /Web Configuration Audit','Проверка вставленных HTTP заголовков[^']*','Ready'/);
assert.match(html, /web-config-audit\.js[^>]+defer><\/script><script src="workspace\.js/);
assert.match(html, /web-config-audit-ui\.js[^>]+defer>/);
assert.doesNotMatch(fs.readFileSync(path.join(sourceRoot, 'web-config-audit.js'), 'utf8'), /\bfetch\s*\(/);
assert.doesNotMatch(ui, /\bfetch\s*\(/);
assert.match(workspace, /astatWebConfigAudit\.analyzeCookies\(v\)/);
console.log('PASS local HTTP security-header audit, parsing bounds, no-network behavior, and Workspace catalog wiring');
