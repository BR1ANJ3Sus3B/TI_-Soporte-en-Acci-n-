import 'dotenv/config';
import { env } from '../src/config/env.js';
import { ConfigurationError, validateRuntimeConfig } from '../src/config/validate.js';

const production = process.argv.includes('--production') || process.env.RENDER === 'true';
try {
  validateRuntimeConfig(env, { production });
  console.log(JSON.stringify({ valid: true, profile: production ? 'render' : 'local',
    mongodbConfigured: Boolean(env.mongoUri), keycloakConfigured: Boolean(env.keycloakIssuer && env.keycloakAudience.length),
    corsOrigins: env.corsOrigins.length, metricsEnabled: Boolean(env.metricsBearerToken),
    jwks: env.keycloakJwksUri ? 'explicit' : 'derived-from-issuer' }, null, 2));
} catch (error) {
  console.error(error instanceof ConfigurationError ? error.message : 'No se pudo validar la configuración.');
  process.exitCode = 1;
}
