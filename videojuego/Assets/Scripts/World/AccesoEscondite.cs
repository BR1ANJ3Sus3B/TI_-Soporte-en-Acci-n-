using UnityEngine;

/// <summary>
/// Abre la pared falsa que esconde el escondite del Saboteador en los niveles posteriores
/// al Día 1. Mantiene la regla del proyecto: la sala sigue sellada hasta que el jugador ha
/// completado la primera misión, y en el Día 1 la controla su propio controlador.
/// </summary>
public class AccesoEscondite : MonoBehaviour
{
    [SerializeField] private SecretRoomDoor puerta;
    [SerializeField] private string misionRequerida = "M01";
    [SerializeField] private string mensajeAlAbrir =
        "La pared cede: hay un pasadizo oculto detrás del laboratorio.";

    private void Start()
    {
        if (puerta == null) puerta = FindAnyObjectByType<SecretRoomDoor>();
        if (puerta != null) puerta.AlIntentarEntrar += AlIntentarAbrir;
    }

    private void OnDestroy()
    {
        if (puerta != null) puerta.AlIntentarEntrar -= AlIntentarAbrir;
    }

    private void AlIntentarAbrir(SecretRoomDoor _)
    {
        bool autorizado = MissionService.Instancia != null &&
            MissionService.Instancia.Estado(misionRequerida) == MissionStatus.Completada;

        if (!autorizado)
        {
            GameUI.Instancia?.MostrarAviso(
                puerta != null
                    ? puerta.MensajeBloqueado
                    : "ACCESO BLOQUEADO — se requiere autorización de nivel 2.",
                new Color(1f, 0.46f, 0.42f));
            return;
        }

        puerta.Desbloquear();
        AudioManager.Interaccion();
        GameUI.Instancia?.MostrarToast(mensajeAlAbrir);
    }
}
