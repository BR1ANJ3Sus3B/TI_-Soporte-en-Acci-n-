import 'dart:convert';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:ti_soporte_accion/services/technical_search_service.dart';

void main() {
  test('consulta Super User y conserva la fuente y el autor', () async {
    final service = TechnicalSearchService(client: MockClient((request) async {
      expect(request.url.host, 'api.stackexchange.com');
      expect(request.url.queryParameters['site'], 'superuser');
      expect(request.url.queryParameters['q'], 'wifi');
      return http.Response(jsonEncode({'items': [
        {'title': 'WiFi &#39;offline&#39;', 'owner': {'display_name': 'Ana &amp; Luis'}, 'link': 'https://superuser.com/questions/123/example', 'answer_count': 2},
        {'title': 'Invalid', 'link': 'https://example.com/', 'answer_count': 1},
      ]}), 200);
    }));
    final results = await service.search('wifi');
    expect(results, hasLength(1));
    expect(results.single.title, "WiFi 'offline'");
    expect(results.single.author, 'Ana & Luis');
    expect(results.single.answers, 2);
    service.dispose();
  });

  test('respeta la espera solicitada por la API', () async {
    var calls = 0;
    final service = TechnicalSearchService(client: MockClient((_) async {
      calls++;
      return http.Response(jsonEncode({'items': [], 'backoff': 30}), 200);
    }));
    expect(await service.search('wifi'), isEmpty);
    await expectLater(service.search('router'), throwsA(isA<TechnicalSearchException>()));
    expect(calls, 1);
    service.dispose();
  });

  test('informa cuando el servicio no está disponible', () async {
    final service = TechnicalSearchService(client: MockClient((_) async => http.Response('{"error_message":"limit"}', 429)));
    await expectLater(service.search('wifi'), throwsA(isA<TechnicalSearchException>()));
    service.dispose();
  });
}
