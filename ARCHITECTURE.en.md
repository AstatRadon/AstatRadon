# Architecture principles

AstatRadon remains one Desktop, website, and ASP.NET Core API system with shared identity and PostgreSQL. BLACK OPS does not create parallel accounts or uncontrolled server-side stores.

- **Clients:** native Desktop for local work; the website for public information and existing web capabilities.
- **Backend:** the sole authority for roles, permissions, operation scope, approvals, and shared-material access.
- **Isolation:** each item and request is tied to an operation; the backend checks operation membership and permission on every access.
- **Local processing:** heavy analysis is primarily local; source files are not uploaded automatically.
- **Audit:** record actor, target, action, result, reason, and time, never passwords, tokens, or secret values.
- **Distribution:** third-party tools require provenance and licence review. Unknown binaries must not be installed.
- **Recovery:** safe migrations, backups, retention limits, and verified restoration are required for critical data.

Trust workflow: `INTELLIGENCE → TRANSFER → REVIEW → BLACK OPS → FORENSICS → RESPONSE → REPORT`. A planned interface is not a completed API. [Русский](ARCHITECTURE.md).
