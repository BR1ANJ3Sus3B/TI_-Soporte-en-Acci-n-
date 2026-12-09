import 'dart:convert';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:ti_soporte_accion/services/auth_service.dart';

class MemoryStore implements AuthTokenStore {
  String? value;
  @override Future<String?> read() async => value;
  @override Future<void> write(String value) async => this.value = value;
  @override Future<void> clear() async => value = null;
}

void main() {
  test('Firebase sign-in stores tokens, never the password', () async {
    final store = MemoryStore();
    final client = MockClient((request) async {
      expect(request.url.host, 'identitytoolkit.googleapis.com');
      expect(jsonDecode(request.body)['email'], 'user@example.com');
      return http.Response(jsonEncode({'idToken': 'header.e30.signature', 'refreshToken': 'refresh', 'expiresIn': '3600'}), 200);
    });
    final auth = AuthService(tokenStore: store, firebaseApiKey: 'public-test-key', firebaseHttp: client);
    await auth.loginWithEmail(' user@example.com ', 'test-password');
    expect(auth.isAuthenticated, isTrue);
    expect(store.value, isNot(contains('test-password')));
    expect(jsonDecode(store.value!)['provider'], 'firebase');
    await auth.logout();
    expect(store.value, isNull);
    auth.dispose();
  });

  test('Firebase rejects invalid credentials without creating a session', () async {
    final store = MemoryStore();
    final auth = AuthService(tokenStore: store, firebaseApiKey: 'public-test-key', firebaseHttp: MockClient((_) async => http.Response('{}', 400)));
    await expectLater(auth.loginWithEmail('user@example.com', 'wrong'), throwsStateError);
    expect(auth.isAuthenticated, isFalse);
    expect(store.value, isNull);
    auth.dispose();
  });
}
