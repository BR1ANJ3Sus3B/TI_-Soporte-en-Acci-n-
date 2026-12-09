import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/services/app_data_repository.dart';
import 'package:ti_soporte_accion/services/auth_service.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/theme/app_typography.dart';
import 'package:ti_soporte_accion/widgets/async_content.dart';
import 'package:ti_soporte_accion/widgets/custom_bottom_nav.dart';
import 'package:ti_soporte_accion/widgets/demo_data_notice.dart';
import 'package:ti_soporte_accion/widgets/mission_card.dart';
import 'package:ti_soporte_accion/widgets/nova_panel.dart';
import 'package:ti_soporte_accion/widgets/xp_bar.dart';

class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key});
  static const String routeName = '/home';

  @override
  Widget build(BuildContext context) {
    final repository = AppDataRepository.instance;
    return Scaffold(
      body: Container(
        decoration: const BoxDecoration(gradient: AppColors.backgroundGradient),
        child: SafeArea(
          child: AsyncContent<DashboardData>(
            load: repository.getDashboard,
            builder: (context, data) => CustomScrollView(
              slivers: <Widget>[
                SliverPadding(
                  padding: const EdgeInsets.all(20),
                  sliver: SliverToBoxAdapter(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: <Widget>[
                        Text('NOVATECH  /  SOPORTE EN ACCIÓN',
                            style: AppTypography.label(11, color: AppColors.cyan)),
                        const SizedBox(height: 10),
                        Text(
                          'Bienvenido, ${AuthService.instance.displayName}',
                          style: AppTypography.heading(24),
                        ),
                        const SizedBox(height: 8),
                        Text(
                          'NovaTech Solutions · ${AuthService.instance.roleLabel}',
                          style: AppTypography.label(14),
                        ),
                        if (repository.demoMode) ...[
                          const SizedBox(height: 12),
                          const DemoDataNotice(
                            message:
                                'Perfil, misión, nivel y XP '
                                'son datos locales de demostración.',
                          ),
                        ] else ...[
                          const SizedBox(height: 12),
                          const DemoDataNotice(
                            message:
                                'La consulta usa el backend. '
                                'La API todavía no recibe resultados verificados desde Unity.',
                          ),
                        ],
                        const SizedBox(height: 16),
                        NovaPanel(
                          child: XpBar(
                            current: data.profile.currentXp,
                            max: data.profile.xpForNextLevel,
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
                SliverPadding(
                  padding: const EdgeInsets.symmetric(horizontal: 20),
                  sliver: SliverToBoxAdapter(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: <Widget>[
                        Text('Misión actual', style: AppTypography.heading(19)),
                        const SizedBox(height: 12),
                        if (data.currentMission case final mission?)
                          MissionCard(
                            mission: mission,
                            onTap: () => Navigator.of(context).pushNamed(
                              '/mission-detail',
                              arguments: mission.id,
                            ),
                          )
                        else
                          const NovaPanel(
                            child: Text(
                              'No hay misiones publicadas o en curso para esta cuenta.',
                              style: TextStyle(color: AppColors.textSecondary),
                            ),
                          ),
                      ],
                    ),
                  ),
                ),
                SliverPadding(
                  padding: const EdgeInsets.fromLTRB(20, 24, 20, 32),
                  sliver: SliverToBoxAdapter(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text('Explora', style: AppTypography.heading(19)),
                        const SizedBox(height: 12),
                        _QuickLink(icon: Icons.assignment_outlined, title: 'Ver misiones', subtitle: 'Consulta tus tareas', route: '/missions'),
                        const SizedBox(height: 10),
                        _QuickLink(icon: Icons.map_outlined, title: 'Mapa', subtitle: 'Explora las áreas', route: '/map'),
                        const SizedBox(height: 10),
                        _QuickLink(icon: Icons.insights_rounded, title: 'Mi progreso', subtitle: 'Revisa tus avances', route: '/progress'),
                        const SizedBox(height: 10),
                        _QuickLink(icon: Icons.support_agent_rounded, title: 'Ayuda técnica', subtitle: 'Busca soluciones de la comunidad', route: '/technical-search'),
                        const SizedBox(height: 10),
                        const _RoleExplorer(),
                      ],
                    ),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
      bottomNavigationBar: CustomBottomNav(
        currentIndex: 0,
        onTap: (index) {
          const routes = <String>[
            '/home',
            '/missions',
            '/achievements',
            '/profile',
          ];
          if (index != 0) {
            Navigator.of(context).pushReplacementNamed(routes[index]);
          }
        },
      ),
    );
  }
}

class _RoleExplorer extends StatefulWidget {
  const _RoleExplorer();

  @override
  State<_RoleExplorer> createState() => _RoleExplorerState();
}

class _RoleExplorerState extends State<_RoleExplorer> {
  static const _roles = <String, String>{
    'Estudiante/Jugador': 'Explora misiones y consulta tu progreso.',
    'Docente/Evaluador': 'Seguimiento y evaluación del aprendizaje.',
    'Administrador': 'Administración de usuarios y servicios.',
    'Editor de contenido': 'Gestión del contenido educativo.',
    'Institución educativa': 'Visión institucional del aprendizaje.',
  };
  String _selected = 'Estudiante/Jugador';

  @override
  Widget build(BuildContext context) => NovaPanel(
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: <Widget>[
        Text('Explora los roles', style: AppTypography.heading(17)),
        const SizedBox(height: 8),
        Text('Vista informativa: cambiar esta opción no modifica los permisos de tu cuenta.',
            style: AppTypography.label(12)),
        const SizedBox(height: 14),
        DropdownButtonFormField<String>(
          initialValue: _selected,
          isExpanded: true,
          decoration: const InputDecoration(labelText: 'Rol de la vista'),
          items: _roles.keys.map((role) => DropdownMenuItem<String>(
            value: role,
            child: Text(role, overflow: TextOverflow.ellipsis),
          )).toList(),
          onChanged: (role) {
            if (role != null) setState(() => _selected = role);
          },
        ),
        const SizedBox(height: 12),
        Text(_roles[_selected]!, style: AppTypography.body(13, color: AppColors.textSecondary)),
      ],
    ),
  );
}

class _QuickLink extends StatelessWidget {
  const _QuickLink({required this.icon, required this.title, required this.subtitle, required this.route});
  final IconData icon;
  final String title;
  final String subtitle;
  final String route;

  @override
  Widget build(BuildContext context) => NovaPanel(
    padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
    onTap: () => Navigator.of(context).pushNamed(route),
    child: Row(children: [
      Container(
        padding: const EdgeInsets.all(10),
        decoration: BoxDecoration(color: AppColors.cyan.withValues(alpha: .12), borderRadius: BorderRadius.circular(10)),
        child: Icon(icon, color: AppColors.cyan),
      ),
      const SizedBox(width: 14),
      Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
        Text(title, style: AppTypography.heading(15)),
        const SizedBox(height: 3),
        Text(subtitle, style: AppTypography.label(12)),
      ])),
      const Icon(Icons.chevron_right_rounded, color: AppColors.textSecondary),
    ]),
  );
}
