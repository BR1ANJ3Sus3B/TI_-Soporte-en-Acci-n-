// Generate deterministic PNG variants of the project's own SVG mark without native dependencies.
import { writeFile } from 'node:fs/promises';
import { deflateSync } from 'node:zlib';

function crc32(bytes) {
  let crc = 0xffffffff;
  for (const byte of bytes) {
    crc ^= byte;
    for (let bit = 0; bit < 8; bit++) crc = (crc >>> 1) ^ ((crc & 1) ? 0xedb88320 : 0);
  }
  return (crc ^ 0xffffffff) >>> 0;
}
function chunk(type, data) {
  const name = Buffer.from(type);
  const length = Buffer.alloc(4); length.writeUInt32BE(data.length);
  const crc = Buffer.alloc(4); crc.writeUInt32BE(crc32(Buffer.concat([name, data])));
  return Buffer.concat([length, name, data, crc]);
}
function pixel(x, y, maskable) {
  if (maskable) { x = (x - 256) / .76 + 256; y = (y - 256) / .76 + 256; }
  let color = [6, 19, 42];
  if ((x >= 110 && x < 402 && y >= 175 && y < 223)
    || (x >= 110 && x < 290 && y >= 259 && y < 307)
    || (x >= 110 && x < 340 && y >= 343 && y < 391)) color = [74, 228, 236];
  if ((x - 380) ** 2 + (y - 283) ** 2 <= 61 ** 2) color = [168, 85, 247];
  if ((Math.abs(x - 380) <= 9 && Math.abs(y - 283) <= 36)
    || (Math.abs(y - 283) <= 9 && Math.abs(x - 380) <= 36)) color = [248, 250, 252];
  return color;
}
function png(size, maskable) {
  const raw = Buffer.alloc(size * (1 + size * 3));
  for (let y = 0; y < size; y++) {
    for (let x = 0; x < size; x++) {
      const colors = [[.25, .25], [.75, .25], [.25, .75], [.75, .75]].map(([dx, dy]) => pixel((x + dx) * 512 / size, (y + dy) * 512 / size, maskable));
      for (let c = 0; c < 3; c++) raw[y * (1 + size * 3) + 1 + x * 3 + c] = Math.round(colors.reduce((sum, p) => sum + p[c], 0) / 4);
    }
  }
  const header = Buffer.alloc(13); header.writeUInt32BE(size); header.writeUInt32BE(size, 4); header[8] = 8; header[9] = 2;
  return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', header), chunk('IDAT', deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]);
}
for (const [name, size, maskable] of [['icon-192.png', 192, false], ['icon-512.png', 512, false], ['maskable-512.png', 512, true], ['apple-touch-icon.png', 180, false]]) {
  await writeFile(new URL(`../public/icons/${name}`, import.meta.url), png(size, maskable));
}
