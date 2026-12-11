from pathlib import Path
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from PIL import Image

ROOT = Path(r"C:\Users\jesus\Documents\Video_Juego\TI_-Soporte-en-Acci-n-")
OUT = ROOT / "docs" / "edt" / "EDT_TI_Soporte_en_Accion.docx"
LETTERHEAD = Path(r"C:\Users\jesus\Downloads\Membrete Corporativo NovaTech Solutions.png")
HEADER = ROOT / "docs" / "edt" / "_encabezado.png"
FOOTER = ROOT / "docs" / "edt" / "_pie.png"
BLUE = RGBColor(8, 61, 155)
CYAN = RGBColor(0, 184, 230)
GRAY = RGBColor(66, 75, 90)

def strips():
    im = Image.open(LETTERHEAD); w,h = im.size
    HEADER.parent.mkdir(parents=True, exist_ok=True)
    im.crop((0,0,w,225)).save(HEADER)
    im.crop((0,h-205,w,h)).save(FOOTER)

def margins(cell):
    tcPr=cell._tc.get_or_add_tcPr(); m=OxmlElement('w:tcMar')
    for side in ('top','start','bottom','end'):
        el=OxmlElement(f'w:{side}'); el.set(qn('w:w'),'100'); el.set(qn('w:type'),'dxa'); m.append(el)
    tcPr.append(m)

def shade(cell, color):
    pr=cell._tc.get_or_add_tcPr(); s=OxmlElement('w:shd'); s.set(qn('w:fill'),color); pr.append(s)

def add_header_footer(section):
    hp=section.header.paragraphs[0]; hp.alignment=WD_ALIGN_PARAGRAPH.LEFT; hp.paragraph_format.space_after=Pt(0)
    hp.add_run().add_picture(str(HEADER),width=Inches(8.5))
    fp=section.footer.paragraphs[0]; fp.alignment=WD_ALIGN_PARAGRAPH.LEFT; fp.paragraph_format.space_after=Pt(0)
    fp.add_run().add_picture(str(FOOTER),width=Inches(8.5))

def heading(doc, text):
    p=doc.add_paragraph(); p.paragraph_format.space_before=Pt(10); p.paragraph_format.space_after=Pt(4); p.paragraph_format.keep_with_next=True
    r=p.add_run(text); r.bold=True; r.font.name='Aptos Display'; r.font.size=Pt(14); r.font.color.rgb=BLUE

def paragraph(doc, text):
    p=doc.add_paragraph(); p.paragraph_format.line_spacing=1.08; p.paragraph_format.space_after=Pt(5)
    r=p.add_run(text); r.font.name='Aptos'; r.font.size=Pt(10); r.font.color.rgb=GRAY

def table(doc, headers, rows, widths):
    t=doc.add_table(rows=1, cols=len(headers)); t.style='Table Grid'; t.alignment=WD_TABLE_ALIGNMENT.CENTER; t.autofit=False
    for i,v in enumerate(headers):
        c=t.rows[0].cells[i]; shade(c,'083D9B'); margins(c); c.width=Inches(widths[i]); c.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER
        p=c.paragraphs[0]; p.paragraph_format.space_after=Pt(0); r=p.add_run(v); r.bold=True; r.font.name='Aptos'; r.font.size=Pt(8.5); r.font.color.rgb=RGBColor(255,255,255)
    for n,row in enumerate(rows):
        cells=t.add_row().cells
        for i,v in enumerate(row):
            c=cells[i]; shade(c,'F2F8FD' if n%2==0 else 'FFFFFF'); margins(c); c.width=Inches(widths[i]); c.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.TOP
            p=c.paragraphs[0]; p.paragraph_format.space_after=Pt(0); r=p.add_run(v); r.font.name='Aptos'; r.font.size=Pt(8.5); r.font.color.rgb=GRAY
    return t

packages=[
('1.1','Gestión y análisis','Alcance, objetivos, requisitos, roles, riesgos, cambios, Gantt y seguimiento.'),
('1.2','Diseño de experiencia y contenido educativo','Historia, personajes, misiones, niveles, storyboard y guía visual.'),
('1.3','Videojuego educativo en Unity','Configuración, movimiento, interacción, diálogo, misión inicial, progreso, interfaz, audio y pruebas.'),
('1.4','Servicios compartidos y datos','Arquitectura, API, MongoDB, autenticación, autorización y sincronización de resultados.'),
('1.5','Aplicación móvil en Flutter','Navegación, acceso, perfil, misiones, guías, progreso, integración y pruebas Android.'),
('1.6','PWA y administración en React','Rutas, panel de jugador, administración inicial, manifiesto, caché y pruebas de navegador.'),
('1.7','Infraestructura, calidad e integración','Docker, monitoreo propuesto, pruebas, correcciones, estabilización y evidencias.'),
('1.8','Documentación y cierre','Manuales, arquitectura, DevOps, costos, presentación y cierre.'),
]
tree=[
('1.1.1','Alcance, objetivos y entregables'),('1.1.2','Requerimientos y roles de usuario'),('1.1.3','Plan de trabajo, Gantt y seguimiento'),('1.1.4','Riesgos, criterios de aceptación y cambios'),
('1.2.1','Historia, personajes y narrativa'),('1.2.2','Misiones, retos y recompensas'),('1.2.3','Niveles, escenarios y storyboard'),('1.2.4','Diseño visual y guía de interfaces'),
('1.3.1','Configuración del proyecto Unity'),('1.3.2','Movimiento, interacción y diálogo'),('1.3.3','Misión “El Primer Día”'),('1.3.4','Progreso, inventario y guardado'),('1.3.5','Interfaz, audio y accesibilidad básica'),('1.3.6','Pruebas del nivel inicial'),
('1.4.1','Arquitectura y contratos de API'),('1.4.2','Modelos y datos en MongoDB'),('1.4.3','Autenticación y autorización'),('1.4.4','API de usuarios, misiones, guías y progreso'),('1.4.5','Integración y validación de resultados'),
('1.5.1','Estructura, navegación y tema visual'),('1.5.2','Acceso y perfil de jugador'),('1.5.3','Misiones, guías y progreso'),('1.5.4','Consumo de API y manejo de estados'),('1.5.5','Pruebas en Android'),
('1.6.1','Estructura, rutas y diseño responsive'),('1.6.2','Acceso de jugador, progreso y guías'),('1.6.3','Panel administrativo inicial'),('1.6.4','Manifiesto, service worker y caché público'),('1.6.5','Pruebas de navegador y PWA'),
('1.7.1','Docker y variables de entorno'),('1.7.2','Monitoreo propuesto con Prometheus y Grafana'),('1.7.3','Pruebas funcionales, integración y seguridad'),('1.7.4','Correcciones y estabilización'),('1.7.5','Evidencias de entrega'),
('1.8.1','Manuales técnicos y de usuario'),('1.8.2','Arquitectura, DevOps y diccionario de datos'),('1.8.3','Costos unitarios y valoración comercial'),('1.8.4','Presentación y demostración'),('1.8.5','Cierre del proyecto')]

strips(); doc=Document(); sec=doc.sections[0]
sec.left_margin=Inches(.72); sec.right_margin=Inches(.72); sec.top_margin=Inches(1.65); sec.bottom_margin=Inches(1.25); sec.header_distance=Inches(0); sec.footer_distance=Inches(0)
add_header_footer(sec)
p=doc.add_paragraph(); p.alignment=WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after=Pt(5)
r=p.add_run('ESTRUCTURA DE DESGLOSE DEL TRABAJO'); r.bold=True; r.font.name='Aptos Display'; r.font.size=Pt(20); r.font.color.rgb=BLUE
p=doc.add_paragraph(); p.alignment=WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after=Pt(10)
r=p.add_run('TI: Soporte en Acción'); r.bold=True; r.font.name='Aptos Display'; r.font.size=Pt(14); r.font.color.rgb=CYAN
table(doc,['Campo','Información'], [('Empresa','NovaTech Solutions'),('Responsable principal','Brian Jesús Mendoza Márquez'),('Colaboradora','Idai Vargas Galindo'),('Alcance','MVP académico integrado y documentación de planeación'),('Fecha','11 de diciembre de 2026')],[1.75,5.25])
heading(doc,'Propósito')
paragraph(doc,'La EDT organiza el trabajo de TI: Soporte en Acción por entregables y paquetes de trabajo. Constituye una guía de planeación para el MVP y no certifica que cada paquete haya sido implementado o concluido.')
heading(doc,'Nivel 1: paquetes principales')
table(doc,['Código','Paquete de trabajo','Entregable verificable'],packages,[.7,2.15,4.15])
doc.add_page_break()
heading(doc,'Desglose de paquetes de trabajo')
rows=[]
for code,name in tree:
    parent='.'.join(code.split('.')[:2])
    package=next(x[1] for x in packages if x[0]==parent)
    rows.append((code, package, name))
table(doc,['Código','Paquete principal','Paquete de trabajo'],rows,[.75,2.2,4.05])
doc.add_page_break()
heading(doc,'Límites del MVP y control de alcance')
paragraph(doc,'El MVP comprende el primer nivel, “El Primer Día”, y los roles de jugador y administrador. Los niveles posteriores, el rol docente, la gestión institucional y las capacidades comerciales se consideran ampliaciones futuras.')
paragraph(doc,'La EDT incluye tecnologías propuestas —como Docker, Prometheus, Grafana y Keycloak— para su planeación. Su incorporación al producto requiere implementación, pruebas y validación posterior.')
heading(doc,'Criterio de cierre de cada paquete')
for label in ['Entregable identificado y disponible para revisión.','Evidencia o documentación actualizada cuando aplique.','Pruebas realizadas según el componente involucrado.','Aprobación o validación del responsable del proyecto.']:
    p=doc.add_paragraph(style='List Bullet'); p.paragraph_format.space_after=Pt(3); r=p.add_run(label); r.font.name='Aptos'; r.font.size=Pt(10); r.font.color.rgb=GRAY
OUT.parent.mkdir(parents=True,exist_ok=True); doc.save(OUT); print(OUT)
