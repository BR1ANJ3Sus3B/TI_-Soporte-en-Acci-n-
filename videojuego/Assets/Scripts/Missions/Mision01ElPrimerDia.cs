using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Misión 01 — El primer día.
///
/// Recorre la jornada completa de Alex en la sede de NovaTech: la intro narrativa, la
/// bienvenida de Martín, el ticket del cable de alimentación (TKT-1001) y el caso de
/// Bloq Mayús en la computadora de Sofía (TKT-1002). Cada paso exige una acción real
/// del jugador: diagnosticar, recoger el cable, instalarlo, verificar el arranque,
/// identificar la tecla y comprobar el inicio de sesión.
///
/// La escena no necesita asignaciones manuales: <see cref="GameBootstrap"/> lo crea y
/// le pasa las referencias del mundo.
/// </summary>
public sealed class Mision01ElPrimerDia : MonoBehaviour
{
    /// <summary>Permite rejugar el día desde el menú sin duplicar recompensas.</summary>
    public static bool RepetirAlEntrar;

    private enum Fase
    {
        Introduccion,
        BuscarMartin,
        CableDiagnostico,
        CableRecoger,
        CableInstalar,
        CableVerificar,
        HablarSofia,
        CapsExaminar,
        CapsDesactivar,
        SofiaIngreso,
        Completada
    }

    private const string IdMision = "M01";
    private const string TicketCable = "TKT-1001";
    private const string TicketCaps = "TKT-1002";
    private const string ItemCable = "cable_alimentacion";
    private const string ClaveTaller = "taller_desbloqueado";

    private const string ObjAlimentacion = "Alimentación y conexiones revisadas";
    private const string ObjCableRecogido = "Cable de alimentación en el inventario";
    private const string ObjCableInstalado = "Cable instalado y equipo encendido";
    private const string ObjReporte = "Reporte del usuario recogido";
    private const string ObjCausa = "Causa identificada: Bloq Mayús activado";
    private const string ObjCaps = "Bloq Mayús desactivado";

    private MissionDefinition definicion;
    private BrokenComputer computadora;
    private PowerCable cable;
    private NpcInteractable martin;
    private SecretRoomDoor paredFalsa;
    private NpcInteractable sofia;
    private TecladoSofia teclado;
    private ObjetoExaminable recepcion;

    private Fase fase = Fase.Introduccion;
    private bool configurada;
    private bool repitiendo;
    private bool esperandoSiguiente;

    private bool Persistir => !repitiendo;

    private string Titulo => definicion != null
        ? "MISIÓN " + definicion.numero + " — " + definicion.titulo
        : "MISIÓN 01 — EL PRIMER DÍA";

    // ------------------------------------------------------------ Montaje

    public void Configurar(MissionDefinition mision, BrokenComputer equipo, PowerCable cableAlimentacion,
        NpcInteractable npcMartin, SecretRoomDoor puerta, NpcInteractable npcSofia,
        TecladoSofia tecladoCaps, ObjetoExaminable mostrador)
    {
        Desuscribir();

        definicion = mision;
        computadora = equipo;
        cable = cableAlimentacion;
        martin = npcMartin;
        paredFalsa = puerta;
        sofia = npcSofia;
        teclado = tecladoCaps;
        recepcion = mostrador;
        configurada = true;

        var progreso = ProgressService.Instancia;
        bool yaCompletada = progreso != null && progreso.MisionCompletada(IdMision);
        repitiendo = yaCompletada && RepetirAlEntrar;
        RepetirAlEntrar = false;

        if (computadora != null) computadora.AlInteractuar += AlInteractuarComputadora;
        if (cable != null) cable.AlRecoger += AlRecogerCable;
        if (martin != null) martin.Interactuado += AlHablarMartin;
        if (paredFalsa != null) paredFalsa.AlIntentarEntrar += AlIntentarPared;
        if (sofia != null) sofia.Interactuado += AlHablarSofia;
        if (teclado != null) teclado.AlDesactivar += AlDesactivarCaps;

        if (cable != null) cable.gameObject.SetActive(false);
        if (teclado != null) teclado.gameObject.SetActive(false);
        computadora?.EstablecerTextoInteraccion("Revisar la computadora de Sofía");
        GameUI.Instancia?.ConfigurarJugador("Alex");

        if (!configurada) return;

        if (yaCompletada && !repitiendo)
        {
            RestaurarDiaCompletado();
            return;
        }

        if (repitiendo)
        {
            IniciarDia();
            return;
        }

        MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.EnProgreso);
        RestaurarJornada();
    }

    void OnDestroy() => Desuscribir();

    private void Desuscribir()
    {
        if (computadora != null) computadora.AlInteractuar -= AlInteractuarComputadora;
        if (cable != null) cable.AlRecoger -= AlRecogerCable;
        if (martin != null) martin.Interactuado -= AlHablarMartin;
        if (paredFalsa != null) paredFalsa.AlIntentarEntrar -= AlIntentarPared;
        if (sofia != null) sofia.Interactuado -= AlHablarSofia;
        if (teclado != null) teclado.AlDesactivar -= AlDesactivarCaps;
    }

    // ------------------------------------------------------------ Arranque

    private void IniciarDia()
    {
        fase = Fase.Introduccion;
        esperandoSiguiente = false;

        computadora?.Reiniciar();
        computadora?.EstablecerTextoInteraccion("Revisar la computadora de Sofía");
        if (cable != null) { cable.Reiniciar(); cable.gameObject.SetActive(false); }
        if (teclado != null) { teclado.Reiniciar(); teclado.gameObject.SetActive(false); }

        MostrarIntroduccion();
    }

    private void MostrarIntroduccion()
    {
        fase = Fase.Introduccion;

        if (GameUI.Instancia == null)
        {
            fase = Fase.BuscarMartin;
            return;
        }

        GameUI.Instancia.MostrarBanner("DÍA 1 — EL PRIMER DÍA",
            "Lunes, 08:00. Primer día de Alex en NovaTech Solutions.\n" +
            "El edificio abre sus puertas y la mesa de ayuda ya tiene un reporte pendiente.",
            () =>
            {
                fase = Fase.BuscarMartin;
                if (Persistir) ProgressService.Instancia?.MarcarObjetivo(IdMision + "_intro");
                GameUI.Instancia?.MostrarObjetivo(Titulo,
                    "Entra al edificio y habla con Martín en recepción.");
            });
    }

    private void RestaurarDiaCompletado()
    {
        fase = Fase.Completada;
        esperandoSiguiente = true;

        computadora?.Encender();
        computadora?.EstablecerTextoInteraccion("Revisar la computadora de Sofía");
        if (cable != null) cable.gameObject.SetActive(false);
        if (teclado != null) teclado.gameObject.SetActive(false);
        paredFalsa?.Desbloquear();

        GameUI.Instancia?.MostrarObjetivo("SIGUIENTE REPORTE",
            "Busca a Martín para recibir el siguiente reporte.");
    }

    /// <summary>Reconstruye el punto de la jornada a partir de los tickets guardados.</summary>
    private void RestaurarJornada()
    {
        var progreso = ProgressService.Instancia;
        var ticketCable = TicketService.Instancia != null ? TicketService.Instancia.Obtener(TicketCable) : null;
        var ticketCaps = TicketService.Instancia != null ? TicketService.Instancia.Obtener(TicketCaps) : null;

        if (ticketCable == null)
        {
            if (progreso != null && progreso.ObjetivoHecho(IdMision + "_intro"))
            {
                fase = Fase.BuscarMartin;
                GameUI.Instancia?.MostrarObjetivo(Titulo,
                    "Entra al edificio y habla con Martín en recepción.");
            }
            else MostrarIntroduccion();
            return;
        }

        if (ticketCable.estado != EstadoTicket.Resuelto)
        {
            if (ticketCable.TieneObjetivo(ObjCableInstalado))
            {
                computadora?.Encender();
                fase = Fase.CableVerificar;
                GameUI.Instancia?.MostrarObjetivo(Titulo,
                    "Vuelve a revisar la computadora para comprobar que arranca.");
            }
            else if (InventoryService.Instancia != null && InventoryService.Instancia.Contiene(ItemCable))
            {
                computadora?.MarcarDiagnosticada();
                fase = Fase.CableInstalar;
                GameUI.Instancia?.MostrarObjetivo(Titulo,
                    "Instala el cable en la computadora de Sofía.");
            }
            else if (ticketCable.TieneObjetivo(ObjAlimentacion))
            {
                computadora?.MarcarDiagnosticada();
                if (cable != null) cable.gameObject.SetActive(true);
                fase = Fase.CableRecoger;
                GameUI.Instancia?.MostrarObjetivo(Titulo,
                    "Recoge el cable de alimentación suelto junto al escritorio.");
            }
            else
            {
                fase = Fase.CableDiagnostico;
                GameUI.Instancia?.MostrarObjetivo(Titulo,
                    "Ve a la oficina de Sofía y revisa la computadora que no enciende.");
            }
            return;
        }

        computadora?.Encender();

        if (ticketCaps == null || ticketCaps.estado == EstadoTicket.Pendiente)
        {
            fase = Fase.HablarSofia;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Sofía no puede iniciar sesión: habla con ella en su oficina.");
            return;
        }

        if (ticketCaps.TieneObjetivo(ObjCaps))
        {
            fase = Fase.SofiaIngreso;
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Pide a Sofía que intente iniciar sesión.");
            return;
        }

        if (ticketCaps.TieneObjetivo(ObjCausa))
        {
            fase = Fase.CapsDesactivar;
            if (teclado != null) teclado.gameObject.SetActive(true);
            computadora?.EstablecerTextoInteraccion("Revisar la computadora (BLOQ MAYÚS activo)");
            GameUI.Instancia?.MostrarObjetivo(Titulo,
                "Desactiva Bloq Mayús en el teclado del escritorio.");
            return;
        }

        fase = Fase.CapsExaminar;
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Examina la computadora de Sofía e identifica la causa.");
    }

    // -------------------------------------------------------------- Martín

    private void AlHablarMartin(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.Introduccion:
            case Fase.BuscarMartin:
                BienvenidaMartin();
                break;
            case Fase.Completada:
                if (esperandoSiguiente) DespedidaYSiguiente();
                else DialogoSuelto("Buen trabajo, Alex. El reporte quedó registrado.");
                break;
            default:
                DialogoSuelto(PistaMartin());
                break;
        }
    }

    private void BienvenidaMartin()
    {
        if (DialogueRunner.Instancia == null) return;

        DialogueRunner.Instancia.Reproducir(new[]
        {
            new DialogueLine("Martín", "Bienvenido a NovaTech Solutions, Alex. Soy Martín, jefe del departamento de soporte."),
            new DialogueLine("Martín", "Tu trabajo tiene tres pasos: escuchar al usuario, diagnosticar antes de tocar nada y documentar la solución."),
            new DialogueLine("Martín", "Tenemos un reporte abierto: la computadora de Sofía no enciende. Empieza por ahí."),
            new DialogueLine("Martín", "Cuando la dejes operativa, vuelve conmigo para cerrar el ticket.")
        }, AlCerrarBienvenida);
    }

    private void AlCerrarBienvenida()
    {
        fase = Fase.CableDiagnostico;

        if (Persistir)
        {
            MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.EnProgreso);
            CrearTicketCable();
        }

        computadora?.EstablecerTextoInteraccion("Revisar la computadora de Sofía");
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Ve a la oficina de Sofía y revisa la computadora que no enciende.");
        GameUI.Instancia?.MostrarToast("Ticket TKT-1001 asignado: la computadora no enciende.");
    }

    private void CrearTicketCable()
    {
        var tickets = TicketService.Instancia;
        if (tickets == null) return;

        tickets.Crear(TicketCable, "La computadora no enciende", "Martín",
            "Oficina de Sofía · Soporte técnico",
            "Sofía reporta que su equipo no responde al pulsar el botón de encendido desde primera hora.",
            PrioridadTicket.Alta, 40);
        tickets.CambiarEstado(TicketCable, EstadoTicket.EnInvestigacion);
    }

    private void CrearTicketCaps()
    {
        var tickets = TicketService.Instancia;
        if (tickets == null) return;

        tickets.Crear(TicketCaps, "No puede iniciar sesión", "Sofía",
            "Oficina de Sofía · Turno de mañana",
            "El equipo enciende, pero el sistema rechaza la contraseña. Todas las letras aparecen en mayúsculas.",
            PrioridadTicket.Media, 60);
    }

    private string PistaMartin()
    {
        switch (fase)
        {
            case Fase.CableDiagnostico:
                return "El equipo de Sofía sigue apagado. Revisa la alimentación antes de cambiar cualquier pieza.";
            case Fase.CableRecoger:
                return "Hay un cable suelto junto al escritorio. Recógelo y instálalo en el equipo.";
            case Fase.CableInstalar:
                return "Instala el cable en la computadora y comprueba que arranca.";
            case Fase.CableVerificar:
                return "Vuelve a revisar la computadora: hay que verificar antes de cerrar el ticket.";
            case Fase.HablarSofia:
                return "Sofía está en su oficina. Escucha su reporte antes de tocar el equipo.";
            case Fase.CapsExaminar:
            case Fase.CapsDesactivar:
                return "Si la contraseña se escribe en mayúsculas, el problema está en el teclado, no en el sistema.";
            case Fase.SofiaIngreso:
                return "Pídele a Sofía que intente entrar de nuevo para confirmar la solución.";
            default:
                return "Documenta siempre la causa y la solución antes de cerrar un ticket.";
        }
    }

    private void DespedidaYSiguiente()
    {
        var lineas = new[]
        {
            new DialogueLine("Martín", "Buen trabajo, Alex. Diagnosticaste antes de tocar nada y dejaste la solución documentada."),
            new DialogueLine("Martín", "Ahora tenemos otro reporte: tres computadoras de Contabilidad dejaron de funcionar y hay olor a plástico quemado."),
            new DialogueLine("Martín", "Te espero en el taller de reparación. Marco te dará los detalles del siguiente incidente.")
        };

        if (DialogueRunner.Instancia != null) DialogueRunner.Instancia.Reproducir(lineas, CargarSiguiente);
        else CargarSiguiente();
    }

    private void CargarSiguiente()
    {
        const string siguiente = "02_ProblemasDeHardware";
        if (Application.CanStreamedLevelBeLoaded(siguiente)) TransicionArea.Cargar(siguiente);
        else GameUI.Instancia?.MostrarAviso("El taller de reparación todavía no está disponible.", Color.white);
    }

    // ------------------------------------------------------------ Sofía / PC

    private void AlInteractuarComputadora()
    {
        switch (fase)
        {
            case Fase.CableDiagnostico:
                DiagnosticarAlimentacion();
                break;
            case Fase.CableRecoger:
                GameUI.Instancia?.MostrarAviso(
                    "El equipo sigue apagado: primero necesitas el cable de alimentación.", Color.white);
                break;
            case Fase.CableInstalar:
                InstalarCable();
                break;
            case Fase.CableVerificar:
                VerificarArranque();
                break;
            case Fase.CapsExaminar:
                ExaminarBloqMayus();
                break;
            case Fase.HablarSofia:
                GameUI.Instancia?.MostrarAviso(
                    "Primero escucha el reporte de Sofía antes de intervenir el equipo.", Color.white);
                break;
            case Fase.CapsDesactivar:
                GameUI.Instancia?.MostrarAviso(
                    "La causa ya está identificada: pulsa Bloq Mayús en el teclado del escritorio.", Color.white);
                break;
            case Fase.SofiaIngreso:
                GameUI.Instancia?.MostrarAviso(
                    "El equipo está listo. Pídele a Sofía que intente iniciar sesión.", Color.white);
                break;
            default:
                DialogoSuelto("La computadora de Sofía está operativa.");
                break;
        }
    }

    private void DiagnosticarAlimentacion()
    {
        if (GameUI.Instancia == null) return;

        GameUI.Instancia.MostrarDecision(
            "La computadora no enciende. ¿Qué compruebas primero?",
            new[] { "Revisar alimentación y conexiones", "Cambiar la fuente sin revisar", "Borrar los archivos del usuario" },
            EvaluarDiagnostico);
    }

    private void EvaluarDiagnostico(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Primero lo básico: alimentación y conexiones. No cambies piezas ni borres datos sin diagnosticar.",
                new Color(1f, 0.46f, 0.42f));
            return;
        }

        computadora?.MarcarDiagnosticada();
        if (cable != null) cable.gameObject.SetActive(true);
        fase = Fase.CableRecoger;

        if (Persistir)
        {
            TicketService.Instancia?.MarcarObjetivo(TicketCable, ObjAlimentacion);
            ProgressService.Instancia?.MarcarObjetivo(IdMision + "_diagnostico");
        }

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Recoge el cable de alimentación suelto junto al escritorio.");
        GameUI.Instancia?.MostrarToast("Diagnóstico: el cable de alimentación está desconectado.");
    }

    private void AlRecogerCable()
    {
        InventoryService.Instancia?.Agregar(ItemCable, "Cable de alimentación",
            "Cable de corriente del equipo de Sofía. Debe instalarse antes de comprobar el arranque.");
        fase = Fase.CableInstalar;

        if (Persistir) TicketService.Instancia?.MarcarObjetivo(TicketCable, ObjCableRecogido);

        GameUI.Instancia?.MostrarObjetivo(Titulo, "Instala el cable en la computadora de Sofía.");
        GameUI.Instancia?.MostrarToast("Cable de alimentación añadido al inventario.");
    }

    private void InstalarCable()
    {
        var inventario = InventoryService.Instancia;
        if (inventario == null || !inventario.Contiene(ItemCable))
        {
            GameUI.Instancia?.MostrarAviso(
                "Necesitas el cable de alimentación. Recógelo del suelo antes de tocar el equipo.", Color.white);
            return;
        }

        inventario.Quitar(ItemCable);
        computadora?.Encender();
        fase = Fase.CableVerificar;

        if (Persistir) TicketService.Instancia?.MarcarObjetivo(TicketCable, ObjCableInstalado);

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Vuelve a revisar la computadora para comprobar que arranca.");
        GameUI.Instancia?.MostrarToast("Cable instalado. El equipo vuelve a encender.");
    }

    private void VerificarArranque()
    {
        if (computadora == null || computadora.EstadoActual != BrokenComputer.Estado.Encendida)
        {
            GameUI.Instancia?.MostrarAviso("El equipo todavía no arranca.", Color.white);
            return;
        }

        if (Persistir)
        {
            TicketService.Instancia?.Resolver(TicketCable,
                "Cable de alimentación desconectado. Se reconectó y se verificó el arranque del equipo.", true);
            CrearTicketCaps();
        }

        fase = Fase.HablarSofia;
        computadora.EstablecerTextoInteraccion("Revisar la computadora de Sofía");
        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Sofía no puede iniciar sesión: habla con ella en su oficina.");
        GameUI.Instancia?.MostrarToast("TKT-1001 cerrado. Nuevo ticket TKT-1002: Sofía no puede iniciar sesión.");
    }

    private void AlHablarSofia(NpcInteractable _)
    {
        switch (fase)
        {
            case Fase.HablarSofia:
                ReporteSofia();
                break;
            case Fase.SofiaIngreso:
                ConfirmarIngreso();
                break;
            case Fase.CapsExaminar:
            case Fase.CapsDesactivar:
                DialogoSuelto("Escribo la contraseña y todo sale en mayúsculas. ¿Puedes revisar el equipo antes de que abra el turno?");
                break;
            case Fase.Completada:
                DialogoSuelto("Gracias, Alex. Ya puedo trabajar sin problemas.");
                break;
            case Fase.CableDiagnostico:
            case Fase.CableRecoger:
            case Fase.CableInstalar:
            case Fase.CableVerificar:
                DialogoSuelto("Mi computadora no enciende desde esta mañana. ¿Puedes revisarla, por favor?");
                break;
            default:
                DialogoSuelto("Buenos días, Alex. Cualquier cosa te aviso por la mesa de ayuda.");
                break;
        }
    }

    private void ReporteSofia()
    {
        if (DialogueRunner.Instancia == null) return;

        DialogueRunner.Instancia.Reproducir(new[]
        {
            new DialogueLine("Sofía", "Alex, la computadora ya enciende, pero no puedo entrar al sistema."),
            new DialogueLine("Sofía", "Escribo mi contraseña y aparece toda en mayúsculas; el sistema la rechaza."),
            new DialogueLine("Sofía", "Necesito abrir el turno en diez minutos. ¿Puedes revisarlo?")
        }, AlCerrarReporteSofia);
    }

    private void AlCerrarReporteSofia()
    {
        fase = Fase.CapsExaminar;

        if (Persistir)
        {
            TicketService.Instancia?.CambiarEstado(TicketCaps, EstadoTicket.EnInvestigacion);
            TicketService.Instancia?.MarcarObjetivo(TicketCaps, ObjReporte);
        }

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Examina la computadora de Sofía e identifica la causa.");
        GameUI.Instancia?.MostrarToast("TKT-1002 en investigación: la contraseña se escribe en mayúsculas.");
    }

    private void ExaminarBloqMayus()
    {
        if (GameUI.Instancia == null) return;

        GameUI.Instancia.MostrarDecision(
            "La contraseña se escribe toda en mayúsculas y el sistema la rechaza. ¿Qué compruebas?",
            new[] { "El estado de Bloq Mayús", "Reiniciar el equipo para probar suerte", "Cambiar la contraseña de Sofía" },
            EvaluarCaps);
    }

    private void EvaluarCaps(int respuesta)
    {
        if (respuesta != 0)
        {
            AudioManager.Error();
            GameUI.Instancia?.MostrarAviso(
                "Si todas las letras salen en mayúsculas, el equipo funciona: el problema está en el teclado.",
                new Color(1f, 0.46f, 0.42f));
            return;
        }

        fase = Fase.CapsDesactivar;
        if (teclado != null) teclado.gameObject.SetActive(true);
        computadora?.EstablecerTextoInteraccion("Revisar la computadora (BLOQ MAYÚS activo)");

        if (Persistir) TicketService.Instancia?.MarcarObjetivo(TicketCaps, ObjCausa);

        GameUI.Instancia?.MostrarObjetivo(Titulo,
            "Desactiva Bloq Mayús en el teclado del escritorio.");
        GameUI.Instancia?.MostrarToast("Bloq Mayús está activado: el teclado escribe todo en mayúsculas.");
    }

    private void AlDesactivarCaps()
    {
        fase = Fase.SofiaIngreso;
        computadora?.EstablecerTextoInteraccion("Revisar la computadora de Sofía");

        if (Persistir) TicketService.Instancia?.MarcarObjetivo(TicketCaps, ObjCaps);

        GameUI.Instancia?.MostrarObjetivo(Titulo, "Pide a Sofía que intente iniciar sesión.");
        GameUI.Instancia?.MostrarToast("Bloq Mayús desactivado. Las letras vuelven a minúsculas.");
    }

    private void ConfirmarIngreso()
    {
        var lineas = new[]
        {
            new DialogueLine("Sofía", "¡Ya entré! La contraseña salió en minúsculas y el sistema me dejó pasar."),
            new DialogueLine("Sofía", "Muchas gracias, Alex. Cierra el reporte cuando quieras.")
        };

        if (DialogueRunner.Instancia != null)
            DialogueRunner.Instancia.Reproducir(lineas, CerrarTicketCaps);
        else CerrarTicketCaps();
    }

    private void CerrarTicketCaps()
    {
        if (Persistir)
            TicketService.Instancia?.Resolver(TicketCaps,
                "Bloq Mayús activado. Se desactivó la tecla y se verificó el inicio de sesión de la usuaria.", true);

        CompletarDia();
    }

    private void CompletarDia()
    {
        fase = Fase.Completada;
        esperandoSiguiente = true;
        paredFalsa?.Desbloquear();

        var progreso = ProgressService.Instancia;
        if (Persistir && progreso != null)
        {
            progreso.OtorgarReputacion(15);
            progreso.OtorgarInsignia(definicion != null ? definicion.insigniaId : "primer_diagnostico");
            progreso.MarcarObjetivo(ClaveTaller);
            progreso.Guardar();
        }

        if (Persistir) MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Completada);

        GameUI.Instancia?.MostrarObjetivo("SIGUIENTE REPORTE",
            "Busca a Martín para recibir el siguiente reporte.");
        AudioManager.Exito();
        GameUI.Instancia?.MostrarBanner("¡DÍA 1 COMPLETADO!",
            "TKT-1002 cerrado: Bloq Mayús desactivado y sesión verificada.\n" +
            "+100 XP   ·   +15 reputación   ·   Taller de reparación desbloqueado\n" +
            "Habla con Martín para continuar.",
            null);
    }

    // ------------------------------------------------------------- Pared

    private void AlIntentarPared(SecretRoomDoor _)
    {
        if (MissionService.Instancia != null && MissionService.Instancia.Estado(IdMision) == MissionStatus.Completada)
            paredFalsa?.Desbloquear();
        else
            GameUI.Instancia?.MostrarAviso("Termina el reporte del día antes de inspeccionar el fondo de la oficina.",
                new Color(1f, 0.46f, 0.42f));
    }

    private void DialogoSuelto(string texto)
    {
        if (DialogueRunner.Instancia != null)
            DialogueRunner.Instancia.Reproducir(new[] { new DialogueLine("Martín", texto) });
        else
            GameUI.Instancia?.MostrarAviso(texto, Color.white);
    }
}
