using System;
using UnityEngine;

/// <summary>
/// Interfaz de juego ligera para diálogos, objetivos y avisos de los niveles.
/// No depende de prefabs ni de paquetes de UI, por lo que puede crearse desde
/// GameBootstrap en cualquier escena jugable.
/// </summary>
public sealed class GameUI : MonoBehaviour
{
    public static GameUI Instancia { get; private set; }

    private string hablante;
    private string dialogo;
    private string tituloObjetivo;
    private string objetivo;
    private string aviso;
    private string toast;
    private string bannerTitulo;
    private string bannerDetalle;
    private Action alCerrarBanner;
    private float avisoHasta;
    private float toastHasta;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(this);
            return;
        }
        Instancia = this;
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    public void MostrarDialogo(string nombre, string texto)
    {
        hablante = nombre ?? string.Empty;
        dialogo = texto ?? string.Empty;
    }

    public void OcultarDialogo()
    {
        hablante = null;
        dialogo = null;
    }

    public void MostrarObjetivo(string titulo, string texto)
    {
        tituloObjetivo = titulo ?? string.Empty;
        objetivo = texto ?? string.Empty;
    }

    public void OcultarObjetivo()
    {
        tituloObjetivo = null;
        objetivo = null;
    }

    public void MostrarAviso(string texto, Color _)
    {
        aviso = texto ?? string.Empty;
        avisoHasta = Time.unscaledTime + 3.5f;
    }

    public void MostrarToast(string texto)
    {
        toast = texto ?? string.Empty;
        toastHasta = Time.unscaledTime + 2.5f;
    }

    public void ActualizarHud(int _, int __, int ___)
    {
        // El progreso ya se guarda en ProgressService. Este método mantiene la
        // API de los niveles y deja la presentación centralizada en esta clase.
    }

    public void MostrarBanner(string titulo, string detalle, Action alCerrar)
    {
        bannerTitulo = titulo ?? string.Empty;
        bannerDetalle = detalle ?? string.Empty;
        alCerrarBanner = alCerrar;
    }

    void OnGUI()
    {
        var previousColor = GUI.color;
        if (!string.IsNullOrEmpty(tituloObjetivo))
            DibujarCaja(new Rect(24, 24, 460, 94), tituloObjetivo, objetivo);

        if (!string.IsNullOrEmpty(dialogo))
            DibujarCaja(new Rect(24, Screen.height - 170, Screen.width - 48, 146), hablante, dialogo + "\n\n[E, Espacio o clic para continuar]");

        if (Time.unscaledTime < avisoHasta)
            DibujarCaja(new Rect((Screen.width - 620) * 0.5f, 50, 620, 72), "Aviso", aviso);

        if (Time.unscaledTime < toastHasta)
            DibujarCaja(new Rect((Screen.width - 500) * 0.5f, Screen.height - 255, 500, 54), string.Empty, toast);

        if (!string.IsNullOrEmpty(bannerTitulo))
        {
            var area = new Rect((Screen.width - 560) * 0.5f, (Screen.height - 230) * 0.5f, 560, 230);
            GUI.Box(area, string.Empty);
            GUI.Label(new Rect(area.x + 24, area.y + 28, area.width - 48, 42), bannerTitulo, TituloStyle());
            GUI.Label(new Rect(area.x + 24, area.y + 86, area.width - 48, 66), bannerDetalle, TextoStyle());
            if (GUI.Button(new Rect(area.x + 180, area.y + 170, 200, 34), "Continuar"))
            {
                var callback = alCerrarBanner;
                bannerTitulo = null;
                bannerDetalle = null;
                alCerrarBanner = null;
                callback?.Invoke();
            }
        }
        GUI.color = previousColor;
    }

    private static void DibujarCaja(Rect area, string titulo, string texto)
    {
        GUI.Box(area, string.Empty);
        if (!string.IsNullOrEmpty(titulo))
            GUI.Label(new Rect(area.x + 14, area.y + 10, area.width - 28, 28), titulo, TituloStyle());
        GUI.Label(new Rect(area.x + 14, area.y + 40, area.width - 28, area.height - 50), texto, TextoStyle());
    }

    private static GUIStyle TituloStyle() => new GUIStyle(GUI.skin.label)
    {
        fontSize = 18,
        fontStyle = FontStyle.Bold,
        wordWrap = true,
        normal = { textColor = Color.white }
    };

    private static GUIStyle TextoStyle() => new GUIStyle(GUI.skin.label)
    {
        fontSize = 15,
        wordWrap = true,
        normal = { textColor = Color.white }
    };
}
