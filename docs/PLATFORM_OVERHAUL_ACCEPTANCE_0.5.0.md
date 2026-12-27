# AstatRadon 0.5.0 specification acceptance matrix

Updated: 2026-12-15

## Achievement icon rendering · 2026-12-15

- Desktop achievement progress and public web profiles now display the semantic icon configured by the server catalog. Unknown identifiers retain a readable fallback; the profile SVG remains accessible through the achievement title and rarity label. Both web profile source copies stay synchronized.
- ServerChecks validates that every catalog icon is mapped by Desktop and both web clients, and confirms each render path consumes its icon value. Full ServerChecks passed (exit 0).
- Packaged the current Desktop source in `artifacts/AstatRadon-0.5.0-achievement-icons-20261215-win-x64.zip` (149,601,501 bytes; SHA-256 `88F160F2FFC00CCFC97CE00DCBDBC38368179853B04E08EFE4CF6F2996AFA070`). All 543 Desktop manifest hashes match, the ZIP has 821 entries and no PDB symbols, and packaged Startup `--inspect` exited 0.
- GitHub Quality run #1015 (`49578584260`) passed Release build, ServerChecks, Desktop Smoke, legal-gate verification, Website/Control Center regressions, and PostgreSQL community authorization integration for commit `f3848144f5575ac8b83d801ece923fe4c0403e2f`.
- No production service, website, account data, or release was changed; the existing legal and release gates still apply.

## Current-source forum Desktop candidate · 2026-12-15

Built a fresh portable Windows x64 Desktop package from current source commit `37cc6c6b9ebf4f93090fa5ac0dfef0a77c0f7fdf`: `artifacts/AstatRadon-0.5.0-forum-interactions-20261215-win-x64.zip` (149,595,686 bytes; SHA-256 `5CAA30F3A3060C1556DB24BE1917B76C17AFEBB885E7DEC35C38A81C5B0DE5F5`). All 543 Desktop manifest hashes match, no PDB files are present, and the launcher is packaged. A later isolated UI spot check is recorded below. PR Quality run `49515496449` passed the Windows Release/security/Smoke/Website checks and PostgreSQL community authorization integration for this exact source revision. The public Website candidate builder requires owner-approved Terms and Privacy pages and was not bypassed; there is no paired release or production change.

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

## Desktop navigation tooltip spot check · 2026-12-15

- Reopened the fresh candidate in its separate `tooltipqa1215` guest profile. The navigation control initially showed its expected accessible tooltip while the pointer rested over it; moving focus to the page dismissed it, and the tooltip did not remain over page content.
- The Arsenal layout remained within the 1426×900 window with no horizontal clipping. A guest navigation check reconfirmed that Forum and News require sign-in, while Investigations opens locally and explains its Windows-profile encryption and separate-backup boundaries. No account or investigation data was changed; no product source change was needed.
- GitHub Quality run #936 passed Release build, server security, Desktop Smoke, public legal-gate, Website/Control Center regression, and PostgreSQL community authorization integration checks for this documentation update. Overall cross-page, scaling, Narrator, legal, key-recovery, and owner acceptance remain open.

## Evidence Vault UI regression · 2026-12-15

The focused Website test now runs the mounted Evidence Vault UI wrapper in a single JavaScript realm, covering encrypt/download/decrypt, wrong-passphrase rejection without a download, authenticated filename and byte recovery, immediate passphrase clearing, visible authentication failure, and dialog cleanup of temporary download URLs. The local test passes, and GitHub Quality run #792 (`49464150527`) passed on commit `ca92b83f1001763f5b28dfa78aec07ff113812ad`. This adds automated UI-flow coverage; no production files or data changed.

## Current-source Website regression recheck · 2026-12-15

All 47 `tests/Website/*.cjs` regressions and all 10 `sites/astatradon/tools/test-*.cjs` checks passed locally. The public development/recovery disclosure scan covered 505 available public text files. This is a local current-source recheck, not a production deployment or independent CI run; no website/API files or production data changed.

## Live Website and API preflight · 2026-12-15

The current read-only `scripts/Test-PublicSiteRelease.ps1` run returned HTTP 200 for all 13 nonlegal pages, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; both health endpoints reported `ready`, the required security headers were present on checked routes, and the API Beta 0.5.0 catalog matched the Website manifest at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. Live `workspace/index.html` and `workspace/web-config-audit-ui.js` each matched the checked-out source byte-for-byte (SHA-256 `F0931EC2ABFE0062EAF41FB2A0EE8E44D69A894A91802C24139416CB040A2279` and `11B6A8856966AEE9A5A9498C14BE9926568C0535743D6B5A87C84038E51BCFDB`). `/terms/` and `/privacy/` remain HTTP 404; the read-only preflight therefore exits with those two known legal publication gates. No production service, file, account, database, or release metadata was changed.
Source of requirements: the user-provided 31-section `ASTATRADON — GLOBAL DEVELOPMENT TASK`, Version 0.5.0 — Platform Overhaul.

This matrix prevents implementation notes or narrow tests from being mistaken for full acceptance. “Implemented” means the feature exists in the source; it does not imply every role, screen size, device, and production path has been accepted. The overall objective remains open.

| # | Requirement area | Current assessment | Evidence and remaining acceptance |
|---:|---|---|---|
| 1 | Global objective and working rules | Active | `DEVELOPMENT_GOAL.md`; preserve data, keep the production release gated, and continue until all gates close. |
| 2 | Initial architecture and feature audit | Substantially complete; ongoing | Solution structure, current CI, and `docs/PLATFORM_OVERHAUL_0.5.0.md`; the cross-surface security and parity audit remains active. |
| 3 | Full Desktop redesign | Implemented; acceptance incomplete | Desktop implementation and visual records in `docs/PLATFORM_OVERHAUL_0.5.0.md`; all text inputs/selectors explicitly use dark surfaces, readable foregrounds, and contrasting borders. Application-level WinUI state resources also theme popup controls. Focused UI checks confirmed the Investigations case dialog stays dark with a readable focused field and that guest Arsenal fits 960 px without horizontal clipping. The current isolated guest candidate was also checked at 1280×720: Overview and Arsenal remained within the horizontal viewport and used vertical scrolling for content below the fold. The account notification center now combines login and support events, keeps support alerts visible when ticket lookup fails, and only marks visible login history read; local Smoke and GitHub Quality run #749 pass. Narrator speech and broader DPI/resize acceptance remain open. |
| 4 | Grouped navigation | Implemented | Desktop navigation taxonomy is recorded in the platform log; guest navigation and keyboard focus have focused UI evidence. |
| 5 | Desktop authentication | Implemented; acceptance incomplete | Gateway login, registration, recovery, accessible labels, keyboard path, and a fresh test-account sign-in/sign-out are recorded in `DEVELOPMENT_GOAL.md` and `docs/PLATFORM_OVERHAUL_0.5.0.md`; the flow connected as Admins/Administrator and returned to a blank Gateway after sign-out. ServerChecks now also asserts that self-service registration leaves role selection to the server's `Member` default. This does not cover every failure/recovery state. |
| 6 | ASTAT Device Trust | Implemented; hardware acceptance blocked | Server checks and integration cover challenges, IP validation, enrollment, and revocation. This Windows host reports no TPM; TPM-backed runtime and trusted-device behavior on capable hardware remain unverified. |
| 7 | Workspace dashboard | Implemented; broader acceptance incomplete | Dashboard widgets and their local/remote data boundaries are recorded in the platform log; complete role and viewport coverage remains open. |
| 8 | Arsenal | Implemented; parity improvements ongoing | Desktop and Website both expose the public ASTAT profile lookup; Workspace uses the existing permission-filtered profile API, omits nonpublic optional fields, and has input/network/privacy guidance. Website regression and ServerChecks pass; GitHub Quality run #950 passed Windows release/security/Smoke/Website/legal-gate checks and PostgreSQL authorization integration. External integrations remain explicitly gated; threat-feed providers still require configured credentials and must not fabricate results. |
| 9 | Investigations | Implemented; focused guest acceptance passed | Cases, notes, relationships, event history, entities, and evidence are recorded in the platform log; guest view and local-only disclosure were inspected. Destructive local map actions now use accessible cancellable dialogs. Full authenticated and recovery-flow acceptance remains open. |
| 10 | Nexus messenger | Implemented; broad acceptance remains open | Direct messages and closed-channel authorization have integration evidence; the comprehensive route and database suites are recorded in the goal log. Website Workspace message editing, reporting, blocking/unblocking, and message/publication deletion now use accessible modal dialogs instead of browser-blocking prompts. Control Center administrative text/password prompts and confirmations also use accessible dialogs, with password clearing, exact-name deletion confirmation, and keyboard validation covered by regression tests. |
| 11 | Forum | Implemented; broad acceptance remains open | Forum topics support account-scoped bookmarks, distinct-account view counts, and per-account emoji reactions across the shared API, Desktop, and Website. Website topic/reply editing, reports, and moderation reasons now use accessible multiline dialogs with API-matching field bounds and explicit consequence text for hiding a topic. Local Release build, Desktop Smoke, Website regressions, route inventory, and GitHub Quality PostgreSQL integration pass; broader cross-role/page acceptance remains open. |
| 12 | Dispatch/news | Guest preview implemented; broad acceptance remains open | Desktop guests can read the bounded public summary endpoint; full bodies, read receipts, and archive remain authenticated. Smoke and ServerChecks assert this boundary; isolated guest UI showed the expected state. Quality run #940 passed. Full role/page acceptance remains open. |
| 13 | Identity/profiles, avatars, banners | Implemented; acceptance incomplete | Profile privacy and image validation have server/integration evidence. The authenticated profile editor's focused display-name field was visually confirmed dark with a visible focus outline in the current isolated candidate. Workspace public-profile previews now use a text-safe, localized modal with keyboard focus and cleanup coverage. Broad role and accessibility acceptance remains open. |
| 14 | Academy and CTF | Implemented; broad acceptance remains open | Nine-course catalog, local course progress, CTF challenges, and XP paths have implementation/integration records; no destructive test used production data. |
| 15 | At least 60 achievements | Verified | Current ServerChecks reports 64 unique definitions with metadata and Russian titles; API catalog and award paths are implemented. Desktop progress and both Web profile sources render the catalog icon for each award, with regression coverage and a fresh verified Desktop package. |
| 16 | ASTAT Rank progression | Implemented; broad acceptance remains open | Rank/XP calculation and progression history have server checks and PostgreSQL integration evidence. |
| 17 | Expanded roles and permissions | Implemented; source and route audit ongoing | Role hierarchy, custom role definitions, assignment restrictions, and audit history are implemented; route inventories and escalation/denial integration probes pass. Continue reviewing cross-account ownership and production identity recovery. |
| 18 | Moderation center | Implemented; broad acceptance remains open | Queue, permissions, account actions, and audit paths are covered by server checks and authorization integration. Control Center moderation, deletion, reset, and report-confirmation paths use accessible bounded dialogs instead of blocking browser prompts. Complete role/page acceptance remains open. |
| 19 | Support | Implemented; broad acceptance remains open | Ticket ownership, messages, attachments, assignment, and rating paths have PostgreSQL/API tests; broader UI acceptance remains open. |
| 20 | Releases and update checks | Implemented; paired release unpublished | Latest Desktop candidate `artifacts/AstatRadon-0.5.0-achievement-icons-20261215-win-x64.zip` (149,601,501 bytes; SHA-256 `88F160F2FFC00CCFC97CE00DCBDBC38368179853B04E08EFE4CF6F2996AFA070`) has all 543 manifest hashes verified, no PDB files, and a successful packaged Startup `--inspect`. GitHub Quality run #1015 passed on matching product commit. The paired Website candidate remains gated on owner-approved Terms/Privacy; no production publication is claimed. |
| 21 | Plans | Honest no-payment state implemented | UI explains that the API has no connected plan catalog or payment processing; prices and nonfunctional payment controls are not fabricated. |
| 22 | Settings | Implemented; acceptance incomplete | Settings, local key storage, privacy boundaries, and guest capability gates are recorded; cross-role and alternate-DPI acceptance remains open. |
| 23 | Russian localization | Substantially implemented; audit incomplete | Russian copy and localization regressions exist across Desktop, Website, and Control Center. This pass found and fixed three English strings dynamically inserted by the public intelligence map (section label, heading, and location-scope disclosure), plus the dynamic homepage label `ASTATRADON / ARSENAL`. The map page now cache-busts the shared Russian locale resource, and `test-localization.cjs` pins these translations to their actual source strings. A complete text review across every route/state remains open. |
| 24 | Remove unnecessary public development/recovery disclosures | Verified for current public text | `tests/Website/test-public-development-disclosure.cjs` scans Website source, the preserved deployment snapshot when present in the checkout, public release materials, and Desktop public-facing text. The latest focused local run passed across 529 available files. The read-only live `/api/releases` check returned only product-facing notes for 0.5.0 and 0.4.83. Required licenses, attribution, Git history, and internal recovery documentation remain preserved. Re-run the check when public copy changes. |
| 25 | Server architecture and synchronization | Implemented; end-to-end parity audit ongoing | PostgreSQL-backed Community features, manifests, migrations, and API/Website synchronization have integration and live preflight evidence; complete Desktop/Web feature and role parity remains open. |
| 26 | Information security | Implemented controls; comprehensive audit ongoing | SQL parameterization, auth/role/ownership probes, image limits, SSRF/release URL policy, security headers, TLS policy, and dependency checks have evidence; no claim is made that every threat category is closed. |
| 27 | Performance | Repeated idle baseline captured; first startup sample captured; workload profiling remains open | Request limits, paging, indexes, cancellation, local processing, and responsive rendering exist. Two passive idle samples are recorded below (15 seconds and seven observations over 30 seconds); one isolated guest launch reached a main-window handle in 653 ms, with initial Arsenal content confirmed on the first visual/accessibility capture. This does not measure first-paint or interactive readiness; repeated startup, active/load-state memory and CPU, long-list, and network profiling remain open. |
| 28 | Testing | Broad automated coverage; full acceptance incomplete | GitHub Quality run #986 (`49555488571`) passed Windows Release/security/Smoke/Website checks and PostgreSQL community authorization integration for commit `e1925a74c3f8b7efa58539222fb915a6252999dd`. The latest local checks pass all 53 Website regressions and 10 site tool checks, covering Control Center actions, Workspace community/profile/tool-help dialogs, keyboard-accessible Nexus author links, and Investigation map confirmations. Local guest Dispatch UI was checked at 1426×900. TPM runtime, spoken Narrator, and broad authenticated role/page flows remain unverified. |
| 29 | Build and release preparation | Desktop candidate prepared; paired release gates open | A fresh portable Windows x64 candidate from current HEAD and all 543 matching Desktop manifest hashes are recorded above and in `DEVELOPMENT_GOAL.md`. Read-only public preflight on 2026-12-15 confirms all required nonlegal routes, health endpoints, and manifest parity; `/terms/` and `/privacy/` return 404. Signing/installer availability, final changelog/rollback review, and owner release acceptance remain open. |
| 30 | Completion criteria | Not yet met | This matrix records explicit open gates: TPM-capable hardware, independent recovery of the production MFA encryption key, spoken Narrator confirmation, approved Terms/Privacy publication, exhaustive acceptance, and final owner approval. |
| 31 | Final report | Deferred until acceptance is truly complete | Do not issue a completion report until the release is paired, all gates have evidence, and no required work remains. |

## Current release blockers

- Approved Terms and Privacy copy must be supplied/approved before publication; the live `/terms/` and `/privacy/` routes currently return 404.
- TPM-backed runtime acceptance requires a TPM-ready Windows device; this workstation has no TPM.
- Production MFA key recovery must be demonstrated independently of the original Windows profile.
- Narrator speech must be independently heard and confirmed; UI Automation names/focus alone are insufficient evidence.

## Workspace community action dialogs · 2026-12-15

- Replaced the remaining blocking browser prompts in Workspace community actions: report reason, message edit, message deletion, Dispatch publication deletion, and user block/unblock confirmation.
- Text fields have accessible labels, unique heading/description references, API-aligned character limits, visible focus styling, modal keyboard cancellation, and value cleanup when the dialog closes. Confirmation dialogs describe the action and use explicit button labels.
- Mirrored Website Workspace assets byte-for-byte into the API-served Workspace. A behavior test opens the modal and exercises focus, bounds, invalid submission, Escape/cancel, confirmation, and cleanup. All 49 `tests/Website/*.cjs` regressions and all 10 site-tool checks passed locally. No account, server data, production site, or release catalog was changed.
- GitHub Quality run #967 (`49545950025`) passed Windows Release/security/Smoke/site checks and PostgreSQL Community authorization integration for checkpoint `fbc2121eabb99889cb735072a2a4d930d2a91c6e`. The following refinement gives each dialog a unique accessible heading and description link; its local tests pass. Broad authenticated role/page acceptance, Narrator speech, legal approval, and final release gates remain open.
- Final owner release acceptance is required before publishing the paired candidate or changing production API/release state.

## Latest focused check

Current-source release packaging from commit `37cc6c6b9ebf4f93090fa5ac0dfef0a77c0f7fdf` completed successfully: 543 Desktop manifest hashes matched, zero PDB files were present, and PR Quality run `49515496449` passed Windows release/regression checks and PostgreSQL community authorization integration. This package was not opened interactively while screen use is paused. The candidate is local only; legal approval, paired Website publication, broad acceptance, and owner release approval remain open.

On 2026-12-15, a read-only inspection of a running executable from `guest-global-search-qa-20261215` showed an authenticated Administrator dashboard, not a guest session. The captured window began at primary-display X=163, rather than the secondary QA display. No control was activated and no app/server data was changed. Because Desktop state is rooted at the shared `%LOCALAPPDATA%\AstatRadon` path, the package directory name alone does not establish an isolated guest profile. This observation is excluded from guest-mode and secondary-display acceptance; repeat those checks only from a confirmed guest state on the QA display.

On 2026-12-15, the current isolated Windows x64 candidate was opened on the 24-inch secondary display. Using the designated test account, the profile editor was opened and the focused display-name field was confirmed to retain its dark surface and orange focus border. The dialog was cancelled without saving and the account was signed out. GitHub Quality run #780 (`49460162725`) passed for the source commit, including Desktop Smoke and PostgreSQL community authorization integration. This is a focused visual regression check only; it does not establish broad profile role, viewport, or accessibility acceptance.

On 2026-12-15, the isolated guest Desktop candidate was inspected on the secondary QA display in a 1280×720 window. Overview showed its dashboard cards in two columns; Arsenal kept its tool catalog within the available width; Investigations wrapped its action buttons into rows; and Academy kept course cards within the content width. Scrolling Academy moved its long course list vertically while the navigation pane stayed in place. No horizontal clipping was visible on those pages. Forum and Support showed an explicit Gateway sign-in prompt in guest mode. No account, application data, or production service was changed. This is a focused viewport and guest-access spot check, not acceptance across all pages, authenticated roles, Windows scaling factors, or minimum supported dimensions.

On 2026-12-15 the current isolated Desktop QA package was observed on the secondary display at 1906×1033 (screenshot origin X=1927), occupying the full 24-inch display. A narrow, 519-pixel window visible at the same time belongs to a separate older `monitor-qa-20261214` process overlaid on the right; it is not the current package and is not evidence that the current minimum-width behavior regressed. No UI input or account action was made.

A passive performance baseline was captured on 2026-12-15 from the isolated package while idle on Arsenal: the ZIP archive is 142.7 MiB, the expanded package is 348.2 MiB, process private memory is 100.7 MiB, and working set is 171.8 MiB. The process accumulated 0 CPU seconds over one 15-second sample. This is a one-time idle observation, not startup, sustained-load, or long-list performance evidence; the app, account, and stored data were not changed.

A second passive sample on the current-source 0.5.0 Arsenal package used seven observations over 30 seconds. Working set remained 156.3 MiB throughout; private memory ranged from 88.1 to 88.2 MiB; CPU delta was 0 seconds. This is a separate process/build from the earlier 15-second sample, so the values are recorded independently rather than treated as a direct regression comparison. Active workloads, long lists, and repeated sessions remain unmeasured.

The first current-source startup sample used a separate hard-linked QA package directory and `--guest-offline`; the measured interval from process launch to the main-window handle was 653 ms. The immediately following screenshot/UI Automation capture showed the Arsenal catalog and guest-session status. OS/runtime caches were warm, and this interval does not establish first-paint or interactive readiness. Repeated cold/warm samples and workload profiling remain open.

The read-only public preflight on 2026-12-15 returned HTTP 200 for all 13 nonlegal website routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; both health endpoints report `ready`, and the API catalog still matches the Website manifest at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The only failures were `/terms/` and `/privacy/` (HTTP 404). No production files or data changed. Approved legal copy is still required before those routes or the paired release can be published.

A fingerprint-pinned, read-only VPS check on 2026-12-15 found 1,170,988 kB available RAM, no swap, and 40,895,094,784 bytes free on `/`. API, Nginx, and PostgreSQL are active; API restart count is 0 and its current memory use is 188,764,160 bytes. The active API and Website roots are the 2026-12-14 releases. This clears the documented 352 MiB RAM deployment guard and leaves ample disk for the prepared package, subject to a fresh check immediately before any deployment. Product source under `src/` and `sites/` is unchanged since the current-source Desktop candidate commit `eef4cae3f1c6853a65a39b975a743a140293bd4d`; no new candidate rebuild is needed for the documentation and regression-test commits after it. Legal approval, TPM, independent MFA-key recovery, Narrator speech, and final acceptance still gate the paired release.

On 2026-12-15 the public-disclosure regression was extended to include `sites/astatradon/dist` when that preserved deployment snapshot is available, plus `website` release materials. A contextual search across those public surfaces returned no prohibited development or recovery disclosures. The live `/api/releases` endpoint was checked read-only and currently contains two product-facing release notes. The focused local regression passes across 433 public text files; CI worktrees that do not contain the local-only `dist` snapshot skip only that optional directory while still scanning the committed Website and release sources. No product files, production content, service, or user data changed.

On 2026-12-14 the isolated guest Desktop package was inspected on the additional display. Navigation into Arsenal worked, and local text analysis of `alpha beta alpha` returned 16 code points, 3 words, and frequencies `alpha: 2`, `beta: 1`. The transient input was cleared. No account login, external lookup, production API, or server/database write occurred. Both GitHub Quality runs for HEAD `6ce53954a50557952300df1a27832c07a5991627` passed Windows release/regression and PostgreSQL community authorization jobs. This focused check does not close the open criteria above.

On 2026-12-15, the current-source isolated Desktop QA package was observed at 1906×1033 on the secondary QA display. As guest, Nexus showed an account-required gate; Investigations was available locally and displayed its DPAPI/current-Windows-profile and separate-backup disclosures. No local record or production data was created or changed. This does not close authenticated Community flows or the overall acceptance gates.

On 2026-12-15, the isolated guest Desktop Arsenal was used to run the system DNS lookup for the public test domain `example.com`. It displayed two IPv4 addresses and completed without changing account, investigation, or production data. This exposed a misleading completion label (“local analysis”) for a network DNS operation; the label now reads “system DNS.” The updated Desktop source built successfully in an isolated output directory with zero warnings and errors, and GitHub Quality run #699 passed the Windows Release build, ServerChecks, Desktop Smoke, legal-gate, Website/Control Center, and PostgreSQL community authorization jobs.

After the DNS correction, a fresh portable Desktop candidate was built from the current source: `artifacts/AstatRadon-0.5.0-dns-status-20261215-win-x64.zip`, 149,588,918 bytes, SHA-256 `85363D1CA87B588EF8A1291D93F1FAE9D207DA36035514EAB58B900F553576B8`. Its archive contains 821 entries; all 543 Desktop manifest file hashes match, and it contains no PDBs or files with secret-like names. GitHub Quality run #701 (`49426132402`) passed. The paired Website candidate builder correctly refused to create a public candidate because the Terms page is marked unapproved. No production Website, API, release catalog, service, or database was changed; the matched public download therefore remains on the prior package pending legal approval and full release acceptance.

Added a Desktop Smoke regression check that pins the DNS completion label to the system resolver operation. The full local `AstatRadon.Smoke` suite passed, including the new assertion.

## Production preflight and CI confirmation · 2026-12-15

- Fingerprint-pinned, read-only SSH found the five specifically approved legacy staging paths absent under `/srv/astatradon/staging`, so no deletion was performed. Active targets resolve to `/srv/astatradon/releases/site-20261214-intelligence-graph-zoom-r1/root` and `/opt/astatradon/releases/api-20261214-direct-messages-r1`. API, Nginx, and PostgreSQL are active; API restart count is 0. Root has 39,933,936 KiB available; `MemAvailable` is 1,178,504 KiB and swap is absent.
- Public `/health` and `/api/health` returned `ready`. `/download/release.json` and `/api/releases` both advertise Beta 0.5.0 at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. `/terms/` and `/privacy/` both still return 404, so approved legal copy remains a release gate. No production service, file, database, or release metadata was changed.
- GitHub Quality run #694 (`49422796239`) passed on commit `b739656ae136fd21e671a95a0b86e74bfc2cc61b`: Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal-gate enforcement, Website/Control Center regressions, API route inventory, comprehensive Community API integration, and PostgreSQL direct-message/closed-channel authorization. Automated checks passing does not approve the paired production release.

## DNS fix verification · current source · 2026-12-15

- GitHub Quality run #705 (`49427836797`) passed for the current PR head `f4f1daaa1d07d995c2f67aa2a8594cff00030d75`.
- Ran the current-source portable package in guest mode on the secondary QA display (1906×1033). `example.com` resolved to two IPv4 addresses and the status bar displayed `Готово · системный DNS`. This confirms the visible runtime behavior as well as the local Smoke assertion; the test did not sign in or change production/local account data.
- An older QA window still showed its original `local analysis` label; it was a prior dated build, not the current-source package. Verification was repeated against the fresh `dns-status-20261215` package before recording this result.
- Public website/API release catalogs remain on the previously matched package. The current-source paired website candidate is still blocked by unapproved/missing Terms and Privacy pages; no public site, API, or catalog update was made.

## Arsenal completion labels · 2026-12-15

- Extended Desktop completion labels for common network probes (port checks, Ping, route tracing, HTTPS/TLS, HTTP headers, web checks, ThreatFox, and URLhaus). Unknown or less common actions now use the neutral “operation completed” label instead of incorrectly claiming the work was local-only.
- The complete local `AstatRadon.Smoke` suite passed after the change. The fresh current-source package was also visually and functionally checked on the secondary QA display: `example.com` returned two IPv4 addresses and the status bar identified the system DNS resolver.
- This is a Desktop-only change. The public Website/API catalogs remain on the previously matched release pending approved Terms and Privacy pages.
- Current-source portable candidate: `artifacts/AstatRadon-0.5.0-arsenal-status-20261215-win-x64.zip`, 149,589,343 bytes, SHA-256 `1F11753325B1E47317CC7C777B93712E58C1C5D598770CA4F7200166ED2ABC11`. All 818 file entries match the extracted package by SHA-256; 0 mismatches and 0 PDB entries. Candidate remains unpublished.

## HTTPS/TLS source check · current source · 2026-12-15

- Ran the current-source packaged Desktop on the approved secondary QA display and used its public HTTPS/TLS source check against the owned `astatradon.online` host. It returned HTTP 200; one DNS address (`94.237.60.209`) was checked, the certificate chain was trusted (`CN=astatradon.online`, Let's Encrypt), and expiry is 2027-02-26. HSTS, CSP, X-Content-Type-Options, X-Frame-Options, Referrer-Policy, and Permissions-Policy were all present. The tool confirms it did not read the response body.
- GitHub Quality run #712 (`49430438245`) passed both Windows release build/regression checks and PostgreSQL community authorization integration on commit `2e95b703a7add2ed4b8a350491fe3238142fd8ed`.
- This check confirms a successful public HTTPS response at the time of the request; it does not close broader acceptance, legal approval, or paired-release gates. No production service, release metadata, site content, API data, or user account was changed.

## Follow-up guest and route-authorization check · 2026-12-15

- Opened the current-source guest Desktop QA package on the secondary QA display and navigated from Arsenal to Investigations. The empty local state and Evidence Vault DPAPI/current-Windows-profile disclosure were visible. No case, note, evidence, account, or production data was created or changed.
- `Test-CommunityRouteInventory.ps1` passed: all 81 Community and 67 Program method/path routes map one-to-one to explicit authorization probes.
- `AstatRadon.ServerChecks` completed locally with exit code 0. GitHub Quality run #723 (`49433008734`) for HEAD `fc62055745c18039c30146408c29fb1ab6b02cd0` completed successfully for both Windows Release/regression and PostgreSQL community authorization jobs. This confirms automated coverage only; manual and hardware acceptance gates remain open.

## Release-gate refresh · 2026-12-15

- Read-only public GET requests (response bodies discarded) returned HTTP 200 from `/health` and `/api/health`, and HTTP 404 from `/terms/` and `/privacy/`. The public API remains reachable; legal copy is still the gating issue for producing and publishing the paired release.
- A fresh local `Get-Tpm` check reports `TpmPresent=False` and `TpmReady=False`. TPM-backed runtime acceptance still requires another TPM-ready Windows device.
- The current verified 0.5.0 artifact is Desktop-only; a paired Website/server package cannot pass the legal-copy verifier while the legal documents are unapproved. No production service, file, release metadata, or user data was changed.
- Documentation commit `cbabe356284171c71bdfaafb0e567a19df28afc3` is pushed to PR #59. GitHub Quality run #725 (`49434897565`) passed both Windows Release/regression and PostgreSQL community authorization jobs.

## Text-analysis workload sample · 2026-12-15

- Measured the current `ToolEngine.Execute("analyze", ...)` core operation against generated 2,000,000-character input (the configured maximum), after one warm-up, for five repetitions. Each run returned the same 347,827-word count and a 455-character summary; elapsed times were 351–506 ms with a 354 ms median. Process CPU time was 437.5–546.9 ms per run.
- The benchmark ran in a PowerShell test host with the Core assembly loaded, not inside the Desktop process. That host measured 163.8–166.3 MiB private memory and 219.3–223.1 MiB working set; those figures include the PowerShell runtime and must not be reported as Desktop memory.
- This adds a repeatable CPU-heavy core sample, but does not measure Desktop rendering, startup, long-list interaction, or sustained/network workloads. No account or production data was used or changed.

## Account notification center and current Desktop candidate · 2026-12-15

- The Desktop header and Overview now expose one account notification center for login history and support replies. Support summaries remain visible if the ticket list cannot be loaded; the notification remains unread until its associated ticket is available and opened. Login events are marked read only for entries shown in the center.
- The local Desktop build completed with zero warnings/errors; the full Smoke suite passed. GitHub Quality run #749 (`49448147243`) passed Windows Release/regression and PostgreSQL community authorization jobs for commit `2f1c7b028f377c5c6b310aa1a4ed04954eff9ee3`.
- Built isolated current-source Desktop candidate `artifacts/AstatRadon-0.5.0-notifications-center-isolated-20261215-win-x64.zip` (149,592,227 bytes; SHA-256 `64723AFE959BC9ADCE8280687E0CDBAAF5775FEF4D9A6E077ED16F819975B233`). The packaged startup `--inspect` exited 0; all 543 Desktop manifest file hashes match the archive, and it contains no PDB files. It remains a local candidate, not a public release.
- The fresh read-only public preflight returned HTTP 200 and `ready` for both health endpoints and confirmed API/Website release catalog parity at 149,011,451 bytes (SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). `/terms/` and `/privacy/` both returned HTTP 404, so no paired Website/API release or production change was made.

## Repeat verification · 2026-12-15

- Rebuilt the current Desktop Smoke project into an isolated output directory so already-open QA windows could remain untouched. The build completed with 0 warnings and 0 errors; the current-source Smoke run exited 0 with 185 passing assertions, including the account notification center and support-alert failure fallback. An earlier `--no-build` run against the shared, stale output failed one notification assertion; it was not treated as current-source evidence.
- Rebuilt and ran ServerChecks from an isolated output directory; the build completed with 0 warnings and 0 errors and the checks exited 0. `Check-NuGetVulnerabilities.ps1` passed across all eight solution projects. All 57 Website and Control Center regression scripts passed.
- `Test-CommunityRouteInventory.ps1` confirmed one-to-one authorization probes for all 81 Community and 67 Program method/path routes.
- On the isolated guest Desktop QA window at 1906×1033, the Arsenal catalog and Overview dashboard rendered without visible clipping; the guest dashboard exposed the notification sign-in prompt. No credentials were entered and no account or production data was changed.
- A fresh read-only public preflight returned HTTP 200 for all 13 required nonlegal routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; both health checks reported `ready`, and the API catalog matched the download manifest at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The only failures remain `/terms/` and `/privacy/` (HTTP 404). No public content, release metadata, service, or database was changed.
- These checks strengthen current-source implementation evidence but do not close Narrator speech, TPM runtime, independent MFA key recovery, full role/viewport acceptance, legal approval, or owner release approval.

## Server regression rerun · 2026-12-15

- Re-ran the existing `AstatRadon.ServerChecks` suite against the current source. It passed the account transport, migration safety, bounded rate limiting, authentication/MFA, trusted-device IP/proof validation, profile visibility and image limits, parameterized SQL, administrative authorization, release URL validation, health/degraded mode, and Community/support fail-closed checks. The checks use isolated in-memory/test-host scenarios and did not modify production or account data.
- Source review of `/profiles/{username}` found that the optional display name bypassed the bounded visibility allowlist; the issue and fix are recorded below.

## Profile display-name privacy · 2026-12-15

- Fixed a privacy gap: a user's optional display name was always included in the public profile response, with no visibility control. The profile editor now has an explicit “Отображаемое имя” setting, and the public API applies it through the same bounded visibility filter as other profile fields.
- Existing profile rows and older API clients receive `displayName: true` only when the preference is absent, preserving their previous behavior. The profile table default is updated additively; no user data is removed or overwritten where a preference already exists.
- The public profile editor on both the Website and API-served Workspace now exposes and saves the same visibility option; a regression pins their source files byte-for-byte and verifies the editor loads and submits the value.
- Current-source `AstatRadon.ServerChecks` and full `AstatRadon.Smoke` both exited 0. New regressions verify that the API accepts the bounded preference, preserves the legacy default during migration and older-client updates, and filters public display names through it.
- All 47 Website and Control Center regression scripts passed after the cross-surface form change.
- Production API/site deployment was not performed. The paired public release remains gated on approved Terms and Privacy pages and final acceptance.

## Display-name privacy integration verification · 2026-12-15

- GitHub Quality run #772 (`49456464244`) passed both Windows Release/regression checks and PostgreSQL community authorization integration on commit `f4811d79452e344780c740246374c2aa70b6402d`.
- The PostgreSQL suite exercised public display-name visibility, owner/guest/other-account filtering, and the legacy-client default while retaining the other preexisting public profile fields. Windows checks covered the current Release build, server security checks, Desktop smoke checks, legal release gate, and Website/Control Center regressions.
- The code remains on PR #59; no merge or production deployment occurred. Legal pages still return 404 in the last recorded public preflight, and release approval and remaining manual acceptance checks remain open.

## Profile privacy CI confirmation · 2026-12-15

- GitHub Quality run #774 (`49456888492`) passed on documentation checkpoint `1bd27dcf1d88d415daac871ef7a62a2afc8c05b3`. Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal-gate verifier, Website/Control Center regressions, and PostgreSQL community authorization integration all passed.
- The earlier source checkpoint `f4811d79452e344780c740246374c2aa70b6402d` is covered by the fully passing run #772; this run revalidated the same source with the acceptance record included. No product binary, production website, API, database, or release catalog was changed.
- This confirms automated regression coverage for display-name privacy and legacy-client behavior. The full overhaul remains active; production release approval, approved Terms/Privacy pages, TPM hardware check, independent MFA key recovery, spoken Narrator output, and broad role/viewport acceptance remain open.

## Isolated profile-privacy candidate spot check · 2026-12-15

- Built the isolated Windows x64 candidate from `f4811d79452e344780c740246374c2aa70b6402d`: 149,592,281 bytes, SHA-256 `07EDE3E3291EF02A786B6143AD56664EEC553765E86DA7E329BB9E0278B98163`.
- On the secondary 1920×1080 display, the Gateway entered guest mode and exposed the guest-session notice. At 1280×720, the Arsenal page displayed its navigation, tool catalog, search, and vertically scrolling content without horizontal clipping in the captured viewport.
- GitHub Quality run #776 (`49457433726`) passed for checkpoint `cdb252eb7b5578fc37047561287b8dacd82a15e6`, including Release build, ServerChecks, Desktop Smoke, legal gate, Website/Control Center regressions, and PostgreSQL authorization integration.
- No account, Website, API, database, or release catalog was changed. This does not verify authenticated profile editing, exhaustive viewport/role coverage, TPM runtime, independent MFA recovery, Narrator speech, legal approval, or final owner release acceptance.

## Guest Overview and Forum viewport spot check · 2026-12-15

- Rechecked the isolated guest Desktop candidate in a 1280×720 window. Entered guest mode without credentials, confirmed the Overview welcome state, quick actions, and two-column dashboard widgets, then opened Forum and confirmed its explicit Gateway sign-in prompt. The side navigation scrolled independently from page content.
- No account, local investigation, server state, or production data was created or changed. This is one guest-mode viewport sample, not exhaustive role, DPI, or page coverage.
- GitHub Quality run #784 (`49461163314`) passed both Windows Release/regression and PostgreSQL community authorization jobs, including Website/Control Center regressions and direct-message/closed-channel authorization integration.
- No Website/API assets or production release data were changed. Production deployment remains gated by approved Terms/Privacy copy and final release acceptance.

## Arsenal guest search spot check · secondary display · 2026-12-15

- Inspected the isolated profile-theme QA package on the 24-inch secondary display without moving the YouTube window on the 32-inch display. In guest mode, opened Arsenal in a 1281×701 window, filtered the tool catalog by “DNS,” confirmed the DNS entry remained available and its system-resolver disclosure was visible, then cleared the filter. No network operation was launched and no account or production data changed.
- The view showed no horizontal clipping at this window size. This is a focused Arsenal search/viewport observation, not broad page, role, scaling, or minimum-size acceptance.

## Investigations and Academy guest viewport spot check · secondary display · 2026-12-15

- In the same 1281×701 window, Investigations displayed its empty state and local-storage/DPAPI boundaries; Academy displayed all nine courses and accurately disclosed local guest progress with server progress unavailable.
- No local records or course progress were changed. No horizontal clipping was visible in the captured views. Authenticated flows, other roles/pages, scaling levels, and smaller supported sizes remain open.

## Public Website and release-gate preflight · read-only · 2026-12-15

- `/`, `/health`, `/api/health`, `/api/releases`, and `/download/release.json` returned HTTP 200; both health endpoints reported `ready` with the same build hash. The live API catalog and download manifest match at Beta 0.5.0, 149,011,451 bytes, SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`, published 2026-12-05.
- The Website and API health responses also included HSTS (`max-age=31536000`), CSP, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, and a Permissions-Policy disabling camera, microphone, and geolocation.
- `/terms/` and `/privacy/` still return HTTP 404. No production files or data changed. The live package is the existing beta, not the prepared current-source candidate; approved legal copy and final release acceptance remain open.

## Desktop release-channel clarity · 2026-12-15

- The guest Updates page showed that the live Beta 0.5.0 catalog and download manifest match, while the locally selected Stable update-check channel has no releases; download controls stayed unavailable for the channel mismatch. No download or settings mutation occurred.
- Clarified the card label to state that it is the channel selected for update checks. Desktop Smoke passed on current source. This focused usability fix does not close broader release or acceptance gates.

## Guest global-search authorization behavior · 2026-12-15

- A guest runtime search for “academy” returned its local Academy result while showing Forum, Nexus, and News as failed sources. Current endpoint source confirms these APIs require an account session, so the guest client was generating expected authorization denials and labeling them as service errors.
- Current source now skips those calls for guests and displays a sign-in hint. Authenticated searches retain all three sources; local notes, Academy, and visible navigation remain searchable in guest mode.
- Desktop Smoke passed with a regression for the authentication guard and guest hint. Runtime verification of the new wording is pending a fresh build; the package inspected on screen predates the fix. No account or user data changed.

## Guest global-search fresh-build confirmation · 2026-12-15

- Published current source into an isolated QA directory and opened that exact executable on the 24-inch secondary monitor. In guest mode, “academy” returned one Academy result, showed zero failed sources, and displayed the sign-in hint for Forum, Nexus, and News.
- The updated authorization behavior and copy are confirmed in the fresh executable. GitHub Quality run #805 (`49467202164`) passed for the source commit. No login, network-backed search, account, or production data was used or changed. Broader role/viewport acceptance and release gates listed above remain open.

## Guest account gates and update catalog · 2026-12-15

- On the same fresh isolated build at 1281×701, Support and Security showed account-required prompts, while Plans disclosed that payment processing is not connected and presented no invented prices.
- The read-only Updates check matched the API catalog and Website manifest for Beta 0.5.0 (142.1 MiB; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). With Stable selected and no Stable releases published, the Beta download remained unavailable because the channel differs. No package was downloaded, no preference changed, and no account or production data was modified.
- This adds a focused guest check only; authenticated and exhaustive viewport/role acceptance remains open.

## Release preflight shell compatibility · 2026-12-15

- The preflight was made compatible with Windows PowerShell 5.1 and PowerShell 7. Both shells now report the same read-only result: 17 nonlegal routes pass, both health checks are ready, and API/Website release metadata match; `/terms/` and `/privacy/` return 404 and remain the only preflight failures.
- The legal-gate test passes in both shells, including draft rejection and version matching. No production service or data changed. Approved legal copy/publication and the other release acceptance gates remain open.
- The fresh guest UI also showed all seven public status components as Operational at its latest snapshot; the history is explicitly labeled as sampled checks rather than uptime. Roadmap still contains the legacy unknown category `Tipes` and description `Asas`; these owner-managed production values were inspected but not changed.

## Test-account sign-in and logout recovery · secondary display · 2026-12-15

- On the 24-inch secondary display, signed in to the user-provided test account through the app's configured official Gateway. Authentication succeeded and the profile returned the `Administrator` role with administrative navigation visible. No administrative action or account content change was made; the login created a production session and login-history event.
- The first sign-out attempt displayed an error and left the already-rendered privileged overview visible. The client clears its in-memory session during sign-out, but the live run could not confirm whether the server revoked that session; this session is recorded as **server revocation unverified**. Do not treat the screenshot as proof that the session remains active or was revoked.
- Hardened sign-out so the view always rebuilds to Gateway after the command completes or errors, and authenticated UI state clears even if local session-vault deletion fails. The isolated Windows Release build completed with 0 warnings/errors; the current-source Desktop Smoke suite exited 0, including assertions for the error path. The patched executable has not yet been visually retested with the production test account.
- Production account role was not changed. No public Website/API asset, release catalog, or other account data was changed in this pass. At this stage, server-side revocation and patched UI behavior still required confirmation.

## Gateway logout transition · fresh build · secondary display · 2026-12-15

- Rebuilt the current Desktop source in isolation (`artifacts/logout-grid-layout-20261215`) and launched that exact executable. The authorized test account authenticated successfully; its identity and Administrator-only navigation appeared as expected. No administrative action was taken.
- Updated the shell layout so Gateway centers through a parent Grid rather than mutating the WinUI body panel's `HorizontalAlignment` during sign-out. After choosing “Выйти из аккаунта,” the fresh build returned to the centered Gateway, cleared the visible email and password fields, removed the authenticated navigation/account menu, and showed no error toast. The post-test diagnostic log contains normal render milestones and no failure entry for this logout.
- Isolated Windows Release build completed with 0 warnings and 0 errors; the full Desktop Smoke suite exited 0 after adding regression assertions for the non-mutating Grid layout. Server-side revocation was requested without a client error but was not independently verified through session administration.
- This confirms the Desktop logout view transition only. No account data, Website/API assets, release metadata, or production site content was modified. Remaining 0.5.0 acceptance and release gates stay open.

## Gateway logout transition · CI and guest-mode recheck · 2026-12-15

- GitHub Quality run #821 (`49473786082`) passed for commit `82adbc35184e3a2839c11ce6ca35bdf3c7bfa65b`. The Windows job completed the Release build, server security checks, Desktop Smoke, legal-gate verifier, and Website/Control Center regressions. The PostgreSQL job completed the comprehensive API suite and direct-message/closed-channel authorization integration.
- Reopened that exact logout-fix executable. Its Gateway showed blank email/password fields and no signed-in navigation; entering guest mode then exposed the local Arsenal and displayed the explicit guest-session status. The disabled account-menu control remained visible and inaccessible. No credentials were entered and no account or server data was changed in this recheck.
- This verifies the committed regression gates and one guest transition on the current executable. It does not independently confirm server-side revocation, Narrator speech, TPM behavior, exhaustive page/role/viewport acceptance, legal approval, or final release authorization.
- No Website/API assets, production files, release metadata, or application data were changed. The 0.5.0 release remains gated.

## Public preflight and documentation checkpoint CI · 2026-12-15

- Read-only public preflight checked 19 routes. All 17 non-legal routes returned HTTP 200; both `/health` and `/api/health` reported `ready`. `/api/releases` and `/download/release.json` matched exactly at 149,011,451 bytes with SHA-256 `DA09570A40F1729B1B0728DFE5A4A477E69C0BDBFB6C0875D88A188EDFC0C669`.
- The only preflight failures remain `/terms/` and `/privacy/`, both HTTP 404. Local legal drafts are explicitly unapproved, so they were not published. No production service, release catalog, or website file was changed.
- GitHub Quality run #822 (`49474281341`) passed on documentation checkpoint `9adce7c28ddb79c4b00a2d9fbd449369a112b75f`. Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal-gate verifier, and Website/Control Center regressions passed. The PostgreSQL job passed the comprehensive API suite and direct-message/closed-channel authorization integration.
- GitHub Quality run #824 (`49474820373`) also passed both jobs on the later documentation checkpoint `7aa8a754e1d540eac215d90a14661a8a3137b24d`, including the same Windows, Website/Control Center, and PostgreSQL integration checks.
- GitHub Quality run #826 (`49475258559`) passed on the current checkpoint `3750aa97500500a7a4220af82791164603e752bf`. Both jobs succeeded: Windows Release/security/Smoke/legal-gate/site regressions and PostgreSQL route inventory, comprehensive API suite, direct-message, and closed-channel authorization checks.
- The API/Website release pairing and technical CI remain verified; legal approval, TPM runtime, independent MFA key recovery, spoken Narrator confirmation, exhaustive acceptance, and final owner release acceptance remain open.

## Refreshed portable Desktop candidate · current source · 2026-12-15

- Built a new self-contained Windows x64 Desktop package from the current source with `scripts/Build-PortableRelease.ps1`. Archive: `artifacts/AstatRadon-0.5.0-logout-fix-20261215-win-x64.zip`, 149,593,290 bytes, SHA-256 `E543E68228E122BC7DE73ACD892538D7857653290FDC978B7FAD4B02604DE97C`.
- The archive contains 821 entries. All 543 Desktop manifest hashes match, every archive entry opens and decompresses successfully, and no PDB symbols are included. Packaged `AstatRadon.exe --inspect` exited 0.
- The paired Website candidate builder correctly refused before creating a candidate because the Terms page and registration version remain unapproved. No site source, deployment snapshot, production Website/API/catalog, account, or user data was changed.
- This refresh improves release readiness but does not close the paired-release, legal, TPM, MFA-key recovery, Narrator, exhaustive acceptance, or final owner-approval gates.

## Refreshed portable candidate CI and guest status-page check · 2026-12-15

- GitHub Quality run #830 (`49476160769`) passed for documentation checkpoint `20d966f040457376598ffce88060a1d571e0eee8`. Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, legal-gate verifier, Website/Control Center regressions, PostgreSQL route inventory, comprehensive API integration, direct messages, and closed-channel authorization all succeeded.
- On the currently open guest Desktop QA window, navigating to System Status and refreshing loaded the public status snapshot. Website, API, authentication, community, database, mail, and downloads were reported operational; the download manifest displayed version 0.5.0. This is a guest-visible spot check, not an independent production release/deployment verification.
- No authenticated session was used in this spot check and no account, release catalog, Website/API assets, production service, or application data was changed. Remaining legal, TPM, MFA-key recovery, Narrator, broad acceptance, and owner release gates remain open.

On 2026-12-15, the current-source isolated Desktop QA app accepted the designated test account, showed the server-provided `Admins · Администратор` identity on Overview, and returned to Gateway with blank email and password fields after sign-out. No administration, profile, content, or settings action was taken. This verifies the client-side sign-out transition for one successful session; server-side revocation and error-path behavior were not independently verified. Broader role/page, accessibility, and release acceptance remain open.

## Guest route check: Overview, Forum, News · secondary QA display · 2026-12-15

- In the current isolated guest Desktop process, Overview displayed the guest welcome state, local-only investigation widgets, sign-in guidance for account and notifications, and the published update-channel summary.
- Forum and News both opened their explicit “Нужен аккаунт ASTAT” state with a Gateway action. No sign-in was attempted and no account, local records, settings, or production data were changed.
- This confirms three guest routes in one current process only; Nexus, all remaining routes, authenticated roles, accessibility speech, DPI variants, and exhaustive acceptance remain open.

## Explicit isolated QA data profiles · 2026-12-15

- Added `--qa-profile <name>` and `--qa-profile=<name>` to route Desktop, Startup Gateway, session handoff, device trust, session vault, evidence vault, and diagnostics into `%LOCALAPPDATA%\AstatRadon\QAProfiles\<name>`. Default launches still resolve to `%LOCALAPPDATA%\AstatRadon`.
- Profile names are bounded and path-safe; missing, duplicate, traversal, and separator-containing names fail closed. Resolving a profile does not create its directory or modify data.
- Isolated Release builds for Desktop, Startup, and Smoke passed with 0 warnings and 0 errors. Desktop Smoke and ServerChecks passed. The full solution’s default output build could not copy files because a running Desktop process held its output assemblies; builds were repeated successfully into isolated output folders without stopping or modifying that process.
- No production website, API, account, or release data was changed. This provides a safer basis for later clean-profile UI QA; launch flow and complete acceptance remain to be rechecked.

## Clean QA profile first-launch schema fix · 2026-12-15

- Fresh-profile UI verification exposed that `MainWindow.InitializeWorkspaceAsync()` read the saved window-size setting before creating the local SQLite schema. Existing profiles concealed the ordering bug.
- The Desktop now initializes `LocalStore` before its first setting read, and Smoke guards enforce that ordering.
- Isolated Release builds for Desktop and Smoke passed with 0 warnings/errors; Desktop Smoke passed. A fresh fixed candidate launched with `--guest-offline --qa-profile codex-overhaul-fixed-20261215` and reached Arsenal in guest mode without the prior missing-`settings`-table error.
- The test used its named QA profile. No credentials were entered and no production website, API, account, or default application profile was changed. GitHub Quality run #853 (`49486694212`) passed on source checkpoint `9716fda550da8bd5621c506a84faddbe87f369d1`: Windows Release, ServerChecks, Desktop Smoke, legal-gate verifier, Website/Control Center regressions, and PostgreSQL API/community authorization integration.
- Follow-up read-only UI acceptance on the fresh fixed QA window confirmed guest status, rendered Academy and Arsenal, and opened/closed the DNS tool help. Arsenal loaded without the earlier missing-`settings` SQLite error; help disclosed that the entered domain is sent to the Windows DNS resolver. Returned to Academy without submitting a challenge answer or changing account, favorites, or history. An older still-running QA package continues to show the historical schema error and is not the fixed candidate.
- This verifies clean-profile first launch only; broader release acceptance and the existing legal/security gates remain open.

## Guest navigation acceptance · 2026-12-15

- In the isolated clean-profile guest session, visually checked Overview, Nexus, Forum, News, and Academy. Overview showed local-only investigation widgets and explicit guest/session status. Nexus, Forum, and News each showed a clear account-required state with a Gateway action. Academy listed nine courses and its offline training challenges, marked progress as local while server progress is unavailable.
- No account was used, no form was submitted, and no server or production data was changed. This is a guest-route spot check at one window size, not full page, role, keyboard, DPI, or accessibility acceptance.
- GitHub Quality run #854 (`49487268513`) passed on documentation checkpoint `afe564867eb933b67036549c31f055afc3a08c77`, including Windows Release, ServerChecks, Desktop Smoke, legal-gate, website regressions, and PostgreSQL community authorization integration.

## Guest global-search spot check · 2026-12-15

- Opened global search from Academy, searched `OSINT`, and confirmed one local Academy result with its summary. The status explained that Forum, Nexus, and News require sign-in. Pressing Escape closed the search and returned focus to the Academy view.
- No account, query to the remote service, form submission, or persistent data change was involved. This validates one local query and close-key flow only; authenticated cross-module indexing and accessibility speech remain unverified.

## Guest global-search result navigation and CI · 2026-12-15

On the isolated guest QA build on the 24-inch secondary display, `OSINT` returned one Academy result, zero source errors, and a sign-in hint for Forum, Nexus, and News. Opening the result closed the dialog and kept the user in Academy. No account login, external search, or user data change occurred. GitHub Quality run #858 (`49488639330`) passed Windows Release/security/Smoke/legal-gate/Website regressions and PostgreSQL community authorization integration, including direct-message and closed-channel authorization checks. This is focused evidence only; full cross-role/page acceptance, Narrator speech, TPM hardware acceptance, legal approval, and final release gates remain open. No production state changed.

## Live release preflight recheck · 2026-12-15

A fresh read-only preflight passed all 17 nonlegal public routes, both health endpoints (`ready`), and exact API release catalog/Website manifest parity (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). `/terms/` and `/privacy/` still return HTTP 404 and are the only reported failures. No production services, files, release metadata, accounts, or user data changed. Keep unapproved legal drafts unpublished.

## Global search result-count clarity · 2026-12-15

Desktop global search now explicitly reports when more than the 60 displayed cards matched, so the total is not mistaken for the number of visible results. Added a Smoke guard for the truncation message and 60-card limit; local Smoke passed. The standard solution build encountered a file lock from the already-running QA Desktop process and was stopped by its retry limit without closing that process; an isolated Desktop Release build then passed with 0 warnings and 0 errors. No public Website/API source or production data changed.

## Global search opens the selected course · 2026-12-15

Academy results now pass the matched course ID to Academy and open the matching lesson view directly, with the same index fallback used for ID-less catalog entries. Added a Smoke regression guard for the ID handoff and direct course open. Isolated Smoke and Desktop Release build passed (0 warnings, 0 errors). Interactive confirmation is recorded below. Desktop/Smoke source only; no Website/API or production state changed.

## Interactive guest search-to-lesson confirmation · 2026-12-15

On the isolated guest QA window (1280×720), entered guest mode without credentials, opened global search, searched `OSINT Fundamentals`, and confirmed one Academy match with zero source errors. Selecting the result opened Academy; selecting `Начать урок` opened the matching `Основы OSINT` course lesson with its sections and knowledge-check question. This verifies the complete guest search → course → lesson route for one course. No sign-in, remote search, quiz answer, progress save, or production data change occurred. Broad cross-role and viewport acceptance, Narrator speech, TPM hardware, legal approval, and final release gates remain open.

## Portable Windows x64 candidate refreshed · 2026-12-15

Built the self-contained Windows x64 Desktop package from current source commit `2e7c07fdc89bf1477cc113a9fc688265201cb41d` at `artifacts/AstatRadon-0.5.0-global-search-course-20261215-win-x64.zip` (149,594,472 bytes; SHA-256 `3A4C772568F42435A700BCA311CB643BABAEF3CBFACBE4E194C0422B995BB3B0`). Archive verification found 821 entries, all 543 Desktop manifest paths present with matching hashes, zero PDB files, and the launcher present. Interactive launcher inspection was deferred because the physical display target could not be verified. The package remains a local candidate: no current-source paired Website candidate, signing, installation, or deployment is claimed. Legal publication and owner acceptance gates remain open; no production state changed.

## Current public release gate and route inventory · 2026-12-15

The read-only production preflight passed all 17 nonlegal routes, both ready health endpoints, and the exact API/Website Beta manifest match (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). `/terms/` and `/privacy/` remain the only preflight failures, each HTTP 404. The Community route inventory also passed: all 81 Community and 67 Program method/path routes map one-to-one to explicit authorization probes. No production state changed; route mapping is not a substitute for authorization integration tests.

## Latest read-only production recheck · 2026-12-15

`scripts/Test-PublicSiteRelease.ps1` again returned HTTP 200 for all 13 nonlegal pages, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`. Both health endpoints reported `ready`; the API catalog matched the Website manifest at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The only failures remain `/terms/` and `/privacy/` (HTTP 404). No production files or data changed; do not build or publish the paired release until approved legal copy is available.

## Guest Academy quiz boundary · 2026-12-15

- On the isolated `guest-global-search-qa-20261215` Desktop window, opened the `Основы OSINT` lesson and inspected the knowledge-check prompt. Selecting an answer in guest mode displays: “Войдите в подтверждённый аккаунт, чтобы проверить ответ и сохранить прогресс.” The `Сохранить прогресс` button remains disabled. This confirms that guest mode does not grade or persist lesson progress; authenticated Academy acceptance remains open. No account, lesson progress, local data, or production state was changed.

## GitHub Quality run #884 · 2026-12-15

- Run `49502894114` passed on commit `c001966079256729e411f5b6dff0b5b1d05b362e`: Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, public legal-gate verification, Website/Control Center regressions, API route inventory, comprehensive PostgreSQL Community API integration, and direct-message/closed-channel authorization.
- The legal-gate job passing means unapproved/missing Terms and Privacy pages remain enforced as a release block. This CI result does not authorize or perform a production release.

## GitHub Quality run #887 · 2026-12-15

- Run `49503594159` passed on commit `b5858b1b0f1fbdbfd442766c08264c0d635f82a3` (latest recorded HEAD): Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, public legal-gate verification, Website/Control Center regressions, API route inventory, comprehensive PostgreSQL Community API integration, and direct-message/closed-channel authorization.
- The legal-gate job continues to enforce missing/unapproved Terms and Privacy pages as a release block. This CI result does not approve or perform a production release.

## URLhaus IOC validation security probes · 2026-12-15

- Extended the PostgreSQL API integration suite to require HTTP 400 for loopback in ordinary and alternative numeric IPv4 forms, link-local cloud metadata, RFC1918 IPv4, IPv6 loopback/ULA, localhost and internal DNS names, `file:` URLs, credential-bearing authorities, and fragments. The checks run before any provider request and do not require or transmit a provider key. A local URI normalization probe confirmed .NET canonicalizes the tested legacy numeric loopback forms to `127.0.0.1` before the existing public-host filter evaluates them.
- GitHub Quality run #892 (`49504926745`) passed on source commit `53ffa55aab3d7f2b26ebb7e60c3c81fc90bf615e`: Windows Release/security/Smoke/site checks and the comprehensive isolated PostgreSQL API authorization suite.
- Source review also confirmed that Website JavaScript has no `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write`, `eval`, or `new Function` sinks. The API accepts bearer tokens in the Authorization header rather than authenticating cookies; the integration suite verifies cookie-only requests return 401 and foreign-origin requests receive no CORS grant. This is focused evidence for URL validation, XSS sink inventory, and browser request protections, not proof that every security threat category is closed. No production service or data changed.

## URLhaus global-address filter parity · 2026-12-15

- Replaced URLhaus's duplicated partial IP-range check with the same strict global-address policy used by RDAP. This closes an IPv6 gap where IPv4-compatible addresses such as `::8.8.8.8` could be treated as public despite lying outside IPv6 global-unicast space.
- Added the IPv4-compatible form to ServerChecks; current-source ServerChecks passed locally. GitHub Quality run #896 (`49506226363`) passed on source commit `582840bbfb1d9ff22ce869cac6f4b084969edda5`, including Release/security/Smoke/site checks and the comprehensive isolated PostgreSQL API suite. Three additional route-level IPv6 URLhaus probes were added in follow-up commit `4a555cb2a29ec7d3a4ca79d7a776d0ae11838181` and passed in GitHub Quality run #900 (`49507021803`).
- No production service or data changed. The wider security audit and overall release acceptance remain open.

## Support attachment input hardening coverage · 2026-12-15

- Extended the isolated PostgreSQL API suite for support attachments: a Windows path-like name must be reduced to `safe-name.txt`; CR/LF filename injection, non-UTF-8 binary content, and a 131,073-byte payload that exceeds the decoded 128 KiB limit must return HTTP 400. Existing round-trip, executable-extension, cross-account, ticket-binding, and stored-hash checks remain in the same suite.
- PowerShell syntax parsing passed locally. GitHub Quality run #904 (`49507931171`) passed on commit `8f25f20a95b4a4ad19930189daf814c7b2849f43`, including Windows Release/security/Smoke/site checks and the comprehensive isolated PostgreSQL API and authorization suites.
- No production service or data changed; broader security and cross-role acceptance remain open.

## Imported tool archive validation · 2026-12-15

- Hardened remote tool-package imports so the initial archive URL and every followed redirect must use HTTPS on port 443 and cannot contain user information. Redirects continue through the existing guarded connection path, which rejects non-public destination addresses.
- Added Smoke coverage for unsafe initial and redirected URLs, plus a highly compressible 1,000,001-character ZIP member that must be rejected by the archive compression-ratio limit. The current-source Desktop Smoke suite passed locally.
- GitHub Quality run #910 (`49510158941`) passed on commit `5b27e78d1899c20ed7f453d8363357e1d1a33a25`: Windows Release build, NuGet advisory check, ServerChecks, Desktop Smoke, public legal-gate verification, Website/Control Center regressions, API route inventory, comprehensive isolated PostgreSQL API integration, and direct-message/closed-channel authorization.
- No production service or data changed. Overall security review and product acceptance remain open.

## Forum bookmarks, reactions, and view totals · 2026-12-15

- Added account-private bookmarks and saved-topic filtering, unique-account topic view totals, and validated emoji reactions to PostgreSQL, the authenticated API, Website, and Desktop.
- Local Release build, Desktop Smoke, all Website/Control Center regressions, and the 84-route inventory passed. GitHub Quality run #916 (`49514779109`) passed the full PostgreSQL Community API integration and Windows Release/security/Smoke/Website checks for the updated source.
- No production service or user data changed. The `/terms/` and `/privacy/` publication gate and broad cross-role/manual acceptance remain open.

## Explicit no-store contract for personalized forum reads · 2026-12-15

- Added explicit `Cache-Control: no-store` headers to authenticated topic and post list handlers and assertions to the isolated PostgreSQL API integration suite. The shared middleware already applied `no-store` to every Bearer-authenticated request, so this is defense-in-depth and a route-level contract, not evidence that these responses were previously cacheable.
- Server build completed locally with zero warnings and errors; the integration test script passed PowerShell syntax parsing; both GitHub Quality runs for commit `2b6249c827dc0ac139307634767fb15240ebe2c3` passed Windows release/regression and PostgreSQL community integration.
- No production service or data changed. Broad acceptance and the existing legal/device/accessibility release gates remain open.

## Dispatch guest preview update · 2026-12-15

The Desktop Dispatch page now supports public guest previews through the existing bounded API route. Guests receive only announcement summaries; full bodies, read receipts, and archive access still require sign-in. Local Release build, Desktop Smoke, ServerChecks, and an isolated 1426×900 guest UI check passed. Portable candidate `artifacts/AstatRadon-0.5.0-dispatch-public-qa3-20261215-win-x64.zip` is 149,600,663 bytes (SHA-256 `4399ACA82D59FF0A838351129F37A482B800C5076CE5378C74F285E897DB3E3A`), with all 543 manifest hashes verified. GitHub Quality run #940 passed for the product change and #942 passed for the updated acceptance record. This does not authorize or perform a production Website/API release; the Terms/Privacy gate and broad acceptance remain open.

## Current-HEAD package refresh · 2026-12-15

Rebuilt from HEAD `4b700baf39603b4b589d4956409068a8122398f7`. The portable candidate is `artifacts/AstatRadon-0.5.0-qa415-20261215-win-x64.zip` (149,600,655 bytes; SHA-256 `83499DC40DE0D3EB92AA30EF8F19D2F5B4F556BACFDC2A5F785A7DCAC89D3439`). All 543 manifest hashes match, no PDB files are present, and Startup `--inspect` exits 0. GitHub Quality run #946 passed on the documentation commit; no product source or production state changed.

## Read-only production preflight refresh · 2026-12-15

- The latest public preflight returned HTTP 200 for all 13 nonlegal website routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; both health checks reported `ready`. The API catalog still exactly matches the Website manifest at 149,011,451 bytes and SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`.
- `/terms/` and `/privacy/` both still return HTTP 404. These are the only reported failures and keep the paired production release blocked. No deployment, service, account, database, release metadata, or user content was changed.

## Control Center accessible action dialogs · 2026-12-15

- Replaced blocking browser password and text prompts in administrative account deletion, password reset, incident resolution, community reports, and message deletion with accessible modal forms. Password fields clear on close; account deletion still requires exact username confirmation and fresh password proof. Reason fields enforce server-aligned 3–500 character bounds.
- The helper, page, stylesheet, script, and compressed Website/API static assets are mirrored. Added focused runtime and source-parity coverage; updated reauthentication and cache-key regressions.
- All 50 Website regression scripts and all 10 site tool checks passed locally; JavaScript syntax, compressed asset parity, source/API mirror parity, and `git diff --check` passed. GitHub Quality run #970 (`49548705162`) passed both Windows Release/security/Smoke/Website regression and PostgreSQL community authorization integration for commit `59b961faa59d6d52a4acff2a47ba24f2de761ece`.
- The follow-up replaces the remaining Control Center native confirmation dialogs with the same accessible modal pattern. All 50 Website regression scripts and all 10 site tool checks pass locally; CI run #972 (`49549751330`) passed both Windows Release/security/Smoke/Website regression and PostgreSQL community authorization integration for commit `48c8087e7d21d2caa3a9058d1f9256adeae36471`. No native `prompt()` or `confirm()` calls remain in the Control Center client.
- A keyboard regression review also found that Enter in a modal form could invoke native form submission. The form now prevents navigation and performs the same bounds validation and close/cleanup flow; the focused runtime test covers invalid submission and Enter. The same form submission handler now combines validation and prevention without duplicate listeners. Local checks pass; CI is pending for this final small update. Broader accessibility acceptance and the legal release block remain open. No production state changed.

## Workspace public profile preview · 2026-12-15

- Replaced the blocking browser alert shown when a Workspace user clicks a community author with a native modal dialog. The preview has a programmatic heading, localized role label, readable profile fields, text-only untrusted biography, keyboard focus, Escape/close behavior, and cleanup when dismissed.
- Added runtime coverage for the accessible name, localized role, literal rendering of HTML-like biography text, focus, and modal cleanup. Website and API-served Workspace source, HTML, and styles are synchronized. All 51 Website regressions and all 10 site tool checks pass locally, as do syntax and asset-parity checks; CI for this change is pending.
- GitHub Quality run #976 (`49551313069`) passed both Windows Release/security/Smoke/Website regression and PostgreSQL community authorization integration for commit `a476854820d3c99a04c51b2b6adfbeefd2d1e188`; that run predates this Workspace change. No production state changed.

## Investigation dialog and error accessibility · 2026-12-15

- Replaced the local intelligence map's native confirmations for entity deletion, map import replacement, and clearing all local entities/links with accessible cancellable dialogs. The explanation names the affected data, explains replacement/deletion, and gives focus to the safe cancel action first; Escape resolves as cancellation.
- Removed the native browser alert fallback for local investigation-tool errors. If the shared toast is unavailable, the error is displayed as temporary text with `role="alert"`.
- Added behavioral coverage for confirmation, cancellation/Escape cleanup, accessible labels, and safe first focus; added guards against native browser dialogs. All 52 Website regressions and all 10 site tool checks pass locally, as do syntax and diff checks. GitHub Quality run #980 (`49553185040`) passed both Windows Release/security/Smoke/Website regression and PostgreSQL community authorization integration for commit `0397e505b26c04b06e9e30893c60e0bb2685755c`. No production state changed.

## Arsenal tool help accessibility · 2026-12-15

- Added accessible title and purpose descriptions to the Arsenal tool help dialog, moved keyboard focus into the dialog on open, and retained safe text-only rendering for catalog content.
- Updated and synchronized Website/API Workspace script copies and cache keys. Added runtime checks for unique accessible IDs, literal untrusted text, focus, and modal cleanup.
- All 53 Website regression scripts and all 10 site tool checks pass locally; JavaScript syntax, source/API mirror parity, and `git diff --check` pass. GitHub Quality run #984 (`49554920275`) passed the Arsenal help change, and run #986 (`49555488571`) passed Windows Release/security/Smoke/Website regression and PostgreSQL community authorization integration for the keyboard-accessible Nexus author control. No production state changed.
- Follow-up keyboard audit changed the clickable Nexus author name from a mouse-only text element to a named `button`, with matching styling and source/API parity assertions. The complete 53 Website and 10 site-tool suites pass after this addition; CI is pending for both pushed commits. No production state changed.

## Desktop release page guest check · 2026-12-15

- In a separate guest-only QA profile on the current-source Windows Release build, opened Updates and refreshed the release catalog. The page stayed open and showed API/Website catalog parity for public Beta 0.5.0 (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). With Stable selected, download controls remained unavailable because the package is Beta. No package was downloaded or installed.
- The run recorded each stage through API catalog loading, HTTPS manifest validation, and release-card construction. Release build completed with zero warnings/errors. An earlier QA process had two Windows Application Error records while switching to Updates; the issue did not reproduce in this fresh isolated build, so this check does not claim a root-cause fix. No account, release metadata, Website/API production files, or user data changed.
- Terms/Privacy publication, code signing, broad role/device/accessibility acceptance, independent MFA key recovery, and owner release acceptance remain open.

## Authenticated Desktop smoke check · 2026-12-15

- Using the user-designated test account in the isolated QA profile, Desktop sign-in against `https://astatradon.online/` succeeded and the Workspace showed an active server session and the account's Administrator role. The role-gated administration navigation appeared. No user directory, moderation records, or audit entries were opened; no content, settings, or account permissions were changed.
- Signed out through the account menu after the check. The app returned to ASTAT Gateway. The test confirms the basic password sign-in/session/logout path for this account only; it is not acceptance of registration, email verification, password recovery, MFA, ordinary Member permissions, or all administrative operations.
- No production release, database migration, or user content change occurred. Broad role/page acceptance, legal approval, key recovery, and owner release acceptance remain open.

## Authenticated Website smoke check · 2026-12-15

- The user-designated test account signed in to the official Website Community using the shared account API. The page showed an active session for the Administrator role and rendered the community navigation. No channel, direct conversation, user directory, or message content was opened; nothing was posted or changed.
- Used the Website's sign-out action; it confirmed that the server session was revoked and returned to the login form. This verifies the basic Website password sign-in/session/logout path only, not MFA or community write permissions.
- No production release, database migration, or user content change occurred. Broad role/page acceptance, legal approval, key recovery, and owner release acceptance remain open.

## Isolated guest cross-page acceptance · 2026-12-15

- In the separate `codex-release-diagnostics-20261215` QA profile, navigated through Arsenal, its DNS tool-help dialog, Investigations, Nexus, Forum, News, and Academy. Arsenal showed operation type and DNS data-disclosure guidance; Investigations showed the local-storage and Windows-profile encryption notice; Nexus and Forum displayed the account-required gate; Academy listed all nine lessons and the isolated CTF lab.
- Entered the first embedded CTF answer only in this disposable local QA profile. The app correctly required a confirmed account for server verification/XP, did not award progress, and the answer field was cleared. No forum/news content, personal records, or administrative data were opened; no external lookup, account change, or post was made.
- Closed the isolated Desktop QA window after the check. This remains a focused guest sample at the current display size; full authenticated role/page, DPI, Narrator, hardware, and production acceptance remain open.

## Desktop Dispatch loading and navigation safety · 2026-12-15

- Added an accessible Russian loading card to Dispatch while public or authenticated news is fetched. The page now checks the active render generation after the request and ignores late results/errors after navigation, preventing stale news content from being appended to another page.
- Updated Desktop Smoke coverage for the guarded route and loading state. `dotnet build src/AstatRadon.Desktop/AstatRadon.Desktop.csproj -c Release --no-restore` passed with 0 warnings and 0 errors; `dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj -c Release --no-restore` passed all checks. No Website/API production files, server state, or user data changed.
- GitHub Quality run #999 (`49563554458`) passed Windows Release/security/Smoke/Website regressions and PostgreSQL community authorization integration for commit `e49e0df5147f19d665644a0d51f4dc32c8521f48`.

## Desktop Dispatch package candidate · 2026-12-15

- Built a fresh portable Windows x64 candidate from `e49e0df`: `artifacts/AstatRadon-0.5.0-e49e0df-win-x64.zip` (149,600,866 bytes; SHA-256 `0A0E242351E2DE54111D79EB12D5531A5C2C6DFB405BF4FC894E8494F6088952`). All 543 Desktop manifest hashes match; the archive has 818 file entries and contains no PDB files.
- Extracted the archive to a separate disposable QA directory and ran `AstatRadon.exe --inspect`; it exited 0, reported package dependencies present, and reached the public HTTPS `/health` endpoint. The active application/profile was not used. No account data, production content, service, or release catalog changed.
- This is a local Beta candidate only. It has not been installed over the current app or published. The Website remains unpaired until approved Terms and Privacy pages are available.

## Website Dispatch read-state and loading safety · 2026-12-15

- Fixed the Website Workspace preload so signing in fetches news without marking it read. Opening Dispatch is the only action that records read receipts. Dispatch now shows an accessible loading/error state, ignores stale responses, and clears cached news when the session ends. The source and API-served copies are synchronized.
- Added regressions for preload/read-receipt behavior, stale responses, accessible loading/errors, and clearing on expired/revoked sessions. All 64 Website and Control Center regression scripts passed; JavaScript syntax and Website/API source parity checks passed.
- GitHub Quality run #1003 (`49568682154`) passed Windows Release, NuGet advisory, ServerChecks, Desktop Smoke, legal-gate verification, all Website/Control Center regressions, and isolated PostgreSQL authorization integration for commit `443e30b5fafe6078981ad09ed926249bf1a1f702`.
- A fresh read-only live preflight still passes the 13 nonlegal routes, both health checks (`ready`), and API/Website release-manifest parity. It reports only `/terms/` and `/privacy/` as HTTP 404. The public Workspace script remains the older deployed build and does not contain this fix; the candidate builder refuses publication without approved legal pages. No production files or data were changed.
- No production files, database state, user content, or release catalog were changed. This fix is source-only and requires the normal review, approved legal pages, and owner release acceptance before production publication.

## Historical seasonal achievement eligibility · 2026-12-15

- Fixed award evaluation for `winter_learner` and `launch_cohort`: claims now depend on the verified course completion timestamp or account cohort metadata, not on the date the user later opens the achievement page. This preserves deadlines on the underlying qualifying event while allowing eligible users to claim afterward.
- Added a ServerChecks regression guard for both historical eligibility rules. The full current-source ServerChecks run exited 0; it reported 64 complete, uniquely keyed achievements with Russian display translations and passed the new post-window claimability guard.
- This changes API source only. The production website/API package was not published; existing site release gates (approved Terms and Privacy pages and owner release acceptance) remain in effect. No production service or data changed.
