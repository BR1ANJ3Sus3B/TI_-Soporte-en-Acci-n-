import fs from "node:fs/promises";
import path from "node:path";
import { pathToFileURL } from "node:url";
import { Presentation, PresentationFile } from "@oai/artifact-tool";

const workspaceDir = process.cwd();
const skillDir = "C:/Users/jesus/.codex/plugins/cache/openai-primary-runtime/presentations/26.1209.12334/skills/presentations";
const outDir = path.join(workspaceDir, "output");
const stageDir = path.join(workspaceDir, ".codex-finalizer");
const finalPath = path.join(outDir, "TI_Soporte_en_Accion_presentacion_con_Keycloak_final.pptx");
await fs.mkdir(outDir, { recursive: true });
await fs.mkdir(stageDir, { recursive: true });

const { finalizePresentation } = await import(pathToFileURL(path.join(skillDir, "container_tools/artifact_tool_utils.mjs")).href);
const deck = Presentation.create({ slideSize: { width: 1280, height: 720 } });

const C = { bg: "#09111F", panel: "#111D32", cyan: "#21D4D4", blue: "#3B82F6", magenta: "#F15BB5", yellow: "#FEE440", white: "#F7FAFC", muted: "#A9B8CF", line: "#263C5A", green: "#44D7A8" };
const img = (name) => path.join(workspaceDir, "docs", "imagenes", name);
const imageNames = ["image-gen-2(6).png", "01-publico-objetivo.png", "09-primer-nivel.png", "Arquitectura TI educativa con Grafana.png", "13-pantalla-1-inicio-de-sesion.png", "16-pantalla-4-misiones.png", "20-pantalla-8-progreso.png", "21-pantalla-9-perfil.png", "12-canvas.png"];
const imageBytes = new Map(await Promise.all(imageNames.map(async (name) => [name, await fs.readFile(img(name))])));

function box(slide, text, left, top, width, height, style = {}) {
  const s = slide.shapes.add({ geometry: "textbox", position: { left, top, width, height }, fill: "none", line: { style: "solid", fill: "none", width: 0 } });
  s.text = text;
  s.text.style = { fontFamily: "Arial", fontSize: "18pt", color: C.white, ...style };
  return s;
}
function rect(slide, left, top, width, height, fill, radius = false) {
  return slide.shapes.add({ geometry: radius ? "roundRect" : "rect", position: { left, top, width, height }, fill, line: { style: "solid", fill: fill, width: 0 } });
}
function title(slide, heading, sub = "") {
  box(slide, heading, 64, 42, 940, 54, { fontSize: "30pt", bold: true });
  if (sub) box(slide, sub, 66, 100, 1080, 30, { fontSize: "14pt", color: C.muted });
  rect(slide, 64, 136, 1152, 3, C.cyan);
}
function footer(slide, n, source = "Fuente: documentación del repositorio · TI: Soporte en Acción") {
  box(slide, source, 64, 680, 980, 18, { fontSize: "9pt", color: C.muted, italic: true });
  box(slide, String(n).padStart(2, "0"), 1165, 674, 50, 25, { fontSize: "12pt", color: C.cyan, bold: true });
}
function bullet(slide, text, x, y, w, color = C.white) {
  box(slide, "•", x, y, 18, 25, { fontSize: "18pt", color: C.cyan, bold: true });
  box(slide, text, x + 22, y, w - 22, 48, { fontSize: "15pt", color });
}
function addImage(slide, file, left, top, width, height) {
  slide.images.add({ blob: imageBytes.get(file), contentType: "image/png", alt: "Ilustración del proyecto", fit: "cover", position: { left, top, width, height } });
}
function slideBase() { const s = deck.slides.add(); s.background.fill = C.bg; return s; }

// 1 Cover
{ const s = slideBase(); rect(s, 0, 0, 1280, 720, C.bg); rect(s, 0, 0, 30, 720, C.cyan); rect(s, 690, 0, 590, 720, "#0D2139");
  addImage(s, "image-gen-2(6).png", 760, 80, 430, 430);
  box(s, "PROYECTO INTEGRADOR", 70, 100, 530, 30, { fontSize: "15pt", bold: true, color: C.cyan });
  box(s, "TI: Soporte\nen Acción", 68, 150, 590, 160, { fontSize: "44pt", bold: true });
  box(s, "Videojuego educativo para practicar soporte de TI mediante misiones, datos compartidos y aplicaciones complementarias", 70, 335, 535, 95, { fontSize: "20pt", color: C.muted });
  box(s, "Brian Jesús Mendoza Márquez · 230308", 70, 550, 510, 30, { fontSize: "15pt", color: C.white });
  box(s, "Documento de diseño y alcance", 70, 590, 380, 26, { fontSize: "13pt", color: C.yellow, italic: true });
  box(s, "Unity · Flutter · React PWA · API REST · MongoDB", 70, 645, 570, 25, { fontSize: "13pt", color: C.cyan }); }

// 2 Context
{ const s = slideBase(); title(s, "Una experiencia para aprender TI en un contexto laboral", "El jugador afronta incidentes inspirados en situaciones reales de soporte técnico");
  addImage(s, "01-publico-objetivo.png", 760, 178, 390, 390);
  box(s, "El problema", 70, 180, 420, 30, { fontSize: "18pt", bold: true, color: C.cyan });
  bullet(s, "Los estudiantes necesitan practicar conocimientos técnicos antes de enfrentarse a escenarios laborales.", 70, 230, 580);
  bullet(s, "Los docentes necesitan visualizar el avance y las áreas de mejora de cada estudiante.", 70, 320, 580);
  bullet(s, "El aprendizaje mejora cuando la teoría se convierte en decisiones y consecuencias dentro de una misión.", 70, 410, 580);
  footer(s, 2); }

// 3 Value
{ const s = slideBase(); title(s, "El producto combina simulación, consulta y seguimiento", "Una misma cuenta conecta el juego con las aplicaciones móviles y web");
  const items = [["JUGAR", "Resolver incidentes, explorar la oficina y dialogar con personajes", C.cyan], ["APRENDER", "Consultar misiones, guías y conceptos de soporte, hardware y redes", C.magenta], ["SEGUIR", "Visualizar progreso, experiencia, logros y resultados", C.yellow]];
  items.forEach((it,i)=>{ const x=70+i*385; rect(s,x,200,330,300,C.panel,true); rect(s,x,200,330,8,it[2]); box(s,it[0],x+28,235,250,35,{fontSize:"20pt",bold:true,color:it[2]}); box(s,it[1],x+28,295,274,120,{fontSize:"17pt",color:C.white}); });
  footer(s,3); }

// 4 Story & gameplay
{ const s = slideBase(); title(s, "Alex convierte cada incidente en una oportunidad de aprendizaje", "Primer nivel propuesto: “El Primer Día”, con la misión de ayudar a Sofía");
  addImage(s, "09-primer-nivel.png", 710, 170, 445, 355);
  box(s, "Narrativa", 70, 180, 250, 30, { fontSize: "18pt", bold: true, color: C.magenta });
  bullet(s, "Alex es un técnico junior que inicia su trabajo en NovaTech Solutions.",70,230,540);
  bullet(s, "Explora, conversa con NPC y obtiene pistas para diagnosticar cada ticket.",70,315,540);
  bullet(s, "La primera misión cubre el acceso de Sofía: investigar, resolver y cerrar el ticket.",70,400,540);
  footer(s,4); }

// 5 Scope
{ const s = slideBase(); title(s, "El MVP se concentra en una misión completa y resultados compartidos", "El alcance inicial busca demostrar la integración antes de ampliar niveles y roles");
  const steps=[["1", "Diseño", "Pantallas, flujo, datos y permisos definidos"],["2", "Servicios", "Acceso, catálogo y progreso"],["3", "Misión Unity", "Sofía: inicio a registro del resultado"],["4", "Apps", "Flutter y PWA consultan el avance"],["5", "Integración", "Pruebas, correcciones y demostración"]];
  steps.forEach((a,i)=>{ const x=55+i*240; rect(s,x,230,205,195,C.panel,true); box(s,a[0],x+20,252,46,44,{fontSize:"27pt",bold:true,color:C.cyan}); box(s,a[1],x+20,310,165,28,{fontSize:"17pt",bold:true}); box(s,a[2],x+20,355,164,74,{fontSize:"13pt",color:C.muted}); if(i<4) box(s,"→",x+207,312,34,34,{fontSize:"22pt",color:C.magenta,bold:true});});
  footer(s,5); }

// 6 Architecture
{ const s = slideBase(); title(s, "La arquitectura centraliza identidad, progreso y contenido", "Las tres plataformas consultan una API; la base de datos no se expone directamente");
  addImage(s, "Arquitectura TI educativa con Grafana.png", 705, 165, 460, 390);
  [["Unity + C#", "Juego, escenas, diálogos y envío de resultados"],["Flutter + Dart", "Misiones, guías y progreso en móvil"],["React PWA", "Panel del jugador y administración"],["API REST + MongoDB", "Autorización, reglas y datos comunes"]].forEach((a,i)=>{let y=175+i*94;rect(s,65,y,540,72,C.panel,true);box(s,a[0],85,y+14,180,25,{fontSize:"15pt",bold:true,color:C.cyan});box(s,a[1],270,y+14,310,36,{fontSize:"13pt",color:C.white});});
  footer(s,6); }

// 7 Data & security
{ const s = slideBase(); title(s, "Los resultados se sincronizan una sola vez y respetan los permisos", "La API valida identidad, rol y propiedad del recurso en cada solicitud");
  const entities=["Usuario", "Misión", "Intento", "Progreso", "Guía"];
  entities.forEach((e,i)=>{let x=80+i*220;rect(s,x,205,180,70,i===2?C.magenta:C.panel,true);box(s,e,x+20,228,140,26,{fontSize:"16pt",bold:true,color:i===2?C.bg:C.white}); if(i<4)box(s,"→",x+185,226,35,28,{fontSize:"20pt",color:C.cyan,bold:true});});
  bullet(s, "El servidor verifica requisitos de misión e idempotencia antes de otorgar XP.", 80, 350, 1040);
  bullet(s, "Un jugador sólo consulta sus propios resultados; la administración se restringe por rol.", 80, 425, 1040);
  bullet(s, "Si falla la conexión, Unity conserva el intento pendiente y lo reintenta con el mismo identificador.", 80, 500, 1040);
  footer(s,7); }

// 8 User experience
{ const s = slideBase(); title(s, "20 interfaces documentan el recorrido principal del jugador", "El diseño incluye acceso, misiones, juego, inventario, progreso, logros y perfil");
  addImage(s, "13-pantalla-1-inicio-de-sesion.png", 65, 180, 220, 310); addImage(s, "16-pantalla-4-misiones.png", 335, 180, 220, 310); addImage(s, "20-pantalla-8-progreso.png", 605, 180, 220, 310); addImage(s, "21-pantalla-9-perfil.png", 875, 180, 220, 310);
  box(s,"Acceso",110,520,150,22,{fontSize:"14pt",bold:true,color:C.cyan}); box(s,"Misiones",378,520,150,22,{fontSize:"14pt",bold:true,color:C.cyan}); box(s,"Progreso",648,520,150,22,{fontSize:"14pt",bold:true,color:C.cyan}); box(s,"Perfil",925,520,150,22,{fontSize:"14pt",bold:true,color:C.cyan});
  footer(s,8,"Fuente: docs/practica_navegacion y documentación del proyecto"); }

// 9 Roles
{ const s = slideBase(); title(s, "Los permisos separan claramente la experiencia del jugador y la administración", "El registro público crea jugadores; los privilegios se asignan mediante un procedimiento controlado");
  const roles=[["Jugador","Juega, consulta guías y ve su propio progreso",C.cyan],["Administrador","Gestiona misiones, guías, cuentas y roles",C.magenta],["Docente / evaluador","Ampliación posterior: consulta grupos autorizados",C.yellow]];
  roles.forEach((r,i)=>{let y=185+i*120;rect(s,85,y,1070,92,C.panel,true);rect(s,85,y,15,92,r[2]);box(s,r[0],125,y+20,280,30,{fontSize:"18pt",bold:true,color:r[2]});box(s,r[1],425,y+20,650,40,{fontSize:"16pt",color:C.white});});
  footer(s,9); }

// 10 quality & devops
{ const s = slideBase(); title(s, "La documentación define una ruta de entrega y operación", "DevOps, CI/CD, contenedores y monitoreo son propuestas; no se presentan como resultados ya implementados");
  const entries=[["Control de versiones","main, develop, feature/* y fix/*",C.green],["Calidad y despliegue","GitHub Actions y Docker Compose propuestos",C.cyan],["Observabilidad","Métricas, Prometheus y Grafana propuestos",C.magenta],["Seguridad","Variables de entorno, hash de contraseñas y autorización en API",C.yellow]];
  entries.forEach((e,i)=>{let x=70+(i%2)*570,y=190+Math.floor(i/2)*160;rect(s,x,y,520,120,C.panel,true);box(s,e[0],x+28,y+22,430,28,{fontSize:"18pt",bold:true,color:e[2]});box(s,e[1],x+28,y+64,450,30,{fontSize:"15pt",color:C.white});});
  footer(s,10,"Fuente: docs/devops y documentación del proyecto"); }

// 11 implementation state
{ const s = slideBase(); title(s, "El repositorio evidencia un proyecto en construcción", "Esta presentación distingue evidencia actual de alcance y propuestas documentadas");
  const rows=[["Implementado parcialmente","Unity 6, URP 2D, recursos y PlayerMovement.cs",C.green],["Documentado / pendiente","Flutter, PWA, API, MongoDB y configuración DevOps",C.yellow],["Diseñado para etapa posterior","Niveles adicionales, rol docente, pagos, chat y multijugador",C.magenta]];
  rows.forEach((r,i)=>{let y=190+i*125;rect(s,75,y,1080,94,C.panel,true);rect(s,75,y,230,94,r[2]);box(s,r[0],95,y+30,190,25,{fontSize:"15pt",bold:true,color:C.bg});box(s,r[1],340,y+26,740,45,{fontSize:"16pt",color:C.white});});
  footer(s,11); }

// 12 Closing
{ const s = slideBase(); title(s, "Keycloak y la identidad compartida", "Uso propuesto: proveedor de autenticación y roles; su configuración aún está pendiente de implementación");
  rect(s, 74, 185, 310, 280, C.panel, true); box(s, "¿Dónde se utiliza?", 105, 215, 240, 32, { fontSize: "19pt", bold: true, color: C.cyan });
  box(s, "Unity\nInicio de sesión del jugador", 110, 285, 210, 52, { fontSize: "13pt", bold: true });
  box(s, "Flutter y PWA\nAcceso a misiones, guía y progreso", 110, 365, 230, 60, { fontSize: "13pt", bold: true });
  rect(s, 465, 185, 310, 280, C.panel, true); box(s, "¿Por qué se ocupa?", 495, 215, 240, 32, { fontSize: "19pt", bold: true, color: C.magenta });
  box(s, "Una sola identidad\nLa misma cuenta funciona en juego, móvil y PWA", 500, 285, 235, 62, { fontSize: "13pt", bold: true });
  box(s, "Roles controlados\nJugador y administrador reciben permisos distintos", 500, 375, 235, 62, { fontSize: "13pt", bold: true });
  rect(s, 855, 185, 310, 280, C.panel, true); box(s, "Flujo previsto", 885, 215, 230, 32, { fontSize: "19pt", bold: true, color: C.yellow });
  box(s, "1. La app solicita inicio de sesión\n\n2. Keycloak entrega un token\n\n3. La API valida token, rol y permiso", 890, 280, 235, 155, { fontSize: "15pt", color: C.white });
  box(s, "Nota: la documentación nombra Keycloak como tecnología prevista; la autenticación, API y clientes siguen pendientes de implementación.", 80, 540, 1060, 40, { fontSize: "14pt", color: C.muted, italic: true });
  footer(s, 12, "Fuente: docs/proyecto/README.md y docs/devops/README.md"); }

// 13 Closing
{ const s = slideBase(); rect(s,0,0,1280,720,"#0B1C30"); rect(s,0,0,1280,8,C.cyan); addImage(s,"12-canvas.png",760,130,380,380);
  box(s,"Conclusión",72,130,450,40,{fontSize:"20pt",bold:true,color:C.cyan}); box(s,"TI: Soporte en Acción plantea una forma práctica de aprender soporte de TI: resolver, comprender y dar seguimiento al aprendizaje en un mismo ecosistema.",72,195,570,190,{fontSize:"25pt",bold:true});
  box(s,"Siguiente prioridad: implementar los servicios compartidos para integrar Unity, Flutter y React con datos reales.",72,430,565,75,{fontSize:"18pt",color:C.muted});
  box(s,"Gracias",72,590,260,45,{fontSize:"28pt",bold:true,color:C.magenta}); box(s,"Brian Jesús Mendoza Márquez · 230308",72,645,420,25,{fontSize:"14pt",color:C.white}); }

const candidatePath = path.join(stageDir, "ti-soporte-candidate.pptx");
await (await PresentationFile.exportPptx(deck)).save(candidatePath);
const requirements = { explicitTotalSlideCount: 13, requiredNativeTableOwnerSlides: [], requiredNativeChartOwnerSlides: [], layoutArgs: ["--cover-role", "cover"] };
const result = await finalizePresentation({ ...requirements, workspaceDir, candidatePath, finalPath, pythonExecutable: process.env.RUNTIME_PYTHON, integrityValidatorPath: path.join(skillDir,"container_tools","inspect_presentation_package_integrity.py"), layoutValidatorPath: path.join(skillDir,"container_tools","inspect_presentation_layout_geometry.py"), layoutArgs:["--expected-slide-size-emu","12192000,6858000","--validate-bullet-geometry",...requirements.layoutArgs], fontPolicy:{basis:"design",families:["Arial"]}, verifyArtifactToolImport:true, receiptPath:path.join(stageDir,"ti-soporte-keycloak-final.validation.json") });
console.log(JSON.stringify({ finalPath, result }, null, 2));
