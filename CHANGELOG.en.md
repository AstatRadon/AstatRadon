# AstatRadon public changelog — English

## ASTAT BLACK OPS — CT observation to surface inventory · 2026-12-23

Attack Surface Analyzer can now promote a selected name from a passive, exact-scope Certificate Transparency result into the operation's manual inventory. The entry retains the searched scope, observation time, and crt.sh record link, and is labelled a low-confidence lead; it does not claim that a host is current, reachable, or owned by the operation. Existing server checks for operation membership, active status, exact scope, permission, and audit remain authoritative.

Network Recon adds passive PTR reverse-DNS lookup for a public IP exactly listed in an active operation's authorized scope. The server audits the lookup and labels PTR data as a DNS association, not proof of ownership or attribution.

Black Vault now binds a material's declared SHA-256 to attachment bytes: when a digest is supplied, the server rejects a mismatching attachment before storing encrypted data or adding custody history.

## ASTAT BLACK OPS — Authenticode validation · 2026-12-22

Desktop File Inspector now verifies Authenticode with the Windows trust provider, local policy, and locally available certificate chain. It does not retrieve certificates over the network and explicitly reports that revocation status was not checked. File inspection remains local, bounded, and non-executing; module 09 is still partial. Release build (0 warnings/errors), ServerChecks, Desktop Smoke (unsupported content and a locally installed signed application), and 11 Website regressions pass. Portable archive: `artifacts/AstatRadon-0.5.0-blackops-authenticode-20261222-r1-win-x64.zip` (149,681,844 bytes; SHA-256 `35BF050F825564CE8E28071670C3A71F9E8093072881CA663FED2A65B4B70290`, 821 entries, 543 Desktop files, launcher and manifest present, no PDB files). No production deployment.

## ASTAT BLACK OPS — FIRST EPSS lookup · 2026-12-22

Added bounded, exact-CVE FIRST EPSS lookups to the API and Desktop Threat Intelligence catalog. The API accepts 1–20 syntactically valid CVE IDs, caches results, and rejects redirects, oversized responses, and malformed queries. Desktop shows EPSS probability and percentile with the source date, and states that EPSS is not severity or proof that a CVE affects an observed asset. Vulnerability Hunter remains partial: product/version applicability matching is not implemented.

## ASTAT BLACK OPS — Owner access management in Desktop · 2026-12-22

Added an Owner-only native Desktop view for BLACK OPS membership. Owners can search accounts, inspect server-backed grant state and MFA status, record a reason, complete password and MFA step-up, review session-revocation results, and inspect grant/revoke history. The membership remains separate from the account administration role.

Verification: Release solution build, Desktop Smoke, and ServerChecks passed. PostgreSQL positive-path integration was not run because this checkout has no isolated local PostgreSQL test service/data directory. No production deployment.

## ASTAT BLACK OPS — current access status on public pages · 2026-12-22

Updated the Russian and English BLACK OPS pages to distinguish the implemented Owner-only membership management from the planned private workspace, operational permissions, rooms, and tools. Website regression suite: 65/65 passed.

## ASTAT BLACK OPS — protected membership foundation · 2026-12-22

Added separate BLACK OPS membership state, grant/revocation audit, Owner-only APIs with MFA and step-up authentication, target-session revocation, and a fail-closed server authorization helper. The account's general administrative role is unchanged. UI, positive PostgreSQL scenarios, and BLACK OPS operations remain in progress.

## ASTAT BLACK OPS experiment announcement · 2026-12-22

Introduced a public, bilingual description of ASTAT BLACK OPS as an experimental direction within the existing AstatRadon platform. Added the 25-module catalogue with explicit partial/planned labels, a lawful-use manifesto, architecture and security principles, and an indexable RU/EN `/black-ops/` source page. Added a public homepage entry, metadata, structured data, sitemap, and robots policy. Closed operations, the dedicated role, and newly listed modules are not claimed as implemented. The page source is prepared for review; a live-site release is tracked separately.

## Administration user directory

The native Desktop admin user directory now uses server-backed filters, sorting, page size, totals, and previous/next navigation. Verification is recorded in [IMPLEMENTATION_STATUS.en.md](IMPLEMENTATION_STATUS.en.md).

See the [Russian changelog](CHANGELOG.md). This public log excludes internal release-package details.

## ASTAT BLACK OPS — standalone announcement · 2026-12-22

Added separate Russian and English experiment announcement pages with NewsArticle structured data, translated navigation, internal and GitHub links, and sitemap entries. Closed features remain clearly labelled as planned.

## ASTAT BLACK OPS — preview and stylesheet fix · 2026-12-22

Visual review of the local RU/EN source found a wrong relative BLACK OPS CSS link on the English announcement page. Fixed the path and added regression assertions for both stylesheet links. Both language pages and announcement pages were rechecked in an isolated preview.

## ASTAT BLACK OPS — local Black Vault custody export · 2026-12-23

Desktop can now export a material's custody events as JSON, preserving event order and the server-reported verification result alongside operation and material IDs. The UI and file clearly state that the export is not server-signed and is not an independent forensic attestation. Smoke and website regression checks passed; the Release build completed with zero warnings and errors. Portable x64: `artifacts/AstatRadon-0.5.0-blackops-vault-custody-export-20261223-r1-win-x64.zip` (149,725,628 bytes; SHA-256 `58A6569D8BB04E64C2840CFF380CD0366F2611590389D756A460799B086AD0C1`; 821 entries, manifest present, no PDB). 

## ASTAT BLACK OPS — Digital Forensics local timeline export · 2026-12-23

Investigations now exports researcher-entered timeline events as JSON. The report keeps the entered event timestamp and the local note-save timestamp separate, sorts events chronologically, and includes the description/source reference. It warns that event times and sources are not independently verified and that the export is unsigned. Release build passed with zero warnings/errors; Smoke and all Website/site-tool regressions passed. Portable x64: `AstatRadon-0.5.0-blackops-forensic-timeline-export-win-x64.zip`, 149,727,253 bytes, SHA-256 `4CE44029BD1040DE0B574B11F64817AA9404EF867ACDDF1098A902DEB879E2B0`, 821 entries, manifest present, no PDB. Server data was not changed.
