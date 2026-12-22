const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..', '..');
const ru = fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops/index.html'), 'utf8');
const en = fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops/en/index.html'), 'utf8');
const articleFor = (source, number) => {
  const marker = `<small>${number}</small>`;
  const at = source.indexOf(marker);
  const start = source.lastIndexOf('<article class="bo-module">', at);
  const end = source.indexOf('</article>', at);
  return start >= 0 && end > at ? source.slice(start, end + '</article>'.length) : '';
};
for (const [source, label, partial, report] of [[ru, 'Russian', 'Частично', 'локальный Markdown-снимок'], [en, 'English', 'Partial', 'local Markdown snapshot']]) {
  const workflow = articleFor(source, 16);
  const operationReport = articleFor(source, 20);
  if (!workflow.includes(partial) || (label === 'Russian' && !workflow.includes('аналитические последовательности'))) throw new Error(`${label}: Operation Workflow status or limits missing`);
  if (!operationReport.includes(partial) || !operationReport.includes(report)) throw new Error(`${label}: Operation Report implementation status missing`);
}
console.log('PASS bilingual BLACK OPS Operation Workflow and Operation Report status copy');
