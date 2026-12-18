(function (root) {
  'use strict';

  const LIMITS = Object.freeze({ entities: 500, links: 1500, totalBytes: 1_000_000 });
  const EMPTY = () => ({ entities: [], links: [] });

  function validate(value) {
    if (!value || !Array.isArray(value.entities) || !Array.isArray(value.links)
      || value.entities.length > LIMITS.entities || value.links.length > LIMITS.links) {
      throw new Error('Карта превышает допустимое количество сущностей или связей.');
    }

    const ids = new Set();
    const entities = value.entities.map((entity) => {
      if (!entity || typeof entity.id !== 'string' || !entity.id || ids.has(entity.id)
        || typeof entity.name !== 'string' || !entity.name.trim() || entity.name.length > 120) {
        throw new Error('Проверьте идентификаторы и названия сущностей.');
      }
      ids.add(entity.id);
      return {
        ...entity,
        type: String(entity.type || 'Other').slice(0, 40),
        source: String(entity.source || '').slice(0, 500),
        confidence: Math.max(0, Math.min(100, Number(entity.confidence) || 0)),
        createdAt: String(entity.createdAt || new Date().toISOString()),
      };
    });
    const links = value.links.map((link) => {
      if (!link || !ids.has(link.from) || !ids.has(link.to) || link.from === link.to
        || typeof link.label !== 'string' || !link.label.trim() || link.label.length > 80
        || String(link.note || '').length > 300) {
        throw new Error('Связь некорректна или содержит отсутствующую сущность.');
      }
      return { ...link, note: String(link.note || '') };
    });
    return { entities, links };
  }

  function createStore(storage) {
    let current = EMPTY();
    let issue = '';
    let raw = null;

    function load() {
      try {
        raw = storage.getItem('astat-intelligence-map-v1');
      } catch {
        issue = 'Браузер запретил доступ к локальному хранилищу.';
        current = EMPTY();
        return current;
      }
      if (raw === null) return current;
      try {
        current = validate(JSON.parse(raw));
        if (new TextEncoder().encode(JSON.stringify(current)).length > LIMITS.totalBytes) {
          throw new Error('Локальная карта превышает лимит 1 МБ.');
        }
      } catch (error) {
        issue = error.message || 'Не удалось прочитать локальную карту.';
        current = EMPTY();
      }
      return current;
    }

    function save(candidate, replaceInvalid = false) {
      if (issue && !replaceInvalid) throw new Error('Текущая карта не загружена; экспортируйте или восстановите резервную копию перед изменением.');
      const checked = validate(candidate);
      const serialized = JSON.stringify(checked);
      if (new TextEncoder().encode(serialized).length > LIMITS.totalBytes) {
        throw new Error('Локальная карта достигла лимита 1 МБ. Удалите или экспортируйте записи.');
      }
      try {
        storage.setItem('astat-intelligence-map-v1', serialized);
      } catch {
        throw new Error('Браузер не смог сохранить карту. Предыдущие записи не изменены; освободите место или экспортируйте копию.');
      }
      current = checked;
      raw = serialized;
      issue = '';
      return current;
    }

    return Object.freeze({ load, save, validate, get issue() { return issue; }, get raw() { return raw; }, limits: LIMITS });
  }

  root.astatIntelligenceMapStorage = Object.freeze({ createStore, limits: LIMITS });
})(globalThis);
