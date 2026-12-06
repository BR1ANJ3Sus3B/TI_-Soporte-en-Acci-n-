using UnityEngine;

/// <summary>Permite interactuar con el objeto cercano pulsando E.</summary>
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float alcance = 1.9f;
    [SerializeField] private KeyCode teclaInteraccion = KeyCode.E;
    private InteractableBase cercano;

    private void Update()
    {
        if (DialogueRunner.Instancia != null &&
            (DialogueRunner.Instancia.Activo || DialogueRunner.Instancia.CerradoEsteFrame))
        {
            cercano = null;
            return;
        }
        if (GameUI.Instancia != null && (GameUI.Instancia.BannerVisible || GameUI.Instancia.DecisionVisible))
        {
            cercano = null;
            return;
        }
        cercano = InteractableBase.MasCercano(transform.position, alcance);
        if (cercano != null && Input.GetKeyDown(teclaInteraccion)) cercano.Interactuar();
    }

    private void OnGUI()
    {
        if (cercano == null || !cercano.PuedeInteractuar) return;
        var ancho = 360f;
        GUI.Box(new Rect((Screen.width - ancho) / 2f, Screen.height - 60f, ancho, 36f),
            "[E] " + cercano.TextoInteraccion);
    }
}
