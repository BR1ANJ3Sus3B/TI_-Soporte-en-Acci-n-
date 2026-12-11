
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float velocidadCaminar = 3f;
    public float velocidadCorrer = 5f;

    [Tooltip("Aceleración con la que Alex alcanza la velocidad de marcha.")]
    public float aceleracion = 45f;

    [Header("Pasos")]
    public float intervaloPasoCaminar = 0.42f;
    public float intervaloPasoCorrer = 0.30f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movimiento;
    private Vector2 ultimaDireccion = Vector2.down;
    private Vector2 velocidadActual;

    private bool corriendo;
    private int estadoAnimacion;
    private float pasoTemporizador;

    /// <summary>Última dirección cardinal hacia la que mira Alex; la cámara la usa para adelantar la vista.</summary>
    public Vector2 DireccionActual => ultimaDireccion;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // Movimiento con WASD
        bool interfazAbierta = FinalSabotaje.CinematicaActiva || (GameUI.Instancia != null &&
            (GameUI.Instancia.DecisionVisible || GameUI.Instancia.BannerVisible || GameUI.Instancia.PanelVisible)) ||
            (DialogueRunner.Instancia != null && DialogueRunner.Instancia.Activo);
        movimiento = interfazAbierta ? Vector2.zero : Vector2.ClampMagnitude(
            (GameUI.Instancia?.Controles?.Eje ?? Vector2.zero) +
            new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);

        // Detectar si Alex está corriendo
        corriendo = !interfazAbierta && (GameUI.Instancia?.Controles?.Corriendo == true ||
            Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));

        // Indicar si está en movimiento
        bool estaMoviendose = movimiento != Vector2.zero;

        if (estaMoviendose)
        {
            // El controlador dispone de estados separados por dirección.
            ultimaDireccion = Mathf.Abs(movimiento.x) > Mathf.Abs(movimiento.y)
                ? new Vector2(Mathf.Sign(movimiento.x), 0f)
                : new Vector2(0f, Mathf.Sign(movimiento.y));
        }

        // Pasos: el ritmo cambia al correr para que el sonido acompañe el movimiento.
        if (estaMoviendose && !interfazAbierta)
        {
            pasoTemporizador -= Time.deltaTime;
            if (pasoTemporizador <= 0f)
            {
                AudioManager.Paso();
                pasoTemporizador = corriendo ? intervaloPasoCorrer : intervaloPasoCaminar;
            }
        }
        else
        {
            pasoTemporizador = 0.08f;
        }

        string direccion = ultimaDireccion.x < 0 ? "Left" : ultimaDireccion.x > 0 ? "Right" :
            ultimaDireccion.y > 0 ? "Up" : "Down";
        string accion = !estaMoviendose ? "Idle" : corriendo ? "Run" : "Walk";
        int nuevoEstado = Animator.StringToHash("Base Layer.Alex_" + accion + "_" + direccion);
        if (nuevoEstado != estadoAnimacion)
        {
            animator.Play(nuevoEstado);
            estadoAnimacion = nuevoEstado;
        }
    }

    private void FixedUpdate()
    {
        float velocidad = corriendo
            ? velocidadCorrer
            : velocidadCaminar;

        // Pequeña rampa de aceleración: el arranque y la frenada dejan de ser instantáneos.
        velocidadActual = Vector2.MoveTowards(
            velocidadActual,
            movimiento * velocidad,
            aceleracion * Time.fixedDeltaTime
        );

        rb.MovePosition(
            rb.position +
            velocidadActual * Time.fixedDeltaTime
        );
    }
}
