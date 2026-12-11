using System.Reflection;
using System.Text;
using UnityEngine;

/// <summary>Comprueba el estado de atenuación de la música y de la interfaz durante Play Mode.</summary>
public static class InspeccionarDucking
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        var am = Object.FindObjectOfType<AudioManager>();
        var ui = Object.FindObjectOfType<GameUI>();

        sb.AppendLine("GameUI=" + (ui != null));
        if (ui != null)
        {
            sb.AppendLine("bannerVisible=" + ui.BannerVisible);
            sb.AppendLine("decisionVisible=" + ui.DecisionVisible);
            sb.AppendLine("panelVisible=" + ui.PanelVisible);
        }

        if (am != null)
        {
            var campo = typeof(AudioManager).GetField("atenuarFondo", BindingFlags.Instance | BindingFlags.NonPublic);
            sb.AppendLine("atenuarFondo=" + campo?.GetValue(am));
        }

        var dialogo = Object.FindObjectOfType<DialogueRunner>();
        sb.AppendLine("dialogoActivo=" + (dialogo != null && dialogo.Activo));

        return sb.ToString();
    }
}
