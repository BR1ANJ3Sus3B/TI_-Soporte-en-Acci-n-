using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class VerificarEscena02
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var escena = EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);

        sb.AppendLine("== Gameplay");
        var gameplay = GameObject.Find("Gameplay");
        foreach (Transform t in gameplay.transform)
            sb.AppendLine("   " + t.name + " activo=" + t.gameObject.activeSelf + " pos=" + t.position.ToString("F2") +
                          " hijos=" + t.childCount);

        sb.AppendLine("== Temporales");
        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            sb.AppendLine("   camera " + cam.name);

        sb.AppendLine("== Dialogos de NPC");
        foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None))
        {
            var dlg = npc.GetComponent<LevelNpcDialogue>();
            if (dlg == null) { sb.AppendLine("   " + npc.nombre + " sin LevelNpcDialogue"); continue; }
            var so = new SerializedObject(dlg);
            sb.AppendLine("   " + npc.nombre +
                          " mision=" + Texto(so, "misionId") +
                          " inicia=" + so.FindProperty("iniciaMision").boolValue +
                          " completa=" + so.FindProperty("completaMision").boolValue +
                          " texto=" + Texto(so, "dialogo"));
        }

        var mision = Object.FindFirstObjectByType<Mision02ProblemasDeHardware>();
        if (mision != null)
        {
            var so = new SerializedObject(mision);
            sb.AppendLine("== Mision02");
            sb.AppendLine("   definicion=" + Ref(so, "definicion"));
            sb.AppendLine("   marco=" + Ref(so, "marco"));
            sb.AppendLine("   martin=" + Ref(so, "martin"));
            sb.AppendLine("   equipo=" + Ref(so, "equipo"));
            sb.AppendLine("   estanteria=" + Ref(so, "estanteria"));
        }
        else sb.AppendLine("== Mision02 NO ENCONTRADA");

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        sb.AppendLine("escena guardada; dirty=" + escena.isDirty);
        return sb.ToString();
    }

    private static string Texto(SerializedObject so, string campo)
    {
        var p = so.FindProperty(campo);
        return p != null ? "\"" + p.stringValue + "\"" : "?";
    }

    private static string Ref(SerializedObject so, string campo)
    {
        var p = so.FindProperty(campo);
        return p != null && p.objectReferenceValue != null ? p.objectReferenceValue.name : "SIN ASIGNAR";
    }
}
