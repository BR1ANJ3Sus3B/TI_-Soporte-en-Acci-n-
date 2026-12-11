import 'package:flutter/material.dart';
import 'package:ti_soporte_accion/models/hardware_snapshot.dart';
import 'package:ti_soporte_accion/services/api_client.dart';
import 'package:ti_soporte_accion/services/hardware_detection_service.dart';
import 'package:ti_soporte_accion/theme/app_colors.dart';
import 'package:ti_soporte_accion/widgets/nova_panel.dart';

class HardwareScanScreen extends StatefulWidget {
  const HardwareScanScreen({super.key});
  static const routeName = '/hardware-scan';
  @override State<HardwareScanScreen> createState() => _HardwareScanScreenState();
}

class _HardwareScanScreenState extends State<HardwareScanScreen> {
  final _scanner = const HardwareDetectionService();
  HardwareSnapshot? _snapshot;
  bool _scanning = false;
  bool _includeSerial = false;
  String? _message;

  Future<void> _scan() async {
    setState(() { _scanning = true; _message = null; });
    try {
      final snapshot = await _scanner.scan(includeSerial: _includeSerial);
      if (mounted) setState(() => _snapshot = snapshot);
    } catch (_) {
      if (mounted) setState(() => _message = 'No fue posible completar el análisis. Verifica que PowerShell y WMI estén disponibles.');
    } finally { if (mounted) setState(() => _scanning = false); }
  }

  Future<void> _save() async {
    final snapshot = _snapshot;
    if (snapshot == null) return;
    try {
      await ApiClient().postJson('/computadoras/analizar', snapshot.toJson(includeSerial: _includeSerial).cast<String, Object?>());
      if (mounted) setState(() => _message = 'Inventario guardado de forma segura.');
    } on ApiException catch (error) {
      if (mounted) setState(() => _message = error.message);
    }
  }

  @override Widget build(BuildContext context) => Scaffold(
    appBar: AppBar(title: const Text('Análisis de hardware')),
    body: Container(
      decoration: const BoxDecoration(gradient: AppColors.backgroundGradient),
      child: ListView(padding: const EdgeInsets.all(20), children: [
        const Text('Inventario del equipo', style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold)),
        const SizedBox(height: 8),
        const Text('En Windows consulta WMI mediante PowerShell local. Android solo identifica su propio dispositivo y no puede inspeccionar una PC remota.', style: TextStyle(color: AppColors.textSecondary, height: 1.4)),
        const SizedBox(height: 16),
        SwitchListTile(
          value: _includeSerial, onChanged: _scanning ? null : (value) => setState(() => _includeSerial = value),
          title: const Text('Incluir número de serie'), subtitle: const Text('Solo con autorización explícita.'),
        ),
        const SizedBox(height: 10),
        FilledButton.icon(onPressed: _scanning ? null : _scan, icon: const Icon(Icons.memory_rounded), label: Text(_scanning ? 'ANALIZANDO…' : 'ESCANEAR COMPUTADORA')),
        if (_scanning) const Padding(padding: EdgeInsets.only(top: 16), child: LinearProgressIndicator()),
        if (_message != null) Padding(padding: const EdgeInsets.only(top: 16), child: Text(_message!, style: const TextStyle(color: AppColors.warning))),
        if (_snapshot != null) ...[const SizedBox(height: 20), _Report(snapshot: _snapshot!), const SizedBox(height: 16), OutlinedButton.icon(onPressed: _save, icon: const Icon(Icons.save_outlined), label: const Text('Guardar inventario'))],
      ]),
    ),
  );
}

class _Report extends StatelessWidget {
  const _Report({required this.snapshot}); final HardwareSnapshot snapshot;
  String _value(dynamic value) => value == null || '$value'.isEmpty ? 'No disponible' : '$value';
  @override Widget build(BuildContext context) => Column(children: [
    _section('Sistema operativo', {'Equipo': snapshot.computerName, 'Fabricante': snapshot.manufacturer, 'Modelo': snapshot.model, 'Sistema': snapshot.operatingSystem['name'], 'Versión': snapshot.operatingSystem['version'], 'Arquitectura': snapshot.operatingSystem['architecture']}),
    _section('Procesador', {'Fabricante': snapshot.cpu['manufacturer'], 'Modelo': snapshot.cpu['name'], 'Núcleos': snapshot.cpu['cores'], 'Arquitectura': snapshot.cpu['architecture'], 'Velocidad MHz': snapshot.cpu['maxClockMHz']}),
    _section('Memoria RAM', {'Total (bytes)': snapshot.memory['totalBytes'], 'Disponible (bytes)': snapshot.memory['availableBytes'], 'En uso (bytes)': snapshot.memory['usedBytes'], 'Tipo': snapshot.memory['type'], 'Velocidad MHz': snapshot.memory['speedMHz']}),
    _section('Almacenamiento', {'Unidades': snapshot.storage.map((disk) => '${_value(disk['name'])}: ${_value(disk['freeBytes'])} libres').join('\n')}),
    _section('Gráficos', {'Adaptadores': snapshot.graphics.map((gpu) => '${_value(gpu['name'])} · ${_value(gpu['driverVersion'])}').join('\n')}),
  ]);
  Widget _section(String title, Map<String, dynamic> values) => Padding(padding: const EdgeInsets.only(bottom: 12), child: NovaPanel(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [Text(title, style: const TextStyle(fontSize: 17, fontWeight: FontWeight.bold)), const SizedBox(height: 8), ...values.entries.map((entry) => Padding(padding: const EdgeInsets.only(bottom: 5), child: Text('${entry.key}: ${_value(entry.value)}', style: const TextStyle(color: AppColors.textSecondary))))])));
}
