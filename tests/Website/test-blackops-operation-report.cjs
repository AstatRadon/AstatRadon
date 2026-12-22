const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..', '..');
const ru = fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops/index.html'), 'utf8');
const en = fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops/en/index.html'), 'utf8');
const articleFor = (source, number) => { const marker = `<small>${String(number).padStart(2, '0')}</small>`; const at = source.indexOf(marker); const start = source.lastIndexOf('<article class="bo-module">', at); const end = source.indexOf('</article>', at); return start >= 0 && end > at ? source.slice(start, end + '</article>'.length).toLowerCase() : ''; };
for (const [source, partial, report, roster, reassignment] of [[ru, 'Частично', 'markdown-снимок', 'состав команды', 'переназначать исполнителя'], [en, 'Partial', 'markdown snapshot', 'team roster', 'assign and reassign']]) { const workflow = articleFor(source, 16); const module = articleFor(source, 20); const operation = articleFor(source, 1); if (!workflow.includes(partial.toLowerCase()) || !module.includes(partial.toLowerCase()) || !module.includes(report) || !module.includes(roster) || !operation.includes(reassignment) || (partial === 'Частично' && !module.includes('матрицу связей'))) throw new Error('Bilingual BLACK OPS module status mismatch'); }
console.log('PASS bilingual Operation Workflow and expanded Operation Report status copy');
