using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Compara la raíz de servicios de la escena 02 con la de 03/04.</summary>
public static class InspeccionarServicios02
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);

        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "IntegracionPersonajes" && t.name != "Bootstrap" && t.name != "Mision02") continue;
                var comps = new StringBuilder();
                foreach (var c in t.GetComponents<Component>())
                    comps.Append(c == null ? "MISSING " : c.GetType().Name + " ");
                sb.AppendLine(Ruta(t) + " [" + (t.gameObject.activeSelf ? "on" : "off") + "] " + comps);
            }

        sb.AppendLine("roots=" + escena.GetRootGameObjects().Length + " -> " + string.Join(", ", System.Array.ConvertAll(escena.GetRootGameObjects(), r => r.name)));
        return sb.ToString();
    }

    private static string Ruta(Transform t)
    {
        var r = t.name;
        while (t.parent != null) { t = t.parent; r = t.name + "/" + r; }
        return r;
    }
}
