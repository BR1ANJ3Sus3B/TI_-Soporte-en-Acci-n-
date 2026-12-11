import 'dart:convert';
import 'dart:io';

import 'package:flutter/foundation.dart';
import 'package:ti_soporte_accion/models/hardware_snapshot.dart';

/// Windows-only collector. The PowerShell source is fixed in this file: no
/// user, network, or server supplied command is ever executed.
class HardwareDetectionService {
  const HardwareDetectionService();

  Future<HardwareSnapshot> scan({bool includeSerial = false}) async {
    if (!Platform.isWindows) return _limitedSnapshot();
    final result = await Process.run(
      'powershell.exe',
      <String>['-NoProfile', '-NonInteractive', '-ExecutionPolicy', 'Bypass', '-Command', _script],
      runInShell: false,
    ).timeout(const Duration(seconds: 25));
    if (result.exitCode != 0 || result.stdout.toString().trim().isEmpty) {
      throw StateError('Windows no pudo completar la consulta de inventario.');
    }
    final data = jsonDecode(result.stdout.toString()) as Map<String, dynamic>;
    return _fromWindows(data, includeSerial: includeSerial);
  }

  HardwareSnapshot _limitedSnapshot() => HardwareSnapshot(
    computerName: Platform.localHostname,
    platform: Platform.operatingSystem,
    manufacturer: 'No disponible', model: 'No disponible',
    cpu: <String, dynamic>{'manufacturer': 'No disponible', 'name': 'No disponible', 'architecture': Platform.version.contains('64') ? '64 bits' : 'No disponible', 'cores': Platform.numberOfProcessors, 'maxClockMHz': null},
    memory: <String, dynamic>{'totalBytes': null, 'availableBytes': null, 'usedBytes': null, 'type': 'No disponible', 'speedMHz': null},
    storage: const <Map<String, dynamic>>[], graphics: const <Map<String, dynamic>>[],
    operatingSystem: <String, dynamic>{'name': Platform.operatingSystem, 'version': Platform.operatingSystemVersion, 'architecture': Platform.version.contains('64') ? '64 bits' : 'No disponible'},
    scannedAt: DateTime.now(),
  );

  HardwareSnapshot _fromWindows(Map<String, dynamic> data, {required bool includeSerial}) {
    Map<String, dynamic> map(dynamic value) => value is Map ? Map<String, dynamic>.from(value) : <String, dynamic>{};
    List<Map<String, dynamic>> list(dynamic value) => value is List ? value.map(map).toList() : value is Map ? <Map<String, dynamic>>[map(value)] : <Map<String, dynamic>>[];
    final computer = map(data['computer']); final os = map(data['operatingSystem']);
    final cpu = map(data['cpu']); final memory = map(data['memory']);
    return HardwareSnapshot(
      computerName: _text(computer['name'], Platform.localHostname), platform: 'Windows',
      manufacturer: _text(computer['manufacturer']), model: _text(computer['model']),
      serialNumber: includeSerial ? _text(data['serialNumber']) : null,
      cpu: <String, dynamic>{'manufacturer': _text(cpu['manufacturer']), 'name': _text(cpu['name']), 'architecture': _text(cpu['architecture']), 'cores': _number(cpu['cores']), 'maxClockMHz': _number(cpu['maxClockMHz'])},
      memory: <String, dynamic>{'totalBytes': _number(memory['totalBytes']), 'availableBytes': _number(memory['availableBytes']), 'usedBytes': _number(memory['usedBytes']), 'type': _text(memory['type']), 'speedMHz': _number(memory['speedMHz'])},
      storage: list(data['storage']).map((disk) => <String, dynamic>{'name': _text(disk['name']), 'type': _text(disk['type']), 'totalBytes': _number(disk['totalBytes']), 'freeBytes': _number(disk['freeBytes']), 'usedBytes': _number(disk['usedBytes'])}).toList(),
      graphics: list(data['graphics']).map((gpu) => <String, dynamic>{'manufacturer': _text(gpu['manufacturer']), 'name': _text(gpu['name']), 'memoryBytes': _number(gpu['memoryBytes']), 'driverVersion': _text(gpu['driverVersion'])}).toList(),
      operatingSystem: <String, dynamic>{'name': _text(os['name']), 'version': _text(os['version']), 'architecture': _text(os['architecture'])},
      scannedAt: DateTime.now(),
    );
  }

  static String _text(dynamic value, [String fallback = 'No disponible']) => value is String && value.trim().isNotEmpty ? value.trim() : fallback;
  static num? _number(dynamic value) => value is num && value >= 0 ? value : num.tryParse('$value');

  static const String _script = r'''
$cpu = Get-CimInstance Win32_Processor | Select-Object -First 1 Manufacturer,Name,NumberOfCores,AddressWidth,MaxClockSpeed
$cs = Get-CimInstance Win32_ComputerSystem
$os = Get-CimInstance Win32_OperatingSystem
$bios = Get-CimInstance Win32_BIOS | Select-Object -First 1 SerialNumber
$ram = Get-CimInstance Win32_PhysicalMemory
$logical = Get-CimInstance Win32_LogicalDisk -Filter "DriveType=3"
$physical = Get-PhysicalDisk -ErrorAction SilentlyContinue
$gpu = Get-CimInstance Win32_VideoController
$total = [int64]$cs.TotalPhysicalMemory
$free = [int64]$os.FreePhysicalMemory * 1KB
[pscustomobject]@{
 computer=[pscustomobject]@{name=$env:COMPUTERNAME;manufacturer=$cs.Manufacturer;model=$cs.Model}
 serialNumber=$bios.SerialNumber
 cpu=[pscustomobject]@{manufacturer=$cpu.Manufacturer;name=$cpu.Name;architecture=("$($cpu.AddressWidth) bits");cores=$cpu.NumberOfCores;maxClockMHz=$cpu.MaxClockSpeed}
 memory=[pscustomobject]@{totalBytes=$total;availableBytes=$free;usedBytes=($total-$free);type='No disponible';speedMHz=($ram | Select-Object -First 1 -ExpandProperty Speed)}
 storage=@($logical | ForEach-Object {[pscustomobject]@{name=$_.DeviceID;type='No disponible';totalBytes=$_.Size;freeBytes=$_.FreeSpace;usedBytes=($_.Size-$_.FreeSpace)}})
 graphics=@($gpu | ForEach-Object {[pscustomobject]@{manufacturer=$_.AdapterCompatibility;name=$_.Name;memoryBytes=$_.AdapterRAM;driverVersion=$_.DriverVersion}})
 operatingSystem=[pscustomobject]@{name=$os.Caption;version=$os.Version;architecture=$os.OSArchitecture}
} | ConvertTo-Json -Depth 5 -Compress
''';
}
