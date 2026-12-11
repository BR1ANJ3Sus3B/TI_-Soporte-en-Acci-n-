class HardwareSnapshot {
  const HardwareSnapshot({
    required this.computerName, required this.platform, required this.manufacturer,
    required this.model, required this.cpu, required this.memory,
    required this.storage, required this.graphics, required this.operatingSystem,
    required this.scannedAt, this.serialNumber, this.localIp,
  });

  final String computerName;
  final String platform;
  final String manufacturer;
  final String model;
  final Map<String, dynamic> cpu;
  final Map<String, dynamic> memory;
  final List<Map<String, dynamic>> storage;
  final List<Map<String, dynamic>> graphics;
  final Map<String, dynamic> operatingSystem;
  final DateTime scannedAt;
  final String? serialNumber;
  final String? localIp;

  Map<String, dynamic> toJson({required bool includeSerial}) => <String, dynamic>{
    'computerName': computerName, 'platform': platform, 'manufacturer': manufacturer,
    'model': model, 'cpu': cpu, 'memory': memory, 'storage': storage,
    'graphics': graphics, 'operatingSystem': operatingSystem,
    'scannedAt': scannedAt.toUtc().toIso8601String(), 'localIp': localIp,
    'serialAuthorized': includeSerial,
    if (includeSerial && serialNumber != null) 'serialNumber': serialNumber,
  };
}
