(() => {
  'use strict';

  const previousRunTool = window.runTool;
  const make = (tag, text, className) => { const element = document.createElement(tag); if (text !== undefined) element.textContent = text; if (className) element.className = className; return element; };

  window.runTool = function(category, name) {
    if (name !== 'Web Configuration Audit') return previousRunTool(category, name);
    const dialog = make('dialog', undefined, 'panel');
    dialog.style.cssText = 'position:fixed;inset:7% 5%;max-width:900px;width:90%;max-height:86vh;overflow:auto;color:var(--text);background:var(--panel);border:1px solid var(--line)';
    dialog.setAttribute('aria-labelledby', 'web-config-audit-title');
    dialog.setAttribute('aria-describedby', 'web-config-audit-notice');
    const heading = make('h2', 'Аудит конфигурации сайта'); heading.id = 'web-config-audit-title';
    const notice = make('p', 'Вставьте ответные HTTP-заголовки или JSON-объект. Анализ выполняется локально: браузер не обращается к указанному сайту и не отправляет введённые данные.', 'hint');
    notice.id = 'web-config-audit-notice';
    const label = make('label', 'HTTP-заголовки ответа');
    const input = document.createElement('textarea'); input.rows = 12; input.maxLength = 65536; input.autocomplete = 'off'; input.spellcheck = false;
    input.placeholder = 'HTTP/1.1 200 OK\nStrict-Transport-Security: max-age=31536000; includeSubDomains\nContent-Security-Policy: default-src \'self\'; object-src \'none\'; base-uri \'self\'\nX-Content-Type-Options: nosniff';
    label.append(input);
    const run = make('button', 'Проверить заголовки', 'primary'); run.type = 'button';
    const close = make('button', 'Закрыть', 'secondary'); close.type = 'button';
    const status = make('p', '', 'hint'); status.setAttribute('role', 'status');
    const results = make('div', undefined, 'cards'); results.setAttribute('role', 'region'); results.setAttribute('aria-label', 'Результаты аудита заголовков');
    run.onclick = () => {
      try {
        const report = window.astatWebConfigAudit.analyze(input.value);
        status.textContent = `Обработано заголовков: ${report.headersCount}. Предупреждений: ${report.findings.filter(item => item.severity === 'warning').length}.`;
        results.replaceChildren();
        for (const item of report.findings) {
          const card = make('article', undefined, 'panel'), title = make('strong', `${item.severity === 'ok' ? 'Проверено' : item.severity === 'warning' ? 'Рекомендация' : 'Информация'} · ${item.title}`), detail = make('p', item.detail, 'hint');
          card.append(title, detail); results.append(card);
        }
        results.append(make('p', report.note, 'hint'));
      } catch (error) { results.replaceChildren(); status.textContent = error.message || 'Не удалось разобрать заголовки.'; }
    };
    close.onclick = () => { input.value = ''; dialog.close(); dialog.remove(); };
    dialog.addEventListener('close', () => { input.value = ''; dialog.remove(); });
    dialog.append(heading, notice, label, run, status, results, close); document.body.append(dialog); dialog.showModal(); input.focus();
  };
})();
