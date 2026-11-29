# Monitoreo local

Prometheus consulta la API y Grafana muestra disponibilidad, solicitudes y latencia.

1. Copia `.env.example` como `.env` y usa el mismo `METRICS_BEARER_TOKEN` de `infra/api/.env`.
2. Inicia este stack: `docker compose -f infra/monitoring/docker-compose.yml up -d`.
3. Inicia la API: `docker compose -f infra/api/compose.yaml up -d`.

Grafana queda en `http://localhost:3000` y Prometheus en `http://localhost:9090`. Los puertos solo escuchan en localhost.
