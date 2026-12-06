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
    private string pregunta;
    private string[] opciones;
    private Action<int> alElegir;
    private float avisoHasta;
    private float toastHasta;
    private GUIStyle tituloEstilo, textoEstilo, detalleEstilo, botonEstilo;
    private static readonly Color Fondo = new Color(0.015f, 0.035f, 0.075f, 0.97f);
    private static readonly Color Cian = new Color(0.29f, 0.90f, 1f, 1f);
    private static readonly Color TextoClaro = new Color(0.88f, 0.96f, 1f, 1f);
    public bool BannerVisible => !string.IsNullOrEmpty(bannerTitulo);
    public bool DecisionVisible => alElegir != null;

    public void MostrarDecision(string texto, string[] respuestas, Action<int> callback)
    {
        pregunta = texto;
        opciones = respuestas;
        alElegir = callback;
    }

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
        PrepararEstilos();
        var matrizAnterior = GUI.matrix;
        var colorAnterior = GUI.color;
        float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        float ancho = Screen.width / escala;
        float alto = Screen.height / escala;
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

        if (!BannerVisible && !string.IsNullOrEmpty(tituloObjetivo))
            DibujarCaja(new Rect(22, 20, Mathf.Min(420, ancho - 44), 96), tituloObjetivo, objetivo);

        if (!BannerVisible && !string.IsNullOrEmpty(dialogo))
        {
            var rect = new Rect(32, alto - 166, ancho - 64, 138);
            DibujarCaja(rect, hablante, dialogo);
            GUI.Label(new Rect(rect.x + 18, rect.yMax - 28, rect.width - 36, 20),
                "E  /  ESPACIO  /  CLIC  ·  CONTINUAR", detalleEstilo);
        }

        if (!BannerVisible && Time.unscaledTime < avisoHasta)
            DibujarCaja(new Rect((ancho - 500) * 0.5f, 28, 500, 88), "AVISO", aviso);
        if (!BannerVisible && Time.unscaledTime < toastHasta)
            DibujarCaja(new Rect((ancho - 440) * 0.5f, alto - 235, 440, 68), "", toast);

        if (DecisionVisible && !BannerVisible)
        {
            Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.72f));
            var area = new Rect((ancho - 620) * 0.5f, (alto - 330) * 0.5f, 620, 330);
            Panel(area, Cian);
            GUI.Label(new Rect(area.x + 24, area.y + 18, area.width - 48, 55), pregunta, tituloEstilo);
            for (int i = 0; i < opciones.Length; i++)
            {
                var opcion = new Rect(area.x + 25, area.y + 88 + i * 68, area.width - 50, 54);
                Rellenar(opcion, opcion.Contains(Event.current.mousePosition) ? new Color(0.08f, 0.50f, 0.59f) : new Color(0.04f, 0.30f, 0.39f));
                if (GUI.Button(opcion, opciones[i], botonEstilo))
                {
                    var callback = alElegir;
                    alElegir = null;
                    opciones = null;
                    GUI.matrix = matrizAnterior;
                    GUI.color = colorAnterior;
                    callback(i);
                    return;
                }
            }
        }

        if (BannerVisible)
        {
            Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.72f));
            var area = new Rect((ancho - 560) * 0.5f, (alto - 286) * 0.5f, 560, 286);
            Panel(area, Cian);
            GUI.Label(new Rect(area.x + 28, area.y + 27, area.width - 56, 35), "NOVATECH  /  REPORTE DE MISIÓN", detalleEstilo);
            GUI.Label(new Rect(area.x + 28, area.y + 68, area.width - 56, 40), bannerTitulo, tituloEstilo);
            GUI.Label(new Rect(area.x + 28, area.y + 121, area.width - 56, 60), bannerDetalle, textoEstilo);
            var boton = new Rect(area.x + 145, area.y + 213, 270, 48);
            bool encima = boton.Contains(Event.current.mousePosition);
            Rellenar(boton, encima ? new Color(0.08f, 0.50f, 0.59f) : new Color(0.04f, 0.30f, 0.39f));
            Rellenar(new Rect(boton.x, boton.yMax - 2, boton.width, 2), Cian);
            if (GUI.Button(boton, "CONTINUAR   →", botonEstilo))
            {
                var callback = alCerrarBanner;
                bannerTitulo = null;
                bannerDetalle = null;
                alCerrarBanner = null;
                GUI.matrix = matrizAnterior;
                GUI.color = colorAnterior;
                callback?.Invoke();
                return;
            }
        }
        GUI.matrix = matrizAnterior;
        GUI.color = colorAnterior;
    }

    private void DibujarCaja(Rect area, string titulo, string texto)
    {
        Panel(area, Cian);
        if (!string.IsNullOrEmpty(titulo))
            GUI.Label(new Rect(area.x + 18, area.y + 12, area.width - 36, 27), titulo, tituloEstilo);
        float inicio = string.IsNullOrEmpty(titulo) ? 16f : 42f;
        GUI.Label(new Rect(area.x + 18, area.y + inicio, area.width - 36, area.height - inicio - 12), texto, textoEstilo);
    }

    private static void Panel(Rect area, Color acento)
    {
        Rellenar(new Rect(area.x + 5, area.y + 6, area.width, area.height), new Color(0, 0, 0, 0.45f));
        Rellenar(area, Fondo);
        Rellenar(new Rect(area.x, area.y, 4, area.height), acento);
        Rellenar(new Rect(area.x, area.y, area.width, 2), acento);
        Rellenar(new Rect(area.x + 4, area.yMax - 2, area.width - 4, 2), new Color(0.12f, 0.35f, 0.42f));
    }

    private static void Rellenar(Rect area, Color color)
    {
        var anterior = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = anterior;
    }

    private void PrepararEstilos()
    {
        if (tituloEstilo != null) return;
        tituloEstilo = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = Color.white } };
        textoEstilo = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true, normal = { textColor = TextoClaro } };
        detalleEstilo = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = Cian } };
        botonEstilo = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white }, hover = { textColor = Color.white } };
    }
}
