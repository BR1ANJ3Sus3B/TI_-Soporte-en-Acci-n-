import { expect, test } from '@playwright/test';

test('la portada presenta la historia, áreas y preguntas en móvil', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/');
  for (const name of ['Una nueva aventura comienza en NovaTech', 'Así se juega', 'Conoce las áreas', 'No trabajas solo', 'Preguntas frecuentes', 'Creado para aprender haciendo']) {
    await expect(page.getByRole('heading', { name })).toBeVisible();
  }
  await page.getByText('¿Qué puedo consultar sin conexión?').click();
  await expect(page.getByText(/Después de cargar la PWA con Internet/)).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
});

test('la portada permite abrir el dashboard y el inicio de sesión', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByRole('heading', { name: /héroe del soporte TI/ })).toBeVisible();
  await page.getByRole('link', { name: /Comenzar aventura/ }).click();
  await expect(page.getByRole('heading', { name: 'Tu centro de operaciones' })).toBeVisible();
  await page.getByRole('link', { name: 'Acceder' }).click();
  await expect(page.getByRole('heading', { name: 'Iniciar sesión' })).toBeVisible();
  await page.getByRole('link', { name: 'Volver a la portada' }).click();
  await expect(page.getByRole('heading', { name: /héroe del soporte TI/ })).toBeVisible();
  await page.goto('/splash');
  await expect(page).toHaveURL(/\/inicio$/);
});

test('el dashboard muestra la actividad local y permite abrir una misión', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/inicio');
  await expect(page.getByRole('heading', { name: 'Tu centro de operaciones' })).toBeVisible();
  await expect(page.getByText('En este dispositivo', { exact: true })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Actividad reciente' })).toBeVisible();
  await page.getByRole('link', { name: 'Explorar misión' }).click();
  await expect(page).toHaveURL(/\/misiones\//);
  await expect.poll(() => page.evaluate(() => JSON.parse(localStorage.getItem('ti-soporte-guest-progress') ?? '{}').viewed?.length ?? 0)).toBeGreaterThan(0);
  await page.goto('/inicio');
  await expect(page.getByText('Consultada en este dispositivo')).toBeVisible();
});

test('no solicita permisos de notificaciones sin configuración', async ({ page }) => {
  await page.goto('/ajustes');
  await expect(page.getByRole('heading', { name: 'Notificaciones' })).toBeVisible();
  await expect(page.getByRole('button', { name: 'Activar notificaciones' })).toBeDisabled();
  await expect(page.getByText('Disponible cuando se termine de configurar Firebase.')).toBeVisible();
});

test('la tienda muestra las cuatro categorías en móvil', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/tienda');
  await expect(page.getByRole('heading', { name: 'Hazlo a tu estilo' })).toBeVisible();
  for (const title of ['Personalización de Alex', 'Objetos decorativos', 'Contenido adicional', 'Anuncios opcionales']) {
    await expect(page.getByRole('heading', { name: title })).toBeVisible();
  }
  await expect(page.getByText('Inicia sesión para canjear artículos.', { exact: false })).toBeVisible();
  await expect(page.locator('.shop-hero img')).toBeVisible();
  const images = await page.locator('.product-art img').evaluateAll((items) => items.map((item) => item.getAttribute('src')));
  expect(new Set(images).size).toBe(8);
  await page.getByRole('button', { name: 'Objetos decorativos', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Planta de escritorio' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Chaqueta NovaTech' })).toHaveCount(0);
  const product = page.locator('.product-card').filter({ has: page.getByRole('heading', { name: 'Planta de escritorio' }) });
  await product.getByRole('button', { name: 'Ver detalles' }).click();
  await expect(product.getByText('Inicia sesión para consultar su disponibilidad.', { exact: false })).toBeVisible();
});

test('la cámara se solicita solo al pulsar y explica si se rechaza el permiso', async ({ page }) => {
  await page.addInitScript(() => {
    let calls = 0;
    Object.defineProperty(navigator, 'mediaDevices', { value: { getUserMedia: async () => { calls++; throw new Error('denied'); } }, configurable: true });
    Object.defineProperty(window, '__cameraCalls', { get: () => calls });
  });
  await page.goto('/taller');
  expect(await page.evaluate(() => window.__cameraCalls)).toBe(0);
  await page.getByRole('button', { name: 'Activar cámara' }).click();
  await expect(page.getByRole('alert')).toContainText('No se pudo abrir la cámara');
  expect(await page.evaluate(() => window.__cameraCalls)).toBe(1);
});

test('las vistas por rol no son seleccionables sin una cuenta verificada', async ({ page }) => {
  await page.goto('/roles/estudiante');
  await expect(page.getByRole('heading', { name: 'Acceso restringido' })).toBeVisible();
  await expect(page.getByRole('link', { name: 'Vistas por rol' })).toHaveCount(0);
  await page.goto('/monitoreo');
  await expect(page.getByRole('heading', { name: 'Acceso restringido' })).toBeVisible();
});

test('busca misiones y recupera el catálogo al limpiar filtros', async ({ page }) => {
  await page.goto('/misiones');
  const search = page.getByRole('searchbox', { name: 'Buscar por palabra clave' });
  await expect(page.getByText('Misión remota de prueba')).toBeVisible();
  await search.fill('sin resultados xyz');
  await expect(page.getByRole('heading', { name: 'No encontramos misiones' })).toBeVisible();
  await expect(page.getByRole('status')).toContainText('0 misiones encontradas');
  await page.getByRole('button', { name: 'Limpiar filtros' }).click();
  await expect(search).toHaveValue('');
  await expect(page.getByText('Misión remota de prueba')).toBeVisible();
});

test('opens a remote mission directly, persists visits and clears them durably', async ({ page }) => {
  await page.goto('/misiones/remote-1');
  await expect(page.getByRole('heading', { name: 'Misión remota de prueba' })).toBeVisible();
  await expect(page).toHaveURL(/\/misiones\/remote-1$/);
  await page.goto('/progreso');
  await expect(page.getByText('1 misiones', { exact: true })).toBeVisible();
  await page.reload();
  await expect(page.getByText('1 misiones', { exact: true })).toBeVisible();
  await page.goto('/ajustes');
  await page.getByRole('button', { name: 'Borrar actividad local' }).click();
  await expect(page.getByRole('status')).toContainText('cambio guardado');
  await page.goto('/progreso'); await page.reload();
  await expect(page.getByText('0 misiones', { exact: true })).toBeVisible();
});

test('crea una cuenta, conserva la sesión y protege las áreas restringidas', async ({ page }) => {
  await page.route('https://identitytoolkit.googleapis.com/**', async (route) => {
    expect(route.request().url()).toContain('accounts:signUp');
    const body = route.request().postDataJSON();
    expect(body.email).toBe('persona@example.com');
    await route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify({ idToken: 'test-token', localId: 'test-id', email: body.email, expiresIn: '3600' }) });
  });
  await page.goto('/registro');
  await page.getByLabel('Correo electrónico').fill('persona@example.com');
  await page.getByLabel('Contraseña').fill('clave123');
  await page.getByRole('button', { name: 'Crear cuenta' }).click();
  await expect(page.getByRole('heading', { name: 'persona@example.com' })).toBeVisible();
  await page.reload();
  await expect(page.getByRole('heading', { name: 'persona@example.com' })).toBeVisible();
  await page.goto('/monitoreo');
  await expect(page.getByRole('heading', { name: 'Acceso restringido' })).toBeVisible();
  await page.goto('/perfil');
  await page.getByRole('button', { name: 'Cerrar sesión' }).click();
  await expect(page.getByRole('heading', { name: 'Invitado' })).toBeVisible();
});

test('muestra los errores del registro', async ({ page }) => {
  await page.route('https://identitytoolkit.googleapis.com/**', route => route.fulfill({ status: 400, contentType: 'application/json', body: JSON.stringify({ error: { message: 'EMAIL_EXISTS' } }) }));
  await page.goto('/registro');
  await page.getByLabel('Correo electrónico').fill('persona@example.com');
  await page.getByLabel('Contraseña').fill('clave123');
  await page.getByRole('button', { name: 'Crear cuenta' }).click();
  await expect(page.getByRole('alert')).toContainText('Ya existe una cuenta');
});

test('keeps public content offline and excludes account data from caches', async ({ page, context }) => {
  await page.goto('/misiones/remote-1');
  await expect(page.getByRole('heading', { name: 'Misión remota de prueba' })).toBeVisible();
  await page.evaluate(async () => { await navigator.serviceWorker.ready; });
  await page.reload();
  await expect(page.getByRole('heading', { name: 'Misión remota de prueba' })).toBeVisible();
  const requests = await page.evaluate(async () => {
    const all = await Promise.all((await caches.keys()).map(async (key) => (await (await caches.open(key)).keys()).map((r) => ({ url: r.url, auth: r.headers.has('authorization') }))));
    return all.flat();
  });
  expect(requests.some((r) => r.url.includes('/api/v1/missions/remote-1'))).toBe(true);
  expect(requests.some((r) => r.auth || /\/api\/v1\/(profile|progress)/.test(r.url))).toBe(false);
  await context.setOffline(true);
  await page.goto('/misiones/remote-1');
  await expect(page.getByRole('heading', { name: 'Misión remota de prueba' })).toBeVisible();
});

test('mobile navigation has an accessible focus trap and Escape restores focus', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/inicio');
  const open = page.getByRole('button', { name: 'Abrir menú' });
  await open.click();
  await expect(open).toHaveAttribute('aria-expanded', 'true');
  await expect(page.getByRole('button', { name: 'Cerrar menú', exact: true })).toBeFocused();
  await page.keyboard.press('Shift+Tab');
  await expect(page.getByRole('link', { name: 'Ajustes', exact: true })).toBeFocused();
  await page.keyboard.press('Escape');
  await expect(open).toBeFocused();
  await expect(open).toHaveAttribute('aria-expanded', 'false');
});

test('las pantallas principales se adaptan al ancho móvil', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  for (const path of ['/login', '/registro', '/recuperar-cuenta', '/cuenta-bloqueada', '/desbloquear-cuenta', '/sobre-software', '/sobre-equipo', '/inicio', '/misiones', '/misiones/remote-1', '/mapa', '/progreso', '/logros', '/guias', '/perfil', '/ajustes', '/tienda', '/taller', '/ayuda']) {
    await page.goto(path);
    await expect(page.locator('h1').first()).toBeVisible();
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth + 1), `Desbordamiento en ${path}`).toBe(true);
  }
});

test('el detalle aprovecha el ancho disponible en escritorio', async ({ page }) => {
  await page.setViewportSize({ width: 1720, height: 900 });
  await page.goto('/misiones/remote-1');
  await expect(page.getByRole('heading', { name: 'Misión remota de prueba' })).toBeVisible();
  const widths = await page.evaluate(() => ({ content: document.querySelector('.page').getBoundingClientRect().width, available: document.querySelector('.app main').getBoundingClientRect().width }));
  expect(widths.content / widths.available).toBeGreaterThan(0.9);
});

test('solicita recuperación de contraseña sin revelar si existe la cuenta', async ({ page }) => {
  await page.route('https://identitytoolkit.googleapis.com/**', async route => {
    expect(route.request().url()).toContain('accounts:sendOobCode');
    expect(route.request().postDataJSON()).toMatchObject({ requestType: 'PASSWORD_RESET', email: 'persona@example.com' });
    await route.fulfill({ status: 400, contentType: 'application/json', body: JSON.stringify({ error: { message: 'EMAIL_NOT_FOUND' } }) });
  });
  await page.goto('/recuperar-cuenta');
  await page.getByLabel('Correo electrónico').fill('persona@example.com');
  await page.getByRole('button', { name: 'Enviar instrucciones' }).click();
  await expect(page.getByRole('status')).toContainText('Si existe una cuenta');
});

test('vuelve a consultar la API al recuperar la conexión', async ({ page }) => {
  let requests = 0;
  await page.route('**/api/v1/missions', async route => {
    requests++;
    if (requests === 1) await route.abort('failed');
    else await route.fulfill({ contentType: 'application/json', body: JSON.stringify([{ id: 'reconnected', title: 'Misión recuperada', description: 'Prueba', category: 'Redes', difficulty: 'Básica', duration: '10 min', status: 'Disponible', level: 1, objectives: [], requirements: [] }]) });
  });
  await page.goto('/misiones');
  await expect(page.getByRole('alert')).toContainText('No se pudo conectar con la API');
  await page.evaluate(() => window.dispatchEvent(new Event('online')));
  await expect(page.getByText('Misión recuperada')).toBeVisible();
});

test('ajustes reconoce cuando la PWA ya está instalada', async ({ page }) => {
  await page.addInitScript(() => {
    const original = window.matchMedia.bind(window);
    window.matchMedia = query => query === '(display-mode: standalone)' ? { matches: true, media: query, onchange: null, addListener() {}, removeListener() {}, addEventListener() {}, removeEventListener() {}, dispatchEvent() { return true; } } : original(query);
  });
  await page.goto('/ajustes');
  await expect(page.getByText('La aplicación está instalada en este dispositivo.')).toBeVisible();
});

test('consulta paquetes en OSV.dev y muestra resultados verificables', async ({ page }) => {
  await page.route('https://api.osv.dev/v1/query', async route => {
    expect(route.request().postDataJSON()).toEqual({ package: { name: 'lodash', ecosystem: 'npm' } });
    await route.fulfill({ contentType: 'application/json', body: JSON.stringify({ vulns: [{ id: 'GHSA-1234-5678-9012', summary: 'Aviso de prueba', modified: '2025-01-01T00:00:00Z' }] }) });
  });
  await page.goto('/seguridad');
  await page.getByLabel('Nombre del paquete').fill('lodash');
  await page.getByRole('button', { name: 'Revisar' }).click();
  await expect(page.getByText('Aviso de seguridad 1')).toBeVisible();
  await expect(page.getByRole('link', { name: 'Ver detalles' })).toHaveAttribute('href', 'https://osv.dev/vulnerability/GHSA-1234-5678-9012');
});

test('la consulta de seguridad explica si no hay conexión', async ({ page }) => {
  await page.route('https://api.osv.dev/v1/query', route => route.abort('failed'));
  await page.goto('/seguridad');
  await page.getByLabel('Nombre del paquete').fill('lodash');
  await page.getByRole('button', { name: 'Revisar' }).click();
  await expect(page.getByRole('alert')).toContainText('No se pudo conectar');
});

test('muestra insignias con su estado real y requisitos', async ({ page }) => {
  await page.route('**/api/v1/achievements', route => route.fulfill({ contentType: 'application/json', body: JSON.stringify([{ id: 'badge-1', title: 'Primer paso', description: 'Aprende soporte', criteriaDescription: 'Completar una misión', xp: 10, unlocked: false }]) }));
  await page.goto('/logros');
  await expect(page.getByRole('heading', { name: 'Mis insignias' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Primer paso' })).toBeVisible();
  await expect(page.getByText('○ Pendiente')).toBeVisible();
  await expect(page.getByText('Completar una misión')).toBeVisible();
});

test('muestra opciones sociales y oculta el acceso invitado en login', async ({ page }) => {
  await page.goto('/login');
  await expect(page.getByRole('button', { name: 'Continuar con Google' })).toBeEnabled();
  await expect(page.getByRole('button', { name: /GitHub/ })).toBeDisabled();
  await expect(page.getByRole('button', { name: /Facebook/ })).toHaveCount(0);
  await expect(page.getByRole('button', { name: /LinkedIn/ })).toBeDisabled();
  await expect(page.getByRole('link', { name: 'Continuar como invitado' })).toHaveCount(0);
  await page.goto('/registro');
  await expect(page.getByRole('button', { name: 'Continuar con Google' })).toBeVisible();
});

test('guarda visitas pendientes por cuenta y las envía al reconectarse', async ({ page }) => {
  await page.route('https://identitytoolkit.googleapis.com/**', route => route.fulfill({ contentType: 'application/json', body: JSON.stringify({ idToken: 'firebase-test-token', localId: 'user-1', email: 'persona@example.com', expiresIn: '3600' }) }));
  let attempts = 0;
  await page.route('https://firestore.googleapis.com/**', async route => {
    if (route.request().method() === 'PATCH') {
      attempts++;
      expect(route.request().headers().authorization).toBe('Bearer firebase-test-token');
      expect(route.request().url()).toContain('/users/user-1/views/remote-1');
      if (attempts === 1) return route.abort('failed');
      return route.fulfill({ contentType: 'application/json', body: '{}' });
    }
    return route.fulfill({ contentType: 'application/json', body: JSON.stringify({ documents: [] }) });
  });
  await page.goto('/registro');
  await page.getByLabel('Correo electrónico').fill('persona@example.com');
  await page.getByLabel('Contraseña').fill('clave123');
  await page.getByRole('button', { name: 'Crear cuenta' }).click();
  await expect.poll(() => page.evaluate(() => Boolean(sessionStorage.getItem('ti-soporte-firebase-session')))).toBe(true);
  await page.goto('/misiones/remote-1');
  await expect.poll(() => attempts).toBeGreaterThan(0);
  await expect.poll(() => page.evaluate(() => localStorage.getItem('ti-soporte-vistas-pendientes:user-1'))).toContain('remote-1');
  await expect.poll(() => page.evaluate(() => new Promise((resolve, reject) => {
    const open = indexedDB.open('ti-soporte-background-views');
    open.onerror = () => reject(open.error);
    open.onsuccess = () => {
      const db = open.result;
      const request = db.transaction('jobs').objectStore('jobs').get('user-1:remote-1');
      request.onsuccess = () => { db.close(); resolve(Boolean(request.result)); };
      request.onerror = () => reject(request.error);
    };
  }))).toBe(true);
  await page.evaluate(() => window.dispatchEvent(new Event('online')));
  await expect.poll(() => attempts).toBeGreaterThan(1);
  await expect.poll(() => page.evaluate(() => localStorage.getItem('ti-soporte-vistas-pendientes:user-1'))).toBe('[]');
});
