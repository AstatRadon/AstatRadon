const root = document.querySelector('#catalog');
const status = document.querySelector('#catalogStatus');
const colors = Object.freeze({ Common: '#94A3B8', Uncommon: '#22C55E', Rare: '#38BDF8', Epic: '#D3294B', Legendary: '#FBBF24', Mythic: '#A78BFA', Unique: '#FF5722' });
const rarityLabels = Object.freeze({ Common: 'Обычное', Uncommon: 'Необычное', Rare: 'Редкое', Epic: 'Эпическое', Legendary: 'Легендарное', Mythic: 'Мифическое', Unique: 'Уникальное' });
const marks = Object.freeze({
  first_trace: [
    ['circle', { cx: '40', cy: '40', r: '13' }],
    ['circle', { cx: '40', cy: '40', r: '4', fill: 'currentColor' }],
    ['path', { d: 'M40 20v8M40 52v8M20 40h8M52 40h8' }]
  ],
  network_hunter: [
    ['path', { d: 'M27 29 40 40 55 26M40 40 29 55 55 53' }],
    ['circle', { cx: '27', cy: '29', r: '4', fill: '#191920' }],
    ['circle', { cx: '55', cy: '26', r: '4', fill: '#191920' }],
    ['circle', { cx: '40', cy: '40', r: '4', fill: '#191920' }],
    ['circle', { cx: '29', cy: '55', r: '4', fill: '#191920' }],
    ['circle', { cx: '55', cy: '53', r: '4', fill: '#191920' }]
  ],
  code_master: [
    ['path', { d: 'm34 29-12 11 12 11M46 29l12 11-12 11M44 25 36 55' }]
  ],
  cyber_defender: [
    ['path', { d: 'M40 20 56 26v12c0 11-7 18-16 23-9-5-16-12-16-23V26z' }],
    ['path', { d: 'm32 40 6 6 12-13' }]
  ],
  digital_ghost: [
    ['path', { d: 'M25 51V39c0-9 6-16 15-16s15 7 15 16v14l-6-4-5 5-5-5-5 5-5-5z' }],
    ['circle', { cx: '34', cy: '38', r: '2', fill: 'currentColor' }],
    ['circle', { cx: '46', cy: '38', r: '2', fill: 'currentColor' }]
  ],
  early_access: [
    ['polygon', { points: '40,22 45,34 58,35 48,43 51,56 40,49 29,56 32,43 22,35 35,34' }],
    ['circle', { cx: '40', cy: '40', r: '3', fill: 'currentColor' }]
  ],
  bug_hunter: [
    ['path', { d: 'M40 31v25M31 35l-7-6M49 35l7-6M30 42H22M50 42h8M31 50l-7 6M49 50l7 6M34 30l-4-7M46 30l4-7' }],
    ['circle', { cx: '40', cy: '28', r: '4' }],
    ['path', { d: 'M32 38c0-5 4-7 8-7s8 2 8 7v10c0 5-4 8-8 8s-8-3-8-8z' }]
  ],
  investigator: [
    ['circle', { cx: '36', cy: '36', r: '12' }],
    ['path', { d: 'm45 45 12 12M31 36h10M36 31v10' }]
  ],
  astat_veteran: [
    ['path', { d: 'M25 31 34 39 40 27 46 39 55 31 52 49H28zM31 54h18' }],
    ['circle', { cx: '25', cy: '29', r: '3', fill: 'currentColor' }],
    ['circle', { cx: '40', cy: '24', r: '3', fill: 'currentColor' }],
    ['circle', { cx: '55', cy: '29', r: '3', fill: 'currentColor' }]
  ],
  founder: [
    ['path', { d: 'M24 51h32l-4-20-9 9-3-17-8 17-9-9zM30 57h20' }],
    ['path', { d: 'M40 29v-6M27 35l-4-4M53 35l4-4' }]
  ]
});
const svgNs = 'http://www.w3.org/2000/svg';

function svgElement(name, attributes) {
  const node = document.createElementNS(svgNs, name);
  for (const [key, value] of Object.entries(attributes)) node.setAttribute(key, value);
  return node;
}

function generatedMark(code) {
  let seed = 7;
  for (const char of String(code || 'achievement')) seed = (Math.imul(seed, 31) + char.charCodeAt(0)) >>> 0;
  const marksForCode = [];
  for (let i = 0; i < 3; i++) {
    const angle = (((seed >>> (i * 5)) % 360) * Math.PI) / 180;
    const x = 40 + Math.cos(angle) * 21;
    const y = 40 + Math.sin(angle) * 21;
    marksForCode.push(['path', { d: `M40 40 L${x.toFixed(1)} ${y.toFixed(1)}` }]);
    marksForCode.push(['circle', { cx: x.toFixed(1), cy: y.toFixed(1), r: String(2 + ((seed >>> (i * 3)) % 3)), fill: '#191920' }]);
  }
  return marksForCode;
}

function badge(item) {
  const tile = document.createElement('article');
  tile.className = `achievementBadge ${String(item.rarity || '').toLowerCase()}${item.earned ? ' earned' : ''}`;
  const titleText = window.astatText?.(item.title) ?? item.title;
  const rarityText = window.astatText?.(item.rarity) ?? (rarityLabels[item.rarity] || item.rarity);
  const svg = svgElement('svg', { viewBox: '0 0 80 80', role: 'img', 'aria-label': `${titleText} · ${rarityText}` });
  const color = colors[item.rarity] || '#FF4D0D';
  svg.append(svgElement('polygon', { points: '40,4 69,21 69,59 40,76 11,59 11,21', fill: '#191920', stroke: color, 'stroke-width': '2' }));

  const icon = document.createElementNS(svgNs, 'g');
  icon.setAttribute('fill', 'none');
  icon.setAttribute('stroke', color);
  icon.setAttribute('stroke-width', '2.2');
  icon.setAttribute('stroke-linecap', 'round');
  icon.setAttribute('stroke-linejoin', 'round');
  icon.setAttribute('style', `color:${color}`);
  for (const [name, attributes] of marks[item.icon] || generatedMark(item.icon || item.code)) icon.append(svgElement(name, attributes));
  svg.append(icon);

  const title = document.createElement('strong');
  const rarity = document.createElement('span');
  const description = document.createElement('p');
  title.textContent = titleText;
  rarity.className = 'rarity';
  rarity.textContent = rarityText;
  description.textContent = item.earned && item.earnedAt
    ? `${item.description} Получено: ${new Date(item.earnedAt).toLocaleDateString()}.`
    : item.description;
  tile.append(svg, title, rarity, description);
  if (item.criteria) {
    const criteria = document.createElement('small');
    criteria.className = 'achievementCriteria';
    criteria.textContent = `Условие: ${item.criteria}`;
    tile.append(criteria);
  }
  if (item.limited || item.available === false) {
    const availability = document.createElement('small');
    availability.className = 'achievementCriteria';
    const dates = [item.availableFrom, item.availableUntil].filter(Boolean).map(value => new Date(value).toLocaleDateString());
    const now = Date.now();
    const startsLater = item.availableFrom && new Date(item.availableFrom).getTime() > now;
    const alreadyEnded = item.availableUntil && new Date(item.availableUntil).getTime() <= now;
    availability.textContent = startsLater
      ? `Ограниченная награда · доступна с ${dates[0]}.`
      : alreadyEnded || item.available === false
        ? `Период получения завершён${dates[1] ? ` ${dates[1]}` : ''}.`
        : `Ограниченная награда${dates.length ? ` · ${dates.join(' — ')}` : ''}.`;
    tile.append(availability);
  }
  if (Number.isFinite(item.progress) && Number.isFinite(item.target)) {
    const progress = document.createElement('div');
    const bar = document.createElement('progress');
    const label = document.createElement('small');
    progress.className = 'achievementProgress';
    bar.max = item.target;
    bar.value = item.progress;
    label.textContent = `${item.progress} / ${item.target}${item.earned ? ' · получено' : ''}`;
    progress.append(bar, label);
    tile.append(progress);
  } else if (item.manual && !item.earned) {
    const manual = document.createElement('small');
    manual.className = 'achievementCriteria';
    manual.textContent = 'Выдаётся владельцем после проверки основания.';
    tile.append(manual);
  }
  return tile;
}

fetch('/achievements/catalog', { cache: 'no-store' })
  .then(async (response) => {
    if (!response.ok) throw Error(`HTTP ${response.status}`);
    return response.json();
  })
  .then(async (rows) => {
    root.replaceChildren();
    if (!rows.length) {
      status.textContent = 'Каталог пока пуст.';
      return;
    }
    const token = sessionStorage.getItem('astat-access');
    let progressRows = [];
    if (token) {
      const headers = { Authorization: `Bearer ${token}` };
      try {
        await fetch('/account/achievements/evaluate', { method: 'POST', headers, cache: 'no-store' });
        const response = await fetch('/account/achievements/progress', { headers, cache: 'no-store' });
        if (response.ok) progressRows = await response.json();
      } catch { /* The public catalog remains useful while the API is offline. */ }
    }
    const progressByCode = new Map(progressRows.map(item => [item.code, item]));
    for (const item of rows) root.append(badge({ ...item, ...progressByCode.get(item.code) }));
    const earned = progressRows.filter(item => item.earned).length;
    status.textContent = token && progressRows.length
      ? `Каталог · ${rows.length} наград · получено ${earned} · прогресс подтверждается сервером.`
      : `Каталог · ${rows.length} наград · войдите, чтобы увидеть прогресс.`;
  })
  .catch(() => {
    status.textContent = 'Каталог временно недоступен. Награды не подменяются фиктивными данными.';
  });
