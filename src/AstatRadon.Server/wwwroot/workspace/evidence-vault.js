(() => {
  'use strict';

  const MAGIC = new TextEncoder().encode('ARVE1');
  const MAX_FILE_BYTES = 20 * 1024 * 1024;
  const MAX_CONTAINER_BYTES = MAX_FILE_BYTES + 65535 + 255 + 64;
  const PBKDF2_ITERATIONS = 210_000;
  const encoder = new TextEncoder();
  const decoder = new TextDecoder('utf-8', { fatal: true });

  function cryptoApi() {
    if (!globalThis.crypto?.subtle || !globalThis.crypto?.getRandomValues) {
      throw new Error('Безопасное шифрование недоступно в этом браузере. Откройте сайт по HTTPS.');
    }
    return globalThis.crypto;
  }

  async function deriveKey(passphrase, salt, usage) {
    const crypto = cryptoApi();
    const passphraseBytes = encoder.encode(passphrase);
    try {
      const material = await crypto.subtle.importKey('raw', passphraseBytes, 'PBKDF2', false, ['deriveKey']);
      return await crypto.subtle.deriveKey(
        { name: 'PBKDF2', hash: 'SHA-256', salt, iterations: PBKDF2_ITERATIONS },
        material,
        { name: 'AES-GCM', length: 256 },
        false,
        [usage]
      );
    } finally {
      passphraseBytes.fill(0);
    }
  }

  function validateSize(file, maximum, message) {
    if (!file || !Number.isSafeInteger(file.size) || file.size < 0 || file.size > maximum) throw new Error(message);
  }

  function safeName(name) {
    const cleaned = String(name || 'evidence.bin').replace(/[\\/\u0000-\u001f\u007f]/g, '_').trim();
    return cleaned && cleaned !== '.' && cleaned !== '..' ? cleaned.slice(0, 180) : 'evidence.bin';
  }

  async function encrypt(file, passphrase) {
    validateSize(file, MAX_FILE_BYTES, 'Размер исходного файла должен быть не больше 20 МиБ.');
    if (typeof passphrase !== 'string' || passphrase.length < 12 || passphrase.length > 1024) {
      throw new Error('Для шифрования задайте парольную фразу длиной от 12 до 1024 символов.');
    }

    let nameBytes, typeBytes, source, payload, ciphertext, container;
    try {
      nameBytes = encoder.encode(safeName(file.name));
      typeBytes = encoder.encode(String(file.type || 'application/octet-stream').slice(0, 255));
      if (nameBytes.length > 65535 || typeBytes.length > 65535) throw new Error('Метаданные файла слишком велики.');

      source = new Uint8Array(await file.arrayBuffer());
      if (source.length !== file.size || source.length > MAX_FILE_BYTES) throw new Error('Размер исходного файла изменился во время чтения.');
      payload = new Uint8Array(4 + nameBytes.length + typeBytes.length + source.length);
      const view = new DataView(payload.buffer);
      view.setUint16(0, nameBytes.length, false);
      payload.set(nameBytes, 2);
      const typeOffset = 2 + nameBytes.length;
      view.setUint16(typeOffset, typeBytes.length, false);
      payload.set(typeBytes, typeOffset + 2);
      payload.set(source, typeOffset + 2 + typeBytes.length);

      const crypto = cryptoApi();
      const salt = crypto.getRandomValues(new Uint8Array(16));
      const iv = crypto.getRandomValues(new Uint8Array(12));
      try {
        const key = await deriveKey(passphrase, salt, 'encrypt');
        ciphertext = new Uint8Array(await crypto.subtle.encrypt({ name: 'AES-GCM', iv, tagLength: 128 }, key, payload));
        container = new Uint8Array(MAGIC.length + salt.length + iv.length + ciphertext.length);
        container.set(MAGIC, 0);
        container.set(salt, MAGIC.length);
        container.set(iv, MAGIC.length + salt.length);
        container.set(ciphertext, MAGIC.length + salt.length + iv.length);
        const blob = new Blob([container], { type: 'application/octet-stream' });
        return { blob, name: `evidence-${crypto.randomUUID()}.arve` };
      } finally {
        salt.fill(0);
        iv.fill(0);
      }
    } finally {
      nameBytes?.fill(0);
      typeBytes?.fill(0);
      source?.fill(0);
      payload?.fill(0);
      ciphertext?.fill(0);
      container?.fill(0);
    }
  }

  async function decrypt(file, passphrase) {
    validateSize(file, MAX_CONTAINER_BYTES, 'Контейнер ARVE превышает допустимый размер 21 МиБ.');
    if (typeof passphrase !== 'string' || passphrase.length < 1 || passphrase.length > 1024) {
      throw new Error('Введите парольную фразу, которой был зашифрован файл.');
    }

    const bytes = new Uint8Array(await file.arrayBuffer());
    let salt, iv, ciphertext, payload, data;
    try {
      if (bytes.length !== file.size) throw new Error('Размер контейнера изменился во время чтения.');
      const headerLength = MAGIC.length + 16 + 12;
      if (bytes.length < headerLength + 16 || !MAGIC.every((value, index) => bytes[index] === value)) {
        throw new Error('Файл не является поддерживаемым контейнером ARVE.');
      }
      salt = bytes.slice(MAGIC.length, MAGIC.length + 16);
      iv = bytes.slice(MAGIC.length + 16, headerLength);
      ciphertext = bytes.slice(headerLength);
      const crypto = cryptoApi();
      const key = await deriveKey(passphrase, salt, 'decrypt');
      try {
        payload = new Uint8Array(await crypto.subtle.decrypt({ name: 'AES-GCM', iv, tagLength: 128 }, key, ciphertext));
      } catch {
        throw new Error('Не удалось расшифровать файл: пароль неверен или контейнер повреждён.');
      }

      if (payload.length < 4) throw new Error('Контейнер повреждён: отсутствуют метаданные.');
      const view = new DataView(payload.buffer, payload.byteOffset, payload.byteLength);
      const nameLength = view.getUint16(0, false);
      const typeLengthOffset = 2 + nameLength;
      if (typeLengthOffset + 2 > payload.length) throw new Error('Контейнер повреждён: некорректное имя файла.');
      const typeLength = view.getUint16(typeLengthOffset, false);
      const dataOffset = typeLengthOffset + 2 + typeLength;
      if (dataOffset > payload.length) throw new Error('Контейнер повреждён: некорректный тип файла.');

      let name;
      let type;
      try {
        name = safeName(decoder.decode(payload.subarray(2, typeLengthOffset)));
        type = decoder.decode(payload.subarray(typeLengthOffset + 2, dataOffset));
      } catch {
        throw new Error('Контейнер повреждён: текстовые метаданные некорректны.');
      }
      data = payload.slice(dataOffset);
      if (data.length > MAX_FILE_BYTES) throw new Error('Исходный файл внутри контейнера превышает 20 МиБ.');
      const blob = new Blob([data], { type: type || 'application/octet-stream' });
      return { blob, name };
    } finally {
      bytes.fill(0);
      salt?.fill(0);
      iv?.fill(0);
      ciphertext?.fill(0);
      payload?.fill(0);
      data?.fill(0);
    }
  }

  globalThis.astatEvidenceVault = Object.freeze({ encrypt, decrypt, maxFileBytes: MAX_FILE_BYTES });
})();
