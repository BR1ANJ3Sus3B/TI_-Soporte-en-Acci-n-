import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import type { AuthUser } from './domain';

const issuer = (import.meta.env.VITE_KEYCLOAK_ISSUER as string | undefined)?.replace(/\/$/, '');
const clientId = import.meta.env.VITE_KEYCLOAK_CLIENT_ID as string | undefined;
type Session = { accessToken: string; expiresAt: number; user: AuthUser };
type Auth = { user: AuthUser | null; ready: boolean; token?: string; login: (action?: 'register' | 'reset') => Promise<void>; logout: () => void; hasRole: (role: string) => boolean };
const Context = createContext<Auth | null>(null);
const sessionKey = 'ti-soporte-session';
const transactionKey = 'ti-soporte-web-transaction';
const encode = (bytes: Uint8Array) => btoa(String.fromCharCode(...bytes)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
const returnPath = (value: unknown) => typeof value === 'string' && value.startsWith('/') && !value.startsWith('//') && !/[\\\r\n]/.test(value) && value !== '/' ? value : '/inicio';
let restoration: Promise<Session | null> | undefined;

function sessionFrom(token: string): Session {
  const payload = token.split('.')[1];
  const claims = JSON.parse(new TextDecoder().decode(Uint8Array.from(atob(payload.replace(/-/g, '+').replace(/_/g, '/')), (char) => char.charCodeAt(0))));
  if (typeof claims.sub !== 'string' || !claims.sub || typeof claims.exp !== 'number' || claims.exp * 1000 <= Date.now()) throw new Error('Sesión expirada o inválida.');
  const roles: string[] = [...new Set([
    ...(Array.isArray(claims.realm_access?.roles) ? claims.realm_access.roles : []),
    ...(Array.isArray(claims.resource_access?.[clientId ?? '']?.roles) ? claims.resource_access[clientId ?? ''].roles : []),
  ].filter((role): role is string => typeof role === 'string'))];
  return { accessToken: token, expiresAt: claims.exp * 1000, user: { id: claims.sub, name: String(claims.name ?? claims.preferred_username ?? 'Usuario'), email: typeof claims.email === 'string' ? claims.email : undefined, roles } };
}
async function restore(): Promise<Session | null> {
  const params = new URLSearchParams(location.search);
  if (!params.has('code') && !params.has('error')) {
    try {
      const raw = sessionStorage.getItem(sessionKey);
      return raw ? sessionFrom((JSON.parse(raw) as Session).accessToken) : null;
    } catch { sessionStorage.removeItem(sessionKey); return null; }
  }
  try {
    const transaction = JSON.parse(sessionStorage.getItem(transactionKey) ?? 'null') as { state: string; verifier: string; createdAt: number; returnTo: string } | null;
    if (!issuer || !clientId || !transaction || transaction.state !== params.get('state')
      || !/^[A-Za-z0-9._~-]{43,128}$/.test(transaction.verifier) || !Number.isFinite(transaction.createdAt)
      || Date.now() - transaction.createdAt > 600000 || transaction.createdAt > Date.now()) throw new Error('Acceso no válido. Inicia sesión de nuevo desde la PWA.');
    if (params.has('error')) throw new Error('El proveedor canceló o rechazó el acceso.');
    const response = await fetch(`${issuer}/protocol/openid-connect/token`, {
      method: 'POST', signal: AbortSignal.timeout(15000),
      headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
      body: new URLSearchParams({ grant_type: 'authorization_code', client_id: clientId, code: params.get('code')!, redirect_uri: location.origin + '/', code_verifier: transaction.verifier }),
    });
    if (!response.ok) throw new Error('No se pudo completar la sesión. Vuelve a iniciar sesión.');
    const body = await response.json() as { access_token: string };
    const session = sessionFrom(body.access_token);
    sessionStorage.setItem(sessionKey, JSON.stringify({ accessToken: session.accessToken }));
    location.replace(returnPath(transaction.returnTo));
    return session;
  } finally {
    sessionStorage.removeItem(transactionKey);
    history.replaceState({}, '', location.pathname);
  }
}
export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(null);
  const [ready, setReady] = useState(false);
  const [error, setError] = useState<string | null>(null);
  useEffect(() => {
    let active = true;
    restoration ??= restore();
    void restoration.then((value) => { if (active) setSession(value); }).catch((reason: unknown) => {
      if (active) setError(reason instanceof Error ? reason.message : 'No se pudo iniciar sesión.');
    }).finally(() => { if (active) setReady(true); });
    return () => { active = false; };
  }, []);
  useEffect(() => {
    if (!session) return;
    const expire = () => { sessionStorage.removeItem(sessionKey); setSession(null); };
    const timer = window.setTimeout(expire, Math.max(0, Math.min(session.expiresAt - Date.now(), 2 ** 31 - 1)));
    return () => clearTimeout(timer);
  }, [session]);
  const value = useMemo<Auth>(() => ({
    user: session?.user ?? null, ready, token: session?.accessToken,
    hasRole: (role) => Boolean(session?.user.roles.some((item) => item === role || (['admin', 'administrador'].includes(role) && ['admin', 'administrador'].includes(item)))),
    login: async (action) => {
      if (!issuer || !clientId) throw new Error('Keycloak no está configurado para esta PWA.');
      const verifier = encode(crypto.getRandomValues(new Uint8Array(32)));
      const state = crypto.randomUUID();
      const challenge = encode(new Uint8Array(await crypto.subtle.digest('SHA-256', new TextEncoder().encode(verifier))));
      sessionStorage.setItem(transactionKey, JSON.stringify({ state, verifier, createdAt: Date.now(), returnTo: returnPath(location.pathname + location.search) }));
      const url = new URL(`${issuer}/protocol/openid-connect/${action === 'register' ? 'registrations' : 'auth'}`);
      url.search = new URLSearchParams({ client_id: clientId, response_type: 'code', redirect_uri: location.origin + '/', scope: 'openid ti-soporte-api', state, code_challenge: challenge, code_challenge_method: 'S256', ...(action === 'reset' ? { kc_action: 'UPDATE_PASSWORD' } : {}) }).toString();
      location.assign(url.toString());
    },
    logout: () => {
      sessionStorage.removeItem(sessionKey); setSession(null);
      if (issuer && clientId) location.assign(`${issuer}/protocol/openid-connect/logout?${new URLSearchParams({ client_id: clientId, post_logout_redirect_uri: location.origin + '/' })}`);
    },
  }), [session, ready]);
  return <Context.Provider value={value}>{error && <p role="alert" className="notice">{error}</p>}{children}</Context.Provider>;
}
export function useAuth() {
  const value = useContext(Context);
  if (!value) throw new Error('AuthProvider ausente');
  return value;
}
