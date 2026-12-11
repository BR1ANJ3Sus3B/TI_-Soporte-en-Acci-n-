export type GuestProgress = { viewed: string[]; updatedAt: string };
export const guestKey = 'ti-soporte-guest-progress';
const empty = (): GuestProgress => ({ viewed: [], updatedAt: '' });

export function parseGuest(value: unknown): GuestProgress {
  if (!value || typeof value !== 'object') return empty();
  const item = value as Partial<GuestProgress>;
  if (!Array.isArray(item.viewed) || !item.viewed.every((id) => typeof id === 'string' && id.length > 0 && id.length <= 128)
    || typeof item.updatedAt !== 'string' || (item.updatedAt !== '' && !Number.isFinite(Date.parse(item.updatedAt)))) return empty();
  return { viewed: [...new Set(item.viewed)], updatedAt: item.updatedAt };
}

type Repository = { read: () => Promise<unknown>; write: (value: GuestProgress) => Promise<void> };
type StoragePort = Pick<Storage, 'getItem' | 'setItem'>;

export function createGuestStore(storage: StoragePort | undefined, repository: Repository) {
  let snapshot = empty();
  try { snapshot = parseGuest(JSON.parse(storage?.getItem(guestKey) ?? 'null')); } catch { /* Memory remains available. */ }
  let revision = 0;
  let restored: Promise<void> | undefined;
  let queue = Promise.resolve(true);
  const listeners = new Set<() => void>();
  const emit = () => listeners.forEach((listener) => listener());
  const writeLocal = () => {
    try { if (!storage) return false; storage.setItem(guestKey, JSON.stringify(snapshot)); return true; }
    catch { return false; }
  };
  const restore = () => {
    restored ??= (async () => {
      try {
        const saved = parseGuest(await repository.read());
        if (revision === 0 && Date.parse(saved.updatedAt) > (Date.parse(snapshot.updatedAt) || 0)) {
          snapshot = saved; writeLocal(); emit();
        }
      } catch { /* Use the validated local or in-memory snapshot. */ }
    })();
    return restored;
  };
  const persist = () => {
    const value = snapshot;
    const localSaved = writeLocal();
    queue = queue.then(async () => {
      await restore();
      try { await repository.write(value); return true; } catch { return localSaved; }
    });
    return queue;
  };
  return {
    getSnapshot: () => snapshot,
    subscribe: (listener: () => void) => { listeners.add(listener); return () => { listeners.delete(listener); }; },
    restore,
    markViewed: (id: string) => {
      if (!id || id.length > 128) return Promise.resolve(false);
      revision++;
      snapshot = { viewed: [...new Set([...snapshot.viewed, id])], updatedAt: new Date().toISOString() };
      emit(); return persist();
    },
    clear: () => {
      revision++;
      // Persist an empty snapshot with a timestamp; never resurrect an older IDB copy.
      snapshot = { viewed: [], updatedAt: new Date().toISOString() };
      emit(); return persist();
    },
  };
}
