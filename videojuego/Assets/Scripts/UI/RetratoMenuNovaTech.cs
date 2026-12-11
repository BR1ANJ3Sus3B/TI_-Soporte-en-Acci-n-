using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Usa únicamente píxeles de la viñeta 07; la malla aísla el personaje del fondo y de los textos.</summary>
[RequireComponent(typeof(CanvasRenderer))]
internal sealed class RetratoMenuNovaTech : MaskableGraphic
{
    // Contorno de Alex en 07_VerdaderoDesafio (412 × 285, origen arriba a la izquierda).
    private static readonly Vector2[] Silueta =
    {
        new(5, 191), new(5, 151), new(8, 137), new(16, 130), new(34, 125), new(45, 124),
        new(55, 113), new(64, 110), new(57, 104), new(58, 98), new(49, 98), new(51, 90),
        new(45, 88), new(49, 78), new(55, 70), new(53, 64), new(67, 60), new(65, 55),
        new(78, 51), new(89, 48), new(99, 44), new(108, 47), new(111, 51), new(123, 51),
        new(129, 57), new(138, 61), new(141, 71), new(136, 72), new(140, 81), new(135, 84),
        new(132, 91), new(133, 104), new(128, 111), new(120, 114), new(130, 123), new(138, 142),
        new(144, 138), new(140, 127), new(141, 121), new(147, 113), new(154, 108), new(162, 109),
        new(173, 115), new(180, 122), new(184, 131), new(180, 141), new(173, 151), new(169, 162),
        new(162, 174), new(153, 179), new(144, 179), new(138, 174), new(138, 191)
    };
    private static readonly int[] Triangulos = Triangular();
    private Sprite viñeta;
    public override Texture mainTexture => viñeta != null ? viñeta.texture : base.mainTexture;

    internal void Mostrar(Sprite sprite)
    {
        viñeta = sprite;
        raycastTarget = false;
        SetAllDirty();
    }

    protected override void OnPopulateMesh(VertexHelper malla)
    {
        malla.Clear();
        if (viñeta == null) return;
        Rect destino = GetPixelAdjustedRect();
        Rect origen = viñeta.textureRect;
        float escala = Mathf.Min(destino.width / 181f, destino.height / 147f);
        foreach (Vector2 punto in Silueta)
        {
            var posicion = new Vector2(destino.center.x + (punto.x - 94.5f) * escala,
                destino.yMin + (191f - punto.y) * escala);
            var uv = new Vector2((origen.x + punto.x * origen.width / 412f) / viñeta.texture.width,
                (origen.y + (1f - punto.y / 285f) * origen.height) / viñeta.texture.height);
            malla.AddVert(posicion, color, uv);
        }
        for (int i = 0; i < Triangulos.Length; i += 3)
            malla.AddTriangle(Triangulos[i], Triangulos[i + 1], Triangulos[i + 2]);
    }

    private static int[] Triangular()
    {
        var restantes = new List<int>(Silueta.Length);
        for (int i = 0; i < Silueta.Length; i++) restantes.Add(i);
        var resultado = new List<int>((Silueta.Length - 2) * 3);
        while (restantes.Count > 2)
        {
            bool encontrado = false;
            for (int i = 0; i < restantes.Count; i++)
            {
                int a = restantes[(i + restantes.Count - 1) % restantes.Count];
                int b = restantes[i];
                int c = restantes[(i + 1) % restantes.Count];
                if (Giro(Silueta[a], Silueta[b], Silueta[c]) <= 0f) continue;
                bool libre = true;
                foreach (int j in restantes)
                    if (j != a && j != b && j != c && Giro(Silueta[a], Silueta[b], Silueta[j]) >= 0f &&
                        Giro(Silueta[b], Silueta[c], Silueta[j]) >= 0f && Giro(Silueta[c], Silueta[a], Silueta[j]) >= 0f)
                    { libre = false; break; }
                if (!libre) continue;
                resultado.Add(a); resultado.Add(b); resultado.Add(c);
                restantes.RemoveAt(i);
                encontrado = true;
                break;
            }
            if (!encontrado) break;
        }
        return resultado.ToArray();
    }

    private static float Giro(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
}
