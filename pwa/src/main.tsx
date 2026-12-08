import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { registerSW } from 'virtual:pwa-register';
import { App } from './App';
import { AuthProvider } from './auth';
import { ErrorBoundary } from './error-boundary';
import './styles.css';

const updateServiceWorker = registerSW({
  onNeedRefresh() {
    // Apply the update without interrupting a form or activity in the foreground.
    if (document.visibilityState === 'hidden') void updateServiceWorker(true);
    else {
      const applyWhenHidden = () => {
        if (document.visibilityState === 'hidden') {
          document.removeEventListener('visibilitychange', applyWhenHidden);
          void updateServiceWorker(true);
        }
      };
      document.addEventListener('visibilitychange', applyWhenHidden);
    }
  },
  onRegisterError(error) { console.error('No se pudo activar el modo sin conexión.', error); },
});
createRoot(document.getElementById('root')!).render(<StrictMode><ErrorBoundary><BrowserRouter><AuthProvider><App /></AuthProvider></BrowserRouter></ErrorBoundary></StrictMode>);
