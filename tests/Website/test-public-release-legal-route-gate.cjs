const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');

const preflightPath = path.resolve(__dirname, '../../scripts/Test-PublicSiteRelease.ps1');
const source = fs.readFileSync(preflightPath, 'utf8');
const gatePath = path.resolve(__dirname, '../../scripts/PublicLegalGate.psm1');
const gateSource = fs.readFileSync(gatePath, 'utf8');
const routesBlock = source.match(/\$routes\s*=\s*@\(([\s\S]*?)\n\)/);
assert.ok(routesBlock, 'public release preflight must declare its required routes');

for (const route of ['/terms/', '/privacy/']) {
  assert.ok(routesBlock[1].includes(`'${route}'`), `public release preflight must require ${route}`);
}

assert.match(source, /if\s*\(\[int\]\$response\.StatusCode\s*-ne\s*200\)/,
  'preflight must fail when a required route is unavailable');
assert.match(source, /\$failures\.Add\(/,
  'preflight must collect failures so one unavailable route does not hide later results');
assert.match(source, /Read-only preflight found \$\(\$failures\.Count\) issue\(s\)/,
  'preflight must summarize all collected failures at the end');
assert.match(source, /@\([^\r\n]*'\/terms\/'[^\r\n]*'\/privacy\/'[^\r\n]*\)/,
  'legal pages must be included in the security-header checks');
assert.match(source, /legalVersionSource\s*=\s*Get-Content\s+-Raw/,
  'preflight must read the versions accepted by the registration contract');
assert.match(source, /approved version/,
  'preflight must verify the published legal-document versions');
assert.match(source, /Import-Module[^\r\n]*PublicLegalGate\.psm1/,
  'preflight must load the shared public-legal approval gate');
assert.match(source, /Assert-ApprovedPublicLegalHtml/,
  'preflight must apply the shared approval gate to each public legal route');
assert.match(gateSource, /черновик/,
  'shared approval gate must reject pages that identify themselves as drafts');
assert.match(gateSource, /ExpectedVersion/,
  'shared approval gate must require the legal version declared by registration');

console.log('Public release legal-route gate checks passed.');
