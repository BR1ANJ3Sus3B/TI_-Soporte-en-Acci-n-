using UnityEditor;
using UnityEngine;

/// <summary>Encuadra la vista de escena en el laboratorio de redes / área de servidores.</summary>
public static class EncuadrarNoreste
{
    public static string Execute()
    {
        var vista = SceneView.lastActiveSceneView;
        if (vista == null) return "sin SceneView";

        vista.in2DMode = true;
        vista.pivot = new Vector3(17.5f, 13f, 0f);
        vista.rotation = Quaternion.identity;
        vista.size = 7f;
        vista.Repaint();
        return "encuadre listo pivot=" + vista.pivot + " size=" + vista.size;
    }
}
