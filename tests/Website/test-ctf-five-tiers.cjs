const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const challenges = JSON.parse(fs.readFileSync(path.join(root, 'sites/astatradon/src/academy/ctf.json'), 'utf8'));
const mirroredChallenges = JSON.parse(fs.readFileSync(path.join(root, 'website/academy/ctf.json'), 'utf8'));
const endpoints = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const progression = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/AchievementProgression.cs'), 'utf8');
const schema = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
const display = fs.readFileSync(path.join(root, 'src/AstatRadon.Core/Models/AcademyDisplayText.cs'), 'utf8');
const academyUi = fs.readFileSync(path.join(root, 'sites/astatradon/src/academy/academy.js'), 'utf8');
const mirroredAcademyUi = fs.readFileSync(path.join(root, 'website/academy/academy.js'), 'utf8');

const expected = new Map([['Beginner', 50], ['Easy', 100], ['Medium', 250], ['Hard', 500], ['Expert', 750]]);
assert.ok(challenges.length >= expected.size, 'the isolated lab should cover all five requested tiers and may add exercises');
assert.deepEqual(mirroredChallenges, challenges, 'the mirrored Website challenge catalog must stay in sync with canonical assets');
assert.equal(new Set(challenges.map(item => item.id)).size, challenges.length, 'challenge IDs must be unique');
assert.deepEqual(new Set(challenges.map(item => item.difficulty)), new Set(expected.keys()), 'all requested difficulty tiers must be present');
for (const challenge of challenges) {
  const expectedXp = challenge.id === 'lab-version-applicability' ? 150 : expected.get(challenge.difficulty);
  assert.equal(challenge.xp, expectedXp, `${challenge.id} should use its published XP award`);
  assert.ok(challenge.prompt && challenge.artifact && challenge.hint, `${challenge.id} needs a complete offline exercise`);
  assert.doesNotMatch(challenge.artifact, /https?:\/\//i, `${challenge.id} must not target network infrastructure`);
  assert.ok(endpoints.includes(`["${challenge.id}"]=`), `the server must own the answer for ${challenge.id}`);
  assert.doesNotMatch(JSON.stringify(challenge), /"answer"\s*:/i, 'correct answers must not ship to clients');
  assert.ok(display.includes(`["${challenge.difficulty}"]`), `Desktop should localize ${challenge.difficulty}`);
}
const passwordSpray = challenges.find(item => item.id === 'lab-auth-pattern');
assert.ok(passwordSpray, 'the password-pattern lab must be present');
const authAttempts = passwordSpray.artifact.split(/\r?\n/);
assert.equal(authAttempts.length, 5, 'the password-spray lab must show five attempts');
const credentialFingerprints = authAttempts.map(line => line.match(/\bcredential_fingerprint=([A-Z0-9-]+)\b/)?.[1]);
assert.deepEqual(new Set(credentialFingerprints), new Set(['LAB-REUSED-01']), 'every simulated account must have the same explicit synthetic credential fingerprint');
assert.ok(authAttempts.every(line => /\buser=account-\d{2}\b/.test(line) && /\bresult=AUTH-FAIL\b/.test(line)), 'the repeated credential fingerprint must span distinct failed accounts');
assert.match(passwordSpray.prompt, /синтетический отпечаток/i, 'the lab must identify its credential marker as synthetic');
assert.match(passwordSpray.hint, /уникальных отпечатков/i, 'the hint must guide the learner to compare evidence across attempts');
assert.doesNotMatch(passwordSpray.hint, /password-spray/i, 'the hint must not reveal the classification');
assert.match(endpoints, /\["lab-auth-pattern"\]=\("password-spray","Hard",500\)/, 'the server-owned answer remains password-spray');
for (const [tier, label] of [['Beginner', 'Начальный'], ['Easy', 'Лёгкий'], ['Medium', 'Средний'], ['Hard', 'Сложный'], ['Expert', 'Экспертный']]) {
  assert.ok(academyUi.includes(`${tier}:'${label}'`), `Website CTF cards should show the ${label} tier`);
}
assert.match(academyUi, /Войдите через раздел «Поддержка» в этой вкладке, чтобы сохранить XP\./, 'CTF guidance should point to the page that establishes the session token');
assert.doesNotMatch(academyUi, /Войдите через Community/, 'CTF guidance must not point to the in-memory Community session');
assert.match(mirroredAcademyUi, /Войдите через раздел «Поддержка» в этой вкладке, чтобы сохранить XP\./, 'the legacy website mirror must use the same session guidance');
assert.doesNotMatch(mirroredAcademyUi, /Войдите через Community/, 'the legacy website mirror must not point to the in-memory Community session');
assert.match(schema, /ctf-five-tiers-v1/);
assert.ok(schema.includes("CONSTRAINT academy_ctf_completions_tier_score_check CHECK((difficulty,score) IN (('Beginner',50),('Easy',100),('Medium',250),('Hard',500),('Expert',750)))"), 'database must enforce each tier’s exact server-owned XP amount');
assert.match(progression, /AchievementMetric\.CtfBeginner/);
assert.match(progression, /AchievementMetric\.CtfExpert/);

console.log('PASS isolated CTF covers five server-verified tiers, evidence-backed password-spray classification, localized labels, and answer-free client data');
