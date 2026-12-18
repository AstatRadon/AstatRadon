(() => {
  let dialogSequence = 0;
  function makeDialog({ title, description, label, initialValue = '', maxLength, minLength = 0, confirmLabel = 'Продолжить', confirm = false }) {
    return new Promise(resolve => {
      const dialogId = ++dialogSequence;
      const dialog = document.createElement('dialog');
      dialog.className = 'communityActionDialog';
      dialog.setAttribute('aria-labelledby', `communityActionTitle-${dialogId}`);
      const form = document.createElement('form');
      form.addEventListener('submit', event => event.preventDefault());
      const heading = document.createElement('h2');
      heading.id = `communityActionTitle-${dialogId}`;
      heading.textContent = title;
      form.append(heading);
      if (description) {
        const hint = document.createElement('p');
        hint.id = `communityActionDescription-${dialogId}`;
        hint.className = 'hint';
        hint.textContent = description;
        dialog.setAttribute('aria-describedby', hint.id);
        form.append(hint);
      }
      let field = null;
      if (!confirm) {
        const fieldLabel = document.createElement('label');
        fieldLabel.textContent = label;
        field = document.createElement('textarea');
        field.value = initialValue;
        field.required = minLength > 0;
        field.minLength = minLength;
        field.maxLength = maxLength;
        field.rows = 5;
        fieldLabel.append(field);
        form.append(fieldLabel);
      }
      const actions = document.createElement('div');
      actions.className = 'communityActionDialogActions';
      const cancel = document.createElement('button');
      cancel.type = 'button';
      cancel.textContent = 'Отмена';
      cancel.addEventListener('click', () => dialog.close('cancel'));
      const submit = document.createElement('button');
      submit.type = confirm ? 'button' : 'submit';
      submit.className = confirm ? 'primary' : '';
      submit.textContent = confirmLabel;
      submit.addEventListener('click', () => {
        if (confirm) dialog.close('confirm');
        else if (form.reportValidity()) dialog.close('submit');
      });
      actions.append(cancel, submit);
      form.append(actions);
      dialog.append(form);
      dialog.addEventListener('close', () => {
        resolve(confirm ? dialog.returnValue === 'confirm' : dialog.returnValue === 'submit' ? field.value : null);
        dialog.remove();
      }, { once: true });
      document.body.append(dialog);
      dialog.showModal();
      if (field) field.focus();
    });
  }

  window.astatCommunityDialogs = {
    text: options => makeDialog(options),
    confirm: (title, description, confirmLabel) => makeDialog({ title, description, confirm: true, confirmLabel }),
  };
})();
