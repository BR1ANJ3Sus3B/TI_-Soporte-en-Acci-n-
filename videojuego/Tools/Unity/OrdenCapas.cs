using System.Text;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class OrdenCapas
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var grid = GameObject.Find("Grid");
        if (grid == null) return "sin Grid";

        var celdas = new[]
        {
            new Vector3(-4.5f, 14.5f, 0f), new Vector3(-3.5f, 12.5f, 0f), new Vector3(-7.0f, 12.3f, 0f),
            new Vector3(-7.5f, 15.5f, 0f), new Vector3(-5.5f, 14.5f, 0f), new Vector3(-6.5f, 14.5f, 0f),
            new Vector3(-2.5f, 12.5f, 0f), new Vector3(-4.5f, 15.5f, 0f), new Vector3(-8.5f, 13.5f, 0f)
        };

        foreach (Transform hijo in grid.transform)
        {
            var r = hijo.GetComponent<TilemapRenderer>();
            var t = hijo.GetComponent<Tilemap>();
            sb.Append(hijo.name + " orden=" + (r != null ? r.sortingOrder : -999) +
                      " capa=" + (r != null ? r.sortingLayerName : "-") +
                      " modo=" + (r != null ? r.mode.ToString() : "-") + " -> ");
            if (t != null)
                foreach (var c in celdas)
                    sb.Append(t.HasTile(t.WorldToCell(c)) ? "1" : "0");
            sb.AppendLine();
        }

        sb.AppendLine("celdas: " + celdas.Length);
        foreach (var c in celdas) sb.AppendLine("   " + c.ToString("F1"));
        return sb.ToString();
    }
}
