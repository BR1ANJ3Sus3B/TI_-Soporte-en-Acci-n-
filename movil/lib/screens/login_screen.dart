import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/services/auth_service.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/theme/app_typography.dart';
import 'package:ti_soporte_accion/widgets/nova_panel.dart';
import 'package:ti_soporte_accion/widgets/social_login_icons.dart';

/// Entrada pública: la cuenta es optativa y el invitado no toca Keycloak.
class LoginScreen extends StatefulWidget {
  const LoginScreen({super.key});
  static const String routeName = '/login';

  @override
  State<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends State<LoginScreen> {
  bool _busy = false;
  String? _message;
  final _email = TextEditingController();
  final _password = TextEditingController();

  @override
  void dispose() {
    _email.dispose();
    _password.dispose();
    super.dispose();
  }

  Future<void> _openEmailLogin() async {
    await showDialog<void>(context: context, builder: (dialogContext) => AlertDialog(
      title: const Text('Iniciar sesión'),
      content: Column(mainAxisSize: MainAxisSize.min, children: [
        TextField(controller: _email, keyboardType: TextInputType.emailAddress, autofillHints: const [AutofillHints.email], decoration: const InputDecoration(labelText: 'Correo electrónico')),
        TextField(controller: _password, obscureText: true, autofillHints: const [AutofillHints.password], decoration: const InputDecoration(labelText: 'Contraseña')),
      ]),
      actions: [
        TextButton(onPressed: () => Navigator.pop(dialogContext), child: const Text('Cancelar')),
        FilledButton(onPressed: () { Navigator.pop(dialogContext); _loginEmail(); }, child: const Text('Iniciar sesión')),
      ],
    ));
  }

  Future<void> _loginEmail() async {
    if (_busy) return;
    setState(() { _busy = true; _message = null; });
    try {
      await AuthService.instance.loginWithEmail(_email.text, _password.text);
      _password.clear();
      if (mounted) Navigator.of(context).pushNamedAndRemoveUntil('/home', (_) => false);
    } catch (_) {
      _password.clear();
      if (mounted) setState(() => _message = 'No se pudo iniciar sesión. Revisa tus datos y tu conexión.');
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  Future<void> _continueAsGuest() async {
    if (_busy) return;
    setState(() => _busy = true);
    try {
      await AuthService.instance.continueAsGuest();
      if (mounted) {
        Navigator.of(context).pushNamedAndRemoveUntil('/home', (_) => false);
      }
    } catch (_) {
      if (mounted) {
        setState(
          () => _message =
              'No se pudo guardar el acceso de invitado. Inténtalo de nuevo.',
        );
      }
    } finally {
      if (mounted) setState(() => _busy = false);
    }
  }

  @override
  Widget build(BuildContext context) => Scaffold(
    body: Container(
      decoration: const BoxDecoration(gradient: AppColors.backgroundGradient),
      child: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.symmetric(horizontal: 22, vertical: 24),
          child: Center(
            child: ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 560),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: <Widget>[
                  Row(
                    children: <Widget>[
                      Container(
                        width: 38,
                        height: 38,
                        decoration: BoxDecoration(
                          color: AppColors.cyan,
                          borderRadius: BorderRadius.circular(11),
                        ),
                        child: const Icon(Icons.hub_rounded,
                            color: AppColors.backgroundDark, size: 23),
                      ),
                      const SizedBox(width: 10),
                      Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: <Widget>[
                          Text('TI: Soporte', style: AppTypography.heading(17)),
                          Text('EN ACCIÓN · NOVATECH',
                              style: AppTypography.label(9, color: AppColors.textSecondary)),
                        ],
                      ),
                    ],
                  ),
                  const SizedBox(height: 36),
                  Align(
                    alignment: Alignment.centerLeft,
                    child: Container(
                      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                      decoration: BoxDecoration(
                        color: AppColors.cyan.withValues(alpha: .09),
                        borderRadius: BorderRadius.circular(30),
                        border: Border.all(color: AppColors.cyan.withValues(alpha: .22)),
                      ),
                      child: Text('TU AVENTURA EMPIEZA AQUÍ',
                          style: AppTypography.label(10, color: AppColors.cyan)),
                    ),
                  ),
                  const SizedBox(height: 10),
                  Text('Tu aventura en soporte TI',
                      style: AppTypography.heading(35).copyWith(height: 1.12)),
                  Text('comienza aquí.',
                      style: AppTypography.heading(35).copyWith(color: AppColors.cyan, height: 1.12)),
                  const SizedBox(height: 15),
                  Text('Explora misiones y practica tus habilidades de soporte técnico.',
                      style: AppTypography.body(16, color: AppColors.textSecondary)),
                  const SizedBox(height: 20),
                  Wrap(
                    spacing: 8,
                    runSpacing: 8,
                    children: const <Widget>[
                      _FeatureChip(Icons.verified_user_outlined, 'Accede con tu cuenta'),
                      _FeatureChip(Icons.cloud_off_outlined, 'Contenido público sin conexión'),
                    ],
                  ),
                  const SizedBox(height: 32),
                  NovaPanel(
                    padding: const EdgeInsets.all(24),
                    accent: AppColors.cyan,
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.stretch,
                      children: <Widget>[
                        Row(children: <Widget>[
                          Container(
                            padding: const EdgeInsets.all(10),
                            decoration: BoxDecoration(
                              color: AppColors.cyan.withValues(alpha: .12),
                              borderRadius: BorderRadius.circular(12),
                            ),
                            child: const Icon(Icons.bolt_rounded, color: AppColors.cyan),
                          ),
                          const SizedBox(width: 12),
                          Expanded(child: Text('Comienza a explorar', style: AppTypography.heading(22))),
                        ]),
                        const SizedBox(height: 8),
                        Text('Entra como invitado o accede a tu cuenta para guardar tu progreso.',
                            style: AppTypography.body(14, color: AppColors.textSecondary)),
                        const SizedBox(height: 20),
                        FilledButton.icon(
                          style: FilledButton.styleFrom(minimumSize: const Size.fromHeight(50)),
                          onPressed: _busy ? null : _continueAsGuest,
                          icon: const Icon(Icons.play_arrow_rounded),
                          label: const Text('Comenzar como invitado'),
                        ),
                        const SizedBox(height: 10),
                        OutlinedButton.icon(
                          style: OutlinedButton.styleFrom(minimumSize: const Size.fromHeight(50)),
                          onPressed: _busy ? null : _openEmailLogin,
                          icon: const Icon(Icons.login_rounded),
                          label: const Text('Iniciar sesión'),
                        ),
                        const SizedBox(height: 10),
                        OutlinedButton.icon(
                          style: OutlinedButton.styleFrom(minimumSize: const Size.fromHeight(50)),
                          onPressed: null,
                          icon: const Icon(Icons.school_outlined),
                          label: const Text('Entrar como maestro'),
                        ),
                        SocialLoginIcons(
                          busy: true,
                          onSelected: (_) {},
                        ),
                        TextButton(
                          onPressed: _busy
                              ? null
                              : () => Navigator.of(context).pushNamed('/register'),
                          child: const Text('Crear una cuenta gratis'),
                        ),
                        if (_busy) const LinearProgressIndicator(),
                        if (_message != null)
                          Text(_message!,
                              textAlign: TextAlign.center,
                              style: AppTypography.body(13, color: AppColors.warning)),
                      ],
                    ),
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    ),
  );
}

class _FeatureChip extends StatelessWidget {
  const _FeatureChip(this.icon, this.label);
  final IconData icon;
  final String label;

  @override
  Widget build(BuildContext context) => Container(
    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
    decoration: BoxDecoration(
      color: const Color(0xFF0C2438),
      border: Border.all(color: const Color(0xFF27465C)),
      borderRadius: BorderRadius.circular(10),
    ),
    child: Row(
      mainAxisSize: MainAxisSize.min,
      children: <Widget>[
        Icon(icon, size: 18, color: AppColors.cyan),
        const SizedBox(width: 7),
        Text(label, style: AppTypography.label(13)),
      ],
    ),
  );
}
