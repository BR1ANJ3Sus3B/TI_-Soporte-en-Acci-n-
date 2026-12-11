import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/services/technical_search_service.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/theme/app_typography.dart';
import 'package:ti_soporte_accion/widgets/nova_panel.dart';
import 'package:url_launcher/url_launcher.dart';

class TechnicalSearchScreen extends StatefulWidget {
  const TechnicalSearchScreen({super.key});
  static const routeName = '/technical-search';

  @override
  State<TechnicalSearchScreen> createState() => _TechnicalSearchScreenState();
}

class _TechnicalSearchScreenState extends State<TechnicalSearchScreen> {
  final _controller = TextEditingController();
  final _service = TechnicalSearchService();
  List<TechnicalQuestion>? _results;
  String? _error;
  bool _loading = false;
  int _requestId = 0;

  @override
  void dispose() {
    _controller.dispose();
    _service.dispose();
    super.dispose();
  }

  Future<void> _search() async {
    final query = _controller.text.trim();
    if (query.isEmpty || _loading) return;
    final id = ++_requestId;
    FocusScope.of(context).unfocus();
    setState(() { _loading = true; _error = null; _results = null; });
    try {
      final results = await _service.search(query);
      if (mounted && id == _requestId) setState(() => _results = results);
    } on TechnicalSearchException catch (error) {
      if (mounted && id == _requestId) setState(() => _error = error.message);
    } finally {
      if (mounted && id == _requestId) setState(() => _loading = false);
    }
  }

  Future<void> _open(Uri link) async {
    try {
      if (await launchUrl(link, mode: LaunchMode.externalApplication)) return;
    } catch (_) { /* Show the same message when no browser is available. */ }
    if (mounted) ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('No se pudo abrir el navegador.')));
  }

  @override
  Widget build(BuildContext context) => Scaffold(
    appBar: AppBar(title: const Text('Ayuda técnica')),
    body: Container(
      decoration: const BoxDecoration(gradient: AppColors.backgroundGradient),
      child: ListView(
        padding: const EdgeInsets.all(20),
        children: [
          Text('Encuentra soluciones', style: AppTypography.heading(23)),
          const SizedBox(height: 8),
          Text('Busca preguntas de la comunidad sobre computadoras, redes y soporte. La búsqueda se envía a Stack Exchange; los resultados suelen estar en inglés.', style: AppTypography.label(14)),
          const SizedBox(height: 20),
          TextField(
            controller: _controller,
            maxLength: 150,
            textInputAction: TextInputAction.search,
            onSubmitted: (_) => _search(),
            decoration: const InputDecoration(labelText: '¿Qué problema quieres resolver?', hintText: 'Ej. wifi not connecting', prefixIcon: Icon(Icons.search)),
          ),
          const SizedBox(height: 8),
          FilledButton.icon(onPressed: _loading ? null : _search, icon: const Icon(Icons.search), label: const Text('Buscar soluciones')),
          const SizedBox(height: 20),
          Text('Fuente: Super User · Stack Exchange', style: AppTypography.label(12, color: AppColors.cyan)),
          const SizedBox(height: 16),
          if (_loading) const Center(child: CircularProgressIndicator())
          else if (_error != null) ...[
            Text(_error!, style: AppTypography.body(14)),
            TextButton.icon(onPressed: _search, icon: const Icon(Icons.refresh), label: const Text('Reintentar')),
          ] else if (_results != null && _results!.isEmpty)
            Text('No encontramos resultados. Prueba otras palabras, preferiblemente en inglés.', style: AppTypography.body(14))
          else if (_results != null)
            ..._results!.map((question) => Padding(
              padding: const EdgeInsets.only(bottom: 12),
              child: NovaPanel(
                child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  Text(question.title, style: AppTypography.heading(16)),
                  const SizedBox(height: 8),
                  Text('Por ${question.author} · ${question.answers} respuestas · Super User', style: AppTypography.label(12)),
                  const SizedBox(height: 8),
                  Align(alignment: Alignment.centerRight, child: TextButton.icon(onPressed: () => _open(question.link), icon: const Icon(Icons.open_in_new), label: const Text('Abrir fuente'))),
                ]),
              ),
            )),
        ],
      ),
    ),
  );
}
