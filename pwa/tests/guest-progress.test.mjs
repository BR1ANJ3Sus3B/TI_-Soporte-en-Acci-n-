import assert from 'node:assert/strict';
import { test } from 'node:test';
import { createGuestStore, guestKey, parseGuest } from '../src/guest-store.ts';

function storage(initial) {
  const values = new Map(initial ? [[guestKey, JSON.stringify(initial)]] : []);
  return { getItem: (key) => values.get(key) ?? null, setItem: (key, value) => values.set(key, value) };
}
test('ignores corrupted shapes instead of crashing the dashboard', () => {
  for (const value of [null, [], { viewed: null }, { viewed: [2], updatedAt: '' }, { viewed: [], updatedAt: 'invalid' }]) {
    assert.deepEqual(parseGuest(value), { viewed: [], updatedAt: '' });
  }
  assert.deepEqual(parseGuest({ viewed: ['red', 'red'], updatedAt: '' }).viewed, ['red']);
});
test('uses memory when both browser storage mechanisms are blocked', async () => {
  const blocked = () => { throw new Error('blocked'); };
  const store = createGuestStore({ getItem: blocked, setItem: blocked }, { read: blocked, write: blocked });
  assert.equal(await store.markViewed('red'), false);
  assert.deepEqual(store.getSnapshot().viewed, ['red']);
  await store.markViewed('red');
  assert.equal(store.getSnapshot().viewed.length, 1);
  assert.equal(await store.clear(), false);
  assert.deepEqual(store.getSnapshot().viewed, []);
});
test('restores the newest snapshot and notifies subscribers', async () => {
  const store = createGuestStore(storage({ viewed: ['old'], updatedAt: '2025-01-01T00:00:00Z' }), {
    read: async () => ({ viewed: ['new'], updatedAt: '2026-01-01T00:00:00Z' }), write: async () => {},
  });
  let notifications = 0;
  const unsubscribe = store.subscribe(() => notifications++);
  await store.restore();
  assert.deepEqual(store.getSnapshot().viewed, ['new']);
  assert.equal(notifications, 1);
  unsubscribe();
});
test('an asynchronous restore cannot overwrite a new visit or resurrect cleared activity', async () => {
  let finishRead;
  let persisted;
  const repository = { read: () => new Promise((resolve) => { finishRead = resolve; }), write: async (value) => { persisted = value; } };
  const store = createGuestStore(storage(), repository);
  const restoring = store.restore();
  const visiting = store.markViewed('new-visit');
  const clearing = store.clear();
  finishRead({ viewed: ['old-idb'], updatedAt: new Date().toISOString() });
  await Promise.all([restoring, visiting, clearing]);
  assert.deepEqual(store.getSnapshot().viewed, []);
  assert.deepEqual(persisted.viewed, []);
});
test('does not replace a newer local copy with an older IndexedDB snapshot', async () => {
  const store = createGuestStore(storage({ viewed: [], updatedAt: '2026-02-01T00:00:00Z' }), {
    read: async () => ({ viewed: ['erased'], updatedAt: '2026-01-01T00:00:00Z' }), write: async () => {},
  });
  await store.restore();
  assert.deepEqual(store.getSnapshot().viewed, []);
});
