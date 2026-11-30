# Инструкции для разработки

AstatRadon — локальное рабочее пространство информационной безопасности. Сохраняйте C#, .NET 10, WinUI 3 и текущий визуальный стиль. Сохраняйте работоспособность локальных инструментов при недоступном backend.

- Core содержит модели, валидацию и локальные операции. Application содержит MVVM. Infrastructure содержит SQLite и HTTP-клиенты. Desktop и ASP.NET Core Server находятся на этапе восстановления.
- Сборка: `dotnet build AstatRadon.sln -c Release`.
- Тесты: `dotnet run --project tests/AstatRadon.Smoke -c Release`.
- Сохраняйте оригинальные архивы и извлечённую portable-копию в `original/`. Выполняйте эксперименты в отдельной копии.
- Используйте HTTPS с проверкой сертификата, PostgreSQL для аккаунтов, SQLite для локальных данных и DPAPI для сохранённых сессий Windows. Секреты SMTP и БД настраиваются на сервере. Проверяйте разрешения на сервере.
- Не публикуйте секреты, данные, журналы и резервные копии. Не подменяйте рабочие функции фиктивными результатами.
- Обновляйте RECOVERY_STATUS.md после проверок. Продолжайте этап целиком; не прерывайте обычную работу по таймеру. Если предстоит длительное ожидание внешнего процесса, остановитесь, сохраните точку продолжения и сообщите ориентировочное время возобновления.
- Владелец разрешил выкладывать изменения основного сайта AstatRadon на VPS без повторного подтверждения. Каждый раз сначала проверяйте сборку/ресурсы, сохраняйте текущий release и Nginx config, переключайте release обратимо и проверяйте публичный HTTPS. Backend/БД не объявляйте развернутыми без их реальной конфигурации и проверки.

После изменений Windows-приложения собирайте и проверяйте запускаемую версию. Обновляйте единственный ярлык AstatRadon через scripts/Install-StartupShortcut.ps1, удаляйте старые ярлыки проекта и закрепляйте его на панели задач. Если Windows требует ручного закрепления, показывайте владельцу готовый ярлык и точную команду меню. Не обозначайте старую сборку как новую. Для backend и веб-панели соблюдайте их целевую архитектуру и не выдавайте локальную сборку за production-развёртывание.


Owner задаётся через защищённый серверный параметр OwnerBootstrap__AccountId, содержащий UUID подтверждённого аккаунта. Никогда не добавляйте его в конфигурационный файл репозитория. Публичный AstatId — BIGINT, он не заменяет UUID и не используется для авторизации.


## Community & Intelligence

- The current local Intelligence Evolution Desktop draft is 0.4.31 build62 in `artifacts/AstatRadon-0.4.31-win-x64.zip`; the website candidate is `artifacts/AstatRadon-Website-0.4.31-candidate.zip`. Production remains separate.
- Nexus, Dispatch, Identity and Arsenal are served from `src/AstatRadon.Server/wwwroot/workspace` and opened from Gateway at `/workspace/`.
- Native WinUI Desktop implementation lives in `src/AstatRadon.Desktop`; keep Gateway authentication/session, Core ToolEngine and AccountClient as the client boundary. Desktop Community calls must use `AccountClient.SendAuthorizedAsync` and existing server routes.
- Preserve ASTAT ID and username as server-owned identity fields. Do not add a normal profile endpoint that changes username or ID. Owner write permissions must remain enforced by persistent server identity/role, not client-side name checks.
- Arsenal must distinguish actually implemented ToolEngine operations from `API Required` and `Coming Soon`; do not display invented external intelligence.
- PostgreSQL Community schema is additive and is applied with the server's `--migrate` command. Back up production database, API/site releases and Nginx configuration before deploying.
- Keep news writes Owner-only and channel policies server-enforced. Render user content as text; do not add HTML execution.
- Do not add external threat results without a configured source; use `API Required` or `Coming Soon` instead.
- Run feature tests when the owner or task specification requests verification. Release builds are required to produce artifacts.

## Intelligence Evolution checkpoint · 2026-11-29
- Website source adds fixed-source NVD, CISA KEV, Cloudflare DoH, RIPEstat and privacy-filtered RDAP public intelligence views; sensitive inputs remain local, and map results must not imply personal geolocation.

- Latest local Desktop draft is 0.4.11 build47 (`artifacts/AstatRadon-0.4.11-win-x64.zip`). Website and WinUI Academy share three simulation-only CTF challenges with server-verified 100/250/500 XP difficulty awards and idempotent completion storage. API test script was updated but not run. Production schema/API have not been released.
- Previous local Desktop draft 0.3.8 introduced the Rank scale (100 XP/level), Recruit–Legend tiers, lesson/quiz awards, idempotent XP history and leaderboard. Its one-time migration normalizes earlier course XP. Production does not yet have these routes/migrations.
- Previous local Desktop draft 0.3.6 adds on-demand NIST NVD CVE lookup over HTTPS.
- Previous local Desktop draft 0.3.5 includes offline URL inspection, pasted security-header and cookie checks, and bounded JPEG EXIF metadata reading (GPS coordinates withheld), in addition to 0.3.4 local tools.
- Previous local Desktop draft 0.3.4 contained local DNS resolution, machine/process inventory, bounded regex, timestamp conversion, file metadata/signature inspection and SHA-256 hashing. Existing archive and user data are preserved.
- Desktop Community views live in the native WinUI 3 app; keep using the shared `AccountClient`, backend routes, and existing SQLite local store.
- `scripts/Build-PortableRelease.ps1` now publishes `src/AstatRadon.Desktop` as a self-contained win-x64 client and writes a package-specific dependency manifest. Never copy the decompiled client over this source-built client.
- Release 0.4.11 is the current local draft package only. Do not upload the ZIP or publish the site until the production release gate is met.
- The 0.4.6 build40 package adds bounded upstream reads, a local file Evidence Vault, offline Link Graph, manual Timeline Builder, Entity Manager and a truthful Plans view. Bounded Ping and IPv4 traceroute are implemented locally. Gateway now uses a sidebar-free animated canvas and a saved reduced-motion preference. URLhaus/ThreatFox keys are stored in Windows Credential Locker, with local IOC lookups gated by saved key state. Reconstructed build40 archive SHA-256 `A71696FA354460FAE52BAAC11E8FF525CA975D71F4D6EFB8E317BB5AD28ED378`; source package folder remains available for comparison. Both candidates are prepared locally and not deployed. Website source commits remain separate; `dist/` and production are unchanged.
- The production Nexus 500 was traced to `Results.Forbid()` without registered authentication services; role visibility was also inverted. Both are fixed in source and covered by `scripts/Test-CommunityApi.ps1` on isolated local PostgreSQL. Production remains on its old release until the production gate is met.
- Owner-only platform/news operations and the Owner channel bypass check both the Owner role and persistent account UUID. Support ticket/message storage and endpoints use the existing PostgreSQL accounts; regular accounts can read only their tickets, while staff role checks and Audit Logs protect queue operations.
- Native WinUI and public `/support/` now use the shared ticket routes. Website sign-in uses the existing account API and stores the short-lived session only in `sessionStorage`.
- The nine Academy courses are authored once in `sites/astatradon/src/academy/courses.json` and rendered by the website and native Desktop. Authenticated completion, XP and achievements use the shared backend.
- The public website source remains in `sites/astatradon/src`; existing `dist` files and production content are not overwritten by the new page drafts.
- Website preview work may use `node scripts/Preview-Website.mjs`; it binds to `127.0.0.1` only. Source changes belong in the nested website repository and must not be copied to `dist` until release preparation is approved and verified.
- Academy starter material is deliberately local-only: browser progress is not XP, server achievements or account synchronization. Keep those labels clear until backed by authenticated APIs and additive migrations.
- Browser-only tools must keep sensitive inputs local. Routes that need backend data must use current authenticated APIs, and unavailable data stays `Unknown`, `API Required`, or `Planned`.











- 0.4.8 build43 is the current local-only candidate. It adds server-side URLhaus/ThreatFox routes and public dispatch summaries; the Website candidate uses `/intelligence/` and must remain unpromoted until production route and health gates are satisfied. No provider secrets belong in source.

- Current Desktop archive SHA-256: `2D87C8D96B493E0EB3E00382668D84FC182F3AE03CD98EE4EC07899790C0CC2F`; website candidate SHA-256: `28C90CDE47FE1EBAFD71A18A4BE16D089EE8BCC5B50D0D9133D0A1668D6E3DCC`. Build41 is retained separately as `AstatRadon-0.4.6-build41.zip`. The Desktop shortcut and existing taskbar pin now target build42. Production remains untouched.

- 0.4.8 build43 adds a server-backed achievement catalog and expands existing Forum categories, tags, usefulness voting, quote replies, and safe Markdown rendering. Desktop package SHA-256: `F9EBF9EAEBA66094516BBA9635DDB9D4702703271C44CC36B2C67CD99C683F07`; Website candidate SHA-256: `F1D03B5E20F8E8F724D89361FC367E6D97B20B3141BDD99A4F7C33221A536E9F`. Production remains untouched; no provider secrets are stored in repository files.

- 0.4.9 build45 includes an Experimental release channel, owner-side publishing validation, and a native Desktop release/update view that compares against published Stable releases without auto-install. Desktop SHA-256 `520E7C1150EC21BE82421CBC38A4929A7DA9DD3AAE58FCE17672EE2F28567F7D`; website candidate SHA-256 `7E72DFF09A788BAA6DD64B537B9575E6D3FC28C587BADCE2BBA6F6D8C4C49F77`. No production release was made.

- 0.4.10 build46 adds a RIPEstat IP/prefix/ASN lookup, local-only bounded log summary, and an explicitly authorized banner-only TCP service inspector. App SHA-256 `25C1A27C567D886FC163AD470A1D4C8ACF523860B498DAC040F25FC1C7D02AFA`; website candidate SHA-256 `8FB0775AB21B79EBB189AC3FCCACFC0C714119FFFFE86AE922DAD77609AE4EE2`. Source disclosure: the queried public IP is sent to RIPEstat; no geolocation or attribution is produced.

- 0.4.11 build47 brings Website Forum categories, tags, ratings, quote replies and moderation controls into native Desktop using the same backend records. Desktop SHA-256 `24045E660C9EE16E3FE4B18C0EAD73A2721797A1E46E1E0D63D4BEB8848AA71D`; website candidate SHA-256 `E2A3B4B47B1C48EE87ACB8614AA07EFB82E451BF79C4FFA65F2C00449D8B2907`.

- Website candidate preserves the canonical public profile URL `/u/{username}` via a constrained Nginx internal rewrite to the existing profile page. Old query-string profile links remain supported.

- Latest local candidate: Desktop/API 0.4.33 at `artifacts/AstatRadon-0.4.33-win-x64.zip` and Website at `artifacts/AstatRadon-Website-0.4.33-candidate.zip`. Status probes now include the public homepage and a bounded release manifest; production remains unchanged.

- Current local candidates: Desktop/API 0.4.34 (`artifacts/AstatRadon-0.4.34-win-x64.zip`) and Website 0.4.34 (`artifacts/AstatRadon-Website-0.4.34-candidate.zip`). Control Center health now uses the shared `/status/health` component states. Production is unchanged.

- Latest local Desktop/API candidate is 0.4.35 (`artifacts/AstatRadon-0.4.35-win-x64.zip`); Website candidate is `artifacts/AstatRadon-Website-0.4.35-candidate.zip`. Academy authoring now uses the shared audited server catalog and does not expose quiz answers publicly. Production remains unchanged.

- Latest local Desktop/API package 0.4.36 (`artifacts/AstatRadon-0.4.36-win-x64.zip`) and Website candidate `artifacts/AstatRadon-Website-0.4.36-candidate.zip` include the shared audited Academy catalog. Production is unchanged.

- Current local-only release: Desktop/API 0.4.40 (rtifacts/AstatRadon-0.4.40-win-x64.zip); Website 0.4.40 (rtifacts/AstatRadon-Website-0.4.40-candidate.zip). Latest changes include opt-in public Forum activity and non-cacheable profile responses. Do not publish production until isolated integration checks, backup/rollback preparation and explicit owner release approval. No GUI/screen interaction; tests were not run by instruction.


- Local-only candidate advanced to Desktop/API 0.4.41. Owner Dispatch mutations are audited transactionally. No tests/screen or production deployment were performed; verify on an isolated backend before release.


- Server package rtifacts/AstatRadon-Server-Release-0.4.41-preparation.zip is local only. Candidate API routes include /profiles/ privacy projection; inspect the live TLS config and create verified backups before any production change. No production connection or deployment was made.


- Current local-only candidates are Desktop/API and Website 0.4.57. Homepage has interactive, clearly labeled Workspace previews and a local-only Arsenal demo; Achievements uses distinct accessible SVG marks for every server catalog badge. Native Identity has one editor with per-field privacy toggles; Forum authors open shared Identity cards. Both Releases pages verify downloaded artifacts against catalog size and SHA-256. Hashes and shortcut targets are in CHANGELOG.md. Continue the original scope; no production deploy before isolated checks, live-state backup/rollback and explicit owner approval.









## Intelligence Evolution checkpoint · 2026-11-30 · 0.4.66
- Local Desktop candidates 0.4.65 add native Roadmap and System Status views over existing public API routes; 0.4.66 adds recent saved health samples without deriving uptime metrics. Matching site/server-preparation packages are local candidates only.
- 0.4.64 public health snapshots reflect active scheduled maintenance but preserve Outage priority. Schema and old user data are unchanged.
- No tests, UI review, migration or runtime API verification were run by instruction. Production remains unchanged and gated. Desktop startup shortcut is updated to 0.4.66; taskbar pin requires manual Windows UI action.


## Desktop public endpoints · 0.4.67
- Public roadmap and health views use AccountClient.GetPublicAsync, which permits only validated relative paths and never attaches a bearer token. Keep private calls on SendAuthorizedAsync.


## Native Intelligence Map · 0.4.68
- Desktop uses the existing public NVD/KEV, ThreatFox, URLhaus and RDAP API routes; do not embed provider keys. IOC and IP lookup require visible, per-query user consent.
- Only plot country points after an RDAP ISO code and HTTPS source URL validate. Describe the Natural Earth point as the registration country; do not infer endpoint or threat-actor location.
- World outline and label points come from sites/astatradon/src/intelligence; package both files under Intelligence/ in Desktop.


## Package output labels
- Build-PortableRelease.ps1 and Prepare-ServerRelease.ps1 accept -BuildLabel for isolated alternate output folders; default remains build62. Use validated alphanumeric/hyphen labels to preserve partial artifacts without overwriting.


## Intelligence feed filters · 0.4.70
- IOC type filters must be derived from the active provider response, never fabricated. Feed update times come from backend updatedAt metadata. Local filter changes should not trigger network calls.


## Website Intelligence source metadata · 0.4.71
- Render IOC type filters only from selected provider response fields. Display upstream updatedAt metadata for feeds; never substitute client render time for source freshness.


## URLhaus API response shape
- URLhaus endpoint returns one top-level record, unlike ThreatFox's results array. Normalize only an actual returned URL record; never fabricate an empty match as a hit.


## IOC map filter synchronization · 0.4.73
- When a threat-type filter is active, apply it to both IOC result cards and plotted markers. Markers must still require valid source coordinates and HTTPS provenance.


## Clear stale Intelligence markers · 0.4.74
- Clear prior result rows, selection and map markers before a fresh provider request. Failed lookups must not leave previous observations visually active.

## Website local EXIF inspection · 0.4.74-exif
- EXIF inspection runs entirely in the browser and accepts JPEG only, capped at 20 MiB. Validate every TIFF offset before reading. Show GPS-block presence only; never display the coordinates. Keep the mirrored `src/AstatRadon.Server/wwwroot/workspace/workspace.js` in sync with `sites/astatradon/src/workspace/workspace.js`.
- Website Regex Tester must run user patterns in a disposable Web Worker, limit pattern/input size and terminate timed-out workers to prevent main-thread lockups.

## Native Gateway routing · 0.4.75
- Gateway must open the native WinUI client for community features; do not add a browser handoff for Nexus, Dispatch or Arsenal. The public Website remains a separate product surface.
- Gateway source changes require a fresh `Build-Startup.ps1 -VersionName ...` output and passing that exact `-LauncherVersion` to `Build-PortableRelease.ps1`; the portable packager copies the launcher instead of compiling it.
- Website Base64 operations must remain local, provide both UTF-8 encode and strict decode modes, and enforce input/output size ceilings.
- Website password generation must use Web Crypto with unbiased rejection sampling and reject lengths outside the documented integer range.


## Shared intelligence API · 0.4.79
- Public DNS, RIPE IP/ASN and domain RDAP lookups in Desktop and Website must use the existing backend routes so the current per-IP request throttle and server cache are shared. Keep provider hosts fixed, validate public inputs, bound response sizes, and omit RDAP contact/vCard fields.
- Browser Workspace network lookups use the same API routes. Keep the mirrored `src/AstatRadon.Server/wwwroot/workspace/workspace.js` synchronized with the Website source.
- Do not deploy these provider integrations without isolated verification and the owner's separate production approval.

- DNS lookups accept only the six allowlisted record types A, AAAA, CNAME, MX, NS and TXT. Canonicalize their order and include the complete type set in the cache key.


- Native Arsenal categories use their specification-defined accent colors. Keep the selected tool's description, status, and authorization requirements synchronized with its catalog entry.


- Public domain, IP, ASN and RDAP lookup clients send identifiers in bounded JSON POST bodies, not query strings. Keep GET support only as a backward-compatible server contract.

