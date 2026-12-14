# QA 0.5.0 — Desktop, release packages, and public site — 2026-12-13

## Imported Linux-tool archive link rejection · 2026-12-14

- Added a Desktop Smoke fixture that creates a ZIP entry with Unix symbolic-link attributes and verifies import rejects it before adding any package to the local catalog. The existing traversal fixture remains in the same check.
- `dotnet run --project tests/AstatRadon.Smoke -c Release` passed, including traversal and symlink rejection. `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings and 0 errors.
- This is regression coverage for existing archive validation; no Website source, production service, user data, or release package changed.

## Release legal-route gate CI · 2026-12-14

- GitHub Actions Quality run #516 (`49228359343`) completed successfully for commit `a3c432412ac49df6cab986bda6253cd098940f46`; both the Windows Release/regression job and isolated PostgreSQL authorization job passed.
- The live public release preflight now requires `/terms/` and `/privacy/` with the exact current consent versions, security headers, HTTP 200 responses, and approved (non-draft) page copy. It correctly blocks release while those public routes return 404. The Terms and Privacy source pages remain visibly marked as unapproved drafts and were not published.
- Current screen inventory for this continuation exposed only the Codex window and no AstatRadon process/window, so no GUI claims were added. The 24-inch-display visual and spoken Narrator gates remain open.

## Direct message authorship fix and matched packages · 2026-12-14

- PostgreSQL Quality run #445 (`49179616224`) passed both the two-sided private-message/authorship integration and the Windows Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions.
- Rebuilt the self-contained Linux API with the private-message authorship fix and refreshed the matched preparation bundle. Bundle verification passed: 821 Desktop entries, 12 website chunks reconstructing the exact Desktop archive, 404 API files, 76 Website files, required notices/licenses, no PDB, and `secretsIncluded=false`.
- Desktop: `artifacts/AstatRadon-0.5.0-win-x64-support-attachment-integrity-20261214.zip` — 149,575,073 bytes, SHA-256 `37DAE146FF524CCA87EC4C26381A2892B7A6B802370E793639597A28C7F6D58E`.
- Website: `artifacts/candidates/AstatRadon-Website-0.5.0-support-attachment-integrity-20261214-candidate.zip` — 148,895,444 bytes, SHA-256 `1CE5853E71E4267FAF57BC5E186D5E646A60CA9374B9515A0658E783DA75FF6F`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-private-message-authorship-20261214-preparation.zip` — 208,984,054 bytes, SHA-256 `E99D16DA1B81ED7A35BBA6F19A9F8A40384402E1F152D9D7C27E9757E01FCC42`; API assembly SHA-256 `07149999DBA334CCAA0A120662F0A627B72BBD818D1B9051BF9EF182B9B80498`.
- These packages remain local candidates. Production Website download metadata and API release catalog are still unchanged; publication must update them together.

## Direct message PostgreSQL coverage · 2026-12-14

- Expanded the loopback-only CI database scenario to verify direct-dialog idempotency, participant-only history, empty/oversized message rejection, `no-store` responses, peer blocking, and access restoration after unblocking. It runs alongside the closed-channel authorization checks against disposable PostgreSQL fixtures.
- Fixed the private-history `own` marker to compare each message author with the requesting participant. The new two-sided regression checks this marker for both sender and recipient.
- Release Server build passed with zero warnings/errors; ServerChecks, PowerShell syntax parsing, and `git diff --check` passed locally. GitHub Quality run #445 passed the end-to-end PostgreSQL assertions.

## Support attachment integrity · 2026-12-14

- Desktop support attachment downloads now read at most 128 KiB as a stream, require exactly one valid `X-Content-SHA256` response header, compare hashes in constant time, and reject empty, oversized, malformed, or altered content. Temporary stream and chunk buffers are cleared, and the caller clears the returned bytes after saving.
- Release solution build passed with 0 warnings and 0 errors. Desktop Smoke and ServerChecks passed; `git diff --check` passed.
- Refreshed matched packages: Desktop `artifacts/AstatRadon-0.5.0-win-x64-support-attachment-integrity-20261214.zip` — 149,575,073 bytes, SHA-256 `37dae146ff524cca87ec4c26381a2892b7a6b802370e793639597a28c7f6d58e`; Website `artifacts/candidates/AstatRadon-Website-0.5.0-support-attachment-integrity-20261214-candidate.zip` — 148,895,444 bytes, SHA-256 `1ce5853e71e4267faf57bc5e186d5e646a60ca9374b9515a0658e783da75ff6f`; Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-support-attachment-integrity-20261214-preparation.zip` — 208,958,844 bytes, SHA-256 `5284010abe76ae8196fe39ae371513da84564b90c92346a24c3c6fd16a9eae9d`.
- `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 37 packages, 40 Desktop notices/licenses, 12 exact Website chunks, 404 API files, 76 Website files, 8 server packages, 9 server notices/licenses, no PDB, and `secretsIncluded=false`. The API source was unchanged from its prior verified self-contained build.
- GitHub Actions Quality run #442 (`49178647832`) passed for commit `799d0c01ea7c8fb14147a1e74994f3f0cedb4f69`: Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions, and isolated PostgreSQL integration.
- Production preflight still passes all 19 routes, both health checks, and existing catalog/manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Production Website/API/catalog remain unchanged; the refreshed archives are local pending the release gates. Screen use was not needed.

## Follow-up verification and matched package refresh · 2026-12-14

- Commit `618ea0345c130ef1eae7997e8da7479b300f542b` passed GitHub Actions Quality run #440, including the Windows Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions, and isolated PostgreSQL integration.
- Refreshed the paired local packages after the bounded protected-file and log-summary changes. Desktop: `artifacts/AstatRadon-0.5.0-win-x64-bounded-local-files-20261214.zip`, 149,573,939 bytes, SHA-256 `8ff4548572fca67ade31a181e17c298b73dfdcb0e36f6c8e27dd1b21c8fb0ef2`. Website: `artifacts/candidates/AstatRadon-Website-0.5.0-bounded-local-files-20261214-candidate.zip`, 148,895,264 bytes, SHA-256 `8019162609fd83996ff88ec2d378773fd9985d82ffe8e44af00f5fbbb2fb1a01`. Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-bounded-local-files-20261214-preparation.zip`, 208,958,662 bytes, SHA-256 `7ea36520102a70223c60e79d8633d1bf9ea31cb6a3bbc81a82de7dfc9b777de0`.
- The bundle verifier passed for the matched set: 821 Desktop entries, 37 NuGet packages, 40 Desktop notice/license files; 12 Website chunks reconstruct the Desktop archive exactly; 404 API files, 76 Website files, 8 server packages, and 9 server notices/licenses. No PDBs or server secrets were included (`secretsIncluded=false`).
- The local Release solution build completed with 0 warnings and 0 errors; Desktop Smoke, ServerChecks, all 48 Website/Control Center scripts, public development-disclosure checks (334 text sources), and `git diff --check` passed.
- These archives are prepared locally and recorded for review; no production site, API, database, service, account, or release catalog was changed. Website source did not change in this Desktop hardening update. TPM-backed runtime acceptance, independent MFA key recovery, spoken Narrator confirmation, and explicit final release acceptance remain open.

## Bounded protected local files

- Windows `dotnet run --no-restore --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj -c Release` passed. Added runtime coverage proving oversized Device Trust installation IDs are repaired, oversized protected credentials are removed before DPAPI decryption, and oversized remembered sessions are removed before decryption. Normal Device Trust and session save/load round-trips also passed.
- Device Trust and Login Handoff use bounded streaming reads with a 1 MiB cap; install IDs use a 64-byte cap. One-use handoff cleanup removes a claimed file even when the size bound rejects it.
- Selected-file hashing and metadata use bounded streaming SHA-256; signature inspection reads only the prefix then hashes with the same bound; EXIF and log reads enforce byte ceilings during reading, including if the underlying file grows after selection. Log line counts scan one string without allocating an array of per-line strings, and regex match counts are accumulated iteratively.
- `git diff --check` passed. Website source was not affected; no production Website/API, VPS, account, database, or release catalog was changed.
- GitHub Quality run #437 passed Release build, ServerChecks, and Desktop Smoke but initially failed the public-development-disclosure regression because the public changelog contained a reserved internal term. Removed that term; the exact Website regression passed locally across 334 public text sources. Quality run #438 then passed Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions, and isolated PostgreSQL integration for commit `b2038181071aca07c97564a638b861903d526ae2`.

## VPS capacity update · 2026-12-13 15:13 UTC

- Fingerprint-pinned, read-only SSH reports `MemTotal=1,894,020 kB`, `MemAvailable=1,356,280 kB` (~1.29 GiB), no swap, and 42,570,252,288 bytes available on `/` (~39.7 GiB). The 352 MiB RAM and 1 GiB disk deployment preflight thresholds are met.
- API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=150,044,672` bytes. No production service, file, account, database, or release metadata changed.
- `Test-PublicSiteRelease.ps1` passed all 19 routes and catalog/manifest parity. `/health` and `/api/health` were `ready`; the live catalog remains matched at 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The earlier capacity gate is cleared, but the paired 0.5.0 candidate remains unpublished. TPM-backed runtime acceptance, independent MFA key recovery, spoken Narrator confirmation, and explicit final release acceptance remain outstanding. No deployment or restart was attempted.

## Full regression refresh · 2026-12-13 07:08 UTC

- Read-only public preflight passed all 19 configured routes, both health endpoints (`ready`), the required security headers, and API/Website catalog parity: 149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- All 37 `tests/Website` scripts and all 8 Control Center scripts passed. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` completed with exit code 0.
- The matched release verifier passed: 821 Desktop entries, 37 NuGet packages, 40 Desktop license/notice files, no PDB; 12 Website chunks reconstruct the Desktop archive exactly; server prep matches 398 API files and 74 Website files, contains 8 NuGet packages and 9 license/notice files, and declares `secretsIncluded=false` with no PDB.
- Startup-manifest and third-party notice checks passed. The eight-project Release solution build completed with 0 warnings and 0 errors. `dotnet list package --vulnerable --include-transitive --no-restore` reported no vulnerable packages for any project in the configured NuGet source.
- Public homepage and status were visually reviewed. The homepage had no broken images; the history page correctly labels unsaved days as unknown. The browser's viewport override did not change its 1105 px viewport, so a live narrow-viewport visual check was not completed; the static mobile-layout regression passed as part of the 37 Website tests.
- No source website change, production API/database/account change, or release-catalog switch occurred. No deployment was needed for this verification-only update. The documented publication and owner-acceptance gates remain open.

## Interactive Desktop checks

- Confirmed both displays are active at 1920×1080. Moved the fresh Desktop test window to DISPLAY2 and verified its monitor placement through Windows; the ASTAT Gateway login screen rendered fully without clipping. The window initially occupied the whole display (1920×1080), extending 40 pixels below the work area, and keyboard snap/restore did not change it.
- Signed into the user-provided test account. The application reached the workspace, showed the server role, and loaded the dashboard. No admin controls, community posting, profile edits, lesson submissions, or other data-changing actions were performed.
- Signed out, closed the application, and launched it again. The new launch returned to the empty ASTAT Gateway form, confirming the default non-trusted-device flow does not restore the previous authenticated session.
- The visible login form was also inspected on DISPLAY1 before moving the window. No credentials were left populated after the second launch.
- Rebuilt the launcher and opened the local guest route on DISPLAY2. The Arsenal workspace stayed inside the 1920×1040 work area, had a standard resizable frame, and exposed its navigation and controls to Windows accessibility. No network login or account data changes were made in this guest check.
- Fixed the launcher maximize override so Desktop opens in its saved work-area-clamped size. On DISPLAY2, keyboard resizing succeeded: the window changed from 1920×1040 to 1920×540 and remained within the monitor work area. Mouse-drag automation was inconclusive; the workspace stayed rendered, with lower content available by scrolling.

## Automated and public checks

- All 36 `tests/Website/test-*.cjs` regression scripts passed.
- Desktop Smoke and ServerChecks completed successfully.
- `tests/Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 37 NuGet packages, 40 Desktop license/notice files, 12 Website chunks reconstructing the Desktop package, 70 API files, 74 Website files, 8 server-preparation packages, 9 server notices, no PDBs, and no server secrets in the preparation archive.
- `scripts/Test-PublicSiteRelease.ps1` passed all 19 route/health/catalog checks. The two health endpoints reported `ready`; API and Website manifests matched at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.

## Boundaries and open gates

- This was a verification-only pass. No production website, API, database, release catalog, or account data was changed.
- TPM remains unavailable on this workstation (`TpmPresent=False`, `TpmReady=False`), so hardware-backed Device Trust acceptance cannot be performed here.
- The API rollout/restart remains gated on a fresh VPS capacity check and at least 352 MiB available RAM. This QA pass did not attempt a restart or deployment.
- Windows Narrator speech confirmation, independent MFA key recovery, and final owner acceptance remain open as recorded in `DEVELOPMENT_GOAL.md`.
- Keyboard-based interactive resizing is verified. Mouse-drag resizing remains inconclusive. The launcher fix passed the Desktop Smoke assertion, Release build, and GitHub Actions run #364.

## VPS capacity and public preflight · 2026-12-13 03:25 UTC

- Fingerprint-pinned read-only SSH recheck: `MemTotal=863,320 kB`, `MemAvailable=188,980 kB` (~184.6 MiB), no swap, and 2,270,756,864 bytes available on `/`. API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=209,469,440` bytes. The expected 5 GiB increase is still not reflected; available RAM remains below the 352 MiB release/restart guard. No service, file, database, account, or release metadata changed.
- `scripts/Test-PublicSiteRelease.ps1` passed all 19 route, health, and catalog checks. Both health endpoints were `ready`; the live API catalog and Website manifest still agree at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Windows TPM remains absent (`TpmPresent=False`, `TpmReady=False`). Keep hardware-backed acceptance open. The refreshed API package must not be deployed/restarted until VPS memory clears the guard.
- Rechecked the five specifically approved staging paths under `/srv/astatradon/staging` over fingerprint-pinned SSH. All five (`release-0.4.83-20261130b/c/e/f/g`) are absent; no deletion was needed. The active site and API targets do not reference them. No other paths were changed.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` completed against NuGet.org for all eight solution projects; no vulnerable packages were reported.

## Additional verification · 2026-12-13

- Release solution build: 0 warnings, 0 errors. ServerChecks, Desktop Smoke, all 45 Website/Control Center regression scripts, StartupManifest, and ThirdPartyNotices passed.
- Public preflight passed all 19 routes, health checks, and catalog parity checks. On 11 representative routes, `Cache-Control` and all six security headers were each returned exactly once.
- DISPLAY2 manual check (24-inch, 1920×1080): Academy rendered its nine-course catalog and CTF tasks; System Status showed a current snapshot and all seven components operational. Maximized application navigation worked.
- Test-account login reached Nexus; sign-out explicitly confirmed server-side session revocation. The UI displayed the role label `Admin`; owner should confirm this is intended. No profile, role, content, or lesson data was changed.
- The duplicate-header Nginx change is live. API was not restarted and the public package/catalog was not switched.

## Paired package and VPS recheck · 2026-12-13 03:51 UTC

- Full release-bundle verification passed for the matched Desktop/Website/server-preparation candidates: 821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, and complete package notices/licenses; no PDBs or server secrets.
- VPS currently has 181,280 kB available (~177 MiB), no swap; API, Nginx, and PostgreSQL are active; API has 0 restarts and uses 198,553,600 bytes. Disk `/` has 2,270,441,472 bytes free. The 352 MiB rollout/restart guard is still not met.
- The active Nginx security-header snippet remains at SHA-256 `2b1f3d733fcfc1c044bd2ebcd921c1ff3b31bda7e4aeb0f8695e41d2fa39f158`.

## Fresh full-suite and guest navigation check · 2026-12-13

- Release solution build passed with 0 warnings and 0 errors. ServerChecks and Desktop Smoke completed successfully. All 45 Website and Control Center regression scripts passed.
- Public preflight passed all 19 route, health, and release-catalog checks. Both health endpoints reported `ready`; the live API catalog and Website manifest still match at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- NuGet vulnerability scan completed for all eight solution projects; no vulnerable packages were reported.
- On the 1920×1040 Desktop work area, reviewed Overview, Arsenal, Investigations, Nexus, Forum, and News in guest mode. Local tools and the empty investigations view were accessible; account-backed community pages correctly exposed an ASTAT login gate in the accessibility tree. No lesson, case, message, or account data was changed.
- Production website, API, database, release catalog, and VPS were not changed during this verification. Existing capacity, TPM, independent MFA key recovery, and acceptance gates remain open.

## RDAP IANA special-purpose IPv4 filter · 2026-12-13

- Tightened `PublicRdapHttpHandler` for `192.0.0.0/24`: only `192.0.0.9` and `192.0.0.10`, the two globally reachable exceptions in IANA's registry, are accepted; other addresses in the block are denied. `192.0.2.0/24` remains denied.
- Added negative checks for `.1`, `.8`, `.170`, `.171`, and `.255`, plus positive checks for `.9` and `.10`.
- Full ServerChecks passed, including the RDAP DNS pinning and non-standard-port checks. Release solution build passed with 0 warnings and 0 errors. No public Website/API, VPS, account, or user data changed.
- GitHub Actions Quality run #383 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for commit `8ac6482` (including the source fix in its parent commit `c100a33`).
- Prepared a refreshed self-contained Linux x64 server bundle from the corrected API and the already verified matched Desktop/Website candidates. `tests/Test-ReleaseBundle.ps1` passed with 821 Desktop entries, 12 exact Website chunks, 398 API files, 74 Website files, complete dependency notices, no PDBs, and `secretsIncluded=false`. Server ZIP: 208,932,133 bytes, SHA-256 `0B87E1D08742BAC01A60651556F7ED0D25328A389C0B51ECC0E4B4A88AF10E51`; API assembly SHA-256 `3E7BDFC32E47B35D86C28D6111BFEB830C1B79FAF4D22C448F8A97BDFB67BCD2`.
- The refreshed bundle is local preparation only. No VPS, Website, production API, database, or release catalog was changed.
- Registry reference: [IANA IPv4 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv4-special-registry).

## Signed-in Desktop review and rate-limit correction · 2026-12-13

- Signed into the user-provided test account, reviewed Settings, Academy, and Releases, then signed out. The account returned to the Gateway with blank credential fields. No profile, role, course, lesson, release, or content data was edited. Viewing the login history marks unread events as read when its dialog closes; this affected only the test account's notification state.
- The Releases view and login history both reported HTTP 429. Source review found that the global 30-requests-per-minute limiter ran before static-file handling, so Website HTML/CSS/JavaScript requests consumed API capacity. Moved throttling after static files, raised the default dynamic API limit to 120 requests per minute, retained the stricter per-route authentication limit, and added `Retry-After: 60` to general API throttling responses.
- Added an isolated regression that requests a CSS asset three times with a test API limit of two, confirms all assets return 200, then confirms two dynamic requests pass and the third returns 429 with a 60-second `Retry-After`. ServerChecks and Desktop Smoke passed; Release solution build completed with 0 warnings and 0 errors. GitHub Actions Quality run #374 passed the Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions.
- The signed-in history also showed repeated entries labeled “Unknown device” and older `1.0.0` app versions. No attribution was attempted and no session was revoked. Owner should review account history and revoke unfamiliar sessions if needed.
- The fix is local and is not live yet. Production API was not restarted or deployed because the VPS remains below the recorded 352 MiB available-memory rollout guard. Website, release catalog, database, and account data were not otherwise changed.
- Rebuilt the Linux x64 API publish and a matched local 0.5.0 Desktop/Website/server preparation set. `Test-ReleaseBundle.ps1` passed with 821 Desktop entries, 37 Desktop packages, 12 Website chunks reconstructing the selected Desktop ZIP, 70 API files, 74 Website files, complete license notices, and no server secrets or PDBs. API prep ZIP SHA-256: `34C1CB9D55EBCB62925097BB111669AF3D611744B1764E4CE90E76AE11D8D657`. No production files or release metadata were changed.
- `AccountClient.GetPublicReleasesAsync` now uses the shared API error mapper, so HTTP 429 yields a concise Russian retry message instead of `HttpRequestException` implementation text. Desktop Smoke passed the new 429 regression; the full Release solution build passed with 0 warnings and 0 errors. Refreshed matched candidates with this client fix: Desktop ZIP SHA-256 `0F19F175CF4F92D82AD9889DCCC6BFA6717A9317B93F53CCDCCEED8F536B9059`, Website candidate SHA-256 `EAB0590C4A73CD316ED91A9C56E1C6C21C9A72E05576692EDA92DBA72FEE6F5B`, and Server prep ZIP SHA-256 `8890F6B49536E7EDD0D8E7D1682359F51ABCAFB1DD1AFEA336ED5D14CE02ECA0`. Cross-bundle verification passed again; production was not modified.
- Ran the refreshed 0.5.0 candidate on the 24-inch secondary display in guest mode and opened Updates. The UI verified that the public API catalog and Website manifest agree, showed the public 0.5.0 Beta package, and correctly withheld the download because the selected channel was Stable. GitHub Quality run #377 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for commit `ba2180d5d2cb407341ebb8c17419368f46bff953`. No account login or production write was performed during this candidate UI check.
- After that QA record, GitHub Quality run #378 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for commit `88281e3b8858634b3b2b71a25cf2302389cda92f`. A fresh `pwsh -NoLogo -NoProfile -File scripts/Test-PublicSiteRelease.ps1` also passed all 19 route, health, security-header, and API/Website catalog parity checks; live catalog remains unchanged at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- On the same secondary-display candidate, guest Academy rendered all nine courses and the isolated CTF tasks; the OSINT lesson and knowledge-check choices opened, while Save Progress remained disabled for a guest. No answer was submitted, no XP/progress was saved, and the count remained 0/9. GitHub Quality run #379 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions for commit `f7f8a9902c77b17d4b85072b4e5bc2650b62bb99`.
- Fresh fingerprint-pinned, read-only VPS check after CI #379: `MemTotal=863,320 kB`, `MemAvailable=183,880 kB` (~179.6 MiB), no swap, and 2,270,048,256 bytes free on `/`. API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=199,385,088` bytes. The expected memory increase is not reflected, so the 352 MiB deployment/restart guard still blocks API rollout. GitHub Quality run #380 passed all five build/regression steps for commit `544418bcfa0b09b6352940dcfdda4886ad8e3b66`.

## Accessibility follow-up · 2026-12-13

- On the current Desktop guest Academy, started Windows Narrator. With Tab, the visible focus ring moved from the CTF answer field to Overview, then to Arsenal; Arsenal's tooltip appeared. The automation tree continued reporting the original answer field, while a later capture bound to a different app window showed its sign-in control. Two same-titled Desktop windows were open, so the capture/window binding did not stay aligned and this pass cannot attribute the focus discrepancy to the app.
- This confirms only two keyboard navigation stops. Spoken output was not independently confirmed, and complete keyboard/screen-reader acceptance remains open. No answer, login, profile, or progress was submitted or changed.
- GitHub Actions Quality run #385 passed all checks for `788b2697f9d7f887ba926f9882d52f0f29eefe65`.

## Live refresh · 2026-12-13 05:22 UTC

- Fingerprint-pinned, read-only VPS check: `MemTotal=863,320 kB`, `MemAvailable=183,324 kB` (~179 MiB), no swap; 2,269,896,704 bytes free on `/`. API, Nginx, and PostgreSQL are active; API restart count is 0 and `MemoryCurrent=200,024,064` bytes. The 352 MiB deployment/restart threshold is still not met; no server changes were made.
- `Test-PublicSiteRelease.ps1` passed all 19 site/API routes, health checks, and API/Website release catalog parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- GitHub Quality run #387 passed Release build and regressions for `d26c74e751ab1aa0b0861d8a8b20bd880e186365`.
## Roadmap category validation · 2026-12-13

- Added one shared nine-category catalog for the API, Owner Control Center, Website localization, and Desktop Roadmap view. The Owner editor now uses a required category selector; API writes reject unsupported category values.
- Added regressions for catalog validation, Desktop translation, Owner form options, and website/API asset parity. Full Release solution build passed with 0 warnings and 0 errors; ServerChecks passed (59 checks), Desktop Smoke passed (143 checks), and all 45 Website/Control Center scripts passed. `git diff --check` passed.
- Public read-only review found one existing roadmap item whose category is outside the supported catalog. It remains unchanged in production pending owner review; no production API, Website, VPS, database, or user content was modified.
- Production publishing remains gated because VPS available memory is below the recorded 352 MiB deployment threshold.

## Unsupported legacy Roadmap labels · 2026-12-13

- Public Roadmap cards, the homepage preview, and Desktop now render unsupported legacy categories as «Неизвестная категория». The Owner Control Center continues to show the stored raw value so it can be reviewed and corrected; no stored item was changed. Updated homepage and roadmap script cache keys so browsers fetch the new behavior.
- Website regressions execute both public fallback functions and verify both a supported Russian label and an unsupported legacy value.
- Updated Smoke and Website localization regressions. Release solution build passed with 0 warnings and 0 errors; ServerChecks passed (59 checks), Desktop Smoke passed (143 checks), and all 45 Website/Control Center scripts passed. `git diff --check` passed.
- GitHub Actions Quality run #393 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for checkpoint commit `bc2f8a7`.
- This display safeguard is local and not published to production.
- Built and verified paired Desktop, Website, and Linux API preparation candidates; checksums and entry counts are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`. No production content or release metadata changed.

## Candidate UI and CI verification · 2026-12-13

- Opened matched Desktop candidate `roadmap-category-fallback-20261213r1` on the 24-inch secondary display. Gateway and guest transition succeeded; localized navigation, the Arsenal tool catalog, guest session gate, and footer rendered. No credentials or data were submitted.
- Follow-up on the 24-inch secondary display opened Desktop Roadmap in guest mode and confirmed the live `Tipes` record displays «Неизвестная категория» while preserving its existing status and priority. No login or data change occurred; Smoke regression also covers the fallback.
- GitHub Actions Quality run #396 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions for `9aabfa2`.
- No production API/VPS/database/release metadata changed in this candidate UI check. The later static-only Website deployment is documented below; the VPS memory guard still prevents API rollout.

## Static Roadmap fallback publication · 2026-12-13

- Published Website-only release `/srv/astatradon/releases/site-20261213-roadmap-category-fallback-r1/root`; current root points to it. Rollback: `/srv/astatradon/current.rollback-roadmap-category-fallback-20261213r1` → `/srv/astatradon/releases/site-20261212-support-file-only-r1/root`.
- Verified root-only snapshot `/srv/astatradon/backups/site-roadmap-category-fallback-20261213r1`; 11-file backup SHA256 manifest passed. Nginx syntax passed before and after atomic switch; no service restart.
- Public browser check: unchanged unsupported legacy value `Tipes` renders as «Неизвестная категория» on both Roadmap and homepage preview. `Test-PublicSiteRelease.ps1` passed all 19 route/health/security/catalog parity checks; public API/site release manifest remains 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- API binary/process, PostgreSQL/database, account data and release catalog were untouched; API, Nginx and PostgreSQL remained active. Available VPS memory remained below the 352 MiB guard, so no API rollout/restart was attempted.
- GitHub Quality runs #396 for source commit `9aabfa2`, #397 for documentation commit `82e4b73`, and #399 for UI-verification documentation commit `7a5cf57` passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.

## Full regression and dual-display retest · 2026-12-13

- The Release solution build passed with 0 warnings and 0 errors. ServerChecks, Desktop Smoke, all 37 `tests/Website` scripts, all 8 Control Center scripts, the certificate-routing regression, and `git diff --check` passed.
- Read-only Desktop review found four already-open candidate windows across two 1920×1080 displays. The primary display is at screen origin `(0,0)` and the secondary at `(1920,0)`. On the secondary display, Academy rendered within its 1920×1040 work area. On the primary display, Roadmap rendered the unchanged `Tipes` record as «Неизвестная категория»; System Health loaded and showed all seven components as Operational. No account, lesson, community, or administrative data was submitted or changed.
- Compared system timestamps read-only. The Windows Time service is unavailable on this PC and a `time.windows.com` stripchart measured the Windows clock roughly 3,599 seconds behind that NTP source. The VPS reports UTC and its active Chrony peers agree within milliseconds; the public API's HTTP Date and status snapshot agree with VPS time. This is a local workstation clock synchronization issue, not evidence of an API clock defect. No clock setting or service was changed.
- The read-only public-site preflight passed all 19 route, health, and release-catalog checks. Both health routes returned `ready`; the API catalog and Website manifest match at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- This pass changed no Website source, release package, production service, database, account, or VPS file. The production API restart/deployment gate remains below 352 MiB available RAM; TPM, independent MFA recovery, Narrator speech, and final owner acceptance remain open.

## Candidate bundle, production preflight, and CI refresh · 2026-12-13

- Re-ran the cross-bundle verifier for `roadmap-category-fallback-20261213r1`. It passed: 821 Desktop entries, 37 NuGet packages, 40 notice/license files, no PDB; the 12 Website chunks reconstruct the Desktop archive exactly; the Server prep matches 398 API files, 74 Website files and 9 packages, includes 11 notice/license files, and contains no secrets or PDBs.
- The three archive SHA-256 values match the existing `docs/PRODUCTION_RELEASE_0.5.0.md` record. No package content or release metadata was changed.
- Fresh read-only `Test-PublicSiteRelease.ps1` passed all 19 configured routes, both health endpoints (`ready`), and live API/Website manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- GitHub Actions Quality run #402 completed successfully for checkpoint `27bff4f`. Current display inventory remains DISPLAY1 and DISPLAY2 at 1920×1080; the latest roadmap candidate was observed on DISPLAY1, and the previous dual-display UI record covers the 24-inch DISPLAY2. No production service, API, database, account, or user content changed.
- No Website source changed in this verification pass, so no additional static publication was needed. Production API deployment/restart remains gated below 352 MiB available VPS RAM; TPM, independent MFA recovery, Narrator speech, and final owner acceptance remain open.
- GitHub Actions Quality run #403 passed the Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions for this QA-record commit (`4ab8ebf`).

## Desktop login smoke and full regression · 2026-12-13

- On the secondary display, signed into the owner-provided test account in the Desktop Gateway. Authentication succeeded and the 0.5.0 dashboard loaded with the account's Administrator role; no administrative action or user content was changed. Signed out afterward and confirmed the Gateway returned to its sign-in form. The test account's login history may contain this test sign-in event.
- Captured the candidate windows across both 1920×1080 displays (primary origin `(0,0)`, secondary origin `(1920,0)`). The latest 0.5.0 candidate rendered its System Health page; all seven components displayed Operational. Distinct in-progress candidate windows remain open on both displays; no windows or application data were removed.
- `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj -c Release --no-restore` completed with exit code 0. This includes release-download checks for streaming/progress, no-overwrite behavior, path traversal and redirect rejection, checksum mismatch cleanup, cancellation, and manifest size bounds.
- No source code, Website content, release metadata, production API, database, or VPS files changed in this pass. Production API deployment/restart remains gated below 352 MiB available VPS RAM; TPM, independent MFA recovery, Narrator speech, and final owner acceptance remain open.
- Fresh read-only `Test-PublicSiteRelease.ps1` also passed all 19 public Website/API routes, both health checks (`ready`), security headers, and API/Website release catalog parity: 149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The preflight changed no account or release data.

## Full Release rebuild and regression rerun · 2026-12-13

- `dotnet build AstatRadon.sln -c Release --no-restore` passed for all eight solution projects with 0 warnings and 0 errors.
- All 38 `tests/Website/test-*.cjs` regressions passed, covering localization, page inventory, keyboard focus, mobile layouts, auth/session refresh, MFA, Arsenal action parity, output safety, and support/community flows.
- `AstatRadon.Smoke` completed with exit code 0, including monitor-bounds/window restoration, guarded Desktop navigation, privacy-preserving local backups, evidence handling, expired/revoked sessions, and release-download protections.
- `AstatRadon.ServerChecks` completed with exit code 0. Its isolated checks covered authentication throttling, redirect-safe HTTP clients, session/MFA behavior, access boundaries, and fail-closed degraded mode when PostgreSQL is unavailable; no production database was used.
- Fresh read-only public preflight passed all 19 configured routes, both ready health endpoints, and Website/API release-catalog parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Current screen inventory shows four open Desktop candidates; previous recorded visual checks place candidate windows on both 1920×1080 monitors. No UI action, account/content mutation, production change, or source-code change was made during this rerun. Website publication was not applicable.
- Additional read-only keyboard check on the 1920×1040 secondary monitor: clicking the Gateway email field then pressing Tab moved the visible focus outline successively to Password and “Show password”; the UI automation accessibility snapshot continued to report Email as focused. Treat this as a screen-reader/accessibility verification gap pending Narrator or an independent accessibility inspection, not as proof that assistive technology announces focus incorrectly. No form was submitted.
- Production API restart/deployment remains blocked by the documented available-RAM guard. TPM hardware execution, independent production MFA-key recovery, Narrator speech verification, and owner release acceptance remain open.

## Desktop local-record Russian labels · 2026-12-13

- Audited the current source for visible non-Russian investigation metadata and found that system-generated Case, Research, Entity, and Evidence title prefixes, plus record kind/status/priority in exports, were shown in English.
- Added presentation-only mappings and applied them to investigation cards, entity cards, relationship graph, overview, global search, delete confirmations, export filename, and text report. SQLite titles/keys and search conventions are unchanged; arbitrary user-entered titles pass through unchanged.
- Added Desktop Smoke coverage for all four title prefixes, record kinds, statuses, priorities, unknown values, and use by UI/report rendering. The complete Release build passed with 0 warnings/errors, and Desktop Smoke passed with exit code 0.
- Launched the freshly built Desktop on the primary display and visually confirmed the Russian Gateway, guest Arsenal, and Investigations navigation/content. Opened Investigations in guest mode and confirmed its local-only notice and controls; no note was created and no login was submitted. This build-only change does not alter Website source or API contracts, so no Website publication or server rollout was needed.

## Desktop distribution candidate · 2026-12-13

- Rebuilt the self-contained Windows x64 Desktop candidate from source commit `adefbd588073999f48c5230f913bbbfa93890d44`: `artifacts/AstatRadon-0.5.0-20261213-notes-ru-r1-win-x64.zip` (149,565,264 bytes; SHA-256 `4518fff7fc10417368541c35255c2e466136c72c979814a9d47b2a8bf66110a0`). The packaging script verified the archive contains no PDB symbols.
- Desktop Smoke passed, including the investigation display-label regression; ServerChecks passed in isolated degraded-database mode; all 45 Website/Control Center regressions passed; startup manifest and third-party notice checks passed; `git diff --check` passed.
- GitHub Actions Quality run #404 passed for the source commit above.
- UI review across both displays remains in guest mode. The primary-display investigation page exposes the localized controls and local-only/data-protection notice; no account login or local-note change occurred. Other open test windows remained untouched.
- The change is Desktop-only. Website source and API contracts are unchanged, so there is no corresponding website/API candidate to publish. The production API deployment guard remains closed while available VPS memory is below 352 MiB; no production service or public release metadata changed.

## Matched Desktop, Website, and API preparation · 2026-12-13

- Rebuilt the self-contained Windows x64 Desktop package from `adefbd588073999f48c5230f913bbbfa93890d44`: `artifacts/AstatRadon-0.5.0-20261213-notes-ru-r1-win-x64.zip`, 149,565,264 bytes, SHA-256 `4518fff7fc10417368541c35255c2e466136c72c979814a9d47b2a8bf66110a0`.
- Built a Website candidate whose 12 download chunks reconstruct that exact Desktop archive: `artifacts/AstatRadon-Website-0.5.0-20261213-notes-ru-r1-candidate.zip`, 148,880,540 bytes, SHA-256 `814c89d8e4c98c11b1ea3bb7eb27c0bce32d27d2c8ec7acff50c38839cd4e4ea`.
- Prepared the matched API/Website/NGINX bundle: `artifacts/AstatRadon-Server-Release-0.5.0-20261213-notes-ru-r1-preparation.zip`, 208,913,690 bytes, SHA-256 `ab856521537e8470de596dfb12e8fbc8f8bfb04c67107406eb4c0ad0562682a3`.
- `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 37 Desktop packages, 40 Desktop license/notice files, 12 exact Desktop chunks, 398 API files, 74 Website files, 8 server packages and 9 server license/notice files. The manifest says `secretsIncluded=false`; no PDBs were present.
- Website/Control Center regression suite (45 scripts), ServerChecks, Desktop Smoke, StartupManifest and ThirdPartyNotices passed; GitHub Quality run #404 passed for the source commit. The website candidate carries the new Desktop archive but remains local because production API release-catalog parity would change until the matching API rollout; the VPS RAM and other release gates remain open. No production service, database, release catalog, or website was modified.

## Final read-only release gate recheck · 2026-12-13 06:38 UTC

- Fresh fingerprint-pinned SSH read: `MemAvailable=162,852 kB` (~159 MiB), no swap, root filesystem has 2,259,628,032 bytes free; API/Nginx/PostgreSQL are active and API `NRestarts=0`, `MemoryCurrent=200,679,424` bytes. The 352 MiB deployment/restart threshold is still unmet; no production state was changed.
- Fresh `Test-PublicSiteRelease.ps1` passed all 19 route/health/catalog checks. The current public Website/API manifests still match the old package (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). New paired candidates remain unpublished to preserve that parity.

## Packaged Desktop Gateway on both displays · 2026-12-13 06:45 UTC

- Launched the exact packaged Desktop candidate `20261213-notes-ru-r1`. On DISPLAY1 and DISPLAY2 (both 1920×1080), the unfilled Gateway remained within each monitor's work area.
- On DISPLAY2, visually and through UI Automation verified the Login, Registration, and Recovery modes. Registration exposed username, email, password, password confirmation, strength guidance, terms/privacy acceptance, and the submit control; Recovery exposed email and its send control. Returned to the empty Login form. No credentials were typed and no form was submitted.

## Extended packaged-app and release verification · 2026-12-13 06:50 UTC

- On the packaged 0.5.0 candidate, tested the local URL encoder/decoder and Base64 converter on DISPLAY2; `Astat test!` encoded as `Astat%20test%21` and decoded back, and `hello` encoded as `aGVsbG8=`. Guest Overview and the nine-course Academy/isolated CTF content rendered; Nexus, Forum, News, Achievements, and Profile showed an explicit sign-in gate.
- The owner-designated test account authenticated against the configured official API and was presented as `Admins · Администратор`, consistent with prior QA records. Checked only the overview/navigation, then signed out and verified the Gateway returned with blank credential fields. No privileged page or account/content mutation was performed; normal sign-in/session history events were generated.
- Release solution build succeeded with 0 warnings/errors in an isolated output directory because an already-open Desktop process held the shared build output files. ServerChecks and Desktop Smoke passed; all 45 website regressions (37 `tests/Website` and 8 website-source scripts) passed; StartupManifest, ThirdPartyNotices, `git diff --check`, and the 0.5.0 `Test-ReleaseBundle.ps1` passed.
- Fresh public preflight passed all 19 route, health, security-header, and API/Website catalog-parity checks. Public release metadata remains the previous matched package; no production website, API, release catalog, or database content was changed.
- GitHub Quality run #408 passed for commit `f22dbbf2bedfcc6b90e050213ff94c54cb4b5fb7`. Outstanding gates remain: VPS RAM before API restart/deployment, TPM-capable device validation, independent MFA key recovery, spoken Narrator confirmation, and final owner acceptance.

## Matched 0.5.0 search-bounds candidate · 2026-12-13

Built from source commit `a8bcc5d604dc1fdb4472fadb085d740f2ad166ad` after Desktop and Website search limits were aligned. GitHub Quality run #423 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.

- Desktop portable Windows x64: `artifacts/candidates/AstatRadon-0.5.0-searchbounds-20261213r1-win-x64.zip`; 149,565,523 bytes; SHA-256 `1d53478948512aa1b1b4e9dd260ba6db37e90af5d35619f33156782da56c86a3`.
- Website candidate: `artifacts/candidates/searchbounds-20261213r1/AstatRadon-Website-0.5.0-searchbounds-20261213r1-candidate.zip`; 148,881,043 bytes; SHA-256 `167273041e1bb9a6c3e87e483dcef6b4f4220d061f4475efbbec4e0752df268b`.
- Linux API preparation: `artifacts/AstatRadon-Server-Release-0.5.0-searchbounds-20261213r1-preparation.zip`; 208,977,862 bytes; SHA-256 `4ea48a3198a0db9dd51b4dc2d45fc70bdcffc40522d3a5318fa561deea618149`.
- `Test-ReleaseBundle.ps1` passed: 821 Desktop entries; 12 chunks reconstruct the exact Desktop archive; 413 API and 74 Website files match the release manifest; 9 API NuGet packages and 11 license/notice files are included; no PDBs or secrets are included.
- These are local preparation artifacts only. The public release catalog and API were not switched. TPM runtime acceptance, independent MFA key recovery, spoken Narrator confirmation, and final release acceptance remain open.
## Matched 0.5.0 file-safety candidate · 2026-12-13

Built from source commit `58e7c225ea2c010d384aae2e71a3c1eb057ec173`. GitHub Quality run #435 passed the PostgreSQL integration and Windows Release, ServerChecks, Desktop Smoke, and Website/Control Center regressions. A self-contained Linux x64 API publish was used for the matched candidate. `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 12 Website chunks reconstruct the exact Desktop archive, 404 API files and 76 Website files match the server manifest, 9 API NuGet packages with 11 license/notice files, no PDBs, and `secretsIncluded=false`. The API runtime configuration includes both `Microsoft.NETCore.App` and `Microsoft.AspNetCore.App`; `libcoreclr.so`, `libhostfxr.so`, and `libhostpolicy.so` are included.

- Desktop portable Windows x64: `artifacts/AstatRadon-0.5.0-win-x64-file-safety-20261213.zip`; 149,569,718 bytes; SHA-256 `70F39465CE242C35A56579EBD8D55BFBA77598E9E2062B6185446F623FF4D34C`.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-file-safety-20261213-candidate.zip`; 148,892,327 bytes; SHA-256 `B65A7526CFED46CFC854BE2BAC62A93E7ED5DC10B1288D8D14F91E65789CB85B`.
- Self-contained Linux API/server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-file-safety-20261213-preparation.zip`; 208,980,922 bytes; SHA-256 `FC89DB251616A6CF55E809580AFA53E1567C32CCDA186B90BCBD98AE3988C7D0`. API assembly SHA-256 `863A2535960EE8B64E83CD1FAC577854017E2B2C2F5E450129FDBA2764CF6E01`.
- Production Website, API, database, and release catalog remain unchanged. Required runtime/owner acceptance gates remain in force.

## Matched 0.5.0 overhaul candidate · 2026-12-14

- Built a matched Windows x64 Desktop package, Website download candidate, and self-contained Linux x64 API/server preparation from the current source. `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 37 Desktop packages, 40 license/notice files, 12 Website chunks reconstructing the exact Desktop archive, 407 API files and 78 Website files matching the server manifest, 9 API packages and 11 license/notice files; no PDBs or secrets.
- Desktop package: `artifacts/AstatRadon-0.5.0-overhaul-20261214-r1-win-x64.zip`, 149,580,383 bytes; SHA-256 `AED759C4298044A28F4B33F363D778A8BB41662F4FBDA35389B52F84DD83F674`.
- Website candidate: `artifacts/candidates/overhaul-20261214-r1/AstatRadon-Website-0.5.0-overhaul-20261214-r1-candidate.zip`, 148,903,547 bytes; SHA-256 `1FB0C9929FC89481646A596F907DF292D9DF3800B47D4BFB2177B140E05AB6E8`.
- Linux API/server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261214-r1-preparation.zip`, 208,997,213 bytes; SHA-256 `784BBED99A67DE0B1D5DCF921D84256E11F138E0EB5DE272DCB6181C0E11A0D1`.
- Launched this exact portable package. The startup screen transitioned into ASTAT Gateway; the sign-in fields and controls were present. No credentials were entered during this package check. The window was closed afterward.
- These are local preparation candidates. No production API, Website release catalog, or deployment was changed. TPM hardware validation, independent MFA key recovery, spoken Narrator confirmation, and final owner acceptance remain open.

## Gateway and achievement follow-up · 2026-12-14

- GitHub Quality run #509 passed Release build, server security checks, Desktop Smoke, Website/Control Center regressions, and PostgreSQL community authorization integration for commit `19b102d28108540369c8a415fe65d90852297bca`.
- Reopened the exact portable Desktop candidate and confirmed ASTAT Gateway rendered. Keyboard Tab moved focus through the mode controls and into the sign-in fields; the accessibility snapshot correctly exposed the Russian field names and reported the email field focused. Immediately after subsequent Tab input, the CUA accessibility query intermittently returned unavailable, so this run does not conclusively verify focus reporting or spoken Narrator output. The app closed normally; no credentials were entered.
- Reviewed `AchievementProgression.BuildCatalog`: achievement definitions are generated from server-verified progression metrics, and the catalog rejects fewer than 60 entries or duplicate codes. Server checks inspect catalog completeness and Russian titles; CI #509 passed them.
- Hardware TPM validation, independent MFA key recovery, spoken Narrator confirmation, and final owner acceptance remain open.

## Dual legal-consent registration draft · 2026-12-14

- Desktop and Startup registration now present separate Terms and Privacy consent controls. The API requires both current document versions and records each version and server acceptance time on the account; existing rows remain nullable and are not backfilled with invented consent.
- Added version-matched Russian Terms and Privacy draft pages. Both state prominently that they are unapproved and non-operative, and identify owner decisions still needed before publication.
- Release build passed with zero warnings/errors; ServerChecks passed consent rejection and persistence-contract checks; Desktop Smoke passed the new accessible-consent/link check; Website and Control Center regression scripts passed.
- These legal drafts are not published to the live website. The existing production Website/API/catalog remain unchanged pending owner review and legal approval; the broader 0.5.0 acceptance gates remain open.
- Commit `b243f1ff11a6f62645b3423324237ac39d40383c` is pushed to the working GitHub branch; Quality run #511 passed both Windows release/regression and PostgreSQL community authorization jobs.
- Refreshed matched local candidates from that commit: Desktop `artifacts/candidates/AstatRadon-0.5.0-overhaul-20261214-r2-win-x64.zip` (149,582,225 bytes; SHA-256 `98290D7D62C92A25703C469758DEFC9C9500B8CECA17F8CC3D0CC3F099B307D9`); Website `artifacts/candidates/site-overhaul-20261214-r2/AstatRadon-Website-0.5.0-overhaul-20261214-r2-candidate.zip` (148,911,404 bytes; SHA-256 `1B3412F7941851B1AFCF19135CE5A658628D3BBD2CE4544F9B2BD10F2BCA55A3`); Linux API preparation `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261214-r2-preparation.zip` (209,005,755 bytes; SHA-256 `8A328CACE56223C3A961E9DF6FB4DCA94C3A62502A9E7573FD30FB0BCB51A02D`). Cross-bundle verification passed with 821 Desktop entries, 407 API files, 80 Website files, and no PDBs/secrets.

## Live Website/API preflight · 2026-12-14

- The existing read-only preflight passed its 17 configured URL checks (the older “19” count included the two additional `ready` status lines) and verified live API/Website release-catalog parity: 149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- A separate read-only probe found both `/terms/` and `/privacy/` return HTTP 404. These routes are linked by the new Desktop registration candidate, while the corresponding source pages are explicitly unapproved legal drafts. No draft was published.
- Strengthened the preflight to require both legal routes and their security headers; it now fails closed at `/terms/` HTTP 404. `tests/Website/test-public-release-legal-route-gate.cjs` and `git diff --check` pass. Completing this release gate requires owner-approved legal text and publication of the paired pages; no account, release data, Website content, API service, or database changed in this pass.

## Legal release-gate verification · 2026-12-14

- Strengthened `scripts/Test-PublicSiteRelease.ps1` again: when routes exist, it reads the Terms/Privacy versions accepted by the registration API, requires those exact visible versions, rejects unapproved/non-operative wording, and checks security headers.
- PowerShell parsing passed, the new release-gate regression passed, and all 54 Website/Control Center tool regression scripts passed locally. A fresh public preflight now intentionally stops at `/terms/` HTTP 404, correctly blocking release acceptance until owner-approved pages are available.
- GitHub Quality run #514 passed both PostgreSQL authorization integration and Windows Release build, server security, Desktop Smoke, and Website/Control Center regressions for the initial fail-closed route guard. The stricter legal-version/content checks are in the next pushed checkpoint.
- GitHub Quality run #515 passed both jobs for the stricter legal-version/content gate: PostgreSQL authorization integration; Windows Release build, server security checks, Desktop Smoke, and Website/Control Center regressions.
- No production page, account, API, database, or release metadata changed.
