import { expect, test } from '@playwright/test';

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

test('completes PKCE once, returns to the protected route and logs out', async ({ page, request }) => {
  await page.goto('/perfil');
  await expect(page).toHaveURL(/\/login\?returnTo=/);
  await page.getByRole('button', { name: 'Continuar con Keycloak' }).click();
  await expect(page).toHaveURL(/\/perfil$/);
  await expect(page.getByRole('heading', { name: 'Perfil verificado' })).toBeVisible();
  await expect(page.getByText('250', { exact: true })).toBeVisible();
  const stats = await (await request.get('http://127.0.0.1:4199/test/stats')).json();
  expect(stats.exchanges.length).toBeGreaterThan(0);
  expect(stats.exchanges.every((count) => count === 1)).toBe(true);
  expect(await page.evaluate(() => localStorage.getItem('ti-soporte-session'))).toBeNull();
  await expect(page.getByRole('link', { name: 'Monitoreo' })).toBeVisible();
  await page.getByRole('button', { name: 'Cerrar sesión' }).click();
  await expect(page).toHaveURL(/\/login$/);
  expect(await page.evaluate(() => sessionStorage.getItem('ti-soporte-session'))).toBeNull();
});

test('rejects callback state mismatch without creating a session', async ({ page }) => {
  await page.goto('/inicio');
  await page.evaluate(() => sessionStorage.setItem('ti-soporte-oidc-transaction', JSON.stringify({
    state: 'expected', verifier: 'a'.repeat(43), redirectUri: location.origin + '/auth/callback', returnTo: '/perfil', createdAt: Date.now(),
  })));
  await page.goto('/auth/callback?code=bad&state=different');
  await expect(page).toHaveURL(/\/login$/);
  await expect(page.getByRole('alert')).toContainText('no corresponde');
  expect(await page.evaluate(() => sessionStorage.getItem('ti-soporte-session'))).toBeNull();
});

test('expires a session during use and returns a private view to login', async ({ page }) => {
  await page.addInitScript(() => {
    if (location.pathname === '/perfil') {
      const claims = { sub: 'expiring', name: 'Temporal', exp: Date.now() / 1000 + 3, realm_access: { roles: ['jugador'] } };
      sessionStorage.setItem('ti-soporte-session', JSON.stringify({ accessToken: `header.${btoa(JSON.stringify(claims))}.fixture` }));
    }
  });
  await page.goto('/perfil');
  await expect(page.getByRole('heading', { name: 'Perfil verificado' })).toBeVisible();
  await expect(page).toHaveURL(/\/login\?returnTo=/, { timeout: 10000 });
  expect(await page.evaluate(() => sessionStorage.getItem('ti-soporte-session'))).toBeNull();
});

test('keeps public content offline and excludes account data from caches', async ({ page, context }) => {
  await page.goto('/misiones/remote-1');
  await expect(page.getByRole('heading', { name: 'Misión remota de prueba' })).toBeVisible();
  await page.evaluate(async () => { await navigator.serviceWorker.ready; });
  await page.reload();
  await expect(page.getByRole('heading', { name: 'Misión remota de prueba' })).toBeVisible();
  await page.goto('/perfil');
  await page.getByRole('button', { name: 'Continuar con Keycloak' }).click();
  await expect(page.getByRole('heading', { name: 'Perfil verificado' })).toBeVisible();
  const requests = await page.evaluate(async () => {
    const all = await Promise.all((await caches.keys()).map(async (key) => (await (await caches.open(key)).keys()).map((r) => ({ url: r.url, auth: r.headers.has('authorization') }))));
    return all.flat();
  });
  expect(requests.some((r) => r.url.includes('/api/v1/missions/remote-1'))).toBe(true);
  expect(requests.some((r) => r.auth || /\/api\/v1\/(profile|progress)/.test(r.url))).toBe(false);
  await page.getByRole('button', { name: 'Cerrar sesión' }).click();
  await expect(page).toHaveURL(/\/login$/);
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
