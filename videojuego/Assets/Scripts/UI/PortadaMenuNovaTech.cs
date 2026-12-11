using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Icono = IconosMenuNovaTech.Icono;

/// <summary>Composición y navegación de la portada. Las acciones siguen en MainMenuController.</summary>
internal sealed class PortadaMenuNovaTech : IDisposable
{
    internal static readonly Color Fondo = new Color32(16, 28, 52, 255);
    internal static readonly Color Superficie = new Color32(11, 19, 36, 255);
    internal static readonly Color Cian = new Color32(74, 228, 236, 255);
    internal static readonly Color Violeta = new Color32(154, 124, 255, 255);
    internal static readonly Color Verde = new Color32(65, 222, 167, 255);
    internal static readonly Color Oro = new Color32(255, 180, 91, 255);
    internal static readonly Color Rojo = new Color32(239, 68, 68, 255);
    internal static readonly Color Claro = new Color32(243, 247, 255, 255);
    internal static readonly Color Secundario = new Color32(169, 183, 204, 255);
    internal static readonly Color Borde = new Color32(52, 68, 95, 255);
    private readonly RectTransform areaSegura, zona, tooltip;
    private readonly CanvasGroup grupo;
    private readonly IconosMenuNovaTech iconos = new IconosMenuNovaTech();
    private readonly Font fuente;
    private readonly TMP_FontAsset fuenteTmp;
    private readonly Action<string> tituloJugar, pistas, rango, textoTooltip;
    private readonly GraficoMenuNovaTech[] indicadores;
    private readonly BotonMenuNovaTech jugar, musica, sonido;
    private readonly RawImage iconoMusica, iconoSonido;
    private readonly Image estadoMusica, estadoSonido;
    private readonly Image[] luces;
    private int ultimoPulso = -1;
    private BotonMenuNovaTech dueñoTooltip;
    private Rect seguraAnterior;
    private Vector2 pantallaAnterior;

    internal PortadaMenuNovaTech(MainMenuController menu, Sprite oficina, string accion, int completadas, int total, int xp)
    {
        fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        // El paquete está instalado; no activar TMP sin sus recursos esenciales (la intro conserva uGUI Text).
        var configuracionTmp = Resources.Load<TMP_Settings>("TMP Settings");
        fuenteTmp = configuracionTmp != null ? TMP_Settings.defaultFontAsset : null;
        if (fuenteTmp != null && (fuenteTmp.material == null || !fuenteTmp.HasCharacters("ACCIÓN · TÉCNICO ¿Salir?"))) fuenteTmp = null;
        var raiz = Rect(menu.transform, "Portada NovaTech", 0, 0, 1, 1);
        Plano(raiz, Fondo);
        if (oficina != null)
        {
            var fondo = Rect(raiz, "Oficina nocturna · arte original", 0, 0, 1, 1);
            var ajuste = fondo.gameObject.AddComponent<AspectRatioFitter>();
            ajuste.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            ajuste.aspectRatio = oficina.rect.width / oficina.rect.height;
            Plano(fondo, Color.white).sprite = oficina;
            luces = new[]
            {
                LuzOficina(fondo, 1220, 326, Cian), LuzOficina(fondo, 1278, 332, Verde),
                LuzOficina(fondo, 1370, 281, Verde), LuzOficina(fondo, 915, 210, Rojo)
            };
        }
        Plano(Rect(raiz, "Velo de contraste", 0, 0, 1, 1), Alfa(Fondo, .15f));
        areaSegura = Rect(raiz, "Área segura", 0, 0, 1, 1);
        zona = Rect(areaSegura, "Composición 16 a 9", 0, 0, 1, 1);
        var encuadre = zona.gameObject.AddComponent<AspectRatioFitter>();
        encuadre.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        encuadre.aspectRatio = 16f / 9f;
        grupo = zona.gameObject.AddComponent<CanvasGroup>();
        ConstruirCabecera();

        var botones = Rect(zona, "Botones", 0, 0, 1, 1);
        var misiones = Principal(botones, "Boton_Misiones", "MISIONES", "01   /   EXPEDIENTE", Icono.Misiones, Verde,
            menu.Misiones, new Rect(.169f, .183f, .181f, .237f), false, out _);
        jugar = Principal(botones, "Boton_Jugar", accion, "02   /   OPERACIONES", Icono.Jugar, Cian,
            menu.Jugar, new Rect(.382f, .158f, .236f, .302f), true, out tituloJugar);
        var ajustes = Principal(botones, "Boton_Ajustes", "AJUSTES", "03   /   SISTEMA", Icono.Ajustes, Violeta,
            menu.Ajustes, new Rect(.650f, .183f, .181f, .237f), false, out _);

        var izquierda = Rect(zona, "Lateral_Izquierda", .039f, .66f, .102f, .955f);
        var derecha = Rect(zona, "Lateral_Derecha", .898f, .66f, .961f, .955f);
        musica = Lateral(izquierda, "Boton_Musica", Icono.Musica, Cian, .70f, menu.AlternarMusica,
            () => AudioManager.MusicaActiva ? "Música activada" : "Música desactivada", out iconoMusica, out estadoMusica);
        sonido = Lateral(izquierda, "Boton_Sonido", Icono.Sonido, Cian, .35f, menu.AlternarSonido,
            () => AudioManager.SonidoActivo ? "Efectos activados" : "Efectos desactivados", out iconoSonido, out estadoSonido);
        var perfil = Lateral(derecha, "Boton_Perfil", Icono.Perfil, Cian, .70f, menu.Perfil, () => "Perfil de Alex", out _, out _);
        var intro = Lateral(derecha, "Boton_Introduccion", Icono.Intro, Violeta, .35f, menu.VerIntroduccion, () => "Ver introducción", out _, out _);
        BotonMenuNovaTech salir = null;
        if (!ControlesTactiles.Activos)
            salir = Lateral(derecha, "Boton_Salir", Icono.Salir, Rojo, 0f, menu.Salir, () => "Salir del videojuego", out _, out _);

        var pie = Rect(zona, "Barra de información", .025f, .023f, .975f, .102f);
        Marco(pie, Borde, Alfa(Superficie, .93f), 15f, 2f, .1f);
        Plano(Rect(pie, "Divisor izquierdo", .293f, .23f, .295f, .77f), Borde);
        Plano(Rect(pie, "Divisor derecho", .704f, .23f, .706f, .77f), Borde);
        Etiqueta(pie, "Juego y versión", "TI: SOPORTE EN ACCIÓN · v1.0", 22, Secundario, .023f, .20f, .277f, .8f, TextAnchor.MiddleLeft, false);
        pistas = Etiqueta(pie, "Pistas", "", 24, Verde, .315f, .42f, .684f, .88f, TextAnchor.MiddleCenter);
        rango = Etiqueta(pie, "Nivel real", "", 22, Claro, .733f, .47f, .975f, .89f, TextAnchor.MiddleRight);
        Glifo(pie, "Candado", Icono.Candado, Verde, .832f, .14f, .851f, .43f);
        Etiqueta(pie, "Estado de sesión", "SESIÓN SEGURA", 16, Verde, .855f, .1f, .975f, .45f, TextAnchor.MiddleRight);
        indicadores = new GraficoMenuNovaTech[total];
        for (int i = 0; i < total; i++)
        {
            float x = .424f + .04f * i;
            indicadores[i] = Marco(Rect(pie, "Pista " + (i + 1), x, .19f, x + .032f, .28f), Borde, Fondo, 12f, 2f, 0f);
        }
        tooltip = Rect(zona, "Ayuda contextual", 0, 0, 1, 1);
        Marco(tooltip, Borde, Superficie, 12f, 2f, 0f);
        textoTooltip = Etiqueta(tooltip, "Descripción", "", 21, Claro, .04f, .05f, .96f, .95f, TextAnchor.MiddleCenter, false);
        tooltip.gameObject.SetActive(false);

        Navegacion(misiones, sonido, jugar, musica, null);
        Navegacion(jugar, misiones, ajustes, perfil, null);
        Navegacion(ajustes, jugar, intro, intro, null);
        Navegacion(musica, null, perfil, null, sonido);
        Navegacion(sonido, null, jugar, musica, misiones);
        Navegacion(perfil, musica, null, null, intro);
        Navegacion(intro, jugar, null, perfil, salir != null ? salir : ajustes);
        if (salir != null) Navegacion(salir, ajustes, null, intro, ajustes);
        Ajustar();
        Actualizar(accion, completadas, xp);
        ReflejarAudio();
    }

    private void ConstruirCabecera()
    {
        var cabecera = Rect(zona, "Cabecera", .143f, .635f, .857f, .968f);
        Marco(cabecera, Cian, Superficie, 19f, 5f, .64f);
        Marca(cabecera, .032f, .875f, false); Marca(cabecera, .968f, .875f, true);
        var separador = Rect(cabecera, "Placa corporativa", .035f, .062f, .965f, .224f);
        Plano(separador, Fondo);
        Plano(Rect(separador, "Filo cian", 0, .95f, 1, 1), Alfa(Cian, .52f));
        Etiqueta(separador, "Subtítulo", "NOVATECH SOLUTIONS  ·  SOPORTE TÉCNICO", 30, Claro, .12f, .08f, .88f, .92f, TextAnchor.MiddleCenter, true, 6f);
        Plano(Rect(separador, "Código izquierdo", .025f, .44f, .093f, .5f), Oro);
        Plano(Rect(separador, "Código derecho", .907f, .44f, .975f, .5f), Oro);

        Marco(Rect(cabecera, "Panel de retrato", .044f, .224f, .294f, .94f), Borde, Fondo, 17f, 2f, 0f);
        for (int i = 0; i < 6; i++)
        {
            float y = .27f + i * .101f;
            Plano(Rect(cabecera, "Circuito de retrato", .055f, y, .283f, y + .006f), Alfa(Cian, .16f));
        }
        var storyboard = Resources.Load<StoryboardIntroduccion>("StoryboardIntroduccion");
        if (storyboard != null && storyboard.viñetas != null && storyboard.viñetas.Length > 6)
            Rect(cabecera, "Alex · ilustración original", .055f, .225f, .288f, .932f).gameObject.AddComponent<RetratoMenuNovaTech>().Mostrar(storyboard.viñetas[6]);
        Marco(Rect(cabecera, "Credencial de Alex", .06f, .242f, .133f, .351f), Cian, Superficie, 8f, 2f, 0f);
        Etiqueta(cabecera, "Identificador", "ALEX", 19, Cian, .064f, .246f, .129f, .348f, TextAnchor.MiddleCenter);

        Etiqueta(cabecera, "TI", "TI:", 146, Cian, .306f, .532f, .412f, .939f, TextAnchor.MiddleRight, true, 0f, false, true);
        Etiqueta(cabecera, "SOPORTE", "SOPORTE", 146, Claro, .416f, .532f, .829f, .939f, TextAnchor.MiddleLeft, true, 0f, false, true);
        Marco(Rect(cabecera, "Placa EN ACCIÓN", .314f, .268f, .81f, .546f), Oro, Fondo, 26f, 3f, .22f);
        Etiqueta(cabecera, "EN ACCIÓN", "EN ACCIÓN", 86, Oro, .338f, .282f, .787f, .528f, TextAnchor.MiddleCenter, true, 0f, true, true);
        Glifo(cabecera, "Portátil", Icono.Portatil, Cian, .817f, .304f, .906f, .619f);
        Glifo(cabecera, "Servidor", Icono.Servidor, Verde, .902f, .304f, .966f, .548f);
        Etiqueta(cabecera, "Código del equipo", "NT / 01", 17, Secundario, .834f, .665f, .964f, .746f, TextAnchor.MiddleRight, false);
        Plano(Rect(cabecera, "LED de equipo", .948f, .773f, .957f, .806f), Verde);
    }

    private static void Marca(RectTransform padre, float x, float y, bool espejo)
    {
        float a = espejo ? x - .059f : x;
        Plano(Rect(padre, "Acento superior", a, y, a + .059f, y + .012f), Oro);
        Plano(Rect(padre, "Codo de acento", x - .003f, y - .037f, x + .003f, y + .012f), Oro);
    }

    private BotonMenuNovaTech Principal(RectTransform padre, string nombre, string texto, string codigo, Icono icono,
        Color acento, UnityAction accion, Rect posicion, bool central, out Action<string> etiqueta)
    {
        var area = Rect(padre, nombre, posicion.xMin, posicion.yMin, posicion.xMax, posicion.yMax);
        var marco = Marco(area, acento, Superficie, central ? 34f : 27f, central ? 7f : 5f, .55f, 12f);
        marco.raycastTarget = true;
        var grafico = Glifo(area, "Icono pixel", icono, acento, .27f, .343f, .73f, .853f);
        for (int i = 0; i < 3; i++)
        {
            float x = .10f + i * .025f;
            Plano(Rect(area, "Puntos de circuito", x, .799f, x + .011f, .816f), Alfa(acento, .6f));
        }
        Plano(Rect(area, "Banda del rótulo", .072f, .091f, .928f, .345f), Superficie);
        Plano(Rect(area, "Separador de rótulo", .074f, .341f, .926f, .35f), acento);
        Etiqueta(area, "Código de acceso", codigo, central ? 18 : 16, acento, .12f, .848f, .88f, .947f, TextAnchor.MiddleRight, false);
        etiqueta = Etiqueta(area, "Etiqueta", texto, central ? 64 : 46, Claro, .104f, .108f, .896f, .326f, TextAnchor.MiddleCenter, true, 0f, false, true);
        var boton = area.gameObject.AddComponent<BotonMenuNovaTech>();
        boton.Preparar(grafico, acento, Borde, central, null, MostrarTooltip);
        boton.onClick.AddListener(accion);
        return boton;
    }

    private BotonMenuNovaTech Lateral(RectTransform padre, string nombre, Icono icono, Color acento, float y,
        UnityAction accion, Func<string> ayuda, out RawImage grafico, out Image estado)
    {
        var area = Rect(padre, nombre, .08f, y, .92f, y + .30f);
        Marco(area, acento, Superficie, 18f, 3f, .3f, 5f).raycastTarget = true;
        grafico = Glifo(area, "Icono pixel", icono, acento, .19f, .17f, .81f, .83f);
        estado = Plano(Rect(area, "Indicador", .74f, .14f, .84f, .21f), acento);
        var boton = area.gameObject.AddComponent<BotonMenuNovaTech>();
        boton.Preparar(grafico, acento, Borde, false, ayuda, MostrarTooltip);
        boton.onClick.AddListener(accion);
        return boton;
    }

    private void MostrarTooltip(BotonMenuNovaTech boton, string texto)
    {
        if (tooltip == null || !grupo.interactable) return;
        if (string.IsNullOrEmpty(texto))
        {
            if (dueñoTooltip != boton) return;
            dueñoTooltip = null;
            tooltip.gameObject.SetActive(false);
            return;
        }
        dueñoTooltip = boton;
        var area = (RectTransform)boton.transform;
        Vector3 p = zona.InverseTransformPoint(area.TransformPoint(area.rect.center));
        float y = Mathf.InverseLerp(zona.rect.yMin, zona.rect.yMax, p.y);
        bool izquierda = p.x < zona.rect.center.x;
        tooltip.anchorMin = new Vector2(izquierda ? .111f : .73f, y - .026f);
        tooltip.anchorMax = new Vector2(izquierda ? .27f : .889f, y + .026f);
        tooltip.offsetMin = tooltip.offsetMax = Vector2.zero;
        textoTooltip(texto);
        tooltip.gameObject.SetActive(true);
    }

    internal void Interactiva(bool activa)
    {
        if (grupo == null) return;
        grupo.interactable = grupo.blocksRaycasts = activa;
        if (!activa)
        {
            dueñoTooltip = null;
            tooltip.gameObject.SetActive(false);
        }
    }

    internal void Enfocar()
    {
        if (EventSystem.current != null && grupo.interactable) EventSystem.current.SetSelectedGameObject(jugar.gameObject);
    }

    internal void Actualizar(string accion, int completadas, int xp)
    {
        tituloJugar(accion);
        pistas($"EXPEDIENTE NOVATECH  ·  {completadas}/{indicadores.Length} PISTAS");
        rango($"TÉCNICO DE SOPORTE  ·  NIVEL {1 + Mathf.Max(xp, 0) / GameUI.XpPorNivel}");
        for (int i = 0; i < indicadores.Length; i++)
        {
            indicadores[i].Acento = i < completadas ? Verde : Borde;
            indicadores[i].Superficie = i < completadas ? Verde : Fondo;
            indicadores[i].SetVerticesDirty();
        }
    }

    internal void ReflejarAudio()
    {
        iconoMusica.color = AudioManager.MusicaActiva ? Cian : Secundario;
        iconoSonido.color = AudioManager.SonidoActivo ? Cian : Secundario;
        estadoMusica.color = AudioManager.MusicaActiva ? Verde : Rojo;
        estadoSonido.color = AudioManager.SonidoActivo ? Verde : Rojo;
        musica.RefrescarTooltip();
        sonido.RefrescarTooltip();
    }

    internal void Ajustar()
    {
        Vector2 pantalla = new Vector2(Screen.width, Screen.height);
        Rect segura = ControlesTactiles.AreaSegura;
        if (pantalla.x < 1f || pantalla.y < 1f || (seguraAnterior == segura && pantallaAnterior == pantalla)) return;
        seguraAnterior = segura;
        pantallaAnterior = pantalla;
        areaSegura.anchorMin = new Vector2(segura.xMin / pantalla.x, segura.yMin / pantalla.y);
        areaSegura.anchorMax = new Vector2(segura.xMax / pantalla.x, segura.yMax / pantalla.y);
    }

    private static Image LuzOficina(RectTransform padre, float x, float y, Color tono) =>
        Plano(Rect(padre, "LED ambiental", x / 1536f, 1f - (y + 4) / 1024f, (x + 5) / 1536f, 1f - y / 1024f), Alfa(tono, .18f));

    internal void ActualizarLuces()
    {
        if (luces == null) return;
        int pulso = Mathf.FloorToInt(Time.unscaledTime * 12f);
        if (pulso == ultimoPulso) return;
        ultimoPulso = pulso;
        for (int i = 0; i < luces.Length; i++)
        {
            Color color = luces[i].color;
            color.a = .18f + .14f * Mathf.Sin(Time.unscaledTime * (1.17f + i * .29f) + i * 1.9f);
            luces[i].color = color;
        }
    }

    public void Dispose() { if (iconos.Textura != null) UnityEngine.Object.Destroy(iconos.Textura); }

    private static void Navegacion(Selectable boton, Selectable izquierda, Selectable derecha, Selectable arriba, Selectable abajo)
    {
        boton.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = izquierda,
            selectOnRight = derecha, selectOnUp = arriba, selectOnDown = abajo };
    }

    private RawImage Glifo(RectTransform padre, string nombre, Icono icono, Color color, float l, float b, float r, float t)
    {
        var rect = Rect(padre, nombre, l, b, r, t);
        var imagen = rect.gameObject.AddComponent<RawImage>();
        imagen.texture = iconos.Textura;
        imagen.uvRect = IconosMenuNovaTech.UV(icono);
        imagen.color = color;
        imagen.raycastTarget = false;
        var ajuste = rect.gameObject.AddComponent<AspectRatioFitter>();
        ajuste.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        ajuste.aspectRatio = 1f;
        // FitInParent ocupa todo el padre; se mantiene el rectángulo de colocación como contenedor.
        var contenedor = Rect(padre, nombre + " · área", l, b, r, t);
        rect.SetParent(contenedor, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return imagen;
    }

    private Action<string> Etiqueta(RectTransform padre, string nombre, string texto, int maximo, Color color,
        float l, float b, float r, float t, TextAnchor ancla, bool negrita = true, float espaciado = 0f, bool cursiva = false, bool relieve = false)
    {
        var rect = Rect(padre, nombre, l, b, r, t);
        if (fuenteTmp != null)
        {
            var tmp = rect.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.font = fuenteTmp;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMax = maximo;
            tmp.fontSizeMin = maximo * .46f;
            tmp.color = color;
            tmp.raycastTarget = false;
            tmp.characterSpacing = espaciado;
            tmp.fontStyle = (negrita ? FontStyles.Bold : FontStyles.Normal) | (cursiva ? FontStyles.Italic : FontStyles.Normal);
            tmp.alignment = ancla == TextAnchor.MiddleLeft ? TextAlignmentOptions.MidlineLeft : ancla == TextAnchor.MiddleRight ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.Midline;
            tmp.text = texto;
            return valor => tmp.text = valor;
        }
        var campo = rect.gameObject.AddComponent<Text>();
        campo.font = fuente;
        campo.fontStyle = cursiva ? (negrita ? FontStyle.BoldAndItalic : FontStyle.Italic) : negrita ? FontStyle.Bold : FontStyle.Normal;
        campo.fontSize = maximo;
        campo.alignment = ancla;
        campo.color = color;
        campo.raycastTarget = false;
        campo.resizeTextForBestFit = true;
        campo.resizeTextMinSize = Mathf.Max(12, maximo / 2);
        campo.resizeTextMaxSize = maximo;
        campo.horizontalOverflow = HorizontalWrapMode.Wrap;
        campo.verticalOverflow = VerticalWrapMode.Truncate;
        campo.text = texto;
        if (relieve)
        {
            var sombra = campo.gameObject.AddComponent<Shadow>();
            sombra.effectColor = Superficie;
            sombra.effectDistance = new Vector2(2.5f, -4f);
        }
        return valor => campo.text = valor;
    }

    private static GraficoMenuNovaTech Marco(RectTransform rect, Color borde, Color relleno, float corte, float grosor, float luz, float relieve = 0f)
    {
        var marco = rect.gameObject.AddComponent<GraficoMenuNovaTech>();
        marco.Acento = borde;
        marco.Superficie = relleno;
        marco.Sombra = Superficie;
        marco.Corte = corte;
        marco.Borde = grosor;
        marco.Luz = luz;
        marco.Relieve = relieve;
        marco.raycastTarget = false;
        return marco;
    }

    private static RectTransform Rect(Transform padre, string nombre, float l, float b, float r, float t)
    {
        var rect = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.gameObject.layer = padre.gameObject.layer;
        rect.SetParent(padre, false);
        rect.anchorMin = new Vector2(l, b);
        rect.anchorMax = new Vector2(r, t);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static Image Plano(RectTransform rect, Color color)
    {
        var imagen = rect.gameObject.AddComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;
        return imagen;
    }

    private static Color Alfa(Color color, float a) { color.a = a; return color; }
}
