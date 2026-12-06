const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '../..');
const html = fs.readFileSync(path.join(root, 'sites/astatradon/src/tools/index.html'), 'utf8');
const script = fs.readFileSync(path.join(root, 'sites/astatradon/src/tools/tools.js'), 'utf8');

const expected = new Map([
  ['password', 'Генератор паролей · локально'],
  ['hash', 'Калькулятор хешей · локально'],
  ['base64', 'Кодирование и декодирование Base64 · локально'],
  ['json', 'Форматировщик JSON · локально'],
  ['regex', 'Проверка регулярных выражений · локально'],
  ['url', 'Анализатор URL · локально'],
  ['uuid', 'Генератор UUID · локально'],
  ['timestamp', 'Преобразователь временных меток · локально'],
  ['metadata', 'Инспектор метаданных изображения · локально'],
  ['dns', 'Поиск DNS · Cloudflare DNS-over-HTTPS'],
  ['ip', 'Сведения об IP-адресе · RIPEstat'],
  ['asn', 'Сведения об ASN · обзор RIPEstat'],
  ['rdap', 'Поиск сведений о домене · публичный реестр RDAP'],
  ['cert', 'Поиск сертификатов · crt.sh (неофициальный формат)'],
  ['cve', 'Поиск уязвимостей · NIST NVD'],
]);

if (!html.includes('<html lang="ru">')) throw new Error('Arsenal Tools page must declare Russian as its language.');
if (!html.includes('ASTAT ARSENAL · СНАЧАЛА ЛОКАЛЬНО') ||
    !html.includes('>Сообщество</a>') || !html.includes('>План развития</a>')) {
  throw new Error('Arsenal Tools eyebrow and navigation must be localized.');
}

const options = [...html.matchAll(/<option\s+value="([^"]+)">([^<]+)<\/option>/g)];
if (options.length !== expected.size) throw new Error(`Expected ${expected.size} tool options, found ${options.length}.`);
for (const [, value, label] of options) {
  if (expected.get(value) !== label) throw new Error(`Unexpected or missing Russian label for tool key ${value}: ${label}`);
  expected.delete(value);
}
if (expected.size !== 0) throw new Error(`Missing stable tool keys: ${[...expected.keys()].join(', ')}`);
if (!script.includes("new URLSearchParams(location.search).get('tool')") ||
    !script.includes('[...tool.options].some(option=>option.value===requestedTool)')) {
  throw new Error('Localized labels must preserve stable tool keys and deep-link routing.');
}

console.log('PASS Arsenal Tools Russian labels preserve stable tool keys and deep links');
