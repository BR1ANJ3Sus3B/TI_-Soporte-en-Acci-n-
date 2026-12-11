# API para la PWA

Servicio independiente que ofrece acceso de lectura al catálogo público de la API del videojuego. No administra usuarios ni roles y no da acceso a rutas privadas.

Con la API del videojuego activa en el puerto 3000:

```powershell
npm run api:pwa
```

La API de la PWA escucha en `http://localhost:3001`. Configura `VITE_API_BASE_URL=http://localhost:3001` en `.env.local` y reinicia Vite. Para otro servidor, configura `GAME_API_ORIGIN` con el origen de la API del videojuego y `PWA_CORS_ORIGINS` con los orígenes exactos de la PWA, separados por comas. `PORT` lo proporciona el proveedor de hosting.

Las cuentas y roles requieren integrar un proveedor de identidad elegido por el propietario y verificar sus credenciales y permisos en el servidor. No se permite seleccionar un rol administrativo desde el navegador.
