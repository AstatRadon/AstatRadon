const preview = document.querySelector('#appPreview');
const panel = document.querySelector('#demoPanel');
const demoLocation = document.querySelector('#demoLocation');

const examples = Object.freeze({
  workspace: {
    label: 'WORKSPACE',
    title: 'Рабочая область',
    description: 'Общий экран для перехода к инструментам, локальным исследованиям и платформенным разделам.',
    cards: [
      ['ARSENAL', 'Локальные инструменты', 'Операции выполняются на устройстве.'],
      ['INVESTIGATIONS', 'Исследовательские записи', 'Локальные кейсы и заметки.'],
      ['PLATFORM', 'Синхронизация', 'Общие функции требуют входа в аккаунт.']
    ]
  },
  investigations: {
    label: 'INVESTIGATIONS',
    title: 'Локальные исследования',
    description: 'Заметки и кейсы хранятся локально. В демонстрации показана структура страницы без пользовательских материалов.',
    cards: [
      ['CASE · ПРИМЕР', 'Проверка цифрового артефакта', 'Учебная запись · 29 ноября'],
      ['NOTES · ПРИМЕР', 'Хронология наблюдений', 'Заметки не отправляются в сеть.'],
      ['INTEGRITY', 'Контрольная сумма', 'SHA-256 для локально выбранного файла.']
    ]
  },
  nexus: {
    label: 'NEXUS',
    title: 'Общие каналы',
    description: 'Интерфейс синхронизированного чата. Сообщения ниже — только обозначение демо-состояния, не реальные пользователи.',
    cards: [
      ['# GENERAL · ПРИМЕР', 'Демонстрационное сообщение', 'Общие данные доступны после входа.'],
      ['# OSINT · ПРИМЕР', 'Поиск по сообщениям', 'Результаты запрашиваются у backend.'],
      ['LIVE', 'Обновление канала', 'Авторизованный поток событий с восстановлением истории.']
    ]
  },
  dispatch: {
    label: 'DISPATCH',
    title: 'Новости платформы',
    description: 'Новости загружаются из общего серверного каталога. Здесь приведены типы карточек, а не опубликованные объявления.',
    cards: [
      ['PLATFORM UPDATE · ПРИМЕР', 'Обновление платформы', 'Заголовок и текст берутся из API.'],
      ['SECURITY ADVISORY · ПРИМЕР', 'Уведомление безопасности', 'Источник и дата отображаются в карточке.'],
      ['MAINTENANCE · ПРИМЕР', 'Технические работы', 'Непрочитанное состояние привязано к аккаунту.']
    ]
  },
  identity: {
    label: 'IDENTITY',
    title: 'Профиль ASTAT Identity',
    description: 'Публичная карточка показывает только разрешённые владельцем поля. Приватные данные и реальные аккаунты в демо не используются.',
    cards: [
      ['ASTAT ID · ПРИМЕР', 'Публичный профиль', 'Username и ID закрепляются сервером.'],
      ['PRIVACY', 'Настройки видимости', 'Каждое дополнительное поле можно скрыть.'],
      ['ACHIEVEMENTS', 'Опыт и достижения', 'Показываются после разрешения владельца профиля.']
    ]
  },
  academy: {
    label: 'ACADEMY',
    title: 'Обучение и прогресс',
    description: 'Учебные материалы и задания используют подготовленные безопасные данные. Результаты проверяются сервером.',
    cards: [
      ['OSINT FUNDAMENTALS · ПРИМЕР', 'Стартовый урок', 'Прогресс синхронизируется с аккаунтом.'],
      ['CTF · ПРИМЕР', 'Изолированная задача', 'Учебный сценарий без чужой инфраструктуры.'],
      ['RANK', 'Подтверждённый опыт', 'XP начисляется сервером за уникальные действия.']
    ]
  }
});

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

function renderCards(items) {
  const cards = element('div', 'demoCards');
  for (const [category, title, description] of items) {
    const card = element('article', 'demoCard');
    card.append(element('small', '', category), element('b', '', title), element('span', '', description));
    cards.append(card);
  }
  return cards;
}

function renderStaticView(key) {
  const view = examples[key];
  demoLocation.textContent = `ASTATRADON / ${view.label}`;
  panel.replaceChildren(
    element('span', 'demoFlag', 'ДЕМО · ПРИМЕР'),
    element('h3', '', view.title),
    element('p', '', view.description),
    renderCards(view.cards)
  );
}

function renderArsenal() {
  demoLocation.textContent = 'ASTATRADON / ARSENAL';
  const container = element('div', 'demoPanel');
  container.append(
    element('span', 'demoFlag', 'ЛОКАЛЬНЫЙ ПРИМЕР · БЕЗ СЕТЕВОГО ЗАПРОСА'),
    element('h3', '', 'Проверка в браузере'),
    element('p', '', 'Введите данные, выберите операцию и запустите её. Поле обрабатывается только в этой вкладке.')
  );
  const tool = element('div', 'demoTool');
  const toolLabel = element('label', '', 'Инструмент');
  const selector = element('select');
  selector.id = 'demoToolSelector';
  selector.setAttribute('aria-label', 'Инструмент демонстрации');
  for (const [value, label] of [['json', 'JSON Formatter'], ['sha256', 'SHA-256'], ['base64encode', 'Base64 Encode'], ['base64decode', 'Base64 Decode'], ['url', 'URL Analyzer']]) {
    const option = element('option', '', label);
    option.value = value;
    selector.append(option);
  }
  toolLabel.htmlFor = 'demoToolSelector';
  const inputLabel = element('label', '', 'Входные данные');
  inputLabel.htmlFor = 'demoInput';
  const input = element('textarea');
  input.id = 'demoInput';
  input.maxLength = 100000;
  input.value = '{"source":"local demo","status":"example"}';
  const run = element('button', '', 'Выполнить локально');
  run.type = 'button';
  const output = element('output', 'demoOutput', 'Результат появится здесь.');
  output.setAttribute('aria-live', 'polite');
  tool.append(toolLabel, selector, inputLabel, input, run, element('label', '', 'Результат'), output);
  container.append(tool);
  panel.replaceChildren(container);

  run.onclick = async () => {
    run.disabled = true;
    output.textContent = 'Выполняется локально…';
    try {
      const value = input.value;
      switch (selector.value) {
        case 'json':
          output.textContent = JSON.stringify(JSON.parse(value), null, 2);
          break;
        case 'sha256': {
          if (!crypto.subtle) throw Error('Web Crypto недоступен в этом контексте.');
          const digest = await crypto.subtle.digest('SHA-256', new TextEncoder().encode(value));
          output.textContent = Array.from(new Uint8Array(digest), (byte) => byte.toString(16).padStart(2, '0')).join('');
          break;
        }
        case 'base64encode': {
          const bytes = new TextEncoder().encode(value);
          let binary = '';
          for (const byte of bytes) binary += String.fromCharCode(byte);
          output.textContent = btoa(binary);
          break;
        }
        case 'base64decode': {
          const binary = atob(value.trim());
          const bytes = Uint8Array.from(binary, (character) => character.charCodeAt(0));
          output.textContent = new TextDecoder('utf-8', { fatal: true }).decode(bytes);
          break;
        }
        case 'url': {
          const parsed = new URL(value.trim());
          output.textContent = JSON.stringify({ protocol: parsed.protocol, hostname: parsed.hostname, port: parsed.port || '(default)', path: parsed.pathname, queryParameterCount: [...parsed.searchParams].length }, null, 2);
          break;
        }
        default:
          throw Error('Выберите инструмент из списка.');
      }
    } catch (error) {
      output.textContent = `Ошибка: ${error.message || 'не удалось обработать ввод.'}`;
    } finally {
      run.disabled = false;
    }
  };
}

function selectView(key) {
  for (const button of preview.querySelectorAll('[data-demo]')) button.setAttribute('aria-pressed', String(button.dataset.demo === key));
  if (key === 'arsenal') renderArsenal();
  else renderStaticView(examples[key] ? key : 'workspace');
}

preview.addEventListener('click', (event) => {
  const button = event.target.closest('[data-demo]');
  if (button) selectView(button.dataset.demo);
});
selectView('workspace');
