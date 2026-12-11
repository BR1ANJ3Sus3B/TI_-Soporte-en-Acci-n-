using System;

/// <summary>Una acción del expediente dentro de la sala oculta.</summary>
public sealed class PuntoFinalSabotaje : InteractableBase
{
    private Func<bool> disponible;
    private Action usar;
    public override bool PuedeInteractuar => base.PuedeInteractuar && disponible?.Invoke() == true;

    public void Configurar(string etiqueta, Func<bool> visible, Action accion)
    {
        textoInteraccion = etiqueta;
        disponible = visible;
        usar = accion;
    }

    public override void Interactuar()
    {
        if (PuedeInteractuar) usar?.Invoke();
    }
}
