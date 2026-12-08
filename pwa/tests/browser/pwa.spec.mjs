import { expect, test } from '@playwright/test';

test('la tienda muestra las cuatro categorías en móvil', async ({ page }) => {
  await page.setViewportSize({ width: 390, height: 844 });
  await page.goto('/tienda');
  await expect(page.getByRole('heading', { name: 'Hazlo a tu estilo' })).toBeVisible();
  for (const title of ['Personalización de Alex', 'Objetos decorativos', 'Contenido adicional', 'Anuncios opcionales']) {
    await expect(page.getByRole('heading', { name: title })).toBeVisible();
  }
  await expect(page.getByText('Las categorías son una vista previa', { exact: false })).toBeVisible();
  await expect(page.locator('.shop-hero img')).toBeVisible();
  const images = await page.locator('.product-art img').evaluateAll((items) => items.map((item) => item.getAttribute('src')));
  expect(new Set(images).size).toBe(8);
  await page.getByRole('button', { name: 'Objetos decorativos', exact: true }).click();
  await expect(page.getByRole('heading', { name: 'Planta de escritorio' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Chaqueta NovaTech' })).toHaveCount(0);
  const product = page.locator('.product-card').filter({ has: page.getByRole('heading', { name: 'Planta de escritorio' }) });
  await product.getByRole('button', { name: 'Ver detalles' }).click();
  await expect(product.getByText('Aún no tiene precio', { exact: false })).toBeVisible();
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
  await expect(page.getByRole('heading', { name: 'Acceso pendiente' })).toBeVisible();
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
