export type AppRole = 'student' | 'teacher' | 'admin';
export type AuthUser = {
  id: string;
  username: string;
  name: string;
  email?: string;
  roles: string[];
  role: AppRole | null;
};
export type Session = { accessToken: string; expiresAt: number; user: AuthUser };

const aliases: Record<string, string[]> = {
  admin: ['admin', 'administrador'],
  teacher: ['teacher', 'docente'],
  student: ['student', 'jugador', 'estudiante'],
};

export function hasRole(roles: string[], role: string): boolean {
  const group = Object.values(aliases).find((items) => items.includes(role)) ?? [role];
  return roles.some((item) => group.includes(item));
}

export function base64url(bytes: Uint8Array): string {
  return btoa(String.fromCharCode(...bytes)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

export function createVerifier(): string {
  return base64url(crypto.getRandomValues(new Uint8Array(32)));
}

export async function createChallenge(verifier: string): Promise<string> {
  return base64url(new Uint8Array(await crypto.subtle.digest('SHA-256', new TextEncoder().encode(verifier))));
}

export function safeReturnTo(value: unknown): string {
  return typeof value === 'string' && value.startsWith('/') && !value.startsWith('//')
    && !/[\\\r\n]/.test(value) && !value.startsWith('/auth/callback') ? value : '/inicio';
}

export function sessionFromToken(token: string, clientId: string, now = Date.now()): Session {
  const payload = token.split('.')[1];
  if (!payload) throw new Error('El proveedor no devolvió un token válido.');
  const bytes = Uint8Array.from(atob(payload.replace(/-/g, '+').replace(/_/g, '/')), (c) => c.charCodeAt(0));
  const claims = JSON.parse(new TextDecoder().decode(bytes));
  if (typeof claims.sub !== 'string' || !claims.sub || typeof claims.exp !== 'number' || claims.exp * 1000 <= now) {
    throw new Error('La sesión recibida no es válida o ya expiró.');
  }
  // These claims describe the UI. The API must verify signature, issuer, audience and permissions.
  const roles = [...new Set([
    ...(Array.isArray(claims.realm_access?.roles) ? claims.realm_access.roles : []),
    ...(Array.isArray(claims.resource_access?.[clientId]?.roles) ? claims.resource_access[clientId].roles : []),
  ].filter((role): role is string => typeof role === 'string'))];
  return {
    accessToken: token,
    expiresAt: claims.exp * 1000,
    user: {
      id: claims.sub,
      username: String(claims.preferred_username ?? claims.sub),
      name: String(claims.name ?? claims.preferred_username ?? 'Usuario'),
      email: typeof claims.email === 'string' ? claims.email : undefined,
      roles,
      role: hasRole(roles, 'admin') ? 'admin' : hasRole(roles, 'teacher') ? 'teacher' : hasRole(roles, 'student') ? 'student' : null,
    },
  };
}

export type OidcTransaction = { state: string; verifier: string; redirectUri: string; returnTo: string; createdAt: number };
export function validateTransaction(value: unknown, state: string | null, redirectUri: string, now = Date.now()): OidcTransaction {
  const tx = value as Partial<OidcTransaction> | null;
  if (!tx || typeof tx.state !== 'string' || !tx.state || tx.state !== state
    || typeof tx.verifier !== 'string' || !/^[A-Za-z0-9._~-]{43,128}$/.test(tx.verifier)
    || tx.redirectUri !== redirectUri || typeof tx.createdAt !== 'number'
    || tx.createdAt > now || now - tx.createdAt > 10 * 60 * 1000) {
    throw new Error('El enlace de acceso expiró o no corresponde a esta pestaña. Vuelve a iniciar sesión.');
  }
  return { ...tx, returnTo: safeReturnTo(tx.returnTo) } as OidcTransaction;
}
