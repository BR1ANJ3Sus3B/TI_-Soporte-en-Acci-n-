import { useEffect, useMemo, useRef, useState, type ReactNode } from 'react';
import { NavLink, Navigate, Route, Routes, useLocation, useParams } from 'react-router-dom';
import { Award, BookOpen, CircleUserRound, CloudOff, Download, Gauge, Home, LogIn, Map, Menu, MonitorCog, Network, Settings as SettingsIcon, ShieldCheck, Target, X } from 'lucide-react';
import { useAuth } from './auth';
import { safeReturnTo } from './auth-core';
import { useAchievements, useGuides, useLevels, useMission, useMissions, useProfile, useProgress, useResource, type Guide } from './catalog';
import type { Mission } from './domain';
import { clearGuest, endpoint, markViewed, restoreGuest, useGuest } from './lib';
import { useInstall } from './install';
import { AboutSoftwareScreen, AboutTeamScreen, LoadingScreen, LockedAccountScreen, LoginScreen, RecoveryScreen, SplashScreen, UnlockCodeScreen } from './onboarding';

const nav = [['/inicio', 'Inicio', Home], ['/misiones', 'Misiones', Target], ['/mapa', 'Mapa', Map], ['/progreso', 'Progreso', Gauge], ['/logros', 'Logros', Award], ['/guias', 'Guías', BookOpen]] as const;
const mobileNav = [['/inicio', 'Inicio', Home], ['/misiones', 'Misiones', Target], ['/logros', 'Logros', Award], ['/perfil', 'Perfil', CircleUserRound]] as const;

function Shell({ children }: { children: ReactNode }) {
  const [open, setOpen] = useState(false);
  const [online, setOnline] = useState(navigator.onLine);
  const { hasRole } = useAuth();
  const opener = useRef<HTMLButtonElement>(null);
  const sidebar = useRef<HTMLElement>(null);
  useEffect(() => {
    const update = () => setOnline(navigator.onLine);
    addEventListener('online', update); addEventListener('offline', update);
    return () => { removeEventListener('online', update); removeEventListener('offline', update); };
  }, []);
  useEffect(() => {
    if (!open) return;
    const previous = document.activeElement as HTMLElement | null;
    const frame = requestAnimationFrame(() => sidebar.current?.querySelector<HTMLButtonElement>('button')?.focus({ preventScroll: true }));
    const onKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') { setOpen(false); opener.current?.focus(); }
      if (event.key === 'Tab') {
        const items = sidebar.current?.querySelectorAll<HTMLElement>('a[href], button');
        if (!items?.length) return;
        const first = items[0], last = items[items.length - 1];
        if (event.shiftKey && document.activeElement === first) { event.preventDefault(); last.focus(); }
        else if (!event.shiftKey && document.activeElement === last) { event.preventDefault(); first.focus(); }
      }
    };
    document.addEventListener('keydown', onKey);
    return () => { cancelAnimationFrame(frame); document.removeEventListener('keydown', onKey); previous?.focus(); };
  }, [open]);
  return <div className="app">
    <a className="skip-link" href="#contenido">Ir al contenido</a>
    {open && <button className="menu-backdrop" aria-label="Cerrar navegación" onClick={() => setOpen(false)} />}
    <aside ref={sidebar} id="navegacion" className={open ? 'open' : ''} aria-label="Navegación principal">
      <button className="icon close" aria-label="Cerrar menú" onClick={() => setOpen(false)}><X /></button>
      <Brand /><nav>{nav.map(([to, label, Icon]) => <NavLink to={to} key={to} onClick={() => setOpen(false)}><Icon size={18} />{label}</NavLink>)}
        {hasRole('administrador') && <NavLink to="/monitoreo" onClick={() => setOpen(false)}><MonitorCog size={18} />Monitoreo</NavLink>}
        <NavLink to="/ajustes" onClick={() => setOpen(false)}><SettingsIcon size={18} />Ajustes</NavLink>
      </nav><div className="side-foot"><span className={online ? 'online' : 'offline'}>{online ? '● En línea' : '● Sin conexión'}</span><small>v1.0.0</small></div>
    </aside>
    <main id="contenido"><header><button ref={opener} className="icon menu" aria-label="Abrir menú" aria-expanded={open} aria-controls="navegacion" onClick={() => setOpen(true)}><Menu /></button>
      <div className="connection">{online ? 'Conexión de red disponible' : 'Modo sin conexión'}</div><UserMenu />
    </header>{children}<nav className="bottom" aria-label="Navegación móvil">{mobileNav.map(([to, label, Icon]) => <NavLink to={to} key={to}><Icon size={18} /><span>{label}</span></NavLink>)}</nav></main>
  </div>;
}

function Brand() { return <NavLink className="brand" to="/inicio"><span className="brand-mark"><Network /></span><span>TI: <b>Soporte</b><small>EN ACCIÓN · NOVATECH</small></span></NavLink>; }
function UserMenu() {
  const { user, ready } = useAuth();
  return user ? <NavLink className="user" to="/perfil"><CircleUserRound /><span>{user.name}</span></NavLink>
    : <NavLink className="button ghost" to="/login"><LogIn size={16} />{ready ? 'Iniciar sesión' : 'Comprobando sesión…'}</NavLink>;
}
function Page({ title, subtitle, children }: { title: string; subtitle?: string; children: ReactNode }) {
  return <div className="page"><div className="page-title"><p className="eyebrow">TI: SOPORTE EN ACCIÓN</p><h1>{title}</h1>{subtitle && <p>{subtitle}</p>}</div>{children}</div>;
}
function Stat({ label, value, detail }: { label: string; value: string; detail: string }) { return <article className="stat"><span>{label}</span><strong>{value}</strong><small>{detail}</small></article>; }
function ResourceNotice({ loading, error, source }: { loading: boolean; error: string | null; source: string }) {
  if (loading) return <p role="status">Consultando la API…</p>;
  if (error) return <p className="notice" role="alert">{error} El contenido local disponible se identifica como tal.</p>;
  return <p className="muted">{source === 'api' ? 'Datos de la API educativa.' : 'Contenido local de consulta; sin datos oficiales.'}</p>;
}
function PrivateNotice({ loading, error, available }: { loading: boolean; error: string | null; available: boolean }) {
  if (loading) return <p role="status">Consultando datos de tu cuenta…</p>;
  if (error) return <p className="notice" role="alert">{error}</p>;
  return !available ? <p className="notice">No hay datos disponibles. Comprueba la configuración y disponibilidad de la API.</p> : null;
}

function Dashboard() {
  const guest = useGuest();
  const { user } = useAuth();
  const missions = useMissions();
  const progress = useProgress();
  return <Page title="Centro de aprendizaje" subtitle="Tu misión es aprender a resolver con seguridad.">
    <div className="notice"><BookOpen />{user ? `Sesión de ${user.name}. Las estadísticas oficiales se consultan en la API.` : 'Exploras como invitado. El avance local no otorga XP ni recompensas oficiales.'}</div>
    <div className="stats"><Stat label="Misiones exploradas" value={String(guest.viewed.length)} detail="actividad local" /><Stat label="XP oficial" value={progress.data ? String(progress.data.xp) : '—'} detail={user ? 'verificada en API' : 'inicia sesión'} /><Stat label="Nivel verificado" value={progress.data ? String(progress.data.level) : '—'} detail={user ? 'cuenta actual' : 'inicia sesión'} /></div>
    {user && <PrivateNotice loading={progress.loading} error={progress.error} available={Boolean(progress.data)} />}
    <section className="section"><div className="section-head"><h2>Misiones disponibles</h2><NavLink to="/misiones">Ver catálogo</NavLink></div><ResourceNotice {...missions} /><MissionGrid missions={missions.data.filter((m) => m.status === 'Disponible')} /></section>
    <section className="section"><h2>Accesos rápidos</h2><div className="quick"><NavLink to="/mapa"><Map />Mapa de niveles</NavLink><NavLink to="/guias"><BookOpen />Guías de apoyo</NavLink><NavLink to="/ajustes"><SettingsIcon />Privacidad y almacenamiento</NavLink></div></section>
  </Page>;
}
function MissionGrid({ missions }: { missions: Mission[] }) {
  return missions.length ? <div className="grid">{missions.map((mission) => <NavLink className="card mission" to={`/misiones/${encodeURIComponent(mission.id)}`} key={mission.id}><div className="tag">{mission.category}</div><h3>{mission.title}</h3><p>{mission.description}</p><footer><span>{mission.duration}</span><b className={`status ${mission.status.replace(' ', '')}`}>{mission.status}</b></footer></NavLink>)}</div> : <p>No hay misiones para esta selección.</p>;
}
function Missions() {
  const resource = useMissions();
  const [query, setQuery] = useState('');
  const [filter, setFilter] = useState('Todas');
  const categories = ['Todas', ...new Set(resource.data.map((mission) => mission.category))];
  const list = useMemo(() => resource.data.filter((mission) => (filter === 'Todas' || mission.category === filter) && `${mission.title} ${mission.description}`.toLowerCase().includes(query.toLowerCase())), [resource.data, query, filter]);
  return <Page title="Misiones" subtitle="Catálogo educativo publicado y contenido local de respaldo."><ResourceNotice {...resource} /><div className="filters"><input aria-label="Buscar misiones" placeholder="Buscar misión" value={query} onChange={(e) => setQuery(e.target.value)} /><div>{categories.map((category) => <button aria-pressed={filter === category} className={filter === category ? 'selected' : ''} onClick={() => setFilter(category)} key={category}>{category}</button>)}</div></div><MissionGrid missions={list} /></Page>;
}
function MissionDetail() {
  const { id } = useParams();
  const resource = useMission(id);
  const mission = resource.data;
  useEffect(() => { if (!resource.loading && mission) void markViewed(mission.id); }, [mission, resource.loading]);
  if (resource.loading) return <Page title="Cargando misión"><p role="status">Consultando la misión publicada…</p></Page>;
  if (!mission) return <Page title="Misión no disponible"><p role="alert">{resource.error ?? 'No existe una misión publicada con este identificador.'}</p><NavLink to="/misiones">Volver al catálogo</NavLink></Page>;
  return <Page title={mission.title} subtitle={mission.description}><ResourceNotice {...resource} /><div className="detail"><section className="card"><span className="tag">{mission.category} · Nivel {mission.level}</span><h2>Objetivos</h2><ul>{mission.objectives.map((objective) => <li key={objective}>{objective}</li>)}</ul><h2>Contenido educativo</h2><p>{mission.content ?? 'Consulta los objetivos y sigue el procedimiento autorizado.'}</p><h2>Instrucciones</h2><p>Completa la actividad en el videojuego. Consultar esta página no acredita una misión ni una recompensa.</p></section><section className="card"><h2>Ficha de misión</h2><dl><dt>Dificultad</dt><dd>{mission.difficulty}</dd><dt>Duración</dt><dd>{mission.duration}</dd><dt>Requisitos</dt><dd>{mission.requirements.join(', ') || 'Sin requisitos publicados'}</dd><dt>Estado</dt><dd>{mission.status}</dd></dl><p className="muted">La ejecución del videojuego Unity se realiza fuera de esta PWA.</p></section></div></Page>;
}
function LevelMap() {
  const resource = useLevels();
  return <Page title="Mapa de niveles" subtitle="Ruta educativa; no representa ubicaciones geográficas."><ResourceNotice {...resource} /><div className="level-map">{resource.data.map((level, i) => <article className={`level ${level.status}`} key={level.id}><span>{String(level.number).padStart(2, '0')}</span><div><p>{level.status === 'desbloqueado' ? 'DESBLOQUEADO' : 'BLOQUEADO'}</p><h2>{level.title}</h2><p>{level.description}</p></div>{i < resource.data.length - 1 && <i />}</article>)}</div></Page>;
}
function Progress() {
  const guest = useGuest();
  const { user } = useAuth();
  const resource = useProgress();
  return <Page title="Progreso" subtitle="Actividad local y resultados oficiales de tu cuenta."><div className="stats"><Stat label="Actividad local" value={`${guest.viewed.length} misiones`} detail={guest.updatedAt ? new Date(guest.updatedAt).toLocaleDateString('es-MX') : 'sin actividad'} /><Stat label="XP acumulada" value={resource.data ? String(resource.data.xp) : '—'} detail="verificada en API" /><Stat label="Misiones oficiales" value={resource.data ? String(resource.data.completedMissionIds.length) : '—'} detail="completadas" /></div>
    {user ? <PrivateNotice loading={resource.loading} error={resource.error} available={Boolean(resource.data)} /> : <NavLink className="button" to="/login?returnTo=/progreso">Inicia sesión para consultar tu progreso</NavLink>}
    <section className="card"><CloudOff /><h2>Actividad de este dispositivo</h2><p>Las consultas como invitado se guardan localmente. No se convierten en resultados oficiales ni se envían como XP al servidor.</p></section>
  </Page>;
}
function Achievements() {
  const resource = useAchievements();
  return <Page title="Logros" subtitle="Requisitos publicados y reconocimientos verificados."><ResourceNotice {...resource} /><div className="grid">{resource.data.map((achievement) => <article className="card achievement" key={achievement.id}><Award /><div><h2>{achievement.title}</h2><p>{achievement.description}</p><small>Requisito: {achievement.requirement}</small><b>{achievement.unlocked ? `Obtenido${achievement.obtainedAt ? `: ${new Date(achievement.obtainedAt).toLocaleDateString('es-MX')}` : ''}` : 'Pendiente'}</b></div></article>)}</div></Page>;
}
function Guides() {
  const resource = useGuides();
  return <Page title="Guías de apoyo" subtitle="Material público para preparar cada actividad."><ResourceNotice {...resource} /><div className="grid">{resource.data.map((guide) => <NavLink className="card" key={guide.id} to={`/guias/${encodeURIComponent(guide.id)}`}><BookOpen /><h2>{guide.title}</h2><p>{guide.description}</p><small>{guide.category}</small></NavLink>)}</div>{!resource.loading && resource.data.length === 0 && <section className="card"><h2>Fundamentos de soporte</h2><p>Antes de cambiar una configuración, documenta los síntomas, el alcance y las pruebas realizadas. Escala incidentes de seguridad por el canal autorizado.</p><small>Contenido local de consulta.</small></section>}</Page>;
}
function GuideDetail() {
  const { id } = useParams();
  const path = endpoint('GUIDES');
  const resource = useResource<Guide | null>(id && path ? `${path}/${encodeURIComponent(id)}` : undefined, null);
  return <Page title={resource.data?.title ?? 'Guía educativa'}><ResourceNotice {...resource} />{resource.data ? <section className="card"><p className="guide-content">{resource.data.content ?? resource.data.description}</p></section> : !resource.loading && <p>Esta guía no está disponible. Conéctate para consultarla por primera vez.</p>}<NavLink to="/guias">Volver a las guías</NavLink></Page>;
}
function RequireSession({ children, role }: { children: ReactNode; role?: string }) {
  const { ready, user, hasRole } = useAuth();
  const location = useLocation();
  if (!ready) return <Page title="Comprobando sesión"><p role="status">Espera un momento…</p></Page>;
  if (!user) return <Navigate to={`/login?returnTo=${encodeURIComponent(location.pathname)}`} replace />;
  if (role && !hasRole(role)) return <Page title="Acceso restringido"><p role="alert">Tu cuenta no tiene permisos para esta sección.</p></Page>;
  return children;
}
function Profile() {
  const { user, logout } = useAuth();
  const resource = useProfile();
  const [error, setError] = useState<string | null>(null);
  return <Page title="Mi perfil" subtitle="Información de tu propia sesión y datos de la API."><PrivateNotice loading={resource.loading} error={resource.error} available={Boolean(resource.data)} /><section className="card profile"><CircleUserRound size={55} /><div><h2>{resource.data?.name ?? user?.name}</h2><p>{resource.data?.email ?? user?.email ?? 'Correo no compartido'}</p><div className="roles">{user?.roles.map((role) => <span key={role}>{role}</span>)}</div></div><button className="button ghost" onClick={() => void logout().catch(() => setError('La sesión local terminó, pero no se pudo abrir el cierre de sesión del proveedor.'))}>Cerrar sesión</button></section>{error && <p role="alert">{error}</p>}{resource.data && <div className="stats"><Stat label="Nivel" value={String(resource.data.level)} detail="oficial" /><Stat label="XP" value={String(resource.data.xp)} detail="oficial" /><Stat label="Misiones completadas" value={String(resource.data.missionsCompleted)} detail="verificadas" /></div>}</Page>;
}
function Settings() {
  const [message, setMessage] = useState<string | null>(null);
  const [clearing, setClearing] = useState(false);
  const install = useInstall();
  async function erase() {
    setClearing(true);
    const persisted = await clearGuest();
    setMessage(persisted ? 'Actividad local borrada y cambio guardado.' : 'Actividad borrada de esta sesión. El almacenamiento está bloqueado y el cambio no pudo persistirse.');
    setClearing(false);
  }
  return <Page title="Ajustes" subtitle="Controla la experiencia local de este dispositivo."><div className="grid"><section className="card"><Download /><h2>Instalar aplicación</h2>{install ? <button className="button" onClick={() => void install().catch(() => setMessage('No se pudo abrir la instalación. Usa el menú de tu navegador.'))}>Instalar PWA</button> : <p>Usa «Instalar aplicación» en el menú del navegador. En iPhone o iPad, abre Compartir → Añadir a pantalla de inicio.</p>}</section><section className="card"><ShieldCheck /><h2>Privacidad</h2><p>No se guardan contraseñas. El token permanece en sessionStorage durante esta pestaña y se elimina al expirar o cerrar sesión. Las respuestas privadas no se guardan en la caché PWA.</p></section><section className="card"><BookOpen /><h2>Almacenamiento local</h2><p>Se conservan las misiones exploradas en este navegador.</p><button className="button ghost" disabled={clearing} onClick={() => void erase()}>{clearing ? 'Borrando…' : 'Borrar actividad local'}</button></section></div>{message && <p className="notice" role="status">{message}</p>}<NavLink to="/sobre-software">Sobre el software</NavLink></Page>;
}
type MonitoringStatus = { status: string; [key: string]: unknown };
function Monitoring() {
  const { token } = useAuth();
  const resource = useResource<MonitoringStatus | null>(endpoint('MONITORING'), null, token, Boolean(token));
  return <Page title="Centro de monitoreo"><PrivateNotice loading={resource.loading} error={resource.error} available={Boolean(resource.data)} />{resource.data && <section className="card"><h2>Estado del servicio</h2><pre>{JSON.stringify(resource.data, null, 2)}</pre></section>}{!endpoint('MONITORING') && <p>La API todavía no publica un endpoint de monitoreo autorizado.</p>}</Page>;
}
function Callback() {
  const { ready, user } = useAuth();
  if (!ready) return <main className="public-shell"><p role="status">Validando el acceso seguro…</p></main>;
  return <Navigate to={user ? safeReturnTo(sessionStorage.getItem('ti-soporte-return-to')) : '/login'} replace />;
}
function Help() { return <Page title="Ayuda"><section className="card"><h2>Cómo usar la plataforma</h2><p>Consulta misiones y guías sin cuenta. Inicia sesión para consultar resultados oficiales de la API. Para recuperar tu contraseña, abre el acceso de Keycloak y selecciona «¿Olvidaste tu contraseña?».</p><NavLink to="/recuperar-cuenta">Acceso y recuperación</NavLink></section></Page>; }
function Workshop() { return <Page title="Taller de práctica"><section className="card"><h2>Práctica desde el videojuego</h2><p>La PWA permite consultar objetivos y resultados; la ejecución de actividades se realiza en Unity.</p><NavLink to="/misiones">Ver misiones</NavLink></section></Page>; }
function Offline() { return <Page title="Sin conexión"><section className="card"><CloudOff /><p>El contenido local y las respuestas públicas guardadas están disponibles. Conéctate para consultar tu cuenta o abrir contenido remoto por primera vez.</p><NavLink to="/inicio">Ir al inicio</NavLink></section></Page>; }
function NotFound() { return <Page title="Ruta no encontrada"><p>Esta pantalla no existe.</p><NavLink className="button" to="/inicio">Ir al inicio</NavLink></Page>; }

export function App() {
  useEffect(() => { void restoreGuest(); }, []);
  return <Routes>
    <Route path="/" element={<Navigate to="/splash" replace />} />
    <Route path="/auth/callback" element={<Callback />} />
    <Route path="/splash" element={<SplashScreen />} /><Route path="/cargando" element={<LoadingScreen />} />
    <Route path="/login" element={<LoginScreen />} /><Route path="/acceso-anterior" element={<Navigate to="/login" replace />} />
    <Route path="/recuperar-cuenta" element={<RecoveryScreen />} /><Route path="/cuenta-bloqueada" element={<LockedAccountScreen />} /><Route path="/desbloquear-cuenta" element={<UnlockCodeScreen />} />
    <Route path="/sobre-software" element={<AboutSoftwareScreen />} /><Route path="/sobre-equipo" element={<AboutTeamScreen />} />
    <Route path="*" element={<Shell><Routes>
      <Route path="/inicio" element={<Dashboard />} /><Route path="/misiones" element={<Missions />} /><Route path="/misiones/:id" element={<MissionDetail />} />
      <Route path="/mapa" element={<LevelMap />} /><Route path="/niveles" element={<Navigate to="/mapa" replace />} />
      <Route path="/guias" element={<Guides />} /><Route path="/guias/:id" element={<GuideDetail />} /><Route path="/recursos" element={<Navigate to="/guias" replace />} />
      <Route path="/equipo" element={<Navigate to="/sobre-equipo" replace />} /><Route path="/ayuda" element={<Help />} /><Route path="/taller" element={<Workshop />} />
      <Route path="/progreso" element={<Progress />} /><Route path="/logros" element={<Achievements />} />
      <Route path="/perfil" element={<RequireSession><Profile /></RequireSession>} /><Route path="/ajustes" element={<Settings />} />
      <Route path="/monitoreo" element={<RequireSession role="administrador"><Monitoring /></RequireSession>} />
      <Route path="/offline" element={<Offline />} /><Route path="*" element={<NotFound />} />
    </Routes></Shell>} />
  </Routes>;
}
