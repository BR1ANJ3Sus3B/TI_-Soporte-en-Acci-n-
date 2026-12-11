using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class ReubicarPersonajesNiveles
{
    private static readonly string[] Escenas =
    {
        "Assets/Scenes/Niveles/02_ProblemasDeHardware.unity",
        "Assets/Scenes/Niveles/03_SinConexion.unity",
        "Assets/Scenes/Niveles/04_CodigoRojo.unity"
    };

    // Areas del mapa NovaTech, tomadas de la escena jugable del Dia 1.
    private static readonly Vector3 MarcoTaller = new Vector3(-7.01f, 12.28f, 0f);   // Oficina N1 (taller)
    private static readonly Vector3 SofiaOficina = new Vector3(-8.04f, -3.99f, 0f);  // Oficina S1
    private static readonly Vector3 RichardRedes = new Vector3(15.42f, 12.36f, 0f);  // Hall NE (servidores)

    public static string Execute()
    {
        var sb = new StringBuilder();
        string original = SceneManager.GetActiveScene().path;

        foreach (var ruta in Escenas)
        {
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            sb.AppendLine("== " + escena.name);
            ProcesarTilemaps();
            Mover(escena, "Marco", MarcoTaller, sb);
            Mover(escena, "Sof\u00EDa", SofiaOficina, sb);
            Mover(escena, "Richard", RichardRedes, sb);
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
            sb.AppendLine("   guardada");
        }

        EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
        return sb.ToString();
    }

    private static void ProcesarTilemaps()
    {
        foreach (var col in Object.FindObjectsByType<TilemapCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            col.ProcessTilemapChanges();
    }

    private static void Mover(Scene escena, string nombreNpc, Vector3 destino, StringBuilder sb)
    {
        NpcInteractable objetivo = null;
        foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (npc.nombre == nombreNpc && npc.gameObject.scene == escena) { objetivo = npc; break; }
        }

        if (objetivo == null)
        {
            sb.AppendLine("   " + nombreNpc + ": NO ENCONTRADO");
            return;
        }

        Vector3 antes = objetivo.transform.position;

        var choques = Physics2D.OverlapCircleAll(destino, 0.35f);
        var ajenos = new StringBuilder();
        foreach (var c in choques)
        {
            if (c.transform == objetivo.transform || c.transform.IsChildOf(objetivo.transform)) continue;
            ajenos.Append(c.gameObject.name).Append(" (").Append(c.GetType().Name).Append(") ");
        }

        objetivo.transform.position = destino;
        sb.AppendLine("   " + objetivo.gameObject.name + " " + antes.ToString("F2") + " -> " +
            destino.ToString("F2") + (ajenos.Length > 0 ? "  OJO solapa: " + ajenos : "  libre"));
    }
}
