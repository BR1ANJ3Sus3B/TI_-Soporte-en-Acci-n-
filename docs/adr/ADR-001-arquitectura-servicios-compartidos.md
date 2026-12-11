# ADR-001: Servicios compartidos mediante API REST y MongoDB

**Estado:** Aceptada para la planeación del MVP  
**Fecha:** 11 de diciembre de 2026  
**Decisores:** Brian Jesús Mendoza Márquez, NovaTech Solutions  
**Alcance:** TI: Soporte en Acción

## Contexto

TI: Soporte en Acción integra un videojuego en Unity, una aplicación móvil en Flutter y una PWA en React. Las tres experiencias necesitan consultar datos consistentes de usuarios, misiones, guías y progreso. El MVP inicia con el primer nivel, **El Primer Día**, y los roles de jugador y administrador.

No se debe permitir que Unity, Flutter o React se conecten directamente a MongoDB, porque ello expondría credenciales y permitiría que un cliente eludiera las reglas de autorización o alterara resultados.

## Decisión

Se adopta una arquitectura de servicios compartidos donde Unity, Flutter y React PWA consumen una **API REST** a través de HTTPS. La API se implementará con **Node.js, Express y Mongoose** y será la única capa con acceso a **MongoDB**.

La API será responsable de autenticar solicitudes, validar roles y propiedad de los recursos, administrar usuarios, misiones y guías, y registrar intentos y progreso. Los resultados del videojuego se validarán en el servidor; las recompensas y la experiencia se otorgarán una sola vez por misión, de acuerdo con las reglas definidas.

```text
Unity / Flutter / React PWA
            |
          HTTPS
            |
      API REST compartida
 Node.js + Express + Mongoose
            |
         MongoDB
```

## Consecuencias

### Positivas

- Una única fuente de datos evita mantener bases de datos distintas por aplicación.
- Las reglas de autorización, validación y progreso quedan centralizadas.
- La PWA y la aplicación móvil pueden mostrar los resultados registrados desde Unity.
- La API facilita pruebas, evolución de clientes y administración de contenido.
- MongoDB se mantiene fuera del alcance directo de los clientes.

### Costos y riesgos

- La API se convierte en una dependencia para sincronizar información actualizada.
- Se deben definir contratos de endpoints, manejo de errores, autenticación y pruebas de integración.
- Deben gestionarse variables de entorno y secretos fuera del repositorio.
- El funcionamiento sin conexión será limitado: la PWA podrá conservar contenido público previamente almacenado, pero el acceso, la administración y el progreso actualizado requieren conexión.

## Alternativas consideradas

| Alternativa | Decisión | Motivo |
| --- | --- | --- |
| Acceso directo de cada cliente a MongoDB | Rechazada | Expondría la base de datos y duplicaría controles de seguridad en cada cliente. |
| Base de datos independiente por aplicación | Rechazada | Generaría datos inconsistentes y requeriría sincronización adicional. |
| API REST compartida con MongoDB | Aceptada | Centraliza datos, autorización y validación de resultados. |
| Backend administrado de terceros | Diferida | Puede evaluarse después; el MVP mantiene la propuesta Node.js, Express y MongoDB documentada. |

## Implicaciones de implementación

1. Definir endpoints para autenticación, perfil, misiones, guías, intentos y progreso.
2. Modelar las colecciones `usuarios`, `misiones`, `intentos`, `progresos`, `guias` y `registros_administrativos`.
3. Aplicar autenticación, autorización por rol y verificación de propiedad en cada solicitud.
4. Mantener contraseñas y secretos fuera del repositorio; almacenar contraseñas como hashes.
5. Probar los flujos Unity - API, Flutter - API y React - API antes de considerar el MVP integrado.

## Criterios de revisión

Esta ADR deberá revisarse si se adopta otro proveedor de identidad, cambia el modelo de despliegue, se requiere sincronización sin conexión más amplia o se incorporan nuevos roles institucionales.
