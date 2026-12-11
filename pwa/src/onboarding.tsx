import { useEffect, useState, type FormEvent, type ReactNode } from 'react';
import { ArrowLeft, Building2, CircleAlert, CircleCheck, CloudOff, KeyRound, LockKeyhole, Mail, Network, ShieldCheck, UsersRound } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from './auth';
import { restoreGuest } from './lib';
import { firebaseConfigured, requestPasswordReset, socialEnabled, type SocialProvider } from './firebase-auth';

function PublicShell({ children }: { children: ReactNode }) { return <main className="public-shell"><Link className="brand" to="/" aria-label="Ir a la portada"><span className="brand-mark"><Network /></span><span>TI: <b>Soporte</b><small>EN ACCIÓN · NOVATECH</small></span></Link>{children}</main>; }
function Alert({ children, tone = 'info' }: { children: ReactNode; tone?: 'info' | 'error' | 'success' }) { return <p className={`public-alert ${tone}`} role={tone === 'error' ? 'alert' : 'status'}>{tone === 'error' ? <CircleAlert /> : tone === 'success' ? <CircleCheck /> : <ShieldCheck />}{children}</p>; }
function Back() { return <Link className="back-link" to="/login"><ArrowLeft size={17} /> Volver al inicio de sesión</Link>; }

export function SplashScreen() { const navigate = useNavigate(); useEffect(() => { const timeout = window.setTimeout(() => navigate('/cargando', { replace: true }), matchMedia('(prefers-reduced-motion: reduce)').matches ? 0 : 520); return () => clearTimeout(timeout); }, [navigate]); return <PublicShell><section className="splash-screen" aria-label="Iniciando TI: Soporte en Acción"><div className="splash-mark"><Network size={42} /></div><p className="eyebrow">NOVATECH SOLUTIONS</p><h1>TI: Soporte en Acción</h1><p>Entorno educativo de soporte TI</p></section></PublicShell>; }

export function LoadingScreen() {
  const navigate = useNavigate();
  const { ready } = useAuth();
  useEffect(() => {
    if (!ready) return;
    let active = true;
    void restoreGuest().then(() => { if (active) navigate('/inicio', { replace: true }); });
    return () => { active = false; };
  }, [ready, navigate]);
  return <PublicShell><section className="public-card loading-card"><div className="spinner" aria-hidden="true" /><h1>Preparando tu entorno</h1><p role="status">Comprobando sesión y actividad local…</p><Link className="button ghost" to="/inicio">Explorar contenido público</Link></section></PublicShell>;
}

function AccountForm({ register }: { register: boolean }) {
  const { signIn, signUp } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState(''); const [password, setPassword] = useState('');
  const [error, setError] = useState(''); const [busy, setBusy] = useState(false);
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); setError(''); setBusy(true);
    try { await (register ? signUp(email, password) : signIn(email, password)); navigate('/perfil', { replace: true }); }
    catch (failure) { setError(failure instanceof Error ? failure.message : 'No se pudo completar la solicitud.'); }
    finally { setBusy(false); }
  }
  return <><form className="account-form" onSubmit={(event) => void submit(event)}><label>Correo electrónico<input type="email" autoComplete="email" required value={email} onChange={(event) => setEmail(event.target.value)} /></label><label>Contraseña<input type="password" autoComplete={register ? 'new-password' : 'current-password'} minLength={6} required value={password} onChange={(event) => setPassword(event.target.value)} /></label>{register && <small>Usa al menos 6 caracteres.</small>}{error && <Alert tone="error">{error}</Alert>}{!firebaseConfigured && <Alert tone="error">Falta configurar Firebase en esta instalación.</Alert>}<button className="button" disabled={busy || !firebaseConfigured} type="submit">{busy ? 'Espera un momento…' : register ? 'Crear cuenta' : 'Iniciar sesión'}</button></form></>;
}
function SocialLogin() {
  const { signInSocial } = useAuth(); const navigate = useNavigate();
  const [busy, setBusy] = useState(false); const [error, setError] = useState('');
  async function social(provider: SocialProvider) {
    setBusy(true); setError('');
    try { await signInSocial(provider); navigate('/perfil', { replace: true }); }
    catch (failure) { setError(failure instanceof Error ? failure.message : 'No se pudo iniciar sesión.'); }
    finally { setBusy(false); }
  }
  return <div className="social-login">
    <div className="social-divider"><span>O continúa con</span></div>
    <div className="social-icon-row">
      <button type="button" className="social-icon-button" aria-label="Continuar con Google" title="Continuar con Google" disabled={busy} onClick={() => void social('google')}><svg viewBox="0 0 24 24" aria-hidden="true"><path fill="#4285F4" d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92a5.06 5.06 0 0 1-2.2 3.32v2.77h3.57c2.08-1.92 3.27-4.74 3.27-8.1z"/><path fill="#34A853" d="M12 23c2.97 0 5.46-.98 7.28-2.65l-3.57-2.77c-.99.66-2.25 1.06-3.71 1.06-2.87 0-5.3-1.94-6.17-4.54H2.15v2.84A11 11 0 0 0 12 23z"/><path fill="#FBBC05" d="M5.83 14.1A6.6 6.6 0 0 1 5.48 12c0-.73.13-1.44.35-2.1V7.06H2.15A11 11 0 0 0 1 12c0 1.78.42 3.47 1.15 4.94z"/><path fill="#EA4335" d="M12 5.36c1.62 0 3.06.56 4.21 1.64l3.15-3.15A10.58 10.58 0 0 0 12 1a11 11 0 0 0-9.85 6.06L5.83 9.9C6.7 7.3 9.13 5.36 12 5.36z"/></svg></button>
      <button type="button" className="social-icon-button" aria-label={socialEnabled.github ? "Continuar con GitHub" : "GitHub, pendiente de configuración"} title={socialEnabled.github ? "Continuar con GitHub" : "GitHub: pendiente de configuración"} disabled={busy || !socialEnabled.github} onClick={() => void social('github')}><svg viewBox="0 0 24 24" aria-hidden="true"><path fill="#24292f" d="M12 .9a11.1 11.1 0 0 0-3.51 21.63c.55.1.76-.24.76-.53v-2.06c-3.09.67-3.74-1.31-3.74-1.31-.51-1.29-1.24-1.63-1.24-1.63-1.01-.69.08-.68.08-.68 1.12.08 1.71 1.15 1.71 1.15.99 1.7 2.59 1.21 3.22.92.1-.72.39-1.21.7-1.49-2.47-.28-5.07-1.23-5.07-5.49 0-1.21.44-2.2 1.15-2.98-.12-.28-.5-1.41.11-2.94 0 0 .94-.3 3.05 1.14a10.6 10.6 0 0 1 5.56 0c2.12-1.44 3.05-1.14 3.05-1.14.61 1.53.23 2.66.11 2.94.72.78 1.15 1.77 1.15 2.98 0 4.27-2.6 5.21-5.08 5.48.4.35.76 1.02.76 2.06V22c0 .29.2.64.76.53A11.1 11.1 0 0 0 12 .9z"/></svg></button>
      <button type="button" className="social-icon-button" aria-label={socialEnabled.linkedin ? "Continuar con LinkedIn" : "LinkedIn, pendiente de configuración"} title={socialEnabled.linkedin ? "Continuar con LinkedIn" : "LinkedIn: pendiente de configuración"} disabled={busy || !socialEnabled.linkedin} onClick={() => void social('linkedin')}><svg viewBox="0 0 24 24" aria-hidden="true"><path fill="#0A66C2" d="M20.45 2H3.55C2.69 2 2 2.68 2 3.52v16.96c0 .84.69 1.52 1.55 1.52h16.9c.86 0 1.55-.68 1.55-1.52V3.52c0-.84-.69-1.52-1.55-1.52zM7.93 18.74H4.96V9.19h2.97zM6.44 7.89a1.72 1.72 0 1 1 0-3.44 1.72 1.72 0 0 1 0 3.44zm12.3 10.85h-2.96V14.1c0-1.11-.02-2.54-1.55-2.54-1.55 0-1.78 1.21-1.78 2.46v4.72H9.49V9.19h2.84v1.31h.04a3.12 3.12 0 0 1 2.81-1.54c3.01 0 3.56 1.98 3.56 4.55z"/></svg></button>
    </div>
    {error && <Alert tone="error">{error}</Alert>}
    {(!socialEnabled.github || !socialEnabled.linkedin) && <p>Algunos métodos de acceso están pendientes de configuración.</p>}
  </div>;
}
export function LoginScreen() {
  return <PublicShell><section className="login-layout"><div><Link className="back-link" to="/"><ArrowLeft size={17} /> Volver a la portada</Link><p className="eyebrow">BIENVENIDO A NOVATECH</p><h1>Tu aventura en soporte TI <em>comienza aquí.</em></h1><p className="lead">Explora misiones y practica tus habilidades de soporte técnico.</p><div className="feature-list"><span><ShieldCheck /> Accede con tu cuenta</span><span><CloudOff /> Contenido público sin conexión</span></div></div><section className="public-card login-card"><h2>Iniciar sesión</h2><p>Ingresa con tu correo y contraseña.</p><AccountForm register={false} /><SocialLogin /><div className="text-actions"><Link to="/registro">Crear cuenta</Link><Link to="/recuperar-cuenta">Recuperar cuenta</Link></div></section></section></PublicShell>;
}
export function RegistrationScreen() { return <PublicShell><section className="public-card form-card"><Back /><UsersRound className="page-icon" /><p className="eyebrow">ÚNETE A NOVATECH</p><h1>Crear cuenta</h1><p>Regístrate con tu correo y una contraseña para acceder a tu cuenta.</p><AccountForm register /><SocialLogin /></section></PublicShell>; }

export function RecoveryScreen() {
  const [email, setEmail] = useState(''); const [busy, setBusy] = useState(false);
  const [sent, setSent] = useState(false); const [error, setError] = useState('');
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); setError(''); setBusy(true);
    try { await requestPasswordReset(email); setSent(true); }
    catch (failure) { setError(failure instanceof Error ? failure.message : 'No se pudo procesar la solicitud.'); }
    finally { setBusy(false); }
  }
  return <PublicShell><section className="public-card form-card"><Back /><Mail className="page-icon" /><p className="eyebrow">CUENTA NOVATECH</p><h1>Recuperar cuenta</h1><p>Escribe el correo de tu cuenta y te enviaremos instrucciones para cambiar tu contraseña.</p>{sent ? <Alert tone="success">Si existe una cuenta con ese correo, recibirás las instrucciones. Revisa también la carpeta de correo no deseado.</Alert> : <form className="account-form" onSubmit={(event) => void submit(event)}><label>Correo electrónico<input type="email" autoComplete="email" required value={email} onChange={(event) => setEmail(event.target.value)} /></label>{error && <Alert tone="error">{error}</Alert>}{!firebaseConfigured && <Alert tone="error">Falta configurar Firebase en esta instalación.</Alert>}<button className="button" type="submit" disabled={busy || !firebaseConfigured}>{busy ? 'Enviando…' : 'Enviar instrucciones'}</button></form>}<div className="actions"><Link className="button ghost" to="/login">Volver al inicio de sesión</Link></div></section></PublicShell>;
}

export function LockedAccountScreen() { return <PublicShell><section className="public-card form-card"><Back /><LockKeyhole className="page-icon" /><p className="eyebrow">ACCESO PROTEGIDO</p><h1>Cuenta bloqueada</h1><p>Si no puedes acceder a tu cuenta, solicita ayuda al responsable de la plataforma.</p><Alert>El estado real de una cuenta solo podrá verificarse cuando el servicio de acceso esté configurado.</Alert><Link className="button ghost" to="/recuperar-cuenta">Opciones de recuperación</Link></section></PublicShell>; }

export function UnlockCodeScreen() { return <PublicShell><section className="public-card form-card"><Back /><KeyRound className="page-icon" /><p className="eyebrow">VERIFICACIÓN</p><h1>Código de desbloqueo</h1><p>La validación de códigos estará disponible cuando exista un servicio de recuperación configurado.</p><Alert>Esta pantalla todavía no verifica códigos ni desbloquea cuentas.</Alert><Link className="button ghost" to="/recuperar-cuenta">Ver recuperación</Link></section></PublicShell>; }

const technologies = ['React', 'TypeScript', 'Vite', 'React Router', 'API REST', 'IndexedDB', 'Service Worker'];
export function AboutSoftwareScreen() { return <PublicShell><section className="info-page"><Back /><p className="eyebrow">SOBRE EL SOFTWARE</p><h1>TI: Soporte en Acción</h1><p className="lead">Plataforma educativa para practicar diagnóstico, seguridad y operación responsable en soporte TI.</p><div className="info-grid"><article className="public-card"><h2>Funcionalidades</h2><ul><li>Catálogo de misiones y ruta de aprendizaje.</li><li>Progreso local identificable como invitado.</li><li>Instalación PWA y contenido público en caché.</li><li>Consulta pública de la API REST.</li></ul></article><article className="public-card"><h2>Arquitectura</h2><p>El navegador consume contenido público y una API autorizada; MongoDB permanece detrás del backend. Las credenciales no se almacenan en el cliente.</p></article><article className="public-card"><h2>Tecnologías</h2><div className="chips">{technologies.map((item) => <span key={item}>{item}</span>)}</div></article><article className="public-card"><h2>Privacidad y soporte</h2><p>Las preferencias y el avance de invitado se almacenan en este dispositivo. Versión de la PWA: <b>1.0.0</b>.</p><Link to="/sobre-equipo">Conocer el proyecto y equipo</Link></article></div></section></PublicShell>; }

export function AboutTeamScreen() { return <PublicShell><section className="info-page"><Back /><p className="eyebrow">NOVATECH SOLUTIONS</p><h1>Sobre el equipo y el proyecto</h1><p className="lead">TI: Soporte en Acción combina un videojuego educativo y aplicaciones cliente para apoyar el aprendizaje de prácticas de soporte tecnológico.</p><div className="info-grid"><article className="public-card"><Building2 className="page-icon" /><h2>NovaTech Solutions</h2><p>Identidad institucional utilizada por el proyecto para presentar una experiencia de aprendizaje profesional y segura.</p></article><article className="public-card"><UsersRound className="page-icon" /><h2>Desarrollo</h2><p>El repositorio integra aplicaciones web y móvil, API, persistencia, monitoreo y videojuego educativo. No se publican nombres personales ni fotografías no autorizadas.</p></article><article className="public-card"><h2>Módulos principales</h2><p>Misiones, guías, progreso, logros, perfil, administración autorizada y videojuego educativo.</p></article><article className="public-card"><h2>Créditos</h2><p>Los créditos y recursos se mantienen en la documentación y licencias incluidas con el repositorio.</p><Link to="/sobre-software">Ver información técnica</Link></article></div></section></PublicShell>; }
