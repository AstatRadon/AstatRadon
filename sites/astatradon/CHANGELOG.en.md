## HYDRA — публичное описание сравнения

RU/EN страницы и документация описывают экспорт сравнения и проверку исходных оценок. Проверки публичных страниц прошли.

## 2026-12-29 · BLACK OPS

Desktop source now includes a navigable SPECTRE timeline with accessible labels. HYDRA validates imported scenario format and checks cancellation before reading. This update has not been deployed to production.

## ASTAT BLACK OPS — ASTAT Terminal approved folder scope · 2026-12-24

## ASTAT BLACK OPS — ASTAT Terminal streaming read limits · 2026-12-24

cat and SHA-256 now enforce limits against bytes actually read: 64 KiB for text and 100 MiB for hashes. Reads stop at the boundary, and large files are not loaded entirely into memory.


## ASTAT BLACK OPS — ASTAT Terminal revalidates the lab root · 2026-12-24

Before each command, ASTAT Terminal now rechecks that the selected root folder still exists and has not become a reparse point after selection. If the directory disappears, command execution is rejected. This reduces the chance of root substitution between actions, but does not eliminate every possible local filesystem race or prove directory ownership.

Verification: Release solution build had 0 warnings/errors; ServerChecks passed 124 checks; Desktop Smoke passed 241, including the missing-root case; all 12 available Website/site-tool regression scripts passed; `git diff --check` passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-root-recheck-20261224-r10-win-x64.zip`: 151,009,522 bytes, SHA-256 `A8B03E9C3C0F42F07B21A54A4B33BF3F9E03EFCF2AE6682C0AC2AFA39E20CEE9`; 825 entries, one launcher, one `files.tsv`, no PDB; `--inspect` exited 0. GitHub Quality [#1558](https://github.com/AstatRadon/AstatRadon/actions/runs/51502233653) passed Windows Release/regressions and PostgreSQL API integration. Russian/English public page source and project docs are updated; nothing was deployed to production.

ASTAT Terminal commands now require the selected local folder SHA-256 to appear explicitly in the approved operation scope as `local-folder-sha256:<digest>`. Desktop displays the token and copies it for inclusion in scope. The server checks exact equality while holding the operation/member lock; a mismatch does not create an authorized-command audit entry. Paths, arguments, file contents, and output remain local. The digest binds authorization to the path but does not prove ownership or folder contents.

Verification: Release build had 0 warnings/errors; ServerChecks passed 124 checks; Desktop Smoke passed 240; all 78 Website/site-tool regressions, the public legal gate, and PowerShell integration-script syntax passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-terminal-approved-scope-20261224-r9-win-x64.zip`: 151,009,457 bytes, SHA-256 `F5D2197D81919574163A63636582F01497BEA9B88E0C42900D1AAD40F926F15A`; 825 entries, one launcher, one manifest, no PDB; launcher `--inspect` exited 0. GitHub Quality [#1529](https://github.com/AstatRadon/AstatRadon/actions/runs/51497373281) passed Windows Release/regressions and full PostgreSQL integration, including the denied out-of-scope folder fingerprint case. Production and live Website were not changed.

## ASTAT BLACK OPS — YARA provenance confirmed · 2026-12-24

Matched the bundled YARA 4.6.0 executable to VirusTotal's official signed `v4.6.0` release. The Windows x64 archive `yara-4.6.0-2443-win64.zip` (2,238,893 bytes) matched its published SHA-256 `5E7124F173ED442458429AC0F79A4DB2C024CC183C595737D477A7575D81E6DC`. The extracted `yara64.exe` SHA-256 matched the bundled binary: `6B4897B945F408080645EC06E2D2540F067A57A68D5E5830781CDC1D88FC41E2`. This confirms the file matches that release; review of remaining dependencies and the complete package terms is still required. Russian and English public BLACK OPS pages and the site regression were updated. Release build passed with 0 warnings/errors; ServerChecks passed (124 PASS lines), Desktop Smoke passed (240 PASS lines), and all 78 Website/site-tool regressions passed. Portable x64 `artifacts/AstatRadon-0.5.0-blackops-yara-provenance-20261224-r7-win-x64.zip`: 151,009,110 bytes, SHA-256 `F9FAAF2EB0DE1C7079AEE6385A4EE1ABD6D93EE4560616A1E48CF4C95014F757`; 825 entries, one launcher, one manifest, one YARA binary, no PDB. GitHub Quality [#1526](https://github.com/AstatRadon/AstatRadon/actions/runs/51491189010) passed Windows Release/regressions and full PostgreSQL integration.


## ASTAT BLACK OPS — ASTAT CERBERUS guest-only monitoring · 2026-12-23

Added a bounded guest monitor to the Windows Sandbox profile for process changes, top-level files in four folders, and four Run/RunOnce keys, capped at five minutes or 10,000 events. Starting the staged copy requires the exact `RUN` input inside Sandbox. The report remains in the guest and is destroyed when Sandbox closes. A complete continuous monitor and VM snapshots are not available.
## 2026-12-24 · ASTAT SPECTRE: bounded TCP assembly

Added local assembly of contiguous TCP prefixes, limited to 256 flows and 16 KiB per flow. A gap stops analysis for the flow; retransmissions and overlaps are ignored. Smoke covers HTTP assembly in PCAP/PCAP-NG and gap handling.


## 2026-12-24 · ASTAT BLACK OPS: Nmap integration blocker

Nmap is absent from the local development environment. The official Nmap terms require separate permission to redistribute Windows packages containing Npcap; embedding Nmap technology needs NPSL/OEM review. No installation or bundling was performed. Arsenal now shows Nmap as unavailable with the reason; the existing bounded .NET TCP connect audit is not labelled Nmap. GitHub and bilingual public site descriptions and a regression check were updated. Production was unchanged.

GitHub Quality [#1522](https://github.com/AstatRadon/AstatRadon/actions/runs/51484071316) passed Windows Release/regressions and full PostgreSQL integration. Commit da7172c5be1001b1c370ec661b33eae73f5cc70f was pushed to GitHub; production site and API were not deployed.


## 2026-12-24 · ASTAT BLACK OPS: preliminary tool license review

Added an official-source matrix for all 12 Stage 5 tools, separating project licenses from bundled dependency, runtime, provenance, and packaging checks. The review records Wireshark/TShark GPLv2-or-later and optional Npcap/USBPcap terms; ExifTool's Perl license options; Ghidra's Apache-2.0 primary license, module notices, and Java 25 requirement; Volatility 3's VSL source-publication conditions for some additions/wrappers; Autopsy/CyberChef/ZAP component review; ClamAV GPLv2; and Binwalk's MIT license plus dependency gate. Existing YARA includes its BSD-3-Clause text; local binary SHA-256 is recorded, while upstream provenance remains unverified. No tool was installed or added to the package. RU/EN README, GitHub module docs, public site source links, and a site regression were updated. Production was unchanged.
GitHub Quality [#1524](https://github.com/AstatRadon/AstatRadon/actions/runs/51487447860) passed Windows Release/regressions and full PostgreSQL integration. Commit 3f1023e72110670c274197a70365edbae068416 was pushed; production site and API were not deployed.