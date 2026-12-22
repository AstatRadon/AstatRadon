const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');

const source = fs.readFileSync(path.resolve(__dirname, '../../sites/astatradon/src/forum/forum.js'), 'utf8');
const urlValidator = source.match(/^function safeForumHttpsUrl\(value\)\s*\{[\s\S]*?^\}/m)?.[0];
const renderer = source.match(/^function renderSafeText\(parent,raw\)\s*\{.*$/m)?.[0];
assert.ok(urlValidator, 'Forum markdown links must use a dedicated HTTPS validator');
assert.ok(renderer, 'Forum content renderer should remain available');

const document = {
  createTextNode(text) { return { kind: 'text', text }; },
  createElement(tag) {
    return {
      kind: 'element', tag, children: [],
      append(...nodes) { this.children.push(...nodes); },
    };
  },
};
const context = { document, URL };
vm.runInNewContext(`${urlValidator}\n${renderer}\nglobalThis.safeForumHttpsUrl=safeForumHttpsUrl;globalThis.renderSafeText=renderSafeText;`, context);

for (const value of [
  'javascript:alert(1)',
  'https://user:password@evil.example/path',
  'https://example.test/with space',
  `https://${'a'.repeat(2049)}.test/`,
]) {
  assert.equal(context.safeForumHttpsUrl(value), null, `Unsafe forum URL should be rejected: ${value.slice(0, 80)}`);
}
assert.equal(context.safeForumHttpsUrl('https://example.test/topic').hostname, 'example.test');

const root = document.createElement('main');
context.renderSafeText(root, '[Документ](https://example.test/topic) [Подмена](https://user@evil.example/path) [Скрипт](javascript:alert(1))');
const anchors = root.children.flatMap(block => block.children).filter(node => node.tag === 'a');
assert.equal(anchors.length, 1, 'Only credential-free HTTPS markdown links should become clickable');
assert.equal(anchors[0].textContent, 'Документ · example.test', 'The visible link must disclose the canonical destination host');
assert.equal(anchors[0].rel, 'noopener noreferrer');
assert.ok(root.children.flatMap(block => block.children).some(node => node.kind === 'text' && node.text.includes('https://user@evil.example/path')),
  'Rejected links should remain visible as inert text');

console.log('PASS forum Markdown accepts only bounded credential-free HTTPS links and visibly discloses the destination hostname');
