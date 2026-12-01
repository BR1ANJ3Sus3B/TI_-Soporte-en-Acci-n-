/// <reference lib="webworker" />
import { cleanupOutdatedCaches, createHandlerBoundToURL, precacheAndRoute } from 'workbox-precaching';
import { NavigationRoute, registerRoute } from 'workbox-routing';
import { NetworkFirst } from 'workbox-strategies';
import { ExpirationPlugin } from 'workbox-expiration';
import { CacheableResponsePlugin } from 'workbox-cacheable-response';
import { isPublicApiRequest } from './cache-policy';

declare const self: ServiceWorkerGlobalScope & { __WB_MANIFEST: Array<{ url: string; revision: string | null }> };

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
self.addEventListener('activate', (event) => {
  // Remove the old broad runtime cache, which could contain private responses.
  event.waitUntil(caches.delete('public-education').then(() => self.clients.claim()));
});
