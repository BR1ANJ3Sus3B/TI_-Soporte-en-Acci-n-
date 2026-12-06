import { randomBytes } from 'node:crypto';
import { writeFile } from 'node:fs/promises';

const file = new URL('../.env.metrics.local', import.meta.url);
try {
  await writeFile(file, `METRICS_BEARER_TOKEN=${randomBytes(32).toString('hex')}\n`, { flag: 'wx', mode: 0o600 });
  console.log('Secreto generado en api/.env.metrics.local (ignorado por Git). Copia su valor directamente a Render y al scraper autorizado.');
} catch (error) {
  if (error.code === 'EEXIST') console.log('api/.env.metrics.local ya existe; se conservó su secreto sin sobrescribirlo.');
  else { console.error('No se pudo guardar el secreto local.'); process.exitCode = 1; }
}
