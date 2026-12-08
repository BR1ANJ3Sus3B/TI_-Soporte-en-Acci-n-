using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Misión 04 — Código rojo.
///
/// Los servidores amanecieron cifrados y con un mensaje de rescate. Alex aplica el
/// protocolo de incidente crítico: contiene el equipo, identifica el vector, recupera
/// el respaldo verificado y comprueba los servicios antes de que Martín cierre el
/// ticket TKT-4001.
///
/// Cada paso exige una acción real del jugador: tres decisiones técnicas, retirar el
/// respaldo del armario y verificar el servidor tras la restauración.
/// </summary>
public sealed class Mision04CodigoRojo : MonoBehaviour
{
    private enum Fase
    {
        Introduccion,
        BuscarMartin,
        Contener,
        IdentificarVector,
        RecogerRespaldo,
        Restaurar,
        VerificarServicios,
        ReportarMartin,
        Completada
    }

    private const string IdMision = "M04";
    private const string TicketCritico = "TKT-4001";
    private const string ItemRespaldo = "respaldo_verificado";
    private const string ClaveCaso = "caso_cerrado";

    private const string ObjContenido = "Servidor aislado de la red";
    private const string ObjVector = "Vector identificado: adjunto de phishing";
    private const string ObjRespaldo = "Respaldo verificado retirado del armario";
    private const string ObjRestaurado = "Servidor restaurado desde el respaldo";
    private const string ObjVerificado = "Servicios comprobados tras la restauración";

    [Header("Datos")]
    [SerializeField] private MissionDefinition definicion;

    [Header("Referencias del área de servidores")]
    [SerializeField] private NpcInteractable martin;
    [SerializeField] private NpcInteractable richard;
    [SerializeField] private BrokenComputer servidor;
    [SerializeField] private BrokenComputer consola;
    [SerializeField] private ObjetoExaminable armarioRespaldo;

    private Fase fase = Fase.Introduccion;
    private bool esperandoSiguiente;
    private readonly Color colorAlerta = new Color(1f, 0.46f, 0.42f);

    private string Titulo => definicion != null
        ? "MISIÓN " + definicion.numero + " — " + definicion.titulo
        : "MISIÓN 04 — CÓDIGO ROJO";

    // ------------------------------------------------------------ Arranque

    void Start()
    {
        if (martin != null) martin.Interactuado += AlHablarMartin;
        if (richard != null) richard.Interactuado += AlHablarRichard;
        if (servidor != null) { servidor.AlInteractuar += AlInteractuarServidor; servidor.EstablecerTextoInteraccion("Revisar el servidor crítico"); }
        if (consola != null) { consola.AlInteractuar += AlInteractuarConsola; consola.EstablecerTextoInteraccion("Usar la consola de respaldo"); }
        if (armarioRespaldo != null) armarioRespaldo.AlExaminar += AlExaminarArmario;

        GameUI.Instancia?.ConfigurarJugador("Alex");

        var progreso = ProgressService.Instancia;
        if (progreso != null && progreso.MisionCompletada(IdMision))
        {
            RestaurarCompletada();
            return;
        }

        var ticket = TicketService.Instancia != null ? TicketService.Instancia.Obtener(TicketCritico) : null;
        if (ticket == null)
        {
            if (progreso != null && progreso.ObjetivoHecho(IdMision + "_intro"))
            {
                fase = Fase.BuscarMartin;
                PedirMartin();
            }
            else MostrarIntroduccion();
            return;
        }

        RestaurarDesdeTicket(ticket);
    }

    void OnDestroy()
    {
        if (martin != null) martin.Interactuado -= AlHablarMartin;
        if (richard != null) richard.Interactuado -= AlHablarRichard;
        if (servidor != null) servidor.AlInteractuar -= AlInteractuarServidor;
        if (consola != null) consola.AlInteractuar -= AlInteractuarConsola;
        if (armarioRespaldo != null) armarioRespaldo.AlExaminar -= AlExaminarArmario;
    }

    private void MostrarIntroduccion()
    {
        fase = Fase.Introduccion;
        PedirMartin();

        if (GameUI.Instancia == null) return;

        GameUI.Instancia.MostrarBanner("DÍA 4 — CÓDIGO ROJO",
            "Jueves, 07:40. Los servidores amanecieron cifrados y la red interna está en rojo.\n" +
            "Hay un mensaje de rescate en pantalla: esto es un incidente crítico.",
            () =>
            {
                fase = Fase.BuscarMartin;
                ProgressService.Instancia?.MarcarObjetivo(IdMision + "_intro");
                PedirMartin();
            });
    }

    private void PedirMartin()
    {
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Habla con Martín en recepción: hay un incidente crítico activo.");
    }

    /// <summary>Reconstruye el punto del incidente a partir de los objetivos del ticket.</summary>
    private void RestaurarDesdeTicket(TicketData ticket)
    {
        if (ticket.estado == EstadoTicket.Resuelto)
        {
            RestaurarCompletada();
            return;
        }

        if (ticket.TieneObjetivo(ObjVerificado))
        {
            servidor?.Encender();
            consola?.Encender();
            fase = Fase.ReportarMartin;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Reporta el cierre del incidente a Martín en recepción.");
            return;
        }

        if (ticket.TieneObjetivo(ObjRestaurado))
        {
            servidor?.MarcarDiagnosticada();
            consola?.Encender();
            fase = Fase.VerificarServicios;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Comprueba en el servidor que los servicios responden.");
            return;
        }

        if (InventoryService.Instancia != null && InventoryService.Instancia.Contiene(ItemRespaldo))
        {
            servidor?.MarcarDiagnosticada();
            fase = Fase.Restaurar;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Restaura el servidor desde el respaldo con la consola.");
            return;
        }

        if (ticket.TieneObjetivo(ObjVector))
        {
            servidor?.MarcarDiagnosticada();
            fase = Fase.RecogerRespaldo;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Retira el respaldo verificado del armario del área de servidores.");
            return;
        }

        if (ticket.TieneObjetivo(ObjContenido))
        {
            servidor?.MarcarDiagnosticada();
            fase = Fase.IdentificarVector;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Identifica cómo entró el ataque al servidor.");
            return;
        }

        fase = Fase.Contener;
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Contén el incidente: aísla el servidor afectado.");
    }

    private void RestaurarCompletada()
    {
        fase = Fase.Completada;
        esperandoSiguiente = true;
        servidor?.Encender();
        consola?.Encender();
        GameUI.Instancia?.MostrarObjetivo("INCIDENTE CERRADO",
            "Habla con Martín para cerrar el día.");
    }

    // -------------------------------------------------------------- Martín

    private void AlHablarMartin(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.Introduccion:
            case Fase.BuscarMartin:
                EncargoDeMartin();
                break;
            case Fase.ReportarMartin:
                CierreDeMartin();
                break;
            case Fase.Completada:
                if (esperandoSiguiente) Despedida();
                else DialogoSuelto("Martín", "El incidente quedó documentado. Fue un día duro.");
                break;
            default:
                DialogoSuelto("Martín", PistaDeMartin());
                break;
        }
    }

    private void EncargoDeMartin()
    {
        if (DialogueRunner.Instancia == null)
        {
            AlCerrarEncargo();
            return;
        }

        DialogueRunner.Instancia.Reproducir(new[]
        {
            new DialogueLine("Martín", "Alex, tenemos un código rojo: los servidores amanecieron cifrados."),
            new DialogueLine("Martín", "En pantalla hay un mensaje que pide un pago para devolver los archivos. No se paga."),
            new DialogueLine("Martín", "Richard está en el área de servidores. Sigue el protocolo de incidente crítico y no improvises."),
            new DialogueLine("Martín", "Necesito el servicio restaurado y el informe documentado antes de abrir el edificio.")
        }, AlCerrarEncargo);
    }

    private void AlCerrarEncargo()
    {
        fase = Fase.Contener;
        CrearTicketCritico();

        if (MissionService.Instancia != null)
            MissionService.Instancia.EstablecerEstado(IdMision, MissionStatus.EnProgreso);

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Contén el incidente: aísla el servidor afectado.");
        GameUI.Instancia?.MostrarToast("Ticket TKT-4001 abierto con prioridad CRÍTICA.");
    }

    private void CrearTicketCritico()
    {
        var tickets = TicketService.Instancia;
        if (tickets == null) return;

        tickets.Crear(TicketCritico, "Servidores cifrados por ransomware", "Martín",
            "Área de servidores · Hall NE",
            "Los servidores amanecieron cifrados con un mensaje de rescate. La red interna está " +
            "en rojo y el servicio de archivos no responde.",
            PrioridadTicket.Critica,
            definicion != null ? definicion.recompensaXp : 125,
            10,
            "Servidor de archivos · Rack principal");
        tickets.CambiarEstado(TicketCritico, EstadoTicket.EnInvestigacion);
    }

    private string PistaDeMartin()
    {
        switch (fase)
        {
            case Fase.Contener:
                return "Primero se contiene: el servidor afectado se aísla de la red. Después se investiga.";
            case Fase.IdentificarVector:
                return "Mira los registros: casi siempre hay un correo con un adjunto que alguien abrió.";
            case Fase.RecogerRespaldo:
                return "El respaldo bueno es el del armario, el que está fuera de la red. No uses copias del propio servidor.";
            case Fase.Restaurar:
                return "La consola de respaldo está en el área de servidores. Restaura y espera a que termine.";
            case Fase.VerificarServicios:
                return "Antes de cantar victoria, comprueba los servicios y que no quede el ejecutable del rescate.";
            default:
                return "Documenta el vector, la contención y la restauración: eso es un informe de incidente.";
        }
    }

    private void CierreDeMartin()
    {
        if (DialogueRunner.Instancia == null)
        {
            CerrarTicketYCompletar();
            return;
        }

        DialogueRunner.Instancia.Reproducir(new[]
        {
            new DialogueLine("Martín", "Richard me pasó el parte: aislaste el servidor antes de tocar nada."),
            new DialogueLine("Martín", "Identificaste el adjunto del correo, restauraste el respaldo verificado y comprobaste los servicios."),
            new DialogueLine("Martín", "Esto es exactamente el protocolo. El caso queda cerrado y documentado.")
        }, CerrarTicketYCompletar);
    }

    private void CerrarTicketYCompletar()
    {
        TicketService.Instancia?.Resolver(TicketCritico,
            "Ransomware introducido por un adjunto de phishing. Se aisló el servidor, se restauró " +
            "desde el respaldo verificado fuera de línea y se comprobó que los servicios responden.", true);

        var progreso = ProgressService.Instancia;
        if (progreso != null)
        {
            progreso.OtorgarInsignia(definicion != null ? definicion.insigniaId : "mision_04");
            progreso.MarcarObjetivo(ClaveCaso);
            progreso.MarcarMisionCompletada(IdMision);
            progreso.Guardar();
        }

        MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Completada);

        fase = Fase.Completada;
        esperandoSiguiente = true;

        int xp = definicion != null ? definicion.recompensaXp : 125;
        GameUI.Instancia?.MostrarObjetivo("INCIDENTE CERRADO",
            "Habla con Martín para cerrar el día.");
        AudioManager.Exito();
        GameUI.Instancia?.MostrarBanner("¡MISIÓN 04 COMPLETADA!",
            "TKT-4001 cerrado: servidor aislado, respaldo restaurado y servicios verificados.\n" +
            "+" + xp + " XP   ·   +10 reputación   ·   Informe de incidente archivado\n" +
            "Habla con Martín para cerrar el día.",
            null);
    }

    private void Despedida()
    {
        var lineas = new[]
        {
            new DialogueLine("Martín", "El edificio vuelve a estar operativo. Hoy aprendiste lo que no enseña ningún manual."),
            new DialogueLine("Martín", "Cuando quieras, volvemos a la mesa de ayuda. NovaTech te necesita.")
        };

        if (DialogueRunner.Instancia != null) DialogueRunner.Instancia.Reproducir(lineas, VolverAlMenu);
        else VolverAlMenu();
    }

    private void VolverAlMenu()
    {
        const string menu = "MainMenu";
        if (Application.CanStreamedLevelBeLoaded(menu)) SceneManager.LoadScene(menu);
        else GameUI.Instancia?.MostrarAviso("No se encontró el menú principal.", Color.white);
    }

    // ------------------------------------------------------------- Richard

    private void AlHablarRichard(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.Completada:
                DialogoSuelto("Richard", "Los servicios responden y la red interna está limpia. Buen protocolo, Alex.");
                break;
            case Fase.Contener:
                DialogoSuelto("Richard", "El servidor afectado es el del rack principal. Aíslalo antes de mirar nada.");
                break;
            case Fase.IdentificarVector:
                DialogoSuelto("Richard", "En los registros de correo hay un adjunto sospechoso de la noche anterior.");
                break;
            case Fase.RecogerRespaldo:
                DialogoSuelto("Richard", "El respaldo bueno está en el armario, fuera de la red. El del servidor está cifrado.");
                break;
            case Fase.Restaurar:
                DialogoSuelto("Richard", "La consola de respaldo está junto al servidor. Restaurar tarda un poco.");
                break;
            case Fase.VerificarServicios:
                DialogoSuelto("Richard", "Comprueba los servicios en el servidor antes de dar el incidente por cerrado.");
                break;
            case Fase.ReportarMartin:
                DialogoSuelto("Richard", "Ya está todo arriba. Lleva el parte a Martín para cerrar el ticket.");
                break;
            default:
                DialogoSuelto("Richard", "El área de servidores es mi responsabilidad. En un incidente crítico, primero se contiene.");
                break;
        }
    }

    // ------------------------------------------------------------ Servidor

    private void AlInteractuarServidor()
    {
        switch (fase)
        {
            case Fase.Contener:
                PreguntarContencion();
                break;
            case Fase.IdentificarVector:
                PreguntarVector();
                break;
            case Fase.RecogerRespaldo:
                GameUI.Instancia?.MostrarAviso(
                    "El servidor está aislado y la copia local está cifrada: retira el respaldo del armario.", Color.white);
                break;
            case Fase.Restaurar:
                GameUI.Instancia?.MostrarAviso(
                    "La restauración se hace desde la consola de respaldo, no desde el servidor infectado.", Color.white);
                break;
            case Fase.VerificarServicios:
                VerificarServicios();
                break;
            case Fase.ReportarMartin:
                GameUI.Instancia?.MostrarAviso(
                    "Los servicios responden. Reporta el cierre del incidente a Martín.", Color.white);
                break;
            default:
                DialogoSuelto("Alex", "El servidor está restaurado y sin el ejecutable del rescate.");
                break;
        }
    }

    private void PreguntarContencion()
    {
        GameUI.Instancia?.MostrarDecision(
            "El servidor pide un rescate y el tráfico sigue subiendo. ¿Cuál es el primer paso?",
            new[] { "Aislarlo de la red: desconectar el cable de datos y el acceso compartido",
                "Reiniciarlo para ver si se arregla solo", "Reunir el pago para recuperar los archivos" },
            EvaluarContencion);
    }

    private void EvaluarContencion(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Primero se contiene: aislar el equipo corta la propagación. Reiniciar destruye rastros y pagar nunca se contempla.",
                colorAlerta);
            return;
        }

        servidor?.MarcarDiagnosticada();
        fase = Fase.IdentificarVector;

        TicketService.Instancia?.MarcarObjetivo(TicketCritico, ObjContenido);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_contenido");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Identifica cómo entró el ataque al servidor.");
        GameUI.Instancia?.MostrarToast("Servidor aislado: la propagación está contenida. Ahora se investiga el origen.");
    }

    private void PreguntarVector()
    {
        GameUI.Instancia?.MostrarDecision(
            "Con el equipo aislado, ¿qué explica el cifrado de los archivos?",
            new[] { "Un adjunto de un correo de proveedor falso, abierto en el servidor de archivos",
                "El aire acondicionado del rack", "Un cable de red mal ponchado" },
            EvaluarVector);
    }

    private void EvaluarVector(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "El cifrado no lo causa el clima ni un cable: revisa los registros de correo y ejecutables recientes.",
                colorAlerta);
            return;
        }

        fase = Fase.RecogerRespaldo;

        TicketService.Instancia?.MarcarObjetivo(TicketCritico, ObjVector);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_vector");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Retira el respaldo verificado del armario del área de servidores.");
        GameUI.Instancia?.MostrarToast("Vector identificado: adjunto de phishing ejecutado en el servidor.");
    }

    private void AlExaminarArmario()
    {
        if (fase == Fase.RecogerRespaldo)
        {
            InventoryService.Instancia?.Agregar(ItemRespaldo, "Respaldo verificado",
                "Cinta de respaldo semanal guardada fuera de línea. Verificada el viernes anterior al incidente.");

            fase = Fase.Restaurar;
            TicketService.Instancia?.MarcarObjetivo(TicketCritico, ObjRespaldo);

            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Restaura el servidor desde el respaldo con la consola.");
            GameUI.Instancia?.MostrarToast("Respaldo verificado añadido al inventario.");
            return;
        }

        if (fase == Fase.Restaurar || fase == Fase.VerificarServicios || fase == Fase.ReportarMartin ||
            fase == Fase.Completada)
        {
            GameUI.Instancia?.MostrarToast("Ya tienes el respaldo verificado; las copias locales están cifradas.");
            return;
        }

        GameUI.Instancia?.MostrarToast("No restaures a ciegas: primero contiene el incidente y encuentra la causa.");
    }

    // ------------------------------------------------------------- Consola

    private void AlInteractuarConsola()
    {
        switch (fase)
        {
            case Fase.Restaurar:
                PreguntarRestauracion();
                break;
            case Fase.Contener:
            case Fase.IdentificarVector:
            case Fase.RecogerRespaldo:
                GameUI.Instancia?.MostrarAviso(
                    "La consola necesita un respaldo verificado y el servidor ya contenido.", Color.white);
                break;
            case Fase.VerificarServicios:
                GameUI.Instancia?.MostrarAviso(
                    "La restauración terminó. Comprueba los servicios en el servidor.", Color.white);
                break;
            case Fase.ReportarMartin:
                GameUI.Instancia?.MostrarAviso(
                    "El respaldo quedó registrado en la consola. Reporta el cierre a Martín.", Color.white);
                break;
            default:
                DialogoSuelto("Alex", "La consola marca la última restauración como completada.");
                break;
        }
    }

    private void PreguntarRestauracion()
    {
        var inventario = InventoryService.Instancia;
        if (inventario == null || !inventario.Contiene(ItemRespaldo))
        {
            GameUI.Instancia?.MostrarAviso(
                "Necesitas el respaldo verificado. Está en el armario del área de servidores.", Color.white);
            return;
        }

        GameUI.Instancia?.MostrarDecision(
            "¿Desde dónde restauras el servidor?",
            new[] { "Desde el respaldo verificado del armario, fuera de línea",
                "Desde las copias internas del propio servidor", "Reinstalando el sistema y perdiendo los datos" },
            EvaluarRestauracion);
    }

    private void EvaluarRestauracion(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Las copias del servidor también están cifradas. Solo sirve el respaldo verificado y fuera de línea.",
                colorAlerta);
            return;
        }

        InventoryService.Instancia?.Quitar(ItemRespaldo);
        consola?.Encender();
        fase = Fase.VerificarServicios;

        TicketService.Instancia?.MarcarObjetivo(TicketCritico, ObjRestaurado);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_restaurado");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Comprueba en el servidor que los servicios responden.");
        GameUI.Instancia?.MostrarToast("Restauración completada desde el respaldo verificado. Falta la comprobación.");
    }

    private void VerificarServicios()
    {
        servidor?.Encender();
        fase = Fase.ReportarMartin;

        TicketService.Instancia?.MarcarObjetivo(TicketCritico, ObjVerificado);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_verificado");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Reporta el cierre del incidente a Martín en recepción.");
        GameUI.Instancia?.MostrarToast("Servicios activos y sin el ejecutable del rescate. Falta documentar.");
    }

    private void DialogoSuelto(string hablante, string texto)
    {
        if (DialogueRunner.Instancia != null)
            DialogueRunner.Instancia.Reproducir(new[] { new DialogueLine(hablante, texto) });
        else
            GameUI.Instancia?.MostrarAviso(texto, Color.white);
    }
}
