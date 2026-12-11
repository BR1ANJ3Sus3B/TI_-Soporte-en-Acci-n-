# Arquitectura actual

Este documento describe lo que puede verificarse en este worktree. El alcance
académico completo y las funciones previstas se conservan en
[proyecto/README.md](../proyecto/README.md).

## Componentes y límites

```text
Flutter ─┐                         ┌─ Keycloak (OIDC)
         ├─ HTTPS / JSON ─ API ────┤
PWA ─────┘              (Express)  └─ MongoDB
                              │
                              └─ Prometheus / Grafana (métricas)
```

- **Flutter (`movil/`)** usa Authorization Code con PKCE para iniciar sesión y
  un cliente HTTP Bearer para la API. No conoce credenciales de MongoDB.
- **PWA (`pwa/`)** ofrece contenido público y modo demostración; su integración
  con la API y Keycloak depende de las variables de entorno configuradas.
- **API (`api/`)** valida JWT RS256 emitidos por Keycloak, aplica roles y es la
  única capa que accede a MongoDB.
- **MongoDB** guarda catálogo, perfiles, progreso, intentos e inventario de
  equipo. La definición de colecciones está en `api/src/models/`.
- **Monitoreo** se expone desde la API mediante `/metrics`, protegido por un
  token distinto del Bearer de usuarios. Véase [DevOps](../devops/README.md).

## Reglas de seguridad relevantes

- Los clientes nunca se conectan directamente a MongoDB.
- Contraseñas y roles de autoridad no se almacenan en MongoDB; Keycloak es la
  fuente de identidad y la API revalida el token en cada solicitud protegida.
- El cliente no concede XP: los intentos quedan pendientes y una revisión
  administrativa determina la acreditación.
- El inventario de hardware excluye números de serie salvo consentimiento
  explícito del usuario.

## Fuentes de verdad

| Tema | Fuente |
| --- | --- |
| Rutas, payloads y respuestas REST | [`api/openapi.yaml`](../../api/openapi.yaml) |
| Arranque y variables de API | [`api/README.md`](../../api/README.md) y `api/.env.example` |
| Autenticación móvil | [`movil/KEYCLOAK.md`](../../movil/KEYCLOAK.md) |
| Contratos de la PWA | [`pwa/API_CONTRACTS.md`](../../pwa/API_CONTRACTS.md) |
| Esquemas persistidos | [`database/README.md`](../../database/README.md) |
