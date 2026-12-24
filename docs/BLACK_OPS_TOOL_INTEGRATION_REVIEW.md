# BLACK OPS professional-tool integration review

**Reviewed:** 2026-12-24
**Scope:** preliminary source, license, and packaging review for the 12 tools named in Stage 5 of the BLACK OPS experiment. This is an engineering intake record, not a legal opinion or a release authorization.

No additional tool was installed or bundled during this review. A permissive upstream license alone does not establish that a complete Windows package, its dependencies, runtime, signatures, or data feeds may be redistributed in the AstatRadon portable archive.

| Tool | Upstream evidence | Current AstatRadon state | Packaging/integration gate |
| --- | --- | --- | --- |
| Nmap | [Nmap legal notice](https://nmap.org/book/man-legal.html), [Npcap OEM redistribution](https://npcap.com/oem/redist) | Not installed or bundled. Arsenal shows `nmap_oem_required`; the .NET TCP connect audit is separate. | Obtain applicable Nmap/NPSL and Npcap OEM permissions before bundling or embedding. |
| Wireshark | [Wireshark developer licensing and packaging guide](https://www.wireshark.org/download/docs/Wireshark%20Developer%27s%20Guide.pdf) | Not integrated; SPECTRE is a separate bounded local PCAP reader. | Wireshark is GPLv2-or-later; inspect and satisfy source/notices obligations for the exact build. Windows installers may include Npcap and USBPcap, whose terms require a separate component review. |
| TShark | Same [official Wireshark licensing guide](https://www.wireshark.org/download/docs/Wireshark%20Developer%27s%20Guide.pdf) | Not integrated. | TShark belongs to the Wireshark project; treat its version and dependencies as the same GPL and package review, including whether Npcap is actually needed for offline-file analysis. |
| ExifTool | [ExifTool upstream repository and license](https://github.com/exiftool/exiftool) | Not integrated; the app has a narrower local JPEG EXIF reader. | ExifTool is redistributable under Perl's Artistic License or GPL terms. Select a distribution mode, audit required Perl/runtime files and notices, and verify offline behavior before adding it. |
| YARA | [VirusTotal YARA license](https://github.com/VirusTotal/yara/blob/master/COPYING) | Partial local YARA 4.6.0 scanner is bundled with its BSD-3-Clause license text. | Preserve copyright, conditions, and disclaimer. Record the exact upstream release/source revision and binary SHA-256; a version string alone does not prove binary provenance. |
| Ghidra | [NSA Ghidra license](https://github.com/NationalSecurityAgency/ghidra/blob/master/LICENSE), [NOTICE](https://github.com/NationalSecurityAgency/ghidra/blob/master/NOTICE) | Not integrated. | Apache-2.0 is the project primary license, but upstream documents module-specific third-party licenses and a Java 25 runtime requirement. Audit the selected release's `LICENSE.txt` files, notices, runtime, footprint, and known advisories. |
| Volatility 3 | [Volatility 3 VSL](https://github.com/volatilityfoundation/volatility3/blob/develop/LICENSE.txt), [project installation/dependency details](https://github.com/volatilityfoundation/volatility3) | Not integrated. | The custom VSL requires publication of source for covered additions, including software designed to run Volatility and parse results. Review that obligation against the proposed wrapper and dependency set before distribution. |
| Autopsy | [Autopsy repository README and embedded-software inventory](https://github.com/sleuthkit/autopsy) | Not integrated. | Autopsy core is Apache-2.0, while its README lists bundled components under other licenses, including runtime and libraries. Review the exact release inventory and redistribution terms rather than treating the core license as sufficient. |
| CyberChef | [CyberChef license](https://github.com/gchq/CyberChef/blob/master/LICENSE), [package manifest](https://github.com/gchq/CyberChef/blob/master/package.json) | Not integrated. | Apache-2.0 applies to the project; review third-party notices and the built web bundle's dependency inventory. Prefer a pinned offline build if pursued. |
| OWASP ZAP | [ZAP license](https://github.com/zaproxy/zaproxy/blob/main/LICENSE), [upstream legal notice](https://github.com/zaproxy/zaproxy/blob/main/LEGALNOTICE.md) | Not integrated. | Apache-2.0 project license, with a substantial component list containing additional licenses (including LGPL and GPL-with-classpath-exception entries). Audit the exact package before redistribution. |
| ClamAV | [Cisco Talos licensing and component notes](https://github.com/Cisco-Talos/clamav) | Not integrated. | GPLv2 project with third-party components and signature database/update considerations. Determine distribution model, notices/source obligations, database provenance, offline update policy, and package size. |
| Binwalk | [ReFirmLabs Binwalk repository and license](https://github.com/ReFirmLabs/binwalk) | Not integrated. | Upstream project is MIT-licensed, but build and extraction workflows depend on additional components. Pin a release, audit its dependency licenses and extraction subprocesses, and test safely on bounded local samples. |

## Decision

Keep the current portable release free of new external tools until the selected version, source provenance, dependency notices, execution isolation, output schema, cancellation, and redistribution terms are verified. The current Nmap block is a specific permission requirement. Other entries are engineering/package-review gates, not claims that their upstream projects prohibit use.

## Verification basis

- The current source tree bundles `src/AstatRadon.Desktop/Assets/Tools/YARA/yara64.exe` and its `LICENSE.txt`. The observed binary SHA-256 is `6B4897B945F408080645EC06E2D2540F067A57A68D5E5830781CDC1D88FC41E2`; no upstream revision/hash manifest was found in the repository, so this digest identifies the local file but does not independently establish its upstream provenance.
- The local development environment did not contain Nmap at the previous check; this review did not install it.
- No other tool was represented as integrated based on license research alone.
