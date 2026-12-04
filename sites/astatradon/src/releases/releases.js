const root = document.querySelector('#items');
const channel = document.querySelector('#channel');
let releases = [];

function make(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

function render() {
  root.replaceChildren();
  const rows = releases.filter((item) => channel.value === 'all' || item.channel === channel.value);
  if (!rows.length) {
    root.append(make('p', 'empty', 'Для выбранного канала нет опубликованных выпусков.'));
    return;
  }

  for (const item of rows) {
    const card = make('article', 'release');
    const meta = make('small', '', `${window.astatText?.(item.channel) ?? item.channel} · ${new Date(item.publishedAt).toLocaleString('ru-RU')}`);
    const title = make('h2', '', `AstatRadon ${item.version} · ${item.title}`);
    const notes = make('p', '', item.notes);
    const size = new Intl.NumberFormat('ru-RU', { maximumFractionDigits: 1 }).format(item.sizeBytes / 1048576);
    const platform = make('small', '', `Windows · ${item.minOs} · ${size} МиБ`);
    const hash = make('p', 'hash', `SHA-256  ${item.sha256}`);
    const link = make('a', 'download', 'Скачать');
    const copy = make('button', '', 'Копировать SHA-256');
    const verify = make('button', '', 'Проверить скачанный файл');
    const filePicker = make('input', 'verify-file');
    const result = make('p', 'verify-result');

    link.href = item.downloadUrl;
    link.rel = 'noopener noreferrer';
    copy.type = 'button';
    copy.onclick = async () => {
      try {
        await navigator.clipboard.writeText(item.sha256);
        copy.textContent = 'Скопировано';
      } catch {
        copy.textContent = 'Выделите SHA-256 выше';
      }
    };

    filePicker.type = 'file';
    filePicker.accept = '.zip,.exe,.msix,.msixbundle,.7z';
    filePicker.hidden = true;
    verify.type = 'button';
    verify.onclick = () => filePicker.click();
    filePicker.onchange = async () => {
      const file = filePicker.files?.[0];
      if (!file) return;
      verify.disabled = true;
      result.className = 'verify-result';
      result.textContent = 'Проверка выполняется локально в браузере; файл не отправляется.';
      try {
        if (!/^[a-f\d]{64}$/i.test(item.sha256)) throw Error('В каталоге релиза нет корректной SHA-256.');
        if (!Number.isSafeInteger(item.sizeBytes) || item.sizeBytes < 1) throw Error('В каталоге релиза нет корректного размера файла.');
        if (file.size !== item.sizeBytes) {
          result.classList.add('failed');
          result.textContent = `Размер не совпадает: выбранный файл ${file.size.toLocaleString()} байт, каталог ${item.sizeBytes.toLocaleString()} байт. Хеш не проверен.`;
          return;
        }
        if (file.size > 256 * 1024 * 1024) throw Error('Локальная проверка в браузере поддерживает файлы до 256 МиБ. Используйте приложение Desktop для более крупных пакетов.');
        if (!globalThis.crypto?.subtle) throw Error('Браузер не предоставляет Web Crypto для этой страницы.');

        const digest = await crypto.subtle.digest('SHA-256', await file.arrayBuffer());
        const actual = Array.from(new Uint8Array(digest), (byte) => byte.toString(16).padStart(2, '0')).join('');
        if (actual.toLowerCase() === item.sha256.toLowerCase()) {
          result.classList.add('verified');
          result.textContent = `SHA-256 совпадает для ${file.name}. Это подтверждает целостность относительно каталога, но не заменяет цифровую подпись издателя.`;
        } else {
          result.classList.add('failed');
          result.textContent = `SHA-256 не совпадает для ${file.name}. Не запускайте этот файл.`;
        }
      } catch (error) {
        result.classList.add('failed');
        result.textContent = error.message || 'Не удалось вычислить SHA-256.';
      } finally {
        verify.disabled = false;
        filePicker.value = '';
      }
    };

    result.setAttribute('aria-live', 'polite');
    card.append(meta, title, notes, platform, document.createElement('br'), link, copy, verify, filePicker, hash, result);
    root.append(card);
  }
}

async function load() {
  try {
    const response = await fetch('/releases', { cache: 'no-store' });
    if (!response.ok) throw Error(`HTTP ${response.status}`);
    releases = await response.json();
    render();
  } catch (error) {
    root.textContent = `Не удалось загрузить список выпусков (${error.message}).`;
  }
}

channel.addEventListener('change', render);
load();
