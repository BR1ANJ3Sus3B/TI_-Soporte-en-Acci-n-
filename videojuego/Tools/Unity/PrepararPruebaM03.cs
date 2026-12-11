using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

/// <summary>
/// Prepara un guardado temporal con la misión 03 pendiente para poder probarla,
/// y lo restaura al terminar. Siempre conserva una copia del guardado real.
/// </summary>
public static class PrepararPruebaM03
{
    private static string RutaReal => SaveService.Ruta;
    private static string RutaCopia => SaveService.Ruta + ".copia_real";

    public static string Execute()
    {
        var sb = new StringBuilder();

        if (File.Exists(RutaReal) && !File.Exists(RutaCopia))
            File.Copy(RutaReal, RutaCopia, true);

        var datos = SaveService.Cargar();
        if (datos == null) return "sin datos";

        datos.misionesCompletadas.RemoveAll(m => m == "M03");
        datos.insignias.RemoveAll(i => i == "mision_03");
        datos.objetivos.RemoveAll(o => o.StartsWith("M03"));
        datos.tickets.RemoveAll(t => t.id == "TKT-3001");
        datos.misionActiva = "";
        if (datos.xp >= 125) datos.xp -= 125;

        SaveService.Guardar(datos);

        sb.AppendLine("copia real=" + RutaCopia + " existe=" + File.Exists(RutaCopia));
        sb.AppendLine("misiones=" + string.Join(",", datos.misionesCompletadas));
        sb.AppendLine("insignias=" + string.Join(",", datos.insignias));
        sb.AppendLine("objetivos=" + string.Join(",", datos.objetivos));
        sb.AppendLine("xp=" + datos.xp);
        return sb.ToString();
    }

    public static string Restaurar()
    {
        if (!File.Exists(RutaCopia)) return "no hay copia real";
        File.Copy(RutaCopia, RutaReal, true);
        File.Delete(RutaCopia);

        var datos = SaveService.Cargar();
        return "guardado real restaurado: misiones=" + string.Join(",", datos.misionesCompletadas) +
               " xp=" + datos.xp;
    }
}
