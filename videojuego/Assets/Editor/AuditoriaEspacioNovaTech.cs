using System;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class AuditoriaEspacioNovaTech
{
    [MenuItem("NovaTech/Diagnóstico/Auditar mobiliario y accesos")]
    private static void InformeMenu() => Execute();

    public static string Execute()
    {
        var informe = new StringBuilder();
        for (int nivel = 0; nivel < CampanaNovaTech.Total; nivel++)
        {
            string nombre = CampanaNovaTech.Escena(nivel);
            var escena = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Niveles/" + nombre + ".unity");
            try
            {
                var objetos = escena.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                informe.AppendLine(nombre);
                var solidos = objetos.FirstOrDefault(t => t.name == "Tilemap_Solidos")?.GetComponent<Tilemap>();
                var suelo = objetos.FirstOrDefault(t => t.name == "Tilemap_Floor")?.GetComponent<Tilemap>();
                foreach (var t in objetos)
                {
                    var mapa = t.GetComponent<Tilemap>();
                    if (mapa != null)
                    {
                        if (nivel > 0 && mapa.name != "Tilemap_Decoracion" && mapa.name != "Tilemap_Solidos" && mapa.name != "Mobiliario") continue;
                        var datos = new System.Collections.Generic.List<Vector3Int>();
                        foreach (var c in mapa.cellBounds.allPositionsWithin) if (mapa.HasTile(c)) datos.Add(c);
                        informe.AppendLine($"  {t.name}: {datos.Count}, collider={t.GetComponent<TilemapCollider2D>() != null}");
                        if (t.name == "Tilemap_Decoracion" || t.name == "Mobiliario")
                            foreach (var grupo in datos.GroupBy(c => mapa.GetSprite(c) != null ? mapa.GetSprite(c).name : "sin sprite"))
                            {
                                var faltan = grupo.Where(c => solidos == null || !solidos.HasTile(solidos.WorldToCell(mapa.GetCellCenterWorld(c)))).ToArray();
                                if (nivel == 0) informe.AppendLine($"    {grupo.Key} total={grupo.Count()} sin sólido={faltan.Length} muestra={string.Join(",", faltan.Take(5))}");
                            }
                    }
                    else if (t.GetComponent<SpriteRenderer>() != null || t.GetComponent<InteractableBase>() != null)
                    {
                        var s = t.GetComponent<SpriteRenderer>();
                        var c = t.GetComponent<Collider2D>();
                        var inter = t.GetComponent<InteractableBase>();
                        if (inter == null && (s == null || s.sprite == null)) continue;
                        var celda = suelo != null ? suelo.WorldToCell(t.position) : Vector3Int.zero;
                        string sprite = s != null && s.sprite != null ? s.sprite.name + " " + s.bounds.size.ToString("F2") : "-";
                        string colision = c != null ? c.GetType().Name + (c.isTrigger ? " trigger" : " sólido") : "-";
                        informe.AppendLine($"  {t.name} {t.position:F2} celda={celda} sprite={sprite} colisión={colision} interacción={inter?.GetType().Name}");
                    }
                }
            }
            finally { EditorSceneManager.ClosePreviewScene(escena); }
        }
        Debug.Log(informe.ToString());
        return informe.ToString();
    }
}
