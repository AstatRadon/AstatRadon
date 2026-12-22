const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const publicTextFiles = ['CHANGELOG.md', 'README.md'];
const textExtensions = new Set(['.html', '.js', '.css', '.json', '.md', '.cs', '.xaml', '.resw', '.xml']);

function collectTextFiles(relativeDirectory) {
  const absoluteDirectory = path.join(root, relativeDirectory);
  if (!fs.existsSync(absoluteDirectory)) return;
  for (const entry of fs.readdirSync(absoluteDirectory, { withFileTypes: true })) {
    const relativePath = path.join(relativeDirectory, entry.name);
    if (entry.isDirectory()) collectTextFiles(relativePath);
    else if (entry.isFile() && textExtensions.has(path.extname(entry.name).toLowerCase())) publicTextFiles.push(relativePath);
  }
}

collectTextFiles('sites/astatradon/src');
collectTextFiles('sites/astatradon/dist');
collectTextFiles('website');
collectTextFiles('src/AstatRadon.Desktop');
collectTextFiles('src/AstatRadon.Startup');

const publicChangelog = fs.readFileSync(path.join(root, 'CHANGELOG.md'), 'utf8');
assert.ok(publicChangelog.startsWith('# AstatRadon 0.5.0 — Platform Overhaul'), 'public release notes must use the product release title');
assert.doesNotMatch(publicChangelog, /candidate|кандидат|artifacts[\\/]|secretsIncluded|rollback|production|\br\d+-/i, 'public release notes must not contain temporary build or deployment metadata');

const blackOpsPages = [
  fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops/index.html'), 'utf8'),
  fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops/en/index.html'), 'utf8')
];
assert.ok(blackOpsPages[0].includes('Owner-only управление членством') && blackOpsPages[0].includes('назначение специалистов с MFA ответственным') &&
  blackOpsPages[0].includes('состав команды') && blackOpsPages[1].includes('Owner-only membership management') &&
  blackOpsPages[1].includes('A lead member can assign another active BLACK OPS specialist with MFA') && blackOpsPages[1].includes('view their operation roster'),
  'public BLACK OPS pages must describe owner membership and the limited lead-controlled operation workflow accurately');

const developmentDisclosure = /AI-generated|ChatGPT|OpenAI|Codex|Claude|Aider|recovery build|recovered version|recovered code|decompil|source reconstruction|reconstruction of (?:the )?(?:WinUI|Desktop) source|ожидают восстановления исходников|восстановления исходников WinUI|PDB\s*(?:и|and)\s*XBF|восстановленных сервисов|восстановленного[^\n]*кода/i;

for (const relativePath of publicTextFiles) {
  const contents = fs.readFileSync(path.join(root, relativePath), 'utf8');
  assert.doesNotMatch(contents, developmentDisclosure, `${relativePath} must not expose internal development or recovery history`);
}

console.log(`PASS ${publicTextFiles.length} available public text sources across Website source, deployment snapshot, release materials, and Desktop exclude internal development and recovery disclosures`);
