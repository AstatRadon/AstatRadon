const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const statusMessages = [
  ['400', 'Проверьте введённые данные'],
  ['408', 'Сервер не получил ответ вовремя'],
  ['500', 'На сервере произошла ошибка'],
  ['502', 'Шлюз API временно недоступен'],
  ['503', 'API временно недоступен'],
  ['504', 'API не ответил вовремя']
];
const clients = [
  'website/workspace/workspace.js',
  'src/AstatRadon.Server/wwwroot/workspace/workspace.js',
  'website/control/control.js',
  'src/AstatRadon.Server/wwwroot/control/control.js',
  'website/forum/forum.js',
  'website/support/support.js'
];

for (const relativePath of clients) {
  const source = fs.readFileSync(path.join(root, relativePath), 'utf8');
  for (const [status, message] of statusMessages) {
    if (!source.includes(status) || !source.includes(message)) {
      throw new Error(`${relativePath} is missing the HTTP ${status} availability message.`);
    }
  }
}

console.log(`PASS ${clients.length} website/API-served clients explain input errors and server outages distinctly`);
