import 'dart:convert';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

/// Copia de consulta del catálogo público; nunca almacena datos de una cuenta.
class GuestCatalogCache {
  GuestCatalogCache([FlutterSecureStorage? storage])
      : _storage = storage ?? const FlutterSecureStorage();

  final FlutterSecureStorage _storage;
  static const _key = 'ti_soporte.guest.public_catalog.v1';

  Future<List<Map<String, dynamic>>?> read() async {
    try {
      final raw = await _storage.read(key: _key);
      if (raw == null || raw.length > 1000000) return null;
      final value = jsonDecode(raw);
      if (value is! List || value.any((item) => item is! Map<String, dynamic>)) return null;
      return value.cast<Map<String, dynamic>>();
    } catch (_) { return null; }
  }

  Future<void> write(List<Map<String, dynamic>> catalog) async {
    try {
      final raw = jsonEncode(catalog);
      if (raw.length <= 1000000) await _storage.write(key: _key, value: raw);
    } catch (_) {
      // La consulta remota sigue funcionando si el almacenamiento falla.
    }
  }
}
