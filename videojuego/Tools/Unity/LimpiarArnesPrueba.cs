using UnityEditor;
using UnityEngine;

public static class LimpiarArnesPrueba
{
    public static void Execute()
    {
        bool ok = AssetDatabase.DeleteAsset("Assets/Scripts/Debug/PruebaMision01Auto.cs");
        if (AssetDatabase.IsValidFolder("Assets/Scripts/Debug") &&
            AssetDatabase.FindAssets("", new[] { "Assets/Scripts/Debug" }).Length == 0)
            AssetDatabase.DeleteAsset("Assets/Scripts/Debug");

        AssetDatabase.Refresh();
        Debug.Log("[Limpieza] Arnes de prueba eliminado: " + ok);
    }
}
