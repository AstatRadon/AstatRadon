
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