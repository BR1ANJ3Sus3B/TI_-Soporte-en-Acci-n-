# Monitoreo local de TI: Soporte

Este conjunto ejecuta Grafana, Prometheus, Loki y Grafana Alloy con Docker. Prometheus consulta `/metrics` de la API móvil en Render por HTTPS. Alloy recoge **sólo** los registros de contenedores locales del proyecto Docker `ti-soporte-api` y los envía a Loki. Esto no recoge automáticamente los registros de Render: para esos hace falta un destino de logs remoto accesible desde Render o su integración de logs, con autenticación y TLS.

## Capturas de los tableros

Estas capturas corresponden al monitoreo ejecutado localmente el 9 de diciembre de 2026. Los valores son observaciones de ese momento y cambian con el tiempo.

**API móvil:** estado de la consulta de métricas, tráfico y tiempos de respuesta de la API publicada.

![Tablero Grafana de la API móvil](evidencias/grafana-api.jpg)

**Vista general:** disponibilidad HTTP observada de la PWA, la API y las herramientas de monitoreo locales.

![Tablero general de servicios](evidencias/grafana-general.jpg)

**Errores y Loki:** la gráfica muestra respuestas de error por segundo; el panel de Loki muestra registros de la API local. La actividad de misiones aparece sin datos cuando no hay intentos registrados.

![Gráfica de errores y registros locales de Loki](evidencias/grafana-errores-loki.jpg)

**Destinos de Prometheus:** las capturas muestran el estado de las consultas configuradas y la conexión a las métricas de la API en Render. `UP` indica que Prometheus pudo ejecutar la consulta; para las pruebas HTTP, el resultado de disponibilidad se consulta en el tablero general.

![Destinos de servicios en Prometheus](evidencias/prometheus-servicios.jpg)

![Destino de métricas de la API en Prometheus](evidencias/prometheus-api.jpg)

**Reglas de alerta:** las reglas se evalúan y en el momento de la captura no estaban disparadas. Todavía no hay un receptor configurado para enviar notificaciones.

![Reglas de alerta en Prometheus](evidencias/prometheus-alertas.jpg)

No hay evidencias de monitoreo directo de MongoDB Atlas, Firebase, aplicaciones móviles o costos, ni de registros de Render en Loki: esas integraciones todavía están pendientes.

## Preparar

1. Inicia Docker Desktop y espera a que su motor esté activo.
2. Copia `.env.example` a `.env` y define una contraseña segura de Grafana. El archivo está excluido de Git.
3. Crea el directorio `secrets` y el archivo `secrets/metrics_token` con un token aleatorio de al menos 32 bytes. No lo guardes en el repositorio. Ejemplo en PowerShell:

   ```powershell
   New-Item -ItemType Directory -Force secrets | Out-Null
   $bytes = [byte[]]::new(32)
   [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
   [Convert]::ToHexString($bytes).ToLowerInvariant() | Set-Content -NoNewline -Encoding ascii secrets/metrics_token
   ```

4. En el servicio **ti-soporte-api-movil** de Render, agrega la variable `METRICS_BEARER_TOKEN` con el contenido exacto de `secrets/metrics_token` y despliega el cambio. No compartas el token por chat ni lo incluyas en Git. Si cambias el token, actualízalo tanto en Render como en el archivo local y reinicia Prometheus.
5. Desde este directorio ejecuta:

   ```powershell
   docker compose config --quiet
   docker compose up -d
   docker compose ps
   ```

Abre Grafana en http://127.0.0.1:3101 con el usuario y la contraseña de `.env`. En la carpeta **TI Soporte** hay dos tableros:

- **API móvil**: peticiones, errores, latencia y registros de la API local. Las métricas requieren acceso autenticado a `/metrics` en Render. Una falla de esa consulta puede deberse al token, certificado o red; no significa necesariamente que la API esté caída.
- **Estado general**: respuestas HTTP de la PWA, la comprobación de preparación de la API en Render y los servicios locales de Grafana, Prometheus y Loki. El estado de la PWA sólo comprueba que responda la página, no todas sus funciones. No mide directamente Firebase, MongoDB Atlas, Unity ni dispositivos móviles.

Prometheus está en http://127.0.0.1:19090; en **Status → Targets** el destino `ti-soporte-api` debe aparecer `UP` después de configurar el mismo token en Render. Blackbox Exporter hace las comprobaciones HTTP del tablero general y verifica los certificados HTTPS sin desactivar la validación. Las reglas de alerta se evalúan en Prometheus; no hay un receptor de alertas configurado.

En Grafana, usa **Explore → Loki** con `{project="ti-soporte-api"}` para consultar los registros de la API ejecutada localmente con `infra/api/compose.yaml`. La API escribe eventos HTTP estructurados con método, ruta normalizada, estado y duración; no registra contraseñas, cuerpos, tokens ni consultas URL. No se crean datos de ejemplo.

Los volúmenes de Docker conservan las métricas y los registros entre reinicios. Prometheus conserva 15 días de métricas; Loki usa la configuración local de su imagen. La consulta periódica puede despertar el servicio gratuito de Render y consumir horas del plan. Los puertos de Grafana y Prometheus sólo escuchan en la computadora local. Alloy necesita acceso al socket de Docker para descubrir y leer los contenedores locales; quien controle ese socket puede controlar Docker.

Para detener los servicios sin borrar datos: `docker compose down`. Para volver a iniciarlos: `docker compose up -d`.

## Pipeline de liberación

El flujo `.github/workflows/mobile-api.yml` prueba la API y la app en cada push a `feature/mobile-flutter` y en pull requests. En **Actions**, ejecútalo manualmente sobre esa rama:

- `deploy_api`: después de ambas verificaciones, solicita a Render desplegar exactamente el commit probado; espera el estado `live` y comprueba `/health/ready`.
- `build_mobile_release`: después de las pruebas, genera un `.aab` firmado y lo guarda como artefacto. No publica automáticamente en Google Play ni en Appetize.

En GitHub configura el entorno `produccion-api` con el secreto `RENDER_API_KEY` de alcance limitado al servicio y la variable `RENDER_API_SERVICE_ID`. Configura el entorno `produccion-movil` con los secretos `ANDROID_KEYSTORE_BASE64`, `ANDROID_KEYSTORE_PASSWORD`, `ANDROID_KEY_ALIAS`, `ANDROID_KEY_PASSWORD` y `FIREBASE_API_KEY`. La firma requiere alias y contraseñas con caracteres alfanuméricos, punto, guion o guion bajo; usa valores largos y aleatorios. Protege ambos entornos con revisores cuando estén disponibles. No pegues claves en archivos versionados ni en el chat.

En Render, desactiva el despliegue automático por cada push si quieres que **sólo** este pipeline pueda publicar después de las pruebas; el despliegue con API no desactiva esa opción por sí solo. Al usar el plan gratuito, revisa su disponibilidad y cuota. El APK de prueba producido en CI no lleva configuración de Firebase y no es una versión distribuible.

Verifica una ejecución real de GitHub Actions, el estado `live` de Render y `/health/ready` después de configurar las credenciales. Sin esa ejecución no se considera probado el despliegue de extremo a extremo.
