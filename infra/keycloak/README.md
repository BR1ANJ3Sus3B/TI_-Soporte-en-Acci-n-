# Keycloak para Flutter y PWA

El servicio local de identidad conserva cuentas y configuración en el volumen
`keycloak_keycloak_data` del proyecto Compose `keycloak`. Flutter y PWA usan
clientes públicos independientes dentro del realm `ti-soporte`.

## Servicio existente

Usar el proyecto Compose `keycloak` y el archivo de entorno vigente para conservar
el volumen existente:

```powershell
docker compose -p keycloak --env-file "<archivo-local.env>" -f infra/keycloak/compose.yaml up -d --no-deps keycloak
```

Ejecutar desde la raíz del repositorio. El tema debe montarse desde la carpeta
`infra/keycloak/themes/novatech` de este repositorio, no desde un worktree temporal
vacío. `login/theme.properties` permite heredar las plantillas base de Keycloak.

La configuración usa `start-dev`. Primero debe existir la red de monitoreo
`ti-soporte-monitoring_default`. Health/metrics usan el puerto interno 9000.

## Clientes y redirecciones

- Flutter nativo: `ti-soporte-flutter` → `com.tisoporte.accion:/oauthredirect`.
- Cliente web actual: `ti-soporte-flutter-web` → `http://localhost:5173/`.
- PWA de la rama React: `ti-soporte-pwa` → `http://localhost:5173/auth/callback`
  (puerto 4173 para el servidor estático local).
- Registrar los orígenes HTTP exactos utilizados. Los comodines de puerto como
  `http://localhost:*/*` no sustituyen las redirecciones exactas.
- Todos usan Standard Flow y PKCE S256; los clientes son públicos, sin secreto.

El import de `realm-import` configura instalaciones nuevas. Reiniciar con
`--import-realm` no actualiza un realm que ya existe en el volumen.

## Reparar redirecciones en el realm existente

La herramienta utiliza la API administrativa; no elimina cuentas ni recrea el
realm. Por defecto muestra los cambios propuestos, y `--apply` los aplica:

```powershell
node infra/keycloak/repair-local.mjs --env-file "<archivo-local.env>"
node infra/keycloak/repair-local.mjs --env-file "<archivo-local.env>" --apply
```

El archivo debe tener `KC_ADMIN_PASSWORD` con la **contraseña vigente** del usuario
`admin` en el realm `master`. Cambiar esa variable no cambia la contraseña de una
cuenta ya creada. La herramienta no imprime contraseñas ni tokens. Si no se pasa
`--env-file`, usa la contraseña de bootstrap del contenedor, que puede haber dejado
de coincidir con la cuenta guardada.

La reparación añade URIs locales exactas al cliente web activo y a `ti-soporte-pwa`
si este último existe, conserva sus otros atributos y elimina los patrones de
puerto comodín. El cliente nativo de
Flutter permanece independiente. Para otros puertos de desarrollo, registrar sus
URIs exactas en la consola de Keycloak.

## Recuperación administrativa local

Si la contraseña administrativa guardada ya no funciona, `recover-local.mjs`
permite una recuperación explícitamente autorizada del contenedor local con base
`dev-file` y volumen `keycloak_keycloak_data`:

```powershell
node infra/keycloak/recover-local.mjs --apply
```

La herramienta detiene el servicio, crea un administrador temporal con una clave
aleatoria, reinicia, repara los clientes y verifica los formularios HTTP. Después
elimina el administrador y el archivo temporal de credenciales. Las cuentas y sus
contraseñas existentes se conservan. Si falla antes de completar la limpieza,
el estado queda en la carpeta temporal `opencode` para poder reanudar la operación.
