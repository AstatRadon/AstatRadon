## 2026-12-03 · Public copy regression guard · 0.5.0 overhaul

- Added a Website regression check that scans the public README, changelog, and web-source trees for internal development-tool references and prohibited app-history terminology. The current public copy passes; internal operational documentation remains outside the scan.

## 2026-12-03 · Dependency audit and SkiaSharp refresh · 0.5.0 overhaul

- `dotnet list AstatRadon.sln package --vulnerable --include-transitive --no-restore` reported no known vulnerable packages across all eight projects. The current .NET 10 line remains in place; major package updates were not applied automatically.
- Updated `SkiaSharp` and `SkiaSharp.NativeAssets.Linux.NoDependencies` from 4.158.0 to 4.159.0, the latest version reported by the configured NuGet source. The full Release solution build completed with 0 warnings/errors. ServerChecks, Desktop Smoke, all 11 Website checks, the complete Community API/PostgreSQL suite, and the 67-achievement API suite passed. Profile PNG acceptance and invalid-image rejection both passed with the refreshed decoder. The isolated test database contained zero fixture accounts/news after cleanup and its PostgreSQL service was stopped.
- API dependency change only; production API was not deployed. Public static assets remain byte-identical to source and are unaffected by SkiaSharp.

## 2026-12-03 · Isolated PostgreSQL integration coverage · 0.5.0 overhaul

- Provisioned a loopback-only PostgreSQL 17.12 integration instance on drive A: from the official EDB Windows binaries archive. Its SHA-256 matched EDB's published sidecar (`520c8c6f19abb3b31fa83ec5e486e2f769eedd7593d94e60a7cda8a5bfb4df91`). The occupied default test port was left untouched; the dedicated instance ran on 55439 and was stopped after verification.
- `Test-CommunityApi.ps1` passed end to end, including admin role boundaries, session and Device Trust replay/revocation, MFA/TOTP/recovery, Nexus, Forum, Support ownership/upload checks, Academy, 67 achievements, and public intelligence routes. `Test-AchievementsApi.ps1` passed catalog masking, owner boundaries, verified criteria, idempotency, and progress checks (44/67 earned in fixture).
- Added optional `-ServerDllPath` to `Test-AchievementsApi.ps1`, matching the Community runner so external artifact roots work without writing build outputs to the nearly full workspace volume. Post-run SQL found zero test fixture accounts or news; the test service was stopped. Production was not used.

## 2026-12-03 · Portable Windows x64 candidate · 0.5.0 overhaul

- Built a fresh self-contained Windows x64 candidate from the current feature branch at `A:\AstatRadon-support-localization-build\release-candidate-20261203-r1\AstatRadon-0.5.0-overhaul-20261203-r1-win-x64.zip` (185,834,179 bytes; SHA-256 `7244FA36BE5A51F05A78C1CFAF647AB58843A82402A0FC573ACA936ABDD6F734`). Archive integrity, launcher, README, file manifest, and packaged Desktop/probe file groups were verified; no PDB or secret-key/dump extensions were present.
- Release solution build succeeded with 0 warnings/errors; Desktop Smoke, ServerChecks, and all 11 Website checks passed. This remains a local candidate, not an accepted or published final release. PostgreSQL integration and interactive signed-in/DPI UI checks remain open.

## 2026-12-03 · Dedicated authentication request limit · 0.5.0 overhaul

- The API test harness configured `AuthenticationRateLimit:RequestsPerMinute`, but server middleware did not read it; authentication routes only used the general dynamic-request limit. Added an independent per-client-IP fixed-window limit for `/auth/*` (default 10/minute, configurable) with `429` and `Retry-After` responses.
- Added a ServerChecks pipeline test that lowers the authentication limit to two, confirms two requests reach the endpoint, and verifies the next request is throttled independently of the general API limit.
- Server source and regression test only; production API was not deployed. Full API/PostgreSQL integration still requires the isolated local database configuration.

## 2026-12-03 · Workspace production cache refresh · 0.5.0 overhaul

- Published `workspace/index.html` and `workspace/workspace.js` into immutable static root `/srv/astatradon/releases/site-20261203-role-labels-r1/root`. The HTML now requests `workspace.js?v=20261203-role-labels-r1`; the served JavaScript includes the Russian role-label helper. Live SHA-256 values match the committed source exactly.
- Before switching, captured and verified a root-only backup at `/srv/astatradon/backups/site-deploy-20261203-role-labels-r1`, including the previous active root, Nginx vhost, API unit, and a 190,934-byte PostgreSQL custom-format dump (`pg_restore -l` passed). Previous immutable root `/srv/astatradon/releases/site-20261202-academy-l10n-r1/root` remains available for rollback.
- Post-publication probes returned HTTP 200 for `/`, `/workspace/`, `/control/`, and `/api/health`; API health is `ready`. The 0.5.0 public download manifest and all 15 package parts remain unchanged. No API binary, Nginx configuration, database contents, or account records were changed.
- Headless Chromium loaded the public Workspace and executed its scripts. The unauthenticated view correctly showed the sign-in gate; its DOM contained 8 category cards and 51 tool cards behind that gate. No credentials were entered, so signed-in Arsenal visual acceptance remains open.
- Read-only VPS incident review found 48 API heartbeat/timeout log matches and six API process exits with `6/ABRT` during 2026-12-02 15:08–15:09 UTC. Nginx access logs show no 429 or 5xx in that hour. At the 2026-12-03 00:34 UTC check, disk was 99% full (123 MB free), available memory was about 67 MB, and all services were active. The 24-hour kernel log had 12 OOM-kill matches, but none during the API abort window. Resource pressure is a plausible contributor; the exact abort cause is unproven.

## 2026-12-03 · Arsenal renderer runtime regression check · 0.5.0 overhaul

- Added an isolated DOM-level test that executes the actual Workspace Arsenal catalog renderer, verifies all 51 catalog entries render into category cards, checks category and availability filtering, and ensures no-match searches clear stale cards.
- All 11 Website checks pass. The live homepage, Workspace, Control Center, API health endpoint, and every checked CSS/JavaScript dependency returned HTTP 200; API health reports `ready`. Live Workspace still serves the pre-update script cache key, so source changes are not yet reflected in production.
- Screen automation could not initialize because the system drive is full. No production service or data changed.

## 2026-12-03 · Workspace asset cache invalidation · 0.5.0 overhaul

- The live Workspace HTML used asset URL `workspace.js?v=20261202-arsenal-catalog-r2`, while the newer source contains December 3 role localization. A stale browser cache could therefore keep the previous script after a static deploy. Bumped the URL to `20261203-role-labels-r1` and updated its regression guard. Live production JS currently contains the 8-category Arsenal catalog but not the newer role helper.
- All 10 Website checks passed. Refreshed the combined API+Website+Desktop package at `A:\AstatRadon-support-localization-build\server-release-role-labels-cachefix-r1\AstatRadon-Server-Release-0.5.0-preparation.zip`: 194,856,149 bytes; SHA-256 `7915BC5D2EECD74FFF0D78A9E4EACC95D481965FEDCA0A24DE995B13535FE845`.
- Reopened the archive: 63 API + 73 Website files had 0 manifest mismatches, the new asset version and role helper are present, download size/hash match the rebuilt Desktop archive, and no secret-looking files were included. This is a local candidate only; the live site was not changed.
## 2026-12-03 · Release manifest reconciliation · 0.5.0 overhaul

- Updated the tracked Website download manifest to the newly built and verified Desktop package: 185,834,235 bytes, SHA-256 `ec3dbfd761a6e55c0a64c4439542d6c529760f5f04b37f9036280abf63fd2136`, 15 package parts.
- Rebuilt the Website candidate ZIP: 185,164,320 bytes, SHA-256 `EBCDAA9A580ACA57205C797D03D93821D14FEBA349F6E682DC56B6AF9EAF217D`. Recomputed the 15 part streams and verified exact size/hash parity with the Desktop archive.
- Rebuilt the API+Website+Desktop preparation ZIP: 194,856,106 bytes, SHA-256 `ABED16F4413BBAECCCFE8090D0214DC2CE8041AFD327341CBA23A1DBECFF94AC`. The embedded 63 API and 73 Website files match the manifest; no mismatches or secret-looking files.
- All 10 Website checks pass. Production was not changed; the repository source, release candidates and GitHub now agree, while the live download remains on the previously published package until a VPS deployment is possible.
## 2026-12-03 · Academy CTF evidence repair · 0.5.0 overhaul

- Clarified the Hard authentication-pattern exercise: the simulated log now shows one source checking an identical credential fingerprint across five accounts, supporting the expected `password-spray` classification.
- Added `test-academy-ctf-contract.cjs`. It checks that public challenge IDs/difficulty/XP match the authoritative server validator, the Easy answer is tied to the `AUTH-FAIL` record, the Medium answer hashes the exact displayed UTF-8 bytes, and the Hard evidence demonstrates the stated pattern. All 10 Website checks and Desktop Smoke passed.
- Rebuilt the portable Desktop package (185,834,235 bytes; SHA-256 `EC3DBFD761A6E55C0A64C4439542D6C529760F5F04B37F9036280ABF63FD2136`) and Website candidate (185,164,320 bytes; SHA-256 `8D77A213CC854F5887EFADF0756BAB1DB556A59B7255AE88D30174EB243A5BC6`).
- Rebuilt the combined API+Website+Desktop preparation archive: 194,856,107 bytes; SHA-256 `F20D71792B6EB528226D53E1A0CCC8991E7518B229749B119099303066977997`. Reopened it and verified 63 API + 73 Website files with 0 mismatches; no PDB, key, credential, token, or dump files.
- Candidate only; not deployed. Local PostgreSQL integration and interactive TPM-backed startup remain unverified; no production data was used.
## 2026-12-03 · Full Release verification and combined candidate · 0.5.0 overhaul

- Rebuilt all projects in `AstatRadon.sln` in Release configuration on the artifact drive: 0 warnings, 0 errors. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` both exited 0.
- Refreshed combined API+Website+Desktop preparation archive: `A:\AstatRadon-support-localization-build\server-release-role-labels-r1\AstatRadon-Server-Release-0.5.0-preparation.zip` · 194,855,964 bytes · SHA-256 `53FFD70A31AA85148FB0AB4D07DD19B781864CAED083BF674485D2E9F9FCDE0E`.
- Reopened the archive and verified all 63 API and 73 Website files against the embedded size/SHA-256 manifests: 0 mismatches. No PDB, key, credential, token, or dump files were packaged.
- Full PostgreSQL/API integration remains unavailable in this checkout because `.tools/services/local-pg.xml` is absent. Windows screen inspection also could not initialize because the system drive is full; nothing was deleted. Candidate remains undeployed.
## 2026-12-03 · Russian role labels and site status · 0.5.0 overhaul

- Localized backend role codes in Workspace sign-in, message search/feed, public profiles, and Control Center role summaries. Added localization regression assertions and synchronized the API-served Workspace JavaScript.
- `node --check` passed for Workspace, Control Center, and localization test code; all 9 `tests/Website/*.cjs` suites passed.
- Refreshed the Website candidate at `A:\AstatRadon-support-localization-build\site-role-labels-r1\site-release-candidate-0.5.0`; SHA-256 `B01A1BE71F081F8840531AA162043FD46194CBF24B9BC85C17D0F04F9706FAE3`. Candidate only; not deployed.
- Live probes on 2026-12-03 returned HTTP 200 for `/`, `/workspace/`, `/control/`, and `/api/health`; health reported `ready`. The earlier outage still was not reproduced. The static-asset rate-limit fix remains a plausible cause pending production deployment/observation.
## 2026-12-03 · Rate-limit fix server release candidate · 0.5.0 overhaul

- Prepared a Linux x64 API + Website + portable Desktop server bundle after the static-request throttling fix. API and Website manifest entries rehash with 0 mismatches; package contains no PDBs or secret-looking files.
- Refreshed bundle including the latest production deployment guide: `AstatRadon-Server-Release-0.5.0-preparation.zip` · 194,855,851 bytes · SHA-256 `9DB0FCB0817C9FBDDB0653E9B19172C619DE2579624B8D334DA1FC88CD6A6496`. Embedded Desktop is 185,834,042 bytes (`215022D0D24585E1B5AA6BBCDE53DD55F818AE00E60DA766F1A40AAEAD097686`); Website candidate is 185,164,099 bytes (`7D93E3D8FDBDF27A13CB6503C9DDC88FCDAF5AAF1FC0B2111E3EFAE9203FA06F`).
- The bundle is local preparation only. VPS connectivity/capacity and the missing isolated Community API test credential have not been resolved; production was not contacted.

## 2026-12-03 · Website static assets bypass API throttling · 0.5.0 overhaul

- Moved the global dynamic-request limiter after static-file middleware while keeping the HTTPS check ahead of all routes. Website pages and assets no longer consume the same per-IP quota as API/auth requests; throttled requests now include `Retry-After: 60`.
- ServerChecks exercised three static asset requests under a one-request API limit, then verified the dynamic API still returned 429 with retry guidance. Release build completed with 0 warnings/errors.
- This is a plausible cause of intermittent page-load failures when many assets or users share an IP; production behavior was not changed or confirmed because this server update has not been deployed.

## 2026-12-02 · Dependency vulnerability audit · 0.5.0 overhaul

- Audited all 8 projects in `AstatRadon.sln` with `dotnet list package --vulnerable --include-transitive` against NuGet.org. No vulnerable direct or transitive packages were reported.
- The first audit attempt could not write NuGet's advisory cache because the system drive was full; reran with package and HTTP caches on the spacious artifact drive. No caches or user data were deleted.

## 2026-12-02 · Desktop Support localization · 0.5.0 overhaul

- Localized Support ticket status, priority, and category display in Desktop. Administrative selectors now show Russian labels while submitting the original canonical status and priority values to the API.
- Desktop Release build and Smoke passed with 0 warnings/errors; all 9 Website regression scripts passed. Updated portable and Website release candidates are prepared locally; they have not been deployed.

## 2026-12-02 · Release catalog matches the downloadable Desktop package

- The public release API still advertises 0.4.83 while the downloadable package manifest advertises 0.5.0. Updated the release page to reconcile its API list with the current download manifest, prefer the manifest's exact size and SHA-256, show the current package if the API is stale or unreachable, and avoid duplicate version text. Added a cache-busting script URL.
- Kept the source download manifest aligned with the currently published 0.5.0 Desktop package: 185,782,926 bytes, SHA-256 `FF678BFB27E3BCCDBED9F2E51E7DE459AF2FDEE2751081DB6E9FF9E841908246`. The newer r20 ZIP remains a separate, not-yet-published candidate.
- Extended `Build-SiteReleaseCandidate.ps1` to accept a separate artifact root and absolute archive input. Built a website candidate on the spacious artifact drive because the source workspace drive has only 80 MB free. The site ZIP is 185,113,125 bytes; its 15 embedded parts reconstruct the currently published Desktop ZIP exactly.
- All 9 Website regression tests pass. Local browser review confirmed the release page renders one correctly titled 0.5.0 card with the exact manifest hash when the API catalog is unavailable. Production deployment is being prepared as a small static-only update; no executable or API release is included in this change.

## 2026-12-02 · Portable release builder uses current launcher sources

- Changed `Build-PortableRelease.ps1` to publish the Desktop, Startup launcher, and diagnostic Probe from the current source checkout into the chosen artifact root. Relative archive output paths now resolve under that artifact root, including external artifact directories. Added smoke guards for these release-builder contracts.
- The complete script produced `AstatRadon-0.5.0-win-x64-r20.zip` · 185,832,995 bytes · SHA-256 `5AE5DD69F805A57B54497634BD451FDE2F48DBE88672E5873F59A64E8E118766`. Archive inspection found 965 entries and no PDB files; Desktop assembly version is `0.5.0.0`.
- All 28 Desktop Smoke checks passed; PowerShell syntax validation reported zero errors. Extracted package `--inspect` exited 0, and visual inspection confirmed the Russian Gateway screen and correct ready title. The candidate is local; production remains unchanged.

## 2026-12-02 · Portable 0.5.0 candidate and Gateway ready state

- Rebuilt the portable candidate with the current Startup launcher and Desktop version metadata. The Gateway screen now shows `AstatRadon · ASTAT Gateway` when ready instead of keeping the startup/loading title.
- Candidate: `AstatRadon-0.5.0-win-x64-r18.zip` · 188,284,830 bytes · SHA-256 `5BFE56DB76177662AA30E51E8B69411A983298EC42B8CA316AFE16AC5201C5C1`. Archive inspection found 1,015 entries and no PDB symbols. After extraction into a clean directory, packaged `--inspect` exited 0.
- Verified the login, registration, and password recovery screens visually with empty fields; no account action was submitted. Desktop Release build and all 28 Desktop Smoke checks passed. Candidate remains local and production was not changed.

## 2026-12-02 · Default Desktop version metadata · 0.5.0 overhaul

- Set the Desktop project version to `0.5.0`, so ordinary development Release builds and their Updates screen no longer inherit the SDK default `1.0.0`. The portable release builder continues to override this value for explicitly versioned candidates.
- Desktop Release build completed with 0 warnings/errors; assembly metadata reports `0.5.0.0`. The complete Desktop Smoke suite passed. A first `--no-restore` smoke invocation lacked `ProtectedData` in its test output and failed during cleanup; the normal restored invocation passed all checks.
- Read-only public checks returned HTTP 200 for the homepage, Workspace, Control Center, health endpoint, release API, and download manifest. The live release API currently advertises Beta `0.4.83`, while the static download manifest names `0.5.0`; publishing a matching 0.5.0 server release remains gated on production release capacity and acceptance.

## 2026-12-02 · Admin API authorization matrix · 0.5.0 overhaul

- Expanded the isolated Community API integration runner with explicit Member-denial checks for every one of the 33 current `/account/admin/*` route shapes and HTTP methods across `Program.cs` and `CommunityEndpoints.cs`. Cases use valid request bodies where handlers validate input before authorization; the platform-settings case submits its existing baseline values.
- Added a source-derived guard that requires one matching Member denial case per admin route, so newly added admin endpoints fail the integration run until covered.
- PowerShell parser reported zero syntax errors; the full loopback Community API/PostgreSQL suite exited 0, including HTTP 403 for all 33 Member-denial cases. Production was not contacted or changed.

## 2026-12-02 · Launcher ready-state title · 0.5.0 overhaul

- Runtime inspection clarified that the portable launcher had completed initialization and exposed the Gateway; the Desktop window was already running in guest mode with Arsenal and Academy rendering. Its window title incorrectly remained `AstatRadon · Загрузка`, which made the ready state ambiguous.
- The Gateway now updates the launcher title to `AstatRadon · ASTAT Gateway`. Desktop Smoke passed with the new regression guard, and the Startup Release build completed with 0 warnings/errors. No account data was entered or changed.

## 2026-12-02 · Device Trust software-key runtime check · 0.5.0 overhaul

- Windows reports no TPM present on this host. Extended Desktop Smoke to exercise the supported software-key path in a unique temporary directory: generate P-256 key, sign a challenge, save the credential using CurrentUser DPAPI, reload it, and verify the signature. The round-trip passed and the temporary credential was removed. TPM-backed signing and trusted-startup UI on TPM hardware remain unverified.

## 2026-12-02 · Desktop Arsenal category navigation · 0.5.0 overhaul

- Added always-visible, keyboard-accessible previous/next buttons around the horizontally scrollable category strip. This makes clipped categories discoverable at reduced window widths while retaining direct category selection.
- Visual verification on the fresh Release build at 1426 px and snapped 960 px confirmed both controls are visible, selecting the right arrow scrolls the category row, and two-column cards remain readable. Desktop Release build completed with 0 warnings/errors; all 25 Desktop Smoke checks passed. The deployed Website has no corresponding source change; production Desktop package was not replaced.

## 2026-12-02 · Web Workspace Arsenal discovery · 0.5.0 overhaul

- Fixed duplicate renderer/runner declarations and the pre-catalog render call that stopped Workspace JavaScript before its catalog initialized.
- Added category and availability filters, a visible result count, safe local favorites/recents parsing, and per-tool help with accurate data-flow guidance. Website and API-served copies are byte-identical.
- All 35 Website and API-served JavaScript files pass syntax checks; all 8 Website regression scripts pass. Browser smoke loaded all 8 categories and 12 filter controls without console errors.
- Published the three small Workspace assets atomically at /srv/astatradon/releases/site-20261202-arsenal-catalog-r1/root; previous root /srv/astatradon/releases/site-20261202-arsenal-cards-bridge-r1/root is preserved. Public homepage, Workspace, assets, manifest, and API health return HTTP 200; API remains ready. The API, database, environment, and Nginx were not changed. Signed-in interactions remain unverified.

## 2026-12-02 · Desktop Arsenal card catalog · 0.5.0 overhaul

- Replaced the visible category and tool selectors with a scrollable Russian category strip and responsive three/two/one-column tool cards. Cards expose localized availability, descriptions, favorites, and data-flow/permission details while reusing the existing ToolEngine execution path.
- Visual testing found and fixed an overlapping horizontal scrollbar and light themed details dialog. The rebuilt Arsenal now shows clear spacing and a dark dialog; category switching and launching the local Case Manager were exercised in guest mode without sending network data.
- Release solution build passed with 0 warnings/errors. Desktop Smoke and ServerChecks passed. Built the updated self-contained Desktop candidate (185,831,840 bytes; SHA-256 `B872C0BB3B29B90FEA57AEEE86BB31577E9B51D19B200B6D50A7BC91216B078F`) and assembled the 73-file Website candidate (SHA-256 `B4EF09CEFD9F5612617CF5B60A2F464E62190EF71457F86E6B01D648234F316F`). Static publication is pending: the VPS now has 132,595,712 bytes free, below the new archive size. Existing rollback roots share the old parts through hard links, so the staging attempt exhausted disk space. I restored the candidate directory to the old verified package and put a lightweight bridge at `current`; it serves the latest website files and the previous package. Homepage, Workspace, public manifest, and API health then returned 200/ready. No API, Nginx, database, or user data was changed. See `docs/PRODUCTION_RELEASE_0.5.0.md`.

## 2026-12-02 · Static website release and profile image validation · 0.5.0 overhaul

- Published the verified 73-file website candidate at `/srv/astatradon/releases/site-20261202-overhaul-achievements-r1/root`. Its root-only rollback backup is `/srv/astatradon/backups/site-deploy-20261202-overhaul-achievements-r1`; previous root `/srv/astatradon/releases/site-20261202-ready-tool-audit-r1/root` is preserved. Public routes, the exact 185,782,926-byte Desktop archive manifest, and all 15 download parts were checked over HTTPS. API, Nginx configuration, environment, and PostgreSQL were not changed.
- Hardened profile-image validation with SkiaSharp decoding for PNG/JPEG/WebP, 4096-pixel edge and 16-megapixel limits, and malformed/MIME mismatch rejection. Extended the isolated API suite for successful avatar/banner persistence and fake-signature rejection; its fixture preserves the profile's hidden-achievement privacy setting.
- Release solution build passed with 0 warnings/errors. Desktop Smoke, ServerChecks, all 8 Website regression scripts, and the full isolated API/PostgreSQL suite passed. Test fixtures were removed; cleanup SQL reported zero integration accounts, forum topics, or support tickets. API image changes are prepared locally and have not been deployed.

## 2026-12-02 · MFA with trusted-device integration coverage · 0.5.0 overhaul

- Extended the isolated API suite to verify that Device Trust cannot bypass enabled MFA: missing TOTP is rejected with `totp_required`, while a fresh valid TOTP permits login and rotates the device token. The Release API build had 0 warnings/errors, the complete Community API suite passed, and the post-run isolated database cleanup check found zero test accounts, forum topics, and support tickets.

## 2026-12-02 · MFA API reference completion · 0.5.0 overhaul

- Added the current MFA route family and enrollment, confirmation, recovery-code, replay, disable, and session-revocation behavior to `docs/ACCOUNT_API.md`, checked against the server handlers.

## 2026-12-02 · Authentication documentation comments · 0.5.0 overhaul

- Corrected stale Gateway source comments that described Device Trust as future work. Comments now distinguish memory-only standard sessions from the separate opt-in trusted-device vault.

## 2026-12-02 · Account API documentation correction · 0.5.0 overhaul

- Reconciled `docs/ACCOUNT_API.md` with the current server and Desktop Device Trust implementation, documenting actual routes, challenge/token lifetime, key protection, context binding, TOTP requirement, and the production encryption-key requirement. Removed obsolete claims that these features were missing.

## 2026-12-02 · Desktop shell Russian display labels · 0.5.0 overhaul

- Localized the Desktop page headings, context label, and account role display while keeping internal route identifiers unchanged. Smoke coverage checks these user-visible labels.

## 2026-12-02 · Desktop operation error visibility · 0.5.0 overhaul

- Shared synchronous and asynchronous button handlers now report operation exceptions in the Desktop status bar instead of silently swallowing them. The smoke suite guards both paths.
- The isolated Desktop Release build and complete Desktop Smoke suite passed with 0 warnings/errors. The active application was left running and its output file was not overwritten.

## 2026-12-02 · Desktop Arsenal Russian catalog · 0.5.0 overhaul

- Localized the visible Arsenal categories, all current tool names, and API availability labels while retaining stable catalog keys for favorites and execution. Search accepts Russian display labels and existing technical names. Replaced the English placeholder notice with a truthful Russian API-key requirement and removed an unused Coming Soon helper.
- Desktop Smoke now checks the localized catalog and truthful unavailable-source state. Release build and smoke checks passed; no production files were changed.

## 2026-12-02 · Adaptive Desktop shell · 0.5.0 overhaul

- The Desktop shell now hides its context rail below 1220 DIPs, compacts the navigation below 960 DIPs, and reduces global search to an accessible icon below 800 DIPs. Ctrl+K opens global search; these changes preserve account and route authorization behavior.
- Added a Desktop smoke guard for the responsive breakpoints and keyboard shortcut. Release solution build completed with 0 warnings and 0 errors; ServerChecks and Desktop Smoke passed. Native visual review across resized windows and DPI scales remains open.

## 2026-12-02 · Account security and trusted-device sign-in · 0.5.0 overhaul

- Added replay-protected TOTP enrollment, login, one-use recovery codes, and password-plus-factor MFA disable. Authenticator secrets are encrypted server-side with AES-GCM; enrollment and MFA login fail closed if `Security__TotpEncryptionKey` is missing or invalid.
- Added PostgreSQL-backed trusted-device challenges, ECDSA P-256 proof-of-possession, 90-day rotating trust tokens, replay-triggered device/session revocation, optional strict-IP binding, install-ID/SID pseudonym binding, password re-authentication for enrollment/revocation, and account-scoped device inventory. Windows stores the private key with TPM protection where available or DPAPI CurrentUser protection; trusted sign-in is opt-in in ASTAT Gateway and uses a one-time current-user pipe to pass the resulting session to Desktop.
- Added the dedicated `SupportAgent` role to role assignment and support-only access while keeping it below Moderator for moderation/admin permissions. Fixed the API integration isolation assertion so each account's own support request remains visible while foreign tickets stay hidden.
- `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings/errors. ServerChecks and Desktop Smoke passed. `scripts/Test-CommunityApi.ps1` passed against isolated PostgreSQL, including support attachment validation/ownership, session and trust-token replay, MFA enrollment, TOTP/recovery replay rejection, and MFA disable/session revocation.
- No production API, PostgreSQL, or site was changed in this paired update. Production still lacks the AES-GCM MFA key; do not enable MFA until the key is securely provisioned and backed up. Website source is updated in this branch, but publish it together with the configured server release.

## 2026-12-02 · Server-verified achievement catalog · 0.5.0 overhaul

- Replaced the 10-entry achievement placeholder with 67 catalog entries across seven rarity tiers. Server-computed conditions now cover account tenure, XP milestones, nine Academy courses, three CTF labs and difficulty levels, helpful forum votes, profile completeness, seasonal XP, and combined Academy/CTF completion. Local Workspace, Arsenal, and Investigations activity remains device-local and is not presented as server-verified progress.
- Added authenticated progress and idempotent evaluation endpoints. Hidden awards use opaque identifiers and masked metadata until earned; manual awards remain Owner-only, require a reason, and are written to Audit Logs. The admin award selector now exposes every supported manual award except Founder, which remains system-assigned.
- Updated the public catalog and profile pages to render all seven rarities, progress, availability windows, localized labels, earned dates, and up to 100 badges. The Desktop achievement view now uses localized rarity names.
- Release solution build succeeded with 0 warnings and 0 errors. Desktop Smoke and ServerChecks passed; all eight Website regression scripts and JavaScript syntax checks passed. The isolated achievement/API/PostgreSQL test passed with 67 catalog entries and 44 server-verified fixture awards; it also checked hidden metadata masking, authentication, manual-award progress boundaries, earned dates, and idempotent evaluation.
- The broader legacy Community API integration script currently reaches an unrelated missing `/account/security/login-history` route and returns 404; this branch also lacks the required Device Trust endpoints. Those security requirements remain open. No production API or database was changed as part of this catalog work.

## 2026-12-02 · Username Research opt-in search links · 0.5.0 overhaul

- Replaced the Workspace `Username Research` placeholder with bounded, manually opened GitHub, GitLab, and Reddit user-search links. No profile lookup is performed by AstatRadon; the entered query is sent to a provider only if the user opens that link. New tabs use `noopener noreferrer`.
- Release solution build succeeded with 0 warnings and 0 errors; all six Website regression scripts and the Workspace JavaScript syntax check passed. The canonical Workspace script and server build copy have identical SHA-256 `EA121DC1DAC1555B20DC7210A4BC239E0F5B70C045AC2D12402EFB26EBC8F2DD`.
- Published the static change at `/srv/astatradon/releases/site-20261202-username-research-r1/root`; the previous immutable site root is retained for rollback. Public Workspace script hash matched; homepage, Workspace, manifest, status, and API health returned 200; API remained `ready`.

## 2026-12-02 · Desktop Beta package refresh · 0.5.0 overhaul

- Published the rebuilt self-contained Windows x64 Desktop candidate (`185,782,926` bytes; SHA-256 `FF678BFB27E3BCCDBED9F2E51E7DE459AF2FDEE2751081DB6E9FF9E841908246`) as the public 0.5.0 Beta download in 15 parts. The candidate contains the native sign-in email localization fix; the Release solution build and Desktop Smoke checks passed, and the packaged sign-in screen was visually checked.
- The active immutable site root was created as a hard-link clone of the prior active root, replacing only the download manifest and 15 parts. The previous immutable site root remains available for rollback.
- The server-side concatenated parts hash to the published Desktop archive. Public HTTPS returned 200 for the homepage, Workspace, Academy, Forum, Control Center, manifest, API health, status health, and all 15 part URLs; every part's content length matched. API health remained `ready`. API, environment, Nginx configuration, PostgreSQL, and user data were not changed.
- This remains a Beta candidate; full 0.5.0 security, TPM, signed-in visual, DPI/resizing, and release acceptance gates remain open.

## 2026-12-02 · Desktop Beta package on the public site · 0.5.0 overhaul

- Published the self-contained Windows x64 Desktop candidate (`185,782,912` bytes, SHA-256 `07F4B1272A434AD0A07F659A5C225E5FD8CC8E282A5549A9F1D07ED8F9AE409C`) in the public Beta download manifest as 15 parts. The candidate contains no PDB symbols or key/database files.
- Built a new immutable site root from the verified active-site backup at `/srv/astatradon/releases/site-20261202-desktop-r7/root`; only the download manifest and archive parts changed. All 57 other files match the prior active site byte-for-byte. The root-only backup is `/srv/astatradon/backups/site-deploy-20261202-desktop-r7`; the previous active release remains available at `/srv/astatradon/releases/site-20261202-control-css-r1/root`.
- HTTPS checks returned 200 for the homepage, Workspace, Control Center, API health, status, and all 15 part URLs; every part's content length matched, and downloaded first/last part hashes matched local files. API health remained `ready`. API binary, environment, Nginx configuration, and PostgreSQL were not changed.
- This remains a Beta candidate; full 0.5.0 security, TPM, visual, and release acceptance gates remain open.

## 2026-12-02 · Website release candidate builder repair · 0.5.0 overhaul

- Corrected the candidate builder to package the tracked `website/` source, tolerate an absent optional `sites/astatradon/dist` snapshot, and write release-version/manifest changes only into the generated candidate. The integration check built a candidate with a matching SHA-256 manifest and four chunks while confirming the source page and source download directory were unchanged.
- No production deployment was performed.

## 2026-12-02 · Shared Desktop card and button styling · 0.5.0 overhaul

- Updated shared card surfaces with a subtle border and rounded corners. Shared action buttons now have a consistent minimum height, rounded shape, and pointer hover feedback while retaining the platform keyboard focus behavior.
- Desktop Release build succeeded with 522 warnings and no errors; all Desktop Smoke checks passed, including the shared-style guard. This phase changes no website files or production services.

## 2026-12-02 · Interactive sign-in session handoff · 0.5.0 overhaul

- Disabled persistent session restoration in Desktop and Startup; a fresh sign-in is required on each application launch. After a successful Startup Gateway login, the session is passed once to Desktop over a random Windows named pipe restricted to the current user, validated for expiry, and kept in memory only. Legacy `session.dat` is removed; refresh tokens are not written for automatic sign-in.
- Restored valid Desktop icon and Academy/intelligence asset paths so the packaged client can build from the current repository layout. Desktop and Startup Release builds succeeded; Desktop Smoke passed. Desktop has 522 existing compiler warnings; Startup has two nullable warnings.
- No website files changed in this phase, and no production services were modified.

## 2026-12-02 · Nullable warning cleanup · 0.5.0 overhaul

- Merged GitHub PR #31 as `578a3adec98931b27e600234cc863c670092396c`. Core and Infrastructure clients now handle nullable parser/JSON results explicitly, avoid stale session use after an empty refresh response, and keep deterministic JSON sorting. The Release rebuild completed with 0 warnings and 0 errors; Desktop Smoke and ServerChecks passed. Website assets and production services were not changed.

## 2026-12-02 · Owner-only Forum editing · 0.5.0 overhaul

- Merged GitHub PR #29 as `68007d082382d71e6e94c525d2e1ceaf8b1ad139`: authenticated authors can edit their own forum topics and replies; edits are denied for other authors and locked topics. Desktop controls and isolated API regression cases were added. Local website controls are ready, but coordinated production publication is deferred until the accepted API release can include these routes.
- Release build completed with 0 warnings and 0 errors. Desktop smoke and full isolated PostgreSQL/API integration suites passed; external RIPE ASN returned 504 during one run and the API returned an explicit unavailable response without fabricated data.

## 2026-12-02 · Server Control Center stylesheet parity · 0.5.0 overhaul

- Synced the server-packaged `/control/control.css` with the native form styling used by the static website, so an API bundle built from current source will keep the same control palette and focus indicators. This is source-only; the production API was not deployed.

## 2026-12-02 · Control Center form controls · 0.5.0 overhaul

- Applied the dark platform palette to native inputs, selects, textareas, options, and keyboard focus rings, including controls created dynamically by admin views.
- The update changes only static CSS; it requires no API, database, or Nginx changes.

## 2026-12-02 · CISA KEV upstream cache · 0.5.0 overhaul

- The public `/intel/kev` route now normalizes and caches one bounded CISA catalog for 15 minutes, then applies each search locally. This avoids refetching the full upstream feed for each distinct query and prevents unbounded per-query cache entries.
- Added deterministic ServerChecks coverage for projection, case-insensitive filtering, source labeling, and newest-first ordering. The production API has not been deployed; this is a repository candidate pending the broader release gates.

## 2026-12-01 · External intelligence test resilience · 0.5.0 overhaul

- The isolated Community API integration suite now reports temporary upstream 429/502/503/504 responses as degraded checks while contract-checking successful 200 responses. It never substitutes fixture data. The full suite then passed with live RIPE IP, RIPE ASN and RDAP responses; post-run verification found no generated accounts or fixture announcements.

## 2026-12-01 · External email confirmation script · 0.5.0 overhaul

- Moved email confirmation JavaScript out of the `/confirm` HTML into same-origin `/confirm.js`, avoiding the production CSP inline-script exception. Added API packaging and integration guards; the new checks passed within the isolated API suite. The suite later stopped at a public RIPEstat ASN request after HTTP 504, so the complete integration rerun is incomplete.
- Refreshed the public static site at `/srv/astatradon/releases/site-20261201-confirm-r1/root`. Candidate ZIP SHA-256 `ACBC24CB50D8D1E251A59FDAB91552404F416E0E1695F2F7ED25BE3FE69A70FF`; all 70 files were verified against a per-file manifest before the atomic switch. Root-only recovery snapshot: `/srv/astatradon/backups/site-deploy-20261201-confirm-r1`. Public `/confirm.js`, release manifest, and API health returned 200/ready. Production API binary, environment, Nginx, and PostgreSQL were not changed.

## 2026-12-01 · Email confirmation CSP compatibility · 0.5.0 overhaul

- Reviewed the live `/confirm` HTML after deploying strict CSP and found its single inline email-confirmation script. Added only the exact SHA-256 script hash to the static/API CSP; arbitrary inline scripts remain blocked. Live script hash matches CSP, headless Chrome rendered `/confirm` without a CSP violation, Nginx configuration test/reload passed, and the confirmation route plus nine representative public/API routes returned 200. No account data, API binary, secrets, or database were changed.

## 2026-12-01 · Production static-site security headers · 0.5.0 overhaul

- Read-only review found static pages bypassed the API security middleware. Updated the active TLS virtual host and all 28 proxied API locations to send one-year HSTS, `nosniff`, frame denial, `no-referrer`, a restrictive Permissions Policy and CSP. The CSP permits same-origin connections and blob workers used by the local regex tool. Nginx configuration test passed and was reloaded; homepage, Workspace, `/api/health`, `/health`, `/intel/providers`, and `/status/health` return 200 with all six headers; API health remains ready. API, environment, database, TLS certificate configuration and static assets were unchanged. Root-only rollback copies are retained for the site config and API route snippet, and the shared header snippet is `/etc/nginx/snippets/astatradon-security-headers.conf`.

## 2026-12-01 · Desktop owner-settings localization · 0.5.0 Beta candidate

- Localized the owner-only prompts for editing support email, GitHub URL, official site URL, and platform name. Forum-report closure now writes a Russian audit reason. Added a smoke regression check.
- Release build completed with 0 warnings and 0 errors; Desktop smoke suite passed. Portable archive: `artifacts/AstatRadon-0.5.0-win-x64-localization-r1.zip`, 149,006,415 bytes, SHA-256 `421B6D6092C665A8A38FACCEF9DC39447DFCBB81DA735DAAA8216ED3EDE3EBC7`; no PDB files. Website candidate SHA-256 `AA9A88EF027B5ADB366B660951CF4BCC6869C00FD99E8E232D4F7F7A3A773ECC`, 69 files; 12 chunks match the Desktop archive.
- Published at `/srv/astatradon/releases/site-20261201-localization-r1/root`. Root-only rollback record `/srv/astatradon/backups/site-deploy-20261201-localization-r1` points to prior r13. Final HTTPS returned 200 for core pages, API health, and all 12 parts. API, Nginx configuration, environment, and PostgreSQL were not changed.

## 2026-12-01 · API suite rerun and fixture cleanup · 0.5.0 overhaul

- Re-ran the complete isolated Community API integration suite after the r13 refresh; it exited 0 against loopback PostgreSQL and the isolated API port. A post-run query confirmed zero generated test accounts and zero Dispatch fixture announcements remain. Production was not used.
- GitHub PR #20 merged as `1485da13b935bd734db0dce99e0bf93a3284c0a0`. Production MFA key provisioning/backup, TPM hardware validation (TPM unavailable on this host), remaining audit coverage, and 0.5.0 release acceptance remain open.

# 2026-12-01 · Current-source server preparation r2 · 0.5.0

- Published API source into an isolated Linux x64 output and prepared `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-r2-preparation.zip`, SHA-256 `F70002C29229A71382BC336BD8300640B49DA0534F17C0A2F7433E46489232DE`. Its manifest covers 58 API and 65 Website files; manifest hashes, Desktop/Website archive checksums, and native Linux SkiaSharp presence were verified. No PDB or secret-looking entries were found. Preparation only; production API/database were not changed.
- The release packager now accepts `-ApiSourceDirectory` for current or separately staged API publish outputs.

# 2026-12-01 · Website candidate r2 · 0.5.0

- Published Website candidate SHA-256 `1746D911984524835806A9FAA9100ED92E9BDD289DECEE183484B4AAEA2DE919`; 65 site-file hashes verified before activation at `/srv/astatradon/releases/site-20261201-reset-localization-r2`. The reset page uses deferred Russian localization. Site-only rollback snapshot and Nginx config are checksummed under `/srv/astatradon/backups/site-deploy-20261201-localization2`.
- Five website regression checks and public HTTPS checks passed, including all eight Desktop archive chunks. Desktop candidate SHA-256 remains `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303`. API, database, Nginx configuration, and production environment were not changed.

# 2026-12-01 · Reset localization load order · 0.5.0

- Marked the shared reset-page localization script `defer` so it runs after the browser creates `document.body`. The final site release verifies all 65 candidate file hashes and passes HTTPS checks; site-only rollback snapshots are retained. Production API, database, Nginx configuration, and environment were not changed.

# 2026-12-01 · Reset page localization · 0.5.0

- The public password-reset page now loads the shared Russian localization resource. The page inventory regression guard tracks all 15 website entry points, and the five existing website checks pass. The rebuilt static candidate was published with a backup and verified over HTTPS; API, Nginx configuration, environment, and PostgreSQL were not changed.

# 2026-12-01 · Production MFA release gate · 0.5.0

- A read-only check confirmed the active production API service has no `Security__TotpEncryptionKey`; no secret contents were exposed and no production configuration was changed. Production MFA remains fail-closed until secure provisioning and backup/restore verification.

## 0.5.0 Beta candidate · 2026-12-01 · Device Trust ownership

- Added and passed a cross-account Device Trust revoke check. A Member with the correct password receives 404 for another account's device, which remains active in the actual owner's inventory. The full isolated API suite passed; production was not used.

## 0.5.0 Beta candidate · 2026-12-01 · Dispatch read-state isolation

- Added and passed a two-account API test proving that one account can mark a fixture announcement read while the other account still sees it as unread. The full local API suite passed; fixture account and announcement cleanup was verified. Production was not used.

## 0.5.0 Beta candidate · 2026-12-01 · Private record ownership

- Added and passed cross-account support-notification and login-history read-state checks. A second account cannot read another user's notification or login event; denied attempts leave the event unread, and the owner can mark it read. Full isolated API integration suite passed; production was not used.

## 0.5.0 Beta candidate · 2026-12-01 · API ownership regression coverage

- Added and passed isolated API regression cases for cross-account Nexus message edit/delete denial and per-account forum subscription isolation. Raised the general request limit in the test harness so the expanded full suite can finish while retaining the separate authentication throttle check. Production was not used. Full 0.5.0 acceptance remains in progress.

## 0.5.0 Beta candidate · 2026-12-01 · Password reset usability

- Added accessible show/hide control and local password-length guidance to the web reset page. Its minimum now matches API validation at 8 characters (maximum 256); the hint compares JavaScript UTF-16 length with the server's .NET length rule and sends nothing to a service.
- Added the route to the versioned website source. Website candidate SHA-256 `65D1230CD8F9065F52624DCC65C9848CD03FC61ACC2F3B68CCB77F55D3F1405F`; Desktop archive is unchanged at `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303`. The site is active at `/srv/astatradon/releases/site-20261201-reset-pass-ui-r1/root`; HTTPS returned 200 for `/`, `/reset/`, `/reset/reset.js`, `/download/release.json`, and `/api/health`. A root-only active-site backup was verified at `/root/astatradon-site-update-20261201-reset-pass-ui`. API release, Nginx config, environment, and PostgreSQL are unchanged. Full 0.5.0 acceptance remains in progress.

## 0.5.0 Beta candidate · 2026-12-01 · Gateway usability

- Added password show/hide controls to Desktop sign-in and registration, plus a local advisory password-strength hint that follows the existing 8–256 character server policy.
- Portable Windows x64 Desktop ZIP: SHA-256 `05C246746719BBC5A722FA5A021B5994D3D34A2F06EAD0C9B313B3BF4D918303` (98,612,339 bytes; 550 entries; no PDB files). Website candidate SHA-256 `644194819A3B199DF44A08346309FCA03D1355AAF84BA9CCF885B1C68F2B862F`, with 8 verified chunks. Candidate is live on the main website; full 0.5.0 acceptance is still in progress.

## 0.5.0 Beta candidate · 2026-12-01

- Published the current Windows x64 Beta candidate on the main website. Archive SHA-256: `68A9D29E5E654062CB7CE48E2F273A160327AB235BCB53B9D738E9B56CFB30DA` (778 entries; PDB symbols excluded).
- Website candidate SHA-256: `207E8976804E31DB12E087D3791A688567EFF6382B4451546A9C4676D0756CE3`; the download manifest has 12 chunks matching the archive size and hash.
- Five website regression checks and the Desktop smoke suite pass. This remains a Beta candidate; full 0.5.0 audit and acceptance are still in progress.

## 2026-12-01 · Portable package symbol cleanup · 0.5.0 Beta candidate

- The Windows portable packager excludes PDB diagnostic symbols from packaged components and verifies the finished ZIP contains none. Local source/build symbols remain available for debugging.
- The current overhaul candidate was rebuilt with 778 ZIP entries and zero `.pdb` files (SHA-256 `68A9D29E5E654062CB7CE48E2F273A160327AB235BCB53B9D738E9B56CFB30DA`). Website candidate SHA-256 `207E8976804E31DB12E087D3791A688567EFF6382B4451546A9C4676D0756CE3`; server preparation SHA-256 `DB71BDAF2EAE56A6CA9930290F9973E3BDD8197896D1054AE89F7C9A79D623E1`.
- Smoke checks pass. These are local Beta candidates; the 0.5.0 release audit remains open.

# Changelog

## 0.5.0 Beta candidate · 2026-12-02 · Ready Workspace tools and production health

- Implemented local URL encode/decode and local IOC normalization for the two enabled Workspace actions that previously had no action handler. IOC Lookup explicitly states it does not query external reputation. Added a 33-tool action coverage regression script and a Workspace JavaScript cache-buster. Website and API-packaged assets are synchronized.
- Release solution build succeeded with 0 warnings and 0 errors; all seven Website regression scripts passed, including the new Ready-tool action check. Workspace JavaScript SHA-256: `C4CE14D5ADF3348A05A8BBBB254B9CA9072C7119A3F7A090389A0243C798FEB3`; HTML SHA-256: `4C25ADFCC280EFCA2DAF4080EA1529B37DB53369917CAE57C937E2EBEB96E309`.
- Static assets were published at `/srv/astatradon/releases/site-20261202-ready-tool-audit-r1/root`; the previous root remains intact. Homepage and Workspace returned HTTP 200. Follow-up checks found API health timing out while the VPS root disk was full, memory availability was about 29 MiB, and load average reached 9.66 on one vCPU; Kestrel logged heartbeat delays. API, Nginx configuration, PostgreSQL, and user data were not changed. Seven old staging package directories were identified but retained pending explicit cleanup approval.

## 0.4.83 · 2026-11-30

- Desktop and Website send DNS, RIPEstat IP/ASN, and domain RDAP lookups in bounded JSON request bodies. Validated GET compatibility remains available.
- RIPEstat ASN identifiers are normalized to the public `AS<number>` form.
- The website download manifest and six archive chunks match the 0.4.83 Windows x64 portable release.
- The production API package includes a Linux x64 app host and runs on ASP.NET Core Runtime 10.0.15.
- API integration checks passed against an isolated PostgreSQL database, including access control, chat/forum/support, privacy, Academy/CTF progression, DNS, RIPEstat and RDAP redaction.
- Email registration, code confirmation, login, refresh, logout and token revocation passed using local Mailpit; no real mail was sent.
- Production deployment completed after a verified database backup and additive schema migration. The public site, release catalog, health endpoint, email route and DNS lookup were checked after the switch.

Release artifacts:

- Windows x64 package SHA-256: `A72B9FB8793C73123C723607A438A697E0E44B5818A154962025CECEB905DD4B`.
- Website package SHA-256: `34C193800CFC16C3A0F0416E14C60819A0BF71F3CBE47F33D310BCB0902F0027`.
- Server preparation package SHA-256: `33D348320B2762EE20534CD720EBCA80BDA5F71B70D688AAD8EA5A1200976F32`.
- Production backup: `/srv/astatradon/backups/release-20261130T091357Z`.

## 0.4.82

- DNS, RIPE IP/ASN and RDAP lookups use JSON POST bodies in the desktop, website tools and browser workspace. The backend validates and caches requests; GET compatibility remains for older clients.
## 2026-12-01 · Certificate Intelligence routing and website runtime repair

- The public tools client sends certificate lookup domains in a bounded JSON POST to the shared API; GET compatibility remains for older clients. Added a 400 validation regression check.
- Restored valid JavaScript in the public Tools and Intelligence Map scripts, implemented the referenced RDAP/certificate/CVE handlers, and corrected the server project's academy catalog content path so a clean clone builds.
- Verification: Release solution build succeeded (0 errors; 23 existing nullable warnings in a clean build); Smoke and ServerChecks passed; the API integration suite passed against the isolated PostgreSQL service; 14 website JavaScript files passed syntax checks.
- The public deployment remains pending because the live API currently returns HTTP 405 for certificate JSON POST. Publishing the client before the matching API update would break this tool.

## 2026-12-01 · Gateway r13 site and desktop refresh

- Rebuilt the self-contained Windows x64 Desktop package with Launcher `overhaul-20261201-r13`; sign-in and registration password visibility controls were inspected in the packaged app.
- Desktop `artifacts/AstatRadon-0.5.0-win-x64.zip`: 149,006,436 bytes, SHA-256 `C5B62F035ED7B3B7FDC4D70FA06A3EF446D872DE9BA85512C0CFDDCD2AF07D03`.
- Website candidate: 69 files, SHA-256 `B424C65181F6840DAFC20402292A99D2DB21F89176CB542581BE5DB966767DC1`; its 12 parts total 149,006,436 bytes and its manifest matches the Desktop SHA-256.
- Deployed static release `/srv/astatradon/releases/site-20261201-gateway-r13/root`; all 69 file hashes verified before atomic activation. Root-only backup: `/srv/astatradon/backups/site-deploy-20261201-gateway-r13`.
- HTTPS checks returned 200 for homepage, Workspace, Control Center, reset page, reset/localization assets, release manifest, API health, and all 12 download parts. Production API, Nginx configuration, environment, and PostgreSQL were not changed.
- Website localization, evidence vault, Intel routing, investigation tools, and web configuration audit checks passed. Broad release audit remains open.
- Refreshed server preparation: `AstatRadon-Server-Release-0.5.0-gateway-r13-preparation.zip`, SHA-256 `102A0E15806FEB7D28C093794CD6C83CE416011010F35C2AC661DA8B795D34E8`.

## 2026-12-02 · Homepage demo initialization hotfix · 0.5.0 Beta

- Fixed the homepage demo script's top-level `location` binding, which conflicted with the browser's built-in global and stopped the interactive preview from initializing. The change is merged as PR #24 (`d4ef37694f4e4e88f2eedb9d1de7987734248f9c`).
- Published the static-site fix at `/srv/astatradon/releases/site-20261202-demo-hotfix-r1/root`; only `/demo.js` differs from the preceding immutable release. Its deployed SHA-256 is `CB3749EF7744F768832CB91BC2515F6958EF26D949041C4B06D8A382963E4F9B`.
- HTTPS checks returned 200 for `/`, `/demo.js`, `/health`, `/workspace/`, and `/control/`. A root-only recovery snapshot was verified before activation. API, Nginx configuration, environment, and PostgreSQL were not changed. The wider 0.5.0 audit and acceptance remain open.
# 2026-12-02 — Website/Desktop static asset parity (0.5.0 overhaul)

- Reconciled the tracked website source with the production website snapshot, restoring the live Workspace tools, localization resources, and other routes to the root repository. The website candidate contains 73 files and its 15 Desktop archive parts match the published 0.5.0 Beta archive (185,782,912 bytes; SHA-256 `07F4B1272A434AD0A07F659A5C225E5FD8CC8E282A5549A9F1D07ED8F9AE409C`). Candidate ZIP SHA-256: `96E291EC39BB1B0FDB93FD068CF5DE2B98251766F9E02480146E7EEECC424A4E`.
- Added an API build target that synchronizes canonical Workspace, localization, and confirmation-page assets from `website/` into API `wwwroot`, preventing the Desktop-served copy from drifting again. The Release solution build completed with 0 warnings and 0 errors; Desktop Smoke, ServerChecks, and all 5 Website regression scripts passed.
- Production website source-route publication and API deployment are tracked separately; this change does not modify production API/database configuration.

# 2026-12-02 — Website source reconciliation published

- Atomically activated `/srv/astatradon/releases/site-20261202-source-sync-r1/root` after verifying a root-only backup at `/srv/astatradon/backups/site-deploy-20261202-source-sync-r1`. Seven static files changed; all other existing site files, including the 0.5.0 manifest and all 15 Desktop archive parts, remained byte-identical.
- Homepage, Workspace, Academy, Forum, localization, added Workspace modules, release manifest, API health, and public status returned HTTPS 200. API health remained `ready`; the API binary, environment, Nginx configuration, and PostgreSQL were unchanged.
- Website candidate SHA-256: `96E291EC39BB1B0FDB93FD068CF5DE2B98251766F9E02480146E7EEECC424A4E` (73 files). Full 0.5.0 release acceptance remains open.

# 2026-12-02 — Native Desktop email-field localization

- Runtime review found the native WinUI sign-in, registration, and recovery form still used the English `Email` placeholder. The existing Russian-label check covered only the separate Startup Gateway. Updated the native form to `Электронная почта` and added a smoke regression guard.
- Release solution build succeeded with 0 warnings and 0 errors; all Desktop Smoke checks passed. The Windows x64 candidate was 185,782,926 bytes with SHA-256 `FF678BFB27E3BCCDBED9F2E51E7DE459AF2FDEE2751081DB6E9FF9E841908246`; ZIP has 965 entries and no PDB symbols. Website publication was pending at that checkpoint.

# 2026-12-02 — Linux image-validation package integrity

- Prepared `AstatRadon-Server-Release-0.5.0-imgdecode5-preparation.zip` (194,828,128 bytes; SHA-256 `0A7FB111FED4CB1FB512FE06642CB2DEAE497A9501D423BF9E6FAC6B2BDE9B4B`) with the Linux x64 API publish, verified Website candidate, release guide, and manifest.
- Rehashed all 137 manifest-listed API/Website entries in the archive: 0 mismatches. Confirmed SkiaSharp Linux native runtime is present and the archive contains no PDB or secret-like files. Verified the package carries 15 Desktop download parts and the current website manifest. This is a local preparation artifact; production API remains unchanged and is not approved for deployment.


## 2026-12-02 · Full Community API regression pass · 0.5.0 overhaul

- Re-ran the complete Community API integration suite against the loopback-only PostgreSQL test service on `127.0.0.1:55432`, using an API Release DLL built under `A:\AstatRadon-artifacts` to avoid writing large native-runtime copies to the nearly full F: drive. All session rotation/replay, Device Trust, MFA/TOTP/recovery, authorization, Nexus, Forum, Support uploads/IDOR, Academy/CTF, 67-achievement catalog, profile privacy/image validation, DNS, RIPEstat, and RDAP checks passed (exit 0). The script's `finally` block stopped the test API and removed generated fixtures; no production service was contacted.
- All 8 Website regression scripts, Desktop Smoke, and ServerChecks passed from existing Release outputs. A default full build was not completed because F: had only 1,208,320 bytes free; relocating the test output exposed the harness's dependence on standard solution-relative output discovery. The release-wide build gate remains open.
- No production files or databases changed in this validation pass. Workspace assets remain at the previously verified site release; GitHub records this validation.

## 2026-12-02 · Full Release build verified · 0.5.0 overhaul

- Built the complete `AstatRadon.sln` in Release configuration with `--artifacts-path A:\AstatRadon-overhaul-fullbuild`: 0 warnings, 0 errors. The alternate output volume avoided the default F: build-output copy failure without deleting or cleaning any existing files.
- Against that full-build API DLL, `scripts/Test-CommunityApi.ps1` passed with exit 0 on loopback PostgreSQL, including Device Trust/MFA, replay protection, authorization, community ownership/IDOR, Support attachments, Academy/CTF, all 67 achievements, profile privacy/image validation, and public intelligence routes. All 8 Website scripts, Desktop Smoke, and ServerChecks also passed.
- No application source changed during this validation pass. Production API, database, environment, and Nginx remain untouched; the site still serves the previously verified Workspace release. Visual coverage of all signed-in pages, TPM hardware validation, and final release acceptance remain open.

## 2026-12-02 · Desktop global search dialog theme · 0.5.0 overhaul

- Visual review of the freshly built guest Desktop exposed a light system `ContentDialog` against the dark shell. The global search dialog now explicitly requests `ElementTheme.Dark`; Desktop Smoke guards this theme contract.
- Desktop Release build completed with 0 warnings/errors and the complete Desktop Smoke suite passed. Reopened the rebuilt app and confirmed the search dialog now renders with a black surface and readable light text. No sign-in, user data, or network-backed write was used.
- This focused Desktop change is committed to the GitHub feature branch. The public website/package was not changed in this validation step; production disk capacity still prevents safely replacing the full Desktop archive.

## 2026-12-02 · Production release catalog bridge · 0.5.0 overhaul

- Deployed the tested release-page catalog reconciliation to the public site using a new immutable site root and atomic symlink switch. The page now shows the current 0.5.0 package and retains 0.4.83 history although the API catalog is still stale.
- Captured and verified a root-only PostgreSQL/configuration backup before switching. The public package manifest and chunks, API, database state, environment, and Nginx were left unchanged. Homepage, Workspace, Control Center, API health/releases, download manifest, and Releases endpoints all returned HTTP 200; browser showed the expected 0.5.0 SHA-256 and no console warnings/errors.

## 2026-12-02 · Академия переведена на русский

- Добавлены русские названия всех текущих курсов и CTF-заданий, переводы уровней курса и сложности задания в Desktop и на сайте. Идентификаторы курсов, проверка ответов и данные прогресса не менялись.
- На сайте добавлен перевод уровней Академии и недостающих названий. URL скриптов версии обновлены для сброса кэша.
- Все 9 Website regression tests и 34 Desktop Smoke checks прошли; Release build Desktop ранее прошёл с 0 предупреждений и ошибок; новый визуальный проход в гостевом режиме подтвердил русские названия и уровни.
- Перед публикацией создана root-only резервная копия `/srv/astatradon/backups/site-deploy-20261202-academy-l10n-r1`: active symlink, Nginx vhost, API systemd unit и custom-format dump `astatradon_accounts` (105,515 bytes). `pg_restore -l` и SHA-256 manifest прошли проверку.
- Опубликованы только `academy/index.html`, `academy/academy.js` и `localization/ru-RU.js` в `/srv/astatradon/releases/site-20261202-academy-l10n-r1/root`; корень переключён атомарно. Public browser подтвердил русские названия всех курсов/CTF и успешное открытие урока. Главная, Академия, Workspace, Control Center, API releases, API health и download manifest отвечают HTTP 200; API сообщает `ready`, манифест desktop-пакета до и после побайтово одинаков.
- VPS остаётся под ресурсной нагрузкой: корневой раздел заполнен на 99% (около 114 MiB свободно), доступная память ранее была около 60 MiB. Ошибок Nginx в журнале не обнаружено; браузерная проверка не выявила сбоев. Дальнейшие крупные загрузки/релизы требуют свободного места или расширения диска.
## 2026-12-03 · PostgreSQL recovery startup resilience · 0.5.0 overhaul

- The API now retries its startup Owner lookup during recognized temporary PostgreSQL recovery/shutdown states instead of terminating. Missing schema still follows the existing first-run behavior, while permanent PostgreSQL errors such as invalid credentials remain visible and fail fast.
- Added a ServerChecks regression for transient recovery retry and permanent authentication failure. Release solution build completed with 0 warnings/errors; ServerChecks, Desktop Smoke, and all 12 Website regression scripts passed.
- Candidate source only; production API was not switched. A separate verified static publication of the Academy CTF catalog is recorded below; the download manifest and package chunks remain unchanged.

## 2026-12-03 · Academy CTF evidence catalog publication · 0.5.0 overhaul

- Published the verified `academy/ctf.json` source into immutable site root `/srv/astatradon/releases/site-20261203-academy-ctf-r1/root`. The previous root `/srv/astatradon/releases/site-20261203-role-labels-r1/root` remains available for rollback; the root-only deployment record is `/srv/astatradon/backups/site-deploy-20261203-academy-ctf-r1`.
- Before switching, verified the candidate against the active root: the CTF catalog was the only changed file. Its live SHA-256 matches source (`509dc3be0e4eaf57afeccb33e275d8f910aa87cf8a1475c3eda94bea7420ccda`). Homepage, Academy, Workspace, Control Center, download manifest, and API health returned HTTP 200; API health remains `ready`.
- The public release manifest and package chunks were not changed. The 0.5.0 package update still needs additional VPS disk capacity because all 15 new parts differ from the current archive.
