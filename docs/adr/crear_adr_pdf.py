from pathlib import Path
from reportlab.lib import colors
from reportlab.lib.pagesizes import letter
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib.enums import TA_CENTER
from reportlab.lib.units import inch
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, Preformatted

ROOT=Path(r"C:\Users\jesus\Documents\Video_Juego\TI_-Soporte-en-Acci-n-")
OUT=ROOT/'output'/'pdf'/'ADR-001_Arquitectura_Servicios_Compartidos.pdf'
LETTERHEAD=Path(r"C:\Users\jesus\Downloads\Membrete Corporativo NovaTech Solutions.png")
BLUE=colors.HexColor('#083D9B'); CYAN=colors.HexColor('#00B8E6'); GRAY=colors.HexColor('#424B5A')
styles=getSampleStyleSheet()
styles.add(ParagraphStyle('T',parent=styles['Title'],fontName='Helvetica-Bold',fontSize=18,leading=22,alignment=TA_CENTER,textColor=BLUE,spaceAfter=4))
styles.add(ParagraphStyle('S',parent=styles['Normal'],fontName='Helvetica-Bold',fontSize=12,leading=15,alignment=TA_CENTER,textColor=CYAN,spaceAfter=10))
styles.add(ParagraphStyle('H',parent=styles['Heading2'],fontName='Helvetica-Bold',fontSize=13,leading=16,textColor=BLUE,spaceBefore=9,spaceAfter=4))
styles.add(ParagraphStyle('B',parent=styles['BodyText'],fontName='Helvetica',fontSize=9.4,leading=11.4,textColor=GRAY,spaceAfter=5))
styles.add(ParagraphStyle('C',parent=styles['BodyText'],fontName='Helvetica',fontSize=8,leading=9.6,textColor=GRAY))
styles.add(ParagraphStyle('CH',parent=styles['BodyText'],fontName='Helvetica-Bold',fontSize=8,leading=9.6,textColor=colors.white))
def P(v,s='C'): return Paragraph(v,styles[s])
def tbl(data,widths):
 t=Table(data,colWidths=widths,repeatRows=1,hAlign='CENTER'); t.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),BLUE),('TEXTCOLOR',(0,0),(-1,0),colors.white),('VALIGN',(0,0),(-1,-1),'TOP'),('GRID',(0,0),(-1,-1),.35,colors.HexColor('#B9C5D3')),('ROWBACKGROUNDS',(0,1),(-1,-1),[colors.HexColor('#F2F8FD'),colors.white]),('LEFTPADDING',(0,0),(-1,-1),6),('RIGHTPADDING',(0,0),(-1,-1),6),('TOPPADDING',(0,0),(-1,-1),5),('BOTTOMPADDING',(0,0),(-1,-1),5)])); return t
def page(canvas,doc):
 canvas.saveState(); canvas.drawImage(str(LETTERHEAD),0,0,width=8.5*inch,height=11*inch,mask='auto'); canvas.setFillColor(BLUE); canvas.setFont('Helvetica',7.5); canvas.drawCentredString(4.25*inch,.21*inch,f'NovaTech Solutions   |   ADR-001   |   Página {doc.page}'); canvas.restoreState()
OUT.parent.mkdir(parents=True,exist_ok=True)
doc=SimpleDocTemplate(str(OUT),pagesize=letter,leftMargin=.72*inch,rightMargin=.72*inch,topMargin=1.72*inch,bottomMargin=1.18*inch,title='ADR-001 Arquitectura de servicios compartidos',author='NovaTech Solutions')
s=[]
s += [Paragraph('ADR-001: SERVICIOS COMPARTIDOS',styles['T']),Paragraph('TI: Soporte en Acción',styles['S'])]
s.append(tbl([[P('Campo','CH'),P('Información','CH')],[P('Estado'),P('Aceptada para la planeación del MVP')],[P('Fecha'),P('11 de diciembre de 2026')],[P('Decisor'),P('Brian Jesús Mendoza Márquez, NovaTech Solutions')],[P('Alcance'),P('Videojuego Unity, app Flutter, PWA React, API REST y MongoDB')]], [1.7*inch,5.3*inch]))
s += [Spacer(1,8),Paragraph('Contexto',styles['H']),Paragraph('TI: Soporte en Acción integra un videojuego en Unity, una aplicación móvil en Flutter y una PWA en React. Las tres experiencias necesitan consultar datos consistentes de usuarios, misiones, guías y progreso. El MVP inicia con el primer nivel, El Primer Día, y los roles de jugador y administrador.',styles['B']),Paragraph('No se debe permitir que Unity, Flutter o React se conecten directamente a MongoDB, porque ello expondría credenciales y permitiría que un cliente eludiera las reglas de autorización o alterara resultados.',styles['B']),Paragraph('Decisión',styles['H']),Paragraph('Se adopta una arquitectura de servicios compartidos donde Unity, Flutter y React PWA consumen una API REST a través de HTTPS. La API se implementará con Node.js, Express y Mongoose y será la única capa con acceso a MongoDB.',styles['B']),Paragraph('La API autentica solicitudes, valida roles y propiedad de recursos, administra usuarios, misiones y guías, y registra intentos y progreso. Los resultados del videojuego se validan en el servidor; las recompensas y la experiencia se otorgan una sola vez por misión.',styles['B']),Preformatted('Unity / Flutter / React PWA\n            |\n          HTTPS\n            |\n      API REST compartida\n Node.js + Express + Mongoose\n            |\n         MongoDB', ParagraphStyle('diagram',fontName='Courier',fontSize=8.5,leading=10,textColor=BLUE,leftIndent=2,spaceBefore=3,spaceAfter=3)),Paragraph('Consecuencias positivas',styles['H'])]
for x in ['Una única fuente de datos evita mantener bases de datos distintas por aplicación.','Las reglas de autorización, validación y progreso quedan centralizadas.','La PWA y la aplicación móvil pueden mostrar los resultados registrados desde Unity.','MongoDB se mantiene fuera del alcance directo de los clientes.']: s.append(Paragraph('• '+x,styles['B']))
s.append(PageBreak()); s += [Paragraph('Costos y riesgos',styles['H'])]
for x in ['La API se convierte en una dependencia para sincronizar información actualizada.','Se deben definir contratos de endpoints, manejo de errores, autenticación y pruebas de integración.','Las variables de entorno y secretos deben gestionarse fuera del repositorio.','El uso sin conexión será limitado: el contenido público puede almacenarse, pero el acceso, la administración y el progreso actualizado requieren conexión.']: s.append(Paragraph('• '+x,styles['B']))
s += [Paragraph('Alternativas consideradas',styles['H']),tbl([[P('Alternativa','CH'),P('Decisión','CH'),P('Motivo','CH')],[P('Acceso directo de cada cliente a MongoDB'),P('Rechazada'),P('Expondría la base de datos y duplicaría controles de seguridad en cada cliente.')],[P('Base de datos independiente por aplicación'),P('Rechazada'),P('Generaría datos inconsistentes y requeriría sincronización adicional.')],[P('API REST compartida con MongoDB'),P('Aceptada'),P('Centraliza datos, autorización y validación de resultados.')],[P('Backend administrado de terceros'),P('Diferida'),P('Puede evaluarse después; el MVP mantiene la propuesta Node.js, Express y MongoDB documentada.')]], [2.25*inch,1.05*inch,3.7*inch]),Paragraph('Implicaciones de implementación',styles['H'])]
for i,x in enumerate(['Definir endpoints para autenticación, perfil, misiones, guías, intentos y progreso.','Modelar las colecciones usuarios, misiones, intentos, progresos, guias y registros_administrativos.','Aplicar autenticación, autorización por rol y verificación de propiedad en cada solicitud.','Mantener contraseñas y secretos fuera del repositorio; almacenar contraseñas como hashes.','Probar los flujos Unity - API, Flutter - API y React - API antes de considerar el MVP integrado.'],1): s.append(Paragraph(f'{i}. {x}',styles['B']))
s += [Paragraph('Criterios de revisión',styles['H']),Paragraph('Esta ADR deberá revisarse si se adopta otro proveedor de identidad, cambia el modelo de despliegue, se requiere sincronización sin conexión más amplia o se incorporan nuevos roles institucionales.',styles['B'])]
doc.build(s,onFirstPage=page,onLaterPages=page); print(OUT)
