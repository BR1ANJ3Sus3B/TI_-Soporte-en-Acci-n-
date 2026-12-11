using System.Text;
using UnityEngine;

/// <summary>Cierra el panel de pausa y restaura el volumen de música tras la prueba.</summary>
public static class CerrarPruebaAudio
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var ui = Object.FindObjectOfType<GameUI>();
        ui?.CerrarPaneles();
        sb.AppendLine("panelVisible=" + (ui != null && ui.PanelVisible));

        if (Mathf.Abs(AudioManager.VolumenMusica - 0.45f) > 0.001f)
            AudioManager.CambiarMusica(0.45f - AudioManager.VolumenMusica);

        sb.AppendLine("volumenMusica=" + AudioManager.VolumenMusica.ToString("0.00"));
        sb.AppendLine("volumenSonido=" + AudioManager.VolumenSonido.ToString("0.00"));

        return sb.ToString();
    }
}
