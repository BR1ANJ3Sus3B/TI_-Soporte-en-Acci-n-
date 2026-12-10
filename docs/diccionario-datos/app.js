const iconByModel={Achievement:'✦',AdminAudit:'▤',Guide:'▧',Level:'▥',Mission:'◎',MissionAttempt:'↻',Progress:'◴',UserProfile:'♙'};
const $=selector=>document.querySelector(selector);
const escapeHtml=value=>String(value??'').replace(/[&<>"']/g,char=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[char]));
const normalize=value=>String(value??'').normalize('NFD').replace(/[\u0300-\u036f]/g,'').toLowerCase();
let data,mongoData,postgresData,database='mongo',selected='',requirement='all',activeTab='estructura',activeField='';
function preparePostgres(columns,keys){
 const tables=new Map();
 for(const row of columns){
  if(!tables.has(row.table_name))tables.set(row.table_name,{model:`pg:${row.table_name}`,title:row.table_name,collection:`public.${row.table_name}`,description:'Tabla interna de Keycloak observada en PostgreSQL. Consulta solo su estructura, no registros.',fields:[],indexes:[],keyRows:[]});
  const keyRows=keys.filter(k=>k.table_name===row.table_name&&k.column_name===row.column_name);
  tables.get(row.table_name).fields.push({name:row.column_name,type:row.data_type,required:row.is_nullable==='NO',description:'Columna del esquema de Keycloak; significado específico no verificado.',unique:false,indexed:false,min:null,max:null,maxlength:row.character_maximum_length===null?null:Number(row.character_maximum_length),elementMaxlength:null,enum:[],hasDefault:false,default:null,keys:keyRows.map(k=>k.constraint_type==='p'?'Clave primaria':k.constraint_type==='f'?'Clave foránea':'Restricción única')});
 }
 for(const key of keys)if(tables.has(key.table_name))tables.get(key.table_name).keyRows.push(key);
 return {source:'09 dic 2026',collections:[...tables.values()]};
}
function useDatabase(value){
 database=value;data=value==='postgres'?postgresData:mongoData;selected=value==='postgres'?(data.collections.find(c=>c.model==='pg:user_entity')||data.collections[0])?.model:(data.collections.find(c=>c.model==='Mission')||data.collections[0])?.model;
 requirement='all';activeTab='estructura';activeField='';$('#search').value='';
 document.querySelectorAll('[data-database]').forEach(b=>b.setAttribute('aria-pressed',String(b.dataset.database===value)));
 $('#collection-count').textContent=data.collections.length;$('#field-count').textContent=data.collections.reduce((sum,c)=>sum+c.fields.length,0);$('#source-ref').textContent=data.source;
 $('#collection-label').textContent=value==='postgres'?'Tablas':'Colecciones';$('#database-name').textContent=value==='postgres'?'PostgreSQL':'MongoDB';$('#database-subtitle').textContent=value==='postgres'?'Keycloak · Neon':'API móvil · Mongoose';$('#scope-label').textContent=value==='postgres'?'KEYCLOAK · POSTGRESQL':'API MÓVIL · MONGOOSE';$('#sidebar-label').textContent=value==='postgres'?'TABLAS':'COLECCIONES';
 $('#scope-notice').textContent=value==='postgres'?'Metadatos del esquema public de PostgreSQL en Neon, consultados el 9 de diciembre de 2026. Son tablas internas de Keycloak; no muestran registros, contraseñas ni valores predeterminados. Pueden cambiar con las migraciones de Keycloak.':'Este diccionario describe los esquemas de la API móvil, no el contenido real de tu base ni los documentos de Firebase. No incluye contraseñas ni datos de usuarios. Los nombres en inglés son los usados por el código.';
 $('#search').placeholder=value==='postgres'?'Buscar tabla o columna':'Buscar colección o campo';
 render();
}
function matches(collection,term){return normalize([collection.title,collection.model,collection.collection,collection.description,...collection.fields.flatMap(f=>[f.name,f.description,f.type])].join(' ')).includes(term)}
function constraints(field){
 const result=[];
 if(field.unique)result.push('Único');
 if(field.indexed)result.push('Indexado');
 if(field.keys?.length)result.push(...new Set(field.keys));
 if(field.min!==null)result.push(`Mín. ${field.min}`);
 if(field.max!==null)result.push(`Máx. ${field.max}`);
 if(field.maxlength!==null)result.push(`Hasta ${field.maxlength} caracteres`);
 if(field.elementMaxlength!==null)result.push(`Hasta ${field.elementMaxlength} caracteres por elemento`);
 if(field.enum.length)result.push(`Valores: ${field.enum.join(', ')}`);
 if(field.hasDefault)result.push(`Por defecto: ${field.default===''?'texto vacío':JSON.stringify(field.default)}`);
 return result.length?result.map(escapeHtml).join('<br>'):'—';
}
function render(){
 const term=normalize($('#search').value.trim());
 const visible=data.collections.filter(c=>matches(c,term));
 if(!visible.some(c=>c.model===selected)) selected=visible[0]?.model||'';
 $('#filtered-count').textContent=String(visible.length);
 $('#collection-list').innerHTML=visible.length?visible.map(c=>`<button type="button" class="collection-button" data-model="${escapeHtml(c.model)}" aria-pressed="${c.model===selected}"><span class="collection-icon" aria-hidden="true">${iconByModel[c.model]||'◇'}</span><span><strong>${escapeHtml(c.title)}</strong><small>${escapeHtml(c.collection)} · ${c.fields.length} campos</small></span><span class="arrow">›</span></button>`).join(''):'<p class="empty">No encontramos coincidencias.</p>';
 const current=visible.find(c=>c.model===selected);
 if(!current){$('#detail').innerHTML='<div class="empty">Prueba otro nombre de colección o campo.</div>';return}
 const collectionMatch=normalize([current.title,current.model,current.collection].join(' ')).includes(term);
 const fields=current.fields.filter(f=>(requirement==='all'||(requirement==='required'?f.required:!f.required))&&(!term||collectionMatch||normalize([f.name,f.description,f.type].join(' ')).includes(term)));
 const selectedField=fields.find(f=>f.name===activeField)||fields[0];
 if(selectedField) activeField=selectedField.name;
 const presence=f=>database==='postgres'?(f.required?'No admite NULL':'Admite NULL'):(f.required?'Obligatorio':'Opcional');
 const rows=fields.map(f=>`<tr><td><button type="button" class="field-select" data-field="${escapeHtml(f.name)}" aria-pressed="${f.name===activeField}">${escapeHtml(f.name)}</button><span class="description">${escapeHtml(f.description)}</span></td><td><span class="type">${escapeHtml(f.type)}</span></td><td><span class="${f.required?'required':'optional'}">${presence(f)}</span></td><td class="constraints">${constraints(f)}</td></tr>`).join('');
 const indexes=current.indexes.map(i=>`<p>${escapeHtml(Object.entries(i.fields).map(([field,dir])=>`${field}: ${dir}`).join(' · '))}${i.unique?' <b>· único</b>':''}</p>`).join('');
 const groupedKeys=Object.values((current.keyRows||[]).reduce((acc,key)=>{const item=acc[key.constraint_name]||={name:key.constraint_name,type:key.constraint_type,columns:[],references:[]};item.columns.push(key.column_name);if(key.referenced_table)item.references.push(`${key.referenced_table}.${key.referenced_column}`);return acc},{}));
 const info=database==='postgres'?{module:'Almacenamiento interno de Keycloak',usage:'Esta tabla pertenece al esquema observado de Keycloak en PostgreSQL. Su acceso y migración corresponden a Keycloak.',routes:['Uso interno de Keycloak; no se identificó una ruta pública específica para esta tabla.'],rules:groupedKeys.length?groupedKeys.map(k=>`${k.type==='p'?'Clave primaria':k.type==='f'?'Clave foránea':'Restricción única'} ${k.name}: ${k.columns.join(', ')}`):['No se encontraron claves primarias, foráneas o restricciones únicas en la consulta de metadatos.'],relations:groupedKeys.filter(k=>k.type==='f').map(k=>`${k.columns.join(', ')} → ${k.references.join(', ')} (${k.name})`)}:catalogDetails[current.model];
 const tabs=[['estructura','Estructura'],['reglas','Reglas e índices'],['relaciones','Relaciones'],['ejemplo','Ejemplo'],['uso','Uso en el sistema']];
 const list=items=>`<ul class="info-list">${items.map(item=>`<li>${escapeHtml(item)}</li>`).join('')}</ul>`;
 let content='';
 if(activeTab==='estructura') content=`<div class="detail-controls"><div><h4>Estructura de la ${database==='postgres'?'tabla':'colección'}</h4><p>${fields.length} de ${current.fields.length} campos${database==='postgres'?' · nulabilidad observada':' · [] indica elementos de una lista'}</p></div><label><span class="sr-only">Filtrar por obligación</span><select id="requirement"><option value="all">Todos los campos</option><option value="required">${database==='postgres'?'No admite NULL':'Obligatorios'}</option><option value="optional">${database==='postgres'?'Admite NULL':'Opcionales'}</option></select></label></div>${fields.length?`<div class="table-wrap"><table><thead><tr><th>Campo / descripción</th><th>Tipo</th><th>${database==='postgres'?'Nulabilidad':'Presencia'}</th><th>Restricciones y valores</th></tr></thead><tbody>${rows}</tbody></table></div>`:'<div class="empty">No hay campos que coincidan con estos filtros.</div>'}${selectedField?`<section class="field-detail"><p class="eyebrow">CAMPO SELECCIONADO</p><h4>${escapeHtml(selectedField.name)}</h4><p>${escapeHtml(selectedField.description)}</p><div><span>Tipo: <b>${escapeHtml(selectedField.type)}</b></span><span>${database==='postgres'?'Nulabilidad':'Presencia'}: <b>${presence(selectedField)}</b></span><span>Restricciones: <b>${constraints(selectedField)}</b></span></div></section>`:''}`;
 if(activeTab==='reglas') content=database==='postgres'?`<h4>Claves y restricciones declaradas</h4><p class="section-note">Se consultaron claves primarias, foráneas y restricciones únicas. No se recopilaron valores predeterminados, restricciones CHECK ni el inventario completo de índices.</p>${list(info.rules)}`:`<h4>Reglas y validaciones</h4><p class="section-note">Resumen del esquema y las rutas de la API; las reglas pueden evolucionar.</p>${list(info.rules)}<div class="index-box"><h4>Índices declarados en el esquema</h4>${indexes||'<p>No hay índices adicionales declarados en el esquema.</p>'}</div><p class="section-note">MongoDB genera un índice único para el identificador <code>_id</code>; los índices anteriores provienen de Mongoose.</p>`;
 if(activeTab==='relaciones') content=database==='postgres'?`<h4>Claves foráneas declaradas</h4><p class="section-note">Relaciones obtenidas del catálogo de PostgreSQL para esta tabla.</p>${info.relations.length?list(info.relations):'<p class="section-note">No se encontraron claves foráneas salientes para esta tabla.</p>'}`:`<h4>Relaciones del modelo</h4><p class="section-note">Son relaciones lógicas por identificadores o códigos, no claves foráneas SQL. El esquema no garantiza por sí solo que la referencia exista.</p>${list(info.relations)}`;
 if(activeTab==='ejemplo') content=database==='postgres'?'<h4>Ejemplo de registro</h4><p class="section-note">No se consultaron ni incluyeron registros reales. Estas tablas son internas de Keycloak y pueden contener información sensible.</p>':`<h4>Ejemplo de documento</h4><p class="section-note">Datos ficticios para entender la estructura. Los identificadores y fechas automáticos pueden omitirse al crear un documento. No representa un registro real.</p><pre class="json-example"><code>${escapeHtml(JSON.stringify(info.example,null,2))}</code></pre>`;
 if(activeTab==='uso') content=`<h4>${escapeHtml(info.module)}</h4><p class="section-note">${escapeHtml(info.usage)}</p><h4>Rutas o procesos relacionados</h4>${list(info.routes)}<p class="section-note">${database==='postgres'?'El esquema es administrado por Keycloak y puede cambiar entre versiones.':'Las rutas administrativas o privadas requieren los permisos correspondientes. Firebase y la PWA pueden tener modelos propios.'}</p>`;
 $('#detail').innerHTML=`<div class="detail-head"><div class="detail-top"><div class="detail-title"><span class="detail-icon" aria-hidden="true">${iconByModel[current.model]||'◇'}</span><div><h3>${escapeHtml(current.title)}</h3><p>${database==='postgres'?'Tabla PostgreSQL':`Modelo ${escapeHtml(current.model)}`} · ${current.fields.length} campos</p></div></div><span class="collection-code">${escapeHtml(current.collection)}</span></div><p class="detail-description">${escapeHtml(current.description)}</p></div><div class="detail-tabs" role="group" aria-label="Secciones de la colección">${tabs.map(([id,label])=>`<button type="button" data-tab="${id}" aria-pressed="${id===activeTab}">${label}</button>`).join('')}</div><div class="detail-content">${content}</div>`;
 if($('#requirement')) {$('#requirement').value=requirement;$('#requirement').addEventListener('change',event=>{requirement=event.target.value;render()})}
}
$('#collection-list').addEventListener('click',event=>{const button=event.target.closest('[data-model]');if(!button)return;selected=button.dataset.model;requirement='all';activeTab='estructura';activeField='';render()});
$('#detail').addEventListener('click',event=>{const tab=event.target.closest('[data-tab]');const field=event.target.closest('[data-field]');if(tab){activeTab=tab.dataset.tab;render()}else if(field){activeField=field.dataset.field;render();document.querySelector('.field-detail')?.scrollIntoView({block:'nearest'})}});
$('#search').addEventListener('input',render);
document.addEventListener('keydown',event=>{if(event.key==='/'&&!/INPUT|TEXTAREA|SELECT/.test(document.activeElement.tagName)){event.preventDefault();$('#search').focus()}});
document.querySelectorAll('[data-database]').forEach(b=>b.addEventListener('click',()=>useDatabase(b.dataset.database)));
Promise.all(['datos.json','postgres-columnas.json','postgres-claves.json'].map(url=>fetch(url).then(response=>{if(!response.ok)throw new Error('No se pudieron cargar los datos.');return response.json()}))).then(([mongo,columns,keys])=>{
 mongoData=mongo;postgresData=preparePostgres(columns,keys);useDatabase('mongo');
}).catch(()=>{$('#detail').innerHTML='<div class="empty">No se pudo cargar el diccionario. Ábrelo desde GitHub Pages o un servidor local.</div>'});
