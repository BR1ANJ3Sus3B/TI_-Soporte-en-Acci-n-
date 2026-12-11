import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:ti_soporte_accion/widgets/email_login_dialog.dart';

void main() {
  testWidgets('valida los campos antes de enviar', (tester) async {
    var submitted = false;
    await tester.pumpWidget(
      MaterialApp(
        home: Scaffold(
          body: EmailLoginDialog(
            onLogin: (_, _) async {
              submitted = true;
            },
          ),
        ),
      ),
    );
    await tester.tap(find.text('Iniciar sesión'));
    await tester.pump();
    expect(find.text('Escribe un correo válido.'), findsOneWidget);
    expect(find.text('Escribe tu contraseña.'), findsOneWidget);
    expect(submitted, isFalse);
  });

  testWidgets('mantiene el formulario abierto cuando falla el acceso', (
    tester,
  ) async {
    await tester.pumpWidget(
      MaterialApp(
        home: Scaffold(
          body: EmailLoginDialog(
            onLogin: (_, _) async => throw StateError('error'),
          ),
        ),
      ),
    );
    await tester.enterText(
      find.byType(TextFormField).at(0),
      'persona@example.com',
    );
    await tester.enterText(find.byType(TextFormField).at(1), 'contraseña');
    await tester.tap(find.text('Iniciar sesión'));
    await tester.pumpAndSettle();
    expect(find.textContaining('No pudimos iniciar sesión'), findsOneWidget);
    expect(find.text('Bienvenido de nuevo'), findsOneWidget);
  });
}
