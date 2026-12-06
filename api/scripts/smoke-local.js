import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { randomBytes } from 'node:crypto';
import { fileURLToPath } from 'node:url';

// Read-only smoke test against the existing local MongoDB network.
// It starts a separate API process with current source, never recreates services
// or volumes and disables Mongoose collection/index creation in the test process.
const name = `ti-api-smoke-${randomBytes(6).toString('hex')}`;
const image = `${name}:local`;
const docker = (args, options = {}) => execFileSync('docker', args, { encoding: 'utf8', timeout: 30000, stdio: ['ignore', 'pipe', 'pipe'], ...options });
try {
  const root = fileURLToPath(new URL('../', import.meta.url));
  // A dedicated Linux image avoids relying on an older running service image
  // or mounting Windows node_modules. .dockerignore excludes all local secrets.
  docker(['build', '--tag', image, root], { timeout: 180000, stdio: 'inherit' });
  docker(['run', '--detach', '--name', name, '--network', 'ti-soporte-api_database',
    '--env', 'NODE_ENV=test', '--env', 'PORT=3000',
    '--env', 'MONGODB_URI=mongodb://mongo:27017/ti_soporte_en_accion',
    '--env', 'KEYCLOAK_ISSUER=http://localhost:8080/realms/ti-soporte',
    '--env', 'KEYCLOAK_AUDIENCE=ti-soporte-api', '--env', 'KEYCLOAK_CLIENT_ID=ti-soporte-flutter',
    '--env', 'CORS_ORIGINS=http://localhost:5173', '--env', 'METRICS_BEARER_TOKEN', image,
    'node', '--input-type=module', '-e', "import mongoose from 'mongoose'; mongoose.set('autoCreate',false); mongoose.set('autoIndex',false); await import('./src/server.js');"],
  { env: { ...process.env, METRICS_BEARER_TOKEN: randomBytes(32).toString('hex') } });
  let ready = false;
  for (let attempt = 0; attempt < 25; attempt++) {
    try {
      docker(['exec', name, 'node', '-e', "fetch('http://127.0.0.1:3000/health/live').then(r=>process.exit(r.ok?0:1)).catch(()=>process.exit(1))"]);
      ready = true; break;
    } catch {
      if (docker(['inspect', name, '--format', '{{.State.Running}}']).trim() === 'false') break;
      await new Promise((resolve) => setTimeout(resolve, 500));
    }
  }
  if (!ready) {
    docker(['logs', name], { stdio: 'inherit' });
  }
  assert.ok(ready, 'The isolated API process must start.');
  const output = docker(['exec', name, 'node', '--input-type=module', '-e', `
    const base='http://127.0.0.1:3000';
    const live=await fetch(base+'/health/live');
    const ready=await fetch(base+'/health/ready');
    const readiness=await ready.json();
    const missions=await fetch(base+'/api/v1/missions');
    const catalog=await missions.json();
    const profile=await fetch(base+'/api/v1/profile');
    const hidden=await fetch(base+'/metrics');
    const metrics=await fetch(base+'/metrics',{headers:{Authorization:'Bearer '+process.env.METRICS_BEARER_TOKEN}});
    const allowed=await fetch(base+'/health/live',{headers:{Origin:'http://localhost:5173'}});
    const rejected=await fetch(base+'/health/live',{headers:{Origin:'https://untrusted.example.test'}});
    console.log(JSON.stringify({live:live.status,ready:ready.status,database:readiness.database,missions:missions.status,
      catalogIsArray:Array.isArray(catalog),profileWithoutToken:profile.status,metricsWithoutToken:hidden.status,
      metricsWithToken:metrics.status,allowedOrigin:allowed.headers.get('access-control-allow-origin'),
      rejectedOrigin:rejected.headers.get('access-control-allow-origin')}));
  `]);
  const report = JSON.parse(output);
  assert.equal(report.live, 200);
  assert.equal(report.ready, 200);
  assert.equal(report.database, 'connected');
  assert.equal(report.missions, 200);
  assert.equal(report.catalogIsArray, true);
  assert.equal(report.profileWithoutToken, 401);
  assert.equal(report.metricsWithoutToken, 404);
  assert.equal(report.metricsWithToken, 200);
  assert.equal(report.allowedOrigin, 'http://localhost:5173');
  assert.equal(report.rejectedOrigin, null);
  console.log(JSON.stringify({ target: 'isolated-local-api-existing-local-mongo', ...report }, null, 2));
} finally {
  try { docker(['rm', '--force', name]); } catch { /* The test container may already be gone. */ }
  try { docker(['image', 'rm', image]); } catch { /* The test image may not have been built. */ }
}
