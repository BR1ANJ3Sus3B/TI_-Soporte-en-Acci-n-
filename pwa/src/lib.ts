import { useSyncExternalStore } from 'react';
import { createGuestStore, type GuestProgress } from './guest-store';
import { clearSession } from './oidc';

export const endpoint = (name: string) => import.meta.env[`VITE_API_${name}_PATH`] as string | undefined;
export const apiBase = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/$/, '');
export class ApiError extends Error {
  status: number;
  constructor(status: number, message: string) { super(message); this.status = status; }
}

export async function api<T>(path: string, token?: string, signal?: AbortSignal): Promise<T> {
  if (!apiBase || !path) throw new ApiError(0, 'La integración API no está configurada.');
  const response = await fetch(`${apiBase}${path}`, {
    headers: { Accept: 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}) },
    signal: signal ? AbortSignal.any([signal, AbortSignal.timeout(10000)]) : AbortSignal.timeout(10000),
    ...(token ? { cache: 'no-store' as const } : {}),
  });
  if (!response.ok) {
    if (response.status === 401 && token) clearSession();
    throw new ApiError(response.status, response.status === 401 ? 'Tu sesión expiró. Inicia sesión de nuevo.'
      : response.status === 403 ? 'No tienes permiso para esta operación.' : `La API respondió ${response.status}.`);
  }
  return response.json() as Promise<T>;
}

function guestDb(): Promise<IDBDatabase> {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open('ti-soporte-local', 1);
    request.onupgradeneeded = () => request.result.createObjectStore('guest');
    request.onsuccess = () => resolve(request.result);
    request.onerror = () => reject(request.error);
    request.onblocked = () => reject(new Error('El almacenamiento está ocupado en otra pestaña.'));
  });
}

async function withGuestDb<T>(mode: IDBTransactionMode, operation: (store: IDBObjectStore) => IDBRequest<T>): Promise<T> {
  const db = await guestDb();
  try {
    return await new Promise<T>((resolve, reject) => {
      const transaction = db.transaction('guest', mode);
      const request = operation(transaction.objectStore('guest'));
      transaction.oncomplete = () => resolve(request.result);
      transaction.onerror = transaction.onabort = () => reject(transaction.error ?? new Error('No se pudo guardar el avance.'));
    });
  } finally { db.close(); }
}

let local: Storage | undefined;
try { local = window.localStorage; } catch { /* IndexedDB and memory are still available. */ }
export const guestStore = createGuestStore(local, {
  read: () => withGuestDb('readonly', (store) => store.get('progress')),
  write: async (value: GuestProgress) => { await withGuestDb('readwrite', (store) => store.put(value, 'progress')); },
});
export const restoreGuest = guestStore.restore;
export const markViewed = guestStore.markViewed;
export const clearGuest = guestStore.clear;
export const readGuest = guestStore.getSnapshot;
export const useGuest = () => useSyncExternalStore(guestStore.subscribe, guestStore.getSnapshot);
