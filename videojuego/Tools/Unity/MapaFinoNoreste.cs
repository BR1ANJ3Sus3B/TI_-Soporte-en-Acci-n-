using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Mapa fino de colisiones de la sala noreste (laboratorio de redes / servidores).</summary>
public static class MapaFinoNoreste
{
    public static string Execute()
    {
        var sb = new StringBuilder();

        foreach (var ruta in new[]
                 {
                     "Assets/Scenes/Niveles/03_SinConexion.unity",
                     "Assets/Scenes/Niveles/04_CodigoRojo.unity"
                 })
        {
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            sb.AppendLine("=== " + escena.name + "  (fila = y, columna = x de 13.5 a 21.5) ===");

            for (float y = 15.5f; y >= 10.5f; y -= 0.5f)
            {
                var linea = "y=" + y.ToString("F1").PadLeft(4) + " ";
                for (float x = 13.5f; x <= 21.6f; x += 0.5f)
                {
                    var hit = Physics2D.OverlapCircle(new Vector2(x, y), 0.12f);
                    linea += hit == null ? "." : (hit.name.Contains("Solidos") ? "#" : "o");
                }
                sb.AppendLine(linea);
            }

            sb.AppendLine("leyenda: . libre   # Tilemap_Solidos   o otro collider (prop/NPC)");
        }

        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);
        return sb.ToString();
    }
}
