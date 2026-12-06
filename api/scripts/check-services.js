import 'dotenv/config';
import mongoose from 'mongoose';
import { env } from '../src/config/env.js';
import { ConfigurationError, validateRuntimeConfig } from '../src/config/validate.js';

const production = process.argv.includes('--production') || process.env.RENDER === 'true';
try {
  validateRuntimeConfig(env, { production });
  const checks = await Promise.allSettled([
    (async () => {
      const connection = mongoose.createConnection(env.mongoUri, {
        serverSelectionTimeoutMS: 10000, maxPoolSize: 1, autoCreate: false, autoIndex: false,
      });
      try {
        await connection.asPromise();
        const result = await connection.db.command({ ping: 1 });
        if (result.ok !== 1) throw new Error('ping_failed');
        return 'mongoose-ping';
      } finally { await connection.close().catch(() => {}); }
    })(),
    (async () => {
      if (!env.keycloakIssuer) throw new Error('issuer_missing');
      const response = await fetch(`${env.keycloakIssuer}/.well-known/openid-configuration`, { signal: AbortSignal.timeout(15000), redirect: 'error' });
      if (!response.ok) throw new Error('discovery_failed');
      const discovery = await response.json();
      if (discovery.issuer !== env.keycloakIssuer) throw new Error('issuer_mismatch');
      const jwksUri = env.keycloakJwksUri || `${env.keycloakIssuer}/protocol/openid-connect/certs`;
      if (!env.keycloakJwksUri && discovery.jwks_uri !== jwksUri) throw new Error('jwks_mismatch');
      const jwksResponse = await fetch(jwksUri, { signal: AbortSignal.timeout(15000), redirect: 'error' });
      if (!jwksResponse.ok) throw new Error('jwks_failed');
      const jwks = await jwksResponse.json();
      if (!jwks.keys?.some((key) => key.kty === 'RSA' && (!key.use || key.use === 'sig'))) throw new Error('rsa_keys_missing');
      return 'keycloak-discovery-jwks';
    })(),
  ]);
  for (const [index, check] of checks.entries()) {
    const service = index === 0 ? 'mongodb' : 'keycloak';
    // Never print driver errors, URI values, tokens or credentials.
    console.log(JSON.stringify({ service, status: check.status === 'fulfilled' ? 'ok' : 'failed' }));
  }
  if (checks.some((check) => check.status === 'rejected')) process.exitCode = 1;
} catch (error) {
  console.error(error instanceof ConfigurationError ? error.message : 'No se pudo comprobar la configuración de servicios.');
  process.exitCode = 1;
}
