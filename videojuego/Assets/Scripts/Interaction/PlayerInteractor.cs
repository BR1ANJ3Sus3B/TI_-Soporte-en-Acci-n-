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
        if (FinalSabotaje.CinematicaActiva || (DialogueRunner.Instancia != null &&
            (DialogueRunner.Instancia.Activo || DialogueRunner.Instancia.CerradoEsteFrame)))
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
        bool toque = GameUI.Instancia?.Controles?.ConsumirInteraccion() == true;
        if (cercano != null && (Input.GetKeyDown(teclaInteraccion) || toque))
        {
            AudioManager.Interaccion();
            cercano.Interactuar();
        }
    }

    private void OnGUI()
    {
        if (cercano == null || !cercano.PuedeInteractuar || GameUI.Instancia?.DialogoVisible == true) return;

        // Se dibuja en el mismo espacio virtual que el resto de la interfaz (960x540).
        Rect segura = ControlesTactiles.AreaSegura;
        float escala = Mathf.Min(segura.width / 960f, segura.height / 540f);
        if (escala <= 0) return;
        var matrizAnterior = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3(segura.xMin, Screen.height - segura.yMax, 0),
            Quaternion.identity, new Vector3(escala, escala, 1));

        float ancho = segura.width / escala;
        float alto = segura.height / escala;

        if (estiloPrompt == null)
        {
            estiloPrompt = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.88f, 0.96f, 1f) }
            };
        }

        float w = Mathf.Min(360f, ancho * .39f);
        var contenido = new GUIContent((ControlesTactiles.Activos ? "" : "[ E ]   ") + cercano.TextoInteraccion);
        float h = Mathf.Max(28f, estiloPrompt.CalcHeight(contenido, w - 24f) + 8f);
        var area = new Rect((ancho - w) * .5f, alto - 49f - h, w, h);
        var colorAnterior = GUI.color;

        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(new Rect(area.x + 4f, area.y + 5f, area.width, area.height), Texture2D.whiteTexture);

        GUI.color = new Color(0.015f, 0.035f, 0.075f, 0.94f);
        GUI.DrawTexture(area, Texture2D.whiteTexture);

        GUI.color = new Color(0.29f, 0.90f, 1f, 1f);
        GUI.DrawTexture(new Rect(area.x, area.y, 4f, area.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(area.x, area.y, area.width, 2f), Texture2D.whiteTexture);

        GUI.color = colorAnterior;

        GUI.Label(new Rect(area.x + 12f, area.y + 4f, area.width - 24f, area.height - 8f), contenido, estiloPrompt);

        GUI.matrix = matrizAnterior;
    }
}
