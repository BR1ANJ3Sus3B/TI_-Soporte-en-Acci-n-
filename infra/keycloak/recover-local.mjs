// Explicit, local-only recovery for an existing Keycloak 26 dev-file container.
// A temporary administrator is deleted after repairing and verifying the clients.
import { execFileSync } from 'node:child_process';
import { randomBytes } from 'node:crypto';
import { readFile, writeFile, unlink } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

if (!process.argv.includes('--apply')) throw new Error('Esta recuperación requiere autorización explícita: --apply.');
const container = 'ti-soporte-keycloak';
const base = 'http://localhost:8080';
const stateFile = join(tmpdir(), 'opencode', 'ti-keycloak-recovery.json');
const docker = (args, options = {}) => execFileSync('docker', args, { encoding: 'utf8', timeout: 180000, ...options });
const mounts = JSON.parse(docker(['inspect', container, '--format', '{{json .Mounts}}']));
const volume = mounts.find((mount) => mount.Type === 'volume' && mount.Destination === '/opt/keycloak/data');
if (volume?.Name !== 'keycloak_keycloak_data') throw new Error('El contenedor no usa el volumen local esperado.');
const image = docker(['inspect', container, '--format', '{{.Image}}']).trim();
let state;
try {
  state = JSON.parse(await readFile(stateFile, 'utf8'));
  if (!state.username?.startsWith('ti-repair-') || typeof state.password !== 'string') throw new Error('Estado de recuperación no válido.');
} catch (error) {
  if (error.code !== 'ENOENT') throw error;
  state = { username: `ti-repair-${randomBytes(8).toString('hex')}`, password: randomBytes(36).toString('base64url'), created: false };
  await writeFile(stateFile, JSON.stringify(state), { flag: 'wx', mode: 0o600 });
}

if (!state.created) {
  console.log('Deteniendo Keycloak para crear el administrador temporal…');
  docker(['stop', '--timeout', '30', container], { stdio: 'inherit' });
  try {
    docker(['run', '--rm', '--network', 'none', '--mount', `type=volume,source=${volume.Name},target=/opt/keycloak/data`,
      '--env', 'TI_RECOVERY_PASSWORD', image, 'bootstrap-admin', 'user', '--db', 'dev-file',
      '--username', state.username, '--password:env', 'TI_RECOVERY_PASSWORD', '--no-prompt'],
    { env: { ...process.env, TI_RECOVERY_PASSWORD: state.password }, stdio: 'inherit' });
    state.created = true;
    await writeFile(stateFile, JSON.stringify(state), { mode: 0o600 });
  } finally {
    console.log('Iniciando nuevamente Keycloak…');
    docker(['start', container], { stdio: 'inherit' });
  }
}

let ready = false;
for (let attempt = 0; attempt < 90; attempt++) {
  try {
    const response = await fetch(`${base}/realms/master/.well-known/openid-configuration`, { signal: AbortSignal.timeout(2000) });
    if (response.ok) { ready = true; break; }
  } catch { /* Wait until Keycloak is ready. */ }
  await new Promise((resolve) => setTimeout(resolve, 1000));
}
if (!ready) throw new Error('Keycloak no respondió. El estado temporal permite reanudar esta herramienta.');
const login = await fetch(`${base}/realms/master/protocol/openid-connect/token`, {
  method: 'POST', signal: AbortSignal.timeout(15000), headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
  body: new URLSearchParams({ grant_type: 'password', client_id: 'admin-cli', username: state.username, password: state.password }),
});
if (!login.ok) throw new Error(`No se pudo acceder con el administrador temporal (${login.status}). El estado se conserva para completar la limpieza.`);
const { access_token: token } = await login.json();
const headers = { Authorization: `Bearer ${token}` };
try {
  execFileSync(process.execPath, [fileURLToPath(new URL('./repair-local.mjs', import.meta.url)), '--apply'], {
    env: { ...process.env, KC_REPAIR_USERNAME: state.username, KC_REPAIR_PASSWORD: state.password }, stdio: 'inherit', timeout: 45000,
  });
  for (const [client, redirect] of [['ti-soporte-flutter-web', 'http://localhost:5173/'], ['ti-soporte-pwa', 'http://localhost:5173/auth/callback']]) {
    if (client === 'ti-soporte-pwa') {
      const existing = await fetch(`${base}/admin/realms/ti-soporte/clients?clientId=${client}`, { headers, signal: AbortSignal.timeout(15000) });
      if (!existing.ok) throw new Error('No se pudo comprobar el cliente PWA opcional.');
      if ((await existing.json()).length === 0) continue;
    }
    const url = new URL(`${base}/realms/ti-soporte/protocol/openid-connect/auth`);
    url.search = new URLSearchParams({ client_id: client, response_type: 'code', redirect_uri: redirect, scope: 'openid ti-soporte-api',
      state: randomBytes(16).toString('hex'), code_challenge: randomBytes(32).toString('base64url'), code_challenge_method: 'S256' }).toString();
    const response = await fetch(url, { signal: AbortSignal.timeout(15000), redirect: 'manual' });
    const html = await response.text();
    if (response.status !== 200 || !html.includes('kc-form-login')) throw new Error(`El formulario de acceso de ${client} no está disponible (${response.status}).`);
    console.log(`${client}: formulario de acceso verificado (HTTP 200).`);
  }
} finally {
  const response = await fetch(`${base}/admin/realms/master/users?username=${encodeURIComponent(state.username)}&exact=true`, { headers, signal: AbortSignal.timeout(15000) });
  if (!response.ok) throw new Error('No se pudo comprobar el administrador temporal; se conserva el estado para reintentar la limpieza.');
  const users = await response.json();
  const user = users.find((item) => item.username === state.username);
  if (user) {
    const deleted = await fetch(`${base}/admin/realms/master/users/${user.id}`, { method: 'DELETE', headers, signal: AbortSignal.timeout(15000) });
    if (deleted.status !== 204) throw new Error('No se pudo eliminar el administrador temporal; se conserva el estado de recuperación.');
  }
  await unlink(stateFile);
  state.password = undefined;
  console.log('Administrador temporal eliminado y credenciales temporales retiradas.');
}
