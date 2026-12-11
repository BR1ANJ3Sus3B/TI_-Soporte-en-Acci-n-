using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static PortadaMenuNovaTech;

/// <summary>Acciones del menú principal, expediente de campaña y ajustes persistentes.</summary>
public class MainMenuController : MonoBehaviour
{
    public static bool AbrirSelectorAlEntrar;
    [SerializeField] private string escenaJuego = "01_ElPrimerDia";
    [SerializeField] private Sprite fondoOficina;
    private bool reproduciendoIntro, cargandoNivel;
    private SaveData datos;
    private PortadaMenuNovaTech portada;
    private RectTransform panel, ventanaSegura;
    private GameObject fondoPanel, focoAnterior;

    private static bool HayPartida(SaveData partida) => !string.IsNullOrEmpty(partida?.ultimoGuardado);

    private void Start()
    {
        datos = SaveService.Cargar();
        var oficina = fondoOficina != null ? fondoOficina : transform.Find("Fondo")?.GetComponent<Image>()?.sprite;
        // La portada antigua queda archivada en la escena. Sus listeners no compiten con los nuevos botones.
        foreach (Transform hijo in transform) hijo.gameObject.SetActive(false);
        if (TryGetComponent<CanvasScaler>(out var scaler))
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = .5f;
        }
        portada = new PortadaMenuNovaTech(this, oficina, TextoBotonJugar(),
            CampanaNovaTech.Completadas(datos), CampanaNovaTech.Total, datos.xp);
        portada.Enfocar();
        if (AbrirSelectorAlEntrar)
        {
            AbrirSelectorAlEntrar = false;
            Misiones();
        }
    }

    private string TextoBotonJugar()
    {
        int completadas = CampanaNovaTech.Completadas(datos);
        return CampanaNovaTech.FinalResuelto(datos) ? "EXPEDIENTE" :
            completadas == CampanaNovaTech.Total ? "IR AL FINAL" : HayPartida(datos) ? "CONTINUAR" : "JUGAR";
    }

    private void ActualizarEstadoCampana()
    {
        datos = SaveService.Cargar();
        portada?.Actualizar(TextoBotonJugar(), CampanaNovaTech.Completadas(datos), datos.xp);
    }

    public void ReiniciarMisiones()
    {
        SaveService.Borrar();
        if (ProgressService.Instancia != null) ProgressService.Instancia.ReiniciarProgreso();
        Mision01ElPrimerDia.RepetirAlEntrar = false;
        ActualizarEstadoCampana();
        AudioManager.Interaccion();
    }

    private void Update()
    {
        portada?.Ajustar();
        portada?.ActualizarLuces();
        if (ventanaSegura != null) AjustarVentana();
        if (reproduciendoIntro || cargandoNivel) return;
        if (Input.GetKeyDown(KeyCode.Escape)) CerrarAviso();
        if (Input.GetKeyDown(KeyCode.Tab))
            CambiarFoco(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
    }

    private void OnDestroy() => portada?.Dispose();

    private void CambiarFoco(bool atras)
    {
        if (EventSystem.current == null) return;
        var raiz = panel != null ? panel : transform;
        var botones = System.Array.FindAll(raiz.GetComponentsInChildren<Button>(), b => b.IsInteractable());
        if (botones.Length == 0) return;
        int actual = System.Array.FindIndex(botones, b => b.gameObject == EventSystem.current.currentSelectedGameObject);
        int destino = actual < 0 ? (atras ? botones.Length - 1 : 0) : (actual + (atras ? -1 : 1) + botones.Length) % botones.Length;
        EventSystem.current.SetSelectedGameObject(botones[destino].gameObject);
    }

    public void Jugar()
    {
        ActualizarEstadoCampana();
        if (CampanaNovaTech.FinalResuelto(datos)) { Misiones(); return; }
        Seleccionar(CampanaNovaTech.SiguienteMision(datos), false);
    }
    public void CargarNivel01() => Seleccionar(0, true);
    public void CargarNivel02() => Seleccionar(1, false);
    public void CargarNivel03() => Seleccionar(2, false);
    public void CargarNivel04() => Seleccionar(3, false);

    private void Seleccionar(int indice, bool repetirPrimera)
    {
        if (reproduciendoIntro || cargandoNivel || !CampanaNovaTech.NivelDisponible(datos, indice)) return;
        string escena = indice == 0 ? escenaJuego : CampanaNovaTech.Escena(indice);
        if (!Application.CanStreamedLevelBeLoaded(escena))
        {
            AbrirPanel("NIVEL NO DISPONIBLE", "No se encontró la escena en la configuración del juego.", Rojo);
            Enfocar(Volver(.34f));
            return;
        }
        Mision01ElPrimerDia.RepetirAlEntrar = indice == 0 && repetirPrimera && CampanaNovaTech.Completada(datos, 0);
        if (indice == 0 && !HayPartida(datos) && AbrirIntroduccion(() => Cargar(escena))) return;
        Cargar(escena);
    }

    private void Cargar(string escena)
    {
        cargandoNivel = true;
        portada?.Interactiva(false);
        SceneManager.LoadScene(escena);
    }

    public void VerIntroduccion() => AbrirIntroduccion(null);

    private bool AbrirIntroduccion(UnityAction alCerrar)
    {
        if (reproduciendoIntro || cargandoNivel) return true;
        reproduciendoIntro = IntroduccionNovaTech.Abrir(transform, () =>
        {
            reproduciendoIntro = false;
            if (alCerrar == null) AudioManager.RestaurarTemaDeEscena();
            else alCerrar.Invoke();
        });
        if (reproduciendoIntro) AudioManager.ReproducirIntroduccion();
        return reproduciendoIntro;
    }

    public void Misiones()
    {
        ActualizarEstadoCampana();
        bool terminado = CampanaNovaTech.FinalResuelto(datos);
        AbrirPanel("EXPEDIENTE NOVATECH", terminado ? "Sabotaje detenido · expediente cerrado" :
            CampanaNovaTech.Completadas(datos) + " de " + CampanaNovaTech.Total + " pistas recuperadas · Campaña de Alex", Verde);
        CrearTexto(panel, CampanaNovaTech.Sinopsis, 26, .055f, .711f, .945f, .825f, false, Secundario);
        Button primera = null;
        for (int i = 0; i < CampanaNovaTech.Total; i++)
        {
            int indice = i;
            bool hecha = CampanaNovaTech.Completada(datos, i);
            bool disponible = CampanaNovaTech.NivelDisponible(datos, i);
            float y = .585f - i * .111f;
            var boton = CrearBoton(panel, "", .045f, y, .955f, y + .097f, () => Seleccionar(indice, true), disponible ? Verde : Borde);
            boton.interactable = disponible;
            if (disponible && primera == null) primera = boton;
            var fila = (RectTransform)boton.transform;
            CrearTexto(fila, "0" + (i + 1) + "  /  " + CampanaNovaTech.Titulo(i).ToUpperInvariant(),
                29, .025f, .48f, .73f, .91f, true, disponible ? Claro : Secundario, TextAnchor.MiddleLeft);
            CrearTexto(fila, hecha ? "COMPLETADA" : disponible ? "DISPONIBLE" : "BLOQUEADA",
                20, .73f, .48f, .975f, .91f, true, hecha ? Verde : Secundario, TextAnchor.MiddleRight);
            CrearTexto(fila, hecha ? CampanaNovaTech.Pista(i) : disponible ? "Abrir misión" : "Completa el reporte anterior para continuar.",
                22, .025f, .06f, .975f, .49f, false, Secundario, TextAnchor.MiddleLeft);
        }
        string final = terminado ? "POLICÍA  /  SABOTEADOR DETENIDO" : CampanaNovaTech.PuedeInvestigar(datos) ?
            "IR AL ESCONDITE" : "ESCONDITE SELLADO  ·  REÚNE LAS CUATRO PISTAS";
        var desenlace = CrearBoton(panel, final, .045f, .04f, .465f, .132f, () => Seleccionar(3, false), Oro);
        desenlace.interactable = !terminado && CampanaNovaTech.PuedeInvestigar(datos);
        CrearBoton(panel, "REINICIAR MISIONES", .485f, .04f, .725f, .132f, () => { ReiniciarMisiones(); Misiones(); }, Rojo);
        var volver = Volver(.745f);
        Enfocar(primera != null ? primera : volver);
    }

    public void Ajustes()
    {
        AbrirPanel("AJUSTES", "Los cambios de audio se guardan automáticamente.", Violeta);
        FilaVolumen("MÚSICA", .64f, () => AudioManager.VolumenMusica, AudioManager.CambiarMusica);
        FilaVolumen("EFECTOS", .49f, () => AudioManager.VolumenSonido, AudioManager.CambiarSonido);
        string controles = ControlesTactiles.Activos
            ? "Joystick para caminar · botón Interactuar · toca el diálogo para avanzar"
            : "WASD o flechas para caminar · Mayús para correr · E para interactuar\nTab: tickets · I: maletín · Esc: pausa";
        CrearTexto(panel, controles, 29, .08f, .20f, .92f, .42f, false, Secundario);
        CrearBoton(panel, "VER INTRODUCCIÓN", .045f, .04f, .39f, .132f, VerIntroduccion, Violeta);
        Enfocar(Volver(.71f));
    }

    public void ConfiguracionRapida() => Ajustes();

    public void Perfil()
    {
        ActualizarEstadoCampana();
        AbrirPanel("PERFIL DE ALEX", "NOVATECH  /  TÉCNICO DE SOPORTE", Cian);
        CrearTexto(panel, datos.xp + " XP     ·     " + datos.reputacion + " DE REPUTACIÓN", 46, .08f, .56f, .92f, .74f, true, Oro);
        CrearTexto(panel, CampanaNovaTech.Completadas(datos) + " de " + CampanaNovaTech.Total + " misiones   ·   " +
            (datos.insignias?.Count ?? 0) + " insignias\n\nEl progreso se conserva mientras el juego esté abierto.",
            32, .10f, .26f, .90f, .55f, false, Secundario);
        Enfocar(Volver(.71f));
    }

    private void FilaVolumen(string etiqueta, float y, System.Func<float> valor, System.Action<float> cambiar)
    {
        CrearTexto(panel, etiqueta, 32, .12f, y, .48f, y + .10f, true, Cian, TextAnchor.MiddleLeft);
        var numero = CrearTexto(panel, "", 33, .58f, y, .76f, y + .10f, true, Claro);
        void Mostrar() { numero.text = Mathf.RoundToInt(valor() * 100f) + "%"; portada?.ReflejarAudio(); }
        CrearBoton(panel, "−", .48f, y, .57f, y + .10f, () => { cambiar(-.1f); Mostrar(); });
        CrearBoton(panel, "+", .77f, y, .86f, y + .10f, () => { cambiar(.1f); Mostrar(); });
        Mostrar();
    }

    public void AlternarMusica() { AudioManager.AlternarMusica(); portada?.ReflejarAudio(); }
    public void AlternarSonido() { AudioManager.AlternarSonido(); portada?.ReflejarAudio(); }

    public void Salir()
    {
        AbrirPanel("¿SALIR DEL VIDEOJUEGO?", "La sesión se cerrará y las misiones se reiniciarán la próxima vez que juegues.", Rojo);
        CrearTexto(panel, "Puedes cancelar y volver al menú sin perder tu progreso.", 31, .10f, .28f, .90f, .65f, false, Claro);
        var cancelar = CrearBoton(panel, "CANCELAR", .10f, .075f, .45f, .205f, CerrarAviso, Cian);
        CrearBoton(panel, "SÍ, SALIR", .55f, .075f, .90f, .205f, Application.Quit, Rojo);
        Enfocar(cancelar);
    }

    public void CerrarAviso()
    {
        if (fondoPanel == null) return;
        RetirarPanel();
        portada?.Interactiva(true);
        if (focoAnterior != null && focoAnterior.activeInHierarchy && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(focoAnterior);
        else portada?.Enfocar();
        focoAnterior = null;
    }

    private void RetirarPanel()
    {
        if (fondoPanel != null) { fondoPanel.SetActive(false); Destroy(fondoPanel); }
        fondoPanel = null;
        panel = ventanaSegura = null;
    }

    private void AbrirPanel(string titulo, string subtitulo, Color acento)
    {
        if (fondoPanel == null && EventSystem.current != null) focoAnterior = EventSystem.current.currentSelectedGameObject;
        RetirarPanel();
        portada?.Interactiva(false);
        var dim = CrearRect(transform, "Ventana " + titulo, 0, 0, 1, 1);
        fondoPanel = dim.gameObject;
        Imagen(dim, new Color(Fondo.r, Fondo.g, Fondo.b, .89f), true);
        ventanaSegura = CrearRect(dim, "Área segura de ventana", 0, 0, 1, 1);
        AjustarVentana();
        panel = CrearRect(ventanaSegura, "Panel", .12f, .045f, .88f, .955f);
        Imagen(panel, Superficie, true);
        Imagen(CrearRect(panel, "Línea de acento", 0, .991f, 1, 1), acento, false);
        CrearTexto(panel, titulo, 55, .05f, .883f, .95f, .984f, true, Claro);
        CrearTexto(panel, subtitulo, 26, .05f, .816f, .95f, .891f, false, Oro);
    }

    private void AjustarVentana()
    {
        if (Screen.width < 1 || Screen.height < 1) return;
        Rect zona = ControlesTactiles.AreaSegura;
        ventanaSegura.anchorMin = new Vector2(zona.xMin / Screen.width, zona.yMin / Screen.height);
        ventanaSegura.anchorMax = new Vector2(zona.xMax / Screen.width, zona.yMax / Screen.height);
    }

    private Button Volver(float x) => CrearBoton(panel, "VOLVER", x, .04f, .955f, .132f, CerrarAviso);

    private static void Enfocar(Button boton)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(boton.gameObject);
    }

    private static RectTransform CrearRect(Transform padre, string nombre, float x, float y, float derecha, float arriba)
    {
        var rect = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.gameObject.layer = padre.gameObject.layer;
        rect.SetParent(padre, false);
        rect.anchorMin = new Vector2(x, y);
        rect.anchorMax = new Vector2(derecha, arriba);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static Image Imagen(RectTransform rect, Color color, bool recibeClic)
    {
        var imagen = rect.gameObject.AddComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = recibeClic;
        return imagen;
    }

    private static Button CrearBoton(RectTransform padre, string titulo, float x, float y, float derecha, float arriba,
        UnityAction accion, Color? acento = null)
    {
        var rect = CrearRect(padre, titulo.Length > 0 ? titulo : "Misión", x, y, derecha, arriba);
        var imagen = Imagen(rect, Color.white, true);
        Imagen(CrearRect(rect, "Acento", 0, 0, .007f, 1), acento ?? Cian, false);
        var boton = rect.gameObject.AddComponent<Button>();
        boton.targetGraphic = imagen;
        var colores = boton.colors;
        colores.normalColor = Fondo;
        colores.highlightedColor = Color.Lerp(Fondo, acento ?? Cian, .16f);
        colores.selectedColor = Color.Lerp(Fondo, acento ?? Cian, .12f);
        colores.pressedColor = Superficie;
        colores.disabledColor = Superficie;
        colores.fadeDuration = .19f;
        boton.colors = colores;
        boton.onClick.AddListener(() => { AudioManager.Interaccion(); accion(); });
        if (titulo.Length > 0) CrearTexto(rect, titulo, 29, .06f, .05f, .94f, .95f, true, acento ?? Claro);
        return boton;
    }

    private static Text CrearTexto(RectTransform padre, string contenido, int tamano, float x, float y, float derecha,
        float arriba, bool negrita, Color color, TextAnchor alineacion = TextAnchor.MiddleCenter)
    {
        var texto = CrearRect(padre, "Texto", x, y, derecha, arriba).gameObject.AddComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = tamano;
        texto.fontStyle = negrita ? FontStyle.Bold : FontStyle.Normal;
        texto.alignment = alineacion;
        texto.color = color;
        texto.resizeTextForBestFit = true;
        texto.resizeTextMinSize = 12;
        texto.resizeTextMaxSize = tamano;
        texto.raycastTarget = false;
        return texto;
    }
}
