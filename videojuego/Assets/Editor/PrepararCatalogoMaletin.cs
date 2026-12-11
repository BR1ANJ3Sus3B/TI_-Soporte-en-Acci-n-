using System.IO;
using UnityEditor;
using UnityEngine;

public static class PrepararCatalogoMaletin
{
    private const string Ruta = "Assets/Resources/CatalogoMaletin.asset";
    private const string Iconos = "Assets/Art/items/IconosSoporte";
    [MenuItem("NovaTech/Inventario/Preparar catálogo inicial e iconos")]
    public static void Execute()
    {
        if (AssetDatabase.LoadAssetAtPath<CatalogoMaletin>(Ruta) != null) return;
        if (!AssetDatabase.IsValidFolder("Assets/Art/items")) AssetDatabase.CreateFolder("Assets/Art", "items");
        if (!AssetDatabase.IsValidFolder(Iconos)) AssetDatabase.CreateFolder("Assets/Art/items", "IconosSoporte");
        var catalogo = ScriptableObject.CreateInstance<CatalogoMaletin>();
        catalogo.objetos = CatalogoMaletin.CrearDefiniciones();
        foreach (var item in catalogo.objetos) item.icono = CrearIcono(item);
        AssetDatabase.CreateAsset(catalogo, Ruta);
        AssetDatabase.SaveAssets();
        Debug.Log("Maletín NovaTech: " + catalogo.objetos.Length + " definiciones e iconos importados.", catalogo);
    }

    private static Sprite CrearIcono(DefinicionMaletin item)
    {
        var negro = new Color32(13, 27, 48, 255);
        var metal = new Color32(118, 155, 187, 255);
        var claro = new Color32(223, 241, 255, 255);
        var cobre = new Color32(255, 191, 97, 255);
        var cian = new Color32(57, 197, 243, 255);
        var verde = new Color32(69, 200, 141, 255);
        var pix = new Color32[256];
        void Rect(int x, int y, int w, int h, Color32 c)
        { for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) pix[j * 16 + i] = c; }
        void Base(int x, int y, int w, int h, Color32 cara)
        { Rect(x, y, w, h, negro); Rect(x + 1, y + 2, w - 2, h - 3, cara); Rect(x + 1, y + h - 2, w - 2, 1, claro); }
        if (item.id == "ram_ddr4" || item.id == "tarjeta_madre" || item.id == "procesador")
        {
            bool ram = item.id == "ram_ddr4";
            int y = ram ? 5 : 2, h = ram ? 7 : 12;
            Base(1, y, 14, h, verde);
            Rect(3, y + 2, 3, 3, negro); Rect(7, y + 2, 3, 3, negro); Rect(11, y + 2, 2, 3, negro);
            for (int x = 3; x <= 13; x += 2) Rect(x, y, 1, 2, cobre);
            if (!ram) Rect(5, 8, 6, 3, metal);
        }
        else if (item.id == "parche_red" || item.id == "ethernet" || item.id == "cable_alimentacion")
        {
            Color32 cable = item.id == "cable_alimentacion" ? metal : cian;
            Rect(2, 6, 2, 6, cable); Rect(3, 11, 8, 2, cable); Rect(9, 4, 2, 8, cable);
            Rect(6, 3, 5, 2, cable); Base(1, 3, 4, 5, cobre); Base(4, 1, 4, 5, metal);
        }
        else if (item.id == "ssd_sata" || item.id == "hdd_sata" || item.id == "ventilador" || item.id == "fuente_alimentacion")
        {
            Base(2, 1, 12, 14, metal);
            Rect(4, 4, 8, 7, negro); Rect(5, 5, 6, 5, cian); Rect(7, 6, 2, 3, metal);
            Rect(4, 2, 3, 1, cobre); Rect(10, 2, 2, 1, cobre);
            if (item.id == "ssd_sata") Rect(4, 5, 8, 5, claro);
        }
        else if (item.categoria == CategoriaMaletin.Redes)
        {
            Base(1, 4, 14, 8, metal);
            for (int x = 3; x < 13; x += 3) { Rect(x, 6, 2, 2, negro); Rect(x, 9, 1, 1, verde); }
            if (item.id == "router") { Rect(2, 11, 1, 4, negro); Rect(13, 11, 1, 4, negro); }
        }
        else if (item.categoria == CategoriaMaletin.Herramientas)
        {
            if (item.id == "destornillador") { Base(5, 1, 6, 8, cobre); Rect(7, 8, 2, 7, metal); Rect(7, 14, 2, 1, claro); }
            else if (item.id == "laptop") { Base(3, 5, 10, 9, cian); Base(1, 2, 14, 5, metal); }
            else { Base(3, 2, 10, 12, cobre); Rect(5, 7, 6, 4, negro); Rect(6, 8, 4, 2, verde); Rect(6, 4, 4, 2, metal); }
        }
        else if (item.id == "pasta_termica") { Base(3, 3, 8, 9, metal); Rect(11, 7, 3, 2, claro); Rect(1, 4, 2, 7, cian); }
        else
        {
            Base(3, 1, 10, 14, claro); Rect(5, 10, 6, 2, cian);
            Rect(5, 7, 6, 1, metal); Rect(5, 5, 5, 1, metal); Rect(5, 3, 6, 1, item.categoria == CategoriaMaletin.Evidencias ? cobre : metal);
        }
        var textura = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        textura.SetPixels32(pix); textura.Apply();
        var p = Iconos + "/" + item.id + ".png";
        if (!File.Exists(p)) File.WriteAllBytes(p, textura.EncodeToPNG());
        Object.DestroyImmediate(textura);
        AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceSynchronousImport);
        var t = (TextureImporter)AssetImporter.GetAtPath(p);
        t.textureType = TextureImporterType.Sprite;
        t.spriteImportMode = SpriteImportMode.Single;
        t.filterMode = FilterMode.Point;
        t.mipmapEnabled = false;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.wrapMode = TextureWrapMode.Clamp;
        t.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }
}
