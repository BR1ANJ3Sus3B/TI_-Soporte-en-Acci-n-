using UnityEngine;

/// <summary>
/// Objeto del escenario que Alex puede examinar sin que forme parte de una misión:
/// un mostrador, una mesa de trabajo o un panel informativo. Se usa para que el mapa
/// deje de ser decorativo sin inventar sistemas nuevos.
/// </summary>
public class ObjetoExaminable : InteractableBase
{
    [Header("Objeto")]
    [SerializeField] private string nombreObjeto = "Mostrador de recepción";

    [Tooltip("Quién describe el objeto: normalmente Alex.")]
    [SerializeField] private string hablante = "Alex";

    [TextArea(2, 5)]
    [SerializeField] private string descripcion =
        "El mostrador de recepción de NovaTech. Aquí se registran las visitas y llegan los reportes de soporte.";

    [Tooltip("Si está activo, al cerrar la descripción se abre el panel de tickets.")]
    [SerializeField] private bool abreTickets;

    /// <summary>Se dispara al examinar el objeto. Lo usan las misiones que dan un paso al revisar algo.</summary>
    public event System.Action AlExaminar;

    public override string TextoInteraccion => string.IsNullOrEmpty(nombreObjeto)
        ? "Examinar"
        : "Examinar " + nombreObjeto.ToLowerInvariant();

    public void Configurar(string nombre, string texto, bool tickets = false, string quien = "Alex")
    {
        nombreObjeto = nombre;
        descripcion = texto;
        abreTickets = tickets;
        hablante = quien;
        textoInteraccion = string.IsNullOrEmpty(nombre) ? "Examinar" : "Examinar " + nombre.ToLowerInvariant();
    }

    void Awake()
    {
        if (string.IsNullOrEmpty(textoInteraccion) || textoInteraccion == "Interactuar")
            textoInteraccion = TextoInteraccion;

        var sprite = GetComponent<SpriteRenderer>();
        if (sprite != null && sprite.sprite == null) sprite.sprite = Iconos.Mostrador;
    }

    public override void Interactuar()
    {
        AlExaminar?.Invoke();

        var lineas = new[] { new DialogueLine(hablante, descripcion) };
        if (DialogueRunner.Instancia == null)
        {
            if (abreTickets) GameUI.Instancia?.AbrirTickets();
            return;
        }

        DialogueRunner.Instancia.Reproducir(lineas, abreTickets
            ? new System.Action(() => GameUI.Instancia?.AbrirTickets())
            : null);
    }
}
