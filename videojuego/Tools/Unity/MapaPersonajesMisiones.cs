using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class MapaPersonajesMisiones
{
    public static string Execute()
    {
        var escena = SceneManager.GetActiveScene();
        var sb = new StringBuilder();
        sb.AppendLine("=== ESCENA: " + escena.path);

        foreach (var raiz in escena.GetRootGameObjects())
            Recorrer(raiz.transform, sb, raiz.name == "Player" || raiz.name == "Gameplay" || raiz.name == "IntegracionPersonajes");

        sb.AppendLine("--- MAPA DE SOLIDOS (x -24..24, y -10..18) ---");
        var go = GameObject.Find("Grid/Tilemap_Solidos");
        if (go == null) sb.AppendLine("Tilemap_Solidos no existe");
        else
        {
            var solids = go.GetComponent<Tilemap>();
            var col = go.GetComponent<TilemapCollider2D>();
            if (col != null) col.ProcessTilemapChanges();
            for (int y = 18; y >= -10; y--)
            {
                sb.Append(y.ToString().PadLeft(4)).Append(' ');
                for (int x = -24; x <= 24; x++)
                {
                    var c = new Vector3Int(x, y, 0);
                    if (solids.HasTile(c)) sb.Append('#');
                    else if (Physics2D.OverlapPointAll(new Vector2(x + 0.5f, y + 0.5f)).Length > 0) sb.Append('W');
                    else sb.Append('.');
                }
                sb.AppendLine();
            }
            sb.Append("     ");
            for (int x = -24; x <= 24; x++)
                sb.Append(x % 5 == 0 ? (char)('0' + Mathf.Abs(x / 10) % 10) : ' ');
            sb.AppendLine();
            sb.Append("     ");
            for (int x = -24; x <= 24; x++) sb.Append((char)('0' + Mathf.Abs(x % 10)));
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private static string Str(UnityEditor.SerializedObject so, string prop)
    {
        var p = so.FindProperty(prop);
        return p == null ? "<" + prop + "?>" : p.stringValue;
    }

    private static string Bool(UnityEditor.SerializedObject so, string prop)
    {
        var p = so.FindProperty(prop);
        return p == null ? "<" + prop + "?>" : p.boolValue.ToString();
    }

    private static void Recorrer(Transform t, StringBuilder sb, bool interesante)
    {
        var comps = t.GetComponents<Component>();
        var nombres = new StringBuilder();
        bool tieneInteres = false;
        foreach (var c in comps)
        {
            if (c == null) { nombres.Append("[MISSING] "); continue; }
            string n = c.GetType().Name;
            nombres.Append(n).Append(' ');
            if (n == "NpcInteractable" || n == "LevelNpcDialogue" || n == "ObjetoExaminable" ||
                n == "MissionWorkstation" || n == "BrokenComputer" || n == "TecladoSofia" ||
                n == "PowerCable" || n == "Mision01ElPrimerDia")
                tieneInteres = true;
        }

        if (interesante || tieneInteres)
        {
            sb.AppendLine("  " + Ruta(t) + "  pos=" + t.position.ToString("F2") + "  activo=" + t.gameObject.activeInHierarchy +
                "  :: " + nombres);
            foreach (var c in comps)
            {
                if (c == null) continue;
                var tipo = c.GetType().Name;
                if (tipo == "LevelNpcDialogue")
                {
                    var so = new UnityEditor.SerializedObject(c);
                    sb.AppendLine("      LevelNpcDialogue: nombre=" + Str(so, "nombre") +
                        " misionId=" + Str(so, "misionId") +
                        " inicia=" + Bool(so, "iniciaMision") +
                        " completa=" + Bool(so, "completaMision") +
                        " escenaSig=" + Str(so, "escenaSiguiente") +
                        " dialogo=" + Str(so, "dialogo").Replace("\n", " / "));
                }
                else if (tipo == "NpcInteractable")
                {
                    var so = new UnityEditor.SerializedObject(c);
                    sb.AppendLine("      NpcInteractable: nombre=" + Str(so, "nombre") +
                        " texto=" + Str(so, "textoInteraccion") +
                        " radio=" + Str(so, "radioInteraccion"));
                }
                else if (tipo == "MissionWorkstation")
                {
                    var so = new UnityEditor.SerializedObject(c);
                    sb.AppendLine("      MissionWorkstation: misionId=" + Str(so, "misionId") +
                        " nombreEquipo=" + Str(so, "nombreEquipo"));
                }
            }
        }

        foreach (Transform hijo in t) Recorrer(hijo, sb, false);
    }

    private static string Ruta(Transform t)
    {
        string ruta = t.name;
        while (t.parent != null) { t = t.parent; ruta = t.name + "/" + ruta; }
        return ruta;
    }
}
