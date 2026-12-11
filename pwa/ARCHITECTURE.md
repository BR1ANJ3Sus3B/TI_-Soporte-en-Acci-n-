# Arquitectura de acceso de la PWA

## Estado verificable

- **Contenido:** la PWA muestra datos de demostración por defecto. Con
  `VITE_DEMO_MODE=false` consulta la API REST configurada en
  `VITE_API_BASE_URL`.
- **Autenticación web:** todavía no está implementada. `AuthProvider` declara el
  estado `unavailable`, no emite tokens y mantiene las vistas privadas
  bloqueadas. Las variables `VITE_KEYCLOAK_*` son preparación de infraestructura,
  no activan inicio de sesión por sí mismas.
- **API:** está implementada en `../api/`, valida Bearer JWT de Keycloak y es la
  única capa que accede a MongoDB.
- **Flutter:** usa su propio cliente OIDC público. Una sesión móvil no se
  transfiere ni autentica la PWA.

## Flujo de datos

```text
modo demo:  componentes ──> data/demoData.ts
modo API:   componentes ──> services/* ──> API /api/v1
```

`apiClient` adjunta un Bearer únicamente si en el futuro existe un proveedor de
sesión que lo suministre. Mientras tanto, las lecturas públicas de la API pueden
funcionar sin él y las privadas responderán `401`.

El service worker almacena recursos estáticos. No representa autenticación ni
autorización, y el progreso local de invitado no se convierte en progreso oficial.

## Próximo trabajo de integración

Para habilitar una sesión web hay que implementar Authorization Code con PKCE,
validar retorno/cierre de sesión, suministrar el token de forma acotada al
cliente y probar permisos con la API. No se deben almacenar contraseñas ni usar
credenciales de Grafana, Prometheus o MongoDB en el navegador.
