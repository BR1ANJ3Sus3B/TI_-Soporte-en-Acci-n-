# Pipeline de pruebas, liberación y despliegue

**Proyecto:** TI: Soporte en Acción  
**Alcance:** API Node.js y aplicación móvil Flutter  
**Estado:** configuración preparada localmente; no hay evidencia en esta revisión de una ejecución completa en GitHub Actions ni de un despliegue realizado por este flujo.

```mermaid
flowchart TD
    A[Push a feature/mobile-flutter<br/>o solicitud de cambios] --> B[GitHub Actions]
    M[Ejecución manual<br/>workflow_dispatch] --> B
    B --> C[API: instalar dependencias<br/>y ejecutar npm run check]
    B --> D[Móvil: instalar dependencias,<br/>análisis y pruebas Flutter]
    D --> E[Generar APK debug<br/>sin configuración de producción]
    C --> F{¿Ambas verificaciones<br/>terminaron correctamente?}
    E --> F
    F -->|No| X[Detener la liberación<br/>y revisar errores]
    F -->|Sí y se selecciona deploy_api| G[Desplegar el commit verificado<br/>en Render]
    G --> H[Esperar estado live y<br/>comprobar health/ready]
    F -->|Sí y se selecciona build_mobile_release| I[Generar AAB Android firmado]
    I --> J[Guardar AAB como artefacto<br/>de GitHub Actions]
    H -.-> K[Prometheus y Grafana:<br/>supervisión posterior independiente]
```

## Activación y verificaciones

El archivo de configuración es [`.github/workflows/mobile-api.yml`](../../.github/workflows/mobile-api.yml). Define pruebas en cada push a `feature/mobile-flutter`, en solicitudes de cambios y al iniciar el flujo manualmente. Las pruebas de API y móvil se ejecutan en trabajos separados. Si alguna falla, los trabajos de despliegue y liberación que dependen de ambas no se ejecutan.

La API instala dependencias con `npm ci` y ejecuta `npm run check`. El móvil instala dependencias, ejecuta `flutter analyze` y `flutter test`, y produce un APK debug guardado siete días. Este APK de CI no contiene la configuración de Firebase y no es una versión para distribuir.

## Despliegue y liberación manual

Al iniciar el flujo mediante **Actions → Run workflow** en `feature/mobile-flutter`, se pueden seleccionar estas opciones, ambas desactivadas por defecto:

- **deploy_api:** después de aprobar las verificaciones, solicita a Render que despliegue el mismo commit probado. El script [`deploy-render.mjs`](../../scripts/deploy-render.mjs) espera el estado `live` y consulta `/health/ready`. Requiere el entorno de GitHub `produccion-api`, el secreto `RENDER_API_KEY` y la variable `RENDER_API_SERVICE_ID`.
- **build_mobile_release:** después de aprobar las verificaciones, genera un Android App Bundle (`.aab`) firmado y lo guarda durante 30 días como artefacto. Requiere el entorno `produccion-movil` y sus credenciales de firma y Firebase. No publica en Google Play ni en Appetize.

Los secretos se guardan en GitHub, nunca dentro del repositorio ni en este documento. La configuración de las credenciales y los entornos, así como una ejecución real satisfactoria, deben verificarse antes de considerar el pipeline operativo de extremo a extremo. Si Render conserva activado el despliegue automático por push, ese despliegue es independiente y puede ocurrir sin esperar estas verificaciones.

## Supervisión

Después del despliegue, Prometheus consulta las métricas autorizadas de la API y Grafana las muestra en el tablero local. Blackbox comprueba la respuesta HTTP de la PWA, la API y servicios locales. Loki y Alloy están preparados para registros de la API ejecutada localmente; los registros de Render necesitan una integración adicional. Las alertas se evalúan en Prometheus, pero no hay un receptor de notificaciones configurado.

## Evidencias pendientes para la entrega

1. Subir la configuración del flujo y esta documentación a la rama correspondiente.
2. Configurar los entornos y secretos necesarios sin divulgarlos.
3. Ejecutar el flujo real y guardar el enlace y capturas de sus verificaciones y, si se solicita, del despliegue o del AAB generado.
4. Registrar el resultado de la verificación de salud y una captura del tablero de monitoreo.
