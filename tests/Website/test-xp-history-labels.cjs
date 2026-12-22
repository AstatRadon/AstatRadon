const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const sourcePath = 'sites/astatradon/src/academy/academy.js';
const source = fs.readFileSync(path.join(root, sourcePath), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/academy/index.html'), 'utf8');
for (const [sourceKey, label] of [
  ['academy_course', 'Курс Академии'],
  ['forum_helpful', 'Полезный ответ в Форуме'],
  ['ctf_beginner', 'CTF · начальный уровень'],
  ['ctf_easy', 'CTF · лёгкий уровень'],
  ['ctf_medium', 'CTF · средний уровень'],
  ['ctf_hard', 'CTF · сложный уровень'],
  ['ctf_expert', 'CTF · экспертный уровень']
]) {
  assert.ok(source.includes(`'${sourceKey}':'${label}'`), `XP source ${sourceKey} should have a Russian label`);
}
assert.match(source, /\|\|'Подтверждённое событие платформы'/, 'Unknown sources should not expose internal codes');
assert.match(source, /xpSourceLabel\(event\.source\)/, 'History should render localized event names');
assert.match(html, /academy\.js\?v=20261214-preserve-corrupt-progress-r1/, 'Updated Academy progress handling must bypass stale browser caches');

console.log('PASS Website XP history maps technical event codes to Russian labels and refreshes the Academy script');
