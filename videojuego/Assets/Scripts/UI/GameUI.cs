using System;
using System.Collections.Generic;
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
    public ControlesTactiles Controles { get; private set; }

    internal const int XpPorNivel = 250;

    // --- Texto de juego ---
    private string hablante;
    private string dialogo;
    private string tituloObjetivo;
    private string objetivo;
    private readonly ColaAvisos avisos = new ColaAvisos();
    private readonly ColaAvisos toasts = new ColaAvisos();
    private int dialogoInicio, dialogoSiguiente;
    private float dialogoAncho = -1, dialogoAlto = -1;
    private string dialogoPagina;
    private float opacidadCaja = 1f;
    public bool DialogoVisible => !string.IsNullOrEmpty(dialogo);
    private string bannerTitulo;
    private string bannerDetalle;
    private Action alCerrarBanner;
    private string pregunta;
    private string[] opciones;
    private Action<int> alElegir;


    // --- HUD ---
    private string nombreJugador = "ALEX";

    // --- Paneles ---
    private bool panelTickets;
    private bool panelInventario;
    private bool enPausa;
    private int ticketSeleccionado;
    private int categoriaMaletin = -1;
    private string itemSeleccionado;
    private bool inspeccionarItem;
    private Vector2 scrollMaletin;

    private GUIStyle tituloEstilo, textoEstilo, detalleEstilo, botonEstilo, pequenoEstilo, teclaEstilo;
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
        if (ControlesTactiles.Activos) Controles = gameObject.AddComponent<ControlesTactiles>();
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

        if (!OcultarAvisos)
        {
            avisos.Actualizar(Time.unscaledDeltaTime);
            toasts.Actualizar(Time.unscaledDeltaTime);
        }

        // Las ventanas modales de la trama tienen prioridad sobre los paneles.
        if (BannerVisible)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) CerrarBanner();
            return;
        }
        if (DecisionVisible)
        {
            for (int i = 0; i < Mathf.Min(opciones.Length, 9); i++)
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i))) { ElegirOpcion(i); break; }
            return;
        }
        if (FinalSabotaje.CinematicaActiva || DialogueRunner.Instancia?.Activo == true) return;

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
        dialogoInicio = 0;
        dialogoSiguiente = dialogo.Length;
        dialogoAncho = -1;
    }

    public bool AvanzarPaginaDialogo()
    {
        if (!DialogoVisible || dialogoSiguiente >= dialogo.Length) return false;
        dialogoInicio = dialogoSiguiente;
        dialogoAncho = -1;
        return true;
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
        avisos.Encolar(texto, "AVISO", null, 4f, 6f);
    }

    public void MostrarToast(string texto, Sprite icono = null)
    {
        string tipo = "◆  INFORME";
        if (!string.IsNullOrWhiteSpace(texto))
        {
            string t = texto.ToLowerInvariant();
            if (t.Contains("inventario") || t.Contains("recogid") || t.Contains("instalad")) tipo = "+  MALETÍN";
            else if (t.Contains("ticket") || t.Contains("tkt-")) tipo = "✓  TICKET";
            else if (t.Contains("pista") || t.Contains("evidencia")) tipo = "◆  EXPEDIENTE";
            else if (t.Contains(" xp")) tipo = "+  EXPERIENCIA";
        }
        toasts.Encolar(texto, tipo, icono, 2.8f, 5.8f);
    }

    private bool OcultarAvisos => BannerVisible || DecisionVisible || PanelVisible || DialogoVisible || FinalSabotaje.CinematicaActiva;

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
        Rect segura = ControlesTactiles.AreaSegura;
        float escala = Mathf.Min(segura.width / 960f, segura.height / 540f);
        if (escala <= 0) return;
        float ancho = segura.width / escala;
        float alto = segura.height / escala;
        GUI.matrix = Matrix4x4.TRS(new Vector3(segura.xMin, Screen.height - segura.yMax, 0),
            Quaternion.identity, new Vector3(escala, escala, 1));

        if (!BannerVisible) DibujarHud(ancho, alto);

        if (!BannerVisible && !string.IsNullOrEmpty(tituloObjetivo))
        {
            float w = ancho * .30f;
            float y = ControlesTactiles.Activos && !OcultarAvisos ? 84 : 16;
            DibujarCaja(ancho - w - 22, y, w, tituloObjetivo, objetivo);
        }

        if (!BannerVisible && !PanelVisible && !DecisionVisible && DialogoVisible)
            DibujarDialogo(ancho, alto);

        if (!OcultarAvisos)
        {
            float w = Mathf.Min(290, ancho * .28f);
            DibujarNotificacion(avisos, 18, alto - (ControlesTactiles.Activos ? 205 : 24), w);
            DibujarNotificacion(toasts, ancho - w - 22, alto - (ControlesTactiles.Activos ? 178 : 58), w);
            if (!ControlesTactiles.Activos) DibujarBarraControles(ancho, alto);
        }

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
        int misiones = CampanaNovaTech.Completadas(progreso?.Datos);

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
            xp + " XP   ·   REP. " + reputacion + "   ·   PISTAS " + misiones + "/" + CampanaNovaTech.Total, pequenoEstilo);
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
            string etiqueta = ControlesTactiles.Activos ? opciones[i] : (i + 1) + "   " + opciones[i];
            if (GUI.Button(opcion, etiqueta, botonEstilo))
            {
                ElegirOpcion(i);
                return;
            }
        }
    }

    private void ElegirOpcion(int indice)
    {
        var callback = alElegir;
        alElegir = null;
        pregunta = null;
        opciones = null;
        callback?.Invoke(indice);
    }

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
        string etiqueta = ControlesTactiles.Activos ? "CONTINUAR   →" : "CONTINUAR  [ENTER]";
        if (GUI.Button(boton, etiqueta, botonEstilo)) CerrarBanner();
    }

    private void CerrarBanner()
    {
        AudioManager.Interaccion();
        var callback = alCerrarBanner;
        bannerTitulo = null;
        bannerDetalle = null;
        alCerrarBanner = null;
        callback?.Invoke();
    }

    private void DibujarPanelTickets(float ancho, float alto)
    {
        Rellenar(new Rect(0, 0, ancho, alto), new Color(0f, 0.01f, 0.03f, 0.78f));
        var area = new Rect((ancho - 830) * 0.5f, (alto - 452) * 0.5f, 830, 452);
        Panel(area, Cian);

        GUI.Label(new Rect(area.x + 24, area.y + 18, area.width - 48, 24),
            "NOVATECH  /  MESA DE AYUDA — TICKETS", detalleEstilo);
        GUI.Label(new Rect(area.x + 24, area.y + 40, area.width - 48, 22),
            TicketService.Todos.Count + " TICKET(S)   ·   " + (ControlesTactiles.Activos ? "TOCA UN REPORTE" : "CLIC O ↑ ↓ PARA SELECCIONAR"), pequenoEstilo);
        if (Boton(new Rect(area.xMax - 135, area.y + 14, 116, 42), "CERRAR")) { CerrarPaneles(); return; }

        var lista = new Rect(area.x + 20, area.y + 72, 330, area.height - 96);
        Rellenar(lista, new Color(0.02f, 0.07f, 0.12f, 1f));

        var tickets = TicketService.Todos;
        if (tickets.Count == 0)
        {
            GUI.Label(new Rect(lista.x + 16, lista.y + 18, lista.width - 32, 44),
                "Todavía no tienes tickets asignados.", textoEstilo);
            return;
        }

        const int ticketsPorPagina = 6;
        bool paginar = ControlesTactiles.Activos && tickets.Count > ticketsPorPagina;
        ticketSeleccionado = Mathf.Clamp(ticketSeleccionado, 0, tickets.Count - 1);
        if (paginar)
        {
            int pagina = ticketSeleccionado / ticketsPorPagina;
            if (pagina > 0 && Boton(new Rect(area.xMax - 366, area.y + 14, 108, 42), "ANTERIOR"))
            {
                ticketSeleccionado = (pagina - 1) * ticketsPorPagina;
                AudioManager.Interaccion();
            }
            if ((pagina + 1) * ticketsPorPagina < tickets.Count &&
                Boton(new Rect(area.xMax - 250, area.y + 14, 108, 42), "SIGUIENTE"))
            {
                ticketSeleccionado = (pagina + 1) * ticketsPorPagina;
                AudioManager.Interaccion();
            }
        }
        int inicio = paginar ? ticketSeleccionado / ticketsPorPagina * ticketsPorPagina : 0;
        int fin = paginar ? Mathf.Min(inicio + ticketsPorPagina, tickets.Count) : tickets.Count;
        int fila = 0;
        for (int i = inicio; i < fin; i++)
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

            if (GUI.Button(celda, GUIContent.none, GUIStyle.none))
            {
                ticketSeleccionado = i;
                AudioManager.Interaccion();
            }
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
        var area = new Rect((ancho - 846) * .5f, (alto - 456) * .5f, 846, 456);
        Panel(area, Cian);
        GUI.Label(new Rect(area.x + 24, area.y + 18, 450, 24), "NOVATECH  /  MALETÍN DE SOPORTE", tituloEstilo);
        if (Boton(new Rect(area.xMax - 135, area.y + 14, 116, 42), "CERRAR")) { CerrarPaneles(); return; }
        var nombres = new[] { "Todos", "Hardware", "Redes", "Herramientas", "Objetos de misión", "Evidencias" };
        for (int i = 0; i < nombres.Length; i++)
        {
            var tab = new Rect(area.x + 20 + i * 135, area.y + 63, 129, 32);
            Rellenar(tab, i - 1 == categoriaMaletin ? new Color(.06f, .34f, .42f) : new Color(.03f, .13f, .19f));
            GUI.Label(new Rect(tab.x + 6, tab.y + 7, tab.width - 12, 19), nombres[i], detalleEstilo);
            if (GUI.Button(tab, GUIContent.none, GUIStyle.none))
            {
                categoriaMaletin = i - 1; scrollMaletin = Vector2.zero; itemSeleccionado = null; inspeccionarItem = false;
            }
        }
        var lista = new Rect(area.x + 20, area.y + 105, 476, 330);
        var detalle = new Rect(area.x + 506, area.y + 105, 320, 330);
        var fondoInterno = new Color(.02f, .07f, .12f);
        Rellenar(lista, fondoInterno); Rellenar(detalle, fondoInterno);
        var items = InventoryService.Todos;
        int cantidad = 0;
        foreach (var item in items) if (ItemVisible(item)) cantidad++;
        if (cantidad == 0)
            GUI.Label(new Rect(lista.x + 16, lista.y + 20, lista.width - 32, 66),
                "No hay objetos en esta categoría.\nExplora las salas y recoge suministros con " +
                (ControlesTactiles.Activos ? "Interactuar." : "E."), textoEstilo);
        float altoContenido = Mathf.Max(322, 8 + ((cantidad + 3) / 4) * 82);
        var vistaMaletin = lista;
        if (ControlesTactiles.Activos && altoContenido > lista.height)
        {
            vistaMaletin.height -= 50;
            float maximo = altoContenido - vistaMaletin.height;
            scrollMaletin.y = Mathf.Clamp(scrollMaletin.y, 0f, maximo);
            if (scrollMaletin.y > 0f && Boton(new Rect(lista.x + 8, lista.yMax - 46, 154, 42), "SUBIR"))
            {
                scrollMaletin.y = Mathf.Max(0f, scrollMaletin.y - 246f);
                AudioManager.Interaccion();
            }
            if (scrollMaletin.y < maximo - .01f && Boton(new Rect(lista.xMax - 162, lista.yMax - 46, 154, 42), "BAJAR"))
            {
                scrollMaletin.y = Mathf.Min(maximo, scrollMaletin.y + 246f);
                AudioManager.Interaccion();
            }
        }
        scrollMaletin = GUI.BeginScrollView(vistaMaletin, scrollMaletin, new Rect(0, 0, 455, altoContenido));
        int indice = 0;
        foreach (var item in items)
        {
            if (!ItemVisible(item)) continue;
            var def = CatalogoMaletin.Buscar(item.id);
            var celda = new Rect(8 + (indice % 4) * 112, 8 + (indice / 4) * 82, 105, 75);
            Rellenar(celda, itemSeleccionado == item.id ? new Color(.06f, .34f, .42f) : new Color(.03f, .13f, .19f));
            if (def?.icono != null) DibujarSprite(new Rect(celda.x + 7, celda.y + 5, 27, 27), def.icono);
            else GUI.Label(new Rect(celda.x + 7, celda.y + 7, 28, 24), "◆", detalleEstilo);
            GUI.Label(new Rect(celda.x + 41, celda.y + 8, 59, 20), "×" + item.Cantidad + (def?.requerido == true ? "  ·  !" : ""), pequenoEstilo);
            GUI.Label(new Rect(celda.x + 5, celda.y + 36, 96, 38), item.nombre, pequenoEstilo);
            if (GUI.Button(celda, GUIContent.none, GUIStyle.none))
            { itemSeleccionado = item.id; inspeccionarItem = false; AudioManager.Interaccion(); }
            indice++;
        }
        GUI.EndScrollView();
        var elegido = InventoryService.Instancia?.Obtener(itemSeleccionado);
        if (!ItemVisible(elegido))
        {
            GUI.Label(new Rect(detalle.x + 14, detalle.y + 18, detalle.width - 28, 80), "Selecciona un objeto para consultar su función y compatibilidad.", textoEstilo);
            return;
        }
        var ficha = CatalogoMaletin.Buscar(elegido.id);
        float x = detalle.x + 13, w = detalle.width - 26, y = detalle.y + 12;
        Campo(elegido.nombre, tituloEstilo);
        var tipo = ficha == null ? CategoriaMaletin.Mision : ficha.categoria;
        Campo(DefinicionMaletin.Etiqueta(tipo) + "  ·  " + elegido.Cantidad + " disponible(s)" + (ficha?.requerido == true ? "  ·  DE MISIÓN" : ""), detalleEstilo);
        Campo(ficha == null ? elegido.descripcion : ficha.descripcion, textoEstilo);
        if (ficha != null)
        {
            Campo("USO: " + ficha.uso, textoEstilo);
            if (inspeccionarItem) Campo("Compatible: " + ficha.compatibilidad + "\n" + (ficha.consumible ? "Se aplica al resolver una acción válida." : "Permanece en el inventario."), pequenoEstilo);
        }
        if (Boton(new Rect(x, detalle.yMax - 48, 146, 36), "INSPECCIONAR")) inspeccionarItem = !inspeccionarItem;
        if (ficha != null && ficha.tipo != TipoMaletin.Narrativo && Boton(new Rect(x + 154, detalle.yMax - 48, 140, 36), "USAR"))
        {
            var jugador = FindAnyObjectByType<PlayerInteractor>();
            var servicio = InventoryService.Instancia;
            if (jugador != null && servicio != null && !servicio.IntentarUso(elegido.id, jugador.transform.position, CerrarPaneles, out string rechazo))
            { CerrarPaneles(); MostrarAviso(rechazo, Color.white); AudioManager.Error(); }
        }
        void Campo(string texto, GUIStyle estilo)
        {
            float h = Medir(texto, estilo, w);
            GUI.Label(new Rect(x, y, w, h), texto, estilo);
            y += h + 7;
        }
    }

    private bool ItemVisible(ItemInventario item)
    {
        if (item == null) return false;
        var def = CatalogoMaletin.Buscar(item.id);
        return categoriaMaletin < 0 || categoriaMaletin == (int)(def?.categoria ?? CategoriaMaletin.Mision);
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

        if (Boton(new Rect(area.x + 40, area.y + 360, area.width - 80, 42), "REINICIAR MISIONES"))
        {
            ProgressService.Instancia?.ReiniciarProgreso();
            SceneManager.LoadScene("01_ElPrimerDia");
            return;
        }

        if (Boton(new Rect(area.x + 40, area.y + 410, area.width - 80, 42), "SALIR AL MENÚ"))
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

    private void DibujarDialogo(float ancho, float alto)
    {
        float w = ancho * .70f, interior = w - 36f;
        float limite = alto * .30f;
        if (!Mathf.Approximately(dialogoAncho, interior) || !Mathf.Approximately(dialogoAlto, limite))
        {
            dialogoAncho = interior;
            dialogoAlto = limite;
            int minimo = 1, maximo = dialogo.Length - dialogoInicio, cabe = 1;
            while (minimo <= maximo)
            {
                int medio = (minimo + maximo) / 2;
                if (Medir(dialogo.Substring(dialogoInicio, medio), textoEstilo, interior) <= limite)
                { cabe = medio; minimo = medio + 1; }
                else maximo = medio - 1;
            }
            int fin = dialogoInicio + cabe;
            if (fin < dialogo.Length)
            {
                int espacio = fin;
                while (espacio > dialogoInicio && !char.IsWhiteSpace(dialogo[espacio])) espacio--;
                if (espacio > dialogoInicio) fin = espacio;
                if (fin > dialogoInicio + 1 && char.IsHighSurrogate(dialogo[fin - 1])) fin--;
            }
            dialogoPagina = dialogo.Substring(dialogoInicio, fin - dialogoInicio).Trim();
            while (fin < dialogo.Length && char.IsWhiteSpace(dialogo[fin])) fin++;
            dialogoSiguiente = fin;
        }
        if (ControlesTactiles.Activos)
        {
            const float espacioBoton = 64f;
            float x = (ancho - w) * .5f;
            float y = alto - AltoCaja(w, hablante, dialogoPagina, espacioBoton) - 25;
            DibujarCaja(x, y, w, hablante, dialogoPagina, espacioExtra: espacioBoton);
            if (Boton(new Rect(x + w - 214, alto - 85, 196, 48), "CONTINUAR  →"))
            {
                AudioManager.Interaccion();
                var lector = DialogueRunner.Instancia;
                if (lector != null && lector.Activo) lector.Avanzar();
                else if (!AvanzarPaginaDialogo()) OcultarDialogo();
            }
            return;
        }
        float h = AltoCaja(w, hablante, dialogoPagina, 20);
        DibujarCaja((ancho - w) * .5f, alto - h - 25, w, hablante, dialogoPagina, "E  /  ESPACIO  /  CLIC  ·  CONTINUAR");
    }

    private void DibujarBarraControles(float ancho, float alto)
    {
        var area = new Rect(ancho - 289, alto - 41, 267, 27);
        Rellenar(area, new Color(Fondo.r, Fondo.g, Fondo.b, .82f));
        var borde = new Color(.12f, .35f, .42f);
        Tecla("TAB", "Tickets", area.x + 7, area.y + 4, 36, borde);
        Tecla("I", "Inventario", area.x + 94, area.y + 4, 17, borde);
        Tecla("ESC", "Pausa", area.x + 181, area.y + 4, 36, borde);
    }

    private void Tecla(string tecla, string accion, float x, float y, float w, Color borde)
    {
        Rellenar(new Rect(x, y, w, 19), borde);
        Rellenar(new Rect(x + 1, y + 1, w - 2, 17), Fondo);
        GUI.Label(new Rect(x, y, w, 19), tecla, teclaEstilo);
        float anchoAccion = Mathf.Ceil(pequenoEstilo.CalcSize(new GUIContent(accion)).x) + 2;
        GUI.Label(new Rect(x + w + 2, y, anchoAccion, 19), accion, pequenoEstilo);
    }

    private void DibujarNotificacion(ColaAvisos cola, float x, float abajo, float ancho)
    {
        var aviso = cola.Actual;
        if (aviso == null) return;
        float f = Mathf.Clamp01(Mathf.Min(cola.Transcurrido, aviso.Duracion - cola.Transcurrido) / .24f);
        opacidadCaja = Mathf.SmoothStep(0, 1, f);
        var anterior = GUI.contentColor;
        GUI.contentColor = new Color(anterior.r, anterior.g, anterior.b, anterior.a * opacidadCaja);
        float h = AltoCaja(ancho, aviso.Titulo, aviso.Texto, 0, aviso.Icono);
        DibujarCaja(x, abajo - h + (1 - opacidadCaja) * 10, ancho, aviso.Titulo, aviso.Texto, null, aviso.Icono);
        GUI.contentColor = anterior;
        opacidadCaja = 1;
    }

    private static float Medir(string texto, GUIStyle estilo, float ancho) =>
        Mathf.Ceil(estilo.CalcHeight(new GUIContent(texto ?? string.Empty), ancho));

    private float AltoCaja(float ancho, string titulo, string texto, float pie = 0, Sprite icono = null)
    {
        float interior = ancho - 36 - (icono != null ? 42 : 0);
        float filas = Medir(texto, textoEstilo, interior);
        if (!string.IsNullOrEmpty(titulo)) filas += Medir(titulo, tituloEstilo, interior) + 4;
        return 24 + filas + pie;
    }

    private void DibujarCaja(float x, float y, float ancho, string titulo, string texto, string pie = null, Sprite icono = null, float espacioExtra = 0f)
    {
        var area = new Rect(x, y, ancho, AltoCaja(ancho, titulo, texto, (pie == null ? 0 : 20) + espacioExtra, icono));
        Panel(area, Cian, opacidadCaja);
        float izquierda = x + 18, interior = ancho - 36;
        if (icono != null)
        {
            DibujarSprite(new Rect(izquierda, y + 14, 32, 32), icono, opacidadCaja);
            izquierda += 42;
            interior -= 42;
        }
        y += 12;
        if (!string.IsNullOrEmpty(titulo))
        {
            float h = Medir(titulo, tituloEstilo, interior);
            GUI.Label(new Rect(izquierda, y, interior, h), titulo, tituloEstilo);
            y += h + 4;
        }
        float cuerpo = Medir(texto, textoEstilo, interior);
        GUI.Label(new Rect(izquierda, y, interior, cuerpo), texto, textoEstilo);
        if (pie != null) GUI.Label(new Rect(izquierda, y + cuerpo + 2, interior, 20), pie, detalleEstilo);
    }

    private static void DibujarSprite(Rect area, Sprite sprite, float alfa = 1f)
    {
        if (sprite == null) return;
        Rect r = sprite.rect;
        var textura = sprite.texture;
        float escala = Mathf.Min(area.width / r.width, area.height / r.height);
        var destino = new Rect(area.center.x - r.width * escala / 2f, area.center.y - r.height * escala / 2f,
            r.width * escala, r.height * escala);
        Color anterior = GUI.color;
        GUI.color = new Color(1, 1, 1, alfa);
        GUI.DrawTextureWithTexCoords(destino, textura, new Rect(r.x / textura.width, r.y / textura.height,
            r.width / textura.width, r.height / textura.height));
        GUI.color = anterior;
    }

    private sealed class ColaAvisos
    {
        public sealed class Mensaje { public string Titulo, Texto; public Sprite Icono; public float Duracion; }
        private readonly Queue<Mensaje> pendientes = new Queue<Mensaje>();
        public Mensaje Actual { get; private set; }
        public float Transcurrido { get; private set; }

        public void Encolar(string texto, string titulo, Sprite icono, float minimo, float maximo)
        {
            if (string.IsNullOrWhiteSpace(texto)) return;
            if (Actual?.Texto == texto) return;
            foreach (var pendiente in pendientes) if (pendiente.Texto == texto) return;
            pendientes.Enqueue(new Mensaje { Texto = texto, Titulo = titulo, Icono = icono,
                Duracion = Mathf.Clamp(2f + texto.Length / 27f, minimo, maximo) });
        }

        public void Actualizar(float delta)
        {
            if (Actual != null && (Transcurrido += delta) < Actual.Duracion) return;
            Actual = pendientes.Count > 0 ? pendientes.Dequeue() : null;
            Transcurrido = 0;
        }
    }

    private static void Panel(Rect area, Color acento, float opacidad = 1f)
    {
        Rellenar(new Rect(area.x + 5, area.y + 6, area.width, area.height), new Color(0, 0, 0, .45f * opacidad));
        Rellenar(area, new Color(Fondo.r, Fondo.g, Fondo.b, Fondo.a * opacidad));
        acento.a *= opacidad;
        Rellenar(new Rect(area.x, area.y, 4, area.height), acento);
        Rellenar(new Rect(area.x, area.y, area.width, 2), acento);
        Rellenar(new Rect(area.x + 4, area.yMax - 2, area.width - 4, 2), new Color(.12f, .35f, .42f, opacidad));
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
        teclaEstilo = new GUIStyle(detalleEstilo)
        {
            alignment = TextAnchor.MiddleCenter, wordWrap = false, padding = new RectOffset()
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
