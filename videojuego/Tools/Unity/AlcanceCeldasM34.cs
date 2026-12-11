using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Comprueba que Alex pueda caminar desde la entrada hasta cada prop de las misiones
/// 03 y 04, usando las celdas sólidas reales del tilemap (sin depender de la física).
/// </summary>
public static class AlcanceCeldasM34
{
    public static string Execute()
    {
        var sb = new StringBuilder();

        Revisar(sb, "Assets/Scenes/Niveles/03_SinConexion.unity",
            new (string, Vector2Int)[]
            {
                ("Switch_Red", new Vector2Int(19, 13)),
                ("Terminal_Red", new Vector2Int(17, 11)),
                ("Panel_Parches", new Vector2Int(21, 14)),
                ("Sofia", new Vector2Int(-8, -4)),
                ("Richard", new Vector2Int(15, 12))
            });

        Revisar(sb, "Assets/Scenes/Niveles/04_CodigoRojo.unity",
            new (string, Vector2Int)[]
            {
                ("Servidor_Critico", new Vector2Int(19, 11)),
                ("Consola_Respaldo", new Vector2Int(15, 14)),
                ("Armario_Respaldo", new Vector2Int(21, 14)),
                ("Martin", new Vector2Int(2, 4))
            });

        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);
        return sb.ToString();
    }

    private static void Revisar(StringBuilder sb, string ruta, (string nombre, Vector2Int celda)[] objetivos)
    {
        var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
        var grid = GameObject.Find("Grid");
        var solidos = grid != null
            ? grid.GetComponentsInChildren<Tilemap>(true).FirstOrDefault(t => t.name.Contains("Solidos"))
            : null;

        sb.AppendLine("=== " + escena.name + " ===");
        if (solidos == null) { sb.AppendLine("sin Tilemap_Solidos"); return; }

        var inicio = new Vector2Int(0, -9); // entrada sur de Alex
        var distancias = new Dictionary<Vector2Int, int> { [inicio] = 0 };
        var cola = new Queue<Vector2Int>();
        cola.Enqueue(inicio);

        while (cola.Count > 0)
        {
            var actual = cola.Dequeue();
            foreach (var paso in new[]
                     {
                         Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
                     })
            {
                var vecino = actual + paso;
                if (distancias.ContainsKey(vecino)) continue;
                if (solidos.HasTile(new Vector3Int(vecino.x, vecino.y, 0))) continue;
                distancias[vecino] = distancias[actual] + 1;
                cola.Enqueue(vecino);
            }
        }

        sb.AppendLine("celdas alcanzables=" + distancias.Count + " desde " + inicio);
        foreach (var (nombre, celda) in objetivos)
        {
            var alcanzable = distancias.TryGetValue(celda, out var d);
            sb.AppendLine("  " + nombre + " " + celda + " -> " +
                          (alcanzable ? "ALCANZABLE (" + d + " pasos)" : "INALCANZABLE"));
        }
    }
}
