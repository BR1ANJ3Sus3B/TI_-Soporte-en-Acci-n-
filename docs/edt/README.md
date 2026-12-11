# EDT — TI: Soporte en Acción

**Empresa:** NovaTech Solutions  
**Responsable principal:** Brian Jesús Mendoza Márquez  
**Colaboradora:** Idai Vargas Galindo  
**Alcance:** MVP académico integrado y documentación de planeación.

## Propósito

Esta Estructura de Desglose del Trabajo (EDT) organiza el proyecto por entregables y paquetes de trabajo. El alcance del MVP considera el primer nivel del videojuego, los roles de jugador y administrador, y la integración propuesta entre Unity, Flutter, React PWA, API y MongoDB.

## Estructura jerárquica

```text
1.0 TI: Soporte en Acción
├── 1.1 Gestión y análisis
│   ├── 1.1.1 Alcance, objetivos y entregables
│   ├── 1.1.2 Requerimientos y roles de usuario
│   ├── 1.1.3 Plan de trabajo, Gantt y seguimiento
│   └── 1.1.4 Riesgos, criterios de aceptación y cambios
├── 1.2 Diseño de experiencia y contenido educativo
│   ├── 1.2.1 Historia, personajes y narrativa
│   ├── 1.2.2 Misiones, retos y recompensas
│   ├── 1.2.3 Niveles, escenarios y storyboard
│   └── 1.2.4 Diseño visual y guía de interfaces
├── 1.3 Videojuego educativo en Unity
│   ├── 1.3.1 Configuración del proyecto Unity
│   ├── 1.3.2 Movimiento, interacción y diálogo
│   ├── 1.3.3 Misión “El Primer Día”
│   ├── 1.3.4 Progreso, inventario y guardado
│   ├── 1.3.5 Interfaz, audio y accesibilidad básica
│   └── 1.3.6 Pruebas del nivel inicial
├── 1.4 Servicios compartidos y datos
│   ├── 1.4.1 Arquitectura y contratos de API
│   ├── 1.4.2 Modelos y datos en MongoDB
│   ├── 1.4.3 Autenticación y autorización
│   ├── 1.4.4 API de usuarios, misiones, guías y progreso
│   └── 1.4.5 Integración y validación de resultados
├── 1.5 Aplicación móvil en Flutter
│   ├── 1.5.1 Estructura, navegación y tema visual
│   ├── 1.5.2 Acceso y perfil de jugador
│   ├── 1.5.3 Misiones, guías y progreso
│   ├── 1.5.4 Consumo de API y manejo de estados
│   └── 1.5.5 Pruebas en Android
├── 1.6 PWA y administración en React
│   ├── 1.6.1 Estructura, rutas y diseño responsive
│   ├── 1.6.2 Acceso de jugador, progreso y guías
│   ├── 1.6.3 Panel administrativo inicial
│   ├── 1.6.4 Manifiesto, service worker y caché público
│   └── 1.6.5 Pruebas de navegador y PWA
├── 1.7 Infraestructura, calidad e integración
│   ├── 1.7.1 Docker y variables de entorno
│   ├── 1.7.2 Monitoreo propuesto con Prometheus y Grafana
│   ├── 1.7.3 Pruebas funcionales, integración y seguridad
│   ├── 1.7.4 Correcciones y estabilización
│   └── 1.7.5 Evidencias de entrega
└── 1.8 Documentación y cierre
    ├── 1.8.1 Manuales técnicos y de usuario
    ├── 1.8.2 Arquitectura, DevOps y diccionario de datos
    ├── 1.8.3 Costos unitarios y valoración comercial
    ├── 1.8.4 Presentación y demostración
    └── 1.8.5 Cierre del proyecto
```

## Diccionario de paquetes de trabajo

| Código | Paquete de trabajo | Entregable verificable |
| --- | --- | --- |
| 1.1 | Gestión y análisis | Alcance, requisitos, riesgos y seguimiento documentados. |
| 1.2 | Diseño de experiencia y contenido | Narrativa, misiones, niveles, storyboard y diseños de interfaz. |
| 1.3 | Videojuego educativo en Unity | Primer nivel jugable con interacción, misión, recompensa y guardado. |
| 1.4 | Servicios compartidos y datos | API propuesta, modelos MongoDB, autenticación y reglas de autorización. |
| 1.5 | Aplicación móvil en Flutter | Pantallas de acceso, misiones, guías, progreso y perfil conectables a la API. |
| 1.6 | PWA y administración en React | Experiencia de jugador, administración inicial y capacidades PWA. |
| 1.7 | Infraestructura, calidad e integración | Configuración propuesta, pruebas, correcciones y evidencias. |
| 1.8 | Documentación y cierre | Manuales, costos, presentación y documento de cierre. |

## Límites del MVP

- El nivel inicial es **El Primer Día**; los niveles de hardware, redes y contenido adicional quedan como crecimiento posterior.
- El rol docente y la gestión institucional se consideran ampliaciones posteriores al MVP.
- Docker, Prometheus, Grafana, Keycloak y los servicios comerciales se documentan como propuestas hasta que se implementen y comprueben.
- La EDT desglosa el trabajo planificado; no certifica que cada paquete esté implementado o terminado.
