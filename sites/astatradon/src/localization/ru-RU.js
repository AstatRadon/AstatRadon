(() => {
  const strings = Object.freeze({
    'AstatRadon · Community': 'AstatRadon · Сообщество',
    'ASTAT Arsenal — AstatRadon': 'Арсенал ASTAT — AstatRadon',
    'ASTAT Support — AstatRadon': 'Поддержка ASTAT — AstatRadon',
    'System Status — AstatRadon': 'Состояние системы — AstatRadon',
    'Roadmap — AstatRadon': 'План развития — AstatRadon',
    'Releases — AstatRadon': 'Релизы — AstatRadon',
    'ASTAT Identity — AstatRadon': 'Профили ASTAT — AstatRadon',
    'AstatRadon — Cybersecurity Workspace': 'AstatRadon — Платформа кибербезопасности',
    'Intelligence Map — AstatRadon': 'Карта разведданных — AstatRadon',
    'ASTAT Forum — AstatRadon': 'Форум ASTAT — AstatRadon',
    'ASTAT Academy — AstatRadon': 'Академия ASTAT — AstatRadon',
    'ASTAT Achievements — AstatRadon': 'Достижения ASTAT — AstatRadon',
    'YOUR SECURITY. YOUR CONTROL.': 'ВАША БЕЗОПАСНОСТЬ. ВАШ КОНТРОЛЬ.',
    'INTELLIGENCE': 'АНАЛИТИКА',
    'WITHOUT LIMITS.': 'БЕЗ ГРАНИЦ.',
    'Professional Intelligence': 'Профессиональная аналитика',
    'INTERACTIVE WORKSPACE PREVIEW': 'ПРЕДПРОСМОТР ИНТЕРАКТИВНОЙ РАБОЧЕЙ СРЕДЫ',
    'INTELLIGENCE MAP': 'КАРТА РАЗВЕДДАННЫХ',
    'ASTAT DISPATCH': 'НОВОСТИ ASTAT',
    'ASTAT ARSENAL · LOCAL FIRST': 'АРСЕНАЛ ASTAT · ЛОКАЛЬНАЯ ОБРАБОТКА',
    'ASTAT Identity': 'Профиль ASTAT',
    'ASTAT ID': 'ID ASTAT',
    'ASTAT': 'ASTAT',
    'AstatRadon': 'AstatRadon',
    'AR': 'AR',
    '/ OVERVIEW': '/ ОБЗОР',
    'PLATFORM': 'ПЛАТФОРМА',
    'ROADMAP': 'ПЛАН РАЗВИТИЯ',
    '◉　Nexus': '◉　Нексус',
    '▤　Dispatch': '▤　Новости',
    'Workspace': 'Рабочая среда',
    'Arsenal': 'Арсенал',
    '⌘　Arsenal': '⌘　Арсенал',
    'Investigations': 'Расследования',
    'Identity': 'Профиль',
    '◎　Identity': '◎　Профиль',
    'Forum': 'Форум',
    'Nexus': 'Нексус',
    'ASTAT Nexus': 'Нексус ASTAT',
    'ASTAT NEXUS / MODERATION': 'ASTAT НЕКСУС / МОДЕРАЦИЯ',
    'Dispatch': 'Новости',
    'Academy': 'Академия',
    'ASTAT Academy': 'Академия ASTAT',
    'ASTAT Arsenal': 'Арсенал ASTAT',
    'ASTAT SUPPORT / MODERATOR+': 'ПОДДЕРЖКА ASTAT / МОДЕРАТОР И ВЫШЕ',
    'ASTATRADON / CONTROL': 'ASTATRADON / УПРАВЛЕНИЕ',
    'ASTATRADON / PLATFORM': 'ASTATRADON / ПЛАТФОРМА',
    '● DEMO MODE': '● ДЕМО-РЕЖИМ',
    'Intelligence Map': 'Карта разведданных',
    'Admin + Moderator': 'Администратор + модератор',
    'COMMUNITY / INTELLIGENCE': 'СООБЩЕСТВО / АНАЛИТИКА',
    'ASTATRADON / COMMUNITY': 'ASTATRADON / СООБЩЕСТВО',
    'ASTATRADON / WORKSPACE': 'ASTATRADON / РАБОЧЕЕ ПРОСТРАНСТВО',
    'INTELLIGENCE WITHOUT LIMITS.': 'АНАЛИТИКА БЕЗ ГРАНИЦ.',
    'Professional Intelligence &': 'Профессиональная аналитика и',
    'Cybersecurity Workspace.': 'рабочая среда кибербезопасности.',
    'OSINT Intelligence': 'OSINT-аналитика',
    'Digital Investigations': 'Цифровые расследования',
    'Network Security': 'Безопасность сетей',
    'Web Security': 'Безопасность веб-приложений',
    'Digital Forensics': 'Цифровая криминалистика',
    'Threat Intelligence': 'Аналитика киберугроз',
    'Cryptography': 'Криптография',
    'System Security': 'Безопасность систем',
    'Developer Utilities': 'Инструменты разработчика',
    'SECURE ADMIN CONSOLE': 'ЗАЩИЩЁННАЯ КОНСОЛЬ АДМИНИСТРАТОРА',
    'Доступ только для подтверждённых Admin и Owner.': 'Вход доступен только подтверждённым администраторам и владельцу.',
    'ADMIN CONSOLE': 'КОНСОЛЬ АДМИНИСТРАТОРА',
    'CONTROL CENTER': 'ЦЕНТР УПРАВЛЕНИЯ',
    'ASTAT Control Center': 'Центр управления ASTAT',
    'Overview': 'Обзор',
    'Users': 'Пользователи',
    'Roles & Permissions': 'Роли и разрешения',
    'Professional Statuses': 'Профессиональные статусы',
    'Moderation': 'Модерация',
    'Community': 'Сообщество',
    'Newsroom': 'Официальные новости',
    'Achievements': 'Достижения',
    'Support': 'Поддержка',
    'Releases': 'Релизы',
    'Incidents': 'Инциденты',
    'Roadmap': 'План развития',
    'Platform Settings': 'Настройки платформы',
    'Audit Logs': 'Журнал аудита',
    'System Health': 'Состояние системы',
    'ЗАКРЫТЫЙ ДОСТУП · HTTPS': 'ЗАЩИЩЁННЫЙ ДОСТУП · HTTPS',
    'Открыт локальный HTML-файл. Это только предпросмотр. Для входа откройте Control Center через HTTPS-адрес сервера.': 'Открыт локальный HTML-файл. Это только предпросмотр. Для входа откройте Центр управления через HTTPS-адрес сервера.',
    'Сводка на основе текущих данных backend.': 'Сводка по актуальным данным сервера.',
    'Email проверен': 'Электронная почта подтверждена',
    'Поиск по ASTAT ID, UUID, username или email.': 'Поиск по ASTAT ID, UUID, имени пользователя или адресу электронной почты.',
    'Каталог ролей и права проверяет backend. Owner protected.': 'Каталог ролей и разрешения проверяет сервер. Права владельца защищены.',
    'Настройки каналов, режим публикации и очередь жалоб. Доступ проверяет backend.': 'Настройки каналов, режим публикации и очередь жалоб. Доступ проверяет сервер.',
    'Публиковать, изменять и удалять официальные новости может только Owner.': 'Публиковать, изменять и удалять официальные новости может только владелец.',
    'Публикации отображаются на странице System Status. Записи и разрешение инцидентов попадут в Audit Logs.': 'Публикации отображаются на странице состояния системы. Записи и разрешение инцидентов попадут в журнал аудита.',
    'Для плановой работы выберите статус Maintenance и укажите будущее время начала. Она появится в отдельном блоке System Status.': 'Для плановой работы выберите статус «Техническое обслуживание» и укажите будущее время начала. Она появится в отдельном блоке состояния системы.',
    'Редактор общей программы обучения. Изменения сохраняются в PostgreSQL и доступны сайту и настольному приложению.': 'Редактор общей программы обучения. Изменения сохраняются в PostgreSQL и доступны сайту и настольному приложению.',
    'Каждый курс включает id, title, level, summary, sections, q, a и correct (индекс верного ответа). HTML не исполняется. Сервер проверит структуру и право ManageAcademy перед сохранением.': 'Каждый курс включает поля id, title, level, summary, sections, q, a и correct (индекс верного ответа). HTML не исполняется. Перед сохранением сервер проверит структуру и разрешение ManageAcademy.',
    'Введите UUID из Users.': 'Введите UUID из списка пользователей.',
    'Назначение Early Access или Bug Hunter с обязательным основанием и записью в Audit Logs.': 'Назначение награды «Ранний доступ» или «Охотник за ошибками» с обязательным основанием и записью в журнал аудита.',
    'Изменения сразу используют общий публичный API и отражаются на сайте.': 'Изменения сразу доступны через общий публичный API и отображаются на сайте.',
    'Публикуйте только проверенные артефакты с подтверждённым SHA-256.': 'Публикуйте только проверенные сборки с подтверждённой контрольной суммой SHA-256.',
    'Оставьте поле пустым, чтобы убрать контакт. GitHub должен вести на github.com/организация/репозиторий; ссылки должны использовать HTTPS.': 'Оставьте поле пустым, чтобы убрать контакт. Ссылка GitHub должна вести на github.com/организация/репозиторий и использовать HTTPS.',
    'Публичный Status': 'Публичная страница состояния',
    'Сборка API': 'Версия сборки API',
    'CONTROL': 'УПРАВЛЕНИЕ',
    'System Status ↗': 'Состояние системы ↗',
    'GitHub ↗': 'GitHub ↗',
    'ASTAT Academy ↗': 'Академия ASTAT ↗',
    'ASTAT INTELLIGENCE NETWORK': 'СЕТЬ АНАЛИТИКИ ASTAT',
    'ASTAT COMMUNITY': 'СООБЩЕСТВО ASTAT',
    'ASTAT INVESTIGATIONS': 'РАССЛЕДОВАНИЯ ASTAT',
    'ASTAT IDENTITY': 'ПРОФИЛЬ ASTAT',
    'ASTAT SUPPORT': 'ПОДДЕРЖКА ASTAT',
    'ASTAT RELEASES': 'РЕЛИЗЫ ASTAT',
    'ASTAT ROADMAP': 'ПЛАН РАЗВИТИЯ ASTAT',
    'ASTAT SYSTEM STATUS': 'СТАТУС СИСТЕМЫ ASTAT',
    'ASTAT RANK': 'РАНГ ASTAT',
    'CTF Challenges': 'Задания CTF',
    'OSINT Fundamentals': 'Основы OSINT',
    'Ethical Hacking': 'Этичный взлом',
    'Linux Fundamentals': 'Основы Linux',
    'Digital Privacy': 'Цифровая приватность',
    'Authentication Log: Source Address': 'Журнал аутентификации: адрес источника',
    'Evidence Integrity: SHA-256': 'Целостность доказательств: SHA-256',
    'Authentication Log: Pattern Classification': 'Журнал аутентификации: классификация событий',
    'First Trace': 'Первый след', 'Network Hunter': 'Сетевой исследователь', 'Code Master': 'Мастер кода',
    'Cyber Defender': 'Защитник киберпространства', 'Digital Ghost': 'Цифровой призрак',
    'Early Access': 'Ранний доступ', 'Bug Hunter': 'Охотник за ошибками', 'Investigator': 'Исследователь',
    'ASTAT Veteran': 'Ветеран ASTAT', 'Founder': 'Основатель', 'First Week': 'Первая неделя',
    'One Month': 'Один месяц', 'Quarter Year': 'Три месяца', 'Half Year': 'Полгода',
    'Two Year Veteran': 'Ветеран двух лет', 'Three Year Veteran': 'Ветеран трёх лет',
    'First Hundred': 'Первая сотня опыта', 'Rising Analyst': 'Растущий аналитик', 'Field Learner': 'Ученик-практик',
    'Focused Researcher': 'Целеустремлённый исследователь', 'Knowledge Seeker': 'Искатель знаний',
    'Advanced Analyst': 'Продвинутый аналитик', 'Senior Analyst': 'Старший аналитик',
    'Principal Analyst': 'Ведущий аналитик', 'Master Analyst': 'Мастер аналитики', 'Grandmaster': 'Гроссмейстер',
    'Veteran Scholar': 'Опытный исследователь', 'Astat Luminary': 'Светило Astat', 'Astat Paragon': 'Образец Astat',
    'Curious Student': 'Любознательный ученик', 'Dedicated Student': 'Усердный ученик',
    'Academy Scholar': 'Знаток академии', 'Advanced Scholar': 'Продвинутый знаток',
    'Academy Graduate': 'Выпускник академии', 'Ethical Operator': 'Этичный практик',
    'Evidence Keeper': 'Хранитель доказательств', 'Linux Practitioner': 'Практик Linux',
    'Challenge Tactician': 'Тактик испытаний', 'Offline Lab Starter': 'Начинающий лаборатории',
    'Timeline Correlator': 'Коррелятор временной шкалы', 'First Flag': 'Первый флаг', 'Lab Explorer': 'Исследователь лаборатории',
    'Offline Artifact: Base64 Warm-up': 'Офлайн-артефакт: основы Base64',
    'Authentication Timeline: Evidence Correlation': 'Временная шкала входов: корреляция событий',
    'Lab Finisher': 'Завершитель лаборатории', 'Easy Solver': 'Решатель простых задач',
    'Evidence Analyst': 'Аналитик доказательств', 'Hard Challenge Solver': 'Решатель сложных задач',
    'Useful Topic': 'Полезная тема', 'Research Contributor': 'Участник исследований',
    'Trusted Researcher': 'Надёжный исследователь', 'Community Reference': 'Авторитет сообщества',
    'Knowledge Beacon': 'Маяк знаний', 'First Helpful Vote': 'Первый голос «Полезно»',
    'Helpful Voice': 'Полезный голос', 'Reliable Contributor': 'Надёжный участник', 'Trusted Source': 'Проверенный источник',
    'Community Mentor': 'Наставник сообщества', 'Helpful Reply': 'Полезный ответ', 'Research Guide': 'Проводник в исследованиях',
    'Discussion Mentor': 'Наставник дискуссий', 'Profile Started': 'Начало профиля',
    'Profile Curated': 'Оформленный профиль', 'Complete Profile': 'Полный профиль',
    'Winter Learner': 'Зимний ученик', 'Launch Cohort': 'Первая сотня аккаунтов',
    'Common': 'Обычная', 'Uncommon': 'Необычная', 'Rare': 'Редкая', 'Epic': 'Эпическая',
    'Legendary': 'Легендарная', 'Mythic': 'Мифическая', 'Unique': 'Уникальная', 'Hidden': 'Скрытая',
    'Beginner': 'Начальный',
    'Easy': 'Простой',
    'Hard': 'Сложный',
    'DEMO MODE': 'ДЕМОНСТРАЦИОННЫЙ РЕЖИМ',
    'Windows x64': 'Windows x64',
    'CONTROL ADMIN CONSOLE': 'КОНСОЛЬ АДМИНИСТРАТОРА',
    'API': 'API',
    'ACCOUNT DIRECTORY': 'КАТАЛОГ АККАУНТОВ',
    'ACCESS CONTROL / AUDITED': 'КОНТРОЛЬ ДОСТУПА / АУДИТ',
    'PROFESSIONAL STATUS / AUDITED': 'СТАТУС СПЕЦИАЛИСТА / АУДИТ',
    'ACCOUNT SAFETY / MODERATOR+': 'БЕЗОПАСНОСТЬ АККАУНТА / МОДЕРАТОР И ВЫШЕ',
    'LIVE MODERATION QUEUE': 'ТЕКУЩАЯ ОЧЕРЕДЬ МОДЕРАЦИИ',
    'ACCOUNTABILITY / LAST 100': 'ЖУРНАЛ ДЕЙСТВИЙ / ПОСЛЕДНИЕ 100',
    'SERVICE STATUS': 'СОСТОЯНИЕ СЛУЖБ',
    'COMPONENT HEALTH': 'СОСТОЯНИЕ КОМПОНЕНТОВ',
    'CHANNEL ACCESS': 'ДОСТУП К КАНАЛАМ',
    'USER REPORTS': 'ЖАЛОБЫ ПОЛЬЗОВАТЕЛЕЙ',
    'ASTAT DISPATCH / OWNER ONLY': 'ASTAT DISPATCH / ТОЛЬКО ВЛАДЕЛЕЦ',
    'OWNER ONLY / PUBLIC STATUS': 'ТОЛЬКО ВЛАДЕЛЕЦ / ПУБЛИЧНЫЙ СТАТУС',
    'OWNER ONLY / COURSE CATALOG': 'ТОЛЬКО ВЛАДЕЛЕЦ / КАТАЛОГ КУРСОВ',
    'OWNER ONLY / AUDITED AWARDS': 'ТОЛЬКО ВЛАДЕЛЕЦ / НАГРАДЫ С АУДИТОМ',
    'OWNER ONLY / PUBLIC ROADMAP': 'ТОЛЬКО ВЛАДЕЛЕЦ / ПУБЛИЧНЫЙ ПЛАН',
    'OWNER ONLY / PUBLISHED BUILDS': 'ТОЛЬКО ВЛАДЕЛЕЦ / ОПУБЛИКОВАННЫЕ СБОРКИ',
    'OWNER ONLY / PUBLIC METADATA': 'ТОЛЬКО ВЛАДЕЛЕЦ / ПУБЛИЧНЫЕ ДАННЫЕ',
    'LIVE BACKEND': 'СЕРВЕР В РЕАЛЬНОМ ВРЕМЕНИ',
    'Server build': 'Сборка сервера',
    'API ONLINE': 'API · В СЕТИ',
    'Website': 'Сайт',
    'Authentication': 'Аутентификация',
    'Database': 'База данных',
    'Email Service': 'Почтовая служба',
    'Downloads': 'Загрузки',
    'Platform': 'Платформа',
    'Operational': 'Работает',
    'Degraded': 'Работает с ограничениями',
    'Outage': 'Недоступно',
    'Open': 'Открыт',
    'In Progress': 'В работе',
    'Waiting for User': 'Ожидает ответа пользователя',
    'Resolved': 'Решён',
    'Closed': 'Закрыт',
    'Urgent': 'Срочный',
    'Planned': 'Запланировано',
    'In Development': 'В разработке',
    'Testing': 'Тестирование',
    'Released': 'Выпущено',
    'Stable': 'Стабильный',
    'Beta': 'Бета',
    'Alpha': 'Альфа',
    'Experimental': 'Экспериментальный',
    'Early Access': 'Ранний доступ',
    'Bug Hunter': 'Охотник за ошибками',
    'Platform Update': 'Обновление платформы',
    'Security Advisory': 'Уведомление безопасности',
    'Announcement': 'Объявление',
    'New Tools': 'Новые инструменты',
    'Maintenance': 'Технические работы',
    'Research': 'Исследование',
    'Critical': 'Критический',
    'High': 'Высокий',
    'Medium': 'Средний',
    'Low': 'Низкий',
    'Normal': 'Обычный',
    'Unknown': 'Неизвестно',
    'General': 'Общее',
    'OSINT Research': 'OSINT-исследования',
    'Red Team': 'Красная команда',
    'Blue Team': 'Синяя команда',
    'Programming': 'Программирование',
    'Tool Requests': 'Запросы инструментов',
    'Bug Reports': 'Сообщения об ошибках',
    'Showcase': 'Примеры работ',
    'Password Generator · local': 'Генератор паролей · локально',
    'Hash Calculator · local': 'Калькулятор хешей · локально',
    'Base64 Encoder / Decoder · local': 'Кодирование и декодирование Base64 · локально',
    'JSON Formatter · local': 'Форматировщик JSON · локально',
    'Regex Tester · local': 'Проверка регулярных выражений · локально',
    'URL Analyzer · local': 'Анализатор URL · локально',
    'UUID Generator · local': 'Генератор UUID · локально',
    'Timestamp Converter · local': 'Конвертер временных меток · локально',
    'Image Metadata Inspector · local': 'Просмотр метаданных изображения · локально',
    'DNS Lookup · Cloudflare DoH': 'Поиск DNS · Cloudflare DoH',
    'IP Intelligence · RIPEstat': 'Анализ IP · RIPEstat',
    'ASN Lookup · RIPEstat AS Overview': 'Поиск ASN · RIPEstat',
    'RDAP Domain Lookup · public registry': 'Поиск домена через RDAP · публичный реестр',
    'Certificate Search · crt.sh (best effort)': 'Поиск сертификатов · crt.sh (результаты могут быть неполными)',
    'CVE Lookup · NIST NVD': 'Поиск CVE · NIST NVD',
    'LOCAL FIRST': 'СНАЧАЛА ЛОКАЛЬНАЯ ОБРАБОТКА',
    'PUBLIC SOURCES · LOADING': 'ПУБЛИЧНЫЕ ИСТОЧНИКИ · ЗАГРУЗКА',
    'PUBLIC IOC SOURCES · URLHAUS + THREATFOX': 'ПУБЛИЧНЫЕ IOC-ИСТОЧНИКИ · URLHAUS + THREATFOX',
    'PUBLIC SOURCES · NIST NVD + CISA KEV': 'ПУБЛИЧНЫЕ ИСТОЧНИКИ · NIST NVD + CISA KEV',
    'CTF Challenges': 'CTF-задания',
    'System Status': 'Состояние системы',
    'All channels': 'Все каналы',
    'Email': 'Электронная почта',
    'Username': 'Имя пользователя',
    'Domain': 'Домен',
    'Account': 'Аккаунт',
    'Technical': 'Техническая проблема',
    'Security': 'Безопасность',
    'Suggestion': 'Предложение',
    'Report': 'Жалоба',
    'Appeal': 'Апелляция',
    'Organization': 'Организация',
    'File hash': 'Хеш файла',
    'Other': 'Другое',
    'Owner': 'Владелец',
    'SuperAdministrator': 'Суперадминистратор',
    'Admin': 'Администратор',
    'Moderator': 'Модератор',
    'Analyst': 'Аналитик',
    'Member': 'Участник',
    'Guest': 'Гость',
    'CoOwner': 'Совладелец',
    'Administrator': 'Администратор',
    'SecurityOfficer': 'Специалист безопасности',
    'SeniorModerator': 'Старший модератор',
    'SupportLead': 'Руководитель поддержки',
    'CommunityManager': 'Менеджер сообщества',
    'ContentManager': 'Менеджер контента',
    'AcademyManager': 'Руководитель академии',
    'Auditor': 'Аудитор',
    'SupportAgent': 'Специалист поддержки',
    'Instructor': 'Инструктор',
    'JuniorModerator': 'Младший модератор',
    'Recruit': 'Новобранец',
    'Intern': 'Стажёр',
    'Operator': 'Оператор',
    'Researcher': 'Исследователь',
    'Analyst': 'Аналитик',
    'SeniorAnalyst': 'Старший аналитик',
    'Professional': 'Специалист',
    'Specialist': 'Специалист',
    'Expert': 'Эксперт',
    'LeadExpert': 'Ведущий эксперт',
    'Master': 'Мастер',
    'EliteSpecialist': 'Элитный специалист',
    'Legend': 'Легенда ASTAT',
    'Ghost': 'Призрак',
    'Elite': 'Элита',
    'Phantom': 'Фантом',
    'ONLINE': 'В СЕТИ'
  });

  const translate = (value) => {
    if (Object.hasOwn(strings, value)) return strings[value];
    const windowsRelease = value.match(/^(Windows x64) · (.+) · Beta$/);
    if (windowsRelease) return `${windowsRelease[1]} · ${windowsRelease[2]} · Бета`;
    const windowsReleaseUpper = value.match(/^(WINDOWS x64) · (.+) · BETA$/);
    if (windowsReleaseUpper) return `${windowsReleaseUpper[1]} · ${windowsReleaseUpper[2]} · БЕТА`;
    return value;
  };
  const skipTags = new Set(['SCRIPT', 'STYLE', 'CODE', 'PRE', 'TEXTAREA']);
  const translateTextNode = (node) => {
    if (skipTags.has(node.parentElement?.tagName)) return;
    const raw = node.nodeValue ?? '';
    const key = raw.trim();
    if (!key || translate(key) === key) return;
    const start = raw.indexOf(key);
    if (node.parentElement?.tagName === 'OPTION' && !node.parentElement.hasAttribute('value')) {
      node.parentElement.value = key;
    }
    node.nodeValue = `${raw.slice(0, start)}${translate(key)}${raw.slice(start + key.length)}`;
  };

  const translateAttributes = (element) => {
    for (const attribute of ['placeholder', 'title', 'aria-label', 'alt']) {
      if (!element.hasAttribute(attribute)) continue;
      const value = element.getAttribute(attribute);
      if (value && translate(value) !== value) element.setAttribute(attribute, translate(value));
    }
  };

  const translateTree = (root) => {
    if (root.nodeType === 3) {
      translateTextNode(root);
      return;
    }
    if (root.nodeType !== 1 && root !== document.body) return;
    translateAttributes(root);
    for (const element of root.querySelectorAll?.('[placeholder], [title], [aria-label], img[alt]') ?? []) {
      translateAttributes(element);
    }
    const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT);
    let node;
    while ((node = walker.nextNode())) translateTextNode(node);
  };

  translateTree(document.body);
  const observer = new MutationObserver((records) => {
    for (const record of records) {
      if (record.type === 'characterData') translateTextNode(record.target);
      for (const added of record.addedNodes ?? []) translateTree(added);
    }
  });
  observer.observe(document.body, { childList: true, characterData: true, subtree: true });

  window.astatText = translate;
  window.astatRole = (role) => translate(role);
  const apiStatusMessages = Object.freeze({
    400: 'Проверьте введённые данные.',
    401: 'Сессия завершена. Войдите снова.',
    403: 'Недостаточно прав.',
    404: 'Запись не найдена.',
    408: 'Сервер не получил ответ вовремя (HTTP 408). Повторите позже.',
    429: 'Слишком много запросов. Попробуйте позже.',
    500: 'На сервере произошла ошибка (HTTP 500). Попробуйте позже.',
    502: 'Шлюз API временно недоступен (HTTP 502). Попробуйте позже.',
    503: 'API временно недоступен (HTTP 503). Попробуйте позже.',
    504: 'API не ответил вовремя (HTTP 504). Попробуйте позже.'
  });
  const apiValidationMessages = Object.freeze({
    'Provide a public DNS domain.': 'Укажите корректный публичный домен DNS.',
    'Укажите корректный публичный домен.': 'Укажите корректный публичный домен DNS.',
    'Укажите корректный публичный домен DNS.': 'Укажите корректный публичный домен DNS.',
    'Lookup JSON body is invalid or exceeds 4 KiB.': 'Тело JSON-запроса некорректно или превышает 4 КиБ.',
    'Тело JSON-запроса некорректно или превышает 4 КиБ.': 'Тело JSON-запроса некорректно или превышает 4 КиБ.'
  });
  window.astatApiError = async (response) => {
    if (response.status === 400) {
      try {
        const payload = await response.clone().json();
        if (typeof payload?.message === 'string' && Object.hasOwn(apiValidationMessages, payload.message)) {
          return apiValidationMessages[payload.message];
        }
      } catch { /* Fall back to the generic validation message. */ }
    }
    return apiStatusMessages[response.status] || `Ошибка запроса (${response.status}).`;
  };
  window.astatLocale = 'ru-RU';
  document.title = translate(document.title);
})();
