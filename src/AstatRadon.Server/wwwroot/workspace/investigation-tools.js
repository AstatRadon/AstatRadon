(() => {
  'use strict';

  const KEY = 'astat.local.investigations.v1';
  const LIMITS = Object.freeze({ entities: 100, links: 500, events: 1000, text: 2000, totalBytes: 1_000_000 });
  const empty = () => ({ version: 1, entities: [], links: [], events: [] });

  function read() {
    const raw = localStorage.getItem(KEY);
    if (!raw) return empty();
    let data;
    try { data = JSON.parse(raw); } catch { throw new Error('Локальные данные расследований повреждены; исходная запись сохранена.'); }
    if (!data || data.version !== 1 || !Array.isArray(data.entities) || !Array.isArray(data.links) || !Array.isArray(data.events)) {
      throw new Error('Неизвестный формат локальных данных; запись не изменена.');
    }
    return data;
  }

  function save(data) {
    const json = JSON.stringify(data);
    if (new TextEncoder().encode(json).length > LIMITS.totalBytes) throw new Error('Локальная рабочая область достигла лимита 1 МБ. Экспортируйте резервную копию и удалите ненужные записи.');
    try { localStorage.setItem(KEY, json); }
    catch { throw new Error('Браузер не смог сохранить рабочую область. Проверьте свободное место и настройки локального хранилища.'); }
    return data;
  }

  function text(value, field, max = LIMITS.text) {
    const cleaned = String(value ?? '').trim();
    if (!cleaned) throw new Error(`Заполните поле «${field}».`);
    if (cleaned.length > max) throw new Error(`Поле «${field}» ограничено ${max} символами.`);
    return cleaned;
  }

  function id() {
    if (!globalThis.crypto?.randomUUID) throw new Error('Генератор безопасных идентификаторов недоступен. Откройте сайт по HTTPS.');
    return globalThis.crypto.randomUUID();
  }

  function list() { return read(); }

  function upsertEntity(entity) {
    const data = read();
    const value = {
      id: entity.id || id(),
      type: text(entity.type, 'Тип', 40),
      label: text(entity.label, 'Значение сущности', 240),
      notes: String(entity.notes ?? '').trim().slice(0, 1000),
      updatedAt: new Date().toISOString(),
    };
    const index = data.entities.findIndex(item => item.id === value.id);
    if (index < 0 && data.entities.length >= LIMITS.entities) throw new Error(`Допускается не больше ${LIMITS.entities} сущностей.`);
    if (index >= 0) data.entities[index] = { ...data.entities[index], ...value };
    else data.entities.push({ ...value, createdAt: value.updatedAt });
    return save(data);
  }

  function removeEntity(entityId) {
    const data = read();
    data.entities = data.entities.filter(item => item.id !== entityId);
    data.links = data.links.filter(item => item.fromId !== entityId && item.toId !== entityId);
    return save(data);
  }

  function addLink(link) {
    const data = read();
    if (data.links.length >= LIMITS.links) throw new Error(`Допускается не больше ${LIMITS.links} связей.`);
    if (link.fromId === link.toId) throw new Error('Связь должна соединять две разные сущности.');
    if (!data.entities.some(item => item.id === link.fromId) || !data.entities.some(item => item.id === link.toId)) throw new Error('Выберите две существующие сущности.');
    if (data.links.some(item => item.fromId === link.fromId && item.toId === link.toId && item.label.toLocaleLowerCase() === String(link.label).trim().toLocaleLowerCase())) {
      throw new Error('Такая связь уже добавлена.');
    }
    data.links.push({ id: id(), fromId: link.fromId, toId: link.toId, label: text(link.label, 'Тип связи', 120), notes: String(link.notes ?? '').trim().slice(0, 500), createdAt: new Date().toISOString() });
    return save(data);
  }

  function removeLink(linkId) { const data = read(); data.links = data.links.filter(item => item.id !== linkId); return save(data); }

  function upsertEvent(event) {
    const data = read();
    const time = new Date(event.occurredAt);
    if (!Number.isFinite(time.getTime())) throw new Error('Укажите корректные дату и время события.');
    const value = { id: event.id || id(), occurredAt: time.toISOString(), title: text(event.title, 'Событие', 240), source: String(event.source ?? '').trim().slice(0, 240), notes: String(event.notes ?? '').trim().slice(0, 1000), updatedAt: new Date().toISOString() };
    const index = data.events.findIndex(item => item.id === value.id);
    if (index < 0 && data.events.length >= LIMITS.events) throw new Error(`Допускается не больше ${LIMITS.events} событий.`);
    if (index >= 0) data.events[index] = { ...data.events[index], ...value };
    else data.events.push({ ...value, createdAt: value.updatedAt });
    return save(data);
  }

  function removeEvent(eventId) { const data = read(); data.events = data.events.filter(item => item.id !== eventId); return save(data); }

  function mergeBackup(input) {
    const backup = typeof input === 'string' ? JSON.parse(input) : input;
    if (!backup || backup.version !== 1 || !Array.isArray(backup.entities) || !Array.isArray(backup.links) || !Array.isArray(backup.events)) throw new Error('Файл резервной копии имеет неподдерживаемый формат.');
    if (backup.entities.length > LIMITS.entities || backup.links.length > LIMITS.links || backup.events.length > LIMITS.events) throw new Error('Резервная копия превышает допустимое количество записей.');
    const validId = value => typeof value === 'string' && /^[0-9a-f-]{36}$/i.test(value);
    const validDate = value => typeof value === 'string' && Number.isFinite(Date.parse(value));
    const backupEntityIds = new Set();
    for (const item of backup.entities) {
      if (!item || !validId(item.id) || backupEntityIds.has(item.id) || typeof item.type !== 'string' || item.type.length > 40 || typeof item.label !== 'string' || !item.label.trim() || item.label.length > 240 || typeof item.notes !== 'string' || item.notes.length > 1000 || !validDate(item.createdAt) || !validDate(item.updatedAt)) throw new Error('В резервной копии обнаружена некорректная сущность. Импорт отменён.');
      backupEntityIds.add(item.id);
    }
    for (const item of backup.links) if (!item || !validId(item.id) || !validId(item.fromId) || !validId(item.toId) || item.fromId === item.toId || !backupEntityIds.has(item.fromId) || !backupEntityIds.has(item.toId) || typeof item.label !== 'string' || !item.label.trim() || item.label.length > 120 || typeof item.notes !== 'string' || item.notes.length > 500 || !validDate(item.createdAt)) throw new Error('В резервной копии обнаружена некорректная связь. Импорт отменён.');
    for (const item of backup.events) if (!item || !validId(item.id) || typeof item.title !== 'string' || !item.title.trim() || item.title.length > 240 || !validDate(item.occurredAt) || typeof item.source !== 'string' || item.source.length > 240 || typeof item.notes !== 'string' || item.notes.length > 1000 || !validDate(item.createdAt) || !validDate(item.updatedAt)) throw new Error('В резервной копии обнаружено некорректное событие. Импорт отменён.');
    const data = read();
    const entityIds = new Set(data.entities.map(item => item.id));
    const linkIds = new Set(data.links.map(item => item.id));
    const eventIds = new Set(data.events.map(item => item.id));
    for (const item of backup.entities) if (item && typeof item.id === 'string' && !entityIds.has(item.id)) { data.entities.push(item); entityIds.add(item.id); }
    for (const item of backup.links) if (item && typeof item.id === 'string' && !linkIds.has(item.id) && entityIds.has(item.fromId) && entityIds.has(item.toId)) { data.links.push(item); linkIds.add(item.id); }
    for (const item of backup.events) if (item && typeof item.id === 'string' && !eventIds.has(item.id)) { data.events.push(item); eventIds.add(item.id); }
    if (data.entities.length > LIMITS.entities || data.links.length > LIMITS.links || data.events.length > LIMITS.events) throw new Error('Импорт превысит допустимое количество локальных записей; данные не изменены.');
    return save(data);
  }

  globalThis.astatInvestigationTools = Object.freeze({ list, upsertEntity, removeEntity, addLink, removeLink, upsertEvent, removeEvent, mergeBackup, limits: LIMITS });
})();
