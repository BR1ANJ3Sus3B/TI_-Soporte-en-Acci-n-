# Keycloak para Flutter y PWA

Flutter y la PWA usan clientes públicos independientes dentro del realm. Conservar
el volumen y los usuarios existentes al configurar un cliente adicional.

Con Docker Desktop activo y `KC_ADMIN_PASSWORD` definido en `.env`:

```powershell
docker compose up -d
docker compose ps
```

Consola: http://localhost:8080. Conservar el realm existente o crear `ti-soporte`
para una instalación nueva. Crear el cliente público `ti-soporte-flutter`:

- Client authentication: Off; Standard flow: On.
- Direct access grants e Implicit flow: Off.
- PKCE: S256.
- Redirect URI y post logout redirect URI: `com.tisoporte.accion:/oauthredirect`.

Flutter recibe el issuer mediante `KEYCLOAK_ISSUER` y el client ID mediante
`KEYCLOAK_CLIENT_ID`, usando `--dart-define`. En el emulador Android se accede al PC
con `10.0.2.2`; en dispositivo físico usar una dirección accesible. El discovery
debe publicar URLs alcanzables desde el dispositivo.

Las instrucciones completas están en `movil/KEYCLOAK.md` de la rama móvil.
La PWA lee `VITE_KEYCLOAK_ISSUER` y `VITE_KEYCLOAK_CLIENT_ID`. Crear el cliente
público `ti-soporte-pwa` con Standard Flow y PKCE S256. Registrar la redirect URI
exacta `http://localhost:5173/auth/callback` y post logout URI
`http://localhost:5173/login` (puerto 4173 para el servidor de producción local),
y los Web Origins correspondientes. En producción registrar los equivalentes
HTTPS. Habilitar los scopes `profile`, `email` y el scope/audience `ti-soporte-api`
que valida el backend. Ver `pwa/README.md` para el flujo de registro/recuperación.
`start-dev` es exclusivamente para desarrollo local.
