const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
for (const [page, catalog, phrases] of [
  ['index.html', 'BLACK_OPS.md', ['предупреждение', 'постранично', 'реальном времени']],
  ['en/index.html', 'BLACK_OPS.en.md', ['warning', 'by page', 'live event']]
]) {
  const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/black-ops', page), 'utf8');
  const article = html.match(/<article class="bo-module"><header><small>18<\/small>[\s\S]*?<\/article>/)?.[0];
  const row = fs.readFileSync(path.join(root, catalog), 'utf8').split(/\r?\n/).find(line => line.startsWith('| 18 |'));
  if (!article || !row) throw Error('Missing tactical communications description');
  for (const phrase of phrases) {
    if (!article.includes(phrase) || !row.includes(phrase)) throw Error('Missing description: ' + phrase);
  }
}
console.log('PASS bilingual room history and live delivery descriptions');
