Warning: truncated output (original token count: 15188)
Total output lines: 277

# AstatRadon 0.5.0 Platform Overhaul

## 2026-12-03 — PostgreSQL recovery incident and startup resilience

- Read-only VPS inspection confirmed that the API exited six times between 15:08 and 15:09 UTC on December 2 while PostgreSQL returned SQLSTATE `57P03` (database recovering/not yet accepting connections) and a connection timeout. The owner-account lookup runs before the API host starts, so this transient database state terminated the process and systemd retried it. The API and Nginx are active now; fresh HTTPS checks for `/`, `/workspace/`, `/control/`, and `/api/health` returned HTTP 200, with health `ready`.
- The host remains resource constrained: root filesystem 9.8 GB with 117 MB free (99% used), 843 MiB RAM, 57 MB available at inspection, and no swap. Kernel logs show repeated OOM-killer activity, including a Kestrel process invoking the OOM killer; the exact relationship between those later memory events and the user-reported page load failure is unproven.
- `StartupDatabase.ResolveOwnerAccountIdAsync` now retries connection failures and PostgreSQL's temporary shutdown/recovery states every five seconds, honors host shutdown cancellation, retains first-run handling for missing schema, and surfaces permanent SQL errors. ServerChecks simulate SQLSTATE `57P03` then successful lookup and verify SQLSTATE `28P01` fails immediately.
- Release solution build completed with 0 warnings and 0 errors; ServerChecks, Desktop Smoke, and all 12 Website regression scripts passed. The API fix remains a source candidate; the API service and database were not changed.
- The tracked 0.5.0 package matches the local archive at 185,834,235 bytes / SHA-256 `ec3dbfd761a6e55c0a64c4439542d6c529760f5f04b37f9036280abf63fd2136`. Its 15 chunk files all differ from the currently published archive, so a safe immutable package update needs about 185 MB of additional disk space; the VPS had only 117 MB free. Package/API deployment was held to preserve rollback and production data.

## 2026-12-03 — Academy CTF evidence catalog publication

- Published only `academy/ctf.json` into immutable site root `/srv/astatradon/releases/site-20261203-academy-ctf-r1/root`, cloned from the previously active `/srv/astatradon/releases/site-20261203-role-labels-r1/root` using hard links. A file-by-file SHA-256 comparison confirmed that `academy/ctf.json` was the sole changed file; its digest matches the source. The root-only rollback record is `/srv/astatradon/backups/site-deploy-20261203-academy-ctf-r1` (mode 0700, owned by root).
- The active symlink was switched atomically. Live checks returned HTTP 200 for `/`, `/academy/`, `/academy/ctf.json`, `/workspace/`, `/control/`, `/download/release.json`, and `/api/health`; the Academy CTF JSON parses and has 3 challenges. API health remains `ready`. The old site root remains intact. API, PostgreSQL, Nginx configuration, user data, and release manifest/chunks were not modified.

## 2026-12-03 — Public copy regression guard

- Added `tests/Website/test-public-copy-audit.cjs` to scan the public README, changelog, canonical website source, nested website source, and API-packaged static assets for prohibited internal development-tool and app-recovery/decompilation wording. Internal security/operations documentation remains excluded from the public-copy check.
- The current source inventory passes. The previously found internal candidate/server path labels were removed from the public `CHANGELOG.md`; precise operational history remains in this internal overhaul journal.

## 2026-12-03 — Dependency audit and SkiaSharp refresh

- `dotnet list AstatRadon.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages in the eight solution projects. NuGet outdated-report review found newer major-version packages, which were not adopted across the existing .NET 10 target.
- Updated `SkiaSharp` and `SkiaSharp.NativeAssets.Linux.NoDependencies` from 4.158.0 to 4.159.0, the latest package version returned by the configured NuGet source. Full Release solution build: 0 warnings and 0 errors. ServerChecks, Desktop Smoke, all 11 Website tests, `Test-CommunityApi.ps1`, and `Test-AchievementsApi.ps1` passed. The PostgreSQL-backed image tests accepted a valid PNG and rejected malformed data after the change.
- Post-test queries found zero `nexustest_`, `nexusother_`, or `achievement_` accounts and zero news authored by temporary Community fixtures; the isolated PostgreSQL service was stopped. No production API or account data was changed.
- The published Workspace script remains byte-identical to both canonical Website source and API-packaged source (`B59738482B68A9322ACE15438929A646ECCF6CAF414CB761E4143FCAE47AE9E2`). This dependency refresh affects API image decoding, not static website assets, so no static deployment was needed.

## 2026-12-03 — Isolated PostgreSQL integration coverage

- Provisioned an isolated PostgreSQL 17.12 Windows binary instance under `A:\AstatRadon-support-localization-build\postgres-test-20261203`, listening only on `127.0.0.1:55439`. The official EDB archive hash matched its published sidecar (`520c8c6f19abb3b31fa83ec5e486e2f769eedd7593d94e60a7cda8a5bfb4df91`). Existing listener on port 55432 was not touched. PostgreSQL was stopped after testing.
- `scripts/Test-CommunityApi.ps1` passed end to end, including all 33 admin method/path denial shapes for Member, session rotation/replay, login-history and Device Trust ownership, device proof/token rotation/replay revocation, TOTP/recovery replay and disable, Nexus/Forum/Support access boundaries, attachment validation, Academy/CTF, 67 achievements, and public intelligence routes.
- `scripts/Test-AchievementsApi.ps1` passed the 67-item catalog and hidden metadata checks, owner-only manual boundaries, server-verified award conditions, idempotency, earned dates, and bounded progress (44/67 earned in the fixture). Added optional `-ServerDllPath` so this runner can use external build artifacts like the Community API runner.
- Post-run SQL verified zero `nexustest_`, `nexusother_`, or `achievement_` accounts and zero news authored by the temporary Community API fixture accounts. Tests used only the isolated local database; no production API or user records were touched.

## 2026-12-03 — Portable Windows x64 candidate

- Built a fresh self-contained candidate at `A:\AstatRadon-support-localization-build\release-candidate-20261203-r1\AstatRadon-0.5.0-overhaul-20261203-r1-win-x64.zip` (185,834,179 bytes; SHA-256 `7244FA36BE5A51F05A78C1CFAF647AB58843A82402A0FC573ACA936ABDD6F734`). ZIP opened successfully with 965 entries, including the launcher, README, file manifest, 544 Desktop files, and 191 diagnostic-probe files; no PDB or secret-key/database-dump extensions were present.
- Release solution build: 0 warnings/errors. Desktop Smoke, ServerChecks, and all 11 Website regression checks passed. Candidate is local only; it has not been published as the final release. The later isolated PostgreSQL integration checkpoint is recorded above. Interactive signed-in and Windows DPI visual checks remain open; current system drive C: is full, preventing the screen-control runtime from initializing.

## 2026-12-03 — Dedicated authentication request limit

- Audit found `AuthenticationRateLimit:RequestsPerMinute` set by the Community API test harness but unused by server middleware. Authentication endpoints previously relied only on the shared dynamic API IP limit.
- Added an independent fixed-window per-IP limit for `/auth/*`, defaulting to 10 requests/minute and configurable with that setting. Exceeding it returns `429` with `Retry-After: 60`. Added an in-process server pipeline check proving the configured auth limit takes effect independently of the general API budget.
- Server source and regression test only; not deployed. No production service or data changed.

## 2026-12-03 — Workspace production cache refresh

- Published only `workspace/index.html` and `workspace/workspace.js` into immutable root `/srv/astatradon/releases/site-20261203-role-labels-r1/root`; switched `/srv/astatradon/current` atomically. Production HTML now requests `workspace.js?v=20261203-role-labels-r1`. Public JavaScript contains the role-label localization helper and matches the committed SHA-256 (`B59738482B68A9322ACE15438929A646ECCF6CAF414CB761E4143FCAE47AE9E2`). HTML SHA-256: `DDD06E372857C1962B52CB9ED0B59343C21D36634F2C3C43ED2CE5975FE49DF7`.
- Created and verified root-only backup `/srv/astatradon/backups/site-deploy-20261203-role-labels-r1`, including the old active target, Nginx vhost, API service unit, and PostgreSQL custom-format dump (190,934 bytes; `pg_restore -l` succeeded). Previous static root `/srv/astatradon/releases/site-20261202-academy-l10n-r1/root` remains intact for rollback.
- After switching, `/`, `/workspace/`, `/control/`, `/api/health`, and the versioned Workspace script returned HTTP 200; API reports `ready`. Download manifest and 15 package parts are unchanged. No API, Nginx, database contents, or account records were changed.
- Headless Chromium executed the production Workspace scripts and confirmed the expected unauthenticated sign-in gate. The hidden page DOM contained 8 catalog categories and all 51 tool cards. No credentials were entered; a signed-in visual Arsenal check remains open.
- Read-only incident check on the VPS found 48 API heartbeat/timeout log matches and six API exits with status `6/ABRT` in the 2026-12-02 15:08–15:09 UTC window. Nginx recorded no 429/5xx responses in that hour. At 2026-12-03 00:34 UTC, all services were active, but the root disk was 99% full (123 MB free) and available memory was about 67 MB. The prior 24-hour kernel log had 12 OOM-kill matches, none in the API abort window. This supports constrained resources as a possible contributing factor, not a proven root cause. The API throttling candidate is not shown to have triggered the incident.

## 2026-12-03 — Arsenal renderer regression check

- Added `tests/Website/test-arsenal-renderer.cjs`, which executes the real Workspace catalog renderer in an isolated DOM shim. It verifies all 51 tools render, category and availability filters work, and an unmatched search clears old cards.
- All 11 Website checks pass. Fresh production probes returned HTTP 200 for `/`, `/workspace/`, `/control/`, `/api/health`, and all referenced Workspace/Control Center CSS and JavaScript files; API health is `ready`.
- The live Workspace still references `workspace.js?v=20261202-arsenal-catalog-r2`, so it has not received the newer cache-busted bundle. Screen automation could not initialize because the system drive is full. No production service or user data was changed.

## 2026-12-02 — Desktop layout visual checkpoint

- Visually checked the source-built Desktop Academy in guest mode at a 1424×914 window and a resized 1003×768 window. At the narrower size the context rail disappeared, course cards wrapped, and the page remained vertically scrollable without horizontal clipping; the primary navigation remained readable. No account or course progress was changed.
- The 960-DIP icon-navigation and 800-DIP compact-search thresholds, plus Windows scaling at multiple DPI settings, are still unverified. The CUA window resize did not reach those smaller widths reliably, so this is a partial visual check rather than sign-off for the responsive shell.

## 2026-12-02 — Локализация Академии Desktop и сайта

- Переведены все существующие заголовки курсов и CTF, уровни курсов и категории сложности в Desktop и веб-Академии. Ключи курсов и значения ответов остались неизменными.
- Проверка: 9 Website regression tests, синтаксис JavaScript, `git diff --check`, 34 Desktop Smoke checks; Desktop Release build с 0 предупреждений и ошибок; ручной экранный просмотр Академии в гостевом режиме.
- Перед веб-публикацией выполнен read-only health-check: главная, Академия, Workspace, Control Center, API release catalog и health отвечают HTTP 200; API сообщает `ready`. Диск VPS заполнен на 99%, свободно около 115 MiB; доступная память около 60 MiB. Это вероятное условие нестабильности, но подтверждённых ошибок Nginx за последние 30 минут нет.
- Перед публикацией создана root-only резервная копия `/srv/astatradon/backups/site-deploy-20261202-academy-l10n-r1`: active symlink, Nginx vhost, API systemd unit и custom-format dump рабочей базы `astatradon_accounts` (105,515 bytes); `pg_restore -l` и SHA-256 manifest прошли проверку.
- Опубликованы только `academy/index.html`, `academy/academy.js` и `localization/ru-RU.js` в `/srv/astatradon/releases/site-20261202-academy-l10n-r1/root`, затем активный symlink переключён атомарно. API, база, Nginx и desktop package не изменялись. После переключения главная, Академия, Workspace, Control Center, API releases/health и download manifest вернули HTTP 200; API `ready`. Production browser подтвердил переведённый каталог и открытие урока.
- Инфраструктурный риск остаётся открытым: раздел VPS заполнен на 99% (около 114 MiB свободно), доступная память при предыдущем замере — около 60 MiB. Журнал Nginx не показал ошибок; кратковременный прежний сбой сайта не удалось воспроизвести. Большой релиз следует отложить до увеличения свободного места.

## 2026-12-02 — Reproducible portable candidate from current sources

- Set the Desktop project's default `Version` to `0.5.0`; its normal Release build now reports assembly version `0.5.0.0` instead of SDK default `1.0.0.0`. The Release build completed with 0 warnings and 0 errors, and the complete Desktop Smoke suite passed.
- Updated `Build-PortableRelease.ps1` to build the Desktop, launcher, and diagnostic probe from current source under the selected artifact root instead of copying a potentially stale prebuilt launcher. Relative archive paths now resolve under that artifact root. Added smoke guards for both behaviors.
- Prepared `AstatRadon-0.5.0-win-x64-r20.zip` locally at `A:\AstatRadon-release-candidates\overhaul-0.5.0-20261202-r20` (185,832,995 bytes; SHA-256 `5AE5DD69F805A57B54497634BD451FDE2F48DBE88672E5873F59A64E8E118766`). The archive contains 965 entries and no PDB files; Desktop assembly version is `0.5.0.0`. After extraction into a clean directory, packaged `--inspect` exited 0. Visual check of the extracted package confirmed the Gateway-ready title and Russian sign-in UI.
- Production remains unchanged. Read-only public checks returned HTTP 200 for the homepage, Workspace, Control Center, health endpoint, release API, and download manifest. The live API release list still advertises Beta `0.4.83`, while the static download manifest names `0.5.0`; the new ZIP is not published and release acceptance remains open.

## 2026-12-02 — Release validation checkpoint

- Hardened `AstatRadon.ServerChecks` content-root discovery so the checks run from a separate `--artifacts-path` output. The isolated Release solution build completed with 0 warnings and 0 errors; all 25 Desktop Smoke checks, the ServerChecks suite, and all eight Website regression scripts passed.
- Built the self-contained Windows x64 candidate outside the nearly full source volume at `A:\AstatRadon-release-candidates\AstatRadon-0.5.0-win-x64.zip`: 185,811,796 bytes, SHA-256 `188B4EEE557F6A96D8FB2380086B0CD8845E7015AFB17B785DD2886977EE631C`. ZIP inspection found 965 entries, the launcher and file manifest, no PDB symbols, and no database or private-key files. Packaged Startup `--inspect` exited 0; its report found all bundled components and local tools available and the public API reachable over HTTPS.
- Visually checked the public homepage and its local Arsenal demonstration. The sample JSON operation rendered its result locally without a network action. Opened the packaged Gateway in `--gateway-only` mode and confirmed the Russian sign-in, registration, and recovery tabs with empty fields; no credentials were entered. Production homepage, Workspace, Control Center, and `/api/health` returned HTTP 200; API health was `ready`.
- The full Community API integration suite could not run because this checkout has no isolated `.tools/services` PostgreSQL service, `local-pg.xml`, or `pg_ctl.exe`. It was not redirected to production. The candidate ZIP is local preparation only; no release manifest or production server data was changed.

## 2026-12-02 — Arsenal category navigation at narrow widths

- Visual inspection found that the Arsenal category row clipped offscreen tabs without a visible cue. Added explicit previous/next buttons with Russian accessibility names and enabled horizontal scrolling; the controls scroll the existing category strip without changing category IDs or tool behavior.
- Checked the fresh Release build in guest mode at 1426 px and snapped 960 px. Both arrows remained visible, the right arrow moved the row, the full category set remained reachable, and the two-column cards stayed readable. The Desktop Release build completed with 0 warnings/errors, all 25 Desktop Smoke checks passed, and `git diff --check` passed.
- This change only affects Desktop source; no website asset changed. Production Desktop package publication remains pending the server's previously measured free-space constraint.

## 2026-12-02 — Desktop Arsenal visual cards

- Replaced visible category and tool dropdowns with a horizontally scrollable Russian category row and responsive tool cards. Each card includes availability, a localized description, favorite toggle, launch action, and a details dialog that explains local versus network processing, required API keys, and authorization prompts.
- The first visual review exposed a scrollbar that covered category tabs and a light-themed tool dialog. Both were corrected. The rebuilt application was checked in guest mode: category switching updated the cards, the dark details dialog was readable, and launching Case Manager opened the local Investigations page without a network request.
- Release solution build passed with zero warnings/errors; Desktop Smoke and isolated ServerChecks passed. No API binary, production environment, Nginx configuration, or PostgreSQL changes were made.

## 2026-12-02 — Desktop async error visibility

- Shared synchronous and asynchronous button handlers now place unexpected operation errors in the Russian status bar instead of swallowing exceptions. Desktop Smoke checks both paths.
- The isolated Desktop Release build completed with 0 warnings/errors and Desktop Smoke passed. Build output went to a separate directory because a Desktop process still held the earlier executable open.

## 2026-12-02 — Desktop Arsenal localization

- Translated all current Desktop Arsenal category and tool labels plus availability states to Russian. Internal catalog keys remain unchanged; search matches both translated display names and technical source names, preserving saved favorites and recent-tool lookup.
- Replaced the English API-required/coming-soon notice with an explicit Russian explanation of the URLhaus/ThreatFox key requirement. Removed the unused `BuildComingSoon` helper and added a smoke assertion for these UI contracts.

## 2026-12-02 — Responsive Desktop shell

- Added width-aware WinUI shell layout: the context rail hides below 1220 DIPs, navigation switches to an icon rail below 960 DIPs, and global search becomes a compact accessible control below 800 DIPs. Ctrl+K opens global search.
- Added a smoke assertion for all three breakpoints and the shortcut. The full Release solution builds with 0 warnings/errors; ServerChecks and Desktop Smoke pass. Visual validation at multiple window sizes and DPI scales is still required; an attempted native review did not complete.

## 2026-12-02 — Account security and trusted devices

- Added the account MFA API and shared Website controls for enrollment/status/disable. TOTP secrets use AES-GCM encryption with a server-only `Security__TotpEncryptionKey`; replayed time steps are rejected, recovery codes are stored hashed and consumed once, disable requires password plus a fresh factor, and disabling revokes all active sessions. Missing/invalid server key causes enrollment and MFA login to fail closed.
- Added complete server-side Device Trust routes and additive PostgreSQL schema. Enrollment requires an authenticated session, password re-check, and ECDSA P-256 proof against a short-lived single-use challenge. Login validates device key possession, token, installation and SID pseudonym, optionally strict IP, keeps TOTP as a second factor, rotates the trust token, and records the session/login event transactionally. Reuse of a rotated token revokes the device and its sessions.
- Added Windows `DeviceTrustVault`: TPM non-exportable signing keys where supported, otherwise private-key material protected with DPAPI CurrentUser; install ID and keyed SID pseudonym remain local. Gateway trust is opt-in. Retired legacy session files are removed; the startup pipe still passes a successful new session only to the current user.
- Added the `SupportAgent` role to role assignment and ticket visibility/reply/attachment access without granting moderation or admin rank. Updated the cross-account support test to distinguish a member's own ticket from another member's ticket.
- Verification on the current GitHub-based feature branch: full Release solution build succeeded with 0 warnings/errors; ServerChecks passed (including TOTP and fail-closed encryption tests); Desktop Smoke passed; the complete isolated `scripts/Test-CommunityApi.ps1` passed, including support ownership and attachment safety, MFA replay/recovery/disable, device proof/token rotation/replay revocation, session rotation/replay, and other community API checks. No production API, database, or site was changed in this phase.
- Production configuration still has no `Security__TotpEncryptionKey`; MFA remains unavailable there until a key is securely provisioned and backed up. Publish the Website controls only with the corresponding configured API release.

## 2026-12-02 — Server-verified achievements

- The server now publishes 67 stable achievement entries across Common, Uncommon, Rare, Epic, Legendary, Mythic, and Unique. Criteria read server-owned account tenure, XP events, Academy completions, CTF completions, helpful votes on active forum topics, and profile fields. Seven seasonal thresholds run from 2026-12-01 through 2027-02-01; owner/manual awards require an audit reason. Local-only tool and investigation actions are expressly excluded.
- Authenticated `GET /account/achievements/progress` returns earned dates and bounded progress; `POST /account/achievements/evaluate` awards qualifying non-manual entries idempotently. Hidden unearned entries expose only opaque codes and masked metadata. The Owner Control Center can assign all supported manual awards except system-managed Founder.
- The Website catalog displays seven localized rarity tiers, earned state, progress, and limited availability dates. The public profile displays up to 100 earned badges with rarity labels and award dates. Desktop renders server-verified progress and localizes rarity labels.
- Verification: `dotnet build AstatRadon.sln -c Release --no-restore -v:q` completed with 0 warnings/errors; Desktop Smoke and ServerChecks passed; all eight `tests/Website/test-*.cjs` checks and the achievement UI contract passed; Website achievement/profile JavaScript syntax checks passed. `scripts/Test-AchievementsApi.ps1` passed against loopback PostgreSQL, exercising the 67-entry catalog, hidden metadata masking, anonymous denial, verified criteria, 44 fixture awards, bounded progress, earned dates, and idempotency.
- `scripts/Test-CommunityApi.ps1` remains unable to pass against this branch: it currently stops at its pre-existing login-history ownership check because `/account/security/login-history` returns 404. The corresponding Device Trust endpoints are also absent from this branch even though prior security notes reference them. Do not treat the wider authentication/session integration gate as complete. No production API or database was changed for this achievement update.

## 2026-12-02 — Ready Workspace tool audit and production API incident

- Connected the `URL Encoder` action to bounded `encodeURIComponent` / `decodeURIComponent` processing (1 MiB input cap), and connected `IOC Lookup` to the local IOC normalizer with an explicit notice that no external reputation is queried. Updated the Workspace script cache-buster and synchronized the canonical assets into the API build copy. The ready-tool audit now covers all 33 enabled tools and flags intentional UI delegates separately from missing handlers.
- The Release solution build succeeded with 0 warnings and 0 errors. All seven Website regression scripts passed, including `test-ready-tool-actions.cjs`; JavaScript syntax and `git diff --check` passed. Website and API-packaged Workspace script SHA-256: `C4CE14D5ADF3348A05A8BBBB254B9CA9072C7119A3F7A090389A0243C798FEB3`; HTML SHA-256: `4C25ADFCC280EFCA2DAF4080EA1529B37DB53369917CAE57C937E2EBEB96E309`.
- Published the static update at `/srv/astatradon/releases/site-20261202-ready-tool-audit-r1/root`; previous active root `/srv/astatradon/releases/site-20261202-username-research-r1/root` remains the rollback target. Public homepage and `/workspace/` returned HTTP 200 after publication. No API binary, environment, Nginx configuration, database, or user data was changed.
- Follow-up production health checks found the API unresponsive: public `/api/health` timed out after 60 seconds and loopback requests to Kestrel on `127.0.0.1:7043` timed out after 10 seconds. The API and Nginx services reported running, PostgreSQL was listening, but the root filesystem was 100% full (about 56 MiB available), memory availability was about 29 MiB, and load average reached 9.66 on the one-vCPU VPS. Kestrel logged repeated heartbeat delays consistent with thread-pool starvation. This evidence indicates host resource exhaustion; it does not isolate a single triggering process. Seven old staging package directories (75 MiB each) were found, comprising two groups with matching release-manifest hashes; none is an active site/API symlink target. No staging files were deleted, and the API/database were not restarted or modified.

## 2026-12-02 — Username Research opt-in search links

- Replaced the Website Workspace `Username Research` placeholder with a bounded manual search-link builder for GitHub, GitLab, and Reddit. AstatRadon does not fetch profiles or report matches. The UI warns that a selected provider receives the query only after the user opens its link; links use a new tab with `noopener noreferrer`.
- Added a Website regression guard for input bounds, encoded query parameters, provider links, the disclosure, safe tab attributes, and the absence of automatic `fetch`. The Workspace JavaScript syntax check and all six Website regression scripts passed. Release solution build succeeded with 0 warnings/errors and synchronized the canonical script into the server build copy (both SHA-256 `EA121DC1DAC1555B20DC7210A4BC239E0F5B70C045AC2D12402EFB26EBC8F2DD`).
- Published the static change at `/srv/astatradon/releases/site-20261202-username-research-r1/root`; rollback root `/srv/astatradon/releases/site-20261202-desktop-codex8-r1/root` remains intact. Public Workspace JavaScript matched the expected hash; homepage, Workspace, download manifest, status health, and API health returned 200. API health remained `ready`; no API/database changes were made.

## 2026-12-02 — Desktop Beta package refresh

- Rebuilt the self-contained Windows x64 Desktop candidate at `artifacts/AstatRadon-0.5.0-win-x64.zip` (`185,782,926` bytes; SHA-256 `FF678BFB27E3BCCDBED9F2E51E7DE459AF2FDEE2751081DB6E9FF9E841908246`) after localizing the native sign-in email field. The Release solution build and Desktop Smoke suite passed; the packaged sign-in screen was visually checked without submitting credentials.
- Published the candidate as the public 0.5.0 Beta release in 15 parts. The reconstructed server-side archive matches the full local SHA-256. All parts returned HTTPS 200 with matching content lengths; core public pages, the manifest, API health, and status health also returned 200.
- Active immutable root: `/srv/astatradon/releases/site-20261202-desktop-codex8-r1/root`. The previous root `/srv/astatradon/releases/site-20261202-source-sync-r1/root` remains intact as rollback. Only the download manifest and 15 archive parts changed; 57 other files were hard-linked from the previous release.
- API health remains `ready`; the API binary, environment, Nginx configuration, PostgreSQL, and user data were not changed. The wider security, TPM, signed-in UI/DPI, and release acceptance gates remain open.

## 2026-12-02 — Public Desktop Beta download refresh

- Updated the public `0.5.0` Beta manifest to the self-contained Windows x64 Desktop candidate, 185,782,912 bytes with SHA-256 `07F4B1272A434AD0A07F659A5C225E5FD8CC8E282A5549A9F1D07ED8F9AE409C`, served in 15 parts. The ZIP contains no PDB symbols or key/database files; its chunks reconstruct to the exact archive hash.
- Published through a new immutable static root `/srv/astatradon/releases/site-20261202-desktop-r7/root`. The root was copied from the verified backup of `/srv/astatradon/releases/site-20261202-control-css-r1/root`; only the download manifest and parts changed, while all 57 other files remained byte-identical. Backup: `/srv/astatradon/backups/site-deploy-20261202-desktop-r7`.
- All 15 public parts returned HTTP 200 with matching sizes; downloaded first/last parts matched local SHA-256. Homepage, Workspace, Control Center, status, and `/api/health` returned HTTP 200; API health is `ready`. API binary, environment, Nginx configuration, PostgreSQL, and user data were not changed.
- This publishes a Beta candidate, not final release acceptance. Full route/security audit, broad signed-in and DPI visual QA, production MFA key provisioning, TPM-backed runtime validation, and release acceptance remain open.

Work branch: `codex/astatradon-0.5.0-overhaul`  
Baseline: parent repository `b84893e`; nested website repository preserved as found.

This is a tracked implementation checkpoint, not a release declaration. The supplied specification spans the native app, website, shared API/database, security, and packaging. Do not label a candidate 0.5.0 or publish it while required features or release gates remain open.

## 2026-12-02 — Desktop navigation and build coverage

- Reorganized the Desktop rail into Russian workspace, community, development, account, system, and administration groups. Added section filtering by Russian display name or stable route ID, a scrollable rail, accessible compact icon buttons, and locally persisted collapse state. Existing route IDs remain unchanged.
- Added Desktop and Startup to `AstatRadon.sln`; the Release solution build now covers all seven projects and succeeds with 0 warnings and 0 errors after nullable diagnostics were fixed.
- Desktop smoke suite passes, including regression guards for grouped/searchable navigation and cross-module common search. `git diff --check` passes.
- PR #37 merged this stage to `main` as `137a2d17c9932d84eebb5354591af5b1cf291d87`. Production was not changed; interactive sign-in, TPM hardware, and other release gates remain open.

## 2026-12-02 — Desktop common search

- Added a common Desktop search dialog for server-authorized Forum topics, Nexus messages in the user's permitted channels, Dispatch news, bundled Academy courses, and device-local investigation notes. Each result names its source and opens the corresponding section; Forum/Nexus searches are restored on arrival, including the selected Nexus channel.
- Search results are partial when a source is unavailable. Queries are bounded to 120 characters and require two characters. Guest mode searches only bundled courses and local notes; note contents are not sent to the server.
- The common-search implementation and Startup nullability fixes are merged in PR #37. Full Release solution build succeeds with 0 warnings and 0 errors; Desktop smoke checks pass, including source coverage and channel/section routing. Interactive search-source integration remains to be visually exercised.

## 2026-12-02 — Production site availability check

- Verified production HTTPS responses for the homepage, every local route linked from the homepage, Workspace, Control Center, confirmation/reset pages, and System Status; all returned HTTP 200. Homepage data endpoints `/dispatch/public`, `/roadmap/items`, `/intel/providers`, and `/status/health` returned HTTP 200.
- The live health endpoint reported Website, API, Authentication, Community, Database, Email Service, and Downloads as Operational. Checked production responses for CSP, HSTS, and `X-Content-Type-Options: nosniff` headers.
- `node --check` passed for all seven tracked website/API-served JavaScript files. The browser visual check could not be completed because the Windows browser helper could not confidently identify the current Chrome URL; no sign-in or production mutation was attempted.

## 2026-12-02 — Portable Desktop packaging and startup health

- Corrected the portable builder to publish the Desktop, launcher, and diagnostic probe self-contained for Windows x64, and to exclude the Linux server/PostgreSQL payload from the client archive. Startup accepts a Desktop-only manifest while retaining local-backend checks for development distributions.
- Portable Startup now performs a bounded HTTPS GET to the public `/api/health` endpoint and displays its availability. An offline API is reported as unavailable without preventing local integrity checks or local tools from remaining usable.
- Full Release solution build succeeded with 0 warnings and 0 errors; the Desktop smoke suite passed. Candidate archive `artifacts/AstatRadon-0.5.0-win-x64-candidate-codex5.zip`: 185,782,911 bytes, SHA-256 `A7B265DDFE56699579345664805A2F179FCA66665C6FF9FAF36F6EFA97F50FF4`. Its packaged Startup `--inspect` exited 0 and reported the public API available; ZIP inspection found 965 entries, no server files, and no PDB symbols.
- Production website and release manifest were not changed: the package remains a candidate pending the broader 0.5.0 release gates. Public site and health checks still return HTTP 200; current public component status is Operational.

## 2026-12-02 — Desktop Gateway Russian labels

- Runtime review of the separate Startup Gateway at 1920×1080 found the email labels untranslated; those three labels were localized and covered by the Gateway smoke check. A later review of the native WinUI form found its shared email placeholder still said `Email`; it is now `Электронная почта`, with a separate native-form smoke guard.
- All three Startup Gateway tabs were visually checked with empty fields; no credentials or account actions were submitted. The current native-form fix passes the Release solution build with 0 warnings/errors and the full Desktop smoke suite. Signed-in pages and DPI/resizable-window behavior remain unverified.

## 2026-12-02 — Native Desktop email-field localization

- Runtime visual review of the packaged native app exposed the missed English placeholder. Corrected the WinUI sign-in/registration/recovery field and added a smoke regression test.
- The updated candidate archive has 965 ZIP entries, no PDB symbols, SHA-256 `FF678BFB27E3BCCDBED9F2E51E7DE459AF2FDEE2751081DB6E9FF9E841908246`, and size 185,782,926 bytes. Website publication remains pending.
- Candidate `artifacts/AstatRadon-0.5.0-win-x64-candidate-codex6.zip`: 185,782,901 bytes, SHA-256 `4E1BD63F758FC05ED39465AB55C7899FB8B5C2658B7EE95140404E1F09932A05`. Packaged Startup `--inspect` exited 0 and reported the live public API available.
- No website files changed in this localization fix; the production site is being checked separately and remains on its current accepted download manifest.

## 2026-12-02 — Desktop brand tagline localization

- Replaced the remaining English `YOUR SECURITY. YOUR CONTROL.` tagline in the Startup Gateway and Desktop navigation rail with `ВАША БЕЗОПАСНОСТЬ. ВАШ КОНТРОЛЬ.`. The Gateway appearance was visually confirmed at 1920×1080; smoke checks guard both source locations.
- Release solution build succeeded with 0 warnings and 0 errors; Desktop smoke passed. Packaged Startup `--inspect` exited 0 and reported the public API available.
- Candidate `artifacts/AstatRadon-0.5.0-win-x64-candidate-codex7.zip`: 185,782,912 bytes, SHA-256 `07F4B1272A434AD0A07F659A5C225E5FD8CC8E282A5549A9F1D07ED8F9AE409C`. Production website source and active download manifest remain unchanged; the site and API were checked separately and are operational.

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

- [x] Reconciled the root repository website source with the current production website snapshot and restored the live Workspace modules/localization into version control. The website builder emitted a 73-file candidate with 15 archive parts that exactly reconstruct the published Desktop Beta archive (185,782,912 bytes; SHA-256 `07F4B1272A434AD0A07F659A5C225E5FD8CC8E282A5549A9F1D07ED8F9AE409C`). Candidate ZIP SHA-256: `96E291EC39BB1B0FDB93FD068CF5DE2B98251766F9E02480146E7EEECC424A4E`.
- [x] Added an API build-time asset sync from canonical `website/workspace`, `website/localization/ru-RU.js`, and `website/confirm.js` to the Desktop-served `wwwroot` copy. Release solution build: 0 warnings/errors; Desktop Smoke, ServerChecks, and all five Website regression scripts pass. Remaining full platform acceptance gates stay open.
- [x] Published the reconciled Website candidate atomically at `/srv/astatradon/releases/site-20261202-source-sync-r1/root`. A root-only backup is retained at `/srv/astatradon/backups/site-deploy-20261202-source-sync-r1`; all 15 Desktop archive parts and the manifest were preserved. Seven updated static paths and the main health routes returned HTTPS 200. The production API binary and database were not changed.

- [x] Created a dedicated Git work branch without staging or resetting the pre-existing nested website work.
- [x] Disabled automatic Desktop session restoration from legacy saved sessions. Each launch requires fresh email/password unless the user separately opted into cryptographic Device Trust.
- [x] Changed Desktop and Application auth defaults to avoid persisting a session unless an explicit future trust flow enables it.
- [x] Removed the Windows launcher Gateway's unconditional DPAPI session save and startup refresh; it now deletes its legacy session file and always presents sign-in. Added a launcher regression guard to the smoke suite.
- [x] Added a one-use Launcher-to-Desktop auth handoff over a random Windows named pipe restricted to the current user. Desktop validates the session expiry and keeps it in memory only; the handoff is never written to the persistent session vault, and legacy `session.dat` is cleared at launcher start.
- [x] Added a shared WinUI palette token set and upgraded the common card component with consistent surface, border, spacing, and rounded corners; Gateway explains the current sign-in and Device Trust policy.
- [x] Grouped the Desktop sidebar into the requested workspace, community, development, account, system, and admin sections, with Russian display labels while preserving internal route IDs. The rail scrolls, can collapse to accessible icon buttons, remembers that choice locally, and filters sections by Russian or route name.
- [x] Made the Desktop navigation rail scroll for long menus and added a saved compact mode. Compact buttons retain Russian accessible names and tooltips; moderation permission visibility remains applied to the same rail.
- [x] Implement a Desktop common search dialog across authorized Forum topics, Nexus messages, Dispatch posts, Academy courses, and local investigation notes. Results identify their source and open the relevant section; Nexus navigation retains the selected server-authorized channel. Interactive UI/source integration remains open under the runtime QA gate.
- [x] Added Desktop Gateway password visibility and a registration-time local complexity indicator; the UI explains that the heuristic is advisory only.
- [x] Implemented shared API session listing, single-session revocation, and all-session revocation. Existing sessions receive additive family/device metadata; the install ID is stored as a hash, and IP is visible only through the authenticated account session list.
- [x] Extended isolated API integration coverage for cross-account denial, session metadata, single/all revocation, refresh rotation, and replay rejection.
- [x] Implemented account TOTP enrollment and sign-in with server-side AES-GCM secret protection, one-time recovery codes, TOTP/recovery replay prevention, password re-authentication to disable MFA, session revocation, Gateway code entry, and a Community security settings screen. The deployment key requirement is documented.
- [x] Added additive hashed refresh-token history and family revocation when a rotated refresh token is reused; old token hashes are pruned after 90 days. Existing sessions can rotate once after upgrade and are tracked from their next rotation.
- [x] Repaired a pre-existing malformed API error string in the Community workspace JavaScript that prevented the browser from parsing the entire script; `node --check` now passes.
- [x] Expanded the server-backed achievement catalog to 62 unique definitions with condition, category, rarity, icon key, eligibility progress, hidden-condition privacy, and seasonal/limited availability metadata. Progression grants eligible badges idempotently from account, course, CTF, forum-helpfulness, XP, and profile evidence; Desktop renders grouped progress by category.
- [x] Added additive PostgreSQL tables and endpoints for short-lived P-256 enrollment/login challenges, password re-authentication, server-hashed rotating trust tokens, refresh-token session issuance, token replay-triggered device/session revocation, ordinary and strict-IP modes, installation-ID hash and pseudonymized SID checks, MFA TOTP/recovery proof, device inventory, and password-confirmed individual/all-device revocation. DPAPI CurrentUser protects the private key/token on Windows; raw SID and private key never reach the server.
- [x] Added the Desktop Device Trust controls, explicit enrollment and opt-in startup, device inventory/revocation, and an ordinary/strict-IP choice. Legacy stored sessions remain ignored and the general session vault is not used for trust credentials.
- [x] Added Windows Platform Crypto Provider P-256 keys with `CngExportPolicies.None`, DPAPI-protected token metadata, DPAPI software-key fallback, cleanup of failed-enrollment and revoked TPM keys, and an accurate local key-mode indicator.
- [x] Isolated Windows smoke coverage now round-trips the Device Trust vault, reopens the key, signs and verifies a proof, and deletes the temporary credential without touching the user's real vault. The current host exercised the DPAPI fallback; no usable TPM provider was available to exercise the hardware-key branch.
- [x] If an enrolled TPM/software key becomes inaccessible, startup clears the local credential, disables automatic trust, and returns to password sign-in instead of retrying a broken device credential indefinitely.
- [x] Added a signed-in account menu with self-profile, account security settings, login history, and backend-backed sign-out; the menu is disabled in guest mode and has an accessible name.
- [x] Reconciled the earlier compiler-warning claim against current source. The full Release solution now builds with 0 warnings and 0 errors. Desktop nullable handling, archive path checks, async event work, and two Startup nullability diagnostics were corrected; both application projects are included in the solution build.
- [x] Run the existing Desktop smoke suite and isolated PostgreSQL/API integration suite after warning cleanup; both pass on current source.
- [x] Replaced the Desktop Arsenal category/tool dropdowns with selectable category and tool cards while retaining search, favorites, recent tools, source status, and explicit network-permission confirmation.
- [x] Added local copy and `.txt` export actions for Arsenal results; empty results are handled without creating blank files.
- [x] Expanded Arsenal to all 15 requested domains and gave each tool card direct launch, favorite, and Russian-language help actions. Help identifies input examples, operation mode, data transmission, limits, API needs, and permission requirements; available results can be added as local investigation notes. Academy cards route to Academy.
- [x] Removed the unused `BuildComingSoon` placeholder helper and the unused bottom-of-page “Coming Soon” card. API-key-gated URLhaus/ThreatFox entries continue to state the real key requirement.
- [x] Added local investigation record kind, case status, priority, and searchable tags. SQLite schema v1 upgrades additively to v2, and version-1 backups remain importable; new metadata is retained through backup and non-destructive merge import.
- [x] Added per-record local `.txt` report export with case metadata and explicit local-only provenance. New Evidence Vault copies are chunked and protected with Windows DPAPI for the current profile; hash verification is streaming and preserves support for existing plaintext paths without rewriting them. UI discloses that DPAPI files are separate from SQLite backups.
- [x] Runtime-verified the Investigations evidence picker with a temporary local file: the created note reported the same SHA-256 as the source, the `.arve` copy used the expected container marker and did not contain the plaintext sentinel, and the temporary note/copy were removed after verification. Deleting an Evidence note now explicitly says that only its metadata is removed and the encrypted vault copy is retained to prevent accidental data loss.
- [x] Replaced the text-only relationship list with a local bipartite graph linking investigation records to explicitly recorded URL/CVE indicators. Added scroll and zoom controls and a clear cap of 30 records plus 30 indicators; no inferred causality is asserted.
- [x] Updated the shared Desktop card and action-button helpers with rounded corners, bordered card surfaces, a 36-pixel minimum button height, keyboard-focus-preserving defaults, and pointer hover feedback wherever those helpers are used.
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

- The earlier warning-count note was corrected after bringing Desktop and Startup into the standard solution build; the current full Release build is clean.

- [ ] Audit the full Desktop, website, API, PostgreSQL migration, session, permission, update, and tool flows against the attached sections. Recent focused additions/tests cover Arsenal privacy preference and Academy/CTF display localization; full end-to-end coverage remains open.
- [x] Add role catalog management to the website Control Center source: capability-gated create, edit, delete, and history actions use the server catalog API. Custom role actions remain backend-authorized; generated `dist/` was left untouched to preserve pre-existing release files.
- [x] Add Desktop and website UI for assigning professional statuses and reviewing status history. Both use a least-privilege status-specific account search, server-provided catalog, mandatory reason, and audited history API; status does not alter the administrative role.
- [x] Update Desktop Plans to show the current backend-provided account plan and an explicit list of server-computed administrative capabilities, while stating that no payment catalog or payment processing is connected. No prices or subscription entitlements are invented.
- [x] Audit user-facing source and repository release notes for prohibited developer-tool, authorship, and client-reconstruction disclosures. Removed historical decompilation/reconstruction wording from public-facing `CHANGELOG.md`; verification search returned no matches in `CHANGELOG.md`, `README.md`, or website source. Internal operational notes are excluded from product copy.
- [x] Add global `nosniff`, frame denial, no-referrer, restrictive permissions, and Content Security Policy headers to API/static responses, plus production HTTPS HSTS for non-local hosts. The policy permits same-origin scripts/connections, the local profile image data format, inline styles used by dynamic UI, and blob-backed educational workers; integration checks served HTML. Production Nginx now supplies these headers to static pages and all 28 proxy locations because the active API binary did not emit the expected middleware headers; TLS virtual host inspection, `nginx -t`, reload, and representative HTTPS checks passed.
- [x] Add the missing Alpha release channel to the PostgreSQL constraint, owner publishing API, and website Control Center while retaining Experimental for existing catalog entries. Desktop update availability remains Stable-only.
- [x] Introduce the centralized Russian website resource at `sites/astatradon/src/localization/ru-RU.js`, load it from all 14 website entry pages, and use it for static labels, page titles, attributes, and selected dynamic Control Center roles/channels/notices/breadcrumbs. The resource now observes later DOM changes and translates mapped backend-rendered labels as they appear. Technical keys and role/channel payload values remain unchanged. Tests cover late-rendered labels, stable option values, and an inventory of static HTML labels; unmapped remaining terms are limited to the explicit brand/technical allowlist. Academy course titles and CTF title/difficulty rendering now use explicit Russian labels with regression coverage. Full dynamic feature copy, Desktop resources, and visual/DPI QA remain open. Source review confirms confirmation/reset email copy and subjects are Russian; live SMTP delivery has not been exercised.
- [x] Localize live System Status component/state names and descriptions, Roadmap workflow headings/priorities, and release channel/size/date display. API status keys and Roadmap filter values remain unchanged. The API now returns Russian health descriptions; isolated integration verifies every component description is Russian while the machine status values remain intact. Other dynamic free-text content, Desktop resources, and full-page visual QA remain open.
- [x] Centralize Russian display labels for Arsenal availability (`API Required`, `api_required`, `ready`, and `Coming Soon`) while leaving source/API state keys untouched; unknown future states pass through visibly. The selected-tool label, catalog cards, help, blocked-launch message, and local API-key status use the shared mapping.
- [ ] Runtime-test the full trusted-startup UI and TPM-backed signing on a TPM-equipped device. The client now uses a non-exportable Windows Platform Crypto Provider key when available, falls back to a DPAPI-protected software P-256 key, and prompts for fresh TOTP/recovery proof without persisting it. This host reports no TPM; Desktop Smoke now verifies P-256 signing, CurrentUser DPAPI save/load, restored signature validation, and cleanup in an isolated temporary directory. Hardware execution and trusted-startup interaction remain open.
- [x] Record successful password/TOTP and trusted-device sign-ins transactionally with session creation; expose account-scoped history/read endpoints; show unread login notifications in Desktop and allow review/acknowledgement from the header an…3188 tokens truncated…passed 255 checks against the loopback-only PostgreSQL test service on port 55432: all 16 administrative GET and 26 administrative write routes returned 401 without a session and 403 for the Member role; all 20 non-admin `/account/*` routes returned 401 without a session. Source-count guards require the matrices to cover all declared routes. It uses temporary fixture accounts/sessions and an ephemeral MFA key; production was not used.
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

## 2026-12-02 — Public release catalog consistency

- The homepage, Workspace, Control Center, and health API returned HTTP 200, but browser inspection found the Releases page advertised only the API's 0.4.83 entry while the download manifest advertised 0.5.0. No JavaScript console errors were present on the main page.
- Updated the release UI to merge the current download manifest with the API catalog, use the manifest's exact size/hash, retain older API entries, and gracefully show the current package when the API fails. Added script cache busting and regression coverage for stale, mismatched, and unavailable API cases.
- Kept the source download manifest aligned with the published Desktop archive (185,782,926 bytes; SHA-256 `FF678BFB27E3BCCDBED9F2E51E7DE459AF2FDEE2751081DB6E9FF9E841908246`); r20 remains a separate unpublished Desktop candidate. The website candidate's 15 parts reconstruct that published archive exactly. Website ZIP hash: `62FFD92226BAF69D3E273B18CEDC0399A1D0DC63F814634C5ED1A095FF2BE695`.
- All 9 Website regression tests pass. Local visual review confirms the 0.5.0 card renders once with the correct SHA-256. Static-only production deployment is being prepared; the API database still needs a matching owner-published release entry, which is not part of this website change.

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


- Externalized the email confirmation JavaScript as same-origin `confirm.js`, included it in the API publish output and the static website, and added isolated API integration assertions. The Release solution build succeeded with 0 warnings/errors. The suite passed these assertions and all earlier checks before a public RIPEstat ASN request returned HTTP 504, so this run is incomplete. Website candidate SHA-256 `ACBC24CB50D8D1E251A59FDAB91552404F416E0E1695F2F7ED25BE3FE69A70FF` (70 files) is active at `/srv/astatradon/releases/site-20261201-confirm-r1/root`; the recovery snapshot with verified checksums is `/srv/astatradon/backups/site-deploy-20261201-confirm-r1`. Public `/confirm.js`, release manifest and API health were verified. API binary, production environment and database were not changed.

- Hardened `scripts/Test-CommunityApi.ps1` against transient public-provider failures: successful 200 responses are contract-checked; upstream 429/502/503/504 responses are explicitly reported as degraded without fabricated payloads. The full isolated Community API/PostgreSQL run passed (exit 0), including confirmation page, 42 admin routes, 20 account routes, ownership, MFA, Device Trust and live RIPE IP/ASN/RDAP checks. Post-run SQL confirmed zero `nexustest_`/`nexusother_` accounts and zero fixture Dispatch announcements. The wider UI/security/TPM/release acceptance gates remain open.

- Runtime visual review of packaged Desktop Gateway r13 at 1920×1080 confirmed Russian sign-in, registration and recovery screens render within the viewport with password visibility controls and navigation. No credentials were entered and no account action was submitted. This targeted Gateway check does not cover signed-in pages or multi-DPI/window-resize behavior.
## 2026-12-02 · Desktop shell localization follow-up

- Localized the main page heading, context rail label, and account/owner labels in the Desktop shell. Route keys remain unchanged; a smoke guard covers the rendered label mappings.
- Desktop Release build succeeded with 0 warnings/errors, and the complete Desktop Smoke suite passed including the new heading-label guard. Build output was written to a separate directory; no running Desktop executable or production deployment was changed.

## 2026-12-02 — Account security documentation reconciliation

- Updated `docs/ACCOUNT_API.md` against the current server route handlers and Desktop client. It now documents Device Trust enrollment/login/revocation, lifetimes and protections, context checks, TOTP behavior, and the required production TOTP encryption key; removed stale statements claiming these features are unimplemented.
- Documentation-only change; no API, database, or production state was modified.
## 2026-12-02 — Authentication source comment correction

- Updated Gateway comments to match current behavior: ordinary sessions remain process-memory-only, while separately enrolled Device Trust credentials use the dedicated protected vault.
- Comment-only clarification; no runtime behavior changed.
## 2026-12-02 — MFA API reference completion

- Documented the actual account MFA routes and TOTP setup/confirmation lifecycle, one-time recovery codes, replay rejection, and password-protected disable/session revocation in `docs/ACCOUNT_API.md`.
- Source-checked against the current ASP.NET route handlers; documentation only.
## 2026-12-02 — Device Trust MFA integration guard

- Extended `scripts/Test-CommunityApi.ps1` so the same isolated account first enrolls Device Trust, then enables MFA. The test verifies a trusted proof without TOTP returns `401 totp_required`, then a fresh code permits sign-in and rotates the trust token.
- The API Release build completed with 0 warnings/errors and the full isolated Community API/PostgreSQL suite passed. A post-run SQL cleanup check found zero test accounts, forum topics, and support tickets.
- Added optional `ServerDllPath` to the integration script so builds can be tested from a separate output directory without overwriting a running local Desktop/API binary.
## 2026-12-02 · Static site release and validated profile uploads

- Published the verified 73-file Website candidate at `/srv/astatradon/releases/site-20261202-overhaul-achievements-r1/root`. Every staged file matched the local candidate by SHA-256 before the atomic symlink switch. The root-only backup is `/srv/astatradon/backups/site-deploy-20261202-overhaul-achievements-r1`, with the previous active root recorded as `/srv/astatradon/releases/site-20261202-ready-tool-audit-r1/root`.
- The published manifest still points to the exact existing 185,782,926-byte Desktop ZIP (`ff678bfb27e3bccdbed9f2e51e7de459af2fdee2751081db6e9ff9e841908246`). Homepage, Workspace, Control Center, Academy, Forum, Achievements, Profile, Status, localization, manifest, and all 15 public download chunks returned HTTP 200; API health remained `ready`. Production API, PostgreSQL, environment, and Nginx configuration were not changed.
- Added SkiaSharp-backed image decoding to the profile API, including PNG/JPEG/WebP validation, dimension and pixel limits, and malformed-image rejection. The complete isolated API/PostgreSQL suite passed the upload persistence/visibility and invalid-signature cases after preserving the test user's achievements privacy value. Release solution build (0 warnings/errors), Desktop Smoke, ServerChecks, and all 8 Website regression scripts passed.
- The image decoder/server package remains prepared locally; production API release is still gated on the missing production MFA encryption key and separate release acceptance. Full route/security audit, broad signed-in/DPI review, and TPM hardware validation remain open.

## 2026-12-02 · Linux image-validation package integrity

- Reopened `AstatRadon-Server-Release-0.5.0-imgdecode5-preparation.zip` (194,828,128 bytes; SHA-256 `0A7FB111FED4CB1FB512FE06642CB2DEAE497A9501D423BF9E6FAC6B2BDE9B4B`) and rehashed its 137 API/Website manifest entries. All sizes and hashes matched; SkiaSharp Linux runtime assets are present; no PDB or secret-like files were found.
- This verifies the local preparation artifact only. The production API, environment, and database remain unchanged; full API release gates remain open.


## 2026-12-02 — Web Workspace Arsenal boot and discovery

- Fixed duplicate renderer/runner declarations and removed an Arsenal render call that ran before the catalog const initialization. The error aborted the remainder of workspace.js.
- Added category and availability filters, a visible result count, safe parsing for locally stored favorites/recents, and contextual help dialogs that describe each tool purpose, readiness, and data flow.
- Synchronized Website and API-served Workspace assets. Added regression guards for initialization order, wrapper collisions, filters/help, and byte-for-byte asset parity.
- node --check website/workspace/workspace.js and all 8 Website regression scripts pass. Published the three Workspace assets as /srv/astatradon/releases/site-20261202-arsenal-catalog-r1/root using a hard-link clone; previous active root /srv/astatradon/releases/site-20261202-arsenal-cards-bridge-r1/root remains intact for rollback. The current symlink was switched atomically. Homepage, Workspace, JS/CSS, download manifest, and API health returned HTTP 200; API health remained ready. Production browser smoke loaded 8 categories and 12 filter buttons with no console errors. API, PostgreSQL, environment, and Nginx configuration were not changed. Signed-in interactions were not exercised.

## 2026-12-02 — Complete API regression pass and build-space constraint

- The full isolated Community API/PostgreSQL suite passed (exit 0) using the current API Release DLL built under `A:\AstatRadon-artifacts`. Coverage included refresh/device-token replay and revocation, Device Trust and MFA, account ownership boundaries, Nexus, Forum, Support attachment validation and IDOR, Academy/CTF, 67 achievements, profile privacy and image decoding, DNS, RIPEstat, and RDAP. The runner used only loopback PostgreSQL and cleaned its generated fixtures.
- All 8 Website regression scripts passed. Existing Release binaries passed Desktop Smoke and ServerChecks.
- A clean full solution build remains unverified: F: had 1,208,320 bytes free, so its default output copy failed for lack of disk space. Building tests into an alternate artifacts directory compiled them, but the ServerChecks web host expects solution-relative output discovery. No files were removed to recover space. Production and the published site were not modified during this test pass.

## 2026-12-02 — Full Release solution build and integration verification

- `dotnet build AstatRadon.sln --configuration Release --artifacts-path A:\AstatRadon-overhaul-fullbuild --verbosity quiet` completed with 0 warnings and 0 errors. Output was directed off F:, whose default build output could not fit; no existing build or user files were deleted.
- Against the API DLL from that full Release build, the complete isolated Community API/PostgreSQL suite exited 0. It covered auth/session and device-token replay, MFA/TOTP/recovery, access-control and account-isolation checks, Nexus/Forum/Support, safe attachments, Academy/CTF, the 67-item achievement catalog, profile privacy and image decoding, and public intelligence endpoints. The suite used loopback services and cleaned its generated fixtures.
- All 8 Website regression scripts passed; Desktop Smoke and ServerChecks passed. This closes the code-build and currently available automated test gates. It does not close visual signed-in/DPI testing, TPM hardware validation, or final release acceptance. No production service was changed; the public site remains on the previously verified release.

## 2026-12-02 — Desktop global-search contrast correction

- Visual QA of the freshly built guest application found that the native global-search dialog inherited a light system theme, clashing with the dark AstatRadon shell. Set its requested theme to dark and added a smoke assertion.
- The Desktop Release build completed with 0 warnings/errors. Desktop Smoke passed, and the rebuilt dialog was visually rechecked in guest mode with a dark surface and readable text. No account data or network mutation was involved.
- The public site and Desktop archive were not republished in this step. Production storage remains insufficient for atomic replacement of the full Desktop archive; the existing public release was not modified.

## 2026-12-02 — Public site availability recheck

- A read-only probe confirmed the public homepage, Workspace, Control Center, stylesheet, demo script, and main site script return HTTP 200; `/api/health` reports `ready`. The browser rendered the homepage and its local-only demo. The report that the site was not loading was not reproducible from this connection.
- The production API still returns 404 for account sessions, MFA status, Device Trust, and login-history routes that exist in the current source. See `docs/PRODUCTION_RELEASE_0.5.0.md`; the static website is reachable, but these account-security features cannot work against the deployed API until its separately gated release.
- A local portable Desktop window was also visually checked: Arsenal rendered in guest mode. Three PuTTYgen command-line error dialogs (`unrecognised option '-L'`/`'-l'`) had obscured it and were dismissed; no Desktop account was signed in or changed.

## 2026-12-02 — Admin API route authorization coverage

- Expanded `scripts/Test-CommunityApi.ps1` to exercise Member denial for every current admin route method: 33 method/path shapes across `Program.cs` and `CommunityEndpoints.cs`. Added a source-derived guard that fails if a future admin route lacks exactly one matching case.
- The PowerShell parser reported zero syntax errors; runtime execution against the isolated loopback PostgreSQL service passed all 33 Member-denial cases. The matrix reads the existing platform settings and submits those same values so the authorization check cannot unintentionally change settings if a guard regresses. The complete Community API/PostgreSQL suite exited 0, including session/token replay, account-ownership, Nexus, Forum, Support attachment, Academy/CTF, profile/image, public-intelligence and MFA/Device Trust checks. No production API or database was contacted.
- A fresh read-only production check returned HTTP 200 for `/`, `/workspace/`, `/control/`, and `/api/health`; the main site rendered in a browser with no JavaScript console errors. The reported loading failure was not reproducible during this check. Runtime Desktop inspection then confirmed the portable launcher had reached Gateway and the separate guest Desktop window rendered Arsenal and Academy; only the launcher's title still said `Загрузка`. Updated the title on Gateway display and added a smoke guard. Startup Release build completed with 0 warnings/errors and Desktop Smoke passed. No account data was entered or changed.

## 2026-12-02 — Production release catalog bridge

- Deployed only `/releases/index.html` and `/releases/releases.js` to immutable site root `/srv/astatradon/releases/site-20261202-release-catalog-r1/root`, then switched `/srv/astatradon/current` atomically. Live browser now shows Beta 0.5.0 with SHA-256 `ff678bfb27e3bccdbed9f2e51e7de459af2fdee2751081db6e9ff9e841908246`, plus historical 0.4.83.
- Before deployment, created and verified root-only backup `/srv/astatradon/backups/site-deploy-20261202-release-catalog-r1` including current symlink target, Nginx vhost, API systemd unit, and PostgreSQL custom-format dump. `pg_restore -l` succeeded. Production download manifest remained byte-identical to source; package parts, API, database contents, environment, and Nginx were not changed.
- After activation, `/`, `/workspace/`, `/control/`, `/api/health`, `/api/releases`, `/download/release.json`, and `/releases/` returned HTTP 200. Health remains `ready`; browser showed no console warnings/errors. The API catalog itself still returns 0.4.83, and the website now bridges that stale catalog to the current download manifest.

## 2026-12-02 — r21 portable and Website candidate

- Built a fresh self-contained Windows x64 portable archive from the current source as `A:\AstatRadon-release-candidates\AstatRadon-0.5.0-win-x64-r21.zip` (185,833,614 bytes; SHA-256 `3368819CCC391374B31FCEFDD5A0BBD5E91B45BD6BC97B091C22FA6523E69CD0`). ZIP inspection found 965 entries and no PDBs; all 543 Desktop manifest file hashes match. Packaged Startup `--inspect` exited 0, validated local dependencies and tools, and reported `/api/health` available.
- Built the corresponding 73-file Website candidate at `A:\AstatRadon-release-candidates\site-candidate-r21-final\AstatRadon-Website-0.5.0-candidate.zip` (185,164,172 bytes; SHA-256 `C71B4DA92DF2A9189EE487A2CAFDE8DA598C81090A678B264E8B8C8E5744F91F`). Its 15 download parts reconstruct the portable ZIP exactly; its manifest uses the canonical download filename, matching size and SHA-256.
- A fresh read-only production check still returns API health `ready`, while `/download/release.json` advertises the previous package (185,782,926 bytes; SHA-256 `ff678bfb27e3bccdbed9f2e51e7de459af2fdee2751081db6e9ff9e841908246`). Neither candidate was deployed. Production release acceptance and all deployed API/security gates remain open.

## 2026-12-02 — Desktop Russian UI and regression checkpoint

- Replaced the remaining English Desktop shell tagline, pinned-message/Dispatch labels, and Academy course breadcrumb with Russian UI text. Added a Desktop Smoke regression guard for these labels.
- Release solution build succeeded with 0 warnings and 0 errors. All 9 Website regression scripts, Desktop Smoke, and ServerChecks passed. The full isolated Community API/PostgreSQL suite also passed against loopback services, covering authentication/session replay, account ownership, all 33 admin-route denial shapes, MFA/Device Trust, Community, Academy/CTF, profile privacy, and 67 achievements.
- Build-time asset synchronization brought the API-served Workspace locale into byte-for-byte parity with canonical website localization. The source, API-served asset, and live production locale all have SHA-256 `37EE9515FDC9109697D81ACD51977888D4B9EAC6D1251815AFDCF3963FB45C2E`; no static-site deployment was necessary.
- Opened the freshly built native Desktop app at the current 1425×914 window size in guest mode. Visually confirmed the Russian platform tagline/navigation and readable, unclipped dark Arsenal cards. No account was signed in and no user data was changed.
- This is a focused localization and test checkpoint, not 0.5.0 release acceptance. Signed-in multi-DPI visual coverage, TPM-backed runtime validation, production MFA-key provisioning, and the remaining full-platform audit remain open. No production service or database was changed.

## 2026-12-02 — Desktop responsive visual check

- Reviewed the native guest app at its normal 1425×914 window and Windows snapped width of about 960 px. Arsenal remains in two columns at the tested widths; at about 960 px the navigation becomes an icon rail, and card text/actions remain visible without clipping. Category tabs remain horizontally navigable.
- The 960 px check was visual only; narrower breakpoints and signed-in UI/DPI behavior remain open. No account data was entered or changed. The live public website remained reachable during the separate availability check; no website source change was indicated by this finding.

## 2026-12-02 — Desktop Support localization and site availability

- Localized Support ticket status, priority, and category labels in the Desktop UI while retaining the canonical backend values when saving changes. Added a Desktop Smoke regression check for Russian labels and backend value preservation.
- Release build and Desktop Smoke completed successfully with 0 warnings and 0 errors. All 9 Website regression scripts passed.
- Built a fresh portable Desktop archive (185,834,042 bytes; SHA-256 `215022D0D24585E1B5AA6BBCDE53DD55F818AE00E60DA766F1A40AAEAD097686`) and Website release candidate (185,164,099 bytes; SHA-256 `7D93E3D8FDBDF27A13CB6503C9DDC88FCDAF5AAF1FC0B2111E3EFAE9203FA06F`). The candidate manifest matches the archive name, size, and hash and contains 15 package parts. Candidate is not deployed.
- A fresh availability probe returned HTTP 200 for `/`, `/workspace/`, `/control/`, and `/api/health`; the API health response is `ready`. The reported site loading problem was not reproducible from this connection, so its earlier cause remains undetermined.
- No website source changed in this focused Desktop localization update. Production static assets, API, and database were not changed. Broader release acceptance and security/visual audit gates remain open.

## 2026-12-02 — NuGet dependency advisory audit

- Audited all eight projects in `AstatRadon.sln`, including transitive dependencies, against NuGet.org with `dotnet list package --vulnerable --include-transitive`. No vulnerable packages were reported.
- The first attempt failed because the system drive had no free space for NuGet's advisory cache. Repeated the audit with NuGet package and HTTP caches redirected to the separate artifact drive; the completed command exited successfully. Nothing on the full system drive was removed.

## 2026-12-03 — Static-site request throttling

- The server applied one 30-request/minute per-IP limiter before static-file handling. This could make ordinary page loads intermittently fail with 429 when a browser loads several assets or multiple visitors share an IP. Moved the dynamic-request limiter after static file handling, retained HTTPS enforcement before both, and added a `Retry-After: 60` response for limited requests.
- ServerChecks passed the regression scenario: three Workspace JavaScript requests succeed with a one-request dynamic limit; the first health request reaches its handler and the next receives 429 plus `Retry-After`. ServerChecks Release build completed with 0 warnings/errors.
- The report is consistent with the rate-limit behavior, but the live outage was not reproduced and this server change is not deployed. A full Community API/PostgreSQL integration run could not start because this checkout lacks `.tools/services/local-pg.xml`; no production data was used. Current public HTTPS probes still return 200 and API health reports `ready`.

## 2026-12-03 — Linux server release candidate for throttling fix

- Published the API for `linux-x64` and prepared a combined API/Website/Desktop bundle at `A:\AstatRadon-support-localization-build\server-release-ratelimit-r2\AstatRadon-Server-Release-0.5.0-preparation.zip` (194,855,851 bytes; SHA-256 `9DB0FCB0817C9FBDDB0653E9B19172C619DE2579624B8D334DA1FC88CD6A6496`).
- Reopened the package and verified 63 API and 73 Website files against the embedded size/SHA-256 manifest: 0 mismatches. The package has no PDB files or secret-like paths. The embedded portable package is 185,834,042 bytes; the corresponding Website candidate includes its 15 matching package chunks.
- Local artifact only; no VPS connection or production modification occurred. Deployment remains gated on a usable SSH key path, fresh capacity/rollback checks, and successful isolated Community API/PostgreSQL integration tests.

## 2026-12-03 — Russian role labels and live availability check

- Workspace now translates roles in sign-in identity, feed/search result headings, and public profile summaries. Control Center translates role labels in support assignee choices and account/professional-status search summaries. Added source regression checks; the API-served Workspace JS copy is kept byte-identical to the Website source.
- All 9 Website CJS tests passed, including localization, tooling, release catalog, and browser security-header checks. JavaScript syntax checks passed for the changed clients and localization test.
- Refreshed Website candidate: `A:\AstatRadon-support-localization-build\site-role-labels-r1\site-release-candidate-0.5.0`; SHA-256 `B01A1BE71F081F8840531AA162043FD46194CBF24B9BC85C17D0F04F9706FAE3`. Candidate only; not deployed.
- Live HTTPS probes for `/`, `/workspace/`, `/control/`, and `/api/health` all returned HTTP 200; health reported `ready`. The user-reported outage could not be reproduced, so the static-asset rate-limit issue remains a likely but unconfirmed explanation.

## 2026-12-03 — Full Release verification and combined candidate

- Rebuilt all projects in `AstatRadon.sln` in Release configuration on the artifact drive: 0 warnings and 0 errors. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` both exited 0. All 9 Website scripts had passed on the current source checkpoint.
- Refreshed the combined API+Website+Desktop preparation archive at `A:\AstatRadon-support-localization-build\server-release-role-labels-r1\AstatRadon-Server-Release-0.5.0-preparation.zip` (194,855,964 bytes; SHA-256 `53FFD70A31AA85148FB0AB4D07DD19B781864CAED083BF674485D2E9F9FCDE0E`). Archive verification found 0 mismatches across 63 API and 73 Website entries and no PDB, private key, credential, token, or database dump paths.
- This confirms build and packaging integrity only. The Community API/PostgreSQL integration suite remains unavailable because `.tools/services/local-pg.xml` is absent. Windows screen automation could not initialize because the system drive is full; no files were deleted. No production service or data changed.

## 2026-12-03 — Academy CTF evidence repair

- The Hard simulated authentication exercise now includes a common credential fingerprint across five accounts from one source, making its expected password-spray answer supported by the evidence.
- Added `tests/Website/test-academy-ctf-contract.cjs` to compare published challenge IDs/difficulty/XP with the server answer catalog, recompute the stated Evidence SHA-256, tie the Easy answer to its AUTH-FAIL row, and require adequate password-spray evidence. All 10 Website checks and Desktop Smoke passed.
- Rebuilt the portable Desktop package (185,834,235 bytes; SHA-256 `EC3DBFD761A6E55C0A64C4439542D6C529760F5F04B37F9036280ABF63FD2136`), Website candidate (185,164,320 bytes; SHA-256 `8D77A213CC854F5887EFADF0756BAB1DB556A59B7255AE88D30174EB243A5BC6`), and combined API+Website+Desktop preparation archive (194,856,107 bytes; SHA-256 `F20D71792B6EB528226D53E1A0CCC8991E7518B229749B119099303066977997`). The reopened bundle's 63 API and 73 Website manifest entries match with zero mismatches; no PDB, private key, credential, token, or database dump paths were found.
- The artifacts are local candidates only. PostgreSQL integration is unavailable without `.tools/services/local-pg.xml`; screen/TPM runtime remains unverified. Production was not changed.

## 2026-12-03 — Release manifest reconciliation

- Synchronized the tracked Website download manifest with the rebuilt 0.5.0 Desktop ZIP: 185,834,235 bytes; SHA-256 `ec3dbfd761a6e55c0a64c4439542d6c529760f5f04b37f9036280abf63fd2136`; 15 chunks.
- Rebuilt Website candidate: 185,164,320 bytes; SHA-256 `EBCDAA9A580ACA57205C797D03D93821D14FEBA349F6E682DC56B6AF9EAF217D`. Independently streamed all 15 package parts and confirmed exact byte-count and SHA-256 match with the Desktop ZIP.
- Rebuilt combined API+Website+Desktop preparation ZIP: 194,856,106 bytes; SHA-256 `ABED16F4413BBAECCCFE8090D0214DC2CE8041AFD327341CBA23A1DBECFF94AC`. Rechecked all 63 API and 73 Website manifest entries: zero mismatches, no PDB/private key/credential/token/database-dump entries.
- All 10 Website scripts pass. The source and release candidates are reconciled and ready; production still serves the previously published package because VPS access is unavailable. No production service or data changed.

## 2026-12-03 — Workspace asset cache invalidation

- Production Workspace HTML uses versioned `workspace.js?v=20261202-arsenal-catalog-r2`. The newer role-localization helper was not present in the script served by production, while the 8-category catalog was present. Bumped the source and API-served HTML asset URL to `20261203-role-labels-r1` and updated the regression guard so browser caches fetch the changed bundle.
- All 10 Website regression checks passed. Refreshed combined API+Website+Desktop package: 194,856,149 bytes; SHA-256 `7915BC5D2EECD74FFF0D78A9E4EACC95D481965FEDCA0A24DE995B13535FE845`. Archive checks found 0 mismatches for 63 API + 73 Website files; the cache-busted URL, localized JS, and matching Desktop manifest are included; no secret-looking paths.
- No production files were changed. VPS access remains unavailable.
