<p align="center"><img src="Assets/Logo150.png" width="88" alt="AstatRadon logo"></p>

# AstatRadon — Cybersecurity Workspace

**Windows x64 · 0.5.0 Beta · Community Edition**

[Русский](README.md) · [Official website](https://astatradon.online/) · [Downloads](https://astatradon.online/#download)

AstatRadon is a desktop workspace for security practitioners and developers. It combines local analysis, investigations, community features and account access in a WinUI application backed by a shared API.

## ASTAT BLACK OPS

**EXPOSE THE THREAT. FOLLOW THE EVIDENCE.**

BLACK OPS is an experimental direction for authorized digital investigations, threat research and team coordination. The development branch contains partial workflows. Availability in the published beta is not guaranteed.

![Preview of the experimental BLACK OPS public page](docs/assets/black-ops-hero-en.png)

[25 modules and their status](BLACK_OPS.en.md) · [Mission](MISSION.en.md) · [Architecture](ARCHITECTURE.en.md) · [Roadmap](ROADMAP.en.md)

## Available workspace

- Arsenal provides local utilities and public DNS, RDAP and IP context.
- Investigations stores local notes, indicators and relationships.
- Nexus, Dispatch, Identity, Academy and Support connect to the shared platform.
- External sources may receive the indicator explicitly submitted to them. Availability depends on the provider.

## Security and use

Use the platform only with authorization. Local sensitive material should remain on the device unless explicitly shared. See [Security](SECURITY.en.md), [Ethics](ETHICS.en.md), [Acceptable use](ACCEPTABLE_USE.en.md) and [Trust](TRUST.md).

## Installation

Download the Windows x64 beta from the official website. Compare its SHA-256 with the published release manifest before extracting the archive. The beta remains subject to acceptance testing. No purchase is required for available basic features.

## Development

The solution is AstatRadon.sln. Install the .NET SDK specified by the project and build in Release configuration. See [Contributing](CONTRIBUTING.en.md) and [GitHub Actions](https://github.com/AstatRadon/AstatRadon/actions) for verification.
