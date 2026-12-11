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

`src/sw.ts` precachea el shell y los iconos. La caché de API usa una lista de endpoints públicos del origen configurado, GET sin Authorization ni credenciales explícitas. No almacena perfil, progreso, intentos ni administración. Al migrar elimina la caché amplia de la versión anterior. Una actualización detectada activa el worker automáticamente cuando la aplicación pasa a segundo plano, para evitar interrumpir formularios.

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

El inicio de sesión todavía no asigna roles ni autoriza peticiones privadas a la API. La recuperación de contraseña usa el correo de Firebase Authentication. Antes de habilitar funciones con permisos, el servidor debe verificar los tokens y asignar los roles de forma segura. Las misiones consultadas pueden sincronizarse por separado como se explica más abajo.

### Publicación y evidencias de la rúbrica

Firebase Hosting está preparado mediante `firebase.json` y `.firebaserc`. Antes de publicar, configurar `VITE_FIREBASE_API_KEY` y la URL HTTPS real de la API de la PWA en las variables de compilación. El origen HTTPS de la PWA debe estar en `PWA_CORS_ORIGINS` del servidor. Crear el build con `npm run build` y, con Firebase CLI instalado y una sesión autorizada, usar `firebase deploy --only hosting`. La publicación no está realizada ni verificada por esta configuración.

Para la entrega: instalar desde la URL HTTPS en escritorio y móvil; demostrar acceso offline a contenidos ya visitados; capturar el reporte Lighthouse de la URL pública y registrar puntuaciones y fecha. React renderiza en el cliente (CSR), Workbox precachea el shell y la caché Network First se limita al catálogo público. La actualización del service worker se aplica al pasar la aplicación a segundo plano. Aún falta validar la sincronización con cuentas reales y Background Sync en dispositivos compatibles, implementar push con un servicio emisor y verificar la publicación y Lighthouse.

### API externa OSV.dev

La pantalla Seguridad consulta `POST https://api.osv.dev/v1/query` para buscar avisos de paquetes npm. La consulta requiere Internet, se realiza directamente desde el navegador y solo envía el nombre del paquete que introduzca el usuario y el ecosistema npm; no envía credenciales. Los avisos enlazan a OSV.dev. La ausencia de resultados no garantiza seguridad. No se guardan respuestas para uso sin conexión. Ver https://google.github.io/osv.dev/post-v1-query/.

### Inicio social

Google se habilitó en Firebase Authentication; en el cliente configura `VITE_FIREBASE_AUTH_DOMAIN`, `VITE_FIREBASE_PROJECT_ID` y `VITE_FIREBASE_APP_ID`, además de la clave pública. El dominio donde se abre la PWA debe estar autorizado en Firebase. La integración usa una ventana emergente; debe probarse con una cuenta real por el propietario.

Facebook y LinkedIn aparecen deshabilitados hasta que se creen y configuren sus aplicaciones de acceso y sus credenciales en el proveedor de identidad; no almacenar secretos en variables `VITE_` ni en el repositorio. Para LinkedIn verificar los requisitos vigentes de proveedor OAuth/OIDC y del plan de Firebase antes de habilitarlo. La autenticación social no asigna roles ni autoriza por sí sola el acceso a la API.

#### Configuración de proveedores sociales

- GitHub: registrar una OAuth App con callback `https://tisoporte-accion.firebaseapp.com/__/auth/handler`; activar GitHub en Firebase Authentication con su Client ID y Client Secret. Tras verificar, configurar `VITE_AUTH_GITHUB_ENABLED=true`.
- Facebook: registrar una aplicación en Meta for Developers, configurar Facebook Login con el mismo callback y activar el proveedor en Firebase con su App ID y App Secret. Tras verificar, configurar `VITE_AUTH_FACEBOOK_ENABLED=true`.
- LinkedIn: solicitar el producto Sign in with LinkedIn using OpenID Connect y configurar un proveedor OIDC en Firebase Authentication. La opción OIDC requiere Identity Platform y puede tener condiciones o costes adicionales; consultar el plan antes de activarla. Una vez configurada, colocar su identificador `oidc.…` en `VITE_AUTH_LINKEDIN_PROVIDER_ID`.

Los secretos se introducen únicamente en la consola de Firebase; nunca se guardan en el código, archivos `VITE_` o Git. Reiniciar Vite o reconstruir la PWA después de cambiar variables. Probar cada proveedor con una cuenta real antes de publicar.

### Actividad de cuenta en Firestore (preparada)

La PWA incluye una integración opcional para sincronizar **misiones consultadas**, no misiones completadas ni XP. Solo registra visitas realizadas con sesión iniciada y no migra automáticamente actividad de invitado. Cada cuenta mantiene su propia cola de identificadores. En navegadores compatibles, Background Sync puede reintentar el envío con las pestañas cerradas; en los demás se reintenta al abrir la PWA o recuperar conexión. El navegador decide cuándo ejecutar el evento y puede no hacerlo si limita la actividad en segundo plano.

Para permitir ese envío, el token Firebase de corta duración se guarda en IndexedDB junto a la cola; no se guardan contraseñas ni tokens de renovación. Se elimina al cerrar sesión y, si caduca antes de enviar, la visita permanece pendiente hasta que la misma cuenta vuelva a iniciar sesión. Usa la función solo en dispositivos de confianza y protege el origen contra inyección de scripts.

Para habilitarla, crear la base de datos Firestore `(default)` en la ubicación elegida, publicar las reglas de `firestore.rules` (permiten acceso únicamente al dueño y deniegan el resto) y establecer `VITE_FIREBASE_PROGRESS_ENABLED=true` antes de compilar. Comprobar el aislamiento entre cuentas, la reconexión y los límites de cuota antes de usarla en producción. Si el navegador bloquea el almacenamiento o la sesión expira, la sincronización puede detenerse hasta que se resuelva el problema.

### Auditoría local

Con la compilación de producción y el servidor iniciados (`npm run build` y `npm start`), ejecutar `npm run audit:pwa`. Configura `CHROME_PATH` si el navegador no se detecta automáticamente. El resultado local no sustituye el informe de la URL HTTPS pública requerida por la rúbrica.

### Notificaciones push

La PWA solicita permiso únicamente al pulsar «Activar notificaciones» en Ajustes. Para habilitarla hacen falta la API FCM HTTP v1, una clave pública VAPID, `VITE_FIREBASE_MESSAGING_SENDER_ID`, `VITE_FIREBASE_VAPID_KEY` y publicar las reglas de `firestore.rules`. El token del dispositivo se guarda bajo la cuenta en Firestore; el service worker solo muestra mensajes dirigidos a la cuenta activada en ese navegador. Al cerrar sesión o desactivar la función se elimina el marcador local; se intenta retirar también el registro remoto. El navegador puede limitar la entrega, y HTTPS o localhost es obligatorio.

El emisor `scripts/send-push.mjs` se ejecuta únicamente en un entorno de confianza, con Application Default Credentials y permisos de lectura de los dispositivos en Firestore y envío a FCM. Definir `FIREBASE_PROJECT_ID` y ejecutar `node scripts/send-push.mjs UID "Mensaje educativo"`. No exponer el script mediante un endpoint público ni incluir credenciales administrativas en la PWA. El emisor es manual: no programa campañas y no se ha probado con Firebase real.

### Integración de cuenta y tienda en desarrollo

La PWA envía el token Firebase a las rutas protegidas de perfil, progreso y tienda. La API móvil debe verificarlo y devolver los roles; la API PWA reenvía únicamente estas rutas permitidas. Los usuarios Firebase reciben el rol básico `jugador`; los demás roles requieren `app_roles` en atributos personalizados firmados y asignados por un administrador confiable. La interfaz no asigna permisos y el servidor debe comprobarlos para cada operación.

El progreso oficial se lee de la API móvil y se actualiza al aprobar intentos; consultar una misión no otorga XP. La tienda permite canjear puntos calculados a partir de la XP aprobada, sin reducir la XP histórica, y guarda el inventario en la cuenta. El catálogo de canje inicial incluye cuatro artículos; sus precios son provisionales y la aplicación de artículos en Unity, el contenido adicional y los anuncios aún no están integrados. Para usar estos cambios hay que desplegar tanto la API móvil como la API PWA y reconstruir la PWA, además de verificar con cuentas reales y configurar CORS. Las pruebas locales no acreditan que esos despliegues estén activos.
