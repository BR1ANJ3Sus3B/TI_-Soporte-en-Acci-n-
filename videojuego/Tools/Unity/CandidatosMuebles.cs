using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class CandidatosMuebles
{
    private const string Hoja = "Assets/Scenes/Nivel01_Empresa/Imagen de ChatGPT 9 oct 2026, 04_16_25 p.m-3.png";

    public static string Execute()
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(Hoja));

        var nombres = new List<string> { "_0", "_31", "_30", "_34", "_8", "_32" };
        var recortes = new List<Texture2D>();

        foreach (var sufijo in nombres)
        {
            Sprite encontrado = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(Hoja))
            {
                if (o is Sprite s && s.name.EndsWith(sufijo)) { encontrado = s; break; }
            }
            if (encontrado == null) continue;

            var r = encontrado.rect;
            var recorte = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
            recorte.SetPixels(tex.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height));
            recorte.Apply();
            recortes.Add(recorte);
        }

        int alto = 0;
        int ancho = 0;
        foreach (var t in recortes)
        {
            alto += t.height + 8;
            ancho = Mathf.Max(ancho, t.width);
        }

        var lienzo = new Color[ancho * alto];
        for (int i = 0; i < lienzo.Length; i++) lienzo[i] = new Color(0.05f, 0.06f, 0.08f, 1f);

        int y = alto;
        foreach (var t in recortes)
        {
            y -= t.height + 8;
            var pixeles = t.GetPixels();
            for (int fila = 0; fila < t.height; fila++)
                for (int col = 0; col < t.width; col++)
                {
                    int destino = (y + fila) * ancho + col;
                    if (destino < 0 || destino >= lienzo.Length) continue;
                    lienzo[destino] = pixeles[fila * t.width + col];
                }
        }

        var salida = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        salida.SetPixels(lienzo);
        salida.Apply();

        Directory.CreateDirectory("Tools/ref");
        File.WriteAllBytes("Tools/ref/candidatos.png", salida.EncodeToPNG());
        return "OK Tools/ref/candidatos.png orden=" + string.Join(",", nombres);
    }
}
