import fs from "node:fs/promises";
import { Presentation, PresentationFile } from "@oai/artifact-tool";

const outDir = "C:/Users/jesus/Documents/Video_Juego/TI_-Soporte-en-Acci-n-/output/presentacion-devops";
const draftDir = "C:/Users/jesus/Documents/Video_Juego/TI_-Soporte-en-Acci-n-/tmp/presentation-monitoreo";
await fs.mkdir(outDir, { recursive: true });
await fs.mkdir(draftDir, { recursive: true });

const p = Presentation.create({ slideSize: { width: 1280, height: 720 } });
const C = { navy: "#09162C", blue: "#185AD4", cyan: "#00AABC", light: "#F6F8FC", white: "#FFFFFF", slate: "#344B64", muted: "#647B90", green: "#087C68", amber: "#AC6C00", red: "#B2343F" };
const lineNone = { style: "solid", fill: "none", width: 0 };

function box(slide, text, left, top, width, height, style = {}, fill = "none") {
  const s = slide.shapes.add({ geometry: "textbox", position: { left, top, width, height }, fill, line: lineNone });
  s.text = text;
  s.text.style = { fontFace: "Arial", color: C.navy, fontSize: "18pt", ...style };
  return s;
}
function rect(slide, left, top, width, height, fill, radius = false) {
  return slide.shapes.add({ geometry: radius ? "roundRect" : "rect", position: { left, top, width, height }, fill, line: lineNone });
}
function header(slide, number, title, subtitle) {
  slide.background.fill = C.light;
  rect(slide, 0, 0, 14, 720, C.cyan);
  box(slide, "TRABAJO FINAL  /  DEVOPS", 76, 28, 600, 24, { fontSize: "10pt", color: C.blue, bold: true });
  box(slide, title, 76, 65, 1110, 57, { fontSize: "29pt", bold: true });
  box(slide, subtitle, 78, 125, 1080, 36, { fontSize: "15pt", color: C.slate });
  rect(slide, 76, 654, 1120, 1, "#DCE5EF");
  box(slide, "TI: Soporte en Acción", 76, 673, 430, 22, { fontSize: "10pt", color: C.muted });
  box(slide, String(number).padStart(2, "0"), 1145, 673, 45, 22, { fontSize: "10pt", color: C.blue, bold:true, align: "right" });
}
function card(slide, title, body, left, top, width, height, accent = C.blue) {
  rect(slide, left, top, width, height, C.white, false);
  rect(slide, left, top, width, 5, accent, false);
  box(slide, title, left + 24, top + 24, width - 44, 36, { fontSize: "18pt", bold: true });
  box(slide, body, left + 24, top + 76, width - 44, height - 88, { fontSize: "14pt", color: C.slate });
}
function flowNode(slide, text, left, color) {
  rect(slide, left, 330, 180, 82, color, true);
  box(slide, text, left + 12, 350, 156, 38, { fontSize: "15pt", color: C.white, bold: true, align: "center" });
}

// 1 — cover
{ const s = p.slides.add(); s.background.fill = C.navy;
  const imagePath = "C:/Users/jesus/Documents/Video_Juego/TI_-Soporte-en-Acci-n-/docs/imagenes/09-primer-nivel.png";
  const imageBytes = await fs.readFile(imagePath);
  s.images.add({blob:imageBytes,contentType:"image/png",alt:"Ilustración conceptual del primer nivel de TI: Soporte en Acción",fit:"cover",position:{left:738,top:0,width:542,height:720}});
  rect(s, 0, 0, 14, 720, C.cyan);
  box(s, "PROYECTO INTEGRADOR  /  DEVOPS", 74, 65, 600, 25, { fontSize:"11pt",color:"#5EE8F1",bold:true });
  box(s, "TI: Soporte\nen Acción", 70, 145, 640, 150, { fontSize: "43pt", color: C.white, bold: true });
  rect(s, 76, 325, 72, 5, C.cyan);
  box(s, "Liberación y despliegue\nmediante DevOps", 76, 365, 620, 88, { fontSize: "27pt", color: "#C8F8FA", bold: true });
  box(s, "Demostración técnica  ·  5–8 minutos\nComponente propuesto: API + Docker", 78, 500, 605, 65, { fontSize: "17pt", color: "#D2DDEB" });
  box(s, "Imagen: ilustración conceptual del juego", 78, 677, 480, 20, { fontSize:"10pt", color:"#9FB2CA" });
  box(s, "Diagnóstico del repositorio  ·  9 diciembre 2026", 78, 640, 600, 25, { fontSize: "11pt", color: "#9FB2CA" }); }

// 2 — rubric
{ const s = p.slides.add(); header(s, 2, "Qué evalúa el trabajo final", "La mayor puntuación depende del pipeline y de la validación posterior al despliegue.");
  const rows = [["Pipeline automatizado", "30", C.blue], ["Pruebas y validación", "20", C.cyan], ["Entorno y versión", "15", C.slate], ["Monitoreo y mejora", "15", C.green], ["Ficha y evidencias", "10", C.amber], ["Demostración técnica", "10", C.red]];
  rows.forEach((r,i)=>{ const y=165+i*70; rect(s, 170,y,780,50,C.white,true); box(s,r[0],195,y+13,570,25,{fontSize:"16pt",bold:true}); rect(s,800,y,120,50,r[2],true); box(s,r[1]+" pts",812,y+13,95,25,{fontSize:"16pt",color:C.white,bold:true,align:"center"}); });
  card(s,"Alcance","Una unidad desplegable: API + Docker, una vez que la API sea ejecutable.",985,200,220,245,C.blue);
}

// 3 — evidence/current status
{ const s = p.slides.add(); header(s,3,"Estado actual: base útil, pero no demo desplegable", "Hallazgos confirmados mediante configuración y archivos del repositorio.");
  card(s,"Existe", "• Repositorio Git y ramas\n• Juego Unity 6 con escenas, misiones, UI, guardado y tickets\n• Docker Compose: MongoDB, Keycloak, Prometheus\n• Documentación DevOps y variables ejemplo",70,170,350,360,C.green);
  card(s,"Inconsistencias", "• README DevOps está desactualizado frente a Compose y Unity\n• Compose referencia una API que no existe aún\n• La documentación mezcla propuesta con implementación",465,170,350,360,C.amber);
  card(s,"No existe todavía", "• API Node ejecutable y Dockerfile\n• GitHub Actions / pipeline CI-CD\n• Evidencia de build, prueba y despliegue\n• Métricas reales y endpoint de salud probado",860,170,350,360,C.red);
  box(s,"Conclusión: no conviene presentar como “funcional” una cadena que aún no se puede ejecutar de punta a punta.",100,575,1060,35,{fontSize:"18pt",bold:true,color:C.red,align:"center"});
}

// 4 — architecture
{ const s = p.slides.add(); header(s,4,"Alcance propuesto para la entrega", "Una API mínima de salud es suficiente para demostrar el proceso sin ampliar el producto.");
  flowNode(s,"Cambio + versión",70,C.blue); flowNode(s,"CI: lint + test",300,C.cyan); flowNode(s,"Imagen Docker",530,C.slate); flowNode(s,"Deploy Compose",760,C.green); flowNode(s,"Smoke test",990,C.amber);
  [250,480,710,940].forEach(x=>box(s,"→",x,347,38,30,{fontSize:"28pt",bold:true,color:C.muted,align:"center"}));
  card(s,"Unidad desplegable","API Node/Express con GET /health. Es pequeña, observable y compatible con el Compose actual.",105,175,475,145,C.blue);
  card(s,"Fuera de alcance","No hace falta completar Unity, Flutter o PWA. El trabajo evalúa la liberación de una versión estable.",700,175,475,145,C.slate);
  box(s,"Artefacto: imagen Docker etiquetada con commit/versión; despliegue: Docker Compose en un entorno de prueba.",160,480,960,40,{fontSize:"18pt",color:C.slate,align:"center"});
}

// 5 — pipeline
{ const s = p.slides.add(); header(s,5,"Pipeline que se debe mostrar", "El flujo cubre los cinco pasos solicitados por la actividad.");
  const steps=[["1","Push / tag","Cambio identificable"],["2","Instalar","Dependencias bloqueadas"],["3","Validar","Lint + pruebas HTTP"],["4","Construir","Imagen Docker"],["5","Desplegar y verificar","Compose + GET /health"]];
  steps.forEach((x,i)=>{ const left=70+i*230; rect(s,left,185,190,255,C.white,true); rect(s,left,185,190,55,[C.blue,C.cyan,C.slate,C.green,C.amber][i],true); box(s,x[0],left+20,198,34,25,{fontSize:"18pt",color:C.white,bold:true}); box(s,x[1],left+18,265,154,38,{fontSize:"17pt",bold:true,align:"center"}); box(s,x[2],left+18,330,154,60,{fontSize:"13pt",color:C.slate,align:"center"}); if(i<4) box(s,"→",left+194,290,28,25,{fontSize:"22pt",color:C.muted,bold:true}); });
  box(s,"Archivo requerido: .github/workflows/api-release.yml. Hoy no está presente en el repositorio.",150,520,980,32,{fontSize:"17pt",color:C.red,bold:true,align:"center"});
}

// 6 — tests and evidence
{ const s = p.slides.add(); header(s,6,"Pruebas y evidencias que debes llevar", "No basta con tener la configuración: la demostración pide resultados verificables.");
  card(s,"Antes del despliegue","1. npm ci\n2. lint\n3. prueba GET /health\n4. build de imagen\nGuardar la ejecución verde del workflow.",90,180,330,320,C.blue);
  card(s,"Verificación posterior","1. docker compose ps\n2. curl /health\n3. respuesta esperada 200\n4. logs de API sin errores\n5. captura con hora y versión",475,180,330,320,C.green);
  card(s,"Evidencias a entregar","• enlace al run de Actions\n• logs de prueba y despliegue\n• URL o comando de acceso\n• captura de Prometheus\n• registro de reversión ensayada",860,180,330,320,C.amber);
  box(s,"Regla: no incluir capturas simuladas ni métricas inventadas. Si no se ejecutó, preséntalo como pendiente.",140,560,1000,32,{fontSize:"17pt",color:C.red,bold:true,align:"center"});
}

// 7 — monitoring and rollback
{ const s = p.slides.add(); header(s,7,"Operación: tres indicadores y una reversión", "Propuesta alineada con el PDF; deben volverse mediciones reales durante la prueba.");
  card(s,"SLI 1 · Disponibilidad","GET /health exitoso\nObjetivo: ≥ 99%\nAlerta: 2 fallos consecutivos",90,185,330,250,C.green);
  card(s,"SLI 2 · Latencia","p95 de peticiones HTTP\nObjetivo: ≤ 2 s\nAlerta: supera el umbral 5 min",475,185,330,250,C.cyan);
  card(s,"SLI 3 · Calidad","Tasa de respuestas 5xx\nObjetivo: < 1%\nAlerta: investigar y revertir",860,185,330,250,C.red);
  rect(s,130,500,1020,94,C.navy,false); box(s,"REVERSIÓN",160,519,200,24,{fontSize:"12pt",color:"#67E8F9",bold:true}); box(s,"Versión anterior → comprobar /health → registrar el incidente",160,551,930,30,{fontSize:"17pt",color:C.white,bold:true});
}

// Monitoreo — imagen conceptual existente
{ const s = p.slides.add(); header(s,8,"Arquitectura de monitoreo del proyecto", "Ilustración conceptual del proyecto: arquitectura y herramientas propuestas.");
  const imagePath = "C:/Users/jesus/Documents/Video_Juego/TI_-Soporte-en-Acci-n-/docs/imagenes/Arquitectura TI educativa con Grafana.png";
  const imageBytes = await fs.readFile(imagePath);
  s.images.add({blob:imageBytes,contentType:"image/png",alt:"Diagrama conceptual del proyecto con Prometheus y Grafana",fit:"contain",position:{left:78,top:172,width:850,height:465}});
  card(s,"Monitoreo","Prometheus recopila métricas. Grafana permite visualizar paneles y alertas. La imagen muestra la arquitectura prevista, no una captura real.",955,210,245,290,C.cyan);
  box(s,"Compose configura Prometheus. Su funcionamiento no se comprobó en esta revisión.",955,525,245,100,{fontSize:"13pt",color:C.slate});
}

// Flujo propuesto: objetos editables
{ const s = p.slides.add(); header(s,9,"Así se propone observar el servicio", "Flujo de monitoreo propuesto; sin datos medidos ni paneles verificados.");
  const nodes=[["01","API / servicio","Expone salud y métricas",C.blue],["02","Prometheus","Recoge y almacena",C.cyan],["03","Grafana","Visualiza indicadores",C.green],["04","Responsable","Revisa y responde",C.slate]];
  nodes.forEach((n,i)=>{const x=70+i*295;rect(s,x,230,250,210,C.white,false);rect(s,x,230,250,6,n[3]);box(s,n[0],x+22,255,60,35,{fontSize:"20pt",color:n[3],bold:true});box(s,n[1],x+22,315,206,32,{fontSize:"19pt",bold:true});box(s,n[2],x+22,365,206,42,{fontSize:"14pt",color:C.slate});if(i<3)box(s,"→",x+255,314,36,35,{fontSize:"24pt",color:C.muted,bold:true});});
  rect(s,70,500,1135,90,C.navy,false);box(s,"EVIDENCIA PENDIENTE",95,516,310,24,{fontSize:"12pt",color:"#67E8F9",bold:true});box(s,"Añadir capturas reales de paneles, estado del servicio y métricas después de ejecutar el despliegue.",95,548,1055,32,{fontSize:"16pt",color:C.white});
}

// Plan / cierre
{ const s = p.slides.add(); header(s,10,"Plan de cierre antes de presentar", "Orden de trabajo recomendado para convertir el material en una demostración aprobable.");
  const tasks=[["1","Hacer ejecutable la API mínima","Alta"],["2","Añadir Dockerfile y validar Compose","Alta"],["3","Crear GitHub Actions: test → build → deploy → smoke test","Alta"],["4","Registrar logs y 3 métricas reales","Media"],["5","Redactar ficha técnica y ensayar rollback","Media"]];
  tasks.forEach((x,i)=>{ const y=160+i*78; rect(s,115,y,990,58,C.white,true); rect(s,115,y,60,58,[C.blue,C.cyan,C.green,C.amber,C.slate][i],true); box(s,x[0],132,y+16,25,22,{fontSize:"16pt",color:C.white,bold:true,align:"center"}); box(s,x[1],200,y+16,680,24,{fontSize:"16pt",bold:true}); box(s,x[2],920,y+16,140,24,{fontSize:"15pt",color:x[2]==="Alta"?C.red:C.amber,bold:true,align:"right"}); });
  box(s,"Guion sugerido: 1 min contexto · 2 min pipeline · 2 min despliegue/pruebas · 1 min monitoreo/reversión · 1 min decisiones y cierre.",115,590,1000,42,{fontSize:"16pt",color:C.slate,align:"center"});
}

for (const [i, slide] of p.slides.items.entries()) {
  const png = await p.export({ slide, format: "png", scale: 1 });
  await fs.writeFile(`${draftDir}/slide-${String(i+1).padStart(2,"0")}.png`, new Uint8Array(await png.arrayBuffer()));
}
const pptx = await PresentationFile.exportPptx(p);
await pptx.save(`${outDir}/TI-Soporte-en-Accion-DevOps-monitoreo.pptx`);
const montage = await p.export({ format: "webp", montage: true });
await fs.writeFile(`${draftDir}/montage.webp`, new Uint8Array(await montage.arrayBuffer()));
