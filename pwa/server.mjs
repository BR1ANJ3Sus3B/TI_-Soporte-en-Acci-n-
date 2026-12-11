import { createServer } from 'node:http';
import { readFile } from 'node:fs/promises';
import { extname, resolve, relative, sep } from 'node:path';
import { fileURLToPath } from 'node:url';

const defaultRoot = fileURLToPath(new URL('./dist/', import.meta.url));
const mime = {
  '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8', '.svg': 'image/svg+xml', '.png': 'image/png', '.webp': 'image/webp',
  '.json': 'application/json', '.webmanifest': 'application/manifest+json',
  '.ico': 'image/x-icon', '.woff2': 'font/woff2', '.txt': 'text/plain; charset=utf-8',
};

export function createAppServer({ root = defaultRoot } = {}) {
  return createServer(async (request, response) => {
    response.setHeader('X-Content-Type-Options', 'nosniff');
    response.setHeader('Referrer-Policy', 'strict-origin-when-cross-origin');
    if (request.method !== 'GET' && request.method !== 'HEAD') {
      response.writeHead(405, { Allow: 'GET, HEAD' }).end(); return;
    }
    try {
      const path = decodeURIComponent(new URL(request.url || '/', 'http://localhost').pathname);
      const file = resolve(root, '.' + path);
      const location = relative(root, file);
      if (path.includes('\0') || path.includes('\\') || location === '..' || location.startsWith('..' + sep)) {
        response.writeHead(400).end(); return;
      }
      // API requests and missing assets must not receive an HTML application shell.
      if (/^\/api(?:\/|$)/.test(path)) { response.writeHead(404).end(); return; }
      let body;
      let extension = extname(file);
      try { body = await readFile(file); }
      catch (error) {
        if (!['ENOENT', 'EISDIR'].includes(error.code)) throw error;
        if (extension || path.startsWith('/assets/') || path.startsWith('/icons/')) { response.writeHead(404).end(); return; }
        extension = '.html'; body = await readFile(resolve(root, 'index.html'));
      }
      const immutable = path.startsWith('/assets/') && /-[\w-]{8,}\./.test(path);
      response.writeHead(200, {
        'Content-Type': mime[extension] || 'application/octet-stream',
        'Cache-Control': immutable ? 'public, max-age=31536000, immutable' : 'no-cache, max-age=0, must-revalidate',
        ...(path === '/sw.js' ? { 'Service-Worker-Allowed': '/' } : {}),
      });
      response.end(request.method === 'HEAD' ? undefined : body);
    } catch (error) {
      const status = error instanceof URIError ? 400 : 500;
      if (status === 500) console.error('No se pudo servir la PWA. Ejecuta npm run build.', error);
      response.writeHead(status).end();
    }
  });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const port = Number(process.env.PORT || 4173);
  createAppServer().listen(port, () => console.log(`PWA en http://localhost:${port}`));
}
