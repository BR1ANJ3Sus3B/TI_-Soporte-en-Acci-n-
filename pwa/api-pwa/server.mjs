import { createServer } from 'node:http';
import { pathToFileURL } from 'node:url';

// Solamente se publican lecturas anónimas del catálogo educativo.
const allowed = /^\/api\/v1\/(?:missions|guides)(?:\/[A-Za-z0-9_-]+)?$|^\/api\/v1\/(?:levels|achievements|areas)$/;
const privateRead = /^\/api\/v1\/(?:profile|progress|shop)$/;
const privatePurchase = '/api/v1/shop/purchase';

export function createPwaApi({ upstream, origins = [], fetchImpl = fetch } = {}) {
  const base = new URL(upstream);
  if (!['http:', 'https:'].includes(base.protocol) || base.username || base.password || base.search || base.hash || base.pathname !== '/') {
    throw new Error('GAME_API_ORIGIN debe ser un origen HTTP(S) sin ruta ni credenciales.');
  }
  return createServer(async (request, response) => {
    response.setHeader('X-Content-Type-Options', 'nosniff');
    response.setHeader('Cache-Control', 'no-store');
    response.setHeader('Vary', 'Origin');
    const origin = request.headers.origin;
    if (origin && origins.includes(origin)) response.setHeader('Access-Control-Allow-Origin', origin);
    if (request.method === 'OPTIONS') {
      if (!origin || !origins.includes(origin)) return response.writeHead(403).end();
      response.setHeader('Access-Control-Allow-Methods', 'GET, POST, OPTIONS');
      response.setHeader('Access-Control-Allow-Headers', 'Content-Type, Authorization');
      return response.writeHead(204).end();
    }
    const url = new URL(request.url ?? '/', 'http://localhost');
    const purchase = request.method === 'POST' && url.pathname === privatePurchase;
    if (request.method !== 'GET' && !purchase) return response.writeHead(405, { Allow: 'GET, POST, OPTIONS' }).end();
    if (url.pathname === '/health/live') return response.writeHead(200, { 'Content-Type': 'application/json' }).end(JSON.stringify({ status: 'ok' }));
    if ((!allowed.test(url.pathname) && !privateRead.test(url.pathname) && !purchase) || url.search) return response.writeHead(404).end();
    const authorization = request.headers.authorization;
    if ((privateRead.test(url.pathname) || purchase) && (!authorization || !/^Bearer\s+[^\s]+$/i.test(authorization))) return response.writeHead(401).end();
    try {
      let body;
      if (purchase) {
        const chunks = []; let size = 0;
        for await (const chunk of request) { size += chunk.length; if (size > 1024) return response.writeHead(413).end(); chunks.push(chunk); }
        body = Buffer.concat(chunks);
      }
      const result = await fetchImpl(new URL(url.pathname, base), { method: purchase ? 'POST' : 'GET', body, headers: { Accept: 'application/json', ...((privateRead.test(url.pathname) || purchase) ? { Authorization: authorization } : {}), ...(purchase ? { 'Content-Type': 'application/json' } : {}) }, signal: AbortSignal.timeout(10000), redirect: 'error' });
      const data = await result.text();
      response.writeHead(result.status, { 'Content-Type': 'application/json; charset=utf-8' }).end(data);
    } catch {
      response.writeHead(503, { 'Content-Type': 'application/json; charset=utf-8' }).end(JSON.stringify({ error: 'El catálogo no está disponible.' }));
    }
  });
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const port = Number(process.env.PORT ?? 3001);
  const upstream = process.env.GAME_API_ORIGIN ?? 'http://127.0.0.1:3000';
  const origins = (process.env.PWA_CORS_ORIGINS ?? 'http://localhost:5173').split(',').map((x) => x.trim()).filter(Boolean);
  createPwaApi({ upstream, origins }).listen(port, '0.0.0.0', () => console.log(`API PWA escuchando en puerto ${port}`));
}
