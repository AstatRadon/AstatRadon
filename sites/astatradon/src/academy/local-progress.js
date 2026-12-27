(() => {
  const key = 'astat-academy-completed-v1';
  const maxBytes = 1_000_000;
  const maxEntries = 1_000;
  const validEntry = value =>
    (typeof value === 'string' && value.length > 0 && value.length <= 256) ||
    (Number.isSafeInteger(value) && value >= 0);

  function create(storage) {
    let writable = true;
    let notice = '';
    let values = [];

    try {
      const raw = storage.getItem(key);
      if (raw !== null) {
        if (typeof raw !== 'string' || raw.length > maxBytes)
          throw new Error('Stored progress exceeds the size limit.');
        const parsed = JSON.parse(raw);
        if (!Array.isArray(parsed) || parsed.length > maxEntries || !parsed.every(validEntry))
          throw new Error('Stored progress has an invalid shape.');
        values = parsed;
      }
    } catch {
      writable = false;
      notice = 'Локальные отметки повреждены или недоступны; исходные данные сохранены без изменений.';
    }

    return {
      get values() { return [...values]; },
      get notice() { return notice; },
      save(nextValues) {
        if (!writable) return false;
        if (!Array.isArray(nextValues) || nextValues.length > maxEntries || !nextValues.every(validEntry)) {
          writable = false;
          notice = 'Локальные отметки имеют неверный формат; исходная запись не перезаписана.';
          return false;
        }
        const serialized = JSON.stringify(nextValues);
        if (serialized.length > maxBytes) {
          writable = false;
          notice = 'Локальные отметки превышают лимит; исходная запись не перезаписана.';
          return false;
        }
        try {
          storage.setItem(key, serialized);
          values = [...nextValues];
          return true;
        } catch {
          writable = false;
          notice = 'Браузер не смог сохранить локальные отметки; серверный прогресс доступен отдельно.';
          return false;
        }
      }
    };
  }

  globalThis.AstatAcademyProgressStore = { create };
})();
