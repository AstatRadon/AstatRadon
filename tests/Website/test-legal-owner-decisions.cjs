const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const read = file => fs.readFileSync(path.join(root, file), 'utf8');
for (const language of ['ru', 'en']) {
  const suffix = language === 'en' ? '/en' : '';
  const terms = read(`sites/astatradon/src/terms${suffix}/index.html`);
  const privacy = read(`sites/astatradon/src/privacy${suffix}/index.html`);
  for (const page of [terms, privacy]) {
    assert.match(page, page === privacy ? /2026-12-27-draft-5/ : /2026-12-27-draft-3/);
    assert.match(page, language === 'ru' ? /ЧЕРНОВИК — НЕ УТВЕРЖДЁН И НЕ ДЕЙСТВУЕТ/ : /DRAFT - NOT APPROVED OR IN EFFECT/);
    assert.match(page, language === 'ru' ? /Чехии/ : /Czechia/);
    assert.match(page, /astatradoncommunity@gmail\.com/);
  }
  assert.match(terms, language === 'ru' ? /право Чехии/ : /Czech law/);
  assert.match(privacy, language === 'ru' ? /технических журналов и резервных копий составляет 30 дней/ : /target retention for technical logs and backups is 30 days/);
  assert.match(terms, language === 'ru' ? /право Чехии/ : /Czech law/);
  assert.match(privacy, language === 'ru' ? /Утечка данных требует реагирования/ : /breach requires response and risk assessment/);
}
console.log('PASS bilingual legal drafts retain owner decisions and draft notices');


