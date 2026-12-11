using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class ColisionesMobiliarioNovaTech
{
    private static readonly HashSet<string> Equipos = new HashSet<string>
    {
        "Computadora_Incidente", "Equipo_Taller", "Estanteria_Repuestos", "Switch_Red", "Terminal_Red",
        "Panel_Parches", "Servidor_Critico", "Consola_Respaldo", "Armario_Respaldo", "Escritorio_Sabotaje"
    };

    [MenuItem("NovaTech/Escenario/Aplicar bases físicas a equipos")]
    private static void Menu() => Execute();

    public static string Execute()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Sal de Play Mode antes de modificar las escenas de misión.");
        var informe = new List<string>();
        for (int i = 0; i < CampanaNovaTech.Total; i++)
        {
            string nivel = CampanaNovaTech.Escena(i);
            string ruta = "Assets/Scenes/Niveles/" + nivel + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) == null) throw new InvalidOperationException("Escena no encontrada: " + ruta);
            var escena = SceneManager.GetSceneByPath(ruta);
            bool abierta = escena.IsValid() && escena.isLoaded;
            if (!abierta) escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Additive);
            if (escena.isDirty) throw new InvalidOperationException("La escena tiene cambios pendientes: " + ruta);
            try
            {
                var objetos = escena.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                var solidos = objetos.First(t => t.name == "Tilemap_Solidos").GetComponent<Tilemap>();
                var puertas = objetos.First(t => t.name == "Tilemap_Doors").GetComponent<Tilemap>();
                int nuevos = 0;
                foreach (var t in objetos)
                {
                    if (!Equipos.Contains(t.name) || t.GetComponents<Collider2D>().Any(c => c.enabled && !c.isTrigger)) continue;
                    var render = t.GetComponent<SpriteRenderer>();
                    if (render == null || render.sprite == null) continue;
                    var b = render.sprite.bounds;
                    bool estrecho = t.name == "Estanteria_Repuestos" || t.name == "Panel_Parches" || t.name == "Armario_Respaldo";
                    var centro = new Vector2(b.center.x, Mathf.Lerp(b.min.y, b.max.y, estrecho ? .23f : .30f));
                    var tamano = new Vector2(b.size.x * (estrecho ? .74f : .69f), b.size.y * (estrecho ? .26f : .30f));
                    var baseMundo = t.TransformPoint(centro);
                    if (puertas.HasTile(puertas.WorldToCell(baseMundo)) || solidos.WorldToCell(baseMundo) == new Vector3Int(23, 13, 0))
                        throw new InvalidOperationException("La base física de " + t.name + " obstruiría el acceso en " + nivel);
                    var box = t.gameObject.AddComponent<BoxCollider2D>();
                    box.size = tamano;
                    box.offset = centro;
                    box.isTrigger = false;
                    nuevos++;
                }
                if (nuevos > 0)
                {
                    EditorSceneManager.MarkSceneDirty(escena);
                    if (!EditorSceneManager.SaveScene(escena)) throw new InvalidOperationException("No se guardó " + ruta);
                }
                informe.Add(nivel + ": " + nuevos + " bases nuevas; puertas y Tilemap_Solidos sin cambios");
            }
            finally { if (!abierta) EditorSceneManager.CloseScene(escena, true); }
        }
        string salida = string.Join("\n", informe);
        Debug.Log(salida);
        return salida;
    }
}
