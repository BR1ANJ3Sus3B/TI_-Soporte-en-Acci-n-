# TI: Soporte en Acción · PWA

Aplicación React + TypeScript + Vite para consultar misiones, niveles, guías y logros, conservar actividad local y acceder a perfil/progreso mediante Keycloak y la API REST. El juego Unity se ejecuta fuera de la PWA.

## Desarrollo

Requiere Node.js 22.18 o superior (recomendado Node.js 24).

```powershell
npm ci
Copy-Item .env.example .env.local
# Completar las URLs de API y Keycloak en .env.local.
npm run dev
```

Vite publica normalmente en `http://localhost:5173`. Reiniciar Vite después de cambiar el entorno. Las variables `VITE_*` son públicas y quedan incorporadas durante el build; nunca incluir secretos en ellas.

## Keycloak

La PWA tiene su propio cliente público `ti-soporte-pwa`, independiente del cliente Flutter:

- Standard flow activado; client authentication, implicit y direct grants desactivados.
- PKCE S256 obligatorio.
- Redirect URI exacta: `http://localhost:5173/auth/callback` en desarrollo.
- Para el servidor incluido: `http://localhost:4173/auth/callback`.
- Post logout redirect URI: `http://localhost:5173/login` y/o `http://localhost:4173/login`.
- Web Origins: los orígenes anteriores que realmente se usen.
- En producción, registrar sus equivalentes HTTPS, sin comodines.
- Provisionar el scope `ti-soporte-api` con el audience requerido por la API; habilitar los scopes `profile` y `email`.
- El registro usa el endpoint de registro de Keycloak y depende de que el realm lo permita.
- Recuperación: la PWA abre Keycloak con el correo sugerido; el usuario selecciona «¿Olvidaste tu contraseña?». El envío requiere recuperación y SMTP configurados en el proveedor.

El callback verifica `state`, antigüedad y redirect URI, consume el código una sola vez y elimina sus parámetros de la URL. El token se conserva en `sessionStorage`; al restaurarlo se vuelven a derivar identidad, roles y expiración. Se reconocen roles del realm y del cliente (`administrador/admin`, `docente/teacher`, `jugador/estudiante/student`). La sesión se cierra localmente al expirar o recibir un 401; el usuario debe iniciar sesión de nuevo. La API valida criptográficamente los tokens y aplica permisos en servidor.

## API y estados de pantalla

Ver [API_CONTRACTS.md](API_CONTRACTS.md). `VITE_API_BASE_URL` representa el origen/base y las variables `VITE_API_*_PATH` incluyen `/api/v1/...`, sin duplicar el prefijo.

- Misiones, niveles, logros y guías usan la API cuando está configurada.
- Las consultas públicas admiten contenido local de respaldo, identificado como local; una lista vacía publicada se respeta.
- El detalle de misión consulta su endpoint por ID y espera la respuesta antes de declarar que no existe.
- Perfil y progreso usan Bearer y muestran carga/error/ausencia de configuración; no fabrican estadísticas.
- Monitoreo exige rol administrativo y un endpoint opcional de la API. Se deja vacío en el ejemplo porque el backend actual no lo publica.

La API integrada en `.integracion-servicios/api` distingue catálogo anónimo de respuestas personalizadas cuando se envía Authorization y devuelve estas últimas con `Cache-Control: private, no-store`.

## Offline e instalación

`src/sw.ts` precachea el shell y los iconos. La caché de API usa una lista de endpoints públicos del origen configurado, GET sin Authorization ni credenciales explícitas. No almacena perfil, progreso, intentos ni administración. Al migrar elimina la caché amplia de la versión anterior. Una actualización aceptada activa el worker en espera antes de recargar.

La actividad local se valida antes de usarla. IndexedDB y localStorage tienen respaldo en memoria si el almacenamiento está bloqueado. Las escrituras están ordenadas y el borrado guarda una marca temporal vacía para evitar restaurar datos antiguos. Esa actividad no se sincroniza como XP oficial.

Los iconos PNG de 192/512 px, maskable y Apple se versionan. Para regenerarlos:

```powershell
npm run icons
```

En Ajustes aparece la instalación cuando el navegador ofrece el evento. En Safari: Compartir → Añadir a pantalla de inicio. El contenido remoto público debe haberse consultado con conexión para poder recuperarlo de la caché. Las fuentes activas son locales del sistema.

## Producción

```powershell
npm run build
npm start
```

El servidor estático escucha en el puerto `4173` o `PORT`. Sirve rutas profundas de React, devuelve 404 para API/archivos inexistentes, revalida worker/manifiesto/iconos y aplica caché inmutable solo a bundles con hash. No requiere un bundle SSR. Publicar en la raíz del dominio y terminar HTTPS en el proxy o proveedor de hosting. El backend puede estar en otro origen con CORS configurado para la PWA.

## Verificación

```powershell
npm run typecheck
npm run lint
npm test
npx playwright install chromium --no-shell
npm run test:browser
# El navegador usa un build con fixtures; regenerar el build del ambiente real:
npm run build
```

Las pruebas unitarias cubren PKCE, callback, roles, expiración, política de caché, persistencia/borrado y el servidor HTTP. Las pruebas Chromium levantan servicios ficticios locales en `4199` y la PWA en `4183`, y comprueban acceso, retorno, expiración, logout, misiones remotas, offline, exclusión de datos privados y navegación móvil. No usan cuentas reales. Las dependencias de compilación y pruebas están fijadas y se instalan mediante el lockfile.
