const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const files = [
  'sites/astatradon/src/style.css',
  'sites/astatradon/src/control/control.css',
  'sites/astatradon/src/workspace/workspace.css',
  'src/AstatRadon.Server/wwwroot/control/control.css',
  'src/AstatRadon.Server/wwwroot/workspace/workspace.css',
];
for (const relative of files) {
  const css = fs.readFileSync(path.join(root, relative), 'utf8');
  assert.match(css, /@media\s*\(prefers-reduced-motion:\s*reduce\)/i, `${relative} should honor prefers-reduced-motion`);
  assert.match(css, /animation-duration\s*:\s*\.01ms/i, `${relative} should minimize animation duration`);
  assert.match(css, /animation-iteration-count\s*:\s*1/i, `${relative} should prevent repeated animation`);
  assert.match(css, /transition-duration\s*:\s*\.01ms/i, `${relative} should minimize transition duration`);
  assert.match(css, /scroll-behavior\s*:\s*auto/i, `${relative} should disable smooth scrolling`);
}
console.log('PASS reduced-motion preferences are respected by public, control, and community interfaces');
