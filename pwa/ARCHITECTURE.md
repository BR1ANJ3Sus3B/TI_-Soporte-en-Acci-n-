# Arquitectura de la PWA

## Ejecución

La aplicación activa es una SPA: `index.html` → `src/main.tsx` → `AuthProvider` → `App`. Vite genera archivos estáticos en `dist`; `server.mjs` los publica y resuelve las rutas de React. No hay renderizado SSR ni dependencia de `dist/server`.

## Identidad

`src/auth-core.ts` implementa las utilidades verificables de PKCE, transacciones, expiración y roles. `src/oidc.ts` coordina la redirección y el intercambio único del código. `src/auth.tsx` publica un contexto único y limpia la sesión al expirar o recibir 401. Los imports heredados de `auth/AuthContext` y `services/authService` apuntan al mismo flujo; no crean un segundo proveedor.

Flutter y PWA son clientes públicos diferentes de Keycloak. No comparten tokens mediante almacenamiento del navegador. La PWA no almacena contraseñas. Los roles del cliente solo controlan la interfaz; la API valida firma, issuer, audience, expiración y permisos.

## Datos

- `src/catalog.ts`: consultas de catálogo/perfil/progreso con cancelación, estados de carga y aislamiento por ruta y token. Al cambiar de cuenta no se muestran respuestas de la sesión anterior.
- `src/lib.ts`: transporte HTTP con timeout, Bearer y exclusión de caché privada; adaptador de IndexedDB.
- `src/guest-store.ts`: almacén reactivo de actividad local validada, escrituras serializadas y borrado durable.
- `src/domain.ts`: contenido local de respaldo y modelos de presentación.
- `src/pages.tsx`, `src/components/dashboard.tsx` y `src/data/demoData.ts`: componentes heredados de demostración; no son las rutas activas ni la fuente de estadísticas oficiales.

MongoDB solo es accesible desde la API. Las recompensas e intentos se verifican en servidor; visitar una misión no acredita XP.

## PWA

`vite-plugin-pwa` usa `injectManifest` con `src/sw.ts`. El shell se precachea y las respuestas públicas usan NetworkFirst. `src/cache-policy.ts` limita origen, método y endpoints, y excluye Authorization y solicitudes con credenciales explícitas. Los datos privados no tienen respaldo offline. `src/install.ts` conserva el evento de instalación desde el inicio, aunque Ajustes se abra después.

## Contratos y despliegue

Consultar [API_CONTRACTS.md](API_CONTRACTS.md) y [README.md](README.md). El destino soportado es la raíz de un dominio HTTPS (localhost para desarrollo). La API puede publicarse por separado y debe habilitar el origen CORS correspondiente.
