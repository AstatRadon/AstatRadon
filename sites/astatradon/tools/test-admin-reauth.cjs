const fs = require('node:fs');
const path = require('node:path');

const source = fs.readFileSync(path.join(__dirname, '../src/control/control.js'), 'utf8');
for (const route of ['/account/admin/reset', '/account/admin/delete']) {
  const call = source.match(new RegExp(`api\\('${route.replaceAll('/', '\\/')}'[\\s\\S]*?\\)\\);`));
  if (!call || !call[0].includes('password')) {
    throw new Error(`${route} must send the fresh administrator password proof`);
  }
}
const reset = source.match(/reset\.addEventListener\('click',[\s\S]*?\}\);/);
const remove = source.match(/remove\.addEventListener\('click',[\s\S]*?\}\);/);
if (!reset?.[0].includes("prompt('Повторно введите пароль администратора')") ||
    !remove?.[0].includes("prompt('Повторно введите пароль администратора')")) {
  throw new Error('Both critical administrator actions must prompt for fresh password proof');
}
console.log('PASS administrative reset and account deletion require fresh password proof in the Control Center');
