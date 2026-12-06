import mongoose from 'mongoose';

export class ConfigurationError extends Error {
  constructor(issues) {
    super(`Configuración incompleta o inválida: ${issues.join(' ')}`);
    this.name = 'ConfigurationError';
    this.issues = issues;
  }
}

function isLocalHost(host) {
  return host === 'localhost' || host.endsWith('.localhost') || host === '[::1]' ||
    /^127\./.test(host) || /^10\./.test(host) || /^192\.168\./.test(host) ||
    /^172\.(1[6-9]|2\d|3[01])\./.test(host) || !host.includes('.');
}

function validUrl(value, publicHttps = false) {
  try {
    const url = new URL(value);
    if (url.username || url.password || url.hash || !['http:', 'https:'].includes(url.protocol)) return null;
    if (publicHttps && (url.protocol !== 'https:' || isLocalHost(url.hostname))) return null;
    return url;
  } catch { return null; }
}

/** Validate without connecting, writing data or including secret values in errors. */
export function validateRuntimeConfig(config, { production = false } = {}) {
  const issues = [];
  if (!Number.isInteger(config.port) || config.port < 1 || config.port > 65535) {
    issues.push('PORT debe ser un puerto válido.');
  }
  if (!config.mongoUri) {
    issues.push('Falta MONGODB_URI.');
  } else {
    try {
      // The driver parses options synchronously; it does not connect here.
      const client = new mongoose.mongo.MongoClient(config.mongoUri);
      const options = client.options;
      if (production) {
        if (!options.credentials?.username || !options.credentials?.password) issues.push('MONGODB_URI requiere credenciales de Atlas.');
        if (!options.tls || options.rejectUnauthorized === false || typeof options.checkServerIdentity === 'function') {
          issues.push('MONGODB_URI requiere TLS con validación de certificados.');
        }
        if (!options.dbName || options.dbName === 'test') issues.push('MONGODB_URI debe seleccionar explícitamente la base de datos del proyecto.');
        const hosts = options.srvHost ? [options.srvHost] : options.hosts.map((host) => host.host);
        if (hosts.some(isLocalHost)) issues.push('MONGODB_URI debe apuntar al servidor público de Atlas.');
      }
    } catch {
      issues.push('MONGODB_URI tiene un formato no válido; revisa la contraseña codificada como componente URI.');
    }
  }

  if (production || config.keycloakIssuer) {
    const issuer = validUrl(config.keycloakIssuer, production);
    if (!issuer || issuer.search || !/\/realms\/[^/]+$/.test(issuer.pathname)) {
      issues.push('KEYCLOAK_ISSUER debe ser la URL del realm; en Render debe ser HTTPS y pública.');
    }
  }
  if (production && !config.keycloakAudience?.length) issues.push('Falta KEYCLOAK_AUDIENCE.');
  if (production && !config.keycloakClientId) issues.push('Falta KEYCLOAK_CLIENT_ID.');
  if (config.keycloakJwksUri && !validUrl(config.keycloakJwksUri, production)) {
    issues.push('KEYCLOAK_JWKS_URI debe ser una URL válida; en Render debe ser HTTPS y pública.');
  }
  if (production && !config.corsOrigins?.length) issues.push('Falta CORS_ORIGINS con el origen HTTPS real de la PWA.');
  for (const origin of config.corsOrigins ?? []) {
    const url = validUrl(origin, production);
    if (!url || url.origin !== origin || origin.includes('*')) issues.push('CORS_ORIGINS solo admite orígenes exactos, sin rutas ni comodines; usa HTTPS público en Render.');
  }
  if (production && config.metricsBearerToken && config.metricsBearerToken.length < 32) {
    issues.push('METRICS_BEARER_TOKEN debe ser un secreto aleatorio de al menos 32 caracteres.');
  }
  const registration = config.registration ?? {};
  if (production && registration.allowHttp) issues.push('REGISTRATION_ALLOW_HTTP no se permite en Render.');
  if (production && (registration.baseUrl || registration.clientId || registration.clientSecret)) {
    if (!validUrl(registration.baseUrl, true) || !registration.clientId || !registration.clientSecret) {
      issues.push('El registro nativo requiere KEYCLOAK_ADMIN_BASE_URL HTTPS, KEYCLOAK_REGISTRATION_CLIENT_ID y KEYCLOAK_REGISTRATION_CLIENT_SECRET.');
    }
  }
  if (issues.length) throw new ConfigurationError(issues);
  return config;
}
