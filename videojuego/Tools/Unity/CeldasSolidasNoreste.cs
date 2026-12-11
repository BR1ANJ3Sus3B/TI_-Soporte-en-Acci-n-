using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Lee directamente los tiles sólidos (sin depender de la física en modo edición).</summary>
public static class CeldasSolidasNoreste
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Niveles/04_CodigoRojo.unity", OpenSceneMode.Single);

        var grid = GameObject.Find("Grid");
        if (grid == null) return "sin Grid";

        var solidos = grid.GetComponentsInChildren<Tilemap>(true);
        foreach (var t in solidos)
            sb.AppendLine("tilemap: " + Ruta(t.transform) + " bounds=" + t.cellBounds.size + " cellSize=" + t.layoutGrid.cellSize);

        var paredes = solidos.Length > 0 ? System.Array.Find(solidos, t => t.name.Contains("Solidos")) : null;
        if (paredes == null) return sb.ToString() + "\nsin Tilemap_Solidos";

        sb.AppendLine();
        sb.AppendLine("HasTile (X = solido, . = libre)  columnas x=13..22");
        for (int y = 16; y >= 10; y--)
        {
            var linea = "y=" + y.ToString().PadLeft(3) + " ";
            for (int x = 13; x <= 22; x++)
                linea += (paredes.HasTile(new Vector3Int(x, y, 0)) ? "X" : ".");
            sb.AppendLine(linea);
        }

        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);
        return sb.ToString();
    }

    private static string Ruta(Transform t)
    {
        var r = t.name;
        while (t.parent != null) { t = t.parent; r = t.name + "/" + r; }
        return r;
    }
}
