import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { type Session } from './auth-core';
import { authenticate, clearFirebaseSession, restoreFirebaseSession } from './firebase-auth';

type Auth = {
  user: Session['user'] | null; ready: boolean; error: string | null; token?: string;
  status: 'loading' | 'authenticated' | 'anonymous'; isAuthenticated: boolean; isLoading: boolean;
  signIn: (email: string, password: string) => Promise<void>;
  signUp: (email: string, password: string) => Promise<void>;
  logout: () => Promise<void>; hasRole: (role: string) => boolean;
};
const Context = createContext<Auth | null>(null);
export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(restoreFirebaseSession);
  useEffect(() => {
    if (!session) return;
    const timer = window.setTimeout(() => { clearFirebaseSession(); setSession(null); }, Math.max(0, session.expiresAt - Date.now()));
    return () => window.clearTimeout(timer);
  }, [session]);
  const value = useMemo<Auth>(() => ({
    user: session?.user ?? null, ready: true, error: null, token: undefined,
    status: session ? 'authenticated' : 'anonymous', isAuthenticated: Boolean(session), isLoading: false,
    signIn: async (email, password) => { setSession(await authenticate(email, password, false)); },
    signUp: async (email, password) => { setSession(await authenticate(email, password, true)); },
    logout: async () => { clearFirebaseSession(); setSession(null); }, hasRole: () => false,
  }), [session]);
  return <Context.Provider value={value}>{children}</Context.Provider>;
}
export function useAuth() {
  const context = useContext(Context);
  if (!context) throw new Error('AuthProvider ausente');
  return context;
}
