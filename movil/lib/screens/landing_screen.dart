import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/services/auth_service.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/theme/app_typography.dart';
import 'package:ti_soporte_accion/widgets/nova_panel.dart';

/// Portada pública de la aplicación móvil.
class LandingScreen extends StatefulWidget {
  const LandingScreen({super.key});
  static const routeName = '/landing';

  @override
  State<LandingScreen> createState() => _LandingScreenState();
}

class _LandingScreenState extends State<LandingScreen> {
  bool _busy = false;

  Future<void> _explore(String route) async {
    if (_busy) return;
    setState(() => _busy = true);
    try {
      final auth = AuthService.instance;
      if (!auth.isAuthenticated && !auth.isGuest) {
        await auth.continueAsGuest();
      }
      if (mounted) Navigator.of(context).pushNamed(route);
    } catch (_) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            content: Text('No se pudo abrir el contenido. Inténtalo de nuevo.'),
          ),
        );
      }
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final auth = AuthService.instance;
    return Scaffold(
      backgroundColor: AppColors.background,
      body: SafeArea(
        child: Center(
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 720),
            child: ListView(
              padding: const EdgeInsets.fromLTRB(20, 18, 20, 40),
              children: [
                Row(
                  children: [
                    const Icon(
                      Icons.hub_rounded,
                      color: AppColors.cyan,
                      size: 30,
                    ),
                    const SizedBox(width: 10),
                    Expanded(
                      child: Text(
                        'TI: SOPORTE EN ACCIÓN',
                        style: AppTypography.heading(15),
                      ),
                    ),
                    TextButton(
                      onPressed: () => Navigator.of(
                        context,
                      ).pushNamed(auth.isAuthenticated ? '/profile' : '/login'),
                      child: Text(
                        auth.isAuthenticated ? 'Mi perfil' : 'Iniciar sesión',
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 28),
                Text(
                  'TU AVENTURA COMIENZA AQUÍ',
                  style: AppTypography.label(11, color: AppColors.cyan),
                ),
                const SizedBox(height: 12),
                Text(
                  'Conviértete en el héroe del soporte TI',
                  style: AppTypography.heading(32),
                ),
                const SizedBox(height: 12),
                Text(
                  'Aprende, explora incidentes y descubre misiones en NovaTech.',
                  style: AppTypography.body(16, color: AppColors.textSecondary),
                ),
                const SizedBox(height: 20),
                ClipRRect(
                  borderRadius: BorderRadius.circular(18),
                  child: Image.asset(
                    'assets/art/landing-alex.png',
                    height: 230,
                    width: double.infinity,
                    fit: BoxFit.cover,
                    semanticLabel: 'Alex en su espacio de trabajo de NovaTech',
                  ),
                ),
                const SizedBox(height: 18),
                NovaPrimaryButton(
                  label: 'Comenzar aventura',
                  icon: Icons.sports_esports_outlined,
                  onPressed: _busy ? null : () => _explore('/home'),
                ),
                const SizedBox(height: 8),
                OutlinedButton.icon(
                  onPressed: _busy ? null : () => _explore('/missions'),
                  icon: const Icon(Icons.assignment_outlined),
                  label: const Text('Explorar misiones'),
                ),
                const SizedBox(height: 24),
                const _InfoCard(
                  icon: Icons.sports_esports_outlined,
                  title: 'Aprende jugando',
                  text: 'Explora conceptos de soporte TI a través de desafíos.',
                ),
                const _InfoCard(
                  icon: Icons.assignment_turned_in_outlined,
                  title: 'Resuelve misiones',
                  text: 'Analiza incidentes y descubre cómo abordarlos.',
                  accent: AppColors.warning,
                ),
                const _InfoCard(
                  icon: Icons.workspace_premium_outlined,
                  title: 'Descubre insignias',
                  text: 'Consulta los logros y sus requisitos de obtención.',
                  accent: AppColors.purple,
                ),
                const _SectionTitle(
                  kicker: 'CONOCE A ALEX',
                  title: 'Una nueva aventura comienza en NovaTech',
                ),
                Text(
                  'Es el primer día de Alex como técnico de soporte en NovaTech Solutions. Entre equipos que no responden, problemas de conexión y usuarios que necesitan ayuda, cada incidente es una oportunidad para aprender.',
                  style: AppTypography.body(15, color: AppColors.textSecondary),
                ),
                const SizedBox(height: 12),
                Text(
                  'Con la orientación de Martín y el apoyo del equipo, Alex observa, hace preguntas y busca soluciones. Tú acompañas sus decisiones mientras descubre el trabajo de un profesional de TI.',
                  style: AppTypography.body(15, color: AppColors.textSecondary),
                ),
                const _SectionTitle(
                  kicker: 'TU MISIÓN, PASO A PASO',
                  title: 'Así se juega',
                ),
                const _InfoCard(
                  icon: Icons.looks_one_outlined,
                  title: 'Elige una misión',
                  text: 'Conoce el problema y descubre qué necesita el equipo de NovaTech.',
                ),
                const _InfoCard(
                  icon: Icons.search_rounded,
                  title: 'Investiga el incidente',
                  text: 'Observa el entorno, habla con los personajes y revisa las pistas.',
                ),
                const _InfoCard(
                  icon: Icons.check_circle_outline_rounded,
                  title: 'Aplica una solución',
                  text: 'Elige cómo actuar y aprende del proceso para resolver el problema.',
                ),
                Text(
                  'Las actividades se realizan en el videojuego; la aplicación permite consultar información y recursos.',
                  style: AppTypography.label(12),
                ),
                const _SectionTitle(
                  kicker: 'EXPLORA NOVATECH',
                  title: 'Conoce las áreas',
                ),
                const _InfoCard(
                  icon: Icons.meeting_room_outlined,
                  title: 'Recepción',
                  text: 'El punto de llegada a NovaTech y de encuentro con el equipo.',
                ),
                const _InfoCard(
                  icon: Icons.business_outlined,
                  title: 'Oficinas',
                  text: 'Espacios de trabajo donde surgen necesidades de soporte.',
                  accent: AppColors.warning,
                ),
                const _InfoCard(
                  icon: Icons.dns_outlined,
                  title: 'Zona de servidores',
                  text: 'Un entorno dedicado a la infraestructura y la conectividad.',
                  accent: AppColors.purple,
                ),
                TextButton.icon(
                  onPressed: _busy ? null : () => _explore('/map'),
                  icon: const Icon(Icons.map_outlined),
                  label: const Text('Explorar el mapa'),
                ),
                const _SectionTitle(
                  kicker: 'EL EQUIPO DE NOVATECH',
                  title: 'No trabajas solo',
                ),
                const _InfoCard(
                  icon: Icons.person_outline,
                  title: 'Martín · Mentor y jefe de TI',
                  text: 'Orienta a Alex y le asigna misiones para comenzar.',
                ),
                const _InfoCard(
                  icon: Icons.support_agent_outlined,
                  title: 'Sofía · Equipo de soporte',
                  text:
                      'Participa en la coordinación y atención de incidentes.',
                ),
                const _InfoCard(
                  icon: Icons.lan_outlined,
                  title: 'Richard · Redes e infraestructura',
                  text: 'Comparte su experiencia con redes y servidores.',
                  accent: AppColors.purple,
                ),
                const _InfoCard(
                  icon: Icons.code_rounded,
                  title: 'Marco · Desarrollo de software',
                  text: 'Aporta su conocimiento de programación y bases de datos.',
                  accent: AppColors.warning,
                ),
                const _SectionTitle(
                  kicker: 'PREPÁRATE PARA EL DESAFÍO',
                  title: 'Misiones destacadas',
                ),
                const _InfoCard(
                  icon: Icons.router_outlined,
                  title: 'Diagnóstico de red',
                  text:
                      'Identifica el origen de una incidencia de conectividad.',
                ),
                const _InfoCard(
                  icon: Icons.security_outlined,
                  title: 'Alerta de phishing',
                  text: 'Analiza señales de un correo sospechoso.',
                ),
                const _InfoCard(
                  icon: Icons.backup_outlined,
                  title: 'Recuperación segura',
                  text: 'Planea una restauración sin comprometer información.',
                ),
                Text(
                  'Vista de consulta inspirada en la PWA. El catálogo disponible depende de la API de la aplicación.',
                  style: AppTypography.label(12),
                ),
                TextButton.icon(
                  onPressed: _busy ? null : () => _explore('/missions'),
                  icon: const Icon(Icons.arrow_forward_rounded),
                  label: const Text('Ver misiones'),
                ),
                const _SectionTitle(
                  kicker: '¿TIENES DUDAS?',
                  title: 'Preguntas frecuentes',
                ),
                const _Question(
                  question: '¿Para quién es este proyecto?',
                  answer: 'Para estudiantes y personas interesadas en conocer y practicar conceptos de soporte técnico e informática.',
                ),
                const _Question(
                  question: '¿Cómo puedo acceder?',
                  answer: 'Puedes explorar el contenido público o iniciar sesión desde la parte superior de la portada.',
                ),
                const _Question(
                  question: '¿Qué puedo consultar sin conexión?',
                  answer: 'Algunos contenidos públicos previamente guardados pueden estar disponibles sin conexión. El inicio de sesión y los servicios en línea necesitan Internet.',
                ),
                const _Question(
                  question: '¿Puedo jugar desde esta aplicación?',
                  answer: 'La aplicación permite consultar misiones y recursos. El videojuego se ejecuta por separado.',
                ),
                const _SectionTitle(
                  kicker: 'EQUIPO Y PROYECTO',
                  title: 'Creado para aprender haciendo',
                ),
                Text(
                  'TI: Soporte en Acción es un proyecto educativo de NovaTech Solutions que reúne un videojuego y aplicaciones para acercar los retos del soporte tecnológico a quienes desean aprender.',
                  style: AppTypography.body(15, color: AppColors.textSecondary),
                ),
                const SizedBox(height: 28),
                const Divider(color: AppColors.border),
                const SizedBox(height: 12),
                Text(
                  'TI: SOPORTE EN ACCIÓN · NOVATECH',
                  style: AppTypography.label(11, color: AppColors.cyan),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}

class _SectionTitle extends StatelessWidget {
  const _SectionTitle({required this.kicker, required this.title});
  final String kicker;
  final String title;
  @override
  Widget build(BuildContext context) => Padding(
    padding: const EdgeInsets.only(top: 36, bottom: 16),
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(kicker, style: AppTypography.label(11, color: AppColors.cyan)),
        const SizedBox(height: 7),
        Text(title, style: AppTypography.heading(23)),
      ],
    ),
  );
}

class _InfoCard extends StatelessWidget {
  const _InfoCard({
    required this.icon,
    required this.title,
    required this.text,
    this.accent = AppColors.cyan,
  });
  final IconData icon;
  final String title;
  final String text;
  final Color accent;
  @override
  Widget build(BuildContext context) => Padding(
    padding: const EdgeInsets.only(bottom: 10),
    child: NovaPanel(
      accent: accent,
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Icon(icon, color: accent, size: 28),
          const SizedBox(width: 14),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(title, style: AppTypography.heading(16)),
                const SizedBox(height: 5),
                Text(
                  text,
                  style: AppTypography.body(13, color: AppColors.textSecondary),
                ),
              ],
            ),
          ),
        ],
      ),
    ),
  );
}

class _Question extends StatelessWidget {
  const _Question({required this.question, required this.answer});
  final String question;
  final String answer;
  @override
  Widget build(BuildContext context) => Padding(
    padding: const EdgeInsets.only(bottom: 8),
    child: NovaPanel(
      padding: EdgeInsets.zero,
      child: ExpansionTile(
        title: Text(question, style: AppTypography.heading(15)),
        iconColor: AppColors.cyan,
        collapsedIconColor: AppColors.cyan,
        childrenPadding: const EdgeInsets.fromLTRB(16, 0, 16, 16),
        children: [
          Text(
            answer,
            style: AppTypography.body(13, color: AppColors.textSecondary),
          ),
        ],
      ),
    ),
  );
}
