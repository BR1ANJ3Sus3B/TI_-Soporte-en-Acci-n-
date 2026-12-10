const { RENDER_API_KEY: apiKey, RENDER_SERVICE_ID: serviceId, DEPLOY_COMMIT: commit, API_HEALTH_URL: healthUrl } = process.env;

if (!apiKey || !/^srv-[a-z0-9]+$/.test(serviceId ?? '') || !/^[0-9a-f]{40}$/.test(commit ?? '')) {
  throw new Error('Faltan RENDER_API_KEY, RENDER_API_SERVICE_ID o el commit válido.');
}
if (healthUrl !== 'https://ti-soporte-api-movil.onrender.com/health/ready') {
  throw new Error('La URL de verificación no corresponde a la API prevista.');
}

const service = `https://api.render.com/v1/services/${serviceId}/deploys`;
const headers = { Authorization: `Bearer ${apiKey}`, 'Content-Type': 'application/json', Accept: 'application/json' };

async function renderRequest(url, options = {}) {
  const response = await fetch(url, { ...options, headers, signal: AbortSignal.timeout(30000) });
  if (!response.ok) throw new Error(`Render respondió HTTP ${response.status}.`);
  return response.json();
}

const deploy = await renderRequest(service, { method: 'POST', body: JSON.stringify({ commitId: commit }) });
if (!/^dep-[a-z0-9]+$/.test(deploy.id ?? '')) throw new Error('Render no devolvió un identificador de despliegue.');
console.log(`Despliegue iniciado: ${deploy.id}`);
const deadline = Date.now() + 15 * 60 * 1000;
let live = false;
while (Date.now() < deadline) {
  const result = await renderRequest(`${service}/${deploy.id}`);
  console.log(`Estado: ${result.status}`);
  if (result.status === 'live') { live = true; break; }
  if (['build_failed', 'update_failed', 'canceled', 'deactivated', 'pre_deploy_failed'].includes(result.status)) {
    throw new Error(`Falló el despliegue: ${result.status}`);
  }
  await new Promise(resolve => setTimeout(resolve, 10000));
}
if (!live) throw new Error('Render no confirmó el despliegue dentro del tiempo permitido.');
const health = await fetch(healthUrl, { signal: AbortSignal.timeout(30000) });
if (!health.ok || (await health.json()).status !== 'ready') throw new Error('La API desplegada no superó health/ready.');
console.log('Render confirmó el despliegue y la API está lista.');
