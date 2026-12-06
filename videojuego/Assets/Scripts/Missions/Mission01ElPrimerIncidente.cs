using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla el incidente inicial: diagnosticar el equipo, conectar el cable y
/// registrar la resolución. Se configura desde GameBootstrap para no depender
/// de enlaces manuales en cada escena.
/// </summary>
public sealed class Mission01ElPrimerIncidente : MonoBehaviour
{
    public static bool RepetirAlEntrar;
    private MissionDefinition definicion;
    private BrokenComputer computadora;
    private PowerCable cable;
    private NpcInteractable martin;
    private SecretRoomDoor paredFalsa;
    private bool diagnosticada;
    private bool configurada;
    private bool repitiendo;
    private bool esperandoAMartin;
    private bool esperandoVerificacion;

    public void Configurar(MissionDefinition mision, BrokenComputer equipo, PowerCable cableAlimentacion,
        NpcInteractable npcMartin, SecretRoomDoor puerta)
    {
        Desuscribir();
        definicion = mision;
        computadora = equipo;
        cable = cableAlimentacion;
        martin = npcMartin;
        paredFalsa = puerta;
        configurada = true;
        esperandoAMartin = false;
        // Abrir el nivel desde el editor también permite repetirlo sin borrar el guardado.
        repitiendo = ProgressService.Instancia != null &&
            ProgressService.Instancia.MisionCompletada(IdMision);
        RepetirAlEntrar = false;

        if (computadora != null) computadora.AlInteractuar += Diagnosticar;
        if (cable != null)
        {
            cable.AlConectar += Resolver;
            cable.gameObject.SetActive(false);
        }
        if (martin != null) martin.Interactuado += HablarConMartin;
        if (paredFalsa != null) paredFalsa.AlIntentarEntrar += IntentarEntrar;

        if (!repitiendo && ProgressService.Instancia != null && ProgressService.Instancia.MisionCompletada(IdMision))
        {
            diagnosticada = true;
            computadora?.MarcarDiagnosticada();
            computadora?.Encender();
            paredFalsa?.Desbloquear();
            GameUI.Instancia?.OcultarObjetivo();
            return;
        }

        if (!repitiendo && ProgressService.Instancia != null && ProgressService.Instancia.ObjetivoHecho(IdMision + "_diagnostico"))
        {
            diagnosticada = true;
            computadora?.MarcarDiagnosticada();
            if (cable != null) cable.gameObject.SetActive(true);
            MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.EnProgreso);
            GameUI.Instancia?.MostrarObjetivo(Titulo, "Conecta el cable de alimentación para restaurar el equipo.");
            return;
        }
        if (!repitiendo) MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Activa);
        if (GameUI.Instancia != null)
            GameUI.Instancia.MostrarObjetivo(Titulo, Objetivo);
    }

    void OnDestroy() => Desuscribir();

    private string IdMision => definicion != null && !string.IsNullOrEmpty(definicion.id) ? definicion.id : "M01";
    private string Titulo => definicion != null ? "MISIÓN " + definicion.numero + " — " + definicion.titulo : "MISIÓN 01";
    private string Objetivo => definicion != null ? definicion.objetivo : "Revisa la computadora reportada.";

    private void Diagnosticar()
    {
        if (esperandoVerificacion)
        {
            esperandoVerificacion = false;
            CompletarIncidente();
            return;
        }
        if (!configurada || diagnosticada) return;
        if (GameUI.Instancia == null) return;
        GameUI.Instancia.MostrarDecision(
            "El equipo no enciende. ¿Qué debes comprobar primero?",
            new[] { "Revisar alimentación y conexiones", "Cambiar componentes sin revisar", "Borrar los archivos del usuario" },
            EvaluarDiagnostico);
    }

    private void EvaluarDiagnostico(int respuesta)
    {
        if (respuesta != 0)
        {
            GameUI.Instancia?.MostrarAviso("Primero comprueba lo básico: alimentación y conexiones. No borres datos ni sustituyas piezas sin diagnóstico.", Color.white);
            return;
        }
        diagnosticada = true;
        if (!repitiendo) ProgressService.Instancia?.MarcarObjetivo(IdMision + "_diagnostico");
        computadora?.MarcarDiagnosticada();
        if (!repitiendo) MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.EnProgreso);
        if (cable != null) cable.gameObject.SetActive(true);
        GameUI.Instancia?.MostrarObjetivo(Titulo, "La causa es el cable de alimentación. Conéctalo para restaurar el equipo.");
        GameUI.Instancia?.MostrarToast("Diagnóstico completado: cable de alimentación desconectado.");
    }

    private void Resolver()
    {
        if (!diagnosticada || (!repitiendo && ProgressService.Instancia != null && ProgressService.Instancia.MisionCompletada(IdMision))) return;
        computadora?.Encender();
        esperandoVerificacion = true;
        GameUI.Instancia?.MostrarObjetivo(Titulo, "Cable conectado. Vuelve a revisar la computadora para comprobar que enciende.");
        GameUI.Instancia?.MostrarToast("Verifica el equipo antes de cerrar el incidente.");
    }

    private void CompletarIncidente()
    {
        if (!repitiendo) MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Completada);
        var progreso = ProgressService.Instancia;
        if (progreso != null && !repitiendo)
        {
            progreso.OtorgarXp(definicion != null ? definicion.recompensaXp : 100);
            progreso.OtorgarInsignia(definicion != null ? definicion.insigniaId : "primer_diagnostico");
            progreso.Guardar();
            GameUI.Instancia?.ActualizarHud(progreso.Xp, progreso.InsigniasCount, progreso.MisionesCompletadasCount);
        }
        paredFalsa?.Desbloquear();
        esperandoAMartin = true;
        MostrarObjetivoMartin();
        if (GameUI.Instancia != null)
            GameUI.Instancia.MostrarBanner("¡MISIÓN COMPLETADA!", (definicion != null ? definicion.registro : "Incidente resuelto.") +
                "\nHabla con Martín para recibir la siguiente misión.", null);
    }

    private void MostrarObjetivoMartin() =>
        GameUI.Instancia?.MostrarObjetivo("SIGUIENTE MISIÓN", "Busca a Martín y habla con él para recibir tu siguiente misión.");

    private void CargarSiguiente()
    {
        if (Application.CanStreamedLevelBeLoaded("02_ProblemasDeHardware"))
            TransicionArea.Cargar("02_ProblemasDeHardware");
    }

    private void HablarConMartin(NpcInteractable _)
    {
        if (esperandoAMartin)
        {
            if (DialogueRunner.Instancia != null)
                DialogueRunner.Instancia.Reproducir(new[]
                {
                    new DialogueLine("Martín", "Buen trabajo, Alex. Tenemos otro equipo con fallas de hardware."),
                    new DialogueLine("Martín", "Ve al taller y habla con Marco. Él te dará los detalles del siguiente incidente.")
                }, CargarSiguiente);
            else
                GameUI.Instancia?.MostrarAviso("No se pudo iniciar la conversación con Martín.", Color.white);
            return;
        }
        var texto = !repitiendo && ProgressService.Instancia != null && ProgressService.Instancia.MisionCompletada(IdMision)
            ? "Buen trabajo, el incidente quedó resuelto."
            : diagnosticada
            ? "Conecta el cable de alimentación para terminar la revisión."
            : "Tenemos una computadora sin respuesta. Revísala y documenta la causa antes de intervenir.";
        DialogueRunner.Instancia?.Reproducir(new[] { new DialogueLine("Martín", texto) });
    }

    private void IntentarEntrar(SecretRoomDoor _)
    {
        if (MissionService.Instancia != null && MissionService.Instancia.Estado(IdMision) == MissionStatus.Completada)
            paredFalsa?.Desbloquear();
        else
            GameUI.Instancia?.MostrarAviso("Termina el diagnóstico de la computadora antes de continuar.", new Color(1f, 0.46f, 0.42f));
    }

    private void Desuscribir()
    {
        if (computadora != null) computadora.AlInteractuar -= Diagnosticar;
        if (cable != null) cable.AlConectar -= Resolver;
        if (martin != null) martin.Interactuado -= HablarConMartin;
        if (paredFalsa != null) paredFalsa.AlIntentarEntrar -= IntentarEntrar;
    }
}
