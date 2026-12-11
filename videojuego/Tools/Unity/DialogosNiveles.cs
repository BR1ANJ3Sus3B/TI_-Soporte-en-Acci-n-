using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class DialogosNiveles
{
    private static readonly string[] Escenas =
    {
        "Assets/Scenes/Niveles/02_ProblemasDeHardware.unity",
        "Assets/Scenes/Niveles/03_SinConexion.unity",
        "Assets/Scenes/Niveles/04_CodigoRojo.unity"
    };

    public static string Execute()
    {
        var sb = new StringBuilder();
        string original = SceneManager.GetActiveScene().path;

        foreach (var ruta in Escenas)
        {
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            sb.AppendLine("== " + escena.name);
            foreach (var d in Object.FindObjectsByType<LevelNpcDialogue>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var so = new UnityEditor.SerializedObject(d);
                string nombre = Prop(so, "nombre");
                string mision = Prop(so, "misionId");
                string texto = Prop(so, "dialogo");
                sb.AppendLine("  " + d.gameObject.name + " (" + nombre + ") mision=" + mision +
                    " inicia=" + Bool(so, "iniciaMision") + " completa=" + Bool(so, "completaMision"));
                sb.AppendLine("     dice: " + texto.Replace("\n", " / "));
            }

            foreach (var b in Object.FindObjectsByType<BrokenComputer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                sb.AppendLine("  BrokenComputer: " + b.gameObject.name + " pos=" + b.transform.position.ToString("F2") +
                    " activo=" + b.gameObject.activeInHierarchy);
            foreach (var c in Object.FindObjectsByType<PowerCable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                sb.AppendLine("  PowerCable: " + c.gameObject.name + " pos=" + c.transform.position.ToString("F2") +
                    " activo=" + c.gameObject.activeInHierarchy);
        }

        EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
        return sb.ToString();
    }

    private static string Prop(UnityEditor.SerializedObject so, string name)
    {
        var p = so.FindProperty(name);
        return p == null ? "?" : p.stringValue;
    }

    private static string Bool(UnityEditor.SerializedObject so, string name)
    {
        var p = so.FindProperty(name);
        return p == null ? "?" : p.boolValue.ToString();
    }
}
