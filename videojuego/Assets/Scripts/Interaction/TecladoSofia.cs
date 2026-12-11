using System;
using UnityEngine;

/// <summary>
/// Teclado de la computadora de Sofía. Solo aparece cuando el diagnóstico reveló que
/// Bloq Mayús está activado; al pulsarlo el jugador desactiva la tecla y el equipo
/// vuelve a escribir en minúsculas.
/// </summary>
public class TecladoSofia : InteractableBase
{
    [SerializeField] private SpriteRenderer visual;

    private bool desactivado;

    /// <summary>Se dispara cuando el jugador desactiva Bloq Mayús.</summary>
    public event Action AlDesactivar;

    public bool CapsDesactivado => desactivado;

    public override bool PuedeInteractuar => base.PuedeInteractuar && !desactivado;

    public override string TextoInteraccion => "Pulsar Bloq Mayús";

    void Awake()
    {
        if (visual == null) visual = GetComponent<SpriteRenderer>();
        if (visual != null && visual.sprite == null) visual.sprite = Iconos.Teclado;
        textoInteraccion = "Pulsar Bloq Mayús";
    }

    public override void Interactuar()
    {
        if (desactivado) return;

        desactivado = true;
        AlDesactivar?.Invoke();
        gameObject.SetActive(false);
    }

    /// <summary>Vuelve a dejarlo sobre la mesa con Bloq Mayús activado.</summary>
    public void Reiniciar()
    {
        desactivado = false;
        if (visual != null) visual.enabled = true;
    }
}
