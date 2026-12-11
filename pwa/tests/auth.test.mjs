import assert from 'node:assert/strict';
import { test } from 'node:test';
import { createChallenge, createVerifier, hasRole, safeReturnTo, sessionFromToken, validateTransaction } from '../src/auth-core.ts';

test('PKCE conforms to RFC 7636 and its published S256 test vector', async () => {
  const verifier = createVerifier();
  assert.match(verifier, /^[A-Za-z0-9._~-]{43,128}$/);
  assert.notEqual(createVerifier(), verifier);
  assert.equal(await createChallenge('dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk'), 'E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM');
});
test('rejects callback state mismatch, expiry and a different redirect URI', () => {
  const now = Date.now();
  const uri = 'https://pwa.test/auth/callback';
  const transaction = { state: 'expected', verifier: createVerifier(), redirectUri: uri, returnTo: '/perfil', createdAt: now };
  assert.equal(validateTransaction(transaction, 'expected', uri, now).returnTo, '/perfil');
  assert.throws(() => validateTransaction(transaction, 'other', uri, now));
  assert.throws(() => validateTransaction(transaction, 'expected', uri, now + 600001));
  assert.throws(() => validateTransaction(transaction, 'expected', 'https://other.test', now));
  assert.throws(() => validateTransaction({ ...transaction, verifier: 'too-short' }, 'expected', uri, now));
});
test('uses token expiry and both realm/client roles instead of stored UI roles', () => {
  const now = Date.now();
  const token = (claims) => `header.${Buffer.from(JSON.stringify(claims)).toString('base64url')}.signature`;
  const session = sessionFromToken(token({ sub: 'user', name: 'Jesús', exp: now / 1000 + 60, realm_access: { roles: ['jugador'] }, resource_access: { pwa: { roles: ['administrador', 5] } } }), 'pwa', now);
  assert.equal(session.user.name, 'Jesús');
  assert.equal(session.user.role, 'admin');
  assert.equal(hasRole(session.user.roles, 'admin'), true);
  assert.equal(hasRole(['docente'], 'teacher'), true);
  assert.equal(hasRole([], 'admin'), false);
  assert.throws(() => sessionFromToken(token({ sub: 'user', exp: now / 1000 - 1 }), 'pwa', now));
  assert.throws(() => sessionFromToken(token({ exp: now / 1000 + 60 }), 'pwa', now));
});
test('return paths cannot redirect outside the application', () => {
  for (const value of ['https://other.test', '//other.test', '/\\other.test', '/auth/callback?code=x', null]) assert.equal(safeReturnTo(value), '/inicio');
  assert.equal(safeReturnTo('/misiones/red?tab=objetivos'), '/misiones/red?tab=objetivos');
});
