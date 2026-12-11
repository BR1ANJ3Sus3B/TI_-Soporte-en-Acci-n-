import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:ti_soporte_accion/screens/landing_screen.dart';

void main() {
  testWidgets('la portada muestra la historia y responde preguntas', (
    tester,
  ) async {
    await tester.pumpWidget(const MaterialApp(home: LandingScreen()));
    expect(find.text('Conviértete en el héroe del soporte TI'), findsOneWidget);
    expect(find.text('Iniciar sesión'), findsOneWidget);
    await tester.scrollUntilVisible(
      find.text('Una nueva aventura comienza en NovaTech'),
      300,
    );
    expect(
      find.text('Una nueva aventura comienza en NovaTech'),
      findsOneWidget,
    );
    await tester.scrollUntilVisible(find.text('No trabajas solo'), 300);
    expect(find.text('No trabajas solo'), findsOneWidget);
    await tester.scrollUntilVisible(
      find.text('¿Puedo jugar desde esta aplicación?'),
      300,
    );
    await tester.tap(find.text('¿Puedo jugar desde esta aplicación?'));
    await tester.pumpAndSettle();
    expect(
      find.text(
        'La aplicación permite consultar misiones y recursos. El videojuego se ejecuta por separado.',
      ),
      findsOneWidget,
    );
    expect(tester.takeException(), isNull);
  });
}
