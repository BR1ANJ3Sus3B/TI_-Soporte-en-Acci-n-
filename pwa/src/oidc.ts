import { createChallenge, createVerifier, safeReturnTo, sessionFromToken, validateTransaction, type OidcTransaction, type Session } from './auth-core';

const issuer = (import.meta.env.VITE_KEYCLOAK_ISSUER as string | undefined)?.replace(/\/$/, '');
const clientId = import.meta.env.VITE_KEYCLOAK_CLIENT_ID as string | undefined;
export const isAuthConfigured = Boolean(issuer && clientId);
export const sessionEvent = 'ti-soporte-session-ended';
const sessionKey = 'ti-soporte-session';
const transactionKey = 'ti-soporte-oidc-transaction';
const callbackPath = '/auth/callback';
let restoration: Promise<Session | null> | undefined;

export function clearSession() {
  try { sessionStorage.removeItem(sessionKey); } finally { window.dispatchEvent(new Event(sessionEvent)); }
}

export function getAccessToken(): string | null {
  try {
    const raw = sessionStorage.getItem(sessionKey);
    const token = raw ? (JSON.parse(raw) as { accessToken?: string }).accessToken : undefined;
    return token && clientId ? sessionFromToken(token, clientId).accessToken : null;
  } catch { return null; }
}

export async function beginLogin(action?: 'register' | 'reset', loginHint?: string) {
  if (!issuer || !clientId) throw new Error('Keycloak no está configurado para esta PWA.');
  const transaction: OidcTransaction = {
    verifier: createVerifier(), state: crypto.randomUUID(),
    redirectUri: location.origin + callbackPath,
    returnTo: safeReturnTo(location.pathname === '/login' ? new URLSearchParams(location.search).get('returnTo') : location.pathname + location.search),
    createdAt: Date.now(),
  };
  const url = new URL(`${issuer}/protocol/openid-connect/${action === 'register' ? 'registrations' : 'auth'}`);
  url.search = new URLSearchParams({
    client_id: clientId, response_type: 'code', redirect_uri: transaction.redirectUri,
    scope: 'openid profile email ti-soporte-api', state: transaction.state,
    code_challenge: await createChallenge(transaction.verifier), code_challenge_method: 'S256',
    ...(loginHint ? { login_hint: loginHint } : {}),
    ...(action === 'reset' ? { kc_action: 'UPDATE_PASSWORD' } : {}),
  }).toString();
  try { sessionStorage.setItem(transactionKey, JSON.stringify(transaction)); }
  catch { throw new Error('Habilita el almacenamiento de esta pestaña para iniciar sesión.'); }
  location.assign(url.toString());
}

async function restore(): Promise<Session | null> {
  if (location.pathname !== callbackPath) {
    const token = getAccessToken();
    if (token && clientId) return sessionFromToken(token, clientId);
    sessionStorage.removeItem(sessionKey);
    return null;
  }
  try {
    if (!issuer || !clientId) throw new Error('Keycloak no está configurado para esta PWA.');
    const params = new URLSearchParams(location.search);
    const transaction = validateTransaction(JSON.parse(sessionStorage.getItem(transactionKey) ?? 'null'), params.get('state'), location.origin + callbackPath);
    if (params.has('error')) throw new Error('El proveedor canceló o rechazó el acceso. Vuelve a intentarlo.');
    const code = params.get('code');
    if (!code) throw new Error('El proveedor no devolvió un código de acceso.');
    const response = await fetch(`${issuer}/protocol/openid-connect/token`, {
      method: 'POST', signal: AbortSignal.timeout(15000),
      headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
      body: new URLSearchParams({ grant_type: 'authorization_code', client_id: clientId, code,
        redirect_uri: transaction.redirectUri, code_verifier: transaction.verifier }),
    });
    if (!response.ok) throw new Error('No se pudo completar la sesión. Vuelve a iniciar sesión.');
    const body = await response.json() as { access_token?: unknown };
    if (typeof body.access_token !== 'string') throw new Error('Respuesta de acceso inválida.');
    const session = sessionFromToken(body.access_token, clientId);
    sessionStorage.setItem(sessionKey, JSON.stringify({ accessToken: session.accessToken }));
    sessionStorage.setItem('ti-soporte-return-to', transaction.returnTo);
    return session;
  } catch (error) {
    sessionStorage.removeItem(sessionKey);
    throw error;
  } finally {
    sessionStorage.removeItem(transactionKey);
    // Remove authorization codes before rendering the callback result.
    history.replaceState({}, '', callbackPath);
  }
}

// A shared promise prevents StrictMode/remounts from redeeming a one-use code twice.
export function restoreSession(): Promise<Session | null> {
  restoration ??= restore();
  return restoration;
}

export function consumeReturnTo(): string {
  const path = safeReturnTo(sessionStorage.getItem('ti-soporte-return-to'));
  sessionStorage.removeItem('ti-soporte-return-to');
  return path;
}

export async function beginLogout(): Promise<void> {
  clearSession();
  if (issuer && clientId) {
    location.assign(`${issuer}/protocol/openid-connect/logout?${new URLSearchParams({ client_id: clientId, post_logout_redirect_uri: location.origin + '/login' })}`);
  }
}
