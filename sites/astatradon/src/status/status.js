const componentsRoot = document.querySelector('#components');
const checked = document.querySelector('#checked');
const historyRoot = document.querySelector('#health-history');
const historyStatus = document.querySelector('#health-history-status');
const allowedStates = new Set(['Operational', 'Degraded', 'Maintenance', 'Outage', 'Unknown']);
const tr = (value) => window.astatText?.(value) ?? value;

const timeoutFetch = async (url, ms = 7000) => {
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), ms);
  try {
    return await fetch(url, { cache: 'no-store', signal: controller.signal });
  } finally {
    clearTimeout(timer);
  }
};

function renderComponent(item) {
  const card = document.createElement('article');
  card.className = 'component';
  const title = document.createElement('strong');
  title.textContent = tr(item.name);
  const state = document.createElement('span');
  state.className = 'state';
  state.dataset.state = item.state;
  state.textContent = tr(item.state);
  const detail = document.createElement('small');
  detail.textContent = item.description;
  card.append(title, state, detail);
  componentsRoot.append(card);
}

async function checkDownloads() {
  try {
    const response = await timeoutFetch('/download/release.json');
    if (!response.ok) return { name: 'Downloads', state: response.status >= 500 ? 'Outage' : 'Degraded', description: `Не удалось получить манифест выпуска (HTTP ${response.status}).` };
    const manifest = await response.json();
    const valid = typeof manifest.version === 'string' && Array.isArray(manifest.parts) && manifest.parts.length > 0;
    return { name: 'Downloads', state: valid ? 'Operational' : 'Degraded', description: valid ? `Манифест выпуска ${manifest.version} доступен.` : 'Манифест выпуска имеет неверный формат.' };
  } catch {
    return { name: 'Downloads', state: 'Unknown', description: 'Проверка манифеста выпуска не завершилась.' };
  }
}

async function refresh() {
  componentsRoot.replaceChildren();
  checked.textContent = 'Выполняются проверки…';
  const result = [];
  let health = null;
  try {
    const response = await timeoutFetch('/status/health');
    if (response.ok) {
      health = await response.json();
      if (!Array.isArray(health.components)) throw new Error('invalid health response');
      for (const row of health.components) {
        if (typeof row.name !== 'string') continue;
        result.push({
          name: row.name,
          state: allowedStates.has(row.status) ? row.status : 'Unknown',
          description: typeof row.message === 'string' ? row.message : 'Состояние компонента получено.'
        });
      }
    } else {
      const state = response.status >= 500 ? 'Outage' : 'Degraded';
      result.push({ name: 'API', state, description: `Проверка API вернула ошибку (HTTP ${response.status}).` });
      for (const name of ['Authentication', 'Community', 'Database', 'Email Service']) {
        result.push({ name, state: 'Unknown', description: 'Нет актуального ответа проверки API.' });
      }
    }
  } catch {
    result.push({ name: 'API', state: 'Outage', description: 'Сервер API не ответил на проверку.' });
    for (const name of ['Authentication', 'Community', 'Database', 'Email Service']) {
      result.push({ name, state: 'Unknown', description: 'Нет актуального ответа проверки API.' });
    }
  }
  if (!result.some((item) => item.name === 'Website')) result.unshift({ name: 'Website', state: 'Operational', description: 'Эта страница сайта открыта.' });
  if (!result.some((item) => item.name === 'Downloads')) result.push(await checkDownloads());
  for (const item of result) renderComponent(item);
  checked.textContent = `Последняя проверка: ${new Date(health?.checkedAt ?? Date.now()).toLocaleString('ru-RU')}`;
  await loadHealthHistory();
}

async function loadHealthHistory() {
  historyRoot.replaceChildren();
  historyStatus.textContent = 'Загружается история проверок…';
  try {
    const response = await timeoutFetch('/status/health/history?days=30');
    if (!response.ok) throw new Error(String(response.status));
    const data = await response.json();
    const samples = Array.isArray(data.samples) ? data.samples : [];
    if (!samples.length) {
      historyStatus.textContent = 'История проверок пока накапливается.';
      return;
    }
    const grouped = new Map();
    for (const sample of samples) {
      if (typeof sample.component !== 'string' || !allowedStates.has(sample.status)) continue;
      const date = new Date(sample.checkedAt);
      if (Number.isNaN(+date)) continue;
      const day = date.toISOString().slice(0, 10);
      if (!grouped.has(sample.component)) grouped.set(sample.component, new Map());
      const days = grouped.get(sample.component);
      if (!days.has(day)) days.set(day, []);
      days.get(day).push(sample);
    }
    for (const component of [...grouped.keys()].sort()) {
      const days = grouped.get(component);
      const row = document.createElement('div');
      row.className = 'healthRow';
      const name = document.createElement('strong');
      name.textContent = tr(component);
      const track = document.createElement('div');
      track.className = 'healthTrack';
      track.setAttribute('role', 'list');
      track.setAttribute('aria-label', `${tr(component)} — проверки за последние 30 дней`);
      let total = 0;
      let operational = 0;
      const now = new Date();
      for (let offset = 29; offset >= 0; offset--) {
        const date = new Date(Date.UTC(now.getUTCFullYear(), now.getUTCMonth(), now.getUTCDate() - offset));
        const key = date.toISOString().slice(0, 10);
        const items = days.get(key) || [];
        const bar = document.createElement('span');
        let state = 'Unknown';
        if (items.length) {
          total += items.length;
          operational += items.filter((item) => item.status === 'Operational').length;
          const rank = { Operational: 0, Maintenance: 1, Degraded: 2, Outage: 3, Unknown: 4 };
          state = items.map((item) => item.status).sort((a, b) => rank[b] - rank[a])[0];
        }
        bar.className = 'healthSample';
        bar.dataset.state = state;
        const sampleLabel = `${key}: ${tr(state)}${items.length ? ` · проверок: ${items.length}` : ' · проверка не сохранена'}`;
        bar.setAttribute('role', 'listitem');
        bar.setAttribute('aria-label', sampleLabel);
        bar.title = sampleLabel;
        track.append(bar);
      }
      const summary = document.createElement('span');
      summary.className = 'healthSummary';
      summary.textContent = total ? `Работает: ${operational}/${total} сохранённых проверок` : 'В выбранном периоде нет измерений';
      row.append(name, track, summary);
      historyRoot.append(row);
    }
    historyStatus.textContent = `История за 30 дней загружена для ${grouped.size} компонентов.`;
  } catch {
    historyStatus.textContent = 'История проверок временно недоступна.';
  }
}

document.querySelector('#refresh').addEventListener('click', refresh);
refresh();

async function loadIncidents() {
  const root = document.querySelector('#incidents');
  const planned = document.querySelector('#planned-work');
  try {
    const response = await timeoutFetch('/status/incidents');
    if (!response.ok) throw new Error(String(response.status));
    const rows = await response.json();
    const now = Date.now();
    const upcoming = rows.filter((item) => item.status === 'Maintenance' && !item.resolvedAt && Number.isFinite(+new Date(item.startsAt)) && +new Date(item.startsAt) > now)
      .sort((a, b) => +new Date(a.startsAt) - +new Date(b.startsAt));
    const upcomingIds = new Set(upcoming.map((item) => item.id));
    const visible = rows.filter((item) => !upcomingIds.has(item.id) && (!item.resolvedAt || now - new Date(item.resolvedAt).getTime() < 30 * 24 * 60 * 60 * 1000));
    function render(container, items, emptyText, plannedMode = false) {
      container.replaceChildren();
      if (!items.length) {
        container.textContent = emptyText;
        return;
      }
      for (const item of items) {
        const card = document.createElement('article');
        card.className = `incidentEntry${plannedMode ? ' plannedEntry' : ''}`;
        const title = document.createElement('strong');
        title.textContent = `${tr(item.status)} · ${item.title}`;
        const meta = document.createElement('small');
        meta.textContent = `${tr(item.component)} · ${new Date(item.startsAt).toLocaleString('ru-RU')}${item.endsAt ? ` — до ${new Date(item.endsAt).toLocaleString('ru-RU')}` : ''}${item.resolvedAt ? ` · закрыт ${new Date(item.resolvedAt).toLocaleString('ru-RU')}` : ''}`;
        const body = document.createElement('p');
        body.textContent = item.message;
        card.append(title, meta, body);
        container.append(card);
      }
    }
    render(planned, upcoming, 'Плановых работ сейчас нет.', true);
    render(root, visible, 'Активных инцидентов и недавних записей нет.');
  } catch {
    root.textContent = 'Список инцидентов временно недоступен.';
    planned.textContent = 'Список плановых работ временно недоступен.';
  }
}

loadIncidents();
