from pathlib import Path
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.enum.section import WD_SECTION
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from PIL import Image

ROOT = Path(r"C:\Users\jesus\Documents\Video_Juego\TI_-Soporte-en-Acci-n-")
OUT = ROOT / "docs" / "cierre-proyecto" / "Cierre_de_Proyecto_TI_Soporte_en_Accion.docx"
LETTERHEAD = Path(r"C:\Users\jesus\Downloads\Membrete Corporativo NovaTech Solutions.png")
PRODUCT_LOGO = Path(r"C:\Users\jesus\Downloads\image(20261119-011825).png")
HEADER_IMAGE = ROOT / "docs" / "cierre-proyecto" / "_membrete_encabezado.png"
FOOTER_IMAGE = ROOT / "docs" / "cierre-proyecto" / "_membrete_pie.png"

BLUE = RGBColor(0x08, 0x3D, 0x9B)
CYAN = RGBColor(0x00, 0xB8, 0xE6)
NAVY = RGBColor(0x08, 0x25, 0x63)
GRAY = RGBColor(0x42, 0x4B, 0x5A)

def set_cell_shading(cell, fill):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:fill"), fill)
    tc_pr.append(shd)

def set_cell_margins(cell, top=100, start=130, bottom=100, end=130):
    tc = cell._tc
    tcPr = tc.get_or_add_tcPr()
    tcMar = tcPr.first_child_found_in("w:tcMar")
    if tcMar is None:
        tcMar = OxmlElement("w:tcMar")
        tcPr.append(tcMar)
    for side, value in (("top", top), ("start", start), ("bottom", bottom), ("end", end)):
        node = tcMar.find(qn(f"w:{side}"))
        if node is None:
            node = OxmlElement(f"w:{side}")
            tcMar.append(node)
        node.set(qn("w:w"), str(value))
        node.set(qn("w:type"), "dxa")

def prepare_letterhead_strips():
    """Create visible header and footer bands from the supplied letterhead."""
    image = Image.open(LETTERHEAD)
    width, height = image.size
    HEADER_IMAGE.parent.mkdir(parents=True, exist_ok=True)
    image.crop((0, 0, width, 225)).save(HEADER_IMAGE)
    image.crop((0, height - 205, width, height)).save(FOOTER_IMAGE)

def add_page_background(section):
    header = section.header
    header.is_linked_to_previous = False
    p = header.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    p.paragraph_format.space_after = Pt(0)
    p.add_run().add_picture(str(HEADER_IMAGE), width=Inches(8.5))

def add_footer(section):
    footer = section.footer
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_after = Pt(0)
    p.add_run().add_picture(str(FOOTER_IMAGE), width=Inches(8.5))

def add_title(doc, text, size=22):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(3)
    p.paragraph_format.space_after = Pt(8)
    r = p.add_run(text)
    r.bold = True; r.font.name = "Aptos Display"; r.font.size = Pt(size); r.font.color.rgb = NAVY
    return p

def add_heading(doc, text):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(12)
    p.paragraph_format.space_after = Pt(5)
    p.paragraph_format.keep_with_next = True
    r = p.add_run(text)
    r.bold = True; r.font.name = "Aptos Display"; r.font.size = Pt(14); r.font.color.rgb = BLUE
    return p

def add_body(doc, text, bold_prefix=None):
    p = doc.add_paragraph()
    p.paragraph_format.line_spacing = 1.12
    p.paragraph_format.space_after = Pt(6)
    p.paragraph_format.keep_together = True
    if bold_prefix:
        r = p.add_run(bold_prefix); r.bold = True; r.font.color.rgb = NAVY
    r = p.add_run(text)
    for run in p.runs:
        run.font.name = "Aptos"; run.font.size = Pt(10.5); run.font.color.rgb = GRAY
    return p

def add_bullet(doc, text):
    p = doc.add_paragraph(style="List Bullet")
    p.paragraph_format.space_after = Pt(3)
    p.paragraph_format.line_spacing = 1.05
    r = p.add_run(text); r.font.name = "Aptos"; r.font.size = Pt(10.5); r.font.color.rgb = GRAY

def set_table_text(cell, text, color=GRAY, bold=False, size=9.5):
    cell.text = ""
    p = cell.paragraphs[0]
    p.paragraph_format.space_after = Pt(0)
    r = p.add_run(text); r.font.name = "Aptos"; r.font.size = Pt(size); r.bold = bold; r.font.color.rgb = color
    cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
    set_cell_margins(cell)

def add_table(doc, headers, rows, widths=None):
    table = doc.add_table(rows=1, cols=len(headers))
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.style = "Table Grid"
    table.autofit = False
    for i, h in enumerate(headers):
        cell = table.rows[0].cells[i]
        set_cell_shading(cell, "083D9B")
        set_table_text(cell, h, RGBColor(255,255,255), True, 9)
        if widths: cell.width = Inches(widths[i])
    for n, row in enumerate(rows):
        cells = table.add_row().cells
        for i, value in enumerate(row):
            set_cell_shading(cells[i], "F2F8FD" if n % 2 == 0 else "FFFFFF")
            set_table_text(cells[i], value)
            if widths: cells[i].width = Inches(widths[i])
    doc.add_paragraph().paragraph_format.space_after = Pt(1)
    return table

doc = Document()
prepare_letterhead_strips()
section = doc.sections[0]
section.page_width = Inches(8.5); section.page_height = Inches(11)
section.left_margin = Inches(0.82); section.right_margin = Inches(0.82)
section.top_margin = Inches(1.70); section.bottom_margin = Inches(1.30)
section.header_distance = Inches(0); section.footer_distance = Inches(0)
add_page_background(section); add_footer(section)

styles = doc.styles
styles["Normal"].font.name = "Aptos"; styles["Normal"].font.size = Pt(10.5)

p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after = Pt(5)
p.add_run().add_picture(str(PRODUCT_LOGO), width=Inches(2.18))
add_title(doc, "DOCUMENTO DE CIERRE DE PROYECTO", 21)
p = doc.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after = Pt(14)
r = p.add_run("TI: Soporte en Acción"); r.bold = True; r.font.name = "Aptos Display"; r.font.size = Pt(15); r.font.color.rgb = CYAN

meta = add_table(doc, ["Campo", "Información"], [
    ("Empresa", "NovaTech Solutions"),
    ("Producto", "TI: Soporte en Acción"),
    ("Responsable", "Brian Jesús Mendoza Márquez"),
    ("Colaboradora", "Idai Vargas Galindo"),
    ("Fecha de cierre", "11 de diciembre de 2026"),
    ("Estado", "Cierre documental del proyecto"),
], [1.55, 5.25])

add_heading(doc, "Declaración de cierre")
add_body(doc, "NovaTech Solutions formaliza el cierre documental de TI: Soporte en Acción, una propuesta educativa que integra un videojuego, una aplicación móvil y una plataforma web para fortalecer el aprendizaje práctico en soporte técnico y tecnologías de la información.")
add_body(doc, "El proyecto queda documentado como una solución académica y comercial en etapa de propuesta. Las funciones, proyecciones, presupuestos y planes descritos sirven como referencia para futuras fases de implementación, validación y comercialización.")

add_heading(doc, "Objetivo cumplido")
add_body(doc, "Se consolidó la definición del producto, su alcance educativo, la arquitectura tecnológica propuesta, los requerimientos, la experiencia de juego, las aplicaciones complementarias, la estrategia de operación y la base financiera para su evaluación futura.")

doc.add_page_break()
add_heading(doc, "Entregables y resultados documentados")
add_table(doc, ["Área", "Resultado de cierre"], [
    ("Videojuego", "Diseño de un videojuego educativo en Unity y C#, con historia, personajes, misiones y niveles orientados al soporte técnico."),
    ("Aplicación móvil", "Propuesta de aplicación Flutter para consultar misiones, guías, perfil y progreso del jugador."),
    ("Plataforma web", "Diseño de una PWA en React para jugadores y administración de contenido."),
    ("Servicios y datos", "Arquitectura propuesta con API REST, MongoDB, autenticación, contenedores y monitoreo."),
    ("Documentación", "Alcance, roles, requerimientos, diseño visual, modelo de negocio, DevOps, costos y valoración comercial."),
], [1.55, 5.25])

add_heading(doc, "Alcance y estado final")
add_body(doc, "El alcance inicial contempla el primer nivel, El Primer Día, y los roles de jugador y administrador. El videojuego narra la experiencia de Alex en NovaTech Solutions, donde resuelve incidentes relacionados con cuentas, hardware, redes, programación y seguridad.")
add_body(doc, "La documentación distingue entre diseño, requisitos previstos y funciones implementadas. El cierre no certifica que todas las propuestas estén disponibles en producción; las fases posteriores deberán validar la integración, realizar pruebas y confirmar los requerimientos técnicos y comerciales.")

add_heading(doc, "Resumen financiero de referencia")
add_table(doc, ["Indicador", "Monto"], [
    ("Inversión monetaria inicial", "$17,380 MXN"),
    ("Inversión económica estimada", "$74,180 MXN"),
    ("Infraestructura anual estimada", "$13,200 MXN"),
    ("Ingresos brutos anuales proyectados", "$572,349 MXN"),
    ("Valor comercial propuesto", "$120,000 MXN"),
], [4.55, 2.25])
add_body(doc, "Las cifras anteriores son estimaciones de planeación. No representan utilidad neta ni resultados garantizados, pues requieren validación de demanda, costos operativos, impuestos, comisiones y capacidad de infraestructura.")

doc.add_page_break()
add_heading(doc, "Conclusiones")
add_body(doc, "TI: Soporte en Acción establece una base integral para desarrollar una experiencia educativa digital con valor académico y potencial comercial. La propuesta combina aprendizaje interactivo, seguimiento del progreso y contenidos de soporte técnico en un ecosistema de aplicaciones conectadas.")
add_body(doc, "Como siguientes pasos, NovaTech Solutions podrá priorizar la implementación del MVP, integrar los servicios compartidos, ejecutar pruebas funcionales y de usabilidad, y validar los planes institucionales e individuales antes de iniciar una operación comercial.")

add_heading(doc, "Recomendaciones para la siguiente fase")
for text in [
    "Concluir y comprobar la integración entre Unity, Flutter, la PWA y la API.",
    "Realizar pruebas con estudiantes, docentes y usuarios del público general.",
    "Definir proveedores y costos reales de infraestructura, almacenamiento, pagos y soporte.",
    "Validar la demanda y ajustar los planes comerciales con evidencia de mercado.",
    "Actualizar la documentación conforme se implementen y prueben nuevas funciones.",
]: add_bullet(doc, text)

add_heading(doc, "Aprobación de cierre")
add_body(doc, "Con este documento se deja constancia del cierre de la etapa de planeación, diseño y documentación del proyecto, así como de la preparación de sus siguientes fases de desarrollo y validación.")

table = doc.add_table(rows=1, cols=2)
table.alignment = WD_TABLE_ALIGNMENT.CENTER
table.autofit = False
for i, (name, role) in enumerate((("Brian Jesús Mendoza Márquez", "Responsable del proyecto"), ("Idai Vargas Galindo", "Colaboradora"))):
    cell = table.cell(0, i); cell.width = Inches(3.3); set_cell_margins(cell, top=480, start=100, bottom=70, end=100)
    p = cell.paragraphs[0]; p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run("____________________________"); r.font.color.rgb = NAVY; r.font.size = Pt(10)
    p = cell.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after = Pt(0)
    r = p.add_run(name); r.bold = True; r.font.name = "Aptos"; r.font.size = Pt(10); r.font.color.rgb = NAVY
    p = cell.add_paragraph(); p.alignment = WD_ALIGN_PARAGRAPH.CENTER; p.paragraph_format.space_after = Pt(0)
    r = p.add_run(role); r.font.name = "Aptos"; r.font.size = Pt(9); r.font.color.rgb = GRAY

OUT.parent.mkdir(parents=True, exist_ok=True)
doc.save(OUT)
print(OUT)
