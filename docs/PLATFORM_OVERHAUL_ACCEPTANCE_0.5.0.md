# AstatRadon 0.5.0 specification acceptance matrix

Updated: 2026-12-14
Source of requirements: the user-provided 31-section `ASTATRADON — GLOBAL DEVELOPMENT TASK`, Version 0.5.0 — Platform Overhaul.

This matrix prevents implementation notes or narrow tests from being mistaken for full acceptance. “Implemented” means the feature exists in the source; it does not imply every role, screen size, device, and production path has been accepted. The overall objective remains open.

| # | Requirement area | Current assessment | Evidence and remaining acceptance |
|---:|---|---|---|
| 1 | Global objective and working rules | Active | `DEVELOPMENT_GOAL.md`; preserve data, keep the production release gated, and continue until all gates close. |
| 2 | Initial architecture and feature audit | Substantially complete; ongoing | Solution structure, current CI, and `docs/PLATFORM_OVERHAUL_0.5.0.md`; the cross-surface security and parity audit remains active. |
| 3 | Full Desktop redesign | Implemented; acceptance incomplete | Desktop implementation and visual records in `docs/PLATFORM_OVERHAUL_0.5.0.md`; Narrator speech and broader DPI/resize acceptance remain open. |
| 4 | Grouped navigation | Implemented | Desktop navigation taxonomy is recorded in the platform log; guest navigation and keyboard focus have focused UI evidence. |
| 5 | Desktop authentication | Implemented; acceptance incomplete | Gateway login, registration, recovery, accessible labels, keyboard path, and a QA sign-in are recorded in `DEVELOPMENT_GOAL.md`; current account-flow coverage is not a full acceptance of every failure/recovery state. |
| 6 | ASTAT Device Trust | Implemented; hardware acceptance blocked | Server checks and integration cover challenges, IP validation, enrollment, and revocation. This Windows host reports no TPM; TPM-backed runtime and trusted-device behavior on capable hardware remain unverified. |
| 7 | Workspace dashboard | Implemented; broader acceptance incomplete | Dashboard widgets and their local/remote data boundaries are recorded in the platform log; complete role and viewport coverage remains open. |
| 8 | Arsenal | Implemented; external integrations are explicitly gated | Catalog/dispatcher one-to-one Smoke check passed locally and in GitHub CI; local text-analysis UI spot check returned the expected counts. Threat-feed providers still require their configured credentials and must not fabricate results. |
| 9 | Investigations | Implemented; focused guest acceptance passed | Cases, notes, relationships, event history, entities, and evidence are recorded in the platform log; guest view and local-only disclosure were inspected. Full authenticated and recovery-flow acceptance remains open. |
| 10 | Nexus messenger | Implemented; broad acceptance remains open | Direct messages and closed-channel authorization have integration evidence; the comprehensive route and database suites are recorded in the goal log. |
| 11 | Forum | Implemented; broad acceptance remains open | Forum routes and UI are included in Community API/PostgreSQL and Website regression coverage; full user-flow acceptance remains part of the cross-role audit. |
| 12 | Dispatch/news | Implemented; broad acceptance remains open | API, Website, and Desktop news paths are included in implementation and route-authorization evidence; full role/page acceptance remains open. |
| 13 | Identity/profiles, avatars, banners | Implemented; acceptance incomplete | Profile privacy and image validation have server/integration evidence; profile UI and upload paths still require complete role and accessibility acceptance. |
| 14 | Academy and CTF | Implemented; broad acceptance remains open | Nine-course catalog, local course progress, CTF challenges, and XP paths have implementation/integration records; no destructive test used production data. |
| 15 | At least 60 achievements | Verified | Current ServerChecks reports 64 unique definitions with metadata and Russian titles; API catalog and award paths are implemented. |
| 16 | ASTAT Rank progression | Implemented; broad acceptance remains open | Rank/XP calculation and progression history have server checks and PostgreSQL integration evidence. |
| 17 | Expanded roles and permissions | Implemented; source and route audit ongoing | Role hierarchy, custom role definitions, assignment restrictions, and audit history are implemented; route inventories and escalation/denial integration probes pass. Continue reviewing cross-account ownership and production identity recovery. |
| 18 | Moderation center | Implemented; broad acceptance remains open | Queue, permissions, account actions, and audit paths are covered by server checks and authorization integration; complete role/page acceptance remains open. |
| 19 | Support | Implemented; broad acceptance remains open | Ticket ownership, messages, attachments, assignment, and rating paths have PostgreSQL/API tests; broader UI acceptance remains open. |
| 20 | Releases and update checks | Implemented; paired release unpublished | Current-source Windows x64 candidate has verified archive hashes and `--inspect` evidence; the live API/Website still publish the previous matched Beta package until release gates and owner acceptance close. |
| 21 | Plans | Honest no-payment state implemented | UI explains that the API has no connected plan catalog or payment processing; prices and nonfunctional payment controls are not fabricated. |
| 22 | Settings | Implemented; acceptance incomplete | Settings, local key storage, privacy boundaries, and guest capability gates are recorded; cross-role and alternate-DPI acceptance remains open. |
| 23 | Russian localization | Substantially implemented; audit incomplete | Russian copy and localization regressions exist across Desktop, Website, and Control Center; a complete text review across every route/state remains open. |
| 24 | Remove unnecessary public development/recovery disclosures | Verified for current public text | `tests/Website/test-public-development-disclosure.cjs` scans Website source, the preserved deployment snapshot when present in the checkout, public release materials, and Desktop public-facing text. The focused local run passes across 433 files. A read-only live `/api/releases` check returned only product-facing notes for 0.5.0 and 0.4.83. Required licenses, attribution, Git history, and internal recovery documentation remain preserved. Re-run the check when public copy changes. |
| 25 | Server architecture and synchronization | Implemented; end-to-end parity audit ongoing | PostgreSQL-backed Community features, manifests, migrations, and API/Website synchronization have integration and live preflight evidence; complete Desktop/Web feature and role parity remains open. |
| 26 | Information security | Implemented controls; comprehensive audit ongoing | SQL parameterization, auth/role/ownership probes, image limits, SSRF/release URL policy, security headers, TLS policy, and dependency checks have evidence; no claim is made that every threat category is closed. |
| 27 | Performance | Partially verified | Request limits, paging, indexes, cancellation, local processing, and responsive rendering exist; full startup, memory, CPU, long-list, and network profiling remains open. |
| 28 | Testing | Broad automated coverage; full acceptance incomplete | Release build, ServerChecks, Desktop Smoke, Website regressions, and PostgreSQL community integration have passed current CI. TPM runtime, spoken Narrator, and some manual user/viewport flows remain unverified. |
| 29 | Build and release preparation | Candidate preparation complete; release gates open | Portable Windows x64 candidate and integrity verification are recorded in `DEVELOPMENT_GOAL.md`; paired current-source release, signing/installer availability, final changelog/rollback review, and owner release acceptance remain open. |
| 30 | Completion criteria | Not yet met | This matrix records explicit open gates: TPM-capable hardware, independent recovery of the production MFA encryption key, spoken Narrator confirmation, approved Terms/Privacy publication, exhaustive acceptance, and final owner approval. |
| 31 | Final report | Deferred until acceptance is truly complete | Do not issue a completion report until the release is paired, all gates have evidence, and no required work remains. |

## Current release blockers

- Approved Terms and Privacy copy must be supplied/approved before publication; the live `/terms/` and `/privacy/` routes currently return 404.
- TPM-backed runtime acceptance requires a TPM-ready Windows device; this workstation has no TPM.
- Production MFA key recovery must be demonstrated independently of the original Windows profile.
- Narrator speech must be independently heard and confirmed; UI Automation names/focus alone are insufficient evidence.
- Final owner release acceptance is required before publishing the paired candidate or changing production API/release state.

## Latest focused check

On 2026-12-15 the current isolated Desktop QA package was observed on the secondary display at 1906×1033 (screenshot origin X=1927), occupying the full 24-inch display. A narrow, 519-pixel window visible at the same time belongs to a separate older `monitor-qa-20261214` process overlaid on the right; it is not the current package and is not evidence that the current minimum-width behavior regressed. No UI input or account action was made.

The read-only public preflight on 2026-12-15 returned HTTP 200 for all 13 nonlegal website routes, `/health`, `/api/health`, `/api/releases`, and `/download/release.json`; both health endpoints report `ready`, and the API catalog still matches the Website manifest at 149,011,451 bytes with SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`. The only failures were `/terms/` and `/privacy/` (HTTP 404). No production files or data changed. Approved legal copy is still required before those routes or the paired release can be published.

On 2026-12-15 the public-disclosure regression was extended to include `sites/astatradon/dist` when that preserved deployment snapshot is available, plus `website` release materials. A contextual search across those public surfaces returned no prohibited development or recovery disclosures. The live `/api/releases` endpoint was checked read-only and currently contains two product-facing release notes. The focused local regression passes across 433 public text files; CI worktrees that do not contain the local-only `dist` snapshot skip only that optional directory while still scanning the committed Website and release sources. No product files, production content, service, or user data changed.

On 2026-12-14 the isolated guest Desktop package was inspected on the additional display. Navigation into Arsenal worked, and local text analysis of `alpha beta alpha` returned 16 code points, 3 words, and frequencies `alpha: 2`, `beta: 1`. The transient input was cleared. No account login, external lookup, production API, or server/database write occurred. Both GitHub Quality runs for HEAD `6ce53954a50557952300df1a27832c07a5991627` passed Windows release/regression and PostgreSQL community authorization jobs. This focused check does not close the open criteria above.
