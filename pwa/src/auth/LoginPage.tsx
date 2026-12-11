import { Link } from 'react-router-dom';
import { LoginScreen, RecoveryScreen } from '../onboarding';

// Legacy imports resolve to the same web access flow as the active routes.
export { LoginScreen as LoginPage, RecoveryScreen as PasswordRecoveryPage };
export function RegistrationPage() { return <LoginScreen />; }
export function AccessDeniedPage() {
  return <main className="public-shell"><h1>Acceso restringido</h1><p>Esta sección requiere una sesión y permisos válidos.</p><Link to="/inicio">Volver al inicio</Link></main>;
}
