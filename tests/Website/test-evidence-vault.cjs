const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const { webcrypto } = require('node:crypto');

const sourceRoot = path.resolve(__dirname, '../../sites/astatradon/src/workspace');
const context = vm.createContext({
  Blob,
  TextDecoder,
  TextEncoder,
  crypto: webcrypto,
  console,
});
vm.runInContext(fs.readFileSync(path.join(sourceRoot, 'evidence-vault.js'), 'utf8'), context);

function fileFrom(blob, name, type = 'application/octet-stream') {
  return { name, type, size: blob.size, arrayBuffer: () => blob.arrayBuffer() };
}

async function main() {
  const vault = context.astatEvidenceVault;
  assert.ok(vault, 'vault API should load');
  const originalBytes = new TextEncoder().encode('private evidence payload\n');
  const originalBlob = new Blob([originalBytes]);
  let encryptionInputBuffer;
  const original = {
    name: 'case-evidence.txt', type: 'text/plain', size: originalBlob.size,
    arrayBuffer: async () => { encryptionInputBuffer = await originalBlob.arrayBuffer(); return encryptionInputBuffer; },
  };
  const encrypted = await vault.encrypt(original, 'correct horse battery staple');
  assert.ok([...new Uint8Array(encryptionInputBuffer)].every(value => value === 0), 'unencrypted input buffer should be wiped after encryption');
  const encryptedBytes = new Uint8Array(await encrypted.blob.arrayBuffer());
  assert.match(encrypted.name, /^evidence-[0-9a-f-]+\.arve$/i, 'download name should not reveal the original filename');
  assert.equal(new TextDecoder().decode(encryptedBytes.slice(0, 5)), 'ARVE1');
  assert.equal(new TextDecoder().decode(encryptedBytes).includes(original.name), false, 'original filename must be encrypted');

  let decryptionInputBuffer;
  const encryptedFile = {
    name: encrypted.name, type: 'application/octet-stream', size: encrypted.blob.size,
    arrayBuffer: async () => { decryptionInputBuffer = await encrypted.blob.arrayBuffer(); return decryptionInputBuffer; },
  };
  const decrypted = await vault.decrypt(encryptedFile, 'correct horse battery staple');
  assert.ok([...new Uint8Array(decryptionInputBuffer)].every(value => value === 0), 'encrypted container input buffer should be wiped after decryption');
  assert.equal(decrypted.name, original.name);
  assert.equal(decrypted.blob.type, original.type);
  assert.deepEqual(new Uint8Array(await decrypted.blob.arrayBuffer()), originalBytes);

  let failedDecryptInputBuffer;
  const failedDecryptFile = {
    name: encrypted.name, type: 'application/octet-stream', size: encrypted.blob.size,
    arrayBuffer: async () => { failedDecryptInputBuffer = await encrypted.blob.arrayBuffer(); return failedDecryptInputBuffer; },
  };
  await assert.rejects(() => vault.decrypt(failedDecryptFile, 'wrong passphrase'), /неверен или контейнер повреждён/);
  assert.ok([...new Uint8Array(failedDecryptInputBuffer)].every(value => value === 0), 'container buffer should be wiped after a rejected passphrase');

  const mismatchedBytes = new TextEncoder().encode('payload larger than reported size');
  const mismatchedFile = { name: 'mismatch.txt', type: 'text/plain', size: 1, arrayBuffer: async () => mismatchedBytes.buffer };
  await assert.rejects(() => vault.encrypt(mismatchedFile, 'correct horse battery staple'), /изменился во время чтения/);
  assert.ok(mismatchedBytes.every(value => value === 0), 'input bytes should be wiped when file size validation fails');
  const corrupted = encryptedBytes.slice(); corrupted[corrupted.length - 1] ^= 0x01;
  await assert.rejects(() => vault.decrypt(fileFrom(new Blob([corrupted]), encrypted.name), 'correct horse battery staple'), /неверен или контейнер повреждён/);
  await assert.rejects(() => vault.encrypt(original, 'short'), /не менее|от 12/);

  const workspace = fs.readFileSync(path.join(sourceRoot, 'workspace.js'), 'utf8');
  assert.match(workspace, /Evidence Vault','Локальный контейнер AES-GCM[^']*','Ready'/, 'Evidence Vault should be available in the catalog');
  const serverWorkspaceRoot = path.resolve(__dirname, '../../src/AstatRadon.Server/wwwroot/workspace');
  assert.match(fs.readFileSync(path.join(serverWorkspaceRoot, 'workspace.js'), 'utf8'), /Evidence Vault','Локальный контейнер AES-GCM[^']*','Ready'/, 'API-served Workspace should expose the implemented Evidence Vault');
  assert.match(fs.readFileSync(path.join(serverWorkspaceRoot, 'index.html'), 'utf8'), /src="evidence-vault-ui\.js/, 'API-served Workspace should load the Evidence Vault UI');
  assert.match(workspace, /fetch\('\/auth\/logout'.*body:JSON\.stringify\(\{token\}\)/, 'Workspace logout should revoke the backend refresh session');
  assert.match(workspace, /accessToken=refreshToken=null/, 'Workspace logout should clear both client credentials');
  const ui = fs.readFileSync(path.join(sourceRoot, 'evidence-vault-ui.js'), 'utf8');
  assert.match(ui, /window\.astatEvidenceVault\[mode\.value\]/, 'UI should call the local crypto implementation');
  assert.match(ui, /не загружается на сервер/, 'UI should disclose local-only handling');
  assert.match(ui, /const passphrase = password\.value;\s*password\.value = '';/, 'UI should clear the password field before the cryptographic operation');
  assert.match(ui, /finally \{\s*password\.value = '';[\s\S]*?run\.disabled = false;/, 'UI should clear the password field after failures as well as success');
  assert.match(ui, /cancel', event => \{ if \(operationInProgress\) event\.preventDefault\(\); \}/, 'Dialog should remain open while encryption or decryption is in progress');
  assert.match(ui, /close\.disabled = true; mode\.disabled = true; file\.disabled = true; password\.disabled = true/, 'Inputs and close action should be disabled while operation buffers are active');
  for (const filename of ['evidence-vault.js', 'evidence-vault-ui.js']) {
    const source = fs.readFileSync(path.join(sourceRoot, filename));
    const apiServed = fs.readFileSync(path.join(serverWorkspaceRoot, filename));
    assert.deepEqual(apiServed, source, `API-served ${filename} should match the canonical Website source`);
  }
  console.log('PASS Evidence Vault encryption, authenticated integrity, filename privacy, and catalog wiring');
}

main().catch(error => { console.error(error); process.exitCode = 1; });
