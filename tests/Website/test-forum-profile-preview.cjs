const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const script = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/forum.js'), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/index.html'), 'utf8');
const styles = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/forum.css'), 'utf8');

for (const [label, pattern] of [
  ['author links retain a full-profile fallback', /a\.href='\/u\/'\+encodeURIComponent\(name\)/],
  ['plain clicks open a profile preview', /a\.onclick=e=>\{if\(e\.button!==0\|\|e\.ctrlKey\|\|e\.metaKey\|\|e\.shiftKey\|\|e\.altKey\)return;e\.preventDefault\(\);showProfileCard\(name\)\}/],
  ['preview fetches the permission-filtered public profile endpoint', /api\('\/profiles\/'\+encodeURIComponent\(name\)\)/],
  ['preview uses a native accessible dialog', /createElement\('dialog'\).*?showModal\(\)/s],
  ['server-provided content is inserted as text', /heading\.textContent=p\.displayName\|\|p\.username/],
  ['preview has a full-profile action', /full\.href='\/u\/'\+encodeURIComponent\(p\.username\)/],
]) {
  if (!pattern.test(script)) throw new Error(`Missing profile preview behavior: ${label}`);
}
if (script.includes('innerHTML')) throw new Error('Forum profile preview must not inject server content as HTML.');
if (!script.includes('item.textContent=`⬡ ${window.astatText?.(badge.title)??badge.title} · ${window.astatText?.(badge.rarity)??badge.rarity}`'))
  throw new Error('Forum profile preview must localize achievement titles and rarity labels.');
if (!html.includes('forum.js?v=20261215-dialogs-r1'))
  throw new Error('Forum preview localization must use a cache-busted script URL.');
if (!html.includes('forum.css?v=20261215-dialogs-r1'))
  throw new Error('Forum dialogs must use a cache-busted stylesheet URL.');
for (const selector of ['.profilePreview::backdrop', '.profilePreviewHead', '.profilePreviewAvatar', '.profilePreviewFull']) {
  if (!styles.includes(selector)) throw new Error(`Missing profile preview styling: ${selector}`);
}
console.log('PASS Forum author links open an accessible, text-safe compact profile preview with a full-profile fallback');
