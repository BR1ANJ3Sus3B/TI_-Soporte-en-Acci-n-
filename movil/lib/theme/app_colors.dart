import 'package:flutter/material.dart';

/// Tokens de diseño de NovaTech basados en la especificación Stitch del proyecto.
class AppColors {
  const AppColors._();

  static const Color primaryCyan = Color(0xFF4AE4EC);
  static const Color backgroundDark = Color(0xFF06132A);
  static const Color backgroundAlt = Color(0xFF101C34);
  static const Color surfaceDark = Color(0xFF020D25);
  static const Color containerDark = Color(0xFF0B1324);
  static const Color success = Color(0xFF41DEA7);
  static const Color successLight = Color(0xFF41DEA7);
  static const Color warning = Color(0xFFFFB45B);
  static const Color error = Color(0xFFEF4444);
  static const Color purple = Color(0xFF9A7CFF);
  static const Color purpleSecondary = Color(0xFF9A7CFF);
  static const Color textPrimary = Color(0xFFF3F7FF);
  static const Color textSecondary = Color(0xFFA9B7CC);
  static const Color borderPrimary = Color(0xFF34445F);
  static const Color borderSecondary = Color(0xFF34445F);

  // Alias de compatibilidad para conservar las APIs visuales existentes.
  static const Color background = backgroundDark;
  static const Color surface = surfaceDark;
  static const Color card = containerDark;
  static const Color primary = primaryCyan;
  static const Color cyan = primaryCyan;
  static const Color danger = error;
  static const Color border = borderPrimary;
  static const Color cardHighlight = surfaceDark;

  static const double radiusSmall = 8;
  static const double radiusMedium = 12;
  static const double radiusLarge = 16;

  static const LinearGradient backgroundGradient = LinearGradient(
    begin: Alignment.topLeft,
    end: Alignment.bottomCenter,
    colors: <Color>[backgroundDark, backgroundAlt, surfaceDark],
  );

  static const LinearGradient primaryGradient = LinearGradient(
    begin: Alignment.centerLeft,
    end: Alignment.centerRight,
    colors: <Color>[primaryCyan, primaryCyan],
  );

  static const LinearGradient cardGradient = LinearGradient(
    begin: Alignment.topLeft,
    end: Alignment.bottomRight,
    colors: <Color>[containerDark, surfaceDark],
  );
}
