// Isolated fixtures: no real credentials, database or Keycloak are used.
import { createServer } from 'node:http';
import { createHash, randomUUID } from 'node:crypto';

const codes = new Map();
const exchanges = new Map();
const mission = { id: 'remote-1', title: 'Misión remota de prueba', category: 'Redes', description: 'Diagnóstico publicado por la API.', objectives: ['Documentar evidencia'], requirements: [], difficulty: 'Básica', duration: '10 min', status: 'Disponible', level: 1 };
createServer(async (request, response) => {
  response.setHeader('Access-Control-Allow-Origin', 'http://127.0.0.1:4183');
  response.setHeader('Access-Control-Allow-Headers', 'Authorization, Content-Type');
  if (request.method === 'OPTIONS') { response.writeHead(204).end(); return; }
  const url = new URL(request.url, 'http://127.0.0.1:4199');
  const json = (data, status = 200) => { response.writeHead(status, { 'Content-Type': 'application/json' }); response.end(JSON.stringify(data)); };
  if (url.pathname.endsWith('/openid-connect/auth') || url.pathname.endsWith('/openid-connect/registrations')) {
    const code = randomUUID(); codes.set(code, Object.fromEntries(url.searchParams));
    const target = new URL(url.searchParams.get('redirect_uri'));
    target.search = new URLSearchParams({ code, state: url.searchParams.get('state') }).toString();
    response.writeHead(302, { Location: target.toString() }).end(); return;
  }
  if (url.pathname.endsWith('/openid-connect/token')) {
    const chunks = []; for await (const chunk of request) chunks.push(chunk);
    const form = new URLSearchParams(Buffer.concat(chunks).toString());
    const code = form.get('code');
    exchanges.set(code, (exchanges.get(code) ?? 0) + 1);
    const transaction = codes.get(code); codes.delete(code);
    const verifier = form.get('code_verifier') ?? '';
    if (!transaction || !/^[A-Za-z0-9._~-]{43,128}$/.test(verifier)
      || createHash('sha256').update(verifier).digest('base64url') !== transaction.code_challenge
      || form.get('redirect_uri') !== transaction.redirect_uri) { json({ error: 'invalid_grant' }, 400); return; }
    const payload = { sub: 'fixture-user', name: 'Usuario de prueba', exp: Math.floor(Date.now() / 1000) + 300, realm_access: { roles: ['jugador'] }, resource_access: { 'test-pwa': { roles: ['administrador'] } } };
    json({ access_token: `header.${Buffer.from(JSON.stringify(payload)).toString('base64url')}.fixture` }); return;
  }
  if (url.pathname.endsWith('/openid-connect/logout')) { response.writeHead(302, { Location: url.searchParams.get('post_logout_redirect_uri') }).end(); return; }
  if (url.pathname === '/test/stats') { json({ exchanges: [...exchanges.values()] }); return; }
  if (url.pathname === '/api/v1/missions') { json([mission]); return; }
  if (url.pathname === '/api/v1/missions/remote-1') { await new Promise((resolve) => setTimeout(resolve, 150)); json(mission); return; }
  if (url.pathname === '/api/v1/levels') { json([{ id: 'level-1', title: 'Primer nivel', description: 'Publicado', order: 1, unlocked: true, requiredMissionCodes: [] }]); return; }
  if (url.pathname === '/api/v1/achievements' || url.pathname === '/api/v1/guides') { json([]); return; }
  if (['/api/v1/profile', '/api/v1/progress'].includes(url.pathname)) {
    if (!request.headers.authorization) { json({ error: 'unauthorized' }, 401); return; }
    response.setHeader('Cache-Control', 'private, no-store');
    json(url.pathname.endsWith('/profile') ? { id: 'fixture-user', name: 'Perfil verificado', email: 'test@example.test', roles: ['jugador'], level: 2, xp: 250, missionsCompleted: 1, incidentsResolved: 1 }
      : { level: 2, xp: 250, nextLevelXp: 500, completedMissionIds: ['remote-1'], inProgressMissionIds: [] }); return;
  }
  json({ error: 'not_found' }, 404);
}).listen(4199, '127.0.0.1');
