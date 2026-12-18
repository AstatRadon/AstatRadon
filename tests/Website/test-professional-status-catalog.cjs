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
assert.match(server, /MapPost\("\/account\/admin\/professional-statuses"[\s\S]*ManageProfessionalStatuses[\s\S]*WriteProfessionalStatusCatalogAudit/, 'custom status creation must be permission-gated and audited');
assert.match(server, /MapPut\("\/account\/admin\/professional-statuses\/\{statusKey\}"[\s\S]*NOT is_system[\s\S]*WriteProfessionalStatusCatalogAudit/, 'built-in statuses must be immutable and custom edits audited');
assert.match(server, /MapDelete\("\/account\/admin\/professional-statuses\/\{statusKey\}"[\s\S]*NOT is_system[\s\S]*professional_status_is_assigned/, 'status deletion must protect built-ins and assigned statuses');
assert.match(server, /professional_status_catalog_audit/, 'custom status catalog changes must be retained in their own audit history');
assert.match(server, /MapGet\("\/account\/admin\/professional-statuses\/\{statusKey\}\/history"[\s\S]*ManageProfessionalStatuses[\s\S]*CacheControl = "no-store"/, 'catalog history must be permission-gated and non-cacheable');
assert.match(server, /IsValidCustomProfessionalStatusKey[\s\S]*\^custom_\[A-Za-z0-9_\]\{1,32\}\$/, 'custom status keys must use the reserved custom_ namespace');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/control/index.html'), 'utf8');
const website = fs.readFileSync(path.join(root, 'sites/astatradon/src/control/control.js'), 'utf8');
assert.match(html, /id="status-editor"[\s\S]*id="status-catalog"/, 'Website should expose catalog create/edit controls and listing');
assert.match(website, /loadProfessionalStatusCatalog[\s\S]*professional-statuses\/\$\{encodeURIComponent\(item\.key\)\}\/history/, 'Website should load custom status catalog and history');
const accountClient = fs.readFileSync(path.join(root, 'src/AstatRadon.Infrastructure/Networking/AccountClient.cs'), 'utf8');
for (const method of ['CreateProfessionalStatusAsync','UpdateProfessionalStatusAsync','DeleteProfessionalStatusAsync','GetProfessionalStatusCatalogHistoryAsync'])
  assert.ok(accountClient.includes(method), `Desktop API client should support ${method}`);

console.log(`PASS ${expected.length} requested professional status labels remain separate from roles; custom catalog CRUD is audited and protects built-ins`);
