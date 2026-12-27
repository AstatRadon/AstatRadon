(function (root) {
  'use strict';

  const MIN_ZOOM = 0.5;
  const MAX_ZOOM = 3;
  const clamp = (value, min, max) => Math.min(max, Math.max(min, value));

  function normalizeBase(base) {
    if (!base || !Number.isFinite(base.x) || !Number.isFinite(base.y)
      || !Number.isFinite(base.width) || !Number.isFinite(base.height)
      || base.width <= 0 || base.height <= 0) {
      throw new TypeError('Graph viewport dimensions must be finite and positive.');
    }
    return { x: base.x, y: base.y, width: base.width, height: base.height };
  }

  function reset(base) {
    return normalizeBase(base);
  }

  function clampAxis(position, extent, basePosition, baseExtent) {
    if (extent >= baseExtent) return basePosition - (extent - baseExtent) / 2;
    return clamp(position, basePosition, basePosition + baseExtent - extent);
  }

  function zoom(view, factor, base, anchorX = 0.5, anchorY = 0.5) {
    const bounds = normalizeBase(base);
    if (!view || !Number.isFinite(view.x) || !Number.isFinite(view.y)
      || !Number.isFinite(view.width) || !Number.isFinite(view.height)
      || view.width <= 0 || view.height <= 0 || !Number.isFinite(factor) || factor <= 0) {
      return reset(bounds);
    }

    const currentZoom = bounds.width / view.width;
    const nextZoom = clamp(currentZoom * factor, MIN_ZOOM, MAX_ZOOM);
    const width = bounds.width / nextZoom;
    const height = bounds.height / nextZoom;
    const xAnchor = clamp(Number.isFinite(anchorX) ? anchorX : 0.5, 0, 1);
    const yAnchor = clamp(Number.isFinite(anchorY) ? anchorY : 0.5, 0, 1);
    const worldX = view.x + view.width * xAnchor;
    const worldY = view.y + view.height * yAnchor;

    return {
      x: clampAxis(worldX - width * xAnchor, width, bounds.x, bounds.width),
      y: clampAxis(worldY - height * yAnchor, height, bounds.y, bounds.height),
      width,
      height,
    };
  }

  function pan(view, deltaX, deltaY, base) {
    const bounds = normalizeBase(base);
    if (!view || !Number.isFinite(view.x) || !Number.isFinite(view.y)
      || !Number.isFinite(view.width) || !Number.isFinite(view.height)
      || view.width <= 0 || view.height <= 0
      || !Number.isFinite(deltaX) || !Number.isFinite(deltaY)) {
      return reset(bounds);
    }
    return {
      x: clampAxis(view.x + deltaX, view.width, bounds.x, bounds.width),
      y: clampAxis(view.y + deltaY, view.height, bounds.y, bounds.height),
      width: view.width,
      height: view.height,
    };
  }

  root.astatGraphViewport = Object.freeze({
    minZoom: MIN_ZOOM,
    maxZoom: MAX_ZOOM,
    reset,
    zoom,
    pan,
    percent(view, base) {
      const bounds = normalizeBase(base);
      return view && Number.isFinite(view.width) && view.width > 0
        ? Math.round(bounds.width / view.width * 100)
        : 100;
    },
  });
})(window);
