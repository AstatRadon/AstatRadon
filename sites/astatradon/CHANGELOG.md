## HYDRA — публичное описание сравнения

RU/EN страницы и документация описывают экспорт сравнения и проверку исходных оценок. Проверки публичных страниц прошли.

## 2026-12-29 · BLACK OPS

В исходниках Desktop добавлен просмотр хронологии SPECTRE с навигацией и доступными подписями. HYDRA проверяет формат импортируемых сценариев и отмену до чтения. Выпуск не установлен на production.

## ASTAT BLACK OPS — ASTAT Terminal: область локальной папки · 2026-12-24

## ASTAT BLACK OPS — ASTAT Terminal: потоковые пределы чтения · 2026-12-24

cat и SHA-256 теперь проверяют предел по фактически прочитанным байтам: 64 КиБ для текста и 100 МиБ для хеша. Чтение останавливается при превышении, а большие файлы не загружаются целиком в память.


## ASTAT BLACK OPS — ASTAT Terminal повторно проверяет корень лаборатории · 2026-12-24

ASTAT Terminal теперь перед каждой командой перепроверяет, что выбранная корневая папка существует и не стала ссылкой/reparse point после выбора. Если каталог исчез, выполнение команды отклоняется. Это уменьшает риск подмены корня между действиями, но не устраняет все возможные локальные гонки файловой системы и не доказывает владение каталогом.

Проверки: Release solution build — 0 предупреждений и ошибок; ServerChecks — 124; Desktop Smoke — 241, включая исчезнувший корень; все 12 доступных Website/site-tool regression scripts прошли; `git diff --check` прошёл. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-root-recheck-20261224-r10-win-x64.zip`: 151 009 522 байта, SHA-256 `A8B03E9C3C0F42F07B21A54A4B33BF3F9E03EFCF2AE6682C0AC2AFA39E20CEE9`; 825 элементов, один запускатель, один `files.tsv`, PDB нет; `--inspect` завершился с кодом 0. GitHub Quality [#1558](https://github.com/AstatRadon/AstatRadon/actions/runs/51502233653) успешно прошёл Windows Release/regression и PostgreSQL API-интеграцию. Обновлены публичные русская/английская страницы и документация в исходниках; production не развёртывался.

Команды ASTAT Terminal теперь разрешаются сервером только если SHA-256 выбранной локальной папки явно включён в утверждённый scope операции как `local-folder-sha256:<хеш>`. Desktop показывает токен и копирует его для внесения в scope. Сервер сравнивает точный токен под блокировкой операции и членства; несовпадающий токен не создаёт запись успешной авторизации. Путь, аргументы, содержимое файлов и вывод остаются локальными. Хеш связывает разрешение с путём, но не доказывает владение или содержимое папки.

Проверки: Release-сборка — 0 предупреждений и ошибок; ServerChecks — 124 проверки; Desktop Smoke — 240; все 78 Website/site-tool регрессий, public legal gate и синтаксис PostgreSQL-интеграционного скрипта прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-approved-scope-20261224-r9-win-x64.zip`: 151 009 457 байт, SHA-256 `F5D2197D81919574163A63636582F01497BEA9B88E0C42900D1AAD40F926F15A`; 825 элементов, один запускатель, один манифест, PDB нет; запускатель `--inspect` завершился с кодом 0. Локальный изолированный PostgreSQL fixture отсутствует, поэтому новый end-to-end кейс ожидает GitHub CI.  GitHub Quality [#1529](https://github.com/AstatRadon/AstatRadon/actions/runs/51497373281) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию, включая отказ ASTAT Terminal при отпечатке вне scope.

## ASTAT BLACK OPS — Подтверждённое происхождение YARA · 2026-12-24

Сверен текущий YARA 4.6.0 с официальным подписанным релизом VirusTotal `v4.6.0`. Архив Windows x64 `yara-4.6.0-2443-win64.zip` (2 238 893 байта) совпал с опубликованным SHA-256 `5E7124F173ED442458429AC0F79A4DB2C024CC183C595737D477A7575D81E6DC`. SHA-256 извлечённого `yara64.exe` совпал с уже включённым бинарным файлом: `6B4897B945F408080645EC06E2D2540F067A57A68D5E5830781CDC1D88FC41E2`. Это подтверждает соответствие файла именно этому релизу; проверки остальных зависимостей и условий полного пакета по-прежнему требуются. Публичные RU/EN BLACK OPS страницы и регрессия сайта обновлены. Проверена Release-сборка: 0 предупреждений и ошибок; ServerChecks — 124 успешных проверки, Desktop Smoke — 240, все 78 регрессий сайта прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-yara-provenance-20261224-r7-win-x64.zip`: 151 009 110 байт, SHA-256 `F9FAAF2EB0DE1C7079AEE6385A4EE1ABD6D93EE4560616A1E48CF4C95014F757`; 825 элементов, один запускатель, один манифест, один бинарный файл YARA, PDB нет. GitHub Quality [#1526](https://github.com/AstatRadon/AstatRadon/actions/runs/51491189010) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию.

## 2026-12-24 · ASTAT BLACK OPS: проверка параметров Tool Engine

Общий Tool Engine перед запуском проверяет обязательный ввод, лимит 2 000 000 символов, длину генерации байтов 1–65 536 и синтаксис Base64, Hex, двоичных/десятичных чисел, JSON и XML. Arsenal показывает понятную причину отказа и не запускает обработчик с некорректными данными. Это проверка формата, а не разрешённой сетевой области. Добавлены Smoke-проверки. Release-сборка прошла без предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 site-tool регрессий прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-tool-validation-20261224-r4-win-x64.zip`: 151,008,790 байт, SHA-256 `37871FC28968D78758D92587640488913DEBFAED8F4AF1E1B59FB58D70889B2C`; 825 элементов, один launcher и `files.tsv`, PDB нет; launcher `--inspect` завершился с кодом 0. GitHub Quality [#1520](https://github.com/AstatRadon/AstatRadon/actions/runs/51480054924) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию. Production не изменялся.

## 2026-12-23 · ASTAT Terminal: PostgreSQL-проверка серверной авторизации

## ASTAT BLACK OPS — Неизменяемость журнала операций · 2026-12-23

PostgreSQL запрещает прямые UPDATE, DELETE и TRUNCATE журнала аудита BLACK OPS; каскадное удаление вместе с операцией остаётся возможным. Полная API-интеграция проверяет запреты и сохранность записи. Production не менялся.
Полный API-интеграционный набор PostgreSQL проверяет авторизацию локальной команды по активному членству, `UseTools`, списку разрешённых команд и fingerprint папки, а также append-only аудит. Отдельно проверены отказы shell-команды, malformed fingerprint, неучастника и пользователя без `UseTools`. Live site не публиковался.

## 2026-12-23 · ASTAT BLACK OPS: CISA KEV для точного CPE

Публичные страницы на русском и английском описывают точную сверку CVE из NVD с CISA KEV и FIRST EPSS, отдельное согласие на три источника и пределы интерпретации. Отсутствие CVE в KEV не доказывает безопасность; обновлены регрессионные проверки. Live site не публиковался.

## 2026-12-23 · ASTAT SPECTRE: DNS поверх TCP

Добавлена обработка двухбайтового DNS length prefix, когда полное DNS-сообщение помещается в одном TCP-пакете. Сборка TCP-потоков не реализована.

## 2026-12-23 · ASTAT SPECTRE: выбранные поля приложений

Локальный анализ PCAP/PCAP-NG извлекает первый DNS question, HTTP method/Host и TLS ClientHello SNI только из доступного префикса пакета. Payload и другие HTTP-заголовки не сохраняются; TCP-потоки не собираются. Остальные ограничения модуля сохраняются.

## 2026-12-18 · Критические права только Owner · 0.5.0 overhaul

- Публикация официальных новостей и критические параметры платформы доступны только подтверждённому Owner; устаревшие назначения этих разрешений другим ролям больше не действуют.
- Сервер больше не поддерживает отдельный жёстко заданный список прав; авторизация опирается на общий каталог ролей в базе данных.
- При назначении роли сервер повторно проверяет права по заблокированному снимку ролей в той же транзакции.
- Создание, изменение и удаление пользовательских ролей сверяют полномочия и иерархию внутри транзакции.

## 2026-12-18 · Апелляции модерации · 0.5.0 overhaul

- Добавлен отдельный портал для пользователей с ограничениями: проверка активной санкции, подача апелляции и просмотр решения. Пароль и MFA проверяются сервером; общая сессия не создаётся, обращения ограничены по частоте.
- В Website Control Center добавлена очередь проверки апелляций с обязательным ответом. Решение проверяет сервер, записывается в аудит и при принятии снимает только актуальную санкцию, на которую подана апелляция. Добавлена additive-таблица PostgreSQL.
- Проверки: 60 Website, 77 ServerChecks, 154 Desktop Smoke; x64 Release-сборки API/Desktop без предупреждений и ошибок. Portable Desktop ZIP: 149,612,774 байт, 821 элемент, без PDB; SHA-256 `B22845A8F367FDBD05223A231E1FC714C9682BE0F63EAF707DF77380EF62FBC4`.
- Live PostgreSQL integration не выполнялась. Миграция не применялась к production; сайт и API не развёртывались.

## 2026-12-18 · Подробности событий Audit Center · 0.5.0 overhaul

- В Website к каждой строке аудита добавлено доступное диалоговое окно с результатом операции, категорией, инициатором, целью, причиной и значениями до/после.
- Website и API-статические файлы синхронизированы; gzip/Brotli проверены по исходным SHA-256, ключи кеша обновлены. Полный набор из 59 Website-проверок проходит. Production не изменялся.

## 2026-12-18 · Управление пользовательскими профессиональными статусами · 0.5.0 overhaul

- В Website и Desktop добавлены создание, изменение, удаление и история пользовательских статусов. Встроенные записи защищены от изменения; назначенные статусы нельзя удалить.
- Backend проверяет `ManageProfessionalStatuses`, валидирует формат `custom_` и записывает снимки до/после в аудит. Эти события доступны в центральном Audit Center.
- Все 59 Website-проверок, ServerChecks, Desktop Smoke и x64 Release-сборки прошли без предупреждений и ошибок. SHA-256 Windows x64 архива: `096B63F9C6D274BC3FF75CEBF3C6C8B4DD13A19D5745591729C23B2D8456BEA` (149,611,696 байт, 821 элемент, без PDB). Публичный сайт не менялся.

## 2026-12-18 · Каталог профессиональных статусов · 0.5.0 overhaul

- Общий каталог пополнен статусами для OSINT, тестирования на проникновение, цифровой криминалистики, анализа вредоносного ПО, reverse engineering, сетей, Red/Blue/Purple Team, bug bounty, преподавателей и подтверждённых экспертов.
- Профессиональные статусы остаются отдельными от административных ролей и не предоставляют разрешений.

## 2026-12-18 · Центр аудита · 0.5.0 overhaul

- Добавлены серверные поиск, фильтр действий и постраничная загрузка аудита. Desktop и Website показывают значения до/после для изменений ролей.
- Website экспортирует текущую страницу разрешённых результатов в CSV/JSON; CSV экранирует поля и блокирует формулы электронных таблиц.
- 58 Website-проверок, ServerChecks, Desktop Smoke и Release x64 прошли. Сайт и API production не изменялись.

## 2026-12-18 · Карточка пользователя админки · 0.5.0 overhaul

- Desktop и Website показывают карточку аккаунта с ролевой и профессиональной историей, разрешёнными сведениями о сессиях и состоянием MFA.
- Приватные заметки доступны только администраторам с `ManageAccounts`; они добавляются без редактирования и записываются в Audit Logs. Данные сессий не содержат токенов и IP.
- Для будущих изменений ролей сохраняются прежний и новый ключи. Добавлена безопасная additive-миграция.

## 2026-12-18 · Каталог пользователей админки · 0.5.0 overhaul

- Добавлены серверные фильтры по состоянию и роли, сортировка, страницы по 50 пользователей и точные счётчики результатов. Запросы проходят существующую проверку прав API; персональные ответы помечены `no-store`.
- Файлы Control Center синхронизированы между сайтом и API; gzip/Brotli варианты проверены.

## 2026-12-15 · Реакции и закладки форума · 0.5.0 overhaul

- Добавлены личные закладки тем, фильтр сохранённых тем, просмотры с подсчётом уникальных аккаунтов и реакции из разрешённого набора эмодзи. Функции доступны в Desktop, Website и общем API.
- Персональные списки тем и ответов явно запрещено кэшировать; PostgreSQL-интеграция проверяет заголовки и сохранение состояния аккаунтов.

## 2026-12-14 · Подсказка изолированной CTF-лаборатории

- Убрана готовая классификация из подсказки: она направляет сравнить число уникальных аккаунтов и отпечатков. Канонический и legacy-каталоги совпадают.
- Все Website/Control Center regressions, Desktop Smoke, ServerChecks и Release-сборка прошли. Производственный сайт и API не менялись.

## 2026-12-11 · Исправление мобильного Nexus · 0.5.0 overhaul

- На экранах до 800 px сетка Nexus теперь имеет минимальную ширину колонки 0 и сжимает панели, фильтры и поле сообщения, устраняя горизонтальную прокрутку всей страницы.
- Все 32 Website regression checks, Release build, ServerChecks, Desktop Smoke и изолированная Community API/PostgreSQL интеграция прошли. На Chrome шириной 500 px `document.scrollWidth` совпал с `clientWidth`.
- Статический Website опубликован как `site-20261211-nexus-mobile-r1`; root-only snapshot и rollback target сохранены. API/package/manifest не менялись; live API остаётся `ready`, restart count — 0.
## 2026-12-10 · Доступность истории состояния · уточнение r2

- Вынесено короткое сообщение о загрузке истории в отдельную live-region. Список подробных дневных значений не объявляется целиком при загрузке, но доступен для навигации с подписями даты, состояния и числа проверок.
- Опубликован финальный статический релиз `/srv/astatradon/releases/site-20261210-health-history-a11y-r2/root`; r1 сохранён как непосредственный откат, прежняя версия сайта также сохранена.
- Все Website и Control Center регрессионные проверки и публичный HTTP smoke прошли; манифест выпуска и API не изменялись.

## 2026-12-10 · Доступность истории состояния · 0.5.0 overhaul

- Добавлены подписи для скринридеров к каждому дневному состоянию API, а также роли списка и элементов списка; версии обновлённого `status.js` задан cache key.
- Изменение опубликовано как статический сайт `/srv/astatradon/releases/site-20261210-health-history-a11y-r1/root`. Предыдущий каталог сохранён для атомарного отката; API, манифест загрузок и данные не менялись.
- Все Website и Control Center регрессионные проверки прошли; 13 публичных страниц, `/health`, `/api/health`, `/api/releases` и манифест загрузки вернули HTTP 200.
- Первая версия r1 заменена уточнённой r2 после проверки live-region; актуальный релиз и ссылка отката указаны выше.

## 2026-12-06 · Русская локализация публичных страниц · 0.5.0 overhaul

- Переведены оставшиеся смешанные русско-английские подписи и пояснения на 15 публичных страницах. Названия стандартов и сервисов, API-ключи и программные идентификаторы сохранены.
- Общий словарь синхронизирован с API static bundle; на всех 15 страницах обновлён ключ его кеша. Добавлена проверка, требующая переводить либо явно утверждать смешанный текст.
- Опубликована immutable site release `site-20261206-public-copy-r1`; предыдущая версия сохранена для отката. Каталог API и публичный манифест загрузки не менялись.
- Все 21 Website regression checks прошли; 15 публичных страниц, словарь и API health вернули HTTP 200/`ready`.
- Candidate Website archive SHA-256: `7A05EBB7ED77AA8E4E9BE23A27D46C33084612AD5737718FDBDE762679CF0939`; он сохраняет публичный Desktop пакет 0.5.0 Beta r10e без изменений.

## 2026-12-06 · Academy progress lookup visibility · 0.5.0 overhaul

- AcademyManager and Instructor can manage the Academy catalog but do not see the Owner-only cross-account progress lookup. The server still rejects that route with 403; the client cache key was advanced to r2.
- Published immutable site `site-20261206-role-capabilities-r2`; API r1 remains active. Root-only snapshot and rollback path are documented in `docs/SITE_DEPLOYMENT.md`.
- Full isolated API/PostgreSQL integration, all 22 Website checks, Desktop Smoke, and ServerChecks passed. Public routes returned 200 and API health remained `ready`.
## 2026-12-06 · Delegated News and Academy access · 0.5.0 overhaul

- News and Academy UI actions now follow the server-computed capabilities; ContentManager can manage news and AcademyManager can manage the course catalog. The API enforces the matching `PublishNews` and `ManageAcademy` permissions.
- Published immutable site `site-20261206-role-capabilities-r1` and API `api-20261206-role-capabilities-r1`. The site and API update is reversible through the prior immutable targets; the root-only recovery snapshot and checksums are recorded in `docs/SITE_DEPLOYMENT.md`.
- Isolated API/PostgreSQL integration, all 21 Website regression scripts, API Release build, Desktop Smoke, and ServerChecks passed. Public homepage, Control Center, Workspace, versioned scripts, and API health returned HTTP 200/`ready`.
- Desktop release and public download manifest were not changed. Full 0.5.0 paired release acceptance remains open.
## 2026-12-01 · Workspace certificate intelligence compatibility · 0.5.0 overhaul

- Live production certificate API currently rejects POST with HTTP 405 while its same-origin GET route responds (invalid-domain probe: HTTP 400). The Workspace now retries only certificate lookup through same-origin GET after POST 405; other operations and errors are unchanged.
- GitHub PR #23 was merged to main as `d1ee6c47879e7d350327ada328f5387d4321414a`. It restores the corrupted main-branch `website/tools/tools.js`, restores the missing Workspace certificate catalog handler, and applies the bounded compatibility fallback. `Test-IntelRouting.cjs`, JavaScript syntax checks, and `git diff --check` passed.
- Site candidate `AstatRadon-Website-0.5.0-cert405-r1-candidate.zip`: 148,449,765 bytes; SHA-256 `9A19F3EEB4322EEEC50271FE3061601A60D1CCCEEE8AC6326B5EAF53BC514653`. Its 12 release chunks match the Desktop archive in size and hash.
- Release verification also passed: `dotnet build AstatRadon.sln -c Release --no-restore` (0 warnings/errors), Desktop smoke suite, and ServerChecks (TOTP protection/role policy/authentication failure paths). Candidate only; production was not changed. Deployment remains gated on locating the SSH private-key file, checking candidate-wide live API compatibility, and taking a fresh recovery snapshot.
## 2026-12-01 · Platform Overhaul 0.5.0 local candidate

- Updated the public website source version and download manifest to the matching 0.5.0 Desktop candidate. Candidate build output is isolated under `artifacts/`; maintained `src/` and the existing `dist/` are not overwritten.
- Added and checked the Russian dynamic display resource, Workspace Evidence Vault, investigation notebook, and Web Configuration Audit. All five website behavior checks pass; all 23 JavaScript source files pass `node --check`.
- Website archive SHA-256 `036A2798742F3E603B87B4A534BF5D14B31124E55E7D168357FC63CCFC5A1D17`; Desktop archive SHA-256 `C240E12929F9B87A459ABBD438A903D5CAD8D423079A09B7EE3F14C378DA9C21`.
- Local candidate only; it is not the active public site. Full end-to-end/API compatibility, UI and DPI review, and release acceptance remain open.
# Website changelog

## 2026-12-02 · Control Center form controls · 0.5.0 overhaul

- Styled native form controls and keyboard focus rings consistently, including dynamically-created channel and moderation selectors. Updated the maintained `src/` stylesheet; the current `dist/` snapshot remains preserved.
- GitHub PR #27 was merged as `db1c4e111b883e6a6d5451131e1505f9654e85ad`. The main site now serves CSS SHA-256 `D33578DDB048F49944AD63DEC44F36829D7508481A46768C2EE5531CFD70CD99` from the immutable release `/srv/astatradon/releases/site-20261202-control-css-r1/root`.
- HTTPS checks passed for the homepage, Workspace, Control Center, stylesheet, and API health. Only the stylesheet changed; the prior release remains the rollback target and a root-only copy is at `/srv/astatradon/backups/site-control-css-20261202-r1`.

## 2026-12-01 · ASTAT Rank localization · 0.5.0 candidate

- Added centralized Russian labels for all twelve server-provided progression ranks, including the new Intern, Researcher, Senior Analyst, Expert, Lead Expert, Master, and Elite Specialist keys. API rank keys remain unchanged.
- Website localization runtime and all 15 page entry points pass; production was not changed.

## 2026-11-30 · Planned maintenance in System Status · 0.4.63 local candidate

- Public Status separates future, unresolved Maintenance entries into a chronological planned-work list and keeps current/recent records in the incident journal. The Owner Control Center identifies upcoming entries and allows audited cancellation through the existing resolution route.
- Desktop/API SHA-256 `EE7EA7CCF782F34B4782FB6DB356EE5B3694D16F18EDC95F90BC9AD60C5E2E59`; Website candidate SHA-256 `A205C2BA193F33C05C79DA92868733AA263557DD002297906E83BF2A4B45A386`; final server-preparation ZIP SHA-256 `D104BB4DC44F6554868604E4A79F20126314876CADA6AEFC69F6E02C2E74B48B`.
- Local candidate only; no migration, tests, runtime verification or production changes.

## 2026-11-30 · Unified public IP validation · 0.4.62 local candidate

- Website RIPEstat IPv6 parsing rejects non-global/special-purpose ranges and zone identifiers. The API applies the corresponding RDAP restrictions; Desktop now shares those filters and also rejects `192.88.99.0/24`.
- Desktop/API SHA-256 `BA49707331072501C9040C5BC627D940913F17AAB9850B84056A5B074FCFCA8D`; Website candidate SHA-256 `C2309DBBA8A8A1D879B3B9A537710E8E4BDC444581753220CF43E87264BF549C`; server-preparation ZIP SHA-256 `23F6F47F54645B65CFAAD77936ACAF7AA4E8443AF7E977D7FC63E8024A2DD67A`.
- Local candidate only; no tests, runtime verification or production changes.

## 2026-11-30 · RIPEstat IPv6 range validation · 0.4.61 local candidate

- RIPEstat IP Intelligence now parses IPv6 input before querying and rejects non-global and special-purpose ranges, including documentation, benchmarking, Teredo, 6to4 and `3fff::/20`.
- Website candidate SHA-256 `B4770F8130C231A39E2B7884477E57EF3AE7F65C653F4CDED0BA1F90FA7F6829`; Desktop/API archive SHA-256 `4DA6BCADB387856ECC648C404954A522CABB75A456D070E4F210DB94D07E2F47`; server-preparation ZIP SHA-256 `FDE11E46C38FAF03D2CDFCCF89EC7C18A54DCAB3B8A59D60B272594A0CF04F6B`.
- The range handling follows the [IANA IPv6 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv6-special-registry/iana-ipv6-special-registry.xhtml). Local candidate only; no runtime verification or production change.

## 2026-11-30 · RDAP country map URL validation hardening · 0.4.60 local candidate

- Rebuilt from the hardened API candidate. IANA bootstrap URLs reject credentials, query strings and fragments; RDAP redirects are limited to HTTPS hosts in the selected IANA bootstrap and reject userinfo.
- Website candidate SHA-256 `701C1A0CD50B476D41E0D23115C0306CF2705E425CD71F29B5F78DAD60C9F8EC`; Desktop/API archive SHA-256 `F549877F1F0F1FFAC82879D17D2BF4709173ABF7002DD7CBE199593E5B4D9235`; final server-preparation ZIP SHA-256 `855912C26B5BE8A53F5CA086447BEE1E8979500E2BEB467AC75A3CA39BCFA30D`.
- Candidates are local only. No runtime verification or production change.

## 2026-11-30 · Consent-based RDAP registration-country map · 0.4.59 local candidate

- Added an explicit-consent form for public IP registration-country lookup. The backend selects an authoritative RIR via IANA bootstrap, limits responses and redirects, and returns country code plus RDAP source URL without RDAP contacts.
- A Natural Earth country label point is shown only for a valid registered country. The UI states this is registry country, not exact host or actor location. No marker is produced when RDAP or the cartographic label is unavailable.
- Updated the map generator to produce the country-label JSON from the Natural Earth DBF alongside the SVG basemap.
- Website candidate SHA-256 `BC8368DF160715DF84E5322E7FD6B4292DE9522D5316E3F30ED98B86D39AA76E`; Desktop/API archive SHA-256 `607929F17181BAEBB41338CD6D5E406F57BD7E3DC165E9249375A56F6FF3B0C1`; server-preparation ZIP SHA-256 `5773F29573BBA717063E577B387122D04243871EAD867C5107A3BCC855D3686F`.
- API compiled and candidates packaged; no tests, browser screen, runtime RDAP verification or production change.


## 2026-11-29 · Intelligence World Map foundation · 0.4.58 local candidate

- Added a responsive Natural Earth country-outline map to the Intelligence page, with bounded zoom controls, keyboard-accessible observation markers and a detail card.
- Markers are rendered only when a server response includes valid coordinates and an HTTPS provenance reference. Current CISA KEV, NIST NVD, URLhaus and ThreatFox responses contain no geolocation, so the page says so and shows no fabricated points.
- Map labels explicitly describe infrastructure coordinates and do not attribute them to a threat actor. Added a small built-in Node generator for the map SVG; it uses only Node standard-library modules.
- Source data: Natural Earth Admin-0 Countries, 1:110m, v5.1.1; public-domain source: https://www.naturalearthdata.com/downloads/110m-cultural-vectors/.
- Website candidate `AstatRadon-Website-0.4.58-candidate.zip` SHA-256 `1AEB51472083D6BBB8E6C55958D648DCED705AEA4979230BAADB41B34332F090`; it references Desktop/API 0.4.58 SHA-256 `7393F78A38FF614DAAB6846659744C367CAE7FE1C3EFEFE44FDBDB90C7B5D82E`.
- Candidate only. No browser screen, test suite, database migration or production deployment was run.

## 0.4.64 · Scheduled maintenance health overlay · local candidate

- Public System Status now shows active scheduled work in the affected component status while preserving an actual Outage. Future planned work remains separate from the incident journal; Owner cancellations are audited.
- Website candidate SHA-256 `7F27F7BAEE1BC3B879FC55DBC329AF5C0FE58382394603FFA8FC0DF531390EA3`; matching Desktop/API SHA-256 `15AAB975B39739DA31B9D17419FA2539FD45B68548A6402293E8AA98FD45D6D3`; server-preparation ZIP SHA-256 `3199D7A3788DB60C19E7517C9286BE0EDEFDBC5560C946561D9E2C32AFCF8FD6`.
- Candidate only; no runtime verification or production changes.


## 0.4.65 · Native status and roadmap companion · local candidate

- Matching Desktop candidate now consumes the existing public Roadmap and System Status APIs, sharing website data without adding backend routes.
- Website candidate SHA-256 `BAC22AF253E9EECD022AB47B5A15A687CD7E53A12F098EEBDE1D4A4348A7AB49`; Desktop/API SHA-256 `273E58382417EA062EDDB90B02148D3DDE5BBA0476F332A5E9DB8476F13C0F8A`; server-preparation ZIP SHA-256 `66CCFC9BF8E82E6140124BD64CD765C78A1E5338C3EC371E9400AE7EB60438DF`.
- Local candidate only; no runtime verification or production changes.


## 0.4.66 · Desktop System Status history · local candidate

- Matching Desktop candidate now consumes the existing health history route and presents recent saved measurements explicitly as samples.
- Website candidate SHA-256 `71DA59EF33DA6AC8A3B25DE0EB2B54A3AFC056930F2590472F67C5433944D1F0`; Desktop/API SHA-256 `6B508F1E96F305162515FA72ABF3CF9E0BD85EBEAB4437C6E96E52D719D18455`; server-preparation ZIP SHA-256 `5A6A100DAD591E41881DD542A6E58C32A7AC4FD81E9FF285E87A0473F3B6CA35`.
- Local candidate only; no runtime verification or production changes.


## 0.4.67 · Public Desktop route alignment · local candidate

- Matching native Desktop now consumes this site's public Roadmap and System Status APIs without a sign-in session through a validated HTTPS request path.
- Website candidate SHA-256 `F2C7401418351571CF3CCDD05706028FFA3A446EB4C33EC09535345346B4E129`; Desktop/API SHA-256 `0EB7AE64A021606EFFC751BCC9D764BBEAFA106CEF733D640CDAAE736D6129CC`; server-preparation ZIP SHA-256 `C82E8628238DFAB0AB8861F52B25B9787A4B93D1BF7B8455A1DB8B48D07D5BFE`.
- Local candidate only; no runtime verification or production changes.


## 0.4.68 · Native Intelligence Map companion · local candidate

- The Windows Desktop candidate now consumes the website's existing public CVE/KEV and IOC endpoints and the same RDAP registration-country path. Consent and provenance are displayed; geodata is not attributed to threat actors.
- Website candidate SHA-256 `B16EA18E704BBB7E05ED07AD9D38179D37630ACEA5ADCC4E1D9C1BDBD925F88E`; Desktop/API SHA-256 `35938DDC35E61095A1810CEE6E434CCE12459B292820A7744566D70DA32254BB`; server-preparation ZIP SHA-256 `26051BEFB03E19B1C0E9ED0C39F5436D7F038A326275E1EDB3E792FC2603E91A`.
- Candidate packages are local only; no runtime verification or production changes.


## 0.4.69 · Intelligence source provenance · local candidate

- Desktop companion now surfaces validated NVD/CISA HTTPS references and the full RDAP source URL; absent severity is explicit.
- Website candidate SHA-256 `012D67521EADF6EBE6CA66D0ED9ED0E965BCA3566628AEA16FBDB4E7082D2268`; Desktop/API SHA-256 `A2A94F55614F90DF516FCB965FEC391943C352AFA594DCC00C8DFDDB705B8714`; server-preparation ZIP SHA-256 `2DCAA51D14075B1FE4510F2A5CF1DDBCAE9ADD8A7ABA9DA5013EF34EA49E3C54`.
- Local candidates only; no runtime verification or production changes.


## 0.4.70 · Native intelligence filtering · local candidate

- Matching Desktop includes dynamic IOC type filtering from provider data and shows NVD/CISA feed timestamps from API metadata.
- Website candidate SHA-256 `8C910DB1B93309562C572D4E683F69A1D1CF2F220F01450E0D9E650A7B0323DB`; Desktop/API SHA-256 `B8B9E1DC53016D3B8D2D424BB84CB7B375F4F5252592766836D45C4BDC077783`; server-preparation ZIP SHA-256 `57B4880CF55B603579A35BFACE458B77835BEDF50BBD7C2838725B7DB5F6B286`.
- Candidate only; no runtime verification or production changes.


## 0.4.71 · Intelligence feed filters and timestamps · local candidate

- Website IOC cards now filter by returned type; NVD/CISA display API-reported update times.
- Website candidate SHA-256 `CAAD04577B2CA77084CA753B6CBE6106B12FF2CC376A3CAC30946CD0F3BA7D99`; Desktop/API SHA-256 `B254D4612CA9697C8E0CF6A2D075189705E732885550140001093F320426534B`; server-preparation ZIP SHA-256 `2EF9BA7745E8AB4C0398D6BB84F4B7EBA7E27BEC619E17377973EB4089B73C1A`.
- Local candidate only; no runtime verification or production changes.


## 0.4.72 · URLhaus IOC card fix · local candidate

- Intelligence now renders real URLhaus top-level record fields and accurate match count while preserving ThreatFox array handling and type filters.
- Website candidate SHA-256 `A4341DC55C123541BFA2B8812DB565B10A5A229071997E59BFEE1CA9CE7D3324`; Desktop/API SHA-256 `D7B96FF367CE8037E63CF6B28DC9ABE80C453790551DFD4A936E19DA304C5454`; server-preparation ZIP SHA-256 `741015F7CD9229221B024ED5CDB660BDC92BC48138EF381D3B79B113AA1FB4A4`.
- Local candidate only; no runtime verification or production changes.


## 0.4.73 · Shared IOC type filter · local candidate

- The selected IOC threat type now filters both result cards and verified geo-observations on the map.
- Website candidate SHA-256 `88358C0134EA5FBE5A70132DECA93524E9CE7F723ECC9D0563763BA9E4ECC590`; Desktop/API SHA-256 `59F55AFF5642785BA667E940273056B5133ED5FC3DD430B87686F86F4844E4FC`; server-preparation ZIP SHA-256 `5045E79A28E8E5F119F5CEEDCF3C474DAB0A73A573117D77312A540918B482F0`.
- Local candidate only; no runtime verification or production changes.


## 0.4.74 · Clear previous IOC map results · local candidate

- Starting an IOC lookup clears old markers and active type filter so previous results are not displayed during a new or failed request.
- Website candidate SHA-256 `9AF62BEC1EC30655959CEC6CB699A403B985F4A6E97F04447F68DC96EEFC9DDC`; Desktop/API SHA-256 `D9DA47D52A8F2C0291E9BE26CD4AE126D3586CE168E4EA6A5AD861006BBEB1BF`; server-preparation ZIP SHA-256 `DC80C94373A27023333C2296A6084A647517C2CD76663A6C8E4DD70C01F69AD2`.
- Local candidate only; no runtime verification or production changes.


## 0.4.79 · Shared intelligence API

- Website tools and browser Workspace route DNS, RIPE IP and ASN, and domain RDAP through the shared backend. User lookups are validated and use server-side throttling and caching. Candidate packages remain local and are not deployed.


## 0.4.80 · Shared DNS record types

- Website tools and Workspace request A/AAAA/CNAME/MX/NS/TXT through the shared API. Production remains untouched and runtime checks were not run.


## 0.4.81 · Desktop Arsenal catalog update

- Website release metadata now points to the matching 0.4.81 Desktop/API candidate. The native Arsenal received category colors and tool descriptions; the website package itself has no production changes.


## 0.4.82 · Private intelligence request payloads

- Browser DNS and IP lookup requests use JSON POST bodies through the shared API to keep lookup values out of URL logs.


## 2026-12-01 · Workspace Web Configuration Audit · 0.5.0 local candidate

- Replaced the placeholder with a local-only analyzer for pasted HTTP headers or JSON. It reports common header gaps, limited CSP checks, credentialed wildcard CORS, cookie flags, duplicate headers, and risky `unsafe-url` referrer policy.
- Parser limits: 64 KiB input, 200 header values, and 8192 characters per value. The UI explains it does not fetch the target and is not a full live-site security audit.
- `tools/test-web-config-audit.cjs` passes parser, finding, bounds, catalog/script order, and no-network checks. Browser visual QA remains open.

## 2026-12-01 · Password reset usability · 0.5.0 Beta candidate

- Added accessible show/hide control and local 8–256 character guidance to the reset password page. The page ships with the website candidate and remains synchronized with the API static source. Website ZIP SHA-256 `65D1230CD8F9065F52624DCC65C9848CD03FC61ACC2F3B68CCB77F55D3F1405F`; published to `/srv/astatradon/releases/site-20261201-reset-pass-ui-r1/root`.


## 2026-12-01 · Website localization inventory

- The public-entry localization guard now tracks the exact inventory of 15 website pages, including `/reset/`. The reset form loads the shared Russian locale resource. All five website regression scripts pass.
- Candidate and deployment: `AstatRadon-Website-0.5.0-candidate.zip`, SHA-256 `524BADC862C6981F90603457B689FE868CEE68FEFA86CCB0E00DFF2C45D0CF5E`; active at `/srv/astatradon/releases/site-20261201-reset-localization-r1` with an atomic symlink switch and root-only rollback archive.

## 2026-12-01 · Reset localization load-order correction

- The reset page loads the shared locale resource with `defer`; the regression check verifies DOM availability before translation. All five website test scripts pass.
- Website 0.5.0 candidate SHA-256 `1746D911984524835806A9FAA9100ED92E9BDD289DECEE183484B4AAEA2DE919`; 65 files verified before the release switch. Active release is `/srv/astatradon/releases/site-20261201-reset-localization-r2`; prior release and Nginx configuration checksums are saved in `/srv/astatradon/backups/site-deploy-20261201-localization2`.
## 2026-12-02 · Certificate lookup compatibility · 0.5.0 Beta

- Workspace keeps certificate lookup on the shared API JSON POST. It retries the same-origin legacy GET only when that POST returns HTTP 405, matching the active production API. No external third-party fallback was added.
- Rebuilt the local website candidate with 12 chunks matching the current Desktop package. `test-intel-routing.cjs` and the four other website behavior checks pass. Candidate SHA-256: `9A19F3EEB4322EEEC50271FE3061601A60D1CCCEEE8AC6326B5EAF53BC514653`. Production activation remains pending compatibility and recovery verification.


## 2026-12-01 · ASTAT Rank progression · 0.5.0 candidate

- Added Russian website labels for all twelve server-provided progression ranks, including legacy rank keys for accounts with older data.
- Localization tests pass. Website candidate SHA-256: `8854488BAB8BC8DC4D8E9A2FEE6DA0CBB315B485A3E03FD5E819320BB7687482`; production was not changed.

## 2026-12-09 · Safer Website DOM rendering · 0.5.0 overhaul

- Admin search loading and error messages, investigation-map reset content, and public-tool select options are now built as DOM text nodes rather than HTML strings.
- Added `tools/test-safe-dom-rendering.cjs` to prevent dynamic API/error content from reaching HTML parsing sinks.
- Published the static Website update as immutable release `site-20261209-safe-dom-r1`; the prior site release remains available through its rollback link. API, account database, download manifest, and desktop packages were untouched.

## 2026-12-22 · BLACK OPS offline Exploit Laboratory exercise · 0.5.0 experiment

- Academy CTF adds a synthetic offline exercise for software-version applicability. No real vendor/CVE, code execution, or network target is involved; answer and XP are server-validated.
- RU/EN BLACK OPS catalogues now describe Exploit Laboratory as partial and explicitly list VM snapshots and restore as unavailable.
- Release build (0 warnings/errors), ServerChecks, Desktop Smoke, and 11 Website/tool regressions passed. PostgreSQL integration could not start because this checkout has no `.tools/services/local-pg.xml`.

## 2026-12-22 · BLACK OPS Reverse Engineering Lab · 0.5.0 experiment

- Desktop File Inspector adds local bounded PE/ELF static inspection for files up to 16 MiB: architecture, PE COFF timestamp/type/subsystem, ELF type/entry point, sections, PE imports, ELF dynamic-library names, and up to 40 initial printable strings. Files are not executed or uploaded.
- Windows Authenticode is checked against local Windows policy without network certificate retrieval; revocation status is not checked. Certificate-table presence alone is not a trust verdict. ELF signature verification, deeper metadata extraction, disassembly, and additional formats remain unavailable. RU/EN BLACK OPS website and GitHub catalogues mark the module partial.
- Release build (0 warnings/errors), ServerChecks, Desktop Smoke with synthetic PE/ELF and malformed-header fixtures plus unsigned-content and locally signed application Authenticode checks, and 11 Website/tool regressions passed. PostgreSQL integration could not start because `.tools/services/local-pg.xml` is absent from this checkout.
## 2026-12-23 · ASTAT SPECTRE: IPv6 extension headers

PCAP/PCAP-NG summaries now follow up to eight supported IPv6 extension headers within a 256-byte bound. Non-initial fragments are skipped because they do not carry a complete transport header. The parser still does not reassemble TCP streams or retain packet payload.

## 2026-12-23 · ASTAT SPECTRE: declared IP packet boundaries

IPv4/IPv6 transport and selected application-header parsing is now bounded to each IP packet's declared length. Short declared lengths and zero-payload IPv6 packets are skipped; IPv6 jumbograms are not supported. No payload retention or TCP reassembly was added.
## 2026-12-23 · ASTAT SPECTRE: проверка транспортных заголовков

Сводка проверяет минимальную длину UDP-заголовка/датаграммы и полный TCP-заголовок с допустимым data offset. Повреждённые или неполные транспортные заголовки не учитываются в счётчиках соединений.

## 2026-12-23 · BLACK OPS Vulnerability Hunter: EPSS-контекст

Точный CPE-запрос дополнен вероятностями FIRST EPSS для ограниченного списка CVE из NVD. Согласие называет оба внешних источника; EPSS явно обозначен контекстом приоритизации, а результат сохраняется только как гипотеза.

## 2026-12-23 · ASTAT SHADOW: снимки Certificate Transparency

Добавлены снимки публичных записей crt.sh только по запросу и после отдельного подтверждения. Допускается только точный домен из области активной операции. Записи ограничены, хранятся с временем и SHA-256; снимки DNS и CT видны в общей истории операции. Изменения попадают в аудит и создают уведомления подходящим участникам с MFA. Фоновый мониторинг не реализован.

## 2026-12-23 · ASTAT SHADOW: Certificate Transparency snapshots

Added explicitly confirmed, on-demand crt.sh snapshots for an exact domain in an active operation scope. Results are bounded and stored with observation time and SHA-256 in the shared DNS/CT history. Changes are audited and notify eligible MFA-enabled members. Background monitoring is not implemented.
## 2026-12-23 · ASTAT SPECTRE: фильтр протокола PCAP

Фильтры TCP, UDP, ICMPv4 или ICMPv6, точного IP-адреса и/или порта применяются во время локального сканирования PCAP/PCAP-NG и ограничивают все сводки; число пакетов в исходном файле показывается отдельно. Графики и сборка TCP-потоков остаются вне реализации.


## 2026-12-23 · ASTAT SPECTRE: уточнение фильтра адреса и порта

Desktop позволяет сочетать выбор протокола с точным IPv4/IPv6 адресом и портом. Адрес и порт должны совпадать у одной стороны пакета; активные критерии отображаются в отчёте.

## 2026-12-23 · ASTAT CERBERUS: Windows Sandbox profile

CERBERUS locally prepares a SHA-256-verified sample copy and a Windows Sandbox profile with network and host redirections disabled and a read-only mount. The application does not launch the sample or Sandbox. Dynamic monitoring and VM snapshots are not implemented.

## 2026-12-23 · ASTAT HYDRA: directed defensive tabletop graph

The local tabletop now shows a directed graph of three synthetic MITRE ATT&CK discussion steps and ranks manually marked detection gaps. It does not assess real systems or telemetry. Multi-scenario authoring and real-environment impact analysis are not implemented.
 Release solution build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and `git diff --check` passed. No PostgreSQL integration test applies to this local-only change.

## 2026-12-23 · ASTAT NEMESIS: координация реагирования

Добавлен lead-only серверный шаблон из пяти аудируемых задач для подготовки и независимого согласования реагирования. Он не изолирует системы, не блокирует индикаторы, не собирает endpoint-данные и не отправляет материалы автоматически; интеграции с управляемой инфраструктурой пока нет.
 Локальные Release, Desktop Smoke, ServerChecks и все 78 сайт-регрессий прошли; серверная PostgreSQL-интеграция проверяется в GitHub CI.
## Public status audit · 2026-12-23

Corrected the BLACK OPS public catalog to reflect on-demand Certificate Transparency in ASTAT SHADOW and clarified that “Partial” means only listed capabilities are present. README history now describes current BLACK OPS access and experimental modules accurately, including the limited HYDRA, CERBERUS, and NEMESIS implementations. No capability or deployment changed.

## ASTAT BLACK OPS — ASTAT CERBERUS guest-only monitoring · 2026-12-23

Добавлен ограниченный гостевой наблюдатель в профиль Windows Sandbox: до 512 процессов, до 256 файлов верхнего уровня каждой из четырёх папок и четыре ключа Run/RunOnce; до 5 минут или 10 000 событий. Запуск копии требует точного ввода `RUN` внутри Sandbox. Отчёт остаётся внутри гостя и удаляется при закрытии. Непрерывный полный монитор и VM snapshots отсутствуют. Release-сборка, Smoke, ServerChecks и все 12 Website регрессий прошли; portable x64 archive r2 — 150 982 006 байт, содержит 825 элементов, launcher и manifest, без PDB; SHA-256 `EAA19146240C9CE6E62A48EB13C9B228B288B6354C35A8EB031F6C2DAB39A267`. Production не менялся.

## ASTAT BLACK OPS — CERBERUS Sandbox availability disclosure · 2026-12-23

Desktop checks for `WindowsSandbox.exe` and warns when the current computer cannot open the profile; a profile can still be prepared for another compatible computer. On the checked Windows 10 Pro 22H2 build 19045, the executable is absent and DISM does not recognize `Containers-DisposableClientVM`, so no local end-to-end Sandbox run is claimed. Release build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 Website regression scripts, and `git diff --check` passed. Full continuous monitoring and VM snapshots remain open; production was unchanged.

## ASTAT BLACK OPS — ASTAT Terminal: локальная read-only консоль · 2026-12-23

В BLACK OPS добавлена локальная консоль для одной выбранной лабораторной папки. Набор фиксирован: `help`, `pwd`, `ls`, просмотр UTF-8-файла до 64 КиБ и SHA-256 файла до 100 МиБ. Shell, запуск процессов, изменение файлов, сеть и удалённые серверы не поддерживаются; выход из выбранной области и переходы по ссылкам отвергаются. Журнал в памяти текущей страницы хранит до 100 команд и размер вывода, но не содержимое. Release build без предупреждений и ошибок; Desktop Smoke проверил рабочие команды, хеш, отказ traversal и shell, границы журнала и подключение UI. Production и live-сайт не менялись.

## ASTAT BLACK OPS — ASTAT Terminal: серверная проверка перед командами · 2026-12-23

Каждая поддерживаемая команда теперь требует повторной серверной проверки `UseTools`, активного членства и состояния операции. Проверка удерживает shared row lock операции и участника до аудита; закрытие операции и отзыв доступа не могут проскочить между проверкой и записью события. Серверный журнал хранит только ключ команды и SHA-256 отпечаток выбранной папки; путь, аргументы, файлы и локальный вывод остаются на устройстве. Документация прямо отмечает, что сервер пока не проверяет связь локальной папки с текстовым scope операции. Release build без ошибок и предупреждений; проверки ServerChecks и Desktop Smoke подтверждают контракт маршрута и запрет запуска локальной команды при отказе сервера. Production не менялся.

## 2026-12-23 · ASTAT Terminal: конкурентный отзыв UseTools

PostgreSQL-интеграция проверяет ожидание запроса во время транзакции отзыва разрешения, ответ 403 после commit и отсутствие новой успешной записи аудита. Полный API-интеграционный набор прошёл; live site не публиковался.

## 2026-12-23 · Target Matrix: изоляция review сущностей

PostgreSQL-интеграция проверяет, что участник операции A не может принять ожидающую review-сущность операции B через URL операции A: сервер возвращает 403, состояние сущности не меняется. Полный API-интеграционный набор прошёл; live site не публиковался.

## 2026-12-23 · Attack Surface: cross-operation object binding

An exact-version technology CPE owned by operation A is tested through operation B's URL by a lead belonging to both operations. Patch, revision-history, and NVD lookup requests return 403, while the record remains unchanged and no revision is created. The full PostgreSQL API integration suite passed. Live site unchanged.
## ASTAT BLACK OPS — Защита custody-журнала Black Vault · 2026-12-23

События цепочки Black Vault нельзя напрямую изменить, удалить или очистить. Проверка целостности продолжается при чтении файла и добавлении нового события; при обнаруженном расхождении доступ к файлу закрывается.

## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop can edit, import, and save bounded local synthetic tabletop scenarios as JSON. The JSON is never executed; scenarios are not synchronized to operation data.
## 2026-12-24 · ASTAT SPECTRE: ограниченная сборка TCP

Добавлена ограниченная локальная сборка непрерывных TCP-префиксов: до 256 потоков и 16 КиБ на поток. Разрыв останавливает разбор потока; повторы и перекрытия игнорируются. Smoke покрывает склейку HTTP в PCAP/PCAP-NG и обработку разрыва.
## ASTAT BLACK OPS — JSON export Tool Engine · 2026-12-24

В Desktop добавлен JSON-экспорт результатов завершённых Arsenal-операций. Экспорт включает метаданные выполнения и результат, но не исходный ввод. Во время запуска отображается индикатор активности без выдуманного процента. Двуязычное описание BLACK OPS на сайте и в GitHub-каталоге обновлено.

## ASTAT BLACK OPS — Nmap integration blocker documented · 2026-12-24

Проверено наличие Nmap в локальной среде: исполняемый файл отсутствует. По официальным условиям Nmap, перераспространение Windows-пакета с Npcap требует отдельного разрешения, а условия встраивания технологии Nmap требуют проверки NPSL/OEM. Поэтому установка и включение в portable не выполнялись. Arsenal показывает отдельный недоступный пункт Nmap с причиной; существующая ограниченная проверка TCP connect на .NET не представлена как Nmap. RU/EN описание GitHub и публичные страницы сайта уточнены; добавлена регрессия этих заявлений. Следующий шаг по Nmap зависит от отдельного разрешения на распространение/встраивание и проверки лицензии. Production не изменялся.

GitHub Quality [#1522](https://github.com/AstatRadon/AstatRadon/actions/runs/51484071316) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию. Коммит `da7172c5be1001b1c370ec661b33eae73f5cc70f` опубликован в GitHub; production сайт и API не развёртывались.

## ASTAT BLACK OPS — Предварительная проверка лицензий инструментов · 2026-12-24

Для всех 12 инструментов этапа 5 создана матрица с официальными источниками, текущим состоянием платформы и конкретными воротами упаковки. Подтверждено различие между лицензией проекта и лицензиями bundled-компонентов: Wireshark/TShark GPLv2-or-later и возможные отдельные Npcap/USBPcap условия; ExifTool под лицензиями Perl; Ghidra Apache-2.0 с module-specific notices и Java 25; Volatility 3 с VSL, который распространяет source-publication обязанности на некоторые additions/wrappers; Autopsy, CyberChef и ZAP требуют отдельной проверки компонентов; ClamAV GPLv2; Binwalk MIT с проверкой дополнительных зависимостей. YARA уже поставляется с BSD-3-Clause notice; SHA-256 локального `yara64.exe` записан, но upstream revision/hash manifest отсутствует, поэтому происхождение файла ещё не подтверждено одним этим хешем. Ничего не установлено и не добавлено в поставку. Документация GitHub, RU/EN README и публичные BLACK OPS страницы сайта ссылаются на матрицу; добавлена site regression. Продолжение интеграций требует точного выбора версии и проверки зависимости, источника и тестов; Nmap дополнительно требует соответствующих OEM-разрешений. Production не изменялся.
GitHub Quality [#1524](https://github.com/AstatRadon/AstatRadon/actions/runs/51487447860) прошёл Windows Release/regressions и полную PostgreSQL-интеграцию. Коммит `e3f1023e72110670c274197a70365edbae068416` опубликован; production сайт и API не развёртывались.