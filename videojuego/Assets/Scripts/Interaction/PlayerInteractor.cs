using UnityEngine;

/// <summary>Permite interactuar con el objeto cercano pulsando E.</summary>
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float alcance = 1.9f;
    [SerializeField] private KeyCode teclaInteraccion = KeyCode.E;
    private InteractableBase cercano;
    private GUIStyle estiloPrompt;

    private void Update()
    {
        if (DialogueRunner.Instancia != null &&
            (DialogueRunner.Instancia.Activo || DialogueRunner.Instancia.CerradoEsteFrame))
        {
            cercano = null;
            return;
        }
        if (GameUI.Instancia != null &&
            (GameUI.Instancia.BannerVisible || GameUI.Instancia.DecisionVisible || GameUI.Instancia.PanelVisible))
        {
            cercano = null;
            return;
        }
        cercano = InteractableBase.MasCercano(transform.position, alcance);
        if (cercano != null && Input.GetKeyDown(teclaInteraccion))
        {
            AudioManager.Interaccion();
            cercano.Interactuar();
        }
    }

    private void OnGUI()
    {
        if (cercano == null || !cercano.PuedeInteractuar) return;

        // Se dibuja en el mismo espacio virtual que el resto de la interfaz (960x540).
        float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        var matrizAnterior = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

        float ancho = Screen.width / escala;
        float alto = Screen.height / escala;

        if (estiloPrompt == null)
        {
            estiloPrompt = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.88f, 0.96f, 1f) }
            };
        }

        var area = new Rect((ancho - 460f) * 0.5f, alto - 98f, 460f, 44f);
        var colorAnterior = GUI.color;

        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(new Rect(area.x + 4f, area.y + 5f, area.width, area.height), Texture2D.whiteTexture);

        GUI.color = new Color(0.015f, 0.035f, 0.075f, 0.94f);
        GUI.DrawTexture(area, Texture2D.whiteTexture);

        GUI.color = new Color(0.29f, 0.90f, 1f, 1f);
        GUI.DrawTexture(new Rect(area.x, area.y, 4f, area.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(area.x, area.y, area.width, 2f), Texture2D.whiteTexture);

        GUI.color = colorAnterior;

        GUI.Label(new Rect(area.x + 16f, area.y + 11f, area.width - 32f, area.height - 22f),
            "[ E ]   " + cercano.TextoInteraccion, estiloPrompt);

        GUI.matrix = matrizAnterior;
    }
}
