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

## Controlled per-file re-encryption

Adding a new key and changing `ActiveKeyId` moves new writes to the new key while retained older keys continue to decrypt existing records. An operation lead with `ReviewMaterials` can request a per-file re-encryption through `POST /black-ops/operations/{operationId}/materials/{materialId}/file/rekey` with a required reason. The server locks the material, decrypts with its recorded key, verifies stored byte count and SHA-256, encrypts under the active key, and commits the new key ID, audit record, and custody-chain event atomically. A failed verification leaves the stored ciphertext unchanged. The Desktop has no re-encryption control and there is no bulk workflow.

Do not remove an old key until every affected attachment has been re-encrypted and downloaded/verified from a verified backup exercise. The application does not yet offer a complete retirement checklist or enumerate old-key references. A missing key makes the affected attachment unavailable.

An account with `ManageOperations` can call `GET /black-ops/vault/key-usage` for a no-store summary of configured/active key IDs and the number of file rows referencing each ID, including unconfigured IDs still found in storage. The response never includes key values, filenames, material IDs, or ciphertext. A zero count is an operational signal only; it does not replace backup verification or a deployment/configuration review.

Production key provisioning, protected backup and restore, and a tested re-encryption/retirement procedure are not configured or completed. No key values belong in this document.
