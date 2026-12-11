// Shared by the page and service worker. Only short-lived Firebase ID tokens are stored.
const database = 'ti-soporte-background-views';
export const syncTag = 'ti-soporte-views-v1';
type Job = { key: string; uid: string; id: string };
type Credential = { uid: string; token: string; expiresAt: number };

function openDb(): Promise<IDBDatabase> {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open(database, 1);
    request.onupgradeneeded = () => { request.result.createObjectStore('jobs', { keyPath: 'key' }); request.result.createObjectStore('credentials', { keyPath: 'uid' }); };
    request.onsuccess = () => resolve(request.result);
    request.onerror = () => reject(request.error);
  });
}
async function transaction(stores: string[], mode: IDBTransactionMode, action: (tx: IDBTransaction) => void): Promise<void> {
  const db = await openDb();
  try { await new Promise<void>((resolve, reject) => { const tx = db.transaction(stores, mode); tx.oncomplete = () => resolve(); tx.onerror = () => reject(tx.error); tx.onabort = () => reject(tx.error); action(tx); }); } finally { db.close(); }
}
async function all<T>(store: string): Promise<T[]> {
  const db = await openDb();
  try { return await new Promise((resolve, reject) => { const request = db.transaction(store).objectStore(store).getAll(); request.onsuccess = () => resolve(request.result as T[]); request.onerror = () => reject(request.error); }); } finally { db.close(); }
}
const jobKey = (uid: string, id: string) => `${uid}:${id}`;
const revoked = new Set<string>();
const credentialWrites = new Map<string, Promise<void>>();
export function enableBackgroundCredential(uid: string): void { revoked.delete(uid); }
export async function prepareBackgroundViews(uid: string, ids: string[], token: string, expiresAt: number): Promise<void> {
  if (!ids.length || expiresAt <= Date.now() || revoked.has(uid)) return;
  const previous = credentialWrites.get(uid) ?? Promise.resolve();
  const write = previous.catch(() => {}).then(async () => {
    if (revoked.has(uid)) return;
    await transaction(['jobs', 'credentials'], 'readwrite', tx => {
      tx.objectStore('credentials').put({ uid, token, expiresAt } satisfies Credential);
      for (const id of ids) tx.objectStore('jobs').put({ key: jobKey(uid, id), uid, id } satisfies Job);
    });
  });
  credentialWrites.set(uid, write);
  try { await write; } finally { if (credentialWrites.get(uid) === write) credentialWrites.delete(uid); }
}
export async function removeBackgroundView(uid: string, id: string): Promise<void> {
  await transaction(['jobs'], 'readwrite', tx => { tx.objectStore('jobs').delete(jobKey(uid, id)); });
}
export async function clearBackgroundCredential(uid: string): Promise<void> {
  revoked.add(uid);
  await credentialWrites.get(uid)?.catch(() => {});
  await transaction(['credentials'], 'readwrite', tx => { tx.objectStore('credentials').delete(uid); });
}
export async function sendBackgroundViews(project: string): Promise<boolean> {
  const jobs = await all<Job>('jobs');
  const credentials = await all<Credential>('credentials');
  let retry = false;
  for (const job of jobs) {
    const credential = credentials.find(value => value.uid === job.uid);
    if (!credential || credential.expiresAt <= Date.now()) { if (credential) await clearBackgroundCredential(job.uid); continue; }
    try {
      const url = `https://firestore.googleapis.com/v1/projects/${encodeURIComponent(project)}/databases/(default)/documents/users/${encodeURIComponent(job.uid)}/views/${encodeURIComponent(job.id)}`;
      const response = await fetch(url, { method: 'PATCH', headers: { Authorization: `Bearer ${credential.token}`, 'Content-Type': 'application/json' }, body: JSON.stringify({ fields: { missionId: { stringValue: job.id } } }) });
      if (response.ok) await removeBackgroundView(job.uid, job.id);
      else if (response.status === 401 || response.status === 403) await clearBackgroundCredential(job.uid);
      else retry = true;
    } catch { retry = true; }
  }
  return retry;
}
