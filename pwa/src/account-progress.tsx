import { useEffect, useState } from 'react';
import { useAuth } from './auth';
import { enableBackgroundCredential, prepareBackgroundViews, removeBackgroundView, syncTag } from './background-views';

const project = import.meta.env.VITE_FIREBASE_PROJECT_ID as string | undefined;
export const cloudProgressEnabled = import.meta.env.VITE_FIREBASE_PROGRESS_ENABLED === 'true' && Boolean(project);
const queuePrefix = 'ti-soporte-vistas-pendientes:';
const validId = (value: string) => /^[A-Za-z0-9_-]{1,128}$/.test(value);
const key = (uid: string) => queuePrefix + uid;
const endpoint = (uid: string) => `https://firestore.googleapis.com/v1/projects/${encodeURIComponent(project!)}/databases/(default)/documents/users/${encodeURIComponent(uid)}/views`;
function pending(uid: string): string[] {
  try { const data: unknown = JSON.parse(localStorage.getItem(key(uid)) ?? '[]'); return Array.isArray(data) ? [...new Set(data.filter((id): id is string => typeof id === 'string' && validId(id)))].slice(0, 1000) : []; } catch { return []; }
}
function save(uid: string, values: string[]) { localStorage.setItem(key(uid), JSON.stringify(values)); }
export function queueAccountView(uid: string, id: string): boolean {
  if (!cloudProgressEnabled || !uid || !validId(id)) return false;
  try { const values = pending(uid); if (!values.includes(id)) { if (values.length >= 1000) return false; save(uid, [...values, id]); } window.dispatchEvent(new Event('account-progress-pending')); return true; } catch { return false; }
}
export async function syncAccountViews(uid: string, token: string, signal?: AbortSignal): Promise<void> {
  if (!cloudProgressEnabled || !navigator.onLine) return;
  {
    while (pending(uid).length) {
      const id = pending(uid)[0];
      if (signal?.aborted) return;
      const response = await fetch(`${endpoint(uid)}/${encodeURIComponent(id)}`, { method: 'PATCH', headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' }, body: JSON.stringify({ fields: { missionId: { stringValue: id } } }), signal });
      if (!response.ok) throw new Error('No se pudo sincronizar la actividad.');
      if (signal?.aborted) return;
      save(uid, pending(uid).filter((entry) => entry !== id));
      void removeBackgroundView(uid, id).catch(() => {});
    }
    window.dispatchEvent(new Event('account-progress-synced'));
  }
}
export function AccountProgressSync() {
  const { user, firebaseToken, firebaseExpiresAt } = useAuth();
  const uid = user?.id;
  useEffect(() => {
    if (!uid || !firebaseToken || !firebaseExpiresAt || !cloudProgressEnabled) return;
    enableBackgroundCredential(uid);
    const controller = new AbortController();
    const sync = () => { void (async () => {
      const values = pending(uid);
      if (values.length && 'serviceWorker' in navigator && 'indexedDB' in window) {
        try {
          await prepareBackgroundViews(uid, values, firebaseToken, firebaseExpiresAt);
          if (controller.signal.aborted) return;
          void navigator.serviceWorker.ready.then(async registration => {
            if (controller.signal.aborted) return;
            const syncManager = (registration as ServiceWorkerRegistration & { sync?: { register: (tag: string) => Promise<void> } }).sync;
            if (syncManager) await syncManager.register(syncTag);
          }).catch(() => {});
        } catch { /* La cola local sigue disponible para reintentar con la PWA abierta. */ }
      }
      if (!controller.signal.aborted) await syncAccountViews(uid, firebaseToken, controller.signal);
    })().catch(() => {}); };
    const workerMessage = (event: MessageEvent) => { if (event.data?.type === 'ACCOUNT_VIEWS_SYNCED') sync(); };
    window.addEventListener('online', sync); window.addEventListener('account-progress-pending', sync);
    navigator.serviceWorker?.addEventListener('message', workerMessage);
    sync();
    return () => { controller.abort(); window.removeEventListener('online', sync); window.removeEventListener('account-progress-pending', sync); navigator.serviceWorker?.removeEventListener('message', workerMessage); };
  }, [uid, firebaseToken, firebaseExpiresAt]);
  return null;
}
export function useCloudViews() {
  const { user, firebaseToken } = useAuth();
  const [value, setValue] = useState<{ uid: string; count: number } | null>(null);
  const [failed, setFailed] = useState(false);
  const uid = user?.id;
  useEffect(() => {
    if (!uid || !firebaseToken || !cloudProgressEnabled) return;
    const controller = new AbortController();
    const load = async () => {
      try {
        let count = 0; let page = '';
        do {
          const url = new URL(endpoint(uid)); url.searchParams.set('pageSize', '100'); if (page) url.searchParams.set('pageToken', page);
          const response = await fetch(url, { headers: { Authorization: `Bearer ${firebaseToken}` }, signal: controller.signal });
          if (!response.ok) throw new Error('Datos no disponibles');
          const data = await response.json() as { documents?: unknown[]; nextPageToken?: string };
          count += data.documents?.length ?? 0; page = data.nextPageToken ?? '';
        } while (page && !controller.signal.aborted);
        if (!controller.signal.aborted) { setValue({ uid, count }); setFailed(false); }
      } catch { if (!controller.signal.aborted) setFailed(true); }
    };
    void load(); window.addEventListener('account-progress-synced', load);
    return () => { controller.abort(); window.removeEventListener('account-progress-synced', load); };
  }, [uid, firebaseToken]);
  return { count: value && value.uid === uid ? value.count : null, failed, available: cloudProgressEnabled && Boolean(uid) };
}
