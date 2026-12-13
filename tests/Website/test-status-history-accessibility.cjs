const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const source = fs.readFileSync(
  path.resolve(__dirname, '../../sites/astatradon/src/status/status.js'),
  'utf8'
);
const html = fs.readFileSync(
  path.resolve(__dirname, '../../sites/astatradon/src/status/index.html'),
  'utf8'
);

assert.match(source, /track\.setAttribute\('role',\s*'list'\)/,
  'the health history track should expose a list to assistive technology');
assert.match(source, /track\.setAttribute\('aria-label',\s*`\$\{tr\(component\)\} — проверки за последние 30 дней`\)/,
  'the health history list should identify its component and period');
assert.match(source, /bar\.setAttribute\('role',\s*'listitem'\)/,
  'each daily health sample should be an accessible list item');
assert.match(source, /bar\.setAttribute\('aria-label',\s*sampleLabel\)/,
  'each daily health sample should expose its date, state, and sample count');
assert.match(source, /bar\.title = sampleLabel/,
  'the visual hover tooltip should use the same text as the accessible label');
assert.match(html, /id="health-history-status"[^>]*role="status"[^>]*aria-live="polite"[^>]*aria-atomic="true"/,
  'a concise live status should announce when history loads');
assert.match(html, /id="health-history"[^>]*aria-live="off"/,
  'the detailed daily list should not announce every item as a live update');
const workspaceHtml = fs.readFileSync(
  path.resolve(__dirname, '../../sites/astatradon/src/workspace/index.html'),
  'utf8'
);
const apiWorkspaceHtml = fs.readFileSync(
  path.resolve(__dirname, '../../src/AstatRadon.Server/wwwroot/workspace/index.html'),
  'utf8'
);
const workspaceClient = fs.readFileSync(
  path.resolve(__dirname, '../../sites/astatradon/src/workspace/workspace.js'),
  'utf8'
);
const apiWorkspaceClient = fs.readFileSync(
  path.resolve(__dirname, '../../src/AstatRadon.Server/wwwroot/workspace/workspace.js'),
  'utf8'
);
assert.match(workspaceHtml, /id="profile-msg"[^>]*role="status"[^>]*aria-live="polite"[^>]*aria-atomic="true"/,
  'profile save and error feedback should be announced politely');
assert.match(apiWorkspaceHtml, /id="profile-msg"[^>]*role="status"[^>]*aria-live="polite"[^>]*aria-atomic="true"/,
  'the API-served profile form should expose the same accessible feedback');
assert.equal(apiWorkspaceHtml, workspaceHtml,
  'the API-served Workspace page should match the canonical Website source');
assert.match(workspaceClient, /onsubmit=async e=>\{e\.preventDefault\(\);safe\(\$\('#profile-msg'\),''\);/,
  'a profile retry should clear stale feedback before starting');
assert.equal(apiWorkspaceClient, workspaceClient,
  'the API-served Workspace client should match the canonical Website source');
assert.match(workspaceHtml, /workspace\.js\?v=20261213-community-search-bounds-r1/,
  'the profile feedback client change should use a fresh cache version');
assert.match(source, /historyStatus\.textContent = `История за 30 дней загружена для \$\{grouped\.size\} компонентов\.`/,
  'the live status should announce a concise history summary');
assert.match(html, /status\.js\?v=20261210-health-history-a11y-r2/,
  'the deployed status script should use a new cache version');

console.log('PASS public health history exposes daily states to assistive technology');
