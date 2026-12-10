import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { hasRole as matchesRole, type Session } from './auth-core';
import type { SocialProvider } from './firebase-auth';
import { authenticate, authenticateSocial, clearFirebaseProviderSession, clearFirebaseSession, restoreFirebaseSession } from './firebase-auth';
import { clearBackgroundCredential } from './background-views';
import { api, endpoint } from './lib';

type Auth = {
  user: Session['user'] | null; ready: boolean; error: string | null; token?: string; firebaseToken?: string; firebaseExpiresAt?: number;
  status: 'loading' | 'authenticated' | 'anonymous'; isAuthenticated: boolean; isLoading: boolean;
  signIn: (email: string, password: string) => Promise<void>;
  signUp: (email: string, password: string) => Promise<void>;
  signInSocial: (provider: SocialProvider) => Promise<void>;
  logout: () => Promise<void>; hasRole: (role: string) => boolean;
};
const Context = createContext<Auth | null>(null);
export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(restoreFirebaseSession);
  const [serverRoles, setServerRoles] = useState<{ token: string; roles: string[] } | null>(null);
  useEffect(() => {
    const token = session?.accessToken;
    const path = endpoint('PROFILE');
    if (!token || !path) return;
    const controller = new AbortController();
    void api<{ roles?: unknown }>(path, token, controller.signal).then((profile) => {
      if (!controller.signal.aborted) setServerRoles({ token, roles: Array.isArray(profile.roles) ? profile.roles.filter((role): role is string => typeof role === 'string') : [] });
    }).catch(() => { if (!controller.signal.aborted) setServerRoles(null); });
    return () => controller.abort();
  }, [session?.accessToken]);
  useEffect(() => {
    if (!session) return;
    const timer = window.setTimeout(() => { clearFirebaseSession(); setSession(null); void clearBackgroundCredential(session.user.id).catch(() => {}); void clearFirebaseProviderSession().catch(() => {}); }, Math.max(0, session.expiresAt - Date.now()));
    return () => window.clearTimeout(timer);
  }, [session]);
  const value = useMemo<Auth>(() => ({
    user: session ? { ...session.user, roles: serverRoles?.token === session.accessToken ? serverRoles.roles : [] } : null, ready: true, error: null, token: session?.accessToken, firebaseToken: session?.accessToken, firebaseExpiresAt: session?.expiresAt,
    status: session ? 'authenticated' : 'anonymous', isAuthenticated: Boolean(session), isLoading: false,
    signIn: async (email, password) => { setSession(await authenticate(email, password, false)); },
    signUp: async (email, password) => { setSession(await authenticate(email, password, true)); },
    signInSocial: async (provider) => { setSession(await authenticateSocial(provider)); },
    logout: async () => { clearFirebaseSession(); setSession(null); if (session) { await clearBackgroundCredential(session.user.id).catch(() => {}); const push = await import('./push'); await push.disablePush(session.user.id, session.accessToken).catch(() => {}); } await clearFirebaseProviderSession().catch(() => {}); }, hasRole: (role) => Boolean(session && serverRoles?.token === session.accessToken && matchesRole(serverRoles.roles, role)),
  }), [session, serverRoles]);
  return <Context.Provider value={value}>{children}</Context.Provider>;
}
export function useAuth() {
  const context = useContext(Context);
  if (!context) throw new Error('AuthProvider ausente');
  return context;
}
