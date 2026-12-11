using UnityEditor;
using UnityEngine;

public static class LimpiarMisionAntigua
{
    public static void Execute()
    {
        const string ruta = "Assets/Scripts/Missions/Mission01ElPrimerIncidente.cs";
        bool borrado = AssetDatabase.DeleteAsset(ruta);
        AssetDatabase.Refresh();
        Debug.Log("[LimpiarMisionAntigua] " + ruta + " borrado: " + borrado);
    }
}
