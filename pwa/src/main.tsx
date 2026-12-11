import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { registerSW } from 'virtual:pwa-register';
import { App } from './App';
import { AuthProvider } from './auth';
import { ErrorBoundary } from './error-boundary';
import { PushListener } from './push';
import './styles.css';

const updateServiceWorker = registerSW({
  onNeedRefresh() {
    // Do not reload while someone is entering account information.
    const editing = Array.from(document.querySelectorAll('input, textarea')).some((field) =>
      (field instanceof HTMLInputElement || field instanceof HTMLTextAreaElement) && field.value.length > 0,
    );
    if (document.visibilityState === 'hidden' || !editing) void updateServiceWorker(true);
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
createRoot(document.getElementById('root')!).render(<StrictMode><ErrorBoundary><BrowserRouter><AuthProvider><PushListener /><App /></AuthProvider></BrowserRouter></ErrorBoundary></StrictMode>);
