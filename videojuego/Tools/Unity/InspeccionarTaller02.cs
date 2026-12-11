using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class InspeccionarTaller02
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        string original = SceneManager.GetActiveScene().path;
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);

        foreach (var nombreRaiz in new[] { "Environment" })
        {
            var raiz = GameObject.Find(nombreRaiz);
            if (raiz == null) { sb.AppendLine(nombreRaiz + " no existe"); continue; }
            foreach (Transform grupo in raiz.transform)
            {
                sb.AppendLine("-- " + grupo.name + " (" + grupo.childCount + " hijos)");
                foreach (Transform hijo in grupo)
                {
                    var p = hijo.position;
                    if (p.x < -10f || p.x > -1f || p.y < 10f || p.y > 16.5f) continue;
                    var sr = hijo.GetComponent<SpriteRenderer>();
                    sb.AppendLine("   " + hijo.name + " pos=" + p.ToString("F2") +
                        " sprite=" + (sr != null && sr.sprite != null ? sr.sprite.name : "<null>") +
                        " escala=" + hijo.localScale.ToString("F2") +
                        " orden=" + (sr != null ? sr.sortingOrder : 0));
                }
            }
        }

        sb.AppendLine("-- Gameplay/Computadora_Incidente");
        var pc = GameObject.Find("Gameplay/Computadora_Incidente");
        if (pc != null)
        {
            var sr = pc.GetComponent<SpriteRenderer>();
            sb.AppendLine("   sprite=" + (sr != null && sr.sprite != null ? sr.sprite.name + " (" + AssetPath(sr.sprite) + ")" : "<null>") +
                " escala=" + pc.transform.localScale.ToString("F2") +
                " orden=" + (sr != null ? sr.sortingOrder : 0));
            var marcador = pc.transform.Find("Marcador");
            if (marcador != null)
            {
                var msr = marcador.GetComponent<SpriteRenderer>();
                sb.AppendLine("   Marcador local=" + marcador.localPosition.ToString("F2") +
                    " sprite=" + (msr != null && msr.sprite != null ? msr.sprite.name : "<null>"));
            }
        }

        EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
        return sb.ToString();
    }

    private static string AssetPath(Object o)
    {
        string ruta = UnityEditor.AssetDatabase.GetAssetPath(o);
        return string.IsNullOrEmpty(ruta) ? "runtime" : ruta;
    }
}
