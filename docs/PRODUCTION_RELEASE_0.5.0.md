## Current-source forum Desktop candidate and live release preflight · 2026-12-15

- Built a fresh portable Windows x64 Desktop package from source commit `37cc6c6b9ebf4f93090fa5ac0dfef0a77c0f7fdf`: `artifacts/AstatRadon-0.5.0-forum-interactions-20261215-win-x64.zip` (149,595,686 bytes; SHA-256 `5CAA30F3A3060C1556DB24BE1917B76C17AFEBB885E7DEC35C38A81C5B0DE5F5`). All 543 Desktop manifest hashes match, and there are no PDB files. It was not opened interactively while screen use is paused.
- PR Quality run `49515496449` passed Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration for the exact source commit.
- Fresh read-only public preflight returned HTTP 200 for all 13 nonlegal pages, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; health was `ready`, and API/Website Beta manifest parity held at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. `/terms/` and `/privacy/` both returned HTTP 404. The website candidate gate was not bypassed; no production files, services, data, or release metadata changed.

## Current-source Desktop candidate · 2026-12-14

- Built the self-contained Windows x64 Desktop package from current source commit `eef4cae3f1c6853a65a39b975a743a140293bd4d`: `artifacts/AstatRadon-0.5.0-overhaul-refresh-20261214-r1-win-x64.zip` (149,588,889 bytes; SHA-256 `D2720EFC3A63B4477A19506D63B13A829B5C87F2B73B0E46803732F2EF7F54E1`).
- The archive contains 818 entries, no PDB files, and a 543-row Desktop SHA-256 manifest; every manifest entry matched the archived file. The packaged launcher `--inspect` exited 0 without starting an account session. The Release build and Desktop Smoke were also covered by passing GitHub Quality run #667 (`49408392387`).
- This is a local Desktop candidate, not a matched release set. The Website candidate builder correctly refuses to package unapproved Terms and Privacy pages. No Website/API production assets, services, data, or release metadata changed.

## VPS capacity and public-site preflight recheck · 2026-12-14

- Fingerprint-pinned SSH was read-only. Host RAM: 1,894,020 kB total, 1,169,936 kB available (~1.12 GiB), no swap; root filesystem free: 40,895,299,584 bytes. API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=188,555,264` bytes. Available RAM exceeds the documented 352 MiB API deployment/restart guard.
- The public preflight returned HTTP 200 for all 13 nonlegal page routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`. Both health endpoints are `ready`; the API catalog and Website download manifest match exactly at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- `/terms/` and `/privacy/` still return HTTP 404. Their source copy remains unapproved, so the complete paired 0.5.0 release remains gated. This recheck changed no production file, service, database, account, or release metadata.

## Public-site preflight blocked by unpublished legal pages · 2026-12-14

- The read-only `scripts/Test-PublicSiteRelease.ps1` run returned HTTP 200 for `/`, `/tools/`, `/intelligence/`, `/forum/`, `/academy/`, `/profile/`, `/achievements/`, `/workspace/`, `/roadmap/`, `/releases/`, `/status/`, `/support/`, and `/control/`. It stopped at `/terms/`, which returned HTTP 404; later checks in that script were not reached in this run.
- The canonical `/terms/` and `/privacy/` source pages are explicitly labeled `ЧЕРНОВИК — НЕ УТВЕРЖДЁН И НЕ ДЕЙСТВУЕТ`. They remain unpublished pending owner approval; the public-site release guard correctly prevents treating the paired candidate as publish-ready.
- This was read-only. No Website, API, database, or VPS changes were made.

## Paired candidate refresh: Desktop public-feed redirect policy · 2026-12-14

- Desktop now uses a shared handler that blocks redirects and cookie persistence for the fixed Certificate Transparency, CISA KEV, and NVD provider URLs. The focused smoke regression verifies the handler policy and all three call sites.
- Desktop archive: `artifacts/AstatRadon-0.5.0-public-feed-redirect-20261214-r1-win-x64.zip` — 149,582,348 bytes; SHA-256 `5C9D1BA4369B60C2504DC9CC2D8D3B9D4D2019017EDD2930A820FCF62EC0079D`.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-public-feed-redirect-20261214-r1-candidate.zip` — 148,911,522 bytes; SHA-256 `76E83C36719663C0C303CE7E14C796DC054C10B308A2F024EDDEE5D46A7DF93E`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-public-feed-redirect-20261214-r1-preparation.zip` — 209,005,909 bytes; SHA-256 `A3C8CA852EEB732D6319726570E8732E0B6F71C535F95B8DBA0C254E626F7607`. The packaged Linux API assembly SHA-256 is `4660B6624CB5C2CF43B4AA35243344710D3ED7B354B42BCC399C141BCE33F740`.
- Both the preparation script and independent `Test-ReleaseBundle.ps1` passed: 821 Desktop entries, 37 Desktop packages/40 notices, 12 Website chunks reconstruct the Desktop archive, 407 API files and 80 Website files, `secretsIncluded=false`, and no PDBs. The packaged launcher `--inspect` exited successfully.
- Local candidate artifacts only. The public website/catalog/API and VPS were not changed. The paired release remains gated on full UI/security acceptance, TPM hardware validation, independent MFA-key recovery, spoken Narrator confirmation, and owner acceptance.

## Direct messages API and Workspace deployment · 2026-12-14

- Published API release `/opt/astatradon/releases/api-20261214-direct-messages-r1`; rollback target `/opt/astatradon/releases/api-0.5.0-cve-count-robustness-20261209r1`. The active server DLL SHA-256 is `07149999dba334ccaa0a120662f0a627b72bbd818d1b9051bf9ef182b9b80498`; public `/health` reports `ready` with the same build hash. Unauthenticated `GET /community/dialogs` returns 401.
- Applied the additive direct-message schema with the production API role after the same candidate migration completed on a restored database clone under that role. The root-only production backup is `/srv/astatradon/backups/api-direct-messages-20261214/astatradon_accounts.dump` (328,811 bytes; SHA-256 `7bfc69ab3aa8807f9813629ca611378b29e8ad94f4f71e6a841cec88f7285bec`). Before and after migration: 2 accounts, 0 legacy Analyst roles, 0 null public IDs/status/session families, 0 profiles missing achievement visibility, 0 academy completions, and 0 XP events. `community_dialogs`, `community_direct_messages`, and its history index exist and are owned by `astatradon_app`.
- Published Workspace assets under `/srv/astatradon/releases/site-20261214-direct-messages-r1/root`; rollback root `/srv/astatradon/releases/site-20261213-community-search-bounds-r1/root`. Root-only snapshot: `/srv/astatradon/backups/site-direct-messages-20261214r1`. Live HTML, JS, and CSS hashes match the verified Website candidate; Workspace and both assets return HTTP 200.
- `nginx -t` passed. The post-deployment public preflight passed all 17 site routes, both ready health endpoints, required security headers, and API/Website package parity. The unchanged Beta Desktop package remains 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- GitHub Quality run #448 (`49181724329`) passed for the API release packaging and chronological-history changes. Commit `3f295b06541b4d060871245c18c820612c2b6875` also fixes the Server bundle to carry the canonical DM JS/CSS assets. The release/catalog package was not replaced; this is an incremental API + Website feature deployment, not final 0.5.0 acceptance.
- `astatradon_app` database credentials were rotated during deployment; the API returned to `ready`. No credential values are stored in this record.
## Direct message authorship candidate · 2026-12-14

- Corrected the private-message history `own` marker and added two-sided PostgreSQL integration checks. GitHub Quality run #445 passed both PostgreSQL community authorization integration and Windows Release/regression checks.
- Refreshed the local paired Website download candidate and self-contained Linux API preparation; bundle verification passed, `secretsIncluded=false`, and no PDB files were included. Exact sizes and SHA-256 values are in `docs/QA_0.5.0_2026-12-13.md`.
- At the time this candidate note was written, it had not been deployed. It was later published on 2026-12-14 as a paired API and Workspace update; see the deployment record above. The public Beta release catalog and download manifest remain unchanged.

# Roadmap category fallback candidate · 2026-12-13

- Built a matched local candidate after the nine-category validation and unknown-category display change. Release bundle verification passed: Desktop has 821 entries, 37 NuGet packages, 40 license/notice files, and no PDB; Website has 12 chunks reconstructing the Desktop archive; Server prep has 398 API files, 74 Website files, 9 API packages, 11 notice/license files, `secretsIncluded=false`, and no PDB.
- Desktop: `artifacts/AstatRadon-0.5.0-win-x64-roadmap-category-fallback-20261213r1.zip` — 149,564,821 bytes; SHA-256 `F64AB519192CF6E1BADB293ECBBF655BF288501976D380F300F97CCD0C397332`.
- Website: `artifacts/candidates/AstatRadon-Website-0.5.0-roadmap-category-fallback-20261213r1-candidate.zip` — 148,879,953 bytes; SHA-256 `A3EB909B93CCE533A7BD3AEA2C45EC288A4E3326282B2F951F59D24DBB2980B7`.
- Server prep: `artifacts/AstatRadon-Server-Release-0.5.0-roadmap-category-fallback-20261213r1-preparation.zip` — 208,937,945 bytes; SHA-256 `D2A24050DCE843D75C4CA2D59670DC0689752BE97344B6D99A516D0511C843A2`. API assembly SHA-256 `4D7C2272A8B5AAE5A54BC57BB90B4DEF2233DC2F60FB38D44DA688F987ACDBA6`.
- These are local preparation artifacts only. Public Website, API, database, release catalog, and VPS remain unchanged; the 352 MiB VPS available-memory gate is still unmet.

# Candidate refresh after profile accessibility patch · 2026-12-12

## Retry-state follow-up · 2026-12-12

- Cleared stale profile save errors when a retry starts and refreshed the Workspace script cache key. The code commit `b8c61195f9716ae71e77610e00e8b332c21be6c8` passed GitHub Actions Quality run #330 and all 35 Website/Control Center regression scripts.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-20261212-profile-status-clear-r1-candidate.zip` (148,877,165 bytes; SHA-256 `79FB23905AC63A39519CCF999EA5342A885FAD859674B1524731DB84441EEFEC`). Server prep: `artifacts/AstatRadon-Server-Release-0.5.0-20261212-profile-status-clear-r1-preparation.zip` (208,926,361 bytes; SHA-256 `EDB1C9E8CB765E831B229C8D2575A54346749B095ED044B8F0C0A585DB314B3B`). Cross-bundle verifier passed: Desktop chunks, API/Website manifests, third-party notices, no PDB, no secret files.
- The public release catalog and Website download manifest remain on their previously matched package; these are local preparation artifacts, and the API binary, database, and account data were not changed.

- Refreshed the Website candidate to include the Workspace profile live-status semantics while keeping the Desktop archive unchanged. Website archive: `artifacts/candidates/AstatRadon-Website-0.5.0-20261212-profile-status-a11y-r1-candidate.zip` (148,877,163 bytes; SHA-256 `B6C93548C292D47A26E7378623FA0FD377B4908E173D67F0DA78EA1E84C28FD5`). Its 12 chunks reconstruct the 149,562,795-byte Desktop archive with SHA-256 `3A4B89953510BEDBE41E01D2FFCDB547A938360E9F8712D83C4FAABD0954FC56`.
- Refreshed Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-20261212-profile-status-a11y-r1-preparation.zip` (208,926,020 bytes; SHA-256 `89E3A4E5ABAD3EAC67C8D5285DBB0716F90A6A2F66C47188270CD7BA948D2D14`). Bundle verifier passed: 398 API files, 74 Website files, 9 API NuGet packages, 11 license/notice files, matching manifests, `secretsIncluded=false`, and no PDB files. Canonical, API-served, Website candidate, and Server candidate Workspace HTML hashes match.
- These are local preparation artifacts. The public release catalog and download manifest remain on their previously matched package; this candidate refresh made no API/database change and did not publish the 0.5.0 package.

## Read-only production recheck · 2026-12-12

- `scripts/Test-PublicSiteRelease.ps1` passed all 17 public routes; `/health` and `/api/health` returned `ready`, and the Website release manifest matched API catalog (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). This was read-only.
- Fingerprint-pinned SSH read-only sample: `MemAvailable=190,772 kB` (~186 MiB), no swap, 2,101,202,944 bytes free on `/`; API/Nginx/PostgreSQL active, API `NRestarts=0`, `MemoryCurrent=191,766,528` bytes. Capacity remains below the 352 MiB deployment/restart guard; no VPS state changed.
- GitHub Actions Quality run #324 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions for documentation commit `5ecae696ef43ef9ec25d3c412dd212ed5b6be74b`. No Website assets changed, so the existing matched public package remains in place.
- API restart/deployment remains gated by VPS memory; full release also awaits TPM-backed validation, independent MFA-key recovery, spoken Narrator confirmation, and final owner acceptance.

## Paired release candidate sync · 2026-12-12

- Corrected `sites/astatradon/src/download/release.json`, which still referenced the older visual-category-width Desktop archive. It now matches the current window-restore Desktop candidate: 149,562,795 bytes, SHA-256 `3A4B89953510BEDBE41E01D2FFCDB547A938360E9F8712D83C4FAABD0954FC56`.
- Rebuilt the Website candidate from canonical source with all 12 download chunks and rebuilt its paired server package using the current RBAC API publish. Cross-bundle verifier passed: Desktop 821 entries/37 NuGet packages/40 notices/no PDB; Website chunks reconstruct the exact Desktop archive; Server prep has 398 API files, 74 Website files, 9 packages, 11 notices, matching manifests, no secrets and no PDB.
- Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-20261212-rbac-assign-r1-candidate.zip`: 148,877,145 bytes, SHA-256 `FEB0028E6210B332A5F64534438F180A05328BB013E28DF42CA4CECD0F701A12`. Server prep `artifacts/AstatRadon-Server-Release-0.5.0-20261212-rbac-assign-r2-preparation.zip`: 208,925,594 bytes, SHA-256 `CC0D2F0E7E5AE957891D9B9FF9A44DEA254F0E4A8CE5385E63B6BD89289E3895`.
- The release-catalog consistency regression passed. The candidate remains local because production API catalog still identifies the older published package and VPS RAM remains below the restart guard; no production files or services changed.

## RBAC role-assignment permission boundary · 2026-12-12

- Prepared a fresh self-contained Linux x64 API publish from the current RBAC source and a paired Server release archive. The bundle verifier passed: 398 API files, 74 Website files, 9 NuGet packages, 11 license/notice files; manifests match, `secretsIncluded=false`, and no PDB files. Archive `artifacts/AstatRadon-Server-Release-0.5.0-20261212-rbac-assign-r1-preparation.zip`: 208,925,050 bytes, SHA-256 `16079157AD5F696C3AF2DFBF290D60DAACF386365688E47FB870BF822E78B7D2`; API assembly SHA-256 `2FE9A2521A7DCDAFB3D5A04326E66D4D1AA6D6837C79F3238403AC81FE347518`. This is a local preparation package; no production host was contacted or changed.
- The role-assignment endpoint now checks the requested role's server-side permission set against the actor's permission set after the existing rank and assignability checks. This prevents a lower-ranked role from granting capabilities the actor does not hold.
- Added an isolated Community API/PostgreSQL regression for `SuperAdministrator` attempting to assign `SecurityOfficer` (`ManageSecurity`); it must return 403 without changing the target account or writing a success audit row.
- The complete Community API/PostgreSQL integration suite passed (exit 0). Release API build passed with 0 warnings/errors; ServerChecks passed; Desktop Smoke passed; all 43 Website/Control Center regression scripts passed.
- Visual QA showed the signed-out Gateway on both connected 1920×1080 monitors, then restored the QA window to its prior display. No sign-in data was submitted. The isolated PostgreSQL test service was stopped afterward.
- The first standard-output full solution build hit file locks from the already-open Desktop app. A full Release solution build then passed from a separate ignored output path with 0 warnings/errors, and Smoke passed from that build. ServerChecks expects the standard source-relative output layout; after one incompatible nested-output attempt, its standard-output rerun passed. The Desktop app was left running.
- GitHub Actions Quality run #318 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions. No production service or website was changed. Do not deploy the API change until the documented VPS memory guard (352 MiB available) and remaining 0.5.0 release gates are satisfied.

# Control Center role-gate static update r2 · 2026-12-09

## Desktop multi-monitor window recovery · 2026-12-11

- Fixed startup restoration so the saved Desktop window size and position are both clamped to the nearest monitor work area. This addresses windows restored partly outside the second display after using a large saved size.
- Added geometry regressions for right/bottom overflow, negative off-screen coordinates, and invalid monitor geometry. Release build passed with 0 warnings and 0 errors; Desktop Smoke passed; ServerChecks passed (the first isolated-output invocation used a path layout incompatible with its source lookup, then the standard build output passed).
- Launched the isolated candidate on DISPLAY2 (screenshot origin 1927,0; 1906×1033) and confirmed the signed-out Gateway fits on screen. No credentials were entered and no production services or data were changed.
- Ran the candidate on DISPLAY1 (origin 7,0) and DISPLAY2, then moved it back to DISPLAY2. Portable Desktop candidate: `artifacts/AstatRadon-0.5.0-win-x64-windowrestore-r1.zip` (149,562,795 bytes; SHA-256 `3A4B89953510BEDBE41E01D2FFCDB547A938360E9F8712D83C4FAABD0954FC56`). Matching Website-download candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-windowrestore-r1-candidate.zip` (148,877,145 bytes; SHA-256 `692B751384CF82CA006B24F178A8710B2C56ED4944C5F2D78D959E940A73354A`). These are local candidates only; the public catalog/site were not switched.
- GitHub Actions Quality run #312 passed the Release build, server security checks, Desktop Smoke, and Website/Control Center regressions for commit `481a164f84b74e37078f2c882ce968dd38095f20`.
- Reconstructed the Desktop archive from the 12 Website chunks in memory and verified the exact size/SHA-256 against both download manifest and archive; inspected all 821 ZIP entries and found no PDB files.
- Release-bundle verifier passed: Desktop (821 entries, no PDB), Website (12 chunks matching archive SHA-256), and Server preparation (70 API files, 74 Website files, manifests match, `secretsIncluded=false`, no PDB). Server preparation archive: `artifacts/AstatRadon-Server-Release-0.5.0-windowrestore-r1-preparation.zip` (SHA-256 `72DD93E68F92CE0232862309FE2043B886DB7FA5D37C8A6C2E372E7FE6782B88`). It used the prior verified API output because no API source changed since its source revision; production was not contacted.
- Keyboard Tab traversal visibly reached Gateway's API setup, login selector, email/password fields, password visibility toggle, login, confirmation resend, guest entry, and reduced-motion control on DISPLAY2 without submitting anything. Narrator spoken output remains unverified.
- Added a second Smoke assertion that protects the startup wiring (`ResolvePixelPosition` → `MoveAndResize` using the selected work area), not just the geometry helper. A fresh isolated Release solution build passed with 0 warnings/errors, and Smoke passed with both geometry and integration guards.
- GitHub Actions Quality run #316 passed the latest source commit `b640996935f2489a745c5e9fb9dcf6ec9e76882e`: Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions.

## Server/Desktop verification · 2026-12-10 19:44 UTC

- Local Release runs of `AstatRadon.ServerChecks` and `AstatRadon.Smoke` passed. GitHub Actions Quality checks run 148 also passed Release build and all server, Desktop, and Website/Control Center regression steps.
- These checks used local/in-process or isolated test data. No production service, account, database, or release catalog was changed.
- Deployment remains gated by the latest available-memory sample (171 MiB at 19:31 UTC; guard is 352 MiB) and outstanding hardware/security/owner acceptance.

## Verification recheck · 2026-12-10 19:39 UTC

- GitHub Actions Quality checks run 147 passed for the documentation checkpoint commit; Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions all completed successfully.
- All 38 Website/Control Center regression scripts passed locally. The read-only public preflight passed 17 routes, `/health` and `/api/health` at `ready`, and exact API catalog/Website manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Two 1920×1080 monitors were inventoried; the production Website was reviewed on DISPLAY1 and Desktop candidate windows were present on both. Keyboard traversal and Narrator acceptance remain open.
- No production files or services changed. API publication/restart remains gated: the latest pinned VPS sample at 19:31 UTC had 171 MiB available RAM against a 352 MiB guard. The local candidate is still distinct from the published release.

## Production recovery and release gate · 2026-12-10 19:31 UTC

- Fresh read-only preflight: all 17 public routes returned HTTP 200; `/health` and `/api/health` are `ready`; the published API catalog and Website manifest agree on Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Fingerprint-pinned SSH found API, Nginx, and PostgreSQL active, 175,556 kB available RAM (~171 MiB), no swap, and 2,725,236,736 bytes available on `/`. This is below the 352 MiB deployment/restart guard; no restart or deployment is authorized by this preflight.
- The latest local paired candidate remains unpublished: Desktop `artifacts/AstatRadon-0.5.0-gateway-status-node24-20261210r1-win-x64.zip`, 149,557,465 bytes, SHA-256 `B5D9E5F83B7AD4615461E0210C31C6FA81EB44BFB1151237C2AC045F7BE7E25`; its Website chunks and server preparation bundle passed `Test-ReleaseBundle.ps1`. It differs from the currently published package and manifest.
- No production website assets, API files, release metadata, database records, or account data changed in this recheck. TPM runtime, independent MFA key recovery, authenticated Member UI/accessibility, and final owner acceptance remain open.
## Paired 0.5.0 candidate r2 · trusted-device recovery · 2026-12-10

- Desktop now clears the in-memory session and stale local trust data if saving a rotated trusted-device token fails after server login, then best-effort revokes that login's refresh token. A Windows integration regression forces this exact storage failure.
- Windows UI review reached the authenticated overview through ASTAT Gateway, then returned to the blank login form after sign-out. The compact-height Gateway view scrolls to the remaining controls; trusted-device enrollment was not attempted.
- Desktop archive: `artifacts/AstatRadon-0.5.0-win-x64-overhaul-r2-trust-failure.zip` (149,558,044 bytes; SHA-256 `A9E165145455461E0145995B426324CA9EAA150DD6F0049F1E354B3594A2EBD8`). Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-20261210-trustfail-r1-candidate.zip` (148,870,147 bytes; SHA-256 `AFD2DBD0745661499AC13294261FF0079EBDE1A72FEBA614F2D0EDC96BE17450`). Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-20261210-trustfail-r1-preparation.zip` (158,958,412 bytes; SHA-256 `49975403302735A59F905F4B6139C214FEE6A5BCD14D3775DE9144A48B2E8778`). The API binary is unchanged from the previously verified preparation; the package rebinds the updated Website and Desktop manifests.
- Release bundle verification passed: 821 Desktop entries without PDBs, 12 Website chunks with the exact Desktop hash, 70 API files, 74 Website files, 9 API packages and 11 license/notice files; `secretsIncluded=false`. `dotnet build AstatRadon.sln -c Release --no-restore`, ServerChecks, Smoke, and all Website `.cjs` checks passed. Current API/Website release catalog and the earlier production OOM remain separate rollout gates; no production files or release manifests were changed.

## Paired 0.5.0 candidate r1 · 2026-12-10

- Built from the current `codex/astatradon-investigations-layout-20261204` source after the public-status snapshot optimization. Desktop archive: `artifacts/AstatRadon-0.5.0-win-x64-overhaul-r1.zip` (149,557,786 bytes; SHA-256 `8B00016B47CA144A968B66F2A645BD61D719B8135EFCAEA9A5FF922A2F3E22D8`). Website candidate: `artifacts/AstatRadon-Website-0.5.0-overhaul-20261210-r1-candidate.zip` (SHA-256 `0C22B139E1E4FA2DE4B2AA53102A57FED7D31351BC1BE6A46F656C268AF3AE79`). Server preparation archive: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261210-r1-preparation.zip` (SHA-256 `79BCF74A6098686574F7FA673F5CB2471134AA0412B6D1D572F33388E59880B9`).
- Desktop package, 12 Website chunks, and server preparation manifest passed `tests/Test-ReleaseBundle.ps1`. It verified matching package sizes and hashes, 821 Desktop entries with no PDB, 37 Desktop and 9 API NuGet license inventories, 74 Website files, and `secretsIncluded=false`. All candidate artifacts were built on drive A:; no installer target exists.
- `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings/errors. `AstatRadon.ServerChecks`, `AstatRadon.Smoke`, and all Website `.cjs` checks passed. The new health regression confirms repeat requests reuse the same 30-second snapshot and only make two upstream requests total.
- Initial read-only preflight returned HTTP 502 from `/health` and `/api/releases`. Kernel logs identify a global OOM while `unattended-upgr` requested memory; the kernel killed the API process at about 95 MiB anonymous RSS. At 18:07 UTC the existing API release was started again (no candidate switch); its process remained active at 18:08 with 133.6 MiB current / 146.8 MiB peak under its 300 MiB limit. HTTPS `/health`, `/api/health`, `/api/releases`, `/download/release.json`, and `/status/health` then returned HTTP 200; API reports `ready`, and public health reports API, Authentication, Community, and Database Operational. The public preflight passed and confirms the live API catalog and Website manifest still match the older 149,011,451-byte package (SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`), not this candidate. No release artifact, catalog entry, or manifest was changed, and no credentials or destructive database operation were used. Keep this candidate unpublished until isolated production-shaped API verification and owner release acceptance are complete.
- Signed-in cross-role UI review, TPM hardware verification, and independent MFA-key recovery remain open. No account credentials were used in this verification.

## Packaging format scope · 2026-12-09

- The repository supports a portable Windows x64 ZIP through `scripts/Build-PortableRelease.ps1`. No MSI/MSIX, WiX, Inno Setup, or other installer project/build target is present, so an installer is not currently a supported deliverable. The portable archive is the prepared package format; do not imply that it installs or auto-updates itself.

- Final active site root: `/srv/astatradon/releases/site-20261209-role-gate-r2/root`; rollback link `/srv/astatradon/current.rollback-role-gate-20261209r2` targets the prior known-good `site-20261209-safe-map-dom-r1/root`. r2 replaced the first role-gate root after review detected stale precompressed HTML variants.
- Root-only snapshot `/srv/astatradon/backups/site-role-gate-20261209r2` protects the previous six Control Center files and passed SHA-256 checks; mode 700. Live HTML `FA815DA2E05E30C677AB4A01B22BF074726DDFD0086B1456B8BC6D09DD138932`; HTML gzip `DD3729269F47202F5270EE775AE690021548A661B8666611D38E59B907E398A0`; HTML Brotli `A4B361AC91E4900C169DE23F5C65F0A0418B705327797CB5B7248F923477CBC1`; JS `49826363A36ABB053897A5B2DC30E6425CB6B1FBEE5200A968CF4281EB1901FD`; JS gzip `727AEE4A32E77A5FD52C77BBCEDE596CCB2CF74F03BD6FE736AED668D9197B84`; JS Brotli `44EADB579B06D058549916329EE5EB5964B7666F2FAD7790260BD4F124770DBB`.
- Negotiated gzip `/control/` decoded byte-for-byte to candidate HTML; live versioned JS matches candidate. Routes `/control/`, `/api/health`, `/api/releases`, `/download/release.json` returned HTTP 200; API is ready and Nginx/API/PostgreSQL are active. Website manifest and API catalog hashes remain `A14B51620B54C2A2C6CD8C250485292797433C803E576470C0B70BB059271CAE` and `F44B30992BB471E4EADB4F09C80BD0F8C8AFFB96DBFC8FD7DCF3EA5A38D174A6`. All 35 Website/tool checks pass; implementation and deployment evidence commits are pushed.
- Full paired 0.5.0 Desktop release is still unpublished. Signed-in cross-role UI review, TPM hardware verification, independent MFA key recovery, and owner release acceptance remain open.

# Control Center role-gate static update · 2026-12-09

- This r1 static root was superseded by r2 after post-publish review found stale precompressed HTML variants. The active root and final evidence are in the r2 entry above.

- The Website Control Center shell now remains hidden until server-computed capabilities have been applied. Missing/non-boolean Newsroom, Academy, and Support grants fail closed. No API binary, database/account data, release catalog, or Desktop package changed.
- Published Website root `/srv/astatradon/releases/site-20261209-role-gate-r1/root`; rollback target `/srv/astatradon/current.rollback-role-gate-20261209` points to `site-20261209-safe-map-dom-r1/root`. Root-only pre-switch snapshot `/srv/astatradon/backups/site-role-gate-20261209r1` has a passing four-file SHA-256 manifest. Live HTML `FA815DA2E05E30C677AB4A01B22BF074726DDFD0086B1456B8BC6D09DD138932`; JavaScript `49826363A36ABB053897A5B2DC30E6425CB6B1FBEE5200A968CF4281EB1901FD`; gzip `727AEE4A32E77A5FD52C77BBCEDE596CCB2CF74F03BD6FE736AED668D9197B84`; Brotli `44EADB579B06D058549916329EE5EB5964B7666F2FAD7790260BD4F124770DBB`.
- `/control/`, versioned Control Center script, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; API health is `ready`, Nginx/API/PostgreSQL are active, and catalog/manifest hashes remain `F44B30992BB471E4EADB4F09C80BD0F8C8AFFB96DBFC8FD7DCF3EA5A38D174A6` and `A14B51620B54C2A2C6CD8C250485292797433C803E576470C0B70BB059271CAE`. All 35 Website and Website-tool regressions passed. Implementation commit `cbc9c12` is on the working branch.
- Full paired 0.5.0 Desktop release is still unpublished. Signed-in cross-role UI review, TPM hardware verification, independent MFA key recovery, and owner release acceptance remain open.

# Owner release editor production update · 2026-12-07

- Published the tested Linux API and compatible Control Center UI as a small delta, without changing the public Desktop package or release manifest. API build hash: `113C46ED3BF2D04777F744A966CB61B0303BB8584E03A8B3D58F5C5173B2C07E`.
- Active site: `/srv/astatradon/releases/site-20261207-owner-release-edit-r1/root`; active API: `/opt/astatradon/releases/api-20261207-owner-release-edit-r1`. Rollback symlinks point to the exact prior roots: `/srv/astatradon/releases/site-20261207-release-copy-clean-r1/root` and `/opt/astatradon/releases/api-20261207-sql-hardening-r1`.
- Root-only database backup: `/srv/astatradon/backups/owner-release-edit-20261207/astatradon_accounts.dump`, SHA-256 `afca2806dc3718d23f9e8961f11b7b2e27457d08231ed48ab1d9dceb06b5d7d8`. The custom archive list and backup checksum manifest verified; no database migration ran.
- Source change `cc9d939` (Control Center compression generator and regression) was pushed to `origin/codex/astatradon-investigations-layout-20261204`. Deployed Website candidate r2: 148,861,029 bytes, SHA-256 `4DCCCE442AA7348FE44CCD14F3678EF89F27881F0FBA708EFBDBD6C5446371DB`; paired server prep r3: 158,901,994 bytes, SHA-256 `6B95191020E24A10A8AC3461BD7D50D67285F75F68AB741AD9EB2DB1211334C0`. The full Desktop candidate remains local.
- Post-switch HTTP checks passed for `/`, `/control/`, `/api/health`, `/api/releases`, and `/download/release.json`; health returned `ready` with the candidate build hash. A gzip request for `/control/` decoded byte-for-byte to its HTML source. The API catalog and Website download-manifest hashes exactly matched their pre-switch snapshots, and all 74 website files are present in the new site root.
- The deployed Control Center script SHA-256 matches the candidate. An unauthenticated PUT to the new Owner release-update route returned HTTP 401; the Control Center response retains HSTS, CSP, `nosniff`, frame denial, and `no-referrer` headers.
- The API returned one transient 502 while systemd restarted it; readiness recovered and every post-switch route check returned HTTP 200. Screen review is deferred until the user returns. This is a site/API delta only, not the full Desktop release.

# Control Center compressed HTML consistency · 2026-12-07

- The compression generator now synchronizes and verifies gzip/Brotli variants for both Control Center JavaScript and HTML. Website regression checks decompress both HTML variants and compare them byte-for-byte with the canonical API-served page.
- Targeted Website regression, Release solution build (0 warnings/errors), ServerChecks, and Desktop Smoke passed. This correction was deployed as part of the Owner release editor update above; public download catalog and Desktop package remain unchanged.

## Paired candidate preparation r5 · 2026-12-07

- Перенёс оставшиеся встроенные цвета Desktop в именованные токены без изменения значений и добавил Smoke guard против прямых цветовых литералов в `MainWindow` brushes.
- Portable Windows x64 Desktop: `artifacts/AstatRadon-0.5.0-overhaul-20261207-r3-win-x64.zip` (149,550,256 байт; SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`). Smoke проверяет 821 запись пакета; PDB нет.
- Paired Website r4: `artifacts/candidates/AstatRadon-Website-0.5.0-overhaul-20261207-r4-candidate.zip` (148,847,475 байт; SHA-256 `40F84D4A1BE4FBFC8AF1A86A84799023FB628F9A4BD8FD4FCA4CEB2017E8A94B`). Все 12 частей восстановлены в Desktop archive с совпадающими размером и SHA-256.
- Server preparation r5: `artifacts/AstatRadon-Server-Release-0.5.0-paired-20261207-r5-preparation.zip` (208,777,118 байт; SHA-256 `8680E93E00DB98AB16F67314CDFED1825986FE292B628AB76807CCACE0B998A2`). Manifest сверил 396 API, 72 Website и 9 сторонних notice/license файлов; `secretsIncluded=false`, PDB отсутствуют. Использует API r4; схема БД не менялась.
- Release build: 0 warnings, 0 errors; Desktop Smoke, ServerChecks, Website regressions 24/24, JS syntax 23/23, and release-bundle verifier passed. The full paired release was not published. Website/API release-catalog reconciliation, VPS capacity, Desktop visual review, independent MFA key recovery, TPM-backed runtime checks, and full owner release acceptance remain open.

## Production recheck after r5 · 2026-12-07

- Read-only SSH check confirmed API, Nginx, and PostgreSQL are active; public `/api/health` is `ready` with API build hash `2D8DBC7E0B3CA2FD71B6BFF57E4EBFEC7A5CF939623A2F4D1A57086AD4D0C6B5`.
- The live API catalog and Website download manifest remain aligned on Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Root filesystem has 138,911,744 bytes available, 10,638,512 bytes less than the r3 Desktop archive, before staging or rollback overhead. The paired candidate was not deployed and production state was not modified.
- Compared all 59 non-download Website files in the active root against the r4 Website candidate; paths and SHA-256 values match exactly. Only the download package parts/manifest differ, so no Website code deployment is needed for this Desktop-only token refactor.
- Read-only inventory found two old temporary artifacts outside active or rollback release roots: `/tmp/astatradon-community-api` (120,033,280 allocated bytes; files dated 2026-11-29) and `/tmp/astatradon-portable-download` (104,747,008 allocated bytes; contains the 0.1.6 archive dated 2026-11-29). No process or open-file reference used either directory during the check. They were preserved because previous deletion approval did not name these paths; together they would free 224,780,288 bytes if the owner approves.

## Production API SQL hardening deployment · 2026-12-07

- Deployed the tested Linux API r4 to `/opt/astatradon/releases/api-20261207-sql-hardening-r1`; only `AstatRadon.Core.dll` and `AstatRadon.Server.dll` differ from the prior API release. The other release files were hard-linked from `/opt/astatradon/releases/api-20261206-support-priority-r1`; the prior release remains intact and `/opt/astatradon/current.rollback-sql-hardening-20261207` points to it.
- After switching `/opt/astatradon/current`, systemd restarted successfully. `/api/health` returned `ready` with build hash `2D8DBC7E0B3CA2FD71B6BFF57E4EBFEC7A5CF939623A2F4D1A57086AD4D0C6B5`; `/`, `/workspace/`, `/api/releases`, and `/download/release.json` returned HTTP 200. API, Nginx, and PostgreSQL are active.
- The public API catalog and Website release manifest still match on Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. No Website assets, public release metadata, database schema, or account data changed.
- `/` has 139,259,904 bytes free, below the 149,549,406-byte Desktop candidate archive; full Website/Desktop package publication remains deferred. The live API correction is deployed with a retained rollback target. GUI acceptance and remaining production release gates remain open.

## Paired candidate preparation r4 · 2026-12-07

- Extended SQL hardening to the authenticated Rank leaderboard: removed the interpolated source predicate and replaced it with a static query bound to validated period and direction values. The ServerChecks guard now also catches interpolated SQL first assigned to an `sql` variable.
- ServerChecks and the full Release solution build passed with 0 warnings and 0 errors. The complete Community API/PostgreSQL suite passed on a fresh isolated copy of the PostgreSQL 16 test cluster; its seasonal and per-direction XP leaderboard cases passed. The test API exited and the isolated clone was stopped; the source test cluster and production were not used or changed.
- API Linux x64 build: `artifacts/api-overhaul-20261207-r4/AstatRadon.Server.dll` SHA-256 `2D8DBC7E0B3CA2FD71B6BFF57E4EBFEC7A5CF939623A2F4D1A57086AD4D0C6B5`.
- Server preparation r4: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261207-r4-preparation.zip` (208,800,710 bytes; SHA-256 `AEF8287DF1BE36D318F8571427CD2F518484DE070079A4EC29526B6828B13FA2`). It binds the unchanged Desktop r2 and Website r3 candidates to the rebuilt API; package verification passed for all 396 API and 72 Website files, 9 API NuGet dependencies and 11 notice/license files, with no secrets or PDBs.
- Production remains unchanged; capacity, public release-catalog reconciliation, visual review, independent MFA key recovery, TPM-backed runtime checks, and owner release acceptance remain open.

## Paired candidate preparation r3 · 2026-12-07

- Hardened the Owner moderation API by replacing the action-derived SQL column with two static parameterized statements for suspension and mute. ServerChecks now rejects interpolated SQL command text anywhere under `src/AstatRadon.Server`.
- ServerChecks passed, the full Release solution build completed with 0 warnings and 0 errors, and `git diff --check` passed.
- Desktop remains the unchanged r2 portable candidate: `artifacts/AstatRadon-0.5.0-overhaul-20261207-r2-win-x64.zip` (149,549,406 bytes; SHA-256 `96054702F1F4E5FFECD4538A4E363DDBDCE536CECBC22214479BB2B0AB9B2B27`). Website candidate r3: `artifacts/candidates/AstatRadon-Website-0.5.0-overhaul-20261207-r3-candidate.zip` (148,846,194 bytes; SHA-256 `5B43FA44706CB861BC4E751A44498CEB726B2A5F62CA9130A2D1D360C1A0BDE1`). Server preparation r3: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261207-r3-preparation.zip` (208,799,837 bytes; SHA-256 `E523BA754D8ADE52E7A165A9ACE227A6CA8A1C5593E4AF8B3550356F98492375`). It binds the Desktop and Website manifests, verifies 396 API and 72 Website files plus notices for 9 API dependencies, declares `secretsIncluded=false`, and contains no PDB files. API DLL SHA-256: `A9C94A355AD9CAFB6C66DDC97815B9D5580DC214CF187DC5896C094B4DFAC177`.
- The bundle preparation verifier passed for Desktop, all 12 Website chunks, and each server payload hash. Production remains unchanged: publishing is still gated by storage capacity, live release-catalog reconciliation, and deferred visual/owner acceptance. No production service or user data was changed.

## Paired candidate preparation r43-current-20261206 · 2026-12-06

- Built Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r43-current-20261206-candidate.zip` (148,557,194 bytes; SHA-256 `E7FAF78D7CCE3342D2F3A81DFA28868038CD1E625352B474F171AFAAB90F9EAA`) from the maintained current Website source. Its release manifest names the support-priority-r1 Desktop archive and all 12 download chunks reconstruct that exact 149,063,069-byte archive (SHA-256 `8AE79A53F7D428A8F813E2FB7BB20AECCCD6AB382B3C88868BBE2140B17423AE`).
- Built server preparation `artifacts/AstatRadon-Server-Release-0.5.0-r43-current-20261206-preparation.zip` (158,483,360 bytes; SHA-256 `F2B95C890E5E2E0A88763F86A6448ACAAC53CDE32940C926FA53B7E790A8DA10`). The manifest binds both archives and the API build (`80C3C7CAA9CCAAB7AE1AF5A5B85C3EBD8534E0CA86DB8083B40307959ED61A4F`), lists 69 API and 72 Website files, declares `secretsIncluded=false`, and the archive contains no PDB files.
- This refresh corrects the former r42 Website candidate, which did not include the latest maintained Website source. Preparation remains local and undeployed; public catalog and production services were not changed. Visual, security-recovery, and owner release gates remain open.
- Read-only HTTPS reconciliation returned HTTP 200 for `/`, `/workspace/workspace.js`, `/localization/ru-RU.js`, `/control/control.js`, `/api/health`, `/api/releases`, and `/download/release.json`; the three live JavaScript SHA-256 values match canonical source and API health is `ready`. The live API catalog and Website manifest still agree on Beta r10e, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`, which differs from this local candidate. Do not publish the r43 candidate as the public download until the API release catalog and Website manifest are deliberately reconciled.

## Desktop candidate support-priority-r1 · 2026-12-06

- Локальный portable Desktop архив `artifacts/AstatRadon-0.5.0-support-priority-r1-win-x64.zip`: 149,063,069 байт, SHA-256 `8AE79A53F7D428A8F813E2FB7BB20AECCCD6AB382B3C88868BBE2140B17423AE`. Все 543 записи payload-манифеста проверены без несовпадений; PDB-файлов нет.
- Архив остаётся кандидатом. Пользователь попросил не использовать экран до отдельного сигнала; GUI-проверка ASTAT Gateway и публичное обновление Desktop-каталога отложены. Сборка не меняла production Website/API и release metadata; отдельная нижеописанная проверка входа создала ожидаемую запись в login history тестового аккаунта.

## Тест сессии разрешённого тестового аккаунта · 2026-12-06

- Через live API проверены login (200), чтение профиля (200), logout (204) и запрет повторного refresh после выхода (401). Сервер записал событие входа; пароль и профиль не попали в отчёт, изменения профиля не выполнялись.
- Экран/UI не использовался. Desktop Gateway и полная release-приёмка остаются непроверенными.

## Workspace dashboard notifications · 2026-12-05

- Added an independently configurable login-notifications widget to Desktop Overview. It shows the unread successful-login count, opens the existing account-scoped login history, and explains guest/disabled-auto-refresh states.
- Desktop Smoke passed, and Release Desktop build succeeded with 0 warnings/errors. Portable Desktop r27: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r27-workspace-notifications-win-x64.zip` (149,048,727 bytes; SHA-256 `D3CA6918169C03EB9BB80594A02097047A5962055B444DD1753EB98A64E42762`). Paired Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r27-workspace-notifications-candidate.zip` (SHA-256 `CE578CCB5D433CF6A0A78E302112F932953633909B4026C4EF9C0AE1912BA8BC`); 12 parts independently verified.
- Production was not switched. API is ready; API Release Catalog remains Beta 0.4.83 while the public package manifest remains 0.5.0 r10e. The VPS has 118,222,848 bytes free and no separate volume; the new package is 149,048,727 bytes. The authenticated dashboard remains unreviewed because the current app window is at Gateway and no credentials were entered.
## Workspace dashboard release status · 2026-12-05

- Desktop Overview now includes independently configurable local investigations/cases, Arsenal recent/favorites, account, rank/progress, awards, news, forum, release status, and API status widgets. Preferences are saved locally; missing settings default to all visible. The release widget checks the public API Stable catalogue and clearly distinguishes no Stable release, no newer Stable release, an available version, and a failed lookup.
- Desktop Smoke passed and the Desktop Release build completed with 0 warnings/errors. Desktop archive `artifacts/AstatRadon-0.5.0-overhaul-20261205-r26-workspace-dashboard-win-x64.zip`: 149,048,333 bytes; SHA-256 `0956CC596F98B466F07AC0D50DB5BBC48A001D2E9D9801EAE0C1621DF9F103C1`. Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r26-workspace-dashboard-candidate.zip`: SHA-256 `AF8748BC4525989CFF14EA4E830FC9FEB94ACE39EB6468B22CEF3C2B1013AEB7`; all 12 download parts were independently verified against the package manifest.
- Production site was not switched: live API is ready, but API `/releases` still advertises Beta 0.4.83 while `/download/release.json` advertises 0.5.0 r10e. VPS root free space is 118,222,848 bytes, less than the new package. No production files or data were changed.
## Configurable Desktop Workspace widgets · 2026-12-05

- Overview now has a “Настроить виджеты” dialog for local investigation count, account prompt, rank/progress, recent achievements, news, forum topics, and API status. Preferences persist locally under `ui:overview-widgets`; missing, invalid, or unreadable preferences default to all widgets visible. No server or account data changes.
- Desktop Smoke passed, including a regression guard for the widget dialog and local setting persistence. Desktop Release build succeeded with 0 warnings and 0 errors.
- The website source code did not change, but a paired website candidate was generated with a release manifest and 12 download parts for the new Desktop archive. Desktop archive `artifacts/AstatRadon-0.5.0-overhaul-20261205-r23-workspace-widgets-win-x64.zip`: 149,046,246 bytes, SHA-256 `578DE5408B2F223AF79F64FEA4A02D0311FEC3A5BDC8D914251B8D4D4FBB9071`. Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r23-workspace-widgets-candidate.zip`: SHA-256 `B86181CB8D0177141A5C997D331524E93EC46AB9DC251C284A124B19CD7D844B`; all 12 parts are packaged for the exact archive.
# AstatRadon 0.5.0 Beta candidate

## Verification continuation · 2026-12-12

- The RBAC source change is commit `e44a9b1398fc1144bb4a482596c22c4351088f8b`; GitHub Actions Quality run #320 passed.
- Local Website and Control Center regressions passed 43/43. Public read-only checks returned HTTP 200 for the home page, Workspace, Status, Control Center, both health routes, and the API release catalog. The published Beta 0.5.0 manifest and API catalog agree on the 149,011,451-byte archive and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Three open Desktop windows were visually inspected across the two 1920×1080 monitors; Gateway fields were empty and no credentials were entered. The official live website and its release catalog were not modified.
- Fingerprint-pinned read-only SSH on 2026-12-12 found 863,320 kB total RAM and 185,680 kB available (~181 MiB), 2,101,600,256 bytes free on `/`, API/Nginx/PostgreSQL active, API restart count 0, and API memory current 193,335,296 bytes. The five specifically approved staging paths were absent; no server deletion was necessary and unrelated paths were not touched.
- Live `index.html`, Workspace, Control Center, Status, and Russian localization assets match current Website source. The local candidate download manifest describes a different, 149,556,936-byte package (`58e6e50f…`); the live Website manifest and API catalog remain aligned on the 149,011,451-byte package (`da09570a…`). Keep the candidate unpublished until the paired API catalog/package update is ready.
- API deployment/restart remains gated until available memory reaches 352 MiB and the remaining acceptance gates are complete. No production service or data changed.

## Trusted-device revocation · 2026-12-05

- Fixed single-device revocation to delete the device's active server sessions in the same PostgreSQL transaction that revokes its trust token. The old behavior left an already-issued session usable until expiration; revoke-all already removed those sessions.
- Added an isolated integration assertion that creates a trusted login, revokes that device, and expects its active session to return HTTP 401. This integration assertion could not be run in this worktree because `.tools/services/pgsql`, `.tools/services/local-pg.xml`, and the isolated `devdata` cluster are absent. No production account was used for testing.
- `dotnet build AstatRadon.sln -c Release --no-restore` completed with 0 warnings and 0 errors; `AstatRadon.ServerChecks` and `AstatRadon.Smoke` passed. No database migration was needed.
- Deployed complete Linux x64 API archive `artifacts/candidates/api-device-revoke-20261205.zip` (9,783,909 bytes; SHA-256 `A2F6DAB9A8D26394EE7042BBB513BAD65B1066871CB19DCFAE072596DAE692C7`) to `/opt/astatradon/releases/api-20261205-device-revoke`. The previous release is preserved at `/opt/astatradon/releases/api-20261205-quarter` and rollback symlink `/opt/astatradon/current.rollback-device-revoke-20261205`.
- Initial activation exposed that ZIP extraction did not preserve the Linux executable bit or service ownership. The new release was corrected to `astatradon:astatradon` ownership with executable mode on its apphost before health verification. Final public checks: `/api/health` HTTP 200 (`ready`, build hash `789A51C6C42B93F6D0FED73EF9657D81E6A504218E120FC4766CFC2439BC5946`), `/` HTTP 200, `/workspace/` HTTP 200; API, Nginx, and PostgreSQL are active.

## Quarterly seasonal leaderboard · 2026-12-05

- Seasonal leaderboard totals now start at the beginning of the current UTC calendar quarter rather than the beginning of the current month. Overall totals remain unchanged.
- Full Release solution build succeeded with 0 warnings and 0 errors. API package `artifacts/candidates/api-quarter-20261205.zip` SHA-256: `A53DF00E908B62CB4F48FBE7211D29C54E6F414EF193007458D042EAC5A16A9B`. The complete published Linux x64 directory is active at `/opt/astatradon/releases/api-20261205-quarter`; the previous API release remains available at `/opt/astatradon/releases/api-20261130-0483g` and the prior API DLL is backed up under `/opt/astatradon/backups/api-quarter-20261205/`.
- Production API health returned `ready` (HTTP 200), and `/`, `/workspace/` returned HTTP 200. API, Nginx, and PostgreSQL are active. The VPS has about 145 MiB free, so the complete Website/Desktop package was not staged.
- A single-DLL deployment attempt failed on a missing `AstatRadon.Core` dependency; the previous DLL was restored and health verified before publishing the complete directory. No database or account data changed.

## Production schema alignment · 2026-12-05

- The complete 0.5.0 API now runs against its required production schema. Before migration, `/var/backups/astatradon_accounts_pre_migrate_20261205.dump` was created as a PostgreSQL custom-format dump, mode `0600`, and verified with `pg_restore --list` (118,225 bytes; SHA-256 `63ABE9F75BEB25297B1DB03A348AC008AC5FCFFA338C7ED3587C132CEBFD1EBE`).
- The API's documented `--migrate` command completed successfully using the service's environment file. Read-only post-checks confirmed the MFA, recovery-code, and Device Trust tables exist and contain zero records; role counts remain `Owner=1`, `Admin=1`; the existing rank and CTF migration markers remain present. No account or authentication data was rewritten by this migration.
- API remains active and healthy (HTTP 200); homepage and Workspace return HTTP 200. A random 32-byte TOTP encryption key was provisioned in the root-only `/etc/astatradon/api.env` and verified against the running process using a non-secret SHA-256 fingerprint. The key is backed up as a DPAPI-encrypted blob at `A:\AstatRadon-LocalBackup-20261204\secrets\astatradon-totp-encryption-key.dpapi`; encrypt/decrypt round-trip was verified under the current Windows user profile. The API restarted successfully and health returned `ready`; no account has enrolled MFA or Device Trust. The DPAPI backup is bound to this Windows profile, so it is not recoverable after loss of that profile; keep an independent protected copy before relying on MFA recovery.

## Approved staging cleanup recheck · 2026-12-05

- The owner approved removal of only `release-0.4.83-20261130b`, `c`, `e`, `f`, and `g` under `/srv/astatradon/staging`. Fingerprint-pinned SSH inspection at 2026-12-05 15:31 UTC found all five paths absent; the only matching legacy directories still present are the unsuffixed tree and suffix `d`, which were left untouched. No deletion was needed or performed.
- At that check the API and Nginx/PostgreSQL services were active, and `/` had 170,754,048 bytes available. Do not infer this cleanup approval covers other VPS paths.

## Approved staging cleanup recheck · 2026-12-06

- Using the user-provided PuTTY key and previously confirmed SSH host fingerprint, a fresh read-only check again found all five approved paths (`release-0.4.83-20261130b/c/e/f/g`) absent under `/srv/astatradon/staging`. No deletion was needed and no other server paths were touched.

## Narrow Academy localization release · 2026-12-05

- Published only the Academy entry point and client script as `/srv/astatradon/releases/site-20261205-ctf-localization-r21/root`; the clone uses hard links for unchanged website files. Root-only backup: `/srv/astatradon/backups/site-ctf-localization-r21-20261205`, containing the previous target and exact previous Academy files with `SHA256SUMS`. Rollback symlink: `/srv/astatradon/current.rollback-ctf-localization-r21` → `site-20261205-support-status-l10n-r18/root`.
- New `academy/index.html` SHA-256: `737BC7AD91B7805A24BD3F13169EB6920EA7658B3BB45E875D2B4C29943CBC0F`; it cache-busts the new Academy script. New `academy/academy.js` SHA-256: `D51BB61142AA78B386F3A30BB9CCFD59F72E69C12B55A559E9C86511FC37C895`. Public HTTPS returns HTTP 200 for `/` and `/academy/`; the served JavaScript hash matches, API health is `ready`, and API/Nginx/PostgreSQL remain active. No API, Nginx configuration, database, or account data changed.
- The complete 0.5.0 release package was not activated: current API/Website release metadata remains inconsistent and the root filesystem has about 162 MiB free. At the final check it had 169,947,136 bytes available.

## Production MFA readiness recheck · 2026-12-05

- Read-only runtime inspection confirmed the active API process has no `Security__TotpEncryptionKey`; `/etc/astatradon/api.env` remains root-owned with mode 600. The key value was not read or printed.
- PostgreSQL catalog checks found `astatradon.account_mfa` and `astatradon.mfa_recovery_codes` do not exist on the deployed 0.4.83 backend. No existing production MFA enrollment is stored in this schema. API, Nginx, and PostgreSQL are active; no setting, service, or account data was changed.
- Provisioning the 32-byte key and verifying an independent backup/restore remain required before deploying the 0.5.0 API or enabling MFA.

## Main website localization update · 2026-12-05

- Published homepage news category, roadmap metadata, provider-state, and Workspace news category localization in immutable site release `/srv/astatradon/releases/site-20261205-home-localization-r1/root`.
- Before switching, a root-only recovery snapshot was created at `/srv/astatradon/backups/site-home-localization-20261205-r1`, containing the previous live `site.js`, Workspace client, active target, their SHA-256 manifest, and an Nginx configuration hash. The full previous site remains reachable at `/srv/astatradon/current.rollback-home-localization-r1`.
- Nginx configuration validation passed; no configuration reload was needed. Production API, Nginx configuration, PostgreSQL, accounts, and release catalog were not changed. API, Nginx, and PostgreSQL services remained active.
- External HTTPS returned HTTP 200 for `/`, `/workspace/`, `/site.js`, `/workspace/workspace.js`, `/download/release.json`, `/releases`, and `/api/health`. Both JavaScript responses match their local SHA-256; API health returned `ready`.
- The live package manifest remains unchanged (SHA-256 `14D6BA5309C234A40F11544C995B06B10585EECDC5E7BD5CA42FFF5011AAF459`). The API catalog still lists 0.4.83 while package metadata says 0.5.0; website download verification remains gated. The locally built Website candidate `AstatRadon-Website-0.5.0-home-localization-r1-candidate.zip` is 148,471,973 bytes (SHA-256 `46A01DF07288EA3B7E952B50FCA7DE2EE95E3639053A8670BD1FB9E64BED8A0A`) and its 12 parts reconstruct Desktop candidate r10, but its new package manifest was not deployed.

## Website accessibility hotfix · 2026-12-05 02:44 UTC

- Published reduced-motion support as `/srv/astatradon/releases/site-20261205-reduced-motion-r1/root`. The change covers public `style.css`, `/control/control.css`, and `/workspace/workspace.css`.
- Root-only snapshot `/srv/astatradon/backups/site-reduced-motion-20261205T0240Z/` preserves the old CSS files and their verified SHA-256 manifest. The previous immutable release at `/srv/astatradon/releases/site-20261205-release-gate-r11/root` remains intact.
- Nginx config validation and post-switch checks passed for `/`, `/control/`, `/workspace/`, all three CSS responses, and `/api/health` (`ready`). API, database, release catalog, and user data were not changed.
- Candidate archive: `AstatRadon-Website-0.5.0-20261205-motion1-candidate.zip` · 148,471,523 bytes · SHA-256 `11D40A02580D1E1A87760396AEE8283987D5FBAF255F1FEE5153B1E3991CD761`.
- The Desktop Smoke suite passed after adding a source guard for the Gateway reduced-motion preference and animation-timer stop path. Full visual and TPM-backed runtime gates remain open.
- Website candidate archive: 148,471,523 bytes, SHA-256 `11D40A02580D1E1A87760396AEE8283987D5FBAF255F1FEE5153B1E3991CD761`; its 12 download chunks reconstruct Desktop r8 byte-for-byte (149,021,466 bytes, SHA-256 `5B945901983C24FE008DF2AFC964EAAD5578BEEA69D745FA8C1A2577D802CCE8`).

## Availability recheck · 2026-12-04 23:08 UTC

- Read-only public checks now return HTTP 200 for `/`, `/workspace/`, and `/api/health`. A credential-free `{}` POST to `/auth/login` returned HTTP 401, confirming the API route is responding without submitting any account credentials. The earlier HTTP 502 in the supplied screenshot was not present at this recheck; authenticated sign-in was not attempted. No production service, configuration, files, or data were changed.

## Production recovery and Website r19 · 2026-12-04

- The API outage followed root-disk exhaustion. PostgreSQL logs showed its shutdown checkpoint could not write `pg_logical/replorigin_checkpoint.tmp` (`No space left on device`); startup then failed to create `postmaster.pid`. After the owner authorized removal of five verified duplicate staging directories, PostgreSQL completed WAL recovery and accepted connections; `astatradon-api.service` returned to active. No database reset or restore was used.
- Website r19 was staged at `/srv/astatradon/releases/site-20261204-forum-profile-preview-r19/root`. Its 70 files (149,604,287 uncompressed bytes) matched the uploaded per-file SHA-256 manifest before the current-site symlink was switched atomically. The previous site remains reachable through `/srv/astatradon/current.rollback-r19`.
- A root-only pre-deployment snapshot contains the previous site/API targets, Nginx configuration, and a custom PostgreSQL dump. The website switch did not change Nginx or API configuration.
- Live smoke checks passed for `/`, `/download/release.json`, `/forum/`, `/forum/forum.js`, and `/api/health`. The Forum script contains the compact profile preview handler; API health returned `status=ready` with build hash `91115DCD613DD163096E143FCA468E9F9DB4D8C34F83B898C6A9A477A9E70BB3`. The active site symlink points at r19.
- Follow-up check at 2026-12-04 22:47 UTC: `/` and `/workspace/` returned HTTP 200, `/api/health` returned HTTP 200 with `status=ready`, and a credential-free `{}` POST to `/auth/login` returned HTTP 401 (the API route responded; no login credentials were submitted). The transient 502 shown in the user's screenshot was not reproducible at this check. This confirms service availability only, not a successful authenticated sign-in.
- After deployment, `/` had about 236 MiB free (98% used); available memory was about 87 MiB and swap remained disabled. During an earlier ZIP-to-`/tmp` transfer attempt, the tmpfs filled and the kernel OOM-killed the API; that incomplete upload was removed. The successful retry streamed files directly to the release directory. API and PostgreSQL were active at the final check.
## Historical production availability snapshot · 2026-12-04 (before recovery)

- Read-only HTTPS checks: `https://astatradon.online/` returned HTTP 200, `/download/release.json` returned HTTP 200, and `/api/health` returned HTTP 502. The static homepage is reachable, but API-backed sign-in and community flows are unavailable.
- The latest read-only VPS inspection found `astatradon-api` inactive and the root filesystem full (25 MiB free). Nginx and PostgreSQL were active. The r4 website package is about 148 MiB, so it cannot be staged safely on the current disk. No files, services, configuration, or data were changed during this check.
- Follow-up read-only check at 2026-12-04 14:33 UTC confirmed `astatradon-api.service` is `inactive/dead`, with systemd result `success` and exit status `0`; the root filesystem remains 100% used with 25 MiB available (9.8 GiB total). Inodes are 25% used. No service restart or filesystem cleanup was attempted. The zero exit status alone does not identify why the service stopped.
- A later read-only syslog review found repeated kernel OOM kills of the API on the 1 GiB VPS, including 2026-12-04 07:41:40 UTC (API memory peak 143.3 MiB), following earlier OOM events and core dumps. systemd restarted it 34 times by that point. At 07:42:44 UTC systemd began a separate stop; it started the service again at 07:42:48 and began stopping it at 07:43:19. Current systemd metadata reports inactive/dead with `Result=success`, `ExecMainStatus=0`, and no restarts after that. No matching `systemctl` entry was found in `/var/log/auth.log`, so the initiator of the final stop is unknown. A read-only memory snapshot showed 843 MiB total, no swap, and 156 MiB available; the root filesystem still had only 25 MiB free. No service, configuration, file, or data was changed.
- Read-only inventory of seven legacy staging directories (`release-0.4.83-20261130` and suffixes `b` through `g`) found 92 files in each, no symbolic links, and about 78.3 MB per directory (about 522 MiB total). A filename scan did not find `.env`, database, SQLite, PEM, or key files. Their targets are not the active API/site symlinks. No copy or deletion was performed; treat these as unreviewed deployment artifacts until individually checksummed and backed up. Their removal still requires explicit approval.
- Latest fingerprint-pinned, read-only SSH inspection at 2026-12-04 18:30 UTC found only 14 MiB free on `/` (9.8 GiB total), `astatradon-api.service` inactive since 07:43 UTC, and 132 MiB available RAM with no swap. API and website links still point to `api-20261130-0483g` and `site-20261203-workspace-locale-r1`; root page is HTTP 200, `/api/health` is HTTP 502, and `/releases/desktop/release.json` is HTTP 404. Disk usage is concentrated in `/srv/astatradon` (5.0 GiB: 3.0 GiB releases, 525 MiB staging, 1.5 GiB backups), `/var` (752 MiB), and `/root` (228 MiB). The seven November 30 staging trees each contain 92 files and about 78.3 MB; checksums show two duplicate groups (`a`–`c` and `d`–`g`), with no references from systemd or Nginx. Keeping `c` and `g` would preserve one copy of each content set; removing the other five could recover about 373 MiB. No production files or services were changed; cleanup still needs explicit approval.
- At the time of this snapshot, publication was blocked. The later recovery and Website r19 deployment are recorded below.

## Current candidate artifacts · 2026-12-06

These are local review candidates only. Production continues to publish the accepted Beta r10e package; do not switch its release metadata until the 0.5.0 acceptance gates pass and VPS staging capacity is adequate.

- Desktop x64 r31: `artifacts/AstatRadon-0.5.0-overhaul-20261206-r31-window-dpi-win-x64.zip` · 149,051,601 bytes · SHA-256 `B86D292479FB366BE262FFC7BD6C7B1F28483134135BEA400DAC4D7C090FBB83`.
- Website r34 paired with Desktop r31: `artifacts/candidates/AstatRadon-Website-0.5.0-20261206-r34-window-dpi-public-copy-candidate.zip` · 148,543,972 bytes · SHA-256 `93880A16878AC74F06670D10EE28CFE845A1E75EC1D966F4153D78D520219349`. Its 12 download parts reconstruct to the exact Desktop r31 size and SHA-256.
- Linux x64 API/site preparation: `artifacts/AstatRadon-Server-Release-0.5.0-login-email-r1-r35-preparation.zip` · 208,391,400 bytes · SHA-256 `47450DC939638B550252058E5440F60673B56538AC99696012C19B685D5BF8E0`. The embedded manifest binds the r31/r34 packages and records 396 API files, 72 site files, and `secretsIncluded=false`; all manifest sizes and hashes were verified.

Verification on 2026-12-06 checked every API/site file against the preparation manifest: 468 entries, zero missing files or hash mismatches. No environment files, private keys, database dumps, or PDB symbols were present. These checks verify archive integrity, not release acceptance. VPS capacity and the independent MFA recovery, TPM, authenticated UI/authorization, and paired release gates remain open.

## Verification completed

- 2026-12-04: Continued the acceptance run after the API availability check. `AstatRadon.ServerChecks` passed; all six Website `test-*.cjs` checks passed. Updated the localization guard to match the current catalog behavior: unavailable placeholder tools are downgraded through `effectiveStatus` before Russian labels are rendered. The isolated Community API/PostgreSQL suite was not rerun because no test listener or PostgreSQL binaries/configuration are currently available in this checkout; production was not used for integration tests.
- 2026-12-04: Fixed the Control Center special-achievement form: it now requests the UUID required by the owner-only API route, reads the matching field, validates UUID syntax and disables repeat submission while pending. Added Website regression assertions and synchronized the API-served Control Center into the Website candidate. Production was not changed.
- 2026-12-04: Release solution build passed with zero warnings/errors; Desktop Smoke, ServerChecks, all 12 Website regression checks, JavaScript syntax validation, and `git diff --check` passed. Award-form tests cover the distinct API and Website Control Center sources. Website r18 chunks match the r10e Desktop archive size and hash. Server-preparation manifest verified all 466 API/site file hashes with zero mismatches; no PDB, environment, key, credential, or database-dump files were included. The bundle records `secretsIncluded=false`.

- 2026-12-04: Fixed Workspace Arsenal initialization so catalog rendering runs after catalog setup. Added accessible per-tool guidance, routes the available generic actions to an allow-listed tool on `/tools/`, and presents unimplemented entries as unavailable. Synced the API-served Workspace script and added a regression check. All 11 Website checks, JavaScript syntax checks, and `git diff --check` passed. Built Website r12 and Server preparation r11; neither was deployed because the production API is down and its root disk is full.

- 2026-12-04: All nine `tests/Website/test-*.cjs` checks passed, including the six canonical/API-served outage-message clients and Russian localization guard for threat-map provider status. `AstatRadon.Smoke` passed. The r6/r9 candidate checksums and cross-archive reconstruction were verified. Production remains unchanged; full release gates are still open.
- 2026-12-04: Rebuilt API for Linux x64 from the current source, then verified the server-preparation archive contains 389 API and 70 Website files, matching per-file size/SHA-256 records and Desktop/Website archive hashes; no PDB, secret, key, environment, or database dump files were included.

- 2026-12-04: Added a forum vote ownership probe: a topic author attempted to remove a different account's helpful vote; the API returned 204 and the original voter's read still reported `myVote=true` and one helpful vote. The full Community API suite passed on isolated API port 17049, fresh UTF-8 PostgreSQL port 55437, and disposable Mailpit. Fixture counts were zero and all listeners were stopped. Production was not used.
- 2026-12-04: Extended forum authorization coverage with a same-account cross-parent post-edit probe. A reply created under a second topic was submitted to the first topic's edit route; the API returned 404 and the original reply stayed unchanged. The full Community API suite passed on loopback API port 17048 and a fresh UTF-8 PostgreSQL cluster on port 55436, with isolated Mailpit on port 11025. Post-run SQL counts for generated accounts, Dispatch fixtures, and custom roles were zero; all test processes were stopped. Production was not used.

- `dotnet build AstatRadon.sln -c Release`: 0 warnings, 0 errors on the main-based PR worktree.
- `AstatRadon.ServerChecks`: passed, including TOTP, role permissions, and fail-closed authentication and health behavior.
- `scripts/Test-CommunityApi.ps1`: rerun after strengthening the cross-account session-family revocation assertion; passed against a fresh UTF-8 PostgreSQL test cluster bound to `127.0.0.1:55435` and API port `17047`. Post-run fixture counts were zero; the test API and isolated database were stopped. Production was not used.
- `AstatRadon.Smoke`: passed, including local persistence, backup merge, DPAPI Device Trust fallback, and Desktop UI wiring guards.
- `node scripts/Test-IntelRouting.cjs`: passed.
- JavaScript syntax check for the Workspace script: passed.
- The source worktree also passed isolated Community API/PostgreSQL checks. Full visual and hardware TPM checks remain open.
- 2026-12-04 spot check at 1426×913 found the Investigations action row clipped its final button. Actions now wrap to two rows; all six buttons were visible in a second live Desktop check. Added a smoke source guard for the separate rows. After this fix, the Release solution build passed with 0 warnings/errors and all Desktop Smoke checks passed.
- The Windows review device reports `TpmPresent=False`; the DPAPI software Device Trust fallback passed the smoke suite. TPM-backed runtime verification still requires supported hardware.

## Release gates

This candidate is not yet accepted. Complete the cross-account authorization audit, broad visual review across display scales, TPM-backed runtime checks on supported hardware, and production MFA-key provisioning/backup review. Confirm the current API health and run the complete release flow in an isolated environment against a disposable database.

Before any production change, independently inspect current service configuration and active release targets. Capture and checksum a root-only database backup and configuration snapshot. Preserve the active site/API releases, server environment, and database. Stage immutable versioned directories and verify manifests before switching. Test the proxy configuration before reload and validate both public and authenticated flows afterward. Keep rollback paths and fresh backups available.

Production publishing is a separate action. Do not copy candidate environment files or secrets to the server, or restore/drop production database data as part of a routine rollback.

## Candidate update · Nexus reactions · 2026-12-04

The candidate adds persistent authenticated message reactions across Desktop, Workspace, and the API-served Workspace. The server stores reactions in PostgreSQL, limits values to six supported emoji, enforces channel visibility, and returns aggregate counts plus the requesting user's selected state.

- Desktop archive: `AstatRadon-0.5.0-overhaul-20261204-r9b-win-x64.zip` · 149,010,657 bytes · SHA-256 `76DB21FDE40D5876918B5771F630398AE713184F0BC7DFD9E8AC0D3B758B1A6C`.
- Website candidate: `AstatRadon-Website-0.5.0-overhaul-20261204-r13-candidate.zip` · 148,457,731 bytes · SHA-256 `29227E1AE504660F014D465626ED0E71E5FFE647F78D2F89A25E289686C253C6`.
- Server preparation: `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r13-reactions-preparation.zip` · 208,164,841 bytes · SHA-256 `F10E73448B80037E3DE133A08EC7084D505570295B4D5B26E16D8370B45081B4`.

Release build, ServerChecks, all 12 Website checks, and Desktop Smoke passed. The PostgreSQL community integration suite still needs an isolated database run. These are local candidates only: public `/api/health` is HTTP 502 and production was not modified.

## Candidate refresh · Nexus search reaction parity · 2026-12-04

The refreshed build preserves aggregate reaction counts and viewer state in message-search results, and Desktop retains the current search query when a reaction changes. These candidates replace the earlier r9b/r13 package pair for review:

- Desktop `AstatRadon-0.5.0-overhaul-20261204-r9c-win-x64.zip` — 149,010,736 bytes; SHA-256 `784C1A0ABCC026CB530C7AB5914ADE57B98C4A6EE6EB196F989B6014448CEE49`.
- Website `AstatRadon-Website-0.5.0-overhaul-20261204-r14-candidate.zip` — 148,457,936 bytes; SHA-256 `9F73397AB9102BED271926CE3E353187A0879D3A5CDA790CA7B1E9FF56D484F6`; twelve download chunks reconstruct the Desktop archive hash.
- Server preparation `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r14-reactions-preparation.zip` — 208,165,686 bytes; SHA-256 `A93185C490B441CED56E69362E6D27CB1A0A273659A02C76D39CC4576E97A588`; manifest lists 389 API and 70 website files and excludes secrets.

The Release build, all 12 Website tests, ServerChecks, Desktop Smoke, candidate hash reconstruction, and bundle inspection passed. The full Community API/PostgreSQL integration suite subsequently passed against the isolated UTF-8 test cluster on loopback port 55435, including the new cross-account reaction checks. Generated fixture counts were zero after cleanup and the test service was stopped. Production health remains outstanding: public API health is HTTP 502, so candidates were not deployed.

## Candidate refresh · Arsenal help contrast · 2026-12-04

The Desktop Arsenal tool-help dialog now explicitly uses the dark theme, card background, and standard text token. This fixes the low-contrast default light dialog seen during visual review. A source guard covers the explicit theme and background. The Release build completed with zero warnings and errors, and Desktop Smoke passed. Visual confirmation in the rebuilt app is still pending.

- Desktop `AstatRadon-0.5.0-overhaul-20261204-r9d-win-x64.zip` — 149,010,722 bytes; SHA-256 `8FE2F37840093AECF2011D183D98465B2DA4F9ACACE68652110B3763615C1D92`.
- Website `AstatRadon-Website-0.5.0-overhaul-20261204-r15-candidate.zip` — 148,457,952 bytes; SHA-256 `1ADE61DABEF48D6964789207B6E20B92E97200EE7F9C00CE3FE9D1FBDB621184`; the release download manifest and chunks were regenerated for r9d.
- Server preparation `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r16-preparation.zip` — 208,166,211 bytes; SHA-256 `1379755B1CA0E102F14FAB30CFF4602327ED981F333F2B5A48E089BF6B3EED3E`. Its manifest lists 389 API and 70 website files and marks `secretsIncluded` false.

The full Community API/PostgreSQL suite and Desktop Smoke passed earlier in this candidate cycle; the candidate build and website package were rebuilt after the dialog change. These are local review candidates. The public API health endpoint still returns HTTP 502, so no production deployment was made.

## Candidate refresh · responsive Arsenal categories · 2026-12-04

The Desktop Arsenal category selector now wraps into rows based on the available window width. Long Russian labels wrap within their buttons, removing the horizontal scrolling used by the prior candidate. The Release build passed with zero warnings and errors, Desktop Smoke passed, and all 12 Website regression checks passed. The candidate UI still needs visual confirmation.

- Desktop `AstatRadon-0.5.0-overhaul-20261204-r10e-win-x64.zip` — 149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Website `AstatRadon-Website-0.5.0-overhaul-20261204-r16-candidate.zip` — 148,458,428 bytes; SHA-256 `A5EBF3ED1079BDFADC7494381B6F435BA921F24191A024DD863468676477F1BE`. Reconstructing its 12 download chunks produces the exact Desktop size and hash.
- Server preparation `AstatRadon-Server-Release-0.5.0-overhaul-20261204-r17-preparation.zip` — 208,167,165 bytes; SHA-256 `A93E605C94A304D735186CE2092862A80C7F574CDF06BC4834B9F2A6B4317A66`. All 389 API and 70 website entries match their manifest; no unexpected API/site, secret-like, or PDB entries were found, and `secretsIncluded=false`.

The latest public spot check returned HTTP 200 for `/` and `/download/release.json`, HTTP 502 for `/api/health`, and HTTP 404 for `/releases/desktop/release.json`. The previously verified 14 MiB free on the VPS root filesystem is insufficient to stage this website candidate. Production was not changed.
# Production catalog update · 2026-12-05

The API release catalog now contains `0.5.0 Beta` metadata matching the active public Website manifest and downloadable Desktop r10e archive exactly: 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. The previous `0.4.83` record remains in the catalog. A live `GET /api/releases` check returned both entries and matching metadata.

The later Desktop r21 package (149,043,984 bytes) is still a local candidate and is not represented as the public release. VPS root has about 114 MiB free, so it cannot stage the package. The five owner-approved cleanup paths were all absent; no directories were deleted. The API binary and Website files were not changed during this catalog-only update.
# Candidate r22 · Settings search · 2026-12-05

Desktop settings search now indexes visible checkbox labels when their content is a `TextBlock`. Release solution and Desktop project builds completed with zero warnings/errors; Desktop Smoke passed. Desktop archive `artifacts/AstatRadon-0.5.0-overhaul-20261205-r22-settings-search-win-x64.zip` is 149,044,050 bytes (SHA-256 `BBB63A3283FDAB29E32FA8A0365687EC2C299D0FA0FD7AAF96E10329D162A2AE`). Paired Website candidate `artifacts/candidates/AstatRadon-Website-0.5.0-r22-settings-search-candidate.zip` has SHA-256 `70ABD88988E5C2DD0AFDE345975916E3471D51C9356A008DD88ACB0C29CE2FC6`; independently concatenating its 12 download parts reproduces the Desktop archive byte-for-byte.

This is a candidate pair, not a production release. The active Website download and API catalog continue to describe the verified r10e Beta archive. The VPS has about 114 MiB free, less than the r22 archive size, so there is insufficient safe staging space for publication.

## Workspace active cases and Arsenal widgets · 2026-12-05

- Configurable Overview now includes active local case summaries plus the user's existing Arsenal history and favorites. Values come from the local SQLite store; remote account data is not used for these widgets. Default visibility remains enabled for all new widgets.
- Desktop Smoke passed, and the Desktop Release build succeeded with 0 warnings/errors. Desktop r24 archive: `artifacts/AstatRadon-0.5.0-overhaul-20261205-r24-workspace-widgets-win-x64.zip` (149,047,218 bytes; SHA-256 `2D906A58165B0D1CA47307B26099260800DA10394627B19335E8E7C35764FB29`). Paired website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-r24-workspace-widgets-candidate.zip` (SHA-256 `30C6A9A883D0A99E61CD4C6C1D437EDA9FDF6E3312BB8901201783910FD41E73`), 12 parts included.
- Production was not changed. The public website manifest remains on r10e, and the VPS has 118,222,848 bytes free, less than the Desktop archive size. The five specifically approved staging paths remain absent; no other production data was removed.

## Workspace Case Manager and Research Notes · 2026-12-05

- Published Website Workspace code only at `/srv/astatradon/releases/site-20261205-case-manager-r1/root`. The change provides structured, bounded, browser-local cases and research notes while keeping previous version-1 records and backups compatible. No API binary, release manifest, account data, or database changed.
- Before switching, saved the previous Workspace HTML and scripts with a SHA-256 manifest at `/srv/astatradon/backups/site-case-manager-r1-20261205`; verification passed. Preserved the previous whole-site root at `/srv/astatradon/releases/site-20261205-ctf-localization-r21/root` and rollback symlink. The new root is a hard-link clone with only the three changed files replaced. `nginx -t` passed.
- Public checks returned HTTP 200 for `/`, `/workspace/`, both versioned Workspace scripts, `/download/release.json`, and `/api/health`; health reported `ready`; HSTS and CSP are present. VPS free space is 106,648 KiB. Existing release manifest still serves r10e, and the 0.5.0 candidate remains unpublished pending complete release acceptance.
- GitHub branch `codex/astatradon-investigations-layout-20261204` contains commit `7cac27d431fff42ff45c4dc5cf47e8c254ded466`.

## Workspace local-storage disclosure update · 2026-12-05

- The Workspace now explicitly says local cases/notes and downloaded JSON backup files are unencrypted and advises users not to store secrets. Only the Workspace HTML and UI script changed; the prior r1 website is retained for rollback.
- Published `site-20261205-case-manager-r2` after preserving and verifying the prior two files in `/srv/astatradon/backups/site-case-manager-r2-20261205`; `nginx -t` succeeded. HTTPS checks for homepage, Workspace, updated script, release manifest and API health all returned 200; health reports `ready`, with HSTS and CSP.
- GitHub commit `4211285` carries the disclosure, test and documentation. No release catalog, package, API binary, database or account data changed.

## Trusted-device and password-reset security follow-up · 2026-12-05

- Fixed strict trusted-device IP comparison to normalize PostgreSQL `inet` values via `host()`. Successful email password reset now atomically revokes active trusted devices as well as sessions. The isolated Community API/PostgreSQL suite verifies changed-IP denial, return-to-bound-IP success, password-reset invalidation, and fresh login.
- Full Release solution build succeeded with 0 warnings/errors. The complete isolated Community API suite passed, including authorization matrix, MFA and trusted-device flows, account ownership boundaries, password reset, and rate limiting.
- The source and regression test are committed to the GitHub feature branch. No Website file changes are needed for this API-only patch. Production API was not switched: the paired 0.5.0 candidate remains unaccepted under the documented release gates, and staging it still exceeds available VPS space. No live database, account, or service state changed.
# Production read-only gate snapshot · 2026-12-05

- Confirmed SSH identity using the previously pinned host fingerprint. No remote files, services, accounts, databases, or release metadata were changed.
- Public homepage, Control Center, `/api/health`, `/releases`, and `/download/release.json` returned HTTP 200; API reports `ready`. API, Nginx, and PostgreSQL services are active.
- The API release catalogue and Website manifest agree on Beta 0.5.0 r10e (`DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`, Desktop archive 149,011,451 bytes). The currently deployed Website root is `site-20261205-case-manager-r2`; it occupies about 143 MiB. Root filesystem has 108,630,016 bytes free (99% used).
- The fresh r27 Desktop archive is larger than the available free space and is not the published r10e candidate. Do not switch Website/API release metadata or deploy an unmatched candidate until capacity and full 0.5.0 acceptance are resolved. This snapshot records a gate, not release approval.

## Production MFA state recheck · 2026-12-05

- A later read-only check over fingerprint-pinned SSH found `Security__TotpEncryptionKey` present in the active API process and both `account_mfa` and `mfa_recovery_codes` present in PostgreSQL database `astatradon_accounts`. The earlier “absent” readiness entry above records the state before subsequent provisioning/migration and is superseded by this recheck. The secret value was not read or printed; no service, setting, or account data changed.
- The local DPAPI-encrypted key backup exists and a same-profile encrypt/decrypt round-trip was recorded earlier. Because the blob is bound to the current Windows profile, an independent recovery path is still unverified; keep the MFA recovery gate open until that is addressed.
- All five specifically approved legacy staging paths remain absent. Current site/API release targets are `site-20261205-case-manager-r2` and `api-20261205-device-revoke`. VPS root has approximately 101.6 MiB free, which is insufficient for the current 149 MiB Desktop candidate. No production files were deleted or published during this read-only check.

## Desktop r27 Gateway visual review · 2026-12-05

- The local r27 candidate rendered sign-in, registration, and recovery screens without visible clipping at 1920×1080, and displayed a confirmed platform connection. No account credentials were entered and no form was submitted.
- Smaller window sizes, alternate DPI scales, keyboard-only navigation, and authenticated screens remain unverified. This check does not change candidate or production release status.

## Release regression run · 2026-12-05

- `dotnet build AstatRadon.sln -c Release --no-restore` passed with 0 warnings and 0 errors. `AstatRadon.ServerChecks` and `AstatRadon.Smoke` passed; all 19 Website regression scripts passed.
- The PostgreSQL-backed Community API suite remains unrun in this checkout because its isolated PostgreSQL executables/service/configuration are absent. Production was not used for testing. Full database-backed end-to-end coverage and the other documented release acceptance gates remain open.

## Production Workspace asset parity · 2026-12-05

- Public `/workspace/`, versioned `workspace.js`, and versioned Russian localization returned HTTP 200 and their decoded text matched the local Website assets exactly. The live HTML already uses the current `20261205-api-errors-r1` cache keys. No production upload was required; the source change below only brings the API project's tracked Website mirror in line with canonical Website source.

## Full Community API/PostgreSQL integration · 2026-12-05

- The complete `scripts/Test-CommunityApi.ps1` suite passed with exit code 0 against a fresh PostgreSQL 18.6 cluster bound to loopback port 55439, an isolated Mailpit sink on loopback, and the API on loopback port 17043. These versions match the current production PostgreSQL major/minor; production was not used.
- The run covered migration/constraint checks, 42 administrative route probes, private routes, built-in/custom role capabilities, ownership boundaries, MFA and recovery, Device Trust, session rotation/revocation, Support/Forum/Community, profile/media privacy, Academy/CTF/rank, rate limiting, and bounded public intelligence routes.
- Post-run counts for generated accounts, Dispatch fixtures, and custom roles were zero. API, PostgreSQL, and Mailpit were stopped and test listeners closed. The isolated test cluster is retained, stopped, on A: for reproducibility. No production files or data changed.

## Production and staging inventory · 2026-12-06

- Fingerprint-pinned read-only SSH confirmed `/` has 96,043,008 bytes available. API, Nginx, and PostgreSQL are active; the active site is `/srv/astatradon/releases/site-20261205-mobile-workspace-nav-r2/root`, and the active API is `/opt/astatradon/releases/api-20261205-device-revoke`.
- Public `/`, `/control/`, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; API health is `ready`. API catalog and Website manifest still publish Beta r10e (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). Local paired candidate r30 is Desktop 149,051,096 bytes (SHA-256 `C73F37B4F5F85DA53B2106895A23D6AC07FCCC6220C3CE75E53BC589DF56032D`) and Website 148,511,132 bytes (SHA-256 `56DA3F62F5246486F8A279EB80304A3AE5ECA8D22E4038802D135C053F342DE1`).
- The five previously approved staging directories are absent. A separate old, unreferenced r13 candidate archive remains at `/srv/astatradon/releases/incoming/gateway-r13/AstatRadon-Website-0.5.0-candidate.zip` (148,448,949 bytes; SHA-256 `b424c65181f6840dafc20402292a99d2db21f89176cb542581be5db966767dc1`). It is outside the earlier deletion approval and was preserved. No production files, services, release metadata, or user data were changed.
- Production publishing remains gated by paired-release acceptance, independent recovery verification for the production TOTP key, and adequate staging headroom. The r30 Website source contains no new Website source change beyond its paired Desktop download candidate, so the public Website was not switched for this Desktop-only update.

## Public service recheck · 2026-12-06

- Read-only checks returned HTTP 200 for `/`, `/control/`, `/workspace/`, `/api/health`, `/api/releases`, and `/download/release.json`; API health reported `ready`.
- The live API catalog and Website manifest still advertise Beta 0.5.0 r10e (Desktop archive 149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). Local r30 remains a different candidate; no production release metadata or files were changed.

## Current release-state correction · 2026-12-06

A fresh HTTPS read of `/api/releases` and `/download/release.json` confirms the live catalog and package manifest are synchronized on Beta `0.5.0` r10e: 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. The historical `0.4.83` catalog record remains. Earlier statements in this dossier about those two live records disagreeing describe an older state and are superseded by the catalog reconciliation and this check.

The active Website is `/srv/astatradon/releases/site-20261206-keyboard-focus-r1/root`; the API remains `/opt/astatradon/releases/api-20261205-device-revoke`. The VPS root filesystem currently has 85,643,264 bytes available, less than the 149,051,601-byte local r31 Desktop archive, so this candidate must not be staged or published without additional capacity. The five specifically approved staging paths were confirmed absent; no other production data or files were deleted.

Release acceptance remains incomplete. Independent recovery of the production TOTP encryption key outside its originating Windows profile, TPM-backed key validation, broad authenticated UI and authorization review, multi-DPI visual acceptance, and paired release verification are still open. No release metadata, API binaries, database, or user account data were changed by this read-only recheck.

## Public service and approved staging recheck · 2026-12-06

- A fresh read-only HTTPS check returned HTTP 200 for `/`, `/api/health`, `/api/releases`, and `/download/release.json`; API health reported `ready`. The API catalog and Website manifest both advertise Beta 0.5.0 r10e with SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Using the owner-provided PuTTY key and the previously confirmed host fingerprint, a fresh read-only SSH check found the five specifically approved staging directories (`release-0.4.83-20261130b/c/e/f/g`) absent. No deletion was needed; no other server paths were touched.
- No production files, services, metadata, or user data changed. Release acceptance gates above remain open.

## API login input bound · 2026-12-06

- The local API candidate now rejects login emails over 254 characters with the existing generic HTTP 401. Release API build and full isolated Community API/PostgreSQL integration passed, including the 255-character regression case. Cleanup checks found zero generated accounts and support attachments; isolated services and listeners were stopped.
- A refreshed Linux x64 server preparation binds unchanged Desktop r31 and Website r34 archives to the rebuilt API. It verifies all 468 API/site manifest entries with zero mismatches, has no PDB or secret-bearing files, and declares `secretsIncluded=false`. The API candidate is not deployed; production services/data and the public Website were not changed.
- Fingerprint-pinned read-only inventory confirms the active Website is `/srv/astatradon/releases/site-20261206-public-copy-r1/root`, API is `/opt/astatradon/releases/api-20261206-role-capabilities-r1`, and API/Nginx/PostgreSQL are active. The live homepage, API health, API catalogue, and download manifest return HTTP 200; health reports `ready`, and live release metadata remains Beta 0.5.0 r10e. The VPS root has 133,320,704 bytes free, below the 149,051,601-byte Desktop r31 archive. No candidate deployment was attempted.

- 2026-12-06: Release rebuild passed with zero warnings/errors. Desktop Smoke, ServerChecks, and all 21 Website regression scripts passed. The full Community API/PostgreSQL suite passed against the freshly rebuilt API and isolated PostgreSQL 18.6 on loopback (exit 0), including route authorization coverage, MFA/Device Trust, ownership boundaries, Support, Forum/Community, profiles/media, progression/achievements/CTF, and bounded public intelligence. Post-run fixture counts were zero and the isolated cluster was stopped. Production was not used. TPM execution, independent production MFA recovery, authenticated Desktop visual review, and final paired release acceptance remain open.

## Static Website r33 update · 2026-12-06

- Published immutable Website roots `site-20261206-r33-static-r1` and `site-20261206-r33-static-r2` with verified snapshots and rollback links. Updated eight Workspace/profile/achievements assets; the second release adds a cache-busted achievements stylesheet URL. No API binaries, database records, download manifest, or release catalog were changed.
- Live HTTPS checks returned 200 for the homepage, achievements, profile, Workspace, and all updated assets; SHA-256 matched source. `/api/health` returned `ready`; public achievements catalog contains 64 entries. Root filesystem free space after publication: 122,384,384 bytes.
- Desktop r33 remains local candidate-only. Refreshed paired Website and server preparation artifacts are recorded in `CHANGELOG.md`; full acceptance remains open.

## Workspace auth credential clearing · 2026-12-06

The live Workspace login and logout flow was manually verified with the user-provided test account. The password input is cleared after successful login and logout. The server confirmed refresh-session revocation on logout. The static fix is live in `site-20261206-r33-auth-clear-r1`; HTTPS Workspace, its cache-versioned script, and API health returned HTTP 200. No account data was changed. Full release acceptance remains open.

## Support priority production update · 2026-12-06

- Published API archive `artifacts/candidates/api-support-priority-20261206-r1.zip` (9,812,804 bytes; SHA-256 `F77D9E05BC4D27B02117739E11EB52F63A28AD80D1EF7FEF6357F8B282D1E294`). It is framework-dependent on the server's .NET 10.0.15 runtime, includes the Linux SkiaSharp native dependency, and excludes PDBs/secrets. API DLL SHA-256 `80C3C7CAA9CCAAB7AE1AF5A5B85C3EBD8534E0CA86DB8083B40307959ED61A4F`; Core DLL `2E37B79A8AAB3108A79286D6C33FA81845F7A9AE9216D953443B9182C5FB8C6A`.
- Website assets are live at r1 and match source hashes: Support HTML `41E7AE2EC3EFD403D066B5C5EA1D174CA23288400244F97CEA5E9F814624D0DA`, Support JS `A2258B75D53BE6785C0490749729225AFC554D74879DF2C5EDBE5F3BA7F43CF9`. Only those two files differ from r43; public download manifest remains byte-for-byte unchanged.
- Full Release build, ServerChecks, Desktop Smoke, all 24 Website regressions, and 451 isolated Community API assertions passed. The API is ready and rejects anonymous support-ticket creation with HTTP 401. No new database migration markers appeared.
- Pre-switch rollback data is retained under the paired root-only Website/API backup directories. The account database dump passed `pg_restore -l` and its SHA-256 manifest; no production test ticket/account was created. Rollback symlinks retain the previous Website r43 and API role-capabilities r1 releases.
- Nginx syntax and HSTS/CSP headers passed; API, Nginx, and PostgreSQL are active. Desktop visual review and public package acceptance remain open; the production Desktop download catalog was not changed.

## Production release copy cleanup · 2026-12-07

- Per the platform overhaul requirement to remove temporary internal candidate labels from public release copy, the active Beta 0.5.0 API record now uses the neutral title `Windows x64` and user-facing installation notes. The public download manifest filename is `AstatRadon-0.5.0-Beta-win-x64.zip`.
- The accepted archive itself was not rebuilt or replaced: size remains 149,011,451 bytes and SHA-256 remains `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. All 12 public download parts were compared byte-for-byte between the prior and active website roots and are identical.
- Before changing the API metadata, a root-only PostgreSQL custom-format backup was stored at `/opt/astatradon/backups/public-release-copy-clean-20261207/astatradon_accounts.dump` (SHA-256 `666bbfbe2236ee6a0ccf89d4edf17025036a82691a601ed82772f2f81d2c19ed`); the prior manifest was also backed up. The metadata change was recorded in the platform admin audit log.
- Website release root is `/srv/astatradon/releases/site-20261207-release-copy-clean-r1/root`; rollback symlink points to `/srv/astatradon/releases/site-20261206-support-priority-r1/root`. API build and package bytes were not changed.
- Post-switch CLI checks passed: API health `ready`, release page HTTP 200, neutral title/notes/filename, catalog and manifest size/hash match, 12 parts present, and no internal candidate labels in public release copy. `tests/Website/test-release-catalog-consistency.cjs` passed. Visual UI verification remains deferred until the user returns.

## Candidate bundle r1 · 2026-12-07

- Complete Release solution build succeeded with 0 warnings and 0 errors. All 24 Website regression scripts passed; Desktop Smoke and isolated ServerChecks passed.
- Portable Windows x64 archive: artifacts/AstatRadon-0.5.0-overhaul-20261207-r1-win-x64.zip · 149,063,046 bytes · SHA-256 1C7EAEB2C199A5CD650F4078D5BC31D4BDC5F3C00D34D9F19B54993CBC42FB43.
- Website candidate: artifacts/AstatRadon-Website-0.5.0-overhaul-20261207-r1-candidate.zip · 148,557,093 bytes · SHA-256 21E50FC9B704E8B3363117AEA87724BA710519168FF6D0DB55DCF5DC6DE8CE0F. Its manifest presents the neutral package name AstatRadon-0.5.0-Beta-win-x64.zip; all 12 chunks reconstruct the Desktop archive with matching size and SHA-256.
- Linux x64 server preparation: artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261207-r1-preparation.zip · 208,416,120 bytes · SHA-256 B9BF4C9651716932578172B974E7E08BCF9AFE269B9855DADCCD75BFC1102A2F. Release manifest binds both archives and enumerates 396 API and 72 Website payload files; secretsIncluded=false; no PDB files.
- API assembly SHA-256 C324DFFA8D3C0D1C47D101E3385EC63012A0062EA26BFE32EA2F056661CC4B1A. Packages remain local candidates. Production was not changed; visual acceptance and publication gates remain open.

## Production capacity check · 2026-12-07

- Read-only check: API, Nginx, and PostgreSQL are active; API health is ready at build 80C3C7CAA9CCAAB7AE1AF5A5B85C3EBD8534E0CA86DB8083B40307959ED61A4F.
- Root filesystem has 135,700,480 bytes free. The verified Desktop package and its download chunks require 149,063,046 bytes before staging/rollback overhead. The new candidate is therefore not safe to stage on this VPS without more space; production was left unchanged.

## Verification pass · 2026-12-07

- Complete Release solution build: 0 warnings, 0 errors. Website scripts: 24/24. Desktop Smoke and ServerChecks executables passed, including fail-closed behavior with no database.
- NuGet vulnerability audit using the configured nuget.org source and transitive dependencies found no vulnerable packages in all eight solution projects.
- The isolated Community/PostgreSQL end-to-end harness was not rerun in this environment because its local PostgreSQL tools, credentials file, and fixture data directory are absent. Visual acceptance remains deferred as requested; no screen/UI was used.

## Candidate payload audit · 2026-12-07

- Recomputed SHA-256 for every file inside the server-preparation archive against its embedded release manifest: all 468 API and Website files matched; no missing entries.
- Recomputed every Desktop payload file in the portable ZIP against its internal startup manifest: all 543 entries matched; no PDB files.
- Node.js syntax checks passed for all 23 Website JavaScript files. The 24 Website behavior/regression scripts also passed after the public changelog cleanup.

## Candidate bundle r2 · 2026-12-07

- Portable packaging now includes a generated `THIRD-PARTY-NOTICES.txt`, NuGet license metadata, and the declared license/notice files. The collector packages notices for all 37 Desktop NuGet dependencies; it fails closed if a dependency declares a license file that is missing. The portable README points to the notices. The package contains 40 license/notice files.
- Fixed the portable release builder's optional launcher auto-selection argument so an empty launcher version passes validation and selects the newest complete launcher.
- Portable Windows x64 archive: `artifacts/AstatRadon-0.5.0-overhaul-20261207-r2-win-x64.zip` · 149,549,406 bytes · SHA-256 `96054702F1F4E5FFECD4538A4E363DDBDCE536CECBC22214479BB2B0AB9B2B27`.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-overhaul-20261207-r2-candidate.zip` · 148,846,194 bytes · SHA-256 `130AAD26D344123C51F925941BFA7A71B0C417E18834EA0AD43DE63FD85D85E5`. Its public manifest uses `AstatRadon-0.5.0-Beta-win-x64.zip`; all 12 chunks reconstruct the Desktop archive with matching size and SHA-256.
- Linux x64 server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261207-r2-preparation.zip` · 208,774,529 bytes · SHA-256 `776C74BEB3AADC4ADEA3D3BCE5CCE7DC1B38A17639D5C883E6F5D78B63E0C498`. It includes notices and available license files for the 8 Server API NuGet dependencies; its manifest covers 396 API, 72 Website, and 9 third-party license/notice files, binds the Desktop and Website archives, sets `secretsIncluded=false`, and contains no PDB files.
- Added `tests/Test-ReleaseBundle.ps1` to verify the Desktop and Server API notices, exact Website chunk reconstruction, and every server archive file size/hash against its release manifest. `Prepare-ServerRelease.ps1` now runs this verifier before accepting its output; it passed during the r2 build. Website regressions 24/24, Desktop Smoke, ServerChecks, the full Release build (0 warnings/errors), third-party notice fixtures, startup-manifest fixtures, and JavaScript syntax checks (23/23) passed.
- These are local candidates only. Production remains unchanged; the previously recorded VPS free-space limit does not fit the new 149,549,406-byte Desktop package, and visual acceptance is still waiting for the user to return.

## Control Center release URL hardening · 2026-12-07

- `9b6219b` validates release download URLs before the Owner Control Center creates links. Only same-origin `/download/` paths and credential-free HTTPS URLs are accepted; unsafe stored values render as disabled text. Regression coverage rejects script/data schemes, HTTP, protocol-relative and credentialed URLs, and encoded path traversal.
- All 24 Website regression scripts passed. The change is deployed at `/srv/astatradon/releases/site-20261207-control-release-url-r1/root`; rollback is `/srv/astatradon/current.rollback-control-release-url-r1` → the previous `site-20261207-owner-release-edit-r1/root`. A root-only snapshot of the prior JS, gzip, and Brotli variants passed SHA-256 verification before the atomic switch.
- Live `/`, `/control/`, `/api/health`, `/api/releases`, and `/download/release.json` checks returned HTTP 200; API health remains `ready`, served Control Center JavaScript matches the candidate hash, and HSTS/CSP remain enabled. API binaries, PostgreSQL, account data, Nginx configuration, release catalog, and Desktop download assets did not change. Visual GUI acceptance is deferred while screen use is paused.

## Intelligence map reference URL hardening · 2026-12-07

- `11b04eb` changes the public map to parse reference URLs from RDAP/threat feeds and allow only HTTPS destinations with hostnames and no user credentials or control/whitespace characters. Unsafe references do not become clickable links or map records. The Intelligence Map now requests a cache-versioned script.
- All 24 Website regression scripts and JavaScript syntax validation passed. Published Website root: `/srv/astatradon/releases/site-20261207-intel-safe-ref-r1/root`; rollback link: `/srv/astatradon/current.rollback-intel-safe-references-r1`. A root-only backup of the preceding HTML and script passed its SHA-256 manifest before publication.
- Live Intelligence Map HTML and script returned HTTP 200 with exact source SHA-256 matches; API health remains `ready` and security headers remain present. API, database, account data, Nginx configuration, release catalog, and Desktop packages were unchanged. Visual acceptance remains pending.

## Server-side release URL validation · 2026-12-07

- The API now delegates release URL validation to `ReleaseDownloadUrlPolicy`: external links require credential-free HTTPS; local links must remain under `/download/` and reject encoded paths, dot segments, empty path components, and backslashes. Added URL cases to `AstatRadon.ServerChecks` and unsafe-URL POST probes to the isolated Community API integration harness.
- Release solution build passed with 0 warnings and 0 errors; ServerChecks passed. The full Community API/PostgreSQL integration harness passed with exit code 0 on a fresh isolated clone at `A:\AstatRadon-CommunityApi-Integration-20261207\data`, bound only to `127.0.0.1:55433`; it exercised literal and encoded traversal, ambiguous paths, backslashes, and credential-masked HTTPS URLs. The temporary API ran on `127.0.0.1:17044`. Harness fixture accounts and release rows were verified absent after cleanup, and the cloned database was stopped. The original test cluster and separate TestLab service were left untouched.
- Deployed the tested API DLL (`C0F05C077E7708CBDA6C679465FDDD76D031B417BE1D4EC771B60FF3A6B3E68E`) to `/opt/astatradon/releases/api-20261207-release-url-policy-r1`; `/opt/astatradon/current.rollback-release-url-policy-20261207` points to the prior `api-20261207-owner-release-edit-r1` release. The root-only DLL backup at `/opt/astatradon/backups/release-url-policy-20261207-r1` passed its SHA-256 manifest. The service restarted and reported `ready` with the deployed build hash; Nginx syntax and `/`, `/workspace/`, `/control/`, `/api/releases`, and `/download/release.json` returned valid results. The release catalog and download manifest remained byte-identical (SHA-256 `f44b30992bb471e4eadb4f09c80bd0f8c8affb96dbfc8fd7dcf3ea5a38d174a6` and `a14b51620b54c2a2c6cd8c250485292797433c803e576470c0b70bb059271cae`). No database, site asset, Nginx configuration, account data, or download package changed.

## Owner release editor candidate · 2026-12-07

- Added Owner-only release metadata updates with atomic audit logging, duplicate-version conflict handling, and Control Center edit/cancel controls. The canonical Control Center HTML now synchronizes to API `wwwroot` during builds. The API Release build completed with 0 warnings/errors, all 24 Website regression scripts passed, ServerChecks and Desktop Smoke passed, and generated gzip/Brotli Control Center files match their source.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-owner-release-edit-20261207-r1-candidate.zip`, 148,848,333 bytes, SHA-256 `4F4C6B54FE6F39665A941FC38F80F75202E019314BC1FF32067FCE2CA8BDDF6C`.
- The first paired server prep r1 was invalidated before publication after review found that `admin_audit.target` is an account UUID FK. The corrected endpoint writes a null target and stores the release ID in the reason.
- Corrected server preparation r2: `artifacts/AstatRadon-Server-Release-0.5.0-owner-release-edit-20261207-r2-preparation.zip`, 158,873,501 bytes, SHA-256 `AD4D1EECD5954D6065622EC3A22FB1503C995F1178B4DB003FF6396BAAF1BFD9`. Manifest verification passed for 68 API files, 72 Website files, 11 notices/license files, and exact reconstruction of all 12 Desktop chunks from the 149,550,256-byte r3 archive (`DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`). API DLL SHA-256: `9872A52B285C6191054F22C7A76D8AAADD596A35731129E98853B9124F0BF992`.
- The PostgreSQL integration suite ran to completion with exit code 0 against the isolated local clone on `127.0.0.1:55432`; the API was bound to `127.0.0.1:17043`. It verified all 69 Community routes and Owner release update persistence, duplicate-version conflict/no-corruption, and audit-entry cases. Trusted-device coverage also changes the strict-IP binding after challenge issuance and confirms the login endpoint independently rejects it before allowing a restored-IP retry. Authentication/session rotation and revocation, MFA, password reset, rate limits, image validation, profile privacy, and lookup validation passed. The harness cleaned its fixtures and stopped its test services; production was not used by the integration tests.
- The user-provided test account separately passed API sign-in (200), logout (204), and post-logout refresh denial (401), with no credentials recorded. The Owner API/Control Center delta is published in the production update record above. Full paired release and Desktop visual acceptance remain open; the latest paired Desktop archive still exceeds the VPS free capacity.

## Refreshed paired Website/API candidate · 2026-12-07

- Rebuilt the Website candidate from the current `sites/astatradon/src` and maintained `dist` assets, including the published release-link and Intelligence Map URL guards. Its 12 download chunks reconstruct Desktop r3 exactly (149,550,256 bytes; SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`). Website archive: `artifacts/candidates/AstatRadon-Website-0.5.0-api-url-policy-20261207-r1-candidate.zip`, 148,862,041 bytes, SHA-256 `490B2E0BAC34C1819E90E65DED33FFA8D602B99AD346C171D92BC0E2084B7D39`.
- Published the current Server project for `linux-x64` and built `artifacts/AstatRadon-Server-Release-0.5.0-release-url-policy-20261207-r1-preparation.zip` (158,907,227 bytes; SHA-256 `AFACF76AA63AF001F236B6471C44A3C0653FE0FBAC37540E0ED7E86255202A23`). Its manifest verifies 70 API files, 74 Website files, and 11 license/notice files; `secretsIncluded=false`, no PDB files. The Linux API DLL hash is `5B0A80762FE112E39A7C40A8F3E2858243EF7BBC83B8890CAFC45C545B7D27CA`.
- `Test-ReleaseBundle.ps1` passed the 821-entry Desktop package, exact Website chunk reconstruction, and all server-manifest sizes/hashes. The candidate archives remain local and are not listed for download. Full package publication remains deferred because the VPS has about 101.8 MB free while Desktop r3 alone is 149,550,256 bytes. Visual Desktop acceptance is pending.
# Nexus account blocking production update · 2026-12-07

- Published Website root `/srv/astatradon/releases/site-20261207-nexus-blocks-r1/root` and API root `/opt/astatradon/releases/api-20261207-nexus-blocks-r1`. Rollback symlinks retain `/srv/astatradon/releases/site-20261207-intel-safe-ref-r1/root` and `/opt/astatradon/releases/api-20261207-release-url-policy-r1`.
- Before migration, created and verified the root-only PostgreSQL custom-format backup `/opt/astatradon/backups/nexus-blocks-20261207-r1/astatradon_accounts.dump` (276,910 bytes; SHA-256 `3f93e6ccc371e5bc3fcf3bf2186c0b9b164471184e90c845ca02375cdf6ef397`). The new `astatradon.chat_user_blocks` table exists and has zero rows.
- API build SHA-256: `F4C2D415397D6F212DEAF386A29404F07414CB6BF3A3EB14A2433D3BF10B4CD7`. Published Workspace HTML/CSS/JS hashes match the tested source. Public homepage, Workspace, API release catalogue, and download manifest return HTTP 200; health reports `ready`; unauthenticated `/api/community/blocks` returns HTTP 401. Nginx syntax is valid and API/Nginx/PostgreSQL are active.
- One HTTP 502 occurred during the API restart; health recovered and all subsequent checks passed. Root filesystem has 4,063,121,408 bytes free. The Desktop package, public release manifest, and download chunks were not changed. No production account was used for testing.
- GitHub branch `codex/astatradon-investigations-layout-20261204` contains implementation commit `7589574` and cache-busting/test updates `2102725`.

## Nexus block paired candidates · 2026-12-07

- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-nexus-blocks-20261207-r1-candidate.zip` · 148,862,728 bytes · SHA-256 `3330534351449A49B4FD78D829C6C767679480D6DAD17B216452C0C92E82B31D`.
- Linux x64 server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-nexus-blocks-20261207-r1-preparation.zip` · SHA-256 `5A5C0031486694CEBA72F076D7DE40FA2A2D47509F3710877F149AD22C5C1986`. Manifest verifies 70 API, 74 Website, and 11 third-party license/notice files; no secrets or PDBs.
- `Test-ReleaseBundle.ps1` passed with Desktop r3 (149,550,256 bytes, SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`), exact reconstruction of all 12 Website chunks, and complete server file size/hash verification. These candidates are not listed for public download.
- Root filesystem free space after the live Website/API delta was 4,063,121,408 bytes; the paired preparation package fits. Public Desktop release metadata remains unchanged pending the remaining 0.5.0 acceptance gates.

## Nexus live-event privacy candidate · 2026-12-07

- The already-open Nexus event stream now checks the current authenticated reader and reciprocal block relation before emitting each message ID. A blocked event is withheld; message content remains retrieved only through the separately filtered channel-history API.
- Validation: Release solution build 0 warnings/errors; ServerChecks passed; all 25 Website checks passed; the isolated Community API/PostgreSQL 18.6 harness completed with exit code 0 and 483 PASS assertions, including a live SSE blocked-event probe. Five public DNS/RDAP provider probes returned HTTP 504 and were marked degraded. Fixture accounts and block records were verified absent; the isolated cluster was stopped.
- Candidate: `artifacts/AstatRadon-Server-Release-0.5.0-nexus-live-events-20261207-r1-preparation.zip` · 208,838,966 bytes · SHA-256 `0C134C8D18E06E325C7CC02D8253F23FEC88F7824C66B5F79E63725D62355B26`. Server manifest covers 398 API files, 74 Website files, and 11 license/notice files; no secrets or PDBs. API DLL SHA-256 `F7311918FCF17175B992A55EFB7ADC17706464A6F0FE40C3AEB3D885AD7115DE`.
- Deployed the server-only update to `/opt/astatradon/releases/api-20261207-nexus-live-events-r1`; rollback symlink `/opt/astatradon/current.rollback-nexus-live-events-r1` retains `/opt/astatradon/releases/api-20261207-nexus-blocks-r1`. The verified API DLL hash is active and `/health` reports `ready`; anonymous `/community/blocks` returns 401. Nginx syntax is valid; API, Nginx, and PostgreSQL are active. The Website remains on `/srv/astatradon/releases/site-20261207-nexus-blocks-r1/root` because static assets were unchanged. Homepage and Workspace return HTTP 200. No schema migration, account data, Desktop package, public release catalogue, or download chunk changed. VPS free space after deployment: 4,038,787,072 bytes.

## Public release manifest reconciliation · 2026-12-07

- Read-only public verification streamed the 12 ZIP parts at `https://astatradon.online/download/part-0.bin` through `part-11.bin` into SHA-256 without saving another archive. Total bytes were 149,011,451; reconstructed hash was `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- The Website `download/release.json` and the API's published Beta `0.5.0` row both declare that exact byte count and hash. The archive content hash, manifest hash, and catalogue hash match. The older `0.4.83` API entry remains separate.
- The current public 0.5.0 package is not the selected Desktop r3 candidate (149,550,256 bytes; SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`). Its replacement therefore remains gated; do not mark candidate release/catalog reconciliation complete until final acceptance and the candidate's chunks, manifest, and API entry are switched together.

## Paired candidate refresh · stale-session UI cleanup · 2026-12-08

- Desktop portable candidate: `artifacts/AstatRadon-0.5.0-session-ui-clear-20261208-r1.zip` · 149,550,330 bytes · SHA-256 `561ECD43F8E356B47BED52DB0EFA27A0BC7516C76574E52D442FE5A473EC5A79`.
- Website candidate: `artifacts/release-candidates-20261208/AstatRadon-Website-0.5.0-session-ui-clear-r1-20261208-candidate.zip` · SHA-256 `AC29CBD1163417B7EC51FA76F1728B9732AC51AB409935964372D398527E39CB`. Its 12 download chunks reconstruct the Desktop archive exactly; maintained Website `src/` and `dist/` were not overwritten.
- Linux Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-session-ui-clear-r1-20261208-preparation.zip` · SHA-256 `D6AD2023311E47464DFA79A721A6B371E3D61B60E36507CD997DC2E4E780F8C0`. Manifest covers 398 API and 74 Website files plus 11 license/notice files; `secretsIncluded=false`, no PDB. API DLL SHA-256 remains `F7311918FCF17175B992A55EFB7ADC17706464A6F0FE40C3AEB3D885AD7115DE`, matching the deployed API candidate.
- `Test-ReleaseBundle.ps1` passed with these exact three artifacts. The candidate website is staged only: production public manifest/catalog and download chunks remain unchanged pending the signed-in UI/security acceptance and final owner approval.

## XP history localization · 2026-12-08

- Desktop candidate: `artifacts/AstatRadon-0.5.0-xp-history-labels-r1-20261208.zip` · 149,550,563 bytes · SHA-256 `70051E391F1DB648ACCB06F3A2AE65F2906DF409F7E59454315E328B7DB89FEB`.
- Website candidate: `artifacts/release-candidates-20261208/AstatRadon-Website-0.5.0-xp-history-labels-r1-20261208-candidate.zip` · SHA-256 `C82A705F5B03385C0A291DDE9F91BAAD91AF240B53479B9BC8DF9295277D1877`. Its 12 chunks reconstruct the Desktop candidate. Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-xp-history-r1-20261208-preparation.zip` · SHA-256 `3FC6A8498A82F288BCB9286DB33D51C143CB3CAB76F77100199043DB4070B520`; `Test-ReleaseBundle.ps1` passed for 821 Desktop entries, all 12 Website chunks, 398 API files, and 74 Website files, with no secrets or PDBs.
- Published a static-only Website update to `/srv/astatradon/releases/site-20261208-xp-history-labels-r1/root`. Only `/academy/academy.js` and `/academy/index.html` differ from the prior site root; both previous assets have a root-only backup and the rollback link points to `/srv/astatradon/releases/site-20261207-nexus-blocks-r1/root`. Nginx configuration check passed. Live HTTPS returned 200 for homepage, Academy, the cache-busted Academy script, and API health; the script hash is `7FD2D24A081264050ED61759A499D430D8335C025D5EA9A04FD322F7593563F2`.
- The live public download manifest and API Beta catalogue were rechecked after deployment and still match exactly: 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. No API, database, account data, download chunk, Desktop package, or public release metadata changed. Full 0.5.0 publication remains gated on the remaining acceptance checks.


## XP history localization correction r2 · 2026-12-08

- Review found that the first r1 localization missed the ctf_beginner event code. The source now maps all five CTF tiers; website regression coverage verifies these labels and the cache-busted script reference. Repeated validation: all 26 Website tests passed, Desktop Smoke passed, and the full Release build completed with 0 warnings and 0 errors.
- Rebuilt r2 artifacts: Desktop `rtifacts/AstatRadon-0.5.0-xp-history-labels-r2-20261208.zip (149,550,661 bytes; SHA-256 B97195B8EB4B2370A765A247657513061CBF843E459D98ACC7F689CD5A4B509F); Website `rtifacts/release-candidates-20261208-r2/AstatRadon-Website-0.5.0-xp-history-labels-r2-20261208-candidate.zip (148,863,075 bytes; SHA-256 55D3BEE9297A140D32188D7108D22DF77AC5FE16B75474AD0A96487273893F7F); server preparation `rtifacts/AstatRadon-Server-Release-0.5.0-xp-history-labels-r2-20261208-preparation.zip (208,815,698 bytes; SHA-256 A9D508EA97FF1E979D8D886BD48F0CCE85589B05C0E9218699670BDBBB0CF425). Cross-bundle verification passed: 821 Desktop entries/no PDB; exact 12-part Website reconstruction; 398 API and 74 Website files plus license manifests; no secrets.
- Published only /academy/academy.js and /academy/index.html into immutable root /srv/astatradon/releases/site-20261208-xp-history-labels-r2/root. The exact r1 root is retained at /srv/astatradon/current.rollback-xp-history-labels-r2; r1's prior rollback to the Nexus-blocks root remains. Both served files match local SHA-256, Nginx syntax passes, and live HTTPS requests returned 200 for /, /academy/, the r2 script, /api/health, /api/releases, and /download/release.json. Website and API still agree on the existing public 149,011,451-byte Beta package with SHA-256 DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669; no package, catalog, API, database, or account data changed. VPS free space after r2 is 3,728,461,824 bytes.
- These are local release candidates only; public Desktop release metadata remains unchanged pending the open acceptance gates.

- 2026-12-08 authorization audit follow-up: closed a role-assignment edge case that allowed targeting a confirmed soft-deleted account. Added `deleted_at IS NULL`; a ServerChecks regression also verifies that deleted users remain excluded and the existing hierarchy/Owner protections stay in place. ServerChecks passed and the full Release build completed with 0 warnings/errors. Published the tested Linux API DLL to `/opt/astatradon/releases/api-20261208-role-deleted-target-r1`; root-only rollback DLL backup and `/opt/astatradon/current.rollback-role-deleted-target-r1` retain the prior build. First health probe during restart returned 502; retry returned `ready` with the exact candidate build hash. Public `/`, Academy, API health/catalog, and download manifest checks returned 200; anonymous role assignment returned 401; public release metadata remains matched and unchanged. Candidate server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-role-deleted-target-r1-20261208-preparation.zip` · 208,853,275 bytes · SHA-256 `5BEC7CC02203CB01958195D9FD33DC3C7154D952DC6012804B838A7BF42CE173`. VPS free space after deployment: 3,703,234,560 bytes. Source and this deployment record are being committed and pushed.
## Desktop Overview rendering regression · 2026-12-09

- Reproduced the reported WinUI `COMException` when `UIElementCollection.Add` inserted the overview loading placeholder. Replaced the composite skeleton with a simple accessible loading card; retained guarded UI error reporting. The change addresses the actual insertion path, not just crash containment.
- Validation: full Release solution build completed with 0 warnings/errors; Desktop Smoke passed; manually launched the rebuilt app in guest mode and navigated Arsenal → Overview → Arsenal → Overview. Overview rendered the dashboard widgets on both visits; no error toast or process termination appeared.
- Local source only. No package, Website, API, account data, server state, or public release metadata changed. Full 0.5.0 publication remains gated on authenticated UI review, keyboard/resize/DPI acceptance on DISPLAY2, TPM-backed trust, independent MFA key recovery, and owner acceptance.

## Authenticated Overview status and progression diagnostics · 2026-12-09

- Manual signed-in review confirmed that the account session and role were active while the Overview's API status widget still displayed the guest-mode message left by the earlier guest session. Successful login now resets `guestMode`, sets a connected-session status, and rerenders the dashboard.
- The progression request and rank card both succeeded; WinUI raised COM `0x80004005` only when the overview `ProgressBar` was appended to `UIElementCollection`. Removed that control; current and remaining XP stay visible in the rank card, and the recent-achievements card loads normally. Diagnostic stages record only request boundaries and sanitized exception category/status/HRESULT. Added Desktop Smoke regression assertions for the status reset, diagnostics, and absence of the failing control.
- Validation: full Release solution build passed with 0 warnings/errors; Desktop Smoke and ServerChecks passed. Manually signed into the test account and verified on the second display that rank, recent achievements, and connected session render without an error card. No Website/API/server/package/catalog/account data changed. Full 0.5.0 publication remains gated.

## Website DOM safety update · 2026-12-09

Admin search status/error rendering, the investigation-map empty detail panel, and the public tools' hash/Base64 option lists now build text nodes and DOM elements instead of parsing HTML strings. The source regression test checks these dynamic UI paths. All eight Website tests and 23 JavaScript syntax checks passed.

Published immutable Website release `site-20261209-safe-dom-r1`. Rollback points to `site-20261208-xp-history-labels-r2`; the root-only backup and verification results are recorded in `docs/SITE_DEPLOYMENT.md`. Homepage, Control Center, map, tools, their updated scripts, and API health returned HTTP 200. No API, database, release catalog, or Desktop package changed. GitHub commit: `b613d0c`.

## Production Control Center source parity · 2026-12-09

- Read-only HTTPS checks returned 200 for `/control/` and its versioned `control.js` asset. The live script SHA-256 `F167DC0B6B5266A812DDDFE82B51A747715A33A4911ADD2CD88366B74134060E` matches the canonical Website source byte-for-byte, and the HTML references the expected `20261209-safe-dom-r1` cache key.
- The current live Website therefore already contains the safe DOM update; no deployment was needed for the API mirror correction. Public 0.5.0 Beta metadata remains the existing package while the refreshed candidate is gated.

## Workspace session expiry hotfix · 2026-12-09

- Workspace now clears the authenticated view and credential state when token refresh fails or the retried request remains unauthorized. Event-stream expiry shares the logout cleanup path. Parallel 401s coalesce into one refresh request. Website/API-served scripts match exactly.
- Runtime regressions passed for expired refresh cleanup and concurrent refresh; all 34 Website/tool regression scripts passed, JavaScript syntax and `git diff --check` passed.
- Published `/srv/astatradon/releases/site-20261209-session-expiry-r1/root`; rollback symlink `/srv/astatradon/current.rollback-session-expiry-20261209` targets `/srv/astatradon/releases/site-20261209-safe-dom-r1/root`. Root-only snapshot `/srv/astatradon/backups/site-session-expiry-20261209T033707Z` includes both old files and a verified SHA-256 manifest. Nginx syntax and API/Nginx/PostgreSQL active checks passed. Public `/`, `/workspace/`, cache-versioned Workspace JS, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; API health is `ready`; served JS SHA-256 is `80B2608758961050C89A364B373BDB815B3EE242FD245E70E80FB0C164927AA3`, matching source. Release catalog and manifest still agree at SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`, 149,011,451 bytes. No API/database/account/catalog/Desktop changes.
- Full 0.5.0 package publication remains gated by remaining hardware, independent recovery, UI and owner acceptance items.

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

## Desktop responsive shell correction · 2026-12-09

- Corrected a narrow-window layout bug: page navigation no longer reopens the context pane below 1280 DIPs, and ASTAT Gateway remains free of that pane. Desktop Smoke passed with the added regression guard; Release solution build passed with 0 warnings/errors.
- This Desktop-only source change does not alter website assets, API behavior, database schema/data, published release metadata, or production Website. The Website/server candidate refresh is complete; GitHub push is pending. Full 0.5.0 publication remains gated by the recorded hardware, independent recovery, signed-in ownership UI, and owner-acceptance checks.
- Paired candidates are now refreshed and cross-verified: Desktop `artifacts/AstatRadon-0.5.0-responsive-shell-20261209r1-win-x64.zip` (149,549,889 bytes; SHA-256 `4BC974A46742CCA3FD34E6D841C4E366E50725857D6C7633F28436D4DDCCECBD`); Website `artifacts/candidates/responsive-shell-20261209r1/AstatRadon-Website-0.5.0-responsive-shell-20261209r1-candidate.zip` (148,862,328 bytes; SHA-256 `18DFFEEAA5910C1B74D14747175AE411C0A5AE94D82AEE678CFCD85CB609C3A5`); server preparation `artifacts/AstatRadon-Server-Release-0.5.0-responsive-shell-20261209r1-preparation.zip` (208,831,023 bytes; SHA-256 `4C11CB962FB49F963086358D0CE19865470602FE8F7948C82D3944C187AD1176`). Cross-bundle verification passed 821 Desktop entries, all 12 Website chunks reconstructing the exact Desktop archive, and 398 API plus 74 Website files; no secrets/PDBs. API content was reused unchanged from the verified prior preparation. No production publication.

## Candidate update channels · 2026-12-09

Desktop Settings now save the selected Stable, Beta, or Alpha channel locally. Release history and newest-version checks follow that selection; malformed saved values fall back to Stable. Automatic installation remains disabled until publisher signature verification is available.

Validation: full Release solution build (0 warnings/errors), all Desktop Smoke checks, and `git diff --check` passed. Refreshed local candidate artifacts:

- Desktop: `artifacts/AstatRadon-0.5.0-settings-channel-20261209r1-win-x64.zip` · 149,551,188 bytes · SHA-256 `EAF93301C7D24C6016EF82384D933861A631CA00423405C5563F915D7F3FE296`.
- Paired Website: `artifacts/candidates/settings-channel-20261209r1/AstatRadon-Website-0.5.0-settings-channel-20261209r1-candidate.zip` · 148,863,912 bytes · SHA-256 `0C187757F997DDD3BF96EF2E33B2193036F1A015915839AA90ABE4724C6DA61C`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-settings-channel-20261209r1-preparation.zip` · 208,832,866 bytes · SHA-256 `7DDDD3037B18E7F1A3F932AEEF30B47F287B609C0C84F245336EE91E041A6F56`.

Bundle verification confirmed 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop package, and 398 API plus 74 Website files. No secrets/PDBs were included. This candidate is not deployed; production metadata and downloads remain unchanged. Global acceptance gates remain open.

## Website Alpha-channel filter · 2026-12-09

The public Releases page now exposes the API-supported Alpha channel in its filter while retaining Experimental for existing catalog entries. All 27 Website regressions passed, including Alpha filtering; live homepage, Releases, API health/catalog, and package manifest returned HTTP 200. The live Releases page matches the local source SHA-256 `5452e6dc4fb9aca90d59c497d78f667431e98bf01fdd05d3ea7e59423cde9dd2`.

The site was published as immutable root `/srv/astatradon/releases/site-20261209-alpha-channel-r1/root`; root-only backup is `/srv/astatradon/backups/site-alpha-channel-20261209-r1`, and rollback link `/srv/astatradon/current.rollback-alpha-channel-20261209` points to the prior regex-worker release. Nginx syntax passed; Nginx, API, and PostgreSQL are active. No API binary, database, account record, release catalog, or Desktop download metadata changed.

The paired local Website and server preparation bundles were refreshed and verified; the public catalog/download manifest remains unchanged. This does not close the remaining 0.5.0 owner, hardware, and acceptance gates.

## Localized update channels · 2026-12-09

Desktop update channel labels now display in Russian while preserving Stable/Beta/Alpha API keys for storage and filtering. The selector restores its selection only after options are populated. Full Release build passed (0 warnings/errors) and Desktop Smoke passed. Fresh Desktop, paired Website, and server preparation candidates were built and bundle-verified; no production package metadata was changed.

- Desktop SHA-256 `2AD8C4631AFCF9198C5D43E0FB7D76AEFDABE8F207E991B650E9B0B3D3FDD6B1` (149,551,485 bytes).
- Website SHA-256 `1F4AA7998A0AB4236C621AD502833568C6F4824FA76A0EB5EBBB9606DBEC0E12` (148,864,001 bytes).
- Server preparation SHA-256 `F3B71EB4352399BEB5598B63AAEABFE5C55F094A1D835EA063C63B55351217F3` (208,833,656 bytes).

Full release acceptance remains gated.

## Production release preflight · 2026-12-09

- Read-only HTTPS comparison confirms the current Website download manifest and API catalog agree on version `0.5.0`, channel `Beta`, size `149011451`, and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669` (one matching API entry among two). This is metadata agreement; no package chunks were re-downloaded in this check.
- Read-only, host-key-pinned VPS check confirms `/` has `3,519,893,504` bytes of free disk space and Nginx, API, and PostgreSQL are active. This establishes disk headroom for staging only; it does not establish RAM headroom. The separate memory preflight must pass immediately before staging or switching packages.
- The full candidate remains unpublished until authenticated UI/ownership review, TPM hardware validation, independent MFA key recovery, full security/UI acceptance, and owner release acceptance are complete.


2026-12-09 Desktop channel-matched download checkpoint: full Release build, Desktop Smoke, and paired-bundle verification passed. Desktop download is available only when selected channel and API/Website channel-version-size-SHA metadata agree. New candidates are local staging; production metadata and downloads remain unchanged. See docs/PLATFORM_OVERHAUL_0.5.0.md.


2026-12-09 Cross-suite acceptance checkpoint: Release solution build, Desktop Smoke, 27 Website checks, ServerChecks, isolated PostgreSQL/API integration (488 PASS; exit 0), and Mailpit registration/email/password recovery flow passed. No public release metadata changed. Remaining release gates are documented in docs/PLATFORM_OVERHAUL_0.5.0.md.


2026-12-09 Reproducible candidate refresh: regenerated paired Desktop/Website/Server artifacts from committed source a29001; embedded Desktop ProductVersion now matches that source commit. The candidate verifier passed with no secrets or PDBs. Artifacts remain staged; production catalog and downloads are unchanged.


2026-12-09 Second-display smoke note: authenticated navigation succeeded on the user's 24-inch display and the test session was signed out afterward. The available app was a historical 1.0.0 build; its Releases page showed a catalog error despite the public endpoints returning HTTP 200. Current 0.5.0 visual acceptance remains open pending re-test on the release candidate.


2026-12-09 gate recheck: public routes all returned HTTP 200, API and download manifest remain in sync on the existing Beta 0.5.0 package, and the 8-project NuGet vulnerability audit found none. The Windows host has no TPM, so hardware Device Trust acceptance remains open. Production release metadata remains unchanged.

2026-12-09 signed-in UI follow-up: the current packaged 0.5.0 candidate successfully signed in the test account on DISPLAY2. Its Releases view matched the API catalog with the Website manifest, and Stable selection correctly withheld the Beta download. On a separate source build, Settings and read-only admin pages loaded; update channel was restored to Stable, and the test account was signed out. Login audit events remain in server history. Full non-admin/accessibility/DPI review, TPM testing, independent MFA key recovery, and owner release acceptance remain open; no production package/catalog change was made.

2026-12-09 responsive/keyboard check: on DISPLAY2, the separate source Release build (assembly version 1.0.0, not the packaged 0.5.0 candidate) kept Gateway and guest Arsenal readable at 960×1040; card grids wrapped and the context pane was hidden. Tab/Enter reached guest mode and local Academy/CTF navigation. Visible focus moved through the auth controls, but captured UI Automation focus stayed on email, so screen-reader focus sync remains unverified. Signed-in narrow-width layout and alternate DPI scales remain open. The window was restored to 1920×1040; no tool/CTF answer or account mutation occurred.

2026-12-09 live recheck: homepage, API health, API release catalog, and Website manifest returned HTTP 200; API health was `ready`. The API Beta 0.5.0 entry and Website manifest match at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. No production package or metadata changed.

2026-12-09 public-disclosure regression recheck: the public source audit passed across 161 Website/Desktop text sources; no development-tool or recovery-history disclosures were found. No static deployment was needed.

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

2026-12-09 CVE feed issue confirmed against production: `/intel/cve` reported 442,712 matches but returned 1988–1990 records as its first “latest” results because NVD defaults to ascending publication order. Added a bounded last-page selection using `totalResults`/`startIndex` and newest-first ordering. `ServerChecks` and API Release build passed (0 warnings/errors); the full solution build was stopped because an open Desktop process locked shared output. Linux x64 API publish completed. Website and Server candidate bundle verification passed. Static Website already consumes the updated API route. Public Beta package/catalog and Desktop package remain unchanged pending the remaining 0.5.0 acceptance gates.

2026-12-09 production API update completed: release api-0.5.0-cve-latest-20261209r1 is active, with the previous immutable API release retained behind a rollback symlink and a root-only target/checksum record. Health returned ready; public Website homepage returned 200; /intel/cve now returns the newest 12 NVD records in descending publication order (2026-12-08 23:18:31 through 23:18:28) instead of beginning with 1988–1990 records. Website static files and release manifest, database, accounts, Nginx config, and Desktop download were not changed. See docs/SITE_DEPLOYMENT.md for exact paths and hashes.

2026-12-09 API r2 follow-up: the NVD totalResults count now safely falls back to the returned page length when omitted by upstream. ServerChecks and API Release build passed. Active API is api-0.5.0-cve-latest-20261209r2 (health ready, build 64A72C9BCEC710F747DE18F2D538420D0E0DF3333D032E40FC2301CD453AAD02); the r1 build is its rollback target. Live /intel/cve still returns 12 newest-first records; Website manifest and Beta package hash remain unchanged. Candidate bundles were refreshed and verified; no full 0.5.0 publication occurred.

2026-12-09 API r3 parser hardening: `totalResults` is now type/range checked and safely falls back to the returned vulnerability array length. Six fixtures, ServerChecks, and API Release build passed. API deployed to `api-0.5.0-cve-count-robustness-20261209r1`, active DLL SHA-256 `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. Health is ready; Website homepage/Intelligence page return 200; live NVD route returns 12 newest-first records. Previous r2 stays in the root-only rollback link and state record. Static Website and Beta package/catalog metadata did not change. Source commit `a31904f` was pushed to the active GitHub branch.
## Imported tool DNS rebinding hardening · 2026-12-09

- Desktop ZIP URL downloads now validate and connect directly to the same resolved public IP, closing the DNS rebinding gap in the previous preflight-only address check. Normal HTTPS certificate/hostname verification, disabled redirects, and disabled proxy use are retained.
- Desktop Smoke passed with public IPv4/IPv6 and private/loopback/link-local/CGNAT/reserved/documentation range regression checks. Although the shared Release output was locked by Desktop process 9516, an isolated build checkout completed the full Release solution build with 0 warnings/errors and produced a matching Desktop/Website/server candidate set. All 27 canonical Website and 8 Website-tool regression scripts passed; bundle verification passed with 821 Desktop entries, 12 exact download chunks, 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- Candidate Desktop: `artifacts/AstatRadon-0.5.0-dns-pinned-20261209r1-win-x64.zip` · 149,552,717 bytes · SHA-256 `40C0A1EE3BF13E0C32E272695A8FC323CCA6BC6C07B6B6F3485C2376C6F19265`.
- Paired Website: `artifacts/candidates/dns-pinned-20261209r2/AstatRadon-Website-0.5.0-dns-pinned-20261209r2-candidate.zip` · 148,865,759 bytes · SHA-256 `C2EA8CA770575AD5C2EC6E839AC00C2735538DA92268522035D77DFBB49DB4E7`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-dns-pinned-20261209r2-preparation.zip` · 158,905,512 bytes · SHA-256 `AE76D8998F7552C8C4E6A745D9B24634640012559968F032109CDFA1FB8B6B58`.
- Production Website, API, release catalog, and public package remain unchanged. Candidate publication is still gated by second-display package review, non-admin UI ownership, TPM hardware, independent MFA key recovery, accessibility/DPI checks, and final owner acceptance.

## MFA enrollment step-up authentication · 2026-12-09

- The API now requires the current account password before it creates a pending MFA authenticator secret. Missing and incorrect passwords are rejected before any enrollment state is written.
- API Release build and ServerChecks passed. The full Community API/PostgreSQL integration harness passed against an isolated test-cluster copy on loopback; MFA enrollment, secret-key fail-closed behavior, login/recovery flows, replay protection, and Device Trust were exercised. The test API and PostgreSQL clone were stopped; production was not used.
- Production API and Website were not changed. The shared-output build was blocked by the already-running Desktop process, which remains open; a separate-output full Release build passed with 0 warnings/errors and Desktop Smoke passed. The refreshed server preparation ZIP is 158,929,327 bytes, SHA-256 `6D67630BAF2FA8D2689DD6256929BB3822F90A3F877D5256D8D8A30B027FA2C1`, and its manifest verifier passed. Full publication remains gated by the outstanding acceptance checks.

## MFA endpoint throttling candidate · 2026-12-09

- Candidate source adds `/account/mfa/enroll`, `/account/mfa/confirm`, and `/account/mfa/disable` to the 10 requests/minute per source-IP-and-endpoint authentication limiter.
- ServerChecks passed, including the MFA route guard and a test-host request verifying actual HTTP 429 enforcement after the configured threshold; API Release build passed with 0 warnings/errors. Production API was not deployed while the VPS has about 37 MiB available RAM and no swap. Rebuild and revalidate the paired release candidate before any future API publication.
- Paired server preparation is now ready: `artifacts/AstatRadon-Server-Release-0.5.0-mfa-throttle-20261209r1-preparation.zip` · 158,932,070 bytes · SHA-256 `810F7362D095CC6DFD83394C166BCDCF93FE985674538B56E232BCC314AED051`; API DLL SHA-256 `3B3F6227A2B74A621A9AE389846AE1429464EC5D97DACB18A699E00E9F1CAE29`. Bundle verification passed against Desktop dns-pinned r1 and Website dns-pinned r2.

## MFA endpoint throttling candidate r2 · 2026-12-09

- Normalized case and trailing slashes before authentication route matching and limiter partitioning. Regression coverage confirms percent-encoded, mixed-case, and trailing-slash route variants share the same source-IP and endpoint bucket.
- Server prep `artifacts/AstatRadon-Server-Release-0.5.0-mfa-throttle-20261209r2-preparation.zip` · 158,932,278 bytes · SHA-256 `BC381DDFB7F483C1F9EC58212D28AC37FEA65210086899CB1253EB0D8C5D4ACA`; API DLL SHA-256 `9A9E659000F45B0C01B148F1ABC1CF2AA8B9E99B1A6758FEF79AB9448E2B507A`. Cross-bundle verification passed against Desktop dns-pinned r1 and Website dns-pinned r2. Not deployed; production API restart remains gated by VPS memory.

## Nexus brand Website publication · 2026-12-09

- The static Website-only update is live at `/srv/astatradon/releases/site-20261209-nexus-brand-r1/root`; active `/srv/astatradon/current` resolves there. Rollback `/srv/astatradon/current.rollback-nexus-brand-20261209r1` targets `/srv/astatradon/releases/site-20261209-workspace-mfa-r1/root`.
- Patch archive SHA-256: `8274b5ef1acf1afdf866443583c74cdbcf3f8a1d809c466706b1fad5fc64d48a`; 18 changed files, 74 total Website files. The unchanged public r10e package manifest still binds Desktop 149,011,451 bytes / SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Nginx syntax passed before/after the atomic symlink switch. Public `/`, `/workspace/`, `/control/`, versioned Russian localization, and `/health` returned HTTP 200; health reported `ready`. No API, PostgreSQL, Nginx configuration, package/catalog, or Desktop download was changed, and no service was restarted/reloaded. Latest host snapshot was about 20 MiB available RAM, no swap, and 3.03 GiB free disk; recheck before further production operations.
- Browser visual review was interrupted by the user's physical Escape key; HTTP/hash acceptance passed, but visual acceptance remains open. See `docs/PLATFORM_OVERHAUL_0.5.0.md` for the detailed static file and served-hash checks.

## Profile image decode memory guard · 2026-12-09

- Candidate source limits concurrent profile image decoding to one request process-wide and returns HTTP 429 with `Retry-After: 1` when another image-bearing update is being decoded. Text-only profile updates remain unaffected.
- ServerChecks, all 28 Website checks, all 8 Website-tool checks, Linux x64 API Release publish, and `git diff --check` passed.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-profile-image-gate-20261209r1-preparation.zip` · 158,932,795 bytes · SHA-256 `A4BFE6B45E7917C8991509C7847A1C3017D13577EC1B3008F19FDC9DD976C759`; API DLL SHA-256 `4F704A26D1EDF0AB95BCDAAC9AA953ADD8A040A3197F99D1A593AE5ED6C35E50`. Cross-bundle verification passed against Desktop DNS-pinned r1 and Website DNS-pinned r2.
- Not deployed. VPS RAM was last observed critically low (about 26 MiB available, no swap); recheck after the planned memory upgrade before considering an API restart. No static Website change was needed for this API-only update.

## Login timing enumeration guard · 2026-12-09

- Unknown or ineligible account logins now run the same password-hash verification work against a random dummy hash before returning the existing generic HTTP 401. This reduces email-account enumeration by response timing.
- ServerChecks and the API Release build passed with zero warnings/errors. The isolated Community/PostgreSQL integration service was unavailable in this checkout and was not rerun.
- Superseding server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-auth-timing-20261209r1-preparation.zip` · 158,933,228 bytes · SHA-256 `136ED9C813CEB8030E7208B0126A939CF39BC533D2D5BE8FC8B9A277E040AE7B`; API DLL SHA-256 `170AE60C8899BFFB4BD24FB9EA15AFD576FA46A86E9B404E04A8C41E8B6589A4`. Candidate integrity check passed against Desktop DNS-pinned r1 and Website DNS-pinned r2.
- Not deployed; production API restart remains gated on a safe VPS memory level. No static Website or release-catalog change was needed.

## Registration and resend privacy on mail failure · 2026-12-09

- Eligible-address resend failures and first-registration confirmation failures now return the same generic HTTP 202 used for unknown/duplicate addresses. Failed sends leave pending confirmation data unchanged because those transactions are not committed.
- ServerChecks, the API Release build (zero warnings/errors), Linux x64 publish, and paired candidate verification passed. The isolated PostgreSQL/Mailpit integration environment was not available locally, so SMTP failure was source-guarded but not exercised end to end.
- Latest server prep: `artifacts/AstatRadon-Server-Release-0.5.0-auth-enumeration-20261209r3-preparation.zip` · 158,933,892 bytes · SHA-256 `D53C63FF747FCD718FAC90A12C12E2F335BBC231FBB59097636D68BB702A3466`; API DLL SHA-256 `604B5BDD50B0CBE5774CCA0A6F67708E22C3E3D41C54CD080C21A1D6A7ABFAAE`.
- Not deployed; production RAM remains below the API restart guard. Website files and public release metadata are unchanged.

## Production API availability check · 2026-12-09 11:26 UTC

- HTTPS `/` and `/control/` returned 200; `/download/release.json` returned 200. `/releases`, `/health`, `/api/health`, and `/api/releases` returned 502.
- A read-only SSH snapshot found about 68 MB available RAM, no swap, and a recent kernel OOM kill affecting a PostgreSQL worker. Systemd reported the API, Nginx, and PostgreSQL services active, but public API requests remained unavailable on a later check.
- No service, database, or release was changed. Additional SSH sessions and restarts are deferred while memory remains critically low. The Website static root and download manifest remain available; the API-backed Releases view is degraded.

## Community API integration recheck · 2026-12-09 11:49 UTC

- Ran the complete `scripts/Test-CommunityApi.ps1` against a newly initialized, isolated PostgreSQL 18.6 UTF-8 test cluster bound to `127.0.0.1`, with local-only Mailpit. The full authentication, MFA and recovery, Device Trust, authorization, community, support, academy, profile-image, and intelligence-route scenarios completed without test failures.
- RIPEstat returned HTTP 504 during one external-provider check; the API correctly reported provider unavailability and did not fabricate data. This was an upstream degradation, not a local test failure.
- The first disposable cluster used Windows-1251 and was rejected by the UTF-8 application; it was left intact. The successful retry used a separate UTF-8 cluster. Both isolated PostgreSQL clusters and the Mailpit process were stopped after testing; no production service, database, account, or release was touched.
- This closes the end-to-end integration gap for the auth/privacy changes documented above. SMTP failure itself remains source-guarded rather than simulated end-to-end. Production API recovery, deployment, and visual review remain open gates.

## Release regression sweep · 2026-12-09

- All 28 Website regressions, all 8 Website-tool regressions, the complete Desktop Smoke suite, and ServerChecks passed. ServerChecks was rerun sequentially after a temporary shared-build-file lock from overlapping .NET builds; the successful rerun exited cleanly.
- Source and integration verification is current for this branch. Production API recovery, hardware TPM validation, independent MFA key recovery, full signed-in visual/accessibility review, and owner acceptance remain open. No public Website or release artifact changed in this regression-only update.

## PostgreSQL pool memory bound · 2026-12-09

- The API now defaults to at most 16 pooled PostgreSQL connections, keeps no minimum warm connections, prunes connections idle for 60 seconds every 15 seconds, and accepts an optional `Database:MaxPoolSize` setting clamped to 1–64. This reduces the number and idle lifetime of database workers the low-memory VPS can accumulate; it does not by itself repair the current public 502 outage.
- ServerChecks verifies defaults, clamping, and preservation of connection credentials and application name. API Release build passed with zero warnings/errors; the complete isolated Community API/PostgreSQL/Mailpit suite passed, including the authenticated API and rate-limit cases.
- The rate-limit integration check now submits a concurrent burst so a minute-boundary crossing cannot let sequential attempts pass across adjacent fixed windows.
- The public intelligence-response cache is now capped at 16 MiB total and 2 MiB per entry (previously 64 MiB/4 MiB). Oversized responses still return normally but are not retained. Smoke tests assert these defaults; API, full Release solution, Desktop Smoke, ServerChecks, and isolated Community API/PostgreSQL/Mailpit integration passed.
- Refreshed framework-dependent server preparation `artifacts/AstatRadon-Server-Release-0.5.0-db-pool-20261209r4-preparation.zip`: 158,901,236 bytes; SHA-256 `9DB45E9C63D8910ECA26E5AB88D890DE56A125C8B1D3BE117ADCE0E44B2A9CE8`. API DLL SHA-256 `86E61F6420A6DC362CEA9C9D9133066E728665A71ECE40FDC282613016E39265`. The bundle verifier confirmed 69 API files, 74 Website files, 821 Desktop entries, all hashes, and no secret/PDB entries.
- After the API change, the entire Release solution built with zero warnings/errors and the complete Desktop Smoke suite passed. The Website source was unchanged; all 28 Website and 8 Website-tool regression checks passed immediately before this API-only update.
- Not deployed; current production health and memory restrictions remain in force. The paired public Website package and Desktop archive were unchanged.

## Integration regression update · 2026-12-09

- All 491 isolated Community API/PostgreSQL/Mailpit integration assertions passed, including HTTP rejection of an over-budget 2048×1025 PNG before decode.
- No production service or data changed. Production deployment remains deferred because the VPS previously had only 28 MiB available RAM and no swap.

## Live catalog consistency · 2026-12-09

- Read-only HTTPS checks returned HTTP 200 for the public home page, Control Center, health endpoints, release catalog, and Website release manifest. API health reports `ready`.
- Beta 0.5.0 catalog and manifest match exactly at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- No deployment or production mutation occurred; this status check does not satisfy the remaining acceptance gates.

## Desktop authentication smoke check · 2026-12-09

- The provided test account signed into the current Desktop candidate and loaded the authenticated dashboard with server-backed identity/Administrator role data. Account-menu sign-out returned to the login screen.
- No settings or user data were modified. This does not satisfy non-admin UI/authz, hardware-backed Device Trust, MFA-key recovery, accessibility/DPI, or final-owner gates.

## Desktop admin-navigation policy · 2026-12-09

- Desktop administrative navigation now delegates to a fail-closed policy that maps each route to its server-computed capability. Logout clears the capability snapshot. Direct policy coverage includes all seven admin routes, guests, absent grants, unrelated grants, and unknown route names.
- Full Release solution build passed with 0 warnings/errors; Desktop Smoke passed 107 checks.
- Desktop candidate: `artifacts/AstatRadon-0.5.0-admin-nav-20261209r1-win-x64.zip` · 149,552,996 bytes · SHA-256 `50C5E6DF88D0C8BA7DD20A9223229F8F4362D77DBF85934B830EAB4C019B5AD6`.
- Matching Website candidate: `artifacts/candidates/admin-nav-20261209r1/AstatRadon-Website-0.5.0-admin-nav-20261209r1-candidate.zip` · 148,866,299 bytes · SHA-256 `0E74C98C393129DA79BCED9D31BE112F6EFBA5A9A090855B237A365416BF157A`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-admin-nav-20261209r1-preparation.zip` · 158,878,097 bytes · SHA-256 `9728ADF6E7890E62379FAE3A83FA00B294A329AD2474C63362A7BD1FE8EC95D0`. API DLL SHA-256 remains `C9E6090C35E84B2F58533A636CD7EE2967139D622B1DD4829058E493D7C715D3`.
- Cross-bundle verification passed: 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop archive, 69 API files, 74 Website files; no secrets/PDBs. Local candidates only; Website source, public catalog/package, API, database, and production services were not changed.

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

## Control Center capability fetch fail-closed · 2026-12-09

- Newsroom and Support visibility already required server capability value `true`; their initial data requests now apply the same strict check. This prevents truthy malformed values from initiating protected API requests.
- Refreshed the Control Center cache key and all plain/gzip/Brotli copies. The immutable static root is `/srv/astatradon/releases/site-20261209-capability-fetch-r1/root`; the exact previous root remains `/srv/astatradon/current.rollback-capability-fetch-20261209r1` → `/srv/astatradon/releases/site-20261209-nexus-brand-r1/root`. Six previous assets are preserved in root-only backup `/srv/astatradon/backups/site-20261209-capability-fetch-r1`; its SHA-256 manifest passed before the switch.
- `nginx -t` passed. Live HTML and JavaScript matched the staged candidate byte-for-byte; homepage, `/health`, `/api/health`, and `/download/release.json` returned HTTP 200. No API restart, database change, or release-catalog/package update occurred. All 28 Website tests and 8 Website-tool tests passed.
## Follow-up production API availability · 2026-12-09

- After the static Control Center update, a later check found public `/health`, `/api/health`, and `/api/releases` at HTTP 502; `/`, `/control/`, and `/download/release.json` remained HTTP 200. Read-only SSH found Nginx/API/PostgreSQL active, about 45 MiB available RAM, no swap, and a kernel OOM record for the API worker. The API is under systemd supervision, with the current process active.
- No restart or API/database deployment was performed. Recheck after the planned VPS memory increase; retain the API deployment guard until capacity and public health are stable.

## Control Center expired-session cleanup · 2026-12-09

- Fixed the Control Center's stale privileged-content behavior after authentication expiry. Refresh requests are coalesced; invalid/missing replacement tokens fail closed; an unrecoverable 401 clears access/refresh tokens, credentials, account identity, and protected views. The admin shell remains hidden if its initial server capability request ends the session.
- Added runtime coverage for expired refresh, hidden protected panels, cleared login form and account identity, plus concurrent 401 responses sharing one successful refresh. All 28 Website regression checks and 8 Website-tool checks passed; the API-served static copies and gzip/Brotli variants pass parity/decompression checks.
- Published the static-only site root `/srv/astatradon/releases/site-20261209-control-expiry-r1/root`; rollback is `/srv/astatradon/current.rollback-control-expiry-20261209r1` and the root-only verified backup is `/srv/astatradon/backups/site-20261209-control-expiry-r1`. Public homepage, Control Center, and versioned assets returned HTTP 200 and match the candidate hashes. `nginx -t` passed.
- At deployment time API health timed out/returned 502 and available RAM was 22 MiB with no swap. No API restart, API/database/account change, or release-catalog/package update was made. API deployment remains gated pending more memory and stable health.

## Control Center support attachment session handling · 2026-12-09

- Binary Support attachment fetches now share the Control Center's authenticated response handler, including token refresh, concurrent-refresh coalescing, and clearing protected content after unrecoverable 401. Added runtime regression for a stale attachment request successfully retrying with the rotated session.
- All 28 Website and 8 Website-tool checks passed. Published static immutable root `/srv/astatradon/releases/site-20261209-control-expiry-r2/root`; root-only verified backup `/srv/astatradon/backups/site-20261209-control-expiry-r2`; rollback `/srv/astatradon/current.rollback-control-expiry-20261209r2` → r1. Nginx syntax passed; live HTML/JS SHA-256 matched the candidate.
- No API service restart, API binary, database, account, public catalog, package, or Desktop change. API health was already intermittently 502 amid low RAM/no swap; broader release acceptance remains gated.

## Post-publication health and manifest recheck · 2026-12-09

- Read-only HTTPS checks later returned HTTP 200 for `/`, `/control/`, the versioned Control Center script, `/api/health`, `/api/releases`, and `/download/release.json`. Live HTML/JavaScript hashes match the deployed r2 root.
- API catalog and public manifest still agree: Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`. No package or metadata changed.
- Nginx/API/PostgreSQL are active; available VPS RAM is about 30 MiB with no swap. API returned healthy HTTP responses without a manual restart, but API deployments remain gated until capacity is improved.

## Paired candidate refresh · Control Center support session path · 2026-12-09

- Refreshed local Website candidate from the current source, including Control Center session cleanup and shared binary attachment refresh handling. Website candidate: `artifacts/candidates/control-expiry-20261209r2/AstatRadon-Website-0.5.0-control-expiry-20261209r2-candidate.zip` · 148,866,778 bytes · SHA-256 `5359B9750B06C06FE6B2A475055AA5FC4163D7790E3FB662E8B77FE04D24978B`.
- Paired Desktop archive remains `artifacts/AstatRadon-0.5.0-admin-nav-20261209r1-win-x64.zip` · 149,552,996 bytes · SHA-256 `50C5E6DF88D0C8BA7DD20A9223229F8F4362D77DBF85934B830EAB4C019B5AD6`. Website contains 12 chunks reconstructing that exact archive.
- Refreshed server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-control-expiry-20261209r2-preparation.zip` · 158,880,798 bytes · SHA-256 `6E937B69D55FC8C2AC764E052038A89F9745CEEC3E2FF86D208C5902EC529870`; API DLL SHA-256 `C9E6090C35E84B2F58533A636CD7EE2967139D622B1DD4829058E493D7C715D3`. Bundle verifier passed: 821 Desktop entries, 69 API files, 74 Website files, complete Notices, no PDBs/secrets.
- Local preparation only. Public Website, API, database, release catalog, and Desktop download were not changed. Remaining TPM, independent MFA key recovery, signed-in non-admin/accessibility/DPI review, memory capacity, and owner-acceptance gates remain open.

## Device Trust MFA enrollment · 2026-12-09

- Matching local Desktop, Website, and Server candidates were rebuilt and verified; no public package, catalog, API, or account data was changed.
- Desktop: `artifacts/AstatRadon-0.5.0-device-mfa-20261209r2-win-x64.zip` · 149,553,644 bytes · SHA-256 `542090CC81F2BCD09EA56D759CB4E3534604015A8C40B1AEB635470B34FC4F1E`.
- Website: `artifacts/candidates/AstatRadon-Website-0.5.0-device-mfa-20261209r2-candidate.zip` · 148,867,334 bytes · SHA-256 `9ED60457B82E3AD7F68DAD7D0461BD614E8B304BF3F363A4D8C127FF3C029220`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-device-mfa-20261209r2-preparation.zip` · 158,942,871 bytes · SHA-256 `890D90E5E3343EC45B54462E409A154939D2D1FEF19BE0933FCF273C8651FF2E`; API DLL SHA-256 `F9526BFE4257E1A7BFEEE0A4AA524624E01D55C31FADA13885EC2F907ACEFFF3`.
- `Test-ReleaseBundle.ps1` passed with 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop ZIP, 70 API files, 74 Website files, complete license notices, and no secrets/PDBs. The candidates remain unpublished until all external acceptance gates close.

## Candidate refresh · profile loading feedback · 2026-12-09

- Desktop shows an accessible loading card while Identity profile data is fetched and ignores results that return after navigation. Release build (0 warnings/errors), Desktop Smoke, ServerChecks, 27 canonical Website regressions, 8 Website-tool checks, and bundle verifier passed.
- Desktop: `artifacts/AstatRadon-0.5.0-profile-loading-20261209r3-win-x64.zip` · 149,553,956 bytes · SHA-256 `5041730E4CE3EA61A35FDBC8A24790B0BDC17BC5F0736BBC58D64DB1165AB5D3`.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-profile-loading-20261209r3-candidate.zip` · SHA-256 `669284EFBA0C901D1490882BEA60EF45EFCB12BCB36B8F954BD119BB8FCB64B9`; its 12 chunks reconstruct the exact Desktop archive.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-profile-loading-20261209r3-preparation.zip` · SHA-256 `60144E1D987017DC7BE6CDC242E40A0AAEBBBF3A3C643D67E315FAF2AFBBCFEA`. Verifier passed for 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- Local candidates only. Public Website/catalog, API, database, and VPS remain unchanged. The new loading state has not been visually confirmed in an authenticated candidate session; TPM, independent MFA-key recovery, non-admin/accessibility/DPI review, VPS capacity, and owner acceptance remain open.

## Candidate refresh · centralized Russian Desktop resources · 2026-12-09

- Desktop shell labels, page names, navigation groups, context panel, language guidance, and Arsenal Threat Intelligence display text now come from the centralized Russian resource file. User-facing breadcrumbs use localized page labels; internal route and catalog keys stay stable. Settings accurately identifies Russian as the default and states that other translations are not yet available.
- Release solution build passed with 0 warnings/errors. Desktop Smoke passed after the final resource changes. ServerChecks and 28 Website regressions plus 8 Website-tool checks passed earlier in this work cycle. Candidate bundle verification passed: 821 Desktop entries, 12 Website chunks reconstruct the exact Desktop package, 70 API files, 74 Website files, complete notices, and no secrets/PDBs.
- Final local Desktop candidate: `artifacts/AstatRadon-0.5.0-ru-localization-20261209r5-win-x64.zip` · 149,556,665 bytes · SHA-256 `FC78A2BD2BA9929DB822EEF307BFE9444D0E2C3DF6D3F69E1AFC9CD076EB6D49`.
- Matching Website package: `artifacts/candidates/AstatRadon-Website-0.5.0-ru-localization-20261209r5-candidate.zip` · SHA-256 `62576FFB8128B53F9109DDB548D9E038AE3392A13AC29B6C29FDF982688AA5A7E`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-ru-localization-20261209r5-preparation.zip` · SHA-256 `A110F64E51E6F209F737F87168410AF3E2C2F79F64934AC80A05DD060E55D36A`.
- Visual spot check confirmed the Russian Gateway, guest Arsenal, and Overview on the secondary display. The app stayed in guest mode; no account or user data changed. Other-page visual review, accessibility/DPI acceptance, and authenticated role acceptance remain open. No public Website/package/API/DB/VPS update occurred; the release is still gated by host memory capacity and remaining owner acceptance requirements.

## Продолжение визуальной проверки · 2026-12-09

- На локальном Desktop r5 дополнительно просмотрена «Карта разведданных»: интерфейс и предупреждения об отправке данных отображаются по-русски, в гостевом режиме видны 30 публичных записей CISA/NVD. Описания CVE показаны на языке исходного внешнего каталога; они не являются строками интерфейса.
- В этом запуске CUA не смогла выполнить клики по навигации: для окна на дополнительном дисплее не разрешилась геометрия координат. Tab не позволил подтвердить перемещение фокуса. Это ограничение средства управления; полный визуальный/клавиатурный обход всех страниц остаётся незавершённым.

## Fixed-memory API rate-limit candidate · 2026-12-09

- API request throttling now uses bounded fixed-memory buckets, replacing the unbounded client-IP/path partition cache. Authentication limits, normalized route variants, global request limits, and RDAP's additional consumption remain covered. This candidate is prepared locally; no public Website, API service, database, or VPS files were changed.
- API publish directory: `artifacts/server-api-candidate-0.5.0-rate-limit-20261209r1`; `AstatRadon.Server.dll` SHA-256 `F32776B0FFB734455D457AF85A1EF0AA19D8D5AB95E5A30C5B2C8FE36F2B1910`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-rate-limit-20261209r1-preparation.zip` · 158,946,417 bytes · SHA-256 `5977E17630E3DB0FCF6AD5D4FF238F03C6AE51A0FE408D1622354838AE59D041`.
- Reused verified paired Desktop r5 `artifacts/AstatRadon-0.5.0-ru-localization-20261209r5-win-x64.zip` (149,556,665 bytes; SHA-256 `FC78A2BD2BA9929DB822EEF307BFE9444D0E2C3DF6D3F69E1AFC9CD076EB6D49`) and Website r5 `artifacts/candidates/AstatRadon-Website-0.5.0-ru-localization-20261209r5-candidate.zip` (SHA-256 `62576FFB8128B53F9109DDB548D9E038AE3392A13AC29B6C29FDF982688AA5A7E`). Bundle verification passed: 821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, notices complete, no secrets/PDBs.
- Full Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks (including high-cardinality, collision, window-reset, and concurrency cases), all 28 Website tests, and all 8 Website-tool checks passed. Production API publishing remains gated by the documented memory shortage and OOM history; verify capacity and health before any restart.
## Multi-monitor visual review follow-up · 2026-12-09

- Current r5 guest window on the secondary display opened Overview and Arsenal via screenshot-relative navigation; both page titles, Russian copy, guest-only notices, embedded tool catalog, and public DNS description rendered. The current r5 map had been visually reviewed in this window earlier. No tools were executed and no account data changed.
- Three AstatRadon windows were visible across the available monitors. The authenticated Admins profile and second Arsenal window belong to older candidate paths and do not count as current-build role acceptance. Full route, accessibility, DPI, and non-admin UI reviews remain outstanding.

## Current r5 guest-route smoke · 2026-12-09

- Navigated the current r5 candidate on the secondary display through Overview, Arsenal, Investigations, Intelligence Map, Nexus, Forum, News, Academy, Achievements, Profile, Plans, Support, Releases, GitHub, Roadmap, System Status, and Settings. Screens rendered in Russian. Account-backed pages consistently showed the sign-in gate in guest mode; local Academy and investigation views stayed available.
- Intelligence Map loaded 42 public CVE entries with its source/data-sharing notice. Releases showed the Beta 0.5.0 package; the Stable channel correctly had no matching release and no download action. System Status displayed an operational snapshot timestamped 19:01 on 2026-12-09; this is the page's monitoring snapshot, not an independent VPS-capacity check.
- The GitHub page displayed “official link is not configured on the server.” This is an observed production platform-metadata gap; no settings or account data were changed. No forms were submitted, and no tools/CTF tasks were executed.
- This closes guest route navigation smoke only. Signed-in non-admin authorization/ownership, keyboard and screen-reader access, DPI/resize acceptance, TPM hardware validation, independent MFA recovery, current VPS capacity, and final release acceptance remain open.
- Opened Gateway and visually confirmed the Russian sign-in screen, disclosed API endpoint, and Device Trust/MFA explanation; initial focus was the email field. No credentials were entered and no authentication request was submitted. Keyboard traversal beyond initial focus and signed-in review remain open.

## Verification recheck · 2026-12-09

- Rebuilt `AstatRadon.sln` in Release with 0 warnings and 0 errors. Desktop Smoke, ServerChecks, all 31 Website regressions, all 8 Website-tool regressions, and `Test-ReleaseBundle.ps1` passed. The bundle check confirmed 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop archive, and a server prep package with 70 API files, 74 Website files, 9 NuGet packages, 11 notice/license files, no secrets, and no PDBs.
- The isolated `Test-CommunityApi.ps1` suite passed, including authorization matrices, oversized-body rejection, MFA and session flows. The isolated email integration passed registration, confirmation, login/logout, password reset, and session revocation using a disposable Mailpit account. Cleanup was verified: test accounts, sessions, profiles, and XP events were all zero afterward; the isolated PostgreSQL service was left running as found.
- `Test-StartupManifest.ps1`, `Test-ThirdPartyNotices.ps1`, and `Test-IntelRouting.cjs` passed. Read-only production HTTPS checks returned 200 for `/`, `/api/health`, `/api/releases`, and `/download/release.json`; no production service or data changed.
- Current r5 was visually checked on the secondary 24-inch display at 1920×1040 in guest mode. Gateway and Overview rendered correctly; Arsenal and the full guest route smoke were already reviewed. A Tab press visibly moved the focus outline to Arsenal, while Windows accessibility continued to report the containing pane as focused; this is only a partial keyboard check. Guest pages correctly distinguish local access from sign-in-required features. Full keyboard/screen-reader traversal, authenticated non-admin review, alternate DPI, TPM hardware, independent MFA recovery, VPS capacity after the planned memory upgrade, and owner release acceptance remain open. No credentials were entered.
- `Test-AchievementsApi.ps1` now accepts an explicit PostgreSQL data-directory path. Against the isolated loopback cluster, its authenticated API check passed the 64-entry catalog, hidden-achievement privacy, owner-only award boundary, verified course/CTF/profile conditions, bounded progress, and repeat-read idempotency checks (43 of 64 fixture achievements earned). Cleanup was verified across account, session, profile, XP, course, CTF, and award tables; the API exited and PostgreSQL remained running. No production data changed.

## Desktop Arsenal live DNS smoke · 2026-12-09

- Current r5 guest build on DISPLAY2 (1920×1080) rendered Overview and Arsenal in Russian. A public `example.com` DNS query ran through the shared API and returned two IPv4 answers (`104.20.23.154`, `172.66.147.243`). This verifies the guest UI → API → DNS response path for a public hostname. The user-facing execution control was reachable by scrolling to the bottom. No account or production configuration was changed.
- Full acceptance remains open for non-admin signed-in UI, keyboard/screen-reader traversal, alternate DPI, hardware TPM, independent MFA-key recovery, VPS capacity, and owner release approval.
- Compact-window visual spot check: restored the current r5 Desktop to approximately 1420×753 on DISPLAY2. The Arsenal result field and its action buttons fit without horizontal clipping, and the long catalog can be scrolled vertically; the window was returned to maximized Overview. This does not cover alternate DPI or full accessibility acceptance.
- Read-only live recheck: homepage, API health, API release catalog, and download manifest all returned HTTP 200. No production service or data changed.

## Read-only release and VPS recheck · 2026-12-09

- Homepage, Control Center, API health, API release catalog, and download manifest returned HTTP 200; API health reported `ready`. Published Beta 0.5.0 catalog and manifest match at 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- Read-only SSH check: Nginx, API, and PostgreSQL are active; disk has 2.7 GB available, RAM has 162 MiB available, and swap is absent. API restart/deployment remains gated until the planned capacity increase is verified and stable.
- The five approved `release-0.4.83-20261130{b,c,e,f,g}` staging directories are already absent. No server deletion or release change was made.
- Website role-capability regression passed. No source or public Website assets changed in this recheck.

# TOTP secret length validation candidate · 2026-12-09

- The API now accepts only the 20-byte TOTP secret size produced by the service; authenticated ciphertext containing any other plaintext length is rejected and cleared. ServerChecks passed, and the complete Release solution build succeeded with 0 warnings and 0 errors.
- Refreshed local paired candidates and verified all cross-archive manifests with `Test-ReleaseBundle.ps1`: Desktop r5 149,556,665 bytes (SHA-256 `FC78A2BD2BA9929DB822EEF307BFE9444D0E2C3DF6D3F69E1AFC9CD076EB6D49`); Website 148,869,404 bytes (SHA-256 `EF164A44B13D03F8ABDE7E514C48D57EB19C3464F3F2682663167B2B0336276D`); Server preparation 158,949,190 bytes (SHA-256 `968AA66C9995088FB7375CB12A24AD266E22C0EFBFA5B99B8B1473C65F3FA897`). The manifest verified 70 API files, 74 Website files and `secretsIncluded=false`.
- Candidates are local and are not deployed. The Website package refreshed its Desktop download chunks but its static source did not change; the public Website/API catalog pair and Desktop download remain untouched. Hold publication pending current VPS capacity and the remaining acceptance gates. GitHub branch contains source commit `8de048e`.
- Follow-up Website regressions passed: 28/28 canonical scripts and 8/8 Website-tool scripts. Full Release solution build and `AstatRadon.ServerChecks` also passed; no production files or services changed.
- A separate read-only live check returned HTTP 200 for `/`, `/control/`, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; health was `ready`, and the published Beta 0.5.0 API catalog and Website manifest agreed on size and SHA-256. No production service or data changed.

## VPS resource recheck · 2026-12-09 20:03 UTC

- Fingerprint-pinned read-only SSH found 863,320 KiB total RAM, 145,880 KiB available (~142 MiB), no swap, and 2,732,832 KiB free on `/`. API, PostgreSQL and Nginx were active; API restart counter was 50. Kernel journal recorded API OOM kills at 17:52 and 17:54 UTC. API cgroup used about 95 MiB at the sample. No production state changed.
- The deployment preflight requires at least 352 MiB `MemAvailable`, so the 0.5.0 API candidate must not be deployed or restarted at this capacity. Recheck after the planned RAM increase.

## Device Trust revoke cleanup · 2026-12-09

- Device Trust revoke paths now clear a separately persisted refresh session before disabling local trust. Regression check was added and Desktop Smoke passed; Release solution build completed with 0 warnings and errors.
- Local candidate hashes: Desktop 149,556,689 bytes, SHA-256 `57EF3211B02FD6B6DF39A2263503635C6C67941E149727A1FD49C9AD93BD2448`; Website 148,869,329 bytes, SHA-256 `9CE76A4BF1B9EEFAB5FA693DE82D95BBF66FD6531818CE03F972B76296D1854B`; server preparation 158,924,936 bytes, SHA-256 `7FFBE04D21330DDAA7B206296D91E9651E9DEFF40FCCF795FC2AAA3B5209CEE1`. The bundle verifier confirmed 821 Desktop entries, exact 12-part download reconstruction, 70 API files, 74 Website files, full notices, and no secrets/PDBs.
- The Website candidate embeds the refreshed Desktop archive. Public Website/API publication was held because the latest VPS RAM sample was below the deployment guard; publishing only the website package would make its download manifest disagree with the API release catalog. No production service or data changed.

- Fresh candidate sign-in check: the authorized test account authenticated and displayed the Administrator role; signing out returned to Gateway. No profile data changed and no trusted device was enrolled. This does not satisfy the separate non-admin/member acceptance gate.

## Повторная проверка кандидата и гостевых экранов · 2026-12-10

- Release solution build completed with 0 warnings/errors; ServerChecks, Desktop Smoke, and all 36 Website/Control Center regressions passed. The corresponding previously pushed source commit `5029176b91886e5f7a41a8b2c8386b25731ce52c` has successful GitHub Actions run `48432760662`.
- Read-only guest review confirmed the public package/channel mismatch (`0.5.0 Beta` is listed while the client is set to Stable); the client correctly disables download and automatic installation. Current System Status snapshot `2026-12-10 00:51` listed the public services as Operational; this does not supersede the separate VPS memory preflight.
- Current guest screens showed GitHub metadata as unconfigured and the public Roadmap contained a likely placeholder item (`Tipes`, description `Asas`). These are recorded for owner review; no production metadata or roadmap content was changed.
- No production release was deployed. The latest fingerprint-pinned VPS sample still has only 118 MiB available RAM and no swap, below the 352 MiB deployment guard. Member-role UI, TPM runtime, independent MFA key recovery, accessibility/DPI acceptance, and owner release acceptance remain open.

## Дополнительный интеграционный и UI прогон · 2026-12-10

- `scripts/Test-CommunityApi.ps1` завершился с кодом 0 против отдельной TestLab PostgreSQL-копии на loopback `127.0.0.1:55432`; тестовый API слушал только `127.0.0.1:17051` и остановлен после прогона. После очистки в тестовой БД: 0 аккаунтов, 0 сессий, 0 новостей и 0 тем. PostgreSQL оставлен работающим, как до запуска; production не использовался.
- `tests/Test-ReleaseBundle.ps1` прошёл на паре r5/TOTP: Desktop 821 запись и 37 NuGet-пакетов; Website 12 частей, совпадающий Desktop SHA-256; server prep 70 API и 74 Website файла, совпадение манифеста, `secretsIncluded=false`, без PDB. `Test-StartupManifest.ps1` и `Test-ThirdPartyNotices.ps1` также прошли.
- Клавиатурный Tab передвинул видимую рамку фокуса в боковой навигации, Enter открыл Settings. UI Automation сообщает содержащую панель, а не выбранную кнопку; screen-reader фокус и альтернативные DPI остаются открытыми.
- Read-only `/api/platform/settings` показал пустое поле `officialGitHubUrl`; публичный сайт уже содержит ссылку на репозиторий. Production-настройки и roadmap-запись не менялись. Код сайта и его ресурсы в этом проходе не изменялись, поэтому сайт не перепубликовывался.
- GitHub Actions API вернул 0 запусков для docs-only commit `c9df1a4`; ранее проверенный исходный commit `5029176` сохраняет успешный Quality run `48432760662`.


## Исправление GitHub-ссылки и текущий допуск публикации · 2026-12-10

- Desktop теперь подставляет канонический GitHub репозиторий, когда поле в platform settings пустое, и открывает только HTTPS-ссылки с узлом `github.com`. Smoke regression, ServerChecks и Release build пройдены; визуальная проверка подтвердила открытие правильного репозитория.
- VPS read-only snapshot показывает около 123 MiB доступной RAM, ниже deployment preflight (352 MiB); swap нет. Поэтому новая Website/download/API комбинация на production не публиковалась. Не перезапускать API до повторной проверки памяти после её увеличения.
- Production сайт, API, БД и данные не изменялись. Код исправления и тест отправляются в репозиторий вместе с этой записью.
- Сформированы свежие локальные парные кандидаты r2: Desktop `149,556,869` байт, SHA-256 `9FA94204D165079E83D5786655834B3DDFBBD77F318864A7D39A42E3EFCE963F`; Website `148,869,502` байт, SHA-256 `4E9C3A66FF91CCB339791ADD68A3A8A4D0F1C2975BBC47361362C1A1B615EB64`; server preparation `158,926,849` байт, SHA-256 `86DDEF710E69D941E17567DA34848C68223241A6296AAD41C812E7C530304C11`.
- `Test-ReleaseBundle.ps1` подтвердил 821 Desktop-запись, 37 NuGet-пакетов, все 12 Website частей и точное совпадение Desktop размера/SHA-256; server prep содержит 70 API и 74 Website файлов, манифест совпал, `secretsIncluded=false`, PDB отсутствуют.
- Пакеты — локальные подготовительные кандидаты. VPS повторно измерен read-only: `MemAvailable=114356 kB`, swap отсутствует, поэтому production публикацию и перезапуск API не выполняли.

## Gateway accessibility candidate · 2026-12-10

- Added explicit UI Automation names for Gateway mode, email, password (masked and visible), username, and confirmation password. The primary action accessible name now follows Login/Registration/Recovery; application status is a polite live region.
- Release build passed with 0 warnings/errors; Desktop Smoke, ServerChecks and 28/28 Website scripts passed. Visual/UI Automation review confirmed the Russian names and the updated Registration and Recovery button names. One Tab transition showed a visual focus/UI Automation focus mismatch; native screen-reader acceptance remains open. No account flow was submitted.
- Paired local candidates: Desktop 149,556,895 bytes (`27D3BC9455766443EA9543CA3E748B2D90CA08320744DC358E0244627239B8B4`); Website 148,869,491 bytes (`861C68255979DF4007991B1908409E1095BDD203C89A03F1C80BF3CA93605C15`); server prep 158,927,240 bytes (`5AB733C3D5AA3A92EB03C93F7C88B47DC648D75EBB30A54F4498CA783ADD1B5C`). Bundle verifier passed: exact 12-part Website reconstruction, 70 API + 74 Website files, no secrets/PDB.
- Local staging only; production Website/API/database remain untouched while VPS memory is below deployment preflight.
- GitHub Actions Quality run `48442571162` for source commit `e92947ac311a0faf41d25bc9bc33fd29bc2e454d` passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.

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

## Isolated API authorization rerun · 2026-12-10

- The current source passed the full `scripts/Test-CommunityApi.ps1` integration run against the existing TestLab PostgreSQL cluster bound to loopback. The run covered the 67 API route classifications, 73 Community endpoints, 43 administrative routes, 20 private account routes, role hierarchy, MFA/Device Trust, session replay and revocation, and ownership boundaries across community, support, profile, and progression data.
- The migration-preservation probe retained its seeded CTF row during migration and removed it afterward. Post-run checks found no generated test accounts or Dispatch posts; the temporary API listener closed and the existing PostgreSQL process remained unchanged.
- This verifies isolated API behavior only. Production remains unchanged; paired publication still requires the resource preflight and remaining release acceptance gates.

## Live API outage · 2026-12-10

- At 15:09 UTC, the public Website root, Control Center, and release manifest returned HTTP 200. `/health`, `/api/health`, `/api/releases`, and `/releases` returned HTTP 502.
- Fingerprint-pinned read-only VPS diagnostics found Nginx and PostgreSQL active, `astatradon-api.service` inactive, and no listener at `127.0.0.1:7043`. The system journal identifies an OOM kill at 06:42 UTC; systemd's `OOMPolicy=stop` then stopped the service group after a brief automatic start.
- The host reported 863320 kB total RAM, about 226 MiB available at first check (later 253 MiB), no swap, and about 2.83 GiB available on `/`. These readings are below the 352 MiB restart/deployment threshold. The expected memory expansion is not visible in host totals.
- No manual service restart or production change was performed. API recovery remains pending a fresh passing memory preflight; static Website files and the existing release catalog were not changed.
# Homepage API outage notice · 2026-12-10

- Published a static-only homepage notice at `/srv/astatradon/releases/site-20261210-api-outage-banner-r1/root`; previous active root `/srv/astatradon/releases/site-20261209-control-expiry-r2/root` is preserved at `/srv/astatradon/current.rollback-api-outage-banner-20261210r1`.
- Root-only snapshot `/srv/astatradon/backups/site-api-outage-banner-20261210r1` (mode 700) contains the prior homepage HTML, JS, CSS, root pointer, and SHA-256 manifests. Candidate website bundle: `artifacts/candidates/AstatRadon-Website-0.5.0-api-outage-banner-20261210r1-candidate.zip`, SHA-256 `3BE029D41F7016BF451279C862004FCFC5B53524DCB8D8FB8971E8658473FAF1`.
- All 37 Website/tool checks pass. Production `/`, versioned JS/CSS, and `/status/` returned HTTP 200. `/api/health` remains HTTP 502; API service was not restarted. Browser visual/accessibility inspection confirmed the notice is visible while health is unavailable.

## Homepage outage notice follow-up · 2026-12-10

- Published r2 to `/srv/astatradon/releases/site-20261210-api-outage-banner-r2/root`. The previous r1 root is retained through `/srv/astatradon/current.rollback-api-outage-banner-20261210r2`; a root-only snapshot and SHA-256 manifests were verified before switching the static-site symlink.
- The homepage now polls `/health` every 30 seconds and removes the notice when health recovers. Browser inspection confirmed the live r2 asset URL and the visible warning. The release download remains disabled while the API catalog cannot be verified.
- All 37 Website/tool checks pass, including the periodic retry and in-page recovery regression. `/`, versioned r2 JS/CSS, and `/status/` return HTTP 200 and match the candidate; `/api/health` remains HTTP 502. The API was not restarted because available memory remains under the 352 MiB gate.
- Candidate ZIP `artifacts/candidates/AstatRadon-Website-0.5.0-api-outage-banner-20261210r2-candidate.zip`, SHA-256 `A32DA0689B98219794F351C28898B7B2646D40652BFBF55E7CC230DBE6B17CFE`.
- Paired local artifacts pass `tests/Test-ReleaseBundle.ps1`: Desktop 149,556,936 bytes / SHA-256 `58E6E50F2EE3DB67A768FD57E6B44FAFA2847DCA33D1EBD45CB7A7BCE3E0D925`; Website 148,869,801 bytes / `A32DA0689B98219794F351C28898B7B2646D40652BFBF55E7CC230DBE6B17CFE`; Server preparation 158,930,466 bytes / `51488F165E4F34083640E640B9FC066601FCB806C05DCEEED9345466D1BAC39`. Server bundle contains 70 API and 74 Website files, has no PDB, and sets `secretsIncluded=false`. These remain local candidates; production API/package was not switched.

## r2 verification follow-up · 2026-12-10

- All three Quality workflow runs for commit `7326e64c2047639290a0596bc94ae9b0101e4687` passed: runs `48583829246`, `48583843044`, and `48583861150`. The PR run includes Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Locally, all 29 Website regression scripts and `git diff --check` passed. Live browser inspection confirmed the r2 cache key and accessible outage notice. A portable Desktop candidate was visually checked at 1920×1080: Gateway renders; its startup check reports the platform unavailable and local tools available. No login credentials were submitted.
- A fresh pinned VPS read showed 242 MiB available RAM, no swap, Nginx/PostgreSQL active, and the API down. Do not restart until the 352 MiB memory guard is met. Exact names for the five previously approved staging copies were absent from `/srv`, `/var/www`, `/opt`, `/tmp`, and `/root`; none were deleted.

# CI and NuGet security snapshot · 2026-12-10

- GitHub Actions `Quality checks` run 111 passed for commit `3004cf1b73f5bafdee9829bbbefcb5962640c6e2`.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` completed after restore; all eight solution projects reported no vulnerable packages from the configured NuGet source.
- Scope: currently resolved NuGet advisories only. No source, package, Website, production host, account data, or release metadata changed.

# Live outage-state accessibility review · 2026-12-10

- Read-only browser inspection confirmed the outage message uses `role="status"` and `aria-live="polite"`, contains a System Status link, and leaves the release-download button disabled while the API is unavailable. The Gateway window visibly reports the outage and preserves access to local tools; no credentials were submitted.
- This confirms page semantics and visible behavior only. Actual Narrator speech and signed-in non-admin review remain unverified.

# TPM hardware preflight · 2026-12-10

- This workstation reports `TpmPresent=False` via read-only `Get-Tpm`; no manufacturer/version is exposed. Device Trust TPM-backed runtime testing remains assigned to a TPM-equipped Windows test host. No TPM or Windows security configuration was changed.

# Documentation-only branch synchronization CI · 2026-12-10

- Push-triggered Quality checks 116 and 117 both passed on commit `8d20624ed694f205d8e35806ef504fd297f39f3e`; both synchronized branches completed the Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- These runs verify the source and documentation snapshot but do not close the outstanding device, independent recovery, non-admin/accessibility UI, production capacity, or final owner acceptance gates.

## System Status accessibility and capacity recheck · 2026-12-10

- The System Status history now exposes the per-day component states through list and list-item semantics, including the sample date, state, and count. Added a versioned cache key and a regression check.
- All 40 Website and Control Center checks passed. GitHub Actions for the preceding Desktop trust-token fix passed build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. Public browser accessibility-tree review on both displays confirmed the daily labels are available.
- Published static-only root `/srv/astatradon/releases/site-20261210-health-history-a11y-r1/root`; previous root remains at `/srv/astatradon/current.rollback-health-history-a11y-20261210r1` and root-only snapshot at `/srv/astatradon/backups/site-health-history-a11y-20261210r1`. The site/API catalog and download manifest stayed unchanged.
- Live checks: all 13 website routes, `/health`, `/api/health`, `/api/releases`, `/download/release.json`, `/status/health`, and `/status/health/history?days=1` returned HTTP 200. Current public health reports all seven components Operational.
- VPS is serving the API again (`active`, `NRestarts=0`) but read-only capacity remains about 202 MiB available RAM with no swap, below the 352 MiB API deployment/restart guard. No API restart or release was performed. Static publication did not restart or reload services.

## System Status live-region refinement · 2026-12-10

- A browser-tree check showed that announcing each day as part of the 30-day history's polite live region would be excessively verbose. The final implementation announces one concise completion message and leaves labeled daily rows in a non-live list for user-directed navigation.
- Published final static root `/srv/astatradon/releases/site-20261210-health-history-a11y-r2/root`. Rollback `/srv/astatradon/current.rollback-health-history-a11y-20261210r2` targets r1; root-only snapshot `/srv/astatradon/backups/site-health-history-a11y-20261210r2` preserves the previous status files and root pointer.
- The targeted accessibility regression and all 40 Website/Control Center checks passed. The published status page and versioned script, health, history, all 13 website routes, release catalog, and manifest return HTTP 200. Catalog and release metadata remain unchanged.
- Browser review on the 24-inch display confirmed the concise `aria-live` summary and labeled daily history. Nginx, API, and PostgreSQL are active; API restart count is 0. Available VPS RAM remains below the API deployment guard; only static files were switched.

## Desktop QA and VPS recheck · 2026-12-10

- Tested the isolated Desktop QA build across the available displays, including a maximized 1920×1040 view. Gateway Login, Registration, and Recovery modes showed the expected fields and controls. No account credentials were entered and no form was submitted.
- Keyboard focus was independently checked with Windows UI Automation: the focused control matched the visible selection when moving from the mode selector to the email field. The `sky` accessibility snapshot reported a stale focus target in this check; Narrator speech and full assistive-technology acceptance remain unverified.
- Read-only VPS recheck at 18:58 UTC: API, Nginx, and PostgreSQL active; API restart count 0; 181 MiB available RAM, no swap, and 2.6 GiB free disk. Public `/health`, `/api/health`, and `/status/` returned HTTP 200. No API restart/deploy was performed because available memory remains below the 352 MiB guard.
- Local Release build completed with 0 warnings and 0 errors; ServerChecks, Desktop Smoke, and all 38 Website/Control Center regression scripts passed. NuGet vulnerability scan found no vulnerable packages in the eight solution projects. GitHub Quality run 136 passed for commit `91a010ca8b4233c438eb3912547f2963aff4abfa`.

## Второй дисплей и VPS · 2026-12-10

- Публичный System Status осмотрен в Chrome на втором дисплее при ширине окна 931 px и высоте 1013 px: навигация, заголовок, семь карточек состояния и история не обрезаны по горизонтали. UI Automation показывает именованные карточки и отдельные элементы списка с датой, статусом и числом сохранённых проверок.
- Страница показывала актуальную проверку 19:44 по Europe/Budapest: сайт, API, аутентификация, сообщество, база данных, почта и загрузки отвечают. Read-only HTTPS GET главной страницы, `/health`, `/api/health` и `/status/` вернул HTTP 200.
- Fingerprint-pinned read-only VPS check в 19:12 UTC: 843 MiB RAM всего, 181 MiB доступно, swap нет, на `/` свободно 2.54 GiB; API/Nginx/PostgreSQL активны, API restart count 0, MemoryCurrent около 138 MiB. Порт 7043 слушается только на loopback. Увеличения RAM на хосте пока нет; порог 352 MiB не достигнут, API не перезапускался и не развёртывался.

## Публичный preflight и доступность API · 2026-12-10

Read-only preflight прошёл 19 проверок: все 13 Website-маршрутов, API health и release catalog, Website release manifest. API health сообщает `ready`, каталог и опубликованный пакет совпадают. API, Nginx и PostgreSQL активны; закреплённые SSH-снимки дают лишь 180–182 MiB доступной RAM при пороге 352 MiB и без swap. Поэтому API не перезапускался и новый пакет не публиковался. Данные и конфигурация production не изменялись.

## Локальная API-защита Device Trust · 2026-12-10

В исходниках добавлено ограничение частоты создания Device Trust enrollment challenge тем же строгим auth-лимитом, что используется для подтверждения регистрации устройства. Полная Release-сборка и изолированные API-проверки прошли; HTTP 429 и очистка тестовых фикстур подтверждены. Изменение ещё не включено в production-пакет: опубликованный сайт, API, БД и каталог не менялись. Выкладка API остаётся закрыта до прохождения порога 352 MiB свободной памяти VPS.

Локальный парный комплект подготовлен и проверен `tests/Test-ReleaseBundle.ps1`. Архив server preparation: `AstatRadon-Server-Release-0.5.0-device-challenge-throttle-20261210r1-preparation.zip`, SHA-256 `657BF3AA4ECC50E200CCDB6D86C90A099E4422650EAD7EE8DFBC8F88A29F60EA`; проверка подтвердила соответствие манифесту Desktop, API и Website, отсутствие секретов и PDB. Архив не развёрнут. GitHub Actions Quality checks run 160 прошёл все задания.

## Arsenal card wrapping · 2026-12-10

- Fixed a responsive layout defect where dense Arsenal tool categories could overflow their cards and create page-level horizontal scrolling. Category columns now use a readable 400 px target while collapsing to one column when the viewport is narrow; long tool labels wrap and action buttons move to their own row when needed. Website source and API-served copies are byte-identical, with a refreshed CSS cache key.
- Added `tests/Website/test-workspace-arsenal-responsive.cjs` to guard the CSS parity, grid sizing, wrapping, button bounds, and cache key. The 40 Website/Control Center regression scripts, Release build (0 warnings/errors), ServerChecks, Desktop Smoke, public-site read-only preflight, and `git diff --check` passed.
- Visual checks at 1920×1080 and 501 px showed three columns and one column respectively, with no horizontal scrollbar and long labels/actions remaining inside cards. Only one physical monitor was detected in this session, so both viewports were checked on that display.
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-arsenal-wrap-20261210r1-candidate.zip`, SHA-256 `748822F45075298B5709CC233158DCAF2494404100FE77309DD23C470F940A54`. The paired Desktop candidate is `artifacts/AstatRadon-0.5.0-tool-errors-20261210r1.zip`.
- Initial static-only r1 publication completed after fingerprint-pinned SSH verification; the API was not restarted and account/database/release metadata were not modified. The 0.5.0 release remains gated by the existing capacity and acceptance requirements.

## Arsenal narrow viewport follow-up · 2026-12-11

- After the first static-only publish, an authenticated browser check at 501 px found a remaining page-level overflow: the mobile shell's `1fr` grid track retained a 557 px intrinsic minimum. The initial isolated card harness had not represented this shell-level constraint.
- Updated the mobile shell to use `minmax(0,1fr)` and constrained the aside/navigation min-width; both Website and API-served copies stay identical. Refreshed the CSS cache key to `20261210-arsenal-wrap-r2` and strengthened the responsive regression test to cover the shell track.
- New Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-arsenal-wrap-20261210r2-candidate.zip`, SHA-256 `000529802C56BD8398B30F77039D4514B3B92EAAB1B1C486FEB27C9AF990E231` (148,871,541 bytes). GitHub Actions Quality run 168 passed Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions.
- Published static-only root `/srv/astatradon/releases/site-20261210-arsenal-wrap-r2/root`; rollback `/srv/astatradon/current.rollback-arsenal-wrap-20261210r2` targets r1. Root-only backup `/srv/astatradon/backups/site-arsenal-wrap-20261210r2` includes the previous Workspace HTML/CSS and a SHA-256 manifest that passed verification. Live HTML SHA-256 is `DE4EC23F3265A0B048B6032DC7F2054FFA6D6F7C14801AA99EBC5135F8DA47BD`; CSS SHA-256 is `C22D906072F28E6DB8881884375812D2DE1E12F566781BFC4AD19FA62925BA20`.
- Authenticated post-publish browser checks at 320, 375, 501, 768, 800, 801, and 1280 px showed one column through 801 px and two columns at 1280 px; at every width document width equaled client width and all buttons stayed within their card. The test account was signed out and the server confirmed session revocation.
- All 13 public Website routes and health/release endpoints returned HTTP 200; API health is `ready`, Beta catalog and Website manifest still match at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. Nginx syntax passed; API/Nginx/PostgreSQL are active and API restart count is 0. Temporary deployment files were removed from `/tmp`. No API restart, account change, database change, release catalog update, or user data deletion occurred.

## Проверка ёмкости VPS · 2026-12-10 21:52 UTC

Read-only SSH с ранее подтверждённым fingerprint показал 178,464 kB доступной RAM (~174 MiB), swap отсутствует, свободно 2,724,151,296 байт на `/`; API, Nginx и PostgreSQL активны, `NRestarts=0`. Порог 352 MiB для выкладки/перезапуска API не достигнут. На production ничего не менялось.

## Workspace result actions · 2026-12-10

Implemented explicit copy/export and opt-in local saving for tool results in the Website/API Workspace. Added a 4,000-character note limit check and protection against using stale results after a failed rerun. Website and API client assets are byte-identical; 39 Website/Control Center regression scripts passed. Paired candidate ZIP: `artifacts/AstatRadon-Website-0.5.0-tool-result-actions-r1-candidate.zip`, SHA-256 `88484D6809FBB955C4DB46B48A69649B575D8CBD3BA529957C65D5F1F2980FA3`. Static-only publication and live check will be recorded after deployment; API, release metadata and user records were not changed during implementation.

## Workspace tool results: live publication and browser acceptance · 2026-12-10

- Published static-only Website root `/srv/astatradon/releases/site-20261210-workspace-results-r1/root`. Rollback link `/srv/astatradon/current.rollback-workspace-results-20261210` targets `/srv/astatradon/releases/site-20261210-health-history-a11y-r2/root`; root snapshot is `/srv/astatradon/backups/site-workspace-results-20261210r1`. The backup includes the previous Workspace HTML/JS, root pointer, and verified SHA-256 manifest.
- The live Workspace JavaScript SHA-256 is `3A75881AE88756553D2A831E82DEA7B15BAF6192696906DD61F1E630F506D8C2` (79,732 bytes), matching the published candidate; live HTML references the new cache key. Nginx syntax passed and the atomic static-root switch completed. Public routes and release endpoints still return HTTP 200; API health remains ready and release catalog/manifest are unchanged.
- On the published site, the authorized test account successfully opened Arsenal and JSON Formatter. Copy returned the exact formatted result, export downloaded the text, and opt-in save created a local investigation note. A failed rerun disabled the previous result actions. Sign-out revoked the server session. The saved note is local to the browser profile and was not sent to the server.
- GitHub Actions Quality run 163 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. API, PostgreSQL, account data, Nginx configuration, and release metadata were not changed; API restart count remained zero. API deployment is still gated because VPS available memory is below 352 MiB.

## CI run 177 and release-gate reconciliation · 2026-12-11

- GitHub Actions Quality run 177 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions for the current Nexus mobile fix commit `f068246a1356413c259b16ffda0533de81366b48`.
- The Member-role Desktop acceptance was already completed on 2026-12-10 against a disposable local Member fixture and isolated loopback API/PostgreSQL. The temporary account was removed and the API session signed out; production credentials and data were not used for that gate.
- The updated static Nexus mobile fix is already live with rollback and root-only backup evidence above. No API/package/catalog/database/account change or API restart was part of this CI rerun.
- Full 0.5.0 acceptance remains gated by Narrator speech confirmation, a verified window-resize pass, TPM-ready hardware, independent production MFA-key recovery, at least 352 MiB VPS available RAM before API deployment/restart, and final owner acceptance.

## Website Member UI acceptance · 2026-12-11

- Verified the signed-in Website against a local Release API and a cloned loopback-only PostgreSQL database. `/health` returned `ready`; `/workspace/` loaded over HTTPS.
- A synthetic Member account saw the Member role, Member navigation and Arsenal tools; no admin controls appeared, and the profile did not expose email. UI sign-out reported that the server session was revoked. The local API and cloned database were stopped; the clone was retained for follow-up.
- Production Website, API, database, accounts, and release catalog were not changed. The live Website already contains the current source, so no static deployment was needed. Remaining full-release gates are Narrator, Desktop resize, TPM, independent production MFA-key recovery, VPS memory, and owner acceptance.

## Arsenal error-handling candidate · 2026-12-10

Desktop 0.5.0 candidate `artifacts/AstatRadon-0.5.0-tool-errors-20261210r1.zip` (SHA-256 `d630a5e27308abb1971111701cce09ff685724b7dbd0ef2f4d9c592bbc58e0e5`) includes stale-result clearing and safe Russian tool-error messages. Paired Website candidate SHA-256: `21AEFAACDBCC72DE9EF5FAEB4D395E2909935D775EECFA2EAC9D54BAF1167637`. Server preparation SHA-256: `BBE6C33AE0113748DE773654DE732D17BC8FB677B971BE83555C37644D9BE683`; its verifier confirmed matching manifests, 821 Desktop entries, 398 API files, 74 Website files, and no secrets/PDBs. Desktop Smoke, Release build, and fresh Windows UI checks passed. This remains unpublished; no production state changed.

## Gateway scroll-fix paired candidate · 2026-12-11

The portable builder now supports an isolated intermediate-output directory so a running Desktop process does not lock the candidate build. The isolated Smoke harness passed 125 checks, and `tests/Test-ReleaseBundle.ps1` verified all Desktop, Website and server-preparation manifests. Local candidates: Desktop 149,558,595 bytes, SHA-256 `8705febbcc0e3633e55d2691f3601174296a5bcdd53f1206cafd7a59f2b01f0a`; Website ZIP SHA-256 `d29a3eda669f14d35abd586874436c299e156308cfce9c4ef9c07112cd6c4889`; server preparation ZIP SHA-256 `792a0a84d34062d864d2d4e5ec9790637f81e19bf4c491129742eb8ac2fa872f`. Visual launch on DISPLAY1 showed the Gateway logo fully visible and confirmed platform connectivity. The DISPLAY2 visual pass and full 0.5.0 acceptance gates remain open. No production publishing occurred.

## Website Arsenal search accessibility publication · 2026-12-11

- Published only `/workspace/index.html` to `/srv/astatradon/releases/site-20261211-arsenal-search-a11y-r1/root`; `/srv/astatradon/current` resolves there. Rollback link `/srv/astatradon/current.rollback-arsenal-search-a11y-20261211r1` targets `/srv/astatradon/releases/site-20261211-case-notes-separation-r1/root`.
- The root-only backup is `/srv/astatradon/backups/site-arsenal-search-a11y-20261211r1`. Candidate and live response SHA-256: `24C9C1803833F0E866EA9C8CE6C265C01762631DB603B4388ECBB74C1BEEFAD5`. `nginx -t`, `/workspace/`, `/health`, and `/api/health` passed after the switch.
- GitHub Actions run #210 passed for source commit `be2884b3c92bcccded292c8081c8e4e50af8f828`; documentation-only follow-up commit `949709b7f590206c240d5512387146a5268da336` passed run #211.
- Read-only VPS recheck after publication: API active and ready, `NRestarts=0`, `MemAvailable=203,144 kB` (~198 MiB), no swap. This is below the 352 MiB API deploy/restart guard. The API binary, PostgreSQL, accounts, catalog, and Desktop download were not changed; the paired full 0.5.0 release remains unpublished.

## Full local 0.5.0 candidate validation · 2026-12-11

Prepared matched release candidates:

- Desktop: `artifacts/AstatRadon-0.5.0-overhaul-20261211-arsenal-a11y-r1-win-x64.zip`, 149,558,787 bytes, SHA-256 `a35af155fc4ef69c3245e3b3d351d8e256007f1334c93a309d8e2c01438c2437`.
- Website: `artifacts/candidates/AstatRadon-Website-0.5.0-20261211-arsenal-a11y-r2-candidate.zip`, 148,871,833 bytes, SHA-256 `1a82d13f9c4c2ec9fe7f928abfb578012afadbb94b3f554b3214760628949fc2`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-20261211-arsenal-a11y-r1-preparation.zip`, 158,971,283 bytes, SHA-256 `6d6ebe8cfcbdde4338dc851689175cbdcaf24a7d485240483d7e1783a740bb7`.

The cross-bundle verifier passed: Website chunks reconstruct the exact Desktop archive and the server preparation contains no secrets or PDBs. Release build passed with 0 warnings/errors. Desktop Smoke, ServerChecks, all 32 Website regressions, startup manifest, third-party notices, and release bundle checks passed. Read-only public preflight passed all 17 URLs, both health endpoints, and security headers.

The Desktop UI was visually checked on both 1920×1080 displays. The owner-authorized test account successfully signed in to the official API; logout was confirmed and the app returned to the login screen. No profile, course, award, or admin content was changed.

No production deployment occurred. Live Website/API metadata remains on the previous matched release archive (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Publishing the new release remains gated; deploying only its download manifest would mismatch the live API catalog.

Open acceptance gates: TPM-ready hardware validation, real Narrator speech validation, independent recovery of the production MFA encryption key, at least 352 MiB available VPS RAM before API deployment/restart, and final owner acceptance.

## Refreshed local release candidate · 2026-12-11

Prepared and cross-verified a refreshed local candidate set after the December 11 source updates. These files are local release preparation only; they have not been published to the public download catalog or deployed to the VPS.

- Desktop: `artifacts/AstatRadon-0.5.0-overhaul-20261211-r2-win-x64.zip`, 149,561,388 bytes, SHA-256 `623AB775868AD34430FC23B8AE0F114063A78733536EAE161AD09E07F8CC23D8`.
- Website: `artifacts/candidates/AstatRadon-Website-0.5.0-overhaul-20261211-r2-candidate.zip`, 148,875,333 bytes, SHA-256 `1D8747A3F5BD16E7E031A6ADD02348C230EBABDF149E3FCACDF4DB46C143DF8B`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-overhaul-20261211-r2-preparation.zip`, 208,959,338 bytes, SHA-256 `8CB1E9920E338DD332194B650A480B101F9EB0A4AC0F7C6A5060098C5E7C6C61`.
- API `AstatRadon.Server.dll` SHA-256: `190C5F21521BED9709F2DB96CFE675D3B7D33923D0D59E91D1A81FFE798A4A6C`.

`tests/Test-ReleaseBundle.ps1` passed: the 12 Website chunks reconstruct the exact Desktop archive; the Desktop package has 821 entries and no PDB; the server preparation has 418 API files and 74 Website files, matches the release manifest, and reports `secretsIncluded=false` with no PDB. The packaged launcher `--inspect` exited 0. All 32 Website regressions, `AstatRadon.ServerChecks`, and `AstatRadon.Smoke` passed on this source state.

The production publish gate remains closed: the last recorded VPS available memory is below 352 MiB, and no coordinated API/catalog release has been deployed. Do not update the public download manifest to point at this candidate until API capacity and the remaining acceptance gates above have been verified.

## VPS capacity and source-security recheck · 2026-12-11 09:43 UTC

- Fingerprint-pinned, read-only VPS check: `MemAvailable=200,308 kB` (~195.6 MiB), no swap, 2,058,956 kB free on `/`; API, Nginx, and PostgreSQL are active; API restart count is `0`. This remains below the 352 MiB API deployment/restart guard. No production service, file, account, database, or release metadata was changed.
- Targeted Website/API source scan found zero dynamic HTML/eval sinks and zero permissive TLS callback matches. The WSL consent/reachability correction and its still-open no-distro runtime limitation are recorded in `docs/PLATFORM_OVERHAUL_0.5.0.md`.
- The local 0.5.0 candidate remains unpublished pending capacity, end-to-end security/UI review, hardware checks, independent MFA key recovery, and owner release acceptance.

## Support concurrent refresh fix · 2026-12-11

- Fixed a rotating refresh-token race in the Support client: concurrent API requests and attachment downloads now share one in-flight refresh, retry with the renewed access token, and clear the session if renewal fails. Added a regression covering parallel requests and token rotation.
- All 33 Website regression checks and 8 site-tool checks passed; `node --check` and `git diff --check` passed. The local `/support/` page was visually inspected and its login form rendered correctly.
- Source and regression changes were pushed as commit `e847ce7` (`Fix concurrent Support session refresh`).
- Published only `/support/index.html` and `/support/support.js` into `/srv/astatradon/releases/site-20261211-support-refresh-r1/root`. The root-only backup is `/srv/astatradon/backups/site-20261211-support-refresh-r1`; `/srv/astatradon/current.rollback` points to the prior site root.
- `nginx -t` passed before the switch. Live `/support/` returns HTTP 200 and references cache key `20261211-support-refresh-r1`; the downloaded live JavaScript SHA-256 matches source `DCF4CDB9440201EB3DB241235E20D782AA2371D55A7B7BB66D6DBBAE3ABD88B9`. API health remains HTTP 200/ready; API root is unchanged and `NRestarts=0`. No API, database, account data, release manifest, or Desktop package changed.
- This static Support correction does not publish the coordinated 0.5.0 Desktop/API release. Existing acceptance gates remain open.

## Forum concurrent refresh fix · 2026-12-11

- Applied the Support refresh serialization fix to the Forum client. Parallel protected requests now share one in-flight refresh, validate and persist the rotated pair, retry once, and clear the local session after an unrecoverable 401. Added a regression test for three simultaneous protected requests.
- All 34 Website regression scripts passed; both Support and Forum rotating-token concurrency regressions pass. Forum login UI was visually checked in the local browser; `node --check` and `git diff --check` passed.
- Source and regression changes were pushed as `8d8e35d` (`Serialize Forum session refresh`).
- Published only `/forum/index.html` and `/forum/forum.js` into `/srv/astatradon/releases/site-20261211-forum-refresh-r1/root`. Root-only backup: `/srv/astatradon/backups/site-20261211-forum-refresh-r1`; rollback link `/srv/astatradon/current.rollback` points to the prior Support-refresh site root.
- `nginx -t` passed before switching. Live `/forum/` returns HTTP 200 and references cache key `20261211-forum-refresh-r1`; live JavaScript SHA-256 matches source `A3E219DCF446CB63735C16213DE61693BCFA138A25B97E5EF68675E45122FC6B`. API health remains HTTP 200/ready, API root unchanged, and `NRestarts=0`. No API, database, account data, release catalog, or Desktop package changed.
- Coordinated Desktop/API 0.5.0 publication remains gated on the open release acceptance checks.

## Refreshed 0.5.0 candidate after Support and Forum updates · 2026-12-11

- Rebuilt the Website candidate from the current source, including the concurrent rotating-token fixes in Support and Forum. Rebuilt the server preparation package from the matched 0.5.0 API candidate and refreshed Website files.
- Desktop remains `artifacts/AstatRadon-0.5.0-overhaul-20261211-r2-win-x64.zip` · 149,561,388 bytes · SHA-256 `623AB775868AD34430FC23B8AE0F114063A78733536EAE161AD09E07F8CC23D8`.
- Website: `artifacts/candidates/AstatRadon-Website-0.5.0-20261211-forum-refresh-r1-candidate.zip` · 148,875,647 bytes · SHA-256 `CB955089D6022F421827B95DEDAA3DF204EE3380DC8C9AAE5D8F3203AA56133B`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-20261211-forum-refresh-r1-preparation.zip` · 158,952,087 bytes · SHA-256 `F531C131AFB831BF4899F33AB6986A3AE3D788C27FEB04E5A1E57BA4416CE249`.
- Cross-bundle validation passed: 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop archive, 70 API files, 74 Website files, 8 server NuGet packages, no secrets, and no PDB. The full 34-script Website regression suite also passed after the Forum fix.
- These are local candidates only. The public download manifest/catalog remains on its previously matched release; do not switch it until the coordinated API release gates pass.

## VPS capacity recheck after static updates · 2026-12-11

- Fingerprint-pinned read-only check after the Support and Forum static deployments: `MemAvailable=198,368 kB` (~193.7 MiB), no swap, 2,058,484 kB free on `/`; API active with `NRestarts=0`.
- Available RAM remains below the 352 MiB API deployment/restart guard. The refreshed Website/Server candidates are local only; no API restart, API binary/catalog change, or full-release switch was performed.

## Forum and Support server-session logout · 2026-12-11

- Fixed both public clients to POST `/auth/logout` with the current refresh token and `cache: no-store`; local tokens and private views are cleared regardless of server response. The UI confirms server revocation only on a successful response and otherwise explains that only local logout was completed.
- Added behavior checks for confirmed revocation, HTTP rejection, and network failure. All 35 Website regression scripts passed, including Forum/Support refresh-race tests; both scripts pass Node syntax checks and the diff check is clean.
- Source and tests were pushed as `2c0c557` (`Revoke Forum and Support sessions on logout`).
- Published `/forum/index.html`, `/forum/forum.js`, `/support/index.html`, and `/support/support.js` to `/srv/astatradon/releases/site-20261211-session-logout-r1/root`. Verified root-only backup: `/srv/astatradon/backups/site-20261211-session-logout-r1`; `nginx -t` passed. Live Forum and Support return HTTP 200, reference cache keys `20261211-forum-logout-r1` and `20261211-support-logout-r1`, and both JavaScript hashes match source. API health is HTTP 200/ready; API root unchanged, `NRestarts=0`.
- Refreshed local 0.5.0 candidates: Desktop remains `149,561,388` bytes, SHA-256 `623AB775868AD34430FC23B8AE0F114063A78733536EAE161AD09E07F8CC23D8`; Website `artifacts/candidates/AstatRadon-Website-0.5.0-20261211-session-logout-r1-candidate.zip`, `148,875,907` bytes, SHA-256 `2CEC527701B523C397D60DCDBBD3A9F4B12675094099492DAF00B35FD77D2E34`; Server prep `artifacts/AstatRadon-Server-Release-0.5.0-20261211-session-logout-r1-preparation.zip`, `158,952,780` bytes, SHA-256 `5C14E0255A1A8E03421E3FFD93A82AC577F68D8E326CAD038068BD577094F4EB`. Cross-bundle validation passed: 821 Desktop entries, 12 Website chunks, 70 API files, 74 Website files, 8 server packages, no secrets/PDB.
- Latest fingerprint-pinned read-only capacity sample: `MemAvailable=195,624 kB` (~191 MiB), below the 352 MiB API restart/deploy guard. No API/catalog/full-release switch was made; paired release acceptance remains open.

- Live Support sign-in/logout was verified with the owner-provided test account after cache-busting the page URL: sign-in loaded the account's existing empty ticket list, and logout displayed the confirmed server-session-revocation message. No ticket, post, or profile data was created or changed. The initially cached prior HTML used the older JS query key; a fresh query loaded `20261211-support-logout-r1` and confirmed the expected behavior.

## Static-site revalidation headers · 2026-12-11

- A live browser initially reused a cached Support document and therefore loaded the previous JavaScript query key. Added `Cache-Control: no-cache` to the existing static Nginx root location through the tracked snippet `docs/nginx/astatradon-static-html-cache.conf`; the snippet shares the same location with the existing security headers.
- Root-only Nginx backup: `/srv/astatradon/backups/nginx-static-html-no-cache-r2-20261211`. `nginx -t` passed and Nginx reloaded without restarting the API. Public `/`, `/support/`, and `/forum/` now return `Cache-Control: no-cache`, `nosniff`, and CSP; all three return HTTP 200. API health remains 200/ready and API restart count remains 0.
- Browser reload on the ordinary `/support/` URL then loaded `support.js?v=20261211-support-logout-r1`; live Support login and confirmed server logout had already succeeded. Website header regression passed and the full 35-script Website suite passed before the Nginx change. Source/test update commit `6a4db2a` was corrected in `270f5a8`; both are pushed.
- `scripts/Test-PublicSiteRelease.ps1` passed after the cache-policy change: all 13 Website routes, both health endpoints, API release catalog, and download manifest returned HTTP 200/ready; the public catalog still matches the previously published 149,011,451-byte Desktop archive. The preflight was read-only.

## Paired candidate refresh after session and cache fixes · 2026-12-11

- Rebuilt the Website candidate from the current `dist/` plus canonical source using the unchanged Desktop archive `artifacts/AstatRadon-0.5.0-overhaul-20261211-r2-win-x64.zip` (149,561,388 bytes; SHA-256 `623AB775868AD34430FC23B8AE0F114063A78733536EAE161AD09E07F8CC23D8`).
- Website candidate: `artifacts/candidates/AstatRadon-Website-0.5.0-20261211-session-logout-cache-r1-candidate.zip` (148,875,907 bytes; SHA-256 `8A8E999E183BD2453141D6D8F4CC5DE6336D9E6B15A0A0DE257BDD2FF7AE0C67`). Server prep: `artifacts/AstatRadon-Server-Release-0.5.0-20261211-session-logout-cache-r1-preparation.zip` (158,953,942 bytes; SHA-256 `5F7DBC078815F3A0B8F2FFA741886934A71CD573AF7ADD437DF332E334C4E195`).
- Cross-bundle validation passed: 821 Desktop entries, 12 Website chunks reconstructing the exact Desktop archive, 70 API files, 74 Website files, 8 server packages, no secrets, and no PDB. All 35 Website regression scripts passed.
- Local candidates only. Production Website/API release metadata and services were not changed by this packaging pass. API deployment remains gated by VPS available memory below 352 MiB; hardware, independent MFA key recovery, and owner acceptance remain open.

## Desktop Gateway visual/accessibility recheck · 2026-12-11

- Opened the current packaged 0.5.0 Desktop candidate on a 1920×1080 display. The Russian Gateway login panel and all fields/buttons fit in the window without clipping; UI Automation exposed named Russian controls and reported the email field as focused in the initial view.
- This was a non-authenticated, read-only UI check. No password was entered and no login form was submitted. It verifies the first-run visual/accessibility surface only, not the authenticated account flow.
- GitHub Actions Quality run 261 passed for the refreshed candidate documentation commit `72efb469e6fc933fc3b58073d0272db34a700f5c`. Exact package hashes and remaining release gates are recorded in `docs/PRODUCTION_RELEASE_0.5.0.md`.

## Full local Release verification · 2026-12-11

- `dotnet build AstatRadon.sln -c Release` succeeded with 0 warnings and 0 errors.
- `AstatRadon.ServerChecks` passed all 51 checks. `AstatRadon.Smoke` passed all 134 checks, including authentication/session handling, Device Trust fallback behavior, role/capability gates, accessible labels, resize behavior, WSL package consent/path safety, local backup preservation, and encrypted Evidence Vault checks.
- All 35 Website regression scripts passed, and the Website/Server preparation archive cross-bundle verifier passed. These checks used local/in-process or isolated data.
- No production service, release catalog, user record, account, or live database was modified. Remaining external gates are TPM-ready hardware, a configured WSL distribution, independent production MFA-key recovery, VPS availability of at least 352 MiB before API restart/deployment, and final owner acceptance.

## Public intelligence transport review · 2026-12-11

- Hardened the NVD, CISA KEV, and Certificate Transparency HTTP clients to disable automatic redirects and cookies, matching the redirect-safe policy used by the other public-source clients. Added a ServerChecks regression for this configuration.
- Release solution build passed with 0 warnings and 0 errors using an item exclusion for stale nested `artifacts` directories; ServerChecks, Desktop Smoke, and all eight Website tool regressions passed. The first unqualified build encountered recursively copied stale artifacts and did not indicate a source error.
- This is a local/source branch update only. No Website/API production files, release metadata, live database, or account data changed. API restart/deployment remains gated until VPS memory reaches at least 352 MiB; public Beta package metadata remains unchanged.
- Gateway visual/accessibility inspection on the available display found the expected sign-in controls and labels at 1920×1080. The capture origin was (0,0); secondary-display placement and spoken Narrator output were not verified in this pass.

## Public-source handler candidate and preflight · 2026-12-11

- GitHub Actions Quality run #277 passed for commit `54c502a5a4c67ebe4f5d1aa106a7f20cefd4d600`, including the Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- ServerChecks now also asserts the effective registration line for each of the NVD, CISA KEV, and Certificate Transparency clients; its build and full server security suite passed. No packaged runtime files changed in this follow-up.
- Refreshed the local paired candidates and Linux API preparation. The Desktop/Website bundle verifier passed with 821 Desktop entries, 12 matching download chunks, 70 API files, 74 Website files, complete third-party notices, and no secrets or PDBs. API preparation archive: 158,981,281 bytes, SHA-256 `575BEF56DE81AB741041F717D75509CA1C0D65B18DA5A3C60CA091118FB98920`; API DLL SHA-256 `E429664BEA74D7D4CA0E6B260BE59834B3BA98E7A002DB9F250957D51C4192A3`.
- Read-only public preflight passed all 17 configured Website/API routes, both health checks (`ready`), four security-header checks, and live API/Website Beta package metadata alignment. No production service or data changed.
- The API candidate remains staged locally; deployment/restart is still gated below 352 MiB available VPS RAM. The live Website remains on its matching published package because this backend-only change does not change static Website files or the current download manifest.

## VPS staging cleanup · 2026-12-11

- Under the owner's request to remove unnecessary VPS files, inspected the active targets and API staging tree. `/opt/astatradon/current` resolves to `api-0.5.0-cve-count-robustness-20261209r1`; systemd uses `/opt/astatradon/current`. The two stale `api-cve-latest-20261209r1/r2` staging directories were not symlinks, were outside the active path, and their API payloads matched the corresponding immutable release directories byte-for-byte.
- Removed only those two duplicate staging directories. Both immutable release directories, all rollback backups, the current API, website roots, PostgreSQL, and user data were retained. This freed 48,331,840 bytes (~46.1 MiB); `/opt/astatradon/staging` is now empty apart from its directory entry.
- Post-cleanup read-only check: API, Nginx and PostgreSQL active; API restart count 0; current target unchanged; `/` has 2,155,388,928 bytes free. Available memory is 221,404 kB (~216 MiB), with no swap, still below the 352 MiB API deployment/restart guard. The cleanup did not upgrade RAM or make an API restart safe.
- No production code, release catalog, database, or account data changed. Full API deployment remains gated.

- Post-cleanup public read-only preflight passed all 13 site routes, `/health` and `/api/health` at `ready`, and API/catalog manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). GitHub Actions Quality run 264 passed for commit `10d644bab1d435e381fb67256c3e5b7481346bbb`.

- GitHub Actions Quality run 265 passed all stages (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions) for post-cleanup public preflight commit `a8d96814845557670525298c57e94396898d23c7`.

## Paired candidate refresh · 2026-12-11

- Current-source Windows x64 Desktop candidate: `AstatRadon-0.5.0-Beta-win-x64-manifest-bound-r1.zip`, 149,561,724 bytes, SHA-256 `F6FAEDBC0B3FBF5E12519396AC0BFA00704FB70636D1BD2DD2A46FA22FEBAF7C`.
- Matching Website candidate: 148,876,454 bytes, SHA-256 `7FBB34C860F9604F7CB175BFA953A5A72D4E9AD69ACE573BD793F23A686258CF`; 12 chunks reconstruct the Desktop archive. Server preparation: 158,956,455 bytes, SHA-256 `93A5CC25DFA4F19A243FCB3CE186239E8030AFAC2346C18F06B4C64F85C569FC`.
- Bundle verifier passed (821 Desktop entries, 70 API files, 74 Website files; third-party notices present; no PDBs/secrets). The Desktop archive includes the 128 KiB streaming manifest response limit and its regression.
- These are local preparation artifacts on `A:\AstatRadon-Clean-QA-20261211\artifacts`. Production still serves the prior catalog/manifest-matched Beta package. A switch is gated because current VPS memory is ~199 MiB against the documented 352 MiB minimum; no production files/services were changed. Current public routes and health checks pass, but package replacement is not active.

## Display and screen-reader follow-up · 2026-12-11

- The local Desktop candidate Gateway remained within a 1920×1080 capture (origin 0,0). The available interface could not enumerate monitors or safely move the window, so secondary-display and multi-monitor coverage are still open.
- Windows Narrator opened its keyboard-layout acknowledgement. The automation bridge could not dismiss/control that modal reliably; no persistent Narrator preference was changed and speech output was not verified.
- No production release or account change was made during this visual check. The existing VPS memory guard and all remaining acceptance gates above still apply.

## Gateway form and keyboard follow-up · 2026-12-11

- Visually checked the local Desktop candidate's Login, Registration, and Recovery forms at 1920×1080. Once the mode transition settled, the email, password, TOTP/recovery-code, registration, and confirmation controls appeared. UI Automation exposed named Russian fields.
- Keyboard focus moved from email to password and to password visibility; the TOTP input accepted focus and Tab moved to Login. No credentials were entered and no form was submitted.
- This capture was at origin (0,0), not the secondary display. Narrator spoken output remains unverified. Production Website/API and user data were not changed.

## Paired candidate verification and two-display check · 2026-12-11

- Built paired local QA candidates from source commit `96087e2feb2971371922c5a7a68d0e483dca8985`: Desktop `artifacts/AstatRadon-0.5.0-qa-20261211-96087e2-r1-win-x64.zip` (149,562,363 bytes; SHA-256 `4DCF10BC88C04BFA4D7A24A8A9D3E26ECD5BD6623EAB6A216F4FA82066029D58`), Website `artifacts/candidates/AstatRadon-Website-0.5.0-qa-20261211-96087e2-r1-candidate.zip` (148,876,580 bytes; SHA-256 `96B062242EF81B081BA33B6223552A97B82313B99F2422BBB3AC5A1C9FB020EF`), and Server preparation `artifacts/AstatRadon-Server-Release-0.5.0-qa-20261211-96087e2-r1-preparation.zip` (158,957,741 bytes; SHA-256 `CA70F3F10005EBBDB6AD70C42A53F9DF90AE10408D6591AFD3ECC5A4F32FE894`).
- The paired bundle verifier passed: 821 Desktop entries, 37 NuGet packages, 40 notice/license files, no PDB; 12 Website chunks reconstruct the exact Desktop archive; server manifests match 70 API files, 74 Website files, 8 server packages, and 9 notices, with no secrets or PDB.
- Release solution build passed with 0 warnings and 0 errors. ServerChecks, Desktop Smoke, all 35 Website regression scripts, startup-manifest validation, and third-party-notice validation passed. Public read-only preflight passed all 17 configured routes, both health checks (`ready`), and live API/catalog metadata agreement for the currently published package.
- Tested the packaged Desktop candidate on both available 1920×1080 monitors. On the secondary monitor, signed in using the owner-provided test account, verified the Overview, focused empty-language input for the Programming code-template tool, generated the Python example, and signed out. The account is surfaced with the `Admins` role in both clients; no admin action or account content was changed. On the primary monitor, visually checked the signed-out Gateway login panel and confirmed the candidate returned to sign-in. These checks do not replace the open spoken-Narrator acceptance test.
- The main public Website and API release remain on their existing matched package/catalog. No production service, release metadata, live database, or user content was changed. API restart/deployment remains blocked by VPS available memory below the 352 MiB guard; TPM readiness, independent MFA-key recovery, and owner acceptance remain open.
- GitHub Actions Quality run #298 passed for documentation commit `564ca543d67e613490888c74bc2d1fae0d346439`, including Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Fresh public preflight confirmed all 17 Website/API/release routes returned HTTP 200, `/health` and `/api/health` were `ready`, and the published API catalog matched the Website Beta manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Read-only check; no production state changed.
- Fresh fingerprint-pinned read-only VPS snapshot: `MemTotal=863,320 kB`, `MemAvailable=220,352 kB` (~215 MiB), swap 0, root free space 2,104,049,664 bytes; API/Nginx/PostgreSQL active, API `NRestarts=0`, `MemoryCurrent=175,030,272` bytes. Public HTTPS `/health` reported `ready`, build `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`. This remains below the 352 MiB API deployment/restart guard. No service, file or data was changed.

## Security and release verification · 2026-12-11

- Audited web UI rendering and API security boundaries: no `innerHTML`/`insertAdjacentHTML` use in first-party Website scripts; API security headers (CSP, frame denial, `nosniff`, referrer and permissions policies) are installed centrally. Profile image uploads are bounded, MIME/signature/dimension validated, decode pixel and concurrency limited. No confirmed new vulnerability was found in this pass.
- `AstatRadon.ServerChecks` passed, including profile image validation, authentication/MFA and trusted-device throttling, password reauthentication for device enrollment, safe public HTTP client redirects, SQL parameterization, administrative authorization and fail-closed database behavior.
- `AstatRadon.Smoke` passed all included Desktop checks, including Gateway accessibility, MFA flow, Device Trust storage/revoke paths, local restore preservation, investigation archive bounds, localized UI and safe release downloads.
- `Test-ThirdPartyNotices.ps1` and `Test-StartupManifest.ps1` passed. The release-bundle verifier passed under PowerShell 7: 821 Desktop entries, 37 NuGet packages, 40 license/notice files, 12 Website chunks reconstructing the exact 149,562,363-byte Desktop candidate (SHA-256 `4DCF10BC88C04BFA4D7A24A8A9D3E26ECD5BD6623EAB6A216F4FA82066029D58`), and server-preparation manifests matching 70 API files, 74 Website files and 8 packages; no PDBs or secrets.
- The first attempt to run the UTF-8 verifier under Windows PowerShell 5 failed to parse non-ASCII text; the test itself did not run in that shell. Re-running the same verifier with PowerShell 7 completed successfully. A combined `dotnet test` solution invocation reports no test projects (the checks are executable smoke harnesses); the actual ServerChecks and Smoke executables were run directly and passed.
- Website production files/catalog, API services, VPS, account data and release listing were not changed. The public preflight is still valid for the currently published matched release. The candidate remains local and the VPS memory guard / remaining acceptance gates documented above continue to block production deployment.

## Concurrent RBAC authorization regression · 2026-12-12

- The role-assignment endpoint now locks and reads the actor, target, and requested role definitions in the same transaction used for the account update and audit entry. The authorization decision uses a consistent snapshot of permissions, hierarchy priority, and assignability.
- The isolated PostgreSQL concurrency regression changed a custom role's permissions while an Admin attempted to assign it. Assignment waited 7.85 seconds for the role update, then returned 403; the target role remained Member and no success audit row was written.
- Verification: Release solution build, 0 warnings/errors; ServerChecks 57 assertions; Desktop Smoke 140 assertions; 43 Website/Control Center regression scripts; Community API/PostgreSQL integration 504 assertions (exit 0). All test fixtures were removed, API stopped, and the separate PostgreSQL test copy stopped.
- This is a backend authorization change; Website source and public manifests remain unchanged. Production API/site and account data were not modified. The latest documented VPS memory sample remains below the 352 MiB deployment/restart threshold, so the API candidate remains local.

## Responsive shell policy candidate · 2026-12-12

Prepared and cross-verified local candidate archives after extracting the Desktop context-pane breakpoint into a tested policy. Desktop ZIP: 149,562,830 bytes, SHA-256 `0c189feeb37c7c7df224376f8368fda4b342ed2b7d22e49ab5a15749aab43913`. Website candidate SHA-256: `f265747306cfa5a88ddc5a30f24caadab673c1da876f7399cd2717b840fc57f6`. Server-preparation ZIP SHA-256: `616988fb28fab511d388e4d7a24268421a24b6c7f4df53726850611b32cff2c3`.

`Test-ReleaseBundle.ps1` passed with 821 Desktop entries, 12 exact Website chunks, 70 API files, 74 Website files, and no secrets or PDBs. These are local preparation artifacts only. The Website source is unchanged; production Website/API were not switched. Interactive resize acceptance is still open, and API deployment remains behind the VPS memory gate.

## VPS capacity recheck and public manifest parity · 2026-12-13 03:25 UTC

Fingerprint-pinned read-only SSH reports `MemTotal=863,320 kB`, `MemAvailable=188,980 kB` (~184.6 MiB), no swap, and 2,270,756,864 bytes available on `/`. API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=209,469,440` bytes. The expected 5 GiB increase is not reflected in host memory. Available RAM is below the 352 MiB deployment/restart guard, so the new API package remains local and no API restart or release switch was attempted. No production service, file, database, account, or release metadata changed.

The read-only public preflight passed all 19 route, health, and catalog checks. `/health` and `/api/health` report `ready`; the API release catalog and Website manifest agree at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The production package remains the previously matched release. Windows reports `TpmPresent=False` and `TpmReady=False`; TPM-backed acceptance remains open.
The five previously approved staging paths (`release-0.4.83-20261130b/c/e/f/g`) were rechecked under `/srv/astatradon/staging`; all are absent, so no deletion was necessary. The current site/API targets do not reference those names. No other production files were changed.

## Production security-header correction · 2026-12-13

A duplicated set of API and Nginx security headers was corrected by making the Nginx proxy the single owner of `Cache-Control` and the six security headers. The API-provided copies are hidden before Nginx adds one authoritative copy. The canonical snippet is `docs/nginx/astatradon-security-headers.conf`; all proxied route locations retain `Cache-Control: no-store`.

The current production Nginx snippet was backed up at `/srv/astatradon/backups/nginx-security-headers-20261213-predupfix.conf` (old SHA-256 `736c17e21da4b2b8dfdd64aabf3c93e540672af8feafefc77016c5feca535ad4`). The replacement snippet SHA-256 is `2b1f3d733fcfc1c044bd2ebcd921c1ff3b31bda7e4aeb0f8695e41d2fa39f158`. `nginx -t` passed before and after the change; Nginx was reloaded successfully. API stayed active and was not restarted.

Post-change public verification passed all 19 configured routes/health/catalog checks. Eleven representative API and Website routes each returned one copy of `Cache-Control`, HSTS, `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy`, and CSP. Full local Release build, ServerChecks, Desktop Smoke, 45 Website/Control Center regressions, StartupManifest, and ThirdPartyNotices checks also passed. Code, configuration template, and regression test were pushed in commit `bb0b97605200ddcfe1ee20b79e5b9101be02358`.

The API release remains gated: VPS available RAM is still below the 352 MiB restart/deployment guard. Do not deploy/restart API or switch the public release package until capacity and remaining owner acceptance gates are satisfied.

## Paired package recheck and VPS capacity · 2026-12-13 03:51 UTC

`Test-ReleaseBundle.ps1` passed for the matched 0.5.0 Desktop, Website, and server-preparation archives: 821 Desktop entries, 37 NuGet packages, 40 Desktop license/notice files, 12 exact Website chunks, 70 API files, 74 Website files, and 8 server packages with 9 license/notice files. The archives contain no PDBs or server secrets.

Fresh fingerprint-pinned VPS sample: `MemAvailable=181,280 kB` (~177 MiB), no swap, API memory `198,553,600` bytes, API `NRestarts=0`, and all three services (API, Nginx, PostgreSQL) active. Root disk has 2,270,441,472 bytes free. This remains below the 352 MiB API restart/deployment guard. The live Nginx header snippet hash remains `2b1f3d733fcfc1c044bd2ebcd921c1ff3b31bda7e4aeb0f8695e41d2fa39f158`.

## API throttling correction · 2026-12-13

The general API rate limit now runs after static-file handling so Website HTML, CSS, and JavaScript do not consume dynamic API quota. Its default is 120 requests per minute; authentication routes retain their stricter configured limit. General API throttling responses now include `Retry-After: 60`. Local ServerChecks reproduce the former failure mode with a two-request API limit: three CSS requests remain successful, then two API requests pass and the third receives 429 with the retry header.

Prepared and cross-verified local candidates:

- Desktop: `artifacts/AstatRadon-0.5.0-api-throttle-20261213-win-x64.zip`, 149,564,578 bytes, SHA-256 `0F19F175CF4F92D82AD9889DCCC6BFA6717A9317B93F53CCDCCEED8F536B9059`.
- Website: `artifacts/candidates/AstatRadon-Website-0.5.0-api-throttle-client-20261213-candidate.zip`, 148,879,082 bytes, SHA-256 `EAB0590C4A73CD316ED91A9C56E1C6C21C9A72E05576692EDA92DBA72FEE6F5B`.
- Server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-api-throttle-client-20261213-preparation.zip`, 158,971,828 bytes, SHA-256 `8890F6B49536E7EDD0D8E7D1682359F51ABCAFB1DD1AFEA336ED5D14CE02ECA0`; Linux API DLL SHA-256 `C136D7AF1B16492EADAE8DC8BA9887A05BC22E399B716ED42D1DD3FDD3F0775E`.

The paired candidates include the Desktop fix that maps release-catalog HTTP 429 responses to concise Russian guidance instead of a raw system exception. Desktop Smoke verifies the 429 mapping; the Release solution build passed with 0 warnings and 0 errors. The bundle verifier confirmed 821 Desktop entries, 37 Desktop NuGet packages, 12 Website chunks reconstructing the exact Desktop archive, and 70 API files plus 74 Website files in the server preparation, with complete notices and no secrets/PDBs. These supersede the earlier same-day rate-limit candidates and remain local. The public Website source/release catalog were not changed; API deployment/restart remains prohibited until VPS available RAM exceeds the 352 MiB guard and the remaining acceptance gates close.

## Post-deployment verification and staging cleanup · 2026-12-14

- GitHub Quality run #449 (`49186356534`) completed successfully for commit `36b07bf42978e2a4039a6ee5a5f327d4b255bdac`. Both Windows Release/regression and PostgreSQL community authorization jobs passed.
- Rechecked the active VPS after deployment: API, Nginx, and PostgreSQL are active; `/health` is `ready` with the deployed build hash; Workspace and direct-message JS return HTTP 200; anonymous `/community/dialogs` returns 401. The root-owned production database backup remains readable by its owner and passes `pg_restore --list`.
- Removed only the dated staging ZIPs, preflight extraction, site overlay, and one-use deployment/migration scripts created for this rollout. Dropped the isolated migration-check clone database after confirming no active connections. Active and rollback releases, the production database, and its verified backup were preserved.
- This closes rollout verification and cleanup only. Overall 0.5.0 acceptance gates and the six open platform-overhaul checklist items remain outstanding.

## Public release preflight recheck · 2026-12-14

- The read-only `Test-PublicSiteRelease.ps1` check returned HTTP 200 for all 17 configured routes, including public health and control routes. Both health endpoints report `ready`; required HSTS, CSP, and content-type security headers are present on protected checks.
- The public API catalog and Website manifest still agree on the Beta 0.5.0 archive: 149,011,451 bytes, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`, with all 12 expected download chunk names. No account or release data was changed.
## VPS capacity recheck and public preflight · 2026-12-14

- Fingerprint-pinned read-only SSH reports 1,939,476,480 bytes RAM, 1,321,824,256 bytes available (~1.23 GiB), and 42,264,129,536 bytes free on `/`. API `MemoryCurrent` is 83,951,616 bytes, `NRestarts=0`; API, Nginx, and PostgreSQL are active.
- The public release preflight passed 17 configured routes, both `ready` health endpoints, required security headers, and API/Website package parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Read-only checks only; no deploy/restart or production data change occurred. Capacity now exceeds the 352 MiB guard, while TPM, independent production MFA-key recovery, screen-reader acceptance, remaining security review, and release acceptance remain open.

## Workspace deletion confirmation · 2026-12-14

A static Website update published accessible in-app confirmation before deleting local investigation cases, notes, entities, events, and links. Cancel, Escape, and outside click preserve the local data; deletion occurs only after explicit confirmation. The immutable Website root, root-only backup with verified SHA-256 manifest, and rollback pointer are recorded in `docs/SITE_DEPLOYMENT.md`. GitHub Quality CI #464 passed PostgreSQL integration, Windows Release, server checks, Desktop Smoke, and Website/Control Center regressions. The post-publish public preflight passed all 19 checks. This incremental Website improvement does not constitute final 0.5.0 release acceptance; remaining platform gates below stay open.

- 2026-12-14: GitHub Quality run #523 passed both PostgreSQL community authorization integration and Windows Release/regression checks for commit def1e75855748a0db25614e3c78941d2c5fcca1e. This verifies the candidate source CI only; TPM hardware, independent production MFA-key recovery, spoken Narrator confirmation, full cross-component/UI audit, and paired release approval remain open.
- The site candidate builder and paired archive verifier now block Terms/Privacy documents explicitly marked as draft. Both refusal paths were verified against the current local bundle, which therefore is not a publishable candidate. Owner-approved legal text is required before rebuilding a publishable pair; production remains unchanged.
- 2026-12-14: GitHub Quality run #526 passed PostgreSQL integration, Windows Release, ServerChecks, Desktop Smoke, and Website/Control Center regressions for commit 024b80b0bfe738b723a4eae3515c5ad9464d38a5. The rebuilt local Desktop launcher `--inspect` also exited 0; the paired archives remain blocked by the legal approval gate and other 0.5.0 acceptance criteria.

## Current public route recheck · 2026-12-14

- The updated read-only preflight now attempts every route and aggregates issues. On this run, 13 primary pages, `/health`, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; both health responses were `ready`, and the API catalog matched the Website Beta manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Current blocker: `/terms/` and `/privacy/` both return HTTP 404. This supersedes older all-routes-passed snapshots above. No production state was changed. Do not publish a release until owner-approved legal documents are available and pass the version/approval gate.
- The diagnostic change and regression were pushed in commit `66b0016764d1ccd12a068af005f7197c7b79c2b9`; GitHub Quality run #533 passed both workflow jobs.

## VPS read-only status check · 2026-12-14

- Fingerprint-pinned SSH confirmed the host is reachable and the active API, Nginx, and PostgreSQL services are healthy. Host memory: 1,894,020 kB total, 1,205,540 kB available (~1.15 GiB); free root-disk space: 41,950,396,416 bytes. API restart count is zero.
- The active API process has `Security__TotpEncryptionKey` configured. The secret value was not read or printed. This confirms service configuration only; it does not verify that the encrypted backup can be recovered independently of the current Windows profile.
- Read-only observation only: no files, services, accounts, databases, release metadata, or production settings were changed.

## Current Desktop build checkpoint · 2026-12-14

The newest local Desktop package is `artifacts/AstatRadon-0.5.0-overhaul-20261214-r3-win-x64.zip` (149,583,801 bytes; SHA-256 `DA0B0911012D9B795F3F25D80E925EA170B346E073F9C89B243FC1E4C165B9DB`). All 543 manifest hashes were checked against the archive, with zero mismatches; no PDB symbols are included. Packaged Desktop is version 0.5.0.0, launcher inspection exited 0, and Desktop Smoke passed 164 checks. GitHub Quality #559 passed; this local Desktop artifact does not clear the paired Website/API/legal or acceptance gates.

## VPS capacity and public preflight recheck · 2026-12-14

- Fingerprint-pinned, read-only SSH confirmed API, Nginx, and PostgreSQL are active. Active targets resolve to `/opt/astatradon/releases/api-20261214-direct-messages-r1` and `/srv/astatradon/releases/site-20261214-support-login-guard-r1/root`. Available memory was 1,205,892 kB (~1.15 GiB), swap 0, and root free space 41,499,045,888 bytes. All five owner-approved `release-0.4.83-20261130{b,c,e,f,g}` staging paths are absent; no deletion was needed.
- Public read-only preflight passed 17 of 19 routes. `/health` and `/api/health` returned `ready` on build `07149999DBA334CCAA0A120662F0A627B72BBD818D1B9051BF9EF182B9B80498`. The API catalog and Website Beta 0.5.0 manifest match at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The only failures remain `/terms/` and `/privacy/` (HTTP 404). Local documents are explicitly unapproved drafts, so this release gate remains open. Production was read-only; no file, service, account, database, or release metadata changed.
- GitHub Actions Quality run #590 (`49304638905`) passed for the documentation checkpoint commit, including PostgreSQL authorization integration, Windows Release, ServerChecks, Desktop Smoke, legal guard, and Website regressions.
