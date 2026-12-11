import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:ti_soporte_accion/config/app_build_config.dart';
import 'package:ti_soporte_accion/services/api_client.dart';

class RegistrationService {
  RegistrationService({http.Client? client, String? firebaseApiKey})
    : _client = client ?? http.Client(),
      _key = firebaseApiKey ?? AppBuildConfig.firebaseApiKey;
  final http.Client _client;
  final String _key;
  String? _verificationToken;
  String? get configurationIssue => _key.trim().isEmpty
      ? 'Falta configurar Firebase para crear cuentas.'
      : null;
  static bool validEmail(String value) =>
      value.trim().length <= 254 &&
      RegExp(r'^[^\s@]+@[^\s@]+\.[^\s@]+$').hasMatch(value.trim());
  static bool validPassword(String value) =>
      value.length >= 12 &&
      value.length <= 128 &&
      RegExp('[a-z]').hasMatch(value) &&
      RegExp('[A-Z]').hasMatch(value) &&
      RegExp('[0-9]').hasMatch(value) &&
      RegExp(r'[^a-zA-Z0-9\s]').hasMatch(value);

  Future<Map<String, dynamic>> _post(
    String action,
    Map<String, Object?> body,
  ) async {
    if (configurationIssue != null) {
      throw ApiException(ApiFailure.configuration, configurationIssue!);
    }
    try {
      final uri = Uri.https(
        'identitytoolkit.googleapis.com',
        '/v1/accounts:$action',
        {'key': _key},
      );
      final response = await _client
          .post(
            uri,
            headers: {'Content-Type': 'application/json'},
            body: jsonEncode(body),
          )
          .timeout(const Duration(seconds: 20));
      final data = jsonDecode(response.body);
      if (response.statusCode != 200 || data is! Map<String, dynamic>) {
        final error = data is Map ? data['error'] : null;
        final code = error is Map ? error['message'] : null;
        final message = switch (code) {
          'EMAIL_EXISTS' => 'Este correo ya tiene una cuenta. Inicia sesión o recupera tu contraseña.',
          'INVALID_EMAIL' => 'Introduce un correo válido.',
          'OPERATION_NOT_ALLOWED' =>
            'El registro con correo no está habilitado en Firebase.',
          'TOO_MANY_ATTEMPTS_TRY_LATER' =>
            'Demasiados intentos. Inténtalo más tarde.',
          _ => 'No se pudo completar la solicitud. Inténtalo de nuevo.',
        };
        throw ApiException(ApiFailure.server, message);
      }
      return data;
    } on ApiException {
      rethrow;
    } catch (_) {
      throw const ApiException(
        ApiFailure.offline,
        'No se pudo conectar con el servicio de cuentas. Revisa tu conexión.',
      );
    }
  }

  /// La cuenta puede crearse aunque el envío de verificación falle.
  Future<bool> register(String name, String email, String password) async {
    final result = await _post('signUp', {
      'email': email.trim().toLowerCase(),
      'password': password,
      'returnSecureToken': true,
    });
    final token = result['idToken'];
    if (token is! String || token.isEmpty) {
      throw const ApiException(
        ApiFailure.invalidResponse,
        'No se pudo confirmar la cuenta. Intenta iniciar sesión.',
      );
    }
    _verificationToken = token;
    try {
      await _post('update', {
        'idToken': token,
        'displayName': name.trim(),
        'returnSecureToken': false,
      });
    } catch (_) {
      /* La cuenta ya existe; no repetir el registro. */
    }
    try {
      await resend(email);
      return true;
    } catch (_) {
      return false;
    }
  }

  Future<void> resend(String email) async {
    final token = _verificationToken;
    if (token == null) {
      throw const ApiException(
        ApiFailure.unauthorized,
        'Inicia sesión para solicitar otra verificación.',
      );
    }
    await _post('sendOobCode', {
      'requestType': 'VERIFY_EMAIL',
      'idToken': token,
    });
  }

  void dispose() {
    _verificationToken = null;
    _client.close();
  }
}
