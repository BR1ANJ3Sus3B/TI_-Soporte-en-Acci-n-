import cors from 'cors';
import express from 'express';
import helmet from 'helmet';
import mongoose from 'mongoose';
import { env, isAuthConfigured } from './config/env.js';
import { ApiError, errorHandler } from './errors.js';
import {
  observeHttpRequests,
  registry,
  telemetryDuration,
  telemetryEvents,
} from './metrics.js';
import * as defaultModels from './models/index.js';
import { createApiRouter } from './routes/api.js';
import { createRegistrationRouter } from './routes/registration.js';

/**
 * Construye la aplicación HTTP sin abrir puertos ni conectar MongoDB.
 *
 * La separación permite que las pruebas inyecten modelos, validador JWT y
 * estado de la conexión. `src/server.js` gestiona el ciclo de vida de red y
 * base de datos durante la ejecución normal.
 */
export function createApp({
  config = env,
  models = defaultModels,
  verifier,
  registrationService,
  databaseConnection = mongoose.connection,
} = {}) {
  const app = express();
  app.disable('x-powered-by');
  if (config.trustedProxy) app.set('trust proxy', config.trustedProxy);
  app.use(helmet());
  app.use(cors({
    origin(origin, callback) {
      if (!origin || config.corsOrigins.includes(origin)) return callback(null, true);
      return callback(null, false);
    },
    methods: ['GET', 'POST', 'PATCH', 'OPTIONS'],
    allowedHeaders: ['Authorization', 'Content-Type', 'Idempotency-Key'],
    maxAge: 600,
  }));
  app.use(express.json({ limit: '64kb', strict: true }));
  app.use(observeHttpRequests);

  // Liveness no depende de servicios externos: es apto para reinicios del host.
  app.get('/health/live', (_request, response) => {
    response.json({ status: 'ok', service: 'ti-soporte-api' });
  });

  app.get('/health', (_request, response) => {
    response.json({ status: 'ok', service: 'ti-soporte-api' });
  });

  // Readiness informa MongoDB/OIDC sin exponer configuración ni secretos.
  app.get('/health/ready', (_request, response) => {
    const databaseReady = databaseConnection.readyState === 1;
    response.status(databaseReady ? 200 : 503).json({
      status: databaseReady ? 'ready' : 'not_ready',
      database: databaseReady ? 'connected' : 'disconnected',
      keycloakConfigured: isAuthConfigured(config),
    });
  });

  app.get('/metrics', async (request, response, next) => {
    try {
      if (!config.metricsBearerToken || request.get('authorization') !== `Bearer ${config.metricsBearerToken}`) {
        return response.sendStatus(401);
      }
      response.set('Content-Type', registry.contentType);
      response.end(await registry.metrics());
    } catch (error) {
      next(error);
    }
  });

  // Telemetría agregada y sin identidad. Mantener su esquema deliberadamente limitado.
  app.post('/api/telemetry/events', (request, response) => {
    const { name, platform = 'flutter', durationMs } = request.body ?? {};
    if (typeof name !== 'string' || !/^[a-z0-9_.-]{1,80}$/i.test(name)) {
      return response.status(400).json({
        error: { code: 'invalid_telemetry_name', message: 'El nombre del evento no es válido.' },
      });
    }
    if (typeof platform !== 'string' || !/^[a-z0-9_.-]{1,30}$/i.test(platform)) {
      return response.status(400).json({
        error: { code: 'invalid_telemetry_platform', message: 'La plataforma no es válida.' },
      });
    }
    if (durationMs !== undefined && (!Number.isFinite(durationMs) || durationMs < 0)) {
      return response.status(400).json({
        error: { code: 'invalid_telemetry_duration', message: 'La duración no es válida.' },
      });
    }

    const labels = { platform, name };
    telemetryEvents.inc(labels);
    if (durationMs !== undefined) telemetryDuration.observe(labels, durationMs / 1000);
    return response.status(202).json({ accepted: true });
  });

  app.use('/api/v1/auth', createRegistrationRouter({ config, service: registrationService }));
  app.use('/api/v1', createApiRouter({ models, verifier, config }));
  app.use((_request, _response, next) => next(new ApiError(404, 'not_found', 'La ruta solicitada no existe.')));
  app.use(errorHandler);
  return app;
}
