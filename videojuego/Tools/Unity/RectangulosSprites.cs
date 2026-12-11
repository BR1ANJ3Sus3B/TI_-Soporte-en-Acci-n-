using System.Text;
using UnityEditor;
using UnityEngine;

public static class RectangulosSprites
{
    public static string Execute()
    {
        const string ruta = "Assets/Scenes/Nivel01_Empresa/Imagen de ChatGPT 9 oct 2026, 04_16_25 p.m-3.png";
        var sb = new StringBuilder();
        float ancho = 1448f, alto = 1086f;

        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(ruta))
        {
            if (!(o is Sprite s)) continue;
            var r = s.rect;
            float cx = (r.x + r.width * 0.5f) / ancho;
            float cy = 1f - (r.y + r.height * 0.5f) / alto;
            sb.AppendLine(s.name.Replace("Imagen de ChatGPT 9 oct 2026, 04_16_25 p.m-3_", "#") +
                "  rect=" + r.x + "," + r.y + " " + r.width + "x" + r.height +
                "  centro=(" + cx.ToString("F2") + "," + cy.ToString("F2") + ")");
        }
        return sb.ToString();
    }
}
