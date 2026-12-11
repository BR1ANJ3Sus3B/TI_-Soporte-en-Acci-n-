/* Diseños ilustrativos basados en la app Flutter; no son pantallas funcionales. */
const panel=(title,sub='')=>`<div class="phone-panel"><strong>${title}</strong>${sub?`<span>${sub}</span>`:''}</div>`;
const input=(text)=>`<div class="phone-input">${text}</div>`;
const button=(text,secondary=false)=>`<span class="phone-button${secondary?' secondary':''}">${text}</span>`;
const chips=(...items)=>items.map(x=>`<span class="phone-chip">${x}</span>`).join('');
const bar='<div class="phone-divider"></div>';
const nav='<div class="phone-bottom"><b>⌂ Inicio</b><span>⚑ Misiones</span><span>▦ Mapa</span><span>◉ Perfil</span></div>';
const screens=[
  ['P01','Splash','Pantalla de inicio',true,'TI: Soporte en Acción','Cargando tu aventura tecnológica',panel('◈  NOVATECH SOLUTIONS','Soporte técnico en acción')+bar],
  ['P02','Carga','Inicio y preparación de la aplicación',true,'Preparando tu experiencia','Estamos cargando los recursos disponibles.',panel('Conectando con NovaTech','Un momento, por favor.')+bar],
  ['P03','Iniciar sesión','Acceso con correo y contraseña',true,'Iniciar sesión','Accede a tu cuenta para guardar tu progreso.',input('Correo electrónico')+input('Contraseña  ◉')+button('Iniciar sesión')+button('Crear cuenta',true)],
  ['P04','Recuperar cuenta','Pantalla propuesta',false,'Recuperar cuenta','Recibe ayuda para volver a acceder.',input('Correo electrónico')+button('Enviar instrucciones')+button('Volver al inicio de sesión',true)],
  ['P05','Cuenta bloqueada','Pantalla propuesta',false,'Cuenta bloqueada','Tu acceso necesita una verificación adicional.',panel('Protección de cuenta','Sigue las instrucciones de recuperación.')+button('Recuperar acceso')],
  ['P06','Código de desbloqueo','Pantalla propuesta',false,'Código de verificación','Introduce el código recibido.',input('Código de verificación')+button('Continuar')+button('Solicitar nuevo código',true)],
  ['P07','Acerca del software','Sección informativa propuesta',false,'Acerca del proyecto','Una experiencia educativa de soporte TI.',panel('TI: Soporte en Acción','Aprende a diagnosticar incidentes con NovaTech.')+panel('Proyecto educativo','Conoce la historia, las misiones y sus áreas.')],
  ['P08','Acerca del equipo','Sección informativa propuesta',false,'Nuestro equipo','Conoce a quienes hacen posible el proyecto.',panel('NovaTech Solutions','Un proyecto educativo sobre soporte técnico.')+panel('Equipo de desarrollo','Diseño, tecnología y aprendizaje.')],
  ['P09','Inicio','Basada en el inicio móvil',true,'Bienvenido, jugador','NovaTech Solutions · Estudiante/Jugador',panel('Tu progreso','Nivel y experiencia disponibles en tu cuenta')+bar+panel('Misión actual','Consulta el siguiente desafío')+panel('Explora','Misiones · Mapa · Mi progreso · Ayuda técnica')+nav],
  ['P10','Registro','Basada en el registro móvil',true,'Crea tu cuenta','Comienza tu aventura tecnológica',input('Nombre completo')+input('Correo electrónico')+input('Contraseña  ◉')+input('Confirmar contraseña')+button('Crear cuenta')],
  ['P11','Misiones','Basada en el catálogo móvil',true,'Misiones','Encuentra tu próximo desafío',chips('Todas','En curso','Disponibles')+panel('Diagnóstico de red','Investiga una incidencia de conectividad')+panel('Problemas de hardware','Identifica la causa de la falla')+nav],
  ['P12','Detalle de misión','Basada en el detalle móvil',true,'Diagnóstico de red','Información del desafío',chips('Disponible','Redes')+panel('Descripción','Identifica el origen de una incidencia.')+panel('Objetivos','Revisa los síntomas y documenta tu diagnóstico.')+button('Volver a misiones',true)],
  ['P13','Guías de apoyo','Sección propuesta',false,'Guías de apoyo','Consulta recursos para aprender.',input('Buscar una guía')+panel('Fundamentos de red','Conceptos esenciales de conectividad')+panel('Diagnóstico inicial','Pasos para analizar un incidente')+nav],
  ['P14','Lectura de guía','Sección propuesta',false,'Fundamentos de red','Guía de apoyo',panel('Antes de comenzar','Revisa el contexto y las señales del incidente.')+panel('Pasos básicos','Observa · Documenta · Comprueba')+button('Volver a guías',true)],
  ['P15','Mi progreso','Basada en la pantalla móvil',true,'Mi progreso','Consulta tus avances',panel('Experiencia','Datos de progreso de tu cuenta')+bar+panel('Misiones','Revisa las actividades registradas')+panel('Logros','Consulta tus insignias')+nav],
  ['P16','Mi perfil','Basada en la pantalla móvil',true,'Mi perfil','Información de tu cuenta',panel('◉  Cuenta','Correo y rol asignado')+panel('Progreso','Consulta tu nivel y experiencia')+button('Cerrar sesión',true)+nav],
  ['P17','Panel docente','Panel de rol propuesto',false,'Panel docente','Seguimiento de estudiantes',panel('Grupo','Consulta el avance de tus estudiantes')+panel('Evaluaciones','Revisa los intentos disponibles')+nav],
  ['P18','Gestión de usuarios','Panel de rol propuesto',false,'Gestión de usuarios','Administración de cuentas',input('Buscar usuario')+panel('Estudiantes','Consulta de cuentas')+panel('Docentes','Consulta de cuentas')+panel('Roles','Asignaciones sujetas a permisos')+nav],
  ['P19','Editor de misiones','Panel de rol propuesto',false,'Editor de misiones','Diseña nuevos desafíos',input('Título de la misión')+input('Descripción')+input('Categoría y dificultad')+button('Guardar borrador')+nav],
  ['P20','Reportes institucionales','Panel de rol propuesto',false,'Reportes','Indicadores de aprendizaje',panel('Resumen del periodo','Vista agregada de actividad')+bar+panel('Progreso por área','Consulta de indicadores autorizados')+nav]
];
const gallery=document.querySelector('#gallery');
screens.forEach(([id,title,description,implemented,heading,subtitle,content])=>{
 const card=document.createElement('article');card.className='card';
 card.innerHTML=`<div class="card-head"><div><small>${id} · DISEÑO MÓVIL</small><h3>${title}</h3></div><span class="status ${implemented?'':'proposal'}">${implemented?'Referencia':'Propuesta'}</span></div><div class="stage"><div class="phone" role="img" aria-label="Diseño ilustrativo: ${title}"><div class="phone-status"><span>9:41</span><span>▂ ▄ ▆ ▰</span></div><div class="phone-brand">TI: SOPORTE EN ACCIÓN</div>${['P01','P02','P09','P11','P12','P16'].includes(id)?'<div class="wire-image" aria-hidden="true"></div>':''}<h4>${heading}</h4><p class="subtitle">${subtitle}</p>${content}</div></div><div class="card-foot">${description}</div>`;
 gallery.append(card);
});
document.querySelectorAll('[data-mode]').forEach(button=>button.addEventListener('click',()=>{
 document.body.dataset.mode=button.dataset.mode;
 document.querySelectorAll('[data-mode]').forEach(item=>item.setAttribute('aria-pressed',String(item===button)));
 if(button.dataset.mode==='wireframe') requestAnimationFrame(updateWireMeasurements);
}));
document.body.dataset.mode='mockup';

// Son medidas reales de los elementos renderizados en CSS, no dimensiones de Flutter.
const wireRectangles='.phone-panel, .phone-input, .phone-button, .phone-chip, .phone-divider, .phone-bottom, .wire-image';
function updateWireMeasurements(){
 if(document.body.dataset.mode!=='wireframe') return;
 document.querySelectorAll('.phone').forEach(phone=>{
  const size=phone.getBoundingClientRect();
  const label=phone.closest('.stage').querySelector('.wire-screen-size');
  label.textContent=`Pantalla: ${Math.round(size.width)} × ${Math.round(size.height)} px`;
  const items=[];
  phone.querySelectorAll(wireRectangles).forEach(element=>{
   if(element.getClientRects().length===0) return;
   let badge=element.querySelector(':scope > .wire-size');
   if(!badge){badge=document.createElement('span');badge.className='wire-size';badge.setAttribute('aria-hidden','true');element.appendChild(badge)}
   const rect=element.getBoundingClientRect();
   badge.textContent=`${Math.round(rect.width)} × ${Math.round(rect.height)} px`;
   element.title=`${Math.round(rect.width)} × ${Math.round(rect.height)} píxeles CSS`;
   const kind=element.classList.contains('phone-panel')?'Tarjeta':element.classList.contains('phone-input')?'Campo':element.classList.contains('phone-button')?'Botón':element.classList.contains('phone-chip')?'Etiqueta':element.classList.contains('phone-divider')?'Barra':element.classList.contains('wire-image')?'Imagen':'Navegación';
   items.push(`${kind}: ${Math.round(rect.width)} × ${Math.round(rect.height)} px`);
  });
  const list=phone.closest('.card').querySelector('.wire-measure-list');
  list.replaceChildren(...items.map(text=>{const li=document.createElement('li');li.textContent=text;return li}));
 });
}
document.querySelectorAll('.stage').forEach(stage=>{
 const label=document.createElement('div');label.className='wire-screen-size';stage.appendChild(label);
 const details=document.createElement('details');details.className='wire-details';
 details.innerHTML='<summary>Ver medidas de los rectángulos</summary><ol class="wire-measure-list"></ol>';
 stage.closest('.card').appendChild(details);
});
window.addEventListener('resize',()=>requestAnimationFrame(updateWireMeasurements));
