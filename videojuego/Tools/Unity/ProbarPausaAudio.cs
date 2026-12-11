using System.Reflection;
using System.Text;
using UnityEngine;

/// <summary>Abre el panel de pausa para comprobar la atenuación y el control de volumen.</summary>
public static class ProbarPausaAudio
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var ui = Object.FindObjectOfType<GameUI>();
        if (ui == null) return "GameUI no encontrado";

        ui.AbrirPausa();
        sb.AppendLine("pausaAbierta=" + ui.PanelVisible);

        // Prueba del ajuste de volumen desde la API del panel de pausa.
        float antes = AudioManager.VolumenMusica;
        AudioManager.CambiarMusica(-0.1f);
        sb.AppendLine("musicaAntes=" + antes.ToString("0.00") + " musicaDespues=" + AudioManager.VolumenMusica.ToString("0.00"));

        return sb.ToString();
    }
}
