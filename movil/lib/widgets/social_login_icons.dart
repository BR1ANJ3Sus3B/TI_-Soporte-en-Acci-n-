import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/services/auth_service.dart';

/// Accesos sociales dirigidos a los proveedores configurados en Keycloak.
class SocialLoginIcons extends StatelessWidget {
  const SocialLoginIcons({super.key, required this.onSelected, this.busy = false});

  final ValueChanged<SocialIdentityProvider> onSelected;
  final bool busy;

  @override
  Widget build(BuildContext context) => Padding(
    padding: const EdgeInsets.only(top: 22, bottom: 10),
    child: Column(
      children: <Widget>[
        const Row(
          children: <Widget>[
            Expanded(child: Divider(color: AppColors.border)),
            Padding(
              padding: EdgeInsets.symmetric(horizontal: 12),
              child: Text(
                'O CONTINÚA CON',
                style: TextStyle(
                  color: AppColors.textSecondary,
                  fontSize: 9,
                  letterSpacing: 1.5,
                ),
              ),
            ),
            Expanded(child: Divider(color: AppColors.border)),
          ],
        ),
        const SizedBox(height: 16),
        Wrap(
          spacing: 16,
          runSpacing: 12,
          alignment: WrapAlignment.center,
          children: <Widget>[
            for (final provider in SocialIdentityProvider.values)
              Semantics(
                label: 'Continuar con ${provider.label}',
                button: true,
                enabled: !busy,
                child: ExcludeSemantics(
                  child: Tooltip(
                    message: 'Continuar con ${provider.label}',
                    child: SizedBox.square(
                      dimension: 60,
                      child: IconButton(
                        onPressed: busy ? null : () => onSelected(provider),
                        style: IconButton.styleFrom(
                          backgroundColor: AppColors.surface,
                          side: const BorderSide(color: AppColors.border),
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(14),
                          ),
                          padding: const EdgeInsets.all(8),
                        ),
                        icon: CustomPaint(
                          size: const Size.square(29),
                          painter: _BrandPainter(provider),
                        ),
                      ),
                    ),
                  ),
                ),
              ),
          ],
        ),
        const SizedBox(height: 12),
        const Text('El acceso con proveedores sociales aún no está disponible.',
            textAlign: TextAlign.center,
            style: TextStyle(color: AppColors.textSecondary, fontSize: 11)),
      ],
    ),
  );
}

/// Vectores locales: no requieren red, fuentes de marcas ni nuevos paquetes.
class _BrandPainter extends CustomPainter {
  const _BrandPainter(this.provider);
  final SocialIdentityProvider provider;

  @override
  void paint(Canvas canvas, Size size) {
    canvas.save();
    canvas.scale(size.width / 48, size.height / 48);
    final paint = Paint()..isAntiAlias = true;
    void draw(Path path, int color) {
      paint.color = Color(color);
      canvas.drawPath(path, paint);
    }

    switch (provider) {
      case SocialIdentityProvider.google:
        draw(
          Path()
            ..moveTo(24, 12.02)
            ..cubicTo(27, 12.02, 29.7, 13.05, 31.83, 15.06)
            ..lineTo(37.7, 9.2)
            ..cubicTo(34.1, 5.8, 29.5, 4, 24, 4)
            ..cubicTo(16.1, 4, 9.25, 8.58, 5.78, 15.27)
            ..lineTo(12.6, 20.42)
            ..cubicTo(14.21, 15.6, 18.7, 12.02, 24, 12.02)
            ..close(),
          0xFFEA4335,
        );
        draw(
          Path()
            ..moveTo(12.6, 27.58)
            ..cubicTo(11.8, 25.2, 11.8, 22.8, 12.6, 20.42)
            ..lineTo(5.78, 15.27)
            ..cubicTo(3.4, 20, 3.4, 28, 6.14, 32.98)
            ..lineTo(12.6, 27.58)
            ..close(),
          0xFFFBBC05,
        );
        draw(
          Path()
            ..moveTo(24, 44)
            ..cubicTo(29.5, 44, 34.1, 42.17, 37.52, 39.04)
            ..lineTo(30.92, 34.04)
            ..cubicTo(29.09, 35.26, 26.75, 35.98, 24, 35.98)
            ..cubicTo(18.7, 35.98, 14.21, 32.4, 12.6, 27.58)
            ..lineTo(5.78, 32.73)
            ..cubicTo(9.25, 39.42, 16.1, 44, 24, 44)
            ..close(),
          0xFF34A853,
        );
        draw(
          Path()
            ..moveTo(43.61, 24.46)
            ..cubicTo(43.61, 23.1, 43.49, 21.79, 43.26, 20.53)
            ..lineTo(24, 20.53)
            ..lineTo(24, 27.97)
            ..lineTo(35, 27.97)
            ..cubicTo(34.5, 30.6, 33.1, 32.7, 30.92, 34.14)
            ..lineTo(30.92, 39.14)
            ..lineTo(37.52, 39.14)
            ..cubicTo(41.38, 35.58, 43.61, 30.34, 43.61, 24.46)
            ..close(),
          0xFF4285F4,
        );
      case SocialIdentityProvider.github:
        canvas.save();
        canvas.scale(3, 3);
        draw(
          Path()
            ..moveTo(8, 0)
            ..cubicTo(3.58, 0, 0, 3.58, 0, 8)
            ..cubicTo(0, 11.54, 2.29, 14.53, 5.47, 15.59)
            ..cubicTo(5.87, 15.66, 6.02, 15.42, 6.02, 15.21)
            ..cubicTo(6.02, 15.02, 6.01, 14.39, 6.01, 13.72)
            ..cubicTo(4, 14.09, 3.48, 13.23, 3.32, 12.78)
            ..cubicTo(3.23, 12.55, 2.84, 11.84, 2.5, 11.65)
            ..cubicTo(2.22, 11.5, 1.82, 11.13, 2.49, 11.12)
            ..cubicTo(3.12, 11.11, 3.57, 11.7, 3.72, 11.94)
            ..cubicTo(4.44, 13.15, 5.59, 12.81, 6.05, 12.6)
            ..cubicTo(6.12, 12.08, 6.33, 11.73, 6.56, 11.53)
            ..cubicTo(4.78, 11.33, 2.92, 10.64, 2.92, 7.58)
            ..cubicTo(2.92, 6.71, 3.23, 5.99, 3.74, 5.43)
            ..cubicTo(3.66, 5.23, 3.38, 4.41, 3.82, 3.31)
            ..cubicTo(3.82, 3.31, 4.49, 3.1, 6.02, 4.13)
            ..cubicTo(6.66, 3.95, 7.34, 3.86, 8.02, 3.86)
            ..cubicTo(8.7, 3.86, 9.38, 3.95, 10.02, 4.13)
            ..cubicTo(11.55, 3.09, 12.22, 3.31, 12.22, 3.31)
            ..cubicTo(12.66, 4.41, 12.38, 5.23, 12.3, 5.43)
            ..cubicTo(12.81, 5.99, 13.12, 6.7, 13.12, 7.58)
            ..cubicTo(13.12, 10.65, 11.25, 11.33, 9.47, 11.53)
            ..cubicTo(9.76, 11.78, 10.01, 12.26, 10.01, 13.01)
            ..cubicTo(10.01, 14.08, 10, 14.94, 10, 15.21)
            ..cubicTo(10, 15.42, 10.15, 15.67, 10.55, 15.59)
            ..cubicTo(13.71, 14.53, 16, 11.53, 16, 8)
            ..cubicTo(16, 3.58, 12.42, 0, 8, 0)
            ..close(),
          0xFFF3F7FF,
        );
        canvas.restore();
      case SocialIdentityProvider.linkedin:
        paint.color = const Color(0xFF0A66C2);
        canvas.drawRRect(
          RRect.fromRectAndRadius(
            const Rect.fromLTWH(2, 2, 44, 44),
            const Radius.circular(8),
          ),
          paint,
        );
        paint.color = Colors.white;
        canvas.drawCircle(const Offset(12.8, 12.8), 3.4, paint);
        canvas.drawRect(const Rect.fromLTWH(9.8, 19, 6, 19), paint);
        draw(
          Path()
            ..moveTo(19.8, 19)
            ..lineTo(25.6, 19)
            ..lineTo(25.6, 21.6)
            ..cubicTo(27, 19.4, 29, 18.5, 31.4, 18.5)
            ..cubicTo(37.6, 18.5, 38.8, 22.5, 38.8, 27.7)
            ..lineTo(38.8, 38)
            ..lineTo(32.8, 38)
            ..lineTo(32.8, 28.84)
            ..cubicTo(32.8, 26.64, 32.76, 23.8, 29.72, 23.8)
            ..cubicTo(26.68, 23.8, 26.18, 26.2, 26.18, 28.68)
            ..lineTo(26.18, 38)
            ..lineTo(19.8, 38)
            ..close(),
          0xFFFFFFFF,
        );
    }
    canvas.restore();
  }

  @override
  bool shouldRepaint(covariant _BrandPainter oldDelegate) =>
      provider != oldDelegate.provider;
}
