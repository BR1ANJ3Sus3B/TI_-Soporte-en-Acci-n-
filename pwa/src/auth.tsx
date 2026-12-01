import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { hasRole, type Session } from './auth-core';
import { beginLogin, beginLogout, clearSession, restoreSession, sessionEvent } from './oidc';

type Auth = {
  user: Session['user'] | null;
  ready: boolean;
  error: string | null;
  token?: string;
  status: 'loading' | 'authenticated' | 'anonymous';
  isAuthenticated: boolean;
  isLoading: boolean;
  login: typeof beginLogin;
  logout: typeof beginLogout;
  hasRole: (role: string) => boolean;
};
const Context = createContext<Auth | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(null);
  const [ready, setReady] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    const invalidate = () => { setSession(null); setError('Tu sesión terminó. Inicia sesión para continuar.'); };
    window.addEventListener(sessionEvent, invalidate);
    void restoreSession().then((current) => {
      if (active) setSession(current);
    }).catch((reason: unknown) => {
      if (active) setError(reason instanceof Error ? reason.message : 'No se pudo completar el acceso.');
    }).finally(() => { if (active) setReady(true); });
    return () => { active = false; window.removeEventListener(sessionEvent, invalidate); };
  }, []);

  useEffect(() => {
    if (!session) return;
    const expire = () => { if (session.expiresAt <= Date.now()) clearSession(); };
    const timer = window.setTimeout(expire, Math.max(0, Math.min(session.expiresAt - Date.now(), 2 ** 31 - 1)));
    window.addEventListener('focus', expire);
    document.addEventListener('visibilitychange', expire);
    return () => { clearTimeout(timer); window.removeEventListener('focus', expire); document.removeEventListener('visibilitychange', expire); };
  }, [session]);

  const value = useMemo<Auth>(() => ({
    user: session?.user ?? null, ready, error, token: session?.accessToken,
    status: !ready ? 'loading' : session ? 'authenticated' : 'anonymous',
    isAuthenticated: Boolean(session), isLoading: !ready,
    login: beginLogin, logout: beginLogout,
    hasRole: (role) => hasRole(session?.user.roles ?? [], role),
  }), [session, ready, error]);
  return <Context.Provider value={value}>{children}</Context.Provider>;
}

export function useAuth() {
  const context = useContext(Context);
  if (!context) throw new Error('AuthProvider ausente');
  return context;
}
