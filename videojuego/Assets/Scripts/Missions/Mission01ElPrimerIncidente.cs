using UnityEngine;

/// <summary>
/// Controla el incidente inicial: diagnosticar el equipo, conectar el cable y
/// registrar la resolución. Se configura desde GameBootstrap para no depender
/// de enlaces manuales en cada escena.
/// </summary>
public sealed class Mission01ElPrimerIncidente : MonoBehaviour
{
    private MissionDefinition definicion;
    private BrokenComputer computadora;
    private PowerCable cable;
    private NpcInteractable martin;
    private SecretRoomDoor paredFalsa;
    private bool diagnosticada;
    private bool configurada;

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

        if (computadora != null) computadora.AlInteractuar += Diagnosticar;
        if (cable != null)
        {
            cable.AlConectar += Resolver;
            cable.gameObject.SetActive(false);
        }
        if (martin != null) martin.Interactuado += HablarConMartin;
        if (paredFalsa != null) paredFalsa.AlIntentarEntrar += IntentarEntrar;

        MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Activa);
        if (GameUI.Instancia != null)
            GameUI.Instancia.MostrarObjetivo(Titulo, Objetivo);
    }

    void OnDestroy() => Desuscribir();

    private string IdMision => definicion != null && !string.IsNullOrEmpty(definicion.id) ? definicion.id : "M01";
    private string Titulo => definicion != null ? "MISIÓN " + definicion.numero + " — " + definicion.titulo : "MISIÓN 01";
    private string Objetivo => definicion != null ? definicion.objetivo : "Revisa la computadora reportada.";

    private void Diagnosticar()
    {
        if (!configurada || diagnosticada) return;
        diagnosticada = true;
        computadora?.MarcarDiagnosticada();
        MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.EnProgreso);
        if (cable != null) cable.gameObject.SetActive(true);
        GameUI.Instancia?.MostrarObjetivo(Titulo, "La causa es el cable de alimentación. Conéctalo para restaurar el equipo.");
        GameUI.Instancia?.MostrarToast("Diagnóstico completado: cable de alimentación desconectado.");
    }

    private void Resolver()
    {
        if (!diagnosticada) return;
        computadora?.Encender();
        MissionService.Instancia?.EstablecerEstado(IdMision, MissionStatus.Completada);
        var progreso = ProgressService.Instancia;
        if (progreso != null)
        {
            progreso.OtorgarXp(definicion != null ? definicion.recompensaXp : 100);
            progreso.OtorgarInsignia(definicion != null ? definicion.insigniaId : "primer_diagnostico");
            progreso.Guardar();
            GameUI.Instancia?.ActualizarHud(progreso.Xp, progreso.InsigniasCount, progreso.MisionesCompletadasCount);
        }
        paredFalsa?.Desbloquear();
        GameUI.Instancia?.OcultarObjetivo();
        GameUI.Instancia?.MostrarBanner("¡MISIÓN COMPLETADA!", definicion != null ? definicion.registro : "Incidente resuelto.", null);
    }

    private void HablarConMartin(NpcInteractable _)
    {
        var texto = diagnosticada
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
