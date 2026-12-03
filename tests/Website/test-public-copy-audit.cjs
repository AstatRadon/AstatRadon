const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const exactFiles = ['README.md', 'CHANGELOG.md'];
const sourceDirectories = ['website', 'sites/astatradon/src'];
const sourceRoots = ['src/AstatRadon.Server/wwwroot'];
const skipDirectories = new Set(['.git', 'node_modules', 'dist']);
const forbiddenPatterns = [
  /\b(?:chatgpt|openai|codex|claude|aider)\b/i,
  /\bai[- ]generated\b/i,
  /\b(?:recovery build|recovered version|recovered sources?|decompil(?:e|ation)|project reconstruction|reconstructed project)\b/i,
  /(?:восстановленн\w*\s+исходник\w*|декомпил\w*|реконструкц\w*\s+проекта|восстановлени\w*\s+приложени\w*)/i,
];

function collectFiles(directory) {
  if (!fs.existsSync(directory)) return [];
  return fs.readdirSync(directory, { withFileTypes: true }).flatMap((entry) => {
    if (entry.isDirectory()) {
      return skipDirectories.has(entry.name) ? [] : collectFiles(path.join(directory, entry.name));
    }
    return entry.isFile() ? [path.join(directory, entry.name)] : [];
  });
}

const files = [
  ...exactFiles.map((file) => path.join(root, file)),
  ...sourceDirectories.flatMap((directory) => collectFiles(path.join(root, directory))),
  ...sourceRoots.flatMap((directory) => collectFiles(path.join(root, directory))),
].filter((file) => fs.existsSync(file));

const matches = [];
for (const file of files) {
  const contents = fs.readFileSync(file, 'utf8');
  for (const [index, line] of contents.split(/\r?\n/).entries()) {
    for (const pattern of forbiddenPatterns) {
      if (pattern.test(line)) {
        matches.push(`${path.relative(root, file)}:${index + 1}: ${line.trim()}`);
      }
    }
  }
}

if (matches.length) {
  console.error(`FAIL public copy audit found prohibited development/recovery wording:\n${matches.join('\n')}`);
  process.exit(1);
}

console.log(`PASS public copy audit (${files.length} files scanned)`);
