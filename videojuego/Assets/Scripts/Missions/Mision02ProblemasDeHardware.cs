using UnityEngine;

/// <summary>
/// Misión 02 — Problemas de hardware.
///
/// Alex llega al taller de reparación con los equipos de Contabilidad que dejó el
/// corte de energía del día anterior. El caso se resuelve como en el mundo real:
/// desenergizar antes de abrir, inspeccionar el interior, identificar la causa,
/// sustituir la fuente de alimentación y verificar el arranque antes de que Martín
/// cierre el ticket TKT-2001.
///
/// Cada paso exige una acción real del jugador: dos decisiones técnicas, retirar la
/// pieza de la estantería, instalarla en el equipo y comprobar el arranque.
/// </summary>
public sealed class Mision02ProblemasDeHardware : MonoBehaviour
{
    private enum Fase
    {
        Introduccion,
        BuscarMarco,
        DiagnosticoSeguridad,
        DiagnosticoCausa,
        RecogerRepuesto,
        InstalarFuente,
        VerificarArranque,
        ReportarAMartin,
        Completada
    }

    private const string IdMision = "M02";
    private const string TicketEquipo = "TKT-2001";
    private const string ItemFuente = "fuente_alimentacion";
    private const string AvisoFaltaFuente = "Necesitas una fuente de alimentación de repuesto para continuar";
    private const string ClaveRedes = "redes_desbloqueado";

    private const string ObjSeguridad = "Equipo desenergizado antes de abrirlo";
    private const string ObjCausa = "Causa identificada: fuente de alimentación dañada";
    private const string ObjRepuesto = "Fuente de repuesto retirada de la estantería";
    private const string ObjInstalada = "Fuente de repuesto instalada";
    private const string ObjVerificado = "Equipo encendido y verificado";

    [Header("Datos")]
    [SerializeField] private MissionDefinition definicion;

    [Header("Referencias del taller")]
    [SerializeField] private NpcInteractable marco;
    [SerializeField] private NpcInteractable martin;
    [SerializeField] private BrokenComputer equipo;
    [SerializeField] private ObjetoExaminable estanteria;

    private Fase fase = Fase.Introduccion;
    private bool esperandoSiguiente;
    private readonly Color colorAlerta = new Color(1f, 0.46f, 0.42f);

    private string Titulo => definicion != null
        ? "MISIÓN " + definicion.numero + " — " + definicion.titulo
        : "MISIÓN 02 — PROBLEMAS DE HARDWARE";

    // ------------------------------------------------------------ Arranque

    void Start()
    {
        if (marco != null) marco.Interactuado += AlHablarMarco;
        if (martin != null) martin.Interactuado += AlHablarMartin;
        if (equipo != null) { equipo.AlInteractuar += AlInteractuarEquipo; equipo.EstablecerTextoInteraccion("Revisar el equipo del taller"); }
        if (estanteria != null) estanteria.AlExaminar += AlExaminarEstanteria;
        var maletin = InventoryService.Instancia;
        maletin?.RegistrarUso(equipo, ItemFuente, () => fase == Fase.InstalarFuente, AlInteractuarEquipo);
        maletin?.RegistrarUso(equipo, "multimetro", () => fase == Fase.DiagnosticoCausa, AlInteractuarEquipo);
        maletin?.RegistrarUso(equipo, "destornillador", () => fase == Fase.DiagnosticoCausa, AlInteractuarEquipo);

        GameUI.Instancia?.ConfigurarJugador("Alex");

        var progreso = ProgressService.Instancia;
        if (progreso != null && progreso.MisionCompletada(IdMision))
        {
            RestaurarCompletada();
            return;
        }

        var ticket = TicketService.Instancia != null ? TicketService.Instancia.Obtener(TicketEquipo) : null;
        if (ticket == null)
        {
            if (progreso != null && progreso.ObjetivoHecho(IdMision + "_intro"))
            {
                fase = Fase.BuscarMarco;
                PedirMarco();
            }
            else MostrarIntroduccion();
            return;
        }

        RestaurarDesdeTicket(ticket);
    }

    void OnDestroy()
    {
        if (marco != null) marco.Interactuado -= AlHablarMarco;
        if (martin != null) martin.Interactuado -= AlHablarMartin;
        if (equipo != null) equipo.AlInteractuar -= AlInteractuarEquipo;
        if (estanteria != null) estanteria.AlExaminar -= AlExaminarEstanteria;
    }

    private void MostrarIntroduccion()
    {
        fase = Fase.Introduccion;
        PedirMarco();

        if (GameUI.Instancia == null) return;

        GameUI.Instancia.MostrarBanner("DÍA 2 — PROBLEMAS DE HARDWARE",
            "Martes, 09:00. Los equipos de Contabilidad llegaron al taller de reparación.\n" +
            "Huele a plástico quemado: hay que diagnosticar antes de reemplazar cualquier pieza.",
            () =>
            {
                fase = Fase.BuscarMarco;
                ProgressService.Instancia?.MarcarObjetivo(IdMision + "_intro");
                PedirMarco();
            });
    }

    private void PedirMarco()
    {
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Ve al taller de reparación y habla con Marco.");
    }

    /// <summary>Reconstruye el punto del diagnóstico a partir de los objetivos del ticket.</summary>
    private void RestaurarDesdeTicket(TicketData ticket)
    {
        if (ticket.estado == EstadoTicket.Resuelto)
        {
            RestaurarCompletada();
            return;
        }

        if (ticket.TieneObjetivo(ObjVerificado))
        {
            equipo?.Encender();
            fase = Fase.ReportarAMartin;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Reporta la solución a Martín en recepción.");
            return;
        }

        if (ticket.TieneObjetivo(ObjInstalada))
        {
            equipo?.MarcarDiagnosticada();
            fase = Fase.VerificarArranque;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Enciende el equipo y comprueba que arranca.");
            return;
        }

        if (InventoryService.Instancia != null && InventoryService.Instancia.Contiene(ItemFuente))
        {
            equipo?.MarcarDiagnosticada();
            fase = Fase.InstalarFuente;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Instala la fuente de repuesto en el equipo del taller.");
            return;
        }

        if (ticket.TieneObjetivo(ObjCausa))
        {
            equipo?.MarcarDiagnosticada();
            fase = Fase.RecogerRepuesto;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Retira una fuente de repuesto de la estantería del taller.");
            return;
        }

        if (ticket.TieneObjetivo(ObjSeguridad))
        {
            fase = Fase.DiagnosticoCausa;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Inspecciona el interior del equipo e identifica la causa.");
            return;
        }

        fase = Fase.DiagnosticoSeguridad;
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Desenergiza el equipo antes de abrir el gabinete.");
    }

    private void RestaurarCompletada()
    {
        fase = Fase.Completada;
        esperandoSiguiente = true;
        equipo?.Encender();
        GameUI.Instancia?.MostrarObjetivo("SIGUIENTE REPORTE",
            "Habla con Martín para recibir el siguiente reporte.");
    }

    // -------------------------------------------------------------- Marco

    private void AlHablarMarco(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.Introduccion:
            case Fase.BuscarMarco:
                EncargoDeMarco();
                break;
            case Fase.Completada:
                DialogoSuelto("Marco", "El equipo quedó estable. Buen diagnóstico, Alex.");
                break;
            default:
                DialogoSuelto("Marco", PistaDeMarco());
                break;
        }
    }

    private void EncargoDeMarco()
    {
        if (DialogueRunner.Instancia == null)
        {
            AlCerrarEncargo();
            return;
        }

        DialogueRunner.Instancia.Reproducir(new[]
        {
            new DialogueLine("Marco", "Alex, llegaste justo. Tres equipos de Contabilidad murieron con el corte de energía de ayer."),
            new DialogueLine("Marco", "Dos volvieron a encender, pero el de la mesa no responde y huele a plástico quemado."),
            new DialogueLine("Marco", "Regla del taller: nunca abras un equipo con olor a quemado si sigue conectado."),
            new DialogueLine("Marco", "Revisa la fuente antes de cambiar cualquier pieza y avísame cuando esté estable.")
        }, AlCerrarEncargo);
    }

    private void AlCerrarEncargo()
    {
        fase = Fase.DiagnosticoSeguridad;
        CrearTicketEquipo();

        if (MissionService.Instancia != null)
            MissionService.Instancia.EstablecerEstado(IdMision, MissionStatus.EnProgreso);

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Desenergiza el equipo antes de abrir el gabinete.");
        GameUI.Instancia?.MostrarToast("Ticket TKT-2001 asignado: equipo con olor a quemado.");
    }

    private void CrearTicketEquipo()
    {
        var tickets = TicketService.Instancia;
        if (tickets == null) return;

        tickets.Crear(TicketEquipo, "Equipo con olor a quemado", "Marco",
            "Taller de reparación · Oficina 1",
            "Tras el corte de energía, una computadora de Contabilidad no enciende y desprende olor a plástico quemado.",
            PrioridadTicket.Alta,
            definicion != null ? definicion.recompensaXp : 125,
            10,
            "Computadora de escritorio · Contabilidad");
        tickets.CambiarEstado(TicketEquipo, EstadoTicket.EnInvestigacion);
    }

    private string PistaDeMarco()
    {
        switch (fase)
        {
            case Fase.DiagnosticoSeguridad:
                return "Antes de tocar nada: desconecta el equipo de la corriente.";
            case Fase.DiagnosticoCausa:
                return "Si huele a quemado y no da señal de vida, revisa la fuente de alimentación.";
            case Fase.RecogerRepuesto:
                return "Las fuentes de repuesto están en la estantería, junto a las memorias y los discos.";
            case Fase.InstalarFuente:
                return "Coloca la fuente nueva, conecta los cables y cierra el gabinete antes de probar.";
            case Fase.VerificarArranque:
                return "Falta la prueba de arranque: enciende el equipo y mira si pasa el POST.";
            case Fase.ReportarAMartin:
                return "El equipo ya funciona. Lleva el informe a Martín para que cierre el ticket.";
            default:
                return "Documenta la causa y la pieza sustituida; eso es lo que hace útil un diagnóstico.";
        }
    }

    // -------------------------------------------------------------- Martín

    private void AlHablarMartin(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.ReportarAMartin:
                CierreDeMartin();
                break;
            case Fase.Completada:
                if (esperandoSiguiente) DespedidaYSiguiente();
                else DialogoSuelto("Martín", "El ticket del taller ya está cerrado.");
                break;
            default:
                DialogoSuelto("Martín", "El taller está en la Oficina 1. Marco te espera con el equipo reportado.");
                break;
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
            new DialogueLine("Martín", "Marco me pasó el resumen: desenergizaste, inspeccionaste y cambiaste la fuente."),
            new DialogueLine("Martín", "Verificaste el arranque antes de cerrar el caso. Otra cosa: " + CampanaNovaTech.Pista(1))
        }, CerrarTicketYCompletar);
    }

    private void CerrarTicketYCompletar()
    {
        TicketService.Instancia?.Resolver(TicketEquipo,
            "Fuente de alimentación dañada (capacitores hinchados) tras el corte de energía. " +
            "Se sustituyó la fuente y se verificó el arranque del equipo.", true);

        var progreso = ProgressService.Instancia;
        if (progreso != null)
        {
            progreso.OtorgarInsignia(definicion != null ? definicion.insigniaId : "mision_02");
            progreso.MarcarObjetivo(ClaveRedes);
            progreso.MarcarMisionCompletada(IdMision);
            progreso.Guardar();
        }

        MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Completada);

        fase = Fase.Completada;
        esperandoSiguiente = true;

        int xp = definicion != null ? definicion.recompensaXp : 125;
        GameUI.Instancia?.MostrarObjetivo("SIGUIENTE REPORTE",
            "Habla con Martín para recibir el siguiente reporte.");
        AudioManager.Exito();
        GameUI.Instancia?.MostrarBanner("¡MISIÓN 02 COMPLETADA!",
            "TKT-2001 cerrado: fuente de alimentación sustituida y arranque verificado.\n" +
            "+" + xp + " XP   ·   +10 reputación   ·   Laboratorio de redes desbloqueado\n" +
            "Pista 2/4 archivada. Habla con Martín para continuar.",
            null);
    }

    private void DespedidaYSiguiente()
    {
        var lineas = new[]
        {
            new DialogueLine("Martín", "Con el taller en orden, pasamos al siguiente problema: una oficina se quedó sin conexión."),
            new DialogueLine("Martín", "Sofía te espera en su oficina. Ella te contará qué dejó de funcionar y qué hay que comprobar en el laboratorio de redes antes de escalar el caso.")
        };

        if (DialogueRunner.Instancia != null) DialogueRunner.Instancia.Reproducir(lineas, CargarSiguiente);
        else CargarSiguiente();
    }

    private void CargarSiguiente()
    {
        const string siguiente = "03_SinConexion";
        if (Application.CanStreamedLevelBeLoaded(siguiente)) TransicionArea.Cargar(siguiente);
        else GameUI.Instancia?.MostrarAviso("El laboratorio de redes todavía no está disponible.", Color.white);
    }

    // -------------------------------------------------------------- Equipo

    private void AlInteractuarEquipo()
    {
        switch (fase)
        {
            case Fase.DiagnosticoSeguridad:
                PreguntarSeguridad();
                break;
            case Fase.DiagnosticoCausa:
                PreguntarCausa();
                break;
            case Fase.RecogerRepuesto:
                GameUI.Instancia?.MostrarAviso(
                    AvisoFaltaFuente, Color.white);
                break;
            case Fase.InstalarFuente:
                InstalarFuente();
                break;
            case Fase.VerificarArranque:
                VerificarArranque();
                break;
            case Fase.ReportarAMartin:
                GameUI.Instancia?.MostrarAviso(
                    "El equipo está operativo. Reporta la solución a Martín en recepción.", Color.white);
                break;
            default:
                DialogoSuelto("Alex", "El equipo del taller está encendido y estable.");
                break;
        }
    }

    private void PreguntarSeguridad()
    {
        GameUI.Instancia?.MostrarDecision(
            "El equipo no responde y huele a plástico quemado. ¿Qué haces primero?",
            new[]
            {
                "Desconectarlo de la corriente y abrir el gabinete",
                "Encenderlo otra vez para confirmar la falla",
                "Cambiar la placa base directamente"
            },
            EvaluarSeguridad);
    }

    private void EvaluarSeguridad(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Nunca abras un equipo con olor a quemado mientras siga conectado: primero se corta la energía.",
                colorAlerta);
            return;
        }

        equipo?.MarcarDiagnosticada();
        fase = Fase.DiagnosticoCausa;

        TicketService.Instancia?.MarcarObjetivo(TicketEquipo, ObjSeguridad);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_seguridad");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Inspecciona el interior del equipo e identifica la causa.");
        GameUI.Instancia?.MostrarToast("Equipo desenergizado. Ya puedes inspeccionar los componentes sin riesgo.");
    }

    private void PreguntarCausa()
    {
        GameUI.Instancia?.MostrarDecision(
            "Con el gabinete abierto, ¿qué componente explica el olor a quemado y la falta de respuesta?",
            new[]
            {
                "La fuente de alimentación: capacitores hinchados y olor a quemado",
                "La memoria RAM: hay que volver a asentarla",
                "El disco SSD: el sistema no arranca"
            },
            EvaluarCausa);
    }

    private void EvaluarCausa(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "El síntoma es eléctrico: olor a quemado y ninguna respuesta al pulsar el botón. Revisa la fuente.",
                colorAlerta);
            return;
        }

        fase = Fase.RecogerRepuesto;

        TicketService.Instancia?.MarcarObjetivo(TicketEquipo, ObjCausa);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_causa");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Retira una fuente de repuesto de la estantería del taller.");
        GameUI.Instancia?.MostrarToast("Diagnóstico: fuente de alimentación dañada. Necesitas una de repuesto.");
    }

    private void AlExaminarEstanteria()
    {
        if (fase == Fase.RecogerRepuesto)
        {
            InventoryService.Instancia?.Agregar(ItemFuente, "Fuente de repuesto",
                "Fuente de alimentación de 500 W para equipos de escritorio del taller. Sustituye a la unidad dañada.");

            fase = Fase.InstalarFuente;
            TicketService.Instancia?.MarcarObjetivo(TicketEquipo, ObjRepuesto);

            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Instala la fuente de repuesto en el equipo del taller.");
            GameUI.Instancia?.MostrarToast("Fuente de repuesto añadida al inventario.");
            return;
        }

        if (fase == Fase.InstalarFuente || fase == Fase.VerificarArranque || fase == Fase.ReportarAMartin ||
            fase == Fase.Completada)
        {
            GameUI.Instancia?.MostrarToast("Ya tienes la pieza que necesitas; el resto queda como repuesto.");
            return;
        }

        GameUI.Instancia?.MostrarToast("No cambies piezas sin diagnosticar: primero revisa el equipo reportado.");
    }

    private void InstalarFuente()
    {
        var inventario = InventoryService.Instancia;
        if (inventario == null || !inventario.Contiene(ItemFuente))
        {
            GameUI.Instancia?.MostrarAviso(
                AvisoFaltaFuente, Color.white);
            return;
        }

        inventario.Quitar(ItemFuente);
        fase = Fase.VerificarArranque;

        TicketService.Instancia?.MarcarObjetivo(TicketEquipo, ObjInstalada);

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Enciende el equipo y comprueba que arranca.");
        GameUI.Instancia?.MostrarToast("Fuente instalada y cables conectados. Falta la prueba de arranque.");
    }

    private void VerificarArranque()
    {
        equipo?.Encender();
        fase = Fase.ReportarAMartin;

        TicketService.Instancia?.MarcarObjetivo(TicketEquipo, ObjVerificado);
        ProgressService.Instancia?.MarcarObjetivo(IdMision + "_verificado");

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Reporta la solución a Martín en recepción.");
        GameUI.Instancia?.MostrarToast("El equipo arranca y pasa el POST. Falta documentar el cierre.");
    }

    private void DialogoSuelto(string hablante, string texto)
    {
        if (DialogueRunner.Instancia != null)
            DialogueRunner.Instancia.Reproducir(new[] { new DialogueLine(hablante, texto) });
        else
            GameUI.Instancia?.MostrarAviso(texto, Color.white);
    }
}
