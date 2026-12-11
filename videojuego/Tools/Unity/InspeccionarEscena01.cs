using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class InspeccionarEscena01
{
    public static void Execute()
    {
        var escena = SceneManager.GetActiveScene();
        var sb = new StringBuilder();
        sb.AppendLine("ESCENA ACTIVA: " + escena.path + "  (dirty=" + escena.isDirty + ")");

        foreach (var raiz in escena.GetRootGameObjects())
        {
            sb.AppendLine("--- RAIZ: " + raiz.name + "  active=" + raiz.activeSelf);
            Recorrer(raiz.transform, 1, sb);
        }

        var bootstrap = Object.FindFirstObjectByType<GameBootstrap>(FindObjectsInactive.Include);
        if (bootstrap != null)
        {
            var so = new SerializedObject(bootstrap);
            sb.AppendLine("=== GameBootstrap en " + RutaDe(bootstrap.transform) + "  enabled=" + bootstrap.enabled);
            var it = so.GetIterator();
            bool entrar = true;
            while (it.NextVisible(entrar))
            {
                entrar = false;
                if (it.propertyType == SerializedPropertyType.ObjectReference)
                {
                    var valor = it.objectReferenceValue;
                    sb.AppendLine("   " + it.propertyPath + " = " +
                        (valor == null ? "<null>" : valor.name + " (" + valor.GetType().Name + ")"));
                }
            }
        }
        else sb.AppendLine("=== GameBootstrap NO ENCONTRADO");

        Debug.Log(sb.ToString());
    }

    private static void Recorrer(Transform t, int nivel, StringBuilder sb)
    {
        string sangria = new string(' ', nivel * 2);
        var componentes = t.GetComponents<Component>();
        var nombres = new StringBuilder();
        foreach (var c in componentes)
        {
            if (c == null) { nombres.Append("[MISSING] "); continue; }
            nombres.Append(c.GetType().Name).Append(' ');
        }
        sb.AppendLine(sangria + t.name + "  pos=" + t.position.ToString("F2") +
            "  active=" + t.gameObject.activeSelf + "  :: " + nombres);

        if (nivel >= 4) return;
        foreach (Transform hijo in t) Recorrer(hijo, nivel + 1, sb);
    }

    public static string RutaDe(Transform t)
    {
        string ruta = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            ruta = t.name + "/" + ruta;
        }
        return ruta;
    }
}
