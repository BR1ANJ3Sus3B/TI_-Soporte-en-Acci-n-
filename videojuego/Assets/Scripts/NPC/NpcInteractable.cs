using System;
using UnityEngine;

/// <summary>
/// Personaje no jugable con el que se puede hablar. No decide qué dice: la misión se
/// suscribe a <see cref="Interactuado"/> y elige el diálogo según el punto de la trama.
/// </summary>
public class NpcInteractable : InteractableBase
{
    [Header("Personaje")]
    public string nombre = "Martín";

    [Tooltip("Se puede hablar aunque el jugador ya haya hablado antes.")]
    public bool siempreDisponible = true;

    public event Action<NpcInteractable> Interactuado;

    private Transform visual;
    private Vector3 escalaOriginal;
    private float faseAnimacion;
    private float reaccionHasta;

    public override bool PuedeInteractuar => base.PuedeInteractuar && siempreDisponible;

    public override string TextoInteraccion => "Hablar con " + nombre;

    void Awake()
    {
        if (string.IsNullOrEmpty(textoInteraccion) || textoInteraccion == "Interactuar")
            textoInteraccion = "Hablar con " + nombre;

        var sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null)
        {
            visual = sprite.transform;
            escalaOriginal = visual.localScale;
            faseAnimacion = transform.position.x * 0.37f + transform.position.y * 0.23f;
            AsegurarColision(sprite);
        }
    }

    private void AsegurarColision(SpriteRenderer sprite)
    {
        foreach (var existente in GetComponentsInChildren<Collider2D>())
            if (existente.enabled && !existente.isTrigger) return;

        var colision = sprite.gameObject.AddComponent<BoxCollider2D>();
        if (sprite.sprite == null)
        {
            colision.size = new Vector2(0.5f, 0.25f);
            colision.offset = new Vector2(0f, -0.35f);
            return;
        }

        var limites = sprite.sprite.bounds;
        colision.size = new Vector2(limites.size.x * 0.65f, limites.size.y * 0.2f);
        colision.offset = new Vector2(limites.center.x, limites.min.y + colision.size.y * 0.5f);
    }

    void Update()
    {
        if (visual == null) return;
        float respiracion = Mathf.Sin(Time.time * 2f + faseAnimacion) * 0.018f;
        float reaccion = Time.time < reaccionHasta
            ? Mathf.Sin((reaccionHasta - Time.time) * Mathf.PI / 0.35f) * 0.06f
            : 0f;
        visual.localScale = new Vector3(escalaOriginal.x * (1f - respiracion * 0.5f),
            escalaOriginal.y * (1f + respiracion + reaccion), escalaOriginal.z);
    }

    protected override void OnDisable()
    {
        if (visual != null) visual.localScale = escalaOriginal;
        base.OnDisable();
    }

    public override void Interactuar()
    {
        reaccionHasta = Time.time + 0.35f;
        Interactuado?.Invoke(this);
    }
}
