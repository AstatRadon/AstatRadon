const root = document.querySelector('#items');
const channel = document.querySelector('#channel');
const catalogStatus = document.querySelector('#catalog-status');
let releases = [];
let downloadableVersion = null;

function showCatalogStatus(message, state) {
  catalogStatus.className = `catalogStatus ${state}`;
  catalogStatus.textContent = message;
}

function compareCatalogs(apiReleases, manifest) {
  if (!Array.isArray(apiReleases)) throw Error('API вернул неверный формат каталога.');
  if (!manifest || typeof manifest !== 'object' || Array.isArray(manifest)) throw Error('Манифест пакета имеет неверный формат.');
  const published = apiReleases.find((item) => item.version === manifest.version);
  if (!published) {
    return { message: `Расхождение: пакет ${manifest.version ?? 'без версии'} из манифеста отсутствует в официальном API-каталоге. Загрузка отключена до исправления каталога.`, downloadableVersion: null };
  }
  const sameHash = typeof published.sha256 === 'string' && typeof manifest.sha256 === 'string'
    && published.sha256.toLowerCase() === manifest.sha256.toLowerCase();
  const sameSize = Number.isSafeInteger(published.sizeBytes) && Number.isSafeInteger(manifest.size)
    && published.sizeBytes === manifest.size;
  if (!sameHash || !sameSize || published.channel !== manifest.channel) {
    return { message: `Расхождение для ${manifest.version}: канал, размер или SHA-256 в API-каталоге не совпадает с манифестом загружаемого пакета. Загрузка отключена до исправления каталога.`, downloadableVersion: null };
  }
  return { message: `Каталог API и пакет ${manifest.version} согласованы по каналу, размеру и SHA-256.`, downloadableVersion: manifest.version };
}

function make(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

function safeReleaseDownloadUrl(value) {
  if (typeof value !== 'string' || value.length > 2048 || !value || value.trim() !== value || /[\\\u0000-\u0020\u007f]/.test(value)) return null;
  try {
    if (value.startsWith('/download/')) {
      const local = new URL(value, location.origin);
      if (local.origin !== location.origin || !local.pathname.startsWith('/download/')) return null;
      if (/%(?:2f|5c)/i.test(local.pathname)) return null;
      return { href: `${local.pathname}${local.search}${local.hash}`, host: null, external: false };
    }
    if (!/^https:\/\//i.test(value)) return null;
    const external = new URL(value);
    if (external.protocol !== 'https:' || !external.hostname || external.username || external.password) return null;
    return { href: external.href, host: external.host, external: true };
  } catch {
    return null;
  }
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
    const canVerify = item.version === downloadableVersion;
    const destination = canVerify ? safeReleaseDownloadUrl(item.downloadUrl) : null;
    const link = make('a', 'download', destination ? `Скачать пакет${destination.external ? ` · ${destination.host}` : ''}` : 'Загрузка недоступна');
    const copy = make('button', '', 'Копировать SHA-256');
    const verify = make('button', '', 'Проверить скачанный файл');
    const filePicker = make('input', 'verify-file');
    const result = make('p', 'verify-result');

    if (destination) {
      link.href = destination.href;
      if (destination.external) link.target = '_blank';
      link.rel = 'noopener noreferrer';
    } else {
      link.setAttribute('aria-disabled', 'true');
      link.title = canVerify ? 'Ссылка на загрузку отсутствует или небезопасна.' : 'Сверка манифеста и API для этого выпуска не подтверждена.';
      link.tabIndex = -1;
    }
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
    verify.disabled = !canVerify;
    verify.onclick = () => filePicker.click();
    filePicker.disabled = !canVerify;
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
  const [apiResult, manifestResult] = await Promise.allSettled([
    fetch('/releases', { cache: 'no-store' }).then(async (response) => {
      if (!response.ok) throw Error(`HTTP ${response.status}`);
      return response.json();
    }),
    fetch('/download/release.json', { cache: 'no-store' }).then(async (response) => {
      if (!response.ok) throw Error(`HTTP ${response.status}`);
      return response.json();
    }),
  ]);

  if (apiResult.status === 'fulfilled' && manifestResult.status === 'fulfilled') {
    try {
      const comparison = compareCatalogs(apiResult.value, manifestResult.value);
      downloadableVersion = comparison.downloadableVersion;
      showCatalogStatus(comparison.message, 'checked');
    } catch (error) {
      showCatalogStatus(`Не удалось сверить каталоги: ${error.message}`, 'unavailable');
    }
  } else {
    downloadableVersion = null;
    const failed = [apiResult, manifestResult].filter((result) => result.status === 'rejected');
    showCatalogStatus(`Сверка недоступна: ${failed.map((result) => result.reason?.message ?? 'ошибка запроса').join('; ')}.`, 'unavailable');
  }

  if (apiResult.status === 'rejected') {
    root.textContent = `Не удалось загрузить список выпусков (${apiResult.reason?.message ?? 'ошибка запроса'}).`;
    return;
  }
  if (!Array.isArray(apiResult.value)) {
    root.textContent = 'Не удалось загрузить список выпусков (неверный формат API).';
    return;
  }
  releases = apiResult.value;
  render();
}

channel.addEventListener('change', render);
load();
