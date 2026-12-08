# TI: Soporte en Acción · PWA

Aplicación React + TypeScript + Vite para consultar el catálogo público de la API REST y conservar actividad local. La PWA funciona como invitado; la API mantiene protegidos el perfil, el progreso oficial y la administración. El juego Unity se ejecuta fuera de la PWA.

## Desarrollo

Requiere Node.js 22.18 o superior (recomendado Node.js 24).

```powershell
npm ci
Copy-Item .env.example .env.local
# Completar la URL real de la API en .env.local.
npm run dev
```

Vite publica normalmente en `http://localhost:5173`. Reiniciar Vite después de cambiar el entorno. Las variables `VITE_*` son públicas y quedan incorporadas durante el build; nunca incluir secretos en ellas.

## Acceso y API

La PWA abre directamente como invitado y consulta los endpoints públicos de la API. Configura `VITE_API_BASE_URL` con el origen real de la API; en local se usa `http://localhost:3000`. La actividad del invitado permanece en el dispositivo. El perfil, progreso oficial y administración requieren autenticación en el servidor y no están disponibles en esta versión.

## API y estados de pantalla

Ver [API_CONTRACTS.md](API_CONTRACTS.md). `VITE_API_BASE_URL` representa el origen/base y las variables `VITE_API_*_PATH` incluyen `/api/v1/...`, sin duplicar el prefijo.

- Misiones, niveles, logros y guías usan la API cuando está configurada.
- Las consultas públicas admiten contenido local de respaldo, identificado como local; una lista vacía publicada se respeta.
- El detalle de misión consulta su endpoint por ID y espera la respuesta antes de declarar que no existe.
- Perfil y progreso oficial no se consultan sin autenticación; no se fabrican estadísticas.
- Monitoreo permanece restringido porque requiere rol administrativo.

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

Si Chromium no está instalado y Microsoft Edge ya está disponible, se puede
usar Edge para las pruebas sin descargar otro navegador:

```powershell
$env:PLAYWRIGHT_BROWSER_CHANNEL = 'msedge'
npm run test:browser
Remove-Item Env:PLAYWRIGHT_BROWSER_CHANNEL
npm run build
```

Las pruebas unitarias cubren PKCE, callback, roles, expiración, política de caché, persistencia/borrado y el servidor HTTP. Las pruebas Chromium levantan servicios ficticios locales en `4199` y la PWA en `4183`, y comprueban acceso, retorno, expiración, logout, misiones remotas, offline, exclusión de datos privados y navegación móvil. No usan cuentas reales. Las dependencias de compilación y pruebas están fijadas y se instalan mediante el lockfile.

### Acceso con Firebase

Configura `VITE_FIREBASE_API_KEY` con la clave pública de la aplicación web del proyecto Firebase. Activa el proveedor de correo y contraseña en Firebase Authentication y reinicia Vite después de cambiar las variables. El registro y el inicio de sesión requieren conexión. La sesión dura hasta que caduca el token (normalmente una hora) o se cierra la pestaña; vuelve a iniciar sesión cuando expire.

El inicio de sesión todavía no asigna roles ni autoriza peticiones privadas a la API. La sincronización de progreso y la recuperación de contraseña siguen pendientes. Antes de habilitar funciones con permisos, el servidor debe verificar los tokens y asignar los roles de forma segura.
