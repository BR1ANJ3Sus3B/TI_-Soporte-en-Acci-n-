/// <reference lib="webworker" />
import { cleanupOutdatedCaches, createHandlerBoundToURL, precacheAndRoute } from 'workbox-precaching';
import { NavigationRoute, registerRoute } from 'workbox-routing';
import { NetworkFirst } from 'workbox-strategies';
import { ExpirationPlugin } from 'workbox-expiration';
import { CacheableResponsePlugin } from 'workbox-cacheable-response';
import { isPublicApiRequest } from './cache-policy';
import { sendBackgroundViews, syncTag } from './background-views';
import { initializeApp } from '@firebase/app';
import { getMessaging, onBackgroundMessage } from '@firebase/messaging/sw';

declare const self: ServiceWorkerGlobalScope & { __WB_MANIFEST: Array<{ url: string; revision: string | null }> };

self.addEventListener('notificationclick', (event) => {
  event.notification.close();
  event.waitUntil((async () => {
    const clients = await self.clients.matchAll({ type: 'window', includeUncontrolled: true });
    const existing = clients.find(client => new URL(client.url).origin === self.location.origin) as WindowClient | undefined;
    if (existing) { await existing.focus(); return; }
    await self.clients.openWindow('/inicio');
  })());
});

if (import.meta.env.VITE_FIREBASE_MESSAGING_SENDER_ID && import.meta.env.VITE_FIREBASE_PROJECT_ID && import.meta.env.VITE_FIREBASE_APP_ID && import.meta.env.VITE_FIREBASE_API_KEY) {
  const app = initializeApp({ apiKey: import.meta.env.VITE_FIREBASE_API_KEY, projectId: import.meta.env.VITE_FIREBASE_PROJECT_ID, appId: import.meta.env.VITE_FIREBASE_APP_ID, messagingSenderId: import.meta.env.VITE_FIREBASE_MESSAGING_SENDER_ID });
  onBackgroundMessage(getMessaging(app), async payload => {
    const marker = await (await caches.open('push-account-v1')).match('/__push_account__');
    if (!marker || await marker.text() !== payload.data?.uid) return;
    await self.registration.showNotification('TI: Soporte en Acción', { body: payload.data?.body || 'Tienes una novedad de aprendizaje.', icon: '/icons/icon-192.png' });
  });
}

precacheAndRoute(self.__WB_MANIFEST);
cleanupOutdatedCaches();
registerRoute(new NavigationRoute(createHandlerBoundToURL('/index.html'), { denylist: [/^\/api(?:\/|$)/] }));

const publicPaths = ['MISSIONS', 'LEVELS', 'ACHIEVEMENTS', 'GUIDES'].map((name) => import.meta.env[`VITE_API_${name}_PATH`] as string ?? '');
registerRoute(({ request, url }) => isPublicApiRequest(request, url, import.meta.env.VITE_API_BASE_URL, publicPaths, self.location.origin), new NetworkFirst({
  cacheName: 'public-education-v2', networkTimeoutSeconds: 4,
  plugins: [new CacheableResponsePlugin({ statuses: [200] }), new ExpirationPlugin({ maxEntries: 40, maxAgeSeconds: 7 * 24 * 60 * 60, purgeOnQuotaError: true })],
}));

self.addEventListener('message', (event) => {
  if (event.data?.type === 'SKIP_WAITING') void self.skipWaiting();
});
self.addEventListener('sync', ((event: ExtendableEvent & { tag: string }) => {
  if (event.tag !== syncTag || !import.meta.env.VITE_FIREBASE_PROJECT_ID) return;
  event.waitUntil((async () => {
    const retry = await sendBackgroundViews(import.meta.env.VITE_FIREBASE_PROJECT_ID);
    for (const client of await self.clients.matchAll({ type: 'window' })) client.postMessage({ type: 'ACCOUNT_VIEWS_SYNCED' });
    if (retry) throw new Error('Visitas pendientes de sincronización');
  })());
}) as EventListener);
self.addEventListener('activate', (event) => {
  // Remove the old broad runtime cache, which could contain private responses.
  event.waitUntil(caches.delete('public-education').then(() => self.clients.claim()));
});
