import { test } from 'node:test';
import assert from 'node:assert/strict';
import { createPwaApi } from '../api-pwa/server.mjs';

test('API PWA limita rutas, origen y credenciales enviadas al catálogo', async () => {
  let called = 0;
  const server = createPwaApi({ upstream: 'https://game.example/', origins: ['https://pwa.example'], fetchImpl: async (url, options) => {
    called++;
    assert.equal(url.href, 'https://game.example/api/v1/missions');
    assert.equal(options.headers.Authorization, undefined);
    return new Response('[{"id":"m1"}]', { status: 200 });
  }});
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  try {
    const base = `http://127.0.0.1:${server.address().port}`;
    const response = await fetch(`${base}/api/v1/missions`, { headers: { Origin: 'https://pwa.example', Authorization: 'Bearer not-forwarded' } });
    assert.equal(response.status, 200);
    assert.equal(response.headers.get('access-control-allow-origin'), 'https://pwa.example');
    assert.deepEqual(await response.json(), [{ id: 'm1' }]);
    assert.equal((await fetch(`${base}/api/v1/admin/users`)).status, 404);
    assert.equal((await fetch(`${base}/api/v1/profile`)).status, 401);
    assert.equal((await fetch(`${base}/api/v1/missions`, { method: 'POST' })).status, 405);
    assert.equal(called, 1);
  } finally { await new Promise((resolve) => server.close(resolve)); }
});

test('API PWA reenvía únicamente el token a lecturas privadas autorizadas', async () => {
  const server = createPwaApi({ upstream: 'https://game.example/', origins: ['https://pwa.example'], fetchImpl: async (url, options) => {
    assert.equal(url.pathname, '/api/v1/progress');
    assert.equal(options.headers.Authorization, 'Bearer token-de-prueba');
    return new Response('{"xp":25}', { status: 200 });
  }});
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  try {
    const base = `http://127.0.0.1:${server.address().port}`;
    const response = await fetch(`${base}/api/v1/progress`, { headers: { Authorization: 'Bearer token-de-prueba' } });
    assert.equal(response.status, 200);
    assert.deepEqual(await response.json(), { xp: 25 });
    assert.equal((await fetch(`${base}/api/v1/progress`, { headers: { Authorization: 'invalid' } })).status, 401);
  } finally { await new Promise((resolve) => server.close(resolve)); }
});
