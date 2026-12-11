using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Construye la misión 02 dentro de la escena 02_ProblemasDeHardware.</summary>
public static class ConstruirMision02
{
    private const string Escena = "Assets/Scenes/Niveles/02_ProblemasDeHardware.unity";
    private const string HojaMuebles = "Assets/Scenes/Nivel01_Empresa/Imagen de ChatGPT 9 oct 2026, 04_16_25 p.m-3.png";

    public static string Execute()
    {
        var sb = new StringBuilder();
        var escena = EditorSceneManager.OpenScene(Escena, OpenSceneMode.Single);

        // 1. Los NPC clave dejan de usar el diálogo genérico de nivel: los controla la misión.
        QuitarNivelDialogo("Gameplay/Martin", sb);
        QuitarNivelDialogo("IntegracionPersonajes/NPC_Marco", sb);

        // 2. El resto de personajes conserva su diálogo, pero con contexto del taller.
        ReconfigurarNivelDialogo("IntegracionPersonajes/NPC_Sofía", "Sofía",
            "Vengo de Contabilidad: tres equipos murieron con el corte de energía y uno huele a quemado. Marco te espera en el taller.",
            sb);
        ReconfigurarNivelDialogo("IntegracionPersonajes/NPC_Richard", "Richard",
            "El taller está en la Oficina 1, al fondo a la izquierda. Diagnostica la fuente antes de cambiar cualquier pieza.",
            sb);

        // 3. Props del taller. El equipo se clona del modelo del Día 1 antes de apagar el original.
        var taller = GameObject.Find("Gameplay/Nivel02");
        if (taller == null)
        {
            taller = new GameObject("Nivel02");
            taller.transform.SetParent(GameObject.Find("Gameplay").transform, false);
        }

        var equipo = CrearEquipo(taller.transform, sb);
        var estanteria = CrearEstanteria(taller.transform, sb);

        // 4. Los props heredados del Día 1 no pertenecen a este nivel: se desactivan (no se borran).
        Desactivar("Gameplay/Computadora_Incidente", sb);
        Desactivar("Gameplay/Cable_Alimentacion", sb);

        // 5. Controlador de la misión.
        var anfitrion = GameObject.Find("Gameplay/Mision02");
        if (anfitrion == null)
        {
            anfitrion = new GameObject("Mision02");
            anfitrion.transform.SetParent(GameObject.Find("Gameplay").transform, false);
        }

        var mision = anfitrion.GetComponent<Mision02ProblemasDeHardware>();
        if (mision == null) mision = anfitrion.AddComponent<Mision02ProblemasDeHardware>();

        var definicion = AssetDatabase.LoadAssetAtPath<MissionDefinition>("Assets/ScriptableObjects/Missions/Mision02.asset");
        var marco = BuscarNpc("IntegracionPersonajes/NPC_Marco");
        var martin = BuscarNpc("Gameplay/Martin");

        var so = new SerializedObject(mision);
        so.FindProperty("definicion").objectReferenceValue = definicion;
        so.FindProperty("marco").objectReferenceValue = marco;
        so.FindProperty("martin").objectReferenceValue = martin;
        so.FindProperty("equipo").objectReferenceValue = equipo != null ? equipo.GetComponent<BrokenComputer>() : null;
        so.FindProperty("estanteria").objectReferenceValue = estanteria != null ? estanteria.GetComponent<ObjetoExaminable>() : null;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);

        // 6. Informe.
        sb.AppendLine("== Guardado " + escena.name);
        sb.AppendLine("definicion=" + (definicion != null ? definicion.id + " / " + definicion.titulo + " / xp " + definicion.recompensaXp : "FALTA"));
        sb.AppendLine("marco=" + (marco != null ? marco.nombre : "FALTA"));
        sb.AppendLine("martin=" + (martin != null ? martin.nombre : "FALTA"));
        sb.AppendLine("equipo=" + (equipo != null ? equipo.transform.position.ToString("F2") : "FALTA"));
        sb.AppendLine("estanteria=" + (estanteria != null ? estanteria.transform.position.ToString("F2") : "FALTA"));
        foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None))
            sb.AppendLine("NPC " + npc.nombre + " " + npc.transform.position.ToString("F2") +
                " nivelDialogo=" + (npc.GetComponent<LevelNpcDialogue>() != null));

        return sb.ToString();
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
        go.SetActive(false);
        sb.AppendLine("desactivado (prop del Día 1): " + ruta);
    }

    private static NpcInteractable BuscarNpc(string ruta)
    {
        var go = GameObject.Find(ruta);
        return go != null ? go.GetComponent<NpcInteractable>() : null;
    }

    private static GameObject CrearEquipo(Transform padre, StringBuilder sb)
    {
        var existente = padre.Find("Equipo_Taller");
        if (existente != null) Object.DestroyImmediate(existente.gameObject);

        var original = GameObject.Find("Gameplay")?.transform.Find("Computadora_Incidente");
        if (original == null) { sb.AppendLine("FALTA Computadora_Incidente para clonar"); return null; }

        var copia = Object.Instantiate(original.gameObject);
        copia.name = "Equipo_Taller";
        copia.transform.SetParent(padre, false);
        copia.transform.position = new Vector3(-3.5f, 12.5f, 0f);
        copia.SetActive(true);

        var equipo = copia.GetComponent<BrokenComputer>();
        if (equipo != null)
        {
            equipo.Reiniciar();
            equipo.EstablecerTextoInteraccion("Revisar el equipo del taller");
        }

        // El equipo reportado se dibuja como banco de taller con la torre abierta y la placa a la vista.
        var render = copia.GetComponent<SpriteRenderer>();
        if (render != null) render.sprite = SpriteDeHoja("_31");
        copia.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        sb.AppendLine("equipo creado en " + copia.transform.position.ToString("F2") +
            " sprite=" + (render != null && render.sprite != null ? render.sprite.name : "FALTA"));
        return copia;
    }

    private static GameObject CrearEstanteria(Transform padre, StringBuilder sb)
    {
        var existente = padre.Find("Estanteria_Repuestos");
        if (existente != null) Object.DestroyImmediate(existente.gameObject);

        var go = new GameObject("Estanteria_Repuestos", typeof(SpriteRenderer), typeof(ObjetoExaminable));
        go.transform.SetParent(padre, false);
        go.transform.position = new Vector3(-4.5f, 14.5f, 0f);

        var render = go.GetComponent<SpriteRenderer>();
        render.sprite = SpriteDeHoja("_22");
        render.sortingOrder = 6;
        render.color = Color.white;
        go.transform.localScale = new Vector3(0.45f, 0.45f, 1f);

        var examinable = go.GetComponent<ObjetoExaminable>();
        examinable.Configurar("Estantería de repuestos",
            "Fuentes de alimentación, memorias y discos etiquetados por equipo. " +
            "Marco insiste en no cambiar piezas hasta tener el diagnóstico.",
            false, "Alex");
        EditorUtility.SetDirty(examinable);

        sb.AppendLine("estantería creada en " + go.transform.position.ToString("F2") +
            " sprite=" + (render.sprite != null ? render.sprite.name : "FALTA"));
        return go;
    }

    private static Sprite SpriteDeHoja(string sufijo)
    {
        return AssetDatabase.LoadAllAssetsAtPath(HojaMuebles).OfType<Sprite>()
            .FirstOrDefault(s => s.name.EndsWith(sufijo));
    }
}
