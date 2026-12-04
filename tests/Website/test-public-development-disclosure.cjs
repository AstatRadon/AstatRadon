const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const publicTextFiles = [
  'CHANGELOG.md',
  'README.md',
  'sites/astatradon/src/index.html',
  'src/AstatRadon.Desktop/MainWindow.cs'
];
const developmentDisclosure = /AI-generated|ChatGPT|OpenAI|Codex|Claude|Aider|recovery build|recovered version|recovered code|decompil|PDB\s*(?:и|and)\s*XBF|восстановленных сервисов|восстановленного[^\n]*кода/i;

for (const relativePath of publicTextFiles) {
  const contents = fs.readFileSync(path.join(root, relativePath), 'utf8');
  assert.doesNotMatch(contents, developmentDisclosure, `${relativePath} must not expose internal development or recovery history`);
}

console.log(`PASS ${publicTextFiles.length} public text sources exclude internal development and recovery disclosures`);
