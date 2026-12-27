const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const root = path.resolve(__dirname, '../src');
const read = name => fs.readFileSync(path.join(root, name), 'utf8');
const project = JSON.parse(read('project.json'));
const sitemap = read('sitemap.xml');
const llms = read('llms.txt') + read('llms-full.txt');
if (project.privacy.status === 'draft') {
  assert.equal(project.privacy.url, null);
  for (const text of [sitemap, llms, JSON.stringify(project)]) {
    assert.doesNotMatch(text, /https:\/\/astatradon\.online\/privacy\/(?:en\/)?/);
  }
}
for (const match of sitemap.matchAll(/<loc>https:\/\/astatradon\.online([^<]*)<\/loc>/g)) {
  const route = match[1];
  assert.ok(fs.existsSync(path.join(root, route, 'index.html')) || fs.existsSync(path.join(root, route)), 'Missing sitemap target: ' + route);
}
console.log('PASS public sitemap targets and draft privacy exclusion');
