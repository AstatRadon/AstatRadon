(() => {
  'use strict';

  const runTool = window.runTool;

  window.runTool = function(category, name) {
    if (name !== 'Evidence Vault') return runTool(category, name);

    const dialog = document.createElement('dialog');
    dialog.className = 'panel';
    dialog.style.cssText = 'position:fixed;inset:10% 5%;max-width:760px;width:90%;max-height:80vh;overflow:auto;color:var(--text);background:var(--panel);border:1px solid var(--line)';
    const heading = document.createElement('h2');
    heading.textContent = 'Evidence Vault · локальное шифрование';
    const notice = document.createElement('p');
    notice.className = 'hint';
    notice.textContent = 'Файл шифруется в этом браузере через AES-256-GCM. Он не загружается на сервер и не сохраняется сайтом. Парольную фразу нельзя восстановить; храните её отдельно.';
    const mode = document.createElement('select');
    mode.setAttribute('aria-label', 'Режим обработки Evidence Vault');
    for (const [value, label] of [['encrypt', 'Зашифровать в .arve'], ['decrypt', 'Расшифровать .arve']]) {
      const option = document.createElement('option'); option.value = value; option.textContent = label; mode.append(option);
    }
    const fileLabel = document.createElement('label');
    fileLabel.textContent = 'Локальный файл (до 20 МиБ)';
    const file = document.createElement('input');
    file.type = 'file'; file.setAttribute('aria-label', 'Локальный файл для обработки');
    fileLabel.append(file);
    const passwordLabel = document.createElement('label');
    passwordLabel.textContent = 'Парольная фраза';
    const password = document.createElement('input');
    password.type = 'password'; password.autocomplete = 'new-password'; password.maxLength = 1024; password.setAttribute('aria-label', 'Парольная фраза Evidence Vault');
    passwordLabel.append(password);
    const status = document.createElement('p'); status.className = 'hint'; status.setAttribute('role', 'status');
    const run = document.createElement('button'); run.className = 'primary'; run.textContent = 'Зашифровать';
    const close = document.createElement('button'); close.className = 'secondary'; close.textContent = 'Закрыть';
    const actions = document.createElement('div'); actions.className = 'actions'; actions.append(run, close);
    dialog.append(heading, notice, mode, fileLabel, passwordLabel, status, actions);
    document.body.append(dialog);

    let downloadUrl = null;
    let operationInProgress = false;
    dialog.addEventListener('cancel', event => { if (operationInProgress) event.preventDefault(); });
    function clearDownload() { if (downloadUrl) URL.revokeObjectURL(downloadUrl); downloadUrl = null; }
    function updateMode() {
      const decrypting = mode.value === 'decrypt';
      run.textContent = decrypting ? 'Расшифровать' : 'Зашифровать';
      file.accept = decrypting ? '.arve,application/octet-stream' : '';
      password.autocomplete = decrypting ? 'current-password' : 'new-password';
      status.textContent = decrypting ? 'Выберите ранее созданный .arve контейнер и введите ту же парольную фразу.' : 'Для шифрования используйте не менее 12 символов; имя файла также шифруется внутри контейнера.';
      clearDownload();
    }
    mode.addEventListener('change', updateMode);
    updateMode();
    close.addEventListener('click', () => { clearDownload(); password.value = ''; dialog.close(); dialog.remove(); });
    dialog.addEventListener('close', () => { clearDownload(); password.value = ''; dialog.remove(); });
    run.addEventListener('click', async () => {
      operationInProgress = true;
      run.disabled = true; close.disabled = true; mode.disabled = true; file.disabled = true; password.disabled = true; clearDownload();
      try {
        const selected = file.files?.[0];
        if (!selected) throw new Error('Сначала выберите файл.');
        status.textContent = mode.value === 'encrypt' ? 'Шифрование выполняется локально…' : 'Расшифрование и проверка целостности…';
        const passphrase = password.value;
        password.value = '';
        const result = await window.astatEvidenceVault[mode.value](selected, passphrase);
        downloadUrl = URL.createObjectURL(result.blob);
        const link = document.createElement('a'); link.href = downloadUrl; link.download = result.name; link.textContent = `Скачать ${result.name}`; link.className = 'secondary';
        status.replaceChildren(document.createTextNode('Готово. '), link);
      } catch (error) {
        status.textContent = error instanceof Error ? error.message : 'Операция не выполнена.';
      } finally {
        password.value = '';
        run.disabled = false; close.disabled = false; mode.disabled = false; file.disabled = false; password.disabled = false;
        operationInProgress = false;
      }
    });
    dialog.showModal();
  };
})();
