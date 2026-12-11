using System.Text;
using UnityEditor;
using UnityEngine;

public static class ListarSpritesSheet
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        foreach (var ruta in new[]
                 {
                     "Assets/Scenes/Nivel01_Empresa/Imagen de ChatGPT 9 oct 2026, 04_16_25 p.m-3.png",
                     "Assets/Art/Characters/Alex Pixel Character Sprite Sheet 1.png"
                 })
        {
            var objetos = AssetDatabase.LoadAllAssetsAtPath(ruta);
            sb.AppendLine("== " + ruta + " (" + objetos.Length + ")");
            int i = 0;
            foreach (var o in objetos)
            {
                if (o is Sprite s)
                {
                    sb.AppendLine("   " + s.name + "  rect=" + s.rect.width + "x" + s.rect.height +
                        "  ppu=" + s.pixelsPerUnit);
                    if (++i >= 200) break;
                }
            }
        }
        return sb.ToString();
    }
}
