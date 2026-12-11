using System.Text;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Mapa ampliado del área al este de la pared falsa (candidata a escondite).</summary>
public static class InspeccionarEscondite2
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var solidos = GameObject.Find("Grid/Tilemap_Solidos")?.GetComponent<Tilemap>();
        var suelo = GameObject.Find("Grid/Tilemap_Floor")?.GetComponent<Tilemap>();
        var pf = GameObject.Find("Grid/Tilemap_ParedFalsa")?.GetComponent<Tilemap>();
        if (solidos == null || suelo == null) return "tilemaps no encontrados";

        int x0 = 16, x1 = 38, y0 = 6, y1 = 20;
        sb.AppendLine("== Ocupación ('#'=sólido '.'=sin suelo 'D'=suelo 'F'=pared falsa)");
        sb.AppendLine("== x de " + x0 + " a " + x1 + " · y de " + y1 + " a " + y0);

        for (int y = y1; y >= y0; y--)
        {
            var fila = new StringBuilder();
            fila.Append(y.ToString().PadLeft(3) + " ");
            for (int x = x0; x <= x1; x++)
            {
                var celda = new Vector3Int(x, y, 0);
                char c = solidos.HasTile(celda) ? '#' : (suelo.HasTile(celda) ? 'D' : '.');
                if (pf != null && pf.HasTile(celda)) c = 'F';
                fila.Append(c);
            }
            sb.AppendLine(fila.ToString());
        }

        var regla = new StringBuilder("     ");
        for (int x = x0; x <= x1; x++) regla.Append((x % 10).ToString());
        sb.AppendLine(regla.ToString());

        // Suelo disponible al este de la pared falsa.
        int libres = 0;
        for (int x = 23; x <= 34; x++)
            for (int y = 6; y <= 20; y++)
                if (suelo.HasTile(new Vector3Int(x, y, 0)) && !solidos.HasTile(new Vector3Int(x, y, 0)))
                    libres++;
        sb.AppendLine("celdas libres al este de x=23: " + libres + " (centro aprox " + suelo.GetCellCenterWorld(new Vector3Int(25, 13, 0)) + ")");

        return sb.ToString();
    }
}
