# Contratos de integración

La implementación de referencia está en `.integracion-servicios/api/src/routes/api.js`. Configurar `VITE_API_BASE_URL` y los paths de `.env.example` con la API desplegada.

| Recurso | Método/ruta | Acceso | Campos usados por la PWA |
| --- | --- | --- | --- |
| Misiones | GET `/api/v1/missions` y `/:code` | Público; personalizado con Bearer | `id`, `title`, `category`, `description`, `difficulty`, `duration`, `status`, `level`, `objectives[]`, `requirements[]` |
| Niveles | GET `/api/v1/levels` | Público; personalizado con Bearer | `id`, `title`, `description`, `order`, `unlocked`, `requiredMissionCodes[]` |
| Logros | GET `/api/v1/achievements` | Público; personalizado con Bearer | `id`, `title`, `description`, `xp`, `unlocked`, `date?`, `criteriaDescription` |
| Guías | GET `/api/v1/guides` y `/:code` | Público | `id`, `title`, `description`, `category`, `type`, `content?` |
| Perfil | GET `/api/v1/profile` | Bearer | `id`, `name`, `email`, `roles[]`, `level`, `xp`, `missionsCompleted`, `incidentsResolved` |
| Progreso | GET `/api/v1/progress` | Bearer | `level`, `xp`, `nextLevelXp`, `completedMissionIds[]`, `inProgressMissionIds[]`, `updatedAt` |
| Monitoreo | GET configurable | Bearer y administrador | Objeto JSON de indicadores permitidos. No hay ruta implementada en la API actual. |

Los estados de misión son `Disponible`, `En progreso`, `Completada` y, para contenido local, `Bloqueada`. La API no devuelve `content` de misión; la pantalla usa objetivos y una instrucción general. Las guías sí pueden devolver texto completo, renderizado como texto sin HTML arbitrario.

La API debe verificar firma, issuer, audience y expiración del token. Los roles pueden venir del realm o del cliente; el rol administrativo del backend es `administrador`. Enviar un token inválido al catálogo debe devolver 401, sin degradarse a la respuesta pública. Las respuestas autenticadas deben incluir `Cache-Control: private, no-store` y `Vary: Authorization`.

Las operaciones `/api/v1/attempts` y `/api/v1/admin/...` pertenecen al backend y al flujo de validación del juego. La PWA no convierte visitas locales en intentos, XP ni resultados oficiales. No envía recompensas arbitrarias.
