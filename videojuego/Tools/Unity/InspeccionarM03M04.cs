using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Inspecciona las escenas 03 y 04: NPCs, props interactivos y servicios.</summary>
public static class InspeccionarM03M04
{
    public static string Execute()
    {
        var sb = new StringBuilder();

        foreach (var escena in new[]
                 {
                     "Assets/Scenes/Niveles/03_SinConexion.unity",
                     "Assets/Scenes/Niveles/04_CodigoRojo.unity"
                 })
        {
            var s = EditorSceneManager.OpenScene(escena, OpenSceneMode.Single);
            sb.AppendLine("=== " + s.name + " ===");

            var interesantes = new List<string>
            {
                "NpcInteractable", "ObjetoExaminable", "BrokenComputer", "MissionWorkstation",
                "PowerCable", "TecladoSofia", "SecretRoomDoor", "EfectoSabotaje",
                "MissionService", "GameUI", "DialogueRunner", "ProgressService", "TicketService",
                "InventoryService", "TransicionArea", "GameBootstrap", "CharacterLevelIntegrator"
            };

            var roots = s.GetRootGameObjects();
            var lineas = new List<string>();

            foreach (var raiz in roots)
            {
                foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                {
                    var comps = t.GetComponents<Component>();
                    var nombres = new List<string>();
                    foreach (var c in comps)
                    {
                        if (c == null) { nombres.Add("MISSING"); continue; }
                        var n = c.GetType().Name;
                        if (interesantes.Contains(n)) nombres.Add(n);
                        else if (n == "LevelNpcDialogue") nombres.Add("LevelNpcDialogue");
                    }
                    if (nombres.Count == 0) continue;

                    lineas.Add(Ruta(t) + " [" + (t.gameObject.activeSelf ? "on" : "off") + "] " +
                               string.Join(",", nombres) + " @ " + t.position.ToString("F2"));

                    var npcDialogue = t.GetComponent("LevelNpcDialogue");
                    if (npcDialogue != null)
                    {
                        lineas.Add("    LND nombre=" + Campo(npcDialogue, "nombre") +
                                   " misionId=" + Campo(npcDialogue, "misionId") +
                                   " inicia=" + Campo(npcDialogue, "iniciaMision") +
                                   " completa=" + Campo(npcDialogue, "completaMision") +
                                   " siguiente=" + Campo(npcDialogue, "escenaSiguiente"));
                    }

                    var exam = t.GetComponent("ObjetoExaminable");
                    if (exam != null)
                        lineas.Add("    EXAM nombreObjeto=" + Campo(exam, "nombreObjeto") +
                                   " / " + Campo(exam, "textoInteraccion"));

                    var est = t.GetComponent("MissionWorkstation");
                    if (est != null)
                        lineas.Add("    STATION mision=" + Campo(est, "misionId") +
                                   " equipo=" + Campo(est, "nombreEquipo"));
                }
            }

            sb.AppendLine("objetos=" + lineas.Count);
            foreach (var l in lineas) sb.AppendLine(l);
            sb.AppendLine();
        }

        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);
        sb.AppendLine("escena restaurada: 02_ProblemasDeHardware");
        return sb.ToString();
    }

    private static string Ruta(Transform t)
    {
        var pila = new Stack<string>();
        var actual = t;
        while (actual != null)
        {
            pila.Push(actual.name);
            actual = actual.parent;
        }
        return string.Join("/", pila);
    }

    private static string Campo(object o, string nombre)
    {
        var campo = o.GetType().GetField(nombre, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (campo == null) return "?";
        var valor = campo.GetValue(o);
        return valor == null ? "null" : valor.ToString();
    }
}
