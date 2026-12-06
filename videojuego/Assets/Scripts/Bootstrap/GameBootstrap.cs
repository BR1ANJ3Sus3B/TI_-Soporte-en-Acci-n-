using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Punto de entrada del gameplay. Crea los servicios (progreso, misiones, diálogos e
/// interfaz) y arranca la misión 01 con las referencias de la escena. Al estar todo
/// cableado desde aquí, la escena no depende de asignaciones manuales en el inspector.
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    [Header("Misión 01")]
    [SerializeField] private MissionDefinition mision01;

    [Header("Referencias del mundo")]
    [SerializeField] private BrokenComputer computadora;
    [SerializeField] private PowerCable cable;
    [SerializeField] private NpcInteractable martin;
    [SerializeField] private SecretRoomDoor paredFalsa;

    void Awake()
    {
        Asegurar<ProgressService>("Progreso");
        Asegurar<MissionService>("Misiones");
        Asegurar<DialogueRunner>("Dialogos");
        Asegurar<GameUI>("Interfaz");

        var mision = gameObject.GetComponent<Mission01ElPrimerIncidente>();
        if (mision == null) mision = gameObject.AddComponent<Mission01ElPrimerIncidente>();
        mision.Configurar(mision01, computadora, cable, martin, paredFalsa);
    }

    private T Asegurar<T>(string nombre) where T : Component
    {
        var existente = FindFirstObjectByType<T>();
        if (existente != null) return existente;

        var go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        return go.AddComponent<T>();
    }
}

/// <summary>Mantiene la posición de Alex al cambiar entre áreas del mismo edificio.</summary>
public static class TransicionArea
{
    private static Vector3 posicionDestino;
    private static string escenaEsperada;

    public static void Cargar(string escena)
    {
        if (string.IsNullOrEmpty(escena) || !Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogWarning("No se puede abrir el área: " + escena);
            return;
        }

        var jugador = Object.FindFirstObjectByType<PlayerMovement>();
        if (jugador == null)
        {
            SceneManager.LoadScene(escena);
            return;
        }

        posicionDestino = jugador.transform.position;
        escenaEsperada = escena;
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        try { SceneManager.LoadScene(escena); }
        catch
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            escenaEsperada = null;
            throw;
        }
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (escena.name != escenaEsperada) return;
        SceneManager.sceneLoaded -= AlCargarEscena;
        escenaEsperada = null;

        var jugador = Object.FindFirstObjectByType<PlayerMovement>();
        if (jugador == null) return;
        var cuerpo = jugador.GetComponent<Rigidbody2D>();
        jugador.transform.position = posicionDestino;
        if (cuerpo != null) cuerpo.position = posicionDestino;

        var camara = Camera.main;
        if (camara != null)
            camara.transform.position = new Vector3(posicionDestino.x, posicionDestino.y, camara.transform.position.z);
    }
}
