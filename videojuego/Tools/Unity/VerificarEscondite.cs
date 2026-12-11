using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Comprueba en las cuatro escenas que el escondite existe, que sus props no se solapan
/// con los muros ni bloquean la entrada, y deja abierta la escena 02.
/// </summary>
public static class VerificarEscondite
{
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

        foreach (var ruta in Escenas)
        {
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            var raiz = GameObject.Find("Gameplay/Escondite_Saboteador");
            sb.AppendLine("== " + escena.name + "  escondite=" + (raiz != null));
            if (raiz == null) continue;

            foreach (var tr in raiz.GetComponentsInChildren<Transform>(true))
            {
                var sr = tr.GetComponent<SpriteRenderer>();
                var examinable = tr.GetComponent<ObjetoExaminable>();
                sb.AppendLine("   " + tr.name + " pos=" + tr.position.ToString("F2") +
                    (sr != null ? " sprite=" + (sr.sprite != null ? sr.sprite.name : "-") + " orden=" + sr.sortingOrder : "") +
                    (examinable != null ? " interactivo=\"" + examinable.TextoInteraccion + "\" radio=" + examinable.RadioInteraccion : ""));
            }

            sb.AppendLine("   acceso=" + (raiz.GetComponent<AccesoEscondite>() != null) +
                "  efecto=" + (raiz.GetComponentInChildren<EfectoSabotaje>() != null));

            if (escena.name == "02_ProblemasDeHardware")
            {
                // La entrada y el interior de la sala deben quedar libres de colisiones.
                var puntos = new[]
                {
                    new Vector2(22.5f, 13.5f), new Vector2(23.5f, 13.5f), new Vector2(24.5f, 13.5f),
                    new Vector2(25.5f, 13.5f), new Vector2(26.5f, 14.2f)
                };

                foreach (var punto in puntos)
                {
                    var choques = new List<Collider2D>();
                    Physics2D.OverlapPoint(punto, new ContactFilter2D { useTriggers = true }, choques);
                    var nombres = choques.Where(c => c != null).Select(c => c.name + "(" + c.GetType().Name + ")");
                    sb.AppendLine("   colisión en " + punto + " -> " + (nombres.Any() ? string.Join(", ", nombres) : "libre"));
                }
            }
        }

        // Se devuelve la escena de trabajo del proyecto.
        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);
        sb.AppendLine("escena final abierta: 02_ProblemasDeHardware");
        return sb.ToString();
    }
}
