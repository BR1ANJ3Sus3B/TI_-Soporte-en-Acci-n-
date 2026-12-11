import 'dart:convert';
import 'package:http/http.dart' as http;

class TechnicalQuestion {
  const TechnicalQuestion({required this.title, required this.author, required this.link, required this.answers});
  final String title;
  final String author;
  final Uri link;
  final int answers;
}

class TechnicalSearchService {
  TechnicalSearchService({http.Client? client}) : _client = client ?? http.Client();
  final http.Client _client;
  DateTime? _retryAfter;

  Future<List<TechnicalQuestion>> search(String query) async {
    if (_retryAfter != null && DateTime.now().isBefore(_retryAfter!)) {
      throw const TechnicalSearchException('Espera un momento antes de volver a buscar.');
    }
    final uri = Uri.https('api.stackexchange.com', '/2.3/search/advanced', {
      'site': 'superuser', 'q': query, 'order': 'desc', 'sort': 'relevance', 'pagesize': '15',
    });
    try {
      final response = await _client.get(uri).timeout(const Duration(seconds: 12));
      final data = jsonDecode(response.body);
      if (data is! Map<String, dynamic>) throw const FormatException();
      final backoff = data['backoff'];
      if (backoff is int && backoff > 0) _retryAfter = DateTime.now().add(Duration(seconds: backoff));
      if (response.statusCode != 200 || data['items'] is! List) {
        throw const TechnicalSearchException('No se pudo consultar Stack Exchange. Inténtalo más tarde.');
      }
      if (data['quota_remaining'] == 0) _retryAfter = DateTime.now().add(const Duration(minutes: 1));
      return (data['items'] as List).whereType<Map<String, dynamic>>().map((item) {
        final link = Uri.tryParse(item['link'] as String? ?? '');
        if (link == null || link.scheme != 'https' || link.host != 'superuser.com') return null;
        final owner = item['owner'];
        return TechnicalQuestion(
          title: _decode(item['title'] as String? ?? 'Pregunta sin título'),
          author: _decode(owner is Map ? owner['display_name'] as String? ?? 'Usuario' : 'Usuario'),
          link: link,
          answers: item['answer_count'] is int ? item['answer_count'] as int : 0,
        );
      }).whereType<TechnicalQuestion>().toList();
    } on TechnicalSearchException { rethrow; } catch (_) {
      throw const TechnicalSearchException('No se pudo conectar. Revisa tu conexión e inténtalo de nuevo.');
    }
  }

  void dispose() => _client.close();
}

class TechnicalSearchException implements Exception {
  const TechnicalSearchException(this.message);
  final String message;
}

String _decode(String value) => value.replaceAllMapped(RegExp(r'&(#x[0-9a-fA-F]+|#[0-9]+|amp|lt|gt|quot|apos);'), (match) {
  final entity = match.group(1)!;
  const named = {'amp': '&', 'lt': '<', 'gt': '>', 'quot': '"', 'apos': "'"};
  if (named.containsKey(entity)) return named[entity]!;
  final code = entity.startsWith('#x') ? int.tryParse(entity.substring(2), radix: 16) : int.tryParse(entity.substring(1));
  if (code == null || code <= 0 || code > 0x10ffff || (code >= 0xd800 && code <= 0xdfff)) return match.group(0)!;
  return String.fromCharCode(code);
});
