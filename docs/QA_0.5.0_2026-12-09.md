# AstatRadon 0.5.0 QA — 2026-12-09

## Full local verification · 2026-12-12

- Release solution build passed with 0 warnings and 0 errors.
- `tests/AstatRadon.ServerChecks` passed, including authorization gates on administration routes, role hierarchy/Owner protections, MFA and Device Trust, bounded rate limiting, database-degraded behavior, and support/community fail-closed paths.
- `tests/AstatRadon.Smoke` passed all Desktop startup, session, role-gating, accessibility, localization, local data, and tool-flow checks.
- All 34 Website/Control Center Node.js regressions and all 8 Website-tool checks passed.
- `scripts/Test-CommunityApi.ps1` passed against a temporary copy of the stopped QA PostgreSQL database. The integration run exercised 43 administrative routes, anonymous/member/role-based authorization, role delegation, token/session lifecycle, MFA and recovery codes, Device Trust, owner-scoped community/support/profile data, uploads, progression/CTF, and input limits. The temporary PostgreSQL clone was stopped afterward; the source QA database stayed stopped.
- `scripts/Run-LocalEmailIntegration.ps1` passed on the same isolated clone with Mailpit: registration/confirmation, invalid and replayed codes, password reset, revocation of existing sessions, and a fresh login with the new password. The first attempt failed before registration because a different QA service directory supplied mismatched database credentials; the generated email fixture was verified absent before the corrected run. All temporary services were stopped and the source QA database remained untouched.
- Read-only public release preflight passed all 17 configured routes, both health checks (`ready`), security headers, and 0.5.0 API catalog/Website manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Rechecked stored paired candidate with `tests/Test-ReleaseBundle.ps1`: Desktop 821 entries, 37 NuGet packages, 40 license/notice files, no PDB; the 12 Website chunks reconstruct the exact 149,558,787-byte Desktop archive (SHA-256 `a35af155fc4ef69c3245e3b3d351d8e256007f1334c93a309d8e2c01438c2437`); Website archive SHA-256 `1a82d13f9c4c2ec9fe7f928abfb578012afadbb94b3f554b3214760628949fc2`; server prep contains 70 API, 74 Website and 9 NuGet package entries matching the manifest, with `secretsIncluded=false` and no PDB.
- Startup-manifest and third-party notice regressions passed; the current NuGet advisory scan reported no vulnerable packages across all eight solution projects.
- These stored QA candidates were verified but not published. The public preflight still reports the live Beta package at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Fresh hardware/capacity gate check: Windows lists two 1920×1080 displays (DISPLAY2 begins at x=1920); `Get-Tpm` reports `TpmReady=False`. Fingerprint-pinned read-only VPS sample reports 884,039,680 bytes RAM total, 198,316,032 available (~189 MiB), no swap, and 2,110,013,440 bytes free on `/`. API, Nginx, and PostgreSQL are active; API restart count is 0 and `MemoryCurrent=189,906,944` bytes. The planned additional 5 GiB is not reflected in the VPS; the API restart/deployment guard remains 352 MiB.
- GitHub Actions Quality run #223 passed for `a0620baa886a5d554321aa52b3d69fa3ee4b65df`; run #224 passed for documentation commit `89b251104b0ef67fdcb0506b2e0f19df0f118afd`; run #225 passed for `d77b43a84d3f7f2ca13db9e0f84efd6ccfef3195`; run #227 passed for `167c3804d74d0082662a143bdea5ebc4fd58dad4`.
- Desktop sign-in had already been verified with the designated test account; this session was logged out and Gateway sign-in was confirmed on DISPLAY2. No profile, account settings, Academy progress, or platform data were changed.
- 2026-12-12 fresh-build follow-up on DISPLAY2: guest Academy displayed all nine lessons and the isolated CTF exercises; Nexus and Forum displayed their sign-in requirement. The owner-designated test login succeeded against the official API and resolved to `Admins · Administrator`; no administration pages or mutations were used. The session was logged out immediately. This account is not a Member-role acceptance test; test-account role intent should be confirmed before treating this identity as representative of an ordinary user.
- 2026-12-12 public homepage visual/browser pass: interactive demo switched to Arsenal; the JSON formatter produced readable indented output, SHA-256 of `abc` matched the standard digest, Base64 decode returned the expected offline lab marker, and malformed JSON showed a parser error instead of failing silently. Demo content states that it stays in the tab; the temporary browser tab was closed. No site source or production state was changed.
- Responsive visual pass on the published homepage, `/tools/`, `/academy/`, and `/workspace/`: at 320, 375, 768, 1024, and 1920 CSS-pixel viewport widths, `documentElement.scrollWidth` matched `clientWidth` on all four routes (no horizontal page overflow). At 320×800, visually checked the Arsenal and Academy content plus the Workspace login form; headings, fields, buttons, and navigation remained within the viewport. The temporary viewport override was reset and the tab closed; no production state or source files changed.
- GitHub Actions Quality run #337 passed all workflow steps for commit `6e5f5d61d5c6d16c77b26f38c21967eb072f2fa8`; run #338 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions for responsive QA commit `851d0cb5e68fd7ab7044f2b77701c096839ecc6d`.
- No code, public site, API, database, or release metadata changed during this verification pass. Remaining hardware, independent MFA recovery, VPS capacity, and final acceptance gates remain open.

## Public availability recheck · 2026-12-11 00:44 UTC

- Read-only HTTPS checks returned HTTP 200 for `/`, `/workspace/`, `/health`, `/api/health`, and `/status/`. Both health routes reported `ready` with the same API build hash `DAE366F62AAC97D8A19398D46CFEA31DB07E0416F7BF38034E1389D141ADDD70`.
- The homepage, Workspace, and Status responses included HSTS, CSP, `X-Content-Type-Options: nosniff`, and `Referrer-Policy: no-referrer`.
- No credentials were submitted and no production services, account data, configuration, or release metadata were changed. This confirms availability at the check time only; VPS memory capacity was not measured.

## VPS capacity recheck · 2026-12-11 00:48 UTC

- Fingerprint-pinned, read-only SSH reported 884,039,680 bytes RAM total and 167,694,336 bytes available (about 160 MiB), with no swap and 2,425,176,064 bytes free on `/`.
- API, Nginx, and PostgreSQL were active; API restart count was 0. The 352 MiB memory guard remains unmet, so no API restart or deployment was attempted.

## Website Member UI acceptance · 2026-12-11

- Used an isolated local HTTPS Release API with a cloned PostgreSQL data directory under `A:\AstatRadon-Website-QA`; `/health` returned HTTP 200 (`ready`) and `/workspace/` loaded.
- Signed in with a synthetic Member fixture. The page showed the Member role and Member navigation only; the profile did not expose email, and Arsenal exposed no administrative controls. API-only or unavailable integrations were not run.
- Signed out through the UI and observed confirmation that the server session was revoked. Stopped the local API and PostgreSQL service. The clone remains stopped for follow-up; production services/data were untouched.
- This closes the authenticated Website Member UI/ownership review. Narrator, resize, TPM, independent MFA key recovery, VPS capacity, and final owner acceptance remain open.

## Automated checks

- `dotnet build AstatRadon.sln -c Release --no-restore` — passed with 0 warnings and 0 errors.
- `tests/AstatRadon.ServerChecks` — passed.
- `tests/AstatRadon.Smoke` — passed.
- 36 Website and Control Center Node.js regression scripts — passed.
- GitHub Actions Windows run `48400970768` — passed Release build (0 warnings and 0 errors), ServerChecks, Desktop smoke checks, and all 36 Website/Control Center regression scripts.
- The Windows run exposed two line-ending assumptions in regression checks. Both were corrected while preserving source-parity and compressed-asset content checks; the complete Windows run then passed.

The checks cover authentication and MFA, Device Trust, authorization boundaries, release downloads, localization, keyboard focus, responsive layout, safe DOM rendering, local investigations, support, Nexus, Academy/CTF and bounded resource use.

## Manual UI review

- Opened the current 0.5.0 Desktop candidate on the official API, signed in with the designated test account, and confirmed the server-backed session and Overview loaded.
- Opened Profile, Academy and Nexus. Profile data and course/CTF content rendered; Nexus reported the selected channel and synchronized empty history.
- Signed out and confirmed Desktop returned to the Gateway sign-in screen.
- Opened the public website and Arsenal in a browser. The landing page and tool catalog rendered; the password generator produced a local result without sending input to a remote source.
- Reviewed screenshots of the open Desktop instances at their current window sizes. This was a spot check, not a complete Windows DPI, screen-reader or Member-role acceptance pass.

## Release status

This QA run made no production content, API, database or release-catalog changes. The current VPS capacity gate remains in effect; do not deploy or restart the API until a fresh capacity preflight passes. A separate Member-role account and independent MFA key-recovery validation are still required for full acceptance.

## Manual keyboard follow-up · 2026-12-10

- On the local 0.5.0 portable Desktop candidate, Tab moved the visible focus outline through the navigation buttons, including Arsenal, Investigations, and Nexus. The controls retain Russian accessible names in the accessibility tree.
- The captured application window did not include the full right edge of the display, so this pass does not establish a layout defect or full-screen monitor acceptance. Narrator/audio announcement and a complete multi-monitor DPI pass remain open.
- No account was signed in and no profile, preference, server, or production data was changed.

## Manual login and display-width follow-up · 2026-12-10

- On the current 0.5.0 portable Desktop candidate, signed into the designated test account through the displayed official `https://astatradon.online` Gateway. The server accepted the login and loaded the Overview as `Admins · Administrator`; the session banner confirmed the server-backed account connection.
- Checked the Dashboard at 1920×1080 and again with the window snapped to approximately half-width. Cards reflowed and text remained visible; the context column is hidden at the narrower width. This is a useful responsive-width spot check, not a measured DPI pass on the physical 24-inch display.
- Signed out through the account menu and confirmed the Gateway returned to its signed-out state. No profile, settings, or content was modified; sign-in and sign-out naturally updated the session state.
- Windows Display Settings confirmed two extended displays. Display 2 is 1920×1080 at 100% scaling in landscape orientation. Moved the candidate to display 2 and verified the Gateway at full-screen size; the earlier dashboard review was on display 1, plus a half-width responsive check. A complete DPI matrix and Narrator acceptance remain open. The test account is Administrator; a separate Member account is still needed for Member-role acceptance.

## Automated verification follow-up · 2026-12-10

- `dotnet build AstatRadon.sln -c Release --no-restore` — passed; 0 warnings and 0 errors.
- `tests/AstatRadon.ServerChecks` — passed, including authentication/MFA, Device Trust, authorization, bounded resource use, and degraded-database behavior.
- `tests/AstatRadon.Smoke` — passed, including startup sizing across display work areas, local backup merge, release downloads, localization, and security-sensitive client behavior.
- All 28 `tests/Website/*.cjs` and 8 `sites/astatradon/tools/test-*.cjs` regression scripts — passed (36 total).
- This run used local test harnesses and did not update production API, database, or release assets.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` — no packages with published advisories were reported by the configured NuGet source.
- A read-only scan of tracked non-document files found no private-key or common GitHub-token signatures. This signature scan is a narrow check and does not replace secret-scanning tools such as Gitleaks.
- `Run-LocalEmailIntegration.ps1` passed against the isolated AstatRadon TestLab PostgreSQL and local Mailpit: registration, unconfirmed-login denial, invalid and valid email confirmation, one-time confirmation-token rejection, login/logout, refresh-token revocation, password-reset email/code, invalid and valid reset, and revocation of pre-reset sessions. The generated QA account was deleted by the script; API and Mailpit listeners were closed afterward.
- `Test-CommunityApi.ps1` passed against the isolated AstatRadon TestLab PostgreSQL: migration and legacy-role checks, 43-route authorization mapping, Member/Owner/Admin role enforcement, session/MFA/recovery-code/Device Trust flows, Nexus/Forum/Dispatch/Support, achievements/XP/CTF, profile media/privacy, release validation, and rate limits. The check confirmed the prior CTF row was preserved; post-run checks found 0 matching temporary QA accounts, 0 temporary Dispatch fixtures, and no test API/Mailpit listener left running.
- Fingerprint-pinned read-only VPS preflight on 2026-12-10: public site, `/api/health`, and `/api/releases` each returned HTTP 200; API health was `ready`, and API/Nginx services were active. The five previously approved staging paths were already absent, so no deletion was needed. `/` has 2.7 GiB available, but `MemAvailable` is about 120 MiB and swap is absent, still below the 352 MiB deployment/restart threshold. No production service, file, database, or release metadata was changed.
- Re-ran `tests/Test-ReleaseBundle.ps1` for the latest paired visual-category candidate: Desktop has 821 entries, 37 NuGet packages, and no PDB; the 12 Website chunks reconstruct the Desktop archive exactly (149,556,936 bytes, SHA-256 `58E6E50F2EE3DB67A768FD57E6B44FAFA2847DCA33D1EBD45CB7A7BCE3E0D925`); server prep has 70 API and 74 Website files, matches its manifest, and declares `secretsIncluded=false`.
- Compared the candidate archive to the published Beta r10e archive: 57 file entries changed, were added, or were removed across 776 old and 818 candidate files. The archive hash difference reflects real binary/catalog/license changes, not zip timestamps alone. The candidate (148,869,385-byte Website archive; server prep 158,927,975 bytes) remains local pending owner acceptance, catalog coordination, and capacity checks; no production package or metadata changed.
- Sampled the running 0.5.0 visual-category Desktop candidate at idle six times over 40 seconds: working set stayed at about 200 MiB and private bytes at about 120 MiB. This is a stable short idle observation, not a full memory/CPU benchmark.

## Additional packaging checks · 2026-12-10

- `tests/Test-StartupManifest.ps1` passed: optional server output may be omitted while the required Desktop output is enforced.
- `tests/Test-ThirdPartyNotices.ps1` passed: NuGet license expressions/files, notices, project URLs, and copyright are carried through; missing declared license files are rejected.
- `tests/Test-ReleaseBundle.ps1` passed for the paired visual-category candidate: Desktop 821 entries / 37 NuGet packages / 40 notices and license files / no PDB; Website 12 chunks reconstruct the Desktop archive exactly (149,556,936 bytes; SHA-256 `58e6e50f2ee3db67a768fd57e6b44fafa2847dca33d1ebd45cb7a7bce3e0d925`); server preparation 70 API files, 74 Website files, 8 NuGet packages, manifest hashes match, `secretsIncluded=false`, and no PDB.
- GitHub Actions `Quality checks` run 61 (`48472917407`) passed on current PR head `d120f38`.
- Live-screen follow-up: the published homepage loaded in Chrome at `https://astatradon.online/`, advertised Windows x64 0.5.0 Beta, and reported that the API catalog and download package agree. The latest candidate Gateway exposed the official API endpoint and accessible login controls; no credentials were entered.
- GitHub Actions `Quality checks` run 63 (`48473639750`) passed on commit `80bbe1d`.

## Live public-site preflight · 2026-12-10

- Added `scripts/Test-PublicSiteRelease.ps1`, a credential-free, read-only gate for 13 public pages, the two health routes, release catalog and Website manifest. It requires HTTP 200, `ready` health, HSTS/CSP/`nosniff` on the homepage, Control Center and health routes, and an exact version/channel/size/SHA-256/12-chunk manifest match.
- The script passed against `https://astatradon.online/`: all 17 routes returned HTTP 200, both health routes were `ready`, and the published Beta 0.5.0 catalog and manifest matched at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- This check created no account or release data and changed no production files/services. It verifies reachability and public metadata, not authenticated user flows or the unreleased local candidate.

## Latest repeat verification · 2026-12-10

- GitHub Actions Quality run `48475754839` passed on source commit `4bc92575e5daf7b541719e854a247aaa52821ede`.
- Repeated the Release solution build (0 warnings/errors), Desktop Smoke, ServerChecks, all 28 Website regressions, and all 8 Website-tool regressions; every check passed.
- Startup-manifest and third-party notice checks passed. The paired visual-category release bundle passed again: 821 Desktop entries, 37 NuGet packages, 40 notice/license files, no PDB; all 12 Website chunks reconstruct the 149,556,936-byte Desktop archive with SHA-256 `58E6E50F2EE3DB67A768FD57E6B44FAFA2847DCA33D1EBD45CB7A7BCE3E0D925`; the server preparation manifest matches 70 API and 74 Website files and declares `secretsIncluded=false`.
- The read-only public-site release preflight passed all 17 routes, required security headers, API health, and the published package manifest. The local candidate remains distinct from production; no website/API publication or account/data change was made.

## Keyboard focus spot check · 2026-12-10

- On the test Gateway candidate, three Tab presses visibly moved focus `Email → Password → Show password`; the Windows focus rectangle followed each control. No password was entered, the checkbox was not toggled, and no server request was made.
- The computer-control tool's UI Automation snapshot continued to report Email as focused after each press. This is a stale focus field in that snapshot, not evidence that the app's visible keyboard navigation failed. Narrator/Accessibility Insights acceptance remains open.
- No application source or production service changed in this check.

## Desktop test-account authentication · 2026-12-10

- Using the owner-designated test account, the current Desktop candidate authenticated against its configured official API on DISPLAY2 and loaded Overview as `Admins · Administrator`; the session indicator showed a connected server account.
- Signed out through the account menu. Gateway returned to its signed-out state and the email/password fields were cleared. No profile, settings, trust-device, or community data was changed; the expected test login/logout session history is the only account-side effect.
- This verifies the authenticated Desktop path for the Administrator test account only, not a regular Member account, MFA-enabled sign-in, or trusted-device flow. Those acceptance checks remain open where noted.

## Gateway accessibility follow-up · 2026-12-10

- Added accessible name, status-bar role, and polite live-region metadata to the WinForms Gateway message; Desktop Smoke now guards these properties. Release build and the focused Smoke assertion passed.
- Launched the new Gateway build in no-login mode and checked the UI Automation tree: the status bar and login controls are exposed. Visually inspected the form on both active 1920×1080 displays; layout remained centered and usable on each. Narrator output is still not verified, because the accessible tree does not expose the live-setting value.
- No credentials were entered and no network request was made. Production site/API untouched; latest VPS available memory remains under the release gate.

## CI runtime update · 2026-12-10

- Replaced the three Node 20 GitHub Actions pins with SHA-pinned Node 24 releases and disabled setup-node automatic package caching. Awaiting CI confirmation that the deprecation warning is gone and the full release checks remain green.

## Paired package refresh and release preflight · 2026-12-10

- Rebuilt the Windows x64 Desktop archive with the latest Gateway launcher: 149,557,465 bytes; SHA-256 `B5D9E5F83B7AD4615461E0210C31C6FA81EB44BFB1151237C2AC045F7BE7E25D`. Startup `--inspect` passed.
- Created a matching Website Beta candidate and server preparation bundle. `tests/Test-ReleaseBundle.ps1` passed for all three: 12 chunks reconstruct the Desktop ZIP; 70 API files, 74 Website files, and 8 server NuGet packages match the manifest; no PDB or included secret.
- Website archive SHA-256 `3A6542A88769E61CC659369D30735718DEE902C4365361709210F3F2B498021E`; server prep archive SHA-256 `688522660DFCE643B90CE92DADA40CFDD73B79E100FD772C6B5C44352A0264F3`.
- Rechecked PR #57 at `b22cd77`: all three Windows checks succeeded with zero annotations. Production remains unchanged because available VPS memory is about 101 MiB, below the 352 MiB release gate; all three services are active and swap is absent.

## Live preflight refresh · 2026-12-10 20:05 CET

- Repeated the credential-free public release preflight: all 17 routes and health/catalog endpoints returned HTTP 200; API health was `ready`, and the published Beta 0.5.0 catalog exactly matched the Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- A separate fingerprint-pinned, read-only VPS sample found API, Nginx, and PostgreSQL active, API restart count 0, and 149,950,464 bytes in the API cgroup. The host reports 193,359,872 bytes available RAM (~184 MiB), no swap, and 2,725,924,864 bytes free on `/`. Memory remains below the 352 MiB deployment/restart guard; no production files, services, data, or release metadata were changed.
- Read-only visual pass of the published `/tools/` page at 1920×1080 confirmed the header, navigation, analysis form, and controls render without visible clipping. The tool was not executed, so no generated value was exposed; the browser was returned to its original Workspace sign-in page.

## Full regression and live-tool follow-up · 2026-12-10

- Rebuilt `AstatRadon.sln` in Release with `--no-restore`: passed with 0 warnings and 0 errors.
- `AstatRadon.ServerChecks` and `AstatRadon.Smoke` both passed. The checks include authentication/MFA and authorization failures, degraded database behavior, desktop tool validation, downloads, localization, and startup window bounds.
- All 38 website and Arsenal tool regression scripts passed.
- `Test-StartupManifest.ps1` and `Test-ThirdPartyNotices.ps1` passed. `Test-ReleaseBundle.ps1` passed for the paired Gateway status Node 24 candidate: Desktop 821 entries / 37 NuGet packages / 40 license and notice files / no PDB; Website 12 chunks reconstruct the 149,557,465-byte archive with SHA-256 `b5d9e5f83b7ad4615461e0210c31c6fa81eb44bfb1151237c2ac045f7be7e25`; server preparation has 70 API and 74 Website files, matching manifest, `secretsIncluded=false`, no PDB.
- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` reported no packages with published advisories from the configured NuGet source.
- The read-only public-site preflight passed all 17 routes, required health states, and matching published API/Website manifests (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). This remains the currently published package; it is distinct from the local candidate.
- Manually exercised the public Arsenal JSON formatter in Chrome at 1920×1080: valid JSON produced a result, invalid JSON showed a parser error, and Clear reset the input and result. The sample contained no personal or production data.
- No application source, production site/API, account, database, or release metadata was changed during this verification.

## Live recovery and capacity recheck · 2026-12-10 19:31 UTC

- `scripts/Test-PublicSiteRelease.ps1` passed all 17 routes; both health endpoints are `ready`; the API Beta 0.5.0 catalog matches the Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Fingerprint-pinned read-only VPS check found API, Nginx, and PostgreSQL active, 175,556 kB available RAM (~171 MiB), no swap, and 2,725,236,736 bytes free on `/`. The API unit reports `NRestarts=0` in its current systemd state. No production service was restarted or modified. The available memory remains below the 352 MiB deployment guard.
- Visual homepage check on DISPLAY1 (1920×1080) confirmed news/roadmap loaded, the outage banner cleared, and the matched-package download became enabled. The recent API outage is recovered at this sample time; this does not prove sustained availability.
- The 0.5.0 local candidate remains unpublished. No account, release metadata, website asset, API file, database record, or other production data changed.

## Regression and display recheck · 2026-12-10 19:39 UTC

- GitHub Actions run 147 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regression steps for commit `bda9bd86d002ca66ad5ca451e80b990d1a759515`.
- Local Website and Control Center regressions: 38 passed. The read-only release preflight passed all 17 routes, both health endpoints at `ready`, and API catalog/Website manifest agreement (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Inspected both 1920×1080 displays. Production Website was visible on DISPLAY1; three Desktop test windows were visible across DISPLAY1 and DISPLAY2. UI Automation identified the login form elements, but keyboard traversal automation stalled and was reset without form submission. Narrator remains unverified.
- No source, user/account data, website assets, API files, database records, or production services changed in this recheck. The local candidate remains unpublished and release gates remain open.

## Server/Desktop verification · 2026-12-10 19:44 UTC

- Local Release runs of `AstatRadon.ServerChecks` and `AstatRadon.Smoke` both passed. GitHub Actions run 148 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Local checks covered authorization, MFA, rate limiting, database-degraded responses, Device Trust, download handling, startup bounds, data-preserving backups, localization, and accessible UI labels. Tests used local or isolated data only.
- No production services, records, account state, or release catalog were changed.

## Gateway keyboard focus follow-up · 2026-12-10

- Rechecked the packaged Gateway on DISPLAY2 (1920×1080 at 100%; window capture 1426×752). Visible focus traversed the sign-in flow in order: email → password → show password → sign in → resend confirmation → continue as guest → reduced-motion setting. Reverse traversal returned through the same controls.
- The check used only Tab and Shift+Tab. No credentials were typed, no button activated, and no request was submitted. The app remained on the signed-out Gateway.
- The visual focus outline moved correctly, but the UI Automation `focused_element` field remained stuck on Email throughout. Treat this as a test tooling/accessibility-tree discrepancy; screen-reader focus announcements still need a separate Narrator check.

## Isolated API rerun · 2026-12-10

- Re-ran `scripts/Test-CommunityApi.ps1` against the dedicated TestLab PostgreSQL 16 cluster on loopback using ports 55435/17045. All 494 assertions passed; no failure or degraded-provider lines were reported.
- Queried the test database after cleanup: zero accounts remained with the suite's temporary `nexustest_`, `nexusother_`, or `legacyanalyst_` prefixes. PostgreSQL was stopped after verification, and test ports 55435/17045 were no longer listening.
- Production API/site and user accounts were not used or changed.

## VPS capacity recheck after expected RAM increase · 2026-12-10

- Fresh fingerprint-pinned, read-only SSH sample: `MemAvailable=173384 kB` (~169 MiB), no swap, and 2,724,954,112 bytes free on `/`. API, Nginx, and PostgreSQL are active; API `NRestarts=0`, `MemoryCurrent=143,884,288` bytes.
- Available RAM remains below the documented 352 MiB deployment/restart guard. The expected memory increase is not reflected in the host yet, so the 0.5.0 production candidate remains unpublished and no service was restarted.
- GitHub Actions Quality checks run 151 passed for commit `5828a844820a433765e215701020bca04963d0b3`.
- No production files, services, database records, accounts, or release metadata were changed.

## Public release preflight · 2026-12-10

- Latest credential-free `scripts/Test-PublicSiteRelease.ps1` passed: all 13 public pages returned HTTP 200; `/health` and `/api/health` were `ready`; `/api/releases` and `/download/release.json` returned HTTP 200.
- The published Beta 0.5.0 API catalog and Website manifest still agree at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- GitHub Actions Quality checks run 152 passed. The preflight was read-only; no account or release data changed.

## Browser and release recheck · 2026-12-10

- Public preflight passed again: all 13 Website routes returned HTTP 200; `/health` and `/api/health` were `ready`; the API Release Catalog and Website manifest agreed on the 149,011,451-byte Beta package and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The public `/workspace/` sign-in form loaded. Keyboard focus visibly reached the password field and the return-to-site link; no credentials were submitted from the browser form.
- The owner-provided Desktop test login succeeded and displayed `Admins · Administrator`. I signed out immediately, cleared the login fields, and did not open privileged panels or change account content. This account does not validate Member access; a distinct Member test account remains necessary.
- Website and Control Center regressions completed across 38 scripts with 41 passing assertions and no failing scripts. The isolated TestLab PostgreSQL/API ports were closed afterward; production site content, API configuration, and release metadata were unchanged.

## Member-role Desktop acceptance · 2026-12-10

- Used a disposable Member fixture in the isolated local TestLab PostgreSQL/API on loopback only. The packaged Desktop client was temporarily pointed to `https://localhost:17046`; no test credentials were sent to production.
- Desktop sign-in reached the Overview and showed `Участник` / `member_ui_qa_run154`. The normal member sidebar contained no administration section; the account menu exposed only profile, account security, sign-in history, and sign out. Signed out successfully (API returned 204).
- Restored the Desktop API address to `https://astatradon.online/`. Soft-deleted the temporary fixture, revoked its remaining local session, stopped the local API and PostgreSQL, and confirmed ports 17046/55436 were closed.
- This closes the missing Member UI role check. It does not close the separate Narrator/DPI checks or the production memory gate; no production files, services, accounts, or release metadata were changed.

## Secondary display and 125% scaling pass · 2026-12-10

- Windows Display Settings confirmed Extended mode with both displays at 1920×1080. The test client (`guest-offline-qa-20261210-r2`) was moved to display 2; only display 2 was temporarily changed from its original 100% to 125%, then restored to 100% and verified in Settings.
- At 125%, the signed-out Gateway remained vertically scrollable and its visible controls could be reached by keyboard with a visible focus outline. Continued as guest and confirmed the Arsenal navigation, catalog, search, tool cards, and local-only guest status rendered. No tool was executed and no account data was entered. The content remained horizontally within the app window; vertical scrolling was available.
- Narrator was enabled in Windows settings and its process was running. Spoken announcements were not acoustically verified because no speech viewer/audio capture was available. UI Automation focus metadata has previously remained stale while the visible focus outline moved; this pass does not resolve that discrepancy.
- The 125% check was on display 2 only. Display 1 remained at 100%. The test client used for this pass remained in guest mode; no production login was used and no production data or release state changed.

## Featured achievement ownership regression · 2026-12-10

- Built the full Release solution successfully with 0 warnings and 0 errors; `AstatRadon.ServerChecks` and `AstatRadon.Smoke` both exited successfully.
- Ran the full Community API integration suite against a cloned isolated PostgreSQL 16 cluster bound to `127.0.0.1:55442`, with the API on `127.0.0.1:17052` and Mailpit on loopback. A valid earned-badge selection succeeded; an unearned catalog code and a null code each returned HTTP 400. The previously saved badge selection remained unchanged after both rejected writes.
- Post-run fixture counts for temporary accounts, Dispatch announcements, and custom roles were `0:0:0`. PostgreSQL, API, and Mailpit test listeners were confirmed closed. Production Website, API, accounts, and release metadata were not changed.

## Verification refresh · 2026-12-11 01:03 UTC

- Rebuilt `AstatRadon.sln` in Release with `--no-restore`: passed with 0 warnings and 0 errors.
- `AstatRadon.ServerChecks` passed the authentication/MFA, authorization, SQL parameterization, Device Trust, release URL validation, health/degraded-database, community/support, and upstream-response checks.
- `AstatRadon.Smoke` passed Desktop window-bound/DPI policy, session clearing, signed-out startup, release downloader, accessibility/localization, investigation backup, and tool-engine checks.
- All 32 `tests/Website/*.cjs` regressions passed, including source parity, UI focus, role gating, Workspace, identity, release consistency, localization, CTF, and error handling. All 8 `sites/astatradon/tools/test-*.cjs` scripts passed, including Evidence Vault crypto/tamper checks, local investigations, DOM safety, admin re-authentication, and web configuration audit.
- The read-only public release preflight passed all 13 public routes, both health endpoints (`ready`), the API release catalog, and the download manifest. Published Website/API Beta 0.5.0 metadata agrees at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- No application source or production data was changed in this verification. This does not close the existing Narrator, successful resize, TPM hardware, independent MFA key recovery, VPS memory, or final owner acceptance gates.

## Release artifact revalidation · 2026-12-11 01:09 UTC

- Re-ran `tests/Test-ReleaseBundle.ps1` against the selected local paired candidate. Desktop: 821 entries, 37 NuGet packages, 40 notice/license files, no PDB. Website: all 12 chunks reconstruct the exact 149,557,465-byte Desktop ZIP (SHA-256 `b5d9e5f83b7ad4615461e0210c31c6fa81eb44bfb1151237c2ac045f7be7e25`) and use the neutral download name. Server preparation: 70 API files, 74 Website files, 8 NuGet packages, and 9 notice/license files match the manifest; `secretsIncluded=false`, no PDB.
- `Test-StartupManifest.ps1` and `Test-ThirdPartyNotices.ps1` passed, including missing-required-component and missing-license rejection fixtures.
- Fingerprint-pinned read-only VPS check: `MemAvailable=153012 kB` (~149 MiB), no swap, 2,424,967,168 bytes free on `/`; API, Nginx, and PostgreSQL are active. All five previously owner-approved staging paths under `/srv/astatradon/staging` are absent, so no deletion was made.
- GitHub Actions Quality run 184 for commit `d5b052123a0672f1cbc6d0bb672435f7e22db3b0` completed successfully (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions).
- The selected release remains unpublished. This read-only check does not close the Narrator, confirmed window-resize, TPM, independent MFA key recovery, VPS memory, and owner-acceptance gates; no production site, API, database, account, or release metadata was changed.

## Dependency and workflow check · 2026-12-11 01:13 UTC

- `dotnet list AstatRadon.sln package --vulnerable --include-transitive` completed against nuget.org: no vulnerable packages were reported for any of the eight solution projects.
- GitHub Actions Quality run 185 for commit `20edb0ae7551bca38d2ea3dbaf3763fba8b039cd` completed successfully: restore, Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- The full local candidate bundle and packaging fixture checks are recorded immediately above. Production acceptance gates remain open; no application or production content changed in this check.

## Production availability and capacity refresh · 2026-12-11 01:17 UTC

- Credential-free public preflight passed all 13 Website routes, `/health` and `/api/health` (`ready`), `/api/releases`, and `/download/release.json`. Published Beta 0.5.0 API/Website metadata still agrees at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Fingerprint-pinned read-only VPS sample: `MemTotal=863320 kB`, `MemAvailable=186420 kB` (~182 MiB), no swap, 2,424,840,192 bytes free on `/`; API, Nginx, and PostgreSQL are active; API restart count is 0. The expected memory increase is still not present and available RAM remains below the 352 MiB deployment/restart guard. No deployment or restart was attempted.
- The overhaul branch is synchronized with `origin` at `5d2cd1bf0e3a800ef4c1eedd49ca4c3eb9f098ad`. The check was read-only; no site/API release files, records, accounts, or services changed.

## VPS temporary workspace cleanup and follow-up · 2026-12-11 01:31 UTC

- `scripts/Test-PublicSiteRelease.ps1` passed all 13 Website routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`. Both health routes were `ready`; the API catalog and Website manifest agreed on Beta 0.5.0 at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- The pinned SSH host fingerprint was verified. Read-only inspection found 884,039,680 bytes RAM total, 196,001,792 bytes available (~196 MiB), no swap, 2,424,709,120 bytes free on `/`, API/Nginx/PostgreSQL active, and API restart count 0. API restart/deployment remains gated below 352 MiB.
- Removed only older project staging/test files under `/tmp` matching the inspected project artifact names and older than two days; no files were open according to `lsof`. Preserved the two latest Nexus mobile staging assets. `/tmp` decreased from 103 MiB to 58 MiB, reclaiming about 45 MiB. Release roots, rollback links, backups, logs, live site/API, and PostgreSQL were not modified. Post-cleanup checks confirmed the two preserved files still exist, all three services remain active, `/` and both health endpoints return HTTP 200, and `/tmp` is 58 MiB.
- A source scan of 43 `/account/admin` route blocks found a permission check or shared protected handler in each; no unguarded candidate was found. This was a targeted source scan, not a replacement for the existing API integration suite.
- Windows inventory still reports two 1920×1080 displays and a responding AstatRadon Desktop process. Screen capture remains bound to the active War Thunder match and AstatRadon accessibility state is unavailable; no input was sent. Narrator, confirmed window resize, TPM runtime, independent MFA key recovery, VPS capacity, and final acceptance remain open. No application source or public site content changed. Git branch HEAD at this check: `e4c62443d64eb1fe8671c6c2a9da04f22ba3f55d`.

## Windows UI and CI follow-up · 2026-12-11 01:37 UTC

- GitHub Actions Quality run 188 for `0fdd2f74391b1ee54e4e8493b76984b0dd3beff4` completed successfully: Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Two 1920×1080 displays are present. The running Desktop window was selected and moved toward the second display; a manual resize attempt was interrupted by the user's physical Escape key. No successful changed dimensions were observed, so the resize acceptance gate remains open. No account credentials were entered and no form was submitted.
- The in-progress catalog source review found that website tools without an executable handler are downgraded to unavailable and disabled; this matches the existing localization regression. This was a targeted check, not a full acceptance audit.
- No application source or production content changed in this follow-up. Narrator, confirmed Desktop resize, TPM hardware, independent MFA key recovery, VPS memory threshold, and final acceptance remain open.

## VPS capacity and public-site refresh · 2026-12-11 01:39 UTC

- Fingerprint-pinned read-only SSH found `MemTotal=863320 kB`, `MemAvailable=204872 kB` (~200 MiB), no swap, and 2,424,483,840 bytes free on `/`. API, Nginx, and PostgreSQL are active; API restart count is 0 and API memory current is 150,024,192 bytes. Capacity remains below the 352 MiB API restart/deployment guard; no restart or deployment was attempted.
- `scripts/Test-PublicSiteRelease.ps1` passed all 13 Website routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; health was `ready`, and the Website/API Beta 0.5.0 metadata matched at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- This was a read-only check. No code, public content, release data, account, database, or service was changed.

## Workspace case and research-note storage separation · 2026-12-11

- Runtime regression confirmed the Workspace Research Notes save handler uses its dedicated localStorage key and leaves existing Case Manager data intact. Website and API-served source copies match.
- All 40 Website/Control Center regression scripts passed. GitHub Actions Quality run 191 passed Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Static-only Website publication completed with verified candidate/live hashes, rollback link, and root-only backup. Public preflight passed; health was `ready`; Website/API release metadata remained matched. API restart count was unchanged; no API, database, account, or release-catalog mutation occurred.
- VPS available memory was about 199 MiB, below the 352 MiB API restart/deployment guard. Narrator, confirmed Desktop resize, TPM hardware, independent MFA key recovery, and owner acceptance remain open.

## Public preflight and local TPM capability · 2026-12-11 02:05 UTC

- Fresh read-only public preflight passed all 17 Website, health, API catalog, and download-manifest routes. Both health endpoints returned `ready`; Beta 0.5.0 API catalog and Website manifest still match at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Read-only `Get-Tpm` reports `TpmPresent=False` on this Windows machine. No TPM settings were changed. Hardware-backed Device Trust still requires a TPM-equipped Windows test host.
- GitHub Actions Quality run 192 for documentation commit `426a6d193d5e72bbc003c4a1020dd882158a19e6` was still running at the time of this check. No local or production account, release data, service, or website content changed in this verification.

## Release verification continuation · 2026-12-11

- Fresh local Release solution build succeeded with 0 warnings and 0 errors using a separate output directory because the open Desktop process held the normal output assemblies. The running app was not closed or modified.
- Executed the existing Release ServerChecks and Desktop Smoke binaries: exit code 0 for each, with 51 and 123 passing checks respectively.
- Re-ran all 32 Website/Control Center regressions and all 8 Website-tool regressions; every script passed.
- GitHub Actions Quality run 192 for commit `426a6d193d5e72bbc003c4a1020dd882158a19e6` and run 193 for the current documentation commit both completed successfully.
- Public read-only preflight and TPM capability result are recorded above. The TPM-backed test remains open because this host has no TPM. No production service, data, release package, or public Website source changed in this local verification.

## Desktop Gateway scroll regression · 2026-12-11

- Fixed the shared content `ScrollViewer` retaining its previous vertical offset when switching between app pages or Gateway sign-in mode. On those transitions, the content now returns to the top; in-page refreshes keep their scroll position.
- Added a Desktop Smoke source regression for the scroll reset. Full Release solution build passed with 0 warnings and 0 errors; Desktop Smoke passed 124 checks.
- Visual follow-up is still pending: two displays are available, but War Thunder is currently active and the Desktop window was left untouched. The earlier capture showed the signed-out Gateway page restored below its top; this source fix has not yet been visually confirmed.
- No Website/API behavior or production release files changed. No production service, account, or data was modified.

## Live Desktop, hardware and VPS recheck · 2026-12-11

- Captured the existing AstatRadon window without focusing it or sending input. The visible signed-out Gateway is scrolled to about 100.66 DIP and clips the top of its logo, reproducing the reported layout issue in the already-running process. That process predates the fix; no login action or form edit occurred. Visual validation of the rebuilt process is still pending while War Thunder is active.
- The window is responsive on DISPLAY2, 1920×1080; both attached displays report 1920×1080. `Get-Tpm` reports no TPM present/ready, and Narrator is not running. These hardware/accessibility acceptance checks remain open.
- Fingerprint-pinned, read-only VPS check at 2026-12-11 03:36 UTC: `MemAvailable=212,402,176` bytes (~202.6 MiB), no swap, 2,415,415,296 bytes free on `/`; API, Nginx and PostgreSQL active; API restart count 0. Memory remains below the 352 MiB deployment/restart guard; no restart, deletion or deployment was attempted.
- GitHub Actions Quality run 197 passed for the documentation correction. The source change itself passed run 195 (Release build, ServerChecks, Desktop Smoke and Website/Control Center regressions). The public Website preflight remains green; no Website/API/release data changed.

## Isolated release-candidate rebuild and Gateway visual check · 2026-12-11

- The first portable build attempt collided with the already-running Desktop assemblies. Added an optional isolated `BuildBaseOutputPath` to `Build-PortableRelease.ps1`, with a guard against placing build output inside the package, and made Desktop Smoke locate the checkout when run from an isolated output directory.
- PowerShell syntax passed; the isolated Desktop Smoke build completed with 0 warnings/errors and all 125 checks passed. The candidate bundle verifier passed: Desktop has 821 entries, 37 NuGet packages and 40 license/notice files with no PDB; Website has 12 chunks reconstructing the exact 149,558,595-byte Desktop archive; the server preparation has 398 API files, 74 Website files and 9 license/notice files, with no PDB and `secretsIncluded=false`.
- Paired local-only candidates: Desktop SHA-256 `8705febbcc0e3633e55d2691f3601174296a5bcdd53f1206cafd7a59f2b01f0a`; Website ZIP SHA-256 `d29a3eda669f14d35abd586874436c299e156308cfce9c4ef9c07112cd6c4889`; server preparation ZIP SHA-256 `792a0a84d34062d864d2d4e5ec9790637f81e19bf4c491129742eb8ac2fa872f`.
- Earlier snapshot: launched the packaged candidate and confirmed its Gateway starts with the complete logo visible and the public platform connection confirmed on DISPLAY1 (1920×1080). At that time, the second-display visual pass and login check were still open; the later 2026-12-11 continuation below closes those specific checks.
- These are unpublished local candidates. No public Website, API, database, account, VPS service, or release metadata changed. Quality run 198 passed for the previous GitHub commit; the isolated-build and smoke-harness changes remain uncommitted and need a new CI run after push.
# QA continuation · 2026-12-11

- GitHub Actions Quality run #199 passed for commit `7407ddff6b4f4539031236a4a5f079a77efec93b`. Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions succeeded.
- DISPLAY2 visual check: the portable Gateway was placed on the second 1920×1080 display and maximized (captured client area 1920×1040). The login screen rendered, the user-provided test account authenticated, and the app opened its overview. The app presented this test account as Administrator and showed admin navigation. The session was logged out and the app returned to an empty login form. Credentials were not recorded.
- No account settings, profile, platform content, or release metadata were changed. The successful login/logout may appear in authentication/session history. This does not close the remaining accessibility, non-admin production flow, TPM, independent MFA-key recovery, or VPS capacity gates. Production release remains unpublished.
- After logout, guest mode opened the Desktop Arsenal, disabled the account control, and hid admin navigation. Local tools were labeled as local; this pass did not submit an additional tool operation.
- Read-only public checks at 2026-12-11 04:04 UTC: `/`, `/workspace/`, `/health`, `/api/health`, `/status/`, and `/download/release.json` all returned HTTP 200; `/health` and `/api/health` reported `ready`. The Website release manifest matches the API catalog for Beta 0.5.0: 149,011,451 bytes and SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.

## Website Arsenal search accessibility publication · 2026-12-11

- GitHub Actions Quality run #210 passed for commit `be2884b3c92bcccded292c8081c8e4e50af8f828`. The static page was published to an immutable root with a verified root-only backup and rollback target; live HTTPS page SHA-256 matches the candidate. Deployment details are in `docs/SITE_DEPLOYMENT.md`.
- On the live Website, the test account signed in, navigated to Arsenal, and the accessible search filtered the catalog for `DNS`; the account was signed out and the server confirmed session revocation. No account data was changed.
- VPS memory stayed below the 352 MiB API deployment guard, so this was a one-file static-only update; API restart count remained 0.

## Desktop session storage cleanup · 2026-12-11

- Smoke now exercises the real Windows `SessionVault` using an isolated temporary directory: DPAPI ciphertext does not reveal either token, the active-user session restores successfully, logout removes both the session file and a stale `.tmp`, and a failed atomic replacement removes its temporary file.
- `dotnet build tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj --no-restore` completed with 0 warnings and 0 errors; `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj --no-build` passed all checks. `git diff --check` passed.
- Live guest Desktop visual check confirmed the Arsenal page and `DNS` catalog filtering. The test did not submit a network request or alter account data. Production Website/API/database were not changed.

## Production and release preflight · 2026-12-11 05:56 UTC

- Fingerprint-pinned, read-only VPS check: 884,039,680 bytes RAM total; 203,022,336 bytes available (~194 MiB); 681,017,344 bytes swap total with 71,335,936 bytes free; 2,261,168,128 bytes free on `/`. API, Nginx, and PostgreSQL are active; API restart count is 0 and API memory current is 164,524,032 bytes. API deploy/restart remains gated below 352 MiB available RAM.
- `scripts/Test-PublicSiteRelease.ps1` passed all 17 routes, required security headers, both `ready` health endpoints, and API catalog/Website manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). No production state was changed.

## NuGet vulnerability scan · 2026-12-11

`dotnet list AstatRadon.sln package --vulnerable --include-transitive` completed against `https://api.nuget.org/v3/index.json`. No vulnerable packages were reported for any of the eight solution projects (Application, Core, Infrastructure, Smoke, Server, ServerChecks, Startup, Desktop). The source package graph and production state were not changed by this read-only audit.

## Isolated Community API/PostgreSQL integration rerun · 2026-12-11

- Ran `scripts/Test-CommunityApi.ps1` against an isolated copy of the 2026-12-09 TestLab PostgreSQL snapshot on loopback only (API `127.0.0.1:17044`, PostgreSQL `127.0.0.1:55433`). The original snapshot was left untouched. PostgreSQL 16 initially could not start the copied PostgreSQL 18 cluster (`autovacuum_worker_slots` is unsupported); restarted the same clone using the bundled PostgreSQL 18.6 tools.
- The complete suite completed without a failing assertion. Coverage included one-to-one auth classification for all 73 Community and 67 Program routes; anonymous/Member/unconfigured-Owner denials across admin routes; delegated permissions; MFA and Device Trust; session/token replay/revocation; cross-account ownership for login history, notifications, sessions, trust devices, Nexus messages/blocks, Forum votes/topics/posts/subscriptions, support tickets/messages/attachments; profile privacy/image bounds; Academy/CTF/XP/achievements; release URL validation; and request-size/rate limits.
- Verified zero remaining integration fixture accounts and release rows. Stopped the isolated API and PostgreSQL listeners; original test snapshot and production remained untouched. The working clone with applied additive migrations is retained under `A:\AstatRadon-QA-20261212\communityapi-pgdata-20261211-rerun` for reproducibility.

## Dependency and integration CI · 2026-12-11

- GitHub Actions Quality run #216 passed for commit `82cac23756e1c89ed7205fab44de47b5d5e0c281`: Windows Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.

## Live release preflight and VPS capacity · 2026-12-11

- Read-only public preflight passed all 17 Website/API/release routes: each returned HTTP 200; `/health` and `/api/health` reported `ready`. Beta 0.5.0 API catalog and Website manifest remain matched at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Fingerprint-pinned read-only SSH at the confirmed host returned `MemAvailable=204,443,648` bytes (~195 MiB), no swap, 2,260,799,488 bytes free on `/`, API/Nginx/PostgreSQL active, and API restart count 0. The expected memory increase is not reflected in current VPS capacity; 352 MiB deployment/restart guard remains unmet. No service/config/data change was made.
- GitHub Actions Quality run #217 passed for documentation commit `27d3cdd9ff1b49d78d52b1242cc0b867629a53ac` (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions).

## Second-display guest UI and final public preflight · 2026-12-11

- Confirmed both displays are 1920×1080 and moved the running Desktop window to `DISPLAY2` (24-inch monitor). The Gateway sign-in screen showed empty email/password fields; no credentials were entered.
- Opened guest mode and visually verified the Arsenal page on `DISPLAY2`: navigation, tool categories, catalog search, local-only notices, and disabled account control rendered. The Overview page also displayed the expected guest guidance and local workspace panels. No network tool was run and no account/server data changed.
- The first broad UI Automation navigation sweep stalled because the Windows Computer Use helper retained an active request. After the helper recovered, individual checks visually confirmed Investigations and inspected the guest Nexus route; the intelligence map also displayed public CVE records and required explicit consent before transmitting an IOC/IP. No IOC/IP was submitted. A second multi-page sweep stalled again, so remaining page-by-page visual checks are still open.
- Re-ran `scripts/Test-PublicSiteRelease.ps1` with bundled PowerShell 7: all 17 public routes returned HTTP 200, both health endpoints reported `ready`, required security headers were present, and the Beta 0.5.0 API catalog matched the Website manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- GitHub Actions Quality run #218 passed for commit `b4c6e199465deafcb4f7598b7e8f3bfb064b551b`: Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions. No Website content or release metadata changed in this check.

## Academy CTF evidence update · 2026-12-11

- Corrected the Hard authentication-pattern challenge: the repeated credential fingerprint is explicitly synthetic, appears in all five failed attempts across distinct accounts, and is explained in the hint. The Website mirror now matches the canonical catalog; a regression assertion checks both catalogs and the evidence-backed `password-spray` server key.
- Website regression suite (32 scripts), Website tools suite (8 scripts), and Desktop Smoke passed. A self-contained Desktop publish completed; the live Website Academy page was visually and accessibly checked and showed the updated five-line evidence card.
- Published only static Academy content to `/srv/astatradon/releases/site-20261211-ctf-evidence-r1/root`; live catalog SHA-256 is `25a313ace48e8a78603dfc300505a9e15111c5923773bc241a486be4d02b0885`; backup and rollback target are recorded in `SITE_DEPLOYMENT.md`. Public preflight passed all 17 routes and health/release checks. Nginx is active, API health is `ready`, API restart count is 0, and release package manifest/catalog hashes still match.
- GitHub Actions Quality run #221 passed for commit `29226549c48e3f6b178fb830f5e80ec4bf5cf438`. The native Desktop candidate reopened at Gateway; page-by-page guest UI verification remains pending. No credential was entered and no account data changed. Browser verification found valid page titles/headings on all 13 public HTML routes and no console errors/warnings. Arsenal and Academy had no horizontal page overflow at 320, 375, 501, 768, 1280, or 1920 px.

## Second-monitor guest UI continuation · 2026-12-11

- On the 24-inch `DISPLAY2` at 1920×1080, opened the locally installed QA Desktop window and entered guest mode without credentials. Visually and through accessibility text, checked Arsenal, Investigations, Academy, Nexus, Forum, News, and Profile.
- Arsenal and Investigations showed their local-only data notices; Academy showed all nine courses and the isolated CTF lab. Nexus, Forum, News, and Profile each displayed the sign-in requirement; the account menu stayed disabled. No challenge answer was submitted, no network IOC was sent, and no account, course, or server data was changed.
- This closes the individual guest-page navigation pass for those routes. Narrator spoken feedback, TPM-ready hardware, independent MFA key recovery, VPS memory at or above 352 MiB, and final owner acceptance remain open. No source, Website, API, or release artifact changed in this visual check.

## Live service and CI refresh · 2026-12-11 07:41 UTC

- Read-only public preflight passed all 17 configured Website/API/release routes with HTTP 200; `/health` and `/api/health` were `ready`, security headers were present, and published API/Website Beta 0.5.0 manifests matched at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- Fingerprint-pinned read-only VPS check: `MemAvailable=221,244 kB` (~216 MiB), no swap, 2,109,935,616 bytes free on `/`; API, Nginx, and PostgreSQL active, API restart count 0. The 352 MiB deployment/restart gate remains unmet; no production service, config, account, or release was changed.
- GitHub Actions Quality run #229 passed for the second-monitor guest UI verification commit `577a2367bd47bbfcc528570a385af3a8d9d4dc1c` (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions). The fresh service preflight was read-only; no Website content or release metadata changed.

## Isolated full-integration and release verification · 2026-12-11

- Fresh full Release solution build completed with 0 warnings and 0 errors using an isolated output path so the open Desktop process was not replaced. Standard ServerChecks passed 51 assertions; Desktop Smoke passed 131; all 40 Website/Control Center regression scripts passed; the certificate-routing regression passed. The first ServerChecks run from the isolated output path could not resolve its source-tree-relative inputs, so it was rerun from the standard output and passed.
- `scripts/Test-CommunityApi.ps1` passed 500 assertions on a fresh PostgreSQL 18 clone bound only to loopback. Coverage included migrations and preservation of existing CTF completion rows, authorization for all 43 admin routes, MFA/Device Trust, token expiry and replay, role hierarchy, profile privacy/image decoding, Nexus, Forum, Support, Academy/CTF, XP, and achievements. No external provider degraded. Test account/release/news fixture counts were zero; the clone was stopped, and the original QA database was never started.
- Local email integration passed all 18 auth exchanges, covering registration, email confirmation, password reset, logout, token revocation, and fresh login. The test script completed its exact generated-account cleanup; API, Mailpit, and PostgreSQL listeners were stopped. The sanitized endpoint log is retained with the isolated QA evidence on A:.
- The 17-route public preflight remained green, including ready health endpoints, required security headers, and Beta 0.5.0 API/Website manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). The paired local candidate verifier passed: Desktop SHA-256 `a35af155fc4ef69c3245e3b3d351d8e256007f1334c93a309d8e2c01438c2437`; Website and Server manifests matched with `secretsIncluded=false`, no PDB; NuGet advisory scan found no vulnerable packages.
- Current host still has no TPM. Independent recovery of the production TOTP encryption key remains unverified; VPS memory remains below the 352 MiB deployment/restart gate; final owner acceptance is outstanding. No production service, account, database, release catalog, or Website content changed.

## Follow-up UI and CI verification · 2026-12-11

- GitHub Actions Quality run #231 for commit `ca96228b2dfaa8e3e6f64b6b4982bb73ee599683` completed successfully: Release build, server security checks, Desktop smoke checks, and Website/Control Center regressions.
- On the 1920×1080 display, visually and through accessibility text checked the guest Overview, Arsenal, Nexus, Profile, Academy, and System Status views. Academy showed all nine courses and isolated CTF tasks; Nexus and Profile showed the expected sign-in gate; account menu remained disabled in guest mode. No credentials were entered, no answer submitted, and no account or progress data changed.
- Public Academy page loaded successfully in the browser and exposed the expected course list, guest leaderboard prompt, and isolated CTF exercise material. No account data was entered or submitted.
- `git diff --check` passed. Desktop/API/source and public Website contents were not changed during this follow-up.

## Scoped source security review · 2026-12-11

- Reviewed the archive import/extraction and release-download code paths for bounded sizes, traversal and link rejection, fixed HTTPS origins where applicable, redirect handling, and safe argument passing into WSL. Reviewed forwarded-header trust and found it limited to loopback proxies; a source scan found no permissive CORS configuration or raw HTML rendering sinks in the reviewed source set. Existing `innerHTML` assignments use fixed markup; user-facing error text in the Control Center is inserted with `textContent` through its element helper.
- The imported-tool runner accepts `.py`/`.sh` entrypoints and executes them inside a user-selected WSL distribution with a timeout/output cap. This is not an OS sandbox. The current source search found the runner methods in the view model but no `MainWindow` binding/call, so user-facing invocation and pre-run warning behavior remain unverified. This is an open tool-flow/security review item, not a confirmed exploitable remote vulnerability.
- Updated the older API-integration status note in `docs/PLATFORM_OVERHAUL_0.5.0.md`; the prior “integration pending” wording is superseded by the passing PostgreSQL 18 run above. Broader P0 review and full interaction acceptance remain open.

## Imported WSL tool flow follow-up · 2026-12-14

- The earlier statement that the imported-tool runner had no `MainWindow` binding is superseded. Current `MainWindow` code exposes package import/removal, WSL distribution refresh, entry-file selection, and `RunSelectedLinuxToolAsync`; the per-run confirmation warns that the script can access the selected WSL user's files, mounted Windows drives, and network.
- `AstatRadon.Smoke` asserts the Arsenal wiring and confirmation text, and the GitHub Quality run #453 passed Desktop Smoke. This host has no `wsl.exe`, so an actual script run in a WSL distribution and its runtime output/timeout path remain unverified. The runner is not an OS sandbox, as the UI explains.

## Display, public service, VPS, and CI recheck · 2026-12-11

- Windows display enumeration confirms two monitors, each 1920×1080; the Desktop QA window is on DISPLAY2. The guest Overview and Arsenal rendered there. The read-only Threat Map view showed 42 cached public CVE records, required provider-key notices, and separate consent controls for IOC/RDAP transmission; no IOC or IP was submitted.
- Public `https://astatradon.online/`, `/health`, `/api/health`, and `/api/releases` each returned HTTP 200. This is a focused availability check; the broader 17-route and manifest-parity preflight remains documented above. Website content was unchanged, so there was no static publication to perform.
- Fingerprint-pinned read-only SSH at this check: `MemAvailable=222312 kB` (~217 MiB), `MemTotal=863320 kB`, no swap, root filesystem free `2109218816` bytes; API, Nginx, and PostgreSQL are active; API restart count is 0. The 352 MiB deployment/restart guard remains unmet, so no production deployment or restart was made.
- GitHub Actions Quality run #233 for commit `7506d024f8bc76f4d0c7e5e6283b174fd12664d1` completed successfully. `git diff --check` passed.
- No production data, services, Website content, or API release metadata changed. TPM hardware, independent recovery of the production MFA encryption key, full WSL tool-flow review, and final owner acceptance remain open.

## WSL package UI reachability · 2026-12-11

- The gap is closed in the current Desktop source: Arsenal now exposes local ZIP import, WSL discovery, distro/runtime/script selection, output, and package removal. Package selection awaits its entry-file refresh, and the selector rows wrap to fit narrower windows.
- Execution displays a per-run confirmation that identifies the selected package, script, and distro and explains that the script runs as the distro user with access to available Windows-mounted files (including `/mnt/c`), distro resources, and network. It states that timeout limits are not a sandbox and recommends running only personally reviewed, trusted source. Package import does not execute code.
- Release solution build passed with 0 warnings/errors; Desktop Smoke passed with regression assertions for UI wiring/trust disclosure and a temporary ZIP import, `.py` entry listing/extraction, traversal rejection, and local removal round-trip. Its isolated fixture was removed. ServerChecks passed in the same verification cycle. `git diff --check` passed. This Windows host has no `wsl.exe`, so a WSL runtime check and imported-script execution were not possible; a real WSL end-to-end UI flow remains unverified and no runtime safety isolation is claimed. Website assets and production API state were not changed.
- Follow-up selector-ordering refinement loads the local package list before attaching the UI control, avoiding selection-reset events. Release build (0 warnings/errors), Desktop Smoke including the ordering assertion, and `git diff --check` passed again.

## Candidate package refresh · 2026-12-11

- Desktop candidate `artifacts/AstatRadon-0.5.0-overhaul-20261211-arsenal-wsl-r1-win-x64.zip`: 149,561,418 bytes, SHA-256 `6158670288f1baae4e96d6c3a7276bcab19968f981f84b721d391c7279d3b5aa`.
- Website candidate `artifacts/AstatRadon-Website-0.5.0-arsenal-wsl-r1-candidate.zip`: 148,875,368 bytes, SHA-256 `92195dc6ddb7e1a90d5ef41922120feb23e64e0b220c1098c3f69d89d6c355e1`. Linux server preparation `artifacts/AstatRadon-Server-Release-0.5.0-arsenal-wsl-r1-preparation.zip`: 159,024,260 bytes, SHA-256 `190cdd23c3c926f6180a571b4c8497d9c5e56e057ecb65815c94e615b1c7cbf4`.
- Cross-bundle verifier passed: 821 Desktop entries, 37 Desktop packages/40 license files, 12 Website chunks reconstructing the exact Desktop ZIP, and 90 API + 74 Website server-prep files with 9 server packages/11 notices; no PDBs or secrets included. GitHub Quality CI #240 passed. Public read-only preflight returned HTTP 200 on all 17 routes, both health checks were `ready`, and current production API/Website manifests remain matched at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The refreshed candidate is local and unpublished; no production site, API, database, or account state was changed.

## VPS capacity refresh · 2026-12-11 09:12 UTC

- Fingerprint-pinned read-only SSH confirms `MemAvailable=196,325,376` bytes (~187 MiB), no swap, root filesystem available `2,108,674,048` bytes (~1.96 GiB), all three services active, API restart count 0, and API `MemoryCurrent=181,092,352` bytes. The 352 MiB deployment/restart guard remains unmet, so API deployment/restart remains on hold.

## Повторная локальная и публичная проверка · 2026-12-11 08:40 UTC

- Полная Release-сборка `AstatRadon.sln` завершилась с 0 предупреждений и 0 ошибок; ServerChecks, Desktop Smoke, все 32 Website-регрессии и все 8 тестов Website-инструментов прошли. NuGet vulnerability scan по восьми проектам не нашёл пакетов с опубликованными уязвимостями; `git diff --check` прошёл.
- `scripts/Test-PublicSiteRelease.ps1`, запущенный через PowerShell 7, подтвердил HTTP 200 для всех 17 настроенных публичных маршрутов, `ready` на обоих health endpoint, необходимые заголовки безопасности и соответствие Beta 0.5.0 между API-каталогом и Website-манифестом: 149,011,451 байт, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. Запуск из Windows PowerShell 5 не поддерживает параметр `-SkipHttpErrorCheck`; этот несовместимый запуск не менял файлы и успешная проверка выполнена PowerShell 7.
- Windows перечислил два дисплея 1920×1080. В гостевом Desktop проверены переход в «Расследования» и экран «Достижения»; крупный пакетный проход UI Automation завис и не принят как завершённая навигационная приёмка. Никаких учётных данных, ответов CTF или внешних IOC/IP не отправлялось.
- Изменения приложения, Website и API в этом проходе не вносились, поэтому повторная публикация Website не требовалась. Production-данные и release-метаданные остались нетронуты; открытые TPM, независимое восстановление MFA-ключа, VPS RAM, Narrator и финальная приёмка владельца остаются release gates.

## Проверка парного релизного комплекта и CI · 2026-12-11 08:45 UTC

- Повторная проверка текущего локального комплекта 0.5.0 через `tests/Test-ReleaseBundle.ps1` прошла: Desktop — 821 запись, 37 NuGet-пакетов и 40 файлов лицензий/уведомлений без PDB; Website — 12 частей, полностью совпадающих с Desktop ZIP (149,558,787 байт, SHA-256 `a35af155fc4ef69c3245e3b3d351d8e256007f1334c93a309d8e2c01438c2437`); server prep — 70 API и 74 Website файла по манифесту, 9 пакетов, `secretsIncluded=false`, без PDB. Startup manifest и third-party notices проверки прошли.
- GitHub Actions Quality run #236 завершился успешно для документационного коммита `2e3e65f4a3d7a68c6621c463eabc2792bdd3583f`: Release build, ServerChecks, Desktop Smoke и Website/Control Center regressions.
- Артефакты остаются локальными кандидатами, а опубликованный пакет не менялся. VPS memory guard и аппаратно/владельчески подтверждаемые gates остаются открыты.
## VPS RAM gate and follow-up CI · 2026-12-11 08:48 UTC

- Fresh fingerprint-pinned read-only SSH sample: `MemAvailable=197,336 kB` (~193 MiB), no swap, 2,109,108,224 bytes free on `/`; API is active with `NRestarts=0` and `MemoryCurrent=181,796,864` bytes. The 352 MiB deployment/restart threshold remains unmet; no production restart or deployment was attempted.
- GitHub Actions Quality run #237 passed for commit `827fecdec3b1386b1c52f8322cb5d8a9e26968fe`.

## Device Trust throttle regression and verification · 2026-12-11 21:30 UTC

- ServerChecks now explicitly assert strict rate-limit coverage for both /auth/device/challenge and /auth/device/login, in addition to the enrollment routes. The full ServerChecks suite passed locally.
- Local Desktop Smoke passed; all 43 Website/Control Center regression scripts passed. The public preflight passed all 17 configured routes, both health checks (ready), and the API/Website Beta manifest parity check (149,011,451 bytes; SHA-256 da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669).
- GitHub Actions Quality run #302 passed for commit b0061ab430e2fc987eb451ec76dad9383a2b8cb5, including full Release build, ServerChecks, Desktop Smoke, and all Website/Control Center regressions. The change is test/documentation-only, so the public Website was not redeployed; no production API or account data changed.

## Hardware and accessibility recheck · 2026-12-11 21:43 UTC

- Fresh fingerprint-pinned, read-only VPS check: 884,039,680 bytes total RAM, 197,308,416 bytes available (~188 MiB), no swap, 2,103,169,024 bytes free on /; API, Nginx, and PostgreSQL are active; API restart count is 0 and API MemoryCurrent is 181,444,608 bytes. The 352 MiB deployment/restart guard remains unmet. No service, file, database, or release metadata was changed.
- Local hardware recheck: Get-Tpm reports TpmPresent=false and TpmReady=false. wsl.exe is absent from System32 and Sysnative and the wsl command is not available, so WSL-based validation cannot run on this host yet.
- On the packaged signed-out Desktop Gateway, inspected the login controls and visibly checked keyboard focus and the password-visibility toggle; restored password visibility to off. Fields remained empty and no login was submitted. The Computer Use accessibility snapshot continued to report the email field as focused while the visible focus outline moved to the password/checkbox controls. This makes the bridge's focus report inconclusive; Narrator speech is still not verified.
- Public preflight passed all 17 configured routes, both health checks (ready), and the live API/Website Beta manifest match (149,011,451 bytes; SHA-256 da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669). NuGet vulnerability scan reported no vulnerable packages in the eight solution projects.

## Device Trust endpoint throttle integration regression · 2026-12-11 21:50 UTC

- Extended ServerChecks to exercise both /auth/device/challenge and /auth/device/login through the real ASP.NET test host. For each endpoint, case changes, trailing slashes, and percent-encoded path variants share the configured per-route authentication limit; three requests reach the intentionally database-degraded handler (503), and the next receives 429. The full local ServerChecks run passed.
- GitHub Actions Quality run #306 passed the full Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions for the preceding QA-record commit. The source/test follow-up was pushed in commit 0a21c486259ba8ab4bb9ec6737a4d8ad0fc49919; no Website source, production service, or account data changed.
- The packaged Desktop Gateway was checked in sign-in, registration, and password-recovery modes. Keyboard traversal and visible focus rings were checked around the password field, visibility control, and login action; the visibility toggle was returned to off, fields remained empty, and no submission was made. Narrator spoken output remains unverified.
- GitHub Actions Quality run #307 passed for commit 0a21c486259ba8ab4bb9ec6737a4d8ad0fc49919: full Release build, ServerChecks including the live Device Trust rate-limit regression, Desktop Smoke, and all Website/Control Center regressions.

## Dual-display investigation navigation and regression · 2026-12-11

- Confirmed both 1920×1080 monitors are active and placed the signed-out Gateway on DISPLAY1 and the local Desktop workspace on DISPLAY2. The investigation screen and local graph were inspected without entering credentials or changing stored records.
- The empty local link graph omitted its in-page return button. Added a return action to the empty state and a Desktop Smoke regression that checks the empty-state branch.
- The isolated Desktop Smoke run passed after explicitly selecting this checkout as its source root. The isolated Release Desktop build completed with 0 warnings and 0 errors. An initial run selected a neighboring QA copy; that mismatch was identified and the successful run was repeated against this checkout.
- Only Desktop and Smoke source plus this QA note changed. Website source, production API, accounts, and local investigation data were not changed.
- GitHub Actions Quality run #309 passed for commit `b925ea7051bf6b1aa1be02594480100734e2f491`: Release build, ServerChecks, Desktop Smoke, and Website/Control Center regressions.
- Fresh fingerprint-pinned read-only VPS check after the reported memory upgrade: 884,039,680 bytes RAM total; 216,649,728 bytes available (~207 MiB); no swap; 2,103,013,376 bytes free on `/`; API active with `NRestarts=0`, `MemoryCurrent=190,881,792`. The 352 MiB API deployment/restart gate remains unmet. No production service, file, account, or release data was changed.

## Повторная проверка кандидата 0.5.0 · 2026-12-12

- Release-сборка всего решения выполнена в отдельную папку `artifacts/validation-20261212`; результат: 0 предупреждений, 0 ошибок. Исходные файлы и открытые окна приложения не затрагивались.
- Desktop Smoke из отдельной сборки прошёл 140 проверок; ServerChecks в ожидаемом проектом стандартном пути прошёл 57 проверок. Изолированная ServerChecks-сборка требует стандартной глубины выходной папки для поиска исходников; после выявления этого ограничения проверка успешно пройдена из штатного `bin/Release`.
- Все 35 Website/Control Center сценариев прошли. Публичный read-only preflight прошёл 17 URL, оба health endpoint сообщили `ready`, опубликованный API-каталог совпал с текущим Website Beta-манифестом (149,011,451 байт; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Повторная проверка парных локальных архивов прошла: Desktop 821 файлов, 37 NuGet пакетов, 40 лицензий/уведомлений, без PDB; 12 Website частей точно собирают Desktop архив; Server prep содержит 398 API-файлов, 74 Website-файла, 9 пакетов, совпадающий манифест, `secretsIncluded=false`, без PDB.
- Это проверка документации и готовых локальных кандидатов. Файлы Website не менялись, поэтому production-сайт не публиковался. Production API, база, аккаунты и каталог релиза не менялись. Ограничение VPS по памяти и остальные внешние acceptance gates остаются открытыми.

## Визуальный прогон свежей сборки на втором дисплее · 2026-12-12

- Запустил отдельную Release-сборку с `artifacts/validation-20261212` и перенёс окно на второй 24-дюймовый дисплей. Экран Gateway показал пустые поля без учётных данных; вход не выполнялся.
- В гостевом режиме открыл Arsenal. Пустой запуск DNS инструмента прокрутил поле ввода в видимую область и передал ему фокус. Запрос публичного домена `example.com` через системный Windows resolver вернул два IPv4-адреса; результат показан в приложении и в UI Automation. Затем открыл Overview: гостевое состояние, локальные пустые данные и приглашение войти для синхронизированных функций отображались корректно.
- Ни одна учётная запись, профиль, настройка, обращение или серверная запись не менялись. Тест использовал только локальный гостевой режим и публичный домен.
- GitHub Actions Quality run #334 успешно завершился для коммита `d450933cc4769acf2b243a29a511aa2322dea317`. Публичный сайт/API и текущий каталог релизов не публиковались и не менялись.

## Двухмониторная проверка Gateway и публичного preflight · 2026-12-12

- Подтверждены два дисплея 1920×1080: DISPLAY1 (основной) и DISPLAY2 (второй). Текущая Release QA-сборка открыта на DISPLAY2; отдельный QA-экземпляр проверен на DISPLAY1 в окне 1440×760.
- На DISPLAY1 при уменьшенной высоте страница входа прокрутилась до нижнего элемента снижения нагрузки; кнопки входа, повторной отправки письма и гостевого режима оставались доступными. На DISPLAY2 проверена текущая сборка в Gateway, поля пустые.
- После явного фокуса на поле email клавиша Tab видимо переводит рамку на Password. Accessibility snapshot остаётся на прежнем поле email; это особенность захвата UIA/Narrator в тестовом мосте, не подтверждённая ошибка приложения. Озвучивание Narrator по-прежнему не верифицировано.
- Публичный read-only preflight прошёл: все 17 маршрутов, `/health` и `/api/health` готовы; API-каталог и Website-манифест совпали (149,011,451 байт, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- GitHub Actions Quality run #339 прошёл для коммита `5017e50f7e5525ef1452e128d0a946d501c89286`: Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions. Текущая проверка не меняла сайт, API, учётные записи или данные.

## Проверка веб-аудита заголовков · 2026-12-12

- На официальной странице Workspace выполнен вход предназначенным для тестирования аккаунтом; интерфейс показал роль Admin. Административные разделы не открывались. После проверки сессия завершена, страница снова показала форму входа.
- В Arsenal запущен клиентский аудит HTTP-заголовков. Безопасный пример распознал HSTS, CSP, `nosniff`, защиту от встраивания, Referrer-Policy и Permissions-Policy без предупреждений. Рискованный пример выявил wildcard CORS с credentials, слабый `Set-Cookie`, дублированный `X-Frame-Options` и отсутствующие заголовки (8 предупреждений). Интерфейс подтверждает, что URL не запрашивается, а анализ выполняется в браузере.
- Проверка не меняла сайт, API, учётные записи или данные. Временный локальный предпросмотр остановлен; production-публикация не выполнялась.

## Свежий публичный preflight · 2026-12-12

- Повторная read-only проверка прошла для 13 публичных страниц, `/health`, `/api/health`, `/api/releases` и `/download/release.json`; оба health endpoint сообщили `ready`. API-каталог и Website-манифест совпали: 149011451 байт, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- SHA-256 `sites/astatradon/src/workspace/workspace.js` совпадает с `src/AstatRadon.Server/wwwroot/workspace/workspace.js` (`E9DC6255193449FF4D6E2D0E4C1A0764634E48DD3BAEB439575058045F8FC67B`).
- В текущих окнах QA Desktop входные поля пусты; вход и изменения аккаунта не выполнялись. Один снимок оказался перекрыт окном Chrome, поэтому не используется как доказательство полной компоновки.
- Проверка не меняла сайт, API, каталог релизов или пользовательские данные. Действующий опубликованный пакет остаётся тем же согласованным Beta-манифестом.

## Визуальная локализация Control Center · 2026-12-12

- На официальном `/control/` выполнен вход предназначенным для тестирования аккаунтом; backend подтвердил роль `Admins · Администратор`. В открывшейся панели навигация, обзорные карточки, заголовки и статусы отображались на русском языке; исходные английские ключи локализованы runtime-словарём.
- Административные разделы не открывались и действия не выполнялись. После проверки использован выход; страница вернулась к форме входа и показала подтверждение «Вы вышли из аккаунта.»
- Учётная запись, сайт, API, каталог релизов и данные не изменялись. Тест подтвердил текущую опубликованную локализацию; обновление сайта не требовалось.

## Support attachment-only reply · 2026-12-12

- Fixed the Website Support reply form so a user can submit an allowed attachment without typing a message. The client now validates file type and the 128 KiB limit before sending any accompanying text, avoiding partial submissions when the selected file is invalid. The API still enforces filename, extension, size, UTF-8/control-character, ticket ownership, and integrity checks.
- Added `tests/Website/test-support-file-only.cjs` and bumped the Support script cache key. All 36 Website regressions passed, as did all four focused Support checks and the JavaScript syntax check.
- The isolated Release solution build passed with 0 warnings and 0 errors; Desktop Smoke passed 140 checks and ServerChecks passed 57. The first build attempt encountered files locked by open Desktop QA windows; a second build to an isolated output directory completed cleanly.
- Signed in to the official API from the 0.5.0 Desktop validation window with the designated test account; the API identified it as Admins. Opened only the user's Support section, which had no tickets. No support record or admin setting was created or changed. Signed out and verified the app returned to the empty login form.
- Published the static Website fix after creating and verifying a fresh recovery snapshot. The active root and rollback pointer are recorded in `docs/SITE_DEPLOYMENT.md`. Public preflight passed all 19 checks; health remained ready, API restart count stayed 0, and post-publication `MemAvailable` was 184620 kB. API, PostgreSQL, accounts, tickets, and release catalog were not changed. The VPS memory guard remains in force for any API restart or API deployment.
- Release artifact follow-up: `Test-ReleaseBundle.ps1` passed with Desktop `AstatRadon-0.5.0-win-x64-windowrestore-r1.zip`, Website `AstatRadon-Website-0.5.0-20261212-profile-status-clear-r1-candidate.zip`, and Server prep `AstatRadon-Server-Release-0.5.0-20261212-profile-status-clear-r1-preparation.zip`. Desktop had 821 entries, 37 NuGet packages, 40 license/notice files, and no PDB; the Server package had 398 API files, 74 Website files, 9 NuGet packages, and no included secrets. The first attempt used an older Desktop archive missing license notices; it was discarded and not used as release evidence. `Test-StartupManifest.ps1` and `Test-ThirdPartyNotices.ps1` also passed.
- GitHub Actions Quality run #345 passed for documentation commit `84b1efa8b3cabedd7045aa5c01209fb4f138cff0`.
- After publishing the Support fix, rebuilt the Website candidate and matching Server preparation with unchanged Desktop/API binaries. `Test-ReleaseBundle.ps1` passed against Desktop `AstatRadon-0.5.0-win-x64-windowrestore-r1.zip`, Website `AstatRadon-Website-0.5.0-support-file-only-20261212-candidate.zip` (148,877,174 bytes, SHA-256 `531c10dd38904fb85236017834d49dea944e00144035ec889675f142d219acad`), and Server prep `AstatRadon-Server-Release-0.5.0-support-file-only-20261212r1-preparation.zip` (208,901,424 bytes, SHA-256 `9fe19c9d2bb67630fb8c647096a9ea1145658900434f359afc6e33720249c611`). The Website archive contains the live Support script SHA-256 `ad6b358f19ed202a325fb82e5aa020ec1731466e2bfeb2eda3d6ef17cc505d39` and cache key `20261212-support-file-only-r1`. These are local preparation artifacts only; no package was uploaded or deployed.
- Manual guest-mode display check on both monitors: primary 1920×1040 and secondary 1906×1033. The maximized sign-in screen and Arsenal/Overview guest views rendered without horizontal clipping; Windows accessibility exposed the Russian navigation and control labels. Guest status stated login is required for synced features and local tools remain on-device. No account was used, no case or local record was created, and no external tool was run.
- Read-only VPS capacity recheck: `MemTotal=863320 kB`, `MemAvailable=184632 kB`, no swap; API, PostgreSQL, and Nginx active, API restart count 0, health `ready`. The 352 MiB deployment/restart guard is still unmet; no API operation was attempted.

## RDAP deprecated IPv6 prefix · 2026-12-12

- The API's public RDAP connection filter now rejects the deprecated IANA `2001:10::/28` ORCHIDv1 prefix. Regression coverage checks `2001:10::1` and the upper boundary `2001:1f:ffff::1`; both must be rejected as outbound destinations.
- `dotnet run --no-restore --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj --configuration Release` passed with exit code 0, covering the address filter alongside RDAP public-address and DNS-rebinding protections.
- API source only; the static Website was not changed. No production service, release catalog, account, or user data was modified. API rollout remains behind the VPS capacity and release gates.

## Двухмониторная и полная проверка · 2026-12-12

- Полная Release-сборка решения прошла в изолированный каталог: 0 предупреждений, 0 ошибок. Desktop Smoke завершился успешно. ServerChecks прошёл штатным запуском `dotnet run`; прямой запуск копии теста из вложенного каталога сборки не поддерживает его относительные пути и не считается результатом проверки.
- Все 36 Website/Control Center regression-скриптов прошли. Публичный read-only preflight прошёл для всех настроенных маршрутов; `/health` и `/api/health` сообщили `ready`. API-каталог и Website-манифест совпали: 149,011,451 байт, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- На основном и втором дисплеях (снимки 1920×1040) проверена QA-сборка Desktop в гостевом режиме: Overview, Investigations, Academy, Settings и Forum. В Settings и Forum показана ожидаемая карточка входа; проверенные экраны не обрезали содержимое по горизонтали. На чистом экземпляре вход и изменение локальных данных не выполнялись.
- Аппаратная проверка `Get-Tpm` вернула `TpmPresent=False` и `TpmReady=False`; TPM-backed Device Trust на этой рабочей станции проверить нельзя. Программный fallback проверяется Desktop Smoke.
- GitHub Actions Quality run #348 прошёл для коммита `3cf46a1dd42eabf1712d0d573d15bd71d10b1cd8`. Сайт и API в этом контрольном прогоне не публиковались: Website-код не менялся, а API-публикация остаётся за пределами VPS memory guard и открытых критериев приёмки.

## Свежий прогон и парный пакет · 2026-12-12

- Повторная последовательная Release-сборка всего решения прошла с 0 предупреждений и 0 ошибок; Desktop Smoke, ServerChecks и все 36 `tests/Website/*.cjs` прошли. Параллельная компиляция сначала столкнулась с блокировкой общих файлов `obj`; последовательный прогон завершился успешно.
- Desktop Smoke проверил размеры окна, DPI и размещение на рабочих областях мониторов; интерактивная проверка сессии подтвердила вход тестового аккаунта. Сервер определил его как `Admins · Administrator`; админ-разделы и изменяющие действия не открывались. После проверки сессия завершена, поля входа пусты.
- Подготовлен локальный парный пакет из текущих Website и Desktop кандидатов и Linux x64 API с исправлением RDAP `2001:10::/28`. Linux publish включает `libSkiaSharp.so` из `SkiaSharp.NativeAssets.Linux.NoDependencies` 4.158.0. `tests/Test-ReleaseBundle.ps1` подтвердил 70 API-файлов, 74 Website-файла, 9 серверных NuGet-пакетов, 11 файлов лицензий/уведомлений, совпадение манифеста, отсутствие PDB и секретов.
- Desktop ZIP: 149,562,795 байт, SHA-256 `3A4B89953510BEDBE41E01D2FFCDB547A938360E9F8712D83C4FAABD0954FC56`. Website ZIP: SHA-256 `B8E1F4DC18D3C1CA1AF3C80F8B67EA36F79AFB0BA4E195596B83CDA1A699B298`. Server preparation ZIP: 158,991,646 байт, SHA-256 `5C49C962FE5912C50F090543BA15DB247EE45CB65C1DED2C2985F666482E93D8`.
- Это локальные release-артефакты. Сайт не обновлялся, поскольку Website-код в этом прогоне не менялся; API не публиковался из-за действующего VPS memory guard. Рабочий сайт, аккаунты, база и каталог выпусков не менялись.
- После подготовки кандидата повторён read-only preflight опубликованного сайта: все 19 маршрутов/проверок прошли, оба health endpoint сообщили `ready`, API-каталог и Website-манифест по-прежнему совпали на 149,011,451 байте и SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- `Test-StartupManifest.ps1` и `Test-ThirdPartyNotices.ps1` прошли. NuGet vulnerability scan по всем восьми проектам не нашёл уязвимых пакетов в доступных источниках.

## Интерактивная проверка на DISPLAY2 · 2026-12-12

- QA-сборка Desktop открыта на втором мониторе DISPLAY2 (1920×1080). В гостевом режиме проверены переход в Overview, корректное требование входа для Nexus и локальный Arsenal.
- В криптографическом инструменте SHA-256 для `abc` выдал эталонное значение `BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD`. Декодер Base64 на заведомо неверном вводе `%%%` показал понятный отказ («Проверьте введённые данные и формат инструмента»), приложение осталось работоспособным.
- Тестовый ввод не отправлялся в API, записи расследований и учётные данные не изменялись. GitHub Actions Quality run #354 прошёл полностью для `ed10361afbf6c655f61446000bedf708fa1f070c` (Release build, ServerChecks, Desktop Smoke, Website/Control Center regressions).
- Это дополнение к QA-документации. Исходники Website не менялись, поэтому статическая публикация сайта не требовала обновления; публичный Website/API каталог и production-данные оставлены без изменений.

## Расширенный тестовый прогон · 2026-12-12

- Сборка всего решения Release прошла: 0 предупреждений, 0 ошибок. ServerChecks и Desktop Smoke прошли штатным запуском; прошли все 44 Website/Control Center regression-скрипта.
- Полный Community API/PostgreSQL integration suite прошёл на изолированной временной копии PostgreSQL 18 и локальном API. Проверены матрицы авторизации административных и приватных маршрутов, Community/Program методов, RBAC и конкурентного назначения ролей, MFA/TOTP и recovery-коды, доверенные устройства и отзыв сессий, Nexus, Forum, Support, Academy/CTF, профиль, ограничения тела запроса и throttling. Временный сервер остановлен штатно; порты закрыты. Производственная БД не затрагивалась.
- Публичный read-only preflight прошёл для всех 17 настроенных маршрутов; `/health` и `/api/health` сообщили `ready`. Каталог API совпал с Website-манифестом: 149,011,451 байт, SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- На свежей QA-сборке DISPLAY2 (1920×1080) проверены гостевой Overview, входной барьер Nexus и локальный Arsenal: SHA-256(`abc`) совпал с эталоном; неверный Base64 дал понятную ошибку, приложение продолжило работать. Тестовый аккаунт определён API как Admin; административные страницы и изменения не использовались, после проверки выполнен выход.
- GitHub Actions Quality run #355 прошёл для предыдущего документационного коммита `11dd55684348f85cdb54bb84d613149102ed2605`. Это обновление содержит результаты QA и не меняет Website или API исходники, поэтому сайт не требовал повторной публикации.
- Ограничения остаются: обычная Member-учётная запись для проверки роли, готовый TPM для аппаратного Device Trust, независимое восстановление MFA, подтверждение озвучивания Narrator, минимум 352 MiB свободной памяти VPS для безопасного API выката/перезапуска и финальная приёмка владельцем. Production API не выкатывался; его процессы, база, учётные записи и каталог релизов не менялись.

## Повторная проверка · 2026-12-12 · два дисплея

- Система видит DISPLAY1 и DISPLAY2, каждый 1920×1080. На текущем Desktop окне (1920×1040) проверены пустой Gateway, видимый/автоматический фокус на поле email, гостевой Arsenal, Overview, Academy и sign-in gate для Nexus. Ни один ответ урока не отправлялся; API и локальные записи пользователя не менялись.
- В продолжении проверки окно подтверждено на DISPLAY2 (screen origin X=1920); повторный переход Nexus → Overview → Arsenal отработал, каталог и маркировка сетевых инструментов отобразились корректно. DISPLAY1/DISPLAY2 остаются активны; расширение test cases на оба дисплея учтено в общей матрице QA.
- After pushing the QA update, the read-only public preflight was repeated: all 19 page/health/catalog requests returned the expected result, both health routes were `ready`, and live API/Website release manifests still matched. No website/API/release data was modified.
- Release solution build: 0 warnings, 0 errors. ServerChecks: 57 assertions passed, 0 failures. Desktop Smoke: 140 assertions passed, 0 failures. Все 44 Website/Control Center сценария из CI завершились успешно (91 строка PASS). `Test-PublicSiteRelease.ps1` под PowerShell 7: все 19 проверок маршрутов/health/catalog прошли, оба health endpoint — `ready`, манифест совпал (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`).
- Только локальные проверки и документация; Website source и production не менялись. Публикация сайта и выкат API не требовались. Открыты только TPM-ready hardware validation, реальная проверка речи Narrator, независимое восстановление MFA encryption key, VPS RAM не менее 352 MiB перед выкатом/перезапуском, интерактивная проверка изменения размера окна и финальное принятие владельцем; Member UI уже принят.

## VPS capacity gate и сверка Member-приёмки · 2026-12-12

- Fingerprint-pinned read-only SSH подтвердил ожидаемый ключ хоста и клиентский ключ. Production API, Nginx и PostgreSQL активны; API `NRestarts=0`, `MemoryCurrent=216,104,960` байт. Всего RAM 884,039,680 байт; доступно 179,363,840 байт (~171 MiB); swap отсутствует; на `/` свободно 2,099,179,520 байт (~1.96 GiB). Доступная RAM ниже 352 MiB, поэтому API не перезапускался и не выкатывался.
- Сверил противоречивые заметки о Member: Desktop-приёмка обычной роли и закрытой навигации уже успешно выполнена на изолированном тестовом аккаунте 2026-12-10; Website Member UI проверен 2026-12-11. Вход тестовой Admin-записи 2026-12-12 не считается Member-приёмкой. Этот пункт закрыт отдельными Member fixtures и не входит в текущие открытые gates.
- SSH-команда была только читающей. Production-файлы, службы, данные, аккаунты и каталог выпусков остались неизменны.

## Responsive shell layout regression · 2026-12-12

- Вынесено решение о видимости правой контекстной колонки в `ShellLayoutPolicy`; Desktop shell использует этот policy, а Desktop Smoke подключает тот же исходный файл.
- Runtime-регрессия прошла для ширин 1279.99/1280 DIP, Gateway при ширине выше порога, `NaN` и бесконечности. Desktop Smoke завершился успешно: 141 assertion.
- Release-сборка `AstatRadon.Desktop.csproj` завершилась с 0 предупреждений и 0 ошибок.
- Интерактивная попытка изменить размер окна QA на DISPLAY2 не дала достоверного результата: захват вернул `window crop is outside captured monitor`. Размер окна визуально не подтверждён; resize acceptance остаётся открытым. После ошибки дальнейшие действия в UI не выполнялись.
- Website source и production не менялись. Публикация сайта и выкладка API не выполнялись.

## Release candidate и полный повторный прогон · 2026-12-12

- Сформирован локальный согласованный комплект `responsive-policy-20261212`: Desktop ZIP — 149,562,830 байт, SHA-256 `0c189feeb37c7c7df224376f8368fda4b342ed2b7d22e49ab5a15749aab43913`; Website-кандидат — SHA-256 `f265747306cfa5a88ddc5a30f24caadab673c1da876f7399cd2717b840fc57f6`; серверная подготовка — SHA-256 `616988fb28fab511d388e4d7a24268421a24b6c7f4df53726850611b32cff2c3`.
- `Test-ReleaseBundle.ps1` прошёл: Desktop содержит 821 файл, 37 NuGet-пакетов и 40 файлов уведомлений/лицензий без PDB; Website содержит 12 частей, точно восстанавливающих Desktop ZIP; серверный манифест покрывает 70 API- и 74 Website-файла, 8 серверных пакетов и 9 файлов уведомлений/лицензий, `secretsIncluded=false`, PDB отсутствуют.
- Полный Release solution build прошёл с 0 предупреждений и 0 ошибок. ServerChecks, Desktop Smoke (141 проверка), Startup Manifest, Third-Party Notices и все 44 Website/Control Center regression-скрипта завершились успешно.
- Повторный публичный read-only preflight прошёл для всех 19 маршрутов: оба health endpoint — `ready`, публичный API-каталог совпадает с текущим Website manifest (149,011,451 байт; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Два дисплея остаются доступны; интерактивное изменение размера всё ещё не подтверждено из-за сбоя захвата окна.
- Комплект остаётся локальной подготовкой. Website source не менялся, поэтому публикация сайта не требовалась; production API не развёртывался. Открытые gates: наблюдаемая проверка resize, реальная проверка речи Narrator, TPM-ready Device Trust, независимое восстановление MFA key, RAM VPS не менее 352 MiB до API deploy/restart и финальная приёмка владельцем.
