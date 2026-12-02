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
    const published = item.publishedAt
      ? new Date(item.publishedAt).toLocaleString('ru-RU')
      : 'Текущая версия · каталог загрузок';
    const meta = make('small', '', `${window.astatText?.(item.channel) ?? item.channel} · ${published}`);
    const releaseTitle = item.title?.startsWith(`AstatRadon ${item.version}`)
      ? item.title
      : `AstatRadon ${item.version} · ${item.title}`;
    const title = make('h2', '', releaseTitle);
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
  const [catalogResult, manifestResult] = await Promise.allSettled([
    fetch('/releases', { cache: 'no-store' }).then((response) => {
      if (!response.ok) throw Error(`HTTP ${response.status}`);
      return response.json();
    }),
    fetch('/download/release.json', { cache: 'no-store' }).then((response) => {
      if (!response.ok) throw Error(`HTTP ${response.status}`);
      return response.json();
    })
  ]);

  releases = catalogResult.status === 'fulfilled' && Array.isArray(catalogResult.value)
    ? catalogResult.value
    : [];

  if (manifestResult.status === 'fulfilled') {
    const manifest = manifestResult.value;
    if (typeof manifest.version === 'string'
      && typeof manifest.channel === 'string'
      && /^[a-f\d]{64}$/i.test(manifest.sha256)
      && Number.isSafeInteger(manifest.size)
      && manifest.size > 0) {
      const current = releases.find((item) => item.version === manifest.version);
      const currentRelease = {
        version: manifest.version,
        channel: manifest.channel,
        title: current?.title ?? 'Desktop',
        notes: current?.notes ?? 'Текущий портативный выпуск Windows x64. Сверьте SHA-256 после загрузки.',
        downloadUrl: '/#download',
        sha256: manifest.sha256,
        sizeBytes: manifest.size,
        minOs: current?.minOs ?? 'Windows x64',
        publishedAt: current?.publishedAt ?? null
      };
      if (current) Object.assign(current, currentRelease);
      else releases.unshift(currentRelease);
    }
  }

  if (!releases.length) {
    root.textContent = 'Каталог выпусков сейчас недоступен.';
    return;
  }
  render();
}

channel.addEventListener('change', render);
load();
