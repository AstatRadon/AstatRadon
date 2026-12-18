const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const repo = path.resolve(__dirname, '../..');
const site = path.join(repo, 'sites/astatradon/src/control');
const control = fs.readFileSync(path.join(site, 'control.js'), 'utf8');
const dialogs = fs.readFileSync(path.join(site, 'action-dialogs.js'), 'utf8');
const desktop = fs.readFileSync(path.join(repo, 'src/AstatRadon.Desktop/MainWindow.cs'), 'utf8');

assert.match(control, /reauthentication\('Подтвердите изменение официальных настроек'\)/);
assert.match(control, /reauthPassword:credentials\.password/);
assert.match(control, /reauthTotpCode:credentials\.totpCode/);
assert.match(control, /\/delete`,\{method:'POST',body:JSON\.stringify\(\{reauthPassword/);
assert.match(control, /Подтвердите создание пользовательской роли/);
assert.match(control, /Подтвердите изменение пользовательской роли/);
assert.match(control, /Подтвердите удаление пользовательской роли/);
assert.match(control, /Подтвердите назначение роли/);
assert.match(control, /role-definitions\/\$\{encodeURIComponent\(role\.key\)\}\/delete/);
assert.match(control, /async function applyAdminModeration\(body\)/);
assert.match(control, /\['block', 'unblock', 'revoke_sessions'\]\.includes\(body\.action\)/);
assert.match(control, /Подтвердите критическое действие модерации/);
assert.match(control, /applyAdminModeration\(\{userName:user\.userName,action:'revoke_sessions'/);
assert.match(control, /reauthentication\('Подтвердите сброс пароля аккаунта'\)/);
assert.match(control, /reauthentication\('Подтвердите удаление аккаунта'\)/);
assert.match(control, /account\/admin\/reset'.*totpCode:credentials\.totpCode/);
assert.match(control, /account\/admin\/delete'.*totpCode:credentials\.totpCode/);
assert.match(control, /if\(!await applyAdminModeration\(body\)\)return;notify\('Действие применено/);
assert.match(dialogs, /autocomplete = 'one-time-code'/);
assert.match(dialogs, /window\.astatControlDialogs = \{[\s\S]*reauthentication: title => openReauthentication/);
assert.match(desktop, /PromptAdminReauthenticationAsync\("Подтвердите изменение официальных настроек"\)/);
assert.match(desktop, /selected is "block" or "unblock" or "revoke_sessions"/);
assert.match(desktop, /credentials\.Value\.TotpCode/);

console.log('PASS critical platform and news operations collect password and optional MFA proof in Website and Desktop');
