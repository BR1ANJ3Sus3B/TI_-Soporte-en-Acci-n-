# Diccionario de datos interactivo

Explorador de modelos Mongoose de la API móvil y metadatos PostgreSQL de Keycloak. Permite buscar por colección, tabla o campo y seleccionar una entrada para ver su detalle. MongoDB incluye reglas e índices, relaciones lógicas, un documento ficticio y rutas relacionadas; PostgreSQL incluye columnas, nulabilidad y claves declaradas. No contiene registros reales de usuarios.

## Alcance y procedencia

El archivo `datos.json` es una instantánea generada desde `api/src/models` de la rama `feature/mobile-flutter`, referencia `c547a7a0`. Incluye los subdocumentos y campos automáticos del esquema. No describe Firestore, Firebase Authentication ni otras API; los servicios pueden aplicar validaciones adicionales a las del modelo.

`contenido.js` contiene ejemplos ficticios y resúmenes redactados a partir de `api/src/routes/api.js` y los modelos de la misma referencia. Revisa manualmente ambos archivos al actualizar el código. Las relaciones por códigos y por `subject` son lógicas y no implican claves foráneas impuestas por MongoDB. Los ejemplos no son documentos extraídos de la base.

`postgres-columnas.json` y `postgres-claves.json` son instantáneas de metadatos consultados el 9 de diciembre de 2026 en el esquema `public` de la base PostgreSQL de Keycloak alojada en Neon. Se consultaron únicamente nombres, tipos, longitudes, nulabilidad y restricciones primaria, foránea y única mediante `information_schema.columns` y `pg_constraint`; no se consultaron registros, credenciales, valores predeterminados, restricciones CHECK ni índices que no correspondan a esas claves. No se debe asumir que documentan Firebase ni que describen los datos de la API móvil. Keycloak administra su propio esquema y puede modificarlo al actualizarse.

Para actualizarlo, instala las dependencias de la API móvil y ejecuta desde la raíz de este checkout:

```powershell
node docs/diccionario-datos/generar.mjs worktrees/mobile-flutter/api <commit-revisado>
```

La ruta del directorio `api` puede cambiar según el checkout. El generador importa los esquemas locales y no se conecta a la base de datos. Revisa las descripciones y la referencia antes de publicar la nueva instantánea.

## Abrir localmente

```powershell
python -m http.server 8000 --directory docs
```

Abre `http://localhost:8000/diccionario-datos/`. En GitHub Pages funcionará bajo la misma ruta cuando se publique la rama y el directorio `docs/` correspondientes.
