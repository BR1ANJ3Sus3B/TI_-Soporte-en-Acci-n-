import mongoose from 'mongoose';

const Text = { type: String, trim: true, maxlength: 240, default: 'No disponible' };
const Capacity = { type: Number, min: 0, default: null };

const ComputerInventorySchema = new mongoose.Schema({
  subject: { type: String, required: true, index: true, maxlength: 160 },
  computerName: { ...Text, required: true },
  platform: { ...Text, required: true },
  manufacturer: Text,
  model: Text,
  serialNumber: { type: String, trim: true, maxlength: 240, default: null },
  serialAuthorized: { type: Boolean, default: false },
  localIp: { type: String, trim: true, maxlength: 80, default: null },
  cpu: {
    manufacturer: Text, name: Text, architecture: Text,
    cores: { type: Number, min: 0, default: null },
    maxClockMHz: Capacity,
  },
  memory: {
    totalBytes: Capacity, availableBytes: Capacity, usedBytes: Capacity,
    type: Text, speedMHz: Capacity,
  },
  storage: [{
    name: Text, type: Text, totalBytes: Capacity, freeBytes: Capacity,
    usedBytes: Capacity,
  }],
  graphics: [{ manufacturer: Text, name: Text, memoryBytes: Capacity, driverVersion: Text }],
  operatingSystem: { name: Text, version: Text, architecture: Text },
  scannedAt: { type: Date, required: true, default: Date.now },
}, { timestamps: true, versionKey: false });

ComputerInventorySchema.index({ subject: 1, computerName: 1, scannedAt: -1 });

export const ComputerInventory = mongoose.models.ComputerInventory ??
  mongoose.model('ComputerInventory', ComputerInventorySchema);
