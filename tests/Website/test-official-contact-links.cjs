const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/index.html'), 'utf8');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/site.js'), 'utf8');
const helper = source.match(/function officialContactUrl\(value,kind\)\{[^\n]*\}/)?.[0];
assert.ok(helper, 'official contact links should pass through the URL validator');
const officialContactUrl = vm.runInNewContext(`${helper}; officialContactUrl`, { URL });

assert.equal(officialContactUrl('https://example.org/about', 'website').hostname, 'example.org');
assert.equal(officialContactUrl('https://user:pass@example.org/', 'website'), null, 'HTTPS userinfo should be rejected');
assert.equal(officialContactUrl('http://example.org/', 'website'), null, 'non-HTTPS links should be rejected');
assert.equal(officialContactUrl('https://example.org/a b', 'website'), null, 'raw whitespace should be rejected');
assert.equal(officialContactUrl(`https://example.org/${'a'.repeat(300)}`, 'website'), null, 'oversized links should be rejected');
assert.equal(officialContactUrl('https://github.com/AstatRadon/AstatRadon', 'github').hostname, 'github.com');
assert.equal(officialContactUrl('https://github.com.evil.example/AstatRadon', 'github'), null, 'GitHub lookalikes should be rejected');
assert.equal(officialContactUrl('https://github.com/AstatRadon', 'github'), null, 'GitHub links should identify a repository');
assert.match(source, /entries\[i\]\[2\]\?`\$\{entries\[i\]\[0\]\} · \$\{entries\[i\]\[2\]\}`/,
  'rendered external contact links should expose their canonical hostname');
assert.match(html, /site\.js\?v=20261214-official-contact-host-r1/, 'the updated page should not reuse the previous cached script');
console.log('PASS Official contact links validate destination and display canonical host');
