import type { Session } from './auth-core';
import { initializeApp, getApps, getApp } from '@firebase/app';
import { getAuth, initializeAuth, GoogleAuthProvider, GithubAuthProvider, FacebookAuthProvider, OAuthProvider, signInWithPopup, signOut, inMemoryPersistence, browserPopupRedirectResolver } from '@firebase/auth';

const apiKey = import.meta.env.VITE_FIREBASE_API_KEY as string | undefined;
const sessionKey = 'ti-soporte-firebase-session';
export const firebaseConfigured = Boolean(apiKey);

type FirebaseResponse = { idToken?: string; localId?: string; email?: string; expiresIn?: string; error?: { message?: string } };

export async function authenticate(email: string, password: string, register: boolean): Promise<Session> {
  if (!apiKey) throw new Error('El acceso no está configurado.');
  let response: Response;
  try {
    const action = register ? 'signUp' : 'signInWithPassword';
    response = await fetch(`https://identitytoolkit.googleapis.com/v1/accounts:${action}?key=${encodeURIComponent(apiKey)}`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: email.trim(), password, returnSecureToken: true }),
      signal: AbortSignal.timeout(15000),
    });
  } catch { throw new Error('No se pudo conectar. Revisa tu conexión e inténtalo de nuevo.'); }
  const data = await response.json() as FirebaseResponse;
  if (!response.ok) {
    const errors: Record<string, string> = {
      EMAIL_EXISTS: 'Ya existe una cuenta con ese correo.', INVALID_EMAIL: 'Escribe un correo válido.',
      WEAK_PASSWORD: 'La contraseña debe tener al menos seis caracteres.', INVALID_LOGIN_CREDENTIALS: 'El correo o la contraseña son incorrectos.',
      INVALID_PASSWORD: 'El correo o la contraseña son incorrectos.', EMAIL_NOT_FOUND: 'El correo o la contraseña son incorrectos.',
      TOO_MANY_ATTEMPTS_TRY_LATER: 'Demasiados intentos. Espera antes de volver a intentar.', USER_DISABLED: 'Esta cuenta está deshabilitada.',
    };
    const code = data.error?.message?.split(' : ')[0] ?? '';
    throw new Error(errors[code] ?? 'No se pudo completar el acceso. Inténtalo de nuevo.');
  }
  if (!data.idToken || !data.localId || !data.email || !Number(data.expiresIn)) throw new Error('El servicio devolvió una respuesta incompleta.');
  const session: Session = { accessToken: data.idToken, expiresAt: Date.now() + Number(data.expiresIn) * 1000,
    user: { id: data.localId, username: data.email, name: data.email, email: data.email, roles: [], role: null } };
  try { sessionStorage.setItem(sessionKey, JSON.stringify(session)); } catch { /* La sesión permanece en memoria. */ }
  return session;
}

export function restoreFirebaseSession(): Session | null {
  try {
    const value = JSON.parse(sessionStorage.getItem(sessionKey) ?? 'null') as Session | null;
    if (value && typeof value.accessToken === 'string' && typeof value.user?.id === 'string' && typeof value.expiresAt === 'number' && value.expiresAt > Date.now()) {
      return { ...value, user: { ...value.user, roles: [], role: null } };
    }
    sessionStorage.removeItem(sessionKey);
  } catch { /* No se restaura una sesión inválida. */ }
  return null;
}

export function clearFirebaseSession() { try { sessionStorage.removeItem(sessionKey); } catch { /* Sin almacenamiento disponible. */ } }

export async function requestPasswordReset(email: string): Promise<void> {
  if (!apiKey) throw new Error('El acceso no está configurado.');
  let response: Response;
  try {
    response = await fetch(`https://identitytoolkit.googleapis.com/v1/accounts:sendOobCode?key=${encodeURIComponent(apiKey)}`, {
      method: 'POST', headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ requestType: 'PASSWORD_RESET', email: email.trim() }),
      signal: AbortSignal.timeout(15000),
    });
  } catch { throw new Error('No se pudo conectar. Revisa tu conexión e inténtalo de nuevo.'); }
  if (!response.ok) {
    const data = await response.json().catch(() => ({})) as FirebaseResponse;
    const code = data.error?.message?.split(' : ')[0];
    // Do not disclose whether an email has an account.
    if (code === 'EMAIL_NOT_FOUND') return;
    if (code === 'INVALID_EMAIL') throw new Error('Escribe un correo válido.');
    if (code === 'TOO_MANY_ATTEMPTS_TRY_LATER') throw new Error('Demasiados intentos. Espera antes de volver a intentar.');
    throw new Error('No se pudo solicitar la recuperación. Inténtalo de nuevo.');
  }
}

export type SocialProvider = 'google' | 'github' | 'facebook' | 'linkedin';
export const socialEnabled: Record<SocialProvider, boolean> = {
  google: true,
  github: import.meta.env.VITE_AUTH_GITHUB_ENABLED === 'true',
  facebook: import.meta.env.VITE_AUTH_FACEBOOK_ENABLED === 'true',
  linkedin: /^oidc\.[a-zA-Z0-9._-]+$/.test(import.meta.env.VITE_AUTH_LINKEDIN_PROVIDER_ID ?? ''),
};
export async function authenticateSocial(providerName: SocialProvider): Promise<Session> {
  const authDomain = import.meta.env.VITE_FIREBASE_AUTH_DOMAIN as string | undefined;
  const projectId = import.meta.env.VITE_FIREBASE_PROJECT_ID as string | undefined;
  const appId = import.meta.env.VITE_FIREBASE_APP_ID as string | undefined;
  if (!apiKey || !authDomain || !projectId || !appId || !socialEnabled[providerName]) throw new Error('Este método de acceso aún no está configurado.');
  try {
    const exists = getApps().length > 0;
    const app = exists ? getApp() : initializeApp({ apiKey, authDomain, projectId, appId });
    const auth = exists ? getAuth(app) : initializeAuth(app, { persistence: inMemoryPersistence, popupRedirectResolver: browserPopupRedirectResolver });
    const provider = providerName === 'google' ? new GoogleAuthProvider() : providerName === 'github' ? new GithubAuthProvider() : providerName === 'facebook' ? new FacebookAuthProvider() : new OAuthProvider(import.meta.env.VITE_AUTH_LINKEDIN_PROVIDER_ID as string);
    if (providerName === 'linkedin') { provider.addScope('openid'); provider.addScope('profile'); provider.addScope('email'); }
    const result = await signInWithPopup(auth, provider);
    const token = await result.user.getIdTokenResult();
    const email = result.user.email ?? '';
    const session: Session = { accessToken: token.token, expiresAt: Date.parse(token.expirationTime), user: { id: result.user.uid, username: email || result.user.uid, name: result.user.displayName || email || 'Usuario', email, roles: [], role: null } };
    try { sessionStorage.setItem(sessionKey, JSON.stringify(session)); } catch { /* La sesión permanece en memoria. */ }
    return session;
  } catch (error) {
    const code = (error as { code?: string })?.code;
    if (code === 'auth/popup-closed-by-user' || code === 'auth/cancelled-popup-request') throw new Error('Cerraste la ventana de acceso antes de terminar.', { cause: error });
    if (code === 'auth/popup-blocked') throw new Error('El navegador bloqueó la ventana de acceso. Permite ventanas emergentes e inténtalo de nuevo.', { cause: error });
    if (code === 'auth/unauthorized-domain') throw new Error('Este dominio aún no está autorizado en Firebase.', { cause: error });
    if (code === 'auth/account-exists-with-different-credential') throw new Error('Ya existe una cuenta con este correo usando otro método de acceso.', { cause: error });
    if (code === 'auth/network-request-failed') throw new Error('No se pudo conectar. Revisa tu conexión.', { cause: error });
    throw new Error('No se pudo iniciar sesión con este proveedor. Revisa la configuración e inténtalo de nuevo.', { cause: error });
  }
}


export async function clearFirebaseProviderSession() {
  if (getApps().length) await signOut(getAuth(getApp()));
}
