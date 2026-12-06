import assert from 'node:assert/strict';
import { test } from 'node:test';
import { ConfigurationError, validateRuntimeConfig } from '../src/config/validate.js';

const fixture = () => ({
  port: 10000,
  mongoUri: 'mongodb+srv://fixture-user:fixture-only-password@cluster.example.test/ti_soporte_en_accion',
  keycloakIssuer: 'https://identity.example.test/realms/ti-soporte',
  keycloakAudience: ['ti-soporte-api'], keycloakClientId: 'ti-soporte-flutter', keycloakJwksUri: '',
  corsOrigins: ['https://pwa.example.test'], metricsBearerToken: 'fixture-metrics-token-not-for-production-123456789', registration: {},
});

test('validates a cloud configuration without DNS or a database connection', () => {
  const config = fixture();
  assert.equal(validateRuntimeConfig(config, { production: true }), config);
});
test('reports missing cloud values without ever echoing a MongoDB URI or credential', () => {
  const config = { ...fixture(), mongoUri: 'invalid-fixture-only-password', keycloakIssuer: '', keycloakAudience: [], keycloakClientId: '', corsOrigins: [] };
  assert.throws(() => validateRuntimeConfig(config, { production: true }), (error) => {
    assert.ok(error instanceof ConfigurationError);
    assert.match(error.message, /MONGODB_URI/);
    assert.match(error.message, /KEYCLOAK_ISSUER/);
    assert.match(error.message, /CORS_ORIGINS/);
    assert.ok(!error.message.includes('fixture-only-password'));
    return true;
  });
});
test('rejects local/non-HTTPS production identity and wildcard/path CORS origins', () => {
  for (const issuer of ['http://localhost:8080/realms/ti-soporte', 'https://127.0.0.1/realms/ti-soporte', 'https://keycloak/realms/ti-soporte']) {
    assert.throws(() => validateRuntimeConfig({ ...fixture(), keycloakIssuer: issuer }, { production: true }), /KEYCLOAK_ISSUER/);
  }
  for (const origin of ['*', 'https://pwa.example.test/ruta', 'http://localhost:5173', 'https://*.example.test']) {
    assert.throws(() => validateRuntimeConfig({ ...fixture(), corsOrigins: [origin] }, { production: true }), /CORS_ORIGINS/);
  }
});
test('rejects disabled MongoDB certificate checks and short cloud metrics secrets', () => {
  for (const query of ['tls=false', 'tlsAllowInvalidCertificates=true', 'tlsAllowInvalidHostnames=true']) {
    assert.throws(() => validateRuntimeConfig({ ...fixture(), mongoUri: `${fixture().mongoUri}?${query}` }, { production: true }), /TLS/);
  }
  assert.throws(() => validateRuntimeConfig({ ...fixture(), metricsBearerToken: 'short' }, { production: true }), /METRICS_BEARER_TOKEN/);
});
test('keeps local Compose compatible and registration optional, but never enables HTTP registration in cloud', () => {
  assert.doesNotThrow(() => validateRuntimeConfig({ ...fixture(), mongoUri: 'mongodb://mongo:27017/ti_soporte_en_accion', keycloakIssuer: 'http://localhost:8080/realms/ti-soporte', corsOrigins: ['http://localhost:5173'] }));
  assert.doesNotThrow(() => validateRuntimeConfig({ ...fixture(), metricsBearerToken: '' }, { production: true }));
  assert.throws(() => validateRuntimeConfig({ ...fixture(), registration: { allowHttp: true } }, { production: true }), /REGISTRATION_ALLOW_HTTP/);
});
