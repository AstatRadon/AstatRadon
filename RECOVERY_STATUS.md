Этап 1. Контрольная точка перед Community & Intelligence. Решение содержит Core, Application, Infrastructure, ASP.NET Core Server, WinForms Startup и два проекта проверок. PostgreSQL accounts хранит UUID и строковые роли, подтверждение email и сессии. Отдельная серверная политика полномочий, защищённая привязка Owner и числовой ASTAT ID отсутствуют. Клиент 0.1.5 поставляется бинарно, исходные XAML отсутствуют. На сервере используются Npgsql и MailKit. Чат, новости и Control Center не реализованы. Проверки сервера охватывают регистрацию, одноразовый код, вход, обновление и выход через локальные PostgreSQL и Mailpit. Изменённый README и папка сайта были незакоммиченными и включаются в эту контрольную точку.

## Этап 2 — основа ролей и ASTAT ID

- Добавлена миграция с PostgreSQL BIGINT последовательностью 1..100000000000000. Существующие строки получают уникальные числовые ID, UUID аккаунта сохраняется.
- Профильный API теперь возвращает AstatId как число.
- Добавлена серверная конфигурация OwnerBootstrap:AccountId. При --migrate она назначает Owner только подтверждённому аккаунту и отказывает при конфликте с уже назначенным Owner.
- Добавлена проверка иерархии ролей и endpoint `POST /account/admin/roles`: только подтверждённая учётная запись с действующей сессией может менять роль пользователя ниже себя. Нельзя назначить Owner через API или менять собственную роль.
- Миграция создаёт журнал смены ролей с инициатором, целью, действием, причиной и временем. Запись аудита и смена роли выполняются одной транзакцией.
- Сборка AstatRadon.Server прошла без ошибок (6 существующих nullable warnings в Core). Миграцию против рабочей базы и production не запускал.

## Этап 3 — ASTAT Control Center (локальная реализация)

- Добавлен закрытый веб-интерфейс `/control`: вход с существующей учётной записью, токен хранится только в памяти вкладки, интерфейс принимает только подтверждённые сессии Owner/Admin/Moderator.
- Реализованы статистика Overview, System Health, поиск аккаунтов по ASTAT ID/UUID/username/email, безопасное назначение ролей, аудит и история действий.
- Добавлена модерация с обязательной причиной: предупреждение, временная/постоянная блокировка, мут, снятие санкций, отзыв сессий. Moderator ограничен обычными Member/Guest; Owner защищён.
- Добавлен сброс пароля по одноразовой ссылке и коду через настроенный SMTP, сброс отзывает активные сессии и ограничен тремя запросами в час. Удаление аккаунта выполняется как анонимизация с сохранением ASTAT ID и аудита, с вводом username и подтверждением.
- API и интерфейс собраны; `node --check` для UI-скриптов и `git diff --check` прошли. Проверены только локальные исходники. PostgreSQL-миграцию, SMTP-поток с реальным ящиком и production VPS не запускал. Разделы Community, Newsroom и Platform Settings остаются для соответствующих этапов 4, 7 и 8.

## Этап 4 — официальные контакты

- Добавлена singleton-таблица настроек платформы и идемпотентная миграция с пустыми значениями по умолчанию.
- `GET /platform/settings` публично возвращает только SupportEmail, OfficialGitHubUrl, OfficialWebsiteUrl и PlatformName. `AccountClient` получил методы чтения и обновления.
- `PUT /account/admin/platform-settings` доступен только Owner; HTTPS и формат контактов проверяются на сервере, аудит содержит список изменённых полей без прежних/новых значений.
- В ASTAT Control Center добавлена Owner-only форма Platform Settings. Поля пусты и показывают «Не указано», пока владелец сам их не настроит.
- Сборка и локальная публикация сервера прошли без ошибок; PostgreSQL-миграция и production-развёртывание не выполнялись. В исходниках WinUI нет восстановленной оболочки/страниц для отображения контактов, поэтому подключён API-клиент, а отображение в разделах приложения будет привязано при реализации Gateway и профилей.
- По постоянному разрешению владельца обновлён основной сайт `astatradon.online`; ZIP собирается из 8 частей с проверкой размера и SHA-256. Затем опубликованы Control Center `/control/`, ASP.NET API, PostgreSQL 18 и systemd-служба. У `_RoMaNtIk_` восстановлена подтверждённая роль Owner, ASTAT ID `1`; сессии не переносились. API доступен только через Nginx HTTPS proxy на localhost. Проверены публичные health/API, HTML панели, защищённый 401 и SMTP endpoint reachability.
- Nginx и предыдущие релизы сохранены в `/srv/astatradon/backups/control-before-20261129/`, `/srv/astatradon/releases/site-20261129-download` и `/srv/astatradon/releases/site-20261128-231322`; предыдущие релизы — `/srv/astatradon/releases/site-20261129-control` и `/opt/astatradon/releases/api-20261129-control`; новый Community API — `/opt/astatradon/releases/api-20261129-community`, активный сайт с portable 0.1.6 — `/srv/astatradon/releases/site-20261129-portable`. Владелец выставил UpCloud incoming default на Accept; UFW на VPS остаётся default deny с разрешениями 22/80/443. Gmail SMTP TLS/auth на 587/465 успешны. Сквозная тестовая регистрация получила HTTP 202 после передачи письма Gmail; временная запись удалена; владелец позднее подтвердил доставку письма и успешную активацию ссылки. SMTP-секрет находится только в root-only `/etc/astatradon/api.env`.


## Этап 5 — ASTAT Gateway (основной входной поток реализован)

- Из-за отсутствия исходников WinUI Desktop Gateway встроен в сохранённый полноэкранный запускатель, который уже использовался desktop-ярлыком. После 15-секундной заставки он показывает один и тот же экран без закрытия окна: вход, регистрация, повтор письма подтверждения, восстановление пароля.
- API использует `https://astatradon.online/api/` и существующий `AccountClient`. После входа загружается серверный профиль и проверяется EmailConfirmed. Новая сессия записывается в `%LOCALAPPDATA%/AstatRadon/session.dat` в DPAPI CurrentUser — в формате, совместимом с бинарным Desktop-клиентом; `api` записывается в его LocalStore. Подтверждённая remember-сессия автоматически обновляется и проверяется при следующем старте.
- После авторизации запускается прежняя WinUI-сборка, затем заставка плавно исчезает. Фон Gateway — 64 анимированных узла, максимум 3 связи на узел, мягкое оранжевое свечение и тонкие метки; таймер останавливается при сворачивании окна. Режим `--gateway-only` нужен для локального осмотра экрана без сетевого входа.
- Визуально проверены заставка и Gateway, переключение вкладок «Регистрация» и «Восстановление». Тестовый осмотр не отправлял login/register запросы и не использовал пароль аккаунта.
- `dotnet build AstatRadon.sln -c Release` и публикация `scripts/Build-Startup.ps1` прошли: 0 ошибок, 3 предупреждения nullable в прежнем коде запуска. Сохранена предыдущая версия `artifacts/startup/AstatRadon.pre-gateway.exe`. Ярлык `Desktop/AstatRadon.lnk` обновлён и указывает на новый `artifacts/startup/AstatRadon.exe`; устаревшие ярлыки проекта очищены.
- Windows не предоставил автоматическое действие закрепления taskbar. Новый ярлык готов; владельцу нужно нажать правой кнопкой по `AstatRadon.lnk` на рабочем столе → «Показать дополнительные параметры» → «Закрепить на панели задач».
- Ограничение: оболочка WinUI поставляется только бинарником. Выход из неё пока возвращает на её обычную страницу входа, а прямой запуск `AstatRadon.Desktop.exe` обходит экран запуска; защищённые API всё равно требуют действующую серверную сессию. Полный возврат logout в Gateway и принудительная блокировка локальной оболочки потребуют восстановления исходников Desktop/XAML.
## Community & Intelligence · portable 0.1.6

- ASTAT Nexus: six persisted PostgreSQL channels, role-filtered reads, role-based publishing policies, text-only messages, replies, own-message edits/deletes, moderation deletion, pinning, search, author ID/avatar/role, reports and moderator queue. API uses the existing HTTPS session and per-IP limiter.
- ASTAT Dispatch: categorized news, pinning, per-account read receipts. Every write route requires `Owner`; authorship is the server actor, not a client-supplied identity.
- ASTAT Identity: profile fields and per-field visibility stored separately from account credentials. Username and public ID are not writable. Public profile responses exclude email, session, IP and other account secrets. The public ID is rendered D15 and can be copied.
- ASTAT Arsenal: eight categorized tool groups with search, favorites and recent operations. Local hash, file metadata/signature, text, JSON, URL, password and UUID operations run in the browser. RDAP and DNS use named public services; unrelated external checks remain `API Required` or `Coming Soon`.
- ASTAT Control Center gained Owner-only Newsroom, per-channel publishing policies, and moderation report queue. Main site links to `/workspace/`.
- Additive PostgreSQL schema was applied on the VPS. New immutable releases are `/srv/astatradon/releases/site-20261129-community` and `/opt/astatradon/releases/api-20261129-community`; current symlinks point to these releases. Previous release and database/config backups are in `/srv/astatradon/backups/community-before-20261129/`.
- `/workspace/` now serves the Community & Intelligence UI. Nginx proxies `/community`, `/dispatch` and `/profiles` to the API. API service restarted successfully after migration.
- Portable `AstatRadon-0.1.6-win-x64.zip` includes the Gateway launcher, original WinUI client and start instructions. Download metadata and SHA-256 chunk manifest were regenerated. No local session, database or SMTP secret is included.
- Windows launcher was published side-by-side under `artifacts/startup/releases/community-20261129-01`; existing app process remained open. Desktop shortcut now targets this release. Windows did not expose an automatic taskbar pin action; manual pin remains necessary.
- No automated or manual feature tests were run per owner instruction. Release builds and the server-side schema migration were performed to produce/deploy the implementation. Production HTTP flows remain untested in this turn.

## Текущая точка — Community & Intelligence 0.1.6

Выполнены все 12 этапов дорожной карты. Gateway и прежний WinUI-клиент сохранены; из Gateway открывается браузерный Community & Intelligence. Сайт и API задеплоены отдельными immutable-релизами после резервной копии PostgreSQL, API, сайта и Nginx. Миграция таблиц Community завершилась. На Windows собран новый side-by-side запускатель и portable ZIP 0.1.6; единственный ярлык обновлён. Автоматические/ручные функциональные тесты по просьбе владельца не запускались; production HTTP flows в этой итерации не проверялись.

Ограничения: исходные XAML-страницы отсутствуют; прямой запуск старого `AstatRadon.Desktop.exe` минует Gateway. Инструменты, которым нужен локальный агент, API-ключ или полноценная локальная evidence-база, показываются как Coming Soon/API Required. Taskbar pin Windows не закрепил автоматически.

Точка отката production: `/srv/astatradon/backups/community-before-20261129/`; прежние symlink releases сохранены. Актуальные release paths записаны выше.


## Gateway route correction · 0.1.7

- Fixed PublicApi in Gateway.cs from /api/ to the domain root, matching production reverse proxy routing.
- Published a side-by-side startup release rtifacts/startup/releases/auth-root-20261129-01; desktop shortcut now targets it.
- Current API returns 200 at /api/health and recognizes /auth/login at the domain root.


## Gateway route correction · 0.1.7

- Fixed PublicApi in Gateway.cs from /api/ to the domain root, matching production reverse proxy routes.
- Published side-by-side startup release rtifacts/startup/releases/auth-root-20261129-01; desktop shortcut and taskbar pin now point to the updated launcher.
- /api/health responds HTTP 200; /auth/login reaches the authentication handler instead of returning Nginx 404.
- Portable package SHA-256: 7740584b5733fa25f6a11912166e34789ab11ae7a419d4baaebe75f582689891.


- Portable 0.1.7 is published on the main site; active static release /srv/astatradon/releases/site-20261129-017. The compatibility /api/ proxy is in Nginx; its pre-change configuration is in the backup folder under 
ginx-site-before-api-alias-*.


## Текущая точка · Status 0.4.33 · 2026-11-29

Health backend now checks HTTPS Website and download manifest and stores their samples in the existing 30-day history. Local release candidates 0.4.33 built; Desktop shortcut and taskbar pin target the new launcher. Automated tests and screen interaction were not run per instruction. Production was not changed; deployment remains gated on integration and live verification.

## Текущая точка · Control Center health 0.4.34 · 2026-11-29

Панель владельца показывает детальные состояния тех же компонентов, что и публичный Status endpoint; если маршрут на текущем сервере отсутствует, отображает явное сообщение. Сборки Desktop/API и Website-кандидат завершены; ярлыки обновлены. Тестовые наборы и экран не использовались; production не менялся.

## Текущая точка · Academy editor 0.4.35 · 2026-11-29

Control Center получил Owner-only JSON-редактор учебной программы. Каталог хранится в общей PostgreSQL базе и используется сайтом и Desktop; quiz-ответы удалены из публичного файла и проверяются на сервере перед начислением XP. Собраны версии 0.4.35, ярлыки обновлены. Тесты и экран не использовались; production не менялся.

## Текущая точка · Academy 0.4.36 · 2026-11-29

Owner-only редактор и общий каталог курсов собраны в кандидатах 0.4.36; ответы не выдаются публичным клиентам, проверка перед XP выполняется backend. Сохранены все девять обязательных ID курсов. Ярлыки указывают на новую сборку. Тесты и экран не использовались; production не менялся.


## Resume · local 0.4.37
Support ticket assignment is available in the local Desktop/site candidate using the shared API. The candidate archives are recorded in CHANGELOG.md. Production remains unchanged. Continue remaining P0/P1 implementation; no test/screen use requested. Isolated API/migration verification and production approval are still required before deployment.



## Resume · local 0.4.38
Public profile activity is now opt-in and read-only from Forum topics/replies. Candidate hashes are in CHANGELOG.md. Continue remaining Intelligence Evolution implementation using existing API/schema. Production has not been changed; isolated integration and explicit release approval remain required.



## Resume · local 0.4.39
Native Identity now displays activity only when the profile owner has enabled it. Candidate hashes are in CHANGELOG.md; local Desktop shortcuts target 0.4.39. No production publish has occurred.



## Resume · local 0.4.40
Profile responses now send no-store/nosniff. Latest local candidates are listed in CHANGELOG.md. Continue remaining implementation; no production deployment was made.



## Resume · local 0.4.41
Owner Dispatch create/edit/delete is now transactionally audited. Root docs track the current source state. Continue remaining Intelligence Evolution scope; isolated migration/API verification, backup/rollback and production approval remain separate release gates.



## Resume · local deployment prep 0.4.41
A local-only API/site deployment-preparation package is available. It includes Nginx /profiles/ proxy route and checksums, excludes secret-looking files, and has not contacted production. Remaining release gates: isolated backend/database verification, exact current VPS backups, rollback rehearsal and separate owner approval.



## Resume · local 0.4.42
Control Center has a separate role-gated Moderation queue backed by an audited API action path. Candidate checksums are in CHANGELOG.md. Production is untouched; isolated migration/API verification and owner approval remain release gates.


## Resume · local 0.4.43
The native WinUI app now displays the same server-backed Moderation queue as Control Center and opens the existing permission-checked actions for a selected ASTAT ID. Desktop/API, Website and server-preparation candidates are recorded in CHANGELOG.md; the server bundle SHA-256 is `840C0855F3D263EDFC77B987233B8D63796F09C70784A033989D028D0AEE647B`. The shortcut and existing taskbar link target the 0.4.43 launcher. Tests/screens and production changes were not performed. Continue with remaining Intelligence Evolution implementation; deployment gates stay separate.


## Resume · local 0.4.45
Nexus now has a role-checked SSE event stream backed by the existing API and database. The WinUI client reconnects automatically and uses 30-second polling as fallback. Local Desktop, Website and API candidates are recorded in CHANGELOG.md; shortcuts now point to 0.4.45. Production is unchanged, so the event stream is not yet live there. Continue the remaining original requirements; release gates remain pending.

## Resume · local 0.4.46
Nexus SSE now rechecks live session/channel access on each message event and keepalive. Candidate hashes are in CHANGELOG.md; Desktop shortcut and taskbar link target 0.4.46. Production remains unchanged, and the goal continues with remaining implementation and gated release work.

## Resume · local 0.4.48
Website Nexus now receives shared authenticated SSE invalidations alongside native Desktop; the browser coalesces bursts before refreshing the canonical backend history. Candidate hashes are in CHANGELOG.md; Desktop shortcuts target 0.4.48. Production remains unchanged.

## Resume · local 0.4.49
Removed the stale Desktop Releases version and stamped selected release versions into Desktop/API assembly metadata; the packaged Desktop assembly reports 0.4.49.0. Candidate package hashes are in CHANGELOG.md; shortcut/taskbar link target 0.4.49. Production remains unchanged.

## Resume · local 0.4.50
Updated Desktop and server public-source HTTP User-Agent values to carry the stamped release version, removing stale hard-coded versions. Candidate hashes are in CHANGELOG.md; shortcuts target 0.4.50. Production remains unchanged.

## Resume · local 0.4.51
Website chat now has a 30-second history recovery fallback while visible, with timer cleanup on logout. Candidate hashes are in CHANGELOG.md; shortcuts target 0.4.51. Production remains unchanged.

## Resume · local 0.4.52
Native Releases can verify a selected downloaded artifact against its published byte size and SHA-256. The portable Desktop/API package is `artifacts/AstatRadon-0.4.52-win-x64.zip` (SHA-256 `60570EB5AF1D3EA858E6CCB6A813FE1B4C9EE72273083CB7C0C95CB1E3D23ED5`). Desktop and existing taskbar shortcuts target the new package. Build completed; tests/screen review were not run. Production is unchanged; remaining work continues under the original Intelligence Evolution scope and release gates.

## Resume · local 0.4.53
Website Releases now verifies selected downloads locally using the catalog size and SHA-256, with a 256 MiB browser memory cap and clear distinction from publisher-signature verification. Desktop/API archive hash: `D95C93742D49458DF6E461A7C92CF293E7A699EFD18BF05C63BFFEB678C8AC66`; Website candidate hash: `816951522AEC0A1636D288C07B05C1AD030D2142804983A01128276220B41479`. Desktop and taskbar shortcuts target 0.4.53. Builds completed; tests/screen review and production deployment were not performed.

## Resume · local 0.4.54
Native Forum topic and reply authors now open ASTAT Identity and show the stable ASTAT ID. Desktop/API, Website, and server-preparation package hashes are recorded in CHANGELOG.md. Desktop/taskbar shortcuts target 0.4.54. Builds completed; tests/screens were not used. VPS was inspected read-only; deployment remains gated.

## Resume · local 0.4.55
Native Identity now edits profile fields and per-field visibility in one dialog instead of sequential prompts. Username/ASTAT ID remain immutable; updates use the existing shared API. Desktop/API, Website, and server-preparation candidates are recorded in CHANGELOG.md; shortcuts target 0.4.55. Build completed; tests/screens and production deployment were not performed.

## Resume · local 0.4.56
The Website Achievements catalog now draws a unique, accessible SVG mark for each of the ten server catalog achievement codes, within the existing technological hexagon and rarity palette. Desktop/API, Website, and server-preparation hashes are in CHANGELOG.md; shortcuts target 0.4.56. Build completed; tests/screens were not used. Production remains unchanged.

## Resume · local 0.4.57
Homepage workspace preview is interactive across seven product sections; its Arsenal panel performs JSON, SHA-256, Base64 and URL parsing locally and labels all sample content as demo. Desktop/API, Website, and server-preparation candidates are recorded in CHANGELOG.md; shortcuts target 0.4.57. Build completed, tests/screens not used; production unchanged.

## AstatRadon 0.5.0 Platform Overhaul · 2026-11-30

- Created work branch `codex/astatradon-0.5.0-overhaul` from baseline `b84893e`; preserved the pre-existing nested website repository changes.
- Fixed a Desktop auth policy mismatch: startup no longer reads or refreshes legacy DPAPI-protected sessions, clears the previous saved token, and requires a fresh email/password sign-in unless Device Trust has been explicitly enrolled and enabled. Remembered-session defaults are off in both auth view models.
- Follow-up audit found the separate Windows launcher Gateway still unconditionally saved/restored DPAPI tokens. Removed that path, made the launcher clear its legacy session file at startup, and added a smoke regression guard for the launcher path.
- Added shared WinUI color tokens and a consistent rounded, bordered card treatment through the common card component; the Gateway states that trusted automatic sign-in is not yet available.
- Grouped the sidebar into the requested six navigation areas with Russian display names and unchanged internal route identifiers.
- Added a show/hide password control and a local registration password complexity hint in ASTAT Gateway.
- Added authenticated API routes for listing sessions, revoking one session, and revoking all sessions. Additive PostgreSQL fields retain a stable family, hashed install ID, device label, timestamps, and last IP; expired session metadata is purged by the background maintenance loop.
- Added full TOTP account protection: AES-GCM encrypted authenticator secret, expiring enrollment proof, replay-protected TOTP login, ten one-use hashed recovery codes, explicit disable with password+factor and global session revocation. Both the Windows Gateway and website login accept the second factor; Community includes enrollment/disable controls.
- Fixed a pre-existing invalid unquoted error message in the workspace JavaScript that stopped the full browser script from parsing; `node --check` passes after correction.
- Added smoke coverage for opt-in default, legacy-session removal, absence of startup refresh/API validation, and the actual launcher save/restore path. The current smoke suite passes 9 checks. `dotnet build AstatRadon.sln -c Release` previously succeeded (0 errors, 556 warnings); latest API build succeeds with 0 warnings/errors, Startup builds with 3 project warnings, and Desktop's prior rebuild succeeded with 553 warnings.
- Rebuilt the Server after the session API/migration update (0 warnings, 0 errors). The isolated `Test-CommunityApi.ps1` PostgreSQL integration run passed, including account scoping, revocation, token rotation, and replay rejection.
- The API remains shared between Desktop and website. Additive migrations were applied only to isolated test PostgreSQL. Complete security audit remains open.
- Ongoing specification checklist and release gates: `docs/PLATFORM_OVERHAUL_0.5.0.md`. This is an unfinished local change set, not a 0.5.0 release; no production site/API/database changes were made.
- Device Trust now covers signed one-use login, hashed trust-token rotation and replay revocation, MFA TOTP/recovery proof, strict-IP and installation/SID pseudonym checks, password-confirmed individual/all-device revocation, and login session creation. Desktop adds opt-in startup, DPAPI CurrentUser storage and a settings panel. The Gateway's policy copy now reflects these controls. Latest verification: Server build 0 warnings/errors; Desktop build 530 warnings/0 errors; full isolated Community API suite including strict-IP and all-channel Nexus search with channel metadata passed; smoke suite passed 13 checks; `git diff --check` passed. Desktop common search spans authorized Forum/Nexus/Dispatch data and the local Academy catalog/investigation notes. The trusted-startup prompt now accepts fresh TOTP or a one-time recovery code without persisting it. TPM key custody, runtime UI tests, and login notification/history remain open. No production changes were made.
- Login security history is now in place: successful password/TOTP and trusted-device sign-ins are recorded in the same transaction as session creation; account-only API history and read endpoints power a Desktop header unread count and review dialog, plus a Settings history list. Events older than 180 days are removed by existing background maintenance. Updated API integration passes password/TOTP and trusted metadata, unread/read persistence, and cross-account isolation checks; latest Desktop Release build passes with 547 warnings and 0 errors. The full API suite hit a transient RIPEstat 503 once, then passed on retry. Runtime Desktop dialog/resolution review, TPM-backed device key storage, and the broader overhaul remain open; production is unchanged.
- Workspace overview now uses server-backed progression/achievements, news, and forum topics, alongside local investigation counts and real route shortcuts. Settings exposes SQLite backup export and validated transactional merge import; existing local records and settings win on ID/key conflicts, and the old restore method now uses this non-destructive import. Smoke coverage verifies merge preservation; 18 checks pass. Live visual UI checks remain pending; production is unchanged.
- Platform Overhaul continuation (2026-11-30): Arsenal now covers all 15 requested domains with per-tool launch/favorite/help, cancellable/time-limited network work, indeterminate progress, opt-in name-only recent history, local result copy/export, and result-to-investigation capture. Investigations gained additive SQLite v1→v2 case metadata, legacy-backup import, per-record reports, and a zoomable local relationship graph capped at 30 records plus 30 URL/CVE indicators. Settings gained category filtering/search and server-backed active-session review/revocation; unavailable preferences are identified clearly. Shared Desktop buttons have rounded corners, consistent hit height, and hover feedback. Release solution build succeeds with 0 warnings/errors; smoke suite passes 36 checks. Commits through `624acd2` are committed. Arsenal and Settings runtime interactions remain unverified. No production or nested `sites/` state changed.

## Resume · 2026-11-30 · Arsenal runtime verification

- Runtime review found Arsenal's WinUI progress control failed during page construction (`COMException 0x80004005`). Replaced it with a lightweight in-page text indicator; the catalog now renders all 15 categories and tool cards in guest mode.
- Runtime execution found local Arsenal operations accessed `TextBox.Text` from `Task.Run`, causing a wrong-thread `COMException`. The input is now captured on the UI thread before background execution. Verified the timestamp converter with Unix `1700000000` and observed UTC `2023-11-14T22:13:20Z`, local time, seconds, and milliseconds; status reported successful local analysis.
- Added smoke source guards for the progress indicator and UI-thread input capture. Full Release solution rebuild passes with 0 warnings and 0 errors; smoke suite passes all 36 checks. Desktop test window was closed after verification. The nested `sites/` repository remains untouched and unstaged.

## Resume · 2026-11-30 · API request-size security guard

- The API previously relied on Kestrel's default request-body ceiling while individual profile and support-upload validators enforced smaller field limits. Added an explicit 3 MiB Kestrel limit, leaving room for the maximum supported avatar+banner profile update while rejecting oversized requests before JSON deserialization.
- Added an isolated integration assertion sending a body larger than 3 MiB and verified HTTP 413. `dotnet build src/AstatRadon.Server/AstatRadon.Server.csproj -c Release --no-restore` passes with 0 warnings/errors; the full `scripts/Test-CommunityApi.ps1` suite passed, including authorization, MFA, Device Trust, Support attachment isolation, Academy/CTF, profile privacy, and the new request-size check.
- This is one verified control in the broader security review; it does not close the overall API authorization/security checklist. Production configuration and data were not changed.

## Resume · 2026-11-30 · Dependency and evidence-storage review

- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` reported no vulnerable NuGet packages across all eight projects. The outdated-package report shows only newer major versions (most .NET 11 packages while projects target .NET 10) and Windows App SDK 2.7.0; no major dependency jump was made without compatibility review.
- Security/content review found that native Desktop Evidence Vault copies are stored in LocalAppData as plaintext while Arsenal help described them as protected. Updated both the tool help and Investigations screen to state clearly that the app does not encrypt these copies and to account for Windows account/disk protection. Added smoke guards for this disclosure.
- Full Release rebuild passes with 0 warnings/errors; smoke suite passes all 36 checks. This resolves the inaccurate security claim; encrypted-at-rest evidence storage is still not implemented and is not claimed.

## Resume · 2026-11-30 · Encrypted local Evidence Vault

- New evidence copies are now written as bounded 64 KiB Windows DPAPI-protected chunks, bound to the current Windows profile. SHA-256 is calculated over the original bytes while copying; verification decrypts in memory one chunk at a time and compares the stored digest. Empty files and tampered encrypted content are handled by the verifier.
- Existing plaintext Evidence Vault copies are not rewritten or deleted; the old-path verifier remains supported. The UI explains that legacy copies remain plaintext and that new DPAPI files live outside the SQLite backup and are tied to the Windows profile.
- Evidence persistence cleans up the encrypted file if its metadata note cannot be committed and surfaces DPAPI/storage errors in the UI.
- Full Release rebuild: 0 warnings, 0 errors. Smoke suite passes all 41 checks, including current-user DPAPI save/verify, plaintext absence, empty-file handling, and tamper rejection. TPM testing remains unavailable on this host.

## Resume · 2026-11-30 · Investigations evidence runtime check

- Opened the native app in its explicit guest mode and confirmed Investigations is available without an authenticated session while account controls remain disabled.
- Added a temporary local test file through the actual evidence picker. The resulting note showed the same SHA-256 as the source, identified the current-profile DPAPI protection, and stored a `.arve` copy whose container marker was present and whose bytes did not contain the plaintext sentinel.
- Deleted the temporary note through its confirmation dialog and removed the exact temporary source and encrypted file after confirming both paths. Evidence-record deletion now explains that the metadata is removed while the encrypted copy is retained to avoid accidental data loss.
- Runtime evidence flow verified. TPM-backed key use, the wider all-pages audit, and remaining release gates stay open; production and nested `sites/` state remain untouched.
- After the dialog disclosure change, the full Release solution rebuild succeeded with 0 warnings and 0 errors; the existing smoke suite passed all 41 checks.

## Resume · 2026-11-30 · Desktop Russian display labels

- The shared shell now displays translated page headings and a Russian platform subtitle. Primary static cards for Releases, Roadmap, Intelligence Map, System Status, Forum, Academy, Arsenal, Support, and Rank use Russian names; internal route IDs remain unchanged.
- Added a smoke source guard for the shared header and card-title translation path. This is a focused localization increment; broader English-copy discovery and correction remain open.
- Full Release solution rebuild passes with 0 warnings and 0 errors; the smoke suite passes all 42 checks after the localization update.

## Resume · 2026-11-30 · Desktop rank display localization

- Localized public rank labels in profile cards, progression summaries, Academy results, and the rank leaderboard. API rank keys and persisted values remain unchanged; unknown future values pass through as received.
- Also translated the pinned-message marker and Academy course heading, plus several fallback card titles found during the remaining English-copy scan. Full all-pages localization and UI runtime inspection remain open.
- Full Release solution rebuild passed with 0 warnings and 0 errors. The Desktop smoke suite passed all 42 checks, including guards for rank-label mapping and leaderboard rendering.

## Resume · 2026-11-30 · Authentication request throttling

- Added a separate 10-request/minute fixed-window limiter for each server-observed client IP and sensitive authentication route: registration, confirmation, resend, forgotten/reset password, password login, and Device Trust challenge/login. HTTP 429 responses carry `Retry-After: 60`; the setting is configurable as `AuthenticationRateLimit__RequestsPerMinute`.
- The limiter is in-process and per API instance. A multi-instance deployment still needs an edge or shared-store limit; production configuration was not changed.
- Server Release build succeeds with 0 warnings/errors. The complete isolated PostgreSQL/API suite passed and its final repeated-invalid-login check verified the new 429 response.
- The integration check now also requires the exact `Retry-After: 60` response header; the full isolated PostgreSQL/API suite passed with this assertion.

## Resume · 2026-11-30 · Website Arsenal display localization

- Translated the Workspace Arsenal's visible category headings and the `API Required` / `Coming Soon` states; search now matches both the internal category key and its Russian display name. Tool IDs, catalog keys, and execution behavior are unchanged.
- `node --check src/AstatRadon.Server/wwwroot/workspace/workspace.js` and `git diff --check` passed. This is a focused localization update; full website localization and browser runtime review remain open.

## Resume · 2026-11-30 · Role assignment authorization coverage

- Extended the isolated integration suite to probe role assignment directly: Member denial, Administrator self-promotion denial, protected Owner assignment denial, peer-level assignment denial, and a valid lower-role assignment with persisted role and audit entry.
- The complete isolated PostgreSQL/API suite passed. These checks cover the current six-role hierarchy; custom roles and per-action RBAC are still open requirements.

## Resume · 2026-11-30 · Explicit server role permissions

- Added `RolePermissions` with separate permissions for moderation, user/account administration, role management, audit visibility, platform management, and news publishing. Program account/admin routes now check those permissions instead of numeric-rank thresholds; Owner access requires the configured owner account identity.
- Kept role rank only for ordering/channel visibility and for target-rank constraints. Custom-role storage and editing, and persisted permission grants, remain future work; this increment does not claim complete RBAC.
- Full Release solution rebuild succeeded with 0 warnings/errors. `AstatRadon.ServerChecks` passed the role policy checks, and the full isolated PostgreSQL/API integration suite passed.

## Resume · 2026-11-30 · Built-in role catalog foundation

- Added `platform_roles` through the existing additive API migration with Russian title/description, color, icon key, priority, permission list, system/assignable flags, and timestamp. The six current roles are seeded with `ON CONFLICT DO NOTHING`, preserving existing data and any catalog edits.
- Added `/account/admin/role-catalog`, gated by ManageRoles. Integration checks verify Member denial, Administrator catalog access, six system roles, and protected non-assignable Owner metadata. The complete isolated API suite passed on retry after one transient upstream RIPEstat 504.
- Custom-role create/edit/delete, role assignment beyond the six legacy roles, and database-backed runtime evaluation of custom permissions remain open.
