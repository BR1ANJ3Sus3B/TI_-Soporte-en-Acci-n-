from pathlib import Path
from reportlab.lib import colors
from reportlab.lib.pagesizes import letter
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import inch
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "docs" / "documento"
BLUE = colors.HexColor("#083D9B")
CYAN = colors.HexColor("#00B8E6")
GRAY = colors.HexColor("#3E4A59")

styles = getSampleStyleSheet()
styles.add(ParagraphStyle("TitleNova", parent=styles["Title"], fontName="Helvetica-Bold", fontSize=20, leading=24, textColor=BLUE, spaceAfter=8))
styles.add(ParagraphStyle("Sub", parent=styles["Normal"], fontName="Helvetica-Bold", fontSize=10, leading=13, textColor=CYAN, spaceAfter=14))
styles.add(ParagraphStyle("H", parent=styles["Heading2"], fontName="Helvetica-Bold", fontSize=13, leading=16, textColor=BLUE, spaceBefore=12, spaceAfter=6))
styles.add(ParagraphStyle("B", parent=styles["BodyText"], fontName="Helvetica", fontSize=9.5, leading=13, textColor=GRAY, spaceAfter=7))
styles.add(ParagraphStyle("C", parent=styles["BodyText"], fontName="Helvetica", fontSize=8, leading=10, textColor=GRAY))
styles.add(ParagraphStyle("CH", parent=styles["BodyText"], fontName="Helvetica-Bold", fontSize=8, leading=10, textColor=colors.white))

def p(value, style="B"):
    return Paragraph(value, styles[style])

def table(rows, widths):
    data = [[p(cell, "CH") for cell in rows[0]]]
    data += [[p(cell, "C") for cell in row] for row in rows[1:]]
    result = Table(data, colWidths=widths, repeatRows=1, hAlign="LEFT")
    result.setStyle(TableStyle([
        ("BACKGROUND", (0, 0), (-1, 0), BLUE), ("TEXTCOLOR", (0, 0), (-1, 0), colors.white),
        ("GRID", (0, 0), (-1, -1), .35, colors.HexColor("#B9C5D3")),
        ("ROWBACKGROUNDS", (0, 1), (-1, -1), [colors.HexColor("#F2F8FD"), colors.white]),
        ("VALIGN", (0, 0), (-1, -1), "TOP"), ("LEFTPADDING", (0, 0), (-1, -1), 5),
        ("RIGHTPADDING", (0, 0), (-1, -1), 5), ("TOPPADDING", (0, 0), (-1, -1), 5),
        ("BOTTOMPADDING", (0, 0), (-1, -1), 5),
    ]))
    return result

def footer(canvas, doc):
    canvas.saveState()
    canvas.setStrokeColor(CYAN); canvas.line(.7 * inch, .55 * inch, 7.8 * inch, .55 * inch)
    canvas.setFont("Helvetica", 8); canvas.setFillColor(GRAY)
    canvas.drawString(.7 * inch, .35 * inch, "NovaTech Solutions - TI: Soporte en Accion")
    canvas.drawRightString(7.8 * inch, .35 * inch, f"Pagina {doc.page}")
    canvas.restoreState()

def build(filename, title, subtitle, story):
    OUT.mkdir(parents=True, exist_ok=True)
    doc = SimpleDocTemplate(str(OUT / filename), pagesize=letter, leftMargin=.7*inch, rightMargin=.7*inch, topMargin=.7*inch, bottomMargin=.75*inch, title=title, author="NovaTech Solutions")
    elements = [p(title, "TitleNova"), p(subtitle, "Sub")] + story
    doc.build(elements, onFirstPage=footer, onLaterPages=footer)

plan = [
    p("1. Objetivo", "H"), p("Definir la estrategia de verificacion para TI: Soporte en Accion. El plan cubre API Node.js, PWA React, aplicacion movil Flutter, videojuego Unity y flujos de integracion documentados."),
    p("2. Alcance", "H"), table([["Componente", "Cobertura planificada", "Evidencia"], ["API", "Rutas, autorizacion JWT, validacion, modelos, salud y metricas", "api/tests"], ["PWA", "Autenticacion, cache, actividad local, proxy y servidor", "pwa/tests"], ["Flutter", "Cliente API, autenticacion y widgets", "movil/test"], ["Unity", "Escenas, misiones y herramientas de verificacion", "videojuego/Assets/Editor y Tools/Unity"]], [1.0*inch, 3.7*inch, 1.7*inch]),
    p("3. Estrategia", "H"), p("Se ejecutan pruebas unitarias automatizadas antes de integrar cambios. Las pruebas de integracion verifican respuestas HTTP, roles y contratos. Las pruebas manuales revisan navegacion, accesibilidad visual, funcionamiento sin conexion y misiones del videojuego. Toda incidencia debe registrar componente, version, pasos de reproduccion, resultado esperado y evidencia."),
    p("4. Criterios", "H"), table([["Tipo", "Criterio de entrada", "Criterio de salida"], ["Automatizada", "Dependencias instaladas y configuracion local segura", "Suite finaliza sin fallos"], ["Integracion", "Servicios locales disponibles o fixtures controlados", "Rutas criticas responden segun contrato"], ["Manual", "Build o escena preparada", "Caso ejecutado y resultado registrado"]], [1.25*inch, 2.65*inch, 2.5*inch]),
    p("5. Riesgos y limites", "H"), p("Las cuentas externas, despliegues cloud, credenciales, Keycloak publico y servicios de terceros no se prueban sin autorizacion y secretos configurados. Las pruebas locales no acreditan un despliegue de produccion. Los resultados observados se consolidan en el informe de ejecucion."),
]

cases = [
    p("1. Casos de prueba trazables", "H"),
    table([["ID", "Componente", "Escenario", "Resultado esperado"], ["CP-API-01", "API", "Consultar liveness y readiness", "Liveness responde; readiness reporta dependencia no lista cuando aplica"], ["CP-API-02", "API", "Enviar token invalido a ruta protegida", "La API rechaza el acceso sin exponer datos"], ["CP-API-03", "API", "Registrar intento repetido", "La operacion es idempotente y no concede XP sin revision"], ["CP-PWA-01", "PWA", "Validar callback OAuth/PKCE", "Se rechazan state, expiracion o redirect URI invalidos"], ["CP-PWA-02", "PWA", "Solicitar contenido autenticado al cache", "La cache excluye credenciales, mutaciones y rutas privadas"], ["CP-PWA-03", "PWA", "Restaurar actividad local", "Se usa el estado mas reciente y no se recupera actividad borrada"], ["CP-FLT-01", "Flutter", "Ejecutar cliente API y widgets", "Los tests de movil/test completan sin fallo"], ["CP-UNT-01", "Unity", "Verificar mision y escena", "La escena inicia y el flujo esperado puede completarse"]], [1.0*inch, .9*inch, 2.2*inch, 2.75*inch]),
    p("2. Datos y ambiente", "H"), p("Las pruebas automatizadas de API usan fixtures y JWKS local firmado. La PWA usa servicios ficticios locales para sus pruebas. Los datos de produccion, tokens reales, contrasenas y secretos no forman parte de los casos de prueba."),
    p("3. Registro de resultado", "H"), p("Para cada ejecucion se registra fecha, commit, comando, cantidad de pruebas, aprobadas, fallidas, bloqueadas y observaciones. Un caso no ejecutado debe permanecer como pendiente, no como aprobado."),
]

report = [
    p("1. Alcance de esta ejecucion", "H"), p("Ejecucion local realizada el 13 de diciembre de 2026 sobre el contenido de la rama main. Se ejecutaron suites automatizadas de API y PWA. Flutter y Unity se inventarian en el plan, pero no se ejecutaron en esta sesion."),
    p("2. Resultados", "H"), table([["Componente", "Comando", "Resultado", "Estado"], ["API Node.js", "npm test", "27 pruebas aprobadas, 0 fallidas", "APROBADO"], ["PWA React", "npm test", "14 pruebas aprobadas, 0 fallidas", "APROBADO"], ["Flutter", "No ejecutado", "Suite movil/test inventariada; sin resultado de esta sesion", "PENDIENTE"], ["Unity", "No ejecutado", "Herramientas y pruebas de editor inventariadas; sin resultado de esta sesion", "PENDIENTE"]], [1.15*inch, 1.3*inch, 3.25*inch, 1.1*inch]),
    p("3. Cobertura observada", "H"), p("La API verifico rutas HTTP, CORS, salud, metricas, validacion de tokens JWT, permisos administrativos, modelos, idempotencia y registro. La PWA verifico PKCE, roles, cache publica, exclusion de datos autenticados, actividad local, proxy permitido y politica del servidor."),
    p("4. Incidencias", "H"), p("No se registraron fallos en las dos suites ejecutadas. La primera ejecucion en entorno restringido no pudo crear procesos hijos; se repitio fuera de esa restriccion y ambas suites finalizaron correctamente. Esto no representa una incidencia de producto."),
    p("5. Pendientes", "H"), p("Ejecutar flutter test y las verificaciones de Unity en un ambiente con SDK/Editor disponibles; ejecutar pruebas de navegador PWA; y realizar pruebas de integracion con servicios autorizados, cuentas reales y despliegue HTTPS antes de declarar cobertura de produccion."),
]

build("Plan_de_Pruebas_TI_Soporte_en_Accion.pdf", "Plan de Pruebas de Software", "TI: Soporte en Accion | Version 1.0 | 13 de diciembre de 2026", plan)
build("Casos_de_Prueba_TI_Soporte_en_Accion.pdf", "Casos de Prueba de Software", "TI: Soporte en Accion | Version 1.0 | 13 de diciembre de 2026", cases)
build("Informe_de_Ejecucion_de_Pruebas_TI_Soporte_en_Accion.pdf", "Informe de Ejecucion de Pruebas", "TI: Soporte en Accion | Evidencia de ejecucion local | 13 de diciembre de 2026", report)
