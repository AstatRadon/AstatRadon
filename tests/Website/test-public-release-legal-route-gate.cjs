const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');

const preflightPath = path.resolve(__dirname, '../../scripts/Test-PublicSiteRelease.ps1');
const source = fs.readFileSync(preflightPath, 'utf8');
const routesBlock = source.match(/\$routes\s*=\s*@\(([\s\S]*?)\n\)/);
assert.ok(routesBlock, 'public release preflight must declare its required routes');

for (const route of ['/terms/', '/privacy/']) {
  assert.ok(routesBlock[1].includes(`'${route}'`), `public release preflight must require ${route}`);
}

assert.match(source, /if\s*\(\[int\]\$response\.StatusCode\s*-ne\s*200\)/,
  'preflight must fail when a required route is unavailable');
assert.match(source, /@\([^\r\n]*'\/terms\/'[^\r\n]*'\/privacy\/'[^\r\n]*\)/,
  'legal pages must be included in the security-header checks');
assert.match(source, /legalVersionSource\s*=\s*Get-Content\s+-Raw/,
  'preflight must read the versions accepted by the registration contract');
assert.match(source, /approved version/,
  'preflight must verify the published legal-document versions');
assert.match(source, /не\\s\+утвержд\[её\]н\|не\\s\+действует/,
  'preflight must reject unapproved or non-operative legal drafts');

console.log('Public release legal-route gate checks passed.');
