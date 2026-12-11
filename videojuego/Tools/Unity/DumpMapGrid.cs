using System.Text;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public static class DumpMapGrid
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var solidos = GameObject.Find("Grid/Tilemap_Solidos");
        if (solidos == null) return "No Tilemap_Solidos";
        var solid = solidos.GetComponent<Tilemap>();
        var doors = GameObject.Find("Grid/Tilemap_Doors")?.GetComponent<Tilemap>();
        var walls = GameObject.Find("Grid/Tilemap_Walls")?.GetComponent<Tilemap>();
        var col = solidos.GetComponent<TilemapCollider2D>();
        if (col != null) col.ProcessTilemapChanges();

        var b = solid.cellBounds;
        sb.AppendLine("SCENE " + SceneManager.GetActiveScene().name);
        sb.AppendLine("cellSize=" + solid.cellSize + " bounds x[" + b.xMin + ".." + b.xMax + "] y[" + b.yMin + ".." + b.yMax + "]");
        var wb = walls != null ? walls.cellBounds : b;
        sb.AppendLine("wallBounds x[" + wb.xMin + ".." + wb.xMax + "] y[" + wb.yMin + ".." + wb.yMax + "]");

        int x0 = Mathf.Min(b.xMin, wb.xMin) - 1, x1 = Mathf.Max(b.xMax, wb.xMax) + 1;
        int y0 = Mathf.Min(b.yMin, wb.yMin) - 1, y1 = Mathf.Max(b.yMax, wb.yMax) + 1;

        // header with tens
        sb.Append("     ");
        for (int x = x0; x <= x1; x++) sb.Append((x % 10 == 0) ? (char)('0' + Mathf.Abs(x / 10) % 10) : ' ');
        sb.AppendLine();
        sb.Append("     ");
        for (int x = x0; x <= x1; x++) sb.Append((char)('0' + Mathf.Abs(x) % 10));
        sb.AppendLine();

        for (int y = y1; y >= y0; y--)
        {
            sb.Append(y.ToString().PadLeft(4)).Append(' ');
            for (int x = x0; x <= x1; x++)
            {
                var c = new Vector3Int(x, y, 0);
                char ch = '.';
                if (solid.HasTile(c)) ch = '#';
                else if (doors != null && doors.HasTile(c)) ch = 'D';
                else if (walls != null && walls.HasTile(c)) ch = 'w';
                sb.Append(ch);
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
