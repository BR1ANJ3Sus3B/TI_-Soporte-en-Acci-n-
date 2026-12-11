import { createRemoteJWKSet, jwtVerify, decodeJwt } from 'jose';
import { env, isAuthConfigured } from '../config/env.js';
import { ApiError } from '../errors.js';

const jwksCache = new Map();

function getJwks(config) {
  const url = config.keycloakJwksUri ||
    `${config.keycloakIssuer}/protocol/openid-connect/certs`;
  let jwks = jwksCache.get(url);
  if (!jwks) {
    jwks = createRemoteJWKSet(new URL(url));
    jwksCache.set(url, jwks);
  }
  return jwks;
}

export async function verifyAccessToken(token, config = env, resolveKeys = getJwks) {
  if (!isAuthConfigured(config)) {
    throw new ApiError(503, 'keycloak_not_configured', 'La validación OIDC no está configurada en la API.');
  }
  const firebaseIssuer = config.firebaseProjectId && `https://securetoken.google.com/${config.firebaseProjectId}`;
  const unverified = decodeJwt(token);
  const firebaseToken = Boolean(firebaseIssuer && unverified.iss === firebaseIssuer);
  if (!firebaseToken && !(config.keycloakIssuer && config.keycloakAudience?.length)) {
    throw new ApiError(401, 'invalid_token', 'El emisor del token no está configurado.');
  }
  const firebaseJwks = 'https://www.googleapis.com/service_accounts/v1/jwk/securetoken@system.gserviceaccount.com';
  const { payload } = await jwtVerify(token, resolveKeys(firebaseToken ? { keycloakJwksUri: firebaseJwks } : config), {
    issuer: firebaseToken ? firebaseIssuer : config.keycloakIssuer,
    audience: firebaseToken ? config.firebaseProjectId : config.keycloakAudience,
    algorithms: ['RS256'],
  });
  if (typeof payload.sub !== 'string' || !payload.sub) {
    throw new ApiError(401, 'invalid_token', 'El access token no tiene un subject válido.');
  }
  if (firebaseToken && (payload.sub.length > 128 || typeof payload.iat !== 'number' || payload.iat > Date.now() / 1000 || typeof payload.auth_time !== 'number' || payload.auth_time > Date.now() / 1000 || typeof payload.exp !== 'number')) {
    throw new ApiError(401, 'invalid_token', 'El token de Firebase no es válido.');
  }
  return payload;
}

export function rolesFromClaims(claims, clientId = env.keycloakClientId) {
  const roles = new Set();
  const realmRoles = claims?.realm_access?.roles;
  if (Array.isArray(realmRoles)) realmRoles.filter((role) => typeof role === 'string').forEach((role) => roles.add(role));
  const clientRoles = claims?.resource_access?.[clientId]?.roles;
  if (Array.isArray(clientRoles)) clientRoles.filter((role) => typeof role === 'string').forEach((role) => roles.add(role));
  return [...roles];
}

// Firebase custom claims are issued by the trusted identity provider, never by the client.
export function firebaseRoles(claims) {
  const allowed = new Set(['jugador', 'estudiante', 'docente', 'administrador', 'editor', 'institucion']);
  const configured = Array.isArray(claims?.app_roles) ? claims.app_roles.filter((role) => typeof role === 'string' && allowed.has(role)) : [];
  return configured.length ? [...new Set(configured)] : ['jugador'];
}

export function createAuthenticate({ verifier = verifyAccessToken, config = env } = {}) {
  return async function authenticate(request, _response, next) {
    const match = /^Bearer\s+([^\s]+)$/i.exec(request.get('authorization') ?? '');
    if (!match) return next(new ApiError(401, 'missing_bearer_token', 'Envía el access token como Bearer token.'));
    try {
      const claims = await verifier(match[1], config);
      request.auth = {
        subject: claims.iss === `https://securetoken.google.com/${config.firebaseProjectId}` ? `firebase:${claims.sub}` : claims.sub,
        claims,
        roles: claims.iss === `https://securetoken.google.com/${config.firebaseProjectId}` ? firebaseRoles(claims) : rolesFromClaims(claims, config.keycloakClientId),
      };
      return next();
    } catch (error) {
      if (error instanceof ApiError) return next(error);
      if (error instanceof TypeError || error?.name === 'AbortError' || error?.code === 'ERR_JWKS_TIMEOUT') {
        return next(new ApiError(503, 'keycloak_unavailable', 'Keycloak no está disponible para validar el token.'));
      }
      return next(new ApiError(401, 'invalid_token', 'El access token es inválido, expiró o no corresponde a este issuer/audience.'));
    }
  };
}

export function requireRoles(...allowedRoles) {
  return function authorize(request, _response, next) {
    if (!request.auth?.roles?.some((role) => allowedRoles.includes(role))) {
      return next(new ApiError(403, 'forbidden', 'El rol de esta cuenta no permite realizar esta operación.'));
    }
    return next();
  };
}
