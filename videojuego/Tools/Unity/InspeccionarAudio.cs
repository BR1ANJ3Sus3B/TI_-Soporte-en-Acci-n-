using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// <summary>Inspección de solo lectura del AudioManager durante la verificación en Play Mode.</summary>
public static class InspeccionarAudio
{
    public static string Execute()
    {
        var sb = new StringBuilder();
        sb.AppendLine("escena=" + SceneManager.GetActiveScene().name);
        sb.AppendLine("enPlayMode=" + Application.isPlaying);

        var am = Object.FindObjectOfType<AudioManager>();
        if (am == null)
        {
            sb.AppendLine("AudioManager=NO ENCONTRADO");
            return sb.ToString();
        }

        sb.AppendLine("AudioManager=" + am.gameObject.name + " (dontDestroy=" + am.gameObject.scene.name + ")");
        sb.AppendLine("VolumenMusica=" + AudioManager.VolumenMusica.ToString("0.00"));
        sb.AppendLine("VolumenSonido=" + AudioManager.VolumenSonido.ToString("0.00"));

        var t = typeof(AudioManager);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;

        var tema = t.GetField("temaActual", flags)?.GetValue(am) as AudioClip;
        var actual = t.GetField("musicaActual", flags)?.GetValue(am) as AudioSource;

        sb.AppendLine("tema=" + (tema != null ? tema.name : "null"));
        sb.AppendLine("musicaSuena=" + (actual != null && actual.isPlaying));
        sb.AppendLine("musicaVolumen=" + (actual != null ? actual.volume.ToString("0.00") : "-"));
        sb.AppendLine("musicaLoop=" + (actual != null && actual.loop));
        sb.AppendLine("musicaTiempo=" + (actual != null ? actual.time.ToString("0.0") : "-"));

        var efectos = t.GetField("fuenteEfectos", flags)?.GetValue(am) as AudioSource;
        AudioManager.Paso();
        sb.AppendLine("pasoSuena=" + (efectos != null && efectos.isPlaying));

        return sb.ToString();
    }
}
