using UnityEngine;

/// <summary>Joystick multitáctil y acciones sobre la interfaz IMGUI existente.</summary>
[DefaultExecutionOrder(-30)]
public sealed class ControlesTactiles : MonoBehaviour
{
    private enum Accion { Ninguna, Interactuar, Tickets, Maletin, Pausa }

    public static bool Activos => Application.isMobilePlatform;
    public Vector2 Eje { get; private set; }
    public bool Corriendo => dedoCorrer >= 0;

    private int dedoJoystick = -1;
    private int dedoCorrer = -1;
    private int dedoAccion = -1;
    private Accion accionActual;
    private bool accionDentro;
    private bool interaccionPendiente;
    private GUIStyle texto;
    private static readonly Color Fondo = new Color(0.02f, 0.10f, 0.17f, 0.92f);
    private static readonly Color Pulsado = new Color(0.06f, 0.38f, 0.50f, 0.98f);
    private static readonly Color Cian = new Color(0.29f, 0.90f, 1f);

    public bool ConsumirInteraccion()
    {
        bool pendiente = interaccionPendiente;
        interaccionPendiente = false;
        return pendiente;
    }

    private void OnApplicationFocus(bool activo)
    {
        if (!activo) Limpiar();
    }

    private void OnApplicationPause(bool pausado)
    {
        if (pausado) Limpiar();
    }

    private void OnDisable() => Limpiar();

    private void Limpiar()
    {
        dedoJoystick = dedoCorrer = dedoAccion = -1;
        accionActual = Accion.Ninguna;
        accionDentro = false;
        Eje = Vector2.zero;
        interaccionPendiente = false;
    }

    private static bool Bloqueado(GameUI ui) => ui == null || ui.PanelVisible || ui.BannerVisible ||
        ui.DecisionVisible || ui.DialogoVisible || DialogueRunner.Instancia?.Activo == true || FinalSabotaje.CinematicaActiva;

    public static Rect AreaSegura
    {
        get
        {
            Rect area = Screen.safeArea;
            return Activos && area.width > 0 && area.height > 0 ? area : new Rect(0, 0, Screen.width, Screen.height);
        }
    }

    private readonly struct Distribucion
    {
        public readonly Rect Joystick, Interactuar, Correr, Tickets, Maletin, Pausa;

        public Distribucion(float ancho, float alto)
        {
            Joystick = new Rect(18, alto - 164, 146, 146);
            Interactuar = new Rect(ancho - 198, alto - 94, 180, 76);
            Correr = new Rect(ancho - 138, alto - 162, 120, 58);
            Tickets = new Rect(ancho - 366, 18, 104, 52);
            Maletin = new Rect(ancho - 252, 18, 120, 52);
            Pausa = new Rect(ancho - 122, 18, 104, 52);
        }

        public Accion AccionEn(Vector2 punto)
        {
            if (Interactuar.Contains(punto)) return Accion.Interactuar;
            if (Tickets.Contains(punto)) return Accion.Tickets;
            if (Maletin.Contains(punto)) return Accion.Maletin;
            if (Pausa.Contains(punto)) return Accion.Pausa;
            return Accion.Ninguna;
        }
    }

    private void Update()
    {
        var ui = GameUI.Instancia;
        if (!Activos || Bloqueado(ui)) { Limpiar(); return; }
        interaccionPendiente = false;
        Rect segura = AreaSegura;
        float escala = Escala(segura);
        if (escala <= 0f) { Limpiar(); return; }
        var distribucion = new Distribucion(segura.width / escala, segura.height / escala);
        bool joystickPresente = false, correrPresente = false, accionPresente = false;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch toque = Input.GetTouch(i);
            Vector2 punto = new Vector2((toque.position.x - segura.xMin) / escala, (segura.yMax - toque.position.y) / escala);
            Accion accion = ProcesarToque(toque.fingerId, toque.phase, punto, distribucion);
            joystickPresente |= toque.fingerId == dedoJoystick;
            correrPresente |= toque.fingerId == dedoCorrer;
            accionPresente |= toque.fingerId == dedoAccion;
            switch (accion)
            {
                case Accion.Interactuar: interaccionPendiente = true; break;
                case Accion.Tickets: Limpiar(); ui.AbrirTickets(); return;
                case Accion.Maletin: Limpiar(); ui.AbrirInventario(); return;
                case Accion.Pausa: Limpiar(); ui.AbrirPausa(); return;
            }
        }
        if (!joystickPresente) { dedoJoystick = -1; Eje = Vector2.zero; }
        if (!correrPresente) dedoCorrer = -1;
        if (!accionPresente) { dedoAccion = -1; accionActual = Accion.Ninguna; accionDentro = false; }
    }

    private Accion ProcesarToque(int id, TouchPhase fase, Vector2 punto, Distribucion distribucion)
    {
        if (fase == TouchPhase.Began)
        {
            if (dedoJoystick < 0 && distribucion.Joystick.Contains(punto)) dedoJoystick = id;
            else if (dedoCorrer < 0 && distribucion.Correr.Contains(punto)) dedoCorrer = id;
            else if (dedoAccion < 0)
            {
                accionActual = distribucion.AccionEn(punto);
                if (accionActual != Accion.Ninguna) dedoAccion = id;
            }
        }

        bool termino = fase == TouchPhase.Ended || fase == TouchPhase.Canceled;
        if (id == dedoJoystick)
        {
            Vector2 delta = punto - distribucion.Joystick.center;
            Vector2 eje = Vector2.ClampMagnitude(new Vector2(delta.x, -delta.y) / 50f, 1f);
            Eje = termino || eje.sqrMagnitude < 0.12f * 0.12f ? Vector2.zero : eje;
            if (termino) dedoJoystick = -1;
        }
        else if (id == dedoCorrer)
        {
            if (termino) dedoCorrer = -1;
        }
        else if (id == dedoAccion)
        {
            accionDentro = distribucion.AccionEn(punto) == accionActual;
            if (termino)
            {
                Accion confirmada = fase == TouchPhase.Ended && accionDentro ? accionActual : Accion.Ninguna;
                dedoAccion = -1;
                accionActual = Accion.Ninguna;
                accionDentro = false;
                return confirmada;
            }
        }
        return Accion.Ninguna;
    }

    private static float Escala(Rect segura) => Mathf.Min(segura.width / 960f, segura.height / 540f);

    private void OnGUI()
    {
        if (!Activos || Bloqueado(GameUI.Instancia)) return;
        Rect segura = AreaSegura;
        float escala = Escala(segura);
        if (escala <= 0f) return;
        var matriz = GUI.matrix;
        int profundidad = GUI.depth;
        GUI.depth = -1;
        GUI.matrix = Matrix4x4.TRS(new Vector3(segura.xMin, Screen.height - segura.yMax, 0),
            Quaternion.identity, new Vector3(escala, escala, 1));
        var distribucion = new Distribucion(segura.width / escala, segura.height / escala);
        if (texto == null)
            texto = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };

        Rect joystick = distribucion.Joystick;
        Panel(joystick, null, dedoJoystick >= 0);
        GUI.Label(new Rect(joystick.x, joystick.yMax - 30, joystick.width, 25), "MOVER", texto);
        Vector2 palanca = joystick.center + new Vector2(Eje.x, -Eje.y) * 39f;
        Rellenar(new Rect(palanca.x - 12, palanca.y - 12, 24, 24), new Color(Cian.r, Cian.g, Cian.b, 0.85f));

        Panel(distribucion.Interactuar, "INTERACTUAR", accionDentro && accionActual == Accion.Interactuar);
        Panel(distribucion.Correr, "CORRER", Corriendo);
        Panel(distribucion.Tickets, "TICKETS", accionDentro && accionActual == Accion.Tickets);
        Panel(distribucion.Maletin, "MALETÍN", accionDentro && accionActual == Accion.Maletin);
        Panel(distribucion.Pausa, "PAUSA", accionDentro && accionActual == Accion.Pausa);
        GUI.matrix = matriz;
        GUI.depth = profundidad;
    }

    private void Panel(Rect area, string etiqueta, bool pulsado)
    {
        Rellenar(area, pulsado ? Pulsado : Fondo);
        Rellenar(new Rect(area.x, area.y, area.width, 2), Cian);
        Rellenar(new Rect(area.x, area.y, 2, area.height), Cian);
        Rellenar(new Rect(area.x, area.yMax - 2, area.width, 2), Cian);
        Rellenar(new Rect(area.xMax - 2, area.y, 2, area.height), Cian);
        if (etiqueta != null) GUI.Label(area, etiqueta, texto);
    }

    private static void Rellenar(Rect area, Color color)
    {
        Color previo = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(area, Texture2D.whiteTexture);
        GUI.color = previo;
    }
}
