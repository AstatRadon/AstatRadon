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
  'sites/astatradon/src/workspace/workspace.js',
  'src/AstatRadon.Server/wwwroot/workspace/workspace.js',
  'sites/astatradon/src/control/control.js',
  'src/AstatRadon.Server/wwwroot/control/control.js',
  'sites/astatradon/src/forum/forum.js',
  'sites/astatradon/src/support/support.js'
];

for (const relativePath of clients) {
  const source = fs.readFileSync(path.join(root, relativePath), 'utf8');
  if (relativePath.endsWith('/workspace/workspace.js')) {
    if (!/window\.astatApiError\((?:r|response)\)/.test(source)) {
      throw new Error(`${relativePath} must use the centralized safe API error localizer.`);
    }
    continue;
  }
  for (const [status, message] of statusMessages) {
    if (!source.includes(status) || !source.includes(message)) {
      throw new Error(`${relativePath} is missing the HTTP ${status} availability message.`);
    }
  }
}

const locale = fs.readFileSync(path.join(root, 'sites/astatradon/src/localization/ru-RU.js'), 'utf8');
if (!locale.includes('window.astatApiError = async') || !locale.includes('Provide a public DNS domain.') ||
    !locale.includes('Lookup JSON body is invalid or exceeds 4 KiB.')) {
  throw new Error('Shared Website locale is missing safe public-intelligence validation messages.');
}

const websiteWorkspace = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'));
const apiWorkspace = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js'));
if (!websiteWorkspace.equals(apiWorkspace)) {
  throw new Error('The API-served Workspace client must match the canonical website client.');
}

console.log(`PASS ${clients.length} website/API-served clients explain input errors and server outages distinctly`);
