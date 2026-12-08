import { useNavigate, useParams, NavLink } from 'react-router-dom';
import { ArrowRight, BookOpen, Building2, ClipboardCheck, GraduationCap, LockKeyhole, ShieldCheck } from 'lucide-react';

const roles = [
  { id: 'estudiante', label: 'Estudiante/Jugador', title: 'Tu espacio de aprendizaje', icon: GraduationCap, description: 'Consulta tus misiones y sigue tu actividad en este dispositivo.', cards: [{ title: 'Misiones', text: 'Explora los incidentes disponibles y sus objetivos.', to: '/misiones' }, { title: 'Mi progreso', text: 'Revisa la actividad guardada en este navegador.', to: '/progreso' }, { title: 'Guías de apoyo', text: 'Encuentra material para preparar cada actividad.', to: '/guias' }] },
  { id: 'docente', label: 'Docente/Evaluador', title: 'Acompaña el aprendizaje', icon: ClipboardCheck, description: 'Una vista preparada para revisar actividades y orientar a estudiantes.', cards: [{ title: 'Seguimiento de estudiantes', text: 'Consulta el avance cuando existan cuentas y permisos.', to: null }, { title: 'Evaluación de actividades', text: 'Revisa resultados enviados para evaluación.', to: null }, { title: 'Catálogo educativo', text: 'Consulta las misiones públicas disponibles.', to: '/misiones' }] },
  { id: 'administrador', label: 'Administrador', title: 'Administración de la plataforma', icon: ShieldCheck, description: 'Un espacio para gestionar usuarios y supervisar la plataforma.', cards: [{ title: 'Usuarios y roles', text: 'Gestiona cuentas y permisos autorizados.', to: null }, { title: 'Revisión de resultados', text: 'Revisa los intentos pendientes de validación.', to: null }, { title: 'Estado de servicios', text: 'Consulta la disponibilidad de los servicios.', to: null }] },
  { id: 'editor', label: 'Editor de contenido', title: 'Crea experiencias de aprendizaje', icon: BookOpen, description: 'Un espacio para preparar misiones y recursos educativos.', cards: [{ title: 'Misiones educativas', text: 'Prepara y revisa el contenido de las misiones.', to: null }, { title: 'Guías de apoyo', text: 'Consulta los recursos educativos publicados.', to: '/guias' }, { title: 'Publicación de contenido', text: 'Administra borradores y publicaciones autorizadas.', to: null }] },
  { id: 'institucion', label: 'Institución educativa', title: 'Panorama institucional', icon: Building2, description: 'Una vista para conocer el avance educativo de la institución.', cards: [{ title: 'Grupos y programas', text: 'Organiza la información por grupos educativos.', to: null }, { title: 'Indicadores de aprendizaje', text: 'Consulta indicadores cuando estén disponibles.', to: null }, { title: 'Reportes institucionales', text: 'Accede a reportes autorizados por la institución.', to: null }] },
];

export function RolePreview() {
  const { roleId } = useParams();
  const navigate = useNavigate();
  const role = roles.find((item) => item.id === roleId);
  if (!role) return <div className="page"><h1>Vista no encontrada</h1><NavLink to="/roles/estudiante">Ver roles disponibles</NavLink></div>;
  const Icon = role.icon;
  return <div className="page role-preview">
    <div className="role-intro"><div><p className="eyebrow">EXPLORA LA PLATAFORMA</p><h1>Vistas por rol</h1><p>Conoce las herramientas previstas para cada persona del proyecto.</p></div><div className="role-symbol"><Icon size={32} aria-hidden="true" /></div></div>
    <div className="notice role-disclaimer"><LockKeyhole size={21} /><div><strong>Vista de demostración</strong><br />Seleccionar un rol solo cambia esta pantalla. Las cuentas y permisos reales aún no están configurados.</div></div>
    <label className="role-select-label" htmlFor="role-view">Rol de la vista</label>
    <nav className="role-tabs" aria-label="Vistas de roles">{roles.map((item) => <NavLink key={item.id} className={({isActive}) => isActive ? 'role-tab selected' : 'role-tab'} to={`/roles/${item.id}`}>{item.label}</NavLink>)}</nav>
    <select id="role-view" className="role-select" value={role.id} onChange={(event) => navigate(`/roles/${event.target.value}`)}>
      {roles.map((item) => <option key={item.id} value={item.id}>{item.label}</option>)}
    </select>
    <section className="role-banner"><span className="role-banner-icon"><Icon size={25} /></span><div><p className="eyebrow">{role.label}</p><h2>{role.title}</h2><p>{role.description}</p></div></section>
    <h2 className="role-section-title">Herramientas de esta vista</h2>
    <div className="role-card-grid">{role.cards.map((card) => <article className="card role-card" key={card.title}><span className="role-card-icon"><ArrowRight size={19} /></span><h3>{card.title}</h3><p>{card.text}</p>{card.to ? <NavLink to={card.to}>Abrir sección <ArrowRight size={16} /></NavLink> : <span className="role-pending"><LockKeyhole size={14} /> Disponible con permisos reales</span>}</article>)}</div>
  </div>;
}
