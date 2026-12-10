import { useEffect, useMemo, useRef, useState, type ReactNode } from 'react';
import { NavLink, Navigate, Route, Routes, useParams } from 'react-router-dom';
import { ArrowRight, Award, BookOpen, CircleUserRound, CloudOff, Download, Gauge, Home, Map, Menu, MonitorCog, Network, Search, Settings as SettingsIcon, ShieldCheck, ShoppingBag, Target, X, Clock3, Sparkles } from 'lucide-react';
import { CameraTool } from './camera-tool';
import { AccountProgressSync, queueAccountView, useCloudViews } from './account-progress';
import { SecurityLookup } from './security-lookup';
import { Landing } from './landing';
import { PushSettings } from './push';
import { Shop } from './shop';
import { RolePreview } from './role-preview';
import { useAuth } from './auth';
import { useAchievements, useGuides, useLevels, useMission, useMissions, useProgress, useResource, type Guide } from './catalog';
import type { Mission } from './domain';
import { clearGuest, endpoint, markViewed, restoreGuest, useGuest } from './lib';
import { useInstall, useInstalled } from './install';
import { AboutSoftwareScreen, AboutTeamScreen, LoadingScreen, LoginScreen, LockedAccountScreen, RecoveryScreen, RegistrationScreen, SplashScreen, UnlockCodeScreen } from './onboarding';

const nav = [['/inicio', 'Inicio', Home], ['/misiones', 'Misiones', Target], ['/mapa', 'Mapa', Map], ['/progreso', 'Progreso', Gauge], ['/logros', 'Logros', Award], ['/guias', 'Guías', BookOpen], ['/seguridad', 'Seguridad', ShieldCheck], ['/tienda', 'Tienda', ShoppingBag]] as const;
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
  const { user } = useAuth();
  return <NavLink className="user" to={user ? "/perfil" : "/login"}><CircleUserRound /><span>{user ? "Mi perfil" : "Acceder"}</span></NavLink>;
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
  const cloud = useCloudViews();
  const available = missions.data.filter((mission) => mission.status === 'Disponible');
  const lastId = guest.viewed.at(-1);
  const lastMission = missions.data.find((mission) => mission.id === lastId);
  const suggested = available.find((mission) => !guest.viewed.includes(mission.id)) ?? available[0];
  return <Page title="Tu centro de operaciones" subtitle="Todo lo que necesitas para continuar tu aprendizaje.">
    <section className="dashboard-hero dashboard-welcome" aria-label="Bienvenida"><div><span className="hero-kicker">CENTRO DE OPERACIONES · NOVATECH</span><h2>{user ? '¡Qué bueno verte de nuevo!' : 'Tu próxima misión comienza aquí'}</h2><p>Prepárate para resolver incidentes, desarrollar tus habilidades y avanzar a tu ritmo.</p><NavLink className="button" to={suggested ? `/misiones/${encodeURIComponent(suggested.id)}` : '/misiones'}>{suggested ? 'Explorar misión' : 'Ver misiones'} <ArrowRight size={17} /></NavLink></div><div className="hero-emblem" aria-hidden="true"><ShieldCheck size={64} /><span>SOPORTE<br />EN ACCIÓN</span></div></section>
    <section aria-labelledby="dashboard-summary"><div className="dashboard-section-title"><div><span className="dashboard-kicker">TU ACTIVIDAD</span><h2 id="dashboard-summary">Tu resumen</h2></div><NavLink to="/progreso">Ver progreso <ArrowRight size={16} /></NavLink></div>
      <div className="dashboard-metrics">
        <article className="dashboard-metric"><span className="dashboard-metric-icon cyan"><Target size={20} /></span><div><span>Misiones exploradas</span><strong>{guest.viewed.length}</strong><small>En este dispositivo</small></div></article>
        <article className="dashboard-metric"><span className="dashboard-metric-icon violet"><Sparkles size={20} /></span><div><span>Experiencia oficial</span><strong>{progress.data ? `${progress.data.xp} XP` : '—'}</strong><small>{progress.data ? 'Datos de la API' : 'Aún no disponible'}</small></div></article>
        <article className="dashboard-metric"><span className="dashboard-metric-icon amber"><Gauge size={20} /></span><div><span>Misiones disponibles</span><strong>{missions.loading ? '—' : available.length}</strong><small>{missions.source === 'api' ? 'Catálogo de la API' : 'Contenido local'}</small></div></article>
        <article className="dashboard-metric"><span className="dashboard-metric-icon green"><ShieldCheck size={20} /></span><div><span>Consultas en tu cuenta</span><strong>{cloud.count ?? '—'}</strong><small>{cloud.count !== null ? 'Guardadas en la nube' : user ? 'Sin datos disponibles' : 'Inicia sesión para consultar'}</small></div></article>
      </div>
    </section>
    <div className="dashboard-columns">
      <section className="dashboard-panel"><div className="dashboard-section-title"><div><span className="dashboard-kicker">SIGUE APRENDIENDO</span><h2>Tu próxima misión</h2></div><Target size={21} aria-hidden="true" /></div>
        {missions.loading ? <p role="status">Cargando misiones…</p> : suggested ? <><span className="tag">{suggested.category}</span><h3>{suggested.title}</h3><p>{suggested.description}</p><div className="dashboard-mission-meta"><Clock3 size={16} /> {suggested.duration} <span>·</span> {suggested.difficulty}</div><NavLink className="dashboard-link" to={`/misiones/${encodeURIComponent(suggested.id)}`}>Ver misión <ArrowRight size={16} /></NavLink></> : <p>No hay misiones disponibles por ahora.</p>}
      </section>
      <section className="dashboard-panel"><div className="dashboard-section-title"><div><span className="dashboard-kicker">TU RECORRIDO</span><h2>Actividad reciente</h2></div><Clock3 size={21} aria-hidden="true" /></div>
        {lastMission ? <><div className="dashboard-activity"><span className="dashboard-activity-dot" /><div><strong>{lastMission.title}</strong><p>Consultada en este dispositivo</p></div></div><NavLink className="dashboard-link" to={`/misiones/${encodeURIComponent(lastMission.id)}`}>Volver a la misión <ArrowRight size={16} /></NavLink></> : <div className="dashboard-empty"><BookOpen size={25} /><p>Aún no has explorado una misión en este dispositivo.</p><NavLink className="dashboard-link" to="/misiones">Descubrir misiones <ArrowRight size={16} /></NavLink></div>}
      </section>
    </div>
    <section className="section dashboard-shortcuts"><div className="dashboard-section-title"><div><span className="dashboard-kicker">EXPLORA NOVATECH</span><h2>Accesos rápidos</h2></div></div><div className="dashboard-shortcut-grid"><NavLink to="/mapa"><Map /><span><strong>Mapa de niveles</strong><small>Descubre tu recorrido</small></span><ArrowRight size={17} /></NavLink><NavLink to="/guias"><BookOpen /><span><strong>Guías de apoyo</strong><small>Consulta recursos</small></span><ArrowRight size={17} /></NavLink><NavLink to="/logros"><Award /><span><strong>Mis logros</strong><small>Revisa tus insignias</small></span><ArrowRight size={17} /></NavLink><NavLink to="/taller"><MonitorCog /><span><strong>Taller de práctica</strong><small>Explora herramientas</small></span><ArrowRight size={17} /></NavLink></div></section>
  </Page>;
}
function MissionGrid({ missions }: { missions: Mission[] }) {
  return missions.length ? <div className="grid">{missions.map((mission) => <NavLink className="card mission" to={`/misiones/${encodeURIComponent(mission.id)}`} key={mission.id}><div className="mission-top"><span className="tag">{mission.category}</span><b className={`status ${mission.status.replace(' ', '')}`}>{mission.status}</b></div><h3>{mission.title}</h3><p>{mission.description}</p><footer><span>{mission.duration} · {mission.difficulty}</span><span className="mission-action">Ver misión <ArrowRight size={15} /></span></footer></NavLink>)}</div> : <div className="card empty"><Search size={30} aria-hidden="true" /><h2>No encontramos misiones</h2><p>Prueba otra búsqueda o cambia la categoría.</p></div>;
}
function Missions() {
  const resource = useMissions();
  const [query, setQuery] = useState('');
  const [filter, setFilter] = useState('Todas');
  const categories = ['Todas', ...new Set(resource.data.map((mission) => mission.category))];
  const list = useMemo(() => resource.data.filter((mission) => (filter === 'Todas' || mission.category === filter) && `${mission.title} ${mission.description}`.toLocaleLowerCase().includes(query.trim().toLocaleLowerCase())), [resource.data, query, filter]);
  const hasFilters = Boolean(query.trim()) || filter !== 'Todas';
  return <Page title="Misiones" subtitle="Encuentra un desafío y prepárate para resolverlo."><ResourceNotice {...resource} /><section className="mission-filters" aria-label="Filtros de misiones"><label htmlFor="mission-search">Buscar por palabra clave</label><div className="search-field"><Search size={19} aria-hidden="true" /><input id="mission-search" type="search" placeholder="Ej. conexión, soporte o seguridad" value={query} onChange={(e) => setQuery(e.target.value)} /></div><div className="filter-row"><div className="category-filters" aria-label="Categorías">{categories.map((category) => <button type="button" aria-pressed={filter === category} className={filter === category ? 'selected' : ''} onClick={() => setFilter(category)} key={category}>{category}</button>)}</div>{hasFilters && <button type="button" className="clear-filters" onClick={() => { setQuery(''); setFilter('Todas'); }}>Limpiar filtros</button>}</div></section><p className="results-count" role="status">{resource.loading ? 'Buscando misiones…' : `${list.length} ${list.length === 1 ? 'misión encontrada' : 'misiones encontradas'}`}</p><MissionGrid missions={list} /></Page>;
}
function MissionDetail() {
  const { id } = useParams();
  const resource = useMission(id);
  const { user } = useAuth();
  const mission = resource.data;
  useEffect(() => { if (!resource.loading && mission) { void markViewed(mission.id); if (user) queueAccountView(user.id, mission.id); } }, [mission, resource.loading, user]);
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
  const cloud = useCloudViews();
  return <Page title="Progreso" subtitle="Actividad local y resultados oficiales de tu cuenta."><div className="stats"><Stat label="Actividad local" value={`${guest.viewed.length} misiones`} detail={guest.updatedAt ? new Date(guest.updatedAt).toLocaleDateString('es-MX') : 'sin actividad'} /><Stat label="XP acumulada" value={resource.data ? String(resource.data.xp) : '—'} detail="verificada en API" /><Stat label="Misiones oficiales" value={resource.data ? String(resource.data.completedMissionIds.length) : '—'} detail="completadas" /></div>
    {user ? <PrivateNotice loading={resource.loading} error={resource.error} available={Boolean(resource.data)} /> : <p className="notice">El progreso oficial requiere autenticación en la API y no está disponible en esta versión.</p>}
    {cloud.available && <section className="card"><h2>Misiones consultadas en tu cuenta</h2><p>{cloud.count === null ? (cloud.failed ? "No se pudo consultar la actividad en la nube. Los cambios pendientes se intentarán al recuperar la conexión." : "Consultando actividad…") : `${cloud.count} misiones consultadas y sincronizadas.`}</p><small>Las visitas no acreditan misiones completadas ni XP.</small></section>}
    <section className="card"><CloudOff /><h2>Actividad de este dispositivo</h2><p>Las consultas como invitado se guardan localmente. No se convierten en resultados oficiales ni se envían como XP al servidor.</p></section>
  </Page>;
}
function Achievements() {
  const resource = useAchievements();
  const earned = resource.data.filter((item) => item.unlocked).length;
  const symbols = [Award, ShieldCheck, Target, BookOpen, Network];
  return <Page title="Mis insignias" subtitle="Cada insignia representa un paso en tu aprendizaje de soporte TI.">
    <section className="badges-banner"><div><span className="profile-kicker">TU COLECCIÓN · NOVATECH</span><h2>Reconoce lo que aprendes</h2><p>Explora los requisitos de cada insignia y sigue tu progreso.</p></div><div className="badges-count"><strong>{earned}</strong><span>obtenidas</span></div></section>
    <ResourceNotice {...resource} />
    {resource.data.length > 0 ? <div className="badge-grid">{resource.data.map((achievement, index) => { const Icon = symbols[index % symbols.length]; return <article className={`badge-card ${achievement.unlocked ? 'earned' : 'pending'}`} key={achievement.id}><div className={`badge-art badge-color-${index % 4}`} aria-hidden="true"><div className="badge-art-inner"><Icon size={40} strokeWidth={1.7} /><span>TI · SOPORTE</span></div></div><span className={`badge-state ${achievement.unlocked ? 'earned' : ''}`}>{achievement.unlocked ? '● Obtenida' : '○ Pendiente'}</span><h2>{achievement.title}</h2><p>{achievement.description}</p><div className="badge-requirement"><small>PARA OBTENERLA</small><span>{achievement.requirement}</span></div>{achievement.unlocked && achievement.obtainedAt && <small className="badge-date">Obtenida: {new Date(achievement.obtainedAt).toLocaleDateString('es-MX')}</small>}</article>; })}</div> : !resource.loading && <section className="card badge-empty"><Award size={36} /><h2>Aún no hay insignias publicadas</h2><p>Cuando estén disponibles aparecerán aquí con sus requisitos.</p><NavLink className="button ghost" to="/misiones">Explorar misiones</NavLink></section>}
    <p className="badges-footnote">Las insignias obtenidas dependen de los datos confirmados por la API. Estas son insignias de la PWA; no se emiten en Credly.</p>
  </Page>;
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
function Profile() {
  const { user, logout } = useAuth();
  const roleId = user?.roles.includes('administrador') ? 'administrador' : user?.roles.includes('docente') ? 'docente' : user?.roles.includes('editor') ? 'editor' : user?.roles.includes('institucion') ? 'institucion' : user?.roles.some(role => role === 'jugador' || role === 'estudiante') ? 'estudiante' : null;
  const guest = useGuest();
  const initial = user?.email?.trim().charAt(0).toLocaleUpperCase() || 'N';
  const lastActivity = guest.updatedAt ? new Date(guest.updatedAt).toLocaleDateString('es-MX', { day: 'numeric', month: 'short', year: 'numeric' }) : 'Sin actividad';
  return <Page title="Mi perfil" subtitle="Tu espacio personal en NovaTech.">
    <section className="profile-hero-card" aria-label="Información de la cuenta">
      <div className="profile-hero-glow" aria-hidden="true" />
      <div className="profile-identity"><div className="profile-avatar" aria-hidden="true">{user ? initial : <CircleUserRound />}</div><div className="profile-identity-copy"><span className="profile-kicker">MI CUENTA · NOVATECH</span><h2>{user ? user.email : 'Invitado'}</h2><span className={`profile-badge ${user ? 'connected' : ''}`}><span aria-hidden="true">●</span> {user ? 'Sesión activa' : 'Modo invitado'}</span></div></div>
      <p className="profile-welcome">{user ? 'Tu espacio para seguir aprendiendo y consultar tu actividad.' : 'Explora el contenido público o inicia sesión para acceder a tu cuenta.'}</p>
      {user ? <button className="button ghost profile-logout" onClick={() => void logout()}>Cerrar sesión</button> : <NavLink className="button profile-logout" to="/login">Iniciar sesión <ArrowRight size={16} /></NavLink>}
      {roleId && <NavLink className="button ghost" to={`/roles/${roleId}`}>Abrir mi panel</NavLink>}
    </section>
    <div className="profile-content-grid"><section className="profile-panel"><div className="profile-panel-heading"><div><span className="profile-kicker">TU ACTIVIDAD</span><h2>Tu recorrido</h2></div><span className="profile-panel-icon"><Gauge size={20} /></span></div><p>Un vistazo a las misiones que has explorado en este dispositivo.</p><div className="profile-metrics"><div><strong>{guest.viewed.length}</strong><span>Misiones exploradas</span></div><div><strong className="profile-date">{lastActivity}</strong><span>Última actividad local</span></div></div><NavLink className="profile-action" to="/progreso">Ver mi actividad <ArrowRight size={16} /></NavLink></section>
    <section className="profile-panel"><div className="profile-panel-heading"><div><span className="profile-kicker">TU CUENTA</span><h2>Información</h2></div><span className="profile-panel-icon"><ShieldCheck size={20} /></span></div><dl className="profile-info"><div><dt>Estado</dt><dd>{user ? 'Conectada' : 'Invitado'}</dd></div><div><dt>Correo</dt><dd>{user?.email ?? 'Sin cuenta'}</dd></div><div><dt>Rol</dt><dd>{user?.roles.length ? user.roles.join(', ') : 'Sin rol confirmado por la API'}</dd></div></dl><p className="profile-note"><CloudOff size={17} /> Las misiones consultadas en este dispositivo son actividad local. El progreso oficial se consulta en la API.</p></section></div>
    <section className="profile-next"><div><span className="profile-kicker">SIGUE APRENDIENDO</span><h2>¿Listo para tu siguiente desafío?</h2><p>Encuentra una misión y continúa explorando el mundo del soporte TI.</p></div><NavLink className="button" to="/misiones">Explorar misiones <ArrowRight size={16} /></NavLink></section>
  </Page>;
}
function Settings() {
  const [message, setMessage] = useState<string | null>(null);
  const [clearing, setClearing] = useState(false);
  const install = useInstall();
  const installed = useInstalled();
  async function erase() {
    setClearing(true);
    const persisted = await clearGuest();
    setMessage(persisted ? 'Actividad local borrada y cambio guardado.' : 'Actividad borrada de esta sesión. El almacenamiento está bloqueado y el cambio no pudo persistirse.');
    setClearing(false);
  }
  return <Page title="Ajustes" subtitle="Controla la experiencia local de este dispositivo."><div className="grid"><section className="card"><Download /><h2>Instalar aplicación</h2>{installed ? <p>La aplicación está instalada en este dispositivo.</p> : install ? <button className="button" onClick={() => void install().catch(() => setMessage('No se pudo abrir la instalación. Usa el menú de tu navegador.'))}>Instalar PWA</button> : <p>Usa «Instalar aplicación» en el menú del navegador. En iPhone o iPad, abre Compartir → Añadir a pantalla de inicio.</p>}</section><PushSettings /><section className="card"><BookOpen /><h2>Almacenamiento local</h2><p>Se conservan las misiones exploradas en este navegador.</p><button className="button ghost" disabled={clearing} onClick={() => void erase()}>{clearing ? 'Borrando…' : 'Borrar actividad local'}</button></section></div>{message && <p className="notice" role="status">{message}</p>}<NavLink to="/sobre-software">Sobre el software</NavLink></Page>;
}
function Help() { return <Page title="Ayuda"><section className="card"><h2>Cómo usar la plataforma</h2><p>Consulta misiones y guías de la API. Tu actividad se guarda en este dispositivo; los datos oficiales de cuenta no están disponibles.</p><NavLink to="/misiones">Ver misiones</NavLink></section></Page>; }
function Workshop() { return <Page title="Taller de práctica" subtitle="Herramientas para observar y documentar un incidente."><div className="grid"><CameraTool /><section className="card"><h2>Práctica desde el videojuego</h2><p>La PWA permite consultar objetivos y resultados; la ejecución de actividades se realiza en Unity.</p><NavLink to="/misiones">Ver misiones</NavLink></section></div></Page>; }
function Offline() { return <Page title="Sin conexión"><section className="card"><CloudOff /><p>El contenido local y las respuestas públicas guardadas están disponibles. Conéctate para consultar tu cuenta o abrir contenido remoto por primera vez.</p><NavLink to="/inicio">Ir al inicio</NavLink></section></Page>; }
function NotFound() { return <Page title="Ruta no encontrada"><p>Esta pantalla no existe.</p><NavLink className="button" to="/inicio">Ir al inicio</NavLink></Page>; }

export function App() {
  useEffect(() => { void restoreGuest(); }, []);
  return <><AccountProgressSync /><Routes>
    <Route path="/" element={<Landing />} />
    <Route path="/auth/callback" element={<Navigate to="/inicio" replace />} />
    <Route path="/splash" element={<SplashScreen />} /><Route path="/cargando" element={<LoadingScreen />} />
    <Route path="/login" element={<LoginScreen />} /><Route path="/registro" element={<RegistrationScreen />} /><Route path="/acceso-anterior" element={<Navigate to="/login" replace />} />
    <Route path="/recuperar-cuenta" element={<RecoveryScreen />} /><Route path="/cuenta-bloqueada" element={<LockedAccountScreen />} /><Route path="/desbloquear-cuenta" element={<UnlockCodeScreen />} />
    <Route path="/sobre-software" element={<AboutSoftwareScreen />} /><Route path="/sobre-equipo" element={<AboutTeamScreen />} />
    <Route path="*" element={<Shell><Routes>
      <Route path="/inicio" element={<Dashboard />} /><Route path="/misiones" element={<Missions />} /><Route path="/misiones/:id" element={<MissionDetail />} />
      <Route path="/mapa" element={<LevelMap />} /><Route path="/niveles" element={<Navigate to="/mapa" replace />} />
      <Route path="/guias" element={<Guides />} /><Route path="/guias/:id" element={<GuideDetail />} /><Route path="/recursos" element={<Navigate to="/guias" replace />} />
      <Route path="/equipo" element={<Navigate to="/sobre-equipo" replace />} /><Route path="/ayuda" element={<Help />} /><Route path="/taller" element={<Workshop />} />
      <Route path="/progreso" element={<Progress />} /><Route path="/logros" element={<Achievements />} />
      <Route path="/tienda" element={<Shop />} /><Route path="/seguridad" element={<SecurityLookup />} />
      <Route path="/roles/:roleId" element={<RolePreview />} /><Route path="/roles" element={<Navigate to="/inicio" replace />} />
      <Route path="/perfil" element={<Profile />} /><Route path="/ajustes" element={<Settings />} />
      <Route path="/monitoreo" element={<Page title="Acceso restringido"><p>El monitoreo requiere autenticación de administrador en la API.</p></Page>} />
      <Route path="/offline" element={<Offline />} /><Route path="*" element={<NotFound />} />
    </Routes></Shell>} />
  </Routes></>;
}
