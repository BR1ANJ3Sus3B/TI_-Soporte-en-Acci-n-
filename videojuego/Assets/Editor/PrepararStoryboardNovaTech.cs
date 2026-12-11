using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>Extrae las viñetas del original sin cambiar su TextureImporter ni sobrescribir el PNG original.</summary>
public static class PrepararStoryboardNovaTech
{
    private const string Carpeta = "Assets/Art/Characters/cinematica";
    private const string RutaCatalogo = "Assets/Resources/StoryboardIntroduccion.asset";
    private const string RutaAnimador = Carpeta + "/Transiciones/Storyboard.controller";
    private static readonly string[] Nombres = {
        "01_LaUniversidad", "02_NuevaOportunidad", "03_PrimerTicket", "04_PrimerIncidente",
        "05_RealidadDelSoporte", "06_AmenazaOculta", "07_VerdaderoDesafio", "08_InterfazEnPartida",
        "09_SistemaInventario", "10_RecoleccionObjetos", "11_ExploracionYMision", "12_InicioAventura"
    };
    // Bordes medidos en la vista completa de 1568×882; la fila inferior tiene columnas de distinto ancho.
    private static readonly Vector4Int[] Bordes = {
        new Vector4Int(5,63,393,326), new Vector4Int(397,63,786,326), new Vector4Int(789,63,1175,326), new Vector4Int(1179,63,1565,326),
        new Vector4Int(5,332,393,599), new Vector4Int(397,332,786,599), new Vector4Int(789,332,1175,599), new Vector4Int(1179,332,1565,599),
        new Vector4Int(5,605,421,872), new Vector4Int(426,605,787,872), new Vector4Int(791,605,1176,872), new Vector4Int(1181,605,1565,872)
    };

    [InitializeOnLoadMethod]
    private static void PrepararSiFalta()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || AssetDatabase.LoadAssetAtPath<StoryboardIntroduccion>(RutaCatalogo) != null) return;
            if (File.Exists(Carpeta + "/Storyboard pixelado_ Soporte en acción.png")) Execute();
        };
    }

    [MenuItem("NovaTech/Cinemática/Preparar storyboard original")]
    public static void Execute()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Sal de Play Mode para importar el storyboard.");
        var original = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        try
        {
            string ruta = Carpeta + "/Storyboard pixelado_ Soporte en acción.png";
            if (!original.LoadImage(File.ReadAllBytes(ruta)) || original.width != 1672 || original.height != 941)
                throw new InvalidOperationException("El storyboard no coincide con el original inspeccionado de 1672 × 941.");
            CrearCarpeta(Carpeta, "Frames");
            CrearCarpeta(Carpeta, "Transiciones");
            CrearCarpeta("Assets", "Resources");
            var viñetas = new Sprite[Nombres.Length];
            for (int i = 0; i < Nombres.Length; i++)
            {
                var b = Bordes[i];
                int x = Mathf.RoundToInt(b.x * original.width / 1568f);
                int derecha = Mathf.RoundToInt(b.z * original.width / 1568f);
                int arriba = Mathf.RoundToInt(b.y * original.height / 882f);
                int abajo = Mathf.RoundToInt(b.w * original.height / 882f);
                var recorte = new Texture2D(derecha - x, abajo - arriba, TextureFormat.RGBA32, false);
                string destino = Carpeta + "/Frames/" + Nombres[i] + ".png";
                try
                {
                    recorte.SetPixels(original.GetPixels(x, original.height - abajo, recorte.width, recorte.height));
                    recorte.Apply();
                    File.WriteAllBytes(destino, recorte.EncodeToPNG());
                }
                finally { UnityEngine.Object.DestroyImmediate(recorte); }
                AssetDatabase.ImportAsset(destino, ImportAssetOptions.ForceSynchronousImport);
                var imp = (TextureImporter)AssetImporter.GetAtPath(destino);
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                var ajustes = new TextureImporterSettings();
                imp.ReadTextureSettings(ajustes);
                ajustes.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(ajustes);
                imp.filterMode = FilterMode.Point;
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.maxTextureSize = 2048;
                imp.SaveAndReimport();
                viñetas[i] = AssetDatabase.LoadAssetAtPath<Sprite>(destino);
                if (viñetas[i] == null || viñetas[i].rect.width != derecha - x || viñetas[i].rect.height != abajo - arriba)
                    throw new InvalidOperationException("No se pudo importar el recorte intacto: " + destino);
            }
            var catalogo = AssetDatabase.LoadAssetAtPath<StoryboardIntroduccion>(RutaCatalogo);
            if (catalogo == null)
            {
                catalogo = ScriptableObject.CreateInstance<StoryboardIntroduccion>();
                AssetDatabase.CreateAsset(catalogo, RutaCatalogo);
            }
            catalogo.viñetas = viñetas;
            catalogo.transiciones = PrepararAnimador();
            EditorUtility.SetDirty(catalogo);
            AssetDatabase.SaveAssets();
            Debug.Log("Storyboard NovaTech: 12 viñetas importadas, catálogo y fundidos listos.", catalogo);
        }
        finally { UnityEngine.Object.DestroyImmediate(original); }
    }

    private static void CrearCarpeta(string padre, string nombre)
    {
        if (!AssetDatabase.IsValidFolder(padre + "/" + nombre)) AssetDatabase.CreateFolder(padre, nombre);
    }

    private static RuntimeAnimatorController PrepararAnimador()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(RutaAnimador);
        if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(RutaAnimador);
        var maquina = controller.layers[0].stateMachine;
        maquina.defaultState = Asignar(maquina, "Entrada", true);
        Asignar(maquina, "Salida", false);
        EditorUtility.SetDirty(maquina);
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static AnimatorState Asignar(AnimatorStateMachine maquina, string nombre, bool entrada)
    {
        string ruta = Carpeta + "/Transiciones/" + nombre + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ruta);
        if (clip == null)
        {
            clip = new AnimationClip { name = nombre, frameRate = 60 };
            AssetDatabase.CreateAsset(clip, ruta);
        }
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(CanvasGroup), "m_Alpha"),
            AnimationCurve.EaseInOut(0, entrada ? 0 : 1, .24f, entrada ? 1 : 0));
        foreach (string eje in new[] { "x", "y" })
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale." + eje),
                entrada ? AnimationCurve.EaseInOut(0, .963f, 3.6f, 1f) : AnimationCurve.Constant(0, .24f, 1f));
        var existente = Array.Find(maquina.states, item => item.state.name == nombre).state;
        var estado = existente != null ? existente : maquina.AddState(nombre);
        estado.motion = clip;
        EditorUtility.SetDirty(estado);
        EditorUtility.SetDirty(clip);
        return estado;
    }

    private readonly struct Vector4Int
    {
        public readonly int x, y, z, w;
        public Vector4Int(int x, int y, int z, int w) { this.x = x; this.y = y; this.z = z; this.w = w; }
    }
}
