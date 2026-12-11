using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

public static class RecursosTipograficosNovaTech
{
    [MenuItem("NovaTech/Menú/Importar recursos tipográficos de Unity")]
    public static void Execute()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (Resources.Load<TMP_Settings>("TMP Settings") != null) return;
        var paquete = PackageInfo.FindForAssembly(typeof(TMP_FontAsset).Assembly);
        if (paquete == null) throw new System.InvalidOperationException("No se encontró el paquete de TextMeshPro instalado.");
        string archivo = Path.Combine(paquete.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
        if (!File.Exists(archivo)) throw new FileNotFoundException("No se encontraron los recursos oficiales de TextMeshPro.", archivo);
        AssetDatabase.ImportPackage(archivo, false);
    }
}
