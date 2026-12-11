using System.Text;
using UnityEngine;

/// <summary>Comprueba que los siete clips de audio del juego se cargan desde Resources.</summary>
public static class ComprobarClipsAudio
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        string[] rutas =
        {
            "Audio/Musica/Menu", "Audio/Musica/Oficina", "Audio/Musica/Redes",
            "Audio/Sfx/Paso", "Audio/Sfx/Interacto", "Audio/Sfx/Exito", "Audio/Sfx/Error"
        };

        foreach (var ruta in rutas)
        {
            var clip = Resources.Load<AudioClip>(ruta);
            sb.AppendLine(ruta + " = " + (clip != null ? clip.name + " (" + clip.length.ToString("0.0") + "s)" : "FALTA"));
        }

        return sb.ToString();
    }
}
