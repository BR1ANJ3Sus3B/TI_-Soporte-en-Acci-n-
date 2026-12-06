# Render + MongoDB Atlas + Keycloak — configuración auditada

## Ubicación y alcance

Rama: `main`, base `bccb0c7b`. La API real está en `api/`. La preparación de esta
sesión quedó en el worktree `worktrees/render-api`, porque el worktree anterior
`.integracion-servicios` fue cambiado externamente a una rama de Unity. Solo se
recuperaron los archivos de esta preparación de API/Render; el stash original se
conservó y no se aplicaron sus cambios de Flutter, PWA ni del tema Keycloak.

No se ejecutó un despliegue remoto, ni se usaron credenciales de Atlas o de Render.
No se realizaron commits, push ni merge.

## 1. Web Service existente o en creación

Repositorio: `https://github.com/BR1ANJ3Sus3B/TI_-Soporte-en-Acci-n-.git`.

| Campo de Render | Valor verificado |
| --- | --- |
| Name | `ti-soporte-api` |
| Language / Runtime | Node |
| Branch | `main` |
| Root Directory | `api` |
| Build Command | `npm ci` |
| Start Command | `npm start` |
| Health Check Path | `/health/live` |
| Instance Type | Free, para desarrollo |
| Auto-Deploy | Off durante esta preparación |

`npm start` ejecuta `node src/server.js`. El servidor usa `PORT` y escucha en
`0.0.0.0`. Node 24 se verificó localmente; `package.json` admite Node >=20. El
runtime nativo de Render no utiliza `api/Dockerfile` ni Docker Compose.

`../render.yaml` reproduce esta configuración y solicita los valores pendientes
con `sync: false`. Solo declara la API; no crea MongoDB ni Keycloak. No sincronizar
el Blueprint ni pulsar Deploy sin autorización: aun con auto-deploy desactivado,
la creación inicial de un servicio puede iniciar su primer despliegue.

No hay acceso autorizado disponible a la cuenta de Render: no se identificó un
token ni una integración de administración. La URL final del servicio y la región
deben obtenerse del Dashboard, sin deducirlas del nombre del servicio.

## 2. Tabla definitiva para Environment Variables

Las celdas PENDIENTE describen información faltante; no son valores para pegar.

| KEY | VALUE / acción exacta | Estado |
| --- | --- | --- |
| `MONGODB_URI` | URI de Atlas del usuario `230308_db_user`, host `cluster0.wlycmgw.mongodb.net`, base `ti_soporte_en_accion`, con la contraseña real codificada e introducida directamente en Render | Pendiente del secreto |
| `KEYCLOAK_AUDIENCE` | `ti-soporte-api` | Confirmado |
| `KEYCLOAK_CLIENT_ID` | `ti-soporte-flutter` | Confirmado |
| `KEYCLOAK_ISSUER` | URL HTTPS pública real del realm `ti-soporte`, copiada de su discovery | Pendiente de Keycloak público |
| `CORS_ORIGINS` | Origen HTTPS real de la PWA, sin ruta ni barra final; separar varios orígenes exactos por comas | Pendiente del dominio real |
| `LOG_LEVEL` | `info` | Se lee, pero el código actual no implementa filtrado de `console` según este valor |
| `NODE_VERSION` | `24.22.1` | Fija la versión de Node en Render para evitar cambios inesperados de versión mayor |
| `METRICS_BEARER_TOKEN` | Copiar el secreto de `api/.env.metrics.local` directamente al campo secreto de Render, o usar el valor generado por el Blueprint | Generado localmente; no cargado remotamente |
| `KEYCLOAK_JWKS_URI` | Omitir si coincide con el issuer público; se deriva como `${KEYCLOAK_ISSUER}/protocol/openid-connect/certs` | Opcional |

Render proporciona `PORT`, `RENDER=true` y `NODE_ENV=production`. No hace falta
introducir `PORT`. El Blueprint declara `NODE_ENV` explícitamente para claridad.

No añadir un `JWT_SECRET`: esta API valida tokens RS256 mediante las claves de
Keycloak. Tampoco necesita `DATABASE_URL`, una contraseña de Keycloak del usuario
administrador ni secretos de Google/Facebook/LinkedIn para validar sesiones.

`TRUSTED_PROXY` existe, pero no se preconfigura sin conocer el proxy confiable. Si
se habilita registro nativo detrás de Render, se debe verificar la topología y
configurar el proxy para que Express interprete HTTPS/IP correctamente; no usar
`true`, `*` ni un rango supuesto para evitar errores.

Las variables `KEYCLOAK_ADMIN_BASE_URL`, `KEYCLOAK_REGISTRATION_REALM`,
`KEYCLOAK_REGISTRATION_CLIENT_ID`, `KEYCLOAK_REGISTRATION_CLIENT_SECRET` y
`REGISTRATION_ALLOW_HTTP` solo pertenecen al registro nativo. No son necesarias
para catálogo y validación JWT. Sin credenciales de servicio/SMTP, el registro
continúa devolviendo indisponibilidad; no se simula éxito. En nube no se admite
`REGISTRATION_ALLOW_HTTP=true`.

## 3. MongoDB Atlas

Construir la URI **en Render**, con la contraseña vigente del usuario de base de
datos (no la contraseña de acceso a la consola de Atlas):

```text
mongodb+srv://230308_db_user:<CONTRASEÑA_CODIFICADA>@cluster0.wlycmgw.mongodb.net/ti_soporte_en_accion?retryWrites=true&w=majority
```

Es una estructura, no una URI ya autenticada. No se conoce ni se buscó la
contraseña. Obtener la plantilla desde Atlas → Connect → Drivers y conservar
usuario, host y base indicados. Codificar una sola vez los caracteres reservados
de la contraseña como componente URI. Guardar el valor completo solo como secreto
en Render; no copiarlo a `.env.example`, Git, capturas o informes.

### Acceso de red y permisos

1. Abrir el servicio correcto de Render → **Connect → Outbound**.
2. Copiar **todos** los rangos CIDR de salida de su región.
3. En el proyecto correcto de Atlas → **Network Access / IP Access List**, añadir
   esos rangos sin eliminar las entradas vigentes que sean necesarias.
4. Comprobar en Database Access que `230308_db_user` tiene los permisos requeridos
   para `ti_soporte_en_accion`; para las operaciones normales se necesita lectura
   y escritura sobre esa base. No es necesario conceder administración del clúster.
5. Mantener TLS y la validación de certificados activos. No abrir toda la red con
   `0.0.0.0/0` como sustituto de la configuración de salida de Render.

No se pudo consultar la lista privada de acceso de Atlas sin su integración/API
administrativa. Los rangos reales de Render tampoco están disponibles. Esta parte
permanece pendiente y no se considera verificada por una prueba desde el PC.

### Comprobaciones ejecutadas

- El DNS de Windows resolvió los tres registros SRV del host proporcionado.
- El resolvedor DNS por defecto de Node devolvió `ECONNREFUSED` en este PC.
- Usando un resolvedor explícito `1.1.1.1` en un diagnóstico aislado, sin cambiar la
  configuración DNS del sistema, se resolvieron los tres nodos y todos aceptaron
  TLS con certificado autorizado en 27017.
- No se autenticó contra Atlas ni se consultaron/modificaron sus colecciones.
  El DNS y TLS no demuestran contraseña válida, permisos ni allowlist de Render.

Se conserva el comportamiento de conexión de la API existente. Mongoose puede
administrar los índices declarados al arrancar, por lo que antes de autorizar el
arranque contra Atlas deben revisarse las colecciones y los índices definidos en
`src/models`: en particular el índice único `{ subject: 1, attemptId: 1 }` de
`MissionAttempt` es necesario para la idempotencia. La revisión/provisión de
índices y cualquier migración de datos no se ejecutaron desde esta preparación
y deben autorizarse antes de introducir cambios en Atlas. Un catálogo vacío puede responder `[]`
correctamente; no se insertan seeds automáticamente.

## 4. Keycloak público

El discovery local devolvió:

```text
issuer: http://localhost:8080/realms/ti-soporte
```

Ese issuer no sirve en Render ni permite independencia del PC. No existe una URL
HTTPS pública verificada que se pueda rellenar legítimamente en esta sesión.

Se preparó `../infra/render/keycloak.Dockerfile` para un despliegue futuro
autorizado: Keycloak **26.4.7**, PostgreSQL y el tema NovaTech del repositorio. No
incluye exports privados ni credenciales, no usa H2 para producción y escucha en
el `PORT` asignado. No se construyó ni se desplegó esa imagen durante esta tarea.

Ver [preparación y migración de Keycloak](../infra/render/KEYCLOAK_PUBLIC.md).
Primero hacen falta un origen HTTPS real y PostgreSQL persistente para Keycloak.
MongoDB Atlas es la base de la API; no sustituye PostgreSQL de Keycloak.

Una vez autorizado y publicado:

1. Obtener el discovery HTTPS de `/realms/ti-soporte/.well-known/openid-configuration`.
2. Copiar su campo `issuer` exacto a `KEYCLOAK_ISSUER` de Render.
3. Comprobar que `jwks_uri` también sea alcanzable por HTTPS desde Render.
4. Conservar realm, usuarios, credenciales, roles, clientes y tema mediante una
   migración privada del realm completo; el JSON de seeds no es ese respaldo.
5. Mantener `ti-soporte-flutter` como cliente público PKCE y el audience mapper
   `ti-soporte-api`. Registrar las redirecciones HTTPS exactas de los clientes web.
6. Probar un access token real contra la API ya desplegada. Hasta entonces solo
   se acredita la prueba criptográfica con JWKS de test local.

## 5. CORS, métricas y salud

`CORS_ORIGINS` usa una allowlist exacta. Las peticiones de un origen no permitido
no reciben `Access-Control-Allow-Origin`; los endpoints públicos continúan siendo
públicos y los privados siguen exigiendo Bearer independientemente de CORS.
No se dedujo que GitHub Pages de documentación fuera el dominio de la PWA.

`GET /metrics` devuelve 404 sin token o si no se configuró el secreto. Con el
Bearer correcto devuelve métricas Prometheus. No se expuso el secreto en las
salidas de las pruebas. `npm run metrics:secret` crea un secreto aleatorio de 256
bits en `.env.metrics.local`, ignorado por Git, y no sobrescribe uno existente.

`/health/live` es liveness. `/health/ready` informa la conexión MongoDB y una marca
de presencia de configuración OIDC; **no comprueba disponibilidad ni validez del
issuer/JWKS**. Por eso el chequeo adicional de servicios es necesario.

## 6. Validaciones y arranque

Desde `api/`:

```powershell
npm ci
npm test
npm run check:config -- --production
npm run check:services -- --production
```

Las dos últimas órdenes requieren las variables reales ya cargadas de forma
segura en el proceso. `check:config` no conecta ni imprime valores secretos.
`check:services` hace un ping de Mongoose sin modelos/creación de índices y
comprueba discovery y JWKS, sin insertar datos ni validar un usuario ficticio.

En Render, las mismas validaciones básicas se ejecutan al arrancar. Se rechaza
issuer local, CORS con comodines o no HTTPS, URI inválida y TLS debilitado. Se
conserva la compatibilidad del Compose local, que usa un realm HTTP privado.

Para la prueba local aislada con el MongoDB existente y Docker Desktop activo:

```powershell
npm run smoke:local
```

La herramienta construye una imagen temporal de la API actual, arranca un proceso
separado, desactiva creación automática de colecciones/índices y hace solo GET y
ping. No reinicia los contenedores existentes. El contenedor y la etiqueta de
imagen temporales se eliminan al terminar. Render no depende de esta herramienta.

### Resultados reales de esta sesión

| Verificación | Resultado |
| --- | --- |
| `npm ci` | Correcto, lockfile conservado |
| `npm test` | 26 pruebas aprobadas |
| `render.yaml` | YAML analizado localmente y campos/variables contrastados; sin validación en la cuenta de Render |
| `check:config --production` sin secretos/URLs reales | Rechazó los valores faltantes correctamente; no es una configuración productiva aprobada |
| Arranque aislado y Mongoose contra MongoDB local | Correctos |
| GET `/health/live`, `/health/ready`, `/api/v1/missions` locales | 200 / 200 / 200 |
| GET `/api/v1/profile` local sin token | 401 |
| GET `/metrics` local sin/con Bearer | 404 / 200 |
| CORS local permitido/desconocido | Origen exacto / sin cabecera de autorización CORS |
| JWT RS256 con JWKS fixture local | Firma, issuer, audience, expiración y subject comprobados; rechazos negativos aprobados |
| Atlas SRV/TLS | Resolución y TLS descritos arriba; autenticación pendiente |
| Render HTTPS, Atlas autenticado y JWT público | Pendientes; no ejecutados |

## 7. Pasos exactos que quedan en Render

1. Seleccionar `ti-soporte-api` y confirmar repo/rama/root de la tabla. Si aún se
   está creando, no pulsar **Deploy Web Service** todavía.
2. En Environment, introducir las constantes confirmadas y generar/copiar el
   secreto de métricas. Conservar las variables desconocidas válidas.
3. Introducir `MONGODB_URI` con la contraseña real directamente en Render.
4. Completar la allowlist de Atlas con las IPs de salida del servicio.
5. Completar `KEYCLOAK_ISSUER` solo cuando exista el realm HTTPS público.
6. Completar `CORS_ORIGINS` con el origen real de la PWA. Omitir JWKS explícito si
   se deriva del issuer. No cambiar PORT.
7. En un servicio existente, elegir **Save only** si el panel permite guardar sin
   redeploy. Si el botón disponible también despliega, detenerse hasta autorizar
   esa acción. Mantener Auto-Deploy desactivado durante la preparación.
8. Después de una autorización nueva, publicar estos cambios de `main` (en esta
   tarea no se hace commit/push) y autorizar el despliegue del servicio correcto.
9. Copiar del Dashboard la URL HTTPS real de la API. Comprobar las tres rutas
   públicas, el 401 de perfil, CORS y métricas protegidas; ejecutar las validaciones
   de servicios y un JWT real emitido por Keycloak público.

Fuentes: [Render Node](https://render.com/docs/deploy-node-express-app),
[Blueprints](https://render.com/docs/blueprint-spec),
[IP de salida](https://render.com/docs/outbound-ip-addresses),
[variables de plataforma](https://render.com/docs/environment-variables).
