const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const sourceCss = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.css'), 'utf8');
const servedCss = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.css'), 'utf8');
const sourceHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const servedHtml = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/index.html'), 'utf8');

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

const sourceFiles = collectWorkspaceFiles(path.join(root, 'sites/astatradon/src/workspace'));
const servedFiles = collectWorkspaceFiles(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace'));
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
assert.match(sourceHtml, /workspace\.css\?v=20261211-nexus-mobile-r1/);
assert.match(servedHtml, /workspace\.css\?v=20261211-nexus-mobile-r1/);

console.log(`PASS all ${sourceFiles.size} Community assets match byte-for-byte; Arsenal and Nexus responsive controls remain covered`);
