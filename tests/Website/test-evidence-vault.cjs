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
  const original = fileFrom(new Blob([originalBytes]), 'case-evidence.txt', 'text/plain');
  const encrypted = await vault.encrypt(original, 'correct horse battery staple');
  const encryptedBytes = new Uint8Array(await encrypted.blob.arrayBuffer());
  assert.match(encrypted.name, /^evidence-[0-9a-f-]+\.arve$/i, 'download name should not reveal the original filename');
  assert.equal(new TextDecoder().decode(encryptedBytes.slice(0, 5)), 'ARVE1');
  assert.equal(new TextDecoder().decode(encryptedBytes).includes(original.name), false, 'original filename must be encrypted');

  const decrypted = await vault.decrypt(fileFrom(encrypted.blob, encrypted.name), 'correct horse battery staple');
  assert.equal(decrypted.name, original.name);
  assert.equal(decrypted.blob.type, original.type);
  assert.deepEqual(new Uint8Array(await decrypted.blob.arrayBuffer()), originalBytes);

  await assert.rejects(() => vault.decrypt(fileFrom(encrypted.blob, encrypted.name), 'wrong passphrase'), /неверен или контейнер повреждён/);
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
  console.log('PASS Evidence Vault encryption, authenticated integrity, filename privacy, and catalog wiring');
}

main().catch(error => { console.error(error); process.exitCode = 1; });
