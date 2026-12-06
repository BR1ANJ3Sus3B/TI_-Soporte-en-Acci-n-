# Keycloak público: preparación sin despliegue remoto

## Estado y prerrequisitos

La instancia comprobada es Keycloak 26.4.7 local, realm `ti-soporte`, con datos en
`keycloak_keycloak_data` y tema NovaTech. Su issuer HTTP localhost no debe usarse
en la API de Render. El despliegue remoto y la migración no están autorizados ni
se ejecutan como parte de preparar la API.

Antes de desplegar, se requieren:

- Un origen HTTPS público canónico real, accesible desde Render y los clientes.
- PostgreSQL persistente y credenciales guardadas en el gestor de secretos del
  servicio de Keycloak. Atlas no es una base compatible para Keycloak.
- Una ventana autorizada para exportar el realm completo y realizar la importación
  en la base de destino. Usar una exportación con usuarios/credenciales, no solo
  los seeds ni el export parcial de la consola administrativa.

## Imagen preparada

`infra/render/keycloak.Dockerfile` usa la versión 26.4.7 para corresponder a la
instancia existente y copia únicamente `infra/keycloak/themes/novatech`. Su
contexto de build debe ser la raíz del repositorio. La imagen se prepara para
PostgreSQL y arranque optimizado, y utiliza `PORT` o 10000 detrás del TLS de Render.

No se debe iniciar con `start-dev`, una base H2 efímera o un volumen sin persistencia
en el hosting remoto. La imagen no importa automáticamente un realm ni incorpora
archivos de usuarios, contraseñas o secretos.

## Variables del servicio Keycloak futuro

Estas son variables de Keycloak, **no de la API Node**. Los valores desconocidos
deben obtenerse de los servicios reales antes de crear el servicio:

| Variable | Configuración |
| --- | --- |
| `KC_HOSTNAME` | Origen HTTPS público real y canónico de Keycloak |
| `KC_DB_URL` | URL JDBC real de PostgreSQL persistente |
| `KC_DB_USERNAME` | Usuario real de PostgreSQL |
| `KC_DB_PASSWORD` | Contraseña real, solo como secreto del servicio |
| `KC_DB` | `postgres`, ya incluido en la imagen |
| `KC_HTTP_ENABLED` | `true` solo dentro del servicio detrás del terminador TLS de Render |
| `KC_PROXY_HEADERS` | `xforwarded`, ya incluido; verificar que el proxy confiable sobrescriba estas cabeceras |

Los endpoints health/metrics de Keycloak usan el puerto de gestión interno. No
exponer 9000 sin control de acceso ni usar el endpoint de gestión como API pública.
No se crean variables de bootstrap administrativo para sobrescribir cuentas que
ya existan: se conservarán los usuarios importados y sus credenciales.

## Migración conservando identidad y progreso

1. Con autorización y un backup seguro del volumen local, detener Keycloak para
   realizar el export offline conforme a su documentación. Para esta instancia,
   el volumen de origen es `keycloak_keycloak_data`. No borrar ni recrear ese
   volumen. Arrancar de nuevo el servicio local al terminar, incluso si falla el
   export.
2. Ejecutar `kc.sh export --db dev-file --realm ti-soporte --users realm_file --dir
   /exports` con la misma versión sobre el volumen detenido y una carpeta privada
   de exportación. El export contiene información sensible: nunca colocarlo en
   Git ni dentro del contexto de la imagen de despliegue.
3. Importar el export completo en PostgreSQL de destino con el servidor de destino
   detenido. Confirmar que el destino es la base correcta antes de importar; no
   sobrescribir un realm de destino preexistente sin una autorización específica.
4. Comprobar que se conservan IDs de usuario (`sub`), credenciales, clientes,
   scopes, roles y el tema `novatech`. La API asocia progreso al `sub`: recrear
   usuarios con IDs nuevos no preservaría automáticamente esa relación.
5. Configurar el origen canónico y verificar que discovery publica ese mismo
   issuer HTTPS, y que sus endpoints de autorización, token y JWKS sean alcanzables
   desde Render y el móvil. No sustituir el issuer por localhost ni por DNS Docker.
6. Conservar los clientes públicos PKCE (`ti-soporte-flutter` y los web existentes),
   el audience mapper `ti-soporte-api` y los roles actuales. Añadir únicamente las
   redirecciones/orígenes HTTPS reales de las apps. No cambiar contraseñas ni
   eliminar usuarios para efectuar la migración.
7. Una vez aprobado y publicado Keycloak, configurar el issuer exacto en Render y
   hacer un login real de prueba con una cuenta autorizada. La publicación de la
   API por sí sola no convierte la instancia local de Keycloak en un IdP público.

No se crearon servicios remotos, bases PostgreSQL, dominios, certificados ni
usuarios para esta preparación. Las herramientas locales de recuperación de
administradores no forman parte de este procedimiento y no se ejecutaron.
