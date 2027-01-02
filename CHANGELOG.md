## HYDRA — публичное описание сравнения

RU/EN страницы и документация описывают экспорт сравнения и проверку исходных оценок. Проверки публичных страниц прошли.

## Portable Windows x64 — снимок 3450097

Чистый исходный снимок 3450097 собран на E:. Проверка структуры ZIP и отсутствия приватных файлов прошла. SHA-256 архива 847108FE9B775FE88EC2AFAA46BA1C70910C39C1BF354BA95739E3E2CDECE920. Локальный архив находится в E:\AstatRadon-Portable-source-3450097\artifacts\portable-ci. Снимок предшествует этой записи документации.

## HYDRA — экспорт сравнения

Сравнение оценок экспортируется в Markdown с отпечатками сценария и обеих оценок. Сохранённый файл сверяется с исходными данными.

## Operation Workflow — версии зависимостей

Добавление и удаление предпосылок проверяют версию задачи и обновляют её в той же транзакции. Desktop передаёт версию из загруженной задачи.

## Operation Workflow — обязательная версия задачи

Изменение статуса требует актуальную версию задачи. Клиент проверяет наличие версии перед отправкой запроса.

## Хронология — безопасный CSV

Экспорт хронологии отклоняет управляющие символы, скрытое форматирование и переносы строк в полях. Добавлены проверки недопустимых значений.

## BLACK OPS — исходный текст обоснования

Сервер проверяет управляющие символы и переносы строк в исходной причине до удаления пробелов. Добавлены проверки завершающих переносов и табуляции.

## Отчёты — разделители строк

Проверка структуры отчёта одинаково обрабатывает переносы Unicode и обычные переносы строк. Добавлен тест повторных заголовков.

## NEMESIS — просмотр проверенного пакета

Предпросмотр пакета показывает результат и срок повторной проверки плана перед экспортом.

## NEMESIS — сравнение повторных проверок

Сравнение отдельно показывает изменение времени, результата и пояснения повторной проверки. Добавлена проверка каждого поля.

## NEMESIS — проверка файла сравнения

Чтение экспортированного сравнения ограничено 1 000 000 байтами. Некорректный UTF-8 отклоняется. Добавлены проверки слишком большого и повреждённого потока.

## BLACK OPS — интеграционная проверка оснований

В изолированный API-тест добавлены запросы с короткими, многострочными и скрытыми управляющими символами в причинах проверки материалов и матрицы. Требуется тестовый PostgreSQL.

## BLACK OPS — основания независимой проверки

Сервер проверяет безопасный однострочный текст обоснования для материалов, сущностей и связей. Desktop применяет ту же проверку к материалам.

## Intelligence Transfer — время и основания

История проверяет UTC, порядок времени решения и передачи, а также корректность причин. Неполные записи отклоняются.

## Intelligence Transfer — проверка статуса передачи

Desktop проверяет идентификаторы, статус, время и обоснование решения перед показом истории передач. Неполные решения отклоняются.

## Operation Workflow — отсутствующие зависимости

Граф Desktop показывает ID отсутствующих предварительных задач и предупреждает о необходимости проверить полноту загрузки.

## Black Vault — квитанция операции

Квитанция сравнения v2 включает ID операции и проверяется по двум исходным экспортам. Старые квитанции v1 не подтверждают выбранную операцию.

## Black Vault — привязка сравнения к операции

Desktop требует совпадения ID выбранной операции в обоих экспортах цепочки хранения. Метаданные операции не входят в хеш события и сами по себе не подтверждают происхождение экспорта.

## Black Vault — проверка списка перед открытием файлов

Пакетная проверка отклоняет повторные и некорректные ID, а также списки свыше 10 000 записей до открытия файлов. Целевые проверки прошли.

## BLACK OPS — экспорт хронологии CSV

Хронология операции доступна в CSV с сортировкой по UTC, экранированием ячеек и проверкой контрольной суммы сохранённого файла. Экспорт ограничен 10 000 событиями.

## Отчёты — разделители Unicode

При экспорте полей отчёта Unicode next-line заменяется пробелом, сохраняя границу слов. Сборка Core и целевая проверка прошли.

## Ротация резервных копий — время

Ротация прекращается до проверки и удаления при дате последней копии в будущем. 12 тестов прошли.

## Ротация резервных копий — входные пути

Проверка и ротация отклоняют символические ссылки на каталог и ключ. 11 тестов прошли.

## Восстановление — интеграционные проверки

В CI добавлены сценарии отказа при символических ссылках на ключ и архив. Полный тест восстановления выполняется в PostgreSQL integration job.

## Восстановление — проверенная копия

Восстановление использует закрытый временный каталог для архива, контрольной суммы и ключа. Проверка и восстановление читают одну копию. Синтаксис Bash и 6 тестов прошли; полное восстановление требует PostgreSQL и age.

## Резервные копии — проверка входных файлов

Проверка резервной копии отклоняет отсутствующий ключ, символическую ссылку на ключ и некорректное имя архива до запуска расшифровки.

## BLACK OPS — матрица разрешений ссылок

ServerChecks проверяют разрешение каждого типа ссылки отчёта. Пустые и составные идентификаторы отклоняются.

## BLACK OPS — неизвестные типы ссылок

Сервер отклоняет ссылки отчёта с неизвестным типом или отсутствующим идентификатором до проверки разрешений. ServerChecks прошли.

## Portable Windows x64 — d3cac0d

Сборка и проверка структуры ZIP прошли. Архив: E:\AstatRadon-Portable-d3cac0d\artifacts\portable-ci\AstatRadon-0.5.0-win-x64.zip. SHA-256 9B285BCA94444A445F6FCB712E2DB01680FFA7F1879CA3490C05E64FBA18BF2B. Запуск на отдельной машине не проверялся.

## Portable — проверка ZIP

Проверка архива нормализует разделители Windows и ZIP. Проверены контрольные суммы файлов клиента и YARA на архиве b92e5ce.

## Portable — проверка структуры манифеста

Загрузчик проверяет тип компонента, SHA-256, уникальность и пути записей до проверки файлов.

# AstatRadon 0.5.0 — Platform Overhaul

## Portable — проверка путей запуска

Загрузчик отклоняет абсолютные пути, переходы между каталогами и управляющие символы в путях манифеста.


## Portable Windows x64 — локальная проверка

Из исходного коммита 281089c собран portable 0.5.0. Проверены структура архива, CRC и SHA-256 27F5734EF8F25DB27ED2B5CD57D332646DFB046143BB871495469EB275B8AF3F. Архив содержит 1064 записи. Запуск на отдельной машине и публикация выпуска не выполнялись.


## Black Vault — редактор срока хранения

Desktop проверяет дату и однострочную причину до закрытия диалога пересмотра.


## Black Vault — причины пересмотра хранения

Сервер отклоняет скрытые управляющие символы в причине изменения плана хранения.


## BLACK OPS — комментарии материалов

Сервер отклоняет скрытые управляющие символы в комментариях материалов.


## BLACK OPS — проверка редактора операций

Desktop проверяет поля создания и редактирования черновика перед отправкой. При ошибке диалог остаётся открытым для исправления.


## BLACK OPS — авторизация потоков

Удалён неиспользуемый метод проверки потока только по аккаунту. Проверка ServerChecks защищает привязку потокового доступа к сессии и операции.


## BLACK OPS — порядок согласований

История согласований использует тот же порядок при совпадении времени, что и проверка активации.


## BLACK OPS — повторная активация

При активации операции сервер помечает использованное согласование недействительным в той же транзакции. Для повторной активации после паузы требуется новое согласование.


## BLACK OPS — основания согласования

Сервер отклоняет скрытые управляющие символы в причинах согласования, решения и смены статуса.


## BLACK OPS — проверка текста операции

Создание и редактирование отклоняют скрытые управляющие символы. Описания допускают переносы строк, название и причина изменения остаются однострочными.


## CERBERUS — отмена импорта

Импорт проверяет отмену после окончания чтения и после вычисления контрольной суммы.

## CERBERUS — состояние наблюдения

При импорте Desktop показывает отменённый или неудачный запуск и отсутствие отметки завершения. Состояние определяется по записям предоставленного журнала.

## Локальные рецепты — отмена импорта

Импорт повторно проверяет отмену после чтения и разбора JSON. Отменённый импорт не возвращает рецепт.

## CyberChef — проверка входа

Импорт рецепта ограничен 8192 байтами UTF-8 и отклоняет скрытые управляющие символы.

## TShark — отмена импорта

Импорт TSV использует общий индикатор, отмену и двухминутный лимит операций Desktop. Отмена учитывается при чтении и анализе строк.

## Operation Report — итоговая проверка

При закрытии активной операции сервер проверяет наличие неповторяющихся заполненных разделов и ссылок в строках выводов. Проверка структуры не удостоверяет достоверность выводов.

## Operation Report — ссылки в выводах

API и просмотр версий показывают число строк выводов без синтаксически корректной ссылки. Кодовые блоки исключены, проверка ограничена 2000 строками и не подтверждает содержание выводов.

## Operation Report — проверка структуры на сервере

API возвращает отметки о пустых и повторяющихся разделах при сохранении и чтении версии. Проверка рекомендательная и не подтверждает достоверность выводов.

## SPECTRE — ограничения сборки TCP

Сводка и сравнение захватов отмечают ограничения сборки TCP-префиксов при достижении лимитов или конфликтующих сегментах. Для PCAP-NG отметка сохраняется между секциями.

## HYDRA — сравнение пакетов

Desktop сравнивает ручные оценки двух проверенных пакетов одного сценария. Разные сценарии отклоняются. Текущий сценарий остаётся без изменений.

## ASTAT BLACK OPS — поиск по подтверждённым источникам

Строгий поиск пути исключает принятые факты без источника, включая старые записи. Экспорт сохраняет выбранный результат на время диалога сохранения. Desktop Release собран.


## ASTAT BLACK OPS — контекст проверки пути

Экспорт пути Target Matrix включает пояснения связей и причины независимой проверки. Проверка экспорта учитывает эти поля.


## ASTAT BLACK OPS — проверка старых фактов

Независимое принятие факта Target Matrix требует заполненного источника, включая старые записи. Добавлен интеграционный сценарий. Server Release собран.


## ASTAT BLACK OPS — источники фактов матрицы

Сервер и Desktop требуют ссылку или обозначение источника для новых фактов Target Matrix. Источник требует независимой проверки. Добавлена проверка API.


## ASTAT BLACK OPS — проверка экспорта матрицы

Экспорт пути проверяется повторным построением по выбранным данным, включая операцию, классификацию и источники. Проверка не удостоверяет происхождение. Desktop Release собран.


## ASTAT BLACK OPS — экспорт пути матрицы

Найденный путь Target Matrix экспортируется в локальный JSON с классификацией, источниками узлов и SHA-256 данных пути. Хеш не удостоверяет происхождение. Desktop Release собран.


## ASTAT BLACK OPS — поиск узлов связи

Редактор связей Target Matrix фильтрует сущности по названию и типу, показывает до 200 совпадений и сохраняет выбранные узлы. Desktop Release собран.


## 2027-01-01 · Target Matrix

- Поиск пути исключает отклонённые сущности во всех режимах.


## 2026-12-29 · Arsenal

Предварительная проверка освобождает ресурсы JSON после разбора.


## 2026-12-29 · BLACK OPS и инфраструктура

- SPECTRE показывает поминутную активность с навигацией и доступными подписями.
- HYDRA проверяет размер, UTF-8, структуру JSON и отмену до чтения.
- NEMESIS проверяет отмену до чтения; Black Vault строго проверяет идентификаторы ключей.
- Шаблон проверки резервных копий работает без автоматического удаления.


## 2026-12-25 · BLACK OPS Intelligence Transfer

Добавлен просмотр исходящих передач и состояния независимой проверки.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлен разбор загрузочных сегментов ELF и расположения точки входа.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлен разбор загрузочных сегментов ELF и расположения точки входа.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Отчёт показывает флаги чтения, записи и исполнения секций PE и доступные флаги ELF.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Разбор PE показывает RVA точки входа и её принадлежность файловой или виртуальной части секции.


## 2026-12-25 · BLACK OPS file inspection

SHA-256 структурного анализа вычисляется по тому же снимку байтов, который получает анализатор.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлена энтропия секций ELF с ограничением объёма обработки.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Добавлена энтропия Шеннона секций PE с общим пределом 32 МиБ обработанных данных.


## 2026-12-25 · BLACK OPS Reverse Engineering Lab

Разбор ELF отклоняет укороченные и неполные динамические записи до чтения полей.


## 2026-12-25 · BLACK OPS Operation Workflow

Руководитель операции может восстановить отменённую обычную задачу с обязательной причиной. Независимые проверки сохраняют отдельные ограничения.


## 2026-12-24 · BLACK OPS Target Matrix

Выбор узла подсвечивает соседние узлы и связи, показывает пояснения и источники узлов. Можно вернуть полный отображаемый граф.

## 2026-12-24 · BLACK OPS Operation Report

Отчёт операции теперь печатает стабильные ID материалов, задач, сущностей, активов, согласований и событий журнала, чтобы выводы могли ссылаться на исходные записи. Интерфейс и публичное описание уточняют, что ссылка сама по себе не подтверждает точность вывода.

## ASTAT BLACK OPS — ASTAT Terminal потоково ограничивает чтение · 2026-12-24

cat и SHA-256 теперь ограничивают фактически прочитанные байты: до 64 КиБ текста и до 100 МиБ для хеша. Превышение отклоняется во время чтения.


## ASTAT BLACK OPS — ASTAT Terminal повторно проверяет корень лаборатории · 2026-12-24

ASTAT Terminal перед каждой локальной командой перепроверяет, что выбранная корневая папка существует и не стала ссылкой. Если папка исчезла или стала ссылкой, команда отклоняется. Это снижает риск подмены корня после выбора, но не исключает все возможные локальные гонки файловой системы и не доказывает владение каталогом.
## ASTAT BLACK OPS — Tactical Review response structure check · 2026-12-23

Added a bounded local check for a manually pasted Tactical Review response. Users select the allowed record IDs; the check reports missing required sections and cited IDs outside that set. It does not assess factual accuracy, evidence quality, or send/store the response.

## ASTAT BLACK OPS — Tactical Review explicit material selection · 2026-12-23

Desktop now lets analysts choose up to 25 accepted records from the operation's bounded material list, shows the chosen count, and opens prompt preview only after selection. Copy remains a separate explicit action. Updated bilingual README and public site source to describe the actual flow. This does not add a model connector, network transmission, or answer import.

## ASTAT BLACK OPS — Tactical Review prompt foundation · 2026-12-23

Added a local prompt-preparation step for material review. Only independently accepted text records are included (maximum 25); attached files and unreviewed/rejected entries are excluded. The full prompt is shown before a user chooses to copy it. No model or network call occurs, and any external model response requires human verification. Automated analysis and answer import remain unimplemented. Release build, Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and the legal-gate regression passed.

## ASTAT BLACK OPS — Black Vault custody log protection · 2026-12-23

Black Vault now rejects direct changes to existing custody events. The server continues to verify the event hash chain before adding new events or serving protected files, and reports chain failures without exposing the attachment.

## ASTAT BLACK OPS — Immutable operation audit · 2026-12-23

Added PostgreSQL triggers that reject direct UPDATE, DELETE, and TRUNCATE against BLACK OPS operation audit rows. Cascading cleanup with deletion of the owning operation remains supported. Full PostgreSQL API integration verifies all three rejection paths preserve the original authorized audit row. Protection applies to normal SQL writes under the application database role; database owners/superusers can still alter schema or disable triggers.

## ASTAT BLACK OPS — ASTAT Terminal PostgreSQL authorization integration · 2026-12-23

Добавлены и прошли в полном API-интеграционном наборе PostgreSQL проверки активного члена операции, `UseTools`, списка команд, fingerprint области и append-only аудита ASTAT Terminal. Проверяются отказы для shell-команды, malformed fingerprint, неучастника и пользователя без `UseTools`.

## ASTAT BLACK OPS — ASTAT SHADOW on-demand DNS snapshots · 2026-12-23

ASTAT SHADOW now stores explicitly confirmed, on-demand DNS snapshots for an exact in-scope domain, exposes scoped history and SHA-256 change detection, and notifies eligible operation members. Background monitoring and Certificate Transparency monitoring remain unimplemented.
## ASTAT BLACK OPS — Responsible incident handoff · 2026-12-23

Added a lead-only five-step, audited handoff preparation workflow with authority/recipient checks, evidence timeline and hashes, fact/hypothesis separation, data minimization, and independent review. It does not send or export materials. Updated RU/EN README, module catalog, and public Website source. PostgreSQL integration passed in GitHub Quality [#1460](https://github.com/AstatRadon/AstatRadon/actions/runs/51382405847).

## ASTAT BLACK OPS — Operation-linked YARA report · 2026-12-23

After a local YARA scan, users can explicitly choose an active operation and confirm submission of a bounded report as a hypothesis. The server enforces `SubmitMaterials` and records the material in operation audit; the sample and local filesystem path are not sent. The report includes sample/rules SHA-256, rules filename, result, and bounded rule output. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke (220 checks), all 78 Website/site-tool regressions, public legal-gate verification, and diff checks passed. Portable x64 package verification passed. GitHub Quality #1456 and #1457 passed Windows Release/security/Smoke/legal/site regressions and PostgreSQL integration. The hosted site is unchanged.

## ASTAT BLACK OPS — Local YARA static scanning · 2026-12-23

Bundled the official YARA 4.6.0 Windows x64 scanner (upstream archive SHA-256 `5E7124F173ED442458429AC0F79A4DB2C024CC183C595737D477A7575D81E6DC`; BSD-3-Clause notice included). Arsenal scans one selected file with a standalone UTF-8 `.yar` or `.yara` source file; compiled rules and `include` are refused, the sample limit is 100 MiB, rule limit 1 MiB, engine timeout 15 seconds, process timeout 20 seconds, and at most 1,000 matched rules. The sample is not executed or sent externally. A match is only a rule result, not a malware verdict. Isolated analysis, curated rule updates, and operation-integrated YARA are still unimplemented.

YARA results also include SHA-256 for the sample and source rules; both files are held open read-only during scanning. The output remains a rule observation rather than a malware verdict.

## ASTAT BLACK OPS — Safe malware static-triage workflow · 2026-12-23

Added a lead-only five-step operation checklist for authority, sample provenance and SHA-256, passive inspection, cautious recording of detection context, and independent review. It does not execute or externally submit samples. YARA and the isolated analysis lab remain unintegrated.

## ASTAT BLACK OPS — SPECTRE transport-header validation · 2026-12-23

Локальная сводка теперь требует минимальный UDP-заголовок и допустимую длину датаграммы, а для TCP — полный заголовок с допустимым data offset. Повреждённые или обрезанные транспортные заголовки не учитываются как соединения; сетевой захват и сборка TCP-потоков не добавлялись.

## ASTAT BLACK OPS — scoped CISA KEV enrichment · 2026-12-23

Exact-CPE results now check returned CVE IDs against the cached CISA KEV catalog and show known-exploited status with bounded metadata. User consent names NVD, FIRST EPSS, and CISA; a missing KEV entry is not presented as safety. CISA failures leave NVD/EPSS results available.

## ASTAT BLACK OPS — scoped NVD and EPSS context · 2026-12-23

BLACK OPS exact-CPE vulnerability lookup now enriches up to 20 returned CVE IDs with FIRST EPSS probability and percentile. Consent names both public sources; EPSS is labeled prioritization context and remains separate from proof that an asset is vulnerable. EPSS failure does not hide the bounded NVD result.

## Administration Overhaul — Audit category filtering · 2026-12-23

Audit Center search now filters by event category in the Website Control Center. The server validates a bounded category key and applies it with bound SQL parameters before pagination. Added source-filter regression and API integration coverage.

## Administration Overhaul — Audit export completeness · 2026-12-23

The Admin Audit Center CSV now preserves event IDs and categories in exported records. Its description clarifies the current-page export scope; CSV quoting and spreadsheet-formula protection remain enabled.


## Administration Overhaul — Support/user-data permission separation · 2026-12-23

Added PostgreSQL API integration checks confirming that the support-only role can handle support tickets but cannot read confidential user details (`ManageUsers`) or read/create private user notes (`ManageAccounts`).

## Administration Overhaul — Equal-priority role assignment regression · 2026-12-23

Added a PostgreSQL API integration scenario proving that an administrator cannot change the role of an equal-priority administrator. The check verifies HTTP 403, unchanged target role, and no success audit entry.

## ASTAT SPECTRE — DNS over TCP · 2026-12-23

Добавлено чтение DNS length prefix для полного DNS-сообщения в одном TCP-пакете. Повторная сборка TCP-потоков по-прежнему не выполняется.

## ASTAT BLACK OPS — SPECTRE selected application metadata · 2026-12-23

Локальный анализ PCAP/PCAP-NG дополнен извлечением первого DNS question, HTTP method/Host и TLS ClientHello SNI только из доступного префикса пакета. Payload и другие HTTP-заголовки не сохраняются; TCP-потоки не собираются. Smoke покрывает DNS в обоих форматах, HTTP Host и TLS SNI. Остальные ограничения SPECTRE сохранены.

## ASTAT BLACK OPS — Планирование реагирования в Operation Workflow · 2026-12-23

Руководитель операции может добавить четыре зависимые и аудируемые задачи: подтвердить полномочия и границы, сохранить происхождение доступных сведений, подготовить варианты сдерживания/восстановления и получить независимое одобрение. Шаблон только организует планирование: он не изолирует системы, не блокирует индикаторы и не выполняет ответные действия.

## ASTAT BLACK OPS — Red Team Simulator tabletop · 2026-12-23

Desktop now provides a local tabletop scenario with three synthetic MITRE ATT&CK events (T1566, T1078, and T1059), manual discussion findings, and explicit limits. It runs no commands, sends no network traffic, and does not inspect real telemetry. The isolated dynamic lab remains unimplemented.

## ASTAT BLACK OPS — Credential Security Lab training sample · 2026-12-23

Added one local PBKDF2-SHA256 phrase-verification exercise using a fixed synthetic fixture. The input accepts no arbitrary hash and is cleared after use. Bilingual BLACK OPS and project descriptions now state the exercise's exact limits.

## ASTAT BLACK OPS — Web Attack Simulator · 2026-12-23

Added deterministic in-memory teaching models for SQL Injection, XSS, SSRF, IDOR, and CSRF. Each uses fixed synthetic probes and compares vulnerable and protected behavior without network requests or execution of SQL, HTML, or scripts. Bilingual project descriptions identify the module as partial.

## ASTAT BLACK OPS — CT observation to surface inventory · 2026-12-23

Attack Surface Analyzer can now promote a selected name from a passive, exact-scope Certificate Transparency result into the operation's manual inventory. The entry retains the search scope, observation time, and crt.sh record link, and is labelled a low-confidence lead; it does not claim that a host is current, reachable, or owned by the operation. Existing server checks for operation membership, active status, exact scope, permission, and audit remain authoritative.

Network Recon adds passive PTR reverse-DNS lookup for a public IP exactly listed in an active operation's authorized scope. The server audits the lookup and labels PTR data as a DNS association, not proof of ownership or attribution.

Black Vault now binds declared material SHA-256 to attachment bytes: when a material supplies a digest, the server rejects an attachment with a different digest before storing encrypted data or adding custody history.

## ASTAT BLACK OPS — Capability revocation serialization — 2026-12-23

Closed a TOCTOU race between BLACK OPS authorization and Owner capability revocation. A protected request now holds shared locks on access, account, and MFA records until its response completes. Revocation waits for already-authorized work; requests waiting on revocation re-evaluate permission and are denied after the revocation commits. Added a deterministic PostgreSQL integration test for the race and hardened transaction/connection cleanup. Bilingual BLACK OPS repository and website source descriptions now state the ordering guarantee. Full PostgreSQL integration, Release build, ServerChecks, Desktop Smoke, and all 78 Website/site-tool regressions passed. Full independent IDOR/BOLA route matrix remains open.

## ASTAT BLACK OPS — Cross-operation object isolation regression coverage — 2026-12-23

Expanded PostgreSQL integration coverage with 13 negative cross-operation checks over task mutations and dependencies, material discussion/custody/encrypted attachments/review, matrix links, and approval decisions. The test fixture includes an existing encrypted attachment and verifies that denied operations preserve foreign records. The full integration suite passes; the broader IDOR/BOLA route matrix remains open.

## ASTAT BLACK OPS — Cross-operation IDOR checks — 2026-12-23

PostgreSQL integration now verifies that an operation A member cannot rebind task or material UUIDs created in operation B; the task mutation returns 403 and material discussion lookup returns 404. Full IDOR/BOLA route-matrix coverage remains open. A deterministic capability-revocation race regression now confirms a waiting task mutation receives 403 after revocation commits and leaves the task unchanged. GitHub Quality [#1356](https://github.com/AstatRadon/AstatRadon/actions/runs/51236893947) passed Windows Release/security/Smoke/legal/Website checks and PostgreSQL integration, including the cross-operation ID tests.

## ASTAT BLACK OPS — Atomic role and capability checks — 2026-12-23

BLACK OPS role access, MFA, account eligibility, and the requested module permission are now evaluated in one PostgreSQL query. ServerChecks inspect all 41 BLACK OPS operation routes and the combined guard. RU/EN public pages and repository docs now describe the existing passive, exact-scope `UseTools` integrations and their operation-history entries accurately.
## ASTAT BLACK OPS — Target Matrix interactive graph — 2026-12-23

Desktop now renders Target Matrix entities and directed relations as a selectable graph. Node and edge colors distinguish user-entered fact, hypothesis and lead classifications; selecting a node shows its summary, confidence and source reference. Rendering is capped at 60 nodes while the complete textual records remain below the graph. The public RU/EN descriptions disclose that the classifications are not automatic verification or enrichment.

## ASTAT BLACK OPS — Intelligence Transfer discussion — 2026-12-23

Added member-scoped comments for operation materials. The API enforces current membership and separate read/write capabilities, locks the operation, rejects closed operations, and appends the comment with an audit event that omits its text. Desktop exposes the discussion feed and composer. Public RU/EN status now distinguishes discussion from evidence custody and accurately describes the encrypted attachment and remaining limits. The portable x64 archive contains 821 entries, one launcher and a startup manifest, no PDB files; SHA-256 is `5BE156B98800E3718E05F4BA17C298D6DF48652C0E4A204B9C881C138C19F034`.

## ASTAT BLACK OPS — Black Vault custody tamper detection · 2026-12-23

Each new Black Vault custody event now requires successful verification of the full existing material chain while holding a per-material lock. Corrupted history blocks download, rekey, or review from adding another event. PostgreSQL integration deliberately tampers with a prior event and verifies a 503, `verified=false`, and no appended event. The API integration harness now passes UTF-8 SQL through temporary files for reliable Windows execution. Full Release build, ServerChecks, Desktop Smoke, and the PostgreSQL tamper scenario passed. Verification currently scans the full chain for each append (O(n)).

The PostgreSQL test now also runs four concurrent downloads and verifies each file response plus custody-chain validity and event ordering. The full integration suite passes with exit code 0. The portable x64 package is 149,713,684 bytes with SHA-256 `9AD0A4D994A91D51116DD232393CC993DEACDB572F7B80819201884267BB0BE4`; it has 821 entries, one launcher, and a startup manifest.

RU/EN public module descriptions and all 12 Website regressions were updated to describe this fail-closed behavior.
## ASTAT BLACK OPS — keyboard navigation · 2026-12-23

Added localized skip-to-content links and a visible focus treatment to the Russian and English BLACK OPS landing and announcement pages. The main landmark is programmatically focusable so keyboard users can bypass repeated navigation. Website regressions cover all four pages. Full device, keyboard traversal, and screen-reader acceptance remain open.

## ASTAT BLACK OPS — Black Vault Desktop key controls · 2026-12-23

Added a Desktop key-usage view with active/configured key IDs and per-key attachment counts. Operation leads can request per-file re-encryption under the active key after entering an auditable reason; the server continues to enforce permissions and verifies the stored digest. Updated the bilingual BLACK OPS module description.

## ASTAT BLACK OPS — Black Vault key ring · 2026-12-23

Black Vault attachments now store a key ID. The API encrypts new files with the configured active key and decrypts existing files with their retained key ID. Existing single-key configuration remains mapped to `legacy-v1`; an operator note documents the safe overlap configuration and explicitly leaves bulk re-encryption/retirement open. PostgreSQL integration now starts with an active and historical key and verifies the active ID on upload.

## ASTAT BLACK OPS — Black Vault custody events · 2026-12-23

Attachment and download events now extend the material SHA-256 custody chain with the actor, verified digest and byte count. Added a startup migration that expands the allowed custody actions on existing databases. Appends serialize by locking the material row before reading the chain tail. PostgreSQL integration checks verify the complete submission, attachment, download, and review sequence.

## ASTAT BLACK OPS — Black Vault Desktop attachments · 2026-12-23

Desktop material cards now expose attachment upload and download through the encrypted API. Upload is limited client-side and server-side to 1.5 MiB; download verifies the server digest locally before opening a save picker. The API audit logs attachment retrieval without logging file contents.

## ASTAT BLACK OPS — Black Vault encrypted attachment API · 2026-12-22

Added member-scoped upload and download routes for a single file per operation material. The server verifies SHA-256 and stores the file and filename as AES-256-GCM ciphertext under a separate 32-byte key; uploads and successful downloads are audited. Files are limited to 1.5 MiB. Server key provisioning remains open.

## ASTAT BLACK OPS — Black Vault encryption foundation · 2026-12-22

Added a separately keyed AES-256-GCM primitive for future server-side Black Vault files, with per-payload nonce, authentication tag, and material-ID-bound associated data. Automated checks cover valid round trip and rejection of tampered bytes, material substitution, malformed keys, and incorrect key length. No file upload/storage/download is exposed yet.

## ASTAT BLACK OPS — Scoped operation communications · 2026-12-22

Added four operation-isolated message rooms: general, intelligence, coordination, and reporting. Reading and sending require current membership and a separate Communicate capability. The server limits messages to 4,000 characters, returns the latest 100 per room, serializes writes against operation closure, and audits room, message ID, and character count without storing message content in audit metadata. Desktop provides the room selector and feed. Module 18 remains partial; no real-time delivery, attachments, or moderation workflow is claimed.

## ASTAT BLACK OPS — Operation report versions · 2026-12-22

Added server-side operation report versioning. Leads can save generated Markdown snapshots with monotonically increasing versions, server-computed SHA-256, author, timestamp, and reason; members can inspect and export the latest 20. Version creation is audited and serialized, and nonmembers are denied access. Hashes do not certify report completeness or evidence custody.

## ASTAT BLACK OPS — Operation task sequencing · 2026-12-22

Added operation-scoped task prerequisites with cycle and duplicate rejection, task-list/report visibility, and a server gate that prevents work from starting until all prerequisites are completed. Dependency changes are written to operation audit history. Route inventory now covers 86 Community and 112 Program routes.

## ASTAT BLACK OPS — Current approval lifecycle · 2026-12-22

Operation activation now requires the latest independent approval to be approved. A newer rejection invalidates older approval for activation. The server serializes approval requests by locking the operation row and permits only one pending review at a time. Added PostgreSQL integration checks for pending-request collision, stale approval rejection, and a fresh approval path.

## ASTAT BLACK OPS — Operation closure task gate · 2026-12-22

The API now blocks operation closure while any task is open or in progress. Leads can close the operation after every task is completed or cancelled. The gate runs under the operation lock and is covered by PostgreSQL integration checks. RU/EN BLACK OPS descriptions explain the condition; the overall Operation Center remains partial.

## ASTAT BLACK OPS — Task deadlines in operation reports · 2026-12-22

Operation Report now includes each task's UTC deadline in the local Markdown export and labels missing deadlines as not set. This keeps the report aligned with the task list and operation audit. RU/EN BLACK OPS catalogs and website source describe the exported deadline data; module status remains partial.

## ASTAT BLACK OPS — Separate account capabilities · 2026-12-22

Added distinct server-enforced BLACK OPS capabilities for operation/member management, material read/submit/review, matrix and attack-surface read/edit, tasks, approvals, and `UseTools`. Owner-only grants/revokes require step-up password/MFA, eligible membership, and a reason; the server audits before/after arrays and revokes target sessions. Membership revocation clears all capabilities. Desktop provides per-capability management. No executable BLACK OPS tools or use-event auditing have been implemented. Local Release build and ServerChecks passed; PostgreSQL integration is unavailable in this checkout. RU/EN site source and public docs updated; deployed `dist/` and live services were not changed. Desktop Smoke, all 65 Website regressions, ServerChecks, and `git diff --check` passed. The portable x64 package was built and its 543 Desktop manifest hashes were verified. PostgreSQL integration was unavailable locally. Live services were not changed.

## ASTAT BLACK OPS — Authenticode validation · 2026-12-22

Desktop File Inspector now verifies Authenticode using the Windows trust provider, local policy and locally available certificate chain. It does not retrieve certificates over the network and explicitly reports that revocation status was not checked. File inspection remains local, bounded, and non-executing; module 09 is still partial. Release build, ServerChecks, Desktop Smoke (unsupported content and a locally installed signed application), and Website regressions passed. Live services were not changed.

## ASTAT BLACK OPS — FIRST EPSS lookup · 2026-12-22

Added bounded, exact-CVE FIRST EPSS lookups to the API and Desktop Threat Intelligence catalog. The API accepts 1–20 syntactically valid CVE IDs, caches results, and rejects redirects, oversized responses, and malformed queries. Desktop shows EPSS probability and percentile with the source date, and states that EPSS is not severity or proof that a CVE affects an observed asset. Vulnerability Hunter remains partial: product/version applicability matching is not implemented.

## ASTAT BLACK OPS — Target Matrix first increment · 2026-12-22

Added operation-scoped entities and directed links with explicit fact/hypothesis/lead labels, confidence, and source context. Server authorization keeps graph data within operation membership, requires both link endpoints to belong to the same operation, blocks writes to closed operations, and records changes in operation history. Desktop provides the first graph view and entry forms. Claims are not automatically verified or enriched. Local build, security checks, Desktop Smoke, Website regressions, and the 101-route inventory pass; Portable x64 archive built (149,661,086 bytes; SHA-256 `0480002094A7756EC3CB5B82926DE547DAB9EC255598A9A043109C3AA11BF925`). PostgreSQL integration CI is pending.

## ASTAT BLACK OPS — Intelligence Transfer metadata records · 2026-12-22

Operation members can add text-based material records with a source label/reference, summary, confidence, classification, and optional SHA-256. Operation leads accept or reject pending records with a reason; submitters cannot self-review. Server authorization, operation membership, validation, audit records, and the Desktop flow are implemented. The feature does not upload files or fetch references. Release build, ServerChecks, Desktop Smoke, all 66 Website regressions, and route inventory (86 Community / 98 Program) pass locally. Portable x64 archive built (149,655,721 bytes; SHA-256 `5EB175E78145B951B87EA8BDC7172A228BEE97F759D0BB1D56146FACF453CEA5`). GitHub Quality run [#1217](https://github.com/AstatRadon/AstatRadon/actions/runs/51059662196) passed Windows and full PostgreSQL integration.

## ASTAT BLACK OPS — Operation Center dual review · 2026-12-22

Added operation-scoped approval requests. A lead can request a reasoned review only while an operation is a draft; a different non-lead operation member can approve or reject it with a recorded reason. The lead cannot decide their own request. Draft-to-active is rejected until an approval exists, and request, decision, and status changes are stored in the operation audit transaction. Desktop displays requests and reviewer actions. Release build, ServerChecks, Desktop Smoke, route inventory (86 Community / 95 Program), and website regression checks passed locally. GitHub Quality run [#1214](https://github.com/AstatRadon/AstatRadon/actions/runs/51056045692) passed Windows Release/regression and PostgreSQL integration, including the independent approval gate; portable x64 archive built (149,655,264 bytes; SHA-256 `B0EA4866F4CA54D174EE5371DBB6C651881962001F0766C7DDAA540F4DF9A358`); the public description reflects the tested local source.

## ASTAT BLACK OPS — Operation Center tasks · 2026-12-22

Added protected, operation-scoped task listing and lead-only task creation. A lead may assign a task only to an existing operation member; members see tasks only within operations they belong to. The lead or assignee can move a task through allowed states while the operation remains open. Creation and status changes are recorded in operation audit history. Desktop shows task lists and provides task creation and lead/assignee status controls. Approval workflows remain planned. The Russian and English module catalogues and root README now reflect this partial status. GitHub Quality run [#1208](https://github.com/AstatRadon/AstatRadon/actions/runs/51051583494) passed Windows and PostgreSQL integration checks. No deployment was made.

## ASTAT BLACK OPS — Owner access management in Desktop · 2026-12-22

Added the Owner-only native Desktop view for BLACK OPS membership. Owners can search accounts, review current grant state and MFA status, provide a recorded reason, complete password and MFA step-up, and inspect grant/revoke history. The server remains authoritative, account administration role stays separate, and the server revokes target sessions after a membership change.

Verification: Release solution build, Desktop Smoke, and ServerChecks passed. PostgreSQL positive-path integration was not run because this checkout has no isolated local PostgreSQL test service or data directory.

## ASTAT BLACK OPS — current access status on public pages · 2026-12-22

Updated the Russian and English BLACK OPS pages to state precisely that Owner-only membership management is implemented while the private workspace, operational permissions, rooms, and tools remain in development. Website regression suite: 65/65 passed.

## ASTAT BLACK OPS — защищённое членство, серверная основа · 2026-12-22

Добавлены отдельное состояние членства BLACK OPS, аудит назначений/отзывов, Owner-only API с MFA и повторной аутентификацией, отзыв целевых сессий и серверный fail-closed authorization helper. Общая административная роль аккаунта не меняется. UI, позитивные PostgreSQL-сценарии и операции BLACK OPS остаются в работе.

## ASTAT BLACK OPS — публичное объявление эксперимента · 2026-12-22

Подготовлены русская и английская документация, каталог всех 25 модулей с фактическими статусами, открытые страницы `/black-ops/` и `/black-ops/en/`, а также ссылка на главной странице. Добавлены description, canonical, Open Graph, Schema.org, sitemap и robots. Закрытая роль, операции и новые модули явно обозначены как не реализованные. Исходник сайта подготовлен для review; текущий опубликованный `dist` не изменялся.

## Desktop administration user directory

The native Desktop admin user directory now uses the server's paginated search API, with state and dynamic role filters, sort field and direction, selectable page size, total counts, and previous/next navigation. Results are shown in a compact directory table while keeping the existing account detail and moderation actions. Server-side capability checks remain authoritative.

Verification: Desktop Smoke and ServerChecks passed; full Release build passed. GitHub Actions run 51009724281 passed Windows and PostgreSQL checks. x64 portable package details are recorded in `IMPLEMENTATION_STATUS.md`.

## Server Security Policies

Added a permission-gated Security Policies view to the native Desktop and Website Control Center. Administrators with `ManageSecurity` can review effective API and authentication rate limits, protected authentication routes, MFA encryption readiness, and Owner identity configuration. The server returns no key material and marks this snapshot as non-cacheable.

## Administration integration fixture corrections

Corrected the Owner-only Roadmap probe to use a valid category, ensuring it reaches the authorization check. The PostgreSQL test cleanup now removes role-audit rows for fixture actors/targets before deleting their accounts, respecting the audit foreign key.

Verification: GitHub Actions run 50391110736 passed PostgreSQL authorization integration and all Windows release/regression checks.

## Migration and authorization CI reliability

The API now skips ordinary database readiness reads when invoked solely to apply schema migrations, avoiding misleading degraded-startup errors on a fresh test database. PostgreSQL integration checks accept additive growth in the professional-status catalog while still requiring its core catalogs and protected Owner metadata. Unconfigured Owner assignments no longer inherit permissions from the persisted role catalog. The unauthenticated write matrix now uses valid payloads and existing target fixtures for account notes, custom roles/statuses, appeal reviews, roadmap categories, community policies, forum topics, and a complete Academy catalog with server-only answer indexes so it measures the authentication boundary rather than rejecting malformed input first. Route inventory now resolves the dynamic forum fixture ID while preserving one-to-one endpoint coverage. Configured Owner settings verification supplies the required step-up password. Updated a Website regression fixture to match the current Control Center asset version.

## Moderation notifications

Warnings, account restrictions, chat restrictions, removals and session revocations now appear in the affected user's account notification center in Website and Desktop. The sanction, audit event and notification are saved together.

## Nexus role filters

Website and Desktop now load the community role filter options from the authenticated shared API catalog. Custom roles can be selected in channel history and search, while the existing grouped filters remain available.

## Community channel role policies

The Control Center now loads channel publication choices from the shared role and professional-status catalogs. Custom roles and professional statuses can be selected without a fixed role list; the server validates every saved choice and prevents channel policies from granting Owner access.

## Administrative improvements

Version 0.5.0 advances shared account administration, moderation, professional status management, and audit workflows across Website, API, and native Desktop. Sensitive operations remain subject to server-side authorization and audit recording.

- Added a correctly shaped unauthenticated moderation-appeal probe so the integration suite reaches authentication instead of stopping at request validation.

- Added the authenticated professional-status catalog to the PostgreSQL route authorization matrix; CI had exposed its missing classification.
- Updated the ServerChecks source guard to match the explicit `HashSet<string>` fallback used by the RBAC implementation.
- Updated the source guard for critical role assignment to include the server's materialized `.ToArray()` result.
- Updated the comprehensive integration suite's Community route count to 86 after matching every route to one explicit auth classification.
- Updated the same suite's Program endpoint count to the verified 78 method/path routes.
- Corrected the delegated role integration probe: official news publishing is Owner-only, so ContentManager must be denied despite content-management capabilities.
- Replaced the stale exact professional-status count with an explicit assertion for all 14 statuses required by the administration specification.
- Normalized line endings in the RBAC source guard so it behaves consistently on Linux and Windows CI runners.
- Updated custom-role integration probes to provide required step-up proof and call the actual POST role-deletion route.
- Added step-up proof to successful role-assignment integration probes, matching the API's critical-action requirement.
- Added step-up proof to the invalid custom-role priority probe so it reaches the priority rule rather than correctly stopping at reauthentication.
- Narrowed the role-audit integration read to its unique fixture reason before verifying the actor, target, action, and reason.
- Updated the audit filter to select role-change events for the target account, matching the endpoint's action and free-text filters.
- Verified role-change audit persistence directly against the isolated database to avoid coupling the mutation test to audit-list pagination.

## Desktop Community Settings

Desktop now includes channel publication controls for administrators. The page uses the server role and professional-status catalogs and follows the same access rules as the Website Control Center.

## Desktop settings sections

Desktop settings now have dedicated navigation for account security, local storage, API integrations, and release updates. Owner-only platform administration displays the live public platform configuration, while official contacts have a separate protected editor. Existing backend permissions and reauthentication remain in force.

## ASTAT BLACK OPS — отдельное объявление · 2026-12-22

Добавлены отдельные RU/EN страницы объявления эксперимента с NewsArticle structured data, переводом, ссылками и индексированием в sitemap. Закрытые функции остаются обозначены как план.

## ASTAT BLACK OPS — предпросмотр и stylesheet fix · 2026-12-22

Визуальная проверка локальных RU/EN исходников выявила неверную относительную ссылку на BLACK OPS CSS в английской странице анонса. Исправлен путь; regression test теперь проверяет обе stylesheet-ссылки. Обе страницы и оба анонса повторно проверены в изолированном предпросмотре.

## 2026-12-22 · BLACK OPS offline Exploit Laboratory exercise · 0.5.0 experiment

- Academy CTF now includes a synthetic, offline-only software-version applicability exercise. It uses no real vendor or CVE, runs no code, and contacts no network target; the answer and XP are server-validated.
- The Russian and English BLACK OPS module catalogues mark Exploit Laboratory as partial and state that virtual machines, snapshots, and restore are still unavailable.
- Verification: full Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, and all 11 Website/tool regressions passed. PostgreSQL integration could not start because this checkout has no `.tools/services/local-pg.xml`.

## 2026-12-22 · BLACK OPS Reverse Engineering Lab · 0.5.0 experiment

- Desktop File Inspector now performs local, bounded static review of PE/ELF headers, architecture, section names, PE imported library names, ELF dynamic libraries, and up to 40 initial printable strings for files up to 16 MiB. No binary is executed or uploaded.
- Authenticode trust is not established: the report only notes whether a PE certificate table is present. Signature validation, deeper metadata extraction, disassembly, and additional formats remain unavailable. RU/EN BLACK OPS catalogues and documentation mark the module partial.
- Verification: full Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke (including synthetic PE/ELF and malformed-header fixtures), and 11 Website/tool regressions passed. PostgreSQL integration could not start because this checkout has no `.tools/services/local-pg.xml`.

## ASTAT BLACK OPS — Operation-scoped NVD CPE review · 2026-12-23

A manually inventoried technology asset with an exact CPE 2.3 can now be checked against NIST NVD from its operation card. Desktop shows the bounded response and lets an authorized member submit a source-attributed summary as a hypothesis material. The result explicitly requires analyst validation and does not claim that a vulnerable configuration is installed. Inventory of installed software and managed confirmed findings remain open.


## BLACK OPS mobile overflow fix · 2026-12-23

The four RU/EN BLACK OPS landing and announcement pages now load the updated stylesheet cache key. Long section headings wrap safely on narrow viewports. Live checks at 320×720 and 375×812 CSS pixels show no horizontal overflow; keyboard skip-link navigation reaches and focuses the main landmark. All 12 Website regression scripts passed. Screen-reader testing and the overall BLACK OPS implementation remain open. Published as a reversible static-only site release; API and database were unchanged.


## BLACK OPS Black Vault download cleanup · 2026-12-23

Black Vault downloads clear decrypted name and content byte buffers in a `finally` block. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API integration script syntax and diff check passed. The portable x64 package is 149,713,606 bytes with SHA-256 `2F8F661147DC2363A4E41616CF22D6E92C0D129E49A75F3718BDDD8AB0419F4A`; it has 821 entries, one launcher, and a startup manifest.


## BLACK OPS attachment key inventory · 2026-12-23

Operation material lists now show each attached file's non-secret encryption-key ID in the API and Desktop. The bilingual module 19 status was updated on GitHub and the main site; only static website content was published. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API test syntax, all 12 Website regressions, and diff checks passed. Portable x64 ZIP: 149,713,648 bytes; SHA-256 6C25D12CFFE2276930AC08AF22A1609FF18D21CA5C924CAE60B185C2CC0B4BED; 821 entries, one launcher, startup manifest, no PDB files. API/database unchanged; CI pending.
## ASTAT BLACK OPS — evidence-intake workflow template · 2026-12-23

Added an operation-scoped template that creates four tasks in order: scope confirmation, source provenance, copy/checksum verification, and independent review. Creation is atomic, lead-only, serialized on the operation, and audited at task and dependency granularity. Desktop now offers the template. The public RU/EN catalogues disclose that additional checklist templates remain unimplemented. Release build, ServerChecks, Desktop Smoke, all 15 Website regressions, route inventory (86 Community / 125 Program), and full PostgreSQL integration passed. The portable x64 package contains 821 entries, one launcher, a startup manifest, and no PDB files; SHA-256 is `24D4075F639585F64D1B1826655461E63EE864052DAB2B7FDF4D043B65F03AD0`.

## ASTAT BLACK OPS — локальный экспорт цепочки Black Vault · 2026-12-23

В Desktop добавлен экспорт событий цепочки хранения выбранного материала в JSON: порядок событий и ответ сервера о проверке сохраняются вместе с ID операции и материала. Интерфейс и файл прямо поясняют, что экспорт не подписан сервером и не является независимым форензик-заключением. Регрессионные проверки Smoke и сайта прошли; Release build прошёл без предупреждений и ошибок. Portable x64 package: portable ZIP (149,725,628 bytes; SHA-256 `58A6569D8BB04E64C2840CFF380CD0366F2611590389D756A460799B086AD0C1`; 821 entries, manifest present, no PDB).

## ASTAT BLACK OPS — экспорт локальной временной шкалы Digital Forensics · 2026-12-23

В разделе Investigations добавлен экспорт введённых исследователем событий в JSON. В отчёте отдельно сохраняются введённая временная метка события и локальное время сохранения заметки, хронологическая сортировка и описание/ссылка на источник. Файл предупреждает, что время и источники не проверены независимо и экспорт не подписан. Release-сборка прошла без предупреждений и ошибок; Smoke и полный набор Website/site-tool regressions прошли. Portable x64: `AstatRadon-0.5.0-blackops-forensic-timeline-export-win-x64.zip`, 149,727,253 байта, SHA-256 `4CE44029BD1040DE0B574B11F64817AA9404EF867ACDDF1098A902DEB879E2B0`, 821 запись, manifest присутствует, PDB нет. Серверные данные не затрагивались.


## ASTAT BLACK OPS — VirusTotal SHA-256 in IOC Hunter · 2026-12-23

Added a scope-bound VirusTotal v3 hash lookup requiring active operation membership, UseTools, explicit external-query confirmation, and exact hash membership in scope. The API key remains server-side; only provider-reported file type, reputation and bounded analysis counts are displayed, with explicit caveats that results do not prove infection or attribution. No successful lookup with a real key was performed. Release build, ServerChecks, Desktop Smoke, all Website/site-tool checks and public disclosure checks pass. Portable x64 package: 149,728,104 bytes, SHA-256 F275D5738EDE62E91BDF042BB6C3D815DCFA2D45626D15B1845C54E7DCC806E3, 821 entries, manifest and Desktop executable present, no PDB.
## 0.5.0 — BLACK OPS Credential Security Lab (partial)

- Added a protected Desktop-only local assessment for a user's own password using length and limited obvious-pattern checks.
- The password field is cleared after the assessment. No breach-corpus lookup, entropy estimate, or remote request is performed. A six-control policy self-assessment is manual and not technically verified; training hashes remain unimplemented.
- Added a bounded, local metadata-only password-storage review. The schema rejects password/hash/digest fields and reports short/reused salts, plaintext labels and missing/non-positive cost parameters without exposing salt values.

## ASTAT BLACK OPS — Scoped DNS observations in Attack Surface Analyzer · 2026-12-23

Passive DNS responses for exact in-scope domains can now be explicitly saved to the operation inventory as low-confidence leads, retaining bounded answers, observation time, and source. Import remains a separate user action and does not authorize active testing.

## ASTAT BLACK OPS — фильтры ролей и профессиональных статусов · 2026-12-23

Workspace now builds role and professional-status filters from the server catalogs instead of stale local role groups and the single hard-coded Analyst status. The backend validates both filter types against current catalog records; unknown values are rejected. Existing grouped API filters remain supported for compatibility. Website and API-served Workspace scripts are synchronized.

## BLACK OPS — Operation tabletop summary save · CI result

GitHub Quality [#1405](https://github.com/AstatRadon/AstatRadon/actions/runs/51298248284) passed both Windows release/regression and PostgreSQL community authorization integration jobs for commit `730933fcfe00cdaeb6accafb80503ccb4685bffb`.

## ASTAT BLACK OPS — фильтр по профессиональным статусам · 2026-12-23

Поиск и история Nexus теперь поддерживают фильтр по актуальному профессиональному статусу автора. Сервер сверяет ключ статуса с каталогом и отклоняет отсутствующие значения. Добавлена PostgreSQL-интеграционная проверка назначения статуса, выборки по нему и отказа для неизвестного статуса.

## ASTAT BLACK OPS — фильтры Nexus в Desktop · 2026-12-23

Desktop Nexus now loads role and professional-status filters from the same server catalogs as Workspace. Fixed administrative role groups and the special Analyst-only option have been removed from the client.

## ASTAT BLACK OPS — ASTAT HYDRA synthetic defensive graph · 2026-12-23

Expanded the local tabletop into an ASTAT HYDRA defensive model. It builds a deterministic directed chain from the three synthetic ATT&CK discussion steps and ranks only manually marked, unconfirmed detection gaps ahead of unreviewed items. Observed controls remain follow-up evidence; out-of-scope steps are excluded from priorities. The Desktop displays the graph and ordered discussion priorities. No real systems, telemetry, vulnerabilities, commands, or network activity are assessed. HYDRA remains partial: multi-scenario editing, real operation data integration, consequence modelling, and risk scoring are not implemented. Tests and portable package verification are in progress.
 Release solution build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and `git diff --check` passed. No PostgreSQL integration test applies to this local-only change.


## ASTAT BLACK OPS — ASTAT NEMESIS response coordination · 2026-12-23

Added a lead-only `nemesis_response_coordination_v1` server task template with five sequential dependency-linked tasks and an audit record for each task/edge. It covers exact owned/managed asset and authority, evidence context, human-reviewed containment options, a separate scoped approval, and recovery/handoff review. Desktop exposes it only to operation leads. The workflow records and coordinates decisions but does not isolate hosts, block indicators, collect endpoint data, launch commands, or send external data automatically. NEMESIS remains partial: no managed infrastructure connector, approval-bound execution, response automation, or notification/CERT transport exists. Release build, full regression suite, portable x64 package verification, and GitHub CI are in progress.
 Release solution build completed with 0 warnings/errors; Desktop Smoke and ServerChecks passed; all 78 Website/site-tool regressions and API integration-script syntax checks passed. The PostgreSQL integration test is included in GitHub CI.


## Public status audit · 2026-12-23

Corrected the BLACK OPS public catalog to reflect on-demand Certificate Transparency in ASTAT SHADOW and clarified that ‘Partial’ means only listed capabilities are present. README history now describes current BLACK OPS access and experimental modules accurately, including the limited HYDRA, CERBERUS, and NEMESIS implementations. No capability or deployment changed.


## ASTAT BLACK OPS — просмотр серверных версий Operation Report · 2026-12-23

В истории серверных версий добавлен просмотр Markdown прямо в отдельном прокручиваемом диалоге Desktop; текст можно выделять. Возможность использует уже проверенную сервером историю из последних 20 версий, не меняет неизменяемые снимки и не обходит проверку SHA-256. Экспорт сохранён отдельно.
## ASTAT BLACK OPS — ASTAT CERBERUS guest-only monitoring · 2026-12-23

Добавлен ограниченный гостевой наблюдатель в профиль Windows Sandbox: до 512 процессов, до 256 файлов верхнего уровня в каждой из четырёх папок и четыре ключа Run/RunOnce; до 5 минут или 10 000 событий. Запуск копии требует точного ввода `RUN` внутри Sandbox. Отчёт остаётся внутри гостя и удаляется при закрытии. Непрерывный полный монитор и VM snapshots отсутствуют.

## ASTAT BLACK OPS — CERBERUS Sandbox availability disclosure · 2026-12-23

Desktop checks for `WindowsSandbox.exe` and warns when the current computer cannot open the profile; a profile can still be prepared for another compatible computer. On the checked Windows 10 Pro 22H2 build 19045, the executable is absent and DISM does not recognize `Containers-DisposableClientVM`, so no local end-to-end Sandbox run is claimed. Full continuous monitoring and VM snapshots remain open.

## ASTAT BLACK OPS — ASTAT Terminal: локальная read-only консоль · 2026-12-23

В BLACK OPS добавлена локальная консоль для одной выбранной лабораторной папки. Набор фиксирован: `help`, `pwd`, `ls`, просмотр UTF-8-файла до 64 КиБ и SHA-256 файла до 100 МиБ. Shell, запуск процессов, изменение файлов, сеть и удалённые серверы не поддерживаются; выход из выбранной области и переходы по ссылкам отвергаются. Журнал в памяти текущей страницы хранит до 100 команд и размер вывода, но не содержимое.

## ASTAT BLACK OPS — ASTAT Terminal: серверная проверка перед командами · 2026-12-23

Каждая поддерживаемая команда теперь требует повторной серверной проверки `UseTools`, активного членства и состояния операции. Проверка удерживает shared row lock операции и участника до аудита; закрытие операции и отзыв доступа не могут проскочить между проверкой и записью события. Серверный журнал хранит только ключ команды и SHA-256 отпечаток выбранной папки; путь, аргументы, файлы и локальный вывод остаются на устройстве. Документация прямо отмечает, что сервер пока не проверяет связь локальной папки с текстовым scope операции.

## 2026-12-23 · ASTAT Terminal: конкурентный отзыв UseTools

PostgreSQL-интеграция проверяет ожидание запроса во время транзакции отзыва разрешения, ответ 403 после commit и отсутствие новой успешной записи аудита. Полный API-интеграционный набор прошёл; live site не публиковался.

## 2026-12-23 · Target Matrix: изоляция review сущностей

PostgreSQL-интеграция проверяет, что участник операции A не может принять ожидающую review-сущность операции B через URL операции A: сервер возвращает 403, состояние сущности не меняется. Полный API-интеграционный набор прошёл; live site не публиковался.

## 2026-12-23 · Attack Surface: cross-operation object binding

An exact-version technology CPE owned by operation A is tested through operation B's URL by a lead belonging to both operations. Patch, revision-history, and NVD lookup requests return 403, while the record remains unchanged and no revision is created. The full PostgreSQL API integration suite passed. Live site unchanged.

## ASTAT SPECTRE — PCAP filter catalog correction · 2026-12-23

Documented the existing local protocol, IP-address, and port filters consistently in both public GitHub catalogs and added regression coverage.

## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop can edit, import, and save bounded local synthetic tabletop scenarios as JSON. The JSON is never executed; scenarios are not synchronized to operation data.
## ASTAT SPECTRE — ограниченная сборка TCP-потоков · 2026-12-24

SPECTRE теперь локально собирает непрерывный префикс TCP для анализа DNS-over-TCP, HTTP method/Host и TLS ClientHello SNI. Память ограничена 256 потоками и 16 КиБ на поток; при пропуске последовательности разбор потока прекращается, повторы и перекрывающиеся сегменты игнорируются. Байты payload не сохраняются после анализа и не показываются. Добавлены Smoke-сценарии разделённого HTTP-запроса в classic PCAP и PCAP-NG, повтора сегмента и разрыва последовательности. Полная Release-сборка: 0 предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 site-tool проверок прошли.
## ASTAT BLACK OPS — Структурированный результат Tool Engine · 2026-12-24

Добавлен JSON-экспорт результата Arsenal: операция, время выполнения, длина текстового поля и результат. Исходный ввод не экспортируется. Во время запуска показывается индикатор активности без выдуманной процентной оценки.

## ASTAT BLACK OPS — история исходящих передач · 2026-12-25

Desktop показывает состояние последних 200 передач в доступные участнику операции. При достижении предела выводится предупреждение. Полная приёмка Intelligence Transfer остаётся открытой. Рабочий сайт не обновлялся.

## ASTAT BLACK OPS — страницы истории передач · 2026-12-25

История передач доступна постранично по 200 записей в Desktop и API. Добавлены проверки смещения и пустой страницы. Передачи фильтруются по текущему членству. Рабочий сайт не обновлялся.

## ASTAT BLACK OPS — проверка версий отчёта

Desktop поясняет конфликт версий и отказ проверки SHA-256. При конфликте требуется заново сформировать отчёт и проверить данные перед сохранением. Полнота отчёта требует отдельной проверки.

## ASTAT BLACK OPS — сохранение черновика при конфликте

При конфликте серверных версий Desktop предлагает локальный экспорт сформированного черновика. Автоматическая перезапись исключена. Для новой серверной версии нужно заново сформировать отчёт.

## ASTAT BLACK OPS — история операций

API выдаёт события страницами по ID. Desktop поддерживает просмотр предыдущих событий и собирает до 5000 событий для отчёта с предупреждением об ограничении.

## ASTAT BLACK OPS — проверка резервных копий

Добавлена отдельная проверка SHA-256, расшифровки age и формата PostgreSQL без подключения к базе. Тест восстановления проверяет отказ для изменённого архива. Проверка не заменяет восстановление в изолированную базу.

## ASTAT BLACK OPS — публикация резервной копии

При ошибке записи контрольной суммы удаляется созданная текущим запуском ссылка на архив и незавершённый манифест. Существующие файлы не перезаписываются.

## ASTAT BLACK OPS — изолированное восстановление

Добавлен скрипт восстановления только в новую базу с именем astat_verify_. Перед созданием проверяется архив, восстановление выполняется одной транзакцией. Существующие базы не заменяются. При сбое новая база остаётся для проверки.


## ASTAT BLACK OPS — история связи

Добавлена постраничная загрузка предыдущих сообщений комнаты с проверкой доступа к операции. Клиент загружает историю по запросу. Добавлены проверки курсора в интеграционный тест.


## ASTAT BLACK OPS — связь в отчёте

Отчёт операции включает сообщения четырёх комнат с постраничной загрузкой до 5000 на комнату. Недоступные и потенциально усечённые истории помечаются.


## ASTAT BLACK OPS — формат отчётов

Поля записей экранируются при выводе в Markdown, чтобы текст материалов и сообщений не создавал новые разделы или ссылки. Добавлены проверки управляющих символов и разметки.


## ASTAT BLACK OPS — ссылки на связи

Связи матрицы получили идентификаторы для ссылок в выводах отчёта. Сервер проверяет принадлежность связи текущей операции. Добавлен тест формата ссылки.


## ASTAT BLACK OPS — проверка связей в отчёте

Экспорт матрицы включает статус независимой проверки связи, время, идентификатор проверяющего и причину. Эти данные отражают запись сервера.


## ASTAT BLACK OPS — проверка сущностей в отчёте

Экспорт матрицы включает статус независимой проверки сущности, время, ID проверяющего и причину.


## ASTAT BLACK OPS — происхождение материалов

Отчёт показывает связанный актив и доступные метаданные исходной передачи. Причины проверки и хранения экранируются при экспорте.


## ASTAT BLACK OPS — передачи в отчёте

Отчёт включает доступную историю исходящих передач и решения проверки, до 1000 записей на материал. Ограничения доступа и ошибки загрузки отмечаются.


## ASTAT BLACK OPS — страницы материалов отчёта

Отчёт загружает материалы по курсору до 5000 записей и отмечает возможное усечение.


## ASTAT BLACK OPS — страницы задач отчёта

Добавлена постраничная выдача задач с сохранением прежнего запроса. Отчёт загружает до 5000 задач и отмечает возможное усечение. Добавлены проверки смещения.


## ASTAT BLACK OPS — инвентарь в отчёте

Добавлена постраничная выдача инвентаря поверхности для отчётов до 5000 записей с отметкой возможного усечения. Прежняя выдача до 500 записей сохранена.


## ASTAT BLACK OPS — страницы матрицы отчёта

Добавлена постраничная выдача сущностей и связей. Отчёт собирает до 5000 записей каждого типа с отметкой возможного усечения. Прежняя выдача сохранена.


## ASTAT BLACK OPS — страницы согласований отчёта

Отчёт загружает до 5000 согласований по страницам и отмечает возможное усечение. Прежняя выдача согласований сохранена.


## ASTAT BLACK OPS — состояние выполнения Arsenal

Исправлена обработка запоздавших уведомлений о ходе операции в модели интерфейса. После завершения результат и состояние сохраняются согласованно.

## 2026-12-26 · BLACK OPS Report Availability

Отчёт отмечает недоступные разделы и сохраняет успешно загруженные страницы.

## ASTAT BLACK OPS — сохранение черновика отчёта

При временной недоступности истории серверных версий сохраняется возможность локального экспорта. Ошибки доступа останавливают действие.

## ASTAT BLACK OPS — временная линия отчёта

Добавлена хронологическая сводка доступных записей с UTC и ссылками на источники. Записи без корректной даты пропускаются.

## ASTAT BLACK OPS — проверка временной линии

Выделена обработка дат и идентификаторов временной линии. Добавлен тест сортировки UTC и пропуска некорректных записей.

## ASTAT BLACK OPS — ограничения выгрузки

Отчёт перечисляет разделы, достигшие лимита, и отдельно сообщает об ошибках загрузки.

## ASTAT BLACK OPS — повторная проверка NEMESIS

Добавлена запись результата ручной проверки решения в локальный план. Импортированные результаты требуют повторного подтверждения.

## ASTAT BLACK OPS — передача проверки NEMESIS

Результат проверки включается в сводку передачи с проверкой серверного лимита 4000 символов. Перед отправкой повторно сверяется содержимое.

## ASTAT BLACK OPS — публичное описание проверки NEMESIS

Обновлены RU/EN страницы и документация. Добавлена проверка раскрытия ручной повторной проверки и лимита передачи.

## ASTAT BLACK OPS — сравнение DNS SHADOW

При сравнении снимков отдельно отображаются сохранённые коды DNS, включая отсутствие кода в старых снимках.

## ASTAT BLACK OPS — согласованность DNS SHADOW

Сравнение отклоняет несовместимые коды DNS при одинаковом хеше и недопустимые коды. Старые снимки без кода поддерживаются.

## Web Lab · навигация

Добавлен переход к следующему незавершённому упражнению.

## Web Lab · прогресс по сценариям

Добавлены счётчики выполнения по сценариям.

## Web Lab · восстановление

Добавлено локальное сохранение и восстановление прогресса.

## Web Lab · проверка формата

Усилена проверка сохранённого прогресса.

## Web Lab · повтор ошибок

Добавлен повтор неверных прогнозов после первого прохода.

## Operation Workflow · цепочки

Исправлено отображение независимых цепочек при наличии цикла.

## Operation Workflow · неполный граф

Исправлен расчёт цепочек при отсутствующих предпосылках.

## Публичное описание · Web Lab

Синхронизировано описание учебных возможностей на русском и английском.

## Release SBOM · регрессия

Проверки манифеста включены в CI.

## Portable · целостность

Добавлена проверка содержимого по манифесту и регрессии в CI.

## Выпуск · согласованность SBOM

Добавлена сверка инвентаря Desktop и сайта.

## Operation Center · фильтр

Добавлен выбор статуса в списке операций.

## ASTAT BLACK OPS — страницы Vulnerability Hunter

Desktop позволяет просматривать следующие и предыдущие страницы совпадений NVD для точного CPE актива. Сервер проверяет границы индекса и доступ к активу при каждом запросе. Страницы отражают текущую выдачу NVD и могут меняться между запросами.


Target Matrix: добавлены доступные названия выбора начального и конечного узлов и объявление результата поиска для экранного диктора. Полная проверка доступности остаётся открытой.


Поиск пути Target Matrix использует множество идентификаторов для проверки концов связей при построении графа.


Добавлено локальное сравнение двух JSON временных шкал с учётом повторов. Исходные заметки не изменяются. Smoke прошёл.


Сравнение временных шкал показывает контекст изменившихся записей и их время в UTC.


Сравнение временных шкал экспортирует проверяемую сводку без текста заметок с SHA-256 обеих сериализаций. Сводка не подписана.


Перед сохранением отчёта Desktop показывает рекомендации по отсутствующим или пустым разделам Markdown. Проверка структуры не подтверждает достоверность выводов.


Проверка структуры отчёта учитывает незаполненные шаблонные поля и пропускает заголовки внутри блоков кода.


Сохранённое сравнение планов NEMESIS проверяется повторным построением из обоих исходных планов.

## ASTAT BLACK OPS — время сводок Black Vault

Сохранённые сводки ключей Black Vault требуют время UTC. Сравнение отклоняет обратный порядок снимков. Проверки Smoke прошли.


## ASTAT BLACK OPS — завершение расписания SHADOW

SHADOW различает завершённое расписание, остановку и ошибку поставщика при отсутствии следующего запуска. ServerChecks прошли.

## ASTAT BLACK OPS — состояние SHADOW в Desktop

Desktop показывает завершённое расписание SHADOW отдельно от остановленного и отображает ошибку поставщика.

## ASTAT BLACK OPS — повторная проверка SHADOW

Фоновый SHADOW повторно проверяет ограничения аккаунта после получения блокировок PostgreSQL перед сохранением результата.

## ASTAT BLACK OPS — проверка блокировки SHADOW

Добавлен PostgreSQL-сценарий блокировки участника во время ожидания фонового SHADOW. Сценарий проверяет остановку расписания без записи наблюдения.

## ASTAT BLACK OPS — точное время пересмотра

Desktop сохраняет точное время пересмотра Black Vault при изменении причины или удержания без смены даты. Добавлены проверки часового пояса. ServerChecks и Desktop Release прошли.

## ASTAT BLACK OPS — страницы Target Matrix

Target Matrix загружает до 50 страниц сущностей и связей с проверкой повторов. Поиск пути использует загруженные записи за пределами визуального графа. Список подробностей ограничен для отзывчивости. ServerChecks и Desktop Release прошли.

## ASTAT BLACK OPS — поиск узлов матрицы

Выбор узлов пути Target Matrix поддерживает поиск по названию и типу. Выбранные узлы сохраняются при изменении фильтра. Desktop Release собран.


## ASTAT BLACK OPS — проверка фактов связей

Принятие факта связи требует принятых фактов с источниками на обоих концах. Отказ остаётся доступен независимо от состояния узлов.


## ASTAT BLACK OPS — строгий экспорт матрицы

Экспорт строгого пути отклоняет узлы-факты без источника. Поля поиска узлов оформлены в общей тёмной теме.
## ASTAT BLACK OPS — материалы итогового отчёта

Закрытие операции требует независимого принятия процитированных материалов.
## ASTAT BLACK OPS — проверка передачи

Передача материала требует независимого принятия источника.
## ASTAT BLACK OPS — цепочка хранения итоговых материалов

Закрытие операции проверяет цепочки хранения процитированных материалов.
## ASTAT BLACK OPS — проверка ссылок комнат

Материалы в сообщениях должны быть приняты другим участником.
## ASTAT BLACK OPS — выбор материалов комнаты

Список материалов для ссылки в сообщении загружается постранично.

## ASTAT BLACK OPS — порядок страниц материалов

Экспорт отчёта и выбор материалов комнаты проверяют порядок времени и ID на границах страниц. Добавлены проверки нарушения порядка.

## Portable 6bba8de

Подготовлен и проверен portable-пакет Windows x64. Проверены структура архива и отсутствие закрытых файлов.

## ASTAT BLACK OPS — материалы актива

Просмотр материалов актива проверяет принадлежность каждой записи выбранному активу и порядок страниц, ограничивает загрузку 5000 записями. Desktop Release и smoke-тесты прошли.

## ASTAT BLACK OPS — история ревизий поверхности

История ревизий актива загружается по ID до 5000 записей. Сервер проверяет членство и право ReadSurface, Desktop проверяет порядок. Добавлены проверки курсора API. Server и Desktop Release собраны.

## ASTAT BLACK OPS — проверка страниц ревизий

Desktop проверяет строго возрастающие ID ревизий поверхности. Smoke-тесты и Desktop Release прошли. Исправлена проверка пустой страницы в интеграционном скрипте.

## ASTAT BLACK OPS — источники фактов поверхности

Создание и исправление факта Surface Analyzer требуют источника минимум из трёх символов. Проверка выполняется сервером и Desktop. Добавлены API-проверки. Server и Desktop Release собраны.

## ASTAT BLACK OPS — очередь пересмотра

Desktop проверяет порядок сроков и идентификаторов на границах страниц очереди Black Vault.

## ASTAT BLACK OPS — стоимость bcrypt

Учебная проверка метаданных отмечает стоимость bcrypt вне диапазона 4–31. Smoke-тесты прошли.

## ASTAT BLACK OPS — смешанные схемы хранения

Учебная проверка метаданных отмечает использование разных схем и рекомендует проверить план миграции. Smoke-тесты прошли.


## ASTAT BLACK OPS — длина соли

Учебная проверка отмечает соли короче 128 бит для ручной проверки рекомендаций схемы.


## ASTAT BLACK OPS — ссылки при оценке гипотез

Экспорт Tactical Review требует выбранные ссылки без неизвестных ID для ручной отметки подтверждения. Desktop отключает недоступную отметку. Формальная проверка не подтверждает истинность гипотезы.


## ASTAT BLACK OPS — ссылки Tactical Review

Проверка отмечает неизвестные GUID независимо от версии UUID, включая устаревшие идентификаторы. Добавлен регрессионный тест.


## ASTAT BLACK OPS — квитанции процессов

Проверка квитанций создания процессов отклоняет повторяющиеся JSON-поля, включая вложенные. Добавлен регрессионный сценарий.


## ASTAT BLACK OPS — последовательность SHADOW

Сводка серии проверяет строгий порядок времени и соответствие типа изменения соседним хешам. Добавлены проверки несогласованных квитанций.


## ASTAT BLACK OPS — основания изменения доступа

Сервер отклоняет управляющие символы и переносы строк в причинах изменения роли и разрешений. Добавлена проверка серверного защитного условия.


## ASTAT BLACK OPS — статусы операций

Desktop и сервер используют общий перечень допустимых переходов статуса. Закрытые операции не имеют переходов. Проверки согласований и отчёта остаются на сервере.


## ASTAT BLACK OPS — условия переходов

Общие правила определяют необходимость итогового отчёта и согласования активации. Сервер и Desktop используют эти правила при закрытии операции.


## ASTAT BLACK OPS — блоки кода в отчёте

Проверка структуры отчёта учитывает длину ограждений Markdown и игнорирует содержимое блоков кода.


## ASTAT BLACK OPS — повторные разделы отчёта

Desktop предупреждает о повторяющихся заголовках обязательных разделов. Заголовки внутри блоков кода игнорируются.


## ASTAT BLACK OPS — повтор создания процесса

Добавлен повтор запроса пользовательского процесса с сохранением идентификатора при потере ответа.

## ASTAT BLACK OPS — ошибки ответа процесса

Добавлен повтор при ошибках шлюза и повреждённом ответе JSON, а также регрессионная проверка клиента.

## ASTAT BLACK OPS — повтор готовых шаблонов

Desktop предлагает повтор запроса готового шаблона с исходным идентификатором при потере ответа. Локальная сборка Desktop и целевая проверка клиента выполнены.

## ASTAT BLACK OPS — содержимое подтверждения шаблона

Desktop проверяет наличие названия, описания и допустимого приоритета каждой задачи в ответе готового шаблона. Проверка не удостоверяет точный текст задач. Добавлены проверки неполных ответов.

## ASTAT BLACK OPS — точное подтверждение шаблонов

Сервер и Desktop используют общие определения девяти шаблонов. Клиент сверяет названия, описания и приоритеты с определением. Сборка сервера и целевые проверки всех шаблонов прошли.

## ASTAT BLACK OPS — отмена анализа PNG

Проверка структуры и CRC PNG принимает отмену во время обработки блоков. Общий анализ метаданных передаёт токен отмены. Сборка Core и целевой тест прошли.

## ASTAT BLACK OPS — текстовые метаданные PNG

Локальный анализ читает tEXt, zTXt и iTXt с ограничением размера распаковки и общего объёма текста. Desktop показывает сокращённое содержимое, сравнение учитывает изменения текста. Отправка сводки не включает текст. Сборка Desktop и целевые проверки прошли.

## ASTAT BLACK OPS — ограничения заголовков PNG

Чтение текстовых блоков ограничивает размер сжатого входа и полей заголовка iTXt. Добавлены проверки превышения лимитов. Сборка Core и целевые проверки прошли.

## ASTAT BLACK OPS — CRC текста PNG

Исправлена передача текста в итоговый отчёт изображения. CRC текстового блока отображается в Desktop и учитывается при сравнении. Целевая проверка прошла.

## ASTAT BLACK OPS — предупреждение при экспорте метаданных

Desktop запрашивает подтверждение перед экспортом отчёта с текстом PNG или полями EXIF. Отмена закрывает диалог без сохранения. Сборка Desktop прошла.

## ASTAT BLACK OPS — краткая сводка изображения

Desktop экспортирует отдельный JSON с форматом, размером, SHA-256, геометрией и счётчиками. Текст PNG и поля EXIF исключены. Хеш и размеры остаются в сводке. Сборка Desktop и целевая проверка прошли.

## ASTAT BLACK OPS — просмотр больших папок

Локальный терминал хранит не более 101 имени при сортировке списка. Целевая проверка подтвердила выдачу первых 100 имён. Обход папки по-прежнему читает все записи.

## ASTAT BLACK OPS — проверка цепочки

Редактор Desktop выполняет предварительный локальный прогон текущего ввода и показывает размеры входа и выхода каждого шага. Основной результат инструмента сохраняется до подтверждения запуска. Сборка Desktop прошла.

## ASTAT SPECTRE — безопасный экспорт CSV

Экспорт нейтрализует формулы в полях соединений после пробелов, управляющих символов и BOM. Сборка Core и целевая проверка прошли.

## ASTAT BLACK OPS — строки ошибочных ссылок

Предварительная проверка отчёта показывает до 50 номеров строк с некорректными ссылками. Текст ссылок в диагностике не выводится. Сборка Desktop и целевая проверка прошли.

## Black Vault — проверка скачивания

Desktop сверяет ID материала, размер, SHA-256 ответа и хеш из списка материала перед сохранением или созданием резервной копии. Буфер очищается после сохранения или отмены. Сборка Desktop и целевая проверка прошли.

## Black Vault — сверка копии перед восстановлением

Desktop сравнивает хеш копии с хешем выбранного материала перед отправкой на сервер. Если хеш материала отсутствует, сверка с записью недоступна. Локальное сохранение копии остаётся доступным. Сборка Desktop и целевая проверка прошли.

## BLACK OPS — основание передачи

Сервер и чтение метаданных передачи используют общую проверку причины. Скрытые символы форматирования и переносы строк отклоняются. Сборка Server и целевая проверка прошли.

## SPECTRE — качество захвата

Экспорт оценки v2 содержит число обрезанных и неклассифицированных пакетов и отметку о неполных временных метках. Проверка сверяет эти поля с исходной сводкой.

## SPECTRE — сводка операции

Сводка SPECTRE указывает число неклассифицированных пакетов и полноту временных меток. Порядок протоколов при равных счётчиках стабилен.

## Operation Workflow — граф задач

Столбцы графа рассчитываются по зависимостям в Core. Задачи с неразрешёнными зависимостями отображаются в последнем столбце.

## Operation Workflow — фокус графа

При просмотре части графа столбцы сохраняют порядок зависимостей полного набора задач. Desktop успешно собран.

## Operation Workflow — идентификаторы квитанции

Сервер возвращает идентификаторы операции и запроса в квитанции создания процесса. Клиент проверяет оба идентификатора перед обработкой результата.

## Operation Workflow — повтор старых запросов

При повторе ранее сохранённой квитанции сервер добавляет идентификаторы операции и запроса из проверенного ключа записи. Это сохраняет совместимость с квитанциями предыдущей версии.

## BLACK OPS — основания статусов задач

Сервер отклоняет причины изменения статуса с управляющими символами и переносами строк. Это сохраняет читаемость журнала операций.

## BLACK OPS — версия стилей

Ссылки на таблицу стилей содержат часть SHA-256 файла. Проверки четырёх страниц сверяют версию с содержимым, чтобы браузер обновлял оформление каталога.

## Black Vault — подтверждение восстановления

Квитанция загрузки содержит ID операции и признак шифрования. Desktop проверяет операцию, материал, размер, SHA-256 и сведения о ключе перед подтверждением восстановления.

## Black Vault — проверка скачивания

Ответ скачивания содержит ID операции. Desktop проверяет его вместе с ID материала и контрольной суммой.

## Black Vault — причина смены ключа

Сервер проверяет однострочную причину смены ключа длиной до 800 символов и отклоняет скрытые управляющие символы.

## HYDRA — проверка сценариев

Импорт ограничен 16 КиБ UTF-8. Названия и вопросы сценария отклоняют скрытые символы форматирования.

## HYDRA — чтение пакета

Проверка пакета принимает UTF-8 с BOM, отклоняет повреждённую кодировку и учитывает отмену до чтения.
