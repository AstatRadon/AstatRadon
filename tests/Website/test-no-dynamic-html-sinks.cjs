const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..', 'sites/astatradon/src');
const files = [];
function collect(directory) {
  for (const entry of fs.readdirSync(directory, { withFileTypes: true })) {
    const fullPath = path.join(directory, entry.name);
    if (entry.isDirectory()) collect(fullPath);
    else if (entry.isFile() && entry.name.endsWith('.js')) files.push(fullPath);
  }
}
collect(root);

let literalSinks = 0;
for (const file of files) {
  const source = fs.readFileSync(file, 'utf8');
  const assignments = [...source.matchAll(/\.innerHTML\s*=/g)];
  for (const assignment of assignments) {
    let index = assignment.index + assignment[0].length;
    while (/\s/.test(source[index] ?? '')) index++;
    const quote = source[index];
    if (quote !== "'" && quote !== '"') throw new Error(`Dynamic or non-literal innerHTML assignment found in ${path.relative(root, file)}`);
    index++;
    let closed = false;
    while (index < source.length) {
      if (source[index] === '\\') { index += 2; continue; }
      if (source[index++] === quote) { closed = true; break; }
    }
    while (/\s/.test(source[index] ?? '')) index++;
    if (!closed || ![';', '}', '\n', '\r'].includes(source[index])) throw new Error(`Dynamic or non-literal innerHTML assignment found in ${path.relative(root, file)}`);
  }
  literalSinks += assignments.length;
}

console.log(`PASS ${files.length} canonical JavaScript files contain no dynamic innerHTML sinks (${literalSinks} static literals)`);
