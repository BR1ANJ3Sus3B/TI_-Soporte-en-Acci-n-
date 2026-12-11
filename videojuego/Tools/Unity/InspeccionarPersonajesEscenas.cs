using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class InspeccionarPersonajesEscenas
{
    private static readonly string[] Escenas =
    {
        "Assets/Scenes/Niveles/01_ElPrimerDia.unity",
        "Assets/Scenes/Niveles/02_ProblemasDeHardware.unity",
        "Assets/Scenes/Niveles/03_SinConexion.unity",
        "Assets/Scenes/Niveles/04_CodigoRojo.unity"
    };

    public static string Execute()
    {
        var sb = new StringBuilder();
        var abiertas = SceneManager.sceneCount;
        for (int i = 0; i < abiertas; i++)
            if (SceneManager.GetSceneAt(i).isDirty)
                sb.AppendLine("AVISO: escena sucia al inicio -> " + SceneManager.GetSceneAt(i).path);

        string original = SceneManager.GetActiveScene().path;

        foreach (var ruta in Escenas)
        {
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            sb.AppendLine("== " + escena.name + " (dirty=" + escena.isDirty + ")");

            foreach (var raiz in escena.GetRootGameObjects())
            {
                if (raiz.name != "Gameplay" && raiz.name != "IntegracionPersonajes" &&
                    raiz.name != "Player" && raiz.name != "Equipo_M02" &&
                    raiz.name != "Equipo_M03" && raiz.name != "Equipo_M04")
                    continue;
                Dump(raiz.transform, sb, 0);
            }

            foreach (var ws in Object.FindObjectsByType<MissionWorkstation>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                sb.AppendLine("   [Workstation runtime?] " + ws.name + " pos=" + ws.transform.position.ToString("F2"));
        }

        EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
        sb.AppendLine("Restaurada: " + original);
        return sb.ToString();
    }

    private static void Dump(Transform t, StringBuilder sb, int nivel)
    {
        var nombres = new StringBuilder();
        foreach (var c in t.GetComponents<Component>())
        {
            if (c == null) { nombres.Append("[MISSING] "); continue; }
            nombres.Append(c.GetType().Name).Append(' ');
        }
        sb.AppendLine(new string(' ', nivel * 2) + t.name + " pos=" + t.position.ToString("F2") +
            " act=" + t.gameObject.activeSelf + " :: " + nombres);

        foreach (var c in t.GetComponents<Component>())
        {
            if (c == null) continue;
            if (c is LevelNpcDialogue)
            {
                var so = new UnityEditor.SerializedObject(c);
                var p = so.FindProperty("misionId");
                var i = so.FindProperty("iniciaMision");
                sb.AppendLine(new string(' ', nivel * 2) + "   misionId=" + (p == null ? "?" : p.stringValue) +
                    " inicia=" + (i == null ? "?" : i.boolValue.ToString()));
            }
            else if (c is NpcInteractable)
            {
                var npc = (NpcInteractable)c;
                sb.AppendLine(new string(' ', nivel * 2) + "   NpcInteractable nombre=" + npc.nombre);
            }
        }

        if (nivel >= 3) return;
        foreach (Transform hijo in t) Dump(hijo, sb, nivel + 1);
    }
}
