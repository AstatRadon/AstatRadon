const assert = require('node:assert/strict');
const crypto = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../../');
const challenges = JSON.parse(fs.readFileSync(path.join(root, 'website/academy/ctf.json'), 'utf8'));
const server = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');
const start = server.indexOf('private static readonly IReadOnlyDictionary<string,(string Answer,string Difficulty,int Xp)> CtfChallenges');
assert.notEqual(start, -1, 'Server must define the authoritative CTF answer catalog');
const end = server.indexOf('\n    };', start);
assert.notEqual(end, -1, 'Server CTF answer catalog must be a complete declaration');
const catalog = server.slice(start, end);
const answers = new Map([...catalog.matchAll(/^\s*\["([^"]+)"\]=\("([^"]*)","([^"]+)",(\d+)\),?$/gm)]
  .map(([, id, answer, difficulty, xp]) => [id, { answer, difficulty, xp: Number(xp) }]));

assert.ok(challenges.length > 0, 'At least one training challenge must be published');
assert.equal(new Set(challenges.map(({ id }) => id)).size, challenges.length, 'Challenge IDs must be unique');
assert.deepEqual([...answers.keys()].sort(), challenges.map(({ id }) => id).sort(),
  'Every published challenge must have exactly one server-verified answer');
for (const challenge of challenges) {
  const serverEntry = answers.get(challenge.id);
  assert.ok(serverEntry, `${challenge.id} must exist in the server answer catalog`);
  assert.equal(serverEntry.difficulty, challenge.difficulty, `${challenge.id} difficulty must match the server`);
  assert.equal(serverEntry.xp, challenge.xp, `${challenge.id} XP must match the server`);
  for (const field of ['title', 'prompt', 'artifact', 'hint']) {
    assert.equal(typeof challenge[field], 'string', `${challenge.id} must include ${field}`);
    assert.ok(challenge[field].trim(), `${challenge.id} ${field} must not be empty`);
  }
}

const sourceChallenge = challenges.find(({ id }) => id === 'lab-auth-source');
const sourceAnswer = sourceChallenge.artifact.match(/event=AUTH-FAIL[^\r\n]*source_ip=([^\s]+)/i)?.[1];
assert.equal(answers.get('lab-auth-source')?.answer, sourceAnswer,
  'Authentication-log answer must be supported by the matching failed event');

const evidenceChallenge = challenges.find(({ id }) => id === 'lab-evidence-sha256');
const evidenceText = evidenceChallenge.artifact.match(/Содержимое \(UTF-8, одна строка\): ([^\r\n]+)/)?.[1];
assert.ok(evidenceText, 'Evidence challenge must identify the exact bytes to hash');
const evidenceHash = crypto.createHash('sha256').update(evidenceText, 'utf8').digest('hex').toUpperCase();
assert.equal(answers.get('lab-evidence-sha256')?.answer, evidenceHash,
  'Evidence challenge answer must be the SHA-256 of its stated UTF-8 content');

const patternChallenge = challenges.find(({ id }) => id === 'lab-auth-pattern');
const attempts = [...patternChallenge.artifact.matchAll(/source=(\S+) user=(\S+) credential_fingerprint=(\S+) result=AUTH-FAIL/g)];
assert.ok(attempts.length >= 3, 'Pattern challenge must provide multiple failed attempts');
assert.equal(new Set(attempts.map(([, source]) => source)).size, 1, 'Password-spray fixture must use one source');
assert.equal(new Set(attempts.map(([, , user]) => user)).size, attempts.length, 'Password-spray fixture must target multiple accounts');
assert.equal(new Set(attempts.map(([, , , fingerprint]) => fingerprint)).size, 1,
  'Password-spray fixture must show the same credential fingerprint across accounts');
assert.equal(answers.get('lab-auth-pattern')?.answer, 'password-spray',
  'Pattern answer must match the evidence in the training fixture');

console.log(`PASS ${challenges.length} Academy CTF fixtures match server validation and verifiable evidence`);
