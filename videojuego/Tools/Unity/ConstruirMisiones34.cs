using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Construye las misiones 03 (Sin conexión) y 04 (Código rojo) con el mismo patrón
/// interactivo de la misión 02: controlador propio, props físicos en su área temática,
/// decisiones técnicas y verificación real del trabajo.
///
/// La colocación se valida contra las celdas sólidas reales del tilemap
/// (Grid/Tilemap_Solidos) y los props se crean sin collider para no tapar los
/// pasillos de una celda de ancho del laboratorio de redes.
/// </summary>
public static class ConstruirMisiones34
{
    private const string Escena03 = "Assets/Scenes/Niveles/03_SinConexion.unity";
    private const string Escena04 = "Assets/Scenes/Niveles/04_CodigoRojo.unity";
    private const string HojaMuebles = "Assets/Scenes/Nivel01_Empresa/Imagen de ChatGPT 9 oct 2026, 04_16_25 p.m-3.png";

    public static string Execute()
    {
        var sb = new StringBuilder();
        Construir03(sb);
        Construir04(sb);
        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);
        sb.AppendLine("escena final: 02_ProblemasDeHardware");
        return sb.ToString();
    }

    // ============================================================ M03

    private static void Construir03(StringBuilder sb)
    {
        var escena = EditorSceneManager.OpenScene(Escena03, OpenSceneMode.Single);
        sb.AppendLine("=== 03_SinConexion ===");
        var solidos = BuscarSolidos();

        // 1. NPC que dialogan la misión: dejan de usar el diálogo genérico de nivel.
        QuitarNivelDialogo("IntegracionPersonajes/NPC_Sofía", sb);
        QuitarNivelDialogo("IntegracionPersonajes/NPC_Richard", sb);
        QuitarNivelDialogo("Gameplay/Martin", sb);

        // 2. El resto conserva diálogo, con contexto del laboratorio de redes.
        ReconfigurarNivelDialogo("IntegracionPersonajes/NPC_Marco", "Marco",
            "El laboratorio de redes está en el ala noreste. Richard está al tanto del corte de ayer.", sb);

        // 3. Props del laboratorio (se clonan antes de desactivar el equipo del Día 1).
        var contenedor = CrearContenedor("Nivel03");
        var switchRed = CrearEquipo(contenedor.transform, "Switch_Red", new Vector2Int(19, 13),
            "_30", 0.70f, "Revisar el switch del laboratorio", solidos, sb);
        var terminal = CrearEquipo(contenedor.transform, "Terminal_Red", new Vector2Int(17, 11),
            "_0", 0.60f, "Usar la terminal de red", solidos, sb);
        var panel = CrearExaminable(contenedor.transform, "Panel_Parches", new Vector2Int(21, 14),
            "_22", 0.45f, "Panel de parches",
            "Parches de red etiquetados por oficina, agrupados por VLAN. Richard deja aquí los repuestos.",
            solidos, sb);

        Desactivar("Gameplay/Computadora_Incidente", sb);
        Desactivar("Gameplay/Cable_Alimentacion", sb);

        // 4. Controlador de la misión.
        var anfitrion = CrearContenedor("Mision03");
        var mision = anfitrion.GetComponent<Mision03SinConexion>();
        if (mision == null) mision = anfitrion.AddComponent<Mision03SinConexion>();

        var so = new SerializedObject(mision);
        so.FindProperty("definicion").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<MissionDefinition>("Assets/ScriptableObjects/Missions/Mision03.asset");
        so.FindProperty("sofia").objectReferenceValue = BuscarNpc("IntegracionPersonajes/NPC_Sofía");
        so.FindProperty("richard").objectReferenceValue = BuscarNpc("IntegracionPersonajes/NPC_Richard");
        so.FindProperty("switchRed").objectReferenceValue = switchRed;
        so.FindProperty("terminalRed").objectReferenceValue = terminal;
        so.FindProperty("panelParches").objectReferenceValue = panel;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        sb.AppendLine("guardada " + escena.name);
    }

    // ============================================================ M04

    private static void Construir04(StringBuilder sb)
    {
        var escena = EditorSceneManager.OpenScene(Escena04, OpenSceneMode.Single);
        sb.AppendLine("=== 04_CodigoRojo ===");
        var solidos = BuscarSolidos();

        QuitarNivelDialogo("Gameplay/Martin", sb);
        QuitarNivelDialogo("IntegracionPersonajes/NPC_Richard", sb);

        ReconfigurarNivelDialogo("IntegracionPersonajes/NPC_Sofía", "Sofía",
            "Anoche la red interna volvió, pero ahora el problema está en los servidores. Martín te espera.", sb);
        ReconfigurarNivelDialogo("IntegracionPersonajes/NPC_Marco", "Marco",
            "Con los servidores cifrados no hay taller: todo pasa por el área de servidores.", sb);

        // El saboteador antiguo de la Oficina S2 duplica al que vive en el escondite:
        // se desactiva (no se borra) para no tener dos personajes iguales en escena.
        Desactivar("NPC_Saboteador", sb);

        var contenedor = CrearContenedor("Nivel04");
        var servidor = CrearEquipo(contenedor.transform, "Servidor_Critico", new Vector2Int(19, 11),
            "_31", 0.70f, "Revisar el servidor crítico", solidos, sb);
        var consola = CrearEquipo(contenedor.transform, "Consola_Respaldo", new Vector2Int(15, 14),
            "_0", 0.60f, "Usar la consola de respaldo", solidos, sb);
        var armario = CrearExaminable(contenedor.transform, "Armario_Respaldo", new Vector2Int(21, 14),
            "_22", 0.45f, "Armario de respaldos",
            "Cintas semanales guardadas fuera de línea. La única copia que el ransomware no alcanzó.",
            solidos, sb);

        Desactivar("Gameplay/Computadora_Incidente", sb);
        Desactivar("Gameplay/Cable_Alimentacion", sb);

        var anfitrion = CrearContenedor("Mision04");
        var mision = anfitrion.GetComponent<Mision04CodigoRojo>();
        if (mision == null) mision = anfitrion.AddComponent<Mision04CodigoRojo>();

        var so = new SerializedObject(mision);
        so.FindProperty("definicion").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<MissionDefinition>("Assets/ScriptableObjects/Missions/Mision04.asset");
        so.FindProperty("martin").objectReferenceValue = BuscarNpc("Gameplay/Martin");
        so.FindProperty("richard").objectReferenceValue = BuscarNpc("IntegracionPersonajes/NPC_Richard");
        so.FindProperty("servidor").objectReferenceValue = servidor;
        so.FindProperty("consola").objectReferenceValue = consola;
        so.FindProperty("armarioRespaldo").objectReferenceValue = armario;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        sb.AppendLine("guardada " + escena.name);
    }

    // ======================================================== utilidades

    private static Tilemap BuscarSolidos()
    {
        var grid = GameObject.Find("Grid");
        if (grid == null) return null;
        return grid.GetComponentsInChildren<Tilemap>(true).FirstOrDefault(t => t.name.Contains("Solidos"));
    }

    private static GameObject CrearContenedor(string nombre)
    {
        var existente = GameObject.Find("Gameplay/" + nombre);
        if (existente != null) return existente;

        var go = new GameObject(nombre);
        var gameplay = GameObject.Find("Gameplay");
        if (gameplay != null) go.transform.SetParent(gameplay.transform, false);
        return go;
    }

    /// <summary>Centro del mundo de una celda, comprobando que no sea un tile sólido.</summary>
    private static Vector3 PosicionDeCelda(Vector2Int celda, Tilemap solidos, string nombre, StringBuilder sb)
    {
        if (solidos != null && solidos.HasTile(new Vector3Int(celda.x, celda.y, 0)))
            sb.AppendLine("AVISO: " + nombre + " cae sobre un tile sólido en la celda " + celda);
        else
            sb.AppendLine("celda libre para " + nombre + ": " + celda);

        return new Vector3(celda.x + 0.5f, celda.y + 0.5f, 0f);
    }

    /// <summary>Clona la computadora del Día 1 como equipo interactivo del nivel.</summary>
    private static BrokenComputer CrearEquipo(Transform padre, string nombre, Vector2Int celda,
        string sufijoSprite, float escala, string texto, Tilemap solidos, StringBuilder sb)
    {
        var previo = padre.Find(nombre);
        if (previo != null) Object.DestroyImmediate(previo.gameObject);

        var original = GameObject.Find("Gameplay")?.transform.Find("Computadora_Incidente");
        if (original == null)
        {
            sb.AppendLine("FALTA Computadora_Incidente para clonar (" + nombre + ")");
            return null;
        }

        var copia = Object.Instantiate(original.gameObject);
        copia.name = nombre;
        copia.transform.SetParent(padre, false);
        copia.transform.position = PosicionDeCelda(celda, solidos, nombre, sb);
        copia.transform.localScale = new Vector3(escala, escala, 1f);
        copia.SetActive(true);

        // Los pasillos del laboratorio miden una celda: los props no deben bloquearlos.
        foreach (var colision in copia.GetComponentsInChildren<Collider2D>(true))
            colision.enabled = false;

        var equipo = copia.GetComponent<BrokenComputer>();
        if (equipo != null)
        {
            equipo.Reiniciar();
            equipo.EstablecerTextoInteraccion(texto);
        }

        var render = copia.GetComponent<SpriteRenderer>();
        if (render != null)
        {
            render.sprite = SpriteDeHoja(sufijoSprite);
            render.color = Color.white;
        }

        sb.AppendLine(nombre + " -> " + copia.transform.position.ToString("F2") +
                      " sprite=" + (render != null && render.sprite != null ? render.sprite.name : "FALTA"));
        return equipo;
    }

    /// <summary>Prop examinable del área (panel de parches, armario de respaldos).</summary>
    private static ObjetoExaminable CrearExaminable(Transform padre, string nombre, Vector2Int celda,
        string sufijoSprite, float escala, string nombreObjeto, string descripcion,
        Tilemap solidos, StringBuilder sb)
    {
        var previo = padre.Find(nombre);
        if (previo != null) Object.DestroyImmediate(previo.gameObject);

        var go = new GameObject(nombre, typeof(SpriteRenderer), typeof(ObjetoExaminable));
        go.transform.SetParent(padre, false);
        go.transform.position = PosicionDeCelda(celda, solidos, nombre, sb);
        go.transform.localScale = new Vector3(escala, escala, 1f);

        var render = go.GetComponent<SpriteRenderer>();
        render.sprite = SpriteDeHoja(sufijoSprite);
        render.sortingOrder = 6;
        render.color = Color.white;

        var examinable = go.GetComponent<ObjetoExaminable>();
        examinable.Configurar(nombreObjeto, descripcion, false, "Alex");
        EditorUtility.SetDirty(examinable);

        sb.AppendLine(nombre + " -> " + go.transform.position.ToString("F2") +
                      " sprite=" + (render.sprite != null ? render.sprite.name : "FALTA"));
        return examinable;
    }

    private static void QuitarNivelDialogo(string ruta, StringBuilder sb)
    {
        var go = GameObject.Find(ruta);
        if (go == null) { sb.AppendLine("no encontrado: " + ruta); return; }
        var dialogo = go.GetComponent<LevelNpcDialogue>();
        if (dialogo != null) Object.DestroyImmediate(dialogo);
        sb.AppendLine("dialogo de nivel quitado en " + ruta);
    }

    private static void ReconfigurarNivelDialogo(string ruta, string nombre, string texto, StringBuilder sb)
    {
        var go = GameObject.Find(ruta);
        if (go == null) { sb.AppendLine("no encontrado: " + ruta); return; }
        var dialogo = go.GetComponent<LevelNpcDialogue>();
        if (dialogo == null) { sb.AppendLine("sin LevelNpcDialogue: " + ruta); return; }
        dialogo.Configurar(nombre, texto, string.Empty, false, false);
        EditorUtility.SetDirty(dialogo);
        sb.AppendLine("dialogo neutro en " + ruta);
    }

    private static void Desactivar(string ruta, StringBuilder sb)
    {
        var go = GameObject.Find(ruta);
        if (go == null) return;
        if (!go.activeSelf) return;
        go.SetActive(false);
        sb.AppendLine("desactivado: " + ruta);
    }

    private static NpcInteractable BuscarNpc(string ruta)
    {
        var go = GameObject.Find(ruta);
        return go != null ? go.GetComponent<NpcInteractable>() : null;
    }

    private static Sprite SpriteDeHoja(string sufijo)
    {
        return AssetDatabase.LoadAllAssetsAtPath(HojaMuebles).OfType<Sprite>()
            .FirstOrDefault(s => s.name.EndsWith(sufijo));
    }
}
