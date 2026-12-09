# AstatRadon 0.5.0 — Complete Platform Overhaul

## Objective

Finish the supplied 0.5.0 platform-overhaul specification across Desktop, Website, API, security, usability, documentation, and release preparation. Preserve user data and keep production changes within already authorized scope.

## Working rules

- Continue implementation beyond any single completed section; carry this checklist forward between work sessions.
- For every software update, update the main Website and the GitHub working branch. Do not publish the full 0.5.0 release until all acceptance gates below are closed.
- Keep Website, Desktop, and API release artifacts compatible; record test and package evidence in `docs/PLATFORM_OVERHAUL_0.5.0.md` and `docs/PRODUCTION_RELEASE_0.5.0.md`.
- Keep screen-based review on the user's second 24-inch display. Do not use the screen when that display cannot be identified as the active review surface.
- Do not include credentials, tokens, private keys, or recovery material in source, logs, or reports.

## Completed technical milestones

- Core Desktop redesign and navigation, local investigations, Academy/CTF flows, account/security features, notifications, and Workspace dashboards have implementation and regression records in the platform-overhaul log.
- Website modules, localization, admin workflows, responsive behavior, release downloads, and content features have implementation and regression records in the platform-overhaul log.
- API authentication/session controls, role permissions, support/community ownership boundaries, SQL parameterization, release URL validation, and no-store handling for authenticated/account responses have implementation and test records.
- Paired Desktop, Website, and server candidates have been assembled and checksum-verified; full release publication remains gated.
- Current VPS capacity supports the refreshed paired preparation package (3,878,481,920 bytes free after the latest static Website update); recheck immediately before a full publication.
- The latest API and compatible Control Center delta are documented in the production release record. The full Desktop package and public release metadata remain unchanged pending acceptance.

## Open acceptance gates

- Complete authenticated role/permission and cross-account ownership review for API and UI workflows.
- Review signed-in Desktop screens, keyboard navigation, window resizing, and multiple DPI scales on the specified second display.
- Verify TPM-backed device trust on a TPM-equipped Windows machine.
- Demonstrate independent recovery of the production MFA encryption key, including restore after loss of the original Windows profile.
- Reconcile the production API release catalog with the Website download manifest and selected candidate hashes.
- Obtain final owner acceptance after the remaining visual, security, and runtime checks.

## Next work

1. Continue source-level security and authorization review; add focused regression coverage for each concrete gap found.
2. Keep the Website and GitHub branch synchronized with every software change; record exact checks and remaining gates.
3. Resume screen-based acceptance on the specified display when it is available, then close external hardware and production gates as infrastructure permits.

## Current checkpoint

- 2026-12-09 Website DOM safety follow-up: replaced admin search loading/error HTML strings with text-node DOM construction; removed the remaining `details.innerHTML` static reset in the investigation map; and built the public-tools hash/Base64 option lists with DOM nodes. Added `sites/astatradon/tools/test-safe-dom-rendering.cjs` to guard the dynamic content paths. Published as immutable Website release `site-20261209-safe-dom-r1`; rollback target and verified backup are recorded in `docs/SITE_DEPLOYMENT.md`. API, database, release catalog, and Desktop package were unchanged.

- Working branch: `codex/astatradon-investigations-layout-20261204`.
- Latest pushed implementation checkpoint before the current change: `b5b0795` (`Clear stale Desktop account state on session expiry`).
- Latest implementation: authenticated Nexus account block/unblock, reciprocal channel/search filtering, Identity management, and additive production migration. Validated by 482 isolated API/PostgreSQL PASS assertions, all 25 Website checks, ServerChecks, a zero-warning full Release solution build, and fresh paired candidate integrity checks. External DNS/RDAP providers returned HTTP 504 during five integration probes. Website/API delta is live with verified rollback targets; Desktop release catalog/package remains unchanged.
- The full 0.5.0 release is not accepted or published; the open gates above remain outstanding.

- 2026-12-07 follow-up: source review found blocked-account message IDs could still be emitted through an already-open Nexus event stream. Added per-event session/access/block checks. Release build (0 warnings/errors), ServerChecks, all 25 Website checks, and 483 isolated API/PostgreSQL PASS assertions completed; the SSE regression passed. Five external DNS/RDAP probes degraded on HTTP 504. Test fixtures were removed and PostgreSQL stopped. API deployed with a rollback target; Desktop release remains unchanged. Full 0.5.0 acceptance gates remain open.
- 2026-12-07 read-only release check: streamed all 12 currently published Website ZIP chunks (149,011,451 bytes; SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`). The hash and size match both the Website manifest and API Beta 0.5.0 catalogue row. This is the existing public package, not Desktop r3 (`149,550,256` bytes; SHA-256 `DABBF0606AF5C440179EC113738E210B00545547E48CDD207996571ABF6C33B2`); final candidate replacement remains gated.
- 2026-12-07 Desktop visual follow-up: launched the current portable candidate `portable-community-0-5-0-overhaul-20261207r3` and moved its window to DISPLAY2 (`24W_LCD_TV`, 1920×1080 at x=1920). The Gateway sign-in screen rendered with all three modes (sign-in, registration, recovery), password/TOTP inputs, resend-confirmation action, and a confirmed API connection; the temporary preview was closed afterward. No credentials were entered. This verifies only the unauthenticated Gateway screen; signed-in flows, keyboard traversal, resize/DPI behavior, and TPM hardware remain open.
- 2026-12-07 Gateway keyboard pass: on DISPLAY2 the unauthenticated sign-in screen accepted Tab navigation through the auth-mode buttons and form controls; visible focus was observed on Login, Recovery, the email field, and password-visibility toggle. No text was entered and no form was submitted. This is a narrow pass only; the WebView did not expose a usable accessibility tree in the desktop capture, and full keyboard traversal across signed-in screens remains open.
- 2026-12-08 Desktop security follow-up: fixed stale server-derived profile, role permissions, moderation notices, and admin search results remaining visible after API 401. The cleanup path is shared by session invalidation, moderation-status polling, and logout. Desktop Smoke passed all emitted checks; full Release solution build passed with 0 warnings/errors. Change is local until candidate package and remaining release gates are reconciled.

- 2026-12-08 XP history usability update: localized Academy, CTF, and forum XP event labels in Desktop and Website; replaced the obsolete Desktop “API update pending” message with a retryable availability message. All 26 Website regressions, Desktop Smoke, Release build (0 warnings/errors), candidate bundle integrity, and live Website/API catalog reconciliation passed. Published only the two Academy static assets to immutable site root `site-20261208-xp-history-labels-r1`; kept the current Desktop package/catalog unchanged and retained a verified rollback link to `site-20261207-nexus-blocks-r1`. The first static r1 deployment was superseded by r2 after review caught an unmapped beginner CTF source; r2 now maps all five CTF tiers. Authenticated Desktop review, independent MFA key recovery, TPM runtime, and final release acceptance remain open.

- 2026-12-08 XP history correction r2: mapped ctf_beginner (along with the other four CTF tiers) in the Website source, added a regression check, and republished the two Academy assets at /srv/astatradon/releases/site-20261208-xp-history-labels-r2/root; rollback points to r1. HTTPS checks returned 200 for homepage, Academy, cache-busted script, API health, API catalogue, and public manifest; served JS hash matches source. The public 0.5.0 Beta catalogue/manifest remains synchronized to the existing package (149,011,451 bytes; SHA-256 DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669), and the new 0.5.0 candidate remains unpublished. Website tests 26/26, Desktop Smoke, Release build 0 warnings/errors, and Test-ReleaseBundle.ps1 passed. r2 candidate hashes and production evidence are recorded in the release log. GitHub sync is pending this commit.

- 2026-12-08 authorization audit follow-up: closed a role-assignment edge case that allowed targeting a confirmed soft-deleted account. Added `deleted_at IS NULL`; a ServerChecks regression also verifies that deleted users remain excluded and the existing hierarchy/Owner protections stay in place. ServerChecks passed and the full Release build completed with 0 warnings/errors. Published the tested Linux API DLL to `/opt/astatradon/releases/api-20261208-role-deleted-target-r1`; root-only rollback DLL backup and `/opt/astatradon/current.rollback-role-deleted-target-r1` retain the prior build. First health probe during restart returned 502; retry returned `ready` with the exact candidate build hash. Public `/`, Academy, API health/catalog, and download manifest checks returned 200; anonymous role assignment returned 401; public release metadata remains matched and unchanged. Candidate server preparation: `artifacts/AstatRadon-Server-Release-0.5.0-role-deleted-target-r1-20261208-preparation.zip` · 208,853,275 bytes · SHA-256 `5BEC7CC02203CB01958195D9FD33DC3C7154D952DC6012804B838A7BF42CE173`. VPS free space after deployment: 3,703,234,560 bytes. Source and this deployment record are being committed and pushed.- 2026-12-09 Desktop Overview crash regression: reproduced WinUI `COMException` in `UIElementCollection.Add` while inserting the overview's multi-control loading skeleton. Replaced that risky placeholder with a lightweight accessible loading card and kept UI action failures inside the guarded error path. Rebuilt Release with 0 warnings/errors; Desktop Smoke passed; manually launched the new build, switched guest mode Arsenal → Overview → Arsenal → Overview, and confirmed the dashboard loaded each time without an error toast or process exit. This is a local source fix only; no package, website, API, production data, or public release catalog changed. Remaining 0.5.0 acceptance gates are still open.

- 2026-12-09 signed-in Desktop follow-up: cleared the stale guest-mode status on successful login and isolated the progression crash to WinUI `COMException 0x80004005` when appending the Overview `ProgressBar` to `UIElementCollection`. Removed that control; the rank card still shows XP and XP remaining. The account progression request succeeds and recent achievements render. Local diagnostics retain only request stages and sanitized failure categories/status codes/HRESULTs. Full Release build passed with 0 warnings/errors; Desktop Smoke and ServerChecks passed; rebuilt authenticated Overview was manually verified on the second display with rank, achievements, and connected session visible, with no error card. No Website/API/server/package/release catalog or account data changes were made.
