import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';

/// Opciones visuales del acceso social, pendiente de activar en Keycloak.
class SocialLoginIcons extends StatelessWidget {
  const SocialLoginIcons({super.key});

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
            for (final provider in _Provider.values)
              Semantics(
                label: '${provider.label}: acceso social no disponible',
                button: true,
                enabled: false,
                child: ExcludeSemantics(
                  child: Tooltip(
                    message: '${provider.label}: acceso social no disponible',
                    child: SizedBox.square(
                      dimension: 60,
                      child: IconButton(
                        onPressed: null,
                        style: IconButton.styleFrom(
                          disabledBackgroundColor: AppColors.surface,
                          side: const BorderSide(color: AppColors.border),
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(14),
                          ),
                          padding: const EdgeInsets.all(15),
                        ),
                        icon: Opacity(
                          opacity: .65,
                          child: CustomPaint(
                            size: const Size.square(29),
                            painter: _BrandPainter(provider),
                          ),
                        ),
                      ),
                    ),
                  ),
                ),
              ),
          ],
        ),
        const SizedBox(height: 12),
        const Text(
          'Acceso social no disponible por el momento.',
          textAlign: TextAlign.center,
          style: TextStyle(color: AppColors.textSecondary, fontSize: 11),
        ),
      ],
    ),
  );
}

enum _Provider {
  google('Google'),
  facebook('Facebook'),
  linkedin('LinkedIn');

  const _Provider(this.label);
  final String label;
}

/// Vectores locales: no requieren red, fuentes de marcas ni nuevos paquetes.
class _BrandPainter extends CustomPainter {
  const _BrandPainter(this.provider);
  final _Provider provider;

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
      case _Provider.google:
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
      case _Provider.facebook:
        paint.color = const Color(0xFF1877F2);
        canvas.drawCircle(const Offset(24, 24), 22, paint);
        draw(
          Path()
            ..moveTo(27.2, 45.8)
            ..lineTo(27.2, 29.2)
            ..lineTo(32.8, 29.2)
            ..lineTo(33.64, 22.7)
            ..lineTo(27.2, 22.7)
            ..lineTo(27.2, 18.54)
            ..cubicTo(27.2, 16.66, 27.72, 15.38, 30.44, 15.38)
            ..lineTo(33.9, 15.38)
            ..lineTo(33.9, 9.58)
            ..cubicTo(32.9, 9.45, 31.2, 9.32, 28.86, 9.32)
            ..cubicTo(23.86, 9.32, 20.46, 12.32, 20.46, 17.84)
            ..lineTo(20.46, 22.7)
            ..lineTo(14.8, 22.7)
            ..lineTo(14.8, 29.2)
            ..lineTo(20.44, 29.2)
            ..lineTo(20.44, 45.72)
            ..close(),
          0xFFFFFFFF,
        );
      case _Provider.linkedin:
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
