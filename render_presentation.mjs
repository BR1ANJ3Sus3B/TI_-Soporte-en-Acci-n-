import fs from "node:fs/promises";
import { FileBlob, PresentationFile } from "@oai/artifact-tool";
const file = "output/TI_Soporte_en_Accion_presentacion_con_Keycloak_final.pptx";
const deck = await PresentationFile.importPptx(await FileBlob.load(file));
const blob = await deck.export({ format: "webp", montage: true });
await fs.writeFile(".codex-finalizer/ti-soporte-montage.webp", new Uint8Array(await blob.arrayBuffer()));
for (const [i, slide] of deck.slides.items.entries()) {
  const png = await deck.export({ slide, format: "png", scale: 1 });
  await fs.writeFile(`.codex-finalizer/slide-${String(i + 1).padStart(2, "0")}.png`, new Uint8Array(await png.arrayBuffer()));
}
console.log(`Rendered ${deck.slides.items.length} slides`);
