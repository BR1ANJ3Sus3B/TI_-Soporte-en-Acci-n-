using System.Text;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

public static class InspectLayout
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        sb.AppendLine("SCENE " + SceneManager.GetActiveScene().name);

        foreach (var rootName in new[] { "Environment", "Gameplay", "IntegracionPersonajes" })
        {
            var root = GameObject.Find(rootName);
            sb.AppendLine("=== " + rootName + " ===");
            if (root == null) { sb.AppendLine("(missing)"); continue; }
            foreach (Transform child in root.transform)
            {
                var sr = child.GetComponent<SpriteRenderer>();
                sb.AppendLine("- " + child.name + " pos=" + child.position.ToString("F2") +
                    " scale=" + child.localScale.ToString("F2") +
                    " sprite=" + (sr != null && sr.sprite != null ? sr.sprite.name : "-") +
                    " order=" + (sr != null ? sr.sortingOrder : 0) + " children=" + child.childCount);
                if (child.childCount > 0 && child.childCount <= 14)
                    foreach (Transform g in child)
                        sb.AppendLine("    * " + g.name + " " + g.position.ToString("F2") +
                            " sprite=" + (g.GetComponent<SpriteRenderer>() != null && g.GetComponent<SpriteRenderer>().sprite != null ? g.GetComponent<SpriteRenderer>().sprite.name : "-"));
            }
        }

        var solidos = GameObject.Find("Grid/Tilemap_Solidos")?.GetComponent<Tilemap>();
        sb.AppendLine("=== SOLID SPOT CHECK ===");
        var spots = new (string label, float x, float y)[]
        {
            ("recepcion", 0.5f, -6f), ("sofia", -8f, -4f), ("marco", 3f, -4f), ("martin", 2.5f, 4.8f),
            ("richard", -6f, 12f), ("centro", 0.5f, 0f), ("tallerA", -16f, -4f), ("tallerB", 16f, -4f),
            ("labA", -16f, 12f), ("labB", 16f, 12f), ("servidores", 24f, 6f), ("norte", 0.5f, 14f),
            ("salaOculta", 10f, 15f), ("este", 24f, 0f), ("oeste", -14f, 0f)
        };
        foreach (var s in spots)
        {
            int cx = Mathf.FloorToInt(s.x), cy = Mathf.FloorToInt(s.y);
            bool blocked = solidos != null && solidos.HasTile(new Vector3Int(cx, cy, 0));
            var hits = Physics2D.OverlapCircleAll(new Vector2(s.x, s.y), 0.35f);
            sb.AppendLine("- " + s.label + " (" + s.x + "," + s.y + ") cell=" + cx + "," + cy +
                " solidTile=" + blocked + " colliders=" + hits.Length);
        }

        sb.AppendLine("=== ROOM WALL SEGMENTS (rows with long solid runs) ===");
        if (solidos != null)
        {
            var b = solidos.cellBounds;
            for (int y = b.yMin; y < b.yMax; y++)
            {
                int runStart = int.MinValue, run = 0;
                for (int x = b.xMin; x <= b.xMax; x++)
                {
                    bool solid = solidos.HasTile(new Vector3Int(x, y, 0));
                    if (solid) { if (run == 0) runStart = x; run++; }
                    else
                    {
                        if (run >= 8) sb.AppendLine("  y=" + y + " x[" + runStart + ".." + (runStart + run - 1) + "] len=" + run);
                        run = 0;
                    }
                }
                if (run >= 8) sb.AppendLine("  y=" + y + " x[" + runStart + ".." + (runStart + run - 1) + "] len=" + run);
            }
        }
        return sb.ToString();
    }
}
