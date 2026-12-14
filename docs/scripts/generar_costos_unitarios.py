from pathlib import Path
from reportlab.lib import colors
from reportlab.lib.pagesizes import letter
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.units import inch
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak

root = Path(__file__).resolve().parents[2]
output = root / 'docs' / 'documento' / 'Costos_Unitarios_y_Presupuesto_TI_Soporte_en_Accion_Ampliado.pdf'
styles = getSampleStyleSheet()
styles.add(ParagraphStyle('T', parent=styles['Title'], fontName='Helvetica-Bold', fontSize=19, leading=23, textColor=colors.HexColor('#083D9B'), spaceAfter=7))
styles.add(ParagraphStyle('S', parent=styles['Normal'], fontName='Helvetica-Bold', fontSize=10, leading=13, textColor=colors.HexColor('#00B8E6'), spaceAfter=12))
styles.add(ParagraphStyle('H', parent=styles['Heading2'], fontName='Helvetica-Bold', fontSize=13, leading=16, textColor=colors.HexColor('#083D9B'), spaceBefore=10, spaceAfter=5))
styles.add(ParagraphStyle('B', parent=styles['BodyText'], fontName='Helvetica', fontSize=9.4, leading=12.5, textColor=colors.HexColor('#3E4A59'), spaceAfter=7))
styles.add(ParagraphStyle('C', parent=styles['BodyText'], fontName='Helvetica', fontSize=8, leading=10, textColor=colors.HexColor('#3E4A59')))
styles.add(ParagraphStyle('CH', parent=styles['BodyText'], fontName='Helvetica-Bold', fontSize=8, leading=10, textColor=colors.white))
def p(v,s='B'): return Paragraph(v,styles[s])
def make_table(rows, widths):
    result=Table([[p(c,'CH') for c in rows[0]]]+[[p(c,'C') for c in r] for r in rows[1:]],colWidths=widths,repeatRows=1)
    result.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),colors.HexColor('#083D9B')),('GRID',(0,0),(-1,-1),.35,colors.HexColor('#B9C5D3')),('ROWBACKGROUNDS',(0,1),(-1,-1),[colors.HexColor('#F2F8FD'),colors.white]),('VALIGN',(0,0),(-1,-1),'TOP'),('LEFTPADDING',(0,0),(-1,-1),5),('RIGHTPADDING',(0,0),(-1,-1),5),('TOPPADDING',(0,0),(-1,-1),5),('BOTTOMPADDING',(0,0),(-1,-1),5)]))
    return result
rows=[['Concepto','Costo estimado (MXN)'],['Mano de obra de dos desarrolladores','$56,800'],['Servidores y hosting durante 12 meses','$13,200'],['Publicacion, dominio y gastos iniciales','$2,600'],['Reserva para imprevistos','$1,580'],['Total economico estimado','$74,180']]
t=make_table(rows,[4.7*inch,2.4*inch])
plans=make_table([['Plan','Alumnos de referencia','Mensual','Anual'],['Basico','50','$299','$3,588'],['Estandar','100','$499','$5,988'],['Premium','250','$999','$11,988']], [1.55*inch,2.2*inch,1.65*inch,1.7*inch])
projection=make_table([['Escenario','Calculo','Resultado'],['Institucional','23 escuelas: 18 basicas, 4 estandar y 1 premium','$8,377 mensual / $100,524 anual'],['Publico general','675 usuarios con plan anual de $699','$471,825 anual'],['Combinado','Institucional + publico general','$572,349 anual bruto']], [1.35*inch,3.55*inch,2.2*inch])
def footer(c,d):
    c.saveState();c.setFillColor(colors.HexColor('#061A3D'));c.rect(0,10.25*inch,8.5*inch,.75*inch,fill=1,stroke=0);c.setFillColor(colors.HexColor('#00D4FF'));c.circle(.88*inch,10.63*inch,.11*inch,fill=1,stroke=0);c.setFont('Helvetica-Bold',8);c.setFillColor(colors.white);c.drawString(1.08*inch,10.58*inch,'NOVATECH SOLUTIONS');c.setFont('Helvetica',7.5);c.setFillColor(colors.HexColor('#B9EFFF'));c.drawRightString(7.8*inch,10.58*inch,'ENTREGA ACADÉMICA  ·  2026');c.setStrokeColor(colors.HexColor('#00B8E6'));c.line(.7*inch,.55*inch,7.8*inch,.55*inch);c.setFont('Helvetica',8);c.setFillColor(colors.HexColor('#3E4A59'));c.drawString(.7*inch,.35*inch,'TI: Soporte en Accion  |  Costos unitarios y presupuesto');c.drawRightString(7.8*inch,.35*inch,f'Pagina {d.page}');c.restoreState()
doc=SimpleDocTemplate(str(output),pagesize=letter,leftMargin=.7*inch,rightMargin=.7*inch,topMargin=.7*inch,bottomMargin=.75*inch,title='Costos Unitarios y Presupuesto del Proyecto',author='NovaTech Solutions')
doc.build([p('Costos Unitarios y Presupuesto del Proyecto','T'),p('TI: Soporte en Accion | Propuesta academica | 13 de diciembre de 2026','S'),p('Resumen presupuestal','H'),t,p('Costo unitario','H'),p('Costo unitario = costos totales asignados / numero de unidades de servicio. Las unidades consideradas son la suscripcion mensual institucional y la suscripcion individual. El costo real por cliente debe registrar infraestructura, almacenamiento, soporte, mantenimiento y procesamiento de pagos.'),p('Inversion y supuestos','H'),p('La inversion monetaria inicial estimada es de $17,380 MXN para infraestructura, publicacion, dominio e imprevistos. La inversion economica total incorpora el valor estimado del trabajo de desarrollo. Las cifras son propuestas academicas y deben actualizarse con cotizaciones de proveedores antes de una contratacion.'),PageBreak(),p('Planes institucionales de referencia','H'),plans,p('Ejemplo de costo por alumno','H'),p('Para una institucion con seis salones de 25 estudiantes, el plan Premium cuesta $999 mensuales, equivalente a $6.66 por alumno al mes para 150 estudiantes. El precio es una referencia comercial y no debe confundirse con el costo operativo.'),p('Proyeccion de ingresos','H'),projection,p('Gastos operativos y limites','H'),p('Antes de comercializar se deben validar demanda, impuestos, comisiones de pago, respaldos, seguridad, soporte, mantenimiento, almacenamiento y ampliacion de servidores. Los ingresos son escenarios hipoteticos; no constituyen utilidad neta ni resultados reales.'),p('Fuente','H'),p('Consolidado de docs/costos-unitarios/README.md. No representa una cotizacion, venta ni resultado comercial real.')],onFirstPage=footer,onLaterPages=footer)
