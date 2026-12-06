
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float velocidadCaminar = 3f;
    public float velocidadCorrer = 5f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movimiento;
    private Vector2 ultimaDireccion = Vector2.down;

    private bool corriendo;
    private int estadoAnimacion;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // Movimiento con WASD
        bool interfazAbierta = (GameUI.Instancia != null && (GameUI.Instancia.DecisionVisible || GameUI.Instancia.BannerVisible)) ||
            (DialogueRunner.Instancia != null && DialogueRunner.Instancia.Activo);
        movimiento.x = interfazAbierta ? 0 : Input.GetAxisRaw("Horizontal");
        movimiento.y = interfazAbierta ? 0 : Input.GetAxisRaw("Vertical");

        movimiento = movimiento.normalized;

        // Detectar si Alex está corriendo
        corriendo =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

        // Indicar si está en movimiento
        bool estaMoviendose = movimiento != Vector2.zero;

        if (estaMoviendose)
        {
            // El controlador dispone de estados separados por dirección.
            ultimaDireccion = Mathf.Abs(movimiento.x) > Mathf.Abs(movimiento.y)
                ? new Vector2(Mathf.Sign(movimiento.x), 0f)
                : new Vector2(0f, Mathf.Sign(movimiento.y));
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

        rb.MovePosition(
            rb.position +
            movimiento * velocidad * Time.fixedDeltaTime
        );
    }
}
