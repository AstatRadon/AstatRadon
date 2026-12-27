const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const challenges = JSON.parse(fs.readFileSync(path.join(root, 'sites/astatradon/src/academy/ctf.json'), 'utf8'));
const endpoints = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const progression = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/AchievementProgression.cs'), 'utf8');
const schema = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
const display = fs.readFileSync(path.join(root, 'src/AstatRadon.Core/Models/AcademyDisplayText.cs'), 'utf8');
const academyUi = fs.readFileSync(path.join(root, 'sites/astatradon/src/academy/academy.js'), 'utf8');

const expected = new Map([['Beginner', 50], ['Easy', 100], ['Medium', 250], ['Hard', 500], ['Expert', 750]]);
assert.equal(challenges.length, expected.size, 'the isolated lab should cover exactly the five requested tiers');
assert.equal(new Set(challenges.map(item => item.id)).size, challenges.length, 'challenge IDs must be unique');
assert.deepEqual(new Set(challenges.map(item => item.difficulty)), new Set(expected.keys()), 'all requested difficulty tiers must be present');
for (const challenge of challenges) {
  assert.equal(challenge.xp, expected.get(challenge.difficulty), `${challenge.id} should use the tier XP award`);
  assert.ok(challenge.prompt && challenge.artifact && challenge.hint, `${challenge.id} needs a complete offline exercise`);
  assert.doesNotMatch(challenge.artifact, /https?:\/\//i, `${challenge.id} must not target network infrastructure`);
  assert.ok(endpoints.includes(`["${challenge.id}"]=`), `the server must own the answer for ${challenge.id}`);
  assert.doesNotMatch(JSON.stringify(challenge), /"answer"\s*:/i, 'correct answers must not ship to clients');
  assert.ok(display.includes(`["${challenge.difficulty}"]`), `Desktop should localize ${challenge.difficulty}`);
}
for (const [tier, label] of [['Beginner', 'Начальный'], ['Easy', 'Лёгкий'], ['Medium', 'Средний'], ['Hard', 'Сложный'], ['Expert', 'Экспертный']]) {
  assert.ok(academyUi.includes(`${tier}:'${label}'`), `Website CTF cards should show the ${label} tier`);
}
assert.match(schema, /ctf-five-tiers-v1/);
assert.ok(schema.includes("CONSTRAINT academy_ctf_completions_tier_score_check CHECK((difficulty,score) IN (('Beginner',50),('Easy',100),('Medium',250),('Hard',500),('Expert',750)))"), 'database must enforce each tier’s exact server-owned XP amount');
assert.match(progression, /AchievementMetric\.CtfBeginner/);
assert.match(progression, /AchievementMetric\.CtfExpert/);

console.log('PASS isolated CTF covers five server-verified tiers, localized labels, and answer-free client data');
