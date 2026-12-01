import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import type { AuthUser } from './domain';

const issuer = import.meta.env.VITE_KEYCLOAK_ISSUER as string | undefined;
const clientId = import.meta.env.VITE_KEYCLOAK_CLIENT_ID as string | undefined;
const sessionKey = 'ti-soporte-session';
const verifierKey = 'ti-soporte-pkce';
const stateKey = 'ti-soporte-oidc-state';
type Action = 'register' | 'reset';
type Session = { accessToken: string; expiresAt: number; user: AuthUser };
type Auth = { user: AuthUser | null; ready: boolean; error: string | null; token?: string; login: (action?: Action, loginHint?: string) => Promise<void>; logout: () => void; hasRole: (role: string) => boolean };
const Ctx = createContext<Auth | null>(null);

const decode = (input: string) => JSON.parse(decodeURIComponent(escape(atob(input.replace(/-/g, '+').replace(/_/g, '/'))))) as Record<string, unknown>;
const randomVerifier = () => crypto.getRandomValues(new Uint8Array(32)).reduce((value, byte) => value + String.fromCharCode(byte), '');
async function challenge(value: string) { const bytes = await crypto.subtle.digest('SHA-256', new TextEncoder().encode(value)); return btoa(String.fromCharCode(...new Uint8Array(bytes))).replace(/\+/g, '-').replace(/\//g, '_').replace(/=/g, ''); }
function sessionFrom(token: string): Session { const claims = decode(token.split('.')[1]); return { accessToken: token, expiresAt: Number(claims.exp || 0) * 1000, user: { id: String(claims.sub), name: String(claims.name || claims.preferred_username || 'Usuario'), email: typeof claims.email === 'string' ? claims.email : undefined, roles: Array.isArray((claims.realm_access as { roles?: unknown[] })?.roles) ? ((claims.realm_access as { roles: string[] }).roles) : [] } }; }

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(null);
  const [ready, setReady] = useState(false);
  const [error, setError] = useState<string | null>(null);
  useEffect(() => { const restore = async () => { try { const params = new URLSearchParams(location.search); const code = params.get('code'); const returnedState = params.get('state'); const verifier = sessionStorage.getItem(verifierKey); const expectedState = sessionStorage.getItem(stateKey); if (params.get('error')) { setError('El proveedor de identidad no pudo completar el acceso. Inténtalo de nuevo.'); history.replaceState({}, '', location.pathname); } else if (code) { if (!issuer || !clientId || !verifier || !expectedState || returnedState !== expectedState) throw new Error('invalid_callback'); const response = await fetch(`${issuer}/protocol/openid-connect/token`, { method: 'POST', headers: { 'Content-Type': 'application/x-www-form-urlencoded' }, body: new URLSearchParams({ grant_type: 'authorization_code', client_id: clientId, code, redirect_uri: location.origin + location.pathname, code_verifier: verifier }) }); if (!response.ok) throw new Error('token_exchange_failed'); const body = await response.json() as { access_token: string }; const current = sessionFrom(body.access_token); sessionStorage.setItem(sessionKey, JSON.stringify(current)); history.replaceState({}, '', location.pathname); setSession(current); } else { const raw = sessionStorage.getItem(sessionKey); if (raw) { const current = JSON.parse(raw) as Session; if (current.expiresAt > Date.now()) setSession(current); else sessionStorage.removeItem(sessionKey); } } } catch { setError('No fue posible validar el inicio de sesión. Vuelve a intentarlo.'); history.replaceState({}, '', location.pathname); } finally { sessionStorage.removeItem(verifierKey); sessionStorage.removeItem(stateKey); setReady(true); } }; void restore(); }, []);
  const value = useMemo<Auth>(() => ({ user: session?.user ?? null, ready, error, token: session?.accessToken, hasRole: (role) => Boolean(session?.user.roles.includes(role)), login: async (action, loginHint) => { if (!issuer || !clientId) throw new Error('Keycloak no está configurado para esta PWA.'); const verifier = randomVerifier(); const state = crypto.randomUUID(); sessionStorage.setItem(verifierKey, verifier); sessionStorage.setItem(stateKey, state); const url = new URL(`${issuer}/protocol/openid-connect/auth`); url.search = new URLSearchParams({ client_id: clientId, response_type: 'code', redirect_uri: location.origin + location.pathname, scope: 'openid profile email', state, code_challenge: await challenge(verifier), code_challenge_method: 'S256', ...(loginHint ? { login_hint: loginHint } : {}), ...(action === 'register' ? { kc_action: 'register' } : action === 'reset' ? { kc_action: 'UPDATE_PASSWORD' } : {}) }).toString(); location.assign(url.toString()); }, logout: () => { sessionStorage.removeItem(sessionKey); setSession(null); if (issuer && clientId) location.assign(`${issuer}/protocol/openid-connect/logout?${new URLSearchParams({ client_id: clientId, post_logout_redirect_uri: location.origin }).toString()}`); } }), [session, ready, error]);
  return <Ctx.Provider value={value}>{children}</Ctx.Provider>;
}
export function useAuth() { const value = useContext(Ctx); if (!value) throw new Error('AuthProvider ausente'); return value; }
