using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Analiza la hoja del saboteador y el contenido actual de la sala oculta.</summary>
public static class AnalizarSaboteador
{
    private const string Hoja = "Assets/Art/Characters/saboteador.png";

    public static string Execute()
    {
        var sb = new StringBuilder();

        var textura = AssetDatabase.LoadAssetAtPath<Texture2D>(Hoja);
        sb.AppendLine("== textura " + (textura != null ? textura.width + "x" + textura.height : "NO ENCONTRADA"));

        var sprites = AssetDatabase.LoadAllAssetsAtPath(Hoja).OfType<Sprite>().ToList();
        sb.AppendLine("== sprites=" + sprites.Count);

        // Mapa de la rejilla: filas por coordenada Y y columnas por X.
        var filas = sprites.GroupBy(s => Mathf.RoundToInt(s.rect.y)).OrderByDescending(g => g.Key);
        foreach (var fila in filas)
            sb.AppendLine("   fila y=" + fila.Key + " : " + fila.Count() + " sprites (" +
                string.Join(", ", fila.OrderBy(s => s.rect.x).Select(s => s.name.Replace("saboteador_", ""))) + ")");

        // Silueta de cada sprite: altura y anchura del contenido con alfa.
        var recortes = new Dictionary<string, Vector4>();
        if (textura != null && textura.isReadable)
        {
            sb.AppendLine("== siluetas (nombre w x h, alto relativo)");
            foreach (var s in sprites.OrderBy(s => s.name))
            {
                var r = s.rect;
                int x0 = Mathf.Max(0, (int)r.x), y0 = Mathf.Max(0, (int)r.y);
                int w = Mathf.Min((int)r.width, textura.width - x0), h = Mathf.Min((int)r.height, textura.height - y0);
                if (w <= 0 || h <= 0) continue;

                var pixeles = textura.GetPixels(x0, y0, w, h);
                int minX = w, maxX = -1, minY = h, maxY = -1;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        if (pixeles[y * w + x].a > 0.05f)
                        {
                            if (x < minX) minX = x;
                            if (x > maxX) maxX = x;
                            if (y < minY) minY = y;
                            if (y > maxY) maxY = y;
                        }
                if (maxX < 0) continue;

                recortes[s.name] = new Vector4(minX, minY, maxX - minX + 1, maxY - minY + 1);
                sb.AppendLine("   " + s.name + "  caja=" + (maxX - minX + 1) + "x" + (maxY - minY + 1));
            }
        }
        else
        {
            sb.AppendLine("== textura no legible desde el editor (isReadable=false)");
        }

        // Contenido actual de la sala oculta.
        sb.AppendLine("== objetos dentro de la región de la sala (x 22..30, y 11..16)");
        foreach (var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            var p = tr.position;
            if (p.x < 22f || p.x > 30f || p.y < 11f || p.y > 16f) continue;
            var sr = tr.GetComponent<SpriteRenderer>();
            sb.AppendLine("   " + Ruta(tr) + "  pos=" + p + (sr != null ? "  sprite=" + (sr.sprite != null ? sr.sprite.name : "-") + " orden=" + sr.sortingOrder : "  (sin SpriteRenderer)"));
        }

        var muebles = GameObject.Find("Environment/Furniture");
        if (muebles != null)
            sb.AppendLine("Environment/Furniture componentes: " + string.Join(", ", muebles.GetComponents<Component>().Select(c => c.GetType().Name)));

        return sb.ToString();
    }

    private static string Ruta(Transform t)
    {
        var partes = new List<string>();
        while (t != null) { partes.Insert(0, t.name); t = t.parent; }
        return string.Join("/", partes);
    }
}
