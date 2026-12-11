using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Mapa de ocupación de las salas noreste (laboratorio de redes / servidores).</summary>
public static class OcupacionNoreste
{
    public static string Execute()
    {
        var sb = new StringBuilder();

        foreach (var escenaRuta in new[]
                 {
                     "Assets/Scenes/Niveles/03_SinConexion.unity",
                     "Assets/Scenes/Niveles/04_CodigoRojo.unity"
                 })
        {
            var escena = EditorSceneManager.OpenScene(escenaRuta, OpenSceneMode.Single);
            sb.AppendLine("=== " + escena.name + " ===");
            sb.AppendLine("     " + "x=14.5 15.5 16.5 17.5 18.5 19.5 20.5");

            for (float y = 14.5f; y >= 11.5f; y -= 1f)
            {
                var linea = "y=" + y.ToString("F1") + " ";
                for (float x = 14.5f; x <= 20.6f; x += 1f)
                {
                    var hit = Physics2D.OverlapBox(new Vector2(x, y), new Vector2(1.2f, 1.1f), 0f);
                    linea += (hit == null ? "  .  " : "  X  ");
                }
                linea += "   detalle: ";
                for (float x = 14.5f; x <= 20.6f; x += 1f)
                {
                    var hit = Physics2D.OverlapBox(new Vector2(x, y), new Vector2(1.2f, 1.1f), 0f);
                    if (hit != null) linea += x.ToString("F1") + "=" + hit.name + " ";
                }
                sb.AppendLine(linea);
            }
        }

        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);
        return sb.ToString();
    }
}
