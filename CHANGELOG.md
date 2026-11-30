# Changelog

## 0.4.83 · 2026-11-30

- Desktop and Website now send DNS, RIPEstat IP/ASN, and domain RDAP lookups in bounded JSON request bodies; validated legacy GET endpoints remain available.
- RIPEstat ASN resource values are normalized to the public `AS<number>` format.
- Website release metadata and downloadable chunks are synchronized with the 0.4.83 Windows x64 portable package.
- Server bundle includes a Linux x64 framework-dependent app host for the production systemd service.
- Verified against an isolated PostgreSQL database: Community API access rules, chat/forum/support flows, profile privacy, Academy/CTF progression, DNS record allowlist, RIPE IP/ASN, and redacted RDAP responses.
- Verified email registration, code confirmation, sign-in, session refresh, sign-out, and refresh-token revocation using local Mailpit; no real messages were sent.

## 0.4.82

- DNS, RIPE IP/ASN and RDAP lookups were moved to JSON POST bodies for desktop, website tools and browser workspace clients. The backend validates and caches requests; GET compatibility remains for older clients.
