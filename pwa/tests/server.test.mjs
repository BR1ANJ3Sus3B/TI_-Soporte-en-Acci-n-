import assert from 'node:assert/strict';
import { once } from 'node:events';
import { test } from 'node:test';
import { mkdtemp, writeFile, mkdir, rm } from 'node:fs/promises';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { createAppServer } from '../server.mjs';

test('serves deep links, the worker and its imports with correct cache policy', async () => {
  const temporary = fileURLToPath(new URL('../node_modules/.tmp/', import.meta.url));
  await mkdir(temporary, { recursive: true });
  const root = await mkdtemp(join(temporary, 'server-'));
  await mkdir(join(root, 'assets'));
  await writeFile(join(root, 'index.html'), '<div id="root"></div>');
  await writeFile(join(root, 'sw.js'), 'self.skipWaiting()');
  await writeFile(join(root, 'workbox-example.js'), '// worker import');
  await writeFile(join(root, 'assets', 'index-12345678.js'), '// bundle');
  const server = createAppServer({ root });
  server.listen(0, '127.0.0.1');
  await once(server, 'listening');
  const base = `http://127.0.0.1:${server.address().port}`;
  try {
    const deepLink = await fetch(`${base}/misiones/remota`);
    assert.equal(deepLink.status, 200);
    assert.match(await deepLink.text(), /id="root"/);
    for (const path of ['/sw.js', '/workbox-example.js']) {
      const worker = await fetch(base + path);
      assert.equal(worker.status, 200);
      assert.match(worker.headers.get('content-type'), /javascript/);
      assert.match(worker.headers.get('cache-control'), /no-cache/);
    }
    const asset = await fetch(base + '/assets/index-12345678.js');
    assert.match(asset.headers.get('cache-control'), /immutable/);
    assert.equal((await fetch(base + '/api/v1/profile')).status, 404);
    assert.equal((await fetch(base + '/assets/missing.js')).status, 404);
    assert.equal((await fetch(base + '/%E0%A4%A')).status, 400);
    assert.equal((await fetch(base + '/', { method: 'POST' })).status, 405);
    const head = await fetch(base + '/inicio', { method: 'HEAD' });
    assert.equal(head.status, 200);
    assert.equal(await head.text(), '');
  } finally {
    await new Promise((resolve) => server.close(resolve));
    await rm(root, { recursive: true, force: true });
  }
});
