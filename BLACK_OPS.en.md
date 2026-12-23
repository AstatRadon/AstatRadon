# ASTAT BLACK OPS — public experiment brief

**ASTAT BLACK OPS — Experimental Investigation Division**
**EXPOSE THE THREAT. FOLLOW THE EVIDENCE.**

[Русский](BLACK_OPS.md) · [Mission](MISSION.en.md) · [Architecture](ARCHITECTURE.en.md) · [Roadmap](ROADMAP.en.md) · [Security](SECURITY.en.md) · [Ethics](ETHICS.en.md) · [Acceptable use](ACCEPTABLE_USE.en.md) · [Contributing](CONTRIBUTING.en.md)

## Public manifesto

AstatRadon BLACK OPS is an experimental direction within the AstatRadon Intelligence Platform. It brings together digital intelligence, technical research, cyber-threat analysis, digital forensics, and specialist coordination.

Our goal is to build tools that help identify threats, establish verifiable relationships between digital artifacts, investigate incidents, and produce technically supported evidence.

BLACK OPS is intended to bring intelligence analysts, security researchers, forensic specialists, and responders into one protected workspace.

The platform is intended for lawful investigations, authorized security research, and efforts against cybercrime. The project is under active development.

## What exists today

The protected `BlackOperationsSpecialist` functional role now exists in a BLACK OPS-specific catalog, separate from platform administration roles. Its current server permission grants access only to BLACK OPS; use requires an assignment, active MFA, and an eligible account state. Only the Owner can grant or revoke it through a protected server flow with reauthentication and audit. Assigned Operation Center members can create drafts and see only operations they belong to. A lead can assign another active BLACK OPS specialist with MFA to an open operation; the reason is recorded in its history. Members can view their operation roster and tasks; a lead can create a task and assign it only to an operation member, with creation recorded in history. The lead or assigned member can change task status while the operation remains open; each change is added to operation history. A lead can also set task prerequisites within the operation; dependencies cannot form cycles, and a task cannot start until all prerequisites are complete. Leads can make permitted operation status transitions, and members can view operation history. Before activation, a lead requests review of a draft; a different non-lead member can approve or reject with a reason. The lead cannot decide their own request, and activation is blocked until the latest review is approved; a newer rejection supersedes an older approval, and a second request is blocked while a review is pending. Entered scope and authorization basis are not verified and do not authorize technical actions. A server-side account capability catalog now separates operation/member, material, matrix, attack-surface, task, approval, and `UseTools` permissions. The Owner assigns each capability separately with step-up MFA; changes are audited and revoke sessions. Capability checks and revocations are serialized by database locks: revocation waits for an already-authorized request, while a request waiting on revocation is rechecked and denied after it commits. Module routes enforce their matching capability. `UseTools` gates passive DNS, RDAP, Certificate Transparency, RIPEstat, ThreatFox, and URLhaus lookups; the server checks exact operation scope, requires explicit confirmation for external IOC queries, and records successful lookups in operation history. Active scanning and arbitrary tool execution are unavailable. This is not a claim that the division is ready.

Existing AstatRadon includes separate building blocks: local investigation notes and links; local selected-file checks and SHA-256; an encrypted local Evidence Vault; public DNS/RDAP/IP context; some NVD and CISA KEV information; and learning exercises. These are ordinary product capabilities, not the BLACK OPS division. See [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md) for current evidence.

## Module catalog

| # | Module | Intended purpose | Status |
| --- | --- | --- | --- |
| 01 | Operation Center | Operations, participants, tasks, priority, deadlines, approvals, and action history | Partial: drafts, member-scoped list, MFA-checked lead assignment, member-scoped roster/tasks, prioritized tasks with optional UTC deadlines; leads can set, change, or clear a deadline with a reason recorded in the audit history. Reassignment is restricted to members of an unclosed operation; closure is blocked until tasks are completed or cancelled; a separate-member approval is required for activation |
| 02 | Intelligence Transfer | Transfer material with source, confidence, and integrity tracking | Partial: sourced and classified records are reviewed by a lead with a reason. One server-encrypted attachment up to 1.5 MiB is supported with SHA-256 verification. Members can add attributed comments to append-only history, and additions are logged in operation history. Discussion is separate from evidence custody; references are not fetched, and expanded transfer and certified evidence storage remain open |
| 03 | Target Matrix | Artifact relationship graph that separates facts from hypotheses | Partial: Desktop renders a selectable interactive graph with color-coded facts, hypotheses, and leads; members manually add typed entities and directed links, and writes are audited. A different member with the `ReviewMatrix` capability may accept or reject an entity in a one-time independent review with a reason; the author's original classification remains separate and does not establish a fact. Independent link review and automated enrichment/verification are not implemented |
| 04 | Attack Surface Analyzer | Inventory of owned or explicitly authorized infrastructure only | Partial: members manually inventory domains, technologies, services, certificates, and configurations only after independent approval and activation; the backend checks membership, operation state, and exact declared-scope references. Assessment edits append a revision with prior and new values and an audit event. Passive DNS observations for an exact in-scope domain can be explicitly added as leads with response, time, and source; passive Certificate Transparency can save a selected published name as a lead. DNS and CT do not confirm a current host, owner, or authorization for active testing. Network scanners and automated asset verification are not implemented |
| 05 | Vulnerability Hunter | Match versions to NVD/CVE, CVSS, CISA KEV, and EPSS | Partial: an exact technology-asset CPE in an active operation is checked with NVD; returned CVE IDs are enriched with FIRST EPSS and checked against the public CISA KEV catalog. Consent names all three sources. EPSS is prioritization context, and a KEV match means the CVE appears in the known-exploited catalog; absence from KEV is not proof of safety. A CPE match does not prove the vulnerable configuration is installed; analyst validation is required. Automated installed-software inventory and confirmed-finding lifecycle remain open |
| 06 | Exploit Laboratory | Isolated test systems, training scenarios, and snapshots | Partial: Academy includes offline CTF materials and a synthetic version-applicability exercise; no code runs and no network target is contacted. Virtual machines, snapshots, and restore are unavailable |
| 07 | ASTAT Terminal | Restricted work in local labs or authorized environments | Planned |
| 08 | Network Recon | DNS, RDAP, ASN, and authorized-resource diagnostics | Partial: active-operation members with `UseTools` can make passive DNS (A/AAAA/CNAME/MX/NS/TXT) and domain RDAP and Certificate Transparency lookups only for an exact domain scope entry; a passive RIPEstat network-info lookup is available for a public IP exactly present in scope, returning its prefix and announcing ASNs. Every query is audited; domains and IPs are sent to the API in JSON POST bodies and are not placed in request URLs. RDAP contact/vCard data is excluded; RIPEstat is not used for geolocation or attribution. Active checks and the complete module are not implemented. |
| 09 | Reverse Engineering Lab | Static analysis of formats, strings, sections, imports, and signatures | Partial: local bounded PE/ELF header, architecture, PE COFF time/type/subsystem, ELF type/entry point, sections, imported-library names, and initial printable-string review for files up to 16 MiB; files are not executed or uploaded. Windows verifies Authenticode against local policy without network certificate retrieval; certificate revocation status is not checked. ELF signature verification and disassembly are unavailable |
| 10 | Malware Analysis | Static analysis, hashes, YARA, and permitted reputation services | Partial: some local file checks and hashing exist; an operation lead can add a five-step static triage checklist with SHA-256 and independent review. The workflow does not execute samples or submit them to external services; YARA and the lab are not integrated |
| 11 | Credential Security Lab | Owned passwords, training hashes, and storage policies | Partial: the protected Desktop workspace has a local length and obvious-pattern check that clears its input, a six-item manual policy self-assessment, and a local JSON metadata review (scheme, salt length/reuse, and presence of a cost parameter). Hash/digest fields are rejected. One local exercise checks a candidate against a fixed synthetic PBKDF2-SHA256 sample; arbitrary hashes are not accepted. Inputs are cleared. Breach-corpus checks, entropy estimates, and full assessment of real storage systems are not implemented |
| 12 | Web Attack Simulator | Isolated educational exercises for vulnerability classes | Partial: Desktop provides deterministic local models for SQL Injection, XSS, SSRF, IDOR, and CSRF with fixed synthetic probes and protected/vulnerable modes. Nothing is sent to the network and no SQL/HTML/script is executed; a full interactive training lab remains open |
| 13 | Digital Forensics | Lawfully obtained files, metadata, logs, and timelines | Partial: local notes, hashing, and Evidence Vault exist; a complete forensics module does not |
| 14 | IOC Hunter | Indicator matching against lawful sources with provenance | Partial: public information and some IOC integrations exist; operation workflow does not |
| 15 | Red Team Simulator | MITRE ATT&CK tabletop training for detection and response | Partial: Desktop provides a local tabletop with three synthetic events mapped to T1566, T1078, and T1059. Participants manually record discussion findings; an operation lead can save the summary as a normal task under the existing server permission, membership, audit, and operation-history checks. The tool runs no commands, sends no network traffic, and does not inspect real telemetry. An isolated dynamic lab, automated control assessment, and full simulation remain unimplemented |
| 16 | Operation Workflow | Review sequences, tasks, and approvals | Partial: operation roles, tasks, status transitions, approvals, and event history are available in Operation Center. Leads can create six audited server-side sequences with prerequisites: evidence intake (4 steps), manual exact-CPE vulnerability triage (5), passive DNS-observation triage (4), incident-response planning (4), forensic acquisition (5), and static sample triage (5). Static triage does not execute or externally submit samples; forensic acquisition records authority, initial state, original/copy SHA-256 comparison, transfers, and independent review, but does not acquire device data or establish provenance or legal admissibility. Response planning does not isolate systems or perform blocking actions. DNS remains a lead and does not authorize active checks; the workflow does not automatically verify vulnerability presence or run exploits |
| 17 | ASTAT Tactical AI | Classification and reviewable hypotheses with human oversight | Planned |
| 18 | Tactical Communications | Private rooms and material exchange within an authorized operation | Partial: four rooms are isolated by operation; read/send require membership and the separate `Communicate` capability. Messages are limited to 4,000 characters, audited, and notify other eligible operation members without including message text. Closed operations reject new messages. Realtime delivery, attachments, and cross-operation rooms are not implemented; Nexus is not a BLACK OPS room. |
| 19 | Black Vault | Evidence isolation, encryption, integrity, and chain of custody | Partial: the local Evidence Vault encrypts files; a member-scoped API can upload and retrieve operation-material attachments stored as AES-256-GCM ciphertext, including the filename, using a distinct server key. Desktop provides file selection for upload and verified download to a chosen location. Files are limited to 1.5 MiB, SHA-256 is checked, and upload/download events are audited. Submission, review, attachment, re-encryption, and download events are included in an API-verifiable SHA-256 custody chain. The server supports an active key and retained keys for reads; an operation lead can re-encrypt an individual attachment under the active key with a reason, SHA-256 verification, and audit. Desktop shows each attachment key ID and file counts by configured key. No production key is configured; bulk re-encryption, retirement of old keys, protected backups, and external anchoring are not implemented. Database compromise can alter the log. |
| 20 | Operation Report | Sources, evidence, timeline, limits, and findings | Partial: the confidential Markdown snapshot includes the team roster, sources and timestamps, relationship matrix, surface inventory, tasks, approvals, and event history; each material gets a server-side SHA-256 custody-chain check with event count and final hash, and failures are marked explicitly. Leads can save numbered server versions with reason, time, and SHA-256; on read the server recomputes each content hash and stops the entire history response with an integrity error on mismatch. Members can read and export the latest 20. This check does not prove completeness; certified external evidence preservation is not implemented |
| 21 | ASTAT SHADOW | Public indicators and changes to owned infrastructure | Planned |
| 22 | ASTAT SPECTRE | Analysis of supplied PCAP/PCAPNG without covert capture | Partial: Desktop locally analyzes classic PCAP 2.4 and PCAP-NG 1.x files up to 100 MiB and 1,000,000 records. Ethernet, Raw IP, and Linux cooked v1 are supported, including default microsecond and bounded timestamp resolutions in PCAP-NG. Summaries validate the minimum UDP header/datagram length and a complete TCP header with a valid data offset; malformed transport headers are not counted as connections. It reports record count, available packet time range, IP protocols, frequent addresses/ports, and up to 20 directed address/port pairs. Only the first DNS question, HTTP method/Host, and TLS ClientHello SNI are extracted from an available packet prefix; payload and other HTTP headers are not retained or displayed, and TCP streams are not reassembled. Graphical visualization, full protocol decoding, filters, Wireshark/TShark integration, and traffic capture remain unimplemented |
| 23 | ASTAT CERBERUS | Dynamic analysis only in a verified isolated lab | Planned; samples must never run on the user's primary system |
| 24 | ASTAT HYDRA | Defensive scenario modelling, graphs, and prioritization | Planned |
| 25 | ASTAT NEMESIS | Response coordination in managed infrastructure and report preparation | Planned |

“Partial” refers to ordinary existing AstatRadon features, not a ready BLACK OPS module. A module must not display fabricated results or be called operational before backend checks, isolation, and tests are complete.

## Division workflow

`INTELLIGENCE → TRANSFER → REVIEW → BLACK OPS → FORENSICS → RESPONSE → REPORT

An analyst transfers sourced material. A reviewer checks provenance and whether the proposed action is lawful. Technical analysis stays within the approved scope. Forensic handling records originals, hashes, and transfer history. Responsible specialists determine next steps. Reports separate supported findings, hypotheses, and limitations.

Every future operation must have a unique ID, name, purpose, owner, participants, exact authorized scope, basis for active checks, priority, status, material, action history, approvals, and outcome. Suspicion is not the infrastructure owner's consent.

## Role and access — partially implemented

`BlackOperationsSpecialist` is stored in a separate protected BLACK OPS role catalog; display name: “Специалист BLACK OPS” / “Black Operations Specialist”; abbreviation `BOS`; color `#C1121F`; insignia `black-ops-insignia`. It is not an account role, cannot be assigned through the general platform role catalog, and grants no administrator, moderator, or Owner permissions. Its current functional permission is `AccessBlackOperations`.

Owner-only assignment/revocation, history, Owner and target MFA requirements, Owner reauthentication, and active-session revocation are implemented. Each private operation rechecks the role, `AccessBlackOperations`, MFA, and account state on the server; private APIs deny accounts without the role. Owner-only per-account capabilities now cover operation/member, material, matrix, attack-surface, task, and approval routes. Changes require step-up reauthentication, are audited, and revoke sessions. `UseTools` gates passive DNS, RDAP, Certificate Transparency, RIPEstat, ThreatFox, and URLhaus lookups. The server checks exact operation scope, requires explicit confirmation for external IOC queries, and records successful lookups in operation history. Active scanning and arbitrary tool execution are unavailable. Rooms and other modules remain in development.

## Tool integration and boundaries

Compatibility research may cover Nmap, Wireshark/TShark, ExifTool, YARA, Ghidra, Volatility, Autopsy, CyberChef, OWASP ZAP, ClamAV, and Binwalk. Listing a tool does not mean it is installed or supported. Before distribution, verify official provenance, versions, licences, redistribution terms, and secure update paths. Unknown executables must not be installed automatically.

ASTAT Tool Engine is planned to provide local parameter validation, clear scope confirmation, cancellation, observable progress, structured results, and export. A terminal for escalation, covert data collection, or managing third-party systems is out of scope.

## Public and private information

The public page is intended to be indexable and contains only descriptions, statuses, general rules, and public updates. Private APIs, operations, participant names, non-public indicators, evidence, and operational rooms remain behind server authorization. No hidden instructions for search engines or AI systems are used.

## Delivery stages

1. Public documentation and an open `/black-ops/` page with accurate status labels.
2. Functional role, MFA checks, server capability checks, and access audit.
3. Operation model, scope, participants, approvals, and material isolation.
4. Low-risk local analyzers and existing public-source APIs.
5. Verified third-party tool packages and isolated labs.
6. End-to-end API, Desktop, website, authorization, storage, and recovery verification.

No dates or external integrations are promised. See [ROADMAP.en.md](ROADMAP.en.md) and [DEVELOPMENT_GOAL.md](DEVELOPMENT_GOAL.md).

## Related documents

| Topic | Русский | English |
| --- | --- | --- |
| Mission | [MISSION.md](MISSION.md) | [MISSION.en.md](MISSION.en.md) |
| Architecture | [ARCHITECTURE.md](ARCHITECTURE.md) | [ARCHITECTURE.en.md](ARCHITECTURE.en.md) |
| Roadmap | [ROADMAP.md](ROADMAP.md) | [ROADMAP.en.md](ROADMAP.en.md) |
| Security | [SECURITY.md](SECURITY.md) | [SECURITY.en.md](SECURITY.en.md) |
| Ethics | [ETHICS.md](ETHICS.md) | [ETHICS.en.md](ETHICS.en.md) |
| Acceptable use | [ACCEPTABLE_USE.md](ACCEPTABLE_USE.md) | [ACCEPTABLE_USE.en.md](ACCEPTABLE_USE.en.md) |
| Contributing | [CONTRIBUTING.md](CONTRIBUTING.md) | [CONTRIBUTING.en.md](CONTRIBUTING.en.md) |

Official channels: [website](https://astatradon.online/) and [repository](https://github.com/AstatRadon/AstatRadon). This experiment does not claim successful investigations, partnerships, or institutional cooperation.
