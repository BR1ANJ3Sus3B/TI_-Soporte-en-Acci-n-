using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RaicesEscena04
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        string original = SceneManager.GetActiveScene().path;
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Niveles/04_CodigoRojo.unity", OpenSceneMode.Single);
        foreach (var raiz in escena.GetRootGameObjects())
        {
            sb.AppendLine(raiz.name + " pos=" + raiz.transform.position.ToString("F2") + " act=" + raiz.activeSelf);
            foreach (Transform hijo in raiz.transform)
            {
                var nombres = new StringBuilder();
                foreach (var c in hijo.GetComponents<Component>())
                    nombres.Append(c == null ? "[MISSING] " : c.GetType().Name + " ");
                sb.AppendLine("   " + hijo.name + " pos=" + hijo.position.ToString("F2") +
                    " act=" + hijo.gameObject.activeSelf + " :: " + nombres);
            }
        }
        EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
        return sb.ToString();
    }
}
