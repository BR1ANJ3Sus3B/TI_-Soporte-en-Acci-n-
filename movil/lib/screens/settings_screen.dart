import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/services/auth_service.dart';
import 'package:ti_soporte_accion/services/app_data_repository.dart';
import 'package:ti_soporte_accion/screens/hardware_scan_screen.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/theme/app_typography.dart';
import 'package:ti_soporte_accion/widgets/custom_bottom_nav.dart';
import 'package:ti_soporte_accion/widgets/demo_data_notice.dart';
import 'package:ti_soporte_accion/widgets/nova_panel.dart';

/// Ajustes reales disponibles en esta fase: cuenta, sesión y versión.
class SettingsScreen extends StatelessWidget {
  const SettingsScreen({super.key});

  static const String routeName = '/settings';

  Future<void> _logout(BuildContext context) async {
    final navigator = Navigator.of(context);
    final messenger = ScaffoldMessenger.of(context);
    try {
      await AuthService.instance.logout();
    } catch (_) {
      messenger.showSnackBar(
        const SnackBar(
          content: Text(
            'No se completó el cierre de sesión de forma segura. Revisa la conexión e inténtalo de nuevo.',
          ),
        ),
      );
    }
    if (!navigator.mounted) return;
    navigator.pushNamedAndRemoveUntil('/login', (_) => false);
  }

  @override
  Widget build(BuildContext context) {
    final auth = AuthService.instance;
    final repository = AppDataRepository.instance;
    return Scaffold(
      appBar: AppBar(title: const Text('Ajustes')),
      body: Container(
        decoration: const BoxDecoration(gradient: AppColors.backgroundGradient),
        child: SafeArea(
          child: ListView(
            padding: const EdgeInsets.all(20),
            children: <Widget>[
              Text('Cuenta', style: Theme.of(context).textTheme.headlineSmall),
              const SizedBox(height: 12),
              NovaPanel(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        const CircleAvatar(
                          backgroundColor: AppColors.surfaceDark,
                          child: Icon(
                            Icons.person,
                            color: AppColors.primaryCyan,
                          ),
                        ),
                        const SizedBox(width: 12),
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(
                                auth.displayName,
                                style: Theme.of(context).textTheme.titleMedium,
                              ),
                              const SizedBox(height: 4),
                              Text(
                                auth.email.isEmpty
                                    ? 'Correo no disponible'
                                    : auth.email,
                                style: Theme.of(context).textTheme.bodySmall
                                    ?.copyWith(color: AppColors.textSecondary),
                              ),
                            ],
                          ),
                        ),
                      ],
                    ),
                    const Divider(height: 24),
                    _AccountValue(
                      label: 'Rol indicado por Keycloak',
                      value: auth.roleLabel,
                    ),
                    const SizedBox(height: 10),
                    _AccountValue(
                      label: 'Sesión',
                      value: auth.isAuthenticated
                          ? 'Autenticada'
                          : 'Sin sesión',
                    ),
                    const SizedBox(height: 16),
                    SizedBox(
                      width: double.infinity,
                      child: OutlinedButton.icon(
                        onPressed: () => _logout(context),
                        icon: const Icon(Icons.logout_rounded),
                        label: const Text('Cerrar sesión'),
                      ),
                    ),
                  ],
                ),
              ),
              const SizedBox(height: 20),
              Text('Diagnóstico local', style: Theme.of(context).textTheme.headlineSmall),
              const SizedBox(height: 12),
              NovaPanel(
                child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  const Text('Analiza el hardware del dispositivo Windows de forma local. No ejecuta comandos recibidos desde la red.'),
                  const SizedBox(height: 12),
                  SizedBox(width: double.infinity, child: FilledButton.icon(onPressed: () => Navigator.of(context).pushNamed(HardwareScanScreen.routeName), icon: const Icon(Icons.memory_rounded), label: const Text('ESCANEAR COMPUTADORA'))),
                ]),
              ),
              const SizedBox(height: 20),
              Text(
                'Datos y sincronización',
                style: Theme.of(context).textTheme.headlineSmall,
              ),
              const SizedBox(height: 12),
              if (repository.demoMode)
                const DemoDataNotice(
                  message:
                      'Modo de demostración activo. '
                      'Los datos educativos no se sincronizan con Unity ni la PWA.',
                )
              else
                Text(
                  repository.apiConfigurationIssue ??
                      'API_BASE_URL configurada; el acceso real depende de que API/MongoDB '
                          'estén activos y Keycloak emita la audiencia requerida.',
                  style: AppTypography.label(
                    13,
                    color: repository.apiConfigured
                        ? AppColors.warning
                        : AppColors.error,
                  ),
                ),
              const SizedBox(height: 20),
              Text(
                'Tecnologías del proyecto',
                style: Theme.of(context).textTheme.headlineSmall,
              ),
              const SizedBox(height: 8),
              Text(
                'Información sobre los servicios de la aplicación y su infraestructura.',
                style: AppTypography.body(13, color: AppColors.textSecondary),
              ),
              const SizedBox(height: 12),
              const NovaPanel(
                child: Column(
                  children: <Widget>[
                    _IntegrationItem(
                      icon: Icons.lock_outline,
                      name: 'Keycloak',
                      detail: 'Inicio de sesión y roles de usuario.',
                    ),
                    _IntegrationItem(
                      icon: Icons.people_outline,
                      name: 'Login con redes sociales',
                      detail: 'Google, GitHub y LinkedIn mediante Keycloak.',
                    ),
                    _IntegrationItem(
                      icon: Icons.public,
                      name: 'API externa',
                      detail: 'Búsqueda de ayuda técnica en Stack Exchange.',
                    ),
                    _IntegrationItem(
                      icon: Icons.dns_outlined,
                      name: 'API propia',
                      detail: 'Consulta de misiones, perfil y progreso del proyecto.',
                    ),
                    _IntegrationItem(
                      icon: Icons.dashboard_outlined,
                      name: 'Grafana',
                      detail: 'Paneles de monitoreo del servidor.',
                    ),
                    _IntegrationItem(
                      icon: Icons.article_outlined,
                      name: 'Loki',
                      detail: 'Registros del servidor; integración pendiente.',
                    ),
                    _IntegrationItem(
                      icon: Icons.monitor_heart_outlined,
                      name: 'Prometheus',
                      detail: 'Métricas y disponibilidad de los servicios.',
                      last: true,
                    ),
                  ],
                ),
              ),
              const SizedBox(height: 20),
              Text(
                'Privacidad y seguridad',
                style: Theme.of(context).textTheme.headlineSmall,
              ),
              const SizedBox(height: 12),
              const NovaPanel(
                child: Text(
                  'La contraseña se solicita directamente a Keycloak. Los tokens '
                  'se guardan en Android Keystore / iOS Keychain. La API debe validar '
                  'firma, issuer, audiencia, expiración y permisos en cada solicitud.',
                  style: TextStyle(color: AppColors.textSecondary, height: 1.5),
                ),
              ),
              const SizedBox(height: 20),
              const _AccountValue(label: 'Versión', value: '1.0.0+1'),
              const SizedBox(height: 100),
            ],
          ),
        ),
      ),
      bottomNavigationBar: CustomBottomNav(
        currentIndex: 0,
        onTap: (int index) {
          const routes = <String>[
            '/home',
            '/missions',
            '/achievements',
            '/profile',
          ];
          Navigator.of(context).pushReplacementNamed(routes[index]);
        },
      ),
    );
  }
}

class _IntegrationItem extends StatelessWidget {
  const _IntegrationItem({
    required this.icon,
    required this.name,
    required this.detail,
    this.last = false,
  });

  final IconData icon;
  final String name;
  final String detail;
  final bool last;

  @override
  Widget build(BuildContext context) => Column(
    children: <Widget>[
      Padding(
        padding: const EdgeInsets.symmetric(vertical: 10),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: <Widget>[
            Icon(icon, color: AppColors.cyan, size: 23),
            const SizedBox(width: 12),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: <Widget>[
                  Text(name, style: Theme.of(context).textTheme.titleSmall),
                  const SizedBox(height: 3),
                  Text(detail,
                      style: AppTypography.body(12, color: AppColors.textSecondary)),
                ],
              ),
            ),
          ],
        ),
      ),
      if (!last) const Divider(height: 1),
    ],
  );
}

class _AccountValue extends StatelessWidget {
  const _AccountValue({required this.label, required this.value});
  final String label;
  final String value;

  @override
  Widget build(BuildContext context) => Row(
    mainAxisAlignment: MainAxisAlignment.spaceBetween,
    children: [
      Expanded(
        child: Text(
          label,
          style: const TextStyle(color: AppColors.textSecondary),
        ),
      ),
      const SizedBox(width: 12),
      Flexible(
        child: Text(
          value,
          textAlign: TextAlign.end,
          style: const TextStyle(
            color: AppColors.textPrimary,
            fontWeight: FontWeight.w600,
          ),
        ),
      ),
    ],
  );
}
