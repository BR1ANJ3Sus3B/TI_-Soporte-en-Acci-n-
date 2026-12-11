using System.Text;
using UnityEngine;

public static class VerificarAnclasMisiones
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        sb.AppendLine("PlayMode=" + Application.isPlaying);

        var misiones = Object.FindFirstObjectByType<MissionService>();
        sb.AppendLine("MissionService=" + (misiones != null));

        NpcInteractable marco = null;
        foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None))
        {
            sb.AppendLine("NPC " + npc.gameObject.name + " pos=" + npc.transform.position.ToString("F2") +
                " nombre=" + npc.nombre);
            if (npc.nombre == "Marco") marco = npc;
        }

        if (marco != null)
        {
            sb.AppendLine("Interactuando con Marco...");
            marco.Interactuar();
            foreach (var ws in Object.FindObjectsByType<MissionWorkstation>(FindObjectsSortMode.None))
                sb.AppendLine("  workstation " + ws.name + " pos=" + ws.transform.position.ToString("F2"));
        }

        // Comprobacion directa de los anclajes de las otras dos misiones.
        MissionWorkstation.CrearSiNoExiste("M03", MissionWorkstation.AnclaDe("M03", Vector3.zero));
        MissionWorkstation.CrearSiNoExiste("M04", MissionWorkstation.AnclaDe("M04", Vector3.zero));

        foreach (var ws in Object.FindObjectsByType<MissionWorkstation>(FindObjectsSortMode.None))
        {
            var hit = Physics2D.OverlapBox(ws.transform.position, new Vector2(0.9f, 0.7f), 0f);
            sb.AppendLine("  " + ws.name + " pos=" + ws.transform.position.ToString("F2") +
                " solape=" + (hit == null ? "ninguno" : hit.gameObject.name + " (" + hit.GetType().Name + ")") +
                " radio=" + ws.RadioInteraccion);
        }

        return sb.ToString();
    }
}
