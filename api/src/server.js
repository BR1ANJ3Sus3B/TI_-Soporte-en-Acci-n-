import 'dotenv/config';
import { createApp } from './app.js';
import { connectDatabase, disconnectDatabase } from './config/database.js';
import { env } from './config/env.js';
import { ConfigurationError, validateRuntimeConfig } from './config/validate.js';

let server;

async function start() {
  // RENDER is provided by Render. Local Compose intentionally uses a local realm.
  validateRuntimeConfig(env, { production: process.env.RENDER === 'true' });
  await connectDatabase(env.mongoUri);
  server = createApp().listen(env.port, '0.0.0.0', () => {
    console.log(`TI Soporte API listening on port ${env.port}`);
  });
}

async function shutdown(signal) {
  console.log(`Received ${signal}; shutting down API.`);
  if (server) await new Promise((resolve) => server.close(resolve));
  await disconnectDatabase();
  process.exit(0);
}

process.once('SIGINT', () => { void shutdown('SIGINT'); });
process.once('SIGTERM', () => { void shutdown('SIGTERM'); });

start().catch((error) => {
  // Driver/parser errors can contain connection details. Do not log URI values.
  console.error(error instanceof ConfigurationError
    ? error.message
    : 'API startup failed: no se pudo inicializar la base de datos o el servidor. Revisa MONGODB_URI, la red y las credenciales en el administrador de secretos.');
  process.exitCode = 1;
});
