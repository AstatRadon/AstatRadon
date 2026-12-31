## ASTAT BLACK OPS — Operation Workflow public documentation

RU/EN website and documentation describe custom workflows, visual editing, local drafts and graph limits. Production publication remains separate.

# Implementation status — English

## ASTAT BLACK OPS — Immutable operation audit · 2026-12-23

Full PostgreSQL API integration passed, including preservation after all three blocked writes and the existing permission-revocation race, IDOR, MFA, and role scenarios. Release solution build passed with 0 warnings/errors; ServerChecks and Desktop Smoke passed; PowerShell syntax and diff checks passed. All 66 Website regression scripts now pass. The public changelog history was cleaned of temporary build and deployment metadata while retaining user-facing descriptions. Portable x64 archive artifacts/AstatRadon-0.5.0-blackops-audit-immutable-20261223-r2-win-x64.zip: 150,987,551 bytes, SHA-256 15282C1FC1C9DFD11DB4CEC5DC245CE42D8C00F0654FD2C55EA1FCBCECAA89C3, 825 entries, launcher and files.tsv manifest present, no PDB; launcher --inspect passed. Triggers block ordinary writes under the application database role, but a database owner/superuser can change schema or disable them. Production API and hosted Website were not changed.

## ASTAT BLACK OPS — Scope-bound PTR reverse DNS · 2026-12-23

Network Recon adds passive PTR lookup for an exact public IP in an active operation's declared scope. The server requires current operation membership and `UseTools`, constructs IPv4/IPv6 reverse DNS names, uses bounded DNS-over-HTTPS responses, caps returned records, and audits successful lookups. Desktop states that PTR is a DNS association and not proof of ownership, service availability, or attribution. Added route, client/UI, reverse-name, and out-of-scope integration checks, plus RU/EN README and public module source updates. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 133 Program), API integration-script syntax, and diff checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-ptr-20261223-r1-win-x64.zip`: 149724087 bytes, SHA-256 `83098EA31B0578624E612F2E841ECE77B1ED0102CC70DA1DCAB2A865EB4D388C` (821 entries, one launcher, startup manifest present, no PDB). GitHub Quality [#1383](https://github.com/AstatRadon/AstatRadon/actions/runs/51264809874) passed both Windows release/regression and PostgreSQL integration jobs. Public site source is updated; production and hosted website remain unchanged.

## ASTAT BLACK OPS — Black Vault declared digest binding · 2026-12-23

Black Vault now binds a material's optional declared SHA-256 to its attachment. The atomic server insert requires `item.sha256` to be null or equal the server-computed attachment digest. A mismatch returns HTTP 409 before ciphertext, custody, or operation audit rows are written. PostgreSQL integration coverage submits a material with a known digest, confirms a mismatching attachment leaves file and custody tables unchanged, then confirms the matching attachment succeeds. Release build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 78 Website/site-tool regressions, API route inventory (86 Community / 133 Program), PowerShell syntax, and public disclosure checks passed. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-vault-digest-bind-20261223-r1-win-x64.zip`: 149724142 bytes, SHA-256 `7F96C9E016D0084E5022CFF34E262CF620A1980477E06FCC15E6987D7A02222D` (821 entries, launcher and startup manifest present, no PDB). GitHub Quality [#1385](https://github.com/AstatRadon/AstatRadon/actions/runs/51267068925) passed both Windows release/regression and PostgreSQL integration jobs. Public site source is updated; production remains unchanged.

## ASTAT BLACK OPS — Attack Surface asset revisions · 2026-12-23

Operation members with `EditSurface` can revise an existing in-scope asset assessment while the operation is active. Asset identity and scope remain fixed; details, classification, confidence, and source can change. PostgreSQL stores prior and new values in a separate append-only revision table, and one transaction updates the current asset and adds the operation audit event. Members with `ReadSurface` can view revision history only for an asset bound to the same operation. Desktop exposes edit and history actions; RU/EN README, module documentation, and public pages describe the partial status and the continuing absence of automated scanning. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, API route inventory (86 Community / 132 Program), API test script syntax, all 12 Website tests, and diff checks passed. GitHub Quality [#1378](https://github.com/AstatRadon/AstatRadon/actions/runs/51258987540) passed both Windows Release/security/Smoke/legal/Website checks and PostgreSQL API integration. The integration verified revision persistence, current assessment updates, operation audit, foreign-operation history denial, and closed-operation write denial.  portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-surface-revisions-20261223-r1-win-x64.zip` is 149722072 bytes, SHA-256 `24E8477944B5D1851FAFC3351447118DCC30CF81AFF5CD4A4CBB8E7172FFDF25` (821 entries, launcher and startup manifest present, no PDB).

## ASTAT BLACK OPS — Operation-scoped NVD CPE lookup · 2026-12-23

Connected NVD CPE applicability lookup to an exact manually recorded technology asset in an active operation. The API requires operation membership, `UseTools`, explicit confirmation before sending the exact CPE to public NIST NVD, exact CPE 2.3 product/version validation, and records successful lookups in operation audit history. Desktop now discloses the external request before sending. RU/EN public pages state that a match remains a hypothesis and does not prove a vulnerable installation. Added API integration probes for missing consent, wildcard CPE, and cross-operation asset binding, plus route and client/UI source guards. Release solution build, ServerChecks, Desktop Smoke, all 12 site-tool checks, API probe inventory (86 Community / 130 Program), API script syntax, and `git diff --check` passed. GitHub Quality [#1375](https://github.com/AstatRadon/AstatRadon/actions/runs/51256135933) passed Windows Release/security/Smoke/legal/Website checks and the complete PostgreSQL API integration, including the missing-consent, wildcard-CPE, and cross-operation asset-binding assertions. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-scoped-cpe-review-20261223-r1-win-x64.zip` is 149719701 bytes, SHA-256 `5F5FD891C2D332C01327FC8E38F5CD290285BA7B679F3DE39E1B3881CD66ECC4` (821 entries, launcher and startup manifest present, no PDB). No production deployment occurred.
## ASTAT BLACK OPS — Target Matrix independent link review · 2026-12-23

Extended the dedicated ReviewMatrix capability to one-time independent review of directed links. A different operation member may accept or reject a pending link with a reason; the author cannot review their own link, completed decisions cannot be overwritten, and closed or cross-operation records are denied. Review state remains distinct from the original classification and is returned by the matrix API. The write and append-only audit event commit transactionally. Desktop shows pending/accepted/rejected state and offers a review action. Additive PostgreSQL fields and a state constraint, API integration assertions (including a link ID from another operation), route classification (86 Community / 129 Program), ServerChecks, Desktop Smoke, and RU/EN public source status were updated. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 site tool regressions, route inventory, and the Target Matrix disclosure regression passed. Full PostgreSQL integration passed in GitHub Quality [#1372](https://github.com/AstatRadon/AstatRadon/actions/runs/51253010557), including self-review denial, independent review persistence, repeat-review denial, cross-operation link-ID denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-matrix-link-review-20261223-r1-win-x64.zip` (149,719,326 bytes; SHA-256 `0FA7A498696D0F91E6C888C0DF08E5D8F769CAFCC5EB046BC91BBD2B3E3BF468`; 821 entries, launcher and `files.tsv` manifest present, no PDB). Public website source is updated; live publication remains gated by Terms/Privacy approval. Production is unchanged.


Extended the dedicated ReviewMatrix capability to one-time independent review of directed links. A different operation member may accept or reject a pending link with a reason; the author cannot review their own link, completed decisions cannot be overwritten, and closed or cross-operation records are denied. Review state remains distinct from the original classification and is returned by the matrix API. The write and append-only audit event commit transactionally. Desktop shows pending/accepted/rejected state and offers a review action. Additive PostgreSQL fields and a state constraint, API integration assertions (including a link ID from another operation), route classification (86 Community / 129 Program), ServerChecks, Desktop Smoke, and RU/EN public source status were updated. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 site tool regressions, route inventory, and the Target Matrix disclosure regression passed. Full PostgreSQL integration passed in GitHub Quality [#1372](https://github.com/AstatRadon/AstatRadon/actions/runs/51253010557), including self-review denial, independent review persistence, repeat-review denial, cross-operation link-ID denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-matrix-link-review-20261223-r1-win-x64.zip` (149,719,326 bytes; SHA-256 `0FA7A498696D0F91E6C888C0DF08E5D8F769CAFCC5EB046BC91BBD2B3E3BF468`; 821 entries, launcher and `files.tsv` manifest present, no PDB). Public website source is updated; live publication remains gated by Terms/Privacy approval. Production is unchanged.


Extended the dedicated ReviewMatrix capability to one-time independent review of directed links. A different operation member may accept or reject a pending link with a reason; the author cannot review their own link, completed decisions cannot be overwritten, and closed or cross-operation records are denied. Review state remains distinct from the original classification and is returned by the matrix API. The write and append-only audit event commit transactionally. Desktop shows pending/accepted/rejected state and offers a review action. Additive PostgreSQL fields and a state constraint, API integration assertions, route classification (86 Community / 129 Program), ServerChecks, Desktop Smoke, and RU/EN public source status were updated. Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 site tool regressions, route inventory, and the Target Matrix disclosure regression passed. Full PostgreSQL integration passed in GitHub Quality [#1372](https://github.com/AstatRadon/AstatRadon/actions/runs/51253010557), including self-review denial, independent review persistence, repeat-review denial, cross-operation link-ID denial, and audit history. Portable x64 archive `artifacts/AstatRadon-0.5.0-blackops-matrix-link-review-20261223-r1-win-x64.zip` (149,719,326 bytes; SHA-256 `0FA7A498696D0F91E6C888C0DF08E5D8F769CAFCC5EB046BC91BBD2B3E3BF468`; 821 entries, launcher and `files.tsv` manifest present, no PDB). Public website source is updated; live publication remains gated by Terms/Privacy approval. Production is unchanged.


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
## ASTAT BLACK OPS — CT observation to surface inventory · 2026-12-23

Attack Surface Analyzer can promote a selected name from a passive, exact-scope Certificate Transparency result into the operation's manual inventory. Desktop retains the searched scope, observation timestamp, and crt.sh certificate-record link and labels the entry as a low-confidence lead. It does not assert current reachability, ownership, or a confirmed host. Persistence uses the existing server-guarded inventory route, which rechecks role/capability, operation membership, active status, and exact declared scope and writes an audit event. Updated the RU/EN BLACK OPS public module descriptions and README.

Release solution build passed with 0 warnings/errors; ServerChecks, Desktop Smoke, all 12 Website regressions, API route inventory (86 Community / 132 Program), API integration-script syntax, and `git diff --check` passed. Full PostgreSQL integration could not run locally because `.tools/services/local-pg.xml` is absent and is pending GitHub CI. Portable archive `artifacts/AstatRadon-0.5.0-blackops-ct-import-20261223-r1-win-x64.zip` is 149,723,176 bytes; SHA-256 `8555DD790462C8EAFFFBCB901643323656907E6ACCD53CD92D42B4ACA2A69261` (821 entries, one launcher, startup manifest present, no PDB). Website source updated; production was not deployed.

## ASTAT BLACK OPS — local Black Vault custody export · 2026-12-23

Desktop can now export a material's custody events as JSON, preserving event order and the server-reported verification result alongside operation and material IDs. The UI and file clearly state that the export is not server-signed and is not an independent forensic attestation. Smoke and website regression checks passed; the Release build completed with zero warnings and errors. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-vault-custody-export-20261223-r1-win-x64.zip` (149,725,628 bytes; SHA-256 `58A6569D8BB04E64C2840CFF380CD0366F2611590389D756A460799B086AD0C1`; 821 entries, manifest present, no PDB). No production deployment was performed.

## ASTAT BLACK OPS — Digital Forensics local timeline export · 2026-12-23

Investigations now exports researcher-entered timeline events as JSON. The report keeps the entered event timestamp and the local note-save timestamp separate, sorts events chronologically, and includes the description/source reference. It warns that event times and sources are not independently verified and that the export is unsigned. Release build passed with zero warnings/errors; Smoke and all Website/site-tool regressions passed. Portable x64: `AstatRadon-0.5.0-blackops-forensic-timeline-export-win-x64.zip`, 149,727,253 bytes, SHA-256 `4CE44029BD1040DE0B574B11F64817AA9404EF867ACDDF1098A902DEB879E2B0`, 821 entries, manifest present, no PDB. Production was unchanged.

## ASTAT BLACK OPS — VirusTotal SHA-256 in IOC Hunter · 2026-12-23

Added a scope-bound SHA-256 lookup through VirusTotal v3. The API requires active operation membership, UseTools, explicit confirmation of the external query, and an exact hash match to a separate scope entry; other IOC types are rejected before contacting the provider. `ThreatFeeds:VirusTotalAuthKey` stays server-side; when it is absent, the endpoint fails closed with API Required. Redirects are disabled, the destination is fixed, the request timeout is 12 seconds, the response is capped at 1 MiB, results are briefly cached, client caching is disabled, and successful lookups are audited. Desktop presents provider-reported type, reputation and analysis counts and can save a hypothesis; these observations do not prove infection or attribution. A successful external lookup using a real key was not performed. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all Website/site-tool regressions, API script syntax and diff checks passed. Route inventory: 86 Community / 134 Program. Portable x64: 149,728,104 bytes; SHA-256 `F275D5738EDE62E91BDF042BB6C3D815DCFA2D45626D15B1845C54E7DCC806E3`; 821 entries, startup manifest and Desktop executable present, no PDB.
## ASTAT BLACK OPS — VirusTotal response validation · 2026-12-23

Extracted VirusTotal v3 report mapping into a separately testable validator. It rejects malformed payloads and report IDs that do not match the queried SHA-256, normalizes hash casing, and retains only recognized non-negative analysis counters. ServerChecks covers a valid report, a mismatched hash, malformed response data, and an invalid query. Release solution build passed with zero warnings and errors; ServerChecks, Desktop Smoke, all Website/site-tool regressions and public disclosure checks passed. Portable x64: 149,728,122 bytes; SHA-256 `D00CAB53E4FE8CE0ABA3E11965A6067D7951700C2EA8441410EEFD1CA81B731F`; 821 entries, startup manifest and Desktop executable present, no PDB. No live VirusTotal request or production deployment was performed.
## ASTAT BLACK OPS — Credential Security Lab · 2026-12-23

Added a limited local check for a user's own password in the protected Desktop workspace: length and a small set of obvious patterns. It is not sent as a separate request, and the input is cleared after assessment; the UI requires confirmation that the password belongs to the user. The displayed length recommendation is a conservative local baseline; actual requirements depend on the service and MFA. The check does not query breach corpora, estimate entropy, or prove strength. A manual six-control authentication/storage policy self-assessment based on NIST SP 800-63B was also added; answers are neither saved nor technically verified. Training hashes remain unimplemented. Release solution build passed with zero warnings and errors; Smoke and ServerChecks passed. All Website/site-tool regressions, including RU/EN BLACK OPS pages and public disclosure, passed. Portable x64: 149,733,263 bytes; SHA-256 `AE530C1B3002C637BE0D4C6CCB8855181BFAABFC049E07493186D2FC82089366`; 821 entries, startup manifest and Desktop executable present, no PDB. No production deployment was performed.
### Credential storage metadata lab follow-up · 2026-12-23

Added a local JSON review with a strict schema limited to ID, scheme, saltHex, and workFactor; password/hash/digest fields and unknown properties are rejected. It flags salts shorter than 32 bits, reused salts, plaintext/unsalted SHA-256 labels, unknown schemes, and missing/non-positive cost parameters. IDs and salt values are not returned. This reviews metadata only, not actual hashes or cryptographic KDF strength; input is cleared and not persisted. Smoke covers valid/unsafe fixtures, hash-field rejection, oversized input, and duplicate IDs. Release build (0 warnings/errors), Smoke, ServerChecks, all Website/site-tool regressions, public disclosure, API script syntax and diff checks passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-credential-hash-metadata-lab-20261223-r1-win-x64.zip`: 149,736,645 bytes; SHA-256 `5959AF5CA7EB4BE4B27B0A3C1481AC5ADF8C2C9B109758F0BF7D36B11BE3D3CE`; 821 entries, manifest and Desktop executable present, no PDB. Production was unchanged.

### Credential Security Lab · fixed training sample · 2026-12-23

Added a local candidate check against one built-in synthetic PBKDF2-SHA256 sample (16-byte salt, 120,000 iterations). Users do not enter free-form passwords: they choose from four built-in synthetic options. Comparison is constant-time, temporary byte arrays are cleared, and the selection is reset after the result. Smoke covers match, mismatch, length limit, and selection reset. Release build passed with zero warnings and errors; Smoke and ServerChecks passed; all 78 Website/site-tool regressions, API script syntax and diff checks passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-credential-training-hash-20261223-r3-win-x64.zip`: 149,738,096 bytes; SHA-256 `E1D168C7F6DE7FB0AFB4E357694DA0E760E803FEF356D88FF529EC893601A843`; 821 entries, startup manifest and AstatRadon.exe present, no PDB. Production was not changed.

### ASTAT BLACK OPS · Web Attack Simulator · 2026-12-23

Added five deterministic local models: SQL Injection, XSS, SSRF, IDOR, and CSRF. Inputs are fixed and synthetic; each model shows distinct protected and vulnerable behavior plus a defensive control. Arbitrary input is rejected; no network, SQL, HTML, scripts, cookies, or real accounts are used. Smoke checks all five mode pairs and rejection of an arbitrary key. Release build passed with zero warnings and errors; Desktop Smoke, ServerChecks, all 78 Website/site-tool regressions, API script syntax, and diff checks passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-web-attack-simulator-20261223-r1-win-x64.zip`: 149,741,939 bytes; SHA-256 `CB9EC5BD71949C128C0AF9A90D9AA8760B87FC75525D384474016A039E83A581`; 821 entries, startup manifest and AstatRadon.exe present, no PDB. Production was not changed.

### ASTAT BLACK OPS · DNS observations in Attack Surface Analyzer · 2026-12-23

A passive DNS observation for an exact in-scope domain can now be explicitly added to the manual inventory as a lead. The record carries up to five bounded answers, the original domain, exact observation time, and source; classification remains `lead` with low confidence. It reuses the existing inventory endpoint, which checks membership, active operation status, capability, exact scope match, and audit. Import requires a separate user action; DNS/CT are not treated as proof of ownership or authorization for active testing. Release build (0 warnings/errors), Smoke, ServerChecks, and all 78 Website/site-tool tests passed; the public regression was updated for the expanded disclosure. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-scoped-dns-surface-lead-20261223-r1-win-x64.zip`: 149,742,958 bytes; SHA-256 `963AEC2D9F3DDF3EE47A3157692B8B4C16A945C6817E17A56EA183EA50286D60`; 821 entries, startup manifest and AstatRadon.exe present, no PDB. Production was not changed.

## BLACK OPS publication check · 2026-12-23

The public `/black-ops/` page returns HTTP 200 with its title and all 25 module cards, but its published descriptions do not include the current ASTAT SHADOW DNS/CT increments. The read-only `scripts/Test-PublicSiteRelease.ps1` confirmed the other checked routes, ready `/health` and `/api/health`, and matching public API catalog/download manifest (149,011,451 bytes; SHA-256 `da09570a40f1729b1b0728dfe5a4a477e69c0bdbfb6c0875d88a188edfc0c669`). Preflight failed on two routes: `/terms/` and `/privacy/` return HTTP 404. BLACK OPS source and GitHub public documentation contain newer statuses, but the shared site release gate has not passed and production publication has not occurred. Do not approve legal text or bypass the gate.

## ASTAT BLACK OPS — Operation Report version preview · 2026-12-23

The server-version history now previews Markdown in a dedicated scrollable Desktop dialog with selectable text. It uses the existing server-verified latest-20 history, does not modify immutable snapshots, and retains SHA-256 verification. Export remains available separately.
Verification: Release solution build completed with 0 warnings and errors; Smoke, ServerChecks, and all 66 Website checks passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-report-preview-20261223-r2-win-x64.zip`: 150,978,954 bytes, SHA-256 `B3D05E2E4AF2113DF24CECBDD6D3D6695EAECA7B118D4C45CDEF384C5F6BDF8C`; 825 entries, exactly one launcher and Desktop EXE, `artifacts/startup/files.tsv`, no PDB files. Packaged launcher `--inspect` exited 0.
## ASTAT BLACK OPS — Black Vault custody immutability · 2026-12-23

PostgreSQL now rejects direct UPDATE, DELETE, and TRUNCATE of Black Vault custody events; cascade cleanup with material deletion remains possible. Full PostgreSQL API integration verified all three denials and preservation of the ten original events, then deliberately tampered with the fixture chain after disabling its test trigger inside a transaction: file access failed closed and the custody API returned `verified=false`. This blocks ordinary row edits, but is not tamper-proof against a database owner/superuser who can alter or disable schema protections. Full Release solution build completed with 0 warnings/errors. ServerChecks, Desktop Smoke, all 66 Website checks, all 12 site checks, and Intel routing passed. Portable x64 archive has 825 entries, one launcher, one Desktop executable, one startup manifest, and no PDB files; launcher `--inspect` passed. Size: 150,987,551 bytes; SHA-256: `3DB0E9D10CC74BFAA702A0D5A318786717F1005276CF4CF16A8D5038D7523E1E`. Production is unchanged.
## ASTAT SPECTRE — PCAP filter status corrected in catalogs · 2026-12-23

The GitHub BLACK OPS catalogs now accurately list the local PCAP/PCAP-NG analyzer filters already supported in Desktop: TCP, UDP, ICMPv4/ICMPv6, and exact IP address/port. Added bilingual public-catalog regression coverage. The Website UI already described the behavior correctly. The public BLACK OPS catalog check passed; no product code or production state changed.
## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop now edits, imports, and saves local synthetic tabletop scenarios as JSON. The bounded schema accepts 2–12 steps, unique IDs matching the MITRE T#### format (catalog existence is not checked), a scenario name up to 100 characters, step names up to 120 characters, and event/prompt text up to 400 characters. JSON is parsed as text and never executed; scenarios are not synchronized to operation data. The local graph accepts the selected definition and its manual findings. Real systems, telemetry, consequence modelling, and risk scoring remain out of scope.

Release solution build: 0 warnings, 0 errors. Desktop Smoke passed, including custom four-step scenario graph, deterministic priorities, duplicate/invalid MITRE IDs, and the 16 KiB JSON ceiling. ServerChecks, all 66 Website regression scripts, focused public-catalog regression, and git diff --check passed. Portable x64 archive: `artifacts/AstatRadon-0.5.0-blackops-hydra-json-editor-20261223-r1-win-x64.zip`, 150,987,914 bytes, SHA-256 `64165ED2E1BF832712FEDA9725C7ACD1A7059155544754BF9B8E236EF6A53F03`; 825 entries, one launcher, one Desktop executable, one startup manifest, no PDB; launcher `--inspect` passed.

No production state changed.

SHADOW: DNS and CT series now display all results from the current series with server UTC timestamps, change status and SHA-256. Series still stop when leaving the section. Release build had zero warnings or errors; Desktop Smoke and ServerChecks passed. Production was unchanged.

BLACK OPS notifications now require current operation membership, active access and ReadSurface. Integration checks cover permission and access revocation. Server build passed with zero warnings and errors. Production was unchanged.

SHADOW rechecks and locks active operation scope and membership before persisting DNS and CT snapshots. A revoked membership or closed operation prevents persistence. Server build and ServerChecks passed. Production was unchanged.

BLACK OPS notifications now scroll to the associated operation card in Desktop when it is available. Desktop Release build passed with zero warnings and errors. Production was unchanged.

Certificate Transparency handlers accept numeric and string crt.sh certificate IDs. Tests cover both formats and invalid values. Release and local tests passed. Production was unchanged.

Vulnerability Hunter accepts numeric and string EPSS probabilities and percentiles in the range 0–1. NaN and infinity are rejected. Release and boundary tests passed. Production was unchanged.

Tool Engine displays completed lifecycle stages for local Arsenal runs. Internal work remains indeterminate during execution. Release, Smoke and ServerChecks passed.

Operation Report warns when methodology and limitations are empty before saving. Continuing adds an explicit verification caveat to the report. Desktop Release built without warnings or errors.

## Recent verification and workflow changes

- Operation Workflow imports and exports validated JSON using the shared core schema. Files are limited to 100,000 bytes; unknown fields and invalid dependencies are rejected.
- Local Evidence Vault verification and archive export reject redirected paths in ancestor directories. Path checks occur before opening files and do not provide an atomic guarantee against concurrent filesystem changes.
- Black Vault attachment filenames use shared validation, including Windows reserved names.
- SPECTRE compares aggregate protocol counts for captures with matching link types and filters. Differences are absolute counts and do not establish an incident.
- The read-only public site check covers both BLACK OPS languages and announcements. The latest observed public check returned HTTP 404 for /terms/ and /privacy/; deployment requires separate authorization.

Evidence Vault verification validates the expected SHA-256, checks cancellation before decryption and before returning, and clears temporary protected buffers.
Report event references normalize numeric IDs before validation and coverage counting.
Portable 0.5.0 for commit 7f793e0 was downloaded from successful GitHub Actions. The 190,947,008-byte archive matched SHA-256 E8D21359DCD077597E9249CC349A049375A8AA31198A1B27BB54F5120B51F632. Launcher inspection exited 0 after extraction. The local archive is in the release staging verified-artifacts directory.
Target Matrix path search excludes rejected links even when hypotheses are included.
NEMESIS rejects duplicate JSON properties case-insensitively throughout imported plans and checks cancellation before parsing.

Desktop SHA-256 comparison now uses the shared Arsenal cancellation and progress indicator.

SHA-256 verification reports bytes read and supports cancellation.

Forensic timeline imports reject duplicate JSON fields regardless of case.

Vulnerability snapshot imports reject duplicate JSON fields.

Report and custody verification reject duplicate JSON fields.

Evidence Vault manifest imports reject ambiguous JSON fields.

The homepage links directly to the public BLACK OPS announcement.

Material transfer rejects control characters in reasons and shows when no destination is available.

Portable CI checks ZIP structure and rejects databases, keys, logs and debug symbols.

BLACK OPS task reassignment notifies eligible operation members with ManageTasks and MFA.

Marking BLACK OPS notifications read rechecks current permissions and operation membership.

Task creation and reassignment notifications include the task title and check recipient access.

Arsenal input validation observes cancellation and passes it to CSV parsing.

Recipe execution reports completed steps and propagates cancellation into input validation.

Operation Workflow displays a closed dependency cycle path when one is detected.

Independent workflow branches retain their readiness when another branch contains a cycle.

Operation Center and reports detect duplicate task IDs across pages. Offset pagination can still miss changes without duplicates.

Task pagination supports an operation-scoped creation-time and ID cursor. It is not a transactional snapshot.

Report headers, scope and team fields are escaped for inline Markdown. Multiline values are flattened.

Room report pagination advances using the oldest message ID and stops on a non-advancing cursor.

## Legal drafts · jurisdiction clarification

Czech law is selected for draft terms. The 30-day target covers technical logs and backups. Operator location and legal compliance require separate verification. Draft publication remains gated.

## Report comparison export verification

Desktop rereads exported comparison JSON and verifies its SHA-256 against the bytes prepared for export. A failed check is reported to the user.

## Tactical room history gaps

Desktop warns when a full refreshed page may have displaced unseen messages. Backward pagination can reach the previous viewing point.

## Evidence verification report import

Report parsing validates field types, totals and UTC timestamps before comparing results.

## Report reference limit

Desktop and server preflight reject more than 2,000 distinct report references. Repeated references count once.

## Room messages in operation reports

Markdown exports include visible material references attached to room messages, when valid.

## Room stream access revocation

Desktop stops reconnecting after HTTP 401 or 403 and displays an access message.
## BLACK OPS · room membership revocation

The integration test checks that the event stream closes after operation membership is removed, even while the account retains Communicate. CI runs the check against an isolated database.
## BLACK OPS · message citations

Desktop supports MESSAGE citations in reports. The server checks operation membership of the message and the Communicate permission when saving.
Reading and comparing versions containing MESSAGE references also requires Communicate. Integration tests cover revocation.
## BLACK OPS · report citation permissions

Saving, reading and comparing report versions requires the corresponding permission for each cited resource.

## BLACK OPS · stored reference limit

History and comparison fail closed when stored versions exceed the reference limit, even if the content hash matches.

## BLACK OPS · stored citation format

History and comparison validate stored citation syntax and reject malformed references with HTTP 409.

## BLACK OPS · citation picker

Desktop can search and copy report citations from the current snapshot, showing up to 100 matches.

## HYDRA · bounded import

Desktop reads scenario files with a 65,536-byte limit and validates UTF-8 before parsing JSON.

## SPECTRE · traffic chart

Desktop displays the first 60 observed UTC minutes with packet-count tooltips.

## SPECTRE · chart navigation

All observed minutes are accessible in pages of 60 with a shared scale.

## SPECTRE · chart accessibility

Chart bars expose UTC timestamps and packet counts as accessible names.

## Backup retention · read-only schedule

The service template reviews candidates with read-only backup access. Deletion requires a separate --apply invocation. No VPS changes were made.

## Black Vault · key identifiers

Key identifiers must match the full allowed format. Regression checks cover whitespace and length.

## NEMESIS · early cancellation

Import checks cancellation before the first stream read. A regression checks the stream position.

## HYDRA · strict JSON

Scenario import rejects duplicate and unknown properties.

## HYDRA · early cancellation

Import checks cancellation before the first read, with a stream-position regression test.

## Arsenal · XML validation

Validation uses the same restricted XML parser as execution. Regression checks reject DTDs.

## Arsenal · background validation

Input validation and execution run on a cancellable background task.

## Arsenal · cancellation at execution

Cancellation is checked after the running notification and before execution.

## Arsenal · JSON disposal

Validation disposes its parsed JsonDocument immediately.

## Web Lab · lesson progress

Desktop tracks the latest answer for each scenario, probe and protection mode in memory. Progress can be reset.

## ASTAT BLACK OPS — Report approval pagination

Desktop rejects missing or repeated approval IDs before merging a report page. An invalid page leaves the approvals section unavailable. Quality 52745245518 and Portable x64 52745245621 passed for 89f75942f905fde0833b55d20e1f2970279b5b1b. Production unchanged.

## ASTAT BLACK OPS — Report page validation

Desktop validates unique non-empty IDs in approval, surface and material pages before merging them into the report. Invalid pages mark the section unavailable. Material cursors are checked before use. Portable x64 passed for 2792d219771a9f0f3c4c646153cd9bc6767dca60; Windows quality verification is pending. Production unchanged.

## ASTAT BLACK OPS — Report pagination validation

Desktop validates unique IDs in report matrix, material and inventory pages. History pages require strictly descending positive IDs before cursor use. Regression checks added; final Windows verification pending. Production unchanged.

## ASTAT BLACK OPS — Custody response binding

Report generation checks that custody responses identify the requested material and contain unique fields, a verification flag and an events array. Smoke tests cover mismatched IDs and duplicate fields. CI verification pending. Production unchanged.

## ASTAT BLACK OPS — Arsenal input guidance

Russian input guides now cover text transformations, hashes, local format checks and network security scope fields. Network guides show both required lines. Smoke coverage added; final CI pending. Production unchanged.

## ASTAT BLACK OPS — Transfer report pages

Report transfer history rejects invalid or repeated destination IDs before accepting a page. Smoke tests check atomic rejection of overlapping pages. CI verification pending. Production unchanged.

История передач в Desktop использует ту же проверку страниц, что и отчёт. При повторном или некорректном ID загрузка останавливается.

## ASTAT BLACK OPS — Java template correction

The Java code template now uses a valid public class declaration. Smoke coverage checks the declaration. CI verification pending. Production unchanged.

## CERBERUS log comparison

Desktop compares event counts by category across two locally imported logs and shows their SHA-256 hashes and completion markers. Log authenticity is unverified. Desktop build and local checks passed.

## Digital Forensics — configurable gaps

The timeline review and export accept a gap threshold of 1–10080 minutes, defaulting to 60. A gap does not prove inactivity.

## Digital Forensics — recheck comparison

Two recheck reports can be compared when their source report hashes match. Status, observed hash and size changes are shown. Authenticity remains unverified. Local checks and Desktop build passed.

## NEMESIS — review freshness

Editing the outcome or notes invalidates the recorded review until it is recorded again. Desktop build passed.

## SPECTRE — burst review export

Desktop supports configurable burst thresholds and JSON export with capture hash and limitations. Local checks passed.

## Vulnerability Hunter — lookup scope

Vendor, product and version reject embedded wildcards and percent escapes. Server checks passed.

## BLACK OPS — account restrictions

Account moderation is rechecked after acquiring the account lock. A PostgreSQL integration case covers blocked specialists. Local server checks passed.

## Rate limiter clock boundaries

Window initialization is independent of the timestamp value. Deterministic boundary checks passed.

## Operation Report — hidden characters

Desktop identifies up to 50 lines containing unsafe hidden characters during preflight. Server checks and Desktop build passed.

## Black Vault — backup key coverage

Desktop checks up to 32 exported inventories against configured key IDs. File references may overlap between backups and do not prove decryption. Local checks and Desktop build passed.

## Tool Engine — transformation timing

Structured recipe results include elapsed milliseconds per step. Desktop displays their sum. Local checks passed.

## Tool Engine — execution timing

Local sessions record elapsed time including validation. Recipes report summed step times. Local checks passed.
