import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './tests/browser',
  fullyParallel: false,
  workers: 1,
  timeout: 30000,
  use: { baseURL: 'http://127.0.0.1:4183', channel: process.env.PLAYWRIGHT_BROWSER_CHANNEL || 'chromium', headless: true, trace: 'retain-on-failure' },
  webServer: [
    { command: 'node tests/mock-services.mjs', url: 'http://127.0.0.1:4199/test/stats', reuseExistingServer: false },
    { command: 'node tests/browser-server.mjs', url: 'http://127.0.0.1:4183', reuseExistingServer: false, timeout: 120000 },
  ],
});
