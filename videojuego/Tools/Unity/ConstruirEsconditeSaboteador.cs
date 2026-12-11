using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Coloca al Saboteador sentado frente a una computadora dentro de su escondite, la sala
/// oculta que está detrás de la pared falsa. Se aplica a los cuatro niveles para que el
/// personaje exista en toda la campaña y sea idempotente: reconstruye el escondite.
/// </summary>
public static class ConstruirEsconditeSaboteador
{
    private const string HojaMuebles = "Assets/Scenes/Nivel01_Empresa/Imagen de ChatGPT 9 oct 2026, 04_16_25 p.m-3.png";
    private const string HojaSaboteador = "Assets/Art/Characters/saboteador.png";

    private const float EscritorioX = 26.5f;
    private const float EscritorioY = 13.5f;
    private const float SaboteadorY = 14.2f;

    private static readonly string[] Escenas =
    {
        "Assets/Scenes/Niveles/01_ElPrimerDia.unity",
        "Assets/Scenes/Niveles/02_ProblemasDeHardware.unity",
        "Assets/Scenes/Niveles/03_SinConexion.unity",
        "Assets/Scenes/Niveles/04_CodigoRojo.unity"
    };

    public static string Execute()
    {
        var sb = new StringBuilder();
        foreach (var ruta in Escenas) Construir(ruta, sb);
        return sb.ToString();
    }

    private static void Construir(string ruta, StringBuilder sb)
    {
        var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
        var gameplay = GameObject.Find("Gameplay");
        if (gameplay == null)
        {
            sb.AppendLine("SIN raíz Gameplay: " + ruta);
            return;
        }

        var anterior = gameplay.transform.Find("Escondite_Saboteador");
        if (anterior != null) Object.DestroyImmediate(anterior.gameObject);

        var raiz = new GameObject("Escondite_Saboteador");
        raiz.transform.SetParent(gameplay.transform, false);

        var spriteEscritorio = SpriteDeHoja(HojaMuebles, "_31");
        var spriteSaboteador = SpriteDeHoja(HojaSaboteador, "saboteador_0");

        // 1. Escritorio con torre y monitor: se dibuja por delante del Saboteador para que
        //    sus piernas queden ocultas y se lea sentado trabajando.
        var escritorio = new GameObject("Escritorio_Sabotaje", typeof(SpriteRenderer));
        escritorio.transform.SetParent(raiz.transform, false);
        escritorio.transform.position = new Vector3(EscritorioX, EscritorioY, 0f);
        escritorio.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        var reEscritorio = escritorio.GetComponent<SpriteRenderer>();
        reEscritorio.sprite = spriteEscritorio;
        reEscritorio.sortingOrder = 8;

        // 2. Saboteador: postura del personaje del proyecto, altura igual a la de Alex.
        var saboteador = new GameObject("Saboteador", typeof(SpriteRenderer), typeof(ObjetoExaminable));
        saboteador.transform.SetParent(raiz.transform, false);
        saboteador.transform.position = new Vector3(EscritorioX, SaboteadorY, 0f);

        var reSaboteador = saboteador.GetComponent<SpriteRenderer>();
        reSaboteador.sprite = spriteSaboteador;
        reSaboteador.sortingOrder = 7;
        EscalarComoJugador(saboteador.transform, reSaboteador);

        var examinable = saboteador.GetComponent<ObjetoExaminable>();
        examinable.Configurar("al saboteador",
            "Un desconocido con sudadera escribe a toda prisa frente a un equipo del laboratorio. " +
            "La pantalla parpadea en rojo y saltan chispas: está plantando el código que dejó a " +
            "NovaTech sin conexión. Si te descubre, este rastro desaparecerá.",
            false, "Alex");
        EditorUtility.SetDirty(examinable);

        // 3. Tinte rojo intermitente sobre el propio sprite del escritorio: así el parpadeo
        //    cae siempre sobre el monitor, sin depender de su posición exacta en la hoja.
        var pantalla = new GameObject("Pantalla_Sabotaje", typeof(SpriteRenderer));
        pantalla.transform.SetParent(escritorio.transform, false);
        pantalla.transform.localPosition = Vector3.zero;
        pantalla.transform.localScale = Vector3.one;

        var rePantalla = pantalla.GetComponent<SpriteRenderer>();
        rePantalla.sprite = spriteEscritorio;
        rePantalla.sortingOrder = 9;
        rePantalla.color = new Color(1f, 0.22f, 0.18f, 0f);

        // 4. Chispas y sonido del sabotaje.
        var efectoGo = new GameObject("Efecto_Sabotaje", typeof(EfectoSabotaje));
        efectoGo.transform.SetParent(raiz.transform, false);
        efectoGo.transform.position = new Vector3(EscritorioX, EscritorioY + 0.35f, 0f);

        var efecto = efectoGo.GetComponent<EfectoSabotaje>();
        var so = new SerializedObject(efecto);
        so.FindProperty("tinte").objectReferenceValue = rePantalla;
        so.FindProperty("origenChispas").objectReferenceValue = efectoGo.transform;
        so.ApplyModifiedPropertiesWithoutUndo();

        // 5. En los niveles sin el controlador del Día 1 hace falta abrir la pared falsa.
        if (!ruta.Contains("01_ElPrimerDia"))
        {
            var pared = GameObject.Find("Gameplay/Pared_Falsa");
            var puerta = pared != null ? pared.GetComponent<SecretRoomDoor>() : null;
            if (puerta != null)
            {
                var acceso = raiz.AddComponent<AccesoEscondite>();
                var soAcceso = new SerializedObject(acceso);
                soAcceso.FindProperty("puerta").objectReferenceValue = puerta;
                soAcceso.ApplyModifiedPropertiesWithoutUndo();
                sb.AppendLine(ruta + ": acceso conectado a " + pared.name);
            }
            else sb.AppendLine(ruta + ": FALTA Gameplay/Pared_Falsa");
        }

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);

        sb.AppendLine("== " + escena.name +
            "  escritorio=" + (spriteEscritorio != null ? spriteEscritorio.name : "FALTA") +
            " (" + escritorio.transform.position.ToString("F2") + ", orden " + reEscritorio.sortingOrder + ", " +
            reEscritorio.bounds.size.ToString("F2") + ")" +
            "  saboteador=" + (spriteSaboteador != null ? spriteSaboteador.name : "FALTA") +
            " (" + saboteador.transform.position.ToString("F2") + ", orden " + reSaboteador.sortingOrder + ", " +
            reSaboteador.bounds.size.ToString("F2") + ")");
    }

    /// <summary>Misma regla que CharacterLevelIntegrator: el NPC mide 95 % de Alex.</summary>
    private static void EscalarComoJugador(Transform objetivo, SpriteRenderer npc)
    {
        var jugador = Object.FindAnyObjectByType<PlayerMovement>();
        var reJugador = jugador != null ? jugador.GetComponent<SpriteRenderer>() : null;
        if (reJugador == null || reJugador.sprite == null || npc.sprite == null) return;

        float alturaNpc = Mathf.Max(0.01f, npc.sprite.bounds.size.y);
        float deseada = reJugador.sprite.bounds.size.y * jugador.transform.localScale.y * 0.95f;
        float escala = Mathf.Clamp(deseada / alturaNpc, 0.35f, 2f);
        objetivo.localScale = new Vector3(escala, escala, 1f);
    }

    private static Sprite SpriteDeHoja(string hoja, string sufijo)
    {
        return AssetDatabase.LoadAllAssetsAtPath(hoja).OfType<Sprite>()
            .FirstOrDefault(s => s.name == sufijo)
            ?? AssetDatabase.LoadAllAssetsAtPath(hoja).OfType<Sprite>()
                .FirstOrDefault(s => s.name.EndsWith(sufijo));
    }
}
