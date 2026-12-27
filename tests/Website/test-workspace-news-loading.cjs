const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');

const root = path.resolve(__dirname, '../..');
const source = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const servedSource = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js'), 'utf8');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const servedHtml = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/index.html'), 'utf8');
assert.equal(source, servedSource, 'API-served Workspace client must match Website client');
assert.equal(html, servedHtml, 'API-served Workspace page must match Website page');
assert.match(source, /loadNews\(\{markRead:false\}\)/, 'login prefetch must not mark unread news as read');
assert.match(source, /loadNews\(\{markRead:true\}\)/, 'opening Dispatch must request read receipts');
assert.match(source, /function clearSession\(message\)\{newsLoadGeneration\+\+;\$\('#news-list'\)\.replaceChildren\(\)/,
  'logout or revoked sessions must clear cached Dispatch content and invalidate pending responses');
assert.match(html, /workspace\.js\?v=20261215-dispatch-loading-r1/);

const start = source.indexOf('async function loadNews({markRead=true}={})');
const nextHandler = source.indexOf("$('#new-news').onclick", start);
assert.ok(start >= 0 && nextHandler > start, 'Dispatch loader must be defined before the publication control');
const loader = source.slice(start, source.lastIndexOf('\n', nextHandler));

function makeElement() {
  return {
    children: [], textContent: '', className: '', attributes: {},
    classList: {
      hidden: false,
      contains(name) { return name === 'hidden' && this.hidden; },
      add(name) { if (name === 'hidden') this.hidden = true; },
      toggle(name, value) { if (name === 'hidden') this.hidden = Boolean(value); }
    },
    setAttribute(name, value) { this.attributes[name] = value; },
    replaceChildren(...children) { this.children = children; },
    append(...children) { this.children.push(...children); }
  };
}

function makeHarness(api) {
  const elements = {
    '#news-list': makeElement(),
    '#news-count': makeElement(),
    '#new-news': makeElement(),
    '#page-dispatch': makeElement()
  };
  elements['#page-dispatch'].classList.hidden = true;
  const messages = [];
  const context = {
    api,
    currentCapabilities: {},
    newsLoadGeneration: 0,
    window: { astatText: value => value },
    document: { createElement: makeElement },
    $: selector => elements[selector],
    toast: message => messages.push(message),
    openNews() {},
    windowDialogs: {},
    console
  };
  vm.runInNewContext(loader + '\nglobalThis.loadNews = loadNews;', context);
  return { context, elements, messages };
}

function news(id, title) {
  return { id, title, summary: 'summary', body: 'body', category: 'Announcement',
    createdAt: '2026-12-15T12:00:00Z', author: 'AstatRadon', astatId: 1,
    pinned: false, read: false, imageUrl: null, appVersion: null };
}

(async () => {
  const calls = [];
  const prefetch = makeHarness(async (url, options) => {
    calls.push({ url, options });
    return url === '/dispatch' ? [news(1, 'Unread announcement')] : null;
  });
  const pendingPrefetch = prefetch.context.loadNews({ markRead: false });
  const loading = prefetch.elements['#news-list'].children[0];
  assert.equal(loading.textContent, 'Загружаем новости…');
  assert.equal(loading.attributes.role, 'status');
  assert.equal(loading.attributes['aria-live'], 'polite');
  await pendingPrefetch;
  assert.equal(calls.filter(call => call.url.endsWith('/read')).length, 0,
    'background login prefetch must never change read state');
  assert.equal(prefetch.elements['#news-count'].textContent, '1');

  const openedCalls = [];
  const opened = makeHarness(async (url, options) => { openedCalls.push({ url, options }); return url === '/dispatch' ? [news(2, 'Opened announcement')] : null; });
  opened.elements['#page-dispatch'].classList.hidden = false;
  await opened.context.loadNews({ markRead: true });
  assert.ok(openedCalls.some(call => call.url === '/dispatch/2/read' && call.options.method === 'POST'),
    'opening Dispatch with the page visible must request a read receipt');

  let resolveSlow;
  let requestNumber = 0;
  const stale = makeHarness(url => url === '/dispatch'
    ? new Promise(resolve => { requestNumber++; if (requestNumber === 1) resolveSlow = resolve; else resolve([news(4, 'Current announcement')]); })
    : Promise.resolve(null));
  const slowRequest = stale.context.loadNews({ markRead: false });
  const currentRequest = stale.context.loadNews({ markRead: false });
  await currentRequest;
  resolveSlow([news(3, 'Stale announcement')]);
  await slowRequest;
  const renderedTitle = stale.elements['#news-list'].children[0].children[1].textContent;
  assert.equal(renderedTitle, 'Current announcement', 'late responses must not overwrite a newer page render');

  let resolveHidden;
  const leftPage = makeHarness(() => new Promise(resolve => { resolveHidden = resolve; }));
  leftPage.elements['#page-dispatch'].classList.hidden = false;
  const hiddenRequest = leftPage.context.loadNews({ markRead: true });
  leftPage.elements['#page-dispatch'].classList.hidden = true;
  resolveHidden([news(5, 'Not opened')]);
  await hiddenRequest;
  assert.equal(leftPage.messages.length, 0);

  const failed = makeHarness(async () => { throw new Error('network unavailable'); });
  await failed.context.loadNews({ markRead: false });
  const error = failed.elements['#news-list'].children[0];
  assert.equal(error.attributes.role, 'alert');
  assert.equal(error.textContent, 'Новости временно недоступны.');

  console.log('PASS Workspace Dispatch loading, read receipts, stale-response protection, session privacy, and Website/API parity');
})().catch(error => { console.error(error); process.exitCode = 1; });
