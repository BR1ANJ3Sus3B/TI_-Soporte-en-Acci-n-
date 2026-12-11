using System.Text;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Dibuja la zona de la pared falsa y la sala oculta para ubicar el escondite.</summary>
public static class InspeccionarEscondite
{
    public static string Execute()
    {
        var sb = new StringBuilder();

        var pfGo = GameObject.Find("Grid/Tilemap_ParedFalsa");
        var solidos = GameObject.Find("Grid/Tilemap_Solidos")?.GetComponent<Tilemap>();
        var suelo = GameObject.Find("Grid/Tilemap_Floor")?.GetComponent<Tilemap>();

        if (pfGo == null) return "Tilemap_ParedFalsa no encontrado";
        var pf = pfGo.GetComponent<Tilemap>();

        sb.AppendLine("== Pared falsa: " + pf.GetUsedTilesCount() + " tiles, cellSize=" + pf.cellSize);
        foreach (var p in pf.cellBounds.allPositionsWithin)
        {
            if (!pf.HasTile(p)) continue;
            sb.AppendLine("   cell=" + p + " mundo=" + pf.GetCellCenterWorld(p));
        }

        var puerta = GameObject.Find("Gameplay/Pared_Falsa");
        if (puerta != null)
        {
            sb.AppendLine("== Gameplay/Pared_Falsa pos=" + puerta.transform.position);
            foreach (var c in puerta.GetComponents<Component>())
                sb.AppendLine("   comp=" + c.GetType().Name);
            var col = puerta.GetComponent<Collider2D>();
            if (col != null) sb.AppendLine("   collider bounds=" + col.bounds.center + " size=" + col.bounds.size);
        }

        if (solidos == null || suelo == null) return sb.ToString();

        // Mapa de ocupación alrededor de la celda conocida de la sala oculta.
        int x0 = 19, x1 = 30, y0 = 8, y1 = 18;
        sb.AppendLine("== Ocupación (" + x0 + ".." + x1 + " x " + y0 + ".." + y1 + ") '#'=sólido '.'=libre 'F'=pared falsa 'D'=suelo");
        for (int y = y1; y >= y0; y--)
        {
            var fila = new StringBuilder();
            fila.Append(y.ToString().PadLeft(3) + " ");
            for (int x = x0; x <= x1; x++)
            {
                var celda = new Vector3Int(x, y, 0);
                char c = solidos.HasTile(celda) ? '#' : (suelo.HasTile(celda) ? 'D' : '.');
                if (pf.HasTile(celda)) c = 'F';
                fila.Append(c);
            }
            sb.AppendLine(fila.ToString());
        }

        var derecha = new StringBuilder("     ");
        for (int x = x0; x <= x1; x++) derecha.Append((x % 10).ToString());
        sb.AppendLine(derecha.ToString());

        return sb.ToString();
    }
}
