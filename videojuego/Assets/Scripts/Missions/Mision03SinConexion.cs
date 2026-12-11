using UnityEngine;

/// <summary>
/// Misión 03 — Sin conexión.
///
/// Sofía reporta que su equipo no navega desde el corte de energía. El caso se
/// resuelve como en el mundo real: comprobar las luces de enlace del switch,
/// identificar el puerto de la roseta, conectar el parche correcto y verificar la
/// salida con una prueba de conectividad antes de que Richard cierre el ticket
/// TKT-3001.
///
/// Cada paso exige una acción real del jugador: tres decisiones técnicas, retirar
/// el parche del panel y ejecutar la prueba en la terminal.
/// </summary>
public sealed class Mision03SinConexion : MonoBehaviour
{
    private enum Fase
    {
        Introduccion,
        BuscarSofia,
        DiagnosticoEnlace,
        RecogerParche,
        ConectarPuerto,
        ProbarConectividad,
        ReportarRichard,
        Completada
    }

    private const string IdMision = "M03";
    private const string TicketRed = "TKT-3001";
    private const string ItemParche = "parche_red";
    private const string ClaveServidores = "servidores_desbloqueado";

    private const string ObjEnlace = "Enlace revisado: el puerto de la oficina está sin luz";
    private const string ObjParche = "Parche de red retirado del panel";
    private const string ObjConectado = "Parche conectado al puerto 14 de la oficina";
    private const string ObjProbado = "Conectividad verificada con ping";

    [Header("Datos")]
    [SerializeField] private MissionDefinition definicion;

    [Header("Referencias del laboratorio de redes")]
    [SerializeField] private NpcInteractable sofia;
    [SerializeField] private NpcInteractable richard;
    [SerializeField] private BrokenComputer switchRed;
    [SerializeField] private BrokenComputer terminalRed;
    [SerializeField] private ObjetoExaminable panelParches;

    private Fase fase = Fase.Introduccion;
    private bool esperandoSiguiente;
    private readonly Color colorAlerta = new Color(1f, 0.46f, 0.42f);

    private string Titulo => definicion != null
        ? "MISIÓN " + definicion.numero + " — " + definicion.titulo
        : "MISIÓN 03 — SIN CONEXIÓN";

    // ------------------------------------------------------------ Arranque

    void Start()
    {
        if (sofia != null) sofia.Interactuado += AlHablarSofia;
        if (richard != null) richard.Interactuado += AlHablarRichard;
        if (switchRed != null) { switchRed.AlInteractuar += AlInteractuarSwitch; switchRed.EstablecerTextoInteraccion("Revisar el switch del laboratorio"); }
        if (terminalRed != null) { terminalRed.AlInteractuar += AlInteractuarTerminal; terminalRed.EstablecerTextoInteraccion("Usar la terminal de red"); }
        if (panelParches != null) panelParches.AlExaminar += AlExaminarPanel;
        var maletin = InventoryService.Instancia;
        maletin?.RegistrarUso(switchRed, ItemParche, () => fase == Fase.ConectarPuerto, AlInteractuarSwitch);
        maletin?.RegistrarUso(switchRed, "probador_cables", () => fase == Fase.DiagnosticoEnlace, AlInteractuarSwitch);
        maletin?.RegistrarUso(terminalRed, "laptop", () => fase == Fase.ProbarConectividad, AlInteractuarTerminal);

        GameUI.Instancia?.ConfigurarJugador("Alex");

        var progreso = ProgressService.Instancia;
        if (progreso != null && progreso.MisionCompletada(IdMision))
        {
            RestaurarCompletada();
            return;
        }

        var ticket = TicketService.Instancia != null ? TicketService.Instancia.Obtener(TicketRed) : null;
        if (ticket == null)
        {
            if (progreso != null && progreso.ObjetivoHecho(IdMision + "_intro"))
            {
                fase = Fase.BuscarSofia;
                PedirSofia();
            }
            else MostrarIntroduccion();
            return;
        }

        RestaurarDesdeTicket(ticket);
    }

    void OnDestroy()
    {
        if (sofia != null) sofia.Interactuado -= AlHablarSofia;
        if (richard != null) richard.Interactuado -= AlHablarRichard;
        if (switchRed != null) switchRed.AlInteractuar -= AlInteractuarSwitch;
        if (terminalRed != null) terminalRed.AlInteractuar -= AlInteractuarTerminal;
        if (panelParches != null) panelParches.AlExaminar -= AlExaminarPanel;
    }

    private void MostrarIntroduccion()
    {
        fase = Fase.Introduccion;
        PedirSofia();

        if (GameUI.Instancia == null) return;

        GameUI.Instancia.MostrarBanner("DÍA 3 — SIN CONEXIÓN",
            "Miércoles, 09:00. La oficina de Sofía amaneció sin red: el equipo enciende,\n" +
            "pero no hay internet ni acceso a los servidores. Hay que seguir el cable.",
            () =>
            {
                fase = Fase.BuscarSofia;
                ProgressService.Instancia?.MarcarObjetivo(IdMision + "_intro");
                PedirSofia();
            });
    }

    private void PedirSofia()
    {
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Habla con Sofía en su oficina para registrar el reporte.");
    }

    /// <summary>Reconstruye el punto del diagnóstico a partir de los objetivos del ticket.</summary>
    private void RestaurarDesdeTicket(TicketData ticket)
    {
        if (ticket.estado == EstadoTicket.Resuelto)
        {
            RestaurarCompletada();
            return;
        }

        if (ticket.TieneObjetivo(ObjProbado))
        {
            switchRed?.Encender();
            terminalRed?.Encender();
            fase = Fase.ReportarRichard;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Reporta la solución a Richard en el laboratorio de redes.");
            return;
        }

        if (ticket.TieneObjetivo(ObjConectado))
        {
            switchRed?.MarcarDiagnosticada();
            fase = Fase.ProbarConectividad;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Ejecuta la prueba de conectividad en la terminal de red.");
            return;
        }

        if (InventoryService.Instancia != null && InventoryService.Instancia.Contiene(ItemParche))
        {
            switchRed?.MarcarDiagnosticada();
            fase = Fase.ConectarPuerto;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Conecta el parche al puerto correcto del switch.");
            return;
        }

        if (ticket.TieneObjetivo(ObjParche))
        {
            switchRed?.MarcarDiagnosticada();
            fase = Fase.ConectarPuerto;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Conecta el parche al puerto correcto del switch.");
            return;
        }

        if (ticket.TieneObjetivo(ObjEnlace))
        {
            switchRed?.MarcarDiagnosticada();
            fase = Fase.RecogerParche;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Retira un parche de red del panel del laboratorio.");
            return;
        }

        fase = Fase.DiagnosticoEnlace;
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Revisa el switch del laboratorio y localiza el puerto de la oficina.");
    }

    private void RestaurarCompletada()
    {
        fase = Fase.Completada;
        esperandoSiguiente = true;
        switchRed?.Encender();
        terminalRed?.Encender();
        GameUI.Instancia?.MostrarObjetivo("SIGUIENTE REPORTE",
            "Habla con Richard para recibir el siguiente reporte.");
    }

    // -------------------------------------------------------------- Sofía

    private void AlHablarSofia(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.Introduccion:
            case Fase.BuscarSofia:
                EncargoDeSofia();
                break;
            case Fase.Completada:
                DialogoSuelto("Sofía", "Ya navego y veo las carpetas compartidas. Gracias, Alex.");
                break;
            default:
                DialogoSuelto("Sofía", PistaDeSofia());
                break;
        }
    }

    private void EncargoDeSofia()
    {
        if (DialogueRunner.Instancia == null)
        {
            AlCerrarEncargo();
            return;
        }

        DialogueRunner.Instancia.Reproducir(new[]
        {
            new DialogueLine("Sofía", "Alex, mi equipo enciende, pero desde ayer no navega ni abre el servidor de archivos."),
            new DialogueLine("Sofía", "El icono de red dice «Sin conexión». No he tocado nada: el cable está donde siempre."),
            new DialogueLine("Sofía", "Richard está en el laboratorio de redes, en el ala noreste. Él conoce el cableado del piso."),
            new DialogueLine("Sofía", "Por favor, revisa el enlace antes de escalar el caso: necesito enviar el reporte de hoy.")
        }, AlCerrarEncargo);
    }

    private void AlCerrarEncargo()
    {
        fase = Fase.DiagnosticoEnlace;
        CrearTicketRed();

        if (MissionService.Instancia != null)
            MissionService.Instancia.EstablecerEstado(IdMision, MissionStatus.EnProgreso);

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Revisa el switch del laboratorio y localiza el puerto de la oficina.");
        GameUI.Instancia?.MostrarToast("Ticket TKT-3001 asignado: oficina de Sofía sin conectividad.");
    }

    private void CrearTicketRed()
    {
        var tickets = TicketService.Instancia;
        if (tickets == null) return;

        tickets.Crear(TicketRed, "Oficina sin conectividad", "Sofía",
            "Oficina S1 · Soporte",
            "El equipo de Sofía enciende pero no navega ni accede al servidor de archivos. " +
            "El icono del sistema indica «Sin conexión» desde el corte de energía.",
            PrioridadTicket.Alta,
            definicion != null ? definicion.recompensaXp : 125,
            10,
            "Puesto de trabajo · Oficina S1");
        tickets.CambiarEstado(TicketRed, EstadoTicket.EnInvestigacion);
    }

    private string PistaDeSofia()
    {
        switch (fase)
        {
            case Fase.DiagnosticoEnlace:
                return "El switch del laboratorio está en el ala noreste. Empieza por sus luces.";
            case Fase.RecogerParche:
                return "En el laboratorio hay un panel con parches de repuesto, junto a la estantería.";
            case Fase.ConectarPuerto:
                return "No conectes a un puerto al azar: cada roseta tiene su número y su VLAN.";
            case Fase.ProbarConectividad:
                return "La terminal de red está en el laboratorio. Comprueba la salida antes de dar nada por bueno.";
            case Fase.ReportarRichard:
                return "El enlace ya está arriba. Richard cierra el ticket desde el laboratorio.";
            default:
                return "Documenta el puerto y el parche usado: eso ahorra la próxima incidencia.";
        }
    }

    // ------------------------------------------------------------- Richard

    private void AlHablarRichard(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.ReportarRichard:
                CierreDeRichard();
                break;
            case Fase.Completada:
                if (esperandoSiguiente) DespedidaYSiguiente();
                else DialogoSuelto("Richard", "El enlace de la oficina quedó estable. Buen trabajo con el cableado.");
                break;
            case Fase.DiagnosticoEnlace:
                DialogoSuelto("Richard", "El switch del laboratorio está junto al rack. Sus luces te dicen qué puerto está caído.");
                break;
            default:
                DialogoSuelto("Richard", "Aquí mando yo el laboratorio. Si sigues la línea, la oficina de Sofía sale de aquí.");
                break;
        }
    }

    private void CierreDeRichard()
    {
        if (DialogueRunner.Instancia == null)
        {
            CerrarTicketYCompletar();
            return;
        }

        DialogueRunner.Instancia.Reproducir(new[]
        {
            new DialogueLine("Richard", "Sofía me confirmó que ya navega. ¿Qué encontraste en el switch?"),
            new DialogueLine("Richard", "Sin enlace en el puerto y el parche de la roseta desconectado: eso explica el «Sin conexión»."),
            new DialogueLine("Richard", "La conexión está reparada. Pero hay algo raro en el registro: " + CampanaNovaTech.Pista(2))
        }, CerrarTicketYCompletar);
    }

    private void CerrarTicketYCompletar()
    {
        TicketService.Instancia?.Resolver(TicketRed,
            "Parche de la roseta desconectado del puerto 14 del switch y sin enlace. " +
            "Se conectó el parche correcto en la VLAN de oficinas y se verificó con ping al gateway.", true);

        var progreso = ProgressService.Instancia;
        if (progreso != null)
        {
            progreso.OtorgarInsignia(definicion != null ? definicion.insigniaId : "mision_03");
            progreso.MarcarObjetivo(ClaveServidores);
            progreso.MarcarMisionCompletada(IdMision);
            progreso.Guardar();
        }

        MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Completada);

        fase = Fase.Completada;
        esperandoSiguiente = true;

        int xp = definicion != null ? definicion.recompensaXp : 125;
        GameUI.Instancia?.MostrarObjetivo("SIGUIENTE REPORTE",
            "Habla con Richard para recibir el siguiente reporte.");
        AudioManager.Exito();
        GameUI.Instancia?.MostrarBanner("¡MISIÓN 03 COMPLETADA!",
            "TKT-3001 cerrado: parche de red reconectado al puerto correcto y conectividad verificada.\n" +
            "+" + xp + " XP   ·   +10 reputación   ·   Área de servidores desbloqueada\n" +
            "Pista 3/4 archivada. Habla con Richard para continuar.",
            null);
    }

    private void DespedidaYSiguiente()
    {
        var lineas = new[]
        {
            new DialogueLine("Richard", "Con la red estable, ahora asciende el siguiente caso: es más grave."),
            new DialogueLine("Richard", "Durante la noche los servidores amanecieron cifrados con un mensaje de rescate."),
            new DialogueLine("Richard", "Martín te espera en recepción para activar el protocolo de incidente crítico.")
        };

        if (DialogueRunner.Instancia != null) DialogueRunner.Instancia.Reproducir(lineas, CargarSiguiente);
        else CargarSiguiente();
    }

    private void CargarSiguiente()
    {
        const string siguiente = "04_CodigoRojo";
        if (Application.CanStreamedLevelBeLoaded(siguiente)) TransicionArea.Cargar(siguiente);
        else GameUI.Instancia?.MostrarAviso("El área de servidores todavía no está disponible.", Color.white);
    }

    // -------------------------------------------------------------- Switch

    private void AlInteractuarSwitch()
    {
        switch (fase)
        {
            case Fase.DiagnosticoEnlace:
                PreguntarEnlace();
                break;
            case Fase.RecogerParche:
                GameUI.Instancia?.MostrarAviso(
                    "Ya sabes qué puerto falla. Trae primero un parche de repuesto del panel.", Color.white);
                break;
            case Fase.ConectarPuerto:
                PreguntarPuerto();
                break;
            case Fase.ProbarConectividad:
                GameUI.Instancia?.MostrarAviso(
                    "El parche está conectado. Verifica la salida desde la terminal de red.", Color.white);
                break;
            case Fase.ReportarRichard:
                GameUI.Instancia?.MostrarAviso(
                    "El puerto tiene enlace otra vez. Richard puede cerrar el ticket.", Color.white);
                break;
            default:
                DialogoSuelto("Alex", "El switch tiene el puerto de la oficina activo y estable.");
                break;
        }
    }

    private void PreguntarEnlace()
    {
        GameUI.Instancia?.MostrarDecision(
            "El equipo de Sofía marca «Sin conexión». ¿Qué compruebas primero en el laboratorio?",
            new[] { "Las luces de enlace del switch y el puerto de la roseta de la oficina",
                "Reiniciar el servidor de archivos", "Reinstalar los controladores de red del equipo" },
            EvaluarEnlace);
    }

    private void EvaluarEnlace(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Antes de tocar servidores o controladores, comprueba el enlace físico: luces del switch y puerto de la roseta.",
                colorAlerta);
            return;
        }

        switchRed?.MarcarDiagnosticada();
        fase = Fase.RecogerParche;

        TicketService.Instancia?.MarcarObjetivo(TicketRed, ObjEnlace);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_enlace");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Retira un parche de red del panel del laboratorio.");
        GameUI.Instancia?.MostrarToast("Puerto 14 sin luz de enlace: el parche de la roseta está desconectado.");
    }

    private void AlExaminarPanel()
    {
        if (fase == Fase.RecogerParche)
        {
            InventoryService.Instancia?.Agregar(ItemParche, "Parche de red",
                "Cable de par trenzado con conectores RJ45, etiquetado para la VLAN de oficinas.");

            fase = Fase.ConectarPuerto;
            TicketService.Instancia?.MarcarObjetivo(TicketRed, ObjParche);

            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Conecta el parche al puerto correcto del switch.");
            GameUI.Instancia?.MostrarToast("Parche de red añadido al inventario.");
            return;
        }

        if (fase == Fase.ConectarPuerto || fase == Fase.ProbarConectividad || fase == Fase.ReportarRichard ||
            fase == Fase.Completada)
        {
            GameUI.Instancia?.MostrarToast("Ya tienes el parche que necesitas; el resto queda como repuesto.");
            return;
        }

        GameUI.Instancia?.MostrarToast("No cambies cables sin diagnosticar: revisa primero el switch.");
    }

    private void PreguntarPuerto()
    {
        var inventario = InventoryService.Instancia;
        if (inventario == null || !inventario.Contiene(ItemParche))
        {
            GameUI.Instancia?.MostrarAviso(
                "Necesitas un parche de red. Está en el panel del laboratorio.", Color.white);
            return;
        }

        GameUI.Instancia?.MostrarDecision(
            "El puerto 14 está sin enlace. ¿Dónde conectas el parche de la oficina?",
            new[] { "En el puerto 14, el que corresponde a la roseta de la oficina",
                "En el primer puerto libre que encuentre", "En el puerto del router de invitados" },
            EvaluarPuerto);
    }

    private void EvaluarPuerto(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Cada roseta tiene su número y su VLAN. Un puerto libre al azar deja la oficina sin salida a la red interna.",
                colorAlerta);
            return;
        }

        InventoryService.Instancia?.Quitar(ItemParche);
        fase = Fase.ProbarConectividad;

        TicketService.Instancia?.MarcarObjetivo(TicketRed, ObjConectado);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_conectado");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Ejecuta la prueba de conectividad en la terminal de red.");
        GameUI.Instancia?.MostrarToast("Parche conectado al puerto 14. La luz de enlace parpadea en verde.");
    }

    // ------------------------------------------------------------ Terminal

    private void AlInteractuarTerminal()
    {
        switch (fase)
        {
            case Fase.ProbarConectividad:
                PreguntarPrueba();
                break;
            case Fase.DiagnosticoEnlace:
            case Fase.RecogerParche:
            case Fase.ConectarPuerto:
                GameUI.Instancia?.MostrarAviso(
                    "La terminal no arregla el cableado: primero deja el enlace bien conectado.", Color.white);
                break;
            case Fase.ReportarRichard:
                GameUI.Instancia?.MostrarAviso(
                    "La oficina responde al ping. Reporta el caso a Richard.", Color.white);
                break;
            default:
                DialogoSuelto("Alex", "La prueba de red sale limpia: 0 % de pérdida de paquetes.");
                break;
        }
    }

    private void PreguntarPrueba()
    {
        GameUI.Instancia?.MostrarDecision(
            "El parche ya está en el puerto 14. ¿Cómo confirmas que la oficina tiene salida?",
            new[] { "Renovar la IP con ipconfig y hacer ping al gateway de la red",
                "Cambiar la dirección IP a una al azar", "Reiniciar el equipo varias veces" },
            EvaluarPrueba);
    }

    private void EvaluarPrueba(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Para verificar una conexión se renueva la configuración y se hace ping al gateway; al azar solo se rompe otra vez.",
                colorAlerta);
            return;
        }

        switchRed?.Encender();
        terminalRed?.Encender();
        fase = Fase.ReportarRichard;

        TicketService.Instancia?.MarcarObjetivo(TicketRed, ObjProbado);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_probado");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Reporta la solución a Richard en el laboratorio de redes.");
        GameUI.Instancia?.MostrarToast("Ping al gateway correcto: la oficina vuelve a tener red. Falta documentar.");
    }

    private void DialogoSuelto(string hablante, string texto)
    {
        if (DialogueRunner.Instancia != null)
            DialogueRunner.Instancia.Reproducir(new[] { new DialogueLine(hablante, texto) });
        else
            GameUI.Instancia?.MostrarAviso(texto, Color.white);
    }
}
