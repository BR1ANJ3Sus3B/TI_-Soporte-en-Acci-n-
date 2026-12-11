# Documentación

Este es el punto de entrada único de la documentación de **TI: Soporte en
Acción**. Distingue la documentación operativa del software de los entregables
académicos e históricos para que no se interpreten propuestas como funciones
ya implementadas.

## Consulta rápida

| Si necesitas... | Consulta |
| --- | --- |
| Entender los componentes y sus límites | [Arquitectura actual](arquitectura/README.md) |
| Ejecutar, configurar o probar un componente | [Guía de desarrollo](desarrollo/README.md) |
| Consumir la API REST | [README de la API](../api/README.md) y [OpenAPI](../api/openapi.yaml) |
| Configurar autenticación móvil | [Guía de Keycloak para Flutter](../movil/KEYCLOAK.md) |
| Consultar el modelo persistido | [Base de datos](../database/README.md) |
| Desplegar u observar los servicios | [DevOps](devops/README.md) y [Render](../api/RENDER_DEPLOYMENT.md) |
| Consultar requisitos, alcance y diseño | [Documento de proyecto](proyecto/README.md) |
| Revisar entregables de clase | [Práctica 04](practica04/README.md), [Práctica 07](practica07-navegacion-flutter/README.md) |

## Componentes implementados

| Componente | Ubicación | Documento principal |
| --- | --- | --- |
| API REST | `api/` | [API](../api/README.md) |
| Aplicación móvil | `movil/` | [Flutter](../movil/README.md) |
| PWA | `pwa/` | [PWA](../pwa/README.md) |
| Persistencia | `database/` | [MongoDB](../database/README.md) |
| Infraestructura | `infra/`, `Docker/` | [DevOps](devops/README.md) |

El videojuego Unity se describe en el documento de proyecto. Su carpeta no está
presente en este worktree, por lo que este repositorio no permite verificar su
estado de compilación ni su integración con la API.



## Sitio publicado y prácticas interactivas

La documentación HTML está publicada en **GitHub Pages**. Estos enlaces permiten abrir los entregables directamente en el navegador:

| Entregable | Enlace público |
| --- | --- |
| Portada de documentación | [Abrir el sitio](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/) |
| Diccionario de datos interactivo | [Consultar colecciones y campos](diccionario-datos/index.html) |
| Práctica 04: Business Model Canvas | [Explorar el Canvas actualizado](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica04/business-model-canvas/) |
| Análisis de ingresos del proyecto | [Consultar fuentes de ingresos, costos y punto de equilibrio](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica04/business-model-canvas/#analisis-ingresos) |
| Práctica 07: galería de pantallas móviles | [Ver diseños a color y sketches](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/) |
| Prototipo visual móvil | [Recorrer las pantallas](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/mockups-color/) |
| Diagrama de navegación interactivo | [Explorar roles y recorridos](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/prototipo/) |
| Galería de bocetos a lápiz | [Ver los sketches originales](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/galeria_sketches_lapiz.html) |
| Canvas de la carpeta original | [Consultar la versión original](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/business-model-canvas/) |

Los prototipos son entregables de diseño; no acreditan funciones de producción. El análisis de ingresos contiene propuestas y cifras hipotéticas por validar. El sitio se actualiza al subir cambios a `docs/` en la rama `docs/documentacion`.
## Documentación general

El contenido completo del proyecto (objetivos, roles, arquitectura, requerimientos RF-01 a RF-26 y RNF-01 a RNF-14, diseño del videojuego, personajes, niveles, storyboard, Canvas, monetización y bocetos de la PWA y de la aplicación móvil) se encuentra en:

- [Documento completo del proyecto](proyecto/README.md)
- [Costos unitarios, presupuesto y valoración comercial](costos-unitarios/README.md)
- [Cobertura documental](proyecto/COBERTURA_DOCUMENTAL.md)
- [Inventario de imágenes](inventario-imagenes.json)
- [Documentación DevOps](devops/README.md)

Las imágenes del proyecto están en [`docs/imagenes/`](imagenes/).

## Organización

```
docs/
├── README.md               # Este documento
├── arquitectura/           # Arquitectura verificada del worktree
├── desarrollo/             # Arranque, configuración y validación
├── proyecto/               # Visión general y alcance del proyecto
├── costos-unitarios/        # Presupuesto, costos e hipótesis de valoración comercial
├── requerimientos/         # Requerimientos funcionales y no funcionales
├── historias-de-usuario/   # Historias de usuario
├── arquitectura/           # Arquitectura del sistema
├── diseno/
│   ├── bocetos-movil/      # Bocetos de la aplicación móvil
│   ├── bocetos-web/        # Bocetos de la aplicación web
│   ├── paleta-de-colores/  # Paleta de colores
│   └── personajes/         # Diseño de personajes
├── pruebas/                # Planes y resultados de pruebas
├── manuales/               # Manuales de usuario y de desarrollo
├── devops/                 # Documentación DevOps (CI/CD, entornos, SLA, métricas y configuración)
│   └── diagramas/          # Diagramas de arquitectura, pipeline y monitoreo
└── imagenes/               # Imágenes referenciadas por el documento del proyecto
```

## Secciones y estado

| Sección | Estado | Contenido |
| --- | --- | --- |
| `proyecto/` | Completa | Documento íntegro del proyecto y cobertura documental. |
| `devops/` | Completa | [Documentación DevOps](devops/README.md): justificación CI/CD, entornos, SLA, métricas y parámetros de configuración, con diagramas (`devops/diagramas/`). |
| `requerimientos/` | Pendiente | RF-01 a RF-26 y RNF-01 a RNF-14 ya redactados en `proyecto/README.md`; se desglosarán aquí si se requiere. |
| `historias-de-usuario/` | Pendiente | Historias de usuario. |
| `arquitectura/` | Pendiente | Componentes, diagramas y decisiones técnicas. |
| `diseno/bocetos-movil/` | Pendiente | Bocetos de la aplicación móvil (actualmente en `proyecto/README.md` e `imagenes/`). |
| `diseno/bocetos-web/` | Pendiente | Bocetos de la PWA (actualmente en `proyecto/README.md` e `imagenes/`). |
| `diseno/paleta-de-colores/` | Pendiente | Paleta acordada para Flutter y React (listada en `proyecto/README.md`). |
| `diseno/personajes/` | Pendiente | Diseño de personajes (hojas de sprite en `imagenes/`). |
| `pruebas/` | Pendiente | Estrategia y evidencia de pruebas. |
| `manuales/` | Pendiente | Guías de uso y de desarrollo. |

## Estado actual

La organización inicial, el contenido completo del proyecto y las imágenes ya están integrados. La sección `devops/` reúne la documentación de DevOps. Para conocer el estado comprobable de los componentes, consulta la [arquitectura actual](arquitectura/README.md) y los README situados junto a cada componente. Las secciones de diseño marcadas como "Pendiente" permanecen como una propuesta o una referencia al documento de proyecto; no son indicación de que la funcionalidad esté ausente.

## Convenciones de mantenimiento

- Cada componente mantiene su README junto al código como fuente operativa.
- Los documentos bajo `practica*`, `business-model-canvas` y `gantt-git` son
  entregables: preservan su contexto y fecha; no son una especificación runtime.
- Antes de cambiar una ruta o un DTO de la API, actualiza `api/openapi.yaml` y
  los clientes afectados.
- No documentes secretos, tokens, correos reales ni respaldos de base de datos.
