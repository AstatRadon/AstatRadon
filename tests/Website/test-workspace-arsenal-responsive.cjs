const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const sourceDir = path.join(root, 'sites/astatradon/src/workspace');
const servedDir = path.join(root, 'src/AstatRadon.Server/wwwroot/workspace');
const sourceCss = fs.readFileSync(path.join(sourceDir, 'workspace.css'), 'utf8');
const servedCss = fs.readFileSync(path.join(servedDir, 'workspace.css'), 'utf8');
const sourceHtml = fs.readFileSync(path.join(sourceDir, 'index.html'), 'utf8');
const servedHtml = fs.readFileSync(path.join(servedDir, 'index.html'), 'utf8');

function collectWorkspaceFiles(directory, relativeDirectory = '') {
  const files = new Map();
  for (const entry of fs.readdirSync(directory, { withFileTypes: true })) {
    const relativePath = path.posix.join(relativeDirectory, entry.name);
    const fullPath = path.join(directory, entry.name);
    if (entry.isDirectory()) {
      for (const [childPath, childFullPath] of collectWorkspaceFiles(fullPath, relativePath)) {
        files.set(childPath, childFullPath);
      }
    } else if (entry.isFile()) {
      files.set(relativePath, fullPath);
    }
  }
  return files;
}

const sourceFiles = collectWorkspaceFiles(sourceDir);
const servedFiles = collectWorkspaceFiles(servedDir);
assert.deepEqual([...sourceFiles.keys()].sort(), [...servedFiles.keys()].sort(),
  'Website source and API-served Community directory must contain the same files');
for (const [relativePath, sourcePath] of sourceFiles) {
  assert.deepEqual(fs.readFileSync(sourcePath), fs.readFileSync(servedFiles.get(relativePath)),
    `Website source and API-served Community asset must stay byte-identical: ${relativePath}`);
}

assert.equal(sourceCss, servedCss, 'Community website source and API-served stylesheet must stay in sync');
assert.equal(sourceHtml, servedHtml, 'Community website source and API-served HTML must stay in sync');
assert.match(sourceHtml, /<input id="tool-search" type="search" aria-label="Поиск инструмента"/);
assert.match(servedHtml, /<input id="tool-search" type="search" aria-label="Поиск инструмента"/);
for (const [label, css] of [['Website', sourceCss], ['API-served Website', servedCss]]) {
  assert.match(css, /\.categories\{[^}]*grid-template-columns:repeat\(auto-fit,minmax\(min\(100%,400px\),1fr\)\)/,
    `${label} should retain readable Arsenal cards on wide displays`);
  assert.match(css, /\.tool\{[^}]*flex-wrap:wrap/,
    `${label} should wrap Arsenal actions instead of creating horizontal overflow`);
  assert.match(css, /\.tool>div\{flex:1 1 100%;min-width:0/,
    `${label} should give long tool labels a full-width row`);
  assert.match(css, /\.tool>button\{[^}]*max-width:100%;white-space:normal/,
    `${label} should keep actions within each Arsenal card`);
  assert.match(css, /@media\(max-width:800px\)\{\.shell\{grid-template-columns:minmax\(0,1fr\)\}/,
    `${label} should let the mobile shell shrink below intrinsic content width`);
  assert.match(css, /\.chat-layout\{grid-template-columns:minmax\(0,1fr\)\}/,
    `${label} should clamp the Nexus mobile grid below min-content width`);
  assert.match(css, /\.channels,\.chat-panel\{min-width:0\}/,
    `${label} should let both Nexus panels shrink inside the mobile grid`);
  assert.match(css, /\.channels select,\.channels input\{min-width:0;max-width:100%\}/,
    `${label} should keep channel filters within the mobile panel`);
  assert.match(css, /\.chat-panel textarea\{min-width:0\}/,
    `${label} should let the message editor shrink beside its submit button`);
}
assert.match(sourceHtml, /workspace\.css\?v=20261215-workspace-identity-keyboard-r1/);
assert.match(servedHtml, /workspace\.css\?v=20261215-workspace-identity-keyboard-r1/);
const workspaceScript = fs.readFileSync(path.join(sourceDir, 'workspace.js'), 'utf8');
assert.match(workspaceScript, /const author=document\.createElement\('button'\);author\.type='button';author\.className='identityLink'/,
  'Nexus author profile controls must be keyboard accessible buttons');
assert.match(workspaceScript, /author\.setAttribute\('aria-label',`Открыть профиль ASTAT Identity: \$\{m\.author\}`\)/,
  'Nexus author profile buttons must have a descriptive accessible name');
assert.match(sourceCss, /\.message-head \.identityLink\{[^}]*cursor:pointer/,
  'Nexus author buttons must keep their visually integrated styling');
assert.deepEqual(fs.readFileSync(path.join(sourceDir, 'workspace.js')), fs.readFileSync(path.join(servedDir, 'workspace.js')),
  'Workspace author controls must match the API-served script');

console.log(`PASS all ${sourceFiles.size} Community assets match byte-for-byte; Arsenal and Nexus responsive controls remain covered`);
