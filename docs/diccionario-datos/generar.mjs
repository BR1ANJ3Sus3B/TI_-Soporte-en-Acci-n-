// Uso: node generar.mjs <ruta-al-directorio-api-movil> [commit-o-referencia]
// Ejecutar con las dependencias de la API instaladas; no se conecta a MongoDB.
import { resolve, join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { writeFile } from 'node:fs/promises';

const api = process.argv[2];
if (!api) throw new Error('Indica la ruta del directorio api de la rama móvil.');
const source = process.argv[3] || 'sin especificar';
const models = await import(pathToFileURL(resolve(api, 'src/models/index.js')).href);
const labels = {
 Achievement: ['Logros', 'Insignias y recompensas disponibles para el jugador.'],
 AdminAudit: ['Auditoría administrativa', 'Registro de acciones administrativas.'],
 Guide: ['Guías', 'Contenido de apoyo para el aprendizaje.'],
 Level: ['Niveles', 'Etapas y condiciones de desbloqueo.'],
 Mission: ['Misiones', 'Actividades y objetivos de soporte técnico.'],
 MissionAttempt: ['Intentos de misión', 'Resultados reportados y su estado de revisión.'],
 Progress: ['Progreso', 'Experiencia, misiones y logros asociados a una identidad.'],
 UserProfile: ['Perfiles', 'Datos básicos de perfil asociados a una identidad.'],
};
const descriptions = {
 _id:'Identificador asignado por MongoDB.',createdAt:'Fecha de creación generada por Mongoose.',updatedAt:'Fecha de última actualización generada por Mongoose.',
 subject:'Identificador del usuario emitido por el proveedor de identidad.',code:'Código de referencia.',title:'Título visible.',description:'Descripción del contenido.',xpReward:'Experiencia prevista como recompensa.',icon:'Icono identificado por una clave.',criteriaDescription:'Descripción del criterio para obtener el logro.',active:'Indica si el elemento está activo.',
 action:'Acción administrativa registrada.',entity:'Tipo de entidad afectada.',entityId:'Identificador de la entidad afectada.',occurredAt:'Fecha en que se registró la acción.',content:'Contenido de la guía.',category:'Categoría temática.',type:'Tipo de recurso.',order:'Orden de presentación.',published:'Indica si la guía está publicada.',
 unlockedByDefault:'Indica si el nivel está desbloqueado inicialmente.',requiredMissionCodes:'Códigos de misiones requeridas.',difficulty:'Dificultad de la misión.',duration:'Duración indicada como texto.',level:'Nivel asociado o nivel actual, según el modelo.',department:'Área relacionada con el incidente.',affectedUser:'Nombre o referencia de la persona afectada.',objectives:'Objetivos de la misión.',requirements:'Requisitos de la misión.',
 attemptId:'Identificador del intento para el usuario.',missionCode:'Código de la misión relacionada.',reportedOutcome:'Resultado informado por el cliente.',durationSeconds:'Duración informada en segundos.',status:'Estado de verificación del intento.',reviewedBy:'Identificador de la persona que revisó el intento.',reviewStartedAt:'Fecha en que comenzó la revisión.',reviewedAt:'Fecha de revisión.',awardedXp:'Experiencia concedida por el intento.',
 xp:'Experiencia acumulada.',nextLevelXp:'Meta de experiencia para el siguiente nivel.',completedMissionCodes:'Códigos de misiones completadas.',inProgressMissionCodes:'Códigos de misiones en curso.',specialties:'Especialidades y avance almacenados en el documento.',awardedAchievements:'Logros concedidos y fecha de concesión.',awardedAttemptIds:'Identificadores de intentos acreditados.',displayName:'Nombre visible del perfil.',email:'Correo electrónico del perfil.',name:'Nombre de la especialidad.',progress:'Avance de la especialidad entre 0 y 1.',awardedAt:'Fecha en que se concedió el logro.'
};
function detail(path, fullName) {
 const o=path.options || {}; const array=path.instance==='Array' || path.$isMongooseDocumentArray;
 const elementType=path.$isMongooseDocumentArray?'Documento':path.caster?.instance;
 const type=array ? `Lista${elementType ? ` de ${elementType}` : ''}` : path.instance;
 let defaultValue=o.default;
 if(array && defaultValue===undefined) defaultValue=[];
 if(typeof defaultValue==='function') defaultValue=fullName.endsWith('occurredAt')?'Fecha actual':undefined;
 return {name:fullName,type,required:Boolean(path.isRequired),description:descriptions[fullName.split('.').pop()]||'Campo definido en el esquema.',unique:Boolean(o.unique),indexed:Boolean(o.index),min:o.min??null,max:o.max??null,maxlength:o.maxlength??null,elementMaxlength:array?(path.caster?.options?.maxlength??null):null,enum:Array.isArray(o.enum)?o.enum:[],default:defaultValue===undefined?null:defaultValue,hasDefault:defaultValue!==undefined};
}
function collect(schema,prefix='') {
 const result=[];
 schema.eachPath((name,path)=>{
  if(name==='__v') return;
  const full=prefix+name; result.push(detail(path,full));
  if(path.$isMongooseDocumentArray && path.schema) result.push(...collect(path.schema,`${full}[].`));
 });
 return result;
}
const collections=Object.entries(labels).map(([model,[title,description]])=>{
 const m=models[model]; return {model,title,description,collection:m.collection.name,fields:collect(m.schema),indexes:m.schema.indexes().map(([fields,options])=>({fields,unique:Boolean(options.unique)}))};
});
const result={source,scope:'API móvil Node.js · modelos Mongoose',collections};
await writeFile(new URL('./datos.json',import.meta.url),JSON.stringify(result,null,2)+'\n');
console.log(`Generadas ${collections.length} colecciones y ${collections.reduce((n,c)=>n+c.fields.length,0)} entradas.`);
