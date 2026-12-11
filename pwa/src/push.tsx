import { useEffect, useState } from 'react';
import { getApp, getApps, initializeApp } from '@firebase/app';
import { deleteToken, getMessaging, getToken, isSupported, onMessage } from '@firebase/messaging';
import { useAuth } from './auth';

const config = {
  apiKey: import.meta.env.VITE_FIREBASE_API_KEY,
  authDomain: import.meta.env.VITE_FIREBASE_AUTH_DOMAIN,
  projectId: import.meta.env.VITE_FIREBASE_PROJECT_ID,
  appId: import.meta.env.VITE_FIREBASE_APP_ID,
  messagingSenderId: import.meta.env.VITE_FIREBASE_MESSAGING_SENDER_ID,
};
const vapidKey = import.meta.env.VITE_FIREBASE_VAPID_KEY as string | undefined;
const marker = '/__push_account__';
const store = 'push-account-v1';
const deviceKey = 'ti-soporte-push-device';

function deviceId() {
  let id = localStorage.getItem(deviceKey);
  if (!id) { id = crypto.randomUUID(); localStorage.setItem(deviceKey, id); }
  return id;
}
const url = (uid: string, device: string) => `https://firestore.googleapis.com/v1/projects/${encodeURIComponent(config.projectId)}/databases/(default)/documents/users/${encodeURIComponent(uid)}/pushDevices/${encodeURIComponent(device)}`;
function messaging() { return getMessaging(getApps().length ? getApp() : initializeApp(config)); }

export function PushListener() {
  const { user } = useAuth();
  const [notice, setNotice] = useState('');
  useEffect(() => {
    if (!user || !config.messagingSenderId) return;
    let active = true;
    let unsubscribe: (() => void) | undefined;
    void isSupported().then(supported => {
      if (active && supported) unsubscribe = onMessage(messaging(), payload => {
        if (payload.data?.uid === user.id) setNotice(payload.data.body || 'Tienes una novedad en TI: Soporte en Acción.');
      });
    }).catch(() => {});
    return () => { active = false; unsubscribe?.(); };
  }, [user]);
  return notice ? <div className="notice" role="status">{notice}<button className="button ghost" onClick={() => setNotice('')}>Cerrar</button></div> : null;
}

export async function disablePush(uid?: string, firebaseToken?: string) {
  if ('caches' in window) await caches.delete(store);
  if (uid && firebaseToken && config.projectId) {
    const id = localStorage.getItem(deviceKey);
    if (id) await fetch(url(uid, id), { method: 'DELETE', headers: { Authorization: `Bearer ${firebaseToken}` } }).catch(() => {});
  }
  if (await isSupported().catch(() => false)) await deleteToken(messaging()).catch(() => false);
}

export function PushSettings() {
  const { user, firebaseToken } = useAuth();
  const [message, setMessage] = useState('');
  const [busy, setBusy] = useState(false);
  const configured = Boolean(config.apiKey && config.projectId && config.appId && config.messagingSenderId && vapidKey);
  async function activate() {
    if (!user || !firebaseToken) { setMessage('Inicia sesión para activar las notificaciones.'); return; }
    if (!configured) { setMessage('Las notificaciones aún requieren configuración de Firebase.'); return; }
    setBusy(true);
    try {
      if (!await isSupported()) throw new Error('Este navegador no admite notificaciones push.');
      if (await Notification.requestPermission() !== 'granted') throw new Error('El navegador no concedió permiso para enviar notificaciones.');
      const registration = await navigator.serviceWorker.ready;
      const token = await getToken(messaging(), { vapidKey, serviceWorkerRegistration: registration });
      if (!token) throw new Error('No se pudo registrar este dispositivo.');
      const response = await fetch(url(user.id, deviceId()), { method: 'PATCH', headers: { Authorization: `Bearer ${firebaseToken}`, 'Content-Type': 'application/json' }, body: JSON.stringify({ fields: { token: { stringValue: token } } }) });
      if (!response.ok) throw new Error('No se pudo guardar el dispositivo. Revisa la conexión y las reglas de Firebase.');
      await (await caches.open(store)).put(marker, new Response(user.id));
      setMessage('Notificaciones activadas para esta cuenta y dispositivo.');
    } catch (error) { setMessage(error instanceof Error ? error.message : 'No se pudieron activar las notificaciones.'); }
    finally { setBusy(false); }
  }
  async function deactivate() {
    setBusy(true);
    try { await disablePush(user?.id, firebaseToken); setMessage('Notificaciones desactivadas en este dispositivo.'); }
    catch { setMessage('No se pudo completar la desactivación.'); }
    finally { setBusy(false); }
  }
  return <section className="card"><h2>Notificaciones</h2><p>Recibe avisos de aprendizaje en este dispositivo. Puedes desactivarlos cuando quieras.</p><div className="actions"><button className="button" disabled={busy || !configured} onClick={() => void activate()}>Activar notificaciones</button><button className="button ghost" disabled={busy} onClick={() => void deactivate()}>Desactivar</button></div>{!configured && <p>Disponible cuando se termine de configurar Firebase.</p>}{message && <p role="status">{message}</p>}</section>;
}
