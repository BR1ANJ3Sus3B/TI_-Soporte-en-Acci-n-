using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Imprime siluetas ASCII de varias poses de la hoja del saboteador para elegir la
/// postura sentada. Activa Read/Write solo durante la lectura y restaura el importador.
/// </summary>
public static class SiluetasSaboteador
{
    private const string Hoja = "Assets/Art/Characters/saboteador.png";
    private static readonly int[] Muestras = { 0, 7, 15, 23, 30, 38, 42, 46, 54, 62, 70, 78, 86 };

    public static string Execute()
    {
        var sb = new StringBuilder();
        var importador = (TextureImporter)AssetImporter.GetAtPath(Hoja);
        if (importador == null) return "importador no encontrado";
        bool legibleOriginal = importador.isReadable;

        try
        {
            if (!legibleOriginal)
            {
                importador.isReadable = true;
                importador.SaveAndReimport();
            }

            var textura = AssetDatabase.LoadAssetAtPath<Texture2D>(Hoja);
            var sprites = AssetDatabase.LoadAllAssetsAtPath(Hoja).OfType<Sprite>()
                .ToDictionary(s => s.name, s => s);

            foreach (int indice in Muestras)
            {
                string nombre = "saboteador_" + indice;
                if (!sprites.TryGetValue(nombre, out var sprite)) continue;

                var r = sprite.rect;
                int x0 = (int)r.x, y0 = (int)r.y, w = (int)r.width, h = (int)r.height;
                var pixeles = textura.GetPixels(x0, y0, w, h);

                int minX = w, maxX = -1, minY = h, maxY = -1;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        if (pixeles[y * w + x].a > 0.1f)
                        {
                            if (x < minX) minX = x;
                            if (x > maxX) maxX = x;
                            if (y < minY) minY = y;
                            if (y > maxY) maxY = y;
                        }

                sb.AppendLine("== " + nombre + "  caja=" + (maxX - minX + 1) + "x" + (maxY - minY + 1) +
                    "  base=" + minY + "  alto=" + (maxY - minY + 1));
                if (maxX < 0) continue;

                const int columnas = 18, filas = 18;
                for (int f = filas - 1; f >= 0; f--)
                {
                    var linea = new StringBuilder("   |");
                    for (int c = 0; c < columnas; c++)
                    {
                        int px = minX + (int)((maxX - minX) * (c / (float)(columnas - 1)));
                        int py = minY + (int)((maxY - minY) * (f / (float)(filas - 1)));
                        linea.Append(pixeles[py * w + px].a > 0.25f ? '#' : ' ');
                    }
                    linea.Append('|');
                    sb.AppendLine(linea.ToString());
                }
            }
        }
        finally
        {
            if (!legibleOriginal)
            {
                importador.isReadable = false;
                importador.SaveAndReimport();
            }
        }

        sb.AppendLine("importador restaurado (isReadable=" + legibleOriginal + ")");
        return sb.ToString();
    }
}
