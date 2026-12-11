using UnityEngine;

/// <summary>
/// La pared falsa solo se abre en Código rojo, después de resolver los cuatro reportes.
/// </summary>
public class AccesoEscondite : MonoBehaviour
{
    [SerializeField] private SecretRoomDoor puerta;
    [SerializeField] private string mensajeAlAbrir =
        "La pared cede: hay un pasadizo oculto detrás del laboratorio.";

    private bool EsFinal => gameObject.scene.name == CampanaNovaTech.EscenaFinal;

    private void Awake()
    {
        if (puerta == null) puerta = FindAnyObjectByType<SecretRoomDoor>();
        if (puerta != null) puerta.AlIntentarEntrar += AlIntentarAbrir;
        if (EsFinal) gameObject.AddComponent<FinalSabotaje>().Configurar(puerta);
    }

    private void OnDestroy()
    {
        if (puerta != null) puerta.AlIntentarEntrar -= AlIntentarAbrir;
    }

    private void AlIntentarAbrir(SecretRoomDoor _)
    {
        if (!EsFinal || !CampanaNovaTech.PuedeInvestigar(ProgressService.Instancia?.Datos))
        {
            GameUI.Instancia?.MostrarAviso("La pared no cede. Investiga los reportes de NovaTech para reunir más pistas.",
                new Color(1f, 0.46f, 0.42f));
            return;
        }

        puerta.Desbloquear();
        GameUI.Instancia?.MostrarToast(mensajeAlAbrir);
        FinalSabotaje.MostrarObjetivoActual();
    }
}
