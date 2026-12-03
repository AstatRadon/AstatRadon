const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const source = fs.readFileSync(path.resolve(__dirname, '../../website/workspace/workspace.js'), 'utf8');
const catalogStart = source.indexOf('const catalog={');
const rendererStart = source.indexOf("function renderToolsBase(filter='')", catalogStart);
const rendererEnd = source.indexOf('function toolDialog(', rendererStart);
const paletteStart = source.lastIndexOf('const palette=', catalogStart);
assert.ok(catalogStart >= 0 && rendererStart > catalogStart && rendererEnd > rendererStart,
  'Workspace catalog and renderer should be present in the expected initialization order');

class Element {
  constructor(tag) {
    this.tagName = tag;
    this.children = [];
    this.dataset = {};
    this.attributes = {};
    this.style = { setProperty() {} };
  }
  append(...children) { this.children.push(...children); }
  replaceChildren(...children) { this.children = children; }
  setAttribute(name, value) { this.attributes[name] = value; }
}

const root = new Element('div');
const search = new Element('input');
const document = { createElement: (tag) => new Element(tag) };
const context = vm.createContext({
  document,
  $: (selector) => selector === '#tool-categories' ? root : search,
  readToolList: () => [],
  toolCategoryFilter: 'Все',
  toolViewFilter: 'all',
  renderToolFilters() {},
  renderTools() {},
  runTool() {},
  console,
});

const paletteSource = source.slice(paletteStart, catalogStart);
const catalogSource = source.slice(catalogStart, rendererStart).trim();
const rendererSource = source.slice(rendererStart, rendererEnd);
vm.runInContext(paletteSource + '\n' + catalogSource + '\n' + rendererSource, context, { timeout: 1000 });
vm.runInContext("renderToolsBase('')", context, { timeout: 1000 });

const totalTools = vm.runInContext('Object.values(catalog).reduce((n, group) => n + group.tools.length, 0)', context);
assert.ok(root.children.length >= 8, 'Initial Arsenal render should show multiple category cards');
assert.equal(root.children.reduce((n, category) => n + category.children.filter((child) => child.className === 'tool').length, 0), totalTools,
  'Initial Arsenal render should show every catalog tool');
assert.ok(root.children.every((category) => category.dataset.category && category.children.length > 1),
  'Rendered category cards should have category identity, title, description, and tools');

vm.runInContext("toolCategoryFilter='OSINT'; toolViewFilter='all'; renderToolsBase('')", context);
assert.equal(root.children.length, 1, 'Category filter should render only the selected category');
assert.equal(root.children[0].dataset.category, 'OSINT', 'Category filter should preserve the canonical catalog key');
vm.runInContext("toolCategoryFilter='Все'; toolViewFilter='ready'; renderToolsBase('')", context);
const readyTools = root.children.flatMap((category) => category.children.filter((child) => child.className === 'tool'));
assert.ok(readyTools.length > 0 && readyTools.length < totalTools, 'Ready filter should keep available tools and exclude unavailable tools');
assert.ok(readyTools.every((tool) => tool.dataset.status === 'Ready'), 'Ready filter should render only Ready tools');

vm.runInContext("toolViewFilter='all'; renderToolsBase('zz-no-match-zz')", context);
assert.equal(root.children.length, 0, 'A search with no matches should clear stale category cards');

console.log(`PASS Arsenal renderer displays ${totalTools} catalog tools, filters availability, and clears unmatched searches`);
