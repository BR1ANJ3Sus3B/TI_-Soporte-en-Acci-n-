# Sistema de diseño · TI: Soporte en Acción

Esta PWA traslada la guía visual de Figma a React. No modifica ni sincroniza el archivo Figma.

## Identidad y tokens

El imagotipo provisional `TI` representa soporte técnico y conexiones. `BrandLogo`, `BrandSymbol` y `AppIcon` admiten uso compacto y se muestran sobre fondo oscuro; los SVG instalables conservan la misma paleta. Los sprites oficiales, cuando estén disponibles, sustituyen únicamente los placeholders pixel art.

| Token | HEX | RGB | Uso |
|---|---|---|---|
| Fondo | `#101C34` | 16, 28, 52 | `--color-background` |
| Superficie | `#0B1324` | 11, 19, 36 | `--color-surface` |
| Elevada | `#1F2937` | 31, 41, 55 | `--color-surface-elevated` |
| Acción | `#4AE4EC` | 74, 228, 236 | `--color-primary-action` |
| Acento | `#9A7CFF` | 154, 124, 255 | `--color-accent` |
| Éxito | `#41DEA7` | 65, 222, 167 | `--color-success` |
| Advertencia | `#FFB45B` | 255, 180, 91 | `--color-warning` |
| Error | `#EF4444` | 239, 68, 68 | `--color-error` |
| Texto | `#F3F7FF` | 243, 247, 255 | `--color-text-primary` |
| Texto secundario | `#A9B7CC` | 169, 183, 204 | `--color-text-secondary` |
| Borde | `#34445F` | 52, 68, 95 | `--color-border` |

Los aliases heredados (`--surface`, `--accent`, etc.) se mantienen para migración incremental, pero resuelven a los tokens Figma.

## Tipografía, iconos y espaciado

Las rutas activas usan fuentes del sistema para disponer de tipografía desde el primer inicio sin conexión, y una familia monoespaciada local para etiquetas. Las referencias históricas de Figma conservan sus estilos de demostración en `src/styles/`. Lucide React proporciona los iconos funcionales. La navegación se adapta a móvil y respeta `prefers-reduced-motion` y colores forzados.

## Componentes

- Botones cyan con texto oscuro, foco visible y estado deshabilitado.
- `Card`, `ProgressBar`, `StatusBadge`, `AlertMessage`, `EmptyState`, `LoadingState`, `ErrorState`, `AchievementBadge` y `ConnectionStatus` expresan estado con icono, texto y color.
- `Input` incorpora etiqueta visible, obligatorio, foco, error y `aria-describedby`; los flujos que requieren servidor se presentan como demostración o solo lectura.
- Las tarjetas, filtros y encabezados se adaptan a una columna; en móvil hay navegación inferior para Inicio, Misiones, Logros y Perfil, y menú para el resto.

## Accesibilidad y pixel art

El texto principal, controles y estados se usan sobre superficies oscuras con contraste AA; los elementos interactivos tienen `:focus-visible`, etiquetas y semántica. Se respeta `prefers-reduced-motion`. `.pixel-art` usa `image-rendering: pixelated`, solo en avatares, sprites y narrativa, nunca como sustitución de iconos funcionales.

## Frames de Figma → React

| Frame | Implementación |
|---|---|
| Dashboard estudiante | `DashboardPage`, `WelcomeBanner`, `SummaryCards`, `NextMission` |
| Catálogo de misiones | `MissionsPage`, filtros y `MissionDetailPage` |
| Progreso | `ProgressPage`, `SkillProgress` |
| Logros | `AchievementsPage`, `AchievementBadge` |
| Perfil | `ProfilePage`, `BrandLogo`, `StatusBadge` |
| Paneles institucionales | Rutas `docente/*` y `admin/*`, `RolePanel` |

## Integraciones

Las rutas activas están en `src/App.tsx` y consultan la API mediante `src/catalog.ts`. El contenido local de respaldo está en `src/domain.ts`; `demoData.ts` se conserva para los componentes históricos de demostración. La PWA y Flutter tienen clientes Keycloak separados. La instalación usa iconos PNG/SVG, actualización con confirmación y caché limitada a recursos estáticos y API pública. Ver `ARCHITECTURE.md` para los puntos de entrada actuales; la tabla de frames anterior describe los componentes históricos de Figma.
