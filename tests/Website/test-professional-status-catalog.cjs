const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const server = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/Program.cs'), 'utf8');
const source = server.slice(server.indexOf('CREATE TABLE IF NOT EXISTS astatradon.professional_statuses'), server.indexOf('ALTER TABLE astatradon.accounts ADD COLUMN IF NOT EXISTS professional_status'));
const expected = [
  ['Developer', 'Developer'], ['SecurityResearcher', 'Security Researcher'], ['OSINTInvestigator', 'OSINT Investigator'],
  ['PenetrationTester', 'Penetration Tester'], ['DigitalForensicsAnalyst', 'Digital Forensics Analyst'],
  ['MalwareAnalyst', 'Malware Analyst'], ['ReverseEngineer', 'Reverse Engineer'], ['NetworkEngineer', 'Network Engineer'],
  ['RedTeam', 'Red Team'], ['BlueTeam', 'Blue Team'], ['PurpleTeam', 'Purple Team'],
  ['BugBountyHunter', 'Bug Bounty Hunter'], ['Instructor', 'Instructor'], ['VerifiedExpert', 'Verified Expert'],
];
for (const [key, title] of expected)
  assert.match(source, new RegExp(`\\('${key}','${title}'`), `professional status catalog must include ${title}`);
assert.match(source, /is_system boolean NOT NULL DEFAULT true/, 'built-in professional statuses must be marked separately from editable custom statuses');
assert.match(source, /WHERE astatradon\.professional_statuses\.is_system/, 'startup seeding must not overwrite custom status definitions');
assert.match(server, /app\.MapGet\("\/account\/admin\/professional-statuses"[\s\S]*PlatformPermission\.ManageProfessionalStatuses/, 'status catalog must use the dedicated backend permission');
assert.match(server, /app\.MapPut\("\/account\/admin\/users\/\{accountId:guid\}\/professional-status"[\s\S]*professional_status_audit/, 'assignments must record professional status history');

console.log(`PASS ${expected.length} requested professional status labels are seeded and remain separate from administrative roles`);
