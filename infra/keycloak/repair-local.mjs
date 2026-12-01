import { readFile } from 'node:fs/promises';
import { execFileSync } from 'node:child_process';

// Update the existing local web clients without recreating realms or accounts.
// Secrets are read into memory and never printed or written to the repository.
const args = process.argv.slice(2);
const envFile = args[args.indexOf('--env-file') + 1];
const apply = args.includes('--apply');
const base = 'http://localhost:8080';
const username = process.env.KC_REPAIR_USERNAME || 'admin';
let password = process.env.KC_REPAIR_PASSWORD;
if (!password && args.includes('--env-file')) {
  if (!envFile) throw new Error('Falta la ruta de --env-file.');
  const text = await readFile(envFile, 'utf8');
  const value = text.match(/^\s*KC_ADMIN_PASSWORD\s*=\s*(.*)$/m)?.[1]?.trim();
  password = value?.replace(/^(['"])(.*)\1$/, '$2');
} else if (!password) {
  password = execFileSync('docker', ['exec', 'ti-soporte-keycloak', 'printenv', 'KC_BOOTSTRAP_ADMIN_PASSWORD'], { encoding: 'utf8' }).trim();
}
if (!password) throw new Error('No se encontró la contraseña administrativa.');
const tokenResponse = await fetch(`${base}/realms/master/protocol/openid-connect/token`, {
  method: 'POST', signal: AbortSignal.timeout(15000),
  headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
  body: new URLSearchParams({ grant_type: 'password', client_id: 'admin-cli', username, password }),
});
password = undefined;
if (!tokenResponse.ok) throw new Error(`Keycloak rechazó las credenciales administrativas (${tokenResponse.status}). Usa el archivo local con la contraseña vigente.`);
const { access_token: token } = await tokenResponse.json();
async function admin(path, options = {}) {
  const response = await fetch(`${base}/admin/realms/ti-soporte/${path}`, {
    ...options, signal: AbortSignal.timeout(15000),
    headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' },
  });
  if (!response.ok) throw new Error(`No se pudo actualizar ${path} (${response.status}).`);
  return response.status === 204 ? undefined : response.json();
}
for (const clientId of ['ti-soporte-flutter-web', 'ti-soporte-pwa']) {
  const [client] = await admin(`clients?clientId=${encodeURIComponent(clientId)}`);
  if (!client?.id) {
    if (clientId === 'ti-soporte-pwa') {
      console.log('ti-soporte-pwa no existe en este realm; se omite el cliente opcional.');
      continue;
    }
    throw new Error(`No existe el cliente ${clientId}.`);
  }
  const origins = clientId === 'ti-soporte-pwa'
    ? ['http://localhost:5173', 'http://127.0.0.1:5173', 'http://localhost:4173', 'http://127.0.0.1:4173']
    : ['http://localhost:5173', 'http://127.0.0.1:5173'];
  const valid = (values = []) => values.filter((value) => !/:\*\//.test(value) && !/:\*$/.test(value));
  const redirectUris = [...new Set([...valid(client.redirectUris), ...origins.flatMap((origin) => [`${origin}/`, `${origin}/auth/callback`, `${origin}/login`])])];
  const update = { redirectUris, webOrigins: [...new Set([...valid(client.webOrigins), ...origins])], attributes: { ...client.attributes, 'pkce.code.challenge.method': 'S256' } };
  if (apply) await admin(`clients/${client.id}`, { method: 'PUT', body: JSON.stringify(update) });
  console.log(JSON.stringify({ clientId, applied: apply, redirectUris, webOrigins: update.webOrigins }, null, 2));
}
