import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:ti_soporte_accion/services/api_client.dart';
import 'package:ti_soporte_accion/services/registration_service.dart';

void main() {
  test('crea cuenta Firebase, guarda nombre y solicita verificación', () async {
    final actions = <String>[];
    final service = RegistrationService(
      firebaseApiKey: 'test-key',
      client: MockClient((request) async {
        expect(request.url.scheme, 'https');
        expect(request.url.host, 'identitytoolkit.googleapis.com');
        actions.add(request.url.path);
        final body = jsonDecode(request.body) as Map;
        if (request.url.path.endsWith(':signUp')) {
          expect(body['email'], 'player@example.test');
          return http.Response('{"idToken":"test-token"}', 200);
        }
        if (request.url.path.endsWith(':update')) {
          expect(body['displayName'], 'Alex');
        }
        if (request.url.path.endsWith(':sendOobCode')) {
          expect(body['requestType'], 'VERIFY_EMAIL');
        }
        return http.Response('{}', 200);
      }),
    );
    expect(
      await service.register('Alex', 'Player@Example.Test', 'Strong-Test-123!'),
      isTrue,
    );
    expect(actions, [
      '/v1/accounts:signUp',
      '/v1/accounts:update',
      '/v1/accounts:sendOobCode',
    ]);
    service.dispose();
  });
  test('correo existente muestra error sin crear otra cuenta', () async {
    final service = RegistrationService(
      firebaseApiKey: 'test-key',
      client: MockClient(
        (_) async => http.Response('{"error":{"message":"EMAIL_EXISTS"}}', 400),
      ),
    );
    await expectLater(
      service.register('Alex', 'a@example.test', 'Strong-Test-123!'),
      throwsA(
        isA<ApiException>().having(
          (e) => e.message,
          'mensaje',
          contains('ya tiene una cuenta'),
        ),
      ),
    );
    service.dispose();
  });
  test('fallo al enviar correo no oculta que la cuenta fue creada', () async {
    final service = RegistrationService(
      firebaseApiKey: 'test-key',
      client: MockClient((request) async {
        if (request.url.path.endsWith(':signUp')) {
          return http.Response('{"idToken":"test-token"}', 200);
        }
        if (request.url.path.endsWith(':sendOobCode')) {
          return http.Response('{"error":{}}', 500);
        }
        return http.Response('{}', 200);
      }),
    );
    expect(
      await service.register('Alex', 'a@example.test', 'Strong-Test-123!'),
      isFalse,
    );
    service.dispose();
  });
}
