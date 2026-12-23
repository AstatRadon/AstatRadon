## ASTAT BLACK OPS — Target Matrix independent entity review · 2026-12-23

Added a member-scoped, one-time review route for Target Matrix entities, gated by the separate `ReviewMatrix` account capability. A different operation member can accept or reject a pending entity with an 8–1000 character reason; authors cannot review their own entries, closed operations reject review, completed reviews cannot be overwritten, and the decision/reason/reviewer/time are returned separately from the author's original fact/hypothesis/lead classification. The write and append-only operation audit event commit transactionally. Desktop exposes the review action and distinguishes pending, accepted, and rejected states without changing the author's classification. Added an additive PostgreSQL state constraint and operation-scoped route probes. Release solution build passed with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 78 Website regressions passed; route inventory (86 Community / 128 Program), API integration-script syntax and git diff --check passed. GitHub Quality [#1369](https://github.com/AstatRadon/AstatRadon/actions/runs/51250941714) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including self-review denial, independent approval persistence, repeat-review denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-target-matrix-review-20261223-r1-win-x64.zip` (149,718,408 bytes; SHA-256 `4F6BC27E2980D9DBEAA6BDAC0393C20370D88A11D6F85D9332DCF6D84385FD0C`; 821 entries, launcher and startup manifest present, no PDB). Website live publication remains gated by unapproved Terms/Privacy; no gate was bypassed. Production is unchanged.

## ASTAT BLACK OPS — Vulnerability-triage workflow template · 2026-12-23

Added the second reusable Operation Workflow sequence, `vulnerability_triage_v1`. A lead can create five server-side tasks in order: verify operation scope and asset; record exact CPE/version provenance; check CVE applicability conditions; record CVSS/CISA KEV/FIRST EPSS context with their limits; and conduct an independent review. The API creates tasks, prerequisite edges, and audit entries transactionally, and rejects unknown templates, non-leads, and closed operations. Desktop exposes the action. RU/EN BLACK OPS docs and public pages describe both templates and state that no vulnerability presence is automatically confirmed and no exploit is run. Local Release solution build succeeded with 0 warnings/errors; ServerChecks and Desktop Smoke passed; all 78 Website regressions passed; route inventory (86 Community / 127 Program), PowerShell parse, and diff checks passed. GitHub Quality [#1366](https://github.com/AstatRadon/AstatRadon/actions/runs/51248535012) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including the new five-task dependency and audit assertions. Portable x64 archive $archive (149717342 bytes, SHA-256 $h, 821 entries, launcher and startup manifest present, no PDB). Website live publication remains blocked by the current Terms/Privacy legal approval gate; no gate was bypassed. Production remains unchanged.

# Implementation status — English

## ASTAT BLACK OPS — Explicit task-list membership denial — 2026-12-23

GitHub Quality #1362/#1363 revealed that an authenticated specialist without membership in an operation could call its task-list route and receive HTTP 200 with an empty collection. Added an explicit membership check returning 403, consistent with the other operation-scoped collections, and a ServerChecks source guard. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website/site-tool checks, API route inventory (86 Community/127 Program), and diff checks passed. GitHub Quality [#1364](https://github.com/AstatRadon/AstatRadon/actions/runs/51245351958) passed Windows Release/security/Smoke/legal/Website checks and complete PostgreSQL integration, including the expanded cross-operation read matrix. No production service or data changed.

## ASTAT BLACK OPS — Cross-operation read isolation checks — 2026-12-23

Added negative object-level read probes for foreign material comments, custody history, and encrypted attachment bytes. The test caller belongs to both operations, isolating the check to resource-to-operation binding. PowerShell syntax and diff checks pass. PostgreSQL integration is not locally available in this checkout, so these assertions still require the GitHub Quality integration job before they can be marked passed. Production remains unchanged.

Added nine additional membership-denial probes across the operation-scoped collection reads using a valid specialist assigned only to the other test operation. These assertions are added but not runtime-verified because no isolated PostgreSQL test environment or GitHub Actions run is available yet.

Verification: the full Release solution build succeeded with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website/site-tool checks, API route inventory (86 Community/127 Program), PowerShell syntax, and diff checks passed. The PostgreSQL integration suite was not run locally, and GitHub reports no workflow run/status checks for the last two commits. No production service or live site changed.

## ASTAT BLACK OPS — Owner access management in Desktop · 2026-12-22

The native Desktop now has an Owner-only BLACK OPS membership view backed by the existing server endpoints. It supports account search, server-backed access/MFA display, reasoned grant or revocation with password and MFA step-up, session revocation reporting, and per-account access history. Membership is separate from the account administration role, and non-Owner navigation fails closed. This screen does not imply the closed operation workspace or its modules are complete.

The Release solution build, Desktop Smoke, and ServerChecks passed with zero build warnings/errors. PostgreSQL positive-path integration was not run because no isolated local PostgreSQL test service or data directory is present in this checkout. No database migration or production deployment occurred.

The source-only Russian and English public pages now describe the same partial state. All 65 Website regression checks passed. The published site was not changed because its existing legal route gate remains in force.

## ASTAT BLACK OPS public information · 2026-12-22

Prepared English and Russian documentation, a complete 25-module public catalogue with current status labels, a bilingual `/black-ops/` source page, and a homepage entry with description, Open Graph, and Schema.org metadata. Added public sitemap and robots files. Local public-page regression is in progress. Existing `sites/astatradon/dist` remains untouched. The live site has not been changed by this source-only work.

Not implemented: the private BLACK OPS role and API, operation model, rooms, scope approval, and the 25 new modules. Existing local investigations, Evidence Vault, public DNS/RDAP, NVD/KEV, and learning capabilities are described only as separate building blocks.

## Desktop administration user directory · 2026-12-22

The native Desktop admin search sends server-side state and dynamic role filters, sort field/direction, page, and page size. It reads authoritative totals, displays a compact five-column table, and keeps account detail and moderation actions.

Verification: Release solution build, Desktop Smoke, and ServerChecks passed. GitHub Actions run 51009724281 passed Windows Release/regression checks and PostgreSQL community authorization integration. The x64 portable archive `artifacts/AstatRadon-0.5.0-admin-users-r2-20261222-win-x64.zip` contains 818 files, no PDB files, size 149,633,576 bytes, SHA-256 `E15CE4E978E29375C6741EFC9D168852823B1D64C3525E5D172F6494F09D58FA`.

See the [Russian implementation status](IMPLEMENTATION_STATUS.md).

## ASTAT BLACK OPS — Public information stage · 2026-12-22

Prepared Russian and English public documentation and the `/black-ops/` source page. The catalog lists all 25 modules and distinguishes partial existing foundations from planned BLACK OPS functions. The homepage now links to the experiment; page metadata, Schema.org, sitemap.xml, and robots.txt were updated. Public materials contain no closed investigations and do not claim the protected role or tools are available. Official Support is listed as the contact route.

Verification: all 75 Website/tool checks in the current worktree passed, including the new BLACK OPS public source test, localization, and legal-route gate. `git diff --check` passed. Browser visual review and real public-safe screenshots remain incomplete. The site has not been published: the existing release candidate gate reports that Terms and registration version are still unapproved. Do not bypass the gate; publish only after the approved release flow passes. Closed-subdivision implementation has not started before the public stage is complete.

The public announcement now has separate Russian and English source pages with Article metadata and sitemap entries; the focused BLACK OPS test verifies both. Live deployment remains behind the existing unapproved Terms/Privacy legal gate.


#### Follow-up · 2026-12-22

Added standalone RU/EN announcement pages, Article metadata, and sitemap entries; the BLACK OPS regression test covers them. Commit c90c7c6 was pushed to GitHub; Actions run #1177 passed Windows Release, ServerChecks, Desktop Smoke, Website regressions, and PostgreSQL integration. Visual review and public-safe screenshots are still outstanding. The live site currently returns 404 for all four BLACK OPS and announcement routes. Publication remains gated because Terms/Privacy are marked unapproved. The gate must not be bypassed.
Visual preview of both BLACK OPS pages and announcement pages found and helped fix a broken CSS path on the English announcement. Regression checks now validate the RU/EN CSS paths; all 75 local Website/tool checks passed after the fix. Narrow mobile layout and screen-reader testing remain outstanding.

GitHub Actions run #1179 for commit `2b7b2ea` passed: Windows Release, ServerChecks, Desktop Smoke, public legal release gate, Website/Control Center regressions, and PostgreSQL community authorization integration. The production site was not deployed.

The public GitHub API now confirms the requested repository description and all ten topics: cybersecurity, digital-forensics, ethical-hacking, incident-response, investigation-platform, osint, red-team, security-research, threat-intelligence, and windows. The earlier note saying repository metadata could not be updated is obsolete. This metadata verification does not clear the website publication gate; Terms/Privacy still need owner approval.

Added a dedicated mobile slogan layout to the Russian and English source pages. The narrow headless preview showed the shorter lines fitting, and the focused BLACK OPS public regression passed for both languages. Full device CSS viewport, keyboard, and screen-reader review remains open.

Captured safe Russian and English screenshots of the public page from the local source and added them to both READMEs under `docs/assets/black-ops-hero-ru.png` and `black-ops-hero-en.png`. The images contain no signed-in, personal, or restricted information. These are source-page captures; the production URL remains unpublished.

## BLACK OPS — protected membership foundation · 2026-12-22

Added separate PostgreSQL current-membership state and append-only grant/revocation history. This does not replace an account's single administrative role. Owner-only APIs require the configured Owner identity, enrolled Owner MFA, password plus TOTP/single-use recovery proof, and a mandatory reason. Granting access requires enrolled member MFA. Reads are protected; an actual membership change revokes the target's active sessions. Runtime authorization fails closed for disabled membership/MFA or blocked, unconfirmed, or deleted accounts.

Verification: Server and ServerChecks Release builds completed with zero warnings/errors; ServerChecks passed. Route inventory passed for 86 Community and 83 Program routes; both modified PowerShell integration scripts parsed successfully; BLACK OPS public regression and `git diff --check` passed. Positive PostgreSQL grant/revoke scenarios were not run and the migration was not applied to a database. The native Desktop tab/access-management UI and protected workspace/module routes remain unimplemented. This foundation is not a completed BLACK OPS role and has not been deployed to production.
# ASTAT BLACK OPS — Operation-scoped domain RDAP · 2026-12-22

Network Recon adds passive domain RDAP to the active-operation Desktop workspace. Server authorization requires the distinct `UseTools` capability, current operation membership, active status, and an exact whole-item case-insensitive scope match before any IANA/registry request. The bounded response excludes contact data and vCard, returns source/time, and writes the query to operation audit. The UI notes that registration records do not identify an operator. RU/EN public module descriptions, the Russian homepage, and both README descriptions now match the implemented subset.

Local verification passed: Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, all 65 Website tests, API integration script syntax, and 86 Community / 108 Program route inventory. GitHub Quality run [#1244](https://github.com/AstatRadon/AstatRadon/actions/runs/51099098414) passed Windows Release checks and PostgreSQL integration, including the out-of-scope RDAP denial (403) and contact-redaction probe. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-netrecon-rdap-20261222-r1-win-x64.zip` is 149,682,436 bytes, SHA-256 `4F7CBC340D4728D864F93450B8D210AE0629BE7574EB796FD034B5798E2D8DE2` (821 entries, 543 Desktop files, launcher and manifest present, no PDBs). Production remains unchanged.

## ASTAT BLACK OPS — Operation-scoped RIPEstat · 2026-12-22

Network Recon adds passive route context for public IP addresses exactly listed in an active operation scope. Server authorization requires `UseTools`, operation membership, active status, and exact scope matching before RIPEstat is contacted. Results return public prefixes and announcing ASNs and are audited with source/time. The UI states that route data is not geolocation or attribution. Active probing remains unavailable.

Local verification passed: Release solution build (0 warnings/errors), ServerChecks, Desktop Smoke, all 65 Website tests, API integration script syntax, and 86 Community / 109 Program route inventory. GitHub Quality run [#1246](https://github.com/AstatRadon/AstatRadon/actions/runs/51102441085) passed Windows Release checks and PostgreSQL integration. The out-of-scope RIPEstat denial probe returned 403 before contacting the provider. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-netrecon-ripe-20261222-r1-win-x64.zip`: 149,683,099 bytes, SHA-256 `A40E1831B3CA6AB84628122FAA1C425409DBFD5F7593ACC7CFC0E13810689C5C` (821 entries, 543 Desktop files, launcher and manifest, no PDBs). Production remains unchanged.
