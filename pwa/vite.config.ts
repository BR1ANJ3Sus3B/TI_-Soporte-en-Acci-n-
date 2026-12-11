import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import { VitePWA } from 'vite-plugin-pwa';

export default defineConfig({
  plugins: [react(), VitePWA({
    strategies: 'injectManifest',
    srcDir: 'src',
    filename: 'sw.ts',
    pwaAssets: { disabled: true },
    registerType: 'prompt',
    includeAssets: ['icons/*.svg', 'icons/*.png'],
    manifest: {
      name: 'TI: Soporte en Acción', short_name: 'TI Soporte',
      description: 'Plataforma educativa de soporte TI de NovaTech Solutions.',
      id: '/', scope: '/', start_url: '/', display: 'standalone', theme_color: '#06132A', background_color: '#06132A', lang: 'es',
      icons: [
        { src: '/icons/icon-192.png', sizes: '192x192', type: 'image/png', purpose: 'any' },
        { src: '/icons/icon-512.png', sizes: '512x512', type: 'image/png', purpose: 'any' },
        { src: '/icons/maskable-512.png', sizes: '512x512', type: 'image/png', purpose: 'maskable' },
        { src: '/icons/icon.svg', sizes: 'any', type: 'image/svg+xml', purpose: 'any' }
      ]
    },
    injectManifest: {
      globPatterns: ['**/*.{js,css,html,svg,png,webp,ico,woff2}'],
    }
  })]
});
