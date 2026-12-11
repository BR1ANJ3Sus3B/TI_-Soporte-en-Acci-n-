using System.IO;
using System.Text;
using UnityEngine;

public static class EstadoGuardado
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var datos = SaveService.Cargar();
        sb.AppendLine("ruta=" + SaveService.Ruta);
        sb.AppendLine("existe=" + File.Exists(SaveService.Ruta));
        sb.AppendLine("xp=" + datos.xp + " reputacion=" + datos.reputacion +
            " misionActiva='" + datos.misionActiva + "'");
        sb.AppendLine("completadas=" + string.Join(",", datos.misionesCompletadas));
        sb.AppendLine("objetivos=" + string.Join(",", datos.objetivos));
        sb.AppendLine("tickets=" + datos.tickets.Count + " inventario=" + datos.inventario.Count);

        // La comprobacion automatica de anclajes inicio M02 sobre la partida del
        // jugador; se devuelve a cero para que el Nivel 2 arranque limpio.
        if (datos.misionActiva == "M02")
        {
            datos.misionActiva = "";
            SaveService.Guardar(datos);
            sb.AppendLine("misionActiva reiniciada");
        }

        return sb.ToString();
    }
}
