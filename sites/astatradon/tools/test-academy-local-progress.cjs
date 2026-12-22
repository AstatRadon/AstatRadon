const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const root = path.resolve(__dirname, '..');
const storeSource = fs.readFileSync(path.join(root, 'src/academy/local-progress.js'), 'utf8');
const academySource = fs.readFileSync(path.join(root, 'src/academy/academy.js'), 'utf8');
const pageSource = fs.readFileSync(path.join(root, 'src/academy/index.html'), 'utf8');
const context = { console };
context.globalThis = context;
vm.runInNewContext(storeSource, context, { filename: 'local-progress.js' });
const create = context.AstatAcademyProgressStore.create;
const key = 'astat-academy-completed-v1';

function memoryStorage(initial = null, options = {}) {
  return {
    value: initial,
    getItem(requestedKey) {
      if (options.readThrows) throw new Error('storage unavailable');
      assert.equal(requestedKey, key);
      return this.value;
    },
    setItem(requestedKey, value) {
      if (options.writeThrows) throw new Error('quota exceeded');
      assert.equal(requestedKey, key);
      this.value = value;
    },
  };
}

const emptyStorage = memoryStorage();
const empty = create(emptyStorage);
assert.deepEqual(Array.from(empty.values), []);
assert.equal(empty.notice, '');
assert.equal(empty.save(['osint-fundamentals']), true);
assert.deepEqual(JSON.parse(emptyStorage.value), ['osint-fundamentals']);

const validStorage = memoryStorage('["course-a",2]');
const valid = create(validStorage);
assert.deepEqual(Array.from(valid.values), ['course-a', 2]);
assert.equal(valid.save(['course-a', 2, 'course-b']), true);
assert.deepEqual(JSON.parse(validStorage.value), ['course-a', 2, 'course-b']);

const tooManyEntries = JSON.stringify(Array.from({ length: 1_001 }, (_, index) => `course-${index}`));
for (const corrupt of ['{broken', '{"progress":[]}', 'null', '[]'.repeat(500001), '["",-1]', tooManyEntries]) {
  const storage = memoryStorage(corrupt);
  const store = create(storage);
  assert.match(store.notice, /исходные данные сохранены без изменений/);
  assert.deepEqual(Array.from(store.values), []);
  assert.equal(store.save(['course-a']), false);
  assert.equal(storage.value, corrupt, 'corrupt user data must never be overwritten automatically');
}

const unavailableRead = create(memoryStorage(null, { readThrows: true }));
assert.match(unavailableRead.notice, /исходные данные сохранены без изменений/);
assert.equal(unavailableRead.save(['course-a']), false);

const unavailableWriteStorage = memoryStorage(null, { writeThrows: true });
const unavailableWrite = create(unavailableWriteStorage);
assert.equal(unavailableWrite.save(['course-a']), false);
assert.match(unavailableWrite.notice, /не смог сохранить локальные отметки/);
assert.equal(unavailableWriteStorage.value, null);

assert.match(academySource, /AstatAcademyProgressStore\.create\(localStorage\)/);
assert.match(academySource, /progressStore\.save\(\[\.\.\.completed\]\)/);
assert.match(pageSource, /local-progress\.js\?v=20261214-preserve-corrupt-progress-r1/);
assert.ok(pageSource.indexOf('local-progress.js') < pageSource.indexOf('academy.js'), 'progress store must load before the Academy client');

console.log('PASS Academy progress parsing is bounded and malformed or unavailable browser storage is never overwritten');
