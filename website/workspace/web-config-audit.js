(() => {
  'use strict';

  const TOKEN = /^[!#$%&'*+.^_`|~0-9A-Za-z-]+$/;
  const CONTROL = /[\u0000-\u0008\u000B\u000C\u000E-\u001F\u007F]/;

  function parseHeaders(input) {
    if (typeof input !== 'string' || input.length > 65536) throw new Error('Ввод ограничен 64 КиБ.');
    const raw = input.trim();
    if (!raw) throw new Error('Вставьте HTTP-заголовки или JSON-объект заголовков.');
    const rows = [];
    if (raw.startsWith('{')) {
      let parsed;
      try { parsed = JSON.parse(raw); } catch { throw new Error('Некорректный JSON.'); }
      if (!parsed || typeof parsed !== 'object' || Array.isArray(parsed)) throw new Error('Ожидается JSON-объект с парами «имя заголовка»: «значение».');
      for (const [name, value] of Object.entries(parsed)) {
        if (Array.isArray(value)) for (const item of value) rows.push([name, item]);
        else rows.push([name, value]);
      }
    } else {
      for (const line of raw.split(/\r?\n/)) {
        const trimmed = line.trim();
        if (!trimmed || /^HTTP\/\d(?:\.\d)?\s+\d{3}\b/i.test(trimmed)) continue;
        const separator = line.indexOf(':');
        if (separator <= 0) throw new Error(`Не удалось разобрать строку заголовка: ${trimmed.slice(0, 100)}`);
        rows.push([line.slice(0, separator).trim(), line.slice(separator + 1).trim()]);
      }
    }
    if (rows.length === 0 || rows.length > 200) throw new Error('Нужно от 1 до 200 заголовков.');
    const headers = new Map();
    for (const [name, value] of rows) {
      if (typeof name !== 'string' || !TOKEN.test(name)) throw new Error('Имя HTTP-заголовка содержит недопустимые символы.');
      if (typeof value !== 'string' || value.length > 8192 || CONTROL.test(value)) throw new Error(`Недопустимое или слишком длинное значение заголовка ${name}.`);
      const key = name.toLowerCase();
      const values = headers.get(key) || [];
      values.push(value.trim());
      headers.set(key, values);
    }
    return headers;
  }

  function inspectCookies(cookies) {
    const findings = [];
    for (const cookie of cookies) {
      const [pair, ...attributes] = cookie.split(';').map(part => part.trim());
      const separator = pair.indexOf('=');
      const cookieName = (separator > 0 ? pair.slice(0, separator) : 'cookie').slice(0, 80);
      if (separator <= 0 || !TOKEN.test(cookieName)) {
        findings.push({ code: 'cookie', severity: 'warning', title: 'Проверьте формат cookie', detail: 'Ожидается cookie-pair с допустимым именем и знаком равенства.' });
        continue;
      }
      const lowered = attributes.map(value => value.toLowerCase());
      const missing = [];
      if (!lowered.includes('secure')) missing.push('Secure');
      if (!lowered.includes('httponly')) missing.push('HttpOnly');
      const sameSite = lowered.find(value => value.startsWith('samesite='));
      if (!sameSite) missing.push('SameSite');
      else if (!['samesite=lax', 'samesite=strict', 'samesite=none'].includes(sameSite)) missing.push('корректный SameSite');
      if (sameSite === 'samesite=none' && !lowered.includes('secure')) missing.push('Secure для SameSite=None');
      if (missing.length) findings.push({ code: 'cookie', severity: 'warning', title: `Проверьте cookie ${cookieName}`, detail: `Проверьте атрибуты: ${[...new Set(missing)].join(', ')}.` });
      else findings.push({ code: 'cookie', severity: 'ok', title: `Атрибуты cookie ${cookieName} заданы`, detail: 'Найдены Secure, HttpOnly и допустимый SameSite. Это не оценивает назначение cookie или её поведение.' });
    }
    return findings;
  }

  function analyzeCookies(input) {
    if (typeof input !== 'string' || input.length > 65536) throw new Error('Ввод ограничен 64 КиБ.');
    const lines = input.split(/\r?\n/).map(line => line.trim()).filter(Boolean);
    if (!lines.length) throw new Error('Вставьте по одному значению Set-Cookie на строку.');
    if (lines.length > 200) throw new Error('Нужно не более 200 cookie.');
    const headers = parseHeaders(lines.map(line => /^set-cookie\s*:/i.test(line) ? line : `Set-Cookie: ${line}`).join('\n'));
    return inspectCookies(headers.get('set-cookie') || []);
  }

  function analyze(input) {
    const headers = parseHeaders(input);
    const findings = [];
    const add = (code, severity, title, detail) => findings.push({ code, severity, title, detail });
    const one = (name) => headers.get(name)?.join(', ') || '';

    const hsts = one('strict-transport-security');
    const maxAge = /(?:^|;)\s*max-age\s*=\s*(\d+)/i.exec(hsts);
    if (!hsts) add('hsts', 'warning', 'Strict-Transport-Security отсутствует', 'В переданном наборе заголовков HSTS не найден. Его применимость зависит от HTTPS и конфигурации домена.');
    else if (!maxAge || Number(maxAge[1]) < 31536000) add('hsts', 'warning', 'Проверьте срок HSTS', 'Для длительной защиты обычно используют max-age не менее 31536000 секунд; оцените политику поддомена отдельно.');
    else add('hsts', 'ok', 'HSTS присутствует', 'В переданном значении max-age не меньше одного года. Фактическое поведение браузера не проверялось.');

    const csp = one('content-security-policy');
    if (!csp) add('csp', 'warning', 'Content-Security-Policy отсутствует', 'Рассмотрите CSP с ограничениями источников, object-src и base-uri.');
    else {
      const weak = [];
      if (/'unsafe-inline'|'unsafe-eval'/i.test(csp)) weak.push('unsafe-inline/unsafe-eval');
      if (/(?:^|\s)\*(?:\s|;|$)/.test(csp)) weak.push('wildcard source');
      if (!/(?:^|;)\s*object-src\s+[^;]*'none'/i.test(csp)) weak.push("object-src 'none' не найден");
      if (!/(?:^|;)\s*base-uri\s+/i.test(csp)) weak.push('base-uri не найден');
      add('csp', weak.length ? 'warning' : 'ok', 'Content-Security-Policy найден', weak.length ? `Проверьте директивы: ${weak.join(', ')}.` : 'Вставленная политика не содержит проверяемых здесь слабых шаблонов; это не полный аудит CSP.');
    }

    const nosniff = one('x-content-type-options');
    if (!nosniff) add('nosniff', 'warning', 'X-Content-Type-Options отсутствует', 'Рекомендуемое значение: nosniff.');
    else if (!/^nosniff$/i.test(nosniff)) add('nosniff', 'warning', 'Проверьте X-Content-Type-Options', 'Ожидаемое значение — nosniff.');
    else add('nosniff', 'ok', 'X-Content-Type-Options: nosniff', 'Значение соответствует ожидаемому.');

    const xfo = one('x-frame-options');
    const ancestors = /(?:^|;)\s*frame-ancestors\s+/i.test(csp);
    if (!ancestors && !/^(?:DENY|SAMEORIGIN)$/i.test(xfo)) add('framing', 'warning', 'Не найдена защита от встраивания', 'Укажите CSP frame-ancestors либо X-Frame-Options DENY/SAMEORIGIN.');
    else add('framing', 'ok', 'Защита от встраивания найдена', 'Присутствует frame-ancestors или ограничивающий X-Frame-Options.');

    const referrer = one('referrer-policy').toLowerCase();
    const referrerValues = new Set(['no-referrer', 'no-referrer-when-downgrade', 'origin', 'origin-when-cross-origin', 'same-origin', 'strict-origin', 'strict-origin-when-cross-origin', 'unsafe-url']);
    if (!referrer) add('referrer', 'warning', 'Referrer-Policy отсутствует', 'Рассмотрите strict-origin-when-cross-origin или более строгую политику.');
    else {
      const policies = referrer.split(',').map(value => value.trim()).filter(value => referrerValues.has(value));
      if (!policies.length) add('referrer', 'warning', 'Проверьте Referrer-Policy', 'Вставленное значение не распознано как стандартная политика.');
      else if (policies.includes('unsafe-url')) add('referrer', 'warning', 'Referrer-Policy допускает передачу полного URL', 'unsafe-url может раскрывать путь и query-параметры внешним сайтам.');
      else if (policies.some(value => ['no-referrer', 'strict-origin', 'strict-origin-when-cross-origin'].includes(value))) add('referrer', 'ok', 'Referrer-Policy задана', `Получено значение: ${policies.join(', ')}.`);
      else add('referrer', 'info', 'Referrer-Policy задана', `Политика ${policies.join(', ')} распознана; проверьте, подходит ли её уровень раскрытия URL.`);
    }

    if (!headers.has('permissions-policy')) add('permissions', 'info', 'Permissions-Policy отсутствует', 'При необходимости ограничьте ненужные браузерные возможности.');
    else add('permissions', 'ok', 'Permissions-Policy найдена', 'Проверьте, что разрешённые функции соответствуют требованиям приложения.');

    const allowOrigin = one('access-control-allow-origin').trim();
    const allowCredentials = one('access-control-allow-credentials').trim();
    if (allowOrigin === '*' && /^true$/i.test(allowCredentials)) add('cors', 'warning', 'CORS сочетает wildcard и credentials', 'Access-Control-Allow-Origin: * несовместим с credentialed CORS в браузерах; проверьте фактическую конфигурацию.');
    else if (allowOrigin === '*') add('cors', 'info', 'CORS разрешает любой origin', 'Убедитесь, что публичный доступ к этому ответу ожидаем.');

    findings.push(...inspectCookies(headers.get('set-cookie') || []));

    const duplicates = [...headers.entries()].filter(([, values]) => values.length > 1).map(([name]) => name);
    if (duplicates.length) add('duplicates', 'warning', 'Есть повторяющиеся заголовки', `Проверьте объединение значений: ${duplicates.join(', ')}.`);
    return Object.freeze({ headersCount: [...headers.values()].reduce((sum, values) => sum + values.length, 0), findings, note: 'Проверены только вставленные значения. Запросов к домену не выполнялось; версия TLS, фактический ответ сервера и поведение браузера не проверялись.' });
  }

  globalThis.astatWebConfigAudit = Object.freeze({ analyze, analyzeCookies });
})();
