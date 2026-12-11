using System.Text;
using UnityEngine;

public static class InspeccionarEquipo02
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var equipo = GameObject.Find("Gameplay/Nivel02/Equipo_Taller");
        if (equipo == null) return "no se encontró Gameplay/Nivel02/Equipo_Taller";

        sb.AppendLine("activo=" + equipo.activeInHierarchy + " pos=" + equipo.transform.position.ToString("F2") +
            " escala=" + equipo.transform.localScale.ToString("F3"));
        foreach (var c in equipo.GetComponents<Component>())
            sb.AppendLine("  comp " + c.GetType().Name);

        var sr = equipo.GetComponent<SpriteRenderer>();
        if (sr != null)
            sb.AppendLine("  sprite=" + (sr.sprite != null ? sr.sprite.name : "null") +
                " enabled=" + sr.enabled + " orden=" + sr.sortingOrder + " capa=" + sr.sortingLayerName +
                " color=" + sr.color);

        foreach (Transform hijo in equipo.transform)
        {
            var hsr = hijo.GetComponent<SpriteRenderer>();
            sb.AppendLine("  hijo " + hijo.name + " local=" + hijo.localPosition.ToString("F2") +
                " activo=" + hijo.gameObject.activeSelf +
                " sprite=" + (hsr != null && hsr.sprite != null ? hsr.sprite.name : "null") +
                " orden=" + (hsr != null ? hsr.sortingOrder : -999) +
                " color=" + (hsr != null ? hsr.color.ToString() : "-"));
        }

        // Comparar con el original del Día 1 y con el de la escena 01.
        var original = GameObject.Find("Gameplay")?.transform.Find("Computadora_Incidente");
        if (original != null)
        {
            var osr = original.GetComponent<SpriteRenderer>();
            sb.AppendLine("original local activo=" + original.gameObject.activeSelf + " orden=" + (osr != null ? osr.sortingOrder : -999));
        }

        return sb.ToString();
    }
}
