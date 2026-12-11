export type { AppRole, AuthUser } from '../auth-core';
export type AuthStatus = 'loading' | 'authenticated' | 'anonymous';
export { isAuthConfigured, getAccessToken, beginLogin as login, beginLogout as logout, beginLogout } from '../oidc';
