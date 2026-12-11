# Preparación de publicación

## Android

La versión release requiere una clave propia. Nunca compartas la clave ni sus contraseñas, y conserva una copia segura: la necesitas para futuras actualizaciones.

1. Crea una clave de subida con `keytool` siguiendo la documentación oficial de Flutter para Android.
2. Copia `android/key.properties.example` a `android/key.properties` y completa la ubicación de la clave, alias y contraseñas. Ambos archivos de clave y el archivo real de propiedades están ignorados por Git.
3. Configura las direcciones HTTPS reales de API y Keycloak con los `dart-define` descritos en `KEYCLOAK.md`. No incluyas secretos de servidor en la aplicación.
4. Ejecuta `flutter build appbundle --release --dart-define-from-file=keycloak.production.json` y prueba el resultado en un dispositivo antes de distribuirlo.

Sin `android/key.properties`, la compilación release se detiene en vez de firmar con una clave de depuración. El ejemplo no contiene una clave válida.

## Sin conexión

Para invitados se guarda una copia del último catálogo público consultado y la actividad local. Esta copia puede estar desactualizada y no es progreso oficial; vuelve a consultarse cuando hay conexión. No se suben intentos ni se conceden XP automáticamente. Los resultados oficiales requieren integración de Unity y revisión según el contrato de la API.

## Versión web

El manifiesto y los iconos web están personalizados, pero la instalación, funcionamiento offline y autenticación web requieren validación independiente. El login móvil usa AppAuth y no constituye una implementación de login web. Para la rúbrica PWA también existe la aplicación React del proyecto.
