# Guía de desarrollo

Ejecuta los comandos desde la carpeta del componente. Las credenciales locales
no se versionan: parte de los archivos `*.example` y completa solo los valores
provisionados para tu entorno.

## API

```powershell
cd api
npm ci
npm test
npm run check
npm start
```

La configuración, dependencias externas y alternativas con Docker están en el
[README de la API](../../api/README.md). El endpoint de vida es
`GET /health/live`; el de disponibilidad comprueba MongoDB en `GET /health/ready`.

## PWA

```powershell
cd pwa
npm ci
npm run typecheck
npm run lint
npm test
npm run build
```

Para desarrollo usa `npm run dev`. Revisa [`pwa/README.md`](../../pwa/README.md)
antes de configurar servicios externos.

## Flutter

```powershell
cd movil
flutter pub get
flutter analyze
flutter test
flutter run --dart-define-from-file=keycloak.local.json
```

Crea `keycloak.local.json` desde `keycloak.local.json.example`; no lo agregues a
Git. La configuración por emulador, USB y dispositivo físico se explica en
[KEYCLOAK.md](../../movil/KEYCLOAK.md).

## Antes de integrar

1. Ejecuta las pruebas del componente modificado.
2. Si cambia una API, actualiza el contrato OpenAPI y sus consumidores.
3. No incluyas artefactos generados (`build/`, `.dart_tool/`, perfiles de
   navegador) ni secretos en el cambio.
