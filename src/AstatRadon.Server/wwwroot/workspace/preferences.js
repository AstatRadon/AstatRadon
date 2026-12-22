(() => {
  const maximumBytes = 16 * 1024;
  const maximumFavorites = 100;
  const maximumNameLength = 120;
  const maximumCategoryLength = 80;
  const recentLimit = 8;

  function create(storageProvider = () => window.localStorage) {
    function read(key, maximumItems) {
      try {
        const storage = storageProvider();
        const raw = storage.getItem(key);
        if (raw === null) return { ok: true, items: [] };
        if (new TextEncoder().encode(raw).length > maximumBytes) return { ok: false, items: [] };
        const items = JSON.parse(raw);
        if (!Array.isArray(items) || items.length > maximumItems || !items.every(validItem))
          return { ok: false, items: [] };
        return { ok: true, items };
      } catch {
        return { ok: false, items: [] };
      }
    }

    function write(key, items) {
      try {
        const serialized = JSON.stringify(items);
        if (new TextEncoder().encode(serialized).length > maximumBytes) return false;
        storageProvider().setItem(key, serialized);
        return true;
      } catch {
        return false;
      }
    }

    function validItem(item) {
      return item && typeof item === 'object' &&
        typeof item.name === 'string' && item.name.length > 0 && item.name.length <= maximumNameLength &&
        typeof item.category === 'string' && item.category.length > 0 && item.category.length <= maximumCategoryLength &&
        !/[\u0000-\u001f\u007f]/.test(item.name + item.category);
    }

    function getFavorites() {
      return read('astat.favorites', maximumFavorites).items;
    }

    function isFavorite(name) {
      return getFavorites().some(item => item.name === name);
    }

    function toggleFavorite(name, category) {
      const current = read('astat.favorites', maximumFavorites);
      if (!current.ok || typeof name !== 'string' || typeof category !== 'string' ||
          !validItem({ name, category })) return { ok: false, favorite: false };
      const exists = current.items.some(item => item.name === name);
      if (exists) {
        const items = current.items.filter(item => item.name !== name);
        return { ok: write('astat.favorites', items), favorite: false };
      }
      if (current.items.length >= maximumFavorites) return { ok: false, favorite: false };
      const items = [{ name, category }, ...current.items];
      return { ok: write('astat.favorites', items), favorite: true };
    }

    function getRecents() {
      return read('astat.recents', recentLimit).items;
    }

    function recordRecent(category, name) {
      const current = read('astat.recents', recentLimit);
      if (!current.ok || !validItem({ name, category })) return false;
      const items = [{ name, category }, ...current.items.filter(item => item.name !== name)].slice(0, recentLimit);
      return write('astat.recents', items);
    }

    return { getFavorites, isFavorite, toggleFavorite, getRecents, recordRecent };
  }

  window.astatWorkspacePreferences = create();
  window.createAstatWorkspacePreferences = create;
})();
