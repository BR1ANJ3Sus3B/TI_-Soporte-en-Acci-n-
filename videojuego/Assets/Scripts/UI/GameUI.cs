using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Interfaz del juego: HUD del técnico, objetivos, diálogos, avisos y los paneles de
/// tickets, inventario y pausa. Está hecha con IMGUI para no depender de prefabs ni
/// de paquetes de UI, de modo que cualquier escena jugable la crea desde
/// <see cref="GameBootstrap"/> sin asignaciones manuales.
/// </summary>
public sealed class GameUI : MonoBehaviour
{
    public static GameUI Instancia { get; private set; }

    private const int XpPorNivel = 250;

    // --- Texto de juego ---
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

    // --- HUD ---
    private string nombreJugador = "ALEX";

    // --- Paneles ---
    private bool panelTickets;
    private bool panelInventario;
    private bool enPausa;
    private int ticketSeleccionado;

    private GUIStyle tituloEstilo, textoEstilo, detalleEstilo, botonEstilo, pequenoEstilo;
    private static readonly Color Fondo = new Color(0.015f, 0.035f, 0.075f, 0.97f);
    private static readonly Color Cian = new Color(0.29f, 0.90f, 1f, 1f);
    private static readonly Color TextoClaro = new Color(0.88f, 0.96f, 1f, 1f);

    public bool BannerVisible => !string.IsNullOrEmpty(bannerTitulo);
    public bool DecisionVisible => alElegir != null;

    /// <summary>Verdadero mientras hay un panel a pantalla completa abierto.</summary>
    public bool PanelVisible => panelTickets || panelInventario || enPausa;

    public void ConfigurarJugador(string nombre)
    {
        nombreJugador = string.IsNullOrEmpty(nombre) ? "ALEX" : nombre.ToUpperInvariant();
    }

    // ------------------------------------------------------------------ API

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

    void Update()
    {
        // La música baja de volumen mientras hay algo que leer o elegir.
        AudioManager.AtenuarFondo(PanelVisible || DecisionVisible || BannerVisible ||
            (DialogueRunner.Instancia != null && DialogueRunner.Instancia.Activo));

        // Las ventanas modales de la trama tienen prioridad sobre los paneles.
        if (BannerVisible || DecisionVisible) return;
        if (DialogueRunner.Instancia != null && DialogueRunner.Instancia.Activo) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PanelVisible) CerrarPaneles();
            else AbrirPausa();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (panelTickets) CerrarPaneles();
            else if (!PanelVisible) AbrirTickets();
            return;
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            if (panelInventario) CerrarPaneles();
            else if (!PanelVisible) AbrirInventario();
            return;
        }

        if (panelTickets && TicketService.Todos.Count > 0)
        {
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                ticketSeleccionado = (ticketSeleccionado + 1) % TicketService.Todos.Count;
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                ticketSeleccionado = (ticketSeleccionado - 1 + TicketService.Todos.Count) % TicketService.Todos.Count;
            ticketSeleccionado = Mathf.Clamp(ticketSeleccionado, 0, TicketService.Todos.Count - 1);
        }
    }

    public void AbrirTickets()
    {
        AudioManager.Interaccion();
        panelTickets = true;
        panelInventario = false;
        enPausa = false;
        ticketSeleccionado = Mathf.Clamp(ticketSeleccionado, 0, Mathf.Max(0, TicketService.Todos.Count - 1));
    }

    public void AbrirInventario()
    {
        AudioManager.Interaccion();
        panelInventario = true;
        panelTickets = false;
        enPausa = false;
    }

    public void AbrirPausa()
    {
        AudioManager.Interaccion();
        enPausa = true;
        panelTickets = false;
        panelInventario = false;
    }

    public void CerrarPaneles()
    {
        if (PanelVisible) AudioManager.Interaccion();
        panelTickets = false;
        panelInventario = false;
        enPausa = false;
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
        toastHasta = Time.unscaledTime + 2.8f;
    }

    /// <summary>
    /// Se conserva por compatibilidad con los niveles existentes: el HUD lee el
    /// progreso directamente, así que no hace falta refrescar contadores a mano.
    /// </summary>
    public void ActualizarHud(int _, int __, int ___) { }

    public void MostrarBanner(string titulo, string detalle, Action alCerrar)
    {
        bannerTitulo = titulo ?? string.Empty;
        bannerDetalle = detalle ?? string.Empty;
        alCerrarBanner = alCerrar;
    }

    // -------------------------------------------------------------- Dibujo

    void OnGUI()
    {
        PrepararEstilos();
        var matrizAnterior = GUI.matrix;
        var colorAnterior = GUI.color;
        float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        float ancho = Screen.width / escala;
        float alto = Screen.height / escala;
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

        if (!BannerVisible) DibujarHud(ancho, alto);

        if (!BannerVisible && !string.IsNullOrEmpty(tituloObjetivo))
            DibujarCaja(new Rect(18, 106, Mathf.Min(430, ancho - 36), 92), tituloObjetivo, objetivo);

        if (!BannerVisible && !string.IsNullOrEmpty(dialogo))
        {
            var rect = new Rect(32, alto - 166, ancho - 64, 138);
            DibujarCaja(rect, hablante, dialogo);
            GUI.Label(new Rect(rect.x + 18, rect.yMax - 28, rect.width - 36, 20),
                "E  /  ESPACIO  /  CLIC  ·  CONTINUAR", detalleEstilo);
        }

        if (!BannerVisible && Time.unscaledTime < avisoHasta)
            DibujarCaja(new Rect((ancho - 520) * 0.5f, 26, 520, 92), "AVISO", aviso);
        if (!BannerVisible && Time.unscaledTime < toastHasta)
            DibujarCaja(new Rect((ancho - 460) * 0.5f, alto - 244, 460, 72), "", toast);

        if (!BannerVisible && !PanelVisible && !string.IsNullOrEmpty(dialogo) == false)
            GUI.Label(new Rect(ancho - 344, alto - 24, 322, 18),
                "TAB TICKETS   ·   I INVENTARIO   ·   ESC PAUSA", detalleEstilo);

        if (DecisionVisible && !BannerVisible && !PanelVisible)
            DibujarDecision(ancho, alto);

        if (BannerVisible)
            DibujarBanner(ancho, alto);

        if (panelTickets) DibujarPanelTickets(ancho, alto);
        if (panelInventario) DibujarPanelInventario(ancho, alto);
        if (enPausa) DibujarPausa(ancho, alto);

        GUI.matrix = matrizAnterior;
        GUI.color = colorAnterior;
    }

    private void DibujarHud(float ancho, float alto)
    {
        var progreso = ProgressService.Instancia;
        int xp = progreso != null ? progreso.Xp : 0;
        int reputacion = progreso != null ? progreso.Reputacion : 0;
        int misiones = progreso != null ? progreso.MisionesCompletadasCount : 0;

        var marco = new Rect(18, 16, 322, 78);
        Panel(marco, Cian);

        GUI.Label(new Rect(marco.x + 16, marco.y + 8, marco.width - 32, 18),
            nombreJugador + "  ·  TÉCNICO DE SOPORTE", pequenoEstilo);

        int nivel = 1 + xp / XpPorNivel;
        float dentro = xp % XpPorNivel;

        var barra = new Rect(marco.x + 16, marco.y + 31, 178, 9);
        Rellenar(barra, new Color(0.05f, 0.13f, 0.19f));
        if (dentro > 0f)
            Rellenar(new Rect(barra.x, barra.y, barra.width * (dentro / XpPorNivel), barra.height), Cian);
        Rellenar(new Rect(barra.x, barra.y + barra.height - 1, barra.width, 1), new Color(0.12f, 0.35f, 0.42f));

        GUI.Label(new Rect(barra.xMax + 10, marco.y + 25, 110, 18), "NIVEL " + nivel, pequenoEstilo);
        GUI.Label(new Rect(marco.x + 16, marco.y + 46, marco.width - 32, 18),
            xp + " XP   ·   REPUTACIÓN " + reputacion + "   ·   MISIONES " + misiones, pequenoEstilo);
    }

    private void DibujarDecision(float ancho, float alto)
    {
        Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.72f));
        var area = new Rect((ancho - 620) * 0.5f, (alto - 330) * 0.5f, 620, 330);
        Panel(area, Cian);
        GUI.Label(new Rect(area.x + 24, area.y + 18, area.width - 48, 55), pregunta, tituloEstilo);
        for (int i = 0; i < opciones.Length; i++)
        {
            var opcion = new Rect(area.x + 25, area.y + 88 + i * 68, area.width - 50, 54);
            Rellenar(opcion, opcion.Contains(Event.current.mousePosition)
                ? new Color(0.08f, 0.50f, 0.59f)
                : new Color(0.04f, 0.30f, 0.39f));
            if (GUI.Button(opcion, opciones[i], botonEstilo))
            {
                var callback = alElegir;
                alElegir = null;
                opciones = null;
                Invoke(callback, i);
                return;
            }
        }
    }

    private static void Invoke(Action<int> callback, int indice) => callback?.Invoke(indice);

    private void DibujarBanner(float ancho, float alto)
    {
        Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.72f));
        var area = new Rect((ancho - 560) * 0.5f, (alto - 286) * 0.5f, 560, 286);
        Panel(area, Cian);
        GUI.Label(new Rect(area.x + 28, area.y + 27, area.width - 56, 35), "NOVATECH  /  REPORTE DE MISIÓN", detalleEstilo);
        GUI.Label(new Rect(area.x + 28, area.y + 62, area.width - 56, 40), bannerTitulo, tituloEstilo);
        GUI.Label(new Rect(area.x + 28, area.y + 112, area.width - 56, 88), bannerDetalle, textoEstilo);
        var boton = new Rect(area.x + 145, area.y + 213, 270, 48);
        bool encima = boton.Contains(Event.current.mousePosition);
        Rellenar(boton, encima ? new Color(0.08f, 0.50f, 0.59f) : new Color(0.04f, 0.30f, 0.39f));
        Rellenar(new Rect(boton.x, boton.yMax - 2, boton.width, 2), Cian);
        if (GUI.Button(boton, "CONTINUAR   →", botonEstilo))
        {
            AudioManager.Interaccion();
            var callback = alCerrarBanner;
            bannerTitulo = null;
            bannerDetalle = null;
            alCerrarBanner = null;
            callback?.Invoke();
        }
    }

    private void DibujarPanelTickets(float ancho, float alto)
    {
        Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.78f));
        var area = new Rect((ancho - 830) * 0.5f, (alto - 452) * 0.5f, 830, 452);
        Panel(area, Cian);

        GUI.Label(new Rect(area.x + 24, area.y + 18, area.width - 48, 24),
            "NOVATECH  /  MESA DE AYUDA — TICKETS", detalleEstilo);
        GUI.Label(new Rect(area.x + 24, area.y + 40, area.width - 48, 22),
            TicketService.Todos.Count + " TICKET(S) REGISTRADO(S)   ·   ↑ ↓ SELECCIONAR   ·   TAB CERRAR", pequenoEstilo);

        var lista = new Rect(area.x + 20, area.y + 72, 330, area.height - 96);
        Rellenar(lista, new Color(0.02f, 0.07f, 0.12f, 1f));

        var tickets = TicketService.Todos;
        if (tickets.Count == 0)
        {
            GUI.Label(new Rect(lista.x + 16, lista.y + 18, lista.width - 32, 44),
                "Todavía no tienes tickets asignados.", textoEstilo);
            return;
        }

        int fila = 0;
        for (int i = 0; i < tickets.Count; i++)
        {
            var ticket = tickets[i];
            if (ticket == null) continue;

            var celda = new Rect(lista.x + 6, lista.y + 6 + fila * 56, lista.width - 12, 50);
            bool seleccionado = i == ticketSeleccionado;
            Rellenar(celda, seleccionado ? new Color(0.06f, 0.34f, 0.42f) : new Color(0.03f, 0.13f, 0.19f));

            var colorPrevio = GUI.color;
            GUI.Label(new Rect(celda.x + 10, celda.y + 6, 150, 18), ticket.id, pequenoEstilo);
            GUI.color = TicketData.ColorEstado(ticket.estado);
            GUI.Label(new Rect(celda.x + 160, celda.y + 6, celda.width - 170, 18),
                TicketData.EtiquetaEstado(ticket.estado), pequenoEstilo);
            GUI.color = colorPrevio;
            GUI.Label(new Rect(celda.x + 10, celda.y + 24, celda.width - 20, 20), ticket.titulo, textoEstilo);

            fila++;
        }

        var detalle = new Rect(area.x + 362, area.y + 72, area.width - 382, area.height - 96);
        Rellenar(detalle, new Color(0.02f, 0.07f, 0.12f, 1f));

        ticketSeleccionado = Mathf.Clamp(ticketSeleccionado, 0, tickets.Count - 1);
        var actual = tickets[ticketSeleccionado];
        if (actual == null) return;

        float y = detalle.y + 14;
        GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 24),
            actual.id + "  ·  " + TicketData.EtiquetaPrioridad(actual.prioridad), detalleEstilo);
        y += 26;
        GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 44), actual.titulo, tituloEstilo);
        y += 50;
        GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 20),
            "SOLICITANTE: " + actual.solicitante + "   ·   ÁREA: " + actual.area, pequenoEstilo);
        y += 22;

        var colorAnterior = GUI.color;
        GUI.color = TicketData.ColorEstado(actual.estado);
        GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 20),
            "ESTADO: " + TicketData.EtiquetaEstado(actual.estado), pequenoEstilo);
        GUI.color = colorAnterior;
        y += 26;

        GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 48), actual.descripcion, textoEstilo);
        y += 50;

        GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 20), "OBJETIVOS", pequenoEstilo);
        y += 20;
        if (actual.objetivos == null || actual.objetivos.Count == 0)
        {
            GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 20), "· Sin objetivos registrados", pequenoEstilo);
            y += 20;
        }
        else
        {
            foreach (var objetivoTicket in actual.objetivos)
            {
                GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 20),
                    "✔  " + objetivoTicket, pequenoEstilo);
                y += 19;
            }
        }

        if (!string.IsNullOrEmpty(actual.solucion))
        {
            y += 6;
            GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 20), "SOLUCIÓN APLICADA", detalleEstilo);
            y += 20;
            GUI.Label(new Rect(detalle.x + 16, y, detalle.width - 32, 46), actual.solucion, textoEstilo);
        }
    }

    private void DibujarPanelInventario(float ancho, float alto)
    {
        Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.78f));
        var area = new Rect((ancho - 640) * 0.5f, (alto - 400) * 0.5f, 640, 400);
        Panel(area, Cian);

        GUI.Label(new Rect(area.x + 24, area.y + 18, area.width - 48, 24),
            "NOVATECH  /  MALETÍN DE SOPORTE", detalleEstilo);
        GUI.Label(new Rect(area.x + 24, area.y + 42, area.width - 48, 20),
            "I CERRAR   ·   HERRAMIENTAS Y PIEZAS EN USO", pequenoEstilo);

        var items = InventoryService.Todos;
        var lista = new Rect(area.x + 20, area.y + 74, area.width - 40, area.height - 96);
        Rellenar(lista, new Color(0.02f, 0.07f, 0.12f, 1f));

        if (items.Count == 0)
        {
            GUI.Label(new Rect(lista.x + 16, lista.y + 20, lista.width - 32, 60),
                "El maletín está vacío.\nRecoge las piezas que encuentres en el escenario.", textoEstilo);
            return;
        }

        float y = lista.y + 14;
        foreach (var item in items)
        {
            if (item == null) continue;
            GUI.Label(new Rect(lista.x + 16, y, lista.width - 32, 20), "▸  " + item.nombre, tituloEstilo);
            y += 24;
            GUI.Label(new Rect(lista.x + 30, y, lista.width - 46, 40), item.descripcion, textoEstilo);
            y += 52;
        }
    }

    private void DibujarPausa(float ancho, float alto)
    {
        Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.82f));
        var area = new Rect((ancho - 480) * 0.5f, (alto - 470) * 0.5f, 480, 470);
        Panel(area, Cian);

        GUI.Label(new Rect(area.x + 28, area.y + 20, area.width - 56, 34), "PAUSA", tituloEstilo);
        GUI.Label(new Rect(area.x + 28, area.y + 56, area.width - 56, 20),
            "NOVATECH SOLUTIONS  ·  SOPORTE EN ACCIÓN", pequenoEstilo);

        if (Boton(new Rect(area.x + 40, area.y + 92, area.width - 80, 46), "CONTINUAR")) CerrarPaneles();
        if (Boton(new Rect(area.x + 40, area.y + 148, area.width - 80, 46), "TICKETS")) AbrirTickets();
        if (Boton(new Rect(area.x + 40, area.y + 204, area.width - 80, 46), "INVENTARIO")) AbrirInventario();

        FilaVolumen(area, 262f, "MÚSICA", AudioManager.VolumenMusica,
            () => AudioManager.CambiarMusica(-0.1f), () => AudioManager.CambiarMusica(0.1f));
        FilaVolumen(area, 310f, "SONIDOS", AudioManager.VolumenSonido,
            () => AudioManager.CambiarSonido(-0.1f), () => AudioManager.CambiarSonido(0.1f));

        if (Boton(new Rect(area.x + 40, area.y + 366, area.width - 80, 46), "GUARDAR Y SALIR AL MENÚ"))
        {
            ProgressService.Instancia?.Guardar();
            SceneManager.LoadScene("MainMenu");
        }
    }

    private void FilaVolumen(Rect area, float y, string etiqueta, float valor, Action bajar, Action subir)
    {
        GUI.Label(new Rect(area.x + 40, area.y + y + 9, 230, 26),
            etiqueta + "   " + Mathf.RoundToInt(valor * 100f) + "%", pequenoEstilo);
        if (Boton(new Rect(area.x + area.width - 172, area.y + y, 56, 42), "-")) bajar();
        if (Boton(new Rect(area.x + area.width - 108, area.y + y, 56, 42), "+")) subir();
    }

    private bool Boton(Rect area, string texto)
    {
        Rellenar(area, area.Contains(Event.current.mousePosition)
            ? new Color(0.08f, 0.50f, 0.59f)
            : new Color(0.04f, 0.30f, 0.39f));
        Rellenar(new Rect(area.x, area.yMax - 2, area.width, 2), Cian);
        return GUI.Button(area, texto, botonEstilo);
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
        tituloEstilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 20, fontStyle = FontStyle.Bold, wordWrap = true,
            normal = { textColor = Color.white }
        };
        textoEstilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 17, wordWrap = true,
            normal = { textColor = TextoClaro }
        };
        detalleEstilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12, fontStyle = FontStyle.Bold, wordWrap = true,
            normal = { textColor = Cian }
        };
        pequenoEstilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12, wordWrap = true,
            normal = { textColor = new Color(0.70f, 0.86f, 0.95f) }
        };
        botonEstilo = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }, hover = { textColor = Color.white }
        };
    }
}
