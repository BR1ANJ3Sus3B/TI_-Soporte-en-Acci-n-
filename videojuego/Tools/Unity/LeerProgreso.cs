using System.Text;
using UnityEngine;

/// <summary>Muestra el progreso guardado (solo lectura).</summary>
public static class LeerProgreso
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var datos = SaveService.Cargar();
        if (datos == null) return "sin datos";

        sb.AppendLine("ruta=" + SaveService.Ruta);
        sb.AppendLine("misionesCompletadas=[" + string.Join(", ", datos.misionesCompletadas) + "]");
        sb.AppendLine("misionActiva=" + datos.misionActiva);
        sb.AppendLine("xp=" + datos.xp + " reputacion=" + datos.reputacion);
        sb.AppendLine("insignias=[" + string.Join(", ", datos.insignias) + "]");
        sb.AppendLine("objetivos=[" + string.Join(", ", datos.objetivos) + "]");
        sb.AppendLine("tickets=" + (datos.tickets != null ? datos.tickets.Count : 0));
        sb.AppendLine("inventario=" + (datos.inventario != null ? datos.inventario.Count : 0));
        return sb.ToString();
    }
}
