# Publicación en GitHub Pages

El sitio estático se encuentra en `docs/`. La portada `index.html` funciona como un portal y enlaza los entregables interactivos mediante rutas relativas. No redirige automáticamente a una práctica específica. El archivo `.nojekyll` permite servir los recursos sin procesarlos con Jekyll.

## Activación

El repositorio incluye el flujo `.github/workflows/deploy-pages.yml`, que publica automáticamente el contenido de `docs/` cuando hay cambios en `main` o `docs/documentacion`.

Después de subir este cambio a GitHub:

1. Abre **Settings → Pages** del repositorio.
2. En **Build and deployment → Source**, selecciona **GitHub Actions** una única vez.
3. Ve a **Actions** y ejecuta o espera el flujo **Desplegar GitHub Pages**.

La URL del sitio aparecerá en el resumen del flujo al terminar. No selecciones una carpeta ni una rama en Pages: el flujo siempre publica `docs/`.

## Direcciones previstas

Estos enlaces estarán disponibles cuando GitHub Pages termine el despliegue:

- [Portada](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/)
- [Práctica 04: Canvas](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica04/)
- [Práctica 07: galería](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/)
- [Prototipo visual móvil](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/mockups-color/)
- [Diagrama interactivo](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/prototipo/)
- [Navegación de sketches por rol](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/wireframes/navegacion.html)
- [20 wireframes](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/wireframes/)
- [Descarga ZIP de los 20 wireframes](https://br1anj3sus3b.github.io/TI_-Soporte-en-Acci-n-/practica07-navegacion-flutter/wireframes/wireframes-20.zip)

## Comprobaciones antes de publicar

Los enlaces del sitio son relativos para funcionar bajo el nombre del repositorio. Se incluyen los PNG, los scripts de navegación y el ZIP; no hay dependencias de un servidor de aplicaciones. Si la portada o una práctica muestra un error 404, confirma que el origen de Pages sea **GitHub Actions** y revisa la ejecución más reciente de **Desplegar GitHub Pages** en **Actions**.

Verificación de la entrega: `python docs/practica07-navegacion-flutter/scripts/verificar_entrega.py`. La comprobación de navegación en Edge se ejecuta con `node docs/practica07-navegacion-flutter/scripts/verificar_roles.cjs --navegacion`.

## Vista local

Desde la raíz del repositorio:

```powershell
python -m http.server 8000 --directory docs
```

Abre `http://localhost:8000`. No se requiere compilar Flutter ni iniciar la API para consultar estos entregables.

GitHub Pages publica el contenido de `docs/`; los documentos Markdown también pueden consultarse directamente en el repositorio.
