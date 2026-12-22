(() => {
  let sequence = 0;
  function openDialog({ title, description, label, initialValue = '', maxLength = 500, minLength = 0, type = 'text', confirmLabel = 'Продолжить', confirmation = false }) {
    return new Promise(resolve => {
      const id = ++sequence;
      const dialog = document.createElement('dialog');
      dialog.className = 'controlActionDialog';
      const heading = document.createElement('h2');
      heading.id = `controlActionTitle-${id}`;
      heading.textContent = title;
      dialog.setAttribute('aria-labelledby', heading.id);
      const form = document.createElement('form');
      form.append(heading);
      let field = null;
      if (description) {
        const hint = document.createElement('p');
        hint.id = `controlActionDescription-${id}`;
        hint.className = 'muted';
        hint.textContent = description;
        dialog.setAttribute('aria-describedby', hint.id);
        form.append(hint);
      }
      if (!confirmation) {
        const fieldLabel = document.createElement('label');
        fieldLabel.textContent = label;
        field = type === 'textarea' ? document.createElement('textarea') : document.createElement('input');
        if (type !== 'textarea') field.type = type;
        field.value = initialValue;
        field.required = minLength > 0;
        field.minLength = minLength;
        field.maxLength = maxLength;
        if (type === 'textarea') field.rows = 5;
        fieldLabel.append(field);
        form.append(fieldLabel);
      }
      const actions = document.createElement('div');
      actions.className = 'controlActionDialogActions';
      const cancel = document.createElement('button');
      cancel.type = 'button';
      cancel.className = 'button secondary';
      cancel.textContent = 'Отмена';
      cancel.addEventListener('click', () => dialog.close('cancel'));
      const submit = document.createElement('button');
      submit.type = confirmation ? 'button' : 'submit';
      submit.className = 'button primary';
      submit.textContent = confirmLabel;
      form.addEventListener('submit', event => {
        event.preventDefault();
        if (!confirmation && form.reportValidity()) dialog.close('submit');
      });
      submit.addEventListener('click', () => {
        if (confirmation) dialog.close('confirm');
      });
      actions.append(cancel, submit);
      form.append(actions);
      dialog.append(form);
      dialog.addEventListener('close', () => {
        const value = confirmation ? dialog.returnValue === 'confirm' : dialog.returnValue === 'submit' ? field.value : null;
        resolve(value);
        if (field) field.value = '';
        dialog.remove();
      }, { once: true });
      document.body.append(dialog);
      dialog.showModal();
      if (field) field.focus();
    });
  }
  function openInfo(title, lines) {
    return new Promise(resolve => {
      const id = ++sequence, dialog = document.createElement('dialog');
      dialog.className = 'controlActionDialog';
      const form = document.createElement('form'); form.method = 'dialog';
      const heading = document.createElement('h2'); heading.id = `controlActionInfoTitle-${id}`; heading.textContent = title;
      dialog.setAttribute('aria-labelledby', heading.id); form.append(heading);
      for (const [label, value] of lines) {
        const row = document.createElement('section'), name = document.createElement('strong'), text = document.createElement('p');
        name.textContent = label; text.textContent = value || '—'; row.append(name, text); form.append(row);
      }
      const actions = document.createElement('div'); actions.className = 'controlActionDialogActions';
      const close = document.createElement('button'); close.type = 'submit'; close.className = 'button primary'; close.textContent = 'Закрыть';
      actions.append(close); form.append(actions); dialog.append(form);
      dialog.addEventListener('close', () => { resolve(); dialog.remove(); }, { once: true });
      document.body.append(dialog); dialog.showModal(); close.focus();
    });
  }
  function openReauthentication(title = 'Подтвердите личность') {
    return new Promise(resolve => {
      const dialog = document.createElement('dialog');
      dialog.className = 'controlActionDialog';
      const form = document.createElement('form');
      const heading = document.createElement('h2');
      heading.textContent = title;
      const hint = document.createElement('p');
      hint.className = 'muted';
      hint.textContent = 'Введите пароль аккаунта. Если включена двухфакторная защита, укажите код приложения или резервный код.';
      const passwordLabel = document.createElement('label');
      passwordLabel.textContent = 'Пароль аккаунта';
      const password = document.createElement('input');
      password.type = 'password'; password.required = true; password.maxLength = 256; password.autocomplete = 'current-password';
      passwordLabel.append(password);
      const codeLabel = document.createElement('label');
      codeLabel.textContent = 'Код двухфакторной аутентификации (если включена)';
      const code = document.createElement('input');
      code.type = 'password'; code.maxLength = 64; code.autocomplete = 'one-time-code';
      codeLabel.append(code);
      const actions = document.createElement('div'); actions.className = 'controlActionDialogActions';
      const cancel = document.createElement('button'); cancel.type = 'button'; cancel.className = 'button secondary'; cancel.textContent = 'Отмена'; cancel.onclick = () => dialog.close('cancel');
      const submit = document.createElement('button'); submit.type = 'submit'; submit.className = 'button primary'; submit.textContent = 'Подтвердить';
      actions.append(cancel, submit); form.append(heading, hint, passwordLabel, codeLabel, actions); dialog.append(form);
      form.addEventListener('submit', event => { event.preventDefault(); if (form.reportValidity()) dialog.close('submit'); });
      dialog.addEventListener('close', () => { resolve(dialog.returnValue === 'submit' ? { password: password.value, totpCode: code.value.trim() || null } : null); password.value = ''; code.value = ''; dialog.remove(); }, { once: true });
      document.body.append(dialog); dialog.showModal(); password.focus();
    });
  }
  window.astatControlDialogs = {
    text: options => openDialog(options),
    password: options => openDialog({ ...options, type: 'password' }),
    confirm: (title, description, confirmLabel) => openDialog({ title, description, confirmation: true, confirmLabel }),
    info: (title, lines) => openInfo(title, lines),
    reauthentication: title => openReauthentication(title),
  };
})();
