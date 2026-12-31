const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const source = fs.readFileSync(path.join(__dirname, '../src/black-ops/contacts.js'), 'utf8');
const context = vm.createContext({ URL });
vm.runInContext(source, context);
const validate = (value, kind) => vm.runInContext('officialContactUrl', context)(value, kind);
assert.equal(validate('https://github.com/AstatRadon/AstatRadon', 'github').hostname, 'github.com');
assert.equal(validate('https://astatradon.online/', 'website').protocol, 'https:');
for (const value of ['javascript:alert(1)', 'http://example.org/', 'https://user:pass@example.org/',
  'https://example.org:8443/', 'https://example.org/\n', 'x'.repeat(301), null])
  assert.equal(validate(value, 'website'), null);
for (const value of ['https://github.com.evil.example/a/b', 'https://github.com/a',
  'https://github.com/a/b?token=secret', 'https://github.com/a/b#fragment'])
  assert.equal(validate(value, 'github'), null);
console.log('PASS BLACK OPS official contact URL validation');
