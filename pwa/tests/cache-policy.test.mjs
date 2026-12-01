import assert from 'node:assert/strict';
import { test } from 'node:test';
import { isPublicApiRequest } from '../src/cache-policy.ts';

const base = 'https://api.test';
const paths = ['/api/v1/missions', '/api/v1/levels', '/api/v1/achievements', '/api/v1/guides'];
const allowed = (path, options = {}) => {
  const request = new Request(new URL(path, base), options);
  return isPublicApiRequest(request, new URL(request.url), base, paths, 'https://pwa.test');
};
test('caches only the configured public origin and endpoints', () => {
  assert.equal(allowed('/api/v1/missions'), true);
  assert.equal(allowed('/api/v1/guides/red'), true);
  for (const path of ['/api/v1/profile', '/api/v1/progress', '/api/v1/attempts', '/api/v1/admin/users', '/api/v1/missions-private', 'https://other.test/api/v1/missions']) assert.equal(allowed(path), false, path);
});
test('excludes authenticated, credentialed and mutating requests', () => {
  assert.equal(allowed('/api/v1/missions', { headers: { Authorization: 'Bearer token' } }), false);
  assert.equal(allowed('/api/v1/missions', { credentials: 'include' }), false);
  assert.equal(allowed('/api/v1/missions', { method: 'POST' }), false);
});
