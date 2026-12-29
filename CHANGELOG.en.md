# AstatRadon public changelog — English

## 2026-12-29 · Arsenal

JSON validation now disposes the parsed document after use.


## 2026-12-29 · BLACK OPS and infrastructure

- SPECTRE displays a navigable minute-by-minute chart with accessible labels.
- HYDRA validates file size, UTF-8 and JSON structure and checks cancellation before reading.
- NEMESIS checks cancellation before reading. Black Vault validates complete key identifiers.
- The backup review service template does not delete archives automatically.


## 2026-12-24 · BLACK OPS Target Matrix

Selecting a node highlights neighboring nodes and links and shows explanations and node sources. The full displayed graph can be restored.

## 2026-12-24 · BLACK OPS Operation Report

Operation Report now prints stable IDs for materials, tasks, entities, assets, approvals, and audit events so findings can cite source records. The interface and public module description clarify that a reference does not validate the accuracy of a finding.

## ASTAT BLACK OPS — ASTAT Terminal enforces streaming read limits · 2026-12-24

cat and SHA-256 now cap bytes actually read at 64 KiB and 100 MiB respectively. Excess data is rejected during the read.


## ASTAT BLACK OPS — ASTAT Terminal revalidates the lab root · 2026-12-24

Before each command, ASTAT Terminal now rechecks that the selected root folder still exists and has not become a reparse point after selection. If the directory disappears, command execution is rejected. This reduces the chance of root substitution between actions, but does not eliminate every possible local filesystem race or prove directory ownership.

Verification: Release solution build had 0 warnings/errors; ServerChecks passed 124 checks; Desktop Smoke passed 241, including the missing-root case; all 12 available Website/site-tool regression scripts passed; `git diff --check` passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-root-recheck-20261224-r10-win-x64.zip`: 151,009,522 bytes, SHA-256 `A8B03E9C3C0F42F07B21A54A4B33BF3F9E03EFCF2AE6682C0AC2AFA39E20CEE9`; 825 entries, one launcher, one `files.tsv`, no PDB; `--inspect` exited 0. GitHub CI for this change is pending. Russian/English public page source and project docs are updated; nothing was deployed to production.

## ASTAT BLACK OPS — Black Vault custody log protection · 2026-12-23

Black Vault now rejects direct changes to existing custody events. The server continues to verify the event hash chain before adding new events or serving protected files, and reports chain failures without exposing the attachment.

## ASTAT BLACK OPS — Immutable operation audit · 2026-12-23

Added PostgreSQL triggers that reject direct UPDATE, DELETE, and TRUNCATE against BLACK OPS operation audit rows. Cascading cleanup with deletion of the owning operation remains supported. Full PostgreSQL API integration verifies all three rejection paths preserve the original authorized audit row. Protection applies to normal SQL writes under the application database role; database owners/superusers can still alter schema or disable triggers. Production was not changed.

## ASTAT BLACK OPS — ASTAT Terminal PostgreSQL authorization integration · 2026-12-23

Added live PostgreSQL integration checks for active operation membership, `UseTools`, the server command allowlist, local-scope fingerprint validation, and append-only authorization audit. The suite verifies denial for a shell command, malformed fingerprint, nonmember, and member without `UseTools`.

## Administration Overhaul — Support/user-data permission separation · 2026-12-23

Added PostgreSQL API integration checks confirming that the support-only role can handle support tickets but cannot read confidential user details (`ManageUsers`) or read/create private user notes (`ManageAccounts`).

## Administration Overhaul — Equal-priority role assignment regression · 2026-12-23

Added a PostgreSQL API integration scenario proving that an administrator cannot change the role of an equal-priority administrator. The check verifies HTTP 403, unchanged target role, and no success audit entry.

## ASTAT SPECTRE — DNS over TCP · 2026-12-23

DNS length prefixes are now handled when a full DNS message is present in one TCP packet. TCP stream reassembly remains unimplemented.

## ASTAT BLACK OPS — SPECTRE selected application metadata · 2026-12-23

Local PCAP/PCAP-NG analysis now extracts the first DNS question, HTTP method/Host, and TLS ClientHello SNI from an available packet prefix. Payload and other HTTP headers are not retained; TCP streams are not reassembled. Smoke coverage includes DNS in both formats, HTTP Host, and TLS SNI. Other SPECTRE limitations remain.

## ASTAT BLACK OPS — Incident response planning in Operation Workflow · 2026-12-23

Operation leads can add four dependent, audited tasks: confirm authority and boundaries, preserve the provenance of available information, prepare containment/recovery options, and obtain independent approval. This template organizes planning only; it does not isolate systems, block indicators, or perform retaliatory actions.

## ASTAT BLACK OPS — Red Team Simulator tabletop · 2026-12-23

Desktop now provides a local tabletop scenario with three synthetic MITRE ATT&CK events (T1566, T1078, and T1059), manual discussion findings, and explicit limits. It runs no commands, sends no network traffic, and does not inspect real telemetry. The isolated dynamic lab remains unimplemented.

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

## ASTAT BLACK OPS — VirusTotal SHA-256 in IOC Hunter · 2026-12-23

Added a scope-bound SHA-256 lookup through VirusTotal v3. The API requires active operation membership, UseTools, explicit confirmation of the external query, and an exact hash match to a separate scope entry; other IOC types are rejected before contacting the provider. `ThreatFeeds:VirusTotalAuthKey` stays server-side; when it is absent, the endpoint fails closed with API Required. Redirects are disabled, the destination is fixed, the request timeout is 12 seconds, the response is capped at 1 MiB, results are briefly cached, client caching is disabled, and successful lookups are audited. Desktop presents provider-reported type, reputation and analysis counts and can save a hypothesis; these observations do not prove infection or attribution. A successful external lookup using a real key was not performed. Release build (0 warnings/errors), ServerChecks, Desktop Smoke, all Website/site-tool regressions, API script syntax and diff checks passed. Route inventory: 86 Community / 134 Program. Portable x64: 149,728,104 bytes; SHA-256 `F275D5738EDE62E91BDF042BB6C3D815DCFA2D45626D15B1845C54E7DCC806E3`; 821 entries, startup manifest and Desktop executable present, no PDB.


## ASTAT BLACK OPS — Operation Report version preview · 2026-12-23

The server-version history now previews Markdown in a dedicated scrollable Desktop dialog with selectable text. It uses the existing server-verified latest-20 history, does not modify immutable snapshots, and retains SHA-256 verification. Export remains available separately.
## ASTAT BLACK OPS — ASTAT CERBERUS guest-only monitoring · 2026-12-23

Added a bounded guest monitor to the Windows Sandbox profile for changes in up to 512 processes, up to 256 top-level files in each of four folders, and four Run/RunOnce keys, capped at five minutes or 10,000 events. Starting the staged copy requires the exact `RUN` input inside Sandbox. The report remains in the guest and is destroyed when Sandbox closes. Release build, Desktop Smoke, ServerChecks, Website regressions, PowerShell syntax parsing, and packaged launcher inspection passed. Portable x64 archive r2: 150,982,006 bytes, SHA-256 `EAA19146240C9CE6E62A48EB13C9B228B288B6354C35A8EB031F6C2DAB39A267`, 825 entries, one launcher, startup manifest present, no PDB files. A complete continuous monitor and VM snapshots are not available; production was unchanged.

## ASTAT BLACK OPS — CERBERUS Sandbox availability disclosure · 2026-12-23

Desktop checks for `WindowsSandbox.exe` and warns when the current computer cannot open the profile; a profile can still be prepared for another compatible computer. On the checked Windows 10 Pro 22H2 build 19045, the executable is absent and DISM does not recognize `Containers-DisposableClientVM`, so no local end-to-end Sandbox run is claimed. Release build completed with 0 warnings/errors; Desktop Smoke, ServerChecks, all 12 Website regression scripts, and `git diff --check` passed. Full continuous monitoring and VM snapshots remain open; production was unchanged.

## ASTAT BLACK OPS — ASTAT Terminal local read-only console · 2026-12-23

BLACK OPS now includes a local console scoped to one selected lab folder. Its fixed command set is `help`, `pwd`, `ls`, UTF-8 text viewing up to 64 KiB, and file SHA-256 up to 100 MiB. Shell, process execution, writes, network, and remote servers are unavailable; folder traversal and reparse points are rejected. The in-memory current-page journal stores up to 100 commands and output lengths, not file contents. Release build completed with 0 warnings/errors; Desktop Smoke verified the commands, hashing, traversal/shell rejection, journal bounds, and UI wiring. Production and live Website were unchanged.

## ASTAT BLACK OPS — ASTAT Terminal server authorization before commands · 2026-12-23

Each supported command now requires a fresh server check for `UseTools`, active operation membership, and active status. The authorization holds shared row locks on the operation and membership through audit insertion, preventing a close or access change from racing between the check and audit. The server stores only the command key and selected-folder SHA-256 fingerprint; local paths, arguments, files, and output stay on the device. Public documentation states that the server does not yet verify the local folder against the operation's declared text scope. Release build, ServerChecks, Desktop Smoke, and website regressions passed; production was unchanged.

## 2026-12-23 · ASTAT Terminal: конкурентный отзыв UseTools

PostgreSQL integration now verifies that an ASTAT Terminal authorization request waits for an in-flight permission revocation, returns 403 after commit, and creates no additional successful audit entry. The full API integration suite passed. No live site was published.

## 2026-12-23 · Target Matrix entity review isolation

PostgreSQL integration now verifies that a member of operation A cannot review a pending entity from operation B through operation A's URL. The API returns 403 and the foreign entity remains unchanged. The full API integration suite passed. No live site was published.

## 2026-12-23 · Attack Surface cross-operation object binding

An exact-version technology CPE owned by operation A is tested through operation B's URL by a lead who belongs to both operations. Patch, revision-history, and NVD lookup requests return 403; the record remains unchanged and no revision is created. The full PostgreSQL API integration suite passed. Live site unchanged.

## ASTAT SPECTRE — PCAP filter catalog correction · 2026-12-23

Documented existing local protocol, IP address, and port filters consistently in both public GitHub catalogs and added regression coverage.

## ASTAT BLACK OPS — ASTAT HYDRA local scenario editor · 2026-12-23

Desktop can edit, import, and save bounded local synthetic tabletop scenarios as JSON. The JSON is never executed; scenarios are not synchronized to operation data.
## ASTAT BLACK OPS — Structured Tool Engine results · 2026-12-24

Added JSON export for completed Arsenal operations with a schema version, operation ID, execution timestamps, submitted-text length, and result. Source input is excluded. An activity indicator appears during execution without inventing a percentage estimate.
