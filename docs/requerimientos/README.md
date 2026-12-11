# Especificación de Requerimientos de Software (SRS)

## TI: Soporte en Acción

**Empresa:** NovaTech Solutions  
**Versión:** 1.0  
**Fecha:** 11 de diciembre de 2026  
**Estado:** Requerimientos del MVP académico.

## 1. Propósito y alcance

Este documento define los requerimientos de software del MVP de **TI: Soporte en Acción**, un ecosistema educativo integrado por un videojuego en Unity, una aplicación móvil en Flutter, una PWA en React y servicios compartidos mediante API REST y MongoDB.

El MVP incluye el nivel **El Primer Día**, los roles de **jugador** y **administrador**, la consulta de misiones, guías y progreso, y la integración propuesta entre clientes y API. Los niveles posteriores, el rol docente y las funciones institucionales avanzadas quedan fuera de este alcance inicial.

## 2. Roles

| Rol | Descripción |
| --- | --- |
| Jugador | Usa el videojuego, consulta misiones y guías, visualiza su progreso y actualiza datos básicos de su perfil. |
| Administrador | Gestiona el catálogo de misiones y guías, publica contenido y administra usuarios y roles desde la PWA. |

## 3. Requerimientos funcionales

| ID | Requerimiento | Prioridad | Criterio de aceptación |
| --- | --- | --- | --- |
| RF-01 | El sistema debe permitir el registro e inicio de sesión de jugadores. | Alta | Un jugador puede crear una cuenta e iniciar sesión con credenciales válidas. |
| RF-02 | El sistema debe identificar el rol del usuario autenticado. | Alta | La API devuelve y aplica los permisos del rol asignado. |
| RF-03 | El videojuego debe permitir controlar a Alex y recorrer el escenario del primer nivel. | Alta | El jugador puede desplazarse por El Primer Día mediante los controles definidos. |
| RF-04 | El videojuego debe permitir interactuar con personajes y objetos relevantes. | Alta | La interacción activa diálogos, pistas o acciones asociadas a la misión. |
| RF-05 | El videojuego debe presentar la misión de Sofía y permitir resolver el problema de Bloq Mayús. | Alta | Al completar la secuencia correcta, el ticket se marca como resuelto. |
| RF-06 | El sistema debe otorgar recompensa y experiencia al completar una misión válida. | Alta | La API registra la recompensa una sola vez para la misión completada. |
| RF-07 | El sistema debe guardar y consultar el progreso del jugador. | Alta | Unity, Flutter y PWA muestran el progreso procedente del mismo servicio. |
| RF-08 | La aplicación móvil debe mostrar perfil, misiones, guías y progreso. | Media | Las pantallas consultan y presentan los datos autorizados del jugador. |
| RF-09 | La PWA debe permitir al jugador consultar misiones, guías y progreso. | Media | El jugador autenticado visualiza únicamente su información. |
| RF-10 | La PWA debe permitir a un administrador gestionar misiones y guías. | Media | El administrador puede crear, editar, publicar o desactivar contenido según sus permisos. |
| RF-11 | La API debe exponer endpoints para usuarios, misiones, guías, intentos y progreso. | Alta | Cada recurso puede consultarse o modificarse sólo mediante endpoints autorizados. |
| RF-12 | La API debe validar la identidad, el rol y la propiedad del recurso en cada solicitud protegida. | Alta | Un jugador no puede consultar ni modificar los resultados de otra cuenta. |
| RF-13 | El sistema debe registrar intentos y resultados de misión. | Media | Cada intento incluye jugador, misión, resultado y fecha. |
| RF-14 | La PWA debe ofrecer contenido público previamente almacenado cuando no haya conexión. | Baja | Al faltar conexión, se muestra la página inicial y las guías públicas disponibles en caché. |
| RF-15 | El sistema debe registrar acciones administrativas relevantes. | Media | Las acciones de administración se almacenan con usuario, acción, entidad y fecha. |
| RF-16 | El sistema debe permitir al jugador modificar sus datos básicos de perfil. | Baja | El jugador actualiza sus propios datos sin cambiar roles ni permisos. |

## 4. Requerimientos no funcionales

| ID | Requerimiento | Prioridad | Criterio de aceptación |
| --- | --- | --- | --- |
| RNF-01 | La comunicación entre clientes y API debe usar HTTPS en ambientes publicados. | Alta | Las solicitudes protegidas se realizan por HTTPS. |
| RNF-02 | Las contraseñas no deben almacenarse en texto plano. | Alta | La base de datos conserva un hash de contraseña, nunca la contraseña original. |
| RNF-03 | MongoDB no debe ser accesible directamente desde Unity, Flutter o React. | Alta | Sólo la API mantiene credenciales y conexión a la base de datos. |
| RNF-04 | Las credenciales y secretos deben administrarse mediante variables de entorno. | Alta | No existen secretos reales en el repositorio. |
| RNF-05 | La interfaz debe comunicar estados de éxito, aviso y error con texto o iconos además del color. | Media | Los estados siguen siendo comprensibles sin depender solamente del color. |
| RNF-06 | La PWA debe adaptarse a pantallas móviles y de escritorio. | Media | Las vistas principales son utilizables en los tamaños definidos para la entrega. |
| RNF-07 | El sistema debe conservar una estructura de datos consistente para usuarios, misiones, intentos, progreso y guías. | Alta | Las colecciones y validaciones cumplen el modelo de datos documentado. |
| RNF-08 | Las respuestas de la API deben reportar errores de validación o autorización sin exponer secretos internos. | Alta | Los errores devuelven mensajes controlados y códigos HTTP adecuados. |
| RNF-09 | Los cambios de código y documentación deben conservarse en Git mediante la estrategia de ramas definida. | Media | Los cambios se integran mediante ramas de trabajo, `develop` y `main`. |
| RNF-10 | Las funciones previstas deben contar con pruebas proporcionales a su riesgo antes de una entrega. | Media | Existen evidencias de pruebas funcionales, de integración o manuales según el componente. |

## 5. Datos principales

| Entidad | Información esencial |
| --- | --- |
| Usuarios | Identificador, nombre de usuario, correo, hash de contraseña, rol y estado. |
| Misiones | Código, título, descripción, nivel, recompensa y estado activo. |
| Intentos | Jugador, misión, resultado, puntaje, duración y fecha. |
| Progresos | Jugador, misiones completadas, nivel actual, experiencia y última actualización. |
| Guías | Título, contenido, categoría, orden y estado de publicación. |
| Registros administrativos | Usuario, acción, entidad afectada, detalle y fecha. |

## 6. Dependencias y restricciones

- El videojuego depende de Unity y C#; la aplicación móvil, de Flutter y Dart; y la PWA, de React y Vite.
- La integración propuesta depende de una API REST con Node.js, Express y Mongoose, y de MongoDB como base de datos compartida.
- El acceso, las consultas actualizadas y la administración requieren conexión a la API.
- Docker, monitoreo con Prometheus y Grafana, y servicios de identidad se consideran propuestas hasta que existan implementaciones y evidencias verificables.

## 7. Criterio de aceptación del MVP

El MVP se considerará listo para revisión cuando un jugador pueda iniciar sesión, completar El Primer Día en Unity, registrar su resultado mediante la API y consultar su progreso desde Flutter o la PWA; además, un administrador debe poder acceder a las funciones iniciales de gestión autorizadas.
