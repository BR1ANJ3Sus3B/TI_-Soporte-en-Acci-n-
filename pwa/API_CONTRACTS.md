# Contratos de integración de la PWA

La especificación canónica está en [`../api/openapi.yaml`](../api/openapi.yaml).
Este documento resume los recursos que usa el código actual de la PWA y evita
presentar rutas planificadas como si ya fueran consumidas.

| Recurso PWA | Ruta API actual | Acceso | Uso actual |
| --- | --- | --- | --- |
| Misiones | `GET /api/v1/missions`, `GET /api/v1/missions/:code` | Público o Bearer | Implementado en `missionService` |
| Logros | `GET /api/v1/achievements` | Público o Bearer | Implementado en `achievementService` |
| Perfil | `GET /api/v1/profile` | Bearer | Implementado en `profileService`; requiere futura sesión web |
| Especialidades | `GET /api/v1/progress/specialties` | Bearer | Implementado en `progressService`; requiere futura sesión web |
| Niveles y guías | `GET /api/v1/levels`, `GET /api/v1/guides` | Público o Bearer | Disponibles en API; aún no tienen servicio dedicado en PWA |

## Configuración vigente

`VITE_API_BASE_URL` debe contener la base con versión, por ejemplo:

```text
http://localhost:3000/api/v1
```

La PWA tiene modo demostración salvo que `VITE_DEMO_MODE=false`. Los nombres
`VITE_API_*_PATH` del archivo de ejemplo son una propuesta de compatibilidad;
el cliente actual no los lee. Antes de usarlos, debe modificarse `apiClient` y
probarse cada ruta.

## Reglas de integración

- La API valida firma, issuer, audiencia y expiración de los Bearer tokens.
- La PWA no envía XP arbitrario ni promueve el progreso local de invitado a
  oficial.
- Los cambios de contrato se realizan primero en `api/openapi.yaml`, después en
  el cliente y sus pruebas.
