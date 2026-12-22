# Black Vault server key configuration

Black Vault reads server-side key configuration only from the API process configuration. Do not put key values in Git, application settings files, logs, support tickets, or Desktop configuration.

## Multi-key configuration

Configure one active key ID and one or more retained keys:

```text
Security__BlackVault__ActiveKeyId=current-2026-12
Security__BlackVault__Keys__current-2026-12=<base64 of exactly 32 random bytes>
Security__BlackVault__Keys__legacy-v1=<previous base64 key, when existing files use it>
```

IDs are 1–32 ASCII letters, digits, underscores, or hyphens. The selected active key encrypts new attachments. The stored key ID selects the key used to decrypt each existing attachment. The API fails closed when the active ID is missing, any configured key is malformed, or a stored file references an unavailable key.

Existing deployments using `Security__BlackVaultEncryptionKey` remain supported as key ID `legacy-v1`. When moving to the key ring, retain that exact key under `Security__BlackVault__Keys__legacy-v1` until every old attachment has been safely re-encrypted and restored from backup in a verified exercise.

## Rotation boundary

Adding a new key and changing `ActiveKeyId` moves new writes to the new key while retained older keys continue to decrypt existing records. This is overlap support, not complete key retirement: the application does not yet include a bulk re-encryption/retirement workflow. Do not remove an old key while any stored record references it. A missing key makes the affected attachment unavailable.

Production key provisioning, protected backup and restore, and a tested re-encryption/retirement procedure are not configured or completed. No key values belong in this document.
