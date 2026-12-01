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
    if (confirm('Hay una actualización disponible. ¿Actualizar ahora?')) void updateServiceWorker(true);
  },
  onRegisterError(error) { console.error('No se pudo activar el modo sin conexión.', error); },
});
createRoot(document.getElementById('root')!).render(<StrictMode><ErrorBoundary><BrowserRouter><AuthProvider><App /></AuthProvider></BrowserRouter></ErrorBoundary></StrictMode>);
