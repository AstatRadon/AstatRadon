<p align="center"><img src="Assets/Logo150.png" width="88" alt="AstatRadon"></p>

# AstatRadon Intelligence Platform

**An experimental platform for digital intelligence, security research, and digital forensics.**

[Official website](https://astatradon.online/) · [ASTAT BLACK OPS](https://astatradon.online/black-ops/en/) · [Русский](README.md) · [Roadmap](DEVELOPMENT_ROADMAP.md)

## Mission

AstatRadon brings together tools for public information research, local analysis of digital artifacts, education, and specialist coordination. Its experimental ASTAT BLACK OPS direction explores a verifiable workflow connecting digital intelligence, evidence, authorized security research, and incident response.

**EXPOSE THE THREAT. FOLLOW THE EVIDENCE.**

The platform is intended for lawful investigations and work on systems that are owned or explicitly authorized. Suspicion does not grant permission to access another party's systems.

## Product today

AstatRadon is a native Windows x64 WinUI 3 application and public website backed by a shared ASP.NET Core API and PostgreSQL. Existing sections include Workspace, Arsenal, local Investigations, Nexus, Dispatch, Identity, Academy, Achievements, Releases, Support, and administration. Implemented capabilities and constraints are documented in [implementation status](IMPLEMENTATION_STATUS.md); a proposal is not presented as a completed feature.

### Existing capabilities relevant to BLACK OPS

- DNS, RDAP, and public IP/ASN context through shared API routes with source attribution and availability reporting.
- Local investigation notes, IOCs, relationships, and events stored on the device.
- Selected-file inspection, SHA-256 hashing, and a local encrypted Evidence Vault with integrity verification.
- Local YARA 4.6.0 static scanning for one selected file; after separate confirmation, its report may be submitted as a hypothesis to an active operation. The server enforces SubmitMaterials and audits the material; the sample and local path are not uploaded.
- Public NVD/CISA KEV information and configured IOC sources; unavailable integrations are labelled as unavailable.
- Learning content and isolated exercises using supplied demonstration data.

## ASTAT BLACK OPS experiment

BLACK OPS is under active development; part of its server foundation and Operation Center is implemented. The `BlackOperationsSpecialist` role is checked server-side with MFA and separate capabilities. The Owner assigns access, which does not grant administrator privileges. Members can work with assigned operations, materials, the target matrix, manual inventory, tasks, and approvals. Network Recon provides passive DNS, RDAP and Certificate Transparency for an exact domain in an active operation's scope, plus RIPEstat and PTR reverse DNS for a public IP exactly listed in scope. Requests are audited; PTR does not establish ownership or attribution. This does not mean all 25 modules or a complete operational system are ready. Existing accounts and backend remain in use.

In Attack Surface Analyzer, a selected name from a passive Certificate Transparency result can be saved to the operation's manual inventory as a low-confidence lead with observation time and a crt.sh link; it is not treated as a confirmed host or owner. Network Recon also offers passive PTR reverse-DNS lookup only for a public IP exactly listed in an active operation's authorized scope; the request is audited and does not establish ownership or attribution. The [BLACK_OPS.md](BLACK_OPS.en.md) catalog describes all 25 modules, their current status, authorization boundaries, and delivery stages. Architecture, safety, ethics, and contribution documents are linked there in Russian and English. The preliminary licensing and packaging review for Stage 5 tools is in the [integration matrix](docs/BLACK_OPS_TOOL_INTEGRATION_REVIEW.md).

## The 25 modules

1. Operation Center — partial operation workflow with prioritized tasks and optional UTC deadlines, lead-managed audited deadline changes, reassignment limited to the operation team, approvals, action history, and seven task sequences, including responsible incident handoff preparation that performs no automatic system isolation or blocking.
2. Intelligence Transfer — controlled transfer of material.
3. Target Matrix — artifacts and verifiable relationships.
4. Attack Surface Analyzer — explicitly authorized infrastructure inventory, audited assessment revisions, and manual saving of sourced and timed DNS observations as leads.
5. Vulnerability Hunter — version matching for CVE, CVSS, CISA KEV, and EPSS.
6. Exploit Laboratory — isolated educational research.
7. ASTAT Terminal — local labs and authorized servers.
8. Network Recon — DNS, RDAP, ASN, and authorized-resource diagnostics.
9. Reverse Engineering Lab — static file analysis.
10. Malware Analysis — local static inspection, SHA-256, and bounded YARA scanning; no isolated lab or automated verdict.
11. Credential Security Lab — local checks for a user's own password, a manual policy self-assessment, storage-metadata review, and one bounded exercise against a fixed synthetic PBKDF2-SHA256 sample; real hashes are not accepted and results do not prove security.
12. Web Attack Simulator — local synthetic models for SQL Injection, XSS, SSRF, IDOR, and CSRF; no network or attack-code execution.
13. Digital Forensics — lawfully obtained digital artifacts.
14. IOC Hunter — indicator matching against lawful sources.
15. Red Team Simulator — lab-only MITRE ATT&CK scenarios.
16. Operation Workflow — tasks, checks, and approvals. Seven audited sequences are available: evidence intake, manual exact-version/CVE triage, passive DNS triage, response planning, forensic acquisition, static sample triage with SHA-256 and independent review, and responsible incident handoff preparation with recipient checks, data minimization, and independent approval. No external message is sent automatically. Static triage does not execute or externally submit samples; forensic acquisition does not collect device data or establish provenance or legal admissibility.
17. ASTAT Tactical AI — the user selects up to 25 independently accepted records, reviews the bounded prompt, and separately chooses whether to copy it. A manually pasted response can be checked locally for required sections and references to selected IDs; this does not verify claims. The app does not call a model or transmit data automatically.
18. Tactical Communications — private rooms and material exchange.
19. Black Vault — partial: the API and Desktop support one attachment up to 1.5 MiB per operation material; the server stores file and filename as AES-256-GCM ciphertext, verifies SHA-256, audits transfer, and includes attachment/download events in the verifiable custody chain. When a material declares a SHA-256 digest, the server accepts only an attachment with that same digest. The server supports an active key and retained keys for older files; an operation lead can re-encrypt one attachment under the active key with a reason, SHA-256 verification, and audit. Desktop shows each attachment key ID and file counts by configured key. No production key is configured; bulk re-encryption, old-key retirement, protected backup, and external anchoring remain open.
20. Operation Report — confidential draft and numbered server versions with SHA-256 and read-time content verification; mismatches fail the history response. Hash verification does not prove completeness, and certified external preservation is not implemented.
21. ASTAT SHADOW — public indicator and owned infrastructure monitoring; on-demand DNS and Certificate Transparency snapshots are partially implemented for exact operation scope.
22. ASTAT SPECTRE — partial local classic PCAP 2.4 and PCAP-NG 1.x analysis with protocol, address, and directed connection summaries; TCP/UDP/ICMPv4/ICMPv6, exact IP address, and/or port filters run during the file scan; declared IP packet lengths and minimum UDP/TCP header lengths are validated, IPv6 extension-header parsing is bounded, and DNS question, HTTP Host, and TLS SNI are extracted from available packet prefixes without storing payload; non-initial IPv4/IPv6 fragments are not interpreted as transport headers, contiguous TCP prefixes are locally reassembled with limits of 256 streams and 16 KiB per stream; gaps stop analysis of that flow, while retransmitted and overlapping segments are ignored, and full protocol decoding and traffic capture are not implemented.
23. ASTAT CERBERUS — partial: locally prepares a Windows Sandbox profile with networking and host redirections disabled, a read-only sample copy, and its SHA-256; it never launches the sample. Dynamic monitoring and VM snapshots are not implemented.
24. ASTAT HYDRA — partial local graph of a synthetic MITRE ATT&CK tabletop and prioritization of manually marked detection gaps; real systems are not assessed.
25. ASTAT NEMESIS — partial audited response workflow and local review of up to eight options with manual ratings, decision rationale and recorded follow-up results; no automatic isolation, blocking, or sending.

See [BLACK_OPS.en.md](BLACK_OPS.en.md) for precise status and usage boundaries. Active testing, sample execution, and external-tool integrations are not considered implemented until isolation, authorization, validation, and audit controls exist.

## Workflow and architecture

`INTELLIGENCE → TRANSFER → REVIEW → BLACK OPS → FORENSICS → RESPONSE → REPORT`

Desktop performs heavy local analysis. The backend owns shared identity, server authorization, approvals, communications, and audit. Operation data and evidence must be isolated by operation. Scope, basis for authorized checks, participants, approvals, actions, and outcomes are recorded. See [ARCHITECTURE.md](ARCHITECTURE.md).

## Build

Check the official website for the actual published version, channel, and SHA-256 of available packages. Development requires .NET SDK 10 and Node.js 22 for the website:

```powershell
dotnet build AstatRadon.sln -c Release
dotnet run --project tests/AstatRadon.ServerChecks/AstatRadon.ServerChecks.csproj -c Release
dotnet run --project tests/AstatRadon.Smoke/AstatRadon.Smoke.csproj -c Release
```

See `scripts/` for isolated API and mail integration checks. Never put server secrets in clients, source control, or logs.

## Safety and responsible use

BLACK OPS prohibits unauthorized access, credential theft, covert surveillance, sabotage, and retaliation. Active checks require a verified scope and authorization basis. Unknown files must not run on the user's primary system. Public findings must distinguish facts, hypotheses, data provenance, and methodological limits. Read [SECURITY.md](SECURITY.md), [ETHICS.md](ETHICS.md), and [ACCEPTABLE_USE.md](ACCEPTABLE_USE.md).

## History and status

The product evolves as one Desktop + Website + API platform. Current features and limitations are tracked in [CHANGELOG.md](CHANGELOG.md) and [IMPLEMENTATION_STATUS.md](IMPLEMENTATION_STATUS.md). BLACK OPS remains experimental: selected operation, access, material, matrix, task, approval, report, and communication workflows are partially implemented; the full division and all 25 modules are not complete. The roadmap is not a promise of dates, integrations, or investigative outcomes.

## Screenshots

The public experiment page is shown below in Russian and English. These safe captures contain only the public description; no private features or user data are shown.

![ASTAT BLACK OPS public page in Russian](docs/assets/black-ops-hero-ru.png)

![ASTAT BLACK OPS public page in English](docs/assets/black-ops-hero-en.png)

## Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md), the security requirements, and test-data rules before contributing. Do not submit real secrets, personal information, or restricted investigation material.

## Public trust

[Trust center](https://astatradon.online/trust/en/) · [Privacy audit](TRUST.md) · [Transparency](TRANSPARENCY.md) · [Release verification](docs/RELEASE-PROVENANCE.md)

Available basic features are free. No payment system is connected. Legal drafts require owner approval.
