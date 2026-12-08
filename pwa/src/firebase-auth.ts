import type { Session } from './auth-core';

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
