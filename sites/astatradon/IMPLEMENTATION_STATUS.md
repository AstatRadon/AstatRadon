## Administration Overhaul — Audit category filtering · 2026-12-23

## ASTAT BLACK OPS — Неизменяемость журнала операций · 2026-12-23

Добавлены PostgreSQL-триггеры, запрещающие прямой UPDATE, DELETE и TRUNCATE записей аудита BLACK OPS; каскадная очистка при удалении всей операции поддерживается. Полная PostgreSQL API-интеграция подтвердила запреты и сохранность записи, а также прошла сценарии гонки отзыва разрешения, IDOR, MFA и ролей. Release solution build прошёл без предупреждений и ошибок; ServerChecks и Desktop Smoke прошли; синтаксис PowerShell и diff checks прошли. Из 66 Website regression scripts прошли 65; test-public-development-disclosure.cjs падает на служебных словах в историческом changelog, уже присутствующих в HEAD. Portable x64 архив artifacts/AstatRadon-0.5.0-blackops-audit-immutable-20261223-r2-win-x64.zip: 150 987 551 байт, SHA-256 15282C1FC1C9DFD11DB4CEC5DC245CE42D8C00F0654FD2C55EA1FCBCECAA89C3, 825 элементов, launcher и files.tsv manifest на месте, PDB нет; launcher --inspect прошёл. Триггеры защищают от обычной роли приложения, но владелец/суперпользователь может изменить схему или отключить их. Production API и опубликованный сайт не менялись.

## Administration Overhaul — Audit export completeness · 2026-12-23

The Control Center CSV export now includes each event's ID and category as well as the visible event data; JSON keeps the full server record. The page description states that exports contain only the current authorized result page. Formula injection protection and CSV quoting remain active. Website source and API-hosted Control Center assets are synchronized; the live site was not published. Focused regression and all 66 Website checks passed. Release build completed with 0 warnings/errors; ServerChecks and Desktop Smoke passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-audit-export-20261223-r1-win-x64.zip` has 821 entries, launcher present, no PDB; SHA-256 `06CF8696DB6FCC3A93D5A28A849A09D153936A5955C6B8EFAAE33EB382F170EC`. The live site was not published.

## BLACK OPS · Isolated Tactical Communications rooms · 2026-12-22

Each operation now separates text into `general`, `intelligence`, `coordination`, or `reporting`. Server reads and writes filter by both operation and room, allow only the fixed room names, and retain the `Communicate` capability, membership and closure checks. Desktop exposes Russian room labels and refreshes the selected room. Realtime delivery, file attachments and cross-operation rooms remain unimplemented. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, Website regressions, route inventory (86/119), and disclosure regressions passed locally. GitHub Quality #1303 passed Windows Release/regressions and PostgreSQL integration, including room isolation and unknown-room rejection. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-communications-rooms-20261222-r1-win-x64.zip`, 149706823 bytes, SHA-256 `CBD8A2FCCAFB0B66F84E74B420BF844812E6C96A418A883BBE076B4B737D0139`, 821 entries, startup manifest present, no PDB. No production changes.

## BLACK OPS · Tactical Communications · 2026-12-22

In operation text messages now use a separately assignable Communicate capability, current membership checks and audit events. The server stores plain text only, caps each message at 4000 characters, and returns at most 100; it locks the operation row and denies sends after closure. Desktop provides a scoped feed and send field. No realtime transport, distinct rooms or attachments. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, 15 Website regressions, integration-script syntax and 86/119 route inventory passed. GitHub Quality #1300 passed Windows Release/regressions and PostgreSQL integration, including nonmember denial, capability enforcement, invalid-message rejection and closed-operation write lockout. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-communications-20261222-r1-win-x64.zip`: 149705880 bytes; SHA-256 `19CE9720AD4848DD9EE457F4CF6A054B7A9BA1EA9F749812C39B6D9E9616B0D0`; 821 entries, 543 Desktop payload files, no PDB. Production is unchanged.

## ASTAT BLACK OPS — Версии отчёта операции · 2026-12-22

Ответственный может сохранять конфиденциальный Markdown-отчёт как новую серверную версию. Сервер вычисляет SHA-256, сериализует номер версии блокировкой операции и записывает автора, время, причину и событие аудита. Только участники операции могут открыть и экспортировать последние 20 версий; неучастники получают отказ. Хеш не подтверждает полноту, содержание или юридическую силу; заверенное хранение доказательств не реализовано. Quality #1284 прошёл Windows и PostgreSQL интеграционные проверки, включая доступ, версии, хеши и аудит.

## Критические права Owner · 2026-12-18

Backend требует совпадения роли Owner и настроенной личности владельца для публикации новостей и критического управления платформой. Старые не-владелецкие grants блокируются, скрываются из каталога и исключаются из проверки назначения. Следующий явный запуск `--migrate` обновит встроенные определения ролей. Удалён отдельный жёстко заданный список прав: сервер использует общий каталог ролей. Назначение и управление пользовательскими ролями повторно проверяют разрешения и иерархию по заблокированным строкам внутри транзакции. ServerChecks проверяет сохранение Legacy Administrator и Analyst, а также эти проверки полномочий. Остальные части Administration Overhaul продолжаются.

## Апелляции модерации · 2026-12-18

Сделан портал, доступный при активной блокировке/приостановке: пароль и MFA проверяются при каждой операции, обычная сессия не создаётся; пользователь видит санкцию, срок, историю и ответ команды. Очередь апелляций добавлена в Website и нативный Desktop. Backend проверяет разрешение и иерархию ролей, пишет решение в аудит; принятие снимает только всё ещё действующую санкцию, связанную с апелляцией. Все 60 Website-проверок, 77 ServerChecks, 154 Desktop Smoke пройдены, x64 сборки завершились без предупреждений/ошибок. Additive-миграция пока не применена; теста с live PostgreSQL и production-развёртывания не было. Остальные части Administration Overhaul ещё требуют реализации.

## Подробности Audit Center · 2026-12-18

В таблице аудита Website добавлено доступное подробное окно события с результатом, категорией, автором, целью, временем, причиной и значениями до/после. Все 59 Website-проверок проходят. Production не обновлялся.

## Управление каталогом профессиональных статусов · 2026-12-18

Website, Desktop и backend поддерживают разрешённые сервером создание, изменение, удаление и историю custom-статусов. Встроенные записи неизменяемы, используемые записи нельзя удалить, снимки до/после попадают в центральный Audit Center. Пройдены 59 Website checks, ServerChecks, Desktop Smoke и x64 Release-сборки; предупреждений и ошибок нет. Production не обновлялся; публикация сайта по-прежнему ограничена незакрытой проверкой юридических документов.

## Professional status catalog · 2026-12-18

The shared catalog now includes all 14 requested professional labels. Professional status remains separate from administrative roles and does not grant capabilities. Existing custom entries survive catalog synchronization. All 59 Website checks, ServerChecks, Desktop Smoke, Release x64 build, and packaging passed without warnings or errors. Desktop package `artifacts/AstatRadon-0.5.0-admin-status-catalog-20261218-win-x64.zip` contains 821 entries with no PDB files; SHA-256 `055AD4CFA0C7D4C60D31BCD8796FFC7162761B9FA0E4676FB27EA04BBE5B7FEA`. Production was not changed.

## Admin Audit Center · 2026-12-18

Server-side audit filters, 50-entry paging and totals now power the Website and native Desktop. Role events retain old/new role keys, and private reads require `ViewAuditLogs` with `no-store`. Website exports the authorized page as CSV/JSON with formula injection protection. All 58 Website checks, ServerChecks and Desktop Smoke passed; Release x64 built without warnings/errors. Desktop package `artifacts/AstatRadon-0.5.0-admin-audit-r2-20261218-win-x64.zip` contains 821 entries with no PDB files; SHA-256 `4C1EBAFC28C2DAB6DB042704D0E6CF2F3E0EAE22C95E87636886693B5AFCEF07`. Production was not changed.

## Admin user detail cards · 2026-12-18

The Website and native Desktop user directories now open server-backed detail cards with identifiers, state, role/professional history and permission-gated account activity. Session responses omit tokens and IPs. Private notes are append-only, limited to `ManageAccounts` and leave an audit event. Role changes persist old and new role values through additive PostgreSQL columns. Website regressions, ServerChecks, Desktop Smoke, Release x64 build, and the 821-entry ZIP validation passed; the build had zero warnings/errors and no PDB files. The matching Desktop candidate is `artifacts/AstatRadon-0.5.0-admin-card-20261218-win-x64.zip` (SHA-256 `F92DF57635F0CD98E8D3683680F084DBA9C4BFB6EB8520E24C61347E26E9B877`). Production files are untouched.

## Admin user directory · 2026-12-18

The Control Center user directory now supports filters for account state and role, parameterized server-side sorting, 50-row pagination and server-provided result totals. The API continues to enforce ManageUsers and returns private results with `no-store`. Website regression tests, ServerChecks, Desktop Smoke and the x64 Release build passed. Publishing remains blocked by the Terms/Privacy draft gate and still requires release authorization.

## Command Center dashboard · 2026-12-18

- Added live open complaint, support, moderation-case and recent-warning counts to the server dashboard. Counts are withheld unless the actor has the matching capability; recent admin events are returned only to audit readers. Private overview responses use `no-store`.
- Website Control Center renders real service-health components from `/status/health`. Desktop dashboard access now matches the API's `ManageUsers` permission and shows queue, service-health and audit summaries only where authorized.
- Website and API-served Control Center assets are byte-identical; compressed variants passed source-hash validation. Portable x64 archive `artifacts/AstatRadon-0.5.0-command-center-20261218-win-x64.zip` built successfully (SHA-256 `BD46738CD3CA74F50E9ACF645AD56B75767E0FDCE667B9D53F7E0C6CA5320A8B). The site source remains local pending legal-page approval and release authorization.
## Administration overhaul · 2026-12-18

- Desktop user moderation and Website Control Center now read assignable roles and role priorities from authenticated server endpoints. The server exposes moderation/account-management capabilities and protects its role hierarchy response with `no-store`.
- Desktop Smoke, Website behavior, and ServerChecks coverage added. Compressed Website/server Control Center variants and browser cache versions are synchronized and verified against their sources.
- The changes are committed and pushed to `codex/astatradon-investigations-layout-20261204` (`081bdfe`; no merge to `main`). The main site and production API remain unchanged; publishing the site is blocked by the Terms/Privacy draft gate.
## 2026-12-01 · Platform Overhaul 0.5.0 local candidate

- Updated the public website source version and download manifest to the matching 0.5.0 Desktop candidate. Candidate build output is isolated under `artifacts/`; maintained `src/` and the existing `dist/` are not overwritten.
- Added and checked the Russian dynamic display resource, Workspace Evidence Vault, investigation notebook, and Web Configuration Audit. All five website behavior checks pass; all 23 JavaScript source files pass `node --check`.
- Website archive SHA-256 `036A2798742F3E603B87B4A534BF5D14B31124E55E7D168357FC63CCFC5A1D17`; Desktop archive SHA-256 `C240E12929F9B87A459ABBD438A903D5CAD8D423079A09B7EE3F14C378DA9C21`.
- Local candidate only; it is not the active public site. Full end-to-end/API compatibility, UI and DPI review, and release acceptance remain open.
## 0.4.79 · Shared backend intelligence

Website tools and Workspace DNS and public-IP lookups now use the AstatRadon API routes. Rate limits and caching are applied server-side; no production deployment or runtime checks were performed.

# Website implementation status · 2026-11-30

## Platform overhaul localization and candidate · 2026-12-01

Academy now displays Russian course names and CTF challenge titles/difficulty labels through the shared `ru-RU.js` display resource; API IDs, difficulty values, and course keys remain unchanged. The localization regression test covers every bundled course and CTF challenge. Website localization JavaScript checks pass.

`Build-SiteReleaseCandidate.ps1` now writes the version and download manifest into candidate staging only. It leaves `src/index.html`, `src/download/release.json`, and the existing `dist/` untouched. Candidate `artifacts/AstatRadon-Website-0.5.0-candidate.zip` was created locally and its download chunks verify against the exact self-contained Desktop archive. No production files or account data changed.

The Intelligence page has an offline Natural Earth country basemap, accessible zoomable map controls and an explicit-consent RDAP form for public IP registration-country metadata. IANA chooses the RIR RDAP server; the API rejects hostnames and special-use addresses, bootstrap URLs containing userinfo/query/fragment, and redirects outside bounded HTTPS hosts listed by the bootstrap. It limits the response, caches successful country records and omits RDAP contacts. The client maps a valid country code to a Natural Earth label point and explains the limits of the registration country. RIPEstat IP Intelligence parses IPv6 literals and rejects non-global and special-purpose ranges, including `3fff::/20`.

The CVE/IOC feeds still provide no geolocation. No coordinates are inferred from domains, DNS, routing, IP reputation, vendors or threat-actor assumptions. RDAP interoperability and the end-user consent flow have not been runtime-verified. System Status presents future Maintenance separately as planned work. Candidates 0.4.63 are packaged locally; production and its data remain unchanged.

Production release still requires isolated API integration verification, a current root-only backup immediately before switching, and explicit owner approval.


Public System Status separates future maintenance from incidents and overlays active scheduled work onto the component health view without masking an outage. 0.4.64 Website candidate is packaged locally; no runtime verification or production change.


Candidate 0.4.65 aligns with the new native Desktop Roadmap and System Status views using existing public API data. No server route or schema change.

Desktop companion candidate 0.4.66 displays recent samples from the existing public status history endpoint without deriving uptime metrics.

Desktop 0.4.67 uses the existing public Roadmap and System Status routes without requiring a session; private route authorization remains separate.

Desktop candidate 0.4.68 reuses public Intelligence API routes and Natural Earth assets from this site. RDAP markers mean registration country only; public feed data is not mapped without valid coordinates and provenance.

Matching Desktop candidate 0.4.69 surfaces HTTPS source references from the shared feeds and explicit Unknown severity when unavailable.

Desktop candidate 0.4.70 filters IOC records by provider-returned threat type and displays upstream feed update metadata.

Intelligence IOC type filters now use provider response data; CVE update labels use upstream API metadata instead of local render time.

URLhaus IOC responses are normalized from their actual top-level fields; no result is fabricated when URLhaus returns no URL.

Threat-type selection now controls both IOC cards and source-verified map markers.

Each new IOC query clears stale map markers and resets the active threat-type filter before fetching.

## 0.4.80 · DNS record coverage

- Website lookups request all six validated record types through the shared backend API.


## 0.4.81 · Matching Desktop release

- Website candidate metadata matches the 0.4.81 Desktop archive. No production change or runtime verification.


## 0.4.82 · JSON request bodies

- Website tools and Workspace submit DNS and IP lookup values in JSON POST bodies; legacy GET API remains supported.

## 0.5.0 local candidate · Workspace Evidence Vault

- Replaced the nonfunctional “Coming Soon” Evidence Vault catalog entry with browser-local encryption/decryption for files up to 20 MiB.
- The `.arve` format uses PBKDF2-SHA-256 (210,000 iterations) to derive an AES-256-GCM key. Random salt and nonce are stored with authenticated ciphertext; original filename and MIME type are encrypted. The download name is random.
- Files and passphrases are not uploaded or persisted. Encryption requires a passphrase of at least 12 characters. Decryption reports authentication failure for a wrong passphrase or altered container.
- `tools/test-evidence-vault.cjs` passes round-trip, wrong-password, tamper, filename privacy, and catalog wiring checks. This is a local candidate; no production files were changed.

## 0.5.0 local candidate · Workspace investigation tools

- Enabled Entity Manager, Link Graph, and Timeline Builder with browser-local records. Entities can be searched, edited, and deleted; deleting an entity removes only its connected edges. Timeline events can be edited/deleted and render in chronological order.
- Link Graph renders an SVG of explicitly entered relationships, supports zoom, caps the visible graph at 40 entities, and does not infer causality.
- All investigation data remains in a separate localStorage key and is never sent to the server. JSON backup export and add-only merge import preserve existing same-ID records; backups are unencrypted and the UI discloses this.
- `tools/test-investigation-tools.cjs` verifies entity persistence, links, event storage, delete cascade, malformed import rejection, and non-destructive merge. Runtime visual review remains open.


## Workspace Web Configuration Audit · 0.5.0 local candidate

The former Coming Soon catalog entry now opens a local analyzer for pasted HTTP response headers or a JSON header object. It checks common security headers, basic CSP patterns, wildcard CORS with credentials, Set-Cookie attributes, duplicate headers, and risky `Referrer-Policy: unsafe-url`. Input is bounded to 64 KiB, 200 header values, and 8192 characters per value. The UI explains that no request is sent and that TLS, actual server behavior, and complete CSP correctness are outside this check. `tools/test-web-config-audit.cjs` covers parsing, bounds, findings, script/catalog wiring, and absence of network calls. Browser visual QA remains open.

## BLACK OPS public source verification · 2026-12-22

Added `test-blackops-public-source.cjs` to protect RU/EN page metadata, 25 module cards per language, four BLACK OPS sitemap routes and the canonical robots sitemap reference. The source regression passes. Read-only production preflight confirms HTTP 404 for `/black-ops/`, `/sitemap.xml`, `/robots.txt`, `/terms/` and `/privacy/`; all other checked routes and API/download manifest consistency pass. Public source remains undeployed. Legal-page and production release gates remain open.


## BLACK OPS Network Recon · 2026-12-22

Operation-scoped DNS supports A, AAAA, CNAME, MX, NS and TXT records in the API and Desktop. The request remains limited to an exact authorized domain in an active operation, requires UseTools, and records audit metadata. ServerChecks verifies the complete backend allowlist and Desktop selector. This remains a passive lookup; no scanning was added.


## Network Recon request privacy · 2026-12-22

All four operation-scoped BLACK OPS lookup APIs accept POST JSON. Domain and IP identifiers no longer travel in the Desktop request URL. Access still requires an active exact scope match, operation membership and UseTools; accepted lookups remain audited. ServerChecks, Desktop Smoke, Release build and all 12 Website regressions pass. The API integration script verifies that the legacy GET form returns 405. GitHub Quality #1291 passed Release, ServerChecks, Desktop Smoke, Website regressions, route inventory and the PostgreSQL-backed end-to-end scenario. The inspected portable x64 archive is `artifacts/AstatRadon-0.5.0-blackops-recon-post-json-20261222-r1-win-x64.zip` (149701003 bytes, SHA-256 `526774372159B1DECDA4D6EE52E97598D5C254D1F6CEF0AA55075839EEBD554F`). Production remains untouched.
## BLACK OPS · IOC Hunter first integration · 2026-12-22

ThreatFox has an operation-scoped API route guarded by `UseTools`, explicit external-query confirmation, active operation membership/state and exact indicator-to-scope matching before provider access. Responses are bounded and sanitized, marked `no-store`, and every successful lookup (including cache hits) enters the operation audit. Desktop requires consent, displays limited results and limitations, and offers a separate low-confidence hypothesis summary submission. No provider response is automatically saved. At this checkpoint, URLhaus was still pending; see the later URLhaus integration checkpoint below. Solution Release build, ServerChecks, Desktop Smoke (207 assertions), all 15 website regressions, route inventory (86 Community/116 Program), PowerShell parse and diff checks passed. PostgreSQL end-to-end API integration was not run locally. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-ioc-consent-20261222-r5-win-x64.zip` (149,703,513 bytes; SHA-256 `7DBD9FA29A05E621ECC36A640F4FB475BD0D061E2CE31C4B6CD4E70AF1B10DD6`; 821 entries, 543 Desktop payload files, no PDB). Production assets remain untouched.
## BLACK OPS · IOC Hunter Desktop workflow · 2026-12-22

The active operation UI asks for explicit consent before sending an IOC to ThreatFox, shows bounded text-only results and limitations, and keeps saving a low-confidence hypothesis summary as a separate user action. No response is auto-saved. At this checkpoint, URLhaus was still pending; see the later integration checkpoint below. Release build, Desktop Smoke (207 assertions), ServerChecks, site regressions and portable artifact verification passed. PostgreSQL API integration remains pending.
## BLACK OPS · IOC Hunter URLhaus integration · 2026-12-22

URLhaus now has an operation-scoped lookup for public HTTP(S) URLs and SHA-256. It requires `UseTools`, explicit external-query confirmation, active membership/state and exact scope matching before provider access. Desktop supports selecting ThreatFox or URLhaus and keeps saving a low-confidence summary as a separate user action. Results are bounded, sanitized, and audited; URLhaus payload hashes are accepted only in SHA-256 form. Local build, ServerChecks, Desktop Smoke (207), website regressions and route inventory (86/117) passed. GitHub Quality #1296 passed for commit `f6c4dbbd06cf6d59b91400c64c835c69ab5f157c`, covering Windows Release/regressions and PostgreSQL community authorization integration. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-ioc-providers-20261222-r6-win-x64.zip` (149,704,561 bytes; SHA-256 `8D777261DBD89A3220BBE60D9C60AC1A82788FD09D73961B88AA6D2EE74A2545`). Production remains untouched.

## ASTAT BLACK OPS — уведомления тактических комнат · 2026-12-22

При отправке сообщения сервер атомарно добавляет уведомления другим подтверждённым участникам операции с активным доступом BLACK OPS, MFA и правом `Communicate`. Отправитель, заблокированные аккаунты и участники без права исключены. Уведомление содержит название операции и комнату, но не текст сообщения. Центр уведомлений и раздел поддержки Desktop показывают запись и переход в Operation Center. PostgreSQL-интеграция проверяет привязку к операции и отсутствие текста сообщения; локальная проверка и CI будут записаны после запуска.

Portable x64 build for room notifications: `artifacts/AstatRadon-0.5.0-blackops-room-notifications-20261222-r2-win-x64.zip` (149,707,318 bytes; SHA-256 `585D8DF013E8573C588AB04CFC5773C4F980F4C51087EB738C062BD4B1D32177`; 821 entries, one launcher, startup manifest, no PDB). Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 12 Website tests, public BLACK OPS source regression, PowerShell API script syntax, route inventory (86 Community / 119 Program), launcher `--inspect` and diff check passed. The PostgreSQL end-to-end integration cannot run locally because `.tools/services/local-pg.xml` and `ASTAT_TEST_DATABASE_PASSWORD` are absent. GitHub CI is pending; production remains unchanged.

GitHub Quality #1306 passed Windows Release, ServerChecks, Desktop Smoke, legal/site regressions and PostgreSQL community integration. Final portable x64 archive after the Website notification fix: `artifacts/AstatRadon-0.5.0-blackops-room-notifications-20261222-r3-win-x64.zip` (149,707,304 bytes; SHA-256 `96E880FECF75FEBC251A010E3E98D101CAB2DBE5B547B261D55FCD2E78618C36`; 821 entries, launcher and startup manifest, no PDB; launcher inspection passed). Production remains unchanged.
## BLACK OPS · Passive DNS observation triage · 2026-12-23

The public Operation Workflow description now includes a four-step server-side passive DNS-observation triage sequence. DNS remains a lead and does not authorize active checks. Release build, ServerChecks, Desktop Smoke, and all 66 website regressions passed. The source change is not deployed; the live website was not changed.
## BLACK OPS · Red Team Simulator tabletop · 2026-12-23

Module 15 now has a bounded local tabletop scenario with synthetic ATT&CK events and manually recorded discussion findings. It runs no commands and does not inspect real systems or telemetry. The isolated dynamic lab remains unimplemented. Source and regressions are updated; no live-site deployment occurred.
# BLACK OPS · Incident response planning template · 2026-12-23

Operation Workflow has a fourth lead-only server template with four sequential tasks for authority/scope, information provenance, containment/recovery planning, and independent approval. Tasks, dependencies, and audit entries use the existing transactional route and checks. The public page describes planning only; no system isolation or blocking is performed. All 16 local site regression scripts and the public BLACK OPS source regression passed. The full PostgreSQL integration requires GitHub CI because the local service profile is unavailable; production was not changed.

## ASTAT BLACK OPS — SPECTRE classic PCAP metadata · 2026-12-23

Добавлен локальный потоковый анализ classic PCAP 2.4 в Desktop Digital Forensics. Поддерживаются файлы до 100 МиБ, до 1 000 000 записей, snap length до 1 МиБ и link type Ethernet, Raw IP и Linux cooked v1. Отчёт содержит число пакетов, временной диапазон, IP-протоколы и частые адреса/порты; payload не сохраняется и не показывается. PCAP-NG, неизвестные link type и захват трафика не поддерживаются. Добавлены Smoke fixtures для little/big endian, UDP/TCP, усечённого пакета и повреждённого файла; публичные каталоги RU/EN уточнены. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, все Website CJS-регрессии, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-pcap-20261223-r1-win-x64.zip`: 149753799 bytes; SHA-256 `3A16F549D2465ED2EA120BF7E025C5F9D8BB24B4033D0745F1F5B55D10BDB43D`; 821 entries, launcher and `artifacts/startup/files.tsv` present, no PDB. Production не развёртывался.

GitHub Quality [#1417](https://github.com/AstatRadon/AstatRadon/actions/runs/51313809045) успешно прошёл Windows Release/regression и PostgreSQL community authorization integration для SPECTRE PCAP изменения.

## ASTAT BLACK OPS — SPECTRE PCAP-NG support · 2026-12-23

Расширен локальный анализ SPECTRE: Desktop распознаёт classic PCAP и PCAP-NG, в том числе little- и big-endian PCAP-NG section blocks, interface descriptions, enhanced/simple packet blocks и ограниченные параметры точности временных меток. Общие границы: 100 МиБ, 1 000 000 записей, 1 МиБ snap length и 2 МиБ на block; поддерживаются Ethernet, Raw IP и Linux cooked v1. Payload не сохраняется и не показывается. Расширенный DNS/HTTP/TLS разбор, визуализация, Wireshark/TShark и перехват трафика остаются не реализованы. Smoke проверяет classic endian, PCAP-NG обоих порядков байтов, TCP/UDP, truncation и повреждённый block trailer. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 66 Website regression scripts, BLACK OPS public-source regression и `git diff --check` прошли. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-pcapng-20261223-r1-win-x64.zip`: 149756838 bytes, SHA-256 `EAE6E5BE3FB7A5358F0DBEBBC0DAA75E87738F4A94913E80EC0EE6DA55162D82` (821 entries, launcher and `artifacts/startup/files.tsv`, no PDB). GitHub CI is pending for this follow-up; production remains unchanged.

## ASTAT BLACK OPS — SPECTRE selected application metadata · 2026-12-23

DNS-over-TCP recognizes the two-byte DNS length prefix when the complete message is present in one packet. It does not reassemble TCP streams. Dedicated Smoke fixture and portable r2 passed: `artifacts/AstatRadon-0.5.0-blackops-spectre-fields-20261223-r2-win-x64.zip`, 149,762,401 bytes, SHA-256 `C7EF92B68C4F5253520F8A75B169F5292400DC6A180693FD48C0448755754FFB`; 821 entries, one launcher, manifest present, no PDB; `--inspect` passed. GitHub Quality [#1422](https://github.com/AstatRadon/AstatRadon/actions/runs/51321418761) passed Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration.

Локальный анализ classic PCAP/PCAP-NG дополнен извлечением первого DNS question, HTTP method/Host и TLS ClientHello SNI только из доступного префикса пакета. Payload и другие HTTP-заголовки не сохраняются; TCP-потоки не собираются. Desktop показывает компактные агрегированные значения; добавлены Smoke fixtures для DNS в обоих форматах, HTTP Host и TLS SNI, а также RU/EN source regression на точность описания. Release build: 0 warnings/errors; Desktop Smoke, ServerChecks, all 66 Website CJS regressions, BLACK OPS public-source regression and `git diff --check` passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-fields-20261223-r1-win-x64.zip`: 149,762,293 bytes; SHA-256 `2AE7E9F36444FDAFCE6764FBBCCABA5ED2BD334C2506CB37A6964017B15A913A`; 821 entries, one launcher, startup manifest present, no PDB; launcher `--inspect` passed. GitHub Quality #1420 passed Windows and PostgreSQL checks for the previous SPECTRE increment; CI for this change is pending push. Production remains unchanged.

## ASTAT BLACK OPS — SPECTRE directed connection summary · 2026-12-23

Отчёт PCAP/PCAP-NG дополнен сводкой до 20 направленных пар адресов/портов с протоколом и числом пакетов; список ограничен, формируется локально из заголовков, payload не открывается и не сохраняется. Smoke проверяет UDP-поток для classic PCAP и PCAP-NG. Public RU/EN описание и регрессия синхронизированы. Release build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks, все 66 Website regression scripts, BLACK OPS public-source regression и `git diff --check` прошли. GitHub Quality [#1419](https://github.com/AstatRadon/AstatRadon/actions/runs/51316710013) passed Windows and PostgreSQL integration checks for PCAP-NG support. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-spectre-connections-20261223-r1-win-x64.zip`: 149758559 bytes, SHA-256 `B66E25914492BAD25B4B8309A63CC3E49614CE946C49699BA50D2CDEBB3002C2` (821 entries, launcher and `artifacts/startup/files.tsv`, no PDB). GitHub CI for this connection-summary follow-up is pending; production remains unchanged.
## ASTAT BLACK OPS — Forensic acquisition workflow · 2026-12-23

The fifth lead-only Operation Workflow template adds five dependent and audited steps for authority/scope, initial state, original/copy SHA-256 comparison, transfer records, and independent review. It does not collect device data or establish provenance/legal admissibility. The RU/EN BLACK OPS public pages and module regression now describe the workflow and its limits. Local Release build, ServerChecks, Desktop Smoke, 66 Website regressions, 13 site-tool regressions, PowerShell API script parsing and diff checks passed. GitHub Quality [#51335260215](https://github.com/AstatRadon/AstatRadon/actions/runs/51335260215) passed Windows and PostgreSQL integration. Production and the live site are unchanged.
## ASTAT BLACK OPS — Operation Report read-time integrity · 2026-12-23

Server report versions now receive a read-time SHA-256 integrity check; a mismatch fails the full history response with HTTP 409 before report contents are returned. The RU/EN BLACK OPS pages and source regression disclose the behavior and its limits. Release build, ServerChecks, Desktop Smoke, all 66 Website and 13 site-tool regressions, API script parsing, public-source checks and diff validation passed. PostgreSQL tamper/restore integration is pending GitHub CI. Production and live site are unchanged.
## ASTAT BLACK OPS — SPECTRE IPv6 extension headers · 2026-12-23

The local classic PCAP and PCAP-NG analyzers now follow at most eight supported IPv6 Hop-by-Hop, Routing, Fragment, AH, and Destination Options headers within 256 bytes. Non-initial IPv4 and IPv6 fragments are skipped because they do not carry a complete transport header. Smoke verifies DNS-over-UDP after two extension headers and rejects non-initial fragments in both IP versions. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all Website regressions, the public BLACK OPS disclosure check, and diff validation passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-ipv6-ext-20261223-r2-win-x64.zip`: 149,762,841 bytes, SHA-256 `BB3D5A1C6AD19626A2C54E30CC784716F464E5DD21D2F6E2C216D866F674F7A5`; 821 entries, one launcher and startup manifest, no PDB. GitHub Quality [#51340151338](https://github.com/AstatRadon/AstatRadon/actions/runs/51340151338) passed the bounded IPv6 parsing change, and [#51341164244](https://github.com/AstatRadon/AstatRadon/actions/runs/51341164244) passed the added non-initial IPv4 fragment guard; both Windows and PostgreSQL jobs passed. Production and the live site are unchanged.

## ASTAT BLACK OPS — SPECTRE declared IP packet boundaries · 2026-12-23

Classic PCAP and PCAP-NG readers now bound IPv4 and IPv6 transport/application parsing to each IP packet's declared length. Invalid short IP lengths and zero-length IPv6 payloads (jumbograms are unsupported) are rejected; bytes beyond the declared packet cannot be misread as ports or application fields. Smoke verifies short declared IPv4/IPv6 payloads fail closed for both summary and application metadata. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, all Website and site-tool regressions, and diff validation passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-spectre-ip-length-20261223-r1-win-x64.zip`: 149,762,909 bytes, SHA-256 `C5C41D64A0B920F84839691945F6A8EFECFF31283FBFB3E86EFF5604CED77476`; 821 entries, one launcher and startup manifest, no PDB. GitHub Quality [#51344369451](https://github.com/AstatRadon/AstatRadon/actions/runs/51344369451) passed Windows Release/regressions and PostgreSQL API integration. Production and the live site are unchanged.
## ASTAT BLACK OPS — SPECTRE transport-header validation · 2026-12-23

PCAP/PCAP-NG summaries now require a minimum UDP header and valid declared datagram length, and a complete TCP header with an in-bounds data offset. Malformed transport headers are excluded from connection summaries. Added malformed packet fixtures. Public Russian and English module pages state the validation and preserve the no-reassembly/no-capture limitations. The full Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 66 Website regressions, and 12 site-tool checks passed. Portable x64 archive verified at 149,762,993 bytes (SHA-256 `DE87D6464614D59C16491EA41BF10091BBCF4C5AD745CB5AA6885660F341A3F1`, 821 entries, launcher and manifest present, no PDB; `--inspect` passed). GitHub CI is pending push; live Website and production remain unchanged.
## 2026-12-23 · BLACK OPS Vulnerability Hunter: EPSS-контекст

Точный CPE-поиск в активной операции дополняет ограниченный ответ NIST NVD вероятностью и процентилем FIRST EPSS для CVE из текущей страницы. Диалог согласия прямо называет оба публичных источника. EPSS обозначен как контекст приоритизации; совпадение CPE остаётся гипотезой и не доказывает наличие уязвимой конфигурации. Ошибка EPSS не скрывает результат NVD. Сборка Release прошла без предупреждений и ошибок; ServerChecks, Desktop Smoke, все 66 Website-регрессий и все 12 site-tool проверок прошли. Portable x64 архив `artifacts/AstatRadon-0.5.0-blackops-vulnerability-epss-20261223-r1-win-x64.zip`: 149 763 294 байта, SHA-256 `E307EE107126480E859BB828031290B9BE1CD4E2B5604B81893C1B23DC5BFF0D`, 821 запись, один launcher, startup manifest, без PDB. GitHub Quality [#1445](https://github.com/AstatRadon/AstatRadon/actions/runs/51352637474) прошёл Windows Release/regressions и PostgreSQL integration. Production и размещённый сайт не менялись.

## ASTAT BLACK OPS — ASTAT CERBERUS Windows Sandbox profile · 2026-12-23

CERBERUS now prepares a local SHA-256-verified copy and a Windows Sandbox `.wsb` profile with networking, clipboard, printer, audio, video, and vGPU disabled and the sample mounted read-only. The Desktop never launches the sample or the Sandbox profile; the user must open the profile manually. Local staging is bounded to 100 MiB and rejects UNC/reparse paths, profile overwrite of the source, and non-`.wsb` output. This remains partial: process/filesystem/registry monitoring and VM snapshots are not implemented. Full Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and `git diff --check` passed. A PostgreSQL integration test was not applicable to this local-only change. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-cerberus-sandbox-r6-win-x64.zip`: 150,975,530 bytes, SHA-256 `F38763A5D0E60EEF151C105B89B34BF96713F5AC7853A8744EC48454EEAE5A39`, 825 entries, one launcher, startup manifest present, no PDB files; bundled launcher `--inspect` exited successfully. GitHub Quality [#51405481910](https://github.com/AstatRadon/AstatRadon/actions/runs/51405481910) passed Windows release/regression and PostgreSQL community authorization integration. Live Website and production API remain unchanged.

## ASTAT BLACK OPS — ASTAT HYDRA synthetic defensive graph · 2026-12-23

Expanded the local tabletop into an ASTAT HYDRA defensive model. It builds a deterministic directed chain from the three synthetic ATT&CK discussion steps and ranks only manually marked, unconfirmed detection gaps ahead of unreviewed items. Observed controls remain follow-up evidence; out-of-scope steps are excluded from priorities. The Desktop displays the graph and ordered discussion priorities. No real systems, telemetry, vulnerabilities, commands, or network activity are assessed. HYDRA remains partial: multi-scenario editing, real operation data integration, consequence modelling, and risk scoring are not implemented. The Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, and `git diff --check` passed. A PostgreSQL integration test is not applicable to this local-only change.  Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-hydra-tabletop-r7-win-x64.zip`: 150,978,535 bytes, SHA-256 `DB76461844FEE8ECA77156F35D41A0AE46A29A69D627FBB558297069BAF45E35`, 825 entries, one launcher, startup manifest present, no PDB files; bundled launcher `--inspect` exited 0. GitHub Quality [#51409082970](https://github.com/AstatRadon/AstatRadon/actions/runs/51409082970) passed Windows release/regression and PostgreSQL community authorization integration.

## ASTAT BLACK OPS — ASTAT NEMESIS response coordination · 2026-12-23

Added a lead-only `nemesis_response_coordination_v1` server task template with five sequential dependency-linked tasks and an audit record for each task/edge. It covers exact owned/managed asset and authority, evidence context, human-reviewed containment options, a separate scoped approval, and recovery/handoff review. Desktop exposes it only to operation leads. The workflow records and coordinates decisions but does not isolate hosts, block indicators, collect endpoint data, launch commands, or send external data automatically. NEMESIS remains partial: no managed infrastructure connector, approval-bound execution, response automation, or notification/CERT transport exists. The Release solution build passed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, API integration-script syntax, and `git diff --check` passed. The PostgreSQL integration test is included in GitHub CI. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-hydra-nemesis-r8-win-x64.zip`: 150,978,786 bytes, SHA-256 `58FBDF9991EAA6D5BE4F0951332EDFC7747F063D7CB269AE8DCC33366DC937DF`, 825 entries, one launcher, startup manifest present, no PDB files; bundled launcher `--inspect` exited 0. GitHub Quality [#51409082970](https://github.com/AstatRadon/AstatRadon/actions/runs/51409082970) passed Windows release/regression and PostgreSQL community authorization integration.
## Public status audit · 2026-12-23

Corrected the BLACK OPS public catalog to reflect on-demand Certificate Transparency in ASTAT SHADOW and clarified that “Partial” means only listed capabilities are present. README history now describes current BLACK OPS access and experimental modules accurately, including the limited HYDRA, CERBERUS, and NEMESIS implementations. No capability or deployment changed.

## ASTAT BLACK OPS — ASTAT CERBERUS guest-only monitoring · 2026-12-23

Добавлен встроенный ограниченный наблюдатель для запуска внутри Windows Sandbox. Он запрашивает точную команду `RUN` внутри гостя, затем до пяти минут или 10 000 событий сравнивает снимки до 512 процессов, до 256 файлов верхнего уровня в Temp/LocalAppData/AppData/ProgramData и значений четырёх ключей HKCU/HKLM Run/RunOnce. Образец запускается только в Sandbox; сеть и host redirections отключены, staging-каталог с копией и скриптом подключён read-only. JSONL-отчёт пишется на гостевой Desktop и уничтожается при закрытии Sandbox. Это периодические снимки ограниченной области, а не полный монитор; VM snapshots отсутствуют. Release build без предупреждений/ошибок, Desktop Smoke, ServerChecks, все 12 Website regression checks, PowerShell syntax check и `git diff --check` прошли. Portable x64 archive r2: 150 982 006 байт, SHA-256 `EAA19146240C9CE6E62A48EB13C9B228B288B6354C35A8EB031F6C2DAB39A267`, 825 элементов, launcher и manifest на месте, PDB отсутствуют; launcher `--inspect` завершился с кодом 0. Production и опубликованный сайт не менялись.

## ASTAT BLACK OPS — CERBERUS Sandbox availability disclosure · 2026-12-23

Desktop checks for `WindowsSandbox.exe` and warns when the current computer cannot open the profile; a profile can still be prepared for another compatible computer. On the checked Windows 10 Pro 22H2 build 19045, the executable is absent and DISM does not recognize `Containers-DisposableClientVM`, so no local end-to-end Sandbox run is claimed. Release build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 Website regression scripts, and `git diff --check` passed. Full continuous monitoring and VM snapshots remain open; production was unchanged.

## ASTAT BLACK OPS — ASTAT Terminal: локальная read-only консоль · 2026-12-23

В BLACK OPS добавлена локальная консоль для одной выбранной лабораторной папки. Набор фиксирован: `help`, `pwd`, `ls`, просмотр UTF-8-файла до 64 КиБ и SHA-256 файла до 100 МиБ. Shell, запуск процессов, изменение файлов, сеть и удалённые серверы не поддерживаются; выход из выбранной области и переходы по ссылкам отвергаются. Журнал в памяти текущей страницы хранит до 100 команд и размер вывода, но не содержимое. Release build без предупреждений и ошибок; Desktop Smoke проверил рабочие команды, хеш, отказ traversal и shell, границы журнала и подключение UI. Production и live-сайт не менялись.

## ASTAT BLACK OPS — ASTAT Terminal: серверная проверка перед командами · 2026-12-23

Полный PostgreSQL-интеграционный набор `scripts/Test-CommunityApi.ps1` теперь включает маршрут ASTAT Terminal и завершился с кодом 0. На реальном сервере проверены разрешённая команда активного участника, точное событие аудита, неверный fingerprint, запрет shell, неучастник и отсутствие `UseTools`. Публичный сайт и production API не изменялись.

Каждая поддерживаемая команда теперь требует повторной серверной проверки `UseTools`, активного членства и состояния операции. Проверка удерживает shared row lock операции и участника до аудита; закрытие операции и отзыв доступа не могут проскочить между проверкой и записью события. Серверный журнал хранит только ключ команды и SHA-256 отпечаток выбранной папки; путь, аргументы, файлы и локальный вывод остаются на устройстве. Документация прямо отмечает, что сервер пока не проверяет связь локальной папки с текстовым scope операции. Release build без ошибок и предупреждений; проверки ServerChecks и Desktop Smoke подтверждают контракт маршрута и запрет запуска локальной команды при отказе сервера. Production не менялся.

## ASTAT BLACK OPS — ASTAT Terminal: гонка отзыва UseTools · 2026-12-23

PostgreSQL-интеграция проверяет отзыв разрешения во время запроса: команда ASTAT Terminal ждёт завершения транзакции отзыва, после commit получает 403, и дополнительная успешная запись аудита не появляется. Полный интеграционный набор завершился успешно. Приложение, production API и опубликованный сайт не менялись.

## BLACK OPS checkpoint · Target Matrix entity review isolation · 2026-12-23

Added a cross-operation review probe for a pending entity owned by a second BLACK OPS operation. A member of operation A receives 403 when attempting to accept an entity from operation B through operation A's review URL; PostgreSQL confirms the foreign entity remains pending with no reviewer. The full `scripts/Test-CommunityApi.ps1` suite passed on the isolated local PostgreSQL cluster. This is a test-only increment; no application binary, production service, or live site changed.

## BLACK OPS checkpoint · Attack Surface object binding · 2026-12-23

Strengthened the cross-operation Attack Surface probes with a valid exact-version technology CPE owned by operation A. A lead who is a member of both operations attempts to patch it, read its revisions, and request a scoped NVD lookup through operation B's URL. Each request must return 403; PostgreSQL verifies the CPE assessment is unchanged and no revision is created. This avoids treating an unsupported asset type or missing target-operation membership as evidence of object isolation. The full `scripts/Test-CommunityApi.ps1` suite passed on the isolated local PostgreSQL cluster. Test and documentation only; production and live site unchanged.

## ASTAT BLACK OPS — Защита неизменяемости Black Vault · 2026-12-23

PostgreSQL блокирует прямые UPDATE, DELETE и TRUNCATE событий Black Vault; полная PostgreSQL API-интеграция подтвердила три запрета и сохранность исходной цепочки из 10 событий. В тесте с привилегированным повреждением цепочки API закрывает доступ к файлу и возвращает `verified=false`. Защита не является внешним якорем и не защищает от владельца БД, отключившего триггеры. Полная Release-сборка завершена без предупреждений и ошибок. ServerChecks, Desktop Smoke, все 66 Website checks, все 12 site checks и Intel routing прошли. Portable x64: 825 записей, один launcher, один Desktop EXE, один startup manifest, PDB нет; launcher `--inspect` прошёл. Размер архива 150 987 551 байт; SHA-256 `3DB0E9D10CC74BFAA702A0D5A318786717F1005276CF4CF16A8D5038D7523E1E`. Production и live site не менялись.
## ASTAT SPECTRE — точные фильтры PCAP отражены в каталоге · 2026-12-23

Каталоги BLACK OPS на GitHub теперь указывают фильтры, уже поддержанные локальным анализатором PCAP/PCAP-NG: TCP, UDP, ICMPv4/ICMPv6 и точный IP-адрес/порт. Добавлена двуязычная регрессия публичного каталога. UI сайта уже содержал корректное описание. Проверка публичного BLACK OPS каталога прошла; продуктовый код и production не менялись.
## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop now edits, imports, and saves local synthetic tabletop scenarios as JSON. The bounded schema accepts 2–12 steps, unique IDs matching the MITRE T#### format (catalog existence is not checked), a scenario name up to 100 characters, step names up to 120 characters, and event/prompt text up to 400 characters. JSON is parsed as text and never executed; scenarios are not synchronized to operation data. The local graph accepts the selected definition and its manual findings. Real systems, telemetry, consequence modelling, and risk scoring remain out of scope.

Release solution build: 0 warnings, 0 errors. Desktop Smoke passed, including custom four-step scenario graph, deterministic priorities, duplicate/invalid MITRE IDs, and the 16 KiB JSON ceiling. ServerChecks, all 66 Website regression scripts, focused public-catalog regression, and git diff --check passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-hydra-json-editor-20261223-r1-win-x64.zip`, 150,987,914 bytes, SHA-256 `64165ED2E1BF832712FEDA9725C7ACD1A7059155544754BF9B8E236EF6A53F03`; 825 entries, one launcher, one Desktop executable, one startup manifest, no PDB; launcher `--inspect` passed.

No production state changed.
## ASTAT BLACK OPS — Локальный манифест Evidence Vault · 2026-12-24

Desktop экспортирует JSON-манифест локальных записей Evidence Vault: имя, зарегистрированный размер, время добавления и ожидаемый SHA-256. Исходный путь не включается, файлы при экспорте не открываются, текущая целостность отдельно не проверяется. Проверка SHA-256 остаётся отдельной операцией. Обновлены описания Digital Forensics на обеих локализациях сайта. Сборка Release прошла без предупреждений и ошибок; публикация на production не выполнялась.

RU/EN BLACK OPS pages describe SPECTRE comparison limitations, HYDRA dependency layout and review files, and NEMESIS review timing. Public source checks passed. Production publication remains separate.
