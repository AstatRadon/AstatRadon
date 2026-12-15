## Arsenal catalog handler coverage · 2026-12-14

- Added a Desktop Smoke invariant that extracts each operation ID from the Arsenal catalog and checks that it has either an explicit Desktop dispatch branch or a shared `ToolEngine` implementation. This protects future catalog additions from appearing launchable without a handler.
- The complete Desktop Smoke suite passed locally. GitHub Quality run #667 (`49408392387`) passed Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration for commit `f51b4d96ff22ea6bf03d4b00a8dc9c8158ee10af`.
- This test-only change did not modify Website assets, production services, account data, or release packages. The broader 0.5.0 acceptance gates remain open.

## Intelligence graph mobile fit · 2026-12-14

- Removed the graph SVG's fixed 700 px minimum width and added a cache key to its stylesheet link. At 375, 500, and 768 CSS pixels, a headless browser confirmed that the document and body stay at the viewport width and no element extends beyond it.
- Added a Website regression for the responsive graph rule. All Website and Website-tool regressions passed locally; GitHub Quality run #655 (`49388334996`) passed for commit `bc6285adb3a9dc31efbddafcd71a2e9270200727`.
- Published static root `/srv/astatradon/releases/site-20261214-intelligence-graph-responsive-r1/root`; rollback `/srv/astatradon/current.rollback-intelligence-graph-responsive-20261214r1` points to the exact previous root. A mode-700 backup at `/srv/astatradon/backups/site-intelligence-graph-responsive-20261214r1` preserves both old files and the root pointer; its SHA-256 manifest verifies. Recursive comparison confirms exactly `intelligence/index.html` and `intelligence/map.css` changed.
- Public HTML and cache-versioned CSS hashes match the prepared source, `/intelligence/` returns 200, CSP/HSTS are present, API health is `ready`, and API/Nginx/PostgreSQL are active with API restart count 0. No API, account data, database, or release catalog was changed.

## Guest-mode Investigations and Settings visual pass · 2026-12-14

- On the isolated `portable-community-0-5-0-registration-layout-final-20261214` Desktop package, inspected the 1920×1080 Guest Arsenal, Investigations, and Settings views. The local-only notice clearly says investigations and new Evidence Vault copies are stored on-device and identifies DPAPI's same-Windows-profile recovery boundary.
- Opened and cancelled the New Case dialog; the empty local list remained unchanged. Settings navigation and Russian search for “резервная копия” returned the backup-information card; cleared the search afterward. Read-only inspection confirmed guest gates for account security, trusted devices, sessions, and notifications. No credentials were entered, no settings changed, and no backup was created/imported.
- This adds a visual and UI Automation check for these guest paths only. It does not close authenticated/non-admin acceptance, full role/page review, accessibility speech, DPI, or final release gates.

## Evidence Vault hardening published · 2026-12-14

- Published immutable Website root `/srv/astatradon/releases/site-20261214-evidence-vault-buffer-wipe-r1/root`; `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-evidence-vault-buffer-wipe-20261214r1` targets `/srv/astatradon/releases/site-20261214-support-login-guard-r1/root`.
- Root-only snapshot `/srv/astatradon/backups/site-evidence-vault-buffer-wipe-20261214r1` passed SHA-256 verification before and after the switch. The release differs from its predecessor only in `workspace/index.html`, `workspace/evidence-vault.js`, and `workspace/evidence-vault-ui.js`. Live hashes match source: HTML `B01171ED769C81899AACA2F349BF49B9CB9D5BCC1F7BF63A183E55010712535B`, JS `F8B64D991EDE1C716990A4BCF3773DA659C5E3EDAF437E2BD40E57802F084023`, UI `8A4722295F934C40FC81FB4AF4FB1BC6ABB032FE54F0CBBD233A33C4EC777B19`.
- GitHub Quality run #596 (`49313770767`) passed Windows Release/regressions and PostgreSQL community authorization integration. Public preflight passed all 17 nonlegal routes; `/health` and `/api/health` report `ready`, CSP/HSTS are present, Nginx/API/PostgreSQL are active, and API restart count is 0. `/terms/` and `/privacy/` remain HTTP 404 pending approved legal copy. No API binary, database, account data, or release metadata changed.
- Local API Release build and all 46 Website regressions passed. Broader 0.5.0 acceptance remains open, including legal approval, TPM runtime, independent MFA key recovery, spoken Narrator output, wider UI/role acceptance, and final owner release acceptance.

## Gateway focus verified with Windows UI Automation · 2026-12-14

- Rechecked the current isolated Desktop 0.5.0.0 executable (SHA-256 `5AF204DA21CAC12AE4CB18FCE9893B978E98305BB5D124FC530E1D4F3F85CE51`) on DISPLAY2, the 24-inch secondary monitor. The visible keyboard sequence and Windows `AutomationElement.FocusedElement` agreed: Email → Password → «Показать пароль» → «Войти»; each queried control reported `HasKeyboardFocus=true`.
- The earlier Email-after-Tab mismatch came from the `sky` screen snapshot's stale focused-element text, not the Windows UI Automation focus provider. Registration exposed username, email, password, confirmation, and both consent controls; Recovery exposed email and its send action. No credentials were entered, no form was submitted, and no account or production data changed.
- Narrator speech remains unverified. This supersedes prior notes attributing the focus discrepancy to the Windows accessibility provider; TPM runtime, independent MFA-key recovery, approved legal text, broader cross-component audit, and final owner acceptance remain open.

## Secondary display regression check · 2026-12-14

- On the isolated guest Desktop package, the Overview, local Investigations, Academy course list, and lesson view rendered at 1900×1042. Navigation and lesson opening worked; no lesson answer or progress was submitted.
- Settings clearly gated synchronized features behind sign-in. The Updates page displayed Desktop 0.5.0 on the Stable channel and explained that downloads are checked against the HTTPS manifest while automatic installation stays disabled until package signing is available.
- A sign-in attempt with the user-provided QA account was rejected with the Gateway message to check credentials and email confirmation. No verification email was requested, and no password or email-confirmation setting was changed. This does not replace the earlier successful sign-in check for the separate QA account documented below.
- GitHub Actions Quality runs #561 (`49268575150`) and #562 (`49269699812`) passed for the QA checkpoints. This visual QA note changes documentation only; Website/API production assets and data were not changed. TPM hardware execution, independent production MFA-key recovery, spoken Narrator output, and final owner acceptance remain open gates.

## Gateway initial keyboard focus · 2026-12-14

- A fresh packaged Desktop launch showed that the initial Gateway email focus was reported by UI Automation but had no visible keyboard focus ring. The email field now receives `FocusState.Keyboard` when it loads, so initial keyboard focus is explicit and visible.
- The Desktop Smoke regression passed, the full Release solution build completed with 0 warnings and 0 errors, and `git diff --check` passed. The isolated package `artifacts/AstatRadon-0.5.0-gateway-focus-20261214-win-x64.zip` is 149,583,341 bytes with SHA-256 `9C6E5402C4D7379C1AE179DDAAF572B65373CA88907F689EF8EF20B4EA434A0E`.
- Visual QA showed the initial outline on Email and advanced it to Password with Tab. UI Automation continued to report Email after Tab; this may be an automation-provider mismatch and is not proof of Narrator speech. Narrator output remains unverified.
- This is a Desktop-only source change. No Website/API production assets, database, account data, or service were changed. Paired 0.5.0 release acceptance remains gated.

## Gateway focus GitHub CI · 2026-12-14

- GitHub Actions Quality run #544 (`49254603500`) passed both Windows release build/regression checks and PostgreSQL community authorization integration for commit `02d4715b3f52553947fa3950d805de5dd22feb9b`.
- The run verifies the committed source and automated checks; it does not verify Narrator speech or close the remaining 0.5.0 release gates.

## Gateway and guest visual regression recheck · 2026-12-14

- On the isolated test package, visual QA confirmed the initial email focus, Tab movement to Password, and Guest navigation into the local Arsenal without signing in or submitting data.
- After Tab, the visible focus outline is on Password while the UI Automation snapshot still reports Email. This is a repeatable accessibility-provider/focus-report mismatch; spoken Narrator output remains unverified. No production service, account, or user data was touched.
- GitHub Actions Quality run #546 (`49255625532`) passed Windows release build/regression checks and PostgreSQL community authorization integration for commit `0fec6e0343e8c16f0aec9ad07fe4eacfd0be3810`.

## Desktop visual and sign-in acceptance · 2026-12-14

- Built a fresh isolated Desktop + Startup pair from the current source, generated its Startup integrity manifest, and launched it without using the older workspace payload. Startup verified the packaged Desktop files, and the HTTPS `/health` probe reported connected.
- The Gateway opened and accepted the user-designated QA account against the official service. The account showed the `Administrator` role, so no administrative controls or data were accessed. The session was explicitly signed out and the login form was left blank.
- Guest mode opened the local Arsenal workspace. The account Profile page correctly showed that sign-in is required. This is a focused visual and sign-in check; it does not close the full 0.5.0 accessibility, hardware-backed startup, MFA recovery, legal approval, or owner-acceptance gates.

## Community route authorization matrix · 2026-12-14

- The general Community API integration matrix still expected 73 endpoint declarations after eight routes had been added (four private-dialog routes and four closed-channel membership administration routes). The dedicated CI integration covers direct-message behavior, but the full matrix's route-count guard had not been refreshed.
- Added four explicit anonymous-denial probes for listing/creating dialogs and reading/sending dialog messages; updated the source inventory guard to 81 declarations. Extracted the one-to-one route-to-probe check into a standalone PowerShell verifier and added it to GitHub Quality before the PostgreSQL authorization job, so route inventory validation runs independently of the full local integration harness.
- The standalone verifier now covers both API route files: all 81 `CommunityEndpoints.cs` routes and all 67 method/path declarations in `Program.cs` map exactly once to an explicit authorization/public probe. PowerShell parser validation passed; the four direct-dialog probes are present.
- Release solution build passed with 0 warnings and 0 errors; `AstatRadon.ServerChecks` and Desktop Smoke both exited successfully. This was a local source/test correction; no production API, database, or Website was changed.

## Community direct messages rollout · 2026-12-14

- Published the previously missing private-message API and Workspace interface together. API deployment has a retained rollback target; the Website was cloned into a new immutable site root and only the three Workspace files were replaced. Direct-message tables and the history index were added without changing existing account, course-completion, or XP totals.
- A root-only PostgreSQL backup was verified before migration. The candidate migration passed on a restored clone using the same API database role, then on production. Public API health is `ready`; anonymous access to the direct-dialog route returns 401. Workspace HTML/CSS/JS return 200 and match the prepared candidate hashes.
- The post-deployment public release preflight passed all 17 routes, security-header checks, and existing API/Website download-manifest parity. GitHub Quality run #448 passed. The incremental feature is deployed; this does not close the overall 0.5.0 objective. Broader Desktop, Website, API, security, accessibility, localization, and final acceptance audits remain active as listed below.
## Release integrity and CI refresh · 2026-12-13 20:04 UTC

- Streamed the published Beta 0.5.0 package from the live public HTTPS chunk endpoints without saving an archive. The reconstructed byte stream is 149,011,451 bytes and hashes to SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`, exactly matching both the public Website manifest and API release catalog. This verifies the actual published bytes; no production files were changed.
- GitHub Quality run `49156959146` for commit `c3ca1039e4492451d304ee31a3237e8a97ce822b` completed successfully, including Release build, server security, Desktop smoke, and Website/Control Center regression checks.
- The 0.5.0 release remains gated on TPM-backed runtime acceptance, independent recovery of the production MFA encryption key, spoken Narrator confirmation, and final owner acceptance.

## Arsenal screen-reader names · 2026-12-11

- Исправлено отсутствие доступного имени у фильтра Arsenal: UI Automation теперь объявляет «Фильтр отображения инструментов»; категории и выбранный инструмент также получили локализованные имена.
- Добавлена Smoke-регрессия. Изолированная Release-сборка прошла без предупреждений/ошибок; Desktop Smoke и ServerChecks завершились с кодом 0. Живое дерево UI Automation тестового окна подтвердило имя фильтра. Проверка реального озвучивания Narrator не подтверждена.
- Публичные 17 URL и оба health endpoint ранее прошли preflight. Изменения касаются только Desktop; production-сайт/API не изменялись. Открыты обязательные TPM/MFA/VPS/приёмочные gates.# Control Center compressed HTML consistency · 2026-12-07

## Control Center capability-gate timing · 2026-12-09

- The signed-in shell was revealed before `/account/profile` returned its server-computed capabilities. Privileged navigation was hidden later in the same async function, leaving a short exposure window after login.
- The shell now remains hidden until the profile capability projection is applied. Newsroom, Academy, and Support visibility checks require literal `true`, so absent or malformed capability values fail closed. API authorization remains the enforcement boundary.
- Added ordering and strict-capability assertions to `test-role-capability-gating.cjs`. All 27 Website tests and 8 Website-tool tests passed (35/35); JavaScript syntax checks, canonical Website/API static-copy and compressed-asset parity, and `git diff --check` passed.
- Published the final static update at `/srv/astatradon/releases/site-20261209-role-gate-r2/root`; rollback link `/srv/astatradon/current.rollback-role-gate-20261209r2` points to the known-good `site-20261209-safe-map-dom-r1/root`. Root-only six-file backup and hash checks passed. r2 corrected the precompressed HTML variants after the first publish; negotiated gzip now decompresses exactly to the live HTML, and the script, catalog, and manifest hashes were rechecked. Nginx/API/PostgreSQL are active and API health is `ready`. GitHub implementation and deployment evidence are pushed. Full 0.5.0 acceptance gates remain open.

# Control Center compressed HTML consistency · 2026-12-07

- Corrected the Control Center compression synchronizer to regenerate and verify both gzip and Brotli variants for `control/index.html` as well as `control/control.js`. Added decompression assertions so stale HTML variants fail Website regressions.
- The targeted Website localization/asset test passed; the Release solution built with 0 warnings and 0 errors; ServerChecks and Desktop Smoke passed. GUI review remains deferred until the user returns.
- Published the compatible API and Control Center delta; full 0.5.0 Desktop/download publication remains deferred. The public download manifest and package remain untouched.

# Owner release editor production update · 2026-12-07

- Published Owner-only release metadata editing and its Control Center edit/cancel flow. Active API build hash: `113C46ED3BF2D04777F744A966CB61B0303BB8584E03A8B3D58F5C5173B2C07E`. Active roots: `/opt/astatradon/releases/api-20261207-owner-release-edit-r1` and `/srv/astatradon/releases/site-20261207-owner-release-edit-r1/root`.
- Kept rollback links to `/opt/astatradon/releases/api-20261207-sql-hardening-r1` and `/srv/astatradon/releases/site-20261207-release-copy-clean-r1/root`. A root-only PostgreSQL custom-format backup is at `/srv/astatradon/backups/owner-release-edit-20261207/astatradon_accounts.dump` (SHA-256 `afca2806dc3718d23f9e8961f11b7b2e27457d08231ed48ab1d9dceb06b5d7d8`); no schema migration ran.
- Post-switch checks returned HTTP 200 for `/`, `/control/`, `/api/health`, `/api/releases`, and `/download/release.json`; health is `ready`. The Control Center is served with gzip and decompresses to the deployed HTML. API release catalog and public download manifest hashes matched their pre-deployment snapshots. Desktop download chunks were not changed.
- One request returned HTTP 502 during the API service restart; health recovered immediately and all post-switch checks passed. Screen-based review remains deferred until the user returns.

# Paired release candidates r3/r4/r5 · 2026-12-07

- Rebuilt the portable Desktop package after centralizing the remaining Desktop brush colors and adding a regression guard; rebuilt the Website candidate with matching download chunks and prepared the paired server bundle against the current API r4.
- All candidate hashes, file counts, regression results, and remaining production/visual gates are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md` and `docs/ENGINEERING_CHANGELOG.md`.
- The full paired Desktop release remains local because the VPS does not have enough free space for that package. Public release metadata remains unchanged, and Desktop screen acceptance is still waiting for the user; the separate Owner API/Control Center delta is recorded below.

# Owner release metadata editing · 2026-12-07

- Added the audited Owner API update route and Control Center edit/cancel flow for existing releases. Duplicate versions conflict; missing or withdrawn releases return not found. Canonical Control Center HTML and JavaScript now sync into the API wwwroot during builds.
- Schema review caught and corrected the UUID foreign key requirement for `admin_audit.target`: release events keep that target null and record the release ID in the reason. The first server prep r1 was invalidated before publication; corrected prep r2 and current prep r3 passed archive verification.
- The isolated PostgreSQL suite passed Owner update persistence, duplicate-version conflict/no-corruption, and audit-entry cases. Build, ServerChecks, Desktop Smoke, all 24 Website regressions, compressed-asset checks, and cross-archive verification passed. The compatible API and Control Center assets are deployed as documented above; GUI review remains open.

# Production API SQL hardening deployment · 2026-12-07

- Published the tested Linux API r4 as `/opt/astatradon/releases/api-20261207-sql-hardening-r1`, retaining the prior release at `/opt/astatradon/current.rollback-sql-hardening-20261207`. Only API/Core assemblies changed; no database migration or Website asset update was required.
- The live API health hash matches the r4 assembly, health is `ready`, and homepage, Workspace, API catalog, and download manifest return HTTP 200. Public API catalog and Website manifest remain aligned at the existing release digest.
- Full Desktop/Website candidate publication remains deferred because the VPS free space is below the Desktop archive size. See the production release record for exact paths, hashes, and remaining gates.

# API leaderboard SQL hardening · 2026-12-07

- Removed the interpolated XP-source predicate from the authenticated Rank leaderboard; period and direction are now bound parameters in a static SQL statement. Expanded the SQL source guard to catch interpolation through an `sql` variable.
- ServerChecks and Release build passed. Full Community API/PostgreSQL integration passed against an isolated copy of the PostgreSQL 16 test cluster, including all seasonal and per-direction leaderboard cases. The clone and test API were stopped; no production or original test database was used.
- Linux x64 API was republished; server preparation r4 (208,800,710 bytes, SHA-256 `AEF8287DF1BE36D318F8571427CD2F518484DE070079A4EC29526B6828B13FA2`) binds it to unchanged Desktop r2 and Website r3 packages. Package verification passed. Exact DLL hash and remaining production/GUI acceptance gates are recorded at the top of `docs/PRODUCTION_RELEASE_0.5.0.md`; GUI access is paused at the user's request.

# API SQL command hardening and paired r3 candidate · 2026-12-07

- Replaced the moderation action's interpolated SQL column with separate fixed SQL statements and bound parameters. Added a ServerChecks source guard against interpolated SQL command text across API source.
- ServerChecks passed, the full Release solution build completed with 0 warnings and 0 errors, and `git diff --check` passed. Release bundle verification passed for Desktop, all 12 Website chunks, and 396 API + 72 Website server payload files with 9 API dependency notices; no secrets or PDBs were packaged.
- Refreshed the paired Website and Linux server preparation artifacts; exact sizes, hashes, and the unchanged Desktop r2 hash are recorded at the top of `docs/PRODUCTION_RELEASE_0.5.0.md`.
- No production changes were made. Public release metadata/catalog reconciliation, VPS capacity, Desktop visual review, independent MFA key recovery, TPM-backed runtime checks, and owner release acceptance remain open. Screen use remains paused at the user's request.

# Portable Desktop candidate support-priority-r1 · 2026-12-06

- Собран self-contained Windows x64 Desktop-кандидат 0.5.0: `artifacts/AstatRadon-0.5.0-support-priority-r1-win-x64.zip`, 149,063,069 байт, SHA-256 `8AE79A53F7D428A8F813E2FB7BB20AECCCD6AB382B3C88868BBE2140B17423AE`.
- Проверены все 543 файла Desktop по SHA-256 манифесту внутри архива: несовпадений 0; PDB-файлов нет. Production download manifest/catalog не изменён; GUI-приёмка и проверка входа в Desktop остаются открытыми.

## Тестовый вход и отзыв сессии · 2026-12-06

- Разрешённый тестовый аккаунт успешно прошёл login через production API (HTTP 200) и получение профиля (HTTP 200). Серверный logout вернул HTTP 204; повторный refresh с тем же токеном отклонён HTTP 401.
- Пароль и содержимое профиля не включались в отчёт. Вход оставил ожидаемую запись в серверной истории аккаунта; профиль и прочие данные аккаунта не изменялись. Проверка не использовала экран и не проверяла UI Desktop.

# 2026-12-06 · Desktop/Website candidate r40 · logout returns to Gateway

- Sign-out now clears guestMode before routing to Overview, so sessions that began in guest mode return to Gateway after local credentials are cleared. Smoke checks logout → guest reset → Overview; Release build and the complete Smoke suite passed.
- Desktop x64 r40: artifacts/AstatRadon-0.5.0-overhaul-20261206-r40-logout-gateway-win-x64.zip · 149062690 bytes · SHA-256 ADCECCE5A635EAE362245680A6C3E88569016EABDA82FE8648170572711B47AD.
- Website candidate r40: artifacts/AstatRadon-Website-0.5.0-r40-logout-gateway-candidate.zip · SHA-256 1C58E377819471CA51CE71A57743D85A0A1A8E143EFE62C0EC85E5443B8F6EB9.
- Linux server preparation r42: artifacts/AstatRadon-Server-Release-0.5.0-r42-logout-gateway-preparation.zip · 208406264 bytes · SHA-256 440F19C228CE60B3B860446D3E0A1125B0D813342A4242DEFA8FF8E60C73C1AC. Verified all 12 Desktop chunks, all 468 API/Website hashes, archive bindings, and secretsIncluded=false.
- Read-only live HTTP check: homepage 200 and /api/health ready. Production was not updated: VPS has about 115 MiB free, versus about 149 MiB for the full download chunks, so safe staging and rollback cannot fit. GUI acceptance remains deferred.
# 2026-12-06 · Desktop/Website candidate r39 · capture TOTP before background login

- Gateway now reads the TOTP control on the UI thread before entering Task.Run, so background login work no longer accesses a WinForms control. Release Smoke build and the full Smoke suite passed; Startup --inspect passed.
- Desktop x64 r39: artifacts/AstatRadon-0.5.0-overhaul-20261206-r39-gateway-threadsafe-win-x64.zip · 149062679 bytes · SHA-256 2C416ACC107141CD71EE03907516422B31459010BD6D8D8CC76AAC27F52EB848.
- Website candidate r39: artifacts/AstatRadon-Website-0.5.0-r39-gateway-threadsafe-candidate.zip · SHA-256 8F9B6E7BE33209F681F364C55D9CCD3AD82AE77D67E10448174858363E9EFB47.
- Linux server preparation r41: artifacts/AstatRadon-Server-Release-0.5.0-r41-gateway-threadsafe-preparation.zip · 208406262 bytes · SHA-256 B52346D0E83A2B3A77F9D25196233EC3F05882E6888C63D20DBEEFF5B1ACE08A. Verified all 468 API/Website hashes, the 12 Desktop chunks, and both archive bindings; secretsIncluded=false.
- Production was not changed. Screen-based acceptance remains deferred.
# 2026-12-06 · Desktop/Website candidate r38 · accessible Gateway fields

- Gateway inputs now expose an accessible name from their visible label and a protected-field description for passwords, improving screen-reader announcements.
- Release Smoke build and checks passed; Startup --inspect completed without opening the interactive window.
- Desktop x64 r38: artifacts/AstatRadon-0.5.0-overhaul-20261206-r38-gateway-a11y-win-x64.zip · 149062635 bytes · SHA-256 35C5A165CB24EBC8155E541315E14BF9697DAA115183C603775B0E56163BBA0C.
- Website candidate r38: artifacts/AstatRadon-Website-0.5.0-r38-gateway-a11y-candidate.zip · SHA-256 110BAB6AAB631E7B05414BDF4D73FCCEF41E0EAFA8277BDAD92EC88223E2450E.
- Linux server preparation r40: artifacts/AstatRadon-Server-Release-0.5.0-r40-gateway-a11y-preparation.zip · 208406180 bytes · SHA-256 971A8A78B1BF3BE6688377D27778AF1DC599FB7902D59D97C8355176B9E0559B. Verified the 12 Desktop chunks, all 468 API/Website hashes, and both archive bindings; secretsIncluded=false.
- Production was not changed; visual testing is deferred.
# 2026-12-06 · Desktop/Website candidate r37 · Gateway resend address

- Resending confirmation now uses the address on the active Gateway tab. Recovery no longer sends to a stale email left on the login tab. Smoke regression, Release build, and Startup --inspect passed.
- Desktop x64 r37: artifacts/AstatRadon-0.5.0-overhaul-20261206-r37-gateway-resend-win-x64.zip · 149062638 bytes · SHA-256 11B69129C5F2F95705F3A93431A318EF0A760CD1C5C5BDC40CFA7565BDDA0B1D.
- Website candidate r37: artifacts/AstatRadon-Website-0.5.0-r37-gateway-resend-candidate.zip · SHA-256 BD0F31D793C333C4147F3FD948542E206254080DC657CB3B722B729F3B046AF7.
- Linux server preparation r39: artifacts/AstatRadon-Server-Release-0.5.0-r39-gateway-resend-preparation.zip · 208406265 bytes · SHA-256 06B93EE53AD8D5B017314A2649E1009D716118B6E490074577D9A3A15D90F57E. Verified the 12 Desktop chunks, all 468 API/Website hashes, and both archive bindings; secretsIncluded=false.
- Production was not changed; interactive testing awaits the user's return.
# 2026-12-06 · Desktop/Website candidate r36 · Gateway keyboard submission

- The active ASTAT Gateway form now submits from Enter: login, registration, or recovery. Startup --inspect completed without opening the interactive window. Release Smoke build and checks passed, including a regression assertion for active-form routing.
- Desktop x64 r36: artifacts/AstatRadon-0.5.0-overhaul-20261206-r36-gateway-enter-win-x64.zip · 149062644 bytes · SHA-256 741751313D1C92E6C0B6DE6FD6128EBA8749ECD10F2F7630B5C8366BC79451CF.
- Website candidate r36: artifacts/AstatRadon-Website-0.5.0-r36-gateway-enter-candidate.zip · SHA-256 168276B4409576F5ED8B4385B0D1A764DAE3D98873A404DEC4247537C684951D.
- Linux server preparation r38: artifacts/AstatRadon-Server-Release-0.5.0-r38-gateway-enter-preparation.zip · 208406279 bytes · SHA-256 F09BF44AF5904F2339C5D75717053E11177F8D050CB2A173CE6041F423848D26. The 12 Website chunks match Desktop; all 468 API/Website payload hashes match the manifest, archive bindings were checked, and secretsIncluded=false.
- Production was not changed. Screen-based acceptance remains deferred as requested.
# 2026-12-06 · Desktop/Website candidate r35 · accessible Overview loading state

- Desktop Overview now shows an accessible loading placeholder immediately while local widget preferences are read, then replaces it with the dashboard. Navigation clears the placeholder, and the render-generation guard prevents stale async results from updating a newer page.
- Release build and all Desktop Smoke checks passed. Native UI acceptance is still pending; the user asked us not to use the screen during this session.
- Desktop x64 r35: `artifacts/AstatRadon-0.5.0-overhaul-20261206-r35-overview-skeleton-win-x64.zip` · 149052511 bytes · SHA-256 `E9BF3C2249D9C95DC0C9BF15323FB8BC95E0521F72549C0B960C0BB72E28374D`.
- Website candidate r35: `artifacts/AstatRadon-Website-0.5.0-r35-overview-skeleton-candidate.zip` · SHA-256 `1132B1120C37D866FDBE98B02CBE6E8F9741116B3897446CDC26DE38514A0DFC`. The 12 release chunks reconstruct the exact Desktop archive size and hash.
- Linux server preparation r37: `artifacts/AstatRadon-Server-Release-0.5.0-r37-overview-skeleton-preparation.zip` · 208397823 bytes · SHA-256 `8F6FED2DF9C86E7093F72BABDDB521435B8C85EFF732263C8AED06E613DEE820`. All 396 API and 72 Website file hashes match the manifest; archive bindings match the r35 pair and `secretsIncluded=false`.
- Candidates remain local. Production Website/API were not changed. Full 0.5.0 acceptance and visual Desktop retest remain open.
# 2026-12-06 · Desktop/Website candidate r34 · stale Overview render guard

- Resolved the local self-contained crash dump to `BuildOverviewAsync` adding the progress indicator after an API response. Overview now checks a render generation after asynchronous operations; a focused Smoke check confirms a newer page render invalidates the stale generation. The original crash root cause still requires an authorized native UI retest.
- Desktop x64 r34: `artifacts/AstatRadon-0.5.0-overhaul-20261206-r34-overview-render-guard-win-x64.zip` · 149,052,362 bytes · SHA-256 `6DE31463DCC467DF22BC911B34C07BF806DE65DD9DEF0775E4B0E6B9B848000A`. The portable package verifier matched all 543 Desktop manifest records; the self-contained runtime and launcher are present and no PDB files are included.
- Website candidate r34: `artifacts/AstatRadon-Website-0.5.0-r34-overview-render-guard-candidate.zip` · SHA-256 `0E0D38705E855E3A75AFA8BB2149E4F73B7C121354713BED872D01F325D152A1`. All 12 download parts were hashed in sequence and match the exact Desktop archive size and SHA-256.
- Server preparation r34: `artifacts/AstatRadon-Server-Release-0.5.0-r34-overview-render-guard-preparation.zip` · SHA-256 `67B1FDB2E26C20C7091DECF5E109FD9375CF1EB1AC30E7AE932CAD0FE786D6AD`. All 396 API and 72 Website per-file size/SHA-256 records match the ZIP; the manifest binds the Desktop and Website archive hashes, declares `secretsIncluded=false`, and the archive contains no PDB or sensitive configuration files.
- Desktop Release build and all Smoke checks passed. This remains a local paired Desktop/Website candidate: public production and release catalog were not changed while interactive Desktop acceptance remains pending.

# 2026-12-06 · Русские подсказки Arsenal и версия · кандидат r33

- В двух сводках обновлений `Stable` заменён на «стабильная версия»; локализованы публичный поиск профиля Arsenal (пример, placeholder, ошибка и результат), резервное отображение версии и отсутствующие данные Windows Firewall. Добавлены Desktop Smoke assertions; сборка Smoke завершилась без предупреждений/ошибок, все проверки Smoke прошли.
- Desktop x64 r33: `artifacts/AstatRadon-0.5.0-overhaul-20261206-r33-localized-copy-win-x64.zip` · 149,051,690 байт · SHA-256 `C106148F4E2109358A700467626C73D2CF09EBA34E6A627C394A6DE975CBC184`.
- Website-кандидат r33: `artifacts/AstatRadon-Website-0.5.0-r33-localized-copy-candidate.zip` · SHA-256 `F01DD9C35CB6736D6A0EB912EAC603370648766C3F852350D20545B989A2829E`. 12 частей загрузки потоково пересчитаны; размер и SHA-256 совпадают с манифестом и Desktop-архивом. Упакованный Launcher `--inspect` завершился с кодом 0, состояние локального session-файла не изменилось.
- Подготовлен Linux x64 серверный пакет `artifacts/AstatRadon-Server-Release-0.5.0-r33-paired-copy-preparation.zip` · 208,391,859 байт · SHA-256 `3ECDCD4DA77B57E39FC5D51E5D4F6A9A7E9E98182015E578DFD4D7FE11C87C6A`. Manifest binds Desktop/Website r33; проверены все 396 API и 72 Website file size/SHA-256 (ноль расхождений), `secretsIncluded=false`, PDB и секретных файлов в ZIP нет.
- Production Website, API и release catalog не менялись. Авторизованный просмотр Desktop, TPM, независимое восстановление MFA-ключа и финальные paired-release гейты остаются открытыми.

# 2026-12-06 · Связанный Desktop/Website-кандидат r32

- Создан автономный Desktop x64-кандидат `artifacts/AstatRadon-0.5.0-overhaul-20261206-r32-status-copy-win-x64.zip`: 149,051,725 байт, SHA-256 `9202E64E421F7C9272D3614721B63BAC07DB14BC13A2C531B410518085B0A2A5`.
- Создан парный Website-кандидат `artifacts/AstatRadon-Website-0.5.0-r32-status-copy-candidate.zip`, SHA-256 `FA0F2F9FF6B28FE6BB6C1213CEB8567A3668A19F0AC79E07F3CB373DB58A537E`. 12 частей манифеста восстановлены потоково; размер и SHA-256 полностью совпали с Desktop-архивом. В ZIP 778 записей, PDB нет, запускатель, runtime-конфигурация и `README-START.txt` присутствуют.
- Упакованный Gateway запущен в диагностическом режиме и визуально проверен при 1920×1080: форма входа и кнопки видны целиком, поля пустые. Авторизация не выполнялась; изолированный процесс закрыт. Эта проверка не заменяет авторизованный просмотр и тесты других DPI.
- Кандидаты не публиковались в production. Website source в этом этапе не менялся; текущий публичный сайт/API и release catalog оставлены без изменений до полного принятия 0.5.0.

# 2026-12-06 · Русские подписи Desktop

- Переведены оставшиеся видимые смешанные англо-русские фразы в описаниях релизов, дорожной карты, тарифов, активных сессий, доверенного устройства и админ-каталога. Внутренние API-значения сохранены.
- Полная Release-сборка решения завершилась успешно (0 предупреждений, 0 ошибок); Desktop Smoke прошёл.
- Изменён только Desktop и регрессионная проверка. Главный сайт и production API не затрагивались; принятие парного релиза и производственные проверки остаются открытыми.

# 2026-12-05 · Final Desktop status labels localized

- Translated the HTTPS/TLS result headings and Support error prefix in the Desktop UI. Added a Desktop Smoke regression check for the Russian labels and absence of the old English copy.
- `dotnet build AstatRadon.sln -c Release --no-restore` and `dotnet run --project tests/AstatRadon.Smoke -c Release --no-build` completed with exit code 0. This is a local Desktop candidate; the public Website and production API/catalog were not changed because this copy is not an accepted paired release.
- Visual inspection of r27 at 1920×1080 confirmed the Gateway is unclipped and API-connected; no credentials were entered. The window is borderless/maximized in the current screen surface, so resize and alternate-DPI behavior could not be exercised through the available UI controls.

# 2026-12-05 · Portable release launcher discovery

- Corrected the portable packager's stale default launcher name. With no explicit version, it selects the newest complete launcher directory; an explicitly requested release must exist and include both the executable and runtime config. Missing probe input is rejected before build output is created.
- PowerShell parsing and Desktop Smoke passed. A full portable package run auto-selected r14 and the embedded launcher SHA-256 matched the source file. Desktop candidate SHA-256 `ef3885271e9c810ecca6429c9996d5ff18160caa46b8b1037448ba1dbada96f5`; paired Website candidate SHA-256 `bcbdc58deb605f4ea0420f1b0ee4372ccd67125116e20b3e1b87ee09424d26cb`. Reassembled all 12 Website chunks and verified their size/hash against the Desktop archive manifest.
- The Website candidate remains local. Production release catalog reconciliation and VPS capacity remain open gates.

# 2026-12-05 · Desktop responsive context pane

- The Desktop shell now hides its 236-DIP context pane below 1280 effective pixels and restores it when resized wider. The change leaves the persisted navigation preference untouched.
- Desktop Smoke passed; the Release solution built with 0 warnings and 0 errors. Packaged candidates were rebuilt: Desktop SHA-256 `e32defaba67ff0236b2e9e424757f55ee9ad0fd34ed72f423d6c34c1bebde772` and Website SHA-256 `04c308ad909d7d8429c943ba8a9c40803690f3deefa69a7ce3802990165f88f6`. The 12 Website chunks were recombined and match the Desktop manifest exactly.
- Multi-DPI visual verification remains open. Production and Website source were not changed; publication remains gated by VPS capacity and API/release catalog reconciliation.

# 2026-12-05 · Configured-owner identity boundary

- Expanded the API integration matrix to assign the fixture the `Owner` role without configuring it as the platform owner, then test all 42 administrative routes. All 16 reads and 26 writes returned HTTP 403, and its profile advertised no owner/admin capabilities. The test stops early if the isolated database already contains a configured Owner.
- The complete Community API/PostgreSQL suite passed after this addition; post-run fixture tables were empty and the temporary API/PostgreSQL services were stopped. This verifies the unconfigured-owner denial matrix but does not close the broader per-permission role audit or production MFA-key recovery gate.

# 2026-12-05 · Community API suite rerun

- Repaired an integration-test race caused by normal startup cleanup of expired refresh sessions. Expired credentials must still receive HTTP 401 whether the expired row is retained for the endpoint probe or already swept.
- The complete suite passed on a fresh loopback-only UTF-8 PostgreSQL 16.16 cluster. All 42 administrative routes mapped one-to-one; anonymous and Member requests were denied across all 42 routes, and all 20 private account routes rejected unauthenticated requests. MFA key recovery, Device Trust, ownership boundaries, profile privacy/media, support ticket lifecycle/ratings, CTF tiers, achievement progression, and rate limits passed.
- Verified zero remaining fixture accounts, sessions, support tickets, forum topics, chat messages, custom roles, and news. Stopped the temporary API and PostgreSQL services. Production was not touched. PostgreSQL 18.6 and wider visual/release acceptance remain separate gates.

# 2026-12-05 progress · Control Center locale and compressed-asset parity

- Localized support ticket categories, statuses, and priorities in the website Control Center while preserving API values.
- Server build and Server release preparation now synchronize the canonical Website Control Center script and Russian locale into API-served assets. Release preparation regenerates gzip/Brotli variants and verifies their decoded SHA-256; Website regression checks enforce all copies remain aligned.
- Verification: API Release build passed with 0 warnings and 0 errors; all 19 Website regression scripts and PowerShell parser checks passed. Website r18 candidate SHA-256: `176DACC46DCBAED02960CAEBD8502645D4E9F6AD235FB5F352782A0936E95875`; its 12 download parts reconstruct Desktop r16 byte-for-byte.
- Published the Control Center HTML, JS, and locale in a new site release after a verified root-only site snapshot. Live HTTPS checks returned 200 for the homepage, Control Center and both versioned assets; API health returned `ready`. The 0.5.0 release manifest and downloadable Desktop parts remain unchanged. Current site target and rollback path are recorded in `docs/SITE_DEPLOYMENT.md`.
- Exhaustive auth/object-permission review, hardware TPM run, production MFA recovery-key backup/restore, low VPS capacity, and full 0.5.0 release acceptance remain open.

# 2026-12-05 · Russian labels in the support queue

- Added Russian display labels for all support ticket statuses and priorities in the dynamic Control Center dropdowns. The option values remain the exact API strings; regression coverage verifies that translation does not alter them.
- All 19 Website regression scripts pass. Built Website r17 candidate `artifacts/AstatRadon-Website-0.5.0-support-status-l10n-r17-candidate.zip` (148,490,410 bytes, SHA-256 `D4165CAD18549B70EAC55BB677CCBA33E8E6FA756893B0FBEA8930F26FB546DB`). Its 12 chunks carry Desktop r16 exactly (149,033,813 bytes, SHA-256 `869F2324D4F5BE5F83D92E45CB8BCDC593793E87577AEF79CFF6CD10C478B86B`). The build preserves `sites/astatradon/dist` and writes only an isolated candidate.
- Production and the live main site were not changed. This session cannot authenticate to the VPS with a client SSH key; further publication remains subject to the existing release gates.

# 2026-12-05 · CTF five-tier lab

- Completed the missing Beginner and Expert tiers in the isolated lab, retaining the existing Easy, Medium, and Hard tasks. Added answer-free client artifacts, server-owned answer checks, exact XP awards, idempotent persistence, per-tier achievements, and an additive migration that enforces the five tier/XP pairs without removing existing completions.
- Full Release build passed with 0 warnings and 0 errors; Desktop Smoke, ServerChecks, all 19 Website regression scripts, JavaScript syntax checks, and PowerShell parsing passed. The full Community API/PostgreSQL integration suite and standalone achievement API suite passed against a disposable clone of the UTF-8 PostgreSQL 18.6 test cluster. The migration preserved an intentionally seeded legacy CTF completion row, installed its validated five-tier constraint, rejected an invalid tier/XP pair, and awarded each tier exactly once. Generated account and Dispatch fixtures were absent after cleanup; test API/PostgreSQL processes were stopped. `dotnet list package --vulnerable --include-transitive` flagged no vulnerable NuGet packages across all 8 solution projects; the repository has no npm dependency manifest. Production and the original test database were not used.
- Opened the packaged r16 Desktop candidate and visually checked its Russian Gateway at the current 1920×1080 display size. The complete sign-in panel fit and the platform connection was confirmed; no credentials were entered. Other resolutions/DPI scales and signed-in pages remain unreviewed.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r16-ctf-five-tiers-win-x64.zip`, 149,033,813 bytes, SHA-256 `869F2324D4F5BE5F83D92E45CB8BCDC593793E87577AEF79CFF6CD10C478B86B`. Website candidate: `artifacts/AstatRadon-Website-0.5.0-r16-ctf-five-tiers-candidate.zip`, SHA-256 `5FE914734C4B6B3854DA006C4062C2FC458BCC525B76A6CED670B7FF9A68E34F`; its 12 package parts carry the Desktop archive with exact size and hash. Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-ctf-five-tiers-r16-preparation.zip`, SHA-256 `6535C1C3CCF6AC497FA82DB85C718C775A214B2C5CB028302F3E2CD44E58982A`.
- No production deployment was made. The public API release catalog is still 0.4.83 while package metadata is 0.5.0; deploy Website and API together after release reconciliation and capacity checks.

# 2026-12-05 · Optional Server staging in startup manifest

- Updated `scripts/Build-StartupManifest.ps1` to omit the Server component when its staging directory is absent, while requiring the Desktop directory and reporting a clear failure if it is missing. Added `tests/Test-StartupManifest.ps1` to cover both conditions.
- The targeted test passed; `scripts/Build-Startup.ps1 -VersionName overhaul-20261205-r14-gateway-retry -Inspect` also completed successfully. No Website source or production services changed.

# 2026-12-05 · Gateway transient sign-in retry

- Changed the Gateway sign-in error path to retain the password only for transient transport errors, timeouts, HTTP 408, and HTTP 5xx. TOTP input is cleared on every failed attempt, while authentication and other non-transient errors clear the password. Added a Desktop Smoke source guard for these conditions.
- Full Release solution build passed with 0 warnings and 0 errors; Desktop Smoke passed. Portable candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r14-gateway-retry-win-x64.zip`, 149,033,095 bytes, SHA-256 `1AE888A29AA2FDD7CC1766989A422A456928BC7CFBB4F25AB94214FEBCE975A1`. Website candidate: `artifacts/AstatRadon-Website-0.5.0-r14-gateway-retry-candidate.zip`, SHA-256 `6C13E19760368546C396835EB71C6A114637D10AF3B6A7502FA44785DC04C0A0`; all 12 chunks independently reconstructed the exact Desktop archive.
- Website source was unchanged. No production service, release catalog, database, or user data was modified. Production activation remains gated by the 0.4.83/0.5.0 catalog mismatch and limited VPS disk headroom.

# 2026-12-05 · Complete email lifecycle integration run

- Expanded `scripts/Test-EmailLogin.ps1` from confirmation/login only to cover invalid and replayed confirmation, logout, the password-recovery email flow, invalid and replayed reset, session revocation after password reset, and successful authentication with the new password. The test uses an ephemeral account name constrained to `qa_<12 hex>`.
- Changed `scripts/Run-LocalEmailIntegration.ps1` to accept a test-services path and remove only the exact generated fixture account. It no longer issues a broad `LIKE 'qa_%@example.test'` deletion against the test database.
- The PowerShell parser, whitespace check, and full email integration run passed against the isolated PostgreSQL cluster on loopback with local Mailpit. All expected responses were observed (registration 202; confirmation 400/204/400; initial and post-reset login 200; reset 400/204/400; revoked session 401; logout and refresh denial 204/401). API and PostgreSQL stopped afterward. Production was not used or changed.
- This closes the missing end-to-end email confirmation and password-reset test flow only. Exhaustive authorization review, Windows visual/DPI review, production MFA-key provisioning/backup/restore, release metadata reconciliation, and final acceptance remain open.

# 2026-12-05 · Desktop navigation taxonomy and paired release candidates

## 2026-12-05 · Web Arsenal availability and help

- Matched the Workspace availability list to its actual handlers. Cookie analysis, IOC extraction, log review, file inspection/hash/signature, and evidence hash tools were previously disabled despite implemented handlers; they are now launchable. Certificate Transparency lookup is marked available because the backend route already proxies crt.sh, bounds and filters results, and caches them for 30 minutes.
- Replaced the generic help text with Russian per-tool guidance covering required input, example, output, limits, network/API use, and data handling for every enabled Arsenal tool. Removed the shadowed duplicate dispatcher and retained local recent-tool history in the active handler. Website and API-served Workspace source copies are byte-identical; cache key advanced to `20261205-arsenal-guidance-r1`.
- All 16 Website regression scripts pass, including the 33-tool action/delegate guard and the new check that every enabled tool has detailed guidance. `node --check` passes for all 23 Website JavaScript files, both Workspace copies match by SHA-256, and `git diff --check` passes. This source update is not yet a production deployment.
- Built paired Website candidate `artifacts/AstatRadon-Website-0.5.0-r12-arsenal-guidance-candidate.zip` (148,476,727 bytes, SHA-256 `3343FCFD3092B605D34ED340237A40F75C050FAA872F4A6C8CFD1970BFA401A8`). Package inspection confirms its Workspace script matches canonical source and its 12 download parts reconstruct Desktop r10 exactly (149,021,882 bytes, SHA-256 `2A2857B9424B5B8D95A2B30EF5E50A5B4F62888944339CC4BC07280921F030A5`). The candidate is local-only; production recovery state and deployment access were not verified in this checkout.

## 2026-12-05 · Administrative authorization probe identity

- Strengthened the Community API integration guard: it now matches every declared administrative endpoint to exactly one test probe by HTTP method and route template, rather than relying only on equal route counts. This catches a missing route probe hidden by a duplicate and rejects extra probes. PowerShell parsing passed; offline extraction and matching found all 42 endpoints mapped one-to-one (16 reads, 26 writes), and a negative check confirmed the guard rejects a duplicated probe.
- The database-backed Community API suite was not rerun because this checkout has no isolated PostgreSQL binaries or test credential. Existing dynamic anonymous/Member denial and role/ownership runs are recorded below and in the security review; exhaustive authorization audit remains open.

## 2026-12-05 · Refreshed Website candidate r11-mobile

- Rebuilt the Website 0.5.0 candidate from the current canonical site source and Desktop r10. The candidate ZIP is `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r11-mobile-candidate.zip` (SHA-256 `9B0B7626AD6F3E9363C8ABF395C4F337F0A1E86DFFDE389E13B2BF8851E95FF6`). Its 12 packaged download parts reconstruct Desktop r10 exactly: 149,021,882 bytes, SHA-256 `2A2857B9424B5B8D95A2B30EF5E50A5B4F62888944339CC4BC07280921F030A5`.
- Verified the packaged homepage, Arsenal, and Intelligence CSS are byte-identical to current source. All 16 Website regression scripts and 23 JavaScript syntax checks pass. This remains a local candidate; release acceptance and catalog reconciliation are still open.
- Rechecked the five specifically approved legacy staging names over fingerprint-pinned SSH. Those paths were already absent; no production files were deleted. The remaining base and `d` directories were left untouched. Active API/site symlinks still point to the current mobile-tools-map release.
- Rebuilt the full Release solution after candidate generation: 0 warnings, 0 errors. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` both pass, including the complete Desktop smoke assertions for verified/cancellable downloads, logout cleanup, navigation, localization, profile/privacy, Device Trust fallback, and non-destructive local-data restore. A fresh database-backed integration run was not repeated because this checkout has no isolated PostgreSQL binaries or test credential; prior isolated runs are recorded in the security review.
- The packaged r10 launcher `--inspect` exits 0; its report marks local dependencies/tools installed and HTTPS `/health` connected. No credentials were entered. Public read-only verification returned HTTP 200 for the homepage, all three current CSS assets, and API health (`ready`); the live CSS SHA-256 values match source exactly. The Windows visual-inspection helper could not initialize because the inherited C: working directory was removed; interactive/authenticated views and broader DPI review remain open.

- Rechecked production MFA readiness without reading key material: the running API process has no `Security__TotpEncryptionKey`; `/etc/astatradon/api.env` remains root-owned mode 600. PostgreSQL reports both `astatradon.account_mfa` and `astatradon.mfa_recovery_codes` absent, so the current production backend has no stored MFA enrollments. API, Nginx, and PostgreSQL are active. No configuration or account data changed.
- Published the dynamic homepage and Workspace localization update to `/srv/astatradon/releases/site-20261205-home-localization-r1/root`. A root-only backup at `/srv/astatradon/backups/site-home-localization-20261205-r1` records the previous live JS files, target and Nginx configuration hash; the prior full release remains at `/srv/astatradon/current.rollback-home-localization-r1`. `nginx -t` passed. Public pages and updated scripts return HTTP 200, their script hashes match source, and API health is `ready`. Preserved the live download manifest because the API catalog remains 0.4.83 while package metadata says 0.5.0. No API binary, Nginx configuration, PostgreSQL, or account data changed.
- Localized homepage news categories, roadmap status/category/priority metadata, and intelligence-provider states; Workspace news categories now use the shared Russian locale and timestamps use `ru-RU`. Corrected the localization regression test to read the canonical `sites/astatradon/src` tree instead of a stale `website/` mirror. Synchronized the API-served Workspace client source with the canonical site copy (SHA-256 `FDEA800C0FA211994BA0FB4E5E648F118328402F8315E9467BE4237D71FDB3F2`). All 15 Website regression tests and JavaScript syntax checks passed. The main website change is published; the Desktop/API release remains gated by the 0.4.83/0.5.0 catalog mismatch.
- Fixed Desktop sign-out so local credentials, the remembered-session vault entry, profile identity, server-derived capabilities, and user-scoped moderation/session state are cleared even when the API cannot confirm remote revocation. The client now always drops its in-process session in `finally`, while the UI reports that server revocation must be checked separately. ServerChecks simulate HTTP 503; Desktop Smoke guards cleanup; both suites passed. Full Release build passed with 0 warnings/errors.
- Refreshed Desktop candidate r10: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r10-win-x64.zip`, 149,021,882 bytes, SHA-256 `2A2857B9424B5B8D95A2B30EF5E50A5B4F62888944339CC4BC07280921F030A5`. Paired Website candidate `artifacts/AstatRadon-Website-0.5.0-r10-logout-candidate.zip`, SHA-256 `9A6946B6A5EC1104C08A8BCD3801A461E4FA1354A8E556295E6209C0CBCCAC35`; its 12 package parts reproduce the Desktop size and hash, and the packaged launcher `--inspect` exits 0. Production catalog mismatch remains, so candidates were not published.


- Localized the Desktop Roadmap's API-provided status and priority labels through a dedicated Core display mapper; backend keys and unknown future values pass through unchanged. Desktop Smoke passed with the mapping assertions, and the full Release solution build completed with 0 warnings and 0 errors.
- Built Desktop candidate r9: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r9-win-x64.zip`, 149,021,712 bytes, SHA-256 `F260BF48960300F92D2872AF7264D6D31D81FE5784B699B127804101736E46BF`. Built the paired Website candidate `artifacts/AstatRadon-Website-0.5.0-r9-roadmap-candidate.zip`, SHA-256 `F41790C82A45D0C2C1F9882429EE04F6605525271E8D672E76D734CE1C12B103`; its 12 download parts independently reproduce the Desktop archive's declared size and SHA-256. The live API still has no 0.5.0 release record, so this candidate was not published.


- Rechecked the live public site after the latest source update: `/`, `/control/`, `/workspace/`, `/api/health`, `/releases`, and `/download/release.json` return HTTP 200; API health is `ready`. The live package manifest names `AstatRadon-0.5.0-overhaul-20261204-r10e-win-x64.zip` (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`), while `/releases` still advertises 0.4.83. The catalog guard must keep 0.5.0 downloads disabled until the API release record is reconciled and accepted; no production mutation was made.

- Expanded the API authorization-matrix completeness guard to discover administrative routes recursively across every server C# source file, instead of checking only `Program.cs` and `CommunityEndpoints.cs`. PowerShell parser validation passed and the current source inventory still matches all 42 read/write route probes. All 15 Website regression scripts and ServerChecks passed. The full isolated Community API run could not start because this checkout lacks `.tools/services/local-pg.xml`; no production API or database was used.
- Committed and pushed as `1553281` (`Discover admin routes across server source`). This is a test/documentation-only update, so no website publication was needed.


- Reorganized the grouped Desktop navigation: Identity is under Account; Releases and GitHub are under System; Community and Development contain their matching sections. Administrative entries remain role-gated. Added a Desktop Smoke assertion for these assignments; the complete Desktop Smoke suite passed.
- Published candidate artifacts locally: Desktop r8 is 149,021,466 bytes, SHA-256 `5B945901983C24FE008DF2AFC964EAAD5578BEEA69D745FA8C1A2577D802CCE8`; Website r8-nav1 is 148,471,257 bytes, SHA-256 `0D1E5AF8407EE94A73B346E36DD7AB40964DCA474F99AD7B99FAF41F244D7375`. Its twelve download chunks reproduce the Desktop package exactly. All 23 JavaScript syntax checks and all 14 Website regression scripts passed.
- These are candidates, not production releases. Production catalog reconciliation and explicit 0.5.0 release acceptance remain open.

# 2026-12-05 · TPM runtime availability

- Read-only Windows `Get-Tpm` reports `TpmPresent=False`, so hardware-backed Device Trust cannot be runtime-verified on this host. The Desktop Smoke suite verifies the DPAPI software fallback. No TPM settings were changed.
- Production TOTP key provisioning and verified backup/restore remain open release gates; no key material was inspected or changed during this check.

# 2026-12-05 · Sign-in 502 recheck

- The supplied screenshot showed an HTTP 502 during sign-in. A read-only follow-up currently returns HTTP 200 from the home page, `/api/health` (`status: ready`), and `/releases`. An empty `{}` login-route probe without credentials returned HTTP 401; authenticated sign-in was not attempted, and no production configuration was changed.
- The API release catalog is still `0.4.83 Beta`; the website package metadata targets 0.5.0, so website download controls remain correctly disabled pending reconciliation.
- The five exact staging-directory names the owner previously authorized for removal are absent from the VPS filesystem. API, Nginx, and PostgreSQL are active; no deletion was performed.

# 2026-12-05 · Candidate r12 and full isolated verification

- Full `dotnet build AstatRadon.sln -c Release --no-restore -t:Rebuild` passed with 0 warnings and errors. Desktop Smoke, ServerChecks, all 14 Website regression scripts, syntax checks for 23 packaged JavaScript files, and the NuGet vulnerability scan passed.
- `scripts/Test-CommunityApi.ps1` passed against a newly initialized UTF-8 PostgreSQL cluster bound only to `127.0.0.1:55440`, with the API on `127.0.0.1:17060` and a local Mailpit SMTP sink. It covered all enumerated admin/private route matrices, role and permission boundaries, MFA, Device Trust, token replay/revocation, community/support ownership, progression, profile privacy/image decoding, rate limits, and public intelligence routes. Post-run counts for generated accounts, Dispatch fixtures, and custom roles were zero. API, PostgreSQL and Mailpit processes were stopped. A 45,735,766-byte isolated test directory remains because local recursive deletion was rejected by the shell safety gate.
- Refreshed Website candidate r12: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r12-candidate.zip`, 148,471,123 bytes, SHA-256 `35E5C4E5BDD3C494CDBC8F933851832920A14A75E73EB3C426BA1692AF91FC29`. Its 12 package parts reproduce Desktop candidate r7 (149,021,447 bytes, SHA-256 `C558C79B0E20E7D8D40ED2C8ADC280EF33721834AC5500736BCC3F8136F5BE2C`); the home download button starts disabled until metadata verification.
- Main-site hotfix r11 is live with the release catalog gate. Public home, Releases, assets, manifest, release API and API health return HTTP 200; API, PostgreSQL and Nginx are active. The API still advertises 0.4.83 while the package manifest says 0.5.0, so public download controls correctly remain disabled. No production API, release metadata, database or Nginx configuration was changed in this publication.
- Acceptance remains open: broader UI and localization review, TPM-backed runtime checks, production TOTP key provisioning and verified recovery, exhaustive authorization review, and reconciliation/approval of the 0.5.0 release catalog.
# 2026-12-05 · Verified cancellable Desktop release downloads · candidate r7

- Desktop Releases now streams the Website package parts to a temporary file, displays progress, supports cancellation, avoids overwriting existing files, and publishes the ZIP only after size and SHA-256 verification. It rejects unsafe part paths and HTTP redirects; failed, canceled, or mismatched downloads leave no partial archive. Users can open the download folder. Installation remains manual because a trusted publisher signature is not available; the UI states this explicitly.
- Desktop Smoke added checks for streamed progress, collision-safe saving, path traversal and skipped-part rejection, failed-hash cleanup, cancellation, redirect rejection, and the unsigned/manual-install disclosure. Release solution build completed with 0 warnings and 0 errors; Desktop Smoke, all 13 Website regression scripts, and all 18 ServerChecks passed.
- Desktop candidate `artifacts/AstatRadon-0.5.0-overhaul-20261205-r7-win-x64.zip` · 149,021,447 bytes · SHA-256 `C558C79B0E20E7D8D40ED2C8ADC280EF33721834AC5500736BCC3F8136F5BE2C`. Paired Website candidate `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r7-candidate.zip` · SHA-256 `C9D3E3F53BAEF9D152FE5FD8528B572E6364B2963F167C1BCCAF58F4E7D31389`; all 12 parts reconstruct the Desktop ZIP exactly, all 23 JavaScript files parse, and packaged launcher `--inspect` exits 0 without changing local session data.
- Read-only production check found the API release catalog reports `0.4.83 Beta`, while the Website download manifest reports `0.5.0 Beta` (r10e). The Desktop now surfaces this disagreement before manual installation. Production files and services were not changed; deployment still requires the PuTTY/Pageant client key, and the release catalog needs reconciliation.

# 2026-12-05 · Screen-reader announcements and paired candidate r4

- Desktop action-error toast now has a polite UI Automation live region and an accessible name, so transient failures are announced to screen-reader users. The Desktop Smoke assertion checks this accessibility wiring.
- Release candidate build succeeded; Desktop Smoke, all 13 Website regression scripts, and ServerChecks passed. The candidate contains 149,012,129 bytes and has SHA-256 `8814754716E014DAB811F72055ADC6B8D100663C48C016C1061C9AB937F58848`.
- Paired Website candidate `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r4-candidate.zip` has SHA-256 `05A7E7EA12BAC912D96617097029BDB8EEAB92840FC8F9A10CD20E0B2C283CBD`. Its 12 declared download parts reconstruct the Desktop archive with exact size and SHA-256; all 23 JavaScript files pass `node --check`. Packaged launcher `--inspect` exited 0 and left local session data unchanged.
- Read-only public checks returned HTTP 200 for `/`, `/workspace/`, and `/api/health`; an empty `{}` login request returned HTTP 401 as expected. The earlier screenshot's 502 was not reproducible during this check. Production was not changed; SSH publication still requires a client key loaded into PuTTY/Pageant.

# 2026-12-05 · Desktop action feedback and candidate r3

- Added a non-modal Desktop toast for asynchronous button failures, alongside the persistent status-line message. The toast auto-dismisses after six seconds; a smoke assertion guards its shared handler.
- Release solution build succeeded with 0 warnings and 0 errors; Desktop Smoke passed.
- Refreshed portable Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r3-win-x64.zip` · 149,012,117 bytes · SHA-256 `ACB9DB9FAD383EC2BFE2BE9E8BE9FC5EA3970A4905B7043CE7CFD94CC58A27B1`. Paired Website candidate: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r3-candidate.zip` · SHA-256 `4D2F52C4A56E4B6D8AC863BA4282A1FF8401D612371A7F5FF460A79FA089A248`; 12 chunks reconstruct the Desktop archive with exact size/hash, 23 packaged JavaScript files parse, and launcher `--inspect` exits 0 without creating a session file.
- Candidate only. Production is unchanged; SSH still needs a client key loaded into PuTTY/Pageant.

# 2026-12-05 · Desktop design tokens and portable candidate r2

- Centralized the frequently repeated Desktop surface, text, accent, semantic-status, and border colors as named tokens without changing their current values. Added a smoke regression guard for token use.
- Full Release solution build succeeded with 0 warnings and 0 errors; Desktop Smoke passed, including the new design-token check.
- Refreshed portable Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r2-win-x64.zip` · 149,012,073 bytes · SHA-256 `3D5E5BAA1013646DC58338C4D0C83F5768402AEA1584D98168F78A816FB6DC1C`. Paired Website candidate: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r2-candidate.zip` · SHA-256 `B9B35BA71B48B00F996B8A37DDF2DB2E916941626EE0C24A69DE0C0A9FD68F67`; all 12 chunks reconstruct the Desktop archive with exact size/hash, and 23 packaged JavaScript files pass syntax checks. Packaged launcher `--inspect` exited 0 without creating a session file.
- Candidate only. Production remains unchanged; PuTTY reached the fingerprint-pinned host but cannot authenticate because no client key is currently loaded/configured.

# 2026-12-04 · Cross-surface verification and availability follow-up

- Fixed the shared Desktop async-action runner so unexpected button-handler failures are explained in the common status line instead of silently swallowed. Added a smoke regression assertion; Release solution build succeeded with 0 warnings and 0 errors, and Desktop Smoke passed.
- Ran all 13 Website regression scripts, ServerChecks, and the full Desktop Smoke suite on the current checkout; all passed. ServerChecks confirmed HTTP 500/502/503/504 are surfaced as service availability failures and health/reaction mutations fail closed without a database.
- Read-only public checks returned HTTP 200 for `/`, `/workspace/`, and `/api/health`; a credential-free `{}` POST to `/auth/login` returned HTTP 401. No production service, files, configuration, account, or database were changed.
- Source and verification record pushed to `codex/astatradon-investigations-layout-20261204` as commit `88e6051`. Full 0.5.0 acceptance gates remain open.
- Refreshed portable Desktop candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r1-win-x64.zip` · 149,011,488 bytes · SHA-256 `D7B04CD6797316BF52BD6AC41D7BB99C77AB7A952ED95C37DF781E9BD44444BE`. Matching website candidate: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r1-candidate.zip` · SHA-256 `4A8334078419051F14E224716A60DFF21F64C3D42AEEF9B7766F0A7356B24D36`; its 12 download chunks reconstruct the Desktop archive with exact size and SHA-256, and 23 packaged JavaScript files pass `node --check`. Packaged launcher `--inspect` exited 0 without creating a session file. Candidate only; the pinned read-only SSH attempt reached the host but failed public-key authentication because PuTTY has no client key loaded/configured, so production capacity could not be checked and the site was not switched.

# 2026-12-04 · Синхронизация веб-версии Control Center

- Сохранена отдельная разметка веб-сайта и синхронизирована только логика формы награждения. UUID проверяется до отправки, кнопка заблокирована на время запроса. Website regression теперь проверяет API- и Website-источники раздельно.
- Все 12 Website regression checks прошли; оба Control Center JS прошли синтаксическую проверку. Финальная сборка Website r18 содержит 12 частей, совпадающих с Desktop r10e.
- Server prep r19: `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r19-preparation.zip` · 208,228,599 bytes · SHA-256 `50DE08657F41ECEF2F0071A27299388CB905673D18AF18AA50B6C81013519F73`; all 466 API/site manifest hashes matched, zero mismatches.

# 2026-12-04 · Исправлена форма выдачи специальных достижений

- Форма Control Center теперь запрашивает UUID аккаунта (который ожидает ограниченный API-маршрут), использует согласованное имя поля, проверяет формат и отключает кнопку на время запроса. Ранее интерфейс показывал ASTAT ID, а обработчик читал отсутствующее поле `target`, из-за чего действие завершалось ошибкой до отправки.
- Добавлены проверки Website на соответствие формы и обработчика. Проверка каталога достижений остаётся отдельной от этой проверки; production не изменён.
- Release solution build прошёл без предупреждений и ошибок; Desktop Smoke, ServerChecks и все 12 Website регрессионных проверок прошли.
- Desktop r10e: `AstatRadon-0.5.0-overhaul-20261204-r10e-win-x64.zip` · 149,011,451 bytes · SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Website r17: `AstatRadon-Website-0.5.0-overhaul-20261204-r17-candidate.zip` · 148,457,310 bytes · SHA-256 `59FCAD987B34ADD27A6FA07C65D20383D86C1DFE705D1C623858E3046417341B`; 12 chunks match the Desktop archive byte-for-byte.
- Server prep r18: `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r18-preparation.zip` · 208,227,270 bytes · SHA-256 `72E4A1F2DA8625DD8234ED1BD70D52227EB1C9C078C9A5B1312ECAD3D55B8C8C`; 466 manifest file hashes verified with zero mismatches.

## 2026-12-04 · Responsive Desktop Arsenal categories

- Replaced the horizontally scrolling row of 15 category buttons with a responsive wrapping panel that selects columns from the available width and wraps long Russian labels. This removes a horizontal-scroll requirement from the Desktop catalog.
- Release solution build passed with 0 warnings and 0 errors; Desktop Smoke and all 12 Website regression checks passed.
- Prepared matching local candidates: Desktop r10e (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`), Website r16 (148,458,428 bytes; SHA-256 `A5EBF3ED1079BDFADC7494381B6F435BA921F24191A024DD863468676477F1BE`), and Server preparation r17 (208,167,165 bytes; SHA-256 `A93E605C94A304D735186CE2092862A80C7F574CDF06BC4834B9F2A6B4317A66`). All 459 API/site manifest checksums matched; the website's 12 chunks reconstruct the Desktop archive exactly; no secret-like entries or PDB files were included.
- Visual verification of the rebuilt category panel is pending. The public homepage remains available, but `/api/health` returns HTTP 502 and server capacity is insufficient for the approximately 148 MiB website package; production was not changed.

## 2026-12-04 · Workspace Arsenal recovery

- Fixed the web Arsenal's early `renderTools()` call, which ran before catalog initialization, and made wrapper behavior explicit. Added accessible per-tool help with purpose, status and privacy guidance. Generic actions now select an allow-listed matching utility in `/tools/`; catalog items without a web action are shown as unavailable instead of launchable. The API-served Workspace copy is synchronized with the website source.
- Added `tests/Website/test-arsenal-help.cjs`. All 11 Website checks passed, as did syntax checks for the updated scripts and `git diff --check`.
- Built Website candidate r12 (148,456,305 bytes; SHA-256 `633DC49372D185FF6597A07C5AD2B56E2A58BB99113CA0AB82F045AB9447805C`) with 12 verified desktop download chunks. Built Server preparation r11 (208,159,855 bytes; SHA-256 `6E3407A7766479E402BBBCFA771852D3726627B6003C3C4F1898867F486EBB9A`) from a fresh Linux x64 API publish, the r12 site and r8 Desktop candidate. Neither candidate was deployed; production API health is 502 and root disk is full.
## 2026-12-04 · Desktop Academy localization and release candidate

- Desktop now translates every catalog course title and level plus all CTF challenge titles and difficulty labels at render time. Original catalog values, IDs, answers, and server payloads remain unchanged. The website already had the same course/challenge display translations.
- Release solution build passed with 0 warnings and 0 errors; Desktop Smoke passed, including a catalog-wide localization check. The packaged r8 app was opened in guest mode and visually checked: Academy course titles/levels and CTF titles/difficulties render in Russian.
- Desktop candidate r8: `artifacts/AstatRadon-0.5.0-overhaul-20261204-r8-win-x64.zip`, 149,009,593 bytes, SHA-256 `E3E4FC857ED6520C6CCAED34F58D140E9BE7274653DF7EEAF25FBFEB0528BF05`. Website candidate r10: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261204-r10-candidate.zip`, 148,455,428 bytes, SHA-256 `5536A86E4C53C90250F0FAEB75568D1A1387ABB6DBCB83DFE0B2B2FFF0CD8587`. All 12 website download parts reconstruct the exact Desktop archive size and hash.
- Candidates only; production was not changed. Publication remains gated on a live API health check, available server disk space, and the remaining acceptance criteria.

## 2026-12-04 · Fresh local verification

- Release solution build passed with 0 warnings and 0 errors; Desktop Smoke, ServerChecks, and all 10 Website checks passed on the current source.
- The full PostgreSQL/API integration script could not start because this checkout has no `.tools/services/local-pg.xml` or isolated PostgreSQL service. No test accounts or fixtures were created; the live production database was not contacted.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` found no vulnerable NuGet packages in any of the eight solution projects. The static website has no npm manifest or lockfile; this does not replace the full security audit.
- Production remained unchanged. This verification-only checkpoint does not close the cross-platform audit, TPM hardware, production MFA-key recovery, localization/visual review, or release acceptance gates below.

## 2026-12-04 · Cross-client outage messaging

- Workspace, Control Center, Forum and Support now display actionable Russian messages for HTTP 400, 408 and server failures 500/502/503/504. The API-served Workspace and Control Center variants use the matching status messages while retaining their existing independent page behavior.
- Added `tests/Website/test-api-error-messages.cjs`. All six website/API-served clients passed the error-message check; `node --check` passed for all modified browser scripts. Production was not changed.

## 2026-12-04 · Desktop API outage messaging

- A live Desktop check against the currently unhealthy production API showed HTTP 502 was presented as “Проверьте введённые данные”, which incorrectly blamed the user. `AccountClient` now gives distinct, actionable messages for HTTP 500/502/503/504 and 408 while keeping HTTP 400 as input validation.
- ServerChecks now exercises HTTP 500/502/503/504 through a fake HTTP handler and asserts these failures are never described as user input errors. `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings/errors; ServerChecks passed. No production service or site files were changed.

## 2026-12-03 · Workspace Arsenal availability localization

- Localized Workspace tool availability buttons for API-required and upcoming tools while leaving English machine keys intact for filtering and launch gating. The local website source and API-served Workspace copy are byte-identical. Both pass `node --check`; `sites/astatradon/tools/test-localization.cjs` passes with the new regression assertions.
- GitHub PR #54 was merged into `main` as `c5171e471d166545c53848c3846fa282d11a8b46`. A post-merge fetch confirmed the Russian labels are present on `main`. No production website/API deployment was made; this change remains part of the unaccepted 0.5.0 candidate.

## 2026-12-01 · Workspace certificate intelligence compatibility · 0.5.0 overhaul

- Live production certificate API currently rejects POST with HTTP 405 while its same-origin GET route responds (invalid-domain probe: HTTP 400). The Workspace now retries only certificate lookup through same-origin GET after POST 405; other operations and errors are unchanged.
- GitHub PR #23 was merged to main as `d1ee6c47879e7d350327ada328f5387d4321414a`. It restores the corrupted main-branch `website/tools/tools.js`, restores the missing Workspace certificate catalog handler, and applies the bounded compatibility fallback. `Test-IntelRouting.cjs`, JavaScript syntax checks, and `git diff --check` passed.
- Site candidate `AstatRadon-Website-0.5.0-cert405-r1-candidate.zip`: 148,449,765 bytes; SHA-256 `9A19F3EEB4322EEEC50271FE3061601A60D1CCCEEE8AC6326B5EAF53BC514653`. Its 12 release chunks match the Desktop archive in size and hash.
- Release verification also passed: `dotnet build AstatRadon.sln -c Release --no-restore` (0 warnings/errors), Desktop smoke suite, and ServerChecks (TOTP protection/role policy/authentication failure paths). Candidate only; production was not changed. Deployment remains gated on locating the SSH private-key file, checking candidate-wide live API compatibility, and taking a fresh recovery snapshot.
# 2026-12-05 · Website release catalog safety gate · candidate r10

- The homepage download button now remains disabled unless fresh API and package manifests match on version, channel, size, and SHA-256. The Releases page likewise enables download and local file verification only for a version confirmed by both sources; mismatches or unavailable checks disable the actions and announce their state accessibly.
- Added `tests/Website/test-release-catalog-consistency.cjs`; all 14 Website regression scripts pass. All 23 packaged JavaScript files parse, and all 12 chunks in this Website candidate reconstruct Desktop candidate r7 exactly: 149,021,447 bytes, SHA-256 `C558C79B0E20E7D8D40ED2C8ADC280EF33721834AC5500736BCC3F8136F5BE2C`.
- Website candidate `artifacts/AstatRadon-Website-0.5.0-overhaul-20261205-r10-candidate.zip`: 148,471,072 bytes, SHA-256 `BCB2EA33A6D3F8DA791B9A61155AB1ADDE3CE771C1EFAFF127787D9AB71C27D4`. Production was not changed; SSH publication still requires a client key, and the live release catalogs remain mismatched.

# AstatRadon 0.5.0 Platform Overhaul

## 2026-12-04 · Web Forum profile preview

- Forum author links now open a compact native dialog with permitted banner/avatar, display name, username, role, ASTAT ID, rank/XP, short bio, and up to three selected earned achievements. It fetches the existing visibility-filtered profile endpoint and inserts server fields as text; the full profile remains available as a link and modified clicks retain native navigation.
- Added `tests/Website/test-forum-profile-preview.cjs`; focused preview, API outage and localization tests pass. Website r19: 148,459,724 bytes, SHA-256 `178277F8C80BD17F181F9C3F879F508FE49A6258B3418C0CA839202319EDD2B1`.
- Updated API server preparation is pending because this checkout lacks the expected Linux x64 API publish directory. Production remains unchanged.

Work branch: `codex/astatradon-0.5.0-overhaul`  

## 2026-12-04 · Public release-note cleanup

- Removed internal reconstruction/decompilation details from legacy public changelog entries while preserving the functional milestones and build/test results.
- Added `tests/Website/test-public-development-disclosure.cjs` to guard the changelog, README, public homepage, and Desktop About text against development-tool and recovery-history disclosures. All ten Website checks pass.
- No application package or production site content changed in this documentation-only step.

## 2026-12-04 · Website outage messaging and candidate refresh

- Added consistent Russian explanations for input errors, request timeouts, and API/server availability failures across canonical Workspace, Control Center, Forum, and Support clients; API-served Workspace and Control Center copies are covered too.
- Localized the threat-map provider requirement/loading labels and clarified URLhaus/ThreatFox server-key requirements in Russian.
- All nine `tests/Website/test-*.cjs` checks and the Desktop Smoke suite passed. Latest website candidate r9 SHA-256: `97B214BE1595113C4F2B1D69A75FEF27ACF3410F94FEF48820295847D6690D7C`; candidate records are in `docs/PRODUCTION_RELEASE_0.5.0.md`.
- No production deployment was made. Website and API publication remains blocked by the unhealthy API and full VPS root filesystem.

## 2026-12-04 · Production availability follow-up

- Current public checks return HTTP 200 for `/` and `/download/release.json`, while `/api/health` returns HTTP 502. The API-dependent portions of the site are unavailable.
- Read-only VPS inspection found `astatradon-api` inactive and 25 MiB free on the root filesystem. The r4 site candidate is approximately 148 MiB; publishing it now would fail for lack of space and could worsen service recovery. Production has not been changed.
- Resume production publication only after safe disk remediation, API recovery, a fresh recovery snapshot, and compatibility checks. Detailed status is recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`.

## 2026-12-04 · Desktop Investigations layout

- Wrapped the six Investigations actions into two rows after a 1426×913 Windows review showed “Добавить доказательство” clipped beyond the content edge. All actions were visible on a second screen check.
- Added a Desktop Smoke regression guard for the two action rows. Release solution build passed with 0 warnings/errors and the Smoke suite passed.
- Refreshed local Desktop and Website candidates: `artifacts/AstatRadon-0.5.0-overhaul-20261204-r4-win-x64.zip` (SHA-256 `60F7E891340B481120FC629205D59216E7A5D173FC4F54AE1789E5C0992EB0B1`) and `artifacts/AstatRadon-Website-0.5.0-overhaul-20261204-r4-candidate.zip` (SHA-256 `08B17EA3AA3501AD842873176C8D2A2A85CE5656C1BA3BA19C444202FE6DA8CB`, 12 chunks).
- This remains a local candidate. `Get-Tpm` reports no TPM on this test PC; broad DPI review and hardware-backed Device Trust testing remain open.

## 2026-12-03 · Critical admin action reauthentication

- Added fresh actor-password verification to administrative password-reset and account-anonymization endpoints. Session and `ManageAccounts` permission remain checked server-side; invalid password proof returns 401 before target lookup or mutation. Both actions continue to require an audit reason.
- Updated Control Center to request the acting administrator's password at the point of action and submit it in the request; cancellation or an empty entry sends no request. Updated the mirrored server-hosted asset and API docs.
- Release solution build passed with 0 warnings/errors. ServerChecks passed; JS syntax checks, focused reauthentication regression guard, mirrored-script SHA-256 comparison, and `git diff --check` passed. The full database-backed Community API suite then passed on isolated loopback PostgreSQL port 55433/API port 17045; it verified wrong-password 401 and correct-proof-before-target-lookup 404 for both routes. Test fixtures were confirmed absent after cleanup, and test PostgreSQL/Mailpit/API processes were stopped. No API production deployment was made for this source change.
- Built and verified a Windows x64 portable candidate on A: (778 archive entries, 543 desktop files hashed in the manifest, 0 mismatches, 0 PDB files), size 149,007,845 bytes, SHA-256 `F2A8759404DDBD1E83BB548DCCDA4E7CB2CC3C8431AAF008E138EAD3B235B62D`. The archive is a local candidate, not an accepted/public release. Visual inspection was interrupted by Escape and remains open.
- Built a matching Website release candidate on A: (12 Desktop download chunks), size 148,453,474 bytes, SHA-256 `11CA26CD124AD47AED8FD7CC73FFCDAB9AA35A05322DE9E8E3C2E53DE66A6663`. The downloaded-part reconstruction matches the portable candidate size/hash, and the Control Center JS in the candidate contains the reauthentication prompts. Production site/API have not been switched.
Baseline: parent repository `b84893e`; nested website repository preserved as found.

## Latest incremental update · 2026-12-03

- Localized Workspace Arsenal availability labels (API required / coming soon) while preserving the English machine keys. Website source and API-served copies match; JavaScript syntax and website localization regression checks passed.
- GitHub PR #54 merged into `main` as `c5171e471d166545c53848c3846fa282d11a8b46`.
- Published the static website as `/srv/astatradon/releases/site-20261203-workspace-locale-r1/root`, changing only `workspace/workspace.js` (SHA-256 `7a6368c600fec6cd4c9cae12fcc4f1ff635c75017f94aee12342c76129774d26`). A verified prior-site snapshot is at `/srv/astatradon/backups/site-workspace-locale-20261203`.
- Post-activation checks returned HTTP 200 for `/workspace/` and its script; the served script hash matched the staged release, localized labels were present, JavaScript parsed successfully, and `/api/health` returned `ready`. Visual inspection reached the Community sign-in page; no credentials were entered. No API binary, Nginx, environment, PostgreSQL, or account data changed.

- Cached the normalized CISA KEV feed once for 15 minutes and filters each query locally; added deterministic ServerChecks coverage. GitHub PR #26 merged as `59878cf6f01a237890a270a1d4720578867a1489`. Production API deployment remains gated.
- Matched the Control Center's dynamic native controls to the shared dark palette and added keyboard focus rings. GitHub PR #27 merged as `db1c4e111b883e6a6d5451131e1505f9654e85ad`.
- Synced the server-packaged Control Center stylesheet to the same controls for the next API candidate. GitHub PR #28 merged as `2504357d2aecde367c710598c3ad579045cae59b`; the production API was not deployed.
- Published only `/control/control.css` at `/srv/astatradon/releases/site-20261202-control-css-r1/root`. SHA-256 `D33578DDB048F49944AD63DEC44F36829D7508481A46768C2EE5531CFD70CD99`. Snapshot: `/srv/astatradon/backups/site-control-css-20261202-r1`; rollback target: `/srv/astatradon/releases/site-20261202-demo-hotfix-r1/root`.
- HTTPS returned 200 for `/`, `/workspace/`, `/control/`, `/control/control.css`, `/health`, and `/api/health`. Homepage and Control Center HTML hashes stayed identical to the preceding release. A first activation attempt returned 404 because the new release parent directory was private; it was immediately rolled back, its directory mode corrected, and the final activation rechecked successfully. No API binary, Nginx, environment, or database changes were made.

## Latest site hotfix · 2026-12-02

- Fixed the homepage demo script's global `location` binding, which produced `SyntaxError: Identifier 'location' has already been declared` in browsers and prevented the interactive preview from initializing.
- Verified the built candidate in a browser with the demo panel rendered and no console errors. Merged the source correction through GitHub PR #24 (`d4ef37694f4e4e88f2eedb9d1de7987734248f9c`).
- Published an immutable static release at `/srv/astatradon/releases/site-20261202-demo-hotfix-r1/root`; the preceding release remains intact. Only `/demo.js` changed. SHA-256 `CB3749EF7744F768832CB91BC2515F6958EF26D949041C4B06D8A382963E4F9B`. The public homepage, script, health endpoint, Workspace, and Control Center returned HTTP 200 after activation.
- Root-only recovery snapshot `/root/astatradon/backups/site-demo-hotfix-20261201T224815Z` contains current site/API targets, Nginx and systemd configuration, and a PostgreSQL custom-format dump; checksums verified. No API, environment, Nginx, or database changes were made.

## ASTAT progression update · 2026-12-01

- Server-authoritative progression now uses a growing XP cost per level and the 12 specified ranks. Existing XP balances are unchanged; all API progression surfaces use the same calculation, including public profiles and leaderboards. Rank labels are localized in Desktop and the website resource and do not grant permissions.
- Validation passed: full Release solution build (0 warnings/errors), ServerChecks boundaries for XP and all 12 ranks, Desktop Smoke, website localization checks, and the full isolated Community API suite against loopback PostgreSQL, including public progression and XP history.
- No production deployment. Website/API candidate publication remains gated on complete compatibility review and the verified production recovery procedure.

This is a tracked implementation checkpoint, not a release declaration. The supplied specification spans the native app, website, shared API/database, security, and packaging. Do not label a candidate 0.5.0 or publish it while required features or release gates remain open.

## Latest release checkpoint · 2026-12-01

- Localized owner-only Desktop platform-contact prompts and the forum-report closure audit reason; added a regression guard. Release rebuild has 0 warnings/errors and Desktop smoke passes. New portable ZIP: `artifacts/AstatRadon-0.5.0-win-x64-localization-r1.zip` SHA-256 `421B6D6092C665A8A38FACCEF9DC39447DFCBB81DA735DAAA8216ED3EDE3EBC7` (149,006,415 bytes). Website candidate: `artifacts/AstatRadon-Website-0.5.0-localization-r1-candidate.zip`, SHA-256 `AA9A88EF027B5ADB366B660951CF4BCC6869C00FD99E8E232D4F7F7A3A773ECC`, 69 files; 12 chunks match the Desktop archive size and hash.
- Active site is `/srv/astatradon/releases/site-20261201-localization-r1/root`; backup metadata is root-only at `/srv/astatradon/backups/site-deploy-20261201-localization-r1`, with r13 retained as the rollback target. Final HTTPS checks returned 200 for homepage, Workspace, Control Center, reset, API health, and all 12 chunks. Nginx now adds HSTS, CSP, and five other security headers to static pages and 28 proxied API routes; config test passed and reload was verified on representative routes. A follow-up CSP compatibility check recomputed the exact `/confirm` inline-script hash from production HTML; the strict policy allows that one script while keeping arbitrary inline JavaScript blocked; headless Chrome rendered the page with no CSP violation. API binary, environment, and PostgreSQL were not changed. The new release script refuses existing output archive paths and confines output to `artifacts/`.
- Re-ran the complete isolated Community API integration suite after the r13 refresh; it exited 0. A post-run query verified zero generated test accounts and zero Dispatch fixture announcements remained in the loopback development database. The live production API/database were not used.
- GitHub PR #20 was merged as `1485da13b935bd734db0dce99e0bf93a3284c0a0`; this records the matching release checkpoint. Production MFA key provisioning and backup, unavailable TPM hardware validation, remaining audit coverage, and 0.5.0 release acceptance remain open.
- Reconciled the Website candidate checksum in the production release guide and rebuilt the Server preparation archive from a fresh Linux x64 API publish plus the current 65-file Website candidate. Archive: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-r2-preparation.zip`, SHA-256 `F70002C29229A71382BC336BD8300640B49DA0534F17C0A2F7433E46489232DE`. Every 58 API and 65 Website manifest hash matched, the Desktop/Website archive hashes matched, Linux SkiaSharp is present, and no PDB/secret-looking entries were found. Preparation only; production API/database were not changed.
- The isolated API suite now verifies that one Member cannot edit or delete another Member's Nexus message and that forum subscription changes remain account-scoped. The full suite passed against loopback PostgreSQL and API port `17043`; the generated fixtures were cleaned. Its harness sets separate test limits so the broad suite runs without suppressing its dedicated authentication-throttle check. GitHub PR #9 was merged as `19b45a08024c62fc88a834ff6f4ef54be2c64da5`. This adds regression coverage; exhaustive authorization review remains open.
- Extended the same suite with support-notification and login-history read-state ownership checks. Both deny a second account with HTTP 404, preserve the owner's unread event, and allow the owner to mark it read with HTTP 204. The full loopback API integration suite passed after these additions; exhaustive authorization review remains open.
- Added per-account Dispatch read-state coverage: one account marks a seeded announcement read while the second account continues to see it as unread. The full API suite passed, and the fixture news and accounts were confirmed absent after cleanup.
- Added cross-account Device Trust coverage: a Member with a valid password cannot revoke another account's enrolled device, receives 404, and the owner's inventory remains active. The full API suite passed after adding this case.
- The Gateway sign-in and recovery tabs were inspected in the packaged app without entering credentials. Sign-in and registration now have password visibility controls; registration also shows a local strength hint using the existing server minimum (8 characters), without changing validation or sending the password anywhere except the existing registration request.
- Startup Release compilation succeeded with zero warnings and zero errors. Portable Desktop ZIP: SHA-256 `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303`, 98,612,339 bytes, 550 entries, no PDB files. Refreshed Website candidate: SHA-256 `644194819A3B199DF44A08346309FCA03D1355AAF84BA9CCF885B1C68F2B862F`, eight Desktop download parts.
- The static website is active at `/srv/astatradon/releases/site-20261201-gateway-pass-ui-r1/root`. Public homepage, Workspace, Control Center and all eight download parts returned HTTPS 200; API health returned `ready`. API, Nginx configuration, environment and PostgreSQL were not changed. GitHub PR #5 merged as `5eb4fd95ede8e8f6257ed357433804d41f5c3bbc`.

## Audit snapshot

- Desktop is a .NET 10 / WinUI 3 client with shared Core, Application, Infrastructure, SQLite, API client, DPAPI session vault, and server-backed account/community modules.
- The shared ASP.NET Core API uses PostgreSQL; the website has its own nested Git repository and includes the public site, workspace, and control center.
- The tree already contains substantial features, including Nexus, Forum, Dispatch, Identity, Academy/CTF, Support, moderation, releases, status, and audit logs. Their existence does not establish that every path is complete or production-ready.
- At the baseline, Desktop restored a saved refresh token automatically and both auth view models defaulted session persistence on. Startup restoration is disabled by default. Opt-in trusted startup uses the signed device API and DPAPI vault; Windows Platform Crypto Provider non-exportable P-256 storage is attempted, with DPAPI software-key fallback.
- Parent repository starts at `b84893e`. The nested `sites/astatradon` repository contained pre-existing modified source/release files and build output. Those changes were preserved; current localization changes are layered onto `src`, and `dist/` remains unchanged.
- Current source and website release labels are not yet aligned to 0.5.0. Existing production and local user data are out of scope for destructive changes.

## Completed

- [x] Created a dedicated Git work branch without staging or resetting the pre-existing nested website work.
- [x] Disabled automatic Desktop session restoration from legacy saved sessions. Each launch requires fresh email/password unless the user separately opted into cryptographic Device Trust.
- [x] Changed Desktop and Application auth defaults to avoid persisting a session unless an explicit future trust flow enables it.
- [x] Removed the Windows launcher Gateway's unconditional DPAPI session save and startup refresh; it now deletes its legacy session file and always presents sign-in. Added a launcher regression guard to the smoke suite.
- [x] Added a one-use Launcher-to-Desktop auth handoff protected by current-user DPAPI, atomically claimed by one Desktop process, consumed before validation, and rejected after two minutes. It is not loaded from the persistent session vault and legacy handoffs are cleared at the next launcher start.
- [x] Added a shared WinUI palette token set and upgraded the common card component with consistent surface, border, spacing, and rounded corners; Gateway explains the current sign-in and Device Trust policy.
- [x] Grouped the Desktop sidebar into the requested workspace, community, development, account, system, and admin sections, with Russian display labels while preserving internal route IDs.
- [x] Made the Desktop navigation rail scroll for long menus and added a saved compact mode. Compact buttons retain Russian accessible names and tooltips; moderation permission visibility remains applied to the same rail.
- [x] Added a Desktop common search dialog that combines authorized Forum topics, Nexus messages, Dispatch posts, the bundled Academy course catalog, and local investigation notes; each result identifies its source and opens the relevant section. Nexus results retain the server-authorized channel in the response and reopen that channel's search.
- [x] Added Desktop Gateway password visibility and a registration-time local complexity indicator; the UI explains that the heuristic is advisory only.
- [x] Implemented shared API session listing, single-session revocation, and all-session revocation. Existing sessions receive additive family/device metadata; the install ID is stored as a hash, and IP is visible only through the authenticated account session list.
- [x] Extended isolated API integration coverage for cross-account denial, session metadata, single/all revocation, refresh rotation, and replay rejection.
- [x] Implemented account TOTP enrollment and sign-in with server-side AES-GCM secret protection, one-time recovery codes, TOTP/recovery replay prevention, password re-authentication to disable MFA, session revocation, Gateway code entry, and a Community security settings screen. The deployment key requirement is documented.
- [x] Added additive hashed refresh-token history and family revocation when a rotated refresh token is reused; old token hashes are pruned after 90 days. Existing sessions can rotate once after upgrade and are tracked from their next rotation.
- [x] Repaired a pre-existing malformed API error string in the Community workspace JavaScript that prevented the browser from parsing the entire script; `node --check` now passes.
- [x] Expanded the server-backed achievement catalog to 64 unique definitions with condition, category, rarity, icon key, eligibility progress, hidden-condition privacy, and seasonal/limited availability metadata. Progression grants eligible badges idempotently from account, course, CTF, forum-helpfulness, XP, and profile evidence; Desktop renders grouped progress by category.
- [x] Added additive PostgreSQL tables and endpoints for short-lived P-256 enrollment/login challenges, password re-authentication, server-hashed rotating trust tokens, refresh-token session issuance, token replay-triggered device/session revocation, ordinary and strict-IP modes, installation-ID hash and pseudonymized SID checks, MFA TOTP/recovery proof, device inventory, and password-confirmed individual/all-device revocation. DPAPI CurrentUser protects the private key/token on Windows; raw SID and private key never reach the server.
- [x] Added the Desktop Device Trust controls, explicit enrollment and opt-in startup, device inventory/revocation, and an ordinary/strict-IP choice. Legacy stored sessions remain ignored and the general session vault is not used for trust credentials.
- [x] Added Windows Platform Crypto Provider P-256 keys with `CngExportPolicies.None`, DPAPI-protected token metadata, DPAPI software-key fallback, cleanup of failed-enrollment and revoked TPM keys, and an accurate local key-mode indicator.
- [x] Isolated Windows smoke coverage now round-trips the Device Trust vault, reopens the key, signs and verifies a proof, and deletes the temporary credential without touching the user's real vault. The current host exercised the DPAPI fallback; no usable TPM provider was available to exercise the hardware-key branch.
- [x] If an enrolled TPM/software key becomes inaccessible, startup clears the local credential, disables automatic trust, and returns to password sign-in instead of retrying a broken device credential indefinitely.
- [x] Added a signed-in account menu with self-profile, account security settings, login history, and backend-backed sign-out; the menu is disabled in guest mode and has an accessible name.
- [x] Eliminate compiler warnings without suppressions by replacing obsolete Toolkit notification internals and correcting nullable contracts across API, persistence, process, and tool boundaries; full Release rebuild now reports 0 warnings and 0 errors.
- [x] Run the existing Desktop smoke suite and isolated PostgreSQL/API integration suite after warning cleanup; both pass on current source.
- [x] Replaced the Desktop Arsenal category/tool dropdowns with selectable category and tool cards while retaining search, favorites, recent tools, source status, and explicit network-permission confirmation.
- [x] Added local copy and `.txt` export actions for Arsenal results; empty results are handled without creating blank files.
- [x] Expanded Arsenal to all 15 requested domains and gave each tool card direct launch, favorite, and Russian-language help actions. Help identifies input examples, operation mode, data transmission, limits, API needs, and permission requirements; available results can be added as local investigation notes. Academy cards route to Academy.
- [x] Removed the unused `BuildComingSoon` placeholder helper and the unused bottom-of-page “Coming Soon” card. API-key-gated URLhaus/ThreatFox entries continue to state the real key requirement.
- [x] Added local investigation record kind, case status, priority, and searchable tags. SQLite schema v1 upgrades additively to v2, and version-1 backups remain importable; new metadata is retained through backup and non-destructive merge import.
- [x] Added per-record local `.txt` report export with case metadata and explicit local-only provenance. New Evidence Vault copies are chunked and protected with Windows DPAPI for the current profile; hash verification is streaming and preserves support for existing plaintext paths without rewriting them.
- [x] Added a single `.arvbackup` archive for SQLite cases, notes, settings, and DPAPI-encrypted Evidence Vault files. Export verifies each evidence hash; import validates the archive and database, restores evidence under fresh local filenames, remaps note paths, preserves conflicting local IDs/settings, and rejects links and unsafe ZIP paths. Evidence recovery remains tied to the same Windows account; the SQLite portion is not encrypted as a whole.
- [x] Runtime-verified the Investigations evidence picker with a temporary local file: the created note reported the same SHA-256 as the source, the `.arve` copy used the expected container marker and did not contain the plaintext sentinel, and the temporary note/copy were removed after verification. Deleting an Evidence note now explicitly says that only its metadata is removed and the encrypted vault copy is retained to prevent accidental data loss.
- [x] Replaced the text-only relationship list with a local bipartite graph linking investigation records to explicitly recorded URL/CVE indicators. Added scroll and zoom controls and a clear cap of 30 records plus 30 indicators; no inferred causality is asserted.
- [x] Updated the shared Desktop button component with consistent rounded corners, minimum hit height, keyboard-focus-preserving defaults, and a restrained hover color across existing screens.
- [x] Added a searchable, category-filtered Desktop Settings center using the requested settings taxonomy. Existing controls are grouped under appearance, security, trusted devices, active sessions, notifications, privacy, API keys, local storage, backups, updates, and about; active sessions load from the backend and individual non-current sessions can be revoked. Categories without a real configurable setting show an explicit limitation instead of a fake control.
- [x] Localized the shared Desktop page heading and platform subtitle, primary platform cards, Academy course heading, pinned-message label, public rank names, built-in role labels and role selectors, achievement title/rarity labels, System Status component/state labels, and Community categories/statuses/priorities while preserving internal route IDs, server role keys, achievement codes, health state values, and Community API values. Smoke checks cover translated and unknown future values; other page copy still needs a full localization audit.
- [x] Localized the website Workspace Arsenal category headings and API/coming-soon status labels while preserving the original catalog keys used by search and tool execution; JavaScript syntax validation passes. Remaining website copy still needs a full localization and runtime audit.
- [x] Added a separate 10-requests-per-minute fixed-window limiter partitioned by server-observed client IP and sensitive authentication path (register, confirmation, resend, password recovery/reset, password login, and Device Trust challenge/login). Throttled responses return HTTP 429 with `Retry-After: 60`; the isolated API suite verifies both. The limit is configurable and process-local, so multi-instance production still needs an edge/shared limiter.
- [x] Extended the isolated API suite to verify role-assignment boundaries: members cannot assign roles; administrators cannot self-promote, assign Owner, or assign peer-level roles; a valid lower-role change persists and appears in the audit log.
- [x] Added an explicit permission policy for built-in and custom roles. Profile capabilities and administrative, community moderation, channel-policy, and support staff operations evaluate the stored permission set. Owner-only platform management requires the configured owner account ID; numeric priority does not grant those permissions.
- [x] Added an additive PostgreSQL role catalog with metadata, permissions, assignment policy, and persistent role-change history. It seeds the requested administrative role families plus legacy compatibility roles, keeps system roles protected and Owner non-assignable, removes the prior fixed role check in favor of a validated foreign key, and preserves existing administrative assignments.
- [x] Added ManageRoles-gated create, update, delete, catalog, and history API routes for custom roles. Creation and permission updates are limited to the actor's current permissions; custom roles cannot receive Owner-only permissions or meet/exceed their creator's priority. Priority can only stay the same or decrease, Owner/system roles are immutable, assigned roles cannot be deleted, and account role assignment checks live catalog priorities and assignability.
- [x] Extended isolated API coverage for custom role create/edit/delete/history, permission-based moderation access, priority-only denial, owner-only permission denial, assignment restrictions, and role persistence. The full isolated PostgreSQL/API integration suite passes after the migration and endpoint changes.
- [x] Connected the Desktop Roles & Permissions page to the server catalog. It now lists system/custom roles, supports custom role create/edit/delete, permission selection, assignable-role selection, role history review, and displays server rejection when a role is still assigned. The smoke suite guards these API/UI connections.
- [x] Split professional status from administrative account roles. Added the requested status catalog, independent account field, ManageProfessionalStatuses-gated catalog/assignment/history routes, profile field, and a migration from legacy Analyst to Member + Analyst status. Seeded the requested administrative role families with scoped permission sets while preserving legacy Admin/Moderator keys; status names do not participate in server permission checks.

## Remaining work and release gates

- [x] Improve Desktop failure diagnostics without logging secrets and close async error paths: SafeLogProvider writes bounded stacks but omits exception messages and formatted user input; async page builders use the shared UI error handler; Nexus event-stream cancellation during reconnect backoff completes cleanly. Full solution Release build completed with 0 warnings and 0 errors; Desktop Smoke verifies log redaction, guarded page routes, and Nexus cancellation. NuGet vulnerability audit found no vulnerable packages in all eight solution projects. A later local self-contained crash dump resolves to `BuildOverviewAsync` adding the progress indicator after an API response; Overview now drops delayed results when navigation has changed the render generation. Desktop Release build and Smoke passed, but the suspected race is not treated as the proven root cause until the authorized native UI retest succeeds.
- [ ] Audit the full Desktop, website, API, PostgreSQL migration, session, permission, update, and tool flows against the attached sections. Recent focused additions/tests cover Arsenal privacy preference and Academy/CTF display localization; full end-to-end coverage remains open.
  - Current API audit pass adds a regression guard requiring authentication and a permission gate on every `/account/admin/*` route, and applies `Cache-Control: no-store` to all bearer/cookie-authenticated responses plus `/account/*` and `/auth/*`, including private support, community, profile, session, MFA, trusted-device, and administrative data. Moderation integration cases now cover a moderator warning a Member and rejection when the target is an Admin; cache headers are checked on authentication, account, session, user search, and audit responses. The isolated PostgreSQL rerun on 2026-12-11 passed 500 assertions on a fresh PostgreSQL 18 clone; exact fixture cleanup was verified and the clone was stopped.
  - The Desktop `AccountClient` now independently restricts API destinations to HTTPS `astatradon.online`, `api.astatradon.online`, or loopback development addresses. It rejects other subdomains, arbitrary hosts, embedded credentials, query strings, and fragments before any credential or token request can be constructed; Desktop Smoke covers approved and rejected hosts. The package downloader separately pins public downloads to the apex `/download/` origin and rejects both `api` and unexpected subdomains before any request; direct release links are also restricted to the official apex. Desktop Settings and legacy URL normalization use the same explicit API host list. Full Release build and Desktop Smoke pass; the full cross-component audit remains open.
- [x] Add role catalog management to the website Control Center source: capability-gated create, edit, delete, and history actions use the server catalog API. Custom role actions remain backend-authorized; generated `dist/` was left untouched to preserve pre-existing release files.
- [x] Add Desktop and website UI for assigning professional statuses and reviewing status history. Both use a least-privilege status-specific account search, server-provided catalog, mandatory reason, and audited history API; status does not alter the administrative role.
- [x] Update Desktop Plans to show the current backend-provided account plan and an explicit list of server-computed administrative capabilities, while stating that no payment catalog or payment processing is connected. No prices or subscription entitlements are invented.
- [x] Audit user-facing source and repository release notes for prohibited developer-tool, authorship, and client-reconstruction disclosures. Removed historical decompilation/reconstruction wording from public-facing `CHANGELOG.md`; verification search returned no matches in `CHANGELOG.md`, `README.md`, or website source. Internal operational notes are excluded from product copy.
- [x] Add global `nosniff`, frame denial, no-referrer, restrictive permissions, and Content Security Policy headers to API/static responses, plus production HTTPS HSTS for non-local hosts. The policy permits same-origin scripts/connections, the local profile image data format, inline styles used by dynamic UI, and blob-backed educational workers; integration checks served HTML. Production Nginx now supplies these headers to static pages and all 28 proxy locations because the active API binary did not emit the expected middleware headers; TLS virtual host inspection, `nginx -t`, reload, and representative HTTPS checks passed.
- [x] Add the missing Alpha release channel to the PostgreSQL constraint, owner publishing API, and website Control Center while retaining Experimental for existing catalog entries. Desktop Settings now persist Stable/Beta/Alpha selection, filter release history and availability by that channel, and localize the displayed channel names without changing stored/API keys.
- [x] Introduce the centralized Russian website resource at `sites/astatradon/src/localization/ru-RU.js`, load it from all 14 website entry pages, and use it for static labels, page titles, attributes, and selected dynamic Control Center roles/channels/notices/breadcrumbs. The resource now observes later DOM changes and translates mapped backend-rendered labels as they appear. Technical keys and role/channel payload values remain unchanged. Tests cover late-rendered labels, stable option values, and an inventory of static HTML labels; unmapped remaining terms are limited to the explicit brand/technical allowlist. Academy course titles and CTF title/difficulty rendering now use explicit Russian labels with regression coverage. Full dynamic feature copy, Desktop resources, and visual/DPI QA remain open. Source review confirms confirmation/reset email copy and subjects are Russian; live SMTP delivery has not been exercised.
- [x] Apply the shared Russian localization to all achievement titles and rarity labels rendered by the public catalog and profile, plus profile role/rank labels. API values, rarity CSS classes, and catalog keys stay unchanged. Regression checks compare every title in the Core display catalog with the website resource and guard the catalog/profile render paths; full dynamic copy and visual/DPI QA remain open.
- [x] Localize live System Status component/state names and descriptions, Roadmap workflow headings/priorities, and release channel/size/date display. API status keys and Roadmap filter values remain unchanged. The API now returns Russian health descriptions; isolated integration verifies every component description is Russian while the machine status values remain intact. Other dynamic free-text content, Desktop resources, and full-page visual QA remain open.
- [x] Centralize Russian display labels for Arsenal availability (`API Required`, `api_required`, `ready`, and `Coming Soon`) while leaving source/API state keys untouched; unknown future states pass through visibly. The selected-tool label, catalog cards, help, blocked-launch message, and local API-key status use the shared mapping.
- [x] Localize Workspace Arsenal availability buttons for API-required and not-yet-available tools while preserving their English machine keys for catalog filtering and launch gating. The website source and API-served Workspace copy are synchronized byte-for-byte; `node --check` passes for both, and `tools/test-localization.cjs` covers the visible labels.
- [ ] Runtime-test the full trusted-startup UI and TPM-backed signing on a TPM-equipped device. The client now uses a non-exportable Windows Platform Crypto Provider key when available, falls back to a DPAPI-protected software P-256 key, and prompts for fresh TOTP/recovery proof without persisting it. Current-host DPAPI round-trip and fallback are verified; hardware execution is not.
- [x] Record successful password/TOTP and trusted-device sign-ins transactionally with session creation; expose account-scoped history/read endpoints; show unread login notifications in Desktop and allow review/acknowledgement from the header and Settings. Server retention removes events older than 180 days.
- [x] Populate the Desktop Workspace overview with live rank/XP, recent achievements, news, forum topics, local investigation count, and navigation shortcuts; unavailable sources show explicit empty/error states.
- [x] Expose local SQLite backup export and validated import in Settings. Import merges in one transaction, keeps existing notes/settings on conflicts, and never deletes current user data; the legacy restore entry point now uses the same merge behavior.
- [x] Runtime-inspect the Desktop Gateway and guest Arsenal at the current Windows display scale. Gateway presents the sign-in requirement and Device Trust policy in Russian; guest mode opens only local tools; Arsenal category choices and installed tool labels are Russian and explicitly identify external/API-only sources. Sidebar context and account labels were also localized. Rechecked the running Release build after the current localization changes; no account was signed into and no local data was modified.
- [x] Add server-computed account capabilities to the shared profile response. Desktop uses those capability fields to show moderation and role controls and fails closed when older servers omit them; API handlers remain authoritative. Isolated integration verifies Member, Moderator, and Admin capability boundaries.
- [x] Add Desktop administrative overview, user search, role assignment, moderation entry, audit history, and platform settings navigation. Overview, user, role, and audit screens call existing authorized backend endpoints; navigation visibility follows each matching server capability, and role changes remain validated by the server.
- [x] Open a compact public profile card when selecting a user's name. It uses the existing profile endpoint and shows only server-returned public fields, including role color and up to three earned badges, with a direct action to open the full profile.
- [x] Let profile owners select up to three earned badges for compact cards. The selection is additive in PostgreSQL and API JSON, old clients preserve it when omitted, public responses intersect the selection with actually earned badges, and owners can manage their selection while public achievement visibility is off.
- [x] Add up to five custom profile links. The server accepts HTTPS URLs only, rejects credentials and unsafe schemes, applies per-field privacy, and preserves links when older clients omit the field; Desktop edits and displays validated links.
- [x] Expose Academy course and CTF completion counts plus the ten most recent item IDs on public profiles only when `activity` visibility is enabled; authenticated owners can still inspect hidden profile fields for non-destructive editing.
- [x] Bound server-accepted profile image dimensions (maximum 4096 px per side and 2,097,152 pixels total), then fully decode PNG/JPEG/WebP with SkiaSharp before storage. Integration verifies successful PNG/JPEG/WebP decoding, avatar/banner upload, public visibility, owner access when hidden, malformed-image rejection, and rejection of an oversized PNG dimension declaration. Linux x64 server publish includes only its matching SkiaSharp native library.
- [ ] Preserve and independently verify recovery for production `Security__TotpEncryptionKey`. The latest read-only check on 2026-12-05 confirmed the running API has the key configured and the production MFA/recovery-code tables exist; the key value was not read. A DPAPI-encrypted local backup exists, but an independent restore outside the current Windows profile has not been demonstrated, so the MFA recovery gate remains open.
- [x] Re-audit API route authorization against an isolated PostgreSQL integration database: all 67 `Program.cs` method/path routes and all 81 Community endpoints have exactly one explicit authorization classification; all 43 administrative routes are mapped one-to-one, with all 16 reads and 27 writes requiring a session; all 20 private account routes reject anonymous access. The 2026-12-10 rerun also verified role hierarchy, delegated/custom permissions, MFA, Device Trust, and cross-account ownership. GitHub Quality run #472 reran the inventory guard and direct-message/closed-channel authorization integration successfully.
- [ ] Complete the broader cross-component P0 security review beyond API route authorization, retaining user data and existing public contracts. The full Desktop, Website, migration, update, and tool-flow audit remains open.
- [ ] Implement and verify remaining UI/navigation, Academy/CTF, profile, rank/achievement, community, support, settings, and localization requirements. Academy/CTF course and challenge titles/difficulty are now explicitly localized, but remaining screens still need full copy, interaction, and visual coverage.
- [x] Add an owner-only reopen transition for resolved/closed support tickets, with a row lock, 404 ownership isolation, and staff notification; expose it to ticket owners in Website and Desktop, and gate Desktop staff controls on `ManageSupport`. The complete isolated PostgreSQL integration suite verifies owner/foreign-account behavior and the Open transition.
- [ ] Accept and publish the paired 0.5.0 Desktop, Website, and Server release only after all technical and owner acceptance gates pass. Current candidate and production-package details are recorded in the dated subentries below; never activate only one component.
  - Refreshed local candidate set after the Desktop API-destination validation: Desktop `api-origin-20261213` (149,565,326 bytes; SHA-256 `862187BDF8731AA8F7391C09E314E878ED18262A171B50839204C804B5B80BB4`), Website `api-origin-20261213` (148,880,709 bytes; SHA-256 `132D05C39A48AD0B7B41FF0535B8D42BF6DD920B66EC4C23C7C5855C04854DA9`), Server prep `api-origin-20261213` (208,913,854 bytes; SHA-256 `6D45B9837A09B8374D445A6CF25456710F56DF55DC08E82EECCF9B9B18020511`). Cross-bundle verification passed. This candidate set remains local until all release gates pass; production still identifies the previous matched package.
  - Latest pinned, read-only VPS check on 2026-12-13 20:00 UTC supersedes the older below-threshold RAM samples: `MemAvailable=1,268,380 kB` (~1.21 GiB), no swap, and 42,568,859,648 bytes free on `/`; API/Nginx/PostgreSQL are active and API `NRestarts=0`. Both deployment preflight capacity thresholds are now met. Release publication remains gated by TPM hardware acceptance (this workstation reports no TPM), independent MFA-key recovery, spoken Narrator confirmation, and final owner acceptance.
- [x] Support owners can reopen resolved or closed tickets through an authenticated, owner-scoped API transition; Support staff are notified. Website and Desktop expose the control only to the ticket owner, and Desktop staff assignment/status controls follow `ManageSupport`. Database-backed integration coverage checks owner isolation and the Open transition; current build/runtime result is recorded in the changelog after verification.
- [x] Owners can rate resolved/closed Support tickets from 1–5 in Website and Desktop. The additive nullable migration is range-constrained; API requests enforce login, ownership, and completed status, and allow rating updates. Full isolated integration verifies anonymous denial, open-status conflict, foreign-owner 404, range rejection, and persistence.
- [x] Run requested smoke/integration checks on isolated data only; inspect build warnings and fix regressions. Full Release rebuild is warning-free; ServerChecks, Desktop Smoke, RDAP isolation probes, and the full Community API/PostgreSQL suite pass. Integration now covers expired access and refresh credentials as well as rotation/replay.
- [x] Prepare and hash-bind a versioned Website, API, and Desktop candidate set with an install guide, deployment safeguards, rollback notes, and secret-exclusion manifest. The current support-priority-r1 preparation bundle verifies all archive bindings and every API/Website payload hash; final user acceptance and production publication remain separately gated.
- [x] Published the narrowly scoped public-site demo-script fix after creating and verifying the required root-only recovery snapshot. The 0.5.0 Desktop/API rollout and irreversible server/database actions remain separately gated.

## Candidate package checkpoint · 2026-12-01

- Desktop candidate: `artifacts/portable-community-0-5-0-overhaul-r8/AstatRadon/AstatRadon.exe`; it opens the Russian ASTAT Gateway without entering credentials. Launcher inspection returns 0 and the Gateway confirms external platform connectivity.
- ZIP: `artifacts/AstatRadon-0.5.0-win-x64.zip`, 787 entries, 149,219,511 bytes, SHA-256 `2498C6A00C98D2E2AF95BB419030BC7ECCA4A3FD6B7F7CB75167903F1CA93419`. The Windows Desktop and launcher include their self-contained .NET runtimes. The Linux API server is not bundled.
- The Desktop shortcut targets r8; Windows requires manual taskbar pinning. This remains a local candidate, not an accepted release.
- No production deployment or database mutation occurred. The candidate does not complete the cross-platform release gate.
- Support attachment download recomputes and compares the stored SHA-256 before sending bytes. The isolated API suite verifies normal download, cross-account isolation, and rejection of a deliberately corrupted stored attachment.

## Current portable candidate · overhaul-r10 · 2026-12-01

- ZIP: `artifacts/AstatRadon-0.5.0-win-x64.zip`, 787 entries, 149,219,707 bytes, SHA-256 `C6F58F4C86A3CC25F4BF014F47C79425B402FEFB43FF01A983B44285DE1D5E76`. The package was rebuilt from the current source, includes self-contained Desktop and launcher runtimes, and excludes the Linux Server DLL.
- Desktop managed assembly SHA-256 `19B279D1557E6C14E085144858878DAD0243B0C084B118AF8CF41606B68ACC06`; Core assembly SHA-256 `718C4CB46568679D58A82C51A02E46CE5F233F3F9FA6F4B816ADFC5B4EBEA0CF`. Launcher `--inspect` exits 0. Build: 0 warnings / 0 errors; Desktop smoke suite: 52 passes.
- This is a local candidate only. No site/API deployment, production migration, or user account operation was performed. It does not satisfy the remaining overhaul and release gates.
- Interactive launch on the current host showed the Russian Gateway and its confirmed API connection at the current display resolution. No credentials were entered. Arsenal screens and other pages remain outside this visual spot check; launcher `--inspect` also exits successfully.

## Current portable candidate · overhaul-r11 · 2026-12-01

- Settings now exposes the Arsenal history preference in the Privacy category. It persists the same local `arsenal:history-enabled` value as Arsenal, explains that only tool names are retained, and clears recent-tool names when disabled. It does not store input or results.
- Full Release solution build completed with 0 warnings and 0 errors. All 53 Desktop smoke checks passed, including a guard for preference persistence and clearing.
- Earlier r11/build65 self-contained Desktop candidate (superseded by build66 below): `artifacts/portable-community-0-5-0-overhaul-r11/AstatRadon/AstatRadon.exe`; its former archive hash is retained in the prior checkpoint history only. It contained the self-contained Desktop runtime and excluded `AstatRadon.Server.dll`.
- Runtime visual check of the current r11 executable at the Windows display scale confirmed successful startup, the connected HTTPS `/health` state, and Russian sign-in, registration, and password-recovery forms. No credentials were entered and registration was not submitted. Authenticated screens and broader DPI coverage remain open.
- Earlier website candidate (superseded by build66 below) included 12 chunks for the prior Desktop archive. `Build-SiteReleaseCandidate.ps1` changes only isolated candidate staging; visual QA of the website at 1920×1080, 1280×850, 1105×848, and 390×844 found no horizontal document overflow.
- These remain local candidates; release acceptance, the full authorization/security audit, broad visual/DPI review, production secret provisioning, and hardware TPM runtime verification remain open. No production deployment or production database changes occurred.

## Current verification

- After the release-channel and CSP changes: full Release solution rebuild succeeded with 0 warnings and 0 errors; all Desktop smoke checks passed; the isolated PostgreSQL/API suite passed, including Alpha + Experimental constraint compatibility and CSP headers on served `/workspace/` HTML. Website Control Center JavaScript passed `node --check`; `git diff --check` reported no whitespace errors (only configured LF-to-CRLF notices).
- Website localization regression check passed: locale script parses, preserves stable option values, translates representative UI labels/role/title/placeholder, inventories static HTML labels across all 14 entry pages, and confirms each page loads the resource. Control Center sign-in was rendered and visually checked through a temporary loopback static server; no credentials were entered.
- Latest full Release solution rebuild after the Arsenal UI-thread fix succeeded with 0 warnings and 0 errors; all 42 Desktop smoke checks passed. The website localization regression check also passes with a late-rendered DOM label assertion. No production state was touched.
- After health-copy localization, the Server Release build succeeded with 0 warnings/errors and the complete isolated PostgreSQL/API suite passed. The suite now checks Russian component descriptions with unchanged status keys; website status/release/roadmap scripts parse and localization regression checks still pass.
- `dotnet build AstatRadon.sln -c Release --no-restore -t:Rebuild -v:minimal`: latest full Release rebuild succeeded with 0 warnings and 0 errors. The previous warning audit found 1,106 warnings, primarily obsolete generated Toolkit notifications and nullable-flow issues; current source removes them without warning suppressions.
- `dotnet run --project tests/AstatRadon.Smoke -c Release --no-build --no-restore`: latest run passed all 42 emitted checks, including Device Trust DPAPI operations, the Evidence Vault encrypted multi-chunk round-trip, empty-file handling, tamper rejection, and the shared Russian page/card label mapping; account menu, privacy-gated Academy/CTF profile statistics, authorized admin screens, local backups, and case metadata.
- Arsenal catalog covers 15 domains with per-tool launch/favorite/help and result-to-investigation wiring. Long network operations now show an in-page status indicator, enforce a two-minute cap, and accept cancellation tokens through HTTP, DNS, Ping, and explicitly authorized TCP checks. Local recent-tool history is opt-in and stores tool names only; switching it off clears that history. Runtime inspection verified all 15 categories and tool cards render in guest mode, and the timestamp converter returned the expected UTC/local/Unix values. Runtime testing found and fixed a WinUI thread-affinity error by capturing input before background execution; the test is now covered by the smoke source guard. Release build and smoke checks are being rerun after this fix.
- Settings now has category filtering and text search, backend session review/revocation, and explicit status text for unavailable preferences. This is a useful settings shell; language selection, notifications preferences, network tuning, and other not-yet-backed options remain incomplete and are not represented as working toggles.
- Local storage smoke coverage verifies case-metadata persistence, add-only backup merge preservation, in-place version-1 SQLite migration, and importing an untouched version-1 backup.
- The API now sets an explicit 3 MiB Kestrel request-body ceiling; isolated integration verified HTTP 413 for larger JSON and the full Community API suite passed afterward. NuGet vulnerability scan returned no vulnerable direct or transitive packages across all eight projects.
- Oversized requests with a known `Content-Length` are rejected in shared HTTPS middleware as structured JSON (`payload_too_large`, HTTP 413), avoiding a client-visible connection reset from Kestrel's lower-level rejection. The isolated test client uses HTTP/1.1 `Expect: 100-continue` so the oversized body is not sent before the rejection.
- The latest complete Community API integration run passed 255 checks against the loopback-only PostgreSQL test service on port 55432: all 16 administrative GET and 26 administrative write routes returned 401 without a session and 403 for the Member role; all 20 non-admin `/account/*` routes returned 401 without a session. Source-count guards require the matrices to cover all declared routes. It uses temporary fixture accounts/sessions and an ephemeral MFA key; production was not used.
- Current server preparation candidate: `artifacts/AstatRadon-Server-Release-0.5.0-imgdecode2-preparation.zip`, SHA-256 `5ACCF0B8DDD189AFED5B476D7046FE7D92832E8F96F84238D054E78B187FA505`. Its extracted 37 API and 67 Website manifest entries match, the embedded guide identifies the candidate, Linux Skia native decoding is included, and no PDBs or secret-looking files are present. Earlier preparation archives remain preserved. Production was not contacted.
- Workspace Evidence Vault replaces its “Coming Soon” entry with local AES-256-GCM encryption/decryption in `.arve` containers, using a PBKDF2-SHA-256 derived key. Original filename and MIME type are encrypted; the downloaded container name is random; content and password are not persisted or sent. Tests cover a successful round trip, wrong password, tampered ciphertext, filename privacy, and catalog integration.
- Workspace logout revokes the backend refresh session, closes the Nexus event stream and reload timers, clears client tokens, and returns to sign-in. If the server cannot confirm revocation, the UI says that only local logout was confirmed.
- Workspace Entity Manager, Timeline Builder, and Link Graph are now functional local modules. They provide entity search/edit/delete, explicitly recorded edges with zoomable SVG graph, chronological event CRUD, JSON backup export, and non-destructive merge import. Investigation content stays in a separate browser-local store with no network path; the UI labels JSON exports as unencrypted. Automated store tests pass; visual browser interaction remains unverified.
- API-served Community Workspace now includes the same Evidence Vault, investigation tools, Web Configuration Audit, and Russian localization assets as the website source. A source-vs-served regression guard prevents the earlier stale server catalog from hiding the implemented features. Evidence Vault, investigation-tools, web-config-audit, localization tests pass; API Release build passes with 0 warnings/errors. Published server candidate still needs refreshing before release acceptance.
- `dotnet build src/AstatRadon.Server/AstatRadon.Server.csproj -c Release --no-restore`: succeeded with 0 warnings and 0 errors.
- `pwsh -NoProfile -File scripts/Test-CommunityApi.ps1`: latest isolated PostgreSQL/API suite passed, including server-computed Member/Moderator/Admin capability boundaries, MFA setup/login, refresh rotation/replay, Device Trust lifecycle, authorization, forum/support, Academy/CTF, RIPEstat/RDAP, and Nexus search returning channel metadata for both channel-scoped and all-accessible-channel queries. It uses a generated ephemeral encryption key and cleans temporary fixture accounts/sessions.
- The isolated API suite now also sends repeated invalid login probes and verifies that the auth-specific per-IP/per-path limiter returns 429; the complete suite passes with this guard enabled.
- Latest isolated API suite passes the complete trust lifecycle: forged signature rejection; changed SID pseudonym/installation rejection; missing-factor response is explicitly `totp_required` and leaves the challenge available; signed login with one-time TOTP recovery proof and trust-token rotation; replay detection revokes the device and its session; strict-IP mismatch rejection; password required for single/all-device revocation. All API checks including RIPEstat/RDAP passed on retry after one transient RIPEstat 504. The test fixture's isolated rate limit is 300/minute; production limits were not changed.
- Login-history API integration additionally verifies password/TOTP metadata, trusted-device metadata, unread count, read persistence, and account scoping for both retrieval and acknowledgement. The full suite encountered a transient external RIPEstat 503 once and passed on retry.
- Desktop startup now prompts for TOTP or a one-time recovery code when the signed device login returns `totp_required`. The code is passed only to that login call; cancel or invalid code leaves the trusted credential in place and does not create a signed-in session. The UI itself has been compile- and source-guard-checked; runtime dialog interaction and the hardware-backed signing branch remain pending.
- The isolated PostgreSQL/API suite also verified at least 60 unique achievement entries, required metadata, hidden-condition redaction, progress for every catalog entry, actual XP/course/CTF milestone awards, and seasonal/limited availability metadata.
- Refresh-token replay test now verifies that reuse invalidates the affected session family while preserving other account sessions.
- Native visual review: Gateway and guest Arsenal were inspected at the active Windows display scale. The gateway displays Russian labels for sign-in, device trust, API endpoint, email, and local guest tools; Arsenal category/tool choices are Russian. This is a focused UI pass, not the requested multi-resolution/DPI or all-pages verification.
- Investigations runtime check now confirms the guest route opens, the evidence picker persists a DPAPI-encrypted local copy and its SHA-256 metadata, and the encrypted bytes do not contain the test plaintext. The temporary source, note, and vault copy were removed. The host can exercise DPAPI but has no TPM, so the hardware-backed branch remains unverified.
- Shared Desktop page headers now use Russian display names and a Russian platform subtitle; primary static card titles are mapped without changing routes. The rest of the text catalog still contains English terms and remains in the localization audit.
- `pwsh -NoProfile -File scripts/Test-CommunityApi.ps1`: latest isolated PostgreSQL/API suite passed with featured badge selection, HTTPS profile links and unsafe-scheme rejection, course/CTF progress visibility, stale-client preservation, public-field privacy, and owner editing while privacy is off.
- Latest smoke run after encrypted Evidence Vault and Investigations runtime changes: all 41 emitted checks passed.
- Login history integration coverage verifies trusted-device metadata, unread count, read persistence, and cross-account access denial. Desktop and full solution rebuild cleanly with 0 warnings and 0 errors; full isolated Community API integration passes with the history checks. Runtime UI interaction remains pending.
- Workspace now requests real progression, news, and forum data and reports local notes without synchronizing them. Local backup integration smoke checks confirm unique notes merge, same-ID local records survive, and existing settings win over copied values. The prior overwrite-style restore method now delegates to non-destructive import. Runtime visual checks remain pending.
- Server additions include `/account/sessions`, MFA/session routes, `/account/device-trust` and `/auth/device` routes, plus additive session/MFA/device-trust schema/indexes. Migrations/tests used isolated local PostgreSQL only. No production state changed.
- Trusted sign-in routes are `/auth/device/challenge` and `/auth/device/login`; enrollment uses `/account/device-trust/challenges/enroll` and `/account/device-trust/enroll`. Server stores hashes of rotating trust tokens, installation IDs, and SID pseudonyms. Strict-IP mode uses the server-observed IP; proxy behavior still depends on correctly configured trusted forwarded-header proxies.
- Server auth inspection confirmed refresh rotation updates the stored access/refresh digests and expiry in one SQL update, while auth and account actions use parameterized SQL. This narrow source review is not a complete security audit.

### Desktop Gateway update · 2026-12-01

The login Gateway now labels email and the optional TOTP or recovery code in Russian. A smoke guard covers those labels. The Release solution build succeeds with zero warnings/errors and 51 Desktop smoke checks pass. The r7 portable candidate launches and the screen labels were visually reviewed without entering credentials. The Gateway confirms the platform connection.

The packaged launcher detects whether the local development services exist. It checks PostgreSQL and the local API only in that environment; portable installs verify their packaged Desktop files and public HTTPS `/health`. `Build-PortableRelease.ps1` produces a self-contained Desktop-only package, including the .NET runtime for both launcher and Desktop, and no longer adds the Linux server.

The 787-entry ZIP `artifacts/AstatRadon-0.5.0-win-x64.zip` has SHA-256 `2498C6A00C98D2E2AF95BB419030BC7ECCA4A3FD6B7F7CB75167903F1CA93419`. Launcher inspection exits 0 and reports the API connected; a normal launch visibly confirmed this status. `coreclr.dll` and self-contained runtime configuration are present for both launcher and Desktop. The Desktop shortcut targets r8. This is a local candidate, not an accepted release.

- Workspace Web Configuration Audit analyzes pasted headers/JSON locally with bounded parsing, common header and CSP checks, wildcard credentialed CORS, cookie flags, duplicate headers, and risky referrer policy. It performs no site fetch and states its limits. Regression tests pass; visual review remains open.

### Desktop localization follow-up · 2026-12-01

- Desktop navigation now renders Nexus as «Нексус»; default moderation reasons are Russian. Route keys, API values, and user-entered reasons are unchanged.
- Release solution build succeeded with 0 warnings and 0 errors; the Desktop smoke suite passed with the new source guard.
- Rebuilt the current Desktop candidate `artifacts/AstatRadon-0.5.0-win-x64.zip`, SHA-256 `99A6D12D4C0C1B58333E395B779EE0BEBF6A8CB6E14FEC544B5F8E40FBF9EF23`, from build66 with launcher `overhaul-20261201-r12`.
- Rebuilt the current website candidate `artifacts/AstatRadon-Website-0.5.0-candidate.zip`, SHA-256 `09B144B694085BC08EEE61AB8CEDEFAFC01F9DA0D77A0B8B3D01E894BDF5E57D`; its 12 download chunks target the current Desktop archive.
- Rebuilt the Release solution with 0 warnings/errors and passed the full Desktop smoke suite. Packaged build66 / launcher r12 Gateway diagnostic visual review passed at 1920×1080; both diagnostic modes left the primary `session.dat` absent. Refreshed the server preparation bundle for the current Desktop/site pair and updated guide, SHA-256 `F7D47A4CEA7C2AE03FB59C9C858F8515FF0980B3EBDBD40057EC7895F20330C4`; Production remains untouched.

### Server package refresh · profile image decoder · 2026-12-01

- Published the API for `linux-x64` with SkiaSharp's Linux native runtime and packed it alongside the current build66 Desktop and Website candidates. New archive: `artifacts/AstatRadon-Server-Release-0.5.0-imgdecode2-preparation.zip`, SHA-256 `5ACCF0B8DDD189AFED5B476D7046FE7D92832E8F96F84238D054E78B187FA505`.
- Independently extracted and checked all 108 files against the embedded API/site manifest (0 mismatches), confirmed the Linux image decoder and candidate-specific guide, and found no PDBs or secret-looking files. Existing unlabelled and imgdecode archives were not overwritten. Production remains untouched.

- Targeted source-level API/XSS security review is recorded in [SECURITY_REVIEW_0.5.0.md](SECURITY_REVIEW_0.5.0.md). It found no obvious issue in the inspected token/role helpers or unsafe dynamic HTML sink pattern, while explicitly leaving exhaustive route, IDOR, production-proxy, and penetration review open.

### Runtime verification note · 2026-12-01

- The visible Gateway login form was inspected at 1920×1080 on the already-running r10 client: Russian email, password, optional TOTP/recovery code, login, and resend-confirmation controls were present. This is limited visual evidence for r10; it does not verify r11 or the full auth flow.
- Changed launcher behavior so legacy `session.dat` cleanup runs only during a normal interactive start. `--inspect` and `--gateway-only` are read-only diagnostics and still never restore a saved session. A smoke regression guard enforces this distinction.
- `dotnet run --project tests/AstatRadon.Smoke -c Release` passed all emitted checks after the change. The packaged build66 / launcher r12 `--inspect` exited 0; `session.dat` was absent before and after the check. The packaged `--gateway-only` form was visually reviewed at 1920×1080 with blank fields; `session.dat` remained absent after inspection.
- The observed build66 / launcher r12 Gateway presents sign-in, registration, recovery, email, password, optional TOTP/recovery code, and resend-confirmation controls in Russian. This verifies the login screen only; trusted sign-in, registration, and account recovery were not submitted against a live account.
- The latest `scripts/Test-CommunityApi.ps1` run passed against the loopback PostgreSQL test service with the added Support IDOR checks: cross-account reply/upload denial, attachment/ticket ID binding, and unchanged ticket state after rejected writes. Fixture records were cleaned by the suite; production was not used.

### Community Workspace server synchronization · 2026-12-01

- The API-served `wwwroot/workspace` had drifted from the website source: implemented Evidence Vault, entity, timeline, and graph features were absent or marked unavailable. Synced the server's Workspace files and Russian localization bundle to the canonical site source and added regression guards for both copies.
- Added an MSBuild pre-build sync target so future API builds copy canonical Workspace/localization assets into the server's static root. Release build succeeds with 0 warnings/errors; Evidence Vault, investigation tools, Web Configuration Audit, and localization checks pass.
- Refreshed a separate Linux x64 server preparation bundle: `artifacts/AstatRadon-Server-Release-0.5.0-workspace-r1-preparation.zip`, SHA-256 `9487F75CD4BBAF98015B2EF7944902BEB78FAC8D4BEC4BA7BFE64226286CD9D6`. Extraction verification matched all 58 API and 67 site manifest entries, confirmed SkiaSharp Linux assets and Workspace modules, and found no PDB or secret-looking files. This is a preparation artifact; production remains untouched.
- The isolated API suite was rerun on 2026-12-01 using the already-running loopback development PostgreSQL service at `127.0.0.1:55432` from the separate AstatRadon-Recovery `.tools/services` directory; it exited 0 after the current server and cache changes. The test API port 17043 was no longer listening after completion. No production service was contacted.
- Public intelligence cache entries now use a dedicated 64 MiB estimated-size cache with a 4 MiB per-entry ceiling; large values are not cached. Release API build and Desktop smoke checks passed, including normal cache retrieval and oversize rejection. The estimate bounds cached payload size, not total process memory.
- Refreshed the server bundle with the bounded cache: `artifacts/AstatRadon-Server-Release-0.5.0-intelcache-r1-preparation.zip`, SHA-256 `C7D64DDABBF218AF91798D1627DC099DAFDD60F34DBC41751230E54512D9FE2F`. Extraction verification matched all 58 API and 67 site manifest entries; confirmed Linux Skia assets and no PDB/secret-looking files. This is a local preparation package only.

### Cross-project verification · 2026-12-01

- `dotnet build AstatRadon.sln -c Release --no-restore -t:Rebuild -v:minimal` completed successfully: 0 warnings, 0 errors.
- `dotnet run --project tests/AstatRadon.Smoke -c Release --no-build --no-restore` passed the full emitted Desktop/API/local-storage smoke suite, including bounded intelligence caching, Device Trust fallback, authorization presentation, backup merge safety, and Evidence Vault integrity.
- All five Website regression scripts under `sites/astatradon/tools/test-*.cjs` passed: Evidence Vault, local investigations, Russian localization, Web Configuration Audit, and shared RDAP routing.
- These checks are local and do not close production acceptance, the full authorization audit, broad visual/DPI review, or TPM hardware runtime verification. No production service or data was touched.

### Workspace RDAP routing · 2026-12-01

- Changed Domain Intelligence from a direct browser request to `rdap.org` into a JSON POST to the existing `/intel/rdap/domain` shared API. The backend performs IANA bootstrap selection, result redaction, request bounds, and response caching. The queried domain no longer appears in a third-party browser URL.
- Added `sites/astatradon/tools/test-intel-routing.cjs` to guard the POST body, route, cache, and absence of direct third-party RDAP fetches. All five website regression scripts passed.
- Full Release solution rebuild succeeded with 0 warnings and 0 errors; the Desktop smoke suite passed; the complete isolated Community API/PostgreSQL suite exited 0.
- Refreshed the Website candidate to SHA-256 `98825573D4C7E921D453BA10A819476DEE10FB2B7D8392AA9856ED5836D36611`; the previous ZIP was preserved as `artifacts/AstatRadon-Website-0.5.0-pre-rdap.zip`. Its 12 chunks reconstruct the Desktop archive with SHA-256 `99A6D12D4C0C1B58333E395B779EE0BEBF6A8CB6E14FEC544B5F8E40FBF9EF23`.
- Prepared `artifacts/AstatRadon-Server-Release-0.5.0-rdap1-preparation.zip`, SHA-256 `97A269D4C37B2792546DED60DB7F8CB12B796132DD46AFFAC887063C87992AAF`. All 58 API and 67 site manifest entries were rehashed and matched; the package includes the synchronized Workspace route and no PDB or secret-looking files. This is a local preparation artifact; production remains untouched.

### Administrative permission boundary follow-up · 2026-12-01

- Extended the isolated Community API suite to verify a Moderator receives 403 when attempting administrative password reset or account anonymization without `ManageAccounts`. Both probes target a nonexistent username, so they cannot mutate test accounts if an authorization regression occurs.
- The complete isolated API/PostgreSQL suite passed after adding both checks. Anonymous/member route matrices and existing support/session/device-trust coverage remain in place; exhaustive authenticated role and IDOR coverage is still open.
- GitHub `main` is kept synchronized through reviewed PRs; PR #1 was merged on 2026-12-01 to fix the public Certificate Intelligence POST route, broken public Tools/Map JavaScript, the clean-clone course catalog asset path, and regression coverage. This repository still does not contain every local overhaul change.
- The refreshed local Website candidate passes syntax checks for all 21 JavaScript files. The production API still returns HTTP 405 for certificate JSON POST; the website and API must be deployed together. A read-only SSH attempt was halted because the VPS host key has not been independently verified. Production remains unchanged.


## Website compatibility update · 2026-12-01

- Candidate includes a same-origin GET fallback for certificate queries only after HTTP 405 from the legacy production API. It does not change the standard POST behavior or CVE handling.
- Website SHA-256: `43B83F9215C824E609F4E1A0E291013F1F882F18F8EE0F1526101EE06C9E75DE`. Preparation bundle SHA-256: `7BB611503EE26632DCDB6B3F96EF4A38525B41D1CC0908FFC6D120AA8C3A36C5`.
- Local regression and syntax checks pass; production activation remains to be verified.


## Production static site update · 2026-12-01

- Deployed the Tools and Intelligence Map JavaScript assets in `/srv/astatradon/releases/site-20261201-tool-runtime-r1`; HTTPS hashes and API health were verified. API/database/Nginx were not changed.
- GitHub PR #2 merged as `0c19875b91bd21f2fdc9caf372e9969ef01a8534`.

## Portable package symbol cleanup · 2026-12-01

- `Build-PortableRelease.ps1` excludes `.pdb` symbols from packaged components and verifies the completed archive contains none. Diagnostic symbols remain in the local build outputs.
- Desktop smoke suite passed after adding a packaging regression guard. The rebuilt Windows candidate has 778 entries, zero PDB files, and SHA-256 `68A9D29E5E654062CB7CE48E2F273A160327AB235BCB53B9D738E9B56CFB30DA`.
- The Website candidate was regenerated with 12 chunks for this exact Desktop ZIP; its archive hash is `207E8976804E31DB12E087D3791A688567EFF6382B4451546A9C4676D0756CE3`.
- The refreshed 130-entry server preparation archive `AstatRadon-Server-Release-0.5.0-pdbclean-preparation.zip` has SHA-256 `DB71BDAF2EAE56A6CA9930290F9973E3BDD8197896D1054AE89F7C9A79D623E1` and contains no PDB files. It is not deployed. Remaining release gates are still open.

## Website Beta candidate publication · 2026-12-01

- Published the static 0.5.0 Beta candidate at `/srv/astatradon/releases/site-20261201-overhaul-pdbclean-r1`; the public download manifest and 12 chunks point to the verified Desktop archive. External HTTPS returned 200 for the homepage, Workspace, Control Center, release manifest, API health endpoint, and every chunk URL.
- Created and verified a root-only active-site backup at `/root/astatradon-site-update-20261201-pdbclean` before the switch. API remains `api-20261130-0483g`; Nginx configuration, environment, and PostgreSQL were not modified.
- The first upload to `/tmp` exhausted its tmpfs; kernel logs show OOM kills including Nginx. Removed the known partial upload, transferred to the disk-backed release directory, passed `nginx -t`, and restored Nginx. Do not use tmpfs for large release archives on this 843 MiB host.
- GitHub PR #3 merged as `58bf9623bd3fd6270e0b6c9613ad2b03abfb8eb0`. Production website source is deployed; exhaustive signed-in API compatibility and visual acceptance remain open, so this is not a completed 0.5.0 release.
## Resume · 2026-12-01 · Web password reset usability

- Updated the public reset page to match the API's 8–256 UTF-16 code-unit password rule and added accessible show/hide plus local length guidance. Node syntax check passes; the production form was not submitted.
- Website ZIP SHA-256: 65D1230CD8F9065F52624DCC65C9848CD03FC61ACC2F3B68CCB77F55D3F1405F; its 8-part manifest still matches the unchanged Desktop archive `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303`.
- Published to `/srv/astatradon/releases/site-20261201-reset-pass-ui-r1/root`; HTTPS returned 200 for the reset page/script, homepage, manifest, and API health. Root-only backup: `/root/astatradon-site-update-20261201-reset-pass-ui`. GitHub PRs #6 and #7 merged; PR #8 publication record merged as `3ff8288953807b0808bce3f12c81a44d3ae40d62`. API release, database, Nginx configuration, and production environment were not changed.
- Full 0.5.0 audit and acceptance remain open.

## 2026-12-01 · Gateway r13 publication

- Rebuilt portable Desktop with Launcher `overhaul-20261201-r13`; SHA-256 `C5B62F035ED7B3B7FDC4D70FA06A3EF446D872DE9BA85512C0CFDDCD2AF07D03` (149,006,436 bytes). The packaged sign-in and registration screens were visually inspected; password visibility controls are present.
- Rebuilt the Website candidate: 69 files, SHA-256 `B424C65181F6840DAFC20402292A99D2DB21F89176CB542581BE5DB966767DC1`, 12 chunks matching the Desktop size and hash.
- Published `/srv/astatradon/releases/site-20261201-gateway-r13/root` after validating the backup and all 69 file hashes. Backup: `/srv/astatradon/backups/site-deploy-20261201-gateway-r13`.
- Public HTTPS checks passed for core pages, localization assets, release manifest, health endpoint, and all 12 parts. Production API, Nginx, environment, and PostgreSQL were not changed. Full audit and release acceptance remain open.

- Server preparation archive `AstatRadon-Server-Release-0.5.0-gateway-r13-preparation.zip` SHA-256 `102A0E15806FEB7D28C093794CD6C83CE416011010F35C2AC661DA8B795D34E8`; manifest hashes match all 58 API and 69 Website files, with no PDB/secret entries.

- Updated /confirm to use a same-origin deferred confirm.js, included it in API output and the static site, and added isolated integration assertions for HTTP delivery, script type, absence of inline code and source parity. Release solution build succeeded with 0 warnings/errors. The suite passed these assertions and all earlier checks before a public RIPEstat ASN call returned HTTP 504, so that run is incomplete. Website candidate SHA-256 ACBC24CB50D8D1E251A59FDAB91552404F416E0E1695F2F7ED25BE3FE69A70FF (70 files) is active at /srv/astatradon/releases/site-20261201-confirm-r1/root; recovery snapshot with verified checksums is /srv/astatradon/backups/site-deploy-20261201-confirm-r1. Public /confirm.js, release manifest and API health were verified. API binary/config/database were not changed.

- Hardened `scripts/Test-CommunityApi.ps1` against transient public-provider failures: successful 200 responses are contract-checked; upstream 429/502/503/504 responses are explicitly reported as degraded without fabricated payloads. The full isolated Community API/PostgreSQL run passed (exit 0), including confirmation page, 42 admin routes, 20 account routes, ownership, MFA, Device Trust and live RIPE IP/ASN/RDAP checks. Post-run SQL confirmed zero `nexustest_`/`nexusother_` accounts and zero fixture Dispatch announcements. GitHub PR #21 includes this harness update. The wider UI/security/TPM/release acceptance gates remain open.
- Runtime visual review of the packaged Desktop Gateway r13 at 1920×1080 confirmed the Russian sign-in, registration and recovery screens render within the viewport with password visibility controls and the expected navigation. No credentials were entered and no account action was submitted. This is a targeted Gateway check only; signed-in pages and multi-DPI/window-resize coverage remain open.

## Candidate verification · 2026-12-01 · overhaul64

- Rebuilt the full solution in Release: 0 warnings, 0 errors. Desktop smoke suite passed, including auth defaults, Device Trust protected save/load/revoke, role-capability navigation, profile links/badges, local Evidence Vault integrity, and non-destructive SQLite backup merge. Launcher `--inspect` exited 0.
- Packaged Desktop with Launcher `overhaul-20261201-r13`: `artifacts/AstatRadon-0.5.0-win-x64-overhaul64.zip`, 149,006,429 bytes, SHA-256 `C240E12929F9B87A459ABBD438A903D5CAD8D423079A09B7EE3F14C378DA9C21`.
- Built a matching 0.5.0 Website candidate at `artifacts/AstatRadon-Website-0.5.0-overhaul64-candidate.zip`, SHA-256 `036A2798742F3E603B87B4A534BF5D14B31124E55E7D168357FC63CCFC5A1D17`. Its 12 download parts total 149,006,429 bytes and match the Desktop manifest SHA-256. All five website behavior checks and Node syntax checks across 23 JavaScript files passed.
- Published the updated API source for `linux-x64` and assembled a paired, non-production server preparation archive: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul64-preparation.zip`, SHA-256 `75604478B4888C6AA043DCA91CD13AB92A776EC9A17F8EF5AC1DA9CE737B7E64`. Its 61 API and 70 Website file hashes/sizes match the generated manifest, the Desktop and Website archive checksums match, and the archive contains no PDB or secret-looking entries. Production was not contacted.
- Read-only public checks confirmed the currently active website still serves HTTP 200 for `/`, `/workspace/`, `/control/`, `/download/release.json`, `/api/health`, and `/confirm.js`; active release is `0.5.0-confirm-r1`. The new candidate is not yet published. It contains source additions that have only local behavior checks; production compatibility should be rechecked before activating it. API, production environment, Nginx, and PostgreSQL were not changed.
- The user confirmed the VPS host-key fingerprint and said the private key file is available; its local path has not yet been provided. Multi-DPI visual review, signed-in view coverage, exhaustive authorization review, hardware TPM validation, production MFA-key backup/restore, and final 0.5.0 acceptance remain open.
- Workspace Certificate Intelligence compatibility follow-up · 2026-12-02: the active public API returns HTTP 405 for certificate-search JSON POST and accepts same-origin legacy GET. Both Workspace and public Tools now use GET only after a 405 from the same API; the Workspace handler is wired to the existing catalog item. A mocked routing regression check, all five Website behavior checks, and JavaScript syntax checks pass. The candidate `AstatRadon-Website-0.5.0-cert405-r1-candidate.zip` is 148,449,765 bytes with SHA-256 `9A19F3EEB4322EEEC50271FE3061601A60D1CCCEEE8AC6326B5EAF53BC514653`; its twelve Desktop chunks match the existing 149,006,429-byte overhaul64 package. Production deployment is pending key-path/SSH availability and final compatibility/recovery verification.

## 2026-12-01 · Nonlinear rank progression candidate

- Replaced linear 100-XP levels with server-authoritative nonlinear thresholds (each level step costs 25 XP more than the prior step) and defined all twelve ASTAT ranks. Existing XP balances are preserved; rank labels are localized in Desktop and Website.
- Full Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, Website localization, and the isolated Community API/PostgreSQL integration suite passed. The integration suite confirmed 64 unique achievements and public/private progression parity.
- Desktop candidate `AstatRadon-0.5.0-win-x64-ranks-r1.zip`: 149,006,730 bytes, SHA-256 `82D94BBBD7A9EEF34F418E3F147BEE0D902D7A179A4EA0E14333621A7C119902`.
- Website candidate `AstatRadon-Website-0.5.0-ranks-r2-candidate.zip`: 148,450,017 bytes, SHA-256 `8854488BAB8BC8DC4D8E9A2FEE6DA0CBB315B485A3E03FD5E819320BB7687482`. Its 12 chunks sum to the Desktop archive size and match its SHA-256.
- Candidate artifacts only. Production site/API were not changed; audit and release acceptance remain open.

## CISA KEV catalog cache · 2026-12-02

- The API now keeps one 15-minute normalized CISA KEV catalog cache instead of fetching the full feed for every unique search query. Only bounded fields needed by the client are retained, and filtered query responses are not separately cached.
- ServerChecks validates normalization, newest-first ordering, and case-insensitive filtering using local sample data. The focused run and `git diff --check` pass. This API change is a candidate only; production API was not modified.

## 2026-12-04 · Security verification follow-up

- Added live integration coverage for the capability flags of all 19 seeded roles, comparing profile output with the server role catalog and confirming that assigning the `Owner` label without the configured Owner UUID grants no capability. The full isolated Community API suite passed; generated test accounts, announcements, and custom roles were absent afterward, and test services were stopped.
- A NuGet advisory scan across all eight solution projects found no vulnerable packages in the current restored assets. Broader security and 0.5.0 acceptance gates remain open.

## 2026-12-04 · Local acceptance and production availability recheck

- Re-ran `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj --no-restore` on Windows. All emitted smoke assertions passed, including Device Trust opt-in, DPAPI protected credential save/load/signing/revoke, and non-destructive local data restore. The available TPM path was not exercised; this host used the documented software fallback.
- Read-only production check: `https://astatradon.online/` returns HTTP 200; `https://astatradon.online/api/health` still returns HTTP 502. No production service, database, or files were changed. Publishing the candidate remains blocked until API service/host capacity is restored and release verification is completed.
- No new source changes were made in this checkpoint. The working tree includes unrelated recovery, release-note, and generated/site edits; these were left untouched.

## 2026-12-04 · Nexus message reactions

- Added a fixed six-emoji reaction set with one reaction per user/emoji, aggregate counts and viewer-specific selected state. The API locks the target message, verifies current channel read access, toggles the actor's row transactionally, and publishes the change through the existing Nexus event stream. Message history includes reaction summaries.
- Desktop and both Workspace web clients render accessible reaction controls and use the shared authenticated endpoint. A regression test covers both web clients, the allowlist, server authorization, aggregation, and schema uniqueness. `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings/errors; ServerChecks passed; all 12 Website tests and the Desktop Smoke suite passed. JavaScript and integration-script syntax checks passed.
- Candidate Desktop r9b: `artifacts/AstatRadon-0.5.0-overhaul-20261204-r9b-win-x64.zip`, 149,010,657 bytes, SHA-256 `76DB21FDE40D5876918B5771F630398AE713184F0BC7DFD9E8AC0D3B758B1A6C`. Website r13 candidate: 148,457,731 bytes, SHA-256 `29227E1AE504660F014D465626ED0E71E5FFE647F78D2F89A25E289686C253C6`, with 12 chunks generated from the matching Desktop archive. Server preparation r13: 208,164,841 bytes, SHA-256 `F10E73448B80037E3DE133A08EC7084D505570295B4D5B26E16D8370B45081B4`; its manifest contains 389 API and 70 Website file records and `secretsIncluded=false`.
- Visual launch of the packaged Desktop candidate reached the Russian ASTAT Gateway and showed the API-unavailable state. No account credentials were entered. Nexus interaction could not be visually exercised without signing in. The full Community API/PostgreSQL integration test was not run because this checkout has no isolated PostgreSQL service configuration; the added integration assertions were syntax-checked only.
- Production was not changed. The public homepage remains HTTP 200 while `/api/health` returns HTTP 502, so the new candidate is not yet publishable.

## Candidate refresh · Nexus search reaction parity · 2026-12-04

- Message search now returns the same reaction counts and viewer-selected state as channel history. Desktop refreshes the active query after a reaction, and clears stored query state when channel or role filters change.
- Refreshed candidates: Desktop `AstatRadon-0.5.0-overhaul-20261204-r9c-win-x64.zip` (149,010,736 bytes; SHA-256 `784C1A0ABCC026CB530C7AB5914ADE57B98C4A6EE6EB196F989B6014448CEE49`); Website `AstatRadon-Website-0.5.0-overhaul-20261204-r14-candidate.zip` (148,457,936 bytes; SHA-256 `9F73397AB9102BED271926CE3E353187A0879D3A5CDA790CA7B1E9FF56D484F6`); Server preparation `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r14-reactions-preparation.zip` (208,165,686 bytes; SHA-256 `A93185C490B441CED56E69362E6D27CB1A0A273659A02C76D39CC4576E97A588`). Website's 12 download chunks reconstruct the matching Desktop SHA-256 exactly. Server bundle manifest lists 389 API and 70 site files with `secretsIncluded=false`; forbidden-file inspection passed.
- Release build passed with 0 warnings/errors; all 12 Website tests, ServerChecks (including reaction route fail-closed behavior with no DB), and Desktop Smoke passed. The full `Test-CommunityApi.ps1` suite also passed against the isolated UTF-8 PostgreSQL cluster on loopback port 55435, including reaction allowlist, aggregation across accounts, per-viewer state, channel history, search parity, and toggle removal. The test service was stopped; generated fixture account, Dispatch, and message counts were each zero afterward.
- No production change was made. Public homepage is HTTP 200; API health remains HTTP 502.

## 2026-12-05 · MFA key loss and restore integration coverage

- Extended `scripts/Test-CommunityApi.ps1` to restart the isolated API after a confirmed MFA enrollment with the encryption key removed, require HTTP 503 for new enrollment and TOTP login, assert both probes leave database state unchanged, then restore the original key, restart again, and require successful TOTP login against the persisted encrypted secret.
- PowerShell parser validation and `git diff --check` passed. The full Community API integration suite completed with exit code 0 on isolated API port 17050 and loopback PostgreSQL port 55436, with Mailpit bound to loopback. The missing-key enrollment/login checks returned 503, wrote no pending enrollment or session, and the original key restored TOTP login after API restart. Post-run SQL found zero generated fixture accounts, Dispatch announcements, or custom roles; PostgreSQL and Mailpit were stopped. Production was not touched.
# 2026-12-05 · Reduced motion accessibility

- Extended `prefers-reduced-motion` support across the public site, Control Center, and Community workspace, including the API-served CSS copies. Repeated animation is limited, transitions are minimized, and smooth scrolling is disabled when requested by the OS/browser.
- Added `tests/Website/test-reduced-motion.cjs`; all 15 Website regression scripts and `git diff --check` pass. Published as `site-20261205-reduced-motion-r1` after a root-only backup of the prior three CSS assets. Live checks passed for the homepage, Control Center, Community workspace, all changed CSS, and API health. The old release remains the rollback target. This does not close visual/DPI review or overall release acceptance.
- Website candidate: 148,471,523 bytes; SHA-256 `11D40A02580D1E1A87760396AEE8283987D5FBAF255F1FEE5153B1E3991CD761`.
- Its 12 download parts reconstruct Desktop r8 exactly: 149,021,466 bytes and SHA-256 `5B945901983C24FE008DF2AFC964EAAD5578BEEA69D745FA8C1A2577D802CCE8`.
- Added a Desktop Smoke regression check that the Gateway reduced-motion checkbox restores/saves its local preference and stops the animation timer. The full Smoke suite passed; this verifies source wiring, not a visual run.

# 2026-12-05 · Mobile homepage overflow

- Fixed the localized homepage hero at widths up to 630 px: grid columns can shrink, Russian headline sizing adapts to viewport width, supporting copy wraps, and hero actions wrap instead of being clipped. All header links remain available.
- Headless browser review at 320, 360, 375, 390, 430, and 630 px confirmed document width equals viewport width and the hero content fits. The 390×844 screenshot shows the complete Russian headline and both actions.
- All 15 Website regression scripts and `git diff --check` pass. Published the CSS-only change as `/srv/astatradon/releases/site-20261205-mobile-layout-r1/root` after creating root-only snapshot `/srv/astatradon/backups/site-mobile-layout-20261205-r1`. The snapshot records the prior CSS, active target, site-file hashes, and Nginx configuration hash; the previous release remains at `/srv/astatradon/current.rollback-mobile-layout-r1`.
- The new 70-file release preserves every non-CSS file hash. `nginx -t` passed; no reload was needed. Public `/`, `/workspace/`, `/control/`, `/style.css`, `/workspace/workspace.css`, `/download/release.json`, and `/api/health` return HTTP 200; API health is `ready`. Live CSS SHA-256 is `081f2429b07e364939936c1eddc3072b369ad512c222cc820390052d41d9d60e`. The release manifest/catalog, API, database, and accounts were unchanged.
- With browser cache disabled, the live page was rechecked at widths 320, 360, 375, 390, 430, and 630 px. Document width matched viewport at each width; the full hero and actions fit. The 390×844 review screenshot is in the isolated QA folder `A:\AstatRadon-TestLab\visualqa-20261205`.

# 2026-12-05 · Arsenal and Intelligence mobile layouts

- Corrected narrow-screen grid sizing for Arsenal controls so long native option labels and input content cannot expand the page. Intelligence IOC filters now stack within the available width; the map viewport drops its desktop minimum height on mobile so its existing 1200:560 aspect ratio determines its width without cropping.
- Source CSS browser review at 320, 360, 375, 390, and 430 px confirmed document width equals viewport width and all form controls remain inside the page. The 390×844 screenshots are in the isolated QA folder `A:\AstatRadon-TestLab\visualqa-20261205`.
- Added `tests/Website/test-mobile-layout.cjs`. All 16 Website regression scripts, both affected JavaScript syntax checks, and `git diff --check` pass.
- Published as `/srv/astatradon/releases/site-20261205-mobile-tools-map-r1/root` after creating root-only snapshot `/srv/astatradon/backups/site-mobile-tools-map-20261205-r1`. The snapshot preserves both old CSS files, the previous target, a full site-file hash list, and the Nginx configuration hash. The preceding immutable release remains at `/srv/astatradon/current.rollback-mobile-tools-map-r1`.
- The 70-file release preserves all non-CSS hashes. `nginx -t` passed and no reload was needed. `/tools/`, `/intelligence/`, both stylesheets, `/`, `/workspace/`, `/control/`, `/download/release.json`, and `/api/health` return HTTP 200; API health remains `ready`. Live stylesheet hashes are `791415e02f1cef238ee5a3b7d8f631f38cf3b527fd7e6b7185dbd5e0c167c383` (Arsenal) and `7a22cec5e378856d9a04dd8d863d298f67a388b8f0d917bc8b2bd14c2378b6c3` (Intelligence). API, PostgreSQL, account data, Nginx configuration, and the release catalog were unchanged.
- With browser cache disabled, live Chromium review at 320, 360, 375, 390, and 430 px confirmed viewport and document widths match on both pages. The 390×844 screenshots are in `A:\AstatRadon-TestLab\visualqa-20261205`.

# 2026-12-05 · Arsenal tool availability and guidance

- Fixed the Website Arsenal catalog so tools with implemented handlers are launchable, and removed the obsolete duplicate dispatcher. Certificate Intelligence is now marked available to match its existing API-backed route.
- Added concise Russian input, output, limits, network/API, and privacy guidance for each of the 32 implemented tools. Public certificate results are explicitly identified as third-party public data; local checks are described as local processing.
- The 16 Website regression scripts pass, all 23 Website JavaScript files pass `node --check`, Workspace source copies match, and `git diff --check` passes. The source candidate ZIP is 148,476,727 bytes (SHA-256 `3343FCFD3092B605D34ED340237A40F75C050FAA872F4A6C8CFD1970BFA401A8`). Its bundled Desktop r10 split parts reconstruct to 149,021,882 bytes (SHA-256 `2a2857b9424b5b8d95a2b30ef5e50a5b4f62888944339cc4bc07280921f030a5`).
- Published the Website Workspace change to `/srv/astatradon/releases/site-20261205-arsenal-guidance-r1/root`. Before activation, a root-only recovery snapshot was created at `/srv/astatradon/backups/site-arsenal-guidance-20261205-r1`, preserving prior Workspace files, prior release target, and Nginx configuration hash. Previous active release remains available at `/srv/astatradon/current.rollback-mobile-layout-r1`.
- `nginx -t` passed. Production Workspace script and HTML SHA-256 values are `e0b1985e17e9c39bf3883afc20ef85e9011709b74fcc871913444ddc89e97937` and `7f4eb5fdc4d5eaad5c201d5e802708ab5496cad48ad75a51caf6240a804d4bcb`; the live script endpoint returned the same script hash and cache key `20261205-arsenal-guidance-r1`. Homepage and API health returned HTTP 200; API health reports `ready`. No API binary, PostgreSQL, account data, Nginx configuration, or release catalog was changed. VPS free space after activation was about 318 MiB.

# 2026-12-05 · Desktop global search navigation

- The Desktop global search now includes only visible navigation entries and opens the selected section directly. Administrative destinations hidden by server-derived capabilities are excluded from results. Existing authorized Forum, Nexus, Dispatch, Academy and local-note sources remain.
- Release solution build: 0 warnings, 0 errors. Desktop Smoke passed with the updated global-search access-visibility assertion.
- Portable Desktop r11: 149,022,394 bytes, SHA-256 `00D8DBF294F06B6610E8BA23EBE56BE4A7BF26D64E93A3F379AAB4BEE3AF17B6`. Packaged launcher inspection exited 0 and reported installed dependencies plus reachable HTTPS health.
- Paired Website r12 candidate: SHA-256 `F4DAE60F64B66491890C2774871E078C107CE99F34DEBA5784CF8F789427C57B`. All 12 package parts reconstruct the Desktop r11 archive with matching size and hash. No website source changed; the live site already contains the latest website-side update.
- This is a local release candidate. Production release metadata remains fail-closed while API catalog and Website manifest disagree; no production API, database, release metadata or user data changed.

# 2026-12-05 · Production availability and release metadata recheck

- Live HTTPS checks returned 200 for `/`, `/workspace/`, `/control/`, `/academy/catalog`, `/releases`, `/download/release.json`, and `/api/health`. API health reports `ready` with build hash `91115DCD613DD163096E143FCA468E9F9DB4D8C34F83B898C6A9A477A9E70BB3`. The public Academy catalog response does not contain the private `correct` field.
- The release endpoints remain inconsistent: `/releases` advertises Beta `0.4.83`, while `/download/release.json` advertises `0.5.0` Desktop r10e (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). New release publication remains blocked until the catalog is reconciled with a fully accepted paired release.
- The pinned PuTTY SSH read-only check verified that all five specifically approved staging directories (`release-0.4.83-20261130b/c/e/f/g`) are absent, so no deletion was performed. Active site target is `/srv/astatradon/releases/site-20261205-arsenal-guidance-r1/root`; VPS root has 318 MiB free (97% used). No other directories were touched, and production services, files, database, and release metadata were not changed. Interactive Windows UI review remains unavailable in this session (computer-use helper startup returned OS error 267).
- An unauthenticated, empty-body `POST /support/tickets/1/reopen` returned 404, confirming the live API does not expose the new ticket-reopen route. The paired website change must not be published by itself; the server candidate still needs the isolated integration suite, which is not available in this checkout because its PostgreSQL binaries/credentials are absent and no local PostgreSQL test listener is running.

# 2026-12-05 · Support ticket rating integration checkpoint

- Added owner-only 1–5 satisfaction ratings for resolved/closed support tickets across API, Desktop, and Website. The database migration is additive and nullable; invalid values, open-ticket ratings, and cross-account attempts have explicit responses.
- Provisioned a temporary PostgreSQL 16.16 test cluster entirely under `A:\AstatRadon-TestLab` using the official EDB portable binary archive. Its SHA-256 matched the published checksum. The complete Community API integration script passed, including anonymous, status, range, owner, foreign-account, update, and persistence cases for the new rating route, along with existing API/MFA/Device Trust/access-control scenarios. Test fixtures are removed by the script; the local database was used, never production.
- Full Release solution build, Desktop Smoke, ServerChecks, Website behavior/syntax checks, and PowerShell parsing passed. Database-backed integration has now run; the earlier note saying local PostgreSQL was unavailable is superseded by this checkpoint.
- The five exact staging directory names previously approved for cleanup were checked again and are absent; no deletion was performed. Production was not changed. The new API route is not yet deployed, release catalog and package metadata still disagree, the VPS root has limited free space, and the production MFA-key recovery gate remains open. Therefore the matching Website UI remains candidate-only.

# 2026-12-05 · Support-rating release preparation

- Prepared a paired Desktop, Website, and Linux x64 API candidate. Desktop ZIP SHA-256 is `D95CE4F98A6A0E17E9B5A0EBE877CD4BFF2863AE48DAE664FBC2C03FDC5CAFFC`; Website ZIP SHA-256 is `E5CDD49A15751FD3593E6C572E95EAC01B81B6D85BCDC79B4F2CCBE74C0596FB`; server preparation SHA-256 is `97203909ADC8D3D2780443942609AEEC79096CD3D052F915AAFF46F3C7DD8542`. The website's 12 parts reproduce Desktop exactly. Server manifest verification found 60 API and 70 Website files with zero mismatches; no PDB or secret-looking entries were packaged.
- The signed-in Desktop UI was not visually reviewed. The Windows computer-use helper was available in the skill bundle but was not used for executable interaction in this checkpoint. API/database behavioral tests and headless package/source checks passed.
- Production API and Website were not switched. Live API route compatibility, production key backup/restore, disk-capacity recovery, release-catalog reconciliation, exhaustive authorization review, TPM hardware validation, and broad visual/DPI review remain open.
# 2026-12-05 · Desktop notification polling preference

- The Desktop Notifications settings category now persists whether to poll the unread login counter every 30 seconds. Turning polling off clears the displayed counter; the login history remains available by manual action. In-flight polling responses are ignored after disabling the preference.
- A source-guard regression assertion covers preference persistence, timer gating, and the continued manual-history path. This is a Desktop-only update; it does not change the Website or production deployment state.
- Rebuilt the portable Desktop r13 candidate at `artifacts/AstatRadon-0.5.0-overhaul-20261205-r13-notifications-win-x64.zip` (149,025,816 bytes; SHA-256 `2C1573DD3EF3C24371AAAA4B485B5F9091D1F360C78BC0E4980380629658B5A6`) and Website r13 candidate at `artifacts/AstatRadon-Website-0.5.0-r13-notifications-candidate.zip` (SHA-256 `2778A108F891DFEB52D518330CBCFCA09B496BD76D360903787B55065DFE529D`). Independently reconstructed all 12 Website package chunks and confirmed they match the Desktop archive size and hash.
- Verification: full Release solution build succeeded with 0 warnings/errors; Desktop Smoke passed; all 18 Website regression scripts passed and all 23 Website JavaScript files passed `node --check`. Public homepage and Workspace returned HTTP 200, `/api/health` returned `ready`, and empty-body `/auth/login` returned 401. The screenshot's transient 502 did not reproduce. No production files were changed; the active release catalogs remain inconsistent (API 0.4.83 versus package manifest 0.5.0), so this paired candidate was not activated.
- Opened the packaged Gateway in `--gateway-only` mode and visually reviewed it at 1920×1080. The sign-in card, email/password/MFA fields and actions fit in the viewport; no credentials were entered. The local Gateway log records HTTP 502 on three login attempts at 2026-12-04 21:59 UTC and HTTP 401 at 22:12 UTC, supporting a temporary upstream failure that had recovered by the later request. This does not complete the required multi-resolution/multi-DPI review.

## 2026-12-05 · Configured Owner authorization success path

- Extended the Community API authorization harness to cover the configured Owner success case after its unconfigured-Owner deny matrix. The harness restarts its isolated API so startup owner discovery sees the confirmed fixture account, asserts server-derived Owner capabilities, then restores the account to Member and restarts again before the rest of the suite.
- State-neutral positive probes verify the Owner reaches incident validation (invalid fixture receives HTTP 400 without insertion) and can save the exact current platform settings (HTTP 204 no-op, with values checked afterward).
- PowerShell parsing and the complete isolated Community API/PostgreSQL run passed. The generated fixture account and invalid incident counts were both zero; the API exited during test cleanup and the temporary PostgreSQL 16.16 and Mailpit processes were stopped. No Website source, production service, or production data changed.

## 2026-12-05 · Gateway window title

- Live inspection of the existing packaged Gateway found its window title remained `AstatRadon · Загрузка` after the sign-in screen was ready. `ShowGateway` now sets `AstatRadon · ASTAT Gateway`, with a Desktop Smoke guard for the transition.
- The full Release solution build passed with 0 warnings/errors, Desktop Smoke passed, and the launcher `--inspect` build completed. The r19 packaged Gateway was opened in diagnostic mode and visually checked at 1920×1080; the updated window title was observed, the sign-in form fit, and no credentials were entered. Broader window sizes and DPI scales remain unverified.
- Desktop r19 SHA-256: `03EB21F9AF43099E2E5103D70206582E386312967BEE30D84DA37C5E72B8E96B`. Paired Website candidate SHA-256: `769C81E00D51CE0322FB51512BB839AF69E36C08A442D40351DB276CF0A7A7C0`. Its 12 download parts reconstruct the exact 149,034,270-byte Desktop archive. Candidate only: production was not changed while API and Website release metadata remain inconsistent.

## Workspace dashboard widgets · 2026-12-05

- Desktop Overview now provides separately configurable widgets for account, rank/XP, recent achievements, local investigation count, active local cases, recent/favorite Arsenal tools, recent news, forum topics, login-security notifications, public Stable update status, and API status. The dashboard keeps greeting, navigation shortcuts, and Academy quick access visible. Settings persist to local SQLite under `ui:overview-widgets`; missing, malformed, or unreadable preferences default to every widget visible. Data uses existing local settings and authorized/public APIs; hidden data widgets skip their requests.
- Login notifications show the unread successful-login count and open the existing account-scoped history. Guest mode explains that sign-in is required. With auto-refresh disabled, the widget states that clearly and keeps manual history available.
- The update widget reads the public API catalogue and reports Stable availability, current Stable status, no published Stable entry, or a failed check. It does not label a Beta-only catalogue entry as an available Stable update.
- Desktop Smoke passed with guards for persisted configuration, local active cases, Arsenal recent/favorites, release status, and login-history navigation. Desktop Release build completed with 0 warnings and 0 errors.
- Portable Desktop r27: 149,048,727 bytes, SHA-256 `D3CA6918169C03EB9BB80594A02097047A5962055B444DD1753EB98A64E42762`. Paired website candidate SHA-256 `CE578CCB5D433CF6A0A78E302112F932953633909B4026C4EF9C0AE1912BA8BC`; streamed all 12 package parts and confirmed their combined size/hash exactly matches the archive manifest.
- Production was not changed. The live API is ready, but `/releases` advertises Beta 0.4.83 while the website manifest serves 0.5.0 r10e. Only 118,222,848 bytes are free on the VPS root; `df` and `lsblk` show no separate release volume. The 149,048,727-byte package cannot be staged there without reclaiming capacity. The current running Desktop window is r21 at Gateway; no credentials were entered, so r27's authenticated dashboard has not been visually inspected.

## Workspace Case Manager and Research Notes · 2026-12-05

- Replaced the web Arsenal's placeholder text dump for `Case Manager` and `Research Notes` with structured browser-local records. Cases support edits and open/paused/closed status; notes support edits and optional case linkage. Confirmed case deletion detaches its notes rather than deleting them.
- Extended the existing `astat.local.investigations.v1` store additively. Older v1 records and backups without the case/note collections remain readable/importable. Backup import validates bounded values and merges by ID without overwriting existing entries. The API-served `wwwroot` mirror is byte-identical to the Website scripts.
- All 19 Website regression scripts passed; 23 Website JavaScript files passed syntax validation; `git diff --check` passed. Paired Website candidate r1 hash is `D0DF91E24F2D1E3124286C39B5524A55FD76F7AC45B33AB95990ABE559554D3D`; its 12 package parts reproduce Desktop r27 exactly.
- Commit `7cac27d431fff42ff45c4dc5cf47e8c254ded466` is pushed to the GitHub feature branch. Main Website Workspace is now published as `site-20261205-case-manager-r1` with an atomic symlink switch and a verified root-only backup. Homepage, Workspace, both versioned scripts, release manifest and API health all returned HTTP 200; API reported `ready`. Prior site remains available as rollback. Release manifest and Desktop package were not changed.
- Remaining release gates are unchanged: full 0.5.0 acceptance and signed-in UI/DPI review; no production Desktop archive activation was attempted.

### Workspace local storage privacy disclosure · 2026-12-05

- Added a direct warning that browser-local records and JSON exports are not encrypted and users should not store secrets there. The UI test requires this disclosure. All 19 Website regression scripts and 23 JavaScript syntax checks passed.
- GitHub commit `4211285` is pushed. The main website is on `site-20261205-case-manager-r2`; previous site r1 remains as rollback, and a verified root-only snapshot of the two changed files is retained. The public homepage, Workspace, updated UI script, release manifest and API health all returned HTTP 200; API reports `ready`. No release catalog, archive, API binary, database or account record changed.
- Website candidate r2 SHA-256: `4AFA74493B49CC4B24FD823B372B3DC50DFD9F7A9D780E3CBE5E72B0CBD30C77`.

## Trusted-device and password-reset security follow-up · 2026-12-05

- Strict-IP trusted-device checks now read PostgreSQL `inet` values with `host()` so `IPAddress.TryParse` receives a canonical address. The isolated integration flow proves a changed address is denied, the original address can authenticate again, and explicit revocation ends the resulting session.
- Successful email-based password reset now revokes all active trusted devices and sessions in the same PostgreSQL transaction as the password update. The API integration test checks the previous session and trust token fail, the device row remains as revoked audit history, and a fresh login with the new password succeeds.
- Corrected the test harness to use an explicit IPv4 loopback endpoint and a distinct one-time recovery code for each MFA operation.
- Verification: full Release solution build succeeded with 0 warnings/errors; full `scripts/Test-CommunityApi.ps1` passed against an isolated PostgreSQL 16 cluster, including all 42 administrative route probes, 20 private-account route checks, trust-device lifecycle, account isolation, password reset and rate limiting. No production service or data changed.
- The source, regression test, and audit entries were committed to the GitHub feature branch as `2eed4d5`. The public Website is unchanged because that patch only changed API behavior; production API deployment remains gated on full 0.5.0 acceptance.
# 2026-12-05 · Russian public-intelligence validation messages

- Translated the shared API's malformed/oversized JSON and invalid public DNS domain errors for DNS, RIPE, RDAP, and certificate lookups. Existing HTTP status codes and JSON `message` field remain unchanged.
- API Release build passed with 0 warnings/errors. The full isolated Community API/PostgreSQL suite passed; the two new assertions verify malformed JSON and invalid-domain error text in Russian.
- This improves shared Desktop/Web error copy but does not complete the specification's full localization audit. Production API deployment remains part of the unaccepted 0.5.0 release and is not claimed here.

## Gateway runtime inspection · 2026-12-05

- Read-only visual inspection of the currently running packaged Gateway (`r21`) at 1920×1080 confirmed the sign-in, registration, and password-recovery views render; registration shows password guidance and confirmation, and recovery shows reset/resend actions. The app was returned to the sign-in view. No credentials were entered, forms submitted, or account/local data changed.
- This does not verify the current `r27` candidate, smaller windows, DPI scaling, keyboard-only navigation, server responses, or an authenticated Workspace session. A signed-in UI review still requires the owner to sign in.
- `Get-Tpm` on the available Windows host reports `TpmPresent=False`; TPM-backed key signing cannot be runtime-verified on this machine. DPAPI/software-key fallback evidence remains as previously recorded. This hardware-specific acceptance item stays open.

### Website CTF catalog sync · 2026-12-05

- The public `academy/ctf.json` now exposes five challenge cards, matching the API's existing five server-verified challenge IDs. The two missing challenges were not submitted to the API until included in the live catalog; no API or user records changed.
- Deployed atomically with verified root-only backup `/srv/astatradon/backups/academy-ctf-r1-20261205`; remote backup checksum passed. Public HTTPS returned HTTP 200 with all five IDs; API health returned `ready`.
- Targeted `test-ctf-five-tiers.cjs` passed. Website suite result: 18/19; one unrelated pre-existing stale cache-key expectation in `test-arsenal-help.cjs` remains open.
- A no-credentials POST to the live `/academy/ctf/submit` endpoint returned HTTP 401, confirming that the production route exists and enforces authentication; the request created no progress.
- Read-only inspection of the active production API assembly confirmed that it contains all five public challenge IDs (`lab-base64-warmup`, `lab-auth-source`, `lab-evidence-sha256`, `lab-auth-pattern`, `lab-auth-timeline`), including both newly exposed cards. No credentials or answer submissions were used.

### Follow-up verification · 2026-12-05

- The stale assertion was replaced with a contract check for any non-empty Workspace cache-busting version. All 19 Website regression scripts now pass.
- Read-only SSH confirmed `/srv/astatradon/current` resolves to `site-20261205-case-manager-r2/root`; after the 3.6 KiB CTF file update, root free space was 106,692,608 bytes. The five previously approved staging copies remain absent.
- Read-only browser review of the live Academy at an approximately 1090×880 viewport showed the five CTF cards, Russian course catalog, and course lesson content; the course grid rendered in two columns. No answer was submitted or progress written. This is not a mobile-width or full-page visual audit.

### Website regression guard maintenance · 2026-12-05

- Removed the fixed historical Workspace cache key from the Arsenal test and retained the actual contract: the script URL must carry a cache-busting version. All 19 Website regression scripts now pass. No live assets changed.

## Production MFA state recheck · 2026-12-05

- Corrected the time-sensitive readiness picture with a read-only check over fingerprint-pinned SSH: the active API process now has `Security__TotpEncryptionKey`, and PostgreSQL `astatradon_accounts` contains `account_mfa` and `mfa_recovery_codes`. This supersedes the earlier same-day observation in this log that those items were absent; provisioning and migration happened afterward. No secret value was read or printed, and no production setting, service, or account data was changed in this recheck.
- The documented DPAPI-encrypted key backup exists on the local A: backup volume, and an earlier same-profile encrypt/decrypt round-trip is recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`. It remains profile-bound; independent recovery after loss of the Windows profile has not been demonstrated, so that release gate stays open.
- The five specifically approved legacy staging paths were absent on this recheck as well. Active targets resolve to `/srv/astatradon/releases/site-20261205-case-manager-r2/root` and `/opt/astatradon/releases/api-20261205-device-revoke`; API, Nginx, and PostgreSQL report active. No production files were deleted. Root filesystem free space was approximately 101.6 MiB, so candidate publication remains blocked on capacity and full release acceptance.

## Desktop r27 Gateway visual review · 2026-12-05

- Opened the current local Desktop r27 candidate and visually reviewed sign-in, registration, and password recovery at 1920×1080. All three screens fit the captured viewport without visible clipping; the Gateway showed the platform connection as confirmed. No credentials were entered and no forms were submitted.
- The candidate's window could not be resized through the available window controls, so smaller viewport, multi-DPI, keyboard-only, and authenticated-workspace reviews remain open. This is a focused Gateway visual check, not release acceptance.

### Gateway keyboard focus follow-up · 2026-12-05

- On r27, Tab and Shift+Tab visibly focus the sign-in, registration, and password-recovery buttons in order and in reverse. No form was submitted and no credentials were entered. This is a focused check of the Gateway action buttons, not a complete keyboard accessibility audit.
- The window did not expose a system resize menu to the available automation, so smaller-window and alternate-DPI review remain open.

## Release regression run · 2026-12-05

- `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings and 0 errors. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` completed successfully, and all 19 `tests/Website/test-*.cjs` scripts passed.
- The database-backed `scripts/Test-CommunityApi.ps1` suite was not run: this checkout has no `postgres`, `initdb`, `pg_ctl`, or `psql` executable, no local PostgreSQL service, and no isolated `.tools/services` database. Production was not used as a substitute.
- These results refresh focused regression evidence; they do not close the exhaustive authorization review, PostgreSQL end-to-end coverage, multi-DPI review, or release acceptance gates.

## Production Website asset parity · 2026-12-05

- Compared public `/workspace/`, its versioned `workspace.js`, and its versioned Russian localization bundle with the corresponding local server Website assets. All returned HTTP 200 and their decoded content matched exactly. The live Workspace already carries the current `20261205-api-errors-r1` cache keys, so no additional production upload was needed.
- The Release build also synchronized the API project's tracked Workspace HTML mirror to the canonical Website source; its only delta is the matching cache-busting references. Website regression tests pass. Production content was not modified.

## Full Community API/PostgreSQL integration · 2026-12-05

- Resolved the earlier test-environment gap using the preserved PostgreSQL 18.6 and Mailpit binaries under `A:\AstatRadon-LocalBackup-20261204\Recovery-Tools`; initialized a fresh UTF-8 test cluster at `A:\AstatRadon-CommunityApi-Test-20261205` and bound it only to `127.0.0.1:55439`. Mailpit was bound only to `127.0.0.1:11025/8025`; the API ran at `127.0.0.1:17043`. Production was not used.
- `scripts/Test-CommunityApi.ps1 -Port 17043 -PgPort 55439 -ServicesPath ... -PgDataDirectory ...` passed with exit code 0. This includes the 42-route administrative authorization matrix, private-route denial, 19-role capability/permission projection, ownership/IDOR checks, MFA enrollment/login/replay and fail-closed key behavior, trusted-device/session lifecycle, support/forum/community, profile privacy/media, Academy/CTF/rank, rate limits, and bounded public intelligence routes.
- Post-run PostgreSQL counts were zero for generated test accounts, Dispatch ownership announcements, and custom roles. The API process ended; PostgreSQL and Mailpit were stopped, and listeners on the four test ports were verified closed. The stopped test cluster is retained on A: for reproducibility; the recovery backup directory was not modified.
- The earlier statement above that the suite could not run is superseded by this completed run. This closes the missing database-backed integration run for this checkout, while exhaustive manual authorization/security review and release acceptance remain open.

## Paired candidate refresh · r28 · 2026-12-06

- Rebuilt the portable Desktop package late on December 5 and verified the paired Website candidate on December 6. The Desktop archive is 149,048,753 bytes with SHA-256 `FF2393F7E3F7A38C6EA5FD9738F308358CA6319615F1C079CF16F295A88CF066`; the paired Website candidate is 148,507,143 bytes with SHA-256 `FB920E0F2E83422B993B50F75D40347CEBA322D6F900011469F7DD89CD301B35`.
- Independently concatenated the 12 Website package chunks as a stream; the reconstructed hash matches the Desktop archive and the release manifest. Desktop Smoke passed and all 19 Website regression scripts passed.
- A fresh fingerprint-pinned SSH check on December 6 confirmed the five approved staging-copy paths were absent. No production files were deleted.
- These are local candidates only. Production remains on its current paired state; its release catalog/API mismatch and limited root-disk capacity still prevent publishing 0.5.0. No production file or data was changed.

## Desktop r28 Gateway visual review · 2026-12-06

- Opened the newly built r28 candidate and visually checked sign-in, registration, and password recovery at the captured 1920×1080 viewport. Each form remained centered and fully visible, the API connection status was confirmed, and registration displayed its initial password-strength guidance before entry. No credentials were entered and no form was submitted.
- The captured app surface remained 1920×1080 after standard window-menu, keyboard-resize, and edge-drag attempts. Smaller-window and alternate-DPI behavior therefore remain unverified; this is a Gateway-only visual review, not overall release acceptance.

## Community route authorization inventory · 2026-12-06

- Extended `scripts/Test-CommunityApi.ps1` with anonymous 401 probes for all 33 authenticated Community feature endpoints and an explicit one-to-one classification check for all 69 routes declared by `CommunityEndpoints.cs` (admin, private account, authenticated feature, or public), including the new Owner release update route.
- The complete Community API integration suite passed against the isolated loopback PostgreSQL cluster on 55439 and disposable Mailpit on 11025. All route classifications and anonymous-denial probes passed; generated account fixtures were cleaned. Test services were stopped and their listeners closed. Production was not used.
- This closes the missing route-inventory and anonymous-access regression coverage for these declarations. It does not replace authenticated role/ownership testing of every route or independent production security review.

## Desktop window-size preference · 2026-12-06

- Desktop now saves a user's window width and height in device-independent pixels after resizing, with a debounce to avoid writing on every intermediate resize event. On startup it restores the size within the active monitor's work area, with minimum and maximum bounds. The user can disable this device-local preference in Settings → Appearance.
- `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings and 0 errors. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` both passed, including the new source guard for persisted units, resize debounce, active-display bounds, and the opt-out setting.
- The paired local Desktop candidate is `artifacts/AstatRadon-0.5.0-overhaul-20261206-r29-window-size-win-x64.zip` (149,051,121 bytes, SHA-256 `A2D159334C7C26398BBBBF4867E1BD731CB754E7FB0ACC9E7BA24691D31D951E`). Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r29-window-size-candidate.zip` is 148,511,123 bytes, SHA-256 `AE3ADC61CFB83EBF80FFA951DC1E2367C4D4A07A42C96471FE4EE9209A390656`; all 12 chunks were independently reconstructed and matched the Desktop archive's exact size and hash.
- A live read-only check found the public Website manifest and API release catalog still advertise r10e (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`), and the VPS root has 103,784,448 bytes free, less than the r29 archive alone. API, Nginx, and PostgreSQL are active. The paired release was not published.
- The change affects Desktop only. The r29 login screen launched and reported a confirmed platform connection, but the window stayed 1920×1080 through the available UI controls; smaller-window and alternate-DPI behavior remain unverified.

## Program route authorization inventory · 2026-12-06

- Extended `scripts/Test-CommunityApi.ps1` to map all 67 method/path combinations declared in `Program.cs` one-to-one to explicit authorization/public probes, alongside the 68 `CommunityEndpoints.cs` routes. `MapMethods` declarations expand once per HTTP verb. Added dedicated anonymous 401 probes for trusted-device challenge and login.
- The complete isolated Community API/PostgreSQL suite passed after the change, including the 33 Community anonymous-denial probes, 20 private-account probes, 42-route admin matrix, and the two trusted-device auth probes. Both the 68- and 67-route inventories reported exact one-to-one classification. PostgreSQL and Mailpit were loopback-only; production was not used.
- This improves route inventory and anonymous-access regression coverage. Authenticated role and ownership testing is not exhaustive for every `Program.cs` endpoint; independent security review and release acceptance remain open.

## TOTP transient-buffer hardening · 2026-12-06

- Cleared temporary cryptographic buffers in the server TOTP implementation and expanded local regression checks for encryption key validation, AES-GCM tamper detection, and recovery-code format. Focused server-check build succeeded (0 warnings/errors), and all ServerChecks passed.
- No production configuration or secret was accessed or changed. Independent recovery of the production MFA encryption key remains an open release gate.

## Public release-note copy audit · 2026-12-06

- A repository-wide user-facing copy search found one stale historical `CHANGELOG.md` bullet exposing internal Desktop source-reconstruction status. Replaced it with the user-facing Gateway capabilities while retaining the historical feature milestone. Expanded `tests/Website/test-public-development-disclosure.cjs` from four fixed sources to recursively inspect text assets in the complete Website source tree and Desktop source tree. The check passes across 107 files; internal recovery and provenance records remain untouched.

## Production capacity recheck · 2026-12-06

- Fingerprint-pinned, read-only SSH verified `/` has 96,624,640 bytes free; API, Nginx, and PostgreSQL are active. Nginx serves `/srv/astatradon/current`, currently pointing to `site-20261205-mobile-workspace-nav-r2`.
- The live `/download/release.json` remains on 0.5.0 Beta r10e (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`), while the local paired Desktop candidate is r29. The archive alone exceeds available root space; publication remains unsafe without more capacity and paired-candidate acceptance.
- The five previously approved staging paths remain absent. Other old release and backup directories exist, but no additional production files were removed because they are outside that specific authorization.

## Desktop keyboard and assistive-technology access · 2026-12-06

- The common WinUI button factory now explicitly retains the system focus visual and exposes each action's Russian label through `AutomationProperties.Name`; a Desktop Smoke assertion guards both behaviors.
- The Desktop Release project and Smoke project each built with 0 warnings and 0 errors. The complete Smoke suite passed, including the new accessibility assertion. No website source, production state, or user data changed. The previous r29 Desktop archive predates this source change and must be rebuilt before release acceptance.
- Rebuilt the paired local candidates as r30. Desktop archive `artifacts/AstatRadon-0.5.0-overhaul-20261206-r30-accessibility-win-x64.zip`: 149,051,096 bytes, SHA-256 `C73F37B4F5F85DA53B2106895A23D6AC07FCCC6220C3CE75E53BC589DF56032D`. Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r30-accessibility-candidate.zip`: 148,511,132 bytes, SHA-256 `56DA3F62F5246486F8A279EB80304A3AE5ECA8D22E4038802D135C053F342DE1`. All 12 download parts independently reconstruct to the exact Desktop archive size and hash; all 23 packaged JavaScript files pass `node --check`; all Website regression scripts pass.
- The Website source itself did not change; its refreshed candidate carries the matching Desktop download archive. Production publication remains blocked by insufficient VPS capacity and the existing paired release gates.

## Custom-role priority regression · 2026-12-06

- Added an isolated integration assertion that an administrator cannot raise an existing custom role's priority. The complete Community API/PostgreSQL suite passed on the retained PostgreSQL 18.6 cluster bound to loopback; the attempted increase returned HTTP 400.
- Post-run checks found zero generated account, Dispatch, or custom-role fixtures. API, PostgreSQL, and Mailpit listeners were stopped. Production was not used.
- GitHub feature-branch commit: `d8b4950`.

## Server security and fail-closed regression recheck · 2026-12-06

- Re-ran `dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --no-restore`; all checks passed, including RFC 6238 TOTP vectors, the complete built-in role permission matrix, RDAP public-address and loopback-DNS protections, cryptographic key handling, client error mapping, and database-unavailable fail-closed behavior.
- A focused source review confirmed the RDAP registry client disables proxy, cookies, and redirects and connects only to vetted public addresses on HTTPS 443. Other public intelligence clients use fixed provider endpoints; URLhaus input is submitted as an IOC rather than fetched as an arbitrary server-side URL. This review is not a full penetration test.
- Fingerprint-pinned SSH reconfirmed all five previously approved staging paths are absent; no production removal was performed. The PPK file was used for authentication but its contents were not read or logged.
- No production website, API, database, or user data changed. Production deployment remains gated by paired-release acceptance, independent MFA key recovery, and sufficient staging headroom.

## Full solution and client regression run · 2026-12-06

- `dotnet build AstatRadon.sln -c Release --no-restore` passed for all projects with 0 warnings and 0 errors.
- All 19 `tests/Website/test-*.cjs` regressions passed. `AstatRadon.Smoke` passed its full Desktop suite, including opt-in/fresh-login behavior, portable release integrity, keyboard accessibility, window-size persistence, reduced motion, RBAC visibility, profile privacy, local investigation backup, and the enabled Arsenal tool catalog. `AstatRadon.ServerChecks` also passed in the same verification cycle.
- These checks establish current source/build/test health; they do not prove all display scales, production recovery, or complete cross-client behavior. The paired r30 candidate remains the latest packaged source; no product source changed in this verification cycle.

## Gateway keyboard runtime spot-check · 2026-12-06

- Opened the existing r29 Desktop Gateway at 1920×1080. The backend connection was confirmed, credential fields were empty, and a `Tab` key press showed the system focus outline. The UI Automation tree exposed Russian names for the sign-in, registration, recovery, password visibility, and submit controls. No credentials were entered and no form was submitted.
- Alt+Space did not expose window controls in this surface, so smaller-window, keyboard-only full-flow, and alternate-DPI behavior remain unverified. This check is against r29; r30 has the explicit common-button focus and automation-name changes, verified by compilation and Smoke.

## Desktop DPI-aware startup sizing · 2026-12-06

- Replaced the fixed 1440×920 pixel startup resize with a policy that treats preferred and remembered sizes as logical DIP, applies the current WinUI rasterization scale, and clamps to the active display work area. This preserves the intended logical size across DPI settings and prevents the initial window from exceeding a smaller work area.
- Added Smoke coverage for 100% and 150% scaling, a 1366×728 work area, remembered DIP size, and invalid-scale fallback. `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings/errors; the full Desktop Smoke suite passed.
- Rebuilt paired candidates: Desktop `artifacts/AstatRadon-0.5.0-overhaul-20261206-r31-window-dpi-win-x64.zip`, 149,051,601 bytes, SHA-256 `B86D292479FB366BE262FFC7BD6C7B1F28483134135BEA400DAC4D7C090FBB83`; Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-20261206-r31-window-dpi-candidate.zip`, 148,511,635 bytes, SHA-256 `C4D51EDE798ABD0207BF94FA8C0CFA6B6F97CD74AAADDB2FE76E2CAA5FBE1087`. All 12 Website download parts independently reconstruct to the exact Desktop archive size and hash.
- This fixes the calculated startup bounds, but physical multi-DPI visual review remains open. Website source did not change; the paired candidate was refreshed, while production publishing remains gated by the documented release prerequisites. No production service or data changed.

## Website keyboard focus visibility · 2026-12-06

- Added a clear orange keyboard focus ring to login and authenticated controls in both Workspace and Control Center; mirrored the styles in API-served assets. Added versioned stylesheet references so cached CSS is refreshed.
- Added `tests/Website/test-keyboard-focus.cjs`. All 20 Website regressions pass, including the new check. The four-file static deployment bundle is 15,492 bytes (SHA-256 `762D3BA4C9A1C3C65F26C15DD211863A61A95A793AFAC4CC2E2FD0F8AC80776D`). Each bundled file has its own SHA-256 manifest.
- Fingerprint-pinned production preflight confirmed the active Workspace and Control CSS matched the tracked assets before the focused additions; the home page, both views, and API health returned HTTP 200. `/` had 94,494,720 bytes available before staging.

- Published immutable site release `/srv/astatradon/releases/site-20261206-keyboard-focus-r1/root`; `/srv/astatradon/current` now points there and `/srv/astatradon/current.rollback-keyboard-focus-r1` preserves the previous root. Before the atomic switch, root-only backup `/srv/astatradon/backups/site-keyboard-focus-r1-20261206` passed its SHA-256 manifest checks; the prior Nginx site config was preserved. The new release is a hard-link clone with only four changed HTML/CSS assets replaced; `nginx -t` passed and no reload was needed.
- Post-switch HTTPS checks returned 200 for `/`, `/workspace/`, `/control/`, both versioned CSS resources, `/api/releases`, and `/download/release.json`; `/api/health` returned `ready`. CSP and HSTS headers remain present. The site assets contain the new focus rings and cache-busted references. Release metadata, API binaries, database, and account data were untouched. `/` has 85,803,008 bytes free after publication.
- A CUA screen-capture attempt timed out at service initialization, so the visual keyboard-ring rendering was not directly observed. CSS source, served bytes, asset URLs, and page delivery are verified; visual browser review remains open.
## Release-state correction · 2026-12-06

- A fresh HTTPS read of `/api/releases` and `/download/release.json` confirms the live API catalog and Website package manifest are synchronized on Beta `0.5.0` r10e: both report 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. The historical `0.4.83` entry remains in the API catalog. The release page verifies version, channel, size, and SHA-256 before enabling download. Earlier entries in this log describing an API/manifest mismatch are superseded by this check and the catalog reconciliation recorded in the production release dossier.
- The active Website symlink is `/srv/astatradon/releases/site-20261206-keyboard-focus-r1/root`; the active API release remains `/opt/astatradon/releases/api-20261205-device-revoke`. Fingerprint-pinned SSH reports 85,643,264 bytes available on `/`. The local paired r31 Desktop candidate is 149,051,601 bytes, so it cannot be staged on the VPS with current capacity. No candidate or release metadata was published.
- The five exact staging paths previously approved for removal remain absent. No other production files or user data were removed. The production TOTP key is configured, but independent recovery outside the source Windows profile remains unverified. TPM-backed signing and broader signed-in UI, authorization, multi-DPI, and full 0.5.0 acceptance gates also remain open; no release-completion claim is made.

## Desktop Gateway live visual spot-check · 2026-12-06

- Inspected the already-open r29 portable Gateway at 1920×1080. The sign-in card, email/password/TOTP-or-recovery fields, password visibility control, and submit/resend actions all fit in the captured viewport; the API-connected status is visible. The form was empty and no credentials or codes were entered.
- UI Automation exposed Russian accessible names for the sign-in, registration, recovery, email, password, TOTP/recovery, submit, and confirmation-resend controls. After a single Tab input the capture showed no clipping, but the helper returned no accessibility focus state, so sequential keyboard traversal is not counted as verified. This is a spot-check of r29 only and does not satisfy multi-DPI, narrow-window, or authenticated-screen review.

## r31 Desktop candidate smoke and screen check · 2026-12-06

- Launched the already-built r31 portable Desktop candidate and inspected its Gateway at 1920×1080. The sign-in controls and connected-platform status fit in the viewport; fields were empty and no credentials were entered. Computer-use returned no accessibility tree for this r31 window, so accessible-name and keyboard-traversal behavior were not inferred from the screenshot.
- `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj --no-restore` completed successfully. All Desktop Smoke assertions passed, including startup size bounds across DPI/work areas, fresh sign-in and legacy-session clearing, opt-in Device Trust and protected-key lifecycle, RBAC fail-closed behavior, logout cleanup, local restore safety, and Workspace/Arsenal data wiring.
- This confirms current Desktop smoke behavior and one full-screen visual state only. It does not cover narrow windows, alternate physical DPI, authenticated screens, or production MFA-key recovery. No product files, production services, release metadata, or user data changed during this check.
# 2026-12-06 · Arsenal Tools Russian labels and candidate r32

- Localized the public Arsenal Tools page navigation and all 15 visible tool names while preserving stable keys and deep links; added a focused regression test and generalized an obsolete cache-key assertion.
- All 21 Website regression scripts passed. The static-only update is live at `/tools/`; homepage, cache-versioned script and API health returned 200, API reports `ready`, and HSTS/CSP remain enabled. Recovery snapshot and immutable rollback target were verified before switching.
- Built Website candidate r32 paired to Desktop r31. All 12 candidate download chunks reconstruct to the exact 149,051,601-byte Desktop archive and SHA-256 `B86D292479FB366BE262FFC7BD6C7B1F28483134135BEA400DAC4D7C090FBB83`. Website archive SHA-256 `4CF48D6B98AB9CF3AE3CE8787A20D85D35E82D7DB7061E9F095538A8CD8D5A3E`; see `CHANGELOG.md`.
- Rebuilt the full Release solution with 0 warnings/errors. ServerChecks, Desktop Smoke, 21 Website regression scripts, and the full isolated Community API/PostgreSQL suite passed. The loopback PostgreSQL cluster and Mailpit were stopped after fixture cleanup.
- Prepared the Linux x64 API r32 bundle paired with Desktop r31 and Website r32: 393 API and 70 Website manifest entries match file hashes; no forbidden secret/key/env/PDB/database dump entries. Bundle SHA-256 `7F7A5A1E90F44D466B9A88A53B9F1BB14AB3EC31294274B5E1728495BB62E757`. All candidates remain local pending release acceptance; no production API/database/release catalog was changed.
- Post-deployment route smoke-check returned HTTP 200 for `/`, `/tools/`, `/workspace/`, `/control/`, `/status/`, `/api/releases`, and `/download/release.json`; `/api/health` remains `ready`, with CSP/HSTS present. The browser visual capture remains unverified because the computer-use helper timed out during startup.
- Read-only pinned SSH using the key path supplied by the owner confirmed all five specifically approved staging directories are absent. The VPS root currently has 84,615,168 bytes free; this is below the paired Desktop archive size, so it remains unstaged. No server files were deleted or uploaded.

## Live Arsenal Tools responsive visual follow-up · 2026-12-06

- Rechecked `https://astatradon.online/tools/` in Chrome with device metrics emulation at 390, 600, 768, 1280, and 1920 CSS px (DPR 1). At each width the document, body, and main content stayed within the viewport; tool panel contents also stayed within their panel. At 390 px, visual inspection confirmed the heading wraps and the navigation and form controls fit.
- The live `/tools/tools.css` SHA-256 matches `sites/astatradon/src/tools/tools.css` (`791415E02F1CEF238EE5A3B7D8F631F38CF3B527FD7E6B7185DBD5E0C167C383`). An initial CLI screenshot used a 500 px CSS viewport despite a 390 px output image; it was discarded. This follow-up resolves the visual-check gap for this public page only. Authenticated screens, other routes, and multi-DPI application review remain open; no site source or production data changed.

## Website responsive route spot-check · 2026-12-06

- Measured 15 live routes at 390 and 1280 CSS px (30 route/width combinations): `/`, `/academy/`, `/achievements/`, `/control/`, `/forum/`, `/intelligence/`, `/map/`, `/profile/`, `/releases/`, `/reset/`, `/roadmap/`, `/status/`, `/support/`, `/tools/`, and `/workspace/`. No route had `documentElement.scrollWidth > clientWidth`. `/map/` redirected to `/intelligence/`.
- Visually inspected the unauthenticated `/workspace/` and `/control/` screens at 390×844: login card, fields, and submit control fit. No credentials were entered. These checks cover guest/login layouts and horizontal overflow only; authenticated pages, keyboard workflows, full-page visual review, and desktop app multi-DPI checks remain open.

# 2026-12-06 · Moderator audit-log authorization coverage

- Added and passed a focused integration assertion that a Moderator without `ViewAuditLogs` receives HTTP 403 from the administrative audit endpoint.
- The complete isolated Community API/PostgreSQL integration suite passed against a fresh PostgreSQL 18.6 cluster on loopback, including the Moderator HTTP 403 assertion. Fixtures were cleaned and local test services were stopped; production was not used or changed.

# 2026-12-06 · Achievement catalog verification

- Added a runtime ServerChecks guard for the specification's minimum 60 meaningful achievements: distinct catalog keys, required descriptive/condition/icon fields, and supported rarity values. Verified catalog count is 64.
- `dotnet run --project tests/AstatRadon.ServerChecks -c Release` passed. This covers catalog structure, not every metric-to-award transition in PostgreSQL.

# 2026-12-06 · Public achievements page localization

- Localized the public achievements page's static navigation, title, rank label, footer, and Owner reference. Added explicit Russian-copy assertions; all 21 Website regression scripts passed.
- Built paired Website r33 for Desktop r31: 12 chunks, 148,511,863-byte archive, SHA-256 `11D0F71B8F4FE77A9DC8C9560F89E709A3CE6244CA0E5BD787BF608907330F7F`.
- Updated only the live `/achievements/index.html` after backing up its exact previous bytes. Live HTTPS checks confirmed the new page, homepage 200, API health `ready`, and CSP/HSTS. This does not accept or publish the complete 0.5.0 Desktop/API release.


# 2026-12-06 · Role capability alignment and live deployment

- Aligned News and Academy routes with their declared `PublishNews` and `ManageAcademy` permissions. Added the server-computed `canManageAcademy` capability and updated the Website Workspace and Control Center controls to follow server capabilities for news, Academy, and moderation.
- The isolated Community API/PostgreSQL suite passed, including ContentManager create/edit/delete news (201/204), ContentManager Academy denial (403), AcademyManager catalog access (200), reverse news denial (403), and capability projection checks. All 21 Website regression scripts passed; the dedicated capability-gating test passed. API Release build passed with zero warnings/errors; prior Release Smoke and ServerChecks also passed.
- Published site `/srv/astatradon/releases/site-20261206-role-capabilities-r1/root` and API `/opt/astatradon/releases/api-20261206-role-capabilities-r1`. Pre-switch root-only recovery snapshot `/srv/astatradon/backups/role-capabilities-r1-20261206` verified against its SHA-256 manifest. Previous site/API releases remain available as rollback targets.
- `nginx -t` passed; the public homepage, Control Center, Workspace, and both cache-versioned scripts returned HTTP 200. `/api/health` returned `ready` with build hash `EEC8A0F96A1AB854F78D88591436E553EE67A07D42B4E40084F76B39511B5E5C`. The published Desktop download and release manifest were not changed.
- Candidate artifacts: Desktop r31 SHA-256 `B86D292479FB366BE262FFC7BD6C7B1F28483134135BEA400DAC4D7C090FBB83`; Website candidate SHA-256 `669B23E01F96E77D3A70E8183A0573C29D2B775FA2DB86903B2AB7E6991E8078`; server preparation ZIP SHA-256 `3A057D651274E06D79A66A2C30352DEC97938CFECA5F96E9E049F19A4660FC74`.
- VPS filesystem had about 131 MiB free after the hardlink-based deployment. Keep full paired 0.5.0 release acceptance open: independent production MFA recovery, TPM runtime, exhaustive manual authorization/visual review, and release catalog reconciliation are not covered by this update.

# 2026-12-06 · Academy progress lookup visibility follow-up

- Kept `/account/admin/academy/progression/{target}` Owner-only and hid its cross-account lookup panel from delegated AcademyManager/Instructor users; the catalog editor remains available through `ManageAcademy`. Corrected the form guidance and refreshed the Control Center JS cache key to r2.
- The full isolated Community API/PostgreSQL suite passed again, including AcademyManager catalog access (200), cross-account progress denial (403), and news denial (403). All 22 Website checks passed, along with Desktop Smoke and ServerChecks.
- Published site `/srv/astatradon/releases/site-20261206-role-capabilities-r2/root`; active API remains `/opt/astatradon/releases/api-20261206-role-capabilities-r1`. The verified root-only site snapshot is `/srv/astatradon/backups/site-role-capabilities-r2-20261206`; r1 remains the immediate rollback target. HTTPS checks returned 200 and API health remained `ready`.
- r2 Website candidate SHA-256 `87A55F4610E3C7CBD9815D2DE6969823AACF605FBD9FB00F11E11C25003AB00B`; server preparation SHA-256 `87A437C538A4A56273D621EEC38357864C48290651A42CA37AA97163207D6412`. Desktop r31 and the public download manifest remain unchanged.

# 2026-12-06 · Control Center Russian copy

- Filled the remaining mixed-language user-facing Control Center copy through the shared Russian localization resource; kept technical identifiers and API/storage contract names intact. Synced the canonical localization resource and Control Center HTML to the API static bundle and versioned the Control Center locale URL.
- The full 21-script Website regression suite passed. The localization test now asserts representative mixed-copy translations and checks source/API-bundle parity. Desktop and API release behavior were not changed.
- Published immutable Website release `site-20261206-control-copy-r1` with a root-only prior-asset snapshot and rollback symlink. Live HTTPS verification confirmed the refreshed HTML/cache key, exact locale SHA-256, HTTP 200 on homepage/Control Center/Workspace/locale, and API health `ready`. Public manifest and release catalog remain synchronized on accepted Desktop r10e; newer Desktop candidates remain gated by full release acceptance.
- Website candidate archive: `artifacts/candidates/AstatRadon-Website-0.5.0-control-copy-r1-candidate.zip`, SHA-256 `B128DFA5031EEF2EC7A4236B51A1BE21ACA7930D6F8C8C7EBD16BBAB35BDAD36`; it reuses the already published r10e Desktop archive and therefore does not change public downloads.

# 2026-12-06 · Public-page mixed-language audit

- Audited text nodes across all 15 public Website entry pages. Translated the mixed-language user-facing copy and added a regression inventory so any future mixed Russian/English string must be translated or explicitly reviewed as a technical label. Preserved standardized names, provider names, API contracts, and storage identifiers.
- Updated all 15 locale cache references, kept the reset page's deferred locale load, and synchronized the canonical dictionary plus Control Center/Workspace HTML into the API static bundle. All 21 Website regression scripts passed.
- Published immutable Website release `site-20261206-public-copy-r1`; the prior site is retained through the rollback symlink and the pre-switch asset snapshot passed SHA-256 verification. All 15 live routes returned HTTP 200 and served locale bytes matched the local source; API health returned `ready`.
- The accepted public 0.5.0 Beta r10e download remains unchanged and still matches the API catalog. Candidate Website archive SHA-256 `7A05EBB7ED77AA8E4E9BE23A27D46C33084612AD5737718FDBDE762679CF0939`. Full paired Desktop/API 0.5.0 acceptance remains open.

## Administrative route authorization audit · 2026-12-06

- Recounted the current server source: 42 `/account/admin/*` route declarations. `scripts/Test-CommunityApi.ps1` derives the expected count from source, maps every declared route to exactly one read/write probe by HTTP method and path template, and checks that unauthenticated calls are denied. Its matrix also asserts 403 for Member and an unconfigured Owner across every administrative route.
- Source review confirmed the Owner-only releases, roadmap, incidents, and Academy cross-account progression handlers authenticate the actor and check the configured Owner identity. Delegated routes call the corresponding capability check; route priority alone does not grant authorization. Existing integration assertions cover representative delegated allow/deny paths and cross-account ownership.
- This checkout has no isolated PostgreSQL tools/data under `.tools/services`, so the full integration suite could not be rerun in this audit turn. The most recent recorded complete isolated API/PostgreSQL run is the 2026-12-06 role-capability update. This audit strengthens the authorization evidence but does not close the broader P0/security review checklist.

## Login email input bound · 2026-12-06

- Limited `/auth/login` email input to the same 254-character maximum used by account creation and password recovery. Oversized values retain the endpoint's generic HTTP 401 response and are rejected before the account lookup.
- The Release API build passed with zero warnings/errors. The complete isolated Community API/PostgreSQL suite passed, including a new 255-character email regression assertion; generated test accounts and support attachments were zero afterward, and test processes/listeners were stopped.
- Re-published the Linux x64 API and prepared `artifacts/AstatRadon-Server-Release-0.5.0-login-email-r1-r35-preparation.zip` (208,391,400 bytes; SHA-256 `47450DC939638B550252058E5440F60673B56538AC99696012C19B685D5BF8E0`). Its manifest verifies 396 API and 72 Website files with zero missing/mismatched hashes, binds Desktop r31 and Website r34 exactly, and declares `secretsIncluded=false`. This is a local candidate only; the API, static Website, release catalog, and user data were not changed.

## Rebuilt Release and full regression verification · 2026-12-06

- `dotnet build AstatRadon.sln -c Release --no-restore` passed with zero warnings and errors. Desktop Smoke, ServerChecks, and all 21 Website regression scripts passed.
- The full Community API/PostgreSQL suite then passed with exit code 0 against the freshly built API and isolated PostgreSQL 18.6 on loopback. It checked the 42-route administrative matrix and ownership/capability protections, auth/session/MFA/Device Trust lifecycle, Community/Forum/Support, profiles and media, progression/achievements/CTF, bounded public intelligence routes, and security headers.
- SQL cleanup verification found zero test-prefixed accounts and zero test support-attachment fixtures; the isolated cluster was stopped. No production service, release metadata, database, or user data was used or changed.
- TPM hardware execution, independent production MFA-key recovery outside its Windows profile, authenticated Desktop visual review, and final paired release acceptance remain open.
# 2026-12-06 · Read-only production reconciliation

- Authenticated to the pinned production host with the user-provided PuTTY key. All five specifically authorized staging directories (`release-0.4.83-20261130b/c/e/f/g`) were already absent, so no deletion was made.
- Read-only server inventory: API, Nginx, and PostgreSQL are active; API current symlink resolves to `api-20261206-role-capabilities-r1`, website current to `site-20261206-public-copy-r1/root`; available root filesystem space is 131,977,216 bytes.
- Public homepage and `/api/health` returned HTTP 200 (`ready`). The public catalog still advertises 0.5.0 Beta r10e. The r33 candidates have not been deployed and the release catalog was not changed.

# 2026-12-06 · r33 Desktop visual spot-check

- Opened the exact local r33 portable Desktop candidate and inspected the unauthenticated ASTAT Gateway on the available 1920×1080 screen. The panel and all visible controls fit; fields were empty; no clipping or visible error was observed.
- Scope is limited to this startup view at the current display configuration. Authenticated screens, keyboard traversal, smaller-window behavior, and physical alternate-DPI review remain open. No credentials were entered and production was not changed.

# 2026-12-06 · Canonical Website checks and public profile awards

- Repointed Website checks from the archival `website/` tree to maintained `sites/astatradon/src/`; Workspace coverage now asserts byte-for-byte parity with the API-served assets. A formerly green Username Research test exposed that the canonical source had downgraded the tool to Coming Soon, so I restored a bounded, user-initiated public search link helper. It never fetches provider results, discloses the destination, and opens links with `noopener noreferrer`.
- Completed all seven rarity color mappings, added explicit seasonal/limited expiration metadata to the public awards catalog, and displayed server-provided award dates in profile badges. Raised the profile badge render cap from 40 to 100 to support catalog growth; the verified live catalog contains 64 awards.
- All 21 Website regression scripts passed, including the updated Workspace, investigations, and award catalog checks.
- Rebuilt and verified Website candidate `artifacts/AstatRadon-Website-0.5.0-r33-rarity-username-r1-candidate.zip` (148,545,458 bytes; SHA-256 `AED9B24E6F33D4B4E7BAB1A1BB5A7847FA07517E712DFAF66D0720C7F43B4D8F`): its 12 download parts reconstruct the exact Desktop r33 archive (149,051,690 bytes; SHA-256 `C106148F4E2109358A700467626C73D2CF09EBA34E6A627C394A6DE975CBC184`). Prepared paired server bundle `artifacts/AstatRadon-Server-Release-0.5.0-r33-rarity-username-r1-preparation.zip` (208,394,029 bytes; SHA-256 `A28D3CAFE983566C51DC1901C855665ADC13A910D9410F9FA6879F5240EF923A`); manifest checks 396 API and 72 Website files, binds both archive hashes, and declares `secretsIncluded=false`.
- These are local candidates only. Production remains on Beta r10e; publishing remains unsafe while the VPS root has approximately 126 MiB free. No production service, release catalog, or user data was changed.



## Website r33 public awards and profile update · 2026-12-06

- Published eight canonical Workspace/profile/achievements assets in immutable site root `site-20261206-r33-static-r1`, then cache-busted the updated achievements stylesheet in `site-20261206-r33-static-r2`. Each switch used a root-only copy of the exact prior assets and retained a rollback symlink. The r1 backup is `/srv/astatradon/backups/site-r33-static-20261206`; r2 is `/srv/astatradon/backups/site-r33-static-r2-20261206`.
- Production HTTPS returned 200 for `/`, `/achievements/`, `/profile/`, `/workspace/`, and all updated cache-versioned resources. Live SHA-256 values match the canonical assets. API health remains `ready`; the public API currently returns 64 awards. A 1440×1600 live screenshot confirmed the catalog layout and rarity colors: `artifacts/website-achievements-live-r33.png`.
- All 21 Website regression scripts passed. Refreshed Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r33-rarity-username-cache-r2-candidate.zip` (SHA-256 `BE6EFEAA7FF29DEACE2065E15814041E221590B334D6F38430EF80F87F0F392E`) and server preparation `artifacts/AstatRadon-Server-Release-0.5.0-r33-rarity-username-cache-r2-preparation.zip` (SHA-256 `7D247744DE09CF3E1B5968D5A46152616451CE671585D9571C997444E48A1DAD`). All 12 Website chunks reconstruct the exact 149,051,690-byte Desktop r33 archive; the server manifest verifies 396 API and 72 Website files and declares `secretsIncluded=false`.
- This was a static Website update only. Public Desktop download/release metadata, API binaries, PostgreSQL, and user records were unchanged; Desktop r33 remains a candidate and full release gates are open. VPS root had 122,384,384 bytes free after publication. Earlier same-day notes claiming 69 current awards are corrected: live catalog and ServerChecks report 64.
# Device Trust signature validation · 2026-12-06

- Enrollment now rejects missing or whitespace-only SPKI/signature inputs before Base64 decoding. This closes a malformed-request path that could throw `ArgumentNullException` and return HTTP 500.
- Enrollment and trusted login share a verifier that requires a fully consumed SubjectPublicKeyInfo buffer, the P-256 curve, and a valid SHA-256 ECDSA signature. Unsupported curves fail closed.
- Release API build passed with zero warnings/errors. ServerChecks passed valid P-256 and rejected P-384, trailing SPKI bytes, and malformed SPKI.
- Linux x64 preparation bundle `artifacts/AstatRadon-Server-Release-0.5.0-r35-device-trust-preparation.zip` · 208,397,282 bytes · SHA-256 `639DD4A39510535719ACEDD839507971AD62092230ADB2D051474E9C32941D35`. Verified all 396 API and 72 Website file sizes and hashes; manifest binds Desktop r34 and Website r34 and declares `secretsIncluded=false`.
- Production API and public site were not changed. This is a local release-preparation artifact, not a deployment.

# Website DOM sink regression guard · 2026-12-06

- Scanned 23 maintained Website JavaScript files. The six current `innerHTML` assignments use fixed string literals; reviewed dynamic result rendering uses DOM text APIs.
- Added `tests/Website/test-no-dynamic-html-sinks.cjs`; all 23 Website regression checks passed. This is a targeted XSS sink guard, not a complete penetration test.

# Reverse-proxy trust boundary · 2026-12-06

- Forwarded IP/protocol headers are now accepted only from a single IPv4/IPv6 loopback proxy hop. This matches the checked-in Nginx API upstream. TestServer confirms trusted, excessive-chain, and untrusted-peer behavior.
- Linux x64 server preparation bundle r36 binds Desktop and Website r34 and verifies all 468 API/site payload hashes; `secretsIncluded=false`. SHA-256 `B0CF4157A31C9930AC9A84F92137EEB87FED56AB1738FAF2F33FD50703171647`.
- The local isolated Community API/PostgreSQL environment was recovered from the preserved A: test-tools backup and the full suite passed on loopback; production was not used for testing. Added and passed a browser-facing CORS/CSRF boundary probe: an untrusted-origin preflight receives no CORS grant, cookie-only bearer credentials cannot authenticate, and the fixture session remains unchanged. This HTTP policy test does not replace visual browser review or penetration testing; overall release acceptance remains open.

## Production Website candidate r40 · 2026-12-06

- Website pages from candidate r40 are live at `astatradon.online`. The active root is `/srv/astatradon/releases/site-20261206-0.5.0-r41-release-catalog-align-r1/root`; it retains the r40 pages while its static download manifest/chunks remain aligned with the API-listed Beta r10e package. The r40 root and prior r33 root remain intact.
- Verification passed for all 72 r40 Website file hashes before catalog alignment, the 13 restored release-file hashes, Nginx syntax, homepage/API health, exact manifest/catalog size and SHA-256 agreement, and every download chunk. No API binary, database, or account data changed.
- Desktop r40 still awaits GUI acceptance when screen use is authorized. This production Website update does not close the overall platform acceptance gates.

## Workspace URL and IOC utilities · 2026-12-06

- Implemented the two Workspace tools that were listed as Ready without actions: local URL-component encode/decode and local IOC candidate extraction. Input is capped at 1 MiB; IOC Lookup clearly states that it performs no reputation query. The 34 Ready catalog entries now map to real actions.
- Added executable regression coverage for encoding/decoding, input bounds, IOC type extraction, Workspace/API source parity, and handler availability. All 23 Website regression scripts passed. Full Release solution build had zero warnings/errors; ServerChecks and Desktop Smoke passed.
- Website candidate SHA-256 `6882AB1801B627173B16CFD457EE96E39767390E0BD5A2F7D8D6629F5E82F09D`; the deployed Workspace JS hash is `EDA348432E23F758248C0DF7A55C6C9DA575B4B7F18BD956E369A85E27F21AED`. The Workspace-only update is live; API, database, and Desktop package were unchanged. GUI review remains open.

## Workspace Russian catalog labels r43 · 2026-12-06

- Localized the display names for all eight Workspace categories and 51 catalog tools while retaining their stable internal identifiers. Search accepts both localized and canonical names; action dispatch and deep links are unchanged.
- All 23 Website regression scripts passed, including action coverage, credential clearing, source parity, and Russian label assertions. JavaScript syntax validation passed. Production Website r43 is active with an r42 rollback target; served asset SHA-256 matches the local source and API health remains `ready`.
- This update changed static Website assets only. It did not change the API binary, PostgreSQL, account data, downloadable release metadata, or Desktop package. GUI acceptance remains pending until screen use resumes.

# Support priority selection · production release · 2026-12-06

- Website and Desktop offer Normal/Low/High/Urgent; API validates, persists, and supplies Normal for legacy clients. Full isolated Community API/PostgreSQL suite passed 451 assertions, including invalid priority rejection, saved High, and default Normal. Release build had 0 warnings/errors; ServerChecks, Desktop Smoke, and all 24 Website scripts passed.
- Active Website/API roots: `/srv/astatradon/releases/site-20261206-support-priority-r1/root` and `/opt/astatradon/releases/api-20261206-support-priority-r1`. Rollback symlinks retain previous r43 Website and role-capabilities API. No new DB migration marker was introduced; production migration markers remain unchanged.
- Root-only snapshots passed SHA-256 verification. PostgreSQL dump `/opt/astatradon/backups/support-priority-20261206-r1/astatradon_accounts.dump`: 274,131 bytes, SHA-256 `66BBB7DA1482593D977907C3F6676FEC30E9CDC515C8FFF7908B1127A6058736`; `pg_restore -l` passed. No production test account or ticket was created.
- API health is `ready` with build hash `80C3C7CAA9CCAAB7AE1AF5A5B85C3EBD8534E0CA86DB8083B40307959ED61A4F`; live Support HTML/JS match source. Static root diff contains only those two assets; download manifest/catalog is unchanged.
- An initial activation self-rolled back after the new static root was unreadable to Nginx because its parent was mode `0700`. Corrected only the new release parent to `0755`, confirmed Nginx-user read access, and completed the paired switch. No data loss; post-switch health checks passed.
- Native Desktop visual acceptance remains pending while screen use is paused; the public Desktop package catalog was not changed.

# Nexus account blocking · 2026-12-07

- Added authenticated per-account block management backed by `astatradon.chat_user_blocks`; block creation is idempotent, self-blocking is rejected, and unblocking is explicit. Nexus channel history and search now suppress messages in both directions for a blocked pair.
- Added Russian-language block management to Workspace Identity, plus message-level block/unblock actions. Canonical Website assets and API-served Workspace copies are synchronized.
- Added regression coverage for anonymous access, fail-closed database outages, self/duplicate handling, block-list/state, reciprocal channel and search filtering, unblock restoration, and responsive identity controls.
- Release API build: 0 warnings, 0 errors. ServerChecks passed, including HTTP 503 for all four block routes without a database. All 25 Website checks passed. The isolated Community API/PostgreSQL suite produced 482 PASS assertions; the new block flow passed end-to-end. Five external DNS/RDAP checks degraded on provider HTTP 504 and were not treated as successful data lookups. Test fixture accounts were verified removed.
- Published Website/API delta as `site-20261207-nexus-blocks-r1` and `api-20261207-nexus-blocks-r1`; retained rollback targets to `site-20261207-intel-safe-ref-r1` and `api-20261207-release-url-policy-r1`. Public download manifest and Desktop package were unchanged. Visual acceptance and full release gates remain open.

## Refreshed paired release candidate · Nexus account blocking · 2026-12-07

- Built a Website candidate from the updated source and the verified Desktop r3 archive. Website ZIP: `artifacts/candidates/AstatRadon-Website-0.5.0-nexus-blocks-20261207-r1-candidate.zip`, 148,862,728 bytes, SHA-256 `3330534351449A49B4FD78D829C6C767679480D6DAD17B216452C0C92E82B31D`.
- Built the paired Linux x64 server preparation ZIP: `artifacts/AstatRadon-Server-Release-0.5.0-nexus-blocks-20261207-r1-preparation.zip`, SHA-256 `5A5C0031486694CEBA72F076D7DE40FA2A2D47509F3710877F149AD22C5C1986`. Its manifest covers 70 API files, 74 Website files, and 11 license/notice files; `secretsIncluded=false`, no PDB files.
- Cross-archive checks passed: 821 Desktop entries, all 12 Website chunks reconstruct the exact 149,550,256-byte Desktop r3 archive (SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`), and all server payload sizes/hashes match the manifest. These local preparation artifacts do not change public release metadata.
- The latest VPS read-only capacity check reported 4,063,121,408 bytes free after this small Website/API deployment. Capacity is adequate for the current paired preparation package; the 0.5.0 release remains gated on visual, hardware, recovery, authorization, catalog reconciliation, and final acceptance checks.

## Nexus live-event privacy follow-up · 2026-12-07

- Extended account blocking to the live channel event stream. Each incoming event now rechecks that the connection is still authenticated and authorized, and withholds message IDs from a peer in either direction of a block.
- Release solution build: 0 warnings, 0 errors. `AstatRadon.ServerChecks` and all 25 Website regressions passed. The full isolated Community API/PostgreSQL 18.6 suite completed with exit code 0 and 483 PASS assertions, including a live stream check that blocked message IDs are withheld. Five external DNS/RDAP probes degraded on HTTP 504. Fixture accounts and block records were verified absent afterward; the cloned cluster was stopped.
- After isolated validation, the API update was deployed as `/opt/astatradon/releases/api-20261207-nexus-live-events-r1`; rollback symlink `/opt/astatradon/current.rollback-nexus-live-events-r1` points to `api-20261207-nexus-blocks-r1`. Public Website assets remained on the current Nexus-blocks release because this change is server-side only. Health reports `ready` with the candidate build hash, anonymous block-list access returns 401, homepage and Workspace return 200, Nginx syntax is valid, and API/Nginx/PostgreSQL are active. No database migration or account-data change was needed.
- Refreshed paired preparation: `artifacts/AstatRadon-Server-Release-0.5.0-nexus-live-events-20261207-r1-preparation.zip` · 208,838,966 bytes · SHA-256 `0C134C8D18E06E325C7CC02D8253F23FEC88F7824C66B5F79E63725D62355B26`; API DLL SHA-256 `F7311918FCF17175B992A55EFB7ADC17706464A6F0FE40C3AEB3D885AD7115DE`. Cross-archive verifier confirmed 821 Desktop entries, exact 12-chunk Desktop reconstruction, 398 API files, 74 Website files, and 11 license/notice files; no secrets or PDBs.
- Read-only public release audit streamed and hashed all 12 currently published Website chunks. Their 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669` match both the live download manifest and API Beta 0.5.0 entry. This published archive differs from Desktop r3, so final candidate manifest/catalogue replacement remains gated on acceptance.

## 2026-12-08 · Desktop stale-session UI cleanup

- Source review found that an API 401 cleared the Desktop credential but left server-derived role capabilities, profile identity, moderation notices, and previously loaded admin results in the view model. Centralized authenticated UI-state cleanup and applied it to unauthorized account actions, moderation-status polling, and sign-out.
- Regression guard covers both unauthorized-session paths and verifies that permissions, profile identity, admin results, notices, and session rows are cleared.
- Validation: `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj -c Release --no-restore` passed all emitted checks; `dotnet build AstatRadon.sln -c Release --no-restore` completed with 0 warnings and 0 errors.
- Local Desktop source/candidate update only. No public Website assets, API, production account data, or full-release package was changed; signed-in UI review and release acceptance remain open.

## 2026-12-08 · Stale-session cleanup paired candidates

The new Desktop invalid-session cleanup was packaged with a matching isolated Website and Linux API preparation bundle. The Desktop archive contains 821 entries with no PDBs. The candidate Website's 12 parts reconstruct the exact 149,550,330-byte Desktop archive (SHA-256 `561ECD43F8E356B47BED52DB0EFA27A0BC7516C76574E52D442FE5A473EC5A79`). Server prep manifest covers 398 API files, 74 Website files, and 11 license/notice files; secrets are excluded. The deployed API DLL hash matches the candidate. `Test-ReleaseBundle.ps1` passed. Production Website `src`/`dist`, public manifest/catalog, API, and account data were not changed; signed-in acceptance and final owner approval remain open.

## 2026-12-08 · XP history localization and retry copy

- Desktop and Website now display readable Russian labels for Academy course, CTF difficulty, and helpful-forum XP events. Unknown event keys fall back to a neutral product label instead of exposing internal codes. Desktop no longer describes the already-implemented history endpoint as a future feature when a request fails.
- Added a Website regression for every known source label, the safe unknown-source fallback, and the cache-busted Academy script URL. All 26 `tests/Website/test-*.cjs` checks passed; `node --check` passed for Academy JS. Desktop Smoke passed all emitted checks, including the new history-copy guard. Full Release solution build passed with 0 warnings and 0 errors.
- New Desktop candidate `artifacts/AstatRadon-0.5.0-xp-history-labels-r1-20261208.zip`: 149,550,563 bytes; SHA-256 `70051E391F1DB648ACCB06F3A2AE65F2906DF409F7E59454315E328B7DB89FEB`. Website candidate `artifacts/release-candidates-20261208/AstatRadon-Website-0.5.0-xp-history-labels-r1-20261208-candidate.zip`: SHA-256 `C82A705F5B03385C0A291DDE9F91BAAD91AF240B53479B9BC8DF9295277D1877`. The 12 Website chunks reconstruct the Desktop candidate exactly. Paired server preparation SHA-256 `3FC6A8498A82F288BCB9286DB33D51C143CB3CAB76F77100199043DB4070B520`; its API/site and license manifests verified without secrets or PDBs.
- Published only `/academy/academy.js` and `/academy/index.html` to immutable Website root `/srv/astatradon/releases/site-20261208-xp-history-labels-r1/root`. A root-only backup of both prior assets and rollback link `/srv/astatradon/current.rollback-xp-history-labels-r1` retain the exact former state. Live HTTPS returned 200 for `/`, `/academy/`, the cache-busted script, and `/api/health`; the served script SHA-256 matches source. The public Website manifest and API Beta catalogue still agree on the accepted 149,011,451-byte package and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. No API, database, account data, Desktop package, or public release metadata changed.
- Candidate release publication remains gated by authenticated Desktop review, TPM runtime, independent MFA key recovery, and final acceptance.


### XP history labels, complete CTF mapping · 2026-12-08 r2

The first Website localization candidate missed the beginner CTF source, so its live static update was superseded by a corrected r2. All five CTF event source labels are now covered and regression-tested. Website 26/26, Desktop Smoke, Release build (0 warnings/errors), and cross-bundle verification passed. Desktop, Website, and server preparation candidate hashes are recorded in docs/PRODUCTION_RELEASE_0.5.0.md. The two-file Academy update is live with an exact r1 rollback target; all six public smoke endpoints returned HTTP 200, and the public package catalogue/manifest were left unchanged. Full 0.5.0 acceptance gates remain open.

### Role assignment excludes deleted accounts · 2026-12-08

The API role assignment lookup now requires `deleted_at IS NULL`; this prevents assigning elevated roles to a soft-deleted account that might later be restored. ServerChecks verifies this guard and the pre-existing hierarchy and Owner protections. Full Release build passed with 0 warnings/errors. The Linux API candidate was prepared and cross-bundle verified; its tested DLL is live at `/opt/astatradon/releases/api-20261208-role-deleted-target-r1` with an exact prior-root rollback link and root-only DLL backup. Health recovered to `ready` after the restart; anonymous assignment returns HTTP 401. Release catalogue and public package metadata remain unchanged. The remaining platform acceptance gates stay open.
## Website/API static asset parity and regression refresh · 2026-12-09

- Full Website regression run exposed two stale exact-version assertions; converted them to validate the presence of versioned asset URLs without binding the tests to an obsolete cache token.
- The same run found that the API's compressed Control Center JavaScript and HTML no longer decompressed to their checked-in source files. Replaced the four gzip/Brotli mirrors from the canonical Website assets; all embedded API source files now pass parity checks.
- Verification: Website checks 26/26, additional site checks 8/8, Desktop Smoke PASS, ServerChecks PASS, and full Release solution build PASS (0 warnings, 0 errors). The production Website already serves the matching canonical files; no API deployment, release catalog change, database write, or public package publication was made.
- Community API/PostgreSQL live integration suite was not rerun because this checkout lacks its isolated service runtime and credentials; earlier suite evidence remains recorded above. The full 0.5.0 acceptance gates remain open.

## Paired candidate refresh · compressed API asset parity · 2026-12-09

- Refreshed the local Linux API preparation archive paired with the current Desktop and Website candidates: `artifacts/AstatRadon-Server-Release-0.5.0-control-asset-parity-r1-preparation.zip` · 208,830,194 bytes · SHA-256 `DD560B54AC9DF1B9A2A4AB6B8EF044691B6A35A469AC91C7CCCB9DB7B0A5A0AE`.
- `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 12 Website chunks reconstructing the exact 149,551,225-byte Desktop candidate, 398 API files, and 74 Website files; no PDBs or secrets. Independently decompressed all four API Control Center gzip/Brotli files and matched them byte-for-byte against canonical Website sources.
- Local preparation only. No package was published; API, Website, database, and public catalog were not changed. Acceptance gates remain open.

## Desktop screen acceptance continuation · 2026-12-09

- Reviewed the current signed-in Desktop Arsenal on the specified second display at 1920×1080 after maximizing the window. Tool categories, search, instrument cards, and the context panel were visible without clipping. No administrator catalogs were opened under the active privileged session.
- At 1920×1080, visible keyboard focus advanced from Arsenal search to the first tool action and then its adjacent favorite button with Tab. The screenshot showed the moving focus ring, while the UI Automation tree continued reporting the old search field; assistive-technology focus synchronization and full traversal remain unverified. Windows DPI-scale variation and TPM-backed hardware key verification still require the appropriate environment. This visual check does not close the Desktop acceptance gate.

- Hardware prerequisite check: Windows Get-Tpm reports TpmPresent=False on this workstation. The current device therefore cannot satisfy the TPM-backed key test; this requires a separate TPM-equipped Windows machine.

## Isolated API integration and live release reconciliation · 2026-12-09

- Recovered the isolated `AstatRadon-TestLab` loopback PostgreSQL service after verifying its process data directory; ran the full current `scripts/Test-CommunityApi.ps1` suite against this clone, never production. The suite exited successfully through auth/device-trust, refresh/replay revocation, per-account session boundaries, support, forum/community, role administration, release APIs, and validation paths.
- Post-run verification found zero `nexustest_`/`nexusother_`/`legacyanalyst_` fixture accounts, sessions, or support tickets; the test API listener stopped. The pre-existing isolated PostgreSQL service remained up on loopback.
- Live production read-only reconciliation returned API `ready`; Website manifest and API catalog both report 0.5.0 Beta, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`, size 149,011,451 bytes. This is the existing published package; the refreshed full candidate remains unpublished pending acceptance.
- Authentication/authorization coverage is now supported by current full integration evidence, but signed-in UI ownership review remains open. TPM-backed testing, independent MFA key recovery, DPI-scale UI checks, and owner acceptance also remain open.

## Production Control Center source parity · 2026-12-09

- Read-only HTTPS checks returned 200 for `/control/` and its versioned `control.js` asset. The live script SHA-256 `F167DC0B6B5266A812DDDFE82B51A747715A33A4911ADD2CD88366B74134060E` matches the canonical Website source byte-for-byte, and the HTML references the expected `20261209-safe-dom-r1` cache key.
- The current live Website therefore already contains the safe DOM update; no deployment was needed for the API mirror correction. Public 0.5.0 Beta metadata remains the existing package while the refreshed candidate is gated.

## Workspace session expiry hardening · 2026-12-09

- Centralized Workspace session invalidation for logout and authentication expiry. Failed refresh or a still-unauthorized retry now clears access/refresh tokens, role/capabilities and password input; aborts the event stream and reload timers; and hides the authenticated UI. Concurrent API requests share a single refresh attempt. Nexus event-stream expiry now uses that same cleanup path instead of only nulling tokens while leaving private content visible.
- Added executable runtime regressions for failed refresh cleanup and parallel 401 refresh coalescing. Website/API-served Workspace sources remain byte-identical. All 34 Website/tool regression scripts passed; Workspace JavaScript syntax and `git diff --check` passed.
- Published immutable site root `/srv/astatradon/releases/site-20261209-session-expiry-r1/root`; previous root `/srv/astatradon/releases/site-20261209-safe-dom-r1/root` is preserved by rollback link `/srv/astatradon/current.rollback-session-expiry-20261209`. Root-only snapshot: `/srv/astatradon/backups/site-session-expiry-20261209T033707Z`, verified SHA-256 manifest. Nginx config test and all three services passed. Live homepage, Workspace, versioned script, API health/catalog, and download manifest returned HTTP 200; live script hash matches source. API is `ready`; catalog and manifest remain matched at the existing Beta 0.5.0 package digest and size. No API binary, database, account record, release metadata, download package, or Desktop artifact changed.
- TPM hardware, independent MFA key recovery, signed-in non-admin UI review, physical DPI/assistive technology review, and owner acceptance remain unresolved; the full 0.5.0 release remains gated.

## Workspace tool accessibility update · 2026-12-09

- Named Workspace tool inputs/selectors and made their shared result area announce execution and output to assistive technology through a polite atomic status region.
- All 34 Website/tool regressions, JavaScript syntax, and diff checks passed; Website/API-served Workspace sources match exactly. Published static site `site-20261209-tool-a11y-r1`, with pre-switch snapshot and rollback target recorded in `docs/SITE_DEPLOYMENT.md`.
- Live routes returned HTTP 200 and API health remained `ready`. No API, database, account, release metadata, or Desktop package changes. Accessibility improvement does not close remaining hardware, independent recovery, authenticated UI, or owner-acceptance gates.

## Paired candidate refresh · Workspace accessibility · 2026-12-09

- Rebuilt the Website candidate from the current site and the previously verified Desktop archive. Website archive: `artifacts/AstatRadon-Website-0.5.0-tool-a11y-20261209r1-candidate.zip` · 148,863,986 bytes · SHA-256 `8AAD737A49465AA321FED22483CAAE3853CE5E9A8B00BDF6D6043EC89DE76C09`.
- Refreshed server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-tool-a11y-20261209r1-preparation.zip` · 208,831,698 bytes · SHA-256 `59DA038643A3208312F4BAB4C9D0D8576C25E46CCFED5EF348EF4F83EF12D8F1`.
- Bundle verifier passed: Desktop 821 entries, Website 12 chunks reconstructing the exact 149,551,225-byte Desktop candidate, and server prep 398 API plus 74 Website files; no secrets or PDBs. The API source was unchanged and reused from the previous verified preparation. This is local staging only; production release metadata and downloads remain unchanged.

## Regex Worker cleanup · 2026-12-09

- Regex Tester now revokes its temporary Blob URL when the browser refuses Worker construction, while preserving the existing timeout/termination cleanup. Added a runtime regression for both successful execution and blocked startup; all 35 Website/tool regressions, JavaScript syntax, and diff checks passed.
- Deployed static Website root `/srv/astatradon/releases/site-20261209-regex-worker-r1/root`; prior root is retained by `/srv/astatradon/current.rollback-regex-worker-20261209`. Root-only snapshot `/srv/astatradon/backups/site-regex-worker-20261209` verified. Candidate/live SHA-256: Workspace HTML `BAB9865BCCE94274A274B5BE5B61795847E51C374D7760305D854430E6D37408`; Workspace JS `65CE73032D0C97B18454748FC8BE4D50D58C804547C05E1DFA67BBA20EFC8D38`. Nginx syntax passed and API/Nginx/PostgreSQL are active. Main page, Workspace, cache-versioned JS, API health/catalog and release manifest returned HTTP 200; API health is `ready` and served JS hash matches source.
- Refreshed local paired preparation, verified 821 Desktop entries, 12 Website chunks reconstructing the unchanged 149,551,225-byte Desktop archive, and 398 API plus 74 Website files; no secrets/PDBs. Website candidate `artifacts/AstatRadon-Website-0.5.0-regex-worker-20261209r1-candidate.zip` · 148,864,019 bytes · SHA-256 `4B858CFBB7D850D73C21FF985D485C96C5C0918508A4114DDBFB9467384D36F1`. Server prep `artifacts/AstatRadon-Server-Release-0.5.0-regex-worker-20261209r1-preparation.zip` · 208,832,019 bytes · SHA-256 `47B8A75318116EAC97F5ECC0EB35948D0E737912323F3C61C79A15C9C393DF42`.
- Production release metadata/downloads, API binaries, database/account data and Desktop package were not changed. Full acceptance remains gated.

## Desktop responsive shell regression · 2026-12-09

- Fixed a layout regression where navigating to another page after resizing below the 1280-DIP context-pane breakpoint restored the right context pane. The responsive shell calculation now runs on each page render and keeps the context pane hidden on ASTAT Gateway.
- Desktop Smoke passed, including a regression assertion for narrow-window navigation and Gateway visibility. Full Release solution build passed with 0 warnings/errors. Paired 0.5.0 candidate artifacts have been refreshed and verified; full production release remains gated on the open acceptance items below.
- Paired Desktop, Website, and server candidates were refreshed and verified for this fix (Desktop SHA-256 `4BC974A46742CCA3FD34E6D841C4E366E50725857D6C7633F28436D4DDCCECBD`; Website SHA-256 `18DFFEEAA5910C1B74D14747175AE411C0A5AE94D82AEE678CFCD85CB609C3A5`; server prep SHA-256 `4C11CB962FB49F963086358D0CE19865470602FE8F7948C82D3944C187AD1176`). The Website candidate carries the new Desktop archive in its 12 download chunks; production download metadata remains unchanged.

## Update channel selection · 2026-12-09

- Desktop Settings now persist `updates:channel` locally and expose Stable, Beta, and Alpha. The Releases page uses the selected channel when identifying the newest available version and filtering release history. Unknown or invalid stored channel values safely fall back to Stable. Package installation remains manual because publisher signature verification is unavailable.
- `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings and 0 errors. Desktop Smoke passed all checks, including channel persistence/filtering and existing unsigned-package safeguards. `git diff --check` passed.
- Refreshed candidates: Desktop `artifacts/AstatRadon-0.5.0-settings-channel-20261209r1-win-x64.zip` · 149,551,188 bytes · SHA-256 `EAF93301C7D24C6016EF82384D933861A631CA00423405C5563F915D7F3FE296`; paired Website `artifacts/candidates/settings-channel-20261209r1/AstatRadon-Website-0.5.0-settings-channel-20261209r1-candidate.zip` · 148,863,912 bytes · SHA-256 `0C187757F997DDD3BF96EF2E33B2193036F1A015915839AA90ABE4724C6DA61C`; server preparation `artifacts/AstatRadon-Server-Release-0.5.0-settings-channel-20261209r1-preparation.zip` · 208,832,866 bytes · SHA-256 `7DDDD3037B18E7F1A3F932AEEF30B47F287B609C0C84F245336EE91E041A6F56`. Bundle verifier passed 821 Desktop entries, all 12 Website chunks reconstructing the exact Desktop archive, and 398 API plus 74 Website files; no secrets or PDBs.
- Candidate artifacts are local staging only. No production service, release catalog, user data, or download manifest was changed.

## Desktop release-channel localization · 2026-12-09

- Localized Desktop update-channel names in Settings and Releases (Стабильный, Бета, Альфа, Экспериментальный) while retaining the unchanged API channel keys in local storage and comparisons. The selector now populates its items before restoring the selected index, avoiding a pre-population selection reset.
- Full Release solution build passed with 0 warnings/errors. Desktop Smoke passed all assertions, including channel persistence, localized labels, and selection restoration. The Website suite remains 27/27 from the paired Website change; `git diff --check` passed.
- Refreshed local candidates: Desktop `artifacts/AstatRadon-0.5.0-localized-channel-20261209r1-win-x64.zip` · 149,551,485 bytes · SHA-256 `2AD8C4631AFCF9198C5D43E0FB7D76AEFDABE8F207E991B650E9B0B3D3FDD6B1`; paired Website `artifacts/candidates/localized-channel-20261209r1/AstatRadon-Website-0.5.0-localized-channel-20261209r1-candidate.zip` · 148,864,001 bytes · SHA-256 `1F4AA7998A0AB4236C621AD502833568C6F4824FA76A0EB5EBBB9606DBEC0E12`; server preparation `artifacts/AstatRadon-Server-Release-0.5.0-localized-channel-20261209r1-preparation.zip` · 208,833,656 bytes · SHA-256 `F3B71EB4352399BEB5598B63AAEABFE5C55F094A1D835EA063C63B55351217F3`. Bundle verifier passed 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop archive, and 398 API plus 74 Website files; no secrets/PDBs.
- Local staging only; production release metadata/downloads remain unchanged. Remaining global acceptance gates remain open.

## Current release readiness recheck · 2026-12-09

The API catalog and Website manifest agree on the existing Beta 0.5.0 release metadata (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). The 2026-12-09 VPS measurement of 3,519,893,504 bytes available was free space on `/` and only established disk headroom for staging; it did not measure RAM. A separate read-only RAM check on the same date found only about 142 MiB available, below the 352 MiB deployment preflight. The full release remains gated on a fresh passing memory check, authenticated UI/ownership acceptance, TPM hardware verification, independent MFA-key recovery, full security/UI acceptance, and final owner acceptance.

## Channel-matched release downloads · 2026-12-09

- Desktop now enables the public package download only when the API catalog and Website manifest agree on channel, version, byte size, and SHA-256, and the package channel matches the locally selected update channel. Otherwise the UI explains why download is unavailable. Regression assertions cover the comparison and download gate.
- Full Release build passed with 0 warnings/errors; Desktop Smoke passed; `git diff --check` passed.
- Local paired candidates: Desktop `artifacts/AstatRadon-0.5.0-channel-download-20261209r1-win-x64.zip` · 149,551,649 bytes · SHA-256 `41B95D3C57F98056E4F22EF9D9BCBA0DD8213907F4283D48D8B1DD92D567D50B`; Website `artifacts/candidates/channel-download-20261209r1/AstatRadon-Website-0.5.0-channel-download-20261209r1-candidate.zip` · SHA-256 `D8D416E834D04CC384ABC40C6368E7C780F26D785B608752B68DB25A586E531E`; server prep `artifacts/AstatRadon-Server-Release-0.5.0-channel-download-20261209r1-preparation.zip` · 208,834,597 bytes.
- Bundle verifier passed: 821 Desktop entries, all 12 Website chunks reconstruct the exact Desktop archive, and 398 API plus 74 Website files; no secrets/PDBs. Candidate archives are local preparation only. Public release metadata/downloads are unchanged; global acceptance gates remain open.

## Cross-suite acceptance checkpoint · 2026-12-09

- Full Release solution build: passed with 0 warnings and 0 errors. Desktop Smoke suite: passed. Website suite: all 27 checks passed. ServerChecks security suite: passed.
- Isolated PostgreSQL/API integration completed with exit code 0 and 488 PASS assertions. Coverage included additive migration/data preservation, release URL validation, authorization and role hierarchy, MFA/recovery, session rotation/revocation, Device Trust enrollment and login, and authentication rate limiting. Test fixtures were removed by the harness.
- Local email integration completed the register, email confirmation, login/logout, refresh, forgot-password, and reset-password flows against Mailpit; no production mail service or database was used.
- Remaining acceptance gates are still open: broader authenticated visual/role review on the requested second display, TPM hardware runtime, independent production MFA-key recovery, full UI/localization audit, and final owner acceptance. No public release package was changed.

- Earlier paired candidate: Desktop `channel-download-20261209r1` · 149,551,649 bytes · SHA-256 `41B95D3C57F98056E4F22EF9D9BCBA0DD8213907F4283D48D8B1DD92D567D50B`; Website · 148,864,296 bytes · SHA-256 `D8D416E834D04CC384ABC40C6368E7C780F26D785B608752B68DB25A586E531E`; Server preparation · 208,834,597 bytes · SHA-256 `79E29911CF56919403248C37D9829A6336A67F04BA78FA131E4031035A50609E`. The Desktop package contains the channel-matched-download guard; all 12 Website chunks reconstruct it exactly. Bundle verification passed; public Beta metadata/download remain unchanged pending acceptance gates.

- Latest reproducible paired candidate (source committed as `aa29001`): Desktop `artifacts/AstatRadon-0.5.0-channel-download-20261209r2-win-x64.zip` · 149,551,631 bytes · SHA-256 `410E12004C49A99F23E6B3436019B10290BB9FA39C5B607027A27C3DA1D79340`; embedded Desktop assembly version `0.5.0.0`, product version `0.5.0+aa29001ecf7cbbc6f53ab80ac0cda64caba7b5b5`. Website `artifacts/candidates/channel-download-20261209r2/AstatRadon-Website-0.5.0-channel-download-20261209r2-candidate.zip` · 148,864,278 bytes · SHA-256 `D721889A43B0629615C9CC13421AAA18AA8C00409672F2DF81588697AEEB3B2F`; Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-channel-download-20261209r2-preparation.zip` · 208,834,878 bytes · SHA-256 `48C208FF46B3DBE5A44988850B197CABCC3FF7624D2BE21F3C11851E9CDBB412`. Bundle verifier passed 821 Desktop entries, all 12 chunks, 398 API + 74 Website payload files, licenses, and no secrets/PDBs. Local staging only; production release metadata remains unchanged.

## Second-display UI smoke · 2026-12-09

- Identified `DISPLAY2` at 1920×1080 and confirmed the tested window was positioned there. Gateway → Profile → Releases navigation worked; the user-provided test account signed in and the app returned to its signed-out Gateway state afterward. No profile, role, moderation, or release data was changed.
- The available window was the historical `AstatRadon-Overhaul-FinalCheck` binary showing version `1.0.0`, not the current `0.5.0` candidate. Its Releases page showed the Beta package but also reported “release catalog unavailable”, while independent public HTTP checks of `/releases` and `/api/releases` returned HTTP 200 with the two current records. This is an open follow-up for the current candidate; this old-build observation is not counted as current UI acceptance.

## Release and security gate recheck · 2026-12-09

- Public homepage, Releases, API health, API release catalog, and download manifest all returned HTTP 200. Releases page contains the Alpha channel option. The API catalog deserializes as two `System.Text.Json` release objects; the current Beta 0.5.0 entry exactly matches the Website manifest version, channel, size (149,011,451 bytes), and SHA-256 (`DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`).
- Current API health reports `ready`, build hash `21C35F4E05922F4DC9450455FFD0095C0A9501490434C5B6A77CB32BE25FD51E`.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` checked all eight projects against NuGet.org and found no vulnerable packages.
- Host reports no TPM present or ready; hardware-backed Device Trust acceptance cannot be performed on this machine. Current candidate remains staged, and production Beta metadata/downloads are unchanged.

## Release catalog client regression · 2026-12-09

- Desktop Smoke now exercises `AccountClient.GetPublicReleasesAsync()` through an isolated HTTP handler. It asserts the exact public `/releases` request and parses the version, channel, byte size, and SHA-256 fields that the 0.5.0 download gate relies on.
- Desktop Smoke passed with this assertion. This verifies the current candidate's API client path independently of the earlier historical-binary UI observation; current-candidate interactive UI acceptance remains open.

## Signed-in Desktop acceptance follow-up · 2026-12-09

- On DISPLAY2, the refreshed portable 0.5.0 candidate accepted the explicitly supplied test account and rendered the redesigned Workspace navigation. Releases fetched the live API catalog and Website manifest; both reported Beta 0.5.0 with SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669` and 149,011,451 bytes. With local channel Stable, the UI correctly withheld Beta download and automatic installation remained disabled because publisher signature verification is unavailable.
- Restored and verified the test account's local update channel as Stable. Settings exposed all planned categories and saved channel changes locally. Read-only review of Admin Overview, user lookup, role catalog, moderation queue, and audit history succeeded; no account, role, release, or moderation records were changed. The test account was signed out afterward. Login events are retained in the server security history as expected.
- A separate source Release build on DISPLAY2 reported its default assembly version `1.0.0`; this was not the packaged 0.5.0 candidate and was not used as release evidence. Earlier UI Automation attempts against off-screen navigation entries were unreliable; with the menu scrolled into view and the window maximized, page navigation worked and no settings failure was reproduced. The current 0.5.0 signed-in review is partial, not a complete accessibility or authorization acceptance.
- Remaining release gates: TPM-equipped hardware test, independent production MFA encryption-key recovery, full signed-in non-admin and accessibility/DPI review, and owner acceptance. Production release metadata/downloads and the public package remain unchanged; refreshed candidate artifacts remain local staging.

## Second-display responsive Gateway check · 2026-12-09

- On DISPLAY2, snapped the separate source Release build (assembly version 1.0.0, not the packaged 0.5.0 candidate) to 960×1040. The Gateway remained readable, and Tab/Enter opened guest mode without credentials. In guest Arsenal, category cards wrapped to the narrower content width and the context pane disappeared without horizontal clipping; the local Academy/CTF catalog opened and described the tasks as offline. No tool was run and no CTF answer was submitted. Restored the window to 1920×1040 afterward. Signed-in narrow-width layout and alternate DPI scales remain unverified.
- Keyboard focus outlines visibly moved through password, show-password, sign-in, confirmation-resend, and guest controls, but the captured UI Automation `focused_element` stayed on the email field throughout. This capture mismatch means screen-reader focus synchronization still needs independent validation; it is not counted as an accessibility pass. No account or release data changed.

## Public development-disclosure audit · 2026-12-09

- Re-ran `node tests/Website/test-public-development-disclosure.cjs`. It passed across 161 public Website/Desktop text sources, including the public changelog, README, Website source assets, and Desktop user-facing text. No prohibited development-tool or source-recovery disclosures were found; internal provenance and recovery documentation were not included in the public scan.

## Desktop idle resource sample · 2026-12-09

- On the separate source Release build in guest Arsenal/Academy, a five-second idle sample measured 140.3 MiB working set, 80.2 MiB private memory, and 0.000 seconds of CPU delta. This is a single idle point, not a startup, active-tool, multi-session, or comparative performance benchmark; it supports no broader performance claim. The UI was not restarted and no user data was involved.

## Safer Intelligence Map rendering · 2026-12-09

- Replaced the map section's static HTML string with explicit DOM construction and `textContent`; dynamic map records and RDAP details already used text nodes. The safe-DOM regression now guards the map initializer as well as the existing Control Center, tools, and error paths. Bumped the map script cache key to `20261209-safe-dom-r2`.
- `node --check` passed for the map script. All 27 `tests/Website/test-*.cjs` checks and all 8 `sites/astatradon/tools/test-*.cjs` checks passed; `git diff --check` passed.
- This is a static Website change only. It does not alter API behavior, accounts, databases, release downloads, or the Desktop package. Continue using the existing immutable-root deployment and preserve a rollback snapshot.

## Intelligence map safe-DOM update · 2026-12-09

- Active immutable root: `/srv/astatradon/releases/site-20261209-safe-map-dom-r1/root`; `/srv/astatradon/current.rollback-safe-map-dom-20261209` points to the exact previous root `/srv/astatradon/releases/site-20261209-alpha-channel-r1/root`.
- Root-only pre-switch snapshot: `/srv/astatradon/backups/site-safe-map-dom-20261209r1`; its SHA-256 manifest verified the previous `intelligence/index.html` and `intelligence/map.js`. Only these two files were replaced in the hard-link clone. No API binary, PostgreSQL/account data, release catalogue, download package, Desktop build, or Nginx configuration was changed.
- `nginx -t` passed before and after the atomic switch; Nginx/API/PostgreSQL are active. HTTPS homepage, `/intelligence/`, cache-busted `map.js?v=20261209-safe-dom-r2`, API health, API catalogue, and Website release manifest returned HTTP 200. API health is `ready`; the live JavaScript SHA-256 is `15ED988BC761B999C525FD59281E0D7460EF9BBBED9CCE1276EC7B14F74CB995`, matching the staged file. API Beta 0.5.0 and Website manifest remain at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- All 27 Website-suite checks and all 8 Website-tool checks passed; map JavaScript syntax and `git diff --check` passed. GitHub implementation checkpoint: `14f091c`.

## Paired candidate refresh · Intelligence Map safe-DOM · 2026-12-09

- Refreshed local Website candidate from the newly deployed Website source and the already verified Desktop archive. Desktop archive: `artifacts/AstatRadon-0.5.0-channel-download-20261209r2-win-x64.zip` · 149,551,631 bytes · SHA-256 `410E12004C49A99F23E6B3436019B10290BB9FA39C5B607027A27C3DA1D79340`.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-safe-map-dom-20261209r1-candidate.zip` · 148,864,601 bytes · SHA-256 `591E1C6F0FFCD1902C3EA955947C4423BE1FFACD0C14B77A0F67F33935F436BC`; its 12 download chunks reconstruct that exact Desktop archive.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-safe-map-dom-20261209r1-preparation.zip` · 208,836,603 bytes · SHA-256 `586AD8740289A1DB9FFB9FA95E217CACDDAA015E7067A44346ECD3D19FE56EC6`. Cross-bundle verifier passed: 821 Desktop entries, 398 API files, 74 Website files; third-party license inventories complete; no secrets or PDBs.
- Candidates remain local staging. The existing public Beta package/catalog and Desktop production download were not changed; 0.5.0 publication remains gated by the open hardware, independent recovery, non-admin/accessibility, and final-owner acceptance checks.

## Admin-route authorization audit regression · 2026-12-09

- Source-level review found the ServerChecks route scanner treated any later `Authorization` string in Program.cs as proof that the final admin endpoint had authentication. Tightened route-boundary extraction, added an explicit trailing-helper fixture, and now recognize only in-handler actor/token retrieval plus a concrete permission/owner check. The platform-settings path now correctly counts `ReadLockedActor` and its configured-Owner identity check.
- `dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --configuration Release` passed all checks, including the complete admin-route inventory, role hierarchy/Owner protections, TOTP/Device Trust policy, and fail-closed endpoint checks. `git diff --check` passed.
- The audit did not find an API authorization bypass. This changes only regression coverage; no Website, API runtime, database, or production service was changed.

## MFA enrollment step-up authentication · 2026-12-09

- Source audit found that an authenticated session alone could create a pending authenticator secret. `/account/mfa/enroll` now requires the account password and verifies it against the signed-in account before generating or persisting a TOTP secret. Missing password returns 400, an incorrect password returns 401, and valid re-authentication preserves the existing enrollment response. No schema change is needed.
- Added integration cases for missing/wrong/correct password, verified rejected attempts create no pending secret, and retained the missing-encryption-key fail-closed check. Added a `ServerChecks` source-order regression guard that ensures password verification precedes TOTP secret generation.
- API Release build passed with 0 warnings/errors; `ServerChecks` passed. Full `scripts/Test-CommunityApi.ps1` passed with exit code 0 on an isolated copy of the PostgreSQL test cluster (loopback PostgreSQL 55450/API 17050). The harness verified MFA enrollment, TOTP/recovery login, replay rejection, Device Trust, account ownership, and all Community API cases; test services were stopped after completion. Production data was not used.
- The shared full-solution build initially hit Desktop PID 9516's shared-output lock; the process was left running. A separate `BaseOutputPath` Release build of the full solution then passed with 0 warnings/errors, and Desktop Smoke passed. API Release build and `ServerChecks` also passed. No production API or static Website deployment was made, and the 0.5.0 publication gates remain open.
- Refreshed and verified the paired local preparation bundle: Desktop archive 149,552,717 bytes (`40C0A1EE3BF13E0C32E272695A8FC323CCA6BC6C07B6B6F3485C2376C6F19265`); Website archive 148,865,759 bytes (`C2EA8CA770575AD5C2EC6E839AC00C2735538DA92268522035D77DFBB49DB4E7`); server preparation 158,929,327 bytes (`6D67630BAF2FA8D2689DD6256929BB3822F90A3F877D5256D8D8A30B027FA2C1`). The server package contains 70 API files and 74 Website files; manifest verification passed with complete notices, no secrets, and no PDBs. Candidate API DLL SHA-256: `8869E6652FFDE6AE9E6C619F6A96C8D34F767943EDF3236A74923B8E699004E6`.

## Latest CVE ordering · 2026-12-09

- The Intelligence Map previously received NVD's default ascending results window, which surfaced 1988–1990 records as the “latest” vulnerabilities. The API now calculates the final bounded page using `totalResults` and `startIndex`, then returns it newest first. Exact CVE-ID lookups remain a single-result query; keyword searches use the same bounded newest page.
- `NvdResultWindow` checks cover empty/exact/full/partial pages, end offsets, and invalid bounds. ServerChecks passed; the API Release build completed with 0 warnings and 0 errors. The full solution build was interrupted because the Desktop app was running and locking its output; no application was closed. Linux x64 API publish completed, and the Website/Server candidate bundle verifier passed with no PDBs or secrets.
- Production API before the switch returned 442,712 NVD matches but its first records were published in 1988–1990, confirming the defect. Production API was active and ready; 3,407,773,696 bytes were free on `/opt`. The public Website already consumes this API route, so the endpoint correction updates its live Intelligence Map without changing static Website files, account data, Nginx, release manifests, or the Desktop package.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-cve-latest-20261209r1-candidate.zip` · 148,864,601 bytes · SHA-256 `9E4D826896CC064581E4D2692067E5BFFC7377DBF4743EE29ED523CC20D5BC9A`. Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-cve-latest-20261209r1-preparation.zip` · 158,928,483 bytes · SHA-256 `651C61F43934F8DAA52D500AE6211D7778723796726A6859FD7C9E2564FEBB69`. Bundle verification passed: 821 Desktop entries, 70 API files, 74 Website files; license notices included; no PDBs or secrets.
- The public 0.5.0 Beta package/catalog remains unchanged. This API behavior update does not close the outstanding non-admin UI, TPM, independent MFA recovery, accessibility/DPI, or final owner-acceptance gates.

- Production API deployment completed on 2026-12-09 as /opt/astatradon/releases/api-0.5.0-cve-latest-20261209r1. The previous target is preserved in root-only backup /opt/astatradon/backups/api-cve-latest-20261209r1/ and rollback link /opt/astatradon/current.rollback-cve-latest-20261209r1. Manifest verified all 70 files before switching. Health is ready, homepage returns 200, and live /intel/cve shows 12 most recent NVD records in newest-first order (2026-12-08 23:18:31 through 23:18:28). Website API consumers receive the corrected feed; static website files and public 0.5.0 package/catalog were unchanged.

- DISPLAY2 Desktop map visual/automation recheck after the API switch: clicked “Загрузить CVE / KEV” to bypass the old in-memory response. The map then rendered 12 NVD records dated 2026-12-08 23:18:31–23:18:28 in descending order; prior cached rows from 1988–1990 were replaced. Guest mode remained active, and no IOC, IP, credential, or account data was submitted.

## CVE pagination fallback follow-up · 2026-12-09

- The NVD response's totalResults field is optional in the parser now: if absent, the API derives the count from the returned vulnerabilities array. This prevents a valid NVD page from being labelled with a zero total; page selection and newest-first ordering are unchanged.
- ServerChecks passed again, and the API Release build completed with 0 warnings and 0 errors. Updated server preparation passed bundle verification (70 API files, 74 Website files; no secrets/PDBs).
- API r2 is active at /opt/astatradon/releases/api-0.5.0-cve-latest-20261209r2. Root-only record: /opt/astatradon/backups/api-cve-latest-20261209r2/. Rollback symlink: /opt/astatradon/current.rollback-cve-latest-20261209r2 → /opt/astatradon/releases/api-0.5.0-cve-latest-20261209r1. API r1 continues to retain the previous 2026-12-08 target behind its own rollback symlink.
- Health is ready with build hash 64A72C9BCEC710F747DE18F2D538420D0E0DF3333D032E40FC2301CD453AAD02. Live CVE returned 12 newest-first records and Website release manifest still matches the existing Beta package at SHA-256 DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669.
- Updated Website candidate: artifacts/candidates/AstatRadon-Website-0.5.0-cve-latest-20261209r2-candidate.zip · 148,864,601 bytes · SHA-256 01FD1BCAEE595E43F11BF23B3F94043F98CD133AB698D5D39353F5B29D192335. Server preparation: artifacts/AstatRadon-Server-Release-0.5.0-cve-latest-20261209r2-preparation.zip · 158,928,965 bytes · SHA-256 F6C8FC3675CCF20DD30030DE2D7F2282242D6EA30C82641E027ECBFE089C08F7. Full 0.5.0 catalog/package publication remains gated.

## NVD response validation · 2026-12-09

- Hardened the NVD parser against a malformed `totalResults` type, negative values, and values beyond `Int32`; it falls back to the bounded `vulnerabilities` array count. Added six parser fixtures. ServerChecks passed; API Release build completed with 0 warnings/errors.
- Commit `a31904f` is pushed to the working GitHub branch. Linux API DLL SHA-256: `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. The public Website consumes this API route, so the live map receives the same defensive parser without changing static page files or release metadata.
- Deployed as `/opt/astatradon/releases/api-0.5.0-cve-count-robustness-20261209r1`. The previous r2 API remains active as rollback target at `/opt/astatradon/current.rollback-cve-count-robustness-20261209r1`; pre-switch DLL hash and target are preserved in root-only `/opt/astatradon/backups/api-cve-count-robustness-20261209r1/`.
- Verified API health `ready`, Homepage and Intelligence page HTTP 200, active DLL hash, and `/intel/cve` returning 12 newest-first records across 442,712 matches. No database, Nginx, Website static files, account data, or public package/catalog changed. During restart the initial executable lacked its Linux execute bit; corrected it to 755 and confirmed service recovery.
- Paired Website candidate and server preparation were refreshed and bundle-verified (821 Desktop entries, 398 API files, 74 Website files; no secrets/PDBs). Full 0.5.0 release acceptance remains gated by the outstanding owner/non-admin/hardware/recovery checks.

## NVD pagination fail-closed candidate · 2026-12-09

- Commit `35f75ed` requires valid, non-negative integer `totalResults` before selecting NVD's newest page. Missing, malformed, negative, or overflowing pagination metadata now returns a controlled 502 instead of treating the first (oldest) NVD page as the latest. `ServerChecks` includes route-level malformed and valid-empty response cases; Release build and `git diff --check` passed.
- Refreshed paired candidate preparation: 821 Desktop entries, 70 API files, 74 Website files; manifest checks passed with no PDBs or secrets. API apphost SHA-256 `0E22E8D89D752CFADF10816ADDD53009E041CDE55A44728EDD4A1B6433A38B76`; deploy archive SHA-256 `AB046EB1BCE54EF3C571463376169376CD2976B90F33E7D35F0CABA3CD9DC43E`.
- Production switch was attempted with a manifest-verifying deployment script and automatic symlink rollback. During restart, the kernel OOM killer terminated a PostgreSQL client backend running a read-only login-history query; PostgreSQL entered crash recovery and systemd waited on its database dependency. The active API symlink was restored to `/opt/astatradon/releases/api-0.5.0-cve-count-robustness-20261209r1`, and the saved rollback target is the same known prior release. A PostgreSQL process restart was requested to clear its stuck shutdown state.
- During the incident, SSH accepted authentication but did not open a command channel, and the HTTPS health probe timed out. No database files, account data, Nginx configuration, static Website files, release catalog, or public download package were edited.
- After the incident, the portable Desktop candidate was visually reviewed on the owner's second display: Arsenal and Academy navigation worked, Investigation controls rendered, the DPAPI-local-storage notice was readable, and opening then cancelling the new-case dialog created no data. Authenticated flows were not attempted while API health remained unavailable.
- Recovery follow-up: PostgreSQL recovered and `/health` returned `ready` on the prior API DLL `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. Homepage and `/intelligence/` returned HTTP 200. `/intel/cve` returned HTTP 200, 12 results from 442,712, newest publication `2026-12-08T23:18:31.250`, oldest `2026-12-08T23:18:28` (newest-first). Do not retry the new API deployment until server memory is sufficient; the API currently serves the prior known-good release. Inspect any staged immutable release and root-only snapshot before a retry.
- Added `scripts/deploy-api-release.sh` as the reusable API deployment path. It verifies active/previous release identity, PostgreSQL and API state, checks at least 352 MiB available RAM and 1 GiB free disk before touching staging, verifies ZIP and manifest hashes (including byte-for-byte equality with the archive-embedded manifest), restores the Linux execute bit, and rolls the symlink back if restart or bounded health checks fail. `bash -n` and `git diff --check` passed. Production preflight-only runs with intentionally invalid expected hashes exited 75 at 35–36 MiB available RAM before extraction or filesystem changes, confirming that the VPS currently blocks deployment safely.
- Refreshed regression run: `dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj -c Release` passed, including the NVD route rejecting a response without pagination metadata. All 35 Website and Website-tool test invocations passed. Production stayed on the prior API release; no Website static change or catalog publication was made.

## Desktop login notification polling is opt-in · 2026-12-09

- New Desktop profiles now leave automatic login-history polling disabled unless the user previously saved `true`; explicit opt-in remains respected, and the history view stays manually available. This avoids background account-history requests on every new installation while preserving an existing local preference.
- Desktop Smoke passed, including the default-off and explicit-opt-in assertions. The first portable package attempt could not publish because Desktop process 9516 held the shared Release output files; no running app was closed. The final candidate was built successfully in an isolated worktree.
- Built the Desktop archive in an isolated worktree: `artifacts/AstatRadon-0.5.0-login-poll-optin-20261209r1-win-x64.zip` · 149,541,558 bytes · SHA-256 `256FE342E0E62EE5E940CC90626965A6DDF027EDFC94CC1C7F931DBD669E4C14`.
- Refreshed the paired Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-login-poll-optin-20261209r1-candidate.zip` · 148,855,889 bytes · SHA-256 `96FDD575F1FBE07E33A38AF81DD46BAD3EFE3E148AC032696137456CA27B774C`. Its 12 chunks reconstruct the exact Desktop archive; the live Website source has no UI/content delta for this Desktop-only preference.
- Prepared a matching local API/Website/Desktop bundle: `artifacts/AstatRadon-Server-Release-0.5.0-login-poll-optin-20261209r1-preparation.zip` · 158,896,171 bytes · SHA-256 `7A69AC02AE0FA7876E81E58778370449C6E18F492BE474B9B7AAD76E4D13F271`. Cross-archive verification passed: 821 Desktop entries, 70 API files, 74 Website files; third-party notices are present, `secretsIncluded=false`, and no PDBs or secrets are packaged.
- Production remained on the known-good API; the new fail-closed API candidate was not deployed because VPS memory remains below the deployment guardrail. The public release catalogue/download and static Website were not changed. The candidates remain local staging pending the hardware, independent recovery, non-admin/accessibility, and final-owner acceptance gates.
- Live recheck: homepage, `/intelligence/`, `/health`, and `/intel/cve` returned HTTP 200; API health was `ready` on build `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. The NVD route returned 12 records from 442,712, newest `2026-12-08T23:18:31.250`. The public Website manifest still binds the existing 149,011,451-byte Beta package (`DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`), so the new paired candidate was not published.

## Guest navigation spot check · 2026-12-09

- On the previously verified second-display Desktop window, confirmed the guest Investigations page and its local-only/DPAPI storage notice, opened General Search and verified initial focus in the search field, closed it with Escape, then navigated to Arsenal. No search query, tool, case, or account action was submitted.
- At the captured full-window size, the 14 Arsenal category buttons wrapped into two rows without clipping the main content. A follow-up snap to half-screen width (about 960 px) hid the context pane at the configured breakpoint and wrapped the category buttons across rows; the main content remained visible without horizontal clipping. Restored the window to maximized size and confirmed the full context copy was visible. The first screenshot's apparent text truncation was an artifact of its crop, so no layout change was needed.
- Repeated the keyboard check in guest mode: after Tab advanced the visible ring from the search field to the first tool action and favorite button, UI Automation still reported the search field as focused. This confirms the known focus-reporting discrepancy is not limited to the signed-in page, but does not yet distinguish the app provider from the screen automation layer; validate with a native screen reader before treating it as an application defect.
## Imported-tool download DNS rebinding · 2026-12-09

- Closed a DNS time-of-check/time-of-use gap in imported HTTPS ZIP downloads. The connection callback now validates the resolved public IP and opens the socket to that exact IP, preventing a second DNS lookup from selecting a private address. Redirects/proxies remain disabled and TLS validation remains standard.
- Desktop Smoke passed, including public IPv4/IPv6, private, loopback, link-local, CGNAT, reserved, documentation, IPv6 ULA, and 6to4 cases. `git diff --check` passed.
- The normal shared-output build initially hit the already-running `AstatRadon.Desktop` process (PID 9516); it was left open and the build was moved to a separate checkout on A:. Full Release solution build completed with 0 warnings/errors, Desktop Smoke passed, and all 27 canonical Website and 8 Website-tool regression scripts passed.
- Refreshed local candidates: Desktop 149,552,717 bytes · SHA-256 `40C0A1EE3BF13E0C32E272695A8FC323CCA6BC6C07B6B6F3485C2376C6F19265`; Website 148,865,759 bytes · SHA-256 `C2EA8CA770575AD5C2EC6E839AC00C2735538DA92268522035D77DFBB49DB4E7`; server prep 158,905,512 bytes · SHA-256 `AE76D8998F7552C8C4E6A745D9B24634640012559968F032109CDFA1FB8B6B58`. Bundle verifier passed 821 Desktop entries, exact 12-chunk Desktop reconstruction, 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- Website source did not need a content change for this Desktop-only fix; the refreshed Website candidate is built from the current canonical source and includes the matching Desktop package chunks. Production Website/API/catalog/package remain unchanged until the acceptance gates pass.

## Workspace MFA sign-in · 2026-12-09

- Community sign-in now accepts the shared API's optional authenticator or recovery code. If the backend requests MFA, the form explains the next step and focuses the code field. Successful login clears both password and one-time code; logout or session expiry clears both as well.
- Updated both canonical Website and API-served Workspace files byte-for-byte. The new login script cache key is `20261209-mfa-login-r1`.
- All 27 Website regression scripts passed, including credential/session clearing, API error display and localization. All 23 JavaScript files in the static Website candidate passed `node --check`; candidate Workspace HTML/script hashes match source (`190ECD3DFC757E74010CF5D27655512BFC03621413703DBA543E0052E4C42B5B`, `9CA9C0AB3CDBE67F3341D3C2226CE43FBB8653A0DE89216AE6148083289AE97D`). Candidate ZIP `artifacts/candidates/AstatRadon-Website-0.5.0-workspace-mfa-20261209r1-candidate.zip`: 148,866,130 bytes, SHA-256 `A48A1C70E020BEA8EDA9319C6BD05848C77291BB1A6E8DF1049AE7CCB8CA4794`. Its existing release manifest still binds the previously verified 149,552,717-byte Desktop archive; download chunks and public release metadata are unchanged.
- Added a runtime form regression for the MFA challenge and successful login cleanup. All 28 canonical Website regressions and 8 Website-tool regressions pass.
- Production was not changed. The read-only SSH probe stalled before returning host state, so a fresh server recovery snapshot and atomic rollback target could not be verified. Publish only after connectivity and that recovery preflight are restored.

## Desktop second-display review · 2026-12-09

- Confirmed on active DISPLAY2 at 1920×1080: the login view explains TOTP behavior, guest mode opens Arsenal, the sidebar and category grid remain visible, and the account menu is disabled while unauthenticated. No credentials, search terms, or account actions were submitted.

## Workspace MFA static publication · 2026-12-09

- Published only the Workspace login HTML and script in immutable root `/srv/astatradon/releases/site-20261209-workspace-mfa-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-workspace-mfa-20261209r1` points to `/srv/astatradon/releases/site-20261209-role-gate-r2/root`.
- Root-only snapshot `/srv/astatradon/backups/site-workspace-mfa-20261209r1` (mode 700) preserves both previous files and a verified SHA-256 manifest. Nginx syntax passed before and after the atomic symlink switch. The deployed Workspace HTML and JS hashes match the tested candidate; public `/`, `/workspace/`, and the versioned Workspace JS returned HTTP 200.
- `/api/health` timed out during post-publish checks, while the API and PostgreSQL units reported active and PostgreSQL reported accepting connections. A read-only upstream probe also observed API restarts and very low available memory. No API binary, database, Nginx configuration, catalog, or Desktop download was changed, and no service was restarted. This requires a separate low-memory API recovery after the VPS capacity upgrade; static login loads, but authentication/server-backed features depend on the API recovering.
- After publication, the entire Release solution built in an isolated output directory with 0 warnings and 0 errors. ServerChecks passed (including MFA enrollment password re-authentication) and Desktop Smoke passed. All 28 canonical Website and 8 Website-tool regression scripts also passed.

## Bounded API database health probes · 2026-12-09

- Both `/health` and `/api/health` now share a database readiness probe with a three-second cancellation and command timeout. PostgreSQL exceptions and probe timeouts return 503; successful responses preserve their existing shape. Normal API database commands are unchanged.
- ServerChecks covers a PostgreSQL failure, a deliberately non-completing probe, and the HTTP health route when no database is configured. The full ServerChecks executable passed; Release build completed with 0 warnings and 0 errors. The isolated-output run was not suitable for this legacy harness's source-root lookup, so the verified run used the standard Release output directory.
- This is a local candidate only. Do not deploy/restart the production API while VPS memory remains below the deployment guard; recheck after the planned RAM expansion.
- API startup's owner and custom-role reads now share the same bounded probe. When PostgreSQL refuses the connection or times out, the process logs a concise degraded-mode notice, continues listening, and both health routes return 503. A ServerChecks integration case starts the real API host against a reserved-then-closed local PostgreSQL port and confirms this behavior.
- The updated Release build and complete ServerChecks executable passed with 0 warnings and 0 errors.

## Current production health and dependency audit · 2026-12-09

- Fresh public HTTPS checks: the main page returned HTTP 200 (10,357 bytes); `/health` and `/api/health` each returned HTTP 502.
- Host-key-pinned, read-only VPS status: approximately 59 MiB RAM available, no swap, 3.03 GiB disk available; `astatradon-api` was `activating`, while PostgreSQL and Nginx were `active`. This supersedes older same-date capacity notes for current deployment decisions. No service or production file was changed.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` checked all eight projects against NuGet.org and found no vulnerable packages.
- Do not deploy or restart the API while it is activating and memory remains this low. After the planned VPS RAM expansion, recheck host state, current release targets, and rollback snapshot; validate this candidate against an isolated database/server before considering any production switch.
- Prepared local pair `artifacts/AstatRadon-Server-Release-0.5.0-health-bounded-20261209r1-preparation.zip` (158,931,615 bytes; SHA-256 `4DF1B0D9991AB7B423728F216AB6FF6E41EA52F733EDA6C5A4AD72FCB3383091`) from the bounded-startup API build. The release-bundle verifier confirmed 821 Desktop entries, all 12 Website chunks reconstruct the exact 149,552,717-byte Desktop archive, 70 API files, 74 Website files, complete third-party notices, `secretsIncluded=false`, and no PDB files. The API DLL SHA-256 is `231F7C63795180CDFBEB7E13368858A4605592EDC05C1E44FFE378CBA256E15A`. Candidate remains local and unpublished.

## Nexus brand preservation · 2026-12-09

- Kept “Nexus” as a product/brand name in the shared Russian localization and Desktop navigation/search labels. Added regression assertions in Desktop Smoke and both Website localization suites.
- Synchronized canonical Workspace and Control Center HTML into the API static assets, including refreshed gzip/Brotli Control Center HTML variants.
- Verification: all 28 Website regressions and 8 Website-tool regressions passed; Desktop Smoke and full Release solution build passed earlier in this work session; `git diff --check` passed.
- No production deployment was made in this step. The latest host/API probe shows low memory and unhealthy API readiness; static publication awaits a fresh rollback-path and Nginx preflight.
## Nexus brand Website candidate · 2026-12-09

- Rebuilt the Website candidate from the active release baseline Desktop r10e (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`), preserving its public version/catalog binding.
- Candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-nexus-brand-20261209r1-candidate.zip` · 148,866,082 bytes · SHA-256 `9A510776643A1E9C444DC15D6807051B2BB12D62B90FD58A24BC0F73CFF7E0C5`. All 12 chunks reconstruct the exact bound Desktop archive; gzip/Brotli Control Center HTML decompress to the candidate page.
- This local static candidate is ready for publication review. Production has not been changed: current HTTPS health probe timed out, and the pinned SSH session reached the host but the offered key did not complete authentication. No VPS files or services were changed.

## Nexus brand Website production publication · 2026-12-09

- Supersedes the preceding candidate-only status: fingerprint-pinned SSH authentication completed, the static Website patch passed host-side hash/file-count/symlink checks, and the active symlink now resolves to `/srv/astatradon/releases/site-20261209-nexus-brand-r1/root`. Rollback symlink `/srv/astatradon/current.rollback-nexus-brand-20261209r1` points to `/srv/astatradon/releases/site-20261209-workspace-mfa-r1/root`.
- Published only 18 changed static Website assets. The other 56 files were verified identical to the previous active Website tree. Public Desktop release manifest/catalog and all download parts remain byte-for-byte unchanged and still bind Desktop r10e (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). No API binary, database, Nginx configuration, or desktop package was modified; no service was restarted or reloaded.
- Nginx syntax passed before and after the atomic symlink switch. Post-switch public checks returned HTTP 200 for `/`, `/workspace/`, `/control/`, and the versioned Russian localization asset. Negotiated compressed Control Center HTML SHA-256 matches the staged file (`3a639ff09e54e06c9f1820316858ea19efe801b60e6a68d1cf46566459f69c70`); served locale asset SHA-256 matches staging (`85aceb6c6b351eb1305ea8481c66a7fc0bfe44c5e449e4d64d60d664cccdef6c`). `/health` returned HTTP 200 and `ready` after the switch.
- Current host snapshot at publication: Nginx, API, and PostgreSQL units active; PostgreSQL accepted connections; available memory was about 20 MB with no swap and `/srv` free space about 3.03 GiB. Keep API deployment/restart and full release publication gated until memory capacity and API stability are rechecked. This static update did not require a service restart.
- The user stopped desktop/browser interaction with Escape before a live visual check of the public Website could be completed. Automated public HTTP/hash checks passed; visual acceptance remains open. Paired 0.5.0 release acceptance and all previously listed TPM, independent MFA key recovery, authenticated ownership, and security/UI gates remain open.
- Verification follow-up: all 28 canonical Website regression scripts and `dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --configuration Release` passed. Live HTTPS `/`, `/control/`, `/health`, `/api/health`, and `/api/releases` returned HTTP 200; API health returned `ready`; homepage, Control Center, and health responses carried CSP and HSTS. Local `Get-Tpm` reports `TpmPresent=False` and `TpmReady=False`, confirming hardware TPM validation needs a different device.
- Follow-up regression rerun: all 8 Website-tool regression scripts and the complete Desktop Smoke executable passed. Smoke covered Gateway/startup auth, Device Trust fallback/revocation, admin capability gates, keyboard/accessibility, persisted settings, Workspace, Nexus, support, profile privacy, release-download safety, and non-destructive local-backup merges.

## Production Website outage recovery · 2026-12-09

- The public Website stopped loading because `nginx.service` had failed with `Result: oom-kill` at 10:05 UTC. The kernel log confirmed an nginx worker was selected by the global OOM killer. The API and PostgreSQL services remained active.
- Read-only checks showed the Nginx configuration passed `nginx -t`; the host had about 40 MiB available RAM and no swap. Restarted only Nginx once; it is active with two processes using 5 MiB at the immediate post-start sample. API and PostgreSQL were not restarted or modified.
- Verified from outside the VPS: `https://astatradon.online/`, `/health`, `/api/health`, `/api/releases`, `/download/release.json`, and `/control/` returned HTTP 200; API health reports `ready`. The live Beta 0.5.0 API catalog and Website manifest agree at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. Local HTTPS returned 200. The low-memory condition remains a production capacity risk; monitor after the planned VPS memory upgrade. This recovery did not change static files, API, database, release catalog, or Nginx configuration.

## MFA endpoint throttling hardening · 2026-12-09

- Added MFA enrollment, confirmation, and disable endpoints to the stricter authentication rate-limit group (10 requests per minute per source IP and endpoint, alongside the existing global API limit). This narrows brute-force exposure for one client while preserving current successful flows.
- Added a ServerChecks source regression guard for all three routes and a test-host request proving the middleware returns HTTP 429 on the first attempt beyond the configured limit. `dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --configuration Release` passed; the API Release build passed with zero warnings and errors; `git diff --check` passed.
- Prepared a paired Linux server bundle using the existing immutable Desktop dns-pinned r1 and Website dns-pinned r2 candidates. Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-mfa-throttle-20261209r1-preparation.zip` · 158,932,070 bytes · SHA-256 `810F7362D095CC6DFD83394C166BCDCF93FE985674538B56E232BCC314AED051`; API DLL SHA-256 `3B3F6227A2B74A621A9AE389846AE1429464EC5D97DACB18A699E00E9F1CAE29`. Cross-bundle verifier passed 821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- This is a source-side API change only. It has not been deployed: the production VPS remains critically short on RAM (about 37 MiB available, no swap), so API restart/deployment remains gated. The public Website does not require a static change for this backend-only change; production Website availability was separately restored and verified above.

## Dependency vulnerability audit · 2026-12-09

- Ran `dotnet list AstatRadon.sln package --vulnerable --include-transitive` against `https://api.nuget.org/v3/index.json`. All eight solution projects reported no vulnerable packages in the current advisory data.
- The repository contains no npm `package.json` or package lockfile; Website JavaScript has no separate npm dependency tree. This verifies the NuGet dependency inventory at this point in time and does not replace future update checks or OS/runtime patching.

## MFA rate-limit path normalization · 2026-12-09

- Regression review found ASP.NET route matching accepts case and trailing-slash variants while the limiter partition used the raw path string. That allowed equivalent route spellings to consume separate per-IP limits or skip the authentication limiter. Test coverage also exercises percent-encoded route characters, which the host canonicalizes before middleware checks.
- Normalize rate-limited paths to lowercase and remove trailing slashes before both auth-path selection and partition-key generation. ServerChecks sends canonical, mixed-case/trailing-slash, and percent-encoded requests through one test host; all share the same budget and the next request receives HTTP 429. ServerChecks passed; API Release build passed with zero warnings/errors.
- Rebuilt and verified the paired candidate: `artifacts/AstatRadon-Server-Release-0.5.0-mfa-throttle-20261209r2-preparation.zip` · 158,932,278 bytes · SHA-256 `BC381DDFB7F483C1F9EC58212D28AC37FEA65210086899CB1253EB0D8C5D4ACA`; API DLL SHA-256 `9A9E659000F45B0C01B148F1ABC1CF2AA8B9E99B1A6758FEF79AB9448E2B507A`. Cross-bundle verifier passed. Production API was not deployed while memory remains critically low; static Website source was unchanged.

## One-time token URL and CORS audit · 2026-12-09

- Confirmed email and password-reset links place one-time tokens after `#`, which browsers do not send in HTTP requests or access-log URLs. Both browser scripts read the fragment, remove it from visible history before use, then POST the token in JSON; their API-served copies match the Website sources.
- Added these invariants to `test-auth-credential-clearing.cjs`; the targeted test passed. Source/config inspection found no API CORS middleware or CORS response-header configuration, keeping these account flows same-origin.

## Profile image decode memory guard · 2026-12-09

- The profile endpoint accepts PNG/JPEG/WebP avatar and banner uploads up to 8,388,608 decoded pixels. Under the API's general per-IP request limit, concurrent Skia decodes could multiply temporary memory use on the low-memory VPS.
- Added a process-wide, non-queueing semaphore around image validation. Only one request at a time can decode profile images; additional image-bearing profile updates receive HTTP 429 with `Retry-After: 1`. Text-only profile updates keep their existing behavior, and the gate is released in `finally` on both valid and invalid input.
- Added ServerChecks coverage for the single-slot gate, release path, and retry response. API Linux x64 Release publish completed; ServerChecks passed; all 28 Website checks and 8 Website-tool checks passed; `git diff --check` passed.
- Prepared bundle `artifacts/AstatRadon-Server-Release-0.5.0-profile-image-gate-20261209r1-preparation.zip` · 158,932,795 bytes · SHA-256 `A4BFE6B45E7917C8991509C7847A1C3017D13577EC1B3008F19FDC9DD976C759`; API DLL SHA-256 `4F704A26D1EDF0AB95BCDAAC9AA953ADD8A040A3197F99D1A593AE5ED6C35E50`. Cross-bundle verification passed with the existing DNS-pinned Desktop r1 and Website r2 candidates (821 Desktop entries, 12 Website chunks, 70 API files, 74 Website files; no secrets/PDBs).
- Backend-only source change. No static Website, public catalog/download, Desktop archive, production API, PostgreSQL, or VPS service was changed. Do not deploy/restart the API until VPS memory has been upgraded and rechecked; previous production snapshot had only about 26 MiB available and no swap.

## Login timing enumeration guard · 2026-12-09

- The login endpoint returned the same HTTP status for a missing/inaccessible account and a wrong password, but only real accounts incurred password-hash verification. This could expose account existence through response timing.
- Generate one random dummy password hash at API startup and verify the submitted password against it when the account lookup returns no eligible account. This preserves the generic 401 response and adds no persistent secret or per-request queue. Existing accounts continue to use their stored password hashes.
- Added a ServerChecks regression guard for dummy verification before the missing-account rejection. ServerChecks passed, the API Release build passed with zero warnings/errors, and the Linux x64 Release publish completed. The isolated Community/PostgreSQL test service is not present in this checkout (`.tools/services` absent), so that integration suite was not rerun.
- Superseding server bundle: `artifacts/AstatRadon-Server-Release-0.5.0-auth-timing-20261209r1-preparation.zip` · 158,933,228 bytes · SHA-256 `136ED9C813CEB8030E7208B0126A939CF39BC533D2D5BE8FC8B9A277E040AE7B`; API DLL SHA-256 `170AE60C8899BFFB4BD24FB9EA15AFD576FA46A86E9B404E04A8C41E8B6589A4`. Cross-bundle verification passed with the existing DNS-pinned Desktop r1 and Website r2 candidates.
- Not deployed. Production remains on the prior API while VPS memory is critically low; Website assets and public release metadata are unchanged.

## Registration and resend privacy on mail failure · 2026-12-09

- The resend endpoint previously returned HTTP 503 when an eligible account existed but SMTP delivery failed, while unknown or ineligible addresses returned HTTP 202. Registration had the same mismatch between a newly created account whose confirmation email failed and an already-used email. Both differences could disclose account state.
- SMTP failure now returns the same generic HTTP 202 as duplicate or ineligible account outcomes. Registration/resend database changes remain uncommitted, so failed mail does not consume a confirmation token and can be retried after service recovery.
- Added ServerChecks source regression guards for both generic mail-failure responses. ServerChecks passed; API Release build passed with zero warnings/errors; Linux x64 Release publish and cross-bundle verification passed. The isolated Community/PostgreSQL test service is unavailable in this checkout (`.tools/services` absent), so the mail-failure branch was not rerun end to end.
- Latest superseding server bundle: `artifacts/AstatRadon-Server-Release-0.5.0-auth-enumeration-20261209r3-preparation.zip` · 158,933,892 bytes · SHA-256 `D53C63FF747FCD718FAC90A12C12E2F335BBC231FBB59097636D68BB702A3466`; API DLL SHA-256 `604B5BDD50B0CBE5774CCA0A6F67708E22C3E3D41C54CD080C21A1D6A7ABFAAE`. Desktop DNS-pinned r1 and Website DNS-pinned r2 compatibility checks passed.
- Not deployed. This is API-only; no static Website or release metadata change was needed, and production API restart remains gated on VPS memory recovery.

## Production API availability check · 2026-12-09 11:26 UTC

- Read-only HTTPS checks found `/` and `/control/` returning 200 and the static `/download/release.json` returning 200. `/releases`, `/health`, `/api/health`, and `/api/releases` returned 502.
- A read-only VPS snapshot showed approximately 68 MB available RAM and no swap. The kernel journal recorded an OOM event that killed a PostgreSQL worker; `systemctl is-active` reported the API, Nginx, and PostgreSQL services as active, but public API routes remained unavailable on a follow-up check.
- No SSH command changed service state. To avoid worsening memory pressure, no additional SSH session, service restart, API deployment, or database operation was made. Recheck after the planned VPS memory upgrade or when an independent safe recovery path is available. The static Website and direct release manifest remain served.

## Community API integration recheck · 2026-12-09

- The complete Community API integration harness passed against an isolated PostgreSQL 18.6 UTF-8 cluster bound to loopback and local-only Mailpit. It covered current auth and MFA privacy changes plus authorization, Device Trust, community, support, progression, profile media, and public intelligence routes.
- One external RIPEstat request received HTTP 504; the endpoint correctly surfaced unavailability without fabricated results. No test assertion failed.
- Both test PostgreSQL instances and Mailpit were stopped after the run. The temporary databases were isolated from production. SMTP transport failure remains covered by source-level regression checks, not a forced SMTP outage integration test.
- This does not resolve the public API outage (502), low-memory production recovery gate, TPM-backed trust gate, or remaining visual/accessibility and owner acceptance checks.

## Source regression sweep · 2026-12-09

- All 28 canonical Website tests and all 8 Website-tool tests passed. The full Desktop Smoke suite passed, and ServerChecks passed on a sequential rerun after an overlapping build briefly locked a shared output file.
- These checks cover source-level regressions but do not replace the open hardware TPM, independent production MFA-key recovery, signed-in accessibility/DPI review, or final owner acceptance gates. No Website deployment or production release was made.

## PostgreSQL pool memory bound · 2026-12-09

- Replaced Npgsql's default pool capacity of 100 with an explicit default cap of 16, zero minimum connections, 60-second idle lifetime, and 15-second pruning interval. `Database:MaxPoolSize` can raise or lower the cap within 1–64; the rest of the configured connection string is retained. The bound is process-local, so each API instance has its own cap.
- ServerChecks, the API Release build, and the complete isolated Community API/PostgreSQL integration suite passed. The integration harness's auth throttling check now sends a concurrent burst to remain reliable across fixed-window boundaries.
- Reduced the public intelligence-response cache to a 16 MiB total cap and 2 MiB per-entry cap from 64 MiB/4 MiB. Oversized responses remain available without caching; Smoke tests assert the defaults. Full Release build, Desktop Smoke, ServerChecks, and isolated Community API/PostgreSQL/Mailpit integration passed.
- Built and verified paired server-preparation candidate `artifacts/AstatRadon-Server-Release-0.5.0-db-pool-20261209r4-preparation.zip` (158,901,236 bytes; SHA-256 `9DB45E9C63D8910ECA26E5AB88D890DE56A125C8B1D3BE117ADCE0E44B2A9CE8`; API DLL SHA-256 `86E61F6420A6DC362CEA9C9D9133066E728665A71ECE40FDC282613016E39265`). Bundle verification passed for all 69 API and 74 Website files and 821 Desktop archive entries, with no secrets or PDBs.
- Following the API update, the complete Release solution built with zero warnings or errors and the full Desktop Smoke suite passed. Website source did not change; its 28 and 8 regression checks had passed immediately before this API-only change.
- This is a candidate-side resource safeguard, not a diagnosis or fix of the current production outage. No production service or database was changed. VPS memory recovery and live API health checks are still required before deployment.

## Live service and dependency recheck · 2026-12-09

- Public HTTPS checks now return HTTP 200 for `/`, `/control/`, `/health`, `/api/health`, and `/api/releases`; this supersedes the earlier same-day 502 observation. No production service or data was changed during this check.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` completed against NuGet.org and reported no vulnerable packages in any of the eight projects. This is a point-in-time advisory check; continue checking before release.
- The current `db-pool-20261209r4` candidate additionally caps the public intelligence response cache at 16 MiB total and 2 MiB per entry. Bundle manifest and hash verification passed. Static Website content was unchanged, so there is no Website publication associated with this API-only update.
- GitHub branch `codex/astatradon-investigations-layout-20261204` now contains commit `629bba1` (`Reduce bounded intelligence response cache`). Unrelated pre-existing recovery and working-tree files remain untouched.
## Achievement localization coverage · 2026-12-09

- Cross-checked the server achievement catalog against exact keys in the Russian localization dictionary: 64 extracted English title candidates were all present; none lacked a translation. The Website source dictionary and API-served dictionary have identical SHA-256 hashes, keeping public-profile and API presentation aligned.
- ServerChecks independently enforces at least 60 unique achievement definitions and validates required metadata. No source change was needed for this audit.
## Achievement catalog localization regression · 2026-12-09

- Extended ServerChecks to require a Russian Desktop title for every server-defined achievement. It passed and reported 64 unique definitions with metadata and 64 translated titles.
- Extended the Website localization test to derive all achievement titles from the server catalog and require a Russian Website label for each. The targeted test passed; all 28 Website regression checks passed afterward.
- This adds a cross-component regression guard; no API, Website, or Desktop runtime behavior changed. Website deployment was not needed.
## VPS capacity recheck and localization guard · 2026-12-09

- Read-only SSH used the previously verified host fingerprint and the existing user-provided key. Website, API, PostgreSQL, and Nginx services were active. The server has 843 MiB RAM total, only 28 MiB available, and no swap; root filesystem has 2.9 GiB free. This confirms that API deployment/restart is still unsafe despite current public health checks returning HTTP 200. No production service, file, or database was changed.
- Added regression checks requiring every server achievement title to exist in both the Desktop Russian label map and Website localization map. `AstatRadon.ServerChecks` passed and reported 64 unique achievements/64 Russian Desktop titles. All 28 Website checks passed, including all 64 Website title mappings.
- The 0.5.0 candidate's Gateway was visibly confirmed on the identified 24-inch `DISPLAY2` and showed the expected required sign-in screen. Further sign-in interaction was interrupted by the user's Escape key; this remains a partial visual acceptance result.
## Profile image pixel budget · 2026-12-09

- Reduced the accepted profile-image decode cap from 8,388,608 to 2,097,152 pixels while retaining the existing 4096-pixel per-side ceiling and PNG/JPEG/WebP support. A maximum-size 32-bit bitmap now requires about 8 MiB of raw pixel memory rather than about 32 MiB, before decoder overhead.
- `AstatRadon.ServerChecks` validates a real small PNG and verifies an over-budget 2048×1025 PNG header is rejected before decode. Full Release solution build passed with zero warnings/errors; ServerChecks passed; all 28 Website regressions passed; Linux x64 server publish and cross-bundle verification passed.
- Prepared `artifacts/AstatRadon-Server-Release-0.5.0-profile-image-budget-20261209r1-preparation.zip`: 158,902,407 bytes; SHA-256 `26CF11E1D915B660CB0D31D539CA813EE125BBE1B1E950C93CF5EE5ACFBB3C6D`. API DLL SHA-256 `C9E6090C35E84B2F58533A636CD7EE2967139D622B1DD4829058E493D7C715D3`. Cross-bundle verification confirmed 69 API files, 74 Website files, 821 Desktop entries, matching manifests, and no secret/PDB entries.
- Not deployed: the last read-only VPS check found 28 MiB available RAM and no swap despite active services and healthy public endpoints. No Website assets changed in this API-only update.

## Control Center expired-session cleanup · 2026-12-09

- Protected pages previously remained visible after an API 401 if the stored refresh token had expired. Control Center now coalesces concurrent refreshes, validates replacement tokens, clears both tokens and login fields, removes the prior account identity, hides the admin shell, and returns to login after refresh failure or a second 401. The shell also cannot be revealed if loading the capability profile expired the session.
- Added runtime regressions for expired sessions, protected-panel cleanup, form/identity clearing, and parallel requests sharing one refresh. Website/API-served source files and gzip/Brotli mirrors were synchronized.
- All 28 Website regressions and 8 Website-tool checks passed. Static root `/srv/astatradon/releases/site-20261209-control-expiry-r1/root` is active with a root-only six-file backup and rollback to the prior capability-fetch root. Nginx syntax passed and live HTML/JavaScript hashes match the staged files.
- During publication, `/health` timed out and `/api/health` plus `/api/releases` returned 502. Read-only SSH showed only 22 MiB available RAM and no swap; production API was not restarted or modified. Full 0.5.0 acceptance gates remain open.

## Control Center attachment authorization path · 2026-12-09

- Follow-up source review found that Support attachment downloads bypassed the newly hardened Control Center `api()` path and therefore did not refresh or clear an expired session. Added a shared authenticated `apiResponse()` handler that preserves non-JSON bodies while using the same fail-closed 401 behavior. Attachment bytes remain streamed as blobs; no server or endpoint behavior changed.
- Added runtime coverage proving a binary request with a stale access token refreshes once and retries with the new token. All 28 Website and 8 Website-tool checks pass; canonical Website/API copies and compressed representations are consistent.
- Deployed static root `/srv/astatradon/releases/site-20261209-control-expiry-r2/root` with a verified root-only backup and rollback target at r1. Live HTML/JavaScript hashes match candidate and Nginx syntax passed.
- Public API availability remains intermittent/502 with critically low VPS memory and no swap. No service restart or API/database/account/release change was made. TPM, independent MFA key recovery, signed-in non-admin/accessibility/DPI acceptance, and final owner approval remain open.

## Post-publication production recheck · 2026-12-09

- Subsequent read-only HTTPS checks returned 200 for the homepage, Control Center, versioned Control Center JavaScript, API health, API release catalog, and public release manifest. The Control Center HTML and JavaScript still match the r2 candidate hashes.
- The API release catalog and Website manifest still agree on Beta 0.5.0: 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. No release data was changed.
- Nginx/API/PostgreSQL report active, but the VPS has about 30 MiB available RAM and no swap. Health recovered without manual service action; API deployment/restart remains gated until memory is increased and stable.

## Paired release candidates refreshed · Control Center support attachment · 2026-12-09

- Rebuilt the Website candidate from current source, then rebuilt the server preparation using the matching API publish and Website candidate. `Test-ReleaseBundle.ps1` passed with 821 Desktop entries, the 12 Website chunks reconstructing the exact 149,552,996-byte Desktop archive, 69 API files, and 74 Website files; no secrets or PDBs.
- Website candidate SHA-256 `5359B9750B06C06FE6B2A475055AA5FC4163D7790E3FB662E8B77FE04D24978B` (148,866,778 bytes); paired Desktop SHA-256 `50C5E6DF88D0C8BA7DD20A9223229F8F4362D77DBF85934B830EAB4C019B5AD6` (149,552,996 bytes); server preparation SHA-256 `6E937B69D55FC8C2AC764E052038A89F9745CEEC3E2FF86D208C5902EC529870` (158,880,798 bytes). Exact filenames and API DLL hash are in `docs/PRODUCTION_RELEASE_0.5.0.md`.
- These are local preparation artifacts, not a production release. Public download metadata, API binaries, database/account data, and Desktop package remain unchanged. Global 0.5.0 acceptance gates stay open.

## Profile image HTTP regression · 2026-12-09

- The isolated HTTP integration suite now also uploads a PNG header declaring 2048×1025 pixels and verifies HTTP 400 before decoding.
- All 491 Community API integration assertions passed on the isolated PostgreSQL/Mailpit environment. The dedicated PostgreSQL process was stopped cleanly after the run.
- This adds a test only. Production remains untouched, and deployment remains deferred until the VPS has safe memory headroom.

## Public release consistency recheck · 2026-12-09

- Read-only HTTPS probes for `/`, `/control/`, `/health`, `/api/health`, `/api/releases`, and `/download/release.json` all returned HTTP 200; API health reports `ready`.
- The current Beta 0.5.0 API catalog and Website manifest match: 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- No production files or data changed. This does not close the open runtime, hardware, recovery, accessibility, or final-owner acceptance gates.

## Desktop test-account flow · 2026-12-09

- The user-provided test account signed into the current Desktop candidate. Gateway transitioned to the authenticated dashboard and displayed server-backed identity and Administrator role data.
- Signed out through the account menu and verified return to the login screen. No settings or user data were changed.
- This confirms the Desktop sign-in/sign-out flow for an Administrator account. Non-admin role gating, signed-in keyboard/accessibility/DPI review, and final acceptance remain outstanding.

## Desktop admin-navigation policy · 2026-12-09

- Centralized the Desktop admin navigation rules on the server-computed `AccountCapabilities` model. Each admin route uses its specific capability; absent profile/capabilities and unknown routes are denied. Logout clears the capability snapshot.
- Desktop Smoke directly exercises all seven admin navigation grants plus guest, missing-grant, unrelated-grant, and unknown-route cases. Full Release solution build passed with zero warnings/errors; Desktop Smoke passed 107 checks.
- Refreshed local Desktop, Website, and server-preparation candidates. `Test-ReleaseBundle.ps1` passed with 821 Desktop entries, exact 12-part Website reconstruction, 69 API files, and 74 Website files; no secrets or PDBs. Exact archive hashes are recorded in `DEVELOPMENT_GOAL.md` and `PRODUCTION_RELEASE_0.5.0.md`.
- No production deployment occurred. Website source did not change; live release catalog and Website package remain unchanged pending remaining acceptance gates.

## Control Center capability fetch fail-closed · 2026-12-09

- Fixed a client-side authorization consistency gap: Newsroom and Support panels were hidden unless the server returned literal boolean `true`, but their data loaders used truthy checks. The loaders now use the same strict capability checks, so malformed/string values cannot trigger requests for protected data.
- Advanced the Control Center script cache key, synchronized canonical Website and API static copies, and regenerated gzip/Brotli mirrors. All 28 Website regression scripts and all 8 Website-tool checks passed; the targeted role-capability test asserts strict checks for both panel visibility and data loading.
- Published static-only immutable root `/srv/astatradon/releases/site-20261209-capability-fetch-r1/root`; root-only six-file backup and rollback target `/srv/astatradon/releases/site-20261209-nexus-brand-r1/root` are preserved and hash-verified. `nginx -t` passed; live HTML/JavaScript matched the staged bytes, and homepage, health, API health, and download manifest returned HTTP 200. No API binary, database, account data, Nginx configuration, or Desktop release was changed.
## Production API memory regression · 2026-12-09

- A follow-up live check after the static Website update found `/health`, `/api/health`, and `/api/releases` returning HTTP 502 while the static homepage, Control Center, and download manifest remained HTTP 200. Read-only SSH shows Nginx/API/PostgreSQL active, 45 MiB available RAM, no swap, and kernel OOM evidence identifying the API worker as the victim. The API process has restarted under systemd; no manual restart or API/database change was made.
- Keep API deployment/restart gated until the planned VPS memory increase and a fresh capacity/health check. The new Website root and its rollback remain unaffected.

## Device Trust MFA enrollment · 2026-12-09

- Closed a re-authentication gap: the signed-in Device Trust enrollment endpoint previously rechecked the account password but did not require a second factor when MFA was enabled. Enrollment now requires a fresh TOTP code or one unused recovery code, enforces TOTP step replay protection, and consumes the factor in the same PostgreSQL transaction as device creation. Invalid proofs do not consume the factor; MFA input is bounded to 64 characters.
- Added the enrollment endpoint to the stricter per-IP authentication limiter. The Desktop enrollment prompt now collects a password and optional TOTP/recovery code; the server decides whether the second factor is required.
- Release solution build passed with 0 warnings/errors. `AstatRadon.ServerChecks` and the complete Desktop Smoke suite passed. The full Community API/PostgreSQL HTTP integration suite could not be run because this checkout has no `.tools/services` local fixture cluster; production accounts/database were not used. Public `/api/health` returned `ready`.
- Refreshed the paired local candidates. Desktop `artifacts/AstatRadon-0.5.0-device-mfa-20261209r2-win-x64.zip`: 149,553,644 bytes, SHA-256 `542090CC81F2BCD09EA56D759CB4E3534604015A8C40B1AEB635470B34FC4F1E`. Matching Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-device-mfa-20261209r2-candidate.zip`: 148,867,334 bytes, SHA-256 `9ED60457B82E3AD7F68DAD7D0461BD614E8B304BF3F363A4D8C127FF3C029220`; its 12 chunks reconstruct the exact Desktop archive. Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-device-mfa-20261209r2-preparation.zip`: 158,942,871 bytes, SHA-256 `890D90E5E3343EC45B54462E409A154939D2D1FEF19BE0933FCF273C8651FF2E`; API DLL SHA-256 `F9526BFE4257E1A7BFEEE0A4AA524624E01D55C31FADA13885EC2F907ACEFFF3`.
- Bundle verification passed: 821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, complete notices, and no secrets/PDBs. These are local candidates only; the public Website/catalog and API remain unchanged while release acceptance gates are open. TPM-backed runtime, independent MFA key recovery, non-admin/accessibility/DPI review, integration run, and final acceptance remain outstanding.

## Signed-in Desktop review and Device Trust integration · 2026-12-09

- The full `scripts/Test-CommunityApi.ps1` suite passed against a temporary isolated UTF-8 PostgreSQL 18 cluster bound to loopback. The run covered migration setup, authentication and authorization, MFA, trusted-device enrollment/login/revocation, community, support, progression, and other private/admin routes. The new Device Trust regression confirms missing, invalid, and replayed MFA proofs are rejected without consuming recovery codes, while successful enrollment consumes exactly one recovery code. The temporary cluster was stopped cleanly; production accounts/database were not used.
- On the identified secondary 24-inch display, the Desktop beta candidate signed into the user-authorized test account; a read-only DNS lookup of `astatradon.online` returned `94.237.60.209`. Investigations, Nexus, Forum, and Settings screens opened. No posts, cases, settings, or other user data were changed. The test session was signed out and the app returned to Gateway login.
- The signed-in visual pass also exposed an availability issue: the first Profile screenshot was captured immediately after navigation and showed only the page header; the body was not rechecked after waiting for load. Settings explicitly showed HTTP 502 errors for profile, sign-in history, trusted devices, active sessions, and platform settings. At a later read-only probe, `/health`, `/api/health`, `/api/platform/settings`, and `/api/releases` returned HTTP 200; expected unauthenticated routes returned 401/404. The later VPS journal check confirmed an API OOM restart during this review window, but does not tie any individual 502 to the exact process termination. No production service was restarted or changed manually.
- GitHub branch `codex/astatradon-investigations-layout-20261204` contains commit `7fa0226` for the integration regression. Documentation of this review is being synchronized separately. Public Website assets, API binaries, and the published Desktop package remain unchanged. Continue to hold the full release pending API stability, non-admin/accessibility/DPI review, TPM and independent MFA-key recovery checks, and final acceptance.

## VPS OOM confirmation · 2026-12-09

- Read-only SSH inspection confirmed `astatradon-api.service` was killed by the kernel OOM killer at 15:50 UTC and automatically restarted by systemd (restart counter 37). The previous process had a 96.5 MiB peak; the host reports 843 MiB total RAM, 51 MiB available, and no swap. Root filesystem has 2.9 GiB available. API, PostgreSQL, and Nginx are active after recovery.
- This confirms live memory pressure and is consistent with the HTTP 502 errors seen in signed-in Desktop Settings, though it does not identify which individual request was in flight at the exact kill time. Do not deploy or manually restart the API before the planned RAM increase and a fresh capacity/health review. No VPS files, services, or data were changed during this inspection.

## Identity loading feedback · 2026-12-09

- Desktop Identity now displays an accessible “Загружаем профиль…” card while the server profile request is pending. A render-generation and page check prevents a late response from replacing the page after the user navigates elsewhere; the loading card is removed on success or a current-page error.
- Desktop Smoke, ServerChecks, all 27 canonical Website regressions, and all 8 Website-tool checks passed. Release solution build passed with 0 warnings and 0 errors; `git diff --check` is recorded after documentation sync.
- A refreshed local Desktop candidate is `artifacts/AstatRadon-0.5.0-profile-loading-20261209r3-win-x64.zip` (149,553,956 bytes; SHA-256 `5041730E4CE3EA61A35FDBC8A24790B0BDC17BC5F0736BBC58D64DB1165AB5D3`). Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-profile-loading-20261209r3-candidate.zip` (SHA-256 `669284EFBA0C901D1490882BEA60EF45EFCB12BCB36B8F954BD119BB8FCB64B9`) contains 12 chunks reconstructing the exact Desktop archive. Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-profile-loading-20261209r3-preparation.zip` (SHA-256 `60144E1D987017DC7BE6CDC242E40A0AAEBBBF3A3C643D67E315FAF2AFBBCFEA`) passed bundle verification: 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- Screen review on the second display confirmed that the prior profile eventually populates after its request, but the new candidate could not be visually authenticated during this pass; therefore visual confirmation of the skeleton remains open. The authorized test account login attempt remained at Gateway, with no confirmed sign-in. A click may have reached the resend-confirmation control while navigating the form; no success notice was observed, so a resend email cannot be confirmed.
- Website source was unchanged; its local candidate archive was refreshed with the matching Desktop package. No public Website/catalog, API, database, or VPS changes were made. Keep full release publication gated on non-admin/accessibility/DPI review, TPM, independent MFA key recovery, VPS capacity, and owner acceptance.

## Централизованная русская локализация Desktop · 2026-12-09

- Добавлен общий `ResourceManager`-ресурс для русского интерфейса Desktop; через него отображаются названия страниц и групп навигации, подписи панели контекста, доступность навигации, настройки языка и категория Arsenal «Разведка угроз». В хлебных крошках используются русские пользовательские подписи страниц, не внутренние имена маршрутов. Стабильные ключи каталога не менялись.
- В настройках теперь указано, что русский является языком по умолчанию, а остальные переводы пока недоступны; убрано вводившее в заблуждение сообщение о неработающем переключателе. Описание Arsenal больше не показывает внутреннее имя механизма ToolEngine.
- `dotnet build AstatRadon.sln -c Release --no-restore` завершился без предупреждений и ошибок; Desktop Smoke прошёл после последних правок. ServerChecks и все 28 Website регрессий плюс 8 проверок Website-инструментов прошли ранее в этом цикле. `Test-ReleaseBundle.ps1` прошёл: 821 элемент Desktop, 12 частей Website восстанавливают тот же архив, 70 файлов API и 74 файла Website; секретов/PDB нет.
- Визуально на финальном локальном кандидате проверены экран входа, гостевой режим, Arsenal и Обзор. Проверка других экранов через управление окном прервалась, поэтому их визуальное подтверждение и полный аудит доступности/DPI остаются открытыми.
- Локальные кандидаты r5: Desktop `artifacts/AstatRadon-0.5.0-ru-localization-20261209r5-win-x64.zip`, 149,556,665 байт, SHA-256 `FC78A2BD2BA9929DB822EEF307BFE9444D0E2C3DF6D3F69E1AFC9CD076EB6D49`; Website `artifacts/candidates/AstatRadon-Website-0.5.0-ru-localization-20261209r5-candidate.zip`, SHA-256 `62576FFB8128B53F9109DDB548D9E038AE3392A13AC29B6C29FDF982688AA5A7E`; серверная подготовка `artifacts/AstatRadon-Server-Release-0.5.0-ru-localization-20261209r5-preparation.zip`, SHA-256 `A110F64E51E6F209F737F87168410AF3E2C2F79F64934AC80A05DD060E55D36A`.
- Публичный сайт, каталог загрузок, API, база данных и службы VPS не менялись. Публикация остаётся заблокированной до закрытия открытых приёмочных условий и подтверждения безопасного запаса памяти VPS.

## Продолжение визуальной проверки · 2026-12-09

- На локальном Desktop r5 дополнительно просмотрена «Карта разведданных»: интерфейс и предупреждения об отправке данных отображаются по-русски, в гостевом режиме видны 30 публичных записей CISA/NVD. Описания CVE показаны на языке исходного внешнего каталога; они не являются строками интерфейса.
- В этом запуске CUA не смогла выполнить клики по навигации: для окна на дополнительном дисплее не разрешилась геометрия координат. Tab не позволил подтвердить перемещение фокуса. Это ограничение средства управления; полный визуальный/клавиатурный обход всех страниц остаётся незавершённым.

## Fixed-memory API rate limiting · 2026-12-09

- Replaced framework partition caches keyed by client IP and authentication path with two fixed arrays of 4,096 rate-limit buckets each. The process no longer allocates persistent limiter state for every attacker-controlled identity. Hash collisions deliberately share a bucket and therefore fail stricter; authentication path normalization and configured request budgets remain enforced. The RDAP route retains its additional permit consumption.
- Added regression checks for the request window, 100,000 distinct identities without bucket growth, collisions failing closed, concurrent callers respecting the limit, route normalization, and middleware use of bounded storage.
- Verification passed: full Release solution build (0 warnings/errors), Desktop Smoke, ServerChecks, 28 Website checks, 8 Website-tool checks, and `Test-ReleaseBundle.ps1` (821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, complete notices, no secrets/PDBs).
- A new local server preparation archive uses the exact verified r5 Desktop and Website archives. API DLL SHA-256: `F32776B0FFB734455D457AF85A1EF0AA19D8D5AB95E5A30C5B2C8FE36F2B1910`; server preparation archive: 158,946,417 bytes, SHA-256 `5977E17630E3DB0FCF6AD5D4FF238F03C6AE51A0FE408D1622354838AE59D041`. Exact paths are in `docs/PRODUCTION_RELEASE_0.5.0.md`.
- Three open AstatRadon windows across the available monitors were visually inspected: current r5 guest Intelligence Map, previous candidate Arsenal, and authenticated administrator Identity. Russian navigation rendered and the map returned 30 public records. This was a spot check, not a complete page, accessibility, DPI, or role audit.
- Public static Website and VPS API were not changed. The 2026-12-09 memory/OOM evidence still blocks an API restart/deployment; recheck available RAM and service health after capacity is increased. The 0.5.0 release acceptance gates remain open.

## Multi-monitor UI navigation follow-up · 2026-12-09

- On the current r5 guest window, opened Overview and then Arsenal on the secondary display using screenshot-relative coordinates. Both routes rendered in Russian; guest mode remained active and no tools, forms, account data, or external submissions were changed. Arsenal showed the embedded catalog and the public DNS tool description.
- Inspected all three visible AstatRadon windows across the available monitors. Two other windows belong to older candidates (including the authenticated Admins profile); their screenshots are observations only, not current-build acceptance evidence. The earlier element-index click was unsuccessful; a fresh screenshot-relative click succeeded.
- This closes the visual spot check for r5 Overview, Arsenal, and Intelligence Map on the current window. Full route coverage, keyboard/screen-reader review, DPI/resize matrix, and non-admin authenticated review remain open.

## Read-only release and VPS recheck · 2026-12-09

- The targeted Website Control Center capability-gating regression passed. The current server-served client requires literal `true` grants for Newsroom, Academy, and Support visibility; no code change was required.
- HTTPS returned HTTP 200 for the homepage, Control Center, API health, API release catalog, and download manifest. API health reported `ready`. The Beta 0.5.0 catalog and manifest agree on 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Read-only SSH inspection confirmed Nginx, API, and PostgreSQL active, 2.7 GB disk available, 162 MiB available RAM, and no swap. The API deployment/restart gate remains open until additional capacity is present and stable.
- The five previously approved `release-0.4.83-20261130{b,c,e,f,g}` staging paths are already absent, so no deletion was performed. No other production files or data were changed.
- The attempted additional r5 route sweep on DISPLAY2 confirmed Overview, Arsenal, Investigations, and Forum, then timed out before verifying later pages. The pre-existing successful guest-route sweep remains recorded separately; this attempt does not close keyboard/screen-reader, DPI/resize, or authenticated non-admin acceptance.

## Guest route and multi-display verification · 2026-12-09

- On the current local Desktop r5 build, verified Profile, Plans, Support, Updates, GitHub, Roadmap, System Status, and Settings guest routes on display 2 (1920×1040). Account-backed pages correctly require sign-in; no account or settings data was changed. Roadmap loaded its published planned item. GitHub loaded the official GitHub section.
- System Status displayed Website, API, Authentication, Community, Database, Email, and Downloads as operational; its recent history entries through 20:25 local were operational. This is a point-in-time public status view, not a VPS memory/restart assessment.
- Updates reported Desktop 0.5.0 on Stable while the available package is Beta, so it correctly offered no Stable package. It also stated that package signature validation is unavailable and automatic installation remains disabled. The update-check control was exercised without attempting a download or install.
- Moved the same test window to the primary display (1920×1040, origin 0,0), confirmed Settings and its guest sign-in gate remained readable, then returned the window to display 2 (origin 1920,0). Both displays use 1920×1040 here; this does not cover alternate DPI or resized layouts.
- Re-ran 28/28 Website regression scripts and 8/8 Website-tool checks: all passed. Live HTTPS `/`, `/health`, `/api/health`, and `/api/releases` returned 200; API health was `ready`. `/download/release.json` and the API catalog agree on Beta 0.5.0, size 149,011,451 bytes, and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. An initial probe of the guessed `/downloads/manifest.json` path returned 404; the canonical path above was then verified successfully.
- No software, website, API, database, or VPS content was changed in this verification pass. Full release acceptance still requires signed-in non-admin review, accessibility and keyboard checks, resized/DPI coverage, TPM runtime validation, independent MFA key recovery, stable VPS memory, and owner acceptance.

## Сжатое окно на втором дисплее · 2026-12-09

- На текущем Desktop r5 проверено системное размещение окна примерно 961×1041 на втором дисплее (1920×1040). «Арсенал» сохранил доступ к категориям, поиску и карточкам инструментов; сетка перестроилась без видимого горизонтального обрезания. Правая контекстная панель скрылась в узкой ширине. «Профиль» показал корректное гостевое требование входа и кнопку Gateway.
- После проверки окно возвращено к 1920×1040 на втором дисплее. Это подтверждает только один сжатый размер; DPI 125%/150%, клавиатурная доступность и более узкие размеры остаются непроверенными.

## Проверка входа и выхода Desktop · 2026-12-09

- Через выданный тестовый аккаунт выполнен успешный вход в локальный Desktop r5 через официальный `https://astatradon.online`; Workspace загрузился с серверными данными и показал роль `Administrator` (профиль `Admins`). Это подтверждает путь авторизации для данного аккаунта, но не закрывает проверку обычной роли Member.
- Административные действия не запускались. Штатный пункт «Выйти из аккаунта» завершил сессию и вернул приложение к ASTAT Gateway с пустыми полями. Изменения аккаунта или профиля не вносились; создана штатная запись о входе.
- Для полноценной приемки прав обычного участника нужен подтверждённый тестовый аккаунт Member без администраторских разрешений.
- После выхода без авторизационного токена проверены `/account/profile`, `/account/sessions` и `/account/admin/users`: каждый маршрут вернул HTTP 401 и `Cache-Control: no-store`.

## Формат TOTP-секрета · 2026-12-09

- Ужесточен формат внутреннего MFA-секрета: AES-GCM слой принимает и возвращает только 20-байтовый секрет согласно генератору и текущей схеме TOTP. Неверный размер отклоняется до шифрования либо после аутентифицированной расшифровки; расшифрованный буфер очищается на пути ошибки.
- Добавлены регрессии для неверного входного размера и для AEAD-корректного ciphertext с неверным размером открытого секрета. `AstatRadon.ServerChecks` завершился с кодом 0, включая проверки RFC 6238, шифрования/расшифровки, неверного ключа, усечения и модификации ciphertext. Production не менялся; интеграционный тестовый PostgreSQL стенд отсутствует в текущей копии (`.tools/services` не найден).
- Подготовлены локальные парные кандидаты, кросс-проверенные `Test-ReleaseBundle.ps1`: Desktop r5 149,556,665 байт (`FC78A2BD2BA9929DB822EEF307BFE9444D0E2C3DF6D3F69E1AFC9CD076EB6D49`), Website-кандидат 148,869,404 байт (`EF164A44B13D03F8ABDE7E514C48D57EB19C3464F3F2682663167B2B0336276D`), серверная подготовка 158,949,190 байт (`968AA66C9995088FB7375CB12A24AD266E22C0EFBFA5B99B8B1473C65F3FA897`). Манифест совпал: 70 API-файлов и 74 Website-файла, секретов и PDB нет. Website-кандидат содержит актуальные chunks Desktop r5; статическое содержимое главного сайта не менялось.
- Исходники, регрессии и журналы отправлены в GitHub рабочую ветку коммитом `8de048e`. Публичный API и сайт не переключались: VPS-память и остальные release gates остаются не пройденными. MFA-key recovery и итоговая приемка выпуска открыты.
- После сборки парного кандидата повторно прошли все 28 canonical Website регрессий и все 8 Website-tool проверок. Текущий код прошёл `git diff --check`; относящиеся к восстановлению незакоммиченные файлы оставлены вне индекса.
- Повторная проверка NuGet с транзитивными зависимостями обратилась к текущему источнику advisory; все 8 проектов решения сообщили, что известных уязвимых пакетов нет. Это проверка по текущему фиду NuGet, не общий аудит компонентов и runtime.
- Read-only проверка публичного production сайта: `/`, `/control/`, `/health`, `/api/health`, `/api/releases` и `/download/release.json` ответили HTTP 200; API health = `ready`. Beta 0.5.0 manifest и API catalog совпали по размеру 149,011,451 байт и SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. Сервер и данные не изменялись.

## VPS OOM и ресурсный gate · 2026-12-09

- Закреплённым SSH fingerprint и пользовательским ключом выполнен read-only снимок в 20:03 UTC. VPS: 863,320 KiB RAM всего, 145,880 KiB доступно (~142 MiB), swap отсутствует, корневой раздел имеет 2,732,832 KiB свободно. API, PostgreSQL и Nginx активны; API `NRestarts=50`, текущий RSS около 99 MiB. Журнал ядра показывает OOM-остановки API в 17:52 и 17:54 UTC; OOM также завершал `fwupd`. В API cgroup было около 95 MiB, PostgreSQL — 48 MiB, Nginx — 7 MiB. Память VPS ещё не увеличена.
- Локальный `deploy-api-release.sh` уже отказывает в переключении при доступной памяти ниже 352 MiB; наблюдаемые ~142 MiB ниже этого предела. Release/API restart остаётся заблокированным действующим preflight. Проверка не меняла VPS; не запускались остановки, перезапуски, конфигурационные или файловые изменения.

## Verification continuation · 2026-12-09

- Confirmed both connected displays are 1920×1080 as reported by Windows display enumeration; DISPLAY2 is positioned to the right of DISPLAY1. Reviewed four open Desktop windows: device-trust-revoke r1, device-MFA r2, Russian-localization r5, and older UIReview r1. The two r1 package windows and r2/r5 candidates were left running; UIReview is older and was not counted as release acceptance.
- In the older Arsenal window, vertical scrolling reached the lower tool actions and returned to the top. An earlier apparent clipping was a mismatched foreground screenshot, not a confirmed application defect. This spot check does not expand the previously recorded r5 UI acceptance.
- Rebuilt the full Release solution successfully with 0 warnings and 0 errors. `AstatRadon.ServerChecks` and the full Desktop Smoke suite passed. All 28 canonical Website regressions and 8 Website-tool/Control Center scripts passed (36 total). `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 12 Website chunks reconstructing the exact 149,556,665-byte r5 Desktop archive, 70 API files, 74 Website files, complete license inventories, and no secrets/PDBs. Startup manifest and third-party notice checks passed.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` checked all eight projects against NuGet.org and reported no known vulnerable packages.
- The isolated Community API/PostgreSQL test fixture is not present in this checkout, so that suite was not rerun in this pass; its latest successful run remains documented above. No production service, database, release artifact, or Website asset was changed.
- Remaining release gates are unchanged: authenticated non-admin UI/ownership review, full keyboard/screen-reader and alternate-DPI acceptance, TPM-equipped runtime validation, independent MFA key recovery, a fresh VPS capacity check after the planned memory increase, and final owner acceptance.

## Live Website and API recheck · 2026-12-09

- Read-only HTTPS requests returned HTTP 200 for `/`, `/control/`, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; API health reported `ready`.
- The published Beta `0.5.0` API catalog and Website manifest agree on the existing package: 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. The home response includes CSP, HSTS, and `nosniff` headers.
- This confirms public availability and metadata consistency at the time checked. It does not confirm VPS memory headroom or authorize a restart/deployment; no production files, services, database, or release metadata were changed.

## CI action pinning · 2026-12-09

- Pinned `actions/checkout` v4.2.2, `actions/setup-dotnet` v4.3.1, and `actions/setup-node` v4.4.0 to the corresponding commit SHAs obtained from each official action repository. Disabled checkout credential persistence because later workflow steps do not need GitHub write access.
- The Windows quality workflow still has read-only `contents` permission and no production deployment step. No public Website assets, API files, or release metadata changed.

## Device Trust revoke cleanup · 2026-12-09

- Revoking the current trusted device or all trusted devices now also deletes any separately persisted “Remember me” refresh session before the local Device Trust flag is disabled. Startup already forces the Gateway password screen and never restores the saved refresh token; this closes the immediate cleanup gap when trust is revoked.
- Added a regression guard to Desktop Smoke. Desktop Smoke passed, and `dotnet build AstatRadon.sln -c Release --no-restore` completed with 0 warnings and 0 errors. GitHub Actions quality run 48411470845 passed all nine build, security, Desktop, and Website steps. The fresh portable package displayed the blank Gateway and confirmed platform connectivity on the secondary display. The authorized test-account sign-in succeeded and showed an Administrator role; sign-out returned to Gateway. No profile data was changed and no trusted device was enrolled.
- Refreshed and paired local candidates: Desktop `artifacts/AstatRadon-0.5.0-device-trust-revoke-20261209r1-win-x64.zip` (149,556,689 bytes, SHA-256 `57EF3211B02FD6B6DF39A2263503635C6C67941E149727A1FD49C9AD93BD2448`); Website `artifacts/candidates/AstatRadon-Website-0.5.0-device-trust-revoke-20261209r1-candidate.zip` (148,869,329 bytes, SHA-256 `9CE76A4BF1B9EEFAB5FA693DE82D95BBF66FD6531818CE03F972B76296D1854B`); server preparation `artifacts/AstatRadon-Server-Release-0.5.0-device-trust-revoke-20261209r1-preparation.zip` (158,924,936 bytes, SHA-256 `7FFBE04D21330DDAA7B206296D91E9651E9DEFF40FCCF795FC2AAA3B5209CEE1`). Bundle verification passed: 821 Desktop entries, 12 Website chunks reconstruct the exact Desktop archive, 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- Website source and API behavior did not change; the Website candidate carries the refreshed Desktop download. Public catalog/download publication remains gated because the latest VPS sample was below the deployment memory guard and its API catalog must remain consistent with the website manifest. No production service or data changed.

## Cross-display and full regression pass · 2026-12-09

- Windows enumerated DISPLAY1 and DISPLAY2 at 1920×1080 each, both at 96 DPI (100% scale), with DISPLAY2 to the right. Four Desktop windows were checked: one on DISPLAY1 and three on DISPLAY2; the Gateway was visually reviewed across the displays. `Get-Tpm` reports no TPM present, so hardware-key runtime validation remains unavailable on this PC and the supported DPAPI fallback is the applicable path. The candidate instances were left intact.
- Read-only responsive review of the public Arsenal page at browser viewports 1920×1080, 1366×768, 768×1024, and 390×844 found no horizontal overflow (document widths 1905, 1351, 753, and 375 px respectively). This is a viewport spot check of that page, not a full accessibility acceptance.
- Local Release solution build succeeded with 0 warnings and 0 errors. Desktop Smoke, ServerChecks, all 28 Website regressions, and all 8 Website-tool/Control Center checks passed. The first build attempt overlapped the smoke compilation and hit a temporary compiler file lock; the sequential retry passed.
- Read-only production HTTPS checks returned 200 for `/`, `/control/`, `/api/health`, `/api/releases`, and `/download/release.json`. No production files, services, database, account data, or release metadata were changed.
- Signed out of the remaining authorized test-account Desktop session after review and verified the app returned to Gateway; other open windows were at Gateway or guest mode. No account data was changed and no trusted device was enrolled.

## Guest navigation and keyboard smoke · 2026-12-09

- On the Russian Desktop candidate running on DISPLAY2, continued as guest and verified the Arsenal dashboard, Academy catalog (9 courses, server progress unavailable to guests), and Investigations screen. Investigations clearly states that cases and notes stay on the device and that new Evidence Vault copies are DPAPI-protected.
- Opened the new-case form and cancelled it without saving. Opened the local relationships graph and confirmed its empty-state/source text says it uses only URLs and CVE IDs from local notes and sends no data to the network. No local case, note, training answer, account data, or network action was created.
- Keyboard smoke: Tab visibly moved the focus ring from the search field to “Связи в заметках”; Enter opened the graph; selecting “Расследования” returned to the case list. The Windows accessibility snapshot continued to report the search field as focused after the visible ring moved, so semantic focus reporting still needs a dedicated screen-reader/accessibility pass.
- No production Website, API, database, or VPS content changed. This does not close Member-role, alternate-DPI, screen-reader, TPM, independent MFA recovery, or final owner acceptance gates.
- Additional guest-route checks on DISPLAY2: Forum, News, Support, and Settings each showed the expected ASTAT sign-in gate and Gateway action; no private page content or write controls were exposed. The shared navigation remained usable while its content pane stayed on the guest gate.
- Continued guest route review: Profile correctly returned the ASTAT sign-in gate. Public Roadmap loaded its published item from the shared backend. Public System Status loaded a saved snapshot timestamped 2026-12-09 23:36 and displayed Website, API, Authentication, Community, Database, Email, and Downloads as operational. This periodic snapshot does not measure VPS memory headroom; the API deployment guard remains in force.

## Display status refresh and keyboard focus recheck · 2026-12-09

- On the Russian Desktop r5 candidate, explicitly refreshed System Status on the secondary display. The server returned a newer snapshot at 23:45; Website, API, Authentication, Community, Database, Email, and Downloads remained operational. This is a fresh public status sample, not a resource-capacity check.
- Rechecked keyboard navigation from the status page into Arsenal: Tab moved the visible focus ring through the navigation and Enter activated the selected section. On Arsenal, Tab visibly moved focus from the search field to the “Investigations” navigation item, while the accessibility snapshot continued to report the search field as focused. This confirms a mismatch in the observed UI Automation focus state; Narrator/screen-reader announcement behavior was not verified, so it remains an accessibility acceptance item rather than a confirmed screen-reader failure.
- No tool was run, no local data was saved, and no account, Website, API, database, or VPS content was changed.

## Повторная локальная проверка Release · 2026-12-09

- `dotnet build AstatRadon.sln -c Release --no-restore` завершился успешно: 0 предупреждений, 0 ошибок (46,94 с). Desktop Smoke и ServerChecks прошли; все 28 скриптов `tests/Website/test-*.cjs` прошли.
- На дисплее 2 проверено гостевое окно русского кандидата r5. Два нажатия Tab визуально переместили рамку фокуса с «Настройки» на «Общий поиск», то есть обычная клавиатурная навигация сработала. Снимок UI Automation при этом сообщает только корневую панель вместо элемента с видимой рамкой; объявление экранного диктора не проверялось. Для приемки screen-reader semantics нужен независимый Narrator/UIA pass.
- Production сайт, API, БД и VPS не изменялись. Полная приемка 0.5.0 всё ещё требует Member-сессии, независимой проверки MFA recovery, проверки TPM на подходящем устройстве, альтернативного DPI/экранного диктора, свежего VPS capacity check после увеличения памяти и финальной приемки владельцем.

## VPS и публичная доступность · 2026-12-10

- Read-only SSH с ранее подтверждёнными ключом и host fingerprint: VPS на `astatradon.online` по-прежнему сообщает 843 MiB RAM, 128 MiB available, swap отсутствует; root-раздел имеет 2.6 GiB свободно. API active, `NRestarts=50`, текущая память процесса около 144 MiB. Журнал ядра содержит OOM-записи за последние 12 часов. Ожидаемые дополнительные 5 ГБ ещё не видны со стороны системы.
- Проверены HTTPS GET: `/`, `/control/`, `/api/health`, `/api/releases`, `/download/release.json` — все HTTP 200. Это подтверждает доступность сейчас, но не снимает ограничение по памяти; API deployment/restart остаётся запрещённым локальным preflight.
- Ветка GitHub получила коммит `b0bcb60` с результатами Release-прогона; запуск GitHub Actions `48426102230` наблюдался в статусе `in_progress`. Веб-сайт и production API не менялись.

## Изолированная Community API/PostgreSQL интеграция · 2026-12-10

- `scripts/Test-CommunityApi.ps1` запущен против отдельного локального PostgreSQL 16.16 из `A:\AstatRadon-TestLab\sql-hardening-20261207-pgdata`, порт 55432. Production API и БД не использовались. Проверка миграций подтвердила сохранение существующей CTF-записи, корректность ограничений и перенос legacy Analyst в Member + professional status.
- Полный интеграционный сценарий завершился успешно после повторного запуска: проверены 43 административных маршрута, 16 закрытых admin-read и 20 private-account маршрутов; разграничение Member, Moderator, ContentManager, AcademyManager, Administrator и Owner; пользовательские роли и аудит; MFA/TOTP/recovery, Device Trust, ротация и отзыв токенов/сессий; владение и изоляция данных Nexus, Forum, Dispatch, Support, профилей и рейтинга; ограничения API, поиск, RDAP/DNS и rate limiting.
- Первый запуск прервался на локальном сокете при тесте изменённого SID; повторный прогон успешно завершил этот сценарий и все последующие проверки. После завершения число временных тестовых аккаунтов и релизных фикстур равно нулю; тестовый API остановлен, слушающий порт 17043 закрыт. Изменения миграций остались только в изолированной TestLab-БД; сайт, production API, production-БД и VPS не изменялись.

## Повторная локальная проверка Release · 2026-12-10

- Повторная Release-сборка `AstatRadon.sln` завершилась успешно: 0 предупреждений, 0 ошибок (51,99 с).
- Все 36 регрессионных скриптов Website и Control Center прошли: 28 тестов `tests/Website` и 8 тестов Control Center.
- `AstatRadon.ServerChecks` прошёл, включая TOTP/MFA, ограничение запросов, авторизацию и иерархию ролей, Device Trust/DPAPI, статические SQL-запросы, валидацию изображений, HTTPS/RDAP и безопасный degraded mode при недоступности PostgreSQL.
- `AstatRadon.Smoke` прошёл, включая границы окна на активном дисплее, навигацию и права, русский интерфейс, Device Trust/DPAPI, локальную SQLite, резервные копии, проверки скачивания и доступность.
- На втором дисплее повторно осмотрены русская навигация и System Status; страница Settings корректно показывает входной gate для гостя. В рабочем приложении адрес API не менялся, вход не выполнялся. Отдельная локальная Member-сессия через UI остаётся открытой задачей, поскольку настройки синхронизации доступны только авторизованным пользователям.
- Сборка и тесты не изменяли production сайт, API, БД или VPS. Публикация 0.5.0 по-прежнему ожидает фактического увеличения памяти VPS и успешного deployment preflight, а финальная приемка — Member UI, независимого MFA recovery, TPM runtime и отдельного screen-reader/DPI прохода.

## VPS capacity recheck · 2026-12-10

- Повторная read-only проверка по подтверждённому SSH fingerprint: RAM 843 MiB всего, доступно 118 MiB, swap отсутствует; на `/` свободно 2.7 GiB. API active, `NRestarts=50`, текущая память cgroup около 137 MiB. Системный журнал по-прежнему содержит OOM-завершения API и `fwupd`.
- Ожидаемые дополнительные 5 ГБ ещё не отражаются в VPS. Защитный порог публикации 352 MiB не пройден; не выполнялись deploy, restart, остановка сервисов или файловые изменения.

## Визуальный проход и повторная проверка · 2026-12-10

- На текущем русском Desktop r5 в гостевом режиме проверены Overview, Arsenal, Investigations, Intelligence Map, Nexus, Forum, News, Academy/CTF, Achievements, Profile, Plans, Support, Updates, System Status, Settings, GitHub и Roadmap. Заодно осмотрены три других открытых окна на подключённых дисплеях; они относятся к отдельным старым MFA/Device Trust кандидатам или предыдущему UIReview и не засчитаны как проверка r5. Отображаемые аккаунтные разделы последовательно закрыты экраном входа.
- Форма нового локального кейса открылась и была отменена без сохранения. CTF-ответы, кейсы, заметки и настройки не отправлялись и не записывались. Карта показала 42 общедоступные CVE-записи; отправка IOC и RDAP-геолокация требуют отдельного согласия.
- Страница обновлений сообщает Desktop `0.5.0 Stable`, тогда как единственный публичный пакет — `0.5.0 Beta`; корректно показывает отсутствие выпуска в Stable и не предлагает скачать несовпадающий пакет. Также явно указано, что подпись издателя пока не проверяется и автоматическая установка выключена.
- Обновлённый Status показал снимок `10.12.2026 00:51` и состояние Operational для Website, API, Authentication, Community, Database, Email Service и Downloads. Это серверный health-снимок, а не измерение свободной RAM VPS.
- Нерешённые данные/приёмка: страница GitHub сообщает, что официальная ссылка не настроена; публичная Roadmap содержит запись `Tipes · Приоритет: Высокий` с описанием `Asas` (похожа на тестовую запись). Конфигурацию и запись в production не меняли. Ранее обнаруженное расхождение видимого focus ring и UI Automation focus остаётся открытым; screen-reader и альтернативные DPI в этом проходе не тестировались.
- Повторная локальная Release-сборка прошла с 0 предупреждений и 0 ошибок; ServerChecks и Desktop Smoke прошли; все 36 регрессий Website/Control Center прошли. GitHub Actions Quality run `48432760662` для предыдущего текущего коммита завершился успешно. Данный визуальный проход не менял production-сайт, API, БД или VPS.
- Гейты выпуска без изменений: авторизованный Member UI, TPM runtime, независимое восстановление MFA-ключа, screen-reader/keyboard и alternate-DPI acceptance, VPS выше 352 MiB `MemAvailable` и итоговое подтверждение владельца.

## Расширенная интеграционная и клавиатурная проверка · 2026-12-10

- Повторно завершён `scripts/Test-CommunityApi.ps1` с кодом 0 против отдельной TestLab-БД PostgreSQL на `127.0.0.1:55432`; временный API использовал `127.0.0.1:17051`. После прогона временных учётных записей, сессий, тем и новостей — 0; API-порт закрыт. PostgreSQL оставлен работающим, как до проверки. Production не использовался.
- Проверка связанных пакетов подтвердила 821 Desktop-запись, восстановление всех 12 Website-частей до идентичного ZIP, 70 файлов API и 74 файла Website в подготовительном архиве; секретов и PDB нет. Startup-manifest и Third-Party Notices проверки прошли.
- На Desktop r5 клавиша Tab видимо переводит рамку фокуса по навигации, а Enter открывает выбранную страницу Settings. UI Automation при этом сообщает контейнер приложения, поэтому синхронизация фокуса для экранного диктора остаётся непроверенной.
- Публичный GET `/api/platform/settings` вернул `officialGitHubUrl: null`; известная ссылка на официальный репозиторий уже встроена в Website. Roadmap-элемент остаётся опубликованным серверным содержимым. Эти production-настройки и записи не редактировались.
- Публикация главного сайта и перезапуск API не выполнялись: в этом проходе исходники сайта не менялись, а последняя проверенная доступная память VPS ниже порога deployment preflight.

## Исправление ссылки GitHub в Desktop · 2026-12-10

- Исправлен пустой переход на GitHub в публичном профиле Desktop: при незаполненной серверной настройке приложение показывает канонический репозиторий проекта; открытие разрешено только для безопасного HTTPS-адреса на `github.com`.
- Добавлена регрессия в Desktop Smoke. Release-сборка прошла без предупреждений и ошибок; ServerChecks и Desktop Smoke завершились успешно.
- В собранном приложении на втором дисплее проверен гостевой переход: ссылка и кнопка отображаются, кнопка открывает `https://github.com/AstatRadon/AstatRadon`.
- Свежий read-only снимок VPS: доступно около 123 MiB RAM при требовании preflight 352 MiB, swap отсутствует. Сайт и API не обновлялись, чтобы не публиковать несогласованный пакет и не подвергать API риску перезапуска при нехватке памяти.
- Production-данные и сервисы не менялись. Проверка Member UI, screen-reader focus, альтернативных DPI и release acceptance остаётся открытой.
- Сформирована локальная согласованная пара r2: Desktop `149,556,869` байт (`9FA94204D165079E83D5786655834B3DDFBBD77F318864A7D39A42E3EFCE963F`), Website `148,869,502` байт (`4E9C3A66FF91CCB339791ADD68A3A8A4D0F1C2975BBC47361362C1A1B615EB64`) и server prep `158,926,849` байт (`86DDEF710E69D941E17567DA34848C68223241A6296AAD41C812E7C530304C11`). `Test-ReleaseBundle.ps1` подтвердил совпадение Desktop ↔ Website ↔ server manifest: 821 Desktop-запись, 12 частей, 70 API + 74 Website файлов, `secretsIncluded=false`, PDB нет.
- Это локальные кандидаты; production не обновлялся. Повторный VPS read-only снимок: `MemAvailable=114356 kB` (~112 MiB), swap 0; API/Nginx/PostgreSQL active, число рестартов API — 50. Порог 352 MiB не достигнут.

## Gateway-доступность и парные кандидаты · 2026-12-10

- Gateway получил явные UI Automation имена для режима, email, обоих вариантов поля пароля и имени пользователя/повтора пароля. Имя основной кнопки теперь синхронизируется с выбранным режимом; обновления строки состояния помечены polite live region.
- Release solution build: 0 warnings, 0 errors. Desktop Smoke, ServerChecks и все 28 `tests/Website/*.cjs` прошли.
- В новой сборке на DISPLAY2 UI Automation подтвердил имена полей в login/registration, обновлённое имя кнопки «Зарегистрироваться» и имя «Отправить письмо» в recovery. При одном переходе Tab видимый фокус перешёл на пароль, тогда как дерево ещё сообщало email; реальный screen-reader/focus acceptance остаётся открытым. Ни вход, ни регистрацию, ни восстановление не отправляли.
- Новые согласованные локальные кандидаты r1: Desktop 149,556,895 байт, SHA-256 `27D3BC9455766443EA9543CA3E748B2D90CA08320744DC358E0244627239B8B4`; Website 148,869,491 байт, SHA-256 `861C68255979DF4007991B1908409E1095BDD203C89A03F1C80BF3CA93605C15`; server preparation 158,927,240 байт, SHA-256 `5AB733C3D5AA3A92EB03C93F7C88B47DC648D75EBB30A54F4498CA783ADD1B5C`.
- `Test-ReleaseBundle.ps1` подтвердил 821 Desktop-запись, 37 NuGet-пакетов, точное восстановление 12 Website частей и совпадение Desktop размера/SHA-256; server prep содержит 70 API и 74 Website файла, манифест совпал, `secretsIncluded=false`, PDB отсутствуют.
- Это локальные кандидаты. VPS остаётся ниже publication preflight; production сайт/API/БД не изменялись.
- GitHub Actions Quality run `48442571162` для исходного коммита `e92947ac311a0faf41d25bc9bc33fd29bc2e454d` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.

## Live website smoke and docs CI · 2026-12-10

- Public GET smoke: `/`, `/tools/`, `/intelligence/`, `/forum/`, `/academy/`, `/profile/`, `/achievements/`, `/workspace/`, `/roadmap/`, `/releases/`, `/status/`, `/support/`, and `/control/` all returned HTTP 200. `/api/health` and `/api/releases` also returned HTTP 200; health reports `ready` with build hash `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`.
- Browser accessibility snapshot on the public homepage confirmed 0.5.0 Beta download metadata, all primary routes, and the notice that catalog/package are aligned.
- GitHub Actions Quality run `48443045643` for docs commit `9da9955e962d36de60d94e12d889fd6ff5271307` passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- No production code, content, API, or database was changed in this check. Website remains live and aligned with its published 0.5.0 Beta package. Further paired publication is still held by the VPS memory preflight.

## Arsenal category layout · 2026-12-10

- DISPLAY1 and DISPLAY2 are both 1920×1080. The portable 0.5.0 candidate was reviewed on both screens: at 1783×950 and 1920×1040 the Russian «Программирование» category stays on one line. The category panel now enforces a 185 px minimum card width with 13 px labels. Guest mode was used; no credentials or account forms were submitted.
- Release solution build passed with 0 warnings/errors, and Desktop Smoke passed with the new layout regression. All 28 Website regression scripts passed against the refreshed candidate manifest. The paired bundle verifier passed: Desktop has 821 entries/37 NuGet packages; Website has 12 exact chunks matching the Desktop ZIP; server prep has 70 API and 74 Website files, `secretsIncluded=false`, and no PDB.
- New local paired candidate r1: Desktop 149,556,936 bytes, SHA-256 `58E6E50F2EE3DB67A768FD57E6B44FAFA2847DCA33D1EBD45CB7A7BCE3E0D925`; Website 148,869,385 bytes, SHA-256 `B607C12EA25A1F8638C8C4FA6C8E6CC00490C2D9447912709B45E2DD1BEC820A`; server preparation 158,927,975 bytes, SHA-256 `0C067CB7A6AA851C35D5D9FC4A31F3E0C9C6E75BDF483C114A46851D4E549880`.
- Public Website and API were not changed. The current live Website remains aligned with its published 0.5.0 Beta package; the new paired candidate is local until all acceptance gates and the VPS memory preflight permit publication.

## Full isolated API authorization/integration rerun · 2026-12-10

- Re-ran `scripts/Test-CommunityApi.ps1` against the existing TestLab PostgreSQL cluster on `127.0.0.1:55432`, with the temporary API bound to `127.0.0.1:17052`. The integration process exited 0. No production service or database was used.
- The run verified all 67 `Program.cs` method/path routes and all 73 Community endpoints have exactly one explicit authorization classification. All 43 administrative routes map one-to-one; 16 admin reads and 27 writes reject anonymous requests; all 20 private account routes reject anonymous requests. It exercised Member, Moderator, ContentManager, AcademyManager, Administrator, custom-role permission and hierarchy checks, MFA/TOTP/recovery-code replay, Device Trust proofs/revocation, session rotation/replay, and cross-account ownership.
- Functional coverage also included Nexus, Forum, Dispatch, Support ownership/reopen/rating, Academy and five-tier CTF progression, rank/achievement privacy, profile privacy and image validation, DNS/RDAP, password reset, and authentication rate limits. The migration-preservation probe verified its seeded CTF row and then removed the probe.
- Post-run read-only checks found zero generated test accounts and zero test Dispatch posts; the temporary API port was closed. PostgreSQL remained active on its existing loopback port. No production or unrelated test data was changed.

## Повторный экранный Arsenal и полный набор регрессий · 2026-12-10

- В гостевом режиме через UI Automation повторно проверены локальные инструменты: JSON форматирует валидный документ; некорректный JSON показывает понятную ошибку `JsonReaderException`; XML форматируется; Python-шаблон выводится с корректными переносами строк. Ввод и результаты остались локальными.
- Локальный Release build `AstatRadon.sln` завершился с 0 предупреждений и 0 ошибок. Успешно прошли `AstatRadon.ServerChecks`, `AstatRadon.Smoke` и все 36 скриптов Website/Control Center (28 + 8), включая авторизацию/безопасность, локальную SQLite, регрессию интерфейса и границы окна по рабочей области дисплея.
- В этой сессии система перечислила три устройства отображения. Физический экран, на котором было открыто окно, программно не подтверждён; проверка геометрии активного дисплея выполнена smoke-набором. Предыдущий отдельный проход двух 1920×1080 дисплеев остаётся записанным выше.
- Публичные GET `https://astatradon.online/`, `/health` и `/api/health` вернули HTTP 200. Production сайт, API, БД и VPS не изменялись.

## Расширение Desktop Smoke · 2026-12-10

- Добавлены постоянные smoke-проверки JSON pretty-print и отклонения неполного JSON, XML форматирования, Python-шаблона и границ окна на шести малых/стандартных/высоких DPI-конфигурациях от 800×600 до 3840×2100. Это проверяет политику размеров на разных профилях экранов; фактическое размещение окна на каждом физическом мониторе проверяется отдельным визуальным проходом.
- Обновлённый `AstatRadon.Smoke` успешно собрался и прошёл; все новые assertions подтверждены. Полный Release workflow запущен через GitHub после отправки этого изменения.
- Это изменение касается только автоматических проверок и журнала; Website и production-сервисы не менялись.

## Повторный аудит фокуса и capacity preflight · 2026-12-10

- Повторно проверен keyboard focus в гостевом Arsenal. Два нажатия Tab переместили видимую рамку с кнопки запуска на «Избранное», затем на «Справка». Полученный UI Automation snapshot продолжил называть прежнее поле поиска; это воспроизводит инструментальное расхождение, но не устанавливает фактическое поведение Narrator. Проверка экранным диктором остаётся открытой; неподтверждённое исправление в UI не вносилось.
- Read-only SSH по подтверждённому fingerprint в 02:50 UTC: `MemTotal=863320 kB`, `MemAvailable=105044 kB`, swap отсутствует, свободно на `/` `2796216320` байт; API, PostgreSQL и Nginx активны, API `NRestarts=50`. Порог `352 MiB` не пройден; релизный preflight остаётся закрытым.
- GitHub Actions Quality run `48458716985` для коммита `6072722841fd43829f604f2d619f4780d73e0325` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions. Публичный сайт и production-сервисы не изменялись.

## Повторный полный прогон и сверка публикации · 2026-12-10

- Локальный полный Quality-набор прошёл: Release build без предупреждений и ошибок, `AstatRadon.ServerChecks`, `AstatRadon.Smoke` и все 36 Website/Control Center регрессий.
- Проверка парного release-кандидата `visual-category-width-20261210r1` прошла: 821 Desktop-запись, 37 NuGet-пакетов, все 12 Website частей точно восстанавливают Desktop ZIP (`149556936` байт, SHA-256 `58e6e50f2ee3db67a768fd57e6b44fafa2847dca33d1ebd45cb7a7bce3e0d925`); серверный архив содержит 70 API и 74 Website файла по manifest, без секретов и PDB.
- Свежие GET `/`, `/control/`, `/api/health`, `/api/releases` и `/download/release.json` на production вернули HTTP 200. Публичный каталог и download manifest согласованы: Beta `0.5.0`, `149011451` байт, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Read-only SSH-проверка после ожидаемого увеличения VPS: RAM всего `863320 kB`, доступно `108716 kB` (~106 MiB), swap `0`, на `/` свободно `2796072960` байт; API, PostgreSQL и Nginx active, API `NRestarts=50`, cgroup API `149680128` байт. Порог `352 MiB` не достигнут, поэтому релиз API и перезапуск не выполнялись.
- В этом цикле статические Website-файлы и API не менялись, поэтому production сайт и backend не перепубликовывались. Авторизованный UI, экранный диктор, проверка на каждом физическом мониторе и закрытие release-гейтов остаются незавершёнными.

## Авторизованная проверка тестового аккаунта · 2026-12-10

- С явным разрешением владельца использован тестовый аккаунт в веб-интерфейсе. Вход в `/workspace/` успешен; серверная роль аккаунта — `Admin` (`Admins`), поэтому это не проверка обычного `Member`.
- Только для чтения проверены профиль и навигация Workspace/Arsenal/Dispatch; затем отдельный вход в Control Center подтвердил работу административного обзора, System Health и пустой очереди модерации. В Control Center API и PostgreSQL показывались доступными. Профиль, сообщения, тикеты, настройки и административные данные не изменялись.
- Выход из Control Center подтвердил завершение сессии и возврат к форме входа. На сайт и Desktop новых изменений не публиковали.
- GitHub Actions Quality run `48461445264` для коммита `3542a149b7d0ce932da3bf83b8dfa2d801851f1f` и run `48461906670` для `7df1c98dde32015f2116f87e8d8382ac29e21f94` завершились успешно.

## Повторная проверка клавиатурного фокуса · 2026-12-10

- На тестовом Gateway-кандидате на втором дисплее три последовательных шага Tab визуально перенесли фокус `Email → Пароль → Показать пароль`; системная рамка фокуса совпадала с текущим элементом. Пароль не вводился, флажок не переключался, запросов на сервер не выполнялось.
- Снимок UI Automation от управляющего инструмента после каждого шага продолжал утверждать, что фокус находится на Email. Это подтверждает устаревание focus-поля в данном снимке инструмента, а не дефект фактической клавиатурной навигации. Без независимого Narrator/Accessibility Insights прохода проверка экранного диктора остаётся открытой.
- Код приложения не менялся на основании этого расхождения. Website, API, БД и публичный релиз не затрагивались.

## Desktop test-account authentication · 2026-12-10

- С разрешённой владельцем тестовой учётной записью текущий Desktop-кандидат на DISPLAY2 успешно вошёл через настроенный официальный API, открыл Overview с ролью `Admins · Administrator`, а индикатор подтвердил активную серверную сессию.
- Выполнен выход через меню аккаунта. Gateway вернулся в состояние без входа, поля email и пароля очистились. Данные профиля, настроек, Device Trust и сообщества не менялись; ожидаемая запись входа/выхода в историю сессий — единственный эффект на аккаунте.
- Подтверждён только путь Desktop-входа тестовой Admin-учётки; вход обычного Member, MFA и Device Trust остаются отдельными проверками.

## Gateway screen-reader status metadata · 2026-12-10

- The Startup Gateway status message now exposes the accessible name `Статус ASTAT Gateway`, the `StatusBar` role, and polite live-region behavior so authentication updates can be announced by assistive technology.
- Release solution build passed with 0 warnings and 0 errors. Desktop Smoke passed, including the specific regression assertion for the accessible status label, role, and live setting.
- Launched the fresh `--gateway-only` build without signing in. The UI Automation tree exposed the status bar and all login controls; the form rendered correctly on both active 1920×1080 displays after moving the window between them. The automation tree does not report the live-setting property itself, so Narrator announcement acceptance remains open.
- No account credentials were entered and no server request, production change, or website update was made. Production release remains gated: latest VPS observation was about 94 MiB `MemAvailable` with no swap, below the 352 MiB deployment threshold.

## GitHub Actions runtime maintenance · 2026-12-10

- Updated the Quality workflow's checkout, setup-dotnet, and setup-node actions to official Node 24 releases, retaining full commit-SHA pins. Disabled setup-node's implicit package-manager cache because the workflow installs no npm packages.
- The prior CI run emitted a Node 20 deprecation warning on the pinned Node 20 actions; two matrix/workflow executions completed successfully while a third was still running. This update is intended to remove that warning; confirmation awaits the new run.
- Official release evidence: [actions/checkout releases](https://github.com/actions/checkout/releases), [actions/setup-dotnet releases](https://github.com/actions/setup-dotnet/releases), [actions/setup-node releases](https://github.com/actions/setup-node/releases).

## Paired candidate refresh after Gateway/CI update · 2026-12-10

- Rebuilt the self-contained Windows x64 Desktop package with Startup launcher `20261210-gateway-live-status`; Startup `--inspect` passed. Desktop ZIP: 149,557,465 bytes, SHA-256 `B5D9E5F83B7AD4615461E0210C31C6FA81EB44BFB1151237C2AC045F7BE7E25D`.
- Built the matching 0.5.0 Beta Website candidate with 12 download chunks. `tests/Test-ReleaseBundle.ps1` passed: the manifest reconstructs the exact Desktop archive; the prep bundle includes 70 API files, 74 Website files, 8 server NuGet packages, no PDB, and `secretsIncluded=false`. Website ZIP SHA-256 `3A6542A88769E61CC659369D30735718DEE902C4365361709210F3F2B498021E`; server prep ZIP SHA-256 `688522660DFCE643B90CE92DADA40CFDD73B79E100FD772C6B5C44352A0264F3`.
- These are local release candidates. The production website/API were not switched. Latest read-only VPS check: `MemAvailable=106217472` bytes (~101 MiB), no swap; API, Nginx, and PostgreSQL are active; API restart count 50. The 352 MiB release threshold remains unmet.
- GitHub Actions for source `b22cd77db63e2664e84ee3034ef5bb8b36689a0b` completed successfully in all three checks with zero annotations; the Node 20 runtime warning no longer appears.

## Current-head local verification · 2026-12-10

- All three Windows CI checks for PR #57 head `6ab4433a85437d74ea839474ddd6a8513166d362` completed successfully with zero annotations.
- Repeated the full workflow locally: ServerChecks and Desktop Smoke passed, followed by all 36 Website and Control Center regression scripts. This includes authorization, MFA, HTML-sink, public-disclosure, keyboard focus, reduced-motion, and ready-tool-action checks.
- The refreshed portable Gateway's UI Automation tree exposed all authentication controls and the accessible `Статус ASTAT Gateway` status bar. Its unauthenticated form remained centered on both active 1920×1080 displays. No credential was entered and no request was made.
- Narrator live-region output, non-admin UI review, full resize and alternate-DPI review, TPM-backed execution, and independent production MFA-key recovery remain unverified. The website/API candidate is not deployed; production state was unchanged.

## Production API outage diagnosis · 2026-12-10

- Live checks: `/`, `/control/`, and `/download/release.json` returned HTTP 200. `/health`, `/api/health`, `/api/releases`, and `/releases` returned HTTP 502. The rendered homepage consequently disabled the release download and showed dynamic news/roadmap as unavailable.
- Fingerprint-pinned read-only SSH found Nginx and PostgreSQL active, API inactive, and localhost port 7043 refusing connections. `astatradon-api.service` has restart count 51. Its journal records a kernel OOM kill at 06:42 UTC followed by a startup and a clean systemd stop. The effective `OOMPolicy=stop` is configured, but the log does not establish that it caused the later clean stop; no manual restart was issued.
- Host snapshot at 15:09 UTC: `MemTotal=863320 kB`, `MemAvailable=237010944` bytes (~226 MiB), swap 0, `/` available 3037741056 bytes (~2.83 GiB). A later read showed 258856 kB available (~253 MiB). This is still below the 352 MiB restart/deployment gate, and the planned RAM increase is not reflected in total host RAM.
- No production files, database, or release metadata were modified by us during diagnosis; the OOM and systemd service stop were automatic. The API remains unrecovered pending sufficient memory; do not restart under the current capacity gate.

## Static outage notice and cross-surface verification · 2026-12-10

- Published Website r2 as a static-only change with an accessible outage banner and a 30-second `/health` retry. The warning clears in an already-open page when health returns `ready`. Rollback roots and the root-only snapshot are preserved; the release download stays disabled while the API catalog is unavailable.
- All 29 Website regression scripts pass locally; CI runs `48583829246`, `48583843044`, and `48583861150` passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Live `/`, r2 JS/CSS and `/status/` return HTTP 200; `/api/health` remains HTTP 502.
- Desktop candidate review at 1920×1080 confirmed Gateway renders and clearly reports backend unavailability while preserving local-tool access. No credentials were submitted. A fingerprint-pinned VPS snapshot shows 242 MiB available RAM with no swap, below the 352 MiB restart guard; do not restart the API until memory capacity passes.
- The five previously approved staging names (`release-0.4.83-20261130b`, `c`, `e`, `f`, `g`) were not found on the VPS filesystem. No files were removed. Signed-in non-admin review, screen-reader announcement, TPM hardware, independent MFA key recovery, and owner release acceptance remain open.
- Refreshed the local paired archives for the exact Desktop SHA-256 referenced by the r2 Website release manifest. `tests/Test-ReleaseBundle.ps1` passed with 821 Desktop entries, 12 reconstructed Website chunks, 70 API files, and 74 Website files; no secrets or PDBs were included. This is package preparation only and does not change the production release.

## Release build and physical-display review · 2026-12-10

- Current checkout Release build completed with 0 warnings and 0 errors. `AstatRadon.ServerChecks`, `AstatRadon.Smoke`, and all 37 Website/Control Center scripts passed.
- Windows display enumeration reports DISPLAY1 and DISPLAY2, each 1920×1080. The portable Desktop Gateway launched in guest mode and displayed its login view at 1920×1080, with the API-unavailable status intact. No credentials or forms were submitted. The app window's accessibility tree became unavailable after the transition from Startup to Gateway; Narrator/live-region acceptance is still open.
- The in-app browser viewport test requested 375×812 and 768×1024, but the live page remained at 1105×901. The override was reset; narrow-layout automation passed, but live mobile visual acceptance remains open.
- Fresh public requests returned 200 for `/` and `/releases/`, and 502 for `/health` and `/api/health`. No production mutations were made. Restart the API only after a new capacity preflight passes the 352 MiB memory guard.

## VPS capacity recheck · 2026-12-10

- Fingerprint-pinned read-only SSH: MemAvailable=215372 kB (~210 MiB), no swap, and 3036397568 bytes free on /. Nginx/PostgreSQL are active; astatradon-api is inactive with 51 restarts; localhost port 7043 refuses connections. Public / returned 200; /health and /api/health returned 502.
- The 352 MiB capacity guard remains unmet. No production service, file, database, or release metadata was changed; do not restart the API until the guard passes.

## CI and dependency security recheck · 2026-12-10

- GitHub Actions `Quality checks` run 111 for commit `3004cf1b73f5bafdee9829bbbefcb5962640c6e2` completed successfully.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` completed after restore. NuGet reported no vulnerable packages in Application, Core, Infrastructure, Smoke, Server, ServerChecks, Startup, or Desktop using the configured `api.nuget.org` source.
- This checks published NuGet advisories for currently resolved dependencies; it does not replace source review or prove third-party runtime services are safe. No source, package, Website, production, or user data was changed in this check.

# Live outage-state accessibility review · 2026-12-10

- Reviewed the production Homepage and portable Gateway on the Windows desktop. The Gateway visibly reports that the platform is unavailable while local tools remain accessible; no credentials were entered.
- The Homepage outage banner is exposed as `role="status"` with `aria-live="polite"`; its Russian text identifies unavailable server features and directs users to System Status. The release-download button is natively disabled while the API is unavailable. The System Status links remain present.
- The published Website source and API were not changed during this review. Narrator's spoken announcement and signed-in non-admin flow remain separate acceptance gates.

# TPM hardware readiness · 2026-12-10

- Read-only Windows TPM inventory (`Get-Tpm`) reports `TpmPresent=False` and no manufacturer information on this workstation. TPM-backed Device Trust runtime acceptance therefore cannot be performed here and remains open for a TPM-equipped test host. No security setting was changed.

# Documentation-only branch synchronization CI · 2026-12-10

- Both push-triggered `Quality checks` runs for commit `8d20624ed694f205d8e35806ef504fd297f39f3e` completed successfully (run numbers 116 and 117, one per synchronized branch).
- The runs passed the Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. The CI checks validate the synchronized source and documentation; they do not close the external hardware, recovery, UI-acceptance, VPS capacity, or owner-approval gates.

## Повторный полный API/regression прогон · 2026-12-10

- Для текущего исходного коммита `3093c08f7d0ede0dd888d7357f65bee8d77ca394` полный `scripts/Test-CommunityApi.ps1` завершился с кодом 0: 494 PASS, 0 FAIL и 0 DEGRADED. Запуск использовал изолированную копию PostgreSQL на `A:` и отдельный loopback-порт. Проверены все 43 административные операции под Member (403), плюс сессии, MFA, Device Trust, владение данными, сообщество, форум, поддержка, учебные награды, защита от повторов и публичные справочные API.
- `AstatRadon.ServerChecks`, `AstatRadon.Smoke` и все 37 Website/Control Center regressions также завершились успешно. Тестовый API и клон PostgreSQL штатно остановлены; клон не удалён. Продакшен, публичная база и рабочие данные не менялись.
- Это автоматизированное подтверждение API и регрессий, а не визуальное подтверждение аутентифицированного UI. Остальные перечисленные в журнале приёмки gates по-прежнему открыты: Member UI/доступность и DPI, TPM на подходящем устройстве, независимая копия MFA-ключа, свободная память VPS выше 352 MiB и владелец release-acceptance.

## VPS capacity recheck after planned upgrade date · 2026-12-10

- At 15:49 UTC, pinned read-only SSH returned 206140 kB MemAvailable (~201 MiB), no swap, and 3036188672 bytes free on `/`. Nginx and PostgreSQL are active; `astatradon-api.service` remains inactive with 51 restarts; port 7043 has no listener. The planned 5 GB RAM increase is not visible in host totals.
- Public GETs returned 200 for `/`, and 502 for `/api/health` and `/health`. The Website is available; API-backed functionality is still down.
- The 352 MiB preflight gate remains unmet. No restart, deployment, service, database, file, or metadata change was made on production.

## Детализация причины OOM · 2026-12-10

- Дополнительная read-only проверка kernel/systemd journal показала: в 06:42 UTC OOM killer был вызван процессом `unattended-upgr`; ядро завершило API с RSS около 95 MiB и shared memory около 34 MiB. Журнал systemd фиксирует peak API unit 174.1 MiB за предыдущую 12-часовую сессию.
- `astatradon-api.service` имеет `MemoryMax=314572800` байт (300 MiB), `Restart=on-failure`, эффективный `OOMPolicy=stop`; swap не настроен. Зафиксированный пик ниже unit cap, но глобальная нехватка памяти хоста (843 MiB всего) привела к выбору API жертвой OOM. После автоматического перезапуска API завершился чисто в 06:42:46 UTC. Журнал не доказывает, что эту отдельную остановку вызвал `OOMPolicy`.
- Через несколько секунд `apt-daily-upgrade.service` запросил перезагрузку конфигурации systemd; в 06:43:01 systemd выполнил re-exec, после чего несколько системных служб штатно перезапустились. Временная близость указывает на системное обновление как контекст, однако точный инициатор чистой остановки API в 06:42:46 не записан. HTTP 502 объясняется недоступностью API; исходный OOM был вызван общей нехваткой памяти во время обновления, а не доказанным превышением лимита API. Production и unit не изменялись. Повторный запуск остаётся gated до увеличения памяти и свежего стабильного preflight.

## Проверка экранов и повторная диагностика VPS · 2026-12-10

- На двух доступных дисплеях проверены нативный Gateway и публичный сайт в Chrome. Gateway показывает «Платформа недоступна» на экране входа; доступ к Desktop-инструментам из этого состояния отдельно не проверялся. Главная страница отображает уведомление об отказе серверных функций; на `/tools/` локальный форматировщик JSON обработал тестовый объект без API. `/status/` показывает Сайт — работает, API — недоступно, скрытые компоненты — неизвестно; карточки не заявляют ложную доступность.
- Повторная read-only проверка в 17:07 UTC: VPS всё ещё видит 843 MiB RAM, около 233 MiB доступной памяти, swap отсутствует, свободно около 2.9 GiB на `/`. Nginx и PostgreSQL активны, API неактивен, `/health` и `/api/health` возвращают HTTP 502. Увеличение RAM на 5 GB не отражено в ресурсах хоста. Никаких production-служб не запускали и не останавливали.
- Проверка экрана не закрывает вход участника: серверный API выключен, поэтому аутентифицированный сценарий сейчас недоступен. Полный локальный набор API/PostgreSQL ранее прошёл 494 проверки без ошибок; GitHub Actions run 124 прошёл Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions. Продолжать запуск API на VPS нельзя до прохождения 352 MiB memory preflight.

## Public status and CI confirmation · 2026-12-10 17:24 UTC

- GitHub Actions Quality checks run 126 for commit `80baea792d29210ee9234b4954e82f73a107db68` completed successfully.
- Visual review on the available display confirmed `/status/` loads and reports Website and Downloads operational, API unavailable (HTTP 502), dependent private components unknown, and history/planned work/incidents temporarily unavailable. This matches the underlying public responses and avoids claiming that inaccessible services are healthy.
- The production Website remains reachable; the API is still unavailable. No credentials were submitted and no production services, records, release files, or site assets were changed. Restart/deployment remains blocked until a fresh VPS memory check clears the 352 MiB guard.

## Local API and test-account sign-in · 2026-12-10

- Rebuilt the Server Release project and reran the full `Test-CommunityApi.ps1` suite against a fresh PostgreSQL data-directory copy on loopback ports 55433/17053. Result: exit 0, 494 PASS, 0 FAIL/ERROR. The isolated API and database stopped cleanly; the QA clone and report remain under `A:\AstatRadon-TestLab`.
- The provided test account signed in successfully in Desktop QA and was then signed out. The session identified as Administrator, so it cannot close the non-admin Member UI gate. No administrative action was taken; the temporary session was closed.
- Public System Status rendered all seven components as operational. In the Desktop Gateway, a Tab move visibly focused the password field while the accessibility snapshot still reported email. This is recorded as an unresolved focus-reporting/accessibility observation; screen-reader speech was not verified.
- No production deployment or restart was performed. The last read-only VPS sample showed about 181 MiB available RAM, below the 352 MiB deployment guard. TPM hardware, independent MFA-key recovery, Member UI/accessibility review, and owner release acceptance remain open.

## Повторная проверка сайта и экранов · 2026-12-10 19:47 CET

- Credential-free `scripts/Test-PublicSiteRelease.ps1`: все 17 публичных маршрутов вернули HTTP 200; `/health` и `/api/health` сообщили `ready`. Размер пакета Beta 0.5.0 и SHA-256 в API и Website manifest совпали (`149011451` байт; `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Проверка только читала публичные данные.
- Визуально на доступных экранах проверены Gateway и публичный сайт. Главная страница осмотрена в оконном представлении примерно 931×1013 и на полном экране 1920×1040; основная навигация и первый экран не обрезаны. Переход в `/workspace/` корректно показал форму входа, а UI Automation обнаружила подписанные поля электронной почты, пароля и кода TOTP/восстановления, кнопку входа и ссылку возврата на сайт. Вход не выполнялся.
- Это подтверждает доступность публичного сайта и health endpoints на время проверки, но не закрывает релизные ворота по обычному Member UI, Narrator/полной доступности, TPM, независимому восстановлению MFA, ёмкости VPS и приёмке владельца. Сайт и API не перезапускались и не публиковались.

## Проверка двух мониторов и фактического клавиатурного фокуса · 2026-12-10 19:51 CET

- Подтверждена конфигурация Windows: DISPLAY1 и DISPLAY2 — по 1920×1080. Тестовый Desktop Gateway переведён на DISPLAY2; Chrome с публичной страницей `/workspace/` оставлен на DISPLAY1. На обоих экранах формы и основной контент помещаются в окне.
- В тестовом Gateway клавиша Tab после клика в поле электронной почты перевела видимую рамку фокуса на поле пароля. Системный UI Automation для PID 8664 независимо подтвердил `Электронная почта: HasKeyboardFocus=False`, `Пароль: HasKeyboardFocus=True`. Snapshot инструмента `sky` ошибочно оставил в отчёте старое поле email; это расхождение средства захвата, а не фактического системного фокуса. Речь Narrator по-прежнему не проверена.
- GitHub Actions Quality checks run 140 для коммита `8893085f958641998d02b6294d0ccb7768154ca0` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.

## Проверка TPM и CI · 2026-12-10 19:55 CET

- GitHub Actions Quality checks run 141 для коммита `4536fddb9eb144ea37655628a237b31b5bdbb451` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.
- Локальная read-only проверка `Get-Tpm` сообщает `TpmPresent=False`, `TpmReady=False`. На этом компьютере нельзя выполнить требуемое подтверждение TPM/Hardware-backed key runtime; для этого нужен совместимый тестовый компьютер или корректно настроенная виртуальная TPM.
- Публичные маршруты и сайт проверены на обоих дисплеях, но Member UI ожидает отдельную обычную тестовую роль: имеющийся тестовый аккаунт — Admin. Narrator, независимое восстановление MFA, порог памяти VPS и итоговая приёмка релиза остаются открытыми.

## Клавиатурный проход по веб-форме · 2026-12-10 19:57 CET

- На DISPLAY1 проверен Tab-порядок формы `/workspace/`: электронная почта → пароль → код TOTP/восстановления → кнопка «Войти». На каждом шаге видимая рамка и Windows UI Automation `HasKeyboardFocus` совпадали; имена полей и кнопки доступны в UIA-дереве.
- Инструментальный снимок `sky` всё время ошибочно сообщал адресную строку Chrome как focused element, хотя системная UIA и экран подтверждали реальный фокус страницы. Форма оставлена пустой, запрос входа не отправлялся. Narrator speech остаётся не проверенным.

## Production recovery status recheck · 2026-12-10 19:31 UTC

- Fingerprint-pinned read-only SSH confirms `astatradon-api`, Nginx, and PostgreSQL are active; no API restart or production change was issued. Host memory is still constrained: `MemTotal=863320 kB`, `MemAvailable=175556 kB` (~171 MiB), swap is absent, and `/` has 2,725,236,736 bytes available (~2.54 GiB). The API service reports `NRestarts=0` for the currently loaded unit. These observations do not establish why the service recovered after the earlier stop.
- The credential-free public release preflight passed all 17 routes, including `/health` and `/api/health` at `ready`, and exact Beta 0.5.0 API catalog/Website manifest agreement (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`).
- Visually inspected the production homepage in Chrome on DISPLAY1 (1920×1080): the dynamic outage banner is absent, official news and roadmap loaded, and the ZIP download button is enabled with the matched-catalog status. This confirms live recovery at the time checked, not long-term availability.
- API restart/deployment remains gated by the 352 MiB capacity threshold; current available memory is below it. The local candidate and the published package remain distinct. TPM-backed runtime checks, independent MFA key recovery, authenticated Member UI/accessibility review, and final owner acceptance remain open.
- No website assets, API files, release metadata, database records, accounts, or production services were changed during this verification.

## Cross-display and regression recheck · 2026-12-10 19:39 UTC

- GitHub Actions Quality checks run 147 passed for `bda9bd86d002ca66ad5ca451e80b990d1a759515`: Release build, `AstatRadon.ServerChecks`, `AstatRadon.Smoke`, and Website/Control Center regressions.
- Re-ran all Website and Control Center regression scripts locally: 38 passed. The public preflight passed all 17 routes, both health endpoints at `ready`, and exact API catalog/Website manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Windows reports two 1920×1080 displays. Reviewed the production Website on DISPLAY1 and inspected Desktop candidate windows on DISPLAY1 and DISPLAY2. UI Automation exposed the login form fields and actions; keyboard traversal automation hung and was reset without submitting credentials. Narrator output remains unverified.
- No application or production content changed. Last pinned VPS capacity sample remains 171 MiB available RAM at 19:31 UTC, below the 352 MiB API deployment/restart guard. The candidate remains unpublished; TPM, independent MFA key recovery, authenticated non-admin UI, accessibility, and final owner acceptance remain open.

## Server and Desktop verification · 2026-12-10 19:44 UTC

- Locally ran `AstatRadon.ServerChecks` and `AstatRadon.Smoke` with Release configuration; both passed. The checks cover security/authentication, permission gates, rate limits, offline/degraded behavior, Device Trust, safe downloads, startup, data preservation, and accessible labels.
- GitHub Actions run 148 completed successfully for commit `4c4dd0077081905a632067cd208b96d0caf60547`: Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- The tests used local/in-process or isolated data and did not change production records, release metadata, or services. Hardware and final acceptance gates remain open.
# 2026-12-10 · Profile achievement ownership

- Server-side profile updates now require every featured achievement code to belong to the authenticated account's earned-achievement records. Catalog-only, unearned codes and null entries are rejected before persistence.
- Verified with a Release build (0 warnings/errors), `AstatRadon.ServerChecks`, `AstatRadon.Smoke`, and the complete isolated PostgreSQL/API integration suite. The new integration probes verified HTTP 400 for unearned/null values and preservation of the prior badge selection; fixture counts returned to zero and all test listeners were stopped.
- No Website asset needed a source change because the shared profile UI already selects earned achievements. No production service or data changed; VPS memory remains below the documented release guard.

## Проверка публичного состояния и VPS · 2026-12-10 21:24 UTC

- Публичный read-only preflight прошёл все 19 проверок: 13 маршрутов сайта, `/health`, `/api/health`, `/api/releases`, `/download/release.json`; оба health endpoint сообщили `ready`, каталог API совпал с Website manifest (149,011,451 байт; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Закреплённая fingerprint SSH-проверка VPS в трёх последовательных снимках за 20 секунд показала 182–180 MiB `MemAvailable` при 843 MiB общей RAM; swap отсутствует. API, Nginx и PostgreSQL активны; API `NRestarts=0`, cgroup memory около 141 MiB, порт 7043 слушается на loopback.
- API сейчас отвечает, но свободная память ниже защитного порога 352 MiB. Перезапуск и развёртывание API не выполнялись; производственные файлы, БД и метаданные релиза не менялись.

## Device Trust enrollment challenge rate limit · 2026-12-10 21:36 UTC

- Added `/account/device-trust/challenges/enroll` to the stricter authentication rate limit. The endpoint previously fell back to the general request limit and could create short-lived challenge rows more quickly than necessary.
- Release solution build passed with 0 warnings/errors; `AstatRadon.ServerChecks`, `AstatRadon.Smoke`, PowerShell parsing, and the full isolated Community API/PostgreSQL suite passed. The integration test observed HTTP 429 after the configured authentication budget.
- Post-run checks found zero generated fixture accounts, custom roles, or fixture Dispatch/news rows. Test API port 17052 and cloned PostgreSQL port 55442 were closed after testing. No production service, database, Website, or release metadata changed.
- The current published Website/package remain unchanged; the API source update is on the GitHub development branch. Production API deployment remains gated by the 352 MiB memory threshold.

## Server candidate packaging and CI · 2026-12-10

- Prepared `artifacts/AstatRadon-Server-Release-0.5.0-device-challenge-throttle-20261210r1-preparation.zip` from the updated Linux x64 API and the already paired Desktop/Website candidates. SHA-256: `657BF3AA4ECC50E200CCDB6D86C90A099E4422650EAD7EE8DFBC8F88A29F60EA`.
- The paired Desktop archive SHA-256 is `A9E165145455461E0145995B426324CA9EAA150DD6F0049F1E354B3594A2EBD8`; Website archive SHA-256 is `AFD2DBD0745661499AC13294261FF0079EBDE1A72FEBA614F2D0EDC96BE17450`. `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 398 API files, 74 Website files, and 9 NuGet packages with 11 license/notice files; no secrets or PDBs.
- GitHub Actions Quality checks run 160 for commit `edeeda5e992c7bbab14f50bf0c466e51b4d36a70` passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. The targeted release-catalog browser regression passed.
- This is a local preparation archive only. No VPS files/services or public Website/API release metadata changed; production API deployment remains gated by VPS memory capacity.

## VPS capacity recheck · 2026-12-10 21:52 UTC

- Fingerprint-pinned read-only SSH observed `MemAvailable=178464 kB` (~174 MiB), no swap, 2,724,151,296 bytes free on `/`, API/Nginx/PostgreSQL active, and API restart count 0. No production service or data changed.
- Available memory remains below the 352 MiB API deployment/restart guard. The verified API candidate remains local and unpublished.

## Workspace tool result workflow · 2026-12-10

- Added explicit copy, text export, and local investigation-note actions to the shared Workspace tool result dialog. Saving requires a deliberate click, uses the existing local-only investigation store, rejects results over its 4,000-character note limit instead of truncating them, and disables prior-result actions before each new run.
- Website and API-served Workspace scripts are kept byte-identical; the Workspace script URL received a new cache version.
- The full Website and Control Center regression set passed: 39 scripts, including new result-action/stale-result coverage, existing tool availability, local investigations, and Evidence Vault encryption tests. Node syntax and `git diff --check` passed.
- Built a paired static site candidate from the current 0.5.0 Desktop archive. Candidate ZIP SHA-256: `88484D6809FBB955C4DB46B48A69649B575D8CBD3BA529957C65D5F1F2980FA3`. The login page was visually and accessibly reviewed in the local preview. Publication is recorded separately after the static-only deployment and live verification.

## Workspace tool results: live publication and browser acceptance · 2026-12-10

- Published static-only Website root `/srv/astatradon/releases/site-20261210-workspace-results-r1/root`. Rollback link `/srv/astatradon/current.rollback-workspace-results-20261210` targets `/srv/astatradon/releases/site-20261210-health-history-a11y-r2/root`; root snapshot is `/srv/astatradon/backups/site-workspace-results-20261210r1`. The backup includes the previous Workspace HTML/JS, root pointer, and verified SHA-256 manifest.
- The live Workspace JavaScript SHA-256 is `3A75881AE88756553D2A831E82DEA7B15BAF6192696906DD61F1E630F506D8C2` (79,732 bytes), matching the published candidate; live HTML references the new cache key. Nginx syntax passed and the atomic static-root switch completed. Public routes and release endpoints still return HTTP 200; API health remains ready and release catalog/manifest are unchanged.
- On the published site, the authorized test account successfully opened Arsenal and JSON Formatter. Copy returned the exact formatted result, export downloaded the text, and opt-in save created a local investigation note. A failed rerun disabled the previous result actions. Sign-out revoked the server session. The saved note is local to the browser profile and was not sent to the server.
- GitHub Actions Quality run 163 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. API, PostgreSQL, account data, Nginx configuration, and release metadata were not changed; API restart count remained zero. API deployment is still gated because VPS available memory is below 352 MiB.

## Arsenal tool errors and package pairing · 2026-12-10

Desktop Arsenal now clears output before each tool run. JSON and XML parse errors and other tool failures use concise Russian guidance instead of raw exception type/message. Smoke and a fresh packaged Windows guest-mode check verified successful JSON formatting, friendly invalid-input feedback, and clearing the previous result. Release build passed with zero warnings/errors.

Paired local candidate hashes and the release-bundle verification are recorded in `docs/ENGINEERING_CHANGELOG.md`. No production services/data were changed. This does not close the overall 0.5.0 acceptance gates.

## Arsenal responsive layout and static publication · 2026-12-11

- Corrected Arsenal card wrapping and then fixed a shell-level minimum-width issue discovered by testing the live authenticated UI at 501 px. The mobile grid now shrinks below min-content width; live viewport tests at 320, 375, 501, 768, 800, 801, and 1280 px show no document overflow, one column through 801 px, two at 1280 px, and every button within its card. The Website and API-served copies stay identical and use cache key `20261210-arsenal-wrap-r2`.
- GitHub commits `31f0999`, `0e0fbe3`, `209fb95`, and `6641989` are on the development branch. Quality runs 168–170 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions.
- Published static-only root `site-20261210-arsenal-wrap-r2/root`; rollback retains r1 and root-only Workspace backup hashes verify. Nginx syntax, 19 public-site preflight checks, API health and catalog/Website manifest agreement passed. API restart count remains 0; no API/package/catalog/database/account data changed.
- The 0.5.0 release remains unaccepted. TPM-backed runtime checks, independent MFA key recovery, authenticated Member-role UI/accessibility review, the 352 MiB VPS API deployment gate, and final owner acceptance remain open. No second physical monitor was available in this session; the browser layouts were explicitly tested at 1280 px and 501 px.

## Проверка двух дисплеев и CI · 2026-12-11

- Windows перечисляет два дисплея: DISPLAY1 и DISPLAY2, оба 1920×1080. Скриншот тестового окна AstatRadon Desktop захвачен на DISPLAY2 (рабочий прямоугольник экрана начинается с X=1920); отдельно проверено окно на DISPLAY1. Предыдущая запись «второго физического монитора нет» была снимком иной сессии и больше не описывает текущую конфигурацию.
- На DISPLAY2 видны Arsenal, карточки локальных инструментов и корректная строка состояния «Требуется вход»; локальный анализёр остаётся доступен без авторизованной серверной сессии. На DISPLAY1 присутствовали Gateway и форма авторизации; никаких данных входа не вводилось и запрос не отправлялся. Неразрешённые проверки Narrator и не-admin аккаунта остаются открытыми.
- GitHub Actions Quality checks run 171 для `f269143b28fe19956755049d1cafb5ba7d97c759` завершился успешно: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.
- Этот этап изменил только документацию. Сайт уже содержит актуальную сборку Arsenal wrap r2; никаких дополнительных production-файлов, сервисов, базы данных, аккаунтов или release manifest не меняли.

## Проверка изменения размера окна · 2026-12-11

- На DISPLAY2 инициирована проверка Desktop window-resize через системное меню окна. В момент проверки приложение отображало локальные Arsenal-карточки и строку «Требуется вход».
- Вызов захвата после клавиатурного изменения размера завис; компьютерный помощник сообщил, что уже выполняется активный запрос. Повторный захват и безопасное восстановление окна через этот помощник недоступны, поэтому результат responsive-проверки окна не засчитывается. Никаких дополнительных действий с приложением или production не выполнялось.
- GitHub Actions Quality checks run 172 для `7a68e796346c837323d54ecf34d692b4a656e744` прошёл Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions. Код приложения не изменялся.

## Повторный аудит NuGet · 2026-12-11

- Выполнена проверка `dotnet list AstatRadon.sln package --vulnerable --include-transitive` с источником advisory `https://api.nuget.org/v3/index.json`.
- Во всех восьми проектах решения (`Core`, `Application`, `Infrastructure`, `Desktop`, `Server`, `ServerChecks`, `Smoke`, `Startup`) уязвимых прямых и транзитивных пакетов не обнаружено. Это снимок advisory на момент проверки, не гарантия отсутствия будущих уязвимостей.
- Рабочие файлы пользователя в recovery/ не менялись; проверка приложения и production не выполняла.

## Profile visibility validation · 2026-12-11

- API profile updates now accept only the 13 documented visibility keys and reject unrecognized keys or oversized maps before persistence. This prevents arbitrary fields being stored and echoed through public profile responses.
- Regression checks cover null/default maps, supported keys, unknown keys, and maps beyond the allowlist. The isolated Community API/PostgreSQL integration suite passed, including HTTP 400 for an unknown visibility key and confirmation that saved links and featured achievements stayed unchanged. The temporary test database and API were stopped after the run.
- Release build, ServerChecks, Desktop Smoke, all Website/Control Center regression scripts, PowerShell parsing, and `git diff --check` passed. No production service or public site files were changed; the live site already contains the latest Website update. API release remains behind the VPS memory gate.

## Вход и проверка двух экранов · 2026-12-11

- Успешно выполнен вход на основной сайт через выданную тестовую запись. По интерфейсу её роль — Admin, поэтому проверка ограничена чтением, без административных изменений. Повторный выход завершился сообщением сервера об отзыве сессии; форма Gateway осталась без пароля.
- В узком окне Chrome около 500 px на Nexus заметна горизонтальная полоса прокрутки страницы; после раскрытия окна на 1920 px она исчезает. Браузерный viewport-инструмент не смог зафиксировать этот размер программно, поэтому причина не установлена и это не засчитано как автоматизированный responsive pass. Необходимо повторить с доступным DevTools/эмулятором и исправить, если переполнение воспроизводится.
- На втором дисплее Desktop оставался в гостевом режиме, показывал локальное форматирование JSON и статус «Требуется вход». Входные данные на сервер не отправлялись. Визуальная проверка двух дисплеев завершена.
- На этой итерации файлы сайта не менялись, поэтому его отдельная статическая публикация не требовалась; последний сайт уже опубликован как Arsenal wrap r2. API source change пока не выкладывается из-за порога свободной памяти VPS.

## Nexus mobile overflow fix · 2026-12-11

- Root cause was CSS Grid's implicit min-content minimum for the single-column mobile Nexus layout. At a 501 px browser viewport, the grid column expanded to roughly 576 px because the channel filters and message composer could not shrink, causing page-level horizontal overflow.
- Updated both the canonical Website stylesheet and API-served Workspace stylesheet with a zero-minimum mobile grid track, shrinkable channel/chat panels, and width bounds on filters and composer. Bumped the CSS cache key in both HTML entry points.
- All 32 `tests/Website/*.cjs` regressions passed, including explicit rules for the Nexus mobile grid. Release build passed with zero warnings and errors. ServerChecks and Desktop Smoke also completed successfully (see current run output).
- This fixes and regression-protects the source layout. A browser viewport comparison and production Website publish still require a fresh isolated release candidate check and root-only recovery snapshot; no production files were changed in this step.

## Nexus mobile fix published · 2026-12-11

- Browser testing on DISPLAY1 used the actual 500 px Chrome window and a local static fixture that matched the Workspace Nexus markup without authentication or network writes. The initial result was invalid because the fixture overrode the production mobile shell; after removing that override, measured `viewport=500`, `clientWidth=500`, and `document.scrollWidth=500`. The channel selector, search field, message editor, and composer all stayed within the page. Horizontal scrolling is limited to the intended channel strip.
- Full current-source verification: Release solution build succeeded with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 32 Website regressions passed; isolated Community API/PostgreSQL integration completed on a fresh copy under `A:\AstatRadon-Website-QA`, with generated test accounts and records isolated from production; public preflight passed all 17 routes and confirmed the 0.5.0 Beta catalog/manifest match.
- Published only Workspace HTML/CSS as immutable static root `/srv/astatradon/releases/site-20261211-nexus-mobile-r1/root`. Rollback `/srv/astatradon/current.rollback-nexus-mobile-20261211r1` targets `/srv/astatradon/releases/site-20261210-arsenal-wrap-r2/root`. Root-only snapshot `/srv/astatradon/backups/site-nexus-mobile-20261211r1` contains the exact prior Workspace HTML/CSS, prior root pointer, and a verified SHA-256 manifest. Nginx syntax passed before and after the atomic switch.
- Post-publish all 17 public routes returned HTTP 200; `/health` and `/api/health` were `ready`; API catalog and Website manifest remained aligned at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. Live CSS SHA-256 is `546E0401A0563D69CFF67AF396C7064EFEF1525CE9B15B9874E4A601C62986EF`. API service stayed active with `NRestarts=0`; available memory was 179,328 kB and no API release/restart was attempted.

## CI run 177 and acceptance-gate reconciliation · 2026-12-11

- Re-ran the cancelled GitHub Actions job for commit `f068246a1356413c259b16ffda0533de81366b48`. Run 177 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regression steps.
- Corrected the stale Member-role checklist: a disposable Member fixture already passed signed-in Desktop navigation on an isolated loopback API/PostgreSQL copy on 2026-12-10; cleanup and sign-out were confirmed. Evidence is in `docs/QA_0.5.0_2026-12-09.md`.
- Remaining gates are Narrator speech confirmation, a verified window-resize pass (the latest screen-control attempt timed out), TPM-backed runtime on a TPM-ready Windows host, independent production MFA-key recovery, VPS availability of at least 352 MiB before API deployment/restart, and final owner acceptance.
- No application source or production data changed in this documentation reconciliation. The current Nexus mobile fix is already live; no new static Website deployment was needed.

## Website Member UI acceptance · 2026-12-11

- Launched the Release API on `https://localhost:17056` against a cloned, isolated PostgreSQL data directory under `A:\AstatRadon-Website-QA`; `/health` returned HTTP 200 with `ready`, and `/workspace/` loaded successfully.
- Signed in with a synthetic Member fixture. The workspace displayed the `Member` role, only Member navigation, and no administrative controls. The profile did not expose the account email. Arsenal displayed the available local/public tools while API-only and unavailable tools remained correctly gated.
- Signed out through the UI; it reported that the server session had been revoked. Stopped the local API and cloned PostgreSQL service afterward. The QA clone is retained but stopped; no production account, service, or data was used or changed.
- This closes the authenticated Website Member ownership/UI gate. Remaining acceptance gates are Narrator speech, verified Desktop window resizing, TPM-backed runtime, independent recovery of the production MFA encryption key, the 352 MiB VPS capacity threshold before any API restart/deployment, and final owner acceptance. No Website source changed, so the already published site remains current.

## Workspace data separation and static publication · 2026-12-11

- Case Manager and Research Notes had shared the same localStorage key, risking mixed records. Split the stores while leaving existing case records under their original key; versioned the Workspace asset cache key in Website and API-served copies.
- Added a runtime regression that executes the real note-save handler against isolated storage and verifies that case records persist and note records are written separately. All 40 Website/Control Center regressions passed; source parity, syntax, and whitespace checks passed.
- GitHub Actions Quality run 191 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Commit `ddc80fb8c11230d39660aa862b0cdc1f73e368c2` was pushed to the working branch.
- Published a static-only Website root with a verified snapshot and rollback target. Public route/health/catalog/manifest checks passed; Beta 0.5.0 package metadata stayed unchanged and matched. No API restart, API/database/account mutation, or full release publication occurred. VPS available memory remained below the 352 MiB API deployment guard.
- Remaining acceptance gates: Narrator speech confirmation, successful native Desktop resize, TPM-backed runtime test, independent production MFA encryption-key recovery, VPS memory threshold before API deployment/restart, and final owner acceptance.

## Fresh release availability and TPM capability check · 2026-12-11

- Public preflight again passed all 17 Website/health/catalog/manifest routes. Health is `ready`; public API catalog and Website manifest remain aligned for Beta 0.5.0 (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). This is availability evidence at the check time only.
- `Get-Tpm` reports no TPM present on this Windows host, so hardware-backed Device Trust runtime acceptance cannot be performed here. No hardware security setting was altered.
- The document-only GitHub Actions Quality run 192 was still in progress at 02:05 UTC. The broad overhaul and release gates remain open.

## Local and CI verification · 2026-12-11

- Release solution build passed with 0 warnings and errors from a separate output directory to avoid replacing assemblies loaded by the already-running Desktop app. ServerChecks (51 checks), Desktop Smoke (123 checks), 32 Website regressions, and 8 Website-tool regressions passed.
- GitHub Actions Quality runs 192 and 193 both completed successfully. The public preflight passed all 17 routes and confirmed the release catalog/manifest match; the exact public state is time-bounded to the check.
- This host reports no TPM; hardware-backed Device Trust still needs a TPM-equipped test system. No API/server restart or production mutation was performed.

## Desktop Gateway scroll reset · 2026-12-11

- Route and Gateway-mode transitions now reset the shared Desktop content scroller to the top while preserving scroll during same-page refreshes. Added a Smoke regression for the behavior.
- Release build passed with 0 warnings/errors; Desktop Smoke passed 124 checks. GitHub Actions Quality run 195 passed the Release build, ServerChecks, Desktop Smoke, and Website/Control Center regression jobs.
- Read-only public preflight passed all 17 routes and confirmed both health endpoints `ready` plus matching Beta 0.5.0 API catalog/Website download metadata (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Windows reports two 1920×1080 displays. The AstatRadon process is responding on display 2 at 1920×1080; War Thunder is also active. The app was not moved, closed, or focused, so visual confirmation against the new build remains pending.
- Website assets, API, database, accounts, and release metadata were not changed. The live Website remains current; no VPS or production action was taken.

## Live Desktop, hardware and VPS recheck · 2026-12-11

- Non-interactive window capture reproduced the scroll defect in the pre-fix process: Gateway vertical scroll was 100.66 DIP and the logo was clipped. The patched build is in GitHub; visual confirmation awaits a safe run on DISPLAY2. The existing app stayed open, and no credentials were submitted or edited.
- Both displays are 1920×1080 and the app responds on DISPLAY2. No TPM is present and Narrator is not running, so the TPM and speech acceptance tests remain open.
- Read-only, fingerprint-pinned VPS sample: 212,402,176 bytes available (~202.6 MiB), no swap, 2,415,415,296 bytes free on `/`; API/Nginx/PostgreSQL active and API restart count 0. This remains below the 352 MiB deployment guard; no production write, deletion, service restart or release was performed.
- Source commit run 195 and date-correction/documentation run 197 passed. Public Website preflight remains current. Overall release gates remain open.
## Desktop resize breakpoint live verification · 2026-12-11

- The context pane previously recalculated on page renders but had no root-size event handler, so resizing could leave the 236-DIP pane taking space below the 1280-DIP breakpoint. Added `Grid.SizeChanged` wiring to re-evaluate the breakpoint on actual layout size changes and extended the Desktop Smoke source regression.
- Release solution build passed with 0 warnings and 0 errors; Desktop Smoke and ServerChecks exited 0.
- Launched the separate candidate build into Guest mode. At a restored 1034×759 window the context pane was absent; maximizing showed it and restoring hid it again. The screenshot and accessibility tree confirmed Arsenal remained available. No credentials, account changes, or submitted tool input.
- Only Desktop and Smoke source changed. Production Website/API were not changed or deployed. Narrator, TPM-backed runtime, independent MFA-key recovery, VPS capacity ≥352 MiB, and final owner acceptance remain open.

## Desktop resize on DISPLAY2 · 2026-12-11

- Successfully changed the running test window from 1100×780 to 1700×900 on DISPLAY2 using the native Windows window-position/size API. UI Automation tree confirmed the right context column was absent at the narrow width and returned at the wide width; the Arsenal navigation, cards, and named filter remained available.
- GitHub Actions Quality run #205 passed for commit `1c9c966bba65fef8f952f2329f86f9c810d8ddca`. Desktop Smoke passed 127 checks locally; ServerChecks exited 0.
- Narrator was stopped after inspection; UI Automation naming is verified, spoken output remains unconfirmed. TPM, independent MFA key recovery, VPS memory guard, and final acceptance remain open.
## Current gate correction · 2026-12-11

- Earlier dated notes correctly record resize attempts that timed out at that time. A later test on DISPLAY2 successfully resized the live test window to 1100×780 and 1700×900. UI Automation confirmed that the context column hid at the narrow width and returned at the wide width. Desktop resize is therefore closed as a gate; Narrator speech, TPM, independent MFA-key recovery, VPS memory, and final owner acceptance remain open.
## 0.5.0 — Arsenal accessibility and responsive shell

- Arsenal category, tool, and view filters expose descriptive Russian screen-reader names. Responsive context layout updates when the window is resized.
- Desktop Smoke verifies the accessibility names and resize handler. The 2026-12-11 portable Windows x64 candidate is `artifacts/AstatRadon-0.5.0-overhaul-20261211-arsenal-a11y-r1-win-x64.zip` (149,558,787 bytes, SHA-256 `A35AF155FC4EF69C3245E3B3D351D8E256007F1334C93A309D8E2C01438C2437`). This is a local release candidate; production release gates remain open.
## Website Arsenal search accessibility · 2026-12-11

- Added `type="search"` and the explicit accessible name «Поиск инструмента» to the Workspace Arsenal search field, in both the canonical Website source and API-served static copy.
- Added regression assertions for the accessible name and source/API HTML parity. The 40-script Website/Control Center suite passed; local browser runtime reported the label through `getByLabel` (one matching field).
- Prepared a static page candidate at `artifacts/site-arsenal-search-a11y-20261211/workspace/index.html`, SHA-256 `24C9C1803833F0E866EA9C8CE6C265C01762631DB603B4388ECBB74C1BEEFAD5`. It was derived from the live public page and differs only by the input accessibility attributes.
- GitHub Actions Quality run #210 passed. The HTML was published as a static-only immutable root with a verified backup and rollback target; the live HTTPS body hash matches the candidate. On the live Website, the test account signed in, opened Arsenal, searched `DNS`, and signed out with server-session revocation confirmed. Deployment details are in `docs/SITE_DEPLOYMENT.md`.
- VPS memory is still below the 352 MiB API deployment guard; only the static page changed and API restart count remained 0. The paired 0.5.0 Desktop/API release and external acceptance gates remain open.

## Live QA recheck · 2026-12-11

- Confirmed two 1920×1080 displays and rendered the guest Desktop on DISPLAY2. Overview and Arsenal loaded; Threat Map displayed cached public CVEs and explicit consent gates for external submissions.
- Public home, `/health`, `/api/health`, and `/api/releases` returned HTTP 200. GitHub Actions Quality run #233 passed for `7506d024f8bc76f4d0c7e5e6283b174fd12664d1`.
- Read-only VPS snapshot: 843 MiB total RAM, 217 MiB available, no swap, ~1.96 GiB free disk; API, Nginx, PostgreSQL active, API restart count 0. This remains below the 352 MiB release/restart guard. No deployment, restart, or production mutation was performed.
- Remaining acceptance gates include TPM-ready hardware, independent MFA key recovery, complete WSL tool-flow/security review, and owner acceptance.

## WSL package UI reachability and consent review · 2026-12-11

- Correction: the earlier gap note was superseded by commits `f5f26b8` and `d1406ca`. The current Arsenal build calls `BuildImportedLinuxToolsSectionAsync`; the UI explains that imported scripts can access the WSL user's Linux files, mounted Windows drives, and network, and that timeout is not a sandbox. Each run requires a confirmation dialog naming the package, entry file, and distribution.
- The current `AstatRadon.Smoke` covers Arsenal wiring, the trust-boundary disclosure, per-run confirmation, archive path traversal rejection, selected `.py`/`.sh` entry validation, and local package removal. Full Desktop Smoke passed on this source state.
- This Windows host has no registered WSL distribution. The runner's actual script execution was therefore not exercised; no imported or user-supplied script was run. WSL execution on a configured distro remains an acceptance check.

## Cross-surface security spot audit · 2026-12-11

- Targeted source scan found zero `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `eval`, `new Function`, or permissive TLS certificate callback matches in maintained Website/API source. `Program.cs` sets a self-only script CSP, denies objects and framing, and restricts forms and network connections. `test-safe-dom-rendering.cjs` and `test-web-config-audit.cjs` both passed; the 32 Website regressions, `AstatRadon.ServerChecks`, and `AstatRadon.Smoke` also passed.
- This narrows the review evidence but does not close the broader cross-component P0 security-review checklist; Desktop update/install, migration, and end-to-end account workflows still require review and acceptance.

## Candidate packaging refreshed · 2026-12-11

- Rebuilt the Website and server-preparation archives after current logout/cache updates. Cross-bundle validation passed (821 Desktop entries, 12 chunks, 70 API files, 74 Website files, 8 server packages; no secrets/PDB); all 35 Website regressions passed. Hashes and sizes are in `docs/PRODUCTION_RELEASE_0.5.0.md`. This does not close the open hardware, independent MFA recovery, VPS capacity, or final owner-acceptance gates.

## Desktop Gateway visual/accessibility recheck · 2026-12-11

- Opened the current packaged 0.5.0 Desktop candidate on a 1920×1080 display. The Russian Gateway login panel and all fields/buttons fit in the window without clipping; UI Automation exposed named Russian controls and reported the email field as focused in the initial view.
- This was a non-authenticated, read-only UI check. No password was entered and no login form was submitted. It verifies the first-run visual/accessibility surface only, not the authenticated account flow.
- GitHub Actions Quality run 261 passed for the refreshed candidate documentation commit `72efb469e6fc933fc3b58073d0272db34a700f5c`. Exact package hashes and remaining release gates are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`.

## Full local Release verification · 2026-12-11

- `dotnet build AstatRadon.sln -c Release` succeeded with 0 warnings and 0 errors.
- `AstatRadon.ServerChecks` passed all 51 checks. `AstatRadon.Smoke` passed all 134 checks, including authentication/session handling, Device Trust fallback behavior, role/capability gates, accessible labels, resize behavior, WSL package consent/path safety, local backup preservation, and encrypted Evidence Vault checks.
- All 35 Website regression scripts passed, and the Website/Server preparation archive cross-bundle verifier passed. These checks used local/in-process or isolated data.
- No production service, release catalog, user record, account, or live database was modified. Remaining external gates are TPM-ready hardware, a configured WSL distribution, independent production MFA-key recovery, VPS availability of at least 352 MiB before API restart/deployment, and final owner acceptance.

## VPS staging cleanup · 2026-12-11

- Under the owner's request to remove unnecessary VPS files, inspected the active targets and API staging tree. `/opt/astatradon/current` resolves to `api-0.5.0-cve-count-robustness-20261209r1`; systemd uses `/opt/astatradon/current`. The two stale `api-cve-latest-20261209r1/r2` staging directories were not symlinks, were outside the active path, and their API payloads matched the corresponding immutable release directories byte-for-byte.
- Removed only those two duplicate staging directories. Both immutable release directories, all rollback backups, the current API, website roots, PostgreSQL, and user data were retained. This freed 48,331,840 bytes (~46.1 MiB); `/opt/astatradon/staging` is now empty apart from its directory entry.
- Post-cleanup read-only check: API, Nginx and PostgreSQL active; API restart count 0; current target unchanged; `/` has 2,155,388,928 bytes free. Available memory is 221,404 kB (~216 MiB), with no swap, still below the 352 MiB API deployment/restart guard. The cleanup did not upgrade RAM or make an API restart safe.
- No production code, release catalog, database, or account data changed. Full API deployment remains gated.

- Post-cleanup public read-only preflight passed all 13 site routes, `/health` and `/api/health` at `ready`, and API/catalog manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). GitHub Actions Quality run 264 passed for commit `10d644bab1d435e381fb67256c3e5b7481346bbb`.

- GitHub Actions Quality run 265 passed all stages (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions) for post-cleanup public preflight commit `a8d96814845557670525298c57e94396898d23c7`.

## Extended local and live QA · 2026-12-11

- Rebuilt the full solution in Release: 0 warnings, 0 errors. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` completed successfully; all 35 Website regression scripts passed (38 PASS assertions).
- Startup-manifest, third-party notices, and Desktop/Website/Server archive verification passed. The verifier confirmed 821 Desktop entries, matching server payload hashes (70 API and 74 Website files), dependency notices, and no PDB or included secrets.
- Read-only production-site preflight passed all 17 configured routes, both health endpoints at `ready`, and agreement between the Beta 0.5.0 API catalog and Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Browser QA on the public Workspace authenticated with the owner-provided test account, opened the profile, and ran the local JSON Formatter against a harmless sample. Logout reported that the server session was revoked. No profile/account content was changed; the tab was returned to Support.
- The native Arsenal test window and catalog search were checked through UI Automation and a visible app capture on a 1920×1080 display. This turn did not verify the physical display identifier, so no specific monitor is claimed.
- The isolated PostgreSQL integration scripts could not be rerun because this checkout has no `.tools/services` test cluster. Earlier isolated-PostgreSQL evidence remains in the audit log. TPM runtime, independent MFA key recovery, WSL execution, full screen-reader speech, and release gates remain open.

## Authenticated Desktop verification · 2026-12-11

- The packaged 0.5.0 Desktop candidate accepted the owner-provided test account and opened the signed-in workspace. The account is displayed as `Admins · Administrator`; avoid treating this test identity as a least-privilege Member fixture. No admin pages or other users' records were opened.
- Read-only checks confirmed Overview, published Roadmap data, System Status (Website, API, Authentication and Community reported operational), and Settings. The standard account-menu logout returned Desktop to a blank email/password Gateway form; no account or application data was changed.
- Current public `/health` and `/api/health` requests both returned HTTP 200. GitHub Actions Quality run #267 passed for commit `2e3ff147e76d3a4cd3bfe1bea047362551f990f1`.
- The VPS memory gate was not rechecked in this step. API release/restart remains prohibited until a fresh fingerprint-pinned read-only measurement confirms at least 352 MiB available RAM. TPM hardware, independent MFA key recovery, configured WSL execution, full screen-reader speech, and final owner acceptance remain open.

## Release manifest response limit · 2026-12-11

- Source review found that the 128 KiB release-manifest limit relied only on `Content-Length`, so a response streamed without that header could bypass the bound. `ReleasePackageDownloader` now reads the manifest through a capped buffer and rejects oversized unknown-length responses before JSON parsing.
- Added a Desktop Smoke regression for a valid JSON manifest padded beyond the limit with no `Content-Length`. The Infrastructure project compiles with 0 warnings/errors, and an isolated .NET harness against the built library confirmed the oversized response is rejected. Full Smoke/CI confirmation is pending.
- This changes only the local release-manifest reader; no package was downloaded or installed and no production website, API, account, or release metadata changed.

## Follow-up verification · 2026-12-11

- The clean `A:\AstatRadon-Clean-QA-20261211` checkout at commit `8a10705f61d01f7253c19e8454572e5856776871` built the full solution in Release with 0 warnings and 0 errors. Desktop Smoke and ServerChecks both exited successfully; the regression `bounds chunked manifests without Content-Length` passed. All 35 Website regression scripts passed.
- GitHub Actions Quality run #269 passed for commit `8a10705f61d01f7253c19e8454572e5856776871`.
- This confirms the manifest limit regression and local suites; it does not close the TPM, independent MFA key recovery, WSL, Narrator speech, VPS memory, or owner-acceptance gates listed above.

## Isolated PostgreSQL integration follow-up · 2026-12-11

- Created a disposable copy of the existing test-only PostgreSQL cluster on `A:` and ran the API integration scripts against loopback ports. Community/API integration passed all checks, including additive migration preservation, authentication limits, MFA and recovery-code replay protection, trusted-device SID/installation binding, authorization hierarchy, audited role changes, sessions/revocation, Nexus, Forum, Support and owner-only endpoints.
- The email integration passed registration, confirmation, login/logout, password reset, and token/session invalidation using local Mailpit. The achievement integration passed the 64-entry public catalog, privacy and award authorization checks, stable repeat reads, and bounded progress.
- All generated fixtures were scoped to random test accounts; the cloned PostgreSQL service was stopped cleanly. The source test snapshot and production services/data were not modified.
- GitHub Actions Quality run #270 passed for the preceding verification log commit. External TPM, independent production MFA recovery, WSL execution, Narrator speech, VPS memory, and owner-acceptance gates remain open.

## Production read-only preflight · 2026-12-11

- All 17 configured public routes returned HTTP 200; `/health` and `/api/health` both reported `ready`. The live Beta 0.5.0 API catalog exactly matches the Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Fingerprint-pinned read-only VPS check found API, Nginx and PostgreSQL active, API restart count 0, 2,116,427,776 bytes free on `/`, and 203,464 kB (~199 MiB) available RAM with no swap. This remains below the 352 MiB deployment/restart guard; no API restart or release was attempted.
- GitHub Actions Quality run #270 passed. Public data and production services were only read.

## Paired candidate refresh after manifest-bound fix · 2026-12-11

- Rebuilt the portable Windows x64 Desktop candidate with the bounded unknown-length manifest reader: 149,561,724 bytes, SHA-256 `F6FAEDBC0B3FBF5E12519396AC0BFA00704FB70636D1BD2DD2A46FA22FEBAF7C`.
- Repacked the Website candidate with matching 12 download chunks: 148,876,454 bytes, SHA-256 `7FBB34C860F9604F7CB175BFA953A5A72D4E9AD69ACE573BD793F23A686258CF`. Prepared the corresponding server bundle: 158,956,455 bytes, SHA-256 `93A5CC25DFA4F19A243FCB3CE186239E8030AFAC2346C18F06B4C64F85C569FC`.
- Cross-bundle verification passed: 821 Desktop files, 12 Website chunks with exact Desktop size/hash, 70 API files, 74 Website files, complete dependency notices, and no PDBs or included secrets. Startup-manifest and third-party notice regressions passed.
- These are local preparation candidates. The public Website/API catalog still serves the existing matching package; switching to this pair would require an API catalog update, but current VPS available RAM is below the 352 MiB deployment/restart guard. No production files or services were changed.

## Desktop display and Narrator follow-up · 2026-12-11

- Reopened the local manifest-bound 0.5.0 Desktop candidate. The Gateway screen renders at 1920×1080 with all visible controls inside the viewport; its screenshot origin was (0,0). The available computer-use interface did not expose a display inventory or safe window-move operation, so the physical 24-inch secondary monitor and multi-monitor placement remain unverified.
- Started Windows Narrator for an accessibility follow-up. Windows displayed its first-run keyboard-layout acknowledgement. It was left untouched because the automation bridge could not operate the modal reliably; “Don’t show again” and other persistent settings were not changed. Narrator spoken output remains unverified.
- No sign-in was submitted during this follow-up. This pass only confirms the blank Gateway screen and does not change account or production data.

## Gateway form and keyboard follow-up · 2026-12-11

- On the available 1920×1080 display, visually checked Login, Registration, and Recovery modes. After the transition settled, all expected fields appeared; UI Automation exposed named Russian email/password/TOTP controls, registration inputs, and recovery email. One transition capture was taken mid-animation and was not treated as a layout defect.
- Keyboard focus moved from email to password and to the password-visibility control. The TOTP field accepted focus, and Tab moved from TOTP to the Login button. No credentials were entered and no form was submitted.
- The capture origin remained (0,0), so this pass does not claim a secondary-monitor check. Narrator spoken output remains unverified.

## Public intelligence transport review · 2026-12-11

- Source review found that the NVD, CISA KEV, and Certificate Transparency API clients used the default redirect and cookie behavior, unlike the other public-source clients. They now use a shared handler that disables automatic redirects and cookies, preventing the server from following unexpected upstream redirects.
- Added a ServerChecks regression for the handler policy. Full Release solution build succeeded with 0 warnings and 0 errors after excluding previously nested `artifacts` output folders from project item discovery; the unqualified first build had failed on recursively copied stale build artifacts, not source compilation.
- ServerChecks and Desktop Smoke passed; all eight Website tool regression scripts passed. No public Website/API, release catalog, user record, account, or live database was modified. Current VPS memory remains below the documented API restart/deployment guard.
- The Gateway screen was inspected at 1920×1080 with accessibility names for login, registration, recovery, email, password, TOTP, and submit controls. Capture origin remained (0,0); this pass does not claim that the app was moved to the secondary display. Narrator speech remains unverified.

## Public-source handler candidate and site preflight · 2026-12-11

- Commit `54c502a5a4c67ebe4f5d1aa106a7f20cefd4d600` hardens NVD, CISA KEV, and Certificate Transparency clients. GitHub Actions Quality run #277 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Strengthened ServerChecks to inspect all three named client registrations and fail if any stops using the redirect/cookie-disabled handler. The updated ServerChecks build passed with 0 warnings/errors, and the complete server security suite passed.
- Refreshed and cross-verified local candidates: Desktop `artifacts/AstatRadon-0.5.0-overhaul-20261211-r2-win-x64.zip` (149,561,388 bytes; SHA-256 `623AB775868AD34430FC23B8AE0F114063A78733536EAE161AD09E07F8CC23D8`); Website `artifacts/candidates/AstatRadon-Website-0.5.0-overhaul-20261211-r2-candidate.zip` (148,875,333 bytes; SHA-256 `1D8747A3F5BD16E7E031A6ADD02348C230EBABDF149E3FCACDF4DB46C143DF8B`); Linux API preparation `artifacts/AstatRadon-Server-Release-0.5.0-public-intel-redirect-r1-preparation.zip` (158,981,281 bytes; SHA-256 `575BEF56DE81AB741041F717D75509CA1C0D65B18DA5A3C60CA091118FB98920`). The bundle verifier confirmed 821 Desktop entries, 12 chunks reconstructing the exact Desktop archive, 70 API files, 74 Website files, complete notices, and no secrets/PDBs. API DLL SHA-256: `E429664BEA74D7D4CA0E6B260BE59834B3BA98E7A002DB9F250957D51C4192A3`.
- Read-only public preflight passed all 17 configured routes, both health checks (`ready`), HSTS/CSP/nosniff headers on the four checked routes, and matching live API/Website package metadata (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- The updated API candidate remains local. Production API was not restarted or deployed because recorded VPS memory is below the 352 MiB guard. The live Website was not changed because this backend-only fix does not alter its static content or current download manifest. Multi-display/Narrator/hardware acceptance remains open.

## Account transport review · 2026-12-11

- Source review found that the Desktop account client and startup Gateway used default `HttpClient` handlers. Those handlers follow redirects and retain cookies by default, including for authentication requests that carry passwords or refresh/trust tokens.
- Added a shared account transport policy that disables both automatic redirects and cookies, and applied it to both the Desktop account client and startup Gateway. Added a ServerChecks regression for the handler policy.
- The complete Release solution build passed with 0 warnings/errors. ServerChecks passed the transport policy and verifies that both Desktop and Gateway are wired to it; the full ServerChecks suite and Desktop Smoke also passed. GitHub Actions Quality run #280 succeeded, including Website and Control Center regressions. No production service, user account, or live database was changed.
- The first portable package attempt exposed recursive inclusion of old `artifacts` folders and failed on a Windows path-length limit. `Build-PortableRelease.ps1` now excludes those generated folders from project item discovery; the retry completed successfully.
- Refreshed local paired candidates: Desktop `artifacts/AstatRadon-0.5.0-account-transport-r2-win-x64.zip` (149,561,770 bytes; SHA-256 `DE38BC6C689EEA6525AC9701E5CA30547D65EEB558E0DE3B2ECF820551256825`); Website `artifacts/candidates/AstatRadon-Website-0.5.0-account-transport-r2-candidate.zip` (148,876,106 bytes; SHA-256 `5E67A187D598E6E4DD7E69005C6CCA1D8950BACBA42CCC2E6B3E8120BB2425A4`); Server prep `artifacts/AstatRadon-Server-Release-0.5.0-account-transport-r1-preparation.zip` (208,917,513 bytes; SHA-256 `F548FEBDD347377C197A2B1A77388A62D40E6B6D47A6008180277B9DC0AB8C4D`). Cross-bundle verification passed: 821 Desktop entries, 12 matching Website chunks, 398 API files, 74 Website files, complete third-party notices, `secretsIncluded=false`, and no PDBs.
- These remain local release candidates. The public Website/API manifests were not switched because owner acceptance, hardware/recovery checks, and the production memory guard remain open.

## Full local preflight and secondary-display review · 2026-12-11

- A clean full-solution Release build initially picked up ignored QA output nested in `src/AstatRadon.Server/artifacts` and `src/AstatRadon.Desktop/artifacts`, recursively copying it until Windows hit its path-length limit. Added root `Directory.Build.props` to exclude generated `artifacts` trees from default project-item discovery. The full Release solution now builds with 0 warnings and 0 errors while leaving those QA files untouched.
- ServerChecks, Desktop Smoke, all 35 Website regression scripts, Startup Manifest and Third-Party Notices checks passed. The NuGet transitive vulnerability scan reported no vulnerable packages in any of the eight solution projects.
- The read-only public preflight passed all 17 configured routes, both health endpoints (`ready`), required security headers, and exact API catalog / Website manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). The current Desktop/Website/server preparation bundle verifier passed for 821 Desktop entries, 12 exact download chunks, 398 API files, 74 Website files, complete notices, no PDBs, and `secretsIncluded=false`.
- Confirmed two physical 1920×1080 monitors and moved the packaged Desktop app to the secondary display. Signed in with the owner-provided test account and visually reviewed Overview, Arsenal, Investigations, Intelligence Map, Nexus, Forum, News, and Academy at full resolution. All nine Academy courses appeared after the page finished loading. The test account is presented by the server as `Admins` with Administrator role; no administrative forms were submitted, and the app was returned to the signed-out screen.
- No Website source changed in this build-system/UI-verification update. The public Website and API were not switched; the site preflight was read-only, and the documented VPS memory guard and remaining owner acceptance gates still apply.

## Desktop guest tools on both displays · 2026-12-11

- Rechecked the packaged Desktop in guest mode on both physical 1920×1080 monitors. Windows reported DISPLAY1 at (0,0) and DISPLAY2 at (1920,0); the app window was moved between them and its navigation, content, and side context remained visible at full size.
- Guest entry opened the local Arsenal without enabling the account menu or authenticated session. A harmless local text sample produced the expected word/line/UTF-8 counts. SHA-256 for the same sample matched an independent Windows calculation. Base64 encode/decode round-tripped `hello` to `aGVsbG8=` and back; malformed `!!!!` was rejected and cleared the previous result.
- The footer returned to the normal ready state after a valid operation, and Desktop was left on the signed-out Overview. No local case was created, no favorite/history setting was enabled, and no server-backed or external-IOC action was submitted.
- WSL is not installed/configured on this PC, so Linux package execution cannot be verified here. Narrator is running, but spoken output is still unverified.
- The GitHub Quality run for the generated-artifacts build exclusion commit was in progress when checked (run #282). No website content or production service/data changed.

## VPS capacity recheck · 2026-12-11

- Fingerprint-pinned read-only SSH check used the owner-provided PuTTY key and previously confirmed host fingerprint. The VPS reports 863,320 KiB total RAM and 205,588 KiB available (~200.8 MiB), still below the 352 MiB deployment/restart minimum. Root has 2,114,867,200 bytes free.
- API, Nginx, and PostgreSQL are active; API restart count remains 0. The expected memory increase is not reflected in the current VPS metrics, so no API restart/deployment or production change was attempted.
- GitHub Actions Quality run #282 passed for the preceding build-system commit. The two-display QA note is on the development branch; its documentation-only commit has no associated workflow run.

## TPM hardware availability · 2026-12-11

- Read-only Windows TPM status reports `TpmPresent=False` and no TPM provider data. This computer cannot perform the required TPM-backed runtime test. Software fallback behavior remains covered by Desktop Smoke; hardware-bound validation requires a TPM-ready Windows device.
- No device credential, account setting, or production state was created or changed.

## Two-display account and community UI verification · 2026-12-11

- Repeated the packaged Desktop GUI review with the window on the secondary 1920×1080 display. Guest Forum, News, Profile, and Support consistently present the sign-in requirement; Academy remains readable and its nine-course catalog and offline CTF exercises load while signed out.
- The owner-provided test account signed in successfully against the configured official Gateway. The server identifies it as `Admins` / Administrator, so this run checked navigation and read-only page loading only. Forum showed an empty topic list; the new-topic category chooser opened and was cancelled without saving anything. The test account was signed out afterward, and the Gateway form returned with empty credential fields.
- Full Release solution build passed with 0 warnings and 0 errors. ServerChecks, Desktop Smoke, all 35 `tests/Website` scripts, and all 8 Control Center tool regressions passed (43 Website/Control Center scripts total).
- Login and logout necessarily exercised the production authentication endpoints for the explicitly designated test account; no post, topic, support ticket, moderation action, setting, or other application content was created or changed. No Website source changed, so no Website deployment was needed. Production API deployment remains blocked by the previously documented VPS memory guard.
- The public Website Support page was also checked in the browser with the same designated test account: sign-in succeeded, the empty owner-scoped ticket list and new-ticket form loaded, and the session logout explicitly reported server revocation. No ticket was submitted. Browser console contained no errors or warnings. GitHub Actions Quality run #287 passed the Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for the preceding documentation commit.

## Desktop multi-monitor window recovery · 2026-12-11

- Startup now restores the Desktop window within the nearest display's usable area, including negative-coordinate monitors. Smoke coverage includes off-screen and overflow positions.
- Release solution build, Desktop Smoke, and ServerChecks passed. A fresh signed-out Desktop candidate was visually reviewed on the second 1920×1080 display and fit within its work area. No production service or data changed.
- Native screen-reader announcement, TPM hardware-backed behavior, independent MFA recovery, and owner acceptance remain open release criteria.

## Community search bounds and static Website update · 2026-12-13

- Added matching 100-character Forum and Nexus search limits across Desktop, Website, and the API-served Workspace mirror. Browser clients reject overlong queries locally; Workspace retains its minimum of two characters. Refreshed Forum and Workspace script cache keys and regression assertions.
- The isolated Desktop Smoke and all 38 Website regression scripts passed locally. GitHub Actions Quality run #423 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Published the static Website to `/srv/astatradon/releases/site-20261213-community-search-bounds-r1/root`. The full previous site remains reachable at rollback link `/srv/astatradon/current.rollback-community-search-bounds-20261213r1`, and the four changed-file predecessors are checksum-verified in root-only snapshot `/srv/astatradon/backups/site-community-search-bounds-20261213r1`.
- Public preflight passed all 19 configured routes, health checks, security headers, and API/Website release catalog parity. Live changed HTML/JavaScript hashes matched staged bytes; API health remained `ready`. No API deployment, database, account data, Nginx config, or service restart occurred. Latest VPS sample: 1,280,356 kB MemAvailable; API restart count `0`.
- No UI was opened during this update; the user's 32-inch YouTube display remained untouched.
## Direct messages post-deployment checks · 2026-12-14

- GitHub Quality run #449 passed both Windows Release/regression and PostgreSQL authorization integration jobs. VPS services remain active; API health is ready, Workspace assets return 200, and anonymous direct-dialog access returns 401.
- Removed rollout-specific staging files and helper scripts and dropped the isolated migration clone after checking it had no active sessions. The active release, rollback release, production database, and verified backup remain intact.
- This confirms only the direct-messages rollout; all six broader overhaul checklist items and final acceptance remain open.

## Trusted-device PostgreSQL integration coverage · 2026-12-14

- Extended the isolated closed-channel integration harness with end-to-end Device Trust cases: mismatched installation ID denial, a valid P-256 challenge/login, one-use challenge rejection, trust-token rotation, old-token replay revocation, and removal of the device session. GitHub Quality run #451 passed the new cases against an ephemeral PostgreSQL database and passed Windows Release, security, Desktop Smoke, and Website regressions.
- Expanded the coverage to also reject changed strict-IP binding, changed SID pseudonym, and expired device credentials. GitHub Quality run #452 passed each of those cases against the ephemeral PostgreSQL API, along with successful P-256 login, one-use challenges, token rotation, replay-triggered revocation, and session invalidation. Fixtures remain confined to the disposable database; no production call or deployment was made.
## Achievement catalog verification · 2026-12-14

- Re-ran the existing local ServerChecks suite in Release mode with its database-unavailable test configuration. It passed and reported 64 unique achievement definitions, with complete metadata and Russian titles for all 64. Corrected two historical documentation counts that said 62.

## MFA PostgreSQL CI integration · 2026-12-14

- Extended the CI-isolated API/PostgreSQL test with a separate ephemeral MFA account. It verifies password reauthentication for enrollment, rejects an incorrect password and TOTP, enables TOTP and issues ten recovery codes, requires a second factor at login, rejects TOTP replay, accepts one recovery code exactly once, and confirms nine codes remain.
- The first CI attempt exposed an invalid plain-text test encryption key; the workflow now passes a valid Base64 encoding of a 32-byte test-only key. A second attempt exposed PowerShell array-expression precedence, corrected before the successful run.
- GitHub Actions Quality run #458 passed both PostgreSQL integration and Windows Release/regression jobs for commit `fe0e2ff05dc0a901939ebaabdd698ccfc9a21c72`. The same run passed Release build, server security checks, Desktop Smoke, and Website/Control Center regressions. Local checks also passed PowerShell parsing, Identity password-hash fixture creation, and RFC 6238 test vector `287082`.
- The test used only an ephemeral PostgreSQL service and generated fixture account; production configuration/data and public Website/API were unchanged. This improves automated MFA coverage but does not close independent recovery of the production encryption key, TPM runtime, broader P0 review, or release acceptance.
- Added MFA disable coverage: incorrect-password rejection, successful password plus one-time recovery-code disable, revocation of the previously issued session, password-only login after disable, and disabled status verification. Fixed the test SQL helper to preserve multiple result rows separately so both issued session-family UUIDs are tracked for cleanup.
- GitHub Actions Quality run #462 passed the PostgreSQL MFA/community integration job and Windows Release, ServerChecks, Desktop Smoke, and all Website/Control Center regression checks. Production settings, accounts, databases, and published Website/API remained unchanged.
## VPS capacity and public-site preflight · 2026-12-14

- After the owner reported expanded VPS storage, a read-only SSH check pinned to the previously confirmed host fingerprint found 1,939,476,480 bytes total RAM and 1,321,824,256 bytes available (~1.23 GiB), above the documented 352 MiB deployment/restart guard. The root filesystem has 42,264,129,536 bytes available (~39.4 GiB). API uses 83,951,616 bytes, restart count remains zero, and API/Nginx/PostgreSQL are active.
- `scripts/Test-PublicSiteRelease.ps1` passed all 17 configured routes, both health checks (`ready`), security-header checks, and exact API-catalog/Website-manifest parity: 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The VPS command and site preflight were read-only. No production file, service, account, database, or release catalog changed. Increased capacity clears the previous RAM/disk constraint; deployment remains gated on TPM hardware acceptance, independent MFA-key recovery, full screen-reader acceptance, remaining cross-component security review, and owner release acceptance.

## Workspace deletion confirmation and runtime regression · 2026-12-14

- Published a static Workspace update with an accessible in-app confirmation before removing local investigation cases, notes, entities, events, or links. The delete path proceeds only after explicit confirmation; cancel, native Escape close, and clicking outside the dialog return false. Cancel receives initial keyboard focus, and the dialog associates its title and action description for assistive technology.
- Strengthened `tests/Website/test-investigation-tools.cjs` from source-pattern assertions to behavioral checks of dialog focus, accessible name/description, cancel, explicit delete, Escape, and outside-click outcomes. `node tests/Website/test-investigation-tools.cjs` passes. Canonical and API-served Workspace source files remain byte-identical; CI Quality #464 passed Windows Release/regressions and PostgreSQL integration.
- Active immutable Website root is `/srv/astatradon/releases/site-20261214-investigation-confirm-r1/root`; prior target and exact previous Workspace assets remain in the root-only backup and rollback link recorded in `docs/SITE_DEPLOYMENT.md`. Post-publish public preflight passed all 19 route, health, header, and catalog checks; release package metadata is unchanged. No API restart, database, account, or release-catalog change occurred.
- The 2026-12-14 capacity recheck supersedes older low-memory entries: available VPS RAM is about 1.23 GiB and root disk has about 39.4 GiB free, above the documented 352 MiB deployment guard. Remaining 0.5.0 acceptance includes TPM-backed runtime on a TPM-ready device, independent recovery of the production MFA encryption key, verified Narrator speech, the broader cross-component P0 review and remaining UI/localization audit, and final owner acceptance. This incremental Website deployment does not accept or publish the paired 0.5.0 release.

## Desktop global search accessibility · 2026-12-14

The global-search dialog now moves keyboard focus to its query field when it opens, and the field exposes a descriptive Automation name to screen readers. Desktop Smoke asserts both behaviors alongside the existing source coverage checks for visible routes and real authorized API/local sources. `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings and 0 errors; the Desktop Smoke suite passed. This Desktop-only change does not alter the published static Website or paired 0.5.0 package; the latter remains gated by the open acceptance checklist.

### Global search Enter shortcut · 2026-12-14

The Desktop global-search field now runs the same validated search action when Enter is pressed, while keeping the explicit button available. The key event is handled to prevent unintended form behavior. The full Release solution build passed with 0 warnings and 0 errors; Desktop Smoke passed with checks for initial focus, accessible name, and Enter activation. Desktop-only source; no public-site or release-package files changed.

### Release download inactivity timeout · 2026-12-14

Release downloads now time out after 30 seconds without response headers or body data; the body-read timer resets whenever bytes arrive and does not impose a total download duration. User cancellation is preserved, and a timed-out download removes its partial file. Desktop Smoke passed the new stalled-stream cleanup regression and the full existing suite. Production Website/API and the paired release catalog were not changed.

### Workspace tool-dialog accessibility · 2026-12-14

Workspace local-investigation tool dialogs now have programmatically associated titles and purpose/privacy descriptions, and focus moves to the heading when each dialog opens. The script cache key was refreshed and the API-served HTML/JavaScript mirrors match Website source. The targeted Workspace regression and all Website/Control Center regression scripts passed. This static update does not accept or publish the paired 0.5.0 release; production site publication is pending CI and a verified root-only backup.

### Workspace tool-dialog accessibility deployment · 2026-12-14

The accessible dialog naming, purpose description, and focus placement are live on the public Website. The static deployment passed the 17-route release check, health/security/catalog checks, and live asset hash verification; CI #475 passed. It did not publish a paired Desktop/API release. See docs/SITE_DEPLOYMENT.md for backup and rollback details.

### Release download source visibility · 2026-12-14

Desktop now refuses HTTPS download URLs containing embedded credentials and labels the external download button with the canonical IDN host. This helps users see which site the browser will open while preserving manual installation and SHA-256 verification; it does not claim publisher-signature verification. The full Release solution build completed with zero warnings and zero errors, and the Desktop Smoke suite passed, including the Release-flow regression. This is a Desktop-only source change; the live Website and API were not changed because no Website/API asset or contract needed modification. Production release remains gated on TPM, independent MFA-key recovery, Narrator acceptance, and owner acceptance.

Desktop Releases channel labels now use Russian display names in the introductory card while retaining the Stable/Beta/Alpha values for API and persisted settings. The added localization guard passed in the full Desktop Smoke suite (exit 0).

### Intelligence IOC destination disclosure · 2026-12-14

IOC reference links use the shared HTTPS validator and display the destination hostname. The static Website deployment passed all 48 regressions and the 20-route health/security/release-catalog preflight. Backup, rollback, and hashes are recorded in docs/SITE_DEPLOYMENT.md. This does not close the paired 0.5.0 release gates.

### Forum Markdown link validation · 2026-12-14

Forum links are bounded, credential-free HTTPS URLs; rejected links remain inert, and accepted links display their canonical hostname. All 49 Website/Control Center regressions and the 20-route live preflight passed. Backup and rollback details are in docs/SITE_DEPLOYMENT.md. This does not close the paired 0.5.0 release gates.

### Official contact destination disclosure · 2026-12-14

The homepage validates official Website/GitHub contact URLs against HTTPS, bounds, whitespace, and credential checks; GitHub links must identify a repository on `github.com`. External links show their canonical destination hostname. All 42 Website regressions and GitHub Quality CI #483 passed. The static site was published with a verified root-only backup and rollback pointer; all 17 public preflight routes, health/security checks, and package-catalog parity passed. API, PostgreSQL, account records, Nginx configuration, release metadata, and the Desktop package were untouched. Broader security and paired-release acceptance remain open.

### Intelligence map reference destination disclosure · 2026-12-14

Map popups now show the canonical hostname of the already-validated HTTPS geolocation reference, so the destination is visible before a user follows it. All 50 Website/Website-tool regressions and GitHub Quality CI #486 passed. The static production update has a verified root-only backup, rollback target, 17-route public preflight, ready health endpoints, and matching API/Website package metadata. No API or database state changed; broader security and paired-release gates remain open.

## Release download destination validation · 2026-12-14

The public Releases page independently validates API-provided package URLs. Same-origin links must stay under `/download/`; external links require HTTPS, reject credentials, and display the complete destination host including a non-default port. Unsafe links are disabled. The release page cache key was refreshed. All 50 Website/Website-tool regression scripts passed locally. GitHub CI and static production publication with a verified root-only backup, rollback target, and live preflight remain pending. No API, database, account, or release metadata changed. This does not close the overall 0.5.0 acceptance gates.

### Release download destination validation · 2026-12-14

The Releases page now independently validates API-provided download URLs: same-origin links must remain under `/download/`; external links require HTTPS, reject credentials, and display the complete host. Unsafe URLs are disabled. The page script cache key was refreshed. All 50 Website and Website-tool regressions passed locally and GitHub Quality CI #488 passed all PostgreSQL, Windows Release, server security, Desktop Smoke, and website jobs. The static production update was published with a verified root-only backup and rollback target; all 17 public routes, ready health endpoints, security headers, API/Website package parity, and live asset hashes passed. No API, database, account, release metadata, or Desktop package changed; API restart count remained zero. Broader security and paired 0.5.0 acceptance gates remain open.

## Control Center release destination disclosure · 2026-12-14

The owner-only release list now displays the validated host (including a non-default port) for each download link. The cache key and API-served static mirror were refreshed; raw, gzip and Brotli assets match. All 50 Website and Website-tool regression scripts passed locally. GitHub CI and publication with a verified root-only backup/rollback remain pending. No API binary, database or release metadata changed.

### Control Center release destination disclosure — published · 2026-12-14

GitHub Quality CI #490 passed, and the static Control Center update is live with a verified root-only backup, rollback target, matching raw/gzip/Brotli mirrors, 17-route public preflight, ready health endpoints, security headers, and API/Website release catalog parity. Live HTML and JavaScript responses expose the refreshed cache key and host-label behavior. No API process, PostgreSQL, account data, release metadata, or Desktop package changed; API restart count remained 0. This closes only the publication gate for this static change, not the broader paired 0.5.0 acceptance gates. Deployment hashes and paths are in `docs/SITE_DEPLOYMENT.md`.

### Workspace tool input resource bounds · 2026-12-14

The focused cross-component tool-flow audit found that several local text tools accepted unbounded pasted input, although individual operations had their own limits. Workspace now caps text tools at 1 MiB and Base64 at 2 MiB, displays the limit accessibly in Russian, and checks it before any parsing, hashing, or other work. Website and API-served HTML/JavaScript remain identical. All 50 Website/Control Center regressions and GitHub Quality CI #492 passed. The static site was published with a verified root-only backup and rollback target; all 17 live routes, health, security headers, catalog parity, and the changed Workspace page/script passed. The API was not restarted. This closes only this specific tool-input issue; the broader cross-component audit and 0.5.0 acceptance remain open. See `docs/SITE_DEPLOYMENT.md` for deployment paths and hashes.
### Workspace legacy local record limits · 2026-12-14

The legacy Case Manager and Research Notes tools now cap individual entries at 2,000 characters, each list at 1,000 records, and each serialized store at 1 MB. Validation happens before `localStorage.setItem`; malformed stores, count overflow, text overflow, byte overflow, or browser quota errors leave existing records intact. Website and API-served Workspace sources remain synchronized. Regression coverage verifies the count and aggregate byte limits preserve the exact stored value. This does not close the overall 0.5.0 audit; publishing the API-served asset remains subject to the paired server release gates.
### Intelligence map local storage integrity · 2026-12-14

The Intelligence Map now validates entity/link counts and a 1 MB serialized-storage ceiling before every mutation. Saves are transactional: the in-memory map advances only after `localStorage.setItem` succeeds. Invalid or over-limit stored data remains untouched and enters a read-only recovery state; importing a validated backup or clearing data requires the existing explicit confirmation. Count, byte, damaged-store, restore, and browser quota regressions pass. The local map now loads its storage module before UI actions. Production publication awaits CI, the verified static-site backup, and live preflight; this is not final 0.5.0 acceptance.

### Intelligence Map storage integrity · published · 2026-12-14

- GitHub Quality CI #497 passed all PostgreSQL, Release build, server security, Desktop Smoke, and Website/Control Center checks.
- Published the map recovery change as a static-only root with a verified root-only backup and rollback target. The 17-route public preflight passed; live Intelligence HTML and both scripts matched the tested hashes, health remained `ready`, and API/Website package metadata remained identical.
- No API, PostgreSQL, account data, Nginx configuration, release metadata, or Desktop package changed; API restart count remained 0. External and final 0.5.0 acceptance gates remain open. Deployment evidence is in `docs/SITE_DEPLOYMENT.md`.

## Bounded Desktop crash diagnostics · 2026-12-14

- Crash callbacks now append through a synchronized 128,000-byte bounded writer, retaining at most the current and previous segment. Exception messages remain excluded; stack traces stay capped at 12,000 characters.
- Desktop Smoke passed, including a rotation regression that checks the two segment size bounds and confirms the newest entries are retained. The change is Desktop-only; Website and API sources and production remain unchanged.
## All Desktop diagnostic logs bounded · 2026-12-14

- Desktop breadcrumbs, Gateway failures, and the normal warning/error event log now use a shared Core writer with exact byte-bounded rotation. Gateway and crash segments are capped at 128,000 bytes; event-log segments are capped at 1,000,000 bytes, event categories at 160 characters, and formatted state and exception messages are omitted.
- Windows Desktop Smoke passed, including 6,000 events to exercise rotation and assertions that both retained event-log segments remain within 1,000,000 bytes. Website/API assets were unchanged; no production data or services were touched.
## Shared bounded diagnostics · CI verification · 2026-12-14

- Moved the bounded writer into Core and applied it to Desktop crash/breadcrumb/event logs and Startup Gateway/inspection logs. GitHub Quality run #503 passed Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions, and isolated PostgreSQL authorization integration.
- The standalone Startup Release build passed with zero warnings and errors. The source change affects no Website asset, production service, or user data.
## Workspace local preference resilience · 2026-12-14

- Arsenal favorites and recent tools now read and write through a guarded helper with 16 KiB, item-count, and field-length bounds. Malformed or oversized saved values are preserved and reported on mutation; storage denial or quota errors do not prevent Workspace initialization.
- Website/Control Center regressions pass locally, including API-mirror parity and malformed/oversized/unavailable/quota storage cases. GitHub Quality run #505 passed Windows Release/regression and PostgreSQL authorization integration. The static Workspace update is published; all 17 routes and health endpoints pass, live asset hashes match, the root-only backup and rollback target are verified, and API restart count remains 0. See `docs/SITE_DEPLOYMENT.md`.
- The overall 0.5.0 release remains gated on hardware TPM verification, independent MFA key recovery, accessibility confirmation, and final owner acceptance.

### Desktop authentication origin allowlist · 2026-12-14

Desktop AccountClient now accepts only the official apex and `api` HTTPS hosts or HTTPS loopback for development, instead of trusting arbitrary subdomains for credential-bearing requests. Smoke regression rejects `unexpected.astatradon.online` while preserving both approved production hosts. Full Release solution build and Desktop Smoke passed; 0 warnings/errors. No Website/API production assets changed. This candidate code change must be included in the eventual paired release bundle; other 0.5.0 acceptance gates remain open.

### Release builder legal approval gate · 2026-12-14

Website candidate generation and paired bundle verification now reject Terms/Privacy pages marked draft or non-operative, and require their document versions to match the registration contract. Local negative checks confirmed the builder stops before creating output and the bundle verifier rejects the current draft-bearing archive. No site or API was deployed. Owner-approved legal copy remains required before a publishable Website candidate can be built.

The shared approval check now lives in `scripts/PublicLegalGate.psm1` and is also used by the public-site preflight. A Windows PowerShell fixture regression covers accepted matching copy and rejection of draft markers, version mismatches, and draft registration versions; it is wired into Quality CI. The fixture and all 54 Website/Control Center regressions pass locally. Refactoring the preflight made one structural test stale; that test now verifies use of the shared gate. CI verification for the corrected revision is pending.

### Release download origin allowlist · 2026-12-14

The release downloader now accepts only the official HTTPS website `/download/` origin or loopback for local development. Desktop API settings and release-link rendering use exact official host checks. Smoke verifies disallowed subdomains fail before a request is sent; full Release build and Desktop Smoke pass. No Website asset or production state changed; CI for this follow-up is pending.

### Public release preflight complete diagnostics · 2026-12-14

The read-only public-site preflight now continues through every route and aggregates route, security-header, health, and API/Website release-manifest failures into one final report. PowerShell parsing passed. The live check returned HTTP 200 for the 13 primary pages and all three API/manifest endpoints; both health endpoints reported `ready`, and the 0.5.0 package catalog matched the Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). It also surfaced both unresolved legal routes: `/terms/` and `/privacy/` return HTTP 404. No production data was changed. The release remains blocked until owner-approved legal documents are published and pass the shared approval gate.

### Desktop guest-mode and local cryptography UI check · 2026-12-14

- On the isolated QA Desktop build, verified the Profile page remains gated while signed out and displays no account data. The guest session stays local.
- Ran the SHA-256 tool with the non-sensitive fixture `astatradon-qa`; the app returned `5A578F51EE015976EA6CD01AC7E8B10445EE322D2F60718D6EB5E66FB6A84B0B`, matching an independent SHA-256 calculation. No external service was called and no account or production state changed.
- This is a narrow manual UI check, not full Desktop acceptance. Hardware TPM, independent MFA-key recovery, Narrator speech, remaining user flows, legal approval, and owner acceptance remain open.

### Dedicated Desktop user leaderboard · 2026-12-14

- Added the separate, authenticated “Рейтинг пользователей” navigation item required by the specification. It exposes the existing server-backed overall/current-season and direction filters, signed-in user's progression, and XP history. Achievement navigation now opens only achievement content.
- Updated the Russian desktop resource catalog and added Smoke assertions for the localized route and account gate. Desktop Smoke passed; the Release build completed with zero warnings and errors.
- This Desktop-only change is on the development branch. No website/API production asset, account data, database, or running service was changed; the paired 0.5.0 release gates remain open.

### Dedicated Desktop account security navigation · 2026-12-14

- Added a separately localized, sign-in-gated Security page to the Account navigation and account menu. The page consolidates login history, trusted devices, active sessions, and security notification preferences using the existing authenticated API flows.
- Security actions re-render their current page after a successful change. The general Settings page and its security categories remain available.
- Desktop Smoke passed with the new route/navigation assertions; the Desktop Release build completed with zero warnings and errors, and `git diff --check` passed. Visual QA and GitHub CI remain pending. No Website/API production state or account data changed.

## Gateway keyboard focus report mismatch · 2026-12-14

- Rechecked the current isolated Desktop QA build with empty credentials. The initial focused-control report identifies Email. After pressing Tab, the visible focus outline moves to Password, but the UI Automation snapshot still reports Email; after another Tab, the outline moves to “Показать пароль”, while the snapshot continues to report Email. The visual tab order advances, and no credentials were entered or submitted.
- This confirms a stale/mismatched focused-element report in the Windows UI Automation path for this screen. It does not establish whether Narrator's spoken output is also stale; spoken Narrator output remains unverified. No speculative focus-order code change was made.

## CTF answer-leaking hint correction · 2026-12-14

- Read-only inspection of the live `/academy/ctf.json` confirmed the hard authentication-pattern exercise's always-visible hint stated its answer, `password-spray`.
- Reworded the canonical Website challenge catalog and legacy API/static mirror to direct learners to compare unique-account and fingerprint counts without naming the classification. Added a regression assertion that the answer cannot appear in the hint and retained the five-tier, server-owned answer checks.
- Verification: full Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, and all 54 Website/Control Center regression scripts passed. The correction was initially local; its subsequent static-only production publication is recorded below. API and database state were not changed.

## Current Desktop QA package mismatch · 2026-12-14

- The running `artifacts/monitor-qa-20261214` window showed a sidebar without the current-source “Рейтинг пользователей” and “Безопасность” items. The current-source Smoke suite covers both destinations, so this visible window is an older QA build and does not prove visual acceptance of the latest source.
- Rebuild and visually inspect a fresh isolated QA package before marking the Desktop UI gate complete. The open window remained signed out in guest mode; no lesson answer or account mutation was submitted.

## Fresh Desktop QA package and Gateway sign-in · 2026-12-14

- Built and launched the isolated `ctf-hint-qa-20261214` package. The visible current-source sidebar contains the dedicated “Рейтинг пользователей” and “Безопасность” destinations. The Academy's hard authentication-pattern hint directs learners to compare unique-account and fingerprint counts without giving away the classification.
- The user-provided QA account authenticated successfully against the production Gateway. It displayed “Admins” / Administrator, matching the privileged QA identity recorded in the earlier multi-display verification. No administration page, account-setting action, or CTF answer was submitted; the session was signed out after the check. Member-level acceptance requires a separate least-privilege fixture.
- GitHub Quality run #540 for `c6d34cf` completed successfully. UI QA used the isolated package and did not publish or modify production Website/API assets or account data. This verifies the listed visible flows, not complete Desktop acceptance; legal, hardware TPM, independent MFA key recovery, Narrator speech, wider cross-component review, and owner acceptance remain open.

## Static Website CTF hint correction · 2026-12-14

- Following successful Quality CI #540, published only `/academy/ctf.json` in an immutable static root. `/srv/astatradon/releases/site-20261214-ctf-hint-r1/root` is active; a recursive comparison confirmed its only content difference from the previous root is `academy/ctf.json`.
- Root-only snapshot `/srv/astatradon/backups/site-ctf-hint-20261214r1` (mode 700) preserves the prior catalog and exact root target; both entries passed `sha256sum -c SHA256SUMS`. Rollback symlink `/srv/astatradon/current.rollback-ctf-hint-20261214r1` points to the previous immutable root `/srv/astatradon/releases/site-20261214-workspace-safe-preferences-r1/root`.
- `nginx -t` passed before and after the atomic switch. The live catalog returned HTTP 200, `application/json`, exact SHA-256 `ABEEE92F3746114B296CD96EFECA54D901A39BEB90E64FC56CB63EE8837EF19B`, and the corrected answer-free hint. All 17 public route checks, ready health endpoints, response security headers, API/Website release catalog parity, and service checks passed. API restart count remained zero.
- No API binary, PostgreSQL/account data, release metadata, Nginx configuration, or Desktop package changed. Public `/terms/` and `/privacy/` still return HTTP 404; this remains a blocker for the paired 0.5.0 release. The static fix does not close the overall acceptance gates.

## Fresh current-source Desktop visual QA and public preflight · 2026-12-14

- Built the current source into an isolated QA package on drive A:. The portable ZIP is 149,583,376 bytes; SHA-256 `E0EA8447533A30A289A8E6425FA34507FB6C88EE89045365782812B9555DB8C5`. No production asset or release manifest was changed.
- Opened the app in guest mode on the secondary 1920×1080 display (capture origin x=1927). Academy shows all nine courses and the isolated CTF lab; the hard authentication-pattern hint compares unique accounts and credential fingerprints without revealing `password-spray`. No answer or account mutation was submitted.
- Existing `tests/Website/test-ctf-five-tiers.cjs` passed against canonical Website sources. The freshly published Desktop `Academy/ctf.json` was compared with the canonical catalog and contains the same corrected hint.
- The complete local regression set passed: all 45 `tests/Website/test-*.cjs` scripts, Release `AstatRadon.ServerChecks`, and Release `AstatRadon.Smoke` (including session, MFA, permission, update/downloader, responsive layout, localization, and local-data integrity assertions).
- Re-ran `scripts/Test-PublicSiteRelease.ps1`: all 17 non-legal public routes, both ready health endpoints, and API/Website package manifest parity passed. The preflight correctly failed only because `/terms/` and `/privacy/` return HTTP 404. These legal documents must be supplied/approved before that gate can close.
- Full overhaul remains open: cross-component audit, TPM hardware runtime, independent MFA key recovery, spoken Narrator output, remaining full-screen/user-flow acceptance, legal-route approval, and paired release acceptance.

## Guest settings access and server-data gating · 2026-12-14

- The general Settings page now opens in offline guest mode. Appearance, local privacy preferences, local provider-key controls, backup/restore, update channel, and About remain available without an account.
- Login history, trusted devices, active sessions, security-notification controls, and server platform contacts remain behind account authentication; guest users see an explicit Gateway entry point. The guest account card contains no cached identity, and guest rendering does not call the authenticated platform-settings API.
- Release build succeeded with zero warnings/errors. Release Desktop Smoke passed, including a new regression check for the guest route and account-gated settings. `git diff --check` passed.
- Visual verification on the secondary 1920×1080 display confirmed the local categories and backup controls are present while the four account-security categories are gated. No settings were changed, no backup was imported, and no server/account data was modified.
- Isolated QA ZIP: 149,583,795 bytes; SHA-256 `92D71E94D37DB8C4C7E6DC5859AF56DA61DC9130A1AB453CBE789BA9C7B3CC77`. This QA package is not published as a release.
- No Website source changed. Public release remains blocked on the approved Terms and Privacy pages described above; this Desktop-only update is being synchronized to GitHub without changing production Website/API assets.

## Cross-component P0 review · local Evidence Vault and public disclosures · 2026-12-14

- Re-read the canonical Website Evidence Vault implementation and UI. It derives AES-256-GCM keys with PBKDF2-SHA-256 (210,000 iterations), uses fresh random 128-bit salts and 96-bit IVs, authenticates the ciphertext, encrypts the original filename/type, caps source files at 20 MiB, and never uploads or persists the source file. Wrong passphrases and modified ciphertext fail closed; decrypted names strip path separators and control characters.
- `node tests/Website/test-evidence-vault.cjs` passed, including round-trip bytes/metadata, filename privacy, wrong-passphrase rejection, tamper rejection, and minimum phrase length. Both Website and API-served Evidence Vault scripts pass Node syntax checks and their SHA-256 files match byte-for-byte.
- `node tests/Website/test-public-development-disclosure.cjs` passed over 339 Website/Desktop public text sources and the public changelog. Search found only an intended user-facing local-map recovery export label; no developer-tool or source-reconstruction disclosure was found.
- This closes only the reviewed local Evidence Vault and public-disclosure slice of the broader P0 review. No source, production Website/API, database, or user data was changed in this audit pass; the full cross-component review and 0.5.0 acceptance gates remain open.

## Cross-component tool-flow audit · Desktop Arsenal · 2026-12-14

- Compared all 44 unique operation IDs exposed by the Desktop Arsenal catalog against its network/local dispatch branches and the shared `ToolEngine`; every catalog operation resolves to an explicit handler. The catalog spans 15 categories and correctly marks provider-key-only ThreatFox/URLhaus actions as unavailable until a local key is present.
- Reviewed the launch gates and representative handler paths: sensitive network checks require a fresh per-run authorization checkbox, local file analysis is bounded, external public lookups are separated from local processing, failures clear stale results and use the safe localized error mapper, and the shared public-feed client disables redirects and cookies.
- `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj -c Release --no-restore` passed all 164 checks (exit code 0), including Arsenal failure handling, 15-category catalog wiring, consent for imported WSL tools, and archive path safety.
- On the packaged guest build, visually inspected the Settings guest gates and Arsenal's 15-category layout through the native accessibility tree and screen capture. Executed the local SHA-256 card with sample `hello`; the live UI returned `2CF24DBA5FB0A30E26E83B2AC5B9E29E1B161E5C1FA7425E73043362938B9824`, matching the known SHA-256, with the session still guest and no network request.
- Continued the live guest navigation check across Investigations, Forum, Nexus, and Academy. Investigations showed an empty local state and disclosed DPAPI/backup boundaries; Forum and Nexus displayed the Gateway requirement; Academy rendered all nine Russian course entries and five isolated CTF tasks. No CTF answer was submitted, and no local records/progress were changed.
- This audit confirms catalog-to-handler wiring and the covered safety paths; it is not a live network acceptance test for every external provider, nor a complete cross-component audit. No application, Website, production API, database, or user data changed in this pass. Remaining overhaul and release gates stay open.

## Website regression sweep · 2026-12-14

- Ran every `tests/Website/*.cjs` check from the current branch: all 45 scripts passed with exit code 0. Coverage includes ready-tool actions, legal publication gates, auth/session revocation, community access, support flows, localization, responsive layout, accessibility, CSP/proxy headers, and safe DOM handling.
- The release-legal-route test passing means the guard correctly recognizes that unapproved draft legal pages must not be published; it does not mean the Terms/Privacy publication gate is satisfied.
- This source-level sweep did not access the production site or exercise authenticated browser flows. No source, production Website/API, database, or user data changed during the sweep; broader end-to-end and release acceptance remain open.

## PostgreSQL migration preservation audit · 2026-12-14

- Reviewed the server's `--migrate` SQL block and its versioned XP/CTF changes. It adds tables/columns and replaces named constraints; it contains no table/column/schema/database drop or `TRUNCATE`. The CTF constraint replacement is guarded by a migration marker inside a transaction; the XP correction is also gated by its one-time marker. Legacy Analyst assignments are migrated into the separate professional-status field and audited before the administrative role becomes Member.
- Added a ServerChecks guard that fails if the migration block introduces `DROP TABLE/COLUMN/SCHEMA/DATABASE` or `TRUNCATE`. `dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj -c Release --no-restore` passed all 64 checks (exit code 0), including the new guard; `git diff --check` passed.
- This is a source review and automated invariant, not a new production migration run or data-restore demonstration. No database or user data was changed; the broader security audit and release gates remain open.

## Production capacity and key-presence recheck · 2026-12-14

- A fresh fingerprint-pinned, read-only SSH check found 1,205,540 kB available RAM (~1.15 GiB), 41,950,396,416 bytes free on `/`, API/Nginx/PostgreSQL active, and API restart count zero. The deployment capacity guard (352 MiB) is currently satisfied.
- The API process has the TOTP encryption setting; its value was not inspected. Independent recovery of the production key remains unverified, so this does not close the MFA recovery gate.
- No production state changed. The later GitHub Quality run #559 for commit `18e86896ac2eb702d88e33639d0ba8d4c9e8f1fc` passed both workflow jobs, superseding the pending run snapshot.

## Cross-component UI safety follow-up · 2026-12-14

- Rechecked the website's dynamic-HTML sinks: `node tests/Website/test-no-dynamic-html-sinks.cjs` passed for all 26 canonical JavaScript files, with no `innerHTML` assignments; `node tests/Website/test-forum-profile-preview.cjs` also passed its author-preview/accessibility fallback check.
- Secondary-monitor QA is currently ambiguous because multiple isolated AstatRadon test processes with the same window title are open. Selecting window IDs `2098122` and `722174` returned screenshots from a different visible window than the corresponding accessibility tree. No further UI actions were taken against that mismatched state; visual acceptance remains open until the test windows can be isolated reliably.
- GitHub Quality run #558 for commit `9a772ecb1e6159acf8848783992ac792eec22c47` completed successfully after this check. No source or production state changed in this follow-up.

## Fresh portable Desktop package · 2026-12-14

- Built the current 0.5.0 Desktop from this source state as `artifacts/AstatRadon-0.5.0-overhaul-20261214-r3-win-x64.zip` on drive A:. Archive size: 149,583,801 bytes; SHA-256: `DA0B0911012D9B795F3F25D80E925EA170B346E073F9C89B243FC1E4C165B9DB`. Packaged Desktop file version is 0.5.0.0.
- The portable launcher `--inspect` exited 0; all 164 Desktop Smoke checks passed. The archive's 543-row SHA-256 file manifest matched every bundled Desktop file; no PDB files were present, and the startup instructions and third-party notices are included.
- This is a local Desktop-only candidate, not a paired release. Website candidate building remains correctly blocked while Terms and Privacy are unapproved drafts. No production service, release catalog, account, or database was changed.
- GitHub Quality run #559 passed for source commit `18e86896ac2eb702d88e33639d0ba8d4c9e8f1fc`.

## Secondary-display QA window isolation · 2026-12-14

- Follow-up selected the isolated guest QA window `2098122`; one capture aligned its Settings accessibility tree and screenshot. A second same-titled window `722174` still produced swapped screen/tree content, confirming the multi-window capture ambiguity.
- Tried to close only the guest QA window through its title-bar control. The window remained in the process inventory; keyboard close then failed because the UI helper could not identify the foreground process. The three isolated QA windows remain open, and no account or local records were changed. Do not treat this as full UI acceptance.

# Workspace role localization · 2026-12-14

- Localized server-provided role names in the signed-in Workspace identity, Community message badges, and Community search results through the existing shared Russian role map. Unknown role labels remain visible as received; API role values, CSS capability checks, and message/search filters are unchanged.
- Refreshed the Workspace script cache key and synchronized the API-served Workspace copy through the existing MSBuild asset-sync target.
- The canonical and Website localization checks passed; all 45 `tests/Website/*.cjs` regressions passed. The API Release build passed with zero warnings and zero errors. GitHub Quality run #564 (`49272277692`) passed both Windows Release/regression and PostgreSQL community integration jobs.
- Published the static Workspace update after verifying a mode-700 root-only backup and its manifest. The active root is `/srv/astatradon/releases/site-20261214-workspace-role-localization-r1/root`; rollback targets the immediately prior `site-20261214-ctf-hint-r1` root. Live page/script hashes and all 17 configured non-legal public routes passed; both health endpoints remained `ready`, and API restart count stayed zero.
- This closes only the reviewed Workspace role-label localization gap, not the specification's full localization audit or paired 0.5.0 acceptance gates.

## Academy course-level localization · 2026-12-14

- Academy course cards and lesson headers now translate the display-only `INTRO` and `SANDBOX` prefixes into Russian. The catalog values and course identifiers remain unchanged.
- Added regression assertions to the canonical localization check and Website CI. All 45 Website regression scripts passed locally. GitHub Quality run #566 (`49274973852`) passed Windows Release/regressions and PostgreSQL community integration.
- Published `/srv/astatradon/releases/site-20261214-academy-levels-ru-r1/root` after verifying a mode-700 backup and manifest. The only changes from the previous immutable root are `academy/index.html` and `academy/academy.js`; their live SHA-256 values match the local files. `nginx -t` passed before/after, `/health` remained `ready`, and API restart count was unaffected.
- This closes one narrow Academy localization gap; full platform localization and 0.5.0 acceptance remain open.

## Academy rank and CTF difficulty localization · 2026-12-14

- Localized server-returned ranks in Academy progress, leaderboard rows, and successful CTF feedback through the shared Russian locale. CTF difficulty now prefers the Academy-specific labels, keeping `Easy` as `Лёгкий` instead of the generic `Простой`. API keys and values remain unchanged.
- Added regressions for rank rendering in all three surfaces and context-specific CTF difficulty. All 45 Website regression scripts passed locally; GitHub Quality run #568 (`49276715008`) passed Windows Release/regressions and PostgreSQL community integration.
- Published the immutable Website root `/srv/astatradon/releases/site-20261214-academy-rank-labels-r1/root` with a verified root-only backup and immediate rollback target. Only Academy HTML/JavaScript differ from the prior release. Live asset checksums match local files; `nginx -t`, HSTS/CSP, and `/health` checks passed; API restart count stayed 0.
- This closes a narrow set of Academy localization gaps; complete UI localization, legal approval, and overall 0.5.0 acceptance remain open.

## Public release preflight and TPM capability · 2026-12-14

- Post-publication `scripts/Test-PublicSiteRelease.ps1` verified all 13 public site pages and four health/release routes returned HTTP 200; both health endpoints reported `ready`. The API/Website release catalog parity check passed at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The only preflight failures are `/terms/` and `/privacy/`, both HTTP 404; the approved legal copy and route publication gate remain open.
- `Get-Tpm` reports `TpmPresent=False`, `TpmReady=False` on this Windows machine. Device Trust has a non-exportable TPM-provider path and a documented DPAPI CurrentUser fallback; its automated fallback checks pass, but hardware-key runtime verification requires a TPM-equipped test device. No account data or system settings were changed.

## Desktop update-screen acceptance · 2026-12-14

- Captured the isolated portable 0.5.0 guest QA window on the secondary display by its exact process-backed window identity; the primary 32-inch screen was left untouched. No sign-in was attempted.
- The update screen reports Desktop 0.5.0 on Stable, while the public catalog contains only a 0.5.0 Beta package. The app correctly disables download because the selected channel differs, and clearly reports that no Stable versions are available after checking. The UI also states that publisher signature verification is unavailable and automatic installation is disabled.
- This validates safe channel-mismatch handling and truthful installer limitations on the current package. It does not validate signed-package installation or authenticated account flows.

## Gateway initial keyboard focus follow-up · 2026-12-14

- Deferred the Gateway email-field focus request through the UI dispatcher after the control loads, and only applies it while the field is still attached and visible. This fixes focus being reported as Email while the first Tab could land on the API-settings button.
- Desktop Release build completed with 0 warnings and 0 errors; all 164 Desktop Smoke checks passed. Built isolated package `artifacts/AstatRadon-0.5.0-gateway-focus-dispatch-20261214-win-x64.zip` (149,583,858 bytes; SHA-256 `BE3F225E8B63800994657EEB56AB9344E6F292276DD4911D69B898BEF472B2C8`).
- Fresh runtime acceptance on the secondary display (capture origin x=1927) confirmed Windows UI Automation reports Email on launch and Password after one Tab. No credentials were entered and no form was submitted. The separate screen-capture helper still reports stale focus text; spoken Narrator output remains unverified.
- Desktop-only change; no Website assets, production API, release catalog, accounts, or databases were changed. It is not a signed/public release package.

## Gateway focus recheck and GitHub CI · 2026-12-14

- Rechecked the packaged Gateway window: its initial visible focus ring is on Email, Tab visibly moves to Password, and Shift+Tab returns to Email. No credentials were entered and no form was submitted. Windows UI Automation continues to report Email after Tab even while the Password ring is visibly active; Narrator speech remains unverified.
- GitHub Actions Quality run `49280809456` for commit `b1423c16fd2576b82ac94829f9de037cad39b55d` passed both Windows release/regression checks and PostgreSQL community authorization integration.
- This is a QA/documentation follow-up only; no application source, Website, production service, release catalog, account, or database changed.

## Gateway registration consent layout · 2026-12-14

- Gave each legal consent checkbox an explicit accessible name, separated the two controls visually, and assigned an explicit keyboard order before the document links and submit button. Shortened the visible document link captions to avoid truncation; full Terms and Privacy descriptions remain in the accessibility name, and the links still target the official HTTPS routes.
- Initial visual QA used a package containing a previously built Startup launcher. Rebuilt Startup from current source with `scripts/Build-Startup.ps1 -VersionName registration-layout-final-20261214 -Inspect`, then packaged that exact launcher using `-LauncherVersion registration-layout-final-20261214`.
- Fresh visual QA shows both unchecked consents and both one-line document links above the submit button. The API connection status is visible. No credentials were entered and registration was not submitted. UI Automation/input capture failed during the keyboard-order recheck, so runtime keyboard traversal remains open.
- Desktop Smoke and `git diff --check` passed. The portable QA archive is `artifacts/AstatRadon-0.5.0-registration-layout-final-20261214-win-x64.zip` (SHA-256 `351AB88EB7C9FE4208C87C39D5111A4C2DBB312CC8B89C4542544A802BE07CE8`). This does not close paired release gates; no production Website/API/account/database changes were made.
- Commit `f59656752bbf70896578c7222555787ea64dc45e` was pushed to GitHub; Quality run #579 (`49293470422`) passed Windows Release/regression checks and PostgreSQL community authorization integration.

## Desktop file signature localization · 2026-12-14

- The local bounded file-signature inspector displayed supported types in English. Its output now uses Russian names for PNG, JPEG, GIF, PDF, ZIP, PE, ELF, and RAR; detection patterns and resulting type distinctions are unchanged.
- Added Desktop Smoke coverage for all eight labels and the known English fallbacks. Release Smoke passed (167 checks, exit code 0); `git diff --check` passed. This is Desktop-only and does not change Website assets or production state.
## Desktop QA artifact freshness · 2026-12-14

- GitHub Actions Quality run `49295919145` passed both Windows release/regression and PostgreSQL community authorization jobs for commit `a2d71623f8bb8291dfc8d231eb255cee530f9e53`.
- A guest-mode visual spot check was made against the already-open `artifacts/monitor-qa-20261214` executable (SHA-256 `B1F1E38D45589CE3C6DA846B658C1A2381AD116E84B89C631630AF6D19EC13B8`, file timestamp 2026-12-14 07:54 UTC). It showed the Settings sign-in gate, but that binary predates the current source checkout and is not valid evidence against the current guest Settings implementation. Fresh packaged visual confirmation is recorded below. No login, network tool, preference change, or account data mutation occurred.
- This Desktop-only verification note does not change Website assets. The paired production release remains gated; no main-site deployment was made.

## Fresh guest Settings visual acceptance · 2026-12-14

- Built current-source portable candidate `artifacts/AstatRadon-0.5.0-guest-settings-current-20261214-win-x64.zip` (149,585,638 bytes; SHA-256 `EF10ADE7E846FC4B64550B060F2FC28434CF5B02277FA550517B065B1384ACE8`; Desktop executable SHA-256 `5AF204DA21CAC12AE4CB18FCE9893B978E98305BB5D124FC530E1D4F3F85CE51`).
- Opened that exact isolated package in guest mode and visually inspected Settings. Local accessibility, language, local-data, API-key, backup/import, update-channel, and About sections rendered; Security, trusted devices, sessions, and notifications each showed the expected sign-in gate. No credentials were entered, no settings were saved, and no account or server data was changed.
- This closes the stale-package uncertainty for guest Settings only. It does not verify authenticated settings or close broader release gates. Desktop-only QA; no Website assets or production services changed.

## Dependency and public preflight recheck · 2026-12-14

- `scripts/Check-NuGetVulnerabilities.ps1` passed against all 8 solution projects, including transitive dependencies.
- Re-ran the read-only public-site preflight. All other listed website routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; both health endpoints reported ready. API release catalog and Website manifest matched at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Preflight still fails only because `/terms/` and `/privacy/` return HTTP 404. The repository copies are explicitly unapproved drafts and contain owner/legal decisions that are not established in the current evidence. They remain unpublished; production was read-only.
- Ran every `tests/Website/*.cjs` regression script from this checkout: all 46 passed, including legal-draft gating, security headers/CSP, localization, auth/session revocation, local-data integrity, responsive layout, and accessible focus checks.

## Website Control Center compression parity · 2026-12-14

- Found all four tracked Website-side gzip/Brotli variants for `control/index.html` and `control/control.js` failed to decompress to their canonical sources. Regenerated them with the existing verified compression script and extended the localization regression to check both Website-side variants for each asset.
- The targeted test and all 46 Website regression scripts pass. Direct read-only HTTPS checks show the public Control Center HTML (gzip encoded) and script match the canonical Website sources, so this repaired the local Website/package assets without requiring a production switch. No API binary, database, release catalog, or account data changed.

## VPS capacity and public release recheck · 2026-12-14

- A fresh fingerprint-pinned read-only SSH check found API, Nginx, and PostgreSQL active; 1,205,892 kB available memory, no swap, and 41,499,045,888 bytes free on `/`. Active API and Website symlinks resolve to the 2026-12-14 direct-messages and support-login-guard releases. The five previously approved staging copies remain absent.
- The public release preflight passed every nonlegal route (17/19 total), both health endpoints are ready, and API/Website Beta 0.5.0 metadata match exactly (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). `/terms/` and `/privacy/` still return 404 and remain gated on owner-approved copy. No production state changed.
- GitHub Quality run #590 passed the PostgreSQL authorization integration and Windows Release, security, Desktop Smoke, legal-gate, and Website/Control Center regression jobs for the preceding documentation checkpoint.
- The TLS source review found both custom certificate callbacks already fail closed. Consolidated them through `TlsCertificatePolicy` and added executable Smoke assertions proving that only `SslPolicyErrors.None` is trusted. The full Desktop Smoke run completed successfully. GitHub Quality run #592 passed the prior documentation-only checkpoint; CI for this change is pending. No Website assets or production state changed.
- The authorized TLS probe now resolves its explicitly scoped hostname once and connects to one of those exact addresses, retaining the hostname for SNI/certificate validation. A deterministic loopback Smoke check confirms the injected resolver is called once and the socket connects to its returned address; the full Desktop Smoke suite passed. GitHub Quality run #594 (`49311201555`) passed all jobs for commit `546a3558553370b5b0dbfec9179efd20af46cf63`. No Website assets or production state changed.
## Workspace Evidence Vault buffer cleanup · 2026-12-14

- The browser Evidence Vault now clears its password bytes and temporary plaintext, metadata, ciphertext, and container buffers in `finally` blocks after successful or failed operations. It also checks the actual buffer length against the selected file size. The dialog clears the password field immediately and cannot be dismissed mid-operation. Tests cover success, wrong-passphrase and size-mismatch cleanup, and exact canonical/API asset parity. API Release build passed (0 warnings/errors) and all 46 Website regressions passed locally; live publication is pending GitHub CI.

## Desktop settings accessibility labels · 2026-12-14

- Added explicit Windows Automation names to the settings category filter, settings search field, and update-channel selector. The Desktop Smoke suite checks all three source declarations; the Release build and Smoke suite passed locally.
- Opened the exact current-source executable in guest mode and verified Windows UI Automation exposes «Категория настроек», «Поиск по настройкам», and «Канал обновлений». No credentials were entered, settings were not changed, and no account or server data was modified. GitHub Quality run `49317798118` is still running; its PostgreSQL authorization integration job has passed, while the Windows Release/regression job is in progress.
- This improves Desktop accessibility only. Website assets and production were not changed; broader 0.5.0 acceptance gates remain open.

## Desktop credential-field localization · 2026-12-14

- Localized the URLhaus and ThreatFox API-key field headers as «ключ API» so the Windows screen-reader names match the Russian interface. Added a Desktop Smoke regression for both names.
- Desktop Smoke passed with the new regression. Release build passed with 0 warnings and 0 errors using an isolated output directory because the open QA executable locks the normal output. GitHub Quality run #600 (`49318340560`) passed both Windows release/regression and PostgreSQL community authorization jobs for the preceding QA documentation commit; CI for this change is pending.
- Desktop-only change; no website asset, production service, or user data changed. Full 0.5.0 acceptance remains open.

## Settings credential labels · 2026-12-14

- Localized the URLhaus and ThreatFox API key field headers in Russian and added a Desktop Smoke regression for both labels. Smoke passed, and the isolated Desktop Release build completed with zero warnings and errors.
- Built `artifacts/AstatRadon-0.5.0-settings-localization-qa-20261214-win-x64.zip` (149,586,610 bytes; SHA-256 `A5CC1F8E4BE3C2D400BFC599FF9F012871695DBADF97F58685F3AA017F1BAF1C`).
- GitHub Quality run #601 (`49319666662`) passed Windows Release/regression checks, NuGet advisory scan, ServerChecks, Desktop Smoke, public legal release guard, Website/Control Center regressions, and PostgreSQL community authorization integration.
- Building the paired public Website candidate was stopped by its required approved-copy guard: `/terms/` and `/privacy/` source pages remain explicitly unapproved drafts. The production Website and API were not changed. The new archive is therefore a local QA artifact and is not the public download.
- A visual resize attempt in the open guest Settings window did not change its bounds; it does not add evidence for the 24-inch-display or multi-DPI acceptance gate. No login, credential entry, server mutation, or data change occurred.

## Portable package guards · 2026-12-14

- `tests/Test-StartupManifest.ps1` passed: the manifest accepts an omitted optional Server component and rejects a missing required Desktop component.
- `tests/Test-ThirdPartyNotices.ps1` passed: license expressions/files, notices, project URLs, and copyright are included; a NuGet package declaring a missing license file is rejected.
- These checks support the local 0.5.0 QA package only. The paired public Website candidate remains blocked by unapproved Terms and Privacy copy; no production state changed.

## Public release preflight recheck · 2026-12-14

- `scripts/Test-PublicSiteRelease.ps1` passed the 17 non-legal public routes, including `/health` and `/api/health` (`ready`). The Website download manifest and API release catalog match at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The only failures are `/terms/` and `/privacy/` returning HTTP 404. Their local content is explicitly marked unapproved, so no attempt was made to publish it. The freshly built Desktop QA archive is not the public package; production state was read-only.

## Windows Security audit cancellation · 2026-12-14

- Connected Arsenal's per-run cancellation token to the read-only Defender/Firewall PowerShell check. User cancellation now terminates the child process, requires its exit within two seconds, and clears cancelled output; the existing 10-second timeout and no-configuration-change behavior remain. Failure to stop the child is reported explicitly.
- Added Desktop Smoke assertions for the cancellation handoff and process termination. The full Release solution build passed with 0 warnings/errors, and Desktop Smoke completed successfully. This is Desktop-only; Website assets and production services are unchanged.

## Fresh multi-surface validation · 2026-12-14

- The complete ServerChecks suite passed, including strict trusted-device IP checks. Desktop Smoke passed, and all 46 Website/Control Center regression scripts passed.
- The full Release solution build passed with zero warnings and errors in an isolated output directory because an already-running QA Desktop process held the default output files open. No QA window was closed.
- A read-only UI Automation probe against an older Gateway process returned no accessibility state; it does not verify Narrator speech or current-source visual acceptance. No credentials, account changes, or production changes were made.
- Built QA-only portable archive `artifacts/AstatRadon-0.5.0-validation-20261214r1-win-x64.zip` (149,586,829 bytes; SHA-256 `39F9255C29E6BB52F3AC2BC0F745DD7314EEE1431261C3C5BD3B4439BA871805`). Startup manifest and third-party notice checks passed; the archive contains no PDB files and is not published as the public download.
- GitHub Quality run #610 passed both PostgreSQL authorization integration and Windows Release/regression jobs. Live read-only preflight confirmed all 17 nonlegal routes and both health checks ready, and Website/API release metadata match. `/terms/` and `/privacy/` still return 404 because local drafts are unapproved.
- The public release remains gated on owner-approved Terms/Privacy copy, TPM runtime validation, independent MFA key recovery, Narrator speech, broader acceptance, and final owner approval. No production Website/API state changed.

## Desktop Overview responsive card layout · 2026-12-14

- Replaced the Overview's single-column dashboard cards with an adaptive grid: one column below 640 px, two columns at 640–1119 px, and three columns at 1120 px and above. The grid recalculates from the available content width when the window resizes; non-Overview cards keep their existing layout.
- Added a Desktop Smoke regression for the grid thresholds, row/column assignment, resize handler, and widget wiring. Release Desktop build completed with 0 warnings and 0 errors; the full Desktop Smoke suite passed.
- Visually checked the current-source guest Overview on the secondary 1904×1032 QA monitor. It displayed three readable columns; the YouTube display was left untouched. No sign-in or server-side mutation was performed.
- Follow-up resize QA reduced the content area and confirmed the expected two-column state with readable card text. One-column visual QA remains open; its breakpoint is covered by the source regression.
- GitHub Quality run #640 (`49368398127`) passed Windows Release/security/Smoke/Website regression checks and Linux PostgreSQL authorization integration for commit `fff21f461cbe471518363fb12041a05e3b10f42d`.
- This is a Desktop-only source change. No Website/API deployment, production service, or user data changed. Full 0.5.0 acceptance gates remain open.

## Overview breakpoint policy checks · 2026-12-14

- Moved the column-count decision into `OverviewCardLayoutPolicy`, a UI-independent Desktop service linked into the Smoke executable. The visual grid still owns row/column arrangement.
- Desktop Smoke now executes the policy at 0, 639.99, 640, 1119.99, and 1120 DIP and confirms the expected 1/2/3-column transitions. The complete Smoke suite passed; the isolated Desktop Release build completed with 0 warnings and 0 errors.
- The QA display confirmed 3 columns at 1904×1032 and 2 columns after reducing the content width. A current-source guest window was subsequently resized on the secondary display to an 850×940 window; the Overview visibly switched to one column and the cards remained readable. At that narrow width, the quick-action row was clipped, so this closes only the one-column breakpoint check, not compact-window usability or full resize/DPI acceptance.
- GitHub Quality run #643 (`49372861094`) passed for source commit `ace48fba7f6cf18a0d03d5a8080b82abe4d5ce44`, including Windows Release/security/Smoke/Website regression checks and Linux PostgreSQL authorization integration.
- Desktop-only; Website/API, production services, and user data were not changed.

## Overview narrow-width visual check · 2026-12-14

- Reused the current-source `overview-grid-qa` guest executable on the secondary display and resized only that window. At an 850×940 window size, all visible Overview cards rendered in a single readable column, confirming the below-640-DIP behavior visually. No account login, submission, server mutation, or user-data change occurred.
- The compact view also revealed that the horizontal quick-action row extends beyond the available content width. This is recorded as a remaining narrow-window usability issue; the one-column card breakpoint itself is confirmed. No Website/API assets or production services were changed.

## Overview quick actions at narrow widths · 2026-12-14

- The narrow-window visual check exposed clipped Overview quick actions. Added an 820-DIP inline breakpoint that stacks the buttons vertically when content is narrower and keeps the original horizontal row on wider windows.
- Desktop Release built to isolated output with 0 warnings and 0 errors; the full Desktop Smoke suite passed, including finite and invalid-width policy cases. Rebuilt and opened the current-source guest app on the secondary display at 850×940; the five quick actions were fully visible as a vertical list and the cards remained one column. At 1430×1010 the same app kept the actions inline and rendered two card columns.
- GitHub Quality run #651 (`49383850546`) passed the Windows Release/security/Smoke/legal-gate/Website regression job and Linux PostgreSQL authorization integration.
- This is a Desktop-only fix; no Website/API asset, production service, account, or user data changed. Full resize/DPI and broader owner acceptance remain open.

## Portable Desktop QA candidate · 2026-12-14

- Built a fresh self-contained Windows x64 portable archive from the responsive Overview source: `artifacts/AstatRadon-0.5.0-win-x64-overview-actions-20261214r1.zip` (149,587,024 bytes; SHA-256 `FEEB228CE0760C5A232E2DDC4CC33A2F0DC02659C440C5182A6524DB48712FC0`).
- The archive contains 821 entries, no PDB symbols, the startup launcher, README, and third-party notices for 37 NuGet packages. Verified all 543 Desktop files listed in its startup hash manifest against the packaged files. Desktop assembly version is 0.5.0.0.
- This is a local QA candidate only, not a public release. The matched Website/API release bundle remains blocked by the approved Terms/Privacy publication gate; no production site, API, database, or user data changed.

## Community Website/API asset parity regression · 2026-12-14

- The existing responsive Community test compared only `index.html` and `workspace.css`, although the Website and API serve duplicate copies of all 12 workspace files. A read-only hash comparison found the current trees fully identical.
- Extended the regression to require the same relative file set and byte-identical contents for every asset in `sites/astatradon/src/workspace` and `src/AstatRadon.Server/wwwroot/workspace`. The focused test passed, then all 46 Website regression scripts passed.
- This strengthens the shared Website/API synchronization gate without changing product assets or production state. GitHub CI is pending.

## Overview layout invalid-width fallback · 2026-12-14

- The tested Overview column policy now treats negative, `NaN`, and positive or negative infinite widths as invalid and chooses the compact one-column fallback. Valid breakpoint behavior at 640 and 1120 DIP is unchanged.
- Moved row/column index mapping into the policy and added direct position checks for cards in one-, two-, and three-column layouts. Desktop Smoke passed with the new invalid-width and position cases. The Desktop Release build completed in isolated output with 0 warnings and 0 errors.
- The QA executable matching this source was not available on the secondary monitor for a one-column visual check. That visual acceptance remains open. This Desktop-only change does not alter Website source, production services, or user data; GitHub CI is pending.

## Academy progress preservation · 2026-12-14

- Academy browser progress now uses a bounded parser and validates the stored shape before reading it. Corrupt, oversized, or unavailable local storage enters a read-only fallback, shows a Russian status message, and never overwrites the original key automatically. Save failures disable subsequent writes in that session.
- Added regression coverage for valid and empty progress, malformed/oversized entries, storage read failures, quota/write failures, and script load order. The focused test and JavaScript syntax checks pass; the full Website and Control Center regression set passed all 56 scripts.
- No production data was changed during local verification. Public Website deployment and GitHub CI for this commit are pending.

## Academy local-progress preservation deployment · 2026-12-14

The Academy now validates local browser progress before using it. Corrupt, oversized, and inaccessible records are handled in a read-only fallback; the page displays a warning and does not overwrite the original data. The focused regression covers valid/empty values, malformed and oversized records, read errors, write/quota errors, and script load order.

The static Website update changed only Academy HTML and the two Academy JavaScript files. The immutable deployment root, mode-700 backup, rollback target, three published SHA-256 values, route preflight, and CI run #647 are recorded in `docs/SITE_DEPLOYMENT.md`. All 56 Website/Control Center regression scripts and both CI jobs passed. The legal routes remain unavailable (HTTP 404), so the paired full 0.5.0 release remains gated.
## Intelligence graph zoom and pan · 2026-12-14

- Added accessible zoom controls, cursor-anchored Ctrl+wheel zoom, keyboard shortcuts, bounded drag panning, and responsive graph layout that preserves 13 px labels. The graph remains local-first; test fixtures stayed in an isolated browser profile.
- The dedicated headless browser check passed at 375, 500, and 768 CSS px with nine fixture entities, no horizontal overflow, and 13 px text. Zoom in/out, Ctrl+wheel, reset, drag pan, and click suppression after dragging passed. All 57 Website and Control Center regression scripts passed locally.
- The isolated browser profile contains the only test fixture data. No API, account data, database, or release catalog was changed.

## Intelligence graph zoom and pan deployment · 2026-12-14

- Published immutable static root `/srv/astatradon/releases/site-20261214-intelligence-graph-zoom-r1/root`; `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-intelligence-graph-zoom-20261214r1` points to the prior responsive graph root. Root-only backup `/srv/astatradon/backups/site-intelligence-graph-zoom-20261214r1` preserves the old page, CSS, map script, and active-root pointer; all backup manifest hashes verify.
- The new root differs from its predecessor in exactly four Intelligence assets: `index.html`, `map.css`, `map.js`, and `graph-viewport.js`. Live SHA-256 values match those built from commit `f9047c453f4e1c14d42a7fd345bd3a9a355824f4`; the page and all three versioned assets return HTTP 200.
- Nginx syntax passes after the atomic switch; CSP and HSTS remain present. API health is `ready`; Nginx/API/PostgreSQL are active and API restart count remains 0. GitHub Quality run #657 (`49393653476`) passed both Windows release/regression and PostgreSQL authorization integration jobs. No API, PostgreSQL, account data, or release catalog changed.

## Desktop keyboard navigation spot check · 2026-12-14

- On the isolated Guest QA app at 1904×1032 on the secondary display, Tab moved visible focus to a navigation item and Enter opened Investigations. UI Automation exposed section headings, the local-storage notice, search, and investigation actions. The app was returned to Settings; no records or account data changed.
- This closes only the tested keyboard route; Narrator speech, broader keyboard coverage, and DPI/resize acceptance remain open.

## Desktop Arsenal local execution spot check · 2026-12-14

- On the isolated Guest QA app at 1904×1032, the «Анализ текста» card accepted the fixture `alpha beta alpha` and returned 16 code points, 3 words, and word frequencies `alpha: 2`, `beta: 1`. The card and result were exposed through UI Automation; its availability and description identify local processing.
- The QA window was returned to Settings. The fixture was not saved or sent over the network, history was off, and no account, case, or other user data changed. This verifies one local Arsenal path only; the wider tool and role audit remains open.

## Desktop minimum resize width · 2026-12-14

- Set a 760-DIP minimum for the live Desktop shell through `OverlappedPresenter.PreferredMinimumWidth`, scaling the value for the active display and refreshing it on XAML scale changes and window moves. Saved sizes below that threshold are rejected and not persisted.
- Added policy and wiring coverage; the full Desktop Smoke suite and isolated Release build passed. A current-source guest QA window stopped at roughly 956 physical pixels on the scaled display, and the Arsenal header stayed visible. The test copy was returned to full size and closed.
- Desktop-only; no Website/API asset, service, account, database, or production setting was changed. Broader release acceptance remains open.

## Draft PR and full CI pass · 2026-12-14

- Opened draft PR #59 for the current overhaul branch: https://github.com/AstatRadon/AstatRadon/pull/59. It remains unmerged; no production deployment occurred as part of opening the PR.
- GitHub Actions Quality run #663 (`49404251914`) passed for source commit `b827da11e7e4665ebb9929b3f647126d076cf195`. Windows Release build and regression checks and PostgreSQL community authorization integration both succeeded.
- This verifies the listed automated checks only. Legal approval, TPM hardware validation, independent MFA key recovery, spoken Narrator output, broader acceptance, and final release approval remain open.

## Multi-display and local Arsenal spot check · 2026-12-14

- On the isolated current 0.5.0 QA package, moved the selected window to the adjacent display with the Windows display-move shortcut. The available capture changed from 960×1032 to 1904×1032; the window remained responsive and the wide Arsenal layout rendered.
- Navigated from Overview to Arsenal using its visible UI Automation button. The accessibility tree and screenshot agreed on the page and controls. The local text-analysis tool returned the expected result for `alpha beta alpha`: 16 code points, 3 words, and frequencies `alpha: 2`, `beta: 1`.
- Cleared the fixture input and returned the QA app to Overview. No credentials were entered, no network tool was run, and no user or production data was changed. This does not verify Narrator speech or all DPI scales and display configurations.

## Latest acceptance-matrix commit CI · 2026-12-15

- GitHub Actions Quality run #688 (`49419218792`, push) and run #689 (`49419225787`, pull request) both completed successfully for commit `56277e208bfc4695877009bcd098a0e7c801bc3a`.
- This confirms the repository's configured automated checks for the current documentation-only acceptance-matrix update. It does not close the open hardware, legal, key-recovery, accessibility, or owner-acceptance gates in `docs/PLATFORM_OVERHAUL_ACCEPTANCE_0.5.0.md`.

## Desktop test-account sign-in and sign-out · 2026-12-15

- On the isolated current 0.5.0 QA package, the owner-designated test account authenticated against the configured official API. The application loaded its authenticated Overview, displayed the server-provided `Admins · Администратор` role, and showed the expected progression/news/forum widgets. No MFA challenge was configured for this test account.
- Signed out through the account menu and confirmed Gateway returned with blank email and password fields. No profile, content, settings, or other account data was changed; the expected sign-in/sign-out session and audit events were generated. No credentials are recorded here.
- This verifies one valid Desktop login/logout path only. Registration, recovery, MFA failure paths, broader role acceptance, and the legal release gate remain open.


## Guest access boundary visual check · 2026-12-15

- On the isolated current-source Desktop QA package, the unauthenticated Nexus route displayed “Нужен аккаунт ASTAT” and offered to open Gateway. The local Investigations page remained available and disclosed that cases stay on-device, new Evidence Vault copies are DPAPI-protected and scoped to the current Windows profile, and those files need separate backup from SQLite.
- Checked on the secondary QA display at 1906×1033. No case, note, or evidence was created; no credentials were entered; no account or production data was changed. Navigation changed only within the local QA app.
- This confirms two guest-mode route boundaries and the local-data disclosure. It does not replace authenticated Community flows, broad feature/role/viewport acceptance, or the remaining TPM, MFA-key recovery, Narrator, legal, and release gates.

## First startup timing sample · 2026-12-15

- Built a separate QA directory from the current verified guest package using hard links for immutable package files and a fresh isolated local-artifacts folder; existing app windows were left untouched.
- Launched `AstatRadon.Desktop.exe --guest-offline` and measured 653 ms from process launch to the Windows main-window handle. A subsequent UI Automation and screenshot capture showed the initial Arsenal catalog rendered and the explicit guest/no-server-login status visible.
- This is one sample on a machine with warm runtime/filesystem caches. It measures window availability, not first-paint or interactive readiness. Repeated cold/warm samples, CPU/memory under active work, and long-list responsiveness remain open. No account or production data was used or changed.

## Production preflight and CI confirmation · 2026-12-15

- Fingerprint-pinned, read-only SSH found the five specifically approved legacy staging paths absent under `/srv/astatradon/staging`, so no deletion was performed. Active targets resolve to `/srv/astatradon/releases/site-20261214-intelligence-graph-zoom-r1/root` and `/opt/astatradon/releases/api-20261214-direct-messages-r1`. API, Nginx, and PostgreSQL are active; API restart count is 0. Root has 39,933,936 KiB available; `MemAvailable` is 1,178,504 KiB and swap is absent.
- Public `/health` and `/api/health` returned `ready`. `/download/release.json` and `/api/releases` both advertise Beta 0.5.0 at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. `/terms/` and `/privacy/` both still return 404, so approved legal copy remains a release gate. No production service, file, database, or release metadata was changed.
- GitHub Quality run #694 (`49422796239`) passed on commit `b739656ae136fd21e671a95a0b86e74bfc2cc61b`: Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal-gate enforcement, Website/Control Center regressions, API route inventory, comprehensive Community API integration, and PostgreSQL direct-message/closed-channel authorization. Automated checks passing does not approve the paired production release.

## Evidence Vault dialog workflow regression · 2026-12-15

- Extended `tests/Website/test-evidence-vault.cjs` to exercise the actual Workspace UI wrapper in one JavaScript realm with a browser-like DOM: encrypt and download a file, reject a wrong phrase without offering output, then decrypt the same container and verify restored bytes and filename. The test also confirms passphrase fields clear, the authentication error is shown, and closing the dialog revokes generated object URLs.
- `node tests/Website/test-evidence-vault.cjs` and the Ready catalog/source-parity regression passed locally. GitHub Quality run #792 (`49464150527`) passed Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration on commit `ca92b83f1001763f5b28dfa78aec07ff113812ad`. No product assets, production Website/API, database, or user data changed. The 0.5.0 release gates remain open.

## Arsenal guest search spot check · secondary display · 2026-12-15

- Inspected the isolated profile-theme QA package on the 24-inch secondary display without moving the YouTube window on the 32-inch display. In guest mode, opened Arsenal in a 1281×701 window, filtered the tool catalog by “DNS,” confirmed the DNS entry remained available and its system-resolver disclosure was visible, then cleared the filter. No network operation was launched and no account or production data changed.
- The view showed no horizontal clipping at this window size. This is a focused Arsenal search/viewport observation, not broad page, role, scaling, or minimum-size acceptance.

## Investigations and Academy guest viewport spot check · secondary display · 2026-12-15

- On the same isolated package and 1281×701 secondary-display window, opened Investigations and Academy. Investigations showed the empty local state and disclosed that cases stay on-device and new Evidence Vault copies are DPAPI-protected and scoped to the current Windows profile. Academy showed all nine courses and explained that guest progress is local while server progress is unavailable.
- No case, evidence, course completion, account, or production data was created or changed. Both visible views fit the horizontal viewport; this remains a focused guest sample, not exhaustive role, DPI, page, or minimum-size acceptance.

## Public Website and release-gate preflight · read-only · 2026-12-15

- Direct HTTPS GETs returned HTTP 200 for `/`, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`. Both health endpoints report `ready` with build hash `07149999DBA334CCAA0A120662F0A627B72BBD818D1B9051BF9EF182B9B80498`.
- The live API catalog and Website manifest agree on the currently published Beta 0.5.0 archive: 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`, published 2026-12-05. This is the existing public package, not the separately prepared current-source candidate.
- The Website and API health responses also include HSTS (`max-age=31536000`), CSP, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, and a Permissions-Policy disabling camera, microphone, and geolocation.
- `/terms/` and `/privacy/` both return HTTP 404. No production service, file, database, or release metadata was changed; the approved legal copy and final paired-release gates remain open.

## Desktop release-channel clarity · 2026-12-15

- On the isolated guest Desktop package, the Updates page correctly matched the public API catalog and Website manifest to Beta 0.5.0, then blocked downloading because the saved update-check channel is Stable. It also correctly reported that the selected Stable channel has no published versions. No package was downloaded and no setting was changed.
- The first card's “Канал” label could be read as describing the installed package rather than the selected update-check channel. Changed it to “Для проверки обновлений выбран канал”. Current-source Desktop Smoke passed after the text and regression assertion were updated. No public Website/API, package, account, or user data changed.

## Guest global-search authorization behavior · 2026-12-15

- On the isolated guest Desktop window on the 24-inch secondary display, read-only search for “academy” returned the Academy section but also reported Forum, Nexus, and News as failed sources. Source inspection confirmed these routes are account-protected; the failures were expected authorization denials rather than evidence of service outages.
- Updated global search to query those server-backed sources only when an account session exists. Guest searches continue across visible sections, Academy, and local notes, and now explain that sign-in is needed to search Forum, Nexus, and News. This avoids unnecessary unauthorized API requests and misleading source-error status.
- The full Desktop Smoke suite passed after adding a regression that verifies the authenticated guard precedes Forum search and that the guest sign-in hint is present. The inspected executable predates this change, so runtime confirmation of the updated wording awaits a fresh build. No account or user data was changed.

## Guest global-search fresh-build confirmation · secondary display · 2026-12-15

- Published the current source to an isolated QA directory and opened that exact executable on the 24-inch secondary display; the existing Desktop process was left untouched. In guest mode, searching for “academy” returned one Academy result, reported no failed sources, and displayed the sign-in explanation for Forum, Nexus, and News.
- This confirms the updated wording and behavior in the new executable. No login, network-backed search, account, or production data was used or changed. GitHub Quality run #805 (`49467202164`) passed on commit `4dacdac17a44d62d1615d195cb8bc8ddf9a566cb`. Public production deployment and the remaining 0.5.0 acceptance gates are still open.

## Guest account gates and update catalog · fresh build · secondary display · 2026-12-15

- Continued read-only visual inspection of the same isolated current-source executable at 1281×701 on the secondary display. Support and Security each showed the account-required message with a Gateway action. Plans explained that no payment catalog or processing is connected and showed no fabricated prices.
- On Updates, pressed “Проверить обновления” (read-only catalog/manifest requests). The API and Website agreed on Beta 0.5.0, 142.1 MiB, and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The saved Stable channel had no releases, and the Beta package was explicitly unavailable because its channel differed. No package was downloaded, no setting was changed, and no account or production data was modified.
- These focused guest-flow observations do not constitute authenticated, role-wide, or full viewport acceptance.

## Release preflight PowerShell compatibility · 2026-12-15

- The read-only public preflight passed all 17 nonlegal routes, both ready health endpoints, and Beta 0.5.0 API/Website manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`) under PowerShell 7. It reported only the expected Terms and Privacy HTTP 404 release blockers.
- Fixed Windows PowerShell 5.1 compatibility in the preflight: the imported Russian-text legal gate module and its fixture test now use UTF-8 BOM, HTTP error responses are normalized without PowerShell 7-only switches, and JSON parsing uses properties supported in both shells. The legal-gate test passes under both Windows PowerShell 5.1 and PowerShell 7; the public preflight now produces the same two specific legal-route failures in both shells rather than parser/parameter errors. No production service or data changed.
- The same guest runtime pass opened System Status and Roadmap. Status displayed seven service components as operational at snapshot time `2026-12-15 06:07` and correctly described its seven-day sample as checks rather than uptime. Roadmap exposed the already-recorded legacy category value `Tipes` as unknown alongside its existing `Asas` description; this production content was left unchanged.

## Test-account sign-in and logout recovery · 2026-12-15

- The user-authorized test-account login succeeded on the 24-inch secondary display, and the server profile identified the account as `Administrator`. No administration actions were taken. The login generated a production session and login-history event.
- Sign-out reported an error while the already-rendered privileged overview stayed visible. The server-side session revocation could not be verified. Updated Desktop sign-out to always rebuild the Gateway page on success or error and to clear authenticated UI state even if the local vault write fails.
- Isolated Desktop Release build: 0 warnings, 0 errors. Current-source Desktop Smoke: exit code 0, including logout error-path assertions. The public Website and API were not changed or published. Manual acceptance still needs a visual retest of the patched logout error path and confirmation that the test session is revoked server-side.

## Desktop logout UI retest · 2026-12-15

- On the isolated current-source QA app, the designated test account authenticated against the configured official API. Overview showed the server account as `Admins · Администратор`; no administration or account-setting actions were taken.
- Used the account menu's sign-out action. The app left the authenticated Overview and returned to Gateway with empty email and password fields. This verifies the patched client-side sign-out transition on this run; it does not independently prove server-side revocation or exercise a server-error response.
- No profile, content, settings, or other account data was changed. No credentials are recorded. Production Website/API assets and services were not changed; approved legal copy and final release acceptance remain open.

## Guest route check · Overview, Forum, News · 2026-12-15

- In the isolated guest Desktop process on the secondary QA display, Overview showed its guest welcome, local-only widgets, account sign-in guidance, and update summary. Forum and News showed explicit account-required states with a Gateway action.
- No sign-in was attempted; no account, local records, settings, or production data were changed. This is a three-route spot check, not full role/page acceptance.

## Current-source portable candidate · 2026-12-15

- Built a fresh self-contained Windows x64 Desktop package from source commit `af6b7aba91d54dd592c2bbf61df076c2a4d0729d`: `artifacts/AstatRadon-0.5.0-current-af6b7ab-20261215-win-x64.zip` (149,594,424 bytes; SHA-256 `634BD9A89B99A734E6750CB5742596A5C9AED5DE5C5A134ECE580D6873766F0F`).
- Verified all 543 Desktop manifest file hashes against the archive with no mismatches; the archive contains no PDB files. The packaged launcher `--inspect` exited 0 without starting an account session.
- The Website regressions for dynamic HTML sinks and Evidence Vault encryption/decryption, incorrect passphrase, filename privacy, local-only processing, and cleanup both passed.
- GitHub Quality run #875 (`49497044587`) passed Windows release/regression checks and PostgreSQL community authorization integration for the recorded checkpoint.
- This is a local Desktop candidate only. No current-source paired Website release or production publication is claimed; Terms/Privacy approval and final acceptance remain open. No production service, release catalog, account, or user data changed.

### Forum interactions · 2026-12-15

Added account-scoped forum bookmarks, distinct-account topic views, and per-account emoji reactions to PostgreSQL and the authenticated API, with controls in Website and Desktop. Repeated views do not inflate totals, bookmark searches are private, and only the fixed reaction set is accepted. Release solution build, Desktop Smoke, all Website/Control Center regressions, and the 84 Community route inventory pass locally. GitHub Quality run #916 passed the PostgreSQL interaction scenarios and Windows Release/security/Smoke/Website checks. No production service or account was changed.

## Current-source forum Desktop candidate · 2026-12-15

- Built a fresh portable Windows x64 Desktop package from current source commit `37cc6c6b9ebf4f93090fa5ac0dfef0a77c0f7fdf`: `artifacts/AstatRadon-0.5.0-forum-interactions-20261215-win-x64.zip` (149,595,686 bytes; SHA-256 `5CAA30F3A3060C1556DB24BE1917B76C17AFEBB885E7DEC35C38A81C5B0DE5F5`). All 543 Desktop manifest hashes match, no PDB files are present, and the launcher is packaged. The package was not opened interactively while screen use is paused.
- PR Quality run `49515496449` passed the Windows Release/security/Smoke/Website checks and PostgreSQL community authorization integration for this exact source revision. The Website candidate builder requires owner-approved Terms/Privacy pages and was not bypassed, so no paired public release or production change is claimed.

## Isolated guest UI spot check · 2026-12-15

- At 1426×900, launched the packaged Desktop executable directly with `--guest-offline --qa-profile visualqa20261215`; verified the separate `%LOCALAPPDATA%\AstatRadon\QAProfiles\visualqa20261215` data directory was created. No server login was performed.
- In this isolated profile, Arsenal and Academy rendered, the Academy course opened from the list, and selecting its quiz answer correctly required a confirmed account before answer verification/progress save. Screens showed vertical scrollbars and no horizontal clipping in the inspected views; scrolling itself was not tested.
- A preliminary attempt through the older packaged launcher did not forward the QA profile. That guest-only spot check showed the Gateway, Investigations, Forum account-required state, and a global search result for the public OSINT course with no source errors. It was stopped after discovery; it wrote startup diagnostics in the default application profile. No sign-in, account, content, settings, or production data was changed. These observations were not counted as isolated acceptance.
- This remains a focused guest sample, not broad role/page/DPI acceptance. Narrator, authenticated community interactions, hardware, legal approval, key recovery, and owner release acceptance remain open.

## Fresh launcher and Desktop candidate · 2026-12-15

- Built a fresh self-contained Windows x64 package from source commit `3cd16c2d53472fc775064ebf32cfb13a56b07488` using the current Startup launcher: `artifacts/AstatRadon-0.5.0-uiqa-20261215-win-x64.zip` (149,599,235 bytes; SHA-256 `AEB6D03D96C968D0EB4F10EB78366398FB35FF2920E77FB4265A8757422E4D26`). The embedded Desktop manifest lists 543 files; every archive hash matched and there were no PDB files. Startup `--inspect` exited successfully.
- In a clean `launchertest1215` QA profile, the fresh Gateway showed the login screen and guest option. Selecting guest forwarded both `--guest-offline` and `--qa-profile launchertest1215` to the Desktop process and created `%LOCALAPPDATA%\AstatRadon\QAProfiles\launchertest1215`.
- The fresh package rendered Arsenal and Academy, opened the OSINT course, and kept course answer verification gated behind a confirmed account. Forum showed its account-required state. Searching `OSINT` returned the Academy course, with no source errors, and explained that community search needs login. The 1426×900 screenshots showed no horizontal clipping in those views; broader scaling and scroll acceptance remains open.
- GitHub Quality run #932 passed Release build, server security, Desktop Smoke, Website/Control Center regressions, and PostgreSQL community authorization integration for the documented update. No production deployment was performed.
- The older packaged launcher used in the preliminary spot check did not forward the QA switch. It was stopped after discovery and wrote startup diagnostics in the default application profile. The direct isolated rerun and this fresh package check used separate QA profiles. No sign-in, account/content/settings change, or production data change occurred.
- This remains a focused guest sample, not broad role/page/DPI acceptance. Narrator, authenticated community interactions, hardware, legal approval, key recovery, and owner release acceptance remain open.

## Guest Dispatch preview in Desktop · 2026-12-15

- Desktop now opens Dispatch in guest mode and fetches only the bounded public preview endpoint. Guests see title, summary, category, date, and author; full announcement bodies, read receipts, and the archive remain behind sign-in. Signed-in owner controls continue to use the authenticated news records.
- Added regression checks for the Desktop guest route and for the API preview's eight-item limit and field privacy. `dotnet build AstatRadon.sln -c Release --no-restore`, Desktop Smoke, and ServerChecks passed locally. A clean guest QA profile at 1426×900 displayed the public empty state and the sign-in boundary. The live public endpoint currently returns no announcements.
- Portable candidate: `artifacts/AstatRadon-0.5.0-dispatch-public-qa3-20261215-win-x64.zip` (149,600,663 bytes; SHA-256 `4399ACA82D59FF0A838351129F37A482B800C5076CE5378C74F285E897DB3E3A`). All 543 manifest hashes match; no PDB files are present.
- GitHub Quality run #940 (`49529908424`) passed both Windows release/security/Smoke/Website/legal-gate checks and PostgreSQL community authorization integration for commit `9de01374e35529f338126fc96c292572be7fa81a`. No production service, account, or user data changed. Terms/Privacy approval and broad acceptance remain open; no Website publication is claimed.

## Live preflight after guest Dispatch update · 2026-12-15

Read-only preflight returned HTTP 200 for the home page and all 12 required nonlegal public pages, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`. Both health checks reported `ready`; API catalog and Website manifest matched at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. Only `/terms/` and `/privacy/` returned HTTP 404. No production state changed; legal approval remains the publication gate.

## Pre-existing guest window source check · 2026-12-15

The already-open `qa-screen-current-20261215` guest window was read-only inspected on the secondary display. Academy showed nine course cards and vertical scrolling with no visible horizontal clipping at 1426×912. SHA-256 of its running Desktop executable was `ACB01ACBA4B53BCE12C1B06D8838C7AF0E63125F06B7B3403AEA5BE0F57A9496`, which does not match the current Dispatch candidate's packaged executable (`FED7A2B321C291EC4DA35955A1191715F83E6FE6BFC310DA0BD00DEBF2788AA1`). This is explicitly excluded from current-source acceptance. Navigation was returned to Investigations; no record, setting, account, or production data was changed.

## Fresh current-HEAD portable package · 2026-12-15

- Rebuilt the portable Desktop package from HEAD `4b700baf39603b4b589d4956409068a8122398f7`: `artifacts/AstatRadon-0.5.0-qa415-20261215-win-x64.zip` (149,600,655 bytes; SHA-256 `83499DC40DE0D3EB92AA30EF8F19D2F5B4F556BACFDC2A5F785A7DCAC89D3439`). All 543 manifest-listed Desktop files match; the archive contains no PDB files. The packaged Startup launcher `--inspect` exited 0.
- GitHub Quality run #946 (`49532789570`) passed on this documentation commit. Product sources are unchanged from the previously tested Dispatch update; this rebuild only refreshes package metadata for the exact current HEAD. It is a local Desktop candidate, not a paired release or production update.


## Website Arsenal public-profile parity · 2026-12-15

- Added the Website Workspace action “ASTAT Public Profile”, using the existing permission-filtered `/profiles/{username}` endpoint already used by the community profile preview. It accepts only an exact 1–40 character ASTAT username and runs only after an explicit click. The result projection includes the basic public fields and optional fields only when their visibility flag is true; email, IP, tokens, and unrequested response properties are excluded. Closing the tool cancels the request.
- Added Russian input/output/network/privacy guidance, API/Website source parity, cache-busting asset update, and regression coverage for action wiring and field filtering. All 47 `tests/Website/*.cjs` checks passed; Release ServerChecks passed, including profile visibility safeguards. GitHub Quality run #950 passed Windows release/security/Smoke/Website/legal-gate checks and PostgreSQL community authorization integration.
- No production Website/API deployment was performed. The existing `/terms/` and `/privacy/` 404 legal gates remain unresolved; broad acceptance remains open.

## Intelligence map Russian labels · 2026-12-15

- The homepage demo and public map inserted four English labels dynamically after the shared locale had started observing page updates, but the Russian dictionary lacked those keys. Added Russian copy for the homepage Arsenal label and the map's section label, heading, and disclosure that markers refer to network infrastructure rather than threat actors.
- Updated only the map page's locale cache key and extended the localization regression to tie all four translations to their actual source strings. All 47 Website regression scripts and all 10 Website tool checks passed on current source, including the API-embedded locale parity check; `git diff --check` is clean. GitHub Quality run #956 passed both Windows Release/security/Smoke and PostgreSQL community authorization integration. The deployed `dist/` snapshot and production website were not modified because the live legal publication gate remains unresolved.
- Full Russian string review remains open. The canonical source changed; the deployed `dist/` snapshot and production website were not modified because the live legal publication gate remains unresolved.

## Forum accessible edit and moderation dialogs · 2026-12-15

- Replaced blocking browser prompts for Forum topic edits, reply edits, user reports, and moderator reasons with a shared native dialog. Topic title/body/tags and report/moderation reason lengths are bounded to the API's limits; all form labels are explicit, Escape/cancel closes without submission, each open resets its result, and submitted field contents are removed from the dialog on close.
- Moderation of a topic now names the selected action; hiding a topic shows a consequence note before the confirmation button. The existing permission-filtered API calls, request bodies, and server-side authorization remain in place.
- Added a Website regression for the dialog contract and updated the Forum asset cache keys. All 48 Website regressions and 10 Website tool checks passed, including syntax and public disclosure checks. GitHub Quality run #960 passed both Windows Release/security/Smoke and PostgreSQL community authorization integration. `dist/` and production were not changed; legal release gates remain unresolved.
