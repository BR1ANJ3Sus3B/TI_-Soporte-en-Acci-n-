import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { createAppServer } from '../server.mjs';

const result = spawnSync(process.execPath, [fileURLToPath(new URL('../node_modules/vite/bin/vite.js', import.meta.url)), 'build'], {
  stdio: 'inherit',
  env: { ...process.env,
    VITE_API_BASE_URL: 'http://127.0.0.1:4199',
    VITE_API_MISSIONS_PATH: '/api/v1/missions', VITE_API_LEVELS_PATH: '/api/v1/levels',
    VITE_API_ACHIEVEMENTS_PATH: '/api/v1/achievements', VITE_API_GUIDES_PATH: '/api/v1/guides',
    VITE_API_PROFILE_PATH: '/api/v1/profile', VITE_API_PROGRESS_PATH: '/api/v1/progress',
    VITE_API_MONITORING_PATH: '',
    VITE_FIREBASE_API_KEY: 'test-public-key', VITE_FIREBASE_PROJECT_ID: 'test-project', VITE_FIREBASE_PROGRESS_ENABLED: 'true', VITE_FIREBASE_MESSAGING_SENDER_ID: '', VITE_FIREBASE_VAPID_KEY: '', VITE_AUTH_GITHUB_ENABLED: 'false', VITE_AUTH_FACEBOOK_ENABLED: 'false', VITE_AUTH_LINKEDIN_PROVIDER_ID: '',
  },
});
if (result.status !== 0) process.exit(result.status ?? 1);
createAppServer().listen(4183, '127.0.0.1');
