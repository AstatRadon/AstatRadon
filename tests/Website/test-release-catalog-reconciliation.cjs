const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const website = path.resolve(__dirname, '../../website');
const source = fs.readFileSync(path.join(website, 'releases/releases.js'), 'utf8')
  .replace(/\nload\(\);\s*$/, '\n');
const currentManifest = JSON.parse(fs.readFileSync(path.join(website, 'download/release.json'), 'utf8'));

class Element {
  constructor(tagName) {
    this.tagName = tagName.toUpperCase();
    this.children = [];
    this.className = '';
    this.attributes = {};
    this.textContent = '';
  }
  append(...children) { this.children.push(...children); }
  replaceChildren(...children) { this.children = children; }
  setAttribute(name, value) { this.attributes[name] = value; }
}

async function loadPage(apiReleases, manifest = currentManifest) {
  const root = new Element('div');
  const channel = new Element('select');
  channel.value = 'all';
  channel.addEventListener = () => {};
  const document = {
    querySelector(selector) { return selector === '#items' ? root : channel; },
    createElement(tagName) { return new Element(tagName); }
  };
  const fetch = async (url) => {
    if (url === '/releases') {
      if (apiReleases instanceof Error) throw apiReleases;
      return { ok: true, json: async () => structuredClone(apiReleases) };
    }
    if (url === '/download/release.json') {
      if (manifest instanceof Error) throw manifest;
      return { ok: true, json: async () => structuredClone(manifest) };
    }
    throw Error(`Unexpected request: ${url}`);
  };
  const context = { document, fetch, window: { astatText: (value) => value === 'Beta' ? 'Бета' : value } };
  vm.runInNewContext(source, context, { filename: 'releases.js' });
  await context.load();
  return root;
}

function cards(root) { return root.children.filter((node) => node.tagName === 'ARTICLE'); }
function cardHeading(card) { return card.children.find((node) => node.tagName === 'H2')?.textContent; }
function cardHash(card) { return card.children.find((node) => node.className === 'hash')?.textContent; }
function cardMeta(card) { return card.children.find((node) => node.tagName === 'SMALL')?.textContent; }

(async () => {
  const staleApi = [{
    version: '0.4.83', channel: 'Beta', title: 'Old release', notes: 'old',
    downloadUrl: '/#download', sha256: 'a'.repeat(64), sizeBytes: 67714718,
    minOs: 'Windows x64', publishedAt: '2026-11-30T10:06:14Z'
  }];
  const root = await loadPage(staleApi);
  assert.equal(cards(root).length, 2, 'the current static package should appear if the API catalog is stale');
  assert.equal(cardHeading(cards(root)[0]), `AstatRadon ${currentManifest.version} · Desktop`, 'the current package should be first without repeating its version');
  assert.match(cardHash(cards(root)[0]), new RegExp(currentManifest.sha256, 'i'), 'current SHA-256 should come from the download manifest');
  assert.match(cardMeta(cards(root)[0]), /каталог загрузок/, 'a static-only release should have a clear publication label');
  assert.match(cardHeading(cards(root)[1]), /0\.4\.83/, 'older API releases should remain visible');

  const matchingApi = [{ ...staleApi[0], version: currentManifest.version, title: 'Current release', sha256: 'b'.repeat(64), sizeBytes: 1 }];
  const reconciled = await loadPage(matchingApi);
  assert.equal(cards(reconciled).length, 1, 'a version present in both sources should not be duplicated');
  assert.match(cardHash(cards(reconciled)[0]), new RegExp(currentManifest.sha256, 'i'), 'the static downloadable package hash should override stale API metadata');
  assert.match(cards(reconciled)[0].children.filter((node) => node.tagName === 'SMALL')[1].textContent, /МиБ/);

  const fallback = await loadPage(new Error('API unavailable'));
  assert.equal(cards(fallback).length, 1, 'the current package should remain visible when the release API is unavailable');
  assert.match(cardHeading(cards(fallback)[0]), /0\.5\.0/);

  console.log('PASS release page reconciles API entries with the current downloadable package');
})().catch((error) => {
  console.error(error);
  process.exitCode = 1;
});
