# Contributing to AstatRadon

Contributions must preserve the existing architecture, data, API, and Desktop/Website compatibility. Discuss large changes before implementation and identify which product areas change.

- Distinguish implemented, partial, and planned work; do not invent metrics, outcomes, integrations, or partnerships.
- Authorization changes require backend checks, negative IDOR/RBAC tests, and audit coverage.
- Use only synthetic or publicly permitted fixtures for investigation data; never add real secrets or personal information.
- Do not add binary tools without checking official provenance, version, licence, and redistribution terms.
- Update tests, `CHANGELOG.md`, and `IMPLEMENTATION_STATUS.md`; for Black Ops also update `DEVELOPMENT_GOAL.md`.
- Run applicable checks and a Release build before handoff. Production publishing requires a separate release process and recovery verification.

See [SECURITY.en.md](SECURITY.en.md), [ETHICS.en.md](ETHICS.en.md), [ACCEPTABLE_USE.en.md](ACCEPTABLE_USE.en.md), and [Русский](CONTRIBUTING.md).
