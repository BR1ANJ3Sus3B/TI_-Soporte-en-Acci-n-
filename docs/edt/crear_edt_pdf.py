from pathlib import Path
from reportlab.lib import colors
from reportlab.lib.pagesizes import letter
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.enums import TA_CENTER
from reportlab.lib.units import inch
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, KeepTogether

ROOT = Path(r"C:\Users\jesus\Documents\Video_Juego\TI_-Soporte-en-Acci-n-")
OUT = ROOT / "output" / "pdf" / "EDT_TI_Soporte_en_Accion.pdf"
LETTERHEAD = Path(r"C:\Users\jesus\Downloads\Membrete Corporativo NovaTech Solutions.png")
BLUE = colors.HexColor('#083D9B'); CYAN = colors.HexColor('#00B8E6'); GRAY = colors.HexColor('#424B5A')

packages=[
('1.1','Gestión y análisis','Alcance, objetivos, requisitos, roles, riesgos, cambios, Gantt y seguimiento.'),
('1.2','Diseño de experiencia y contenido educativo','Historia, personajes, misiones, niveles, storyboard y guía visual.'),
('1.3','Videojuego educativo en Unity','Configuración, movimiento, interacción, diálogo, misión inicial, progreso, interfaz, audio y pruebas.'),
('1.4','Servicios compartidos y datos','Arquitectura, API, MongoDB, autenticación, autorización y sincronización de resultados.'),
('1.5','Aplicación móvil en Flutter','Navegación, acceso, perfil, misiones, guías, progreso, integración y pruebas Android.'),
('1.6','PWA y administración en React','Rutas, panel de jugador, administración inicial, manifiesto, caché y pruebas de navegador.'),
('1.7','Infraestructura, calidad e integración','Docker, monitoreo propuesto, pruebas, correcciones, estabilización y evidencias.'),
('1.8','Documentación y cierre','Manuales, arquitectura, DevOps, costos, presentación y cierre.'),]
tree=[
('1.1.1','Alcance, objetivos y entregables'),('1.1.2','Requerimientos y roles de usuario'),('1.1.3','Plan de trabajo, Gantt y seguimiento'),('1.1.4','Riesgos, criterios de aceptación y cambios'),
('1.2.1','Historia, personajes y narrativa'),('1.2.2','Misiones, retos y recompensas'),('1.2.3','Niveles, escenarios y storyboard'),('1.2.4','Diseño visual y guía de interfaces'),
('1.3.1','Configuración del proyecto Unity'),('1.3.2','Movimiento, interacción y diálogo'),('1.3.3','Misión “El Primer Día”'),('1.3.4','Progreso, inventario y guardado'),('1.3.5','Interfaz, audio y accesibilidad básica'),('1.3.6','Pruebas del nivel inicial'),
('1.4.1','Arquitectura y contratos de API'),('1.4.2','Modelos y datos en MongoDB'),('1.4.3','Autenticación y autorización'),('1.4.4','API de usuarios, misiones, guías y progreso'),('1.4.5','Integración y validación de resultados'),
('1.5.1','Estructura, navegación y tema visual'),('1.5.2','Acceso y perfil de jugador'),('1.5.3','Misiones, guías y progreso'),('1.5.4','Consumo de API y manejo de estados'),('1.5.5','Pruebas en Android'),
('1.6.1','Estructura, rutas y diseño responsive'),('1.6.2','Acceso de jugador, progreso y guías'),('1.6.3','Panel administrativo inicial'),('1.6.4','Manifiesto, service worker y caché público'),('1.6.5','Pruebas de navegador y PWA'),
('1.7.1','Docker y variables de entorno'),('1.7.2','Monitoreo propuesto con Prometheus y Grafana'),('1.7.3','Pruebas funcionales, integración y seguridad'),('1.7.4','Correcciones y estabilización'),('1.7.5','Evidencias de entrega'),
('1.8.1','Manuales técnicos y de usuario'),('1.8.2','Arquitectura, DevOps y diccionario de datos'),('1.8.3','Costos unitarios y valoración comercial'),('1.8.4','Presentación y demostración'),('1.8.5','Cierre del proyecto')]

styles=getSampleStyleSheet()
styles.add(ParagraphStyle('TitleNT', parent=styles['Title'], fontName='Helvetica-Bold', fontSize=19, leading=23, alignment=TA_CENTER, textColor=BLUE, spaceAfter=4))
styles.add(ParagraphStyle('SubNT', parent=styles['Normal'], fontName='Helvetica-Bold', fontSize=13, leading=16, alignment=TA_CENTER, textColor=CYAN, spaceAfter=10))
styles.add(ParagraphStyle('HNT', parent=styles['Heading2'], fontName='Helvetica-Bold', fontSize=13, leading=16, textColor=BLUE, spaceBefore=9, spaceAfter=4))
styles.add(ParagraphStyle('BodyNT', parent=styles['BodyText'], fontName='Helvetica', fontSize=9.2, leading=11.2, textColor=GRAY, spaceAfter=5))
styles.add(ParagraphStyle('Cell', parent=styles['BodyText'], fontName='Helvetica', fontSize=7.6, leading=9, textColor=GRAY))
styles.add(ParagraphStyle('CellHead', parent=styles['BodyText'], fontName='Helvetica-Bold', fontSize=7.6, leading=9, textColor=colors.white))

def P(v, style='Cell'): return Paragraph(v, styles[style])
def grid(data, widths, repeat=1):
    t=Table(data, colWidths=widths, repeatRows=repeat, hAlign='CENTER')
    t.setStyle(TableStyle([
        ('BACKGROUND',(0,0),(-1,0),BLUE),('TEXTCOLOR',(0,0),(-1,0),colors.white),('VALIGN',(0,0),(-1,-1),'TOP'),
        ('GRID',(0,0),(-1,-1),.35,colors.HexColor('#B9C5D3')),('ROWBACKGROUNDS',(0,1),(-1,-1),[colors.HexColor('#F2F8FD'),colors.white]),
        ('LEFTPADDING',(0,0),(-1,-1),6),('RIGHTPADDING',(0,0),(-1,-1),6),('TOPPADDING',(0,0),(-1,-1),5),('BOTTOMPADDING',(0,0),(-1,-1),5)
    ])); return t

def letterhead(canvas, doc):
    canvas.saveState(); canvas.drawImage(str(LETTERHEAD),0,0,width=8.5*inch,height=11*inch,mask='auto')
    canvas.setFillColor(BLUE); canvas.setFont('Helvetica',7.5)
    canvas.drawCentredString(4.25*inch,.21*inch,f'NovaTech Solutions   |   EDT - TI: Soporte en Acción   |   Página {doc.page}')
    canvas.restoreState()

OUT.parent.mkdir(parents=True,exist_ok=True)
doc=SimpleDocTemplate(str(OUT),pagesize=letter,leftMargin=.72*inch,rightMargin=.72*inch,topMargin=1.72*inch,bottomMargin=1.18*inch,title='EDT - TI: Soporte en Acción',author='NovaTech Solutions')
story=[]
story += [Paragraph('ESTRUCTURA DE DESGLOSE DEL TRABAJO',styles['TitleNT']),Paragraph('TI: Soporte en Acción',styles['SubNT'])]
meta=[[P('Campo','CellHead'),P('Información','CellHead')], [P('Empresa'),P('NovaTech Solutions')], [P('Responsable principal'),P('Brian Jesús Mendoza Márquez')], [P('Colaboradora'),P('Idai Vargas Galindo')], [P('Alcance'),P('MVP académico integrado y documentación de planeación')], [P('Fecha'),P('11 de diciembre de 2026')]]
story += [grid(meta,[1.75*inch,5.25*inch]), Spacer(1,8), Paragraph('Propósito',styles['HNT']),Paragraph('La EDT organiza el trabajo de TI: Soporte en Acción por entregables y paquetes de trabajo. Constituye una guía de planeación para el MVP y no certifica que cada paquete haya sido implementado o concluido.',styles['BodyNT']),Paragraph('Nivel 1: paquetes principales',styles['HNT'])]
story.append(grid([[P('Código','CellHead'),P('Paquete de trabajo','CellHead'),P('Entregable verificable','CellHead')]]+[[P(a),P(b),P(c)] for a,b,c in packages],[.7*inch,2.15*inch,4.15*inch]))
story.append(PageBreak()); story.append(Paragraph('Desglose de paquetes de trabajo',styles['HNT']))
rows=[[P('Código','CellHead'),P('Paquete principal','CellHead'),P('Paquete de trabajo','CellHead')]]
for code,name in tree:
    parent='.'.join(code.split('.')[:2]); package=next(x[1] for x in packages if x[0]==parent)
    rows.append([P(code),P(package),P(name)])
story.append(grid(rows,[.75*inch,2.2*inch,4.05*inch]))
story.append(PageBreak()); story += [Paragraph('Límites del MVP y control de alcance',styles['HNT']),Paragraph('El MVP comprende el primer nivel, “El Primer Día”, y los roles de jugador y administrador. Los niveles posteriores, el rol docente, la gestión institucional y las capacidades comerciales se consideran ampliaciones futuras.',styles['BodyNT']),Paragraph('La EDT incluye tecnologías propuestas como Docker, Prometheus, Grafana y Keycloak para su planeación. Su incorporación al producto requiere implementación, pruebas y validación posterior.',styles['BodyNT']),Paragraph('Criterio de cierre de cada paquete',styles['HNT'])]
for s in ['Entregable identificado y disponible para revisión.','Evidencia o documentación actualizada cuando aplique.','Pruebas realizadas según el componente involucrado.','Aprobación o validación del responsable del proyecto.']:
    story.append(Paragraph('• '+s,styles['BodyNT']))
doc.build(story,onFirstPage=letterhead,onLaterPages=letterhead)
print(OUT)
