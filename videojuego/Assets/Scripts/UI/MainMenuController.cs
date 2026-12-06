using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Acciones del menú principal y acceso al primer nivel.</summary>
public class MainMenuController : MonoBehaviour
{
    public static bool AbrirSelectorAlEntrar;
    [SerializeField] private string escenaJuego = "01_ElPrimerDia";
    [SerializeField] private AudioSource musica;
    [SerializeField] private Image iconoMusica;
    [SerializeField] private Image iconoSonido;
    [SerializeField] private GameObject aviso;
    [SerializeField] private Text avisoTitulo;
    [SerializeField] private Text avisoTexto;
    [SerializeField] private GameObject selectorNiveles;
    [SerializeField] private RectTransform orbePrincipal;
    [SerializeField] private float amplitudPulso = 0.025f;
    [SerializeField] private float velocidadPulso = 2.2f;

    private void Start()
    {
        if (!AbrirSelectorAlEntrar) return;
        AbrirSelectorAlEntrar = false;
        Misiones();
    }

    public void Jugar()
    {
        CargarNivel01();
    }
    public void CargarNivel01()
    {
        Mission01ElPrimerIncidente.RepetirAlEntrar = true;
        Cargar(escenaJuego);
    }
    public void CargarNivel02() => Cargar("02_ProblemasDeHardware");
    public void CargarNivel03() => Cargar("03_SinConexion");
    public void CargarNivel04() => Cargar("04_CodigoRojo");

    private void Cargar(string escena)
    {
        if (Application.CanStreamedLevelBeLoaded(escena)) SceneManager.LoadScene(escena);
        else MostrarAviso("NIVEL NO DISPONIBLE", "No se encontró el nivel en la configuración del juego.");
    }

    public void Misiones()
    {
        var completadas = SaveService.Cargar().misionesCompletadas;
        if (completadas == null || !completadas.Contains("M01"))
        {
            MostrarAviso("MISIONES", "Completa el primer nivel para desbloquear la selección de niveles.");
            return;
        }
        if (selectorNiveles == null) CrearSelector();
        selectorNiveles.SetActive(true);
        selectorNiveles.transform.SetAsLastSibling();
    }

    private void CrearSelector()
    {
        var fondo = new GameObject("SelectorNiveles", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        fondo.transform.SetParent(transform, false);
        var fondoRect = fondo.GetComponent<RectTransform>();
        fondoRect.anchorMin = Vector2.zero;
        fondoRect.anchorMax = Vector2.one;
        fondoRect.offsetMin = fondoRect.offsetMax = Vector2.zero;
        fondo.GetComponent<UnityEngine.UI.Image>().color = new Color(0.01f, 0.025f, 0.055f, 0.96f);
        selectorNiveles = fondo;

        CrearTexto(fondo.transform, "SELECCIONA UNA MISIÓN", 42, new Vector2(0.1f, 0.80f), new Vector2(0.9f, 0.94f));
        CrearTexto(fondo.transform, "Elige el nivel que quieras jugar", 22, new Vector2(0.1f, 0.72f), new Vector2(0.9f, 0.80f));
        CrearBoton(fondo.transform, "01   EL PRIMER DÍA", 0.58f, CargarNivel01);
        CrearBoton(fondo.transform, "02   PROBLEMAS DE HARDWARE", 0.46f, CargarNivel02);
        CrearBoton(fondo.transform, "03   SIN CONEXIÓN", 0.34f, CargarNivel03);
        CrearBoton(fondo.transform, "04   CÓDIGO ROJO", 0.22f, CargarNivel04);
        CrearBoton(fondo.transform, "VOLVER", 0.08f, () => selectorNiveles.SetActive(false));
    }

    private static void CrearBoton(Transform padre, string titulo, float y, UnityEngine.Events.UnityAction accion)
    {
        var go = new GameObject(titulo, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
        go.transform.SetParent(padre, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.22f, y);
        rect.anchorMax = new Vector2(0.78f, y + 0.09f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var imagen = go.GetComponent<UnityEngine.UI.Image>();
        imagen.color = new Color(0.04f, 0.25f, 0.33f, 1f);
        var boton = go.GetComponent<UnityEngine.UI.Button>();
        boton.targetGraphic = imagen;
        boton.onClick.AddListener(accion);
        CrearTexto(go.transform, titulo, 24, Vector2.zero, Vector2.one);
    }

    private static void CrearTexto(Transform padre, string contenido, int tamano, Vector2 minimo, Vector2 maximo)
    {
        var go = new GameObject("Texto", typeof(RectTransform), typeof(UnityEngine.UI.Text));
        go.transform.SetParent(padre, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = minimo;
        rect.anchorMax = maximo;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var texto = go.GetComponent<UnityEngine.UI.Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = tamano;
        texto.resizeTextForBestFit = true;
        texto.resizeTextMinSize = 12;
        texto.resizeTextMaxSize = tamano;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.color = new Color(0.8f, 0.98f, 1f, 1f);
        texto.raycastTarget = false;
    }
    public void Ajustes() => MostrarAviso("AJUSTES", "Usa los botones laterales para activar o desactivar el sonido y la música.");
    public void ConfiguracionRapida() => Ajustes();
    public void Perfil() => MostrarAviso("PERFIL", "Tu progreso se guarda en este dispositivo.");
    public void CerrarAviso() { if (aviso != null) aviso.SetActive(false); }
    public void AlternarMusica() { if (musica != null) musica.mute = !musica.mute; }
    public void AlternarSonido() { AudioListener.pause = !AudioListener.pause; }
    public void Salir() => Application.Quit();

    private void MostrarAviso(string titulo, string texto)
    {
        if (avisoTitulo != null) avisoTitulo.text = titulo;
        if (avisoTexto != null) avisoTexto.text = texto;
        if (aviso != null) aviso.SetActive(true);
    }
}
