using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ConstruirPropsNivel01
{
    public static void Execute()
    {
        var escena = SceneManager.GetActiveScene();
        var sb = new StringBuilder();
        sb.AppendLine("[Props] Escena: " + escena.path);
        if (escena.path != "Assets/Scenes/Niveles/01_ElPrimerDia.unity")
        {
            Debug.LogError("[Props] Escena inesperada: " + escena.path);
            return;
        }

        Physics2D.SyncTransforms();

        var gameplay = BuscarRaiz(escena, "Gameplay");
        if (gameplay == null) { Debug.LogError("[Props] No hay Gameplay"); return; }

        var cable = Object.FindFirstObjectByType<PowerCable>(FindObjectsInactive.Include);
        var cableRender = cable != null ? cable.GetComponent<SpriteRenderer>() : null;
        if (cableRender != null)
            sb.AppendLine("[Props] Cable sortingLayer=" + cableRender.sortingLayerName +
                " order=" + cableRender.sortingOrder + " scale=" + cable.transform.localScale);

        // ---------------------------------------------------------- Teclado
        Transform teclado = BuscarHijo(gameplay.transform, "Teclado_Sofia");
        if (teclado == null)
        {
            var pos = ElegirLibre(new[]
            {
                new Vector2(-4.2f, -4.5f), new Vector2(-4.5f, -5.5f), new Vector2(-4.0f, -6.0f),
                new Vector2(-5.0f, -5.0f), new Vector2(-3.8f, -4.2f), new Vector2(-6.5f, -6.2f)
            }, sb, "Teclado_Sofia");

            var go = new GameObject("Teclado_Sofia");
            go.transform.SetParent(gameplay.transform, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            if (cableRender != null)
            {
                sr.sortingLayerName = cableRender.sortingLayerName;
                sr.sortingOrder = cableRender.sortingOrder;
            }
            go.AddComponent<TecladoSofia>();
            teclado = go.transform;
            sb.AppendLine("[Props] Teclado_Sofia creado en " + pos);
        }
        else sb.AppendLine("[Props] Teclado_Sofia ya existia en " + teclado.position);

        // -------------------------------------------------------- Mostrador
        Transform mostrador = BuscarHijo(gameplay.transform, "Mostrador_Recepcion");
        if (mostrador == null)
        {
            var pos = ElegirLibre(new[]
            {
                new Vector2(0.8f, -5.2f), new Vector2(0f, -5.2f), new Vector2(0.5f, -6.4f),
                new Vector2(-0.6f, -4.2f), new Vector2(0.5f, -3.0f), new Vector2(0.2f, -7.2f)
            }, sb, "Mostrador_Recepcion");

            var go = new GameObject("Mostrador_Recepcion");
            go.transform.SetParent(gameplay.transform, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingLayerName = cableRender != null ? cableRender.sortingLayerName : "Default";
            sr.sortingOrder = (cableRender != null ? cableRender.sortingOrder : 0) + 1;
            var examinable = go.AddComponent<ObjetoExaminable>();
            examinable.Configurar("Mostrador de recepcion",
                "El mostrador de recepcion de NovaTech Solutions. Aqui se registran las visitas y " +
                "llegan los reportes de soporte de todo el edificio.", true, "Alex");
            mostrador = go.transform;
            sb.AppendLine("[Props] Mostrador_Recepcion creado en " + pos);
        }
        else sb.AppendLine("[Props] Mostrador_Recepcion ya existia en " + mostrador.position);

        // ------------------------------------------------------------- NPCs
        var sofia = (NpcInteractable)null;
        LevelNpcDialogue marco = null;
        LevelNpcDialogue richard = null;

        foreach (var dialogo in Object.FindObjectsByType<LevelNpcDialogue>(FindObjectsInactive.Include))
        {
            var p = dialogo.transform.position;
            if (p.y < 0f) { Object.DestroyImmediate(dialogo, true); sb.AppendLine("[Props] LevelNpcDialogue quitado de " + p); }
            else if (p.x < 0f) marco = dialogo;
            else richard = dialogo;
        }

        foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsInactive.Include))
        {
            var p = npc.transform.position;
            if (p.y < 0f && p.x < -5f) sofia = npc;
        }

        if (marco != null)
        {
            marco.Configurar("Marco",
                "Soy Marco, del taller de reparacion. Cuando el equipo reporta olor a quemado, " +
                "primero se desenergiza y despues se diagnostica. Nunca al reves.", "", false, false, "");
            sb.AppendLine("[Props] Marco reconfigurado como NPC ambiental");
        }
        if (richard != null)
        {
            richard.Configurar("Richard",
                "Richard, administrador de redes. Si el equipo enciende pero no hay Internet, " +
                "empieza por el cable y sigue el camino hasta el router.", "", false, false, "");
            sb.AppendLine("[Props] Richard reconfigurado como NPC ambiental");
        }
        if (sofia == null) sb.AppendLine("[Props] AVISO: no se encontro NpcInteractable de Sofia");
        else sb.AppendLine("[Props] Sofia = " + sofia.nombre + " en " + sofia.transform.position);

        // -------------------------------------------------------- Bootstrap
        var bootstrap = Object.FindFirstObjectByType<GameBootstrap>(FindObjectsInactive.Include);
        if (bootstrap == null) { Debug.LogError("[Props] No hay GameBootstrap"); return; }

        var so = new SerializedObject(bootstrap);
        Asignar(so, "sofia", sofia);
        Asignar(so, "teclado", teclado != null ? teclado.GetComponent<TecladoSofia>() : null);
        Asignar(so, "recepcion", mostrador != null ? mostrador.GetComponent<ObjetoExaminable>() : null);
        so.ApplyModifiedPropertiesWithoutUndo();
        sb.AppendLine("[Props] Bootstrap cableado: sofia=" + (sofia != null) +
            " teclado=" + (teclado != null) + " recepcion=" + (mostrador != null));

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        sb.AppendLine("[Props] Escena guardada");

        Debug.Log(sb.ToString());
    }

    private static void Asignar(SerializedObject so, string campo, Object valor)
    {
        var prop = so.FindProperty(campo);
        if (prop == null) { Debug.LogWarning("[Props] Campo no encontrado: " + campo); return; }
        prop.objectReferenceValue = valor;
    }

    private static Transform BuscarRaiz(Scene escena, string nombre)
    {
        foreach (var raiz in escena.GetRootGameObjects())
            if (raiz.name == nombre) return raiz.transform;
        return null;
    }

    private static Transform BuscarHijo(Transform padre, string nombre)
    {
        foreach (Transform hijo in padre)
            if (hijo.name == nombre) return hijo;
        return null;
    }

    private static Vector2 ElegirLibre(Vector2[] candidatos, StringBuilder sb, string etiqueta)
    {
        foreach (var c in candidatos)
        {
            var golpes = Physics2D.OverlapCircleAll(c, 0.34f);
            int solidos = 0;
            foreach (var g in golpes)
            {
                if (g == null) continue;
                if (g.GetComponentInParent<PlayerMovement>() != null) continue;
                solidos++;
            }
            sb.AppendLine("[Props] " + etiqueta + " candidato " + c + " colisiones=" + solidos);
            if (solidos == 0) return c;
        }
        sb.AppendLine("[Props] " + etiqueta + ": ningun candidato libre, se usa el primero");
        return candidatos[0];
    }
}
