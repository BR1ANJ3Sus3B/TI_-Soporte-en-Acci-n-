import { useEffect, useState, type FormEvent, type ReactNode } from 'react';
import { ArrowLeft, Building2, ChevronRight, CircleAlert, CircleCheck, CloudOff, KeyRound, LockKeyhole, Mail, Network, ShieldCheck, UsersRound } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from './auth';
import { restoreGuest } from './lib';
import { firebaseConfigured } from './firebase-auth';

function PublicShell({ children }: { children: ReactNode }) { return <main className="public-shell"><Link className="brand" to="/login"><span className="brand-mark"><Network /></span><span>TI: <b>Soporte</b><small>EN ACCIÓN · NOVATECH</small></span></Link>{children}</main>; }
function Alert({ children, tone = 'info' }: { children: ReactNode; tone?: 'info' | 'error' | 'success' }) { return <p className={`public-alert ${tone}`} role={tone === 'error' ? 'alert' : 'status'}>{tone === 'error' ? <CircleAlert /> : tone === 'success' ? <CircleCheck /> : <ShieldCheck />}{children}</p>; }
function Back() { return <Link className="back-link" to="/login"><ArrowLeft size={17} /> Volver al inicio de sesión</Link>; }

export function SplashScreen() { const navigate = useNavigate(); useEffect(() => { const timeout = window.setTimeout(() => navigate('/cargando', { replace: true }), matchMedia('(prefers-reduced-motion: reduce)').matches ? 0 : 520); return () => clearTimeout(timeout); }, [navigate]); return <PublicShell><section className="splash-screen" aria-label="Iniciando TI: Soporte en Acción"><div className="splash-mark"><Network size={42} /></div><p className="eyebrow">NOVATECH SOLUTIONS</p><h1>TI: Soporte en Acción</h1><p>Entorno educativo de soporte TI</p></section></PublicShell>; }

export function LoadingScreen() {
  const navigate = useNavigate();
  const { ready, user } = useAuth();
  useEffect(() => {
    if (!ready) return;
    let active = true;
    void restoreGuest().then(() => { if (active) navigate(user ? '/inicio' : '/login', { replace: true }); });
    return () => { active = false; };
  }, [ready, user, navigate]);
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
export function LoginScreen() {
  return <PublicShell><section className="login-layout"><div><p className="eyebrow">BIENVENIDO A NOVATECH</p><h1>Aprende soporte TI <em>en acción.</em></h1><p className="lead">Explora misiones y practica tus habilidades de soporte técnico.</p><div className="feature-list"><span><ShieldCheck /> Accede con tu cuenta</span><span><CloudOff /> Contenido público sin conexión</span></div></div><section className="public-card login-card"><h2>Iniciar sesión</h2><p>Ingresa con tu correo y contraseña.</p><AccountForm register={false} /><Link className="button ghost" to="/inicio">Continuar como invitado <ChevronRight size={17} /></Link><div className="text-actions"><Link to="/registro">Crear cuenta</Link><Link to="/recuperar-cuenta">Recuperar cuenta</Link></div></section></section></PublicShell>;
}
export function RegistrationScreen() { return <PublicShell><section className="public-card form-card"><Back /><UsersRound className="page-icon" /><p className="eyebrow">ÚNETE A NOVATECH</p><h1>Crear cuenta</h1><p>Regístrate con tu correo y una contraseña para acceder a tu cuenta.</p><AccountForm register /></section></PublicShell>; }

export function RecoveryScreen() { return <PublicShell><section className="public-card form-card"><Back /><Mail className="page-icon" /><p className="eyebrow">CUENTA NOVATECH</p><h1>Recuperar cuenta</h1><p>La recuperación de contraseña estará disponible cuando se configure el servicio de cuentas.</p><Alert>Esta pantalla todavía no envía correos de recuperación.</Alert><div className="actions"><Link className="button ghost" to="/desbloquear-cuenta">Código de desbloqueo</Link><Link className="button ghost" to="/cuenta-bloqueada">Cuenta bloqueada</Link></div></section></PublicShell>; }

export function LockedAccountScreen() { return <PublicShell><section className="public-card form-card"><Back /><LockKeyhole className="page-icon" /><p className="eyebrow">ACCESO PROTEGIDO</p><h1>Cuenta bloqueada</h1><p>Si no puedes acceder a tu cuenta, solicita ayuda al responsable de la plataforma.</p><Alert>El estado real de una cuenta solo podrá verificarse cuando el servicio de acceso esté configurado.</Alert><Link className="button ghost" to="/recuperar-cuenta">Opciones de recuperación</Link></section></PublicShell>; }

export function UnlockCodeScreen() { return <PublicShell><section className="public-card form-card"><Back /><KeyRound className="page-icon" /><p className="eyebrow">VERIFICACIÓN</p><h1>Código de desbloqueo</h1><p>La validación de códigos estará disponible cuando exista un servicio de recuperación configurado.</p><Alert>Esta pantalla todavía no verifica códigos ni desbloquea cuentas.</Alert><Link className="button ghost" to="/recuperar-cuenta">Ver recuperación</Link></section></PublicShell>; }

const technologies = ['React', 'TypeScript', 'Vite', 'React Router', 'API REST', 'IndexedDB', 'Service Worker'];
export function AboutSoftwareScreen() { return <PublicShell><section className="info-page"><Back /><p className="eyebrow">SOBRE EL SOFTWARE</p><h1>TI: Soporte en Acción</h1><p className="lead">Plataforma educativa para practicar diagnóstico, seguridad y operación responsable en soporte TI.</p><div className="info-grid"><article className="public-card"><h2>Funcionalidades</h2><ul><li>Catálogo de misiones y ruta de aprendizaje.</li><li>Progreso local identificable como invitado.</li><li>Instalación PWA y contenido público en caché.</li><li>Consulta pública de la API REST.</li></ul></article><article className="public-card"><h2>Arquitectura</h2><p>El navegador consume contenido público y una API autorizada; MongoDB permanece detrás del backend. Las credenciales no se almacenan en el cliente.</p></article><article className="public-card"><h2>Tecnologías</h2><div className="chips">{technologies.map((item) => <span key={item}>{item}</span>)}</div></article><article className="public-card"><h2>Privacidad y soporte</h2><p>Las preferencias y el avance de invitado se almacenan en este dispositivo. Versión de la PWA: <b>1.0.0</b>.</p><Link to="/sobre-equipo">Conocer el proyecto y equipo</Link></article></div></section></PublicShell>; }

export function AboutTeamScreen() { return <PublicShell><section className="info-page"><Back /><p className="eyebrow">NOVATECH SOLUTIONS</p><h1>Sobre el equipo y el proyecto</h1><p className="lead">TI: Soporte en Acción combina un videojuego educativo y aplicaciones cliente para apoyar el aprendizaje de prácticas de soporte tecnológico.</p><div className="info-grid"><article className="public-card"><Building2 className="page-icon" /><h2>NovaTech Solutions</h2><p>Identidad institucional utilizada por el proyecto para presentar una experiencia de aprendizaje profesional y segura.</p></article><article className="public-card"><UsersRound className="page-icon" /><h2>Desarrollo</h2><p>El repositorio integra aplicaciones web y móvil, API, persistencia, monitoreo y videojuego educativo. No se publican nombres personales ni fotografías no autorizadas.</p></article><article className="public-card"><h2>Módulos principales</h2><p>Misiones, guías, progreso, logros, perfil, administración autorizada y videojuego educativo.</p></article><article className="public-card"><h2>Créditos</h2><p>Los créditos y recursos se mantienen en la documentación y licencias incluidas con el repositorio.</p><Link to="/sobre-software">Ver información técnica</Link></article></div></section></PublicShell>; }
