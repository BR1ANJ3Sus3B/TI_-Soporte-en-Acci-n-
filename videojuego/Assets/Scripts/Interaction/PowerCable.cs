using System;
using UnityEngine;

/// <summary>
/// Cable de alimentación suelto. Solo aparece cuando el diagnóstico ya confirmó que la
/// causa del fallo es la alimentación. Al recogerlo pasa al inventario del técnico y
/// desaparece del suelo; instalarlo es una acción aparte sobre el equipo.
/// </summary>
public class PowerCable : InteractableBase
{
    [SerializeField] private SpriteRenderer visual;

    public bool Recogido { get; private set; }

    /// <summary>Se dispara cuando el jugador lo recoge del suelo.</summary>
    public event Action AlRecoger;

    public SpriteRenderer Visual => visual;

    public override bool PuedeInteractuar => base.PuedeInteractuar && !Recogido;

    public override string TextoInteraccion => "Recoger el cable de alimentación";

    void Awake()
    {
        if (visual == null) visual = GetComponent<SpriteRenderer>();
        if (visual != null && visual.sprite == null) visual.sprite = Iconos.Cable;
        textoInteraccion = "Recoger el cable de alimentación";
    }

    public override void Interactuar()
    {
        if (Recogido) return;

        Recogido = true;
        if (visual != null) visual.enabled = false;

        AlRecoger?.Invoke();
        gameObject.SetActive(false);
    }

    /// <summary>Vuelve a dejar el cable suelto y visible en el suelo.</summary>
    public void Reiniciar()
    {
        Recogido = false;
        if (visual != null) visual.enabled = true;
        gameObject.SetActive(true);
    }
}
