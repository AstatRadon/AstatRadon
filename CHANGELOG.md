# Changelog

## 0.4.83 · 2026-11-30

- Desktop and Website send DNS, RIPEstat IP/ASN, and domain RDAP lookups in bounded JSON request bodies. Validated GET compatibility remains available.
- RIPEstat ASN identifiers are normalized to the public `AS<number>` form.
- The website download manifest and six archive chunks match the 0.4.83 Windows x64 portable release.
- The production API package includes a Linux x64 app host and runs on ASP.NET Core Runtime 10.0.15.
- API integration checks passed against an isolated PostgreSQL database, including access control, chat/forum/support, privacy, Academy/CTF progression, DNS, RIPEstat and RDAP redaction.
- Email registration, code confirmation, login, refresh, logout and token revocation passed using local Mailpit; no real mail was sent.
- Production deployment completed after a verified database backup and additive schema migration. The public site, release catalog, health endpoint, email route and DNS lookup were checked after the switch.

Release artifacts:

- Windows x64 package SHA-256: `A72B9FB8793C73123C723607A438A697E0E44B5818A154962025CECEB905DD4B`.
- Website package SHA-256: `34C193800CFC16C3A0F0416E14C60819A0BF71F3CBE47F33D310BCB0902F0027`.
- Server preparation package SHA-256: `33D348320B2762EE20534CD720EBCA80BDA5F71B70D688AAD8EA5A1200976F32`.
- Production backup: `/srv/astatradon/backups/release-20261130T091357Z`.

## 0.4.82

- DNS, RIPE IP/ASN and RDAP lookups use JSON POST bodies in the desktop, website tools and browser workspace. The backend validates and caches requests; GET compatibility remains for older clients.
