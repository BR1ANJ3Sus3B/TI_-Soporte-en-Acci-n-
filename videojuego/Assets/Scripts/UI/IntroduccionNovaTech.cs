using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Reproduce el storyboard sobre el Canvas del menú, sin arrancar servicios de partida.</summary>
public sealed class IntroduccionNovaTech : MonoBehaviour
{
    private static readonly float[] Duraciones = { 5.8f, 5.8f, 5.6f, 5.2f, 5.5f, 5.6f, 6.2f, 4.1f, 4.6f, 4.5f, 4.4f, 3.7f };
    private static readonly string[] Transcripcion =
    {
        "Narrador: Después de varios años estudiando Ingeniería en Desarrollo y Gestión de Software, Alex finalmente estaba listo para comenzar una nueva etapa.\nAlex: Todo lo que aprendí me ha preparado para este momento.",
        "Narrador: Su primer empleo en una empresa tecnológica sería la oportunidad de poner a prueba sus conocimientos.\nAlex: Mi primer día… Espero estar a la altura.",
        "Martín: Bienvenido a NovaTech, Alex. Tenemos tu primer ticket: Sofía no puede iniciar sesión en su computadora.\nAlex: Entendido. Iré a revisar qué sucede.",
        "Sofía: Alex, necesito entrar a mi computadora para continuar trabajando.\nAlex: Lo revisaré. Veamos qué está ocurriendo.",
        "Alex: Una computadora averiada, una red caída o un servidor fuera de servicio pueden detener el trabajo de decenas de personas. Primero debo investigar. Después encontraré la solución.",
        "Narrador: No todos los incidentes eran simples fallas técnicas. Alguien estaba intentando acceder a información que no debía.\nEl Saboteador: Todavía no saben lo que está pasando.",
        "Narrador: Alex deberá demostrar que puede pasar de ser un estudiante recién egresado a un verdadero profesional de TI.\nAlex: Resolveré los incidentes, protegeré la información de la empresa y descubriré quién está detrás de todo.",
        "El HUD muestra tu nivel, experiencia, reputación y pistas. Consulta el objetivo activo en la esquina superior derecha.",
        "Abre el inventario con I o Maletín. Elige un objeto para inspeccionarlo o usarlo en un equipo compatible.",
        "Encuentra el objeto y pulsa E o Interactuar para recogerlo. Aparecerá en tu inventario.",
        "Diagnostica el equipo, reúne el componente compatible, instala el repuesto, verifica que funcione y cierra el ticket.",
        "TI: SOPORTE EN ACCIÓN\nTu primer día comienza ahora."
    };

    private static readonly Color Fondo = new Color32(11, 19, 36, 255);
    private static readonly Color Superficie = new Color32(29, 47, 72, 255);
    private static readonly Color Texto = new Color32(243, 247, 255, 255);
    private static readonly Color Acento = new Color32(74, 228, 236, 255);
    private const float TiempoFundido = 0.26f;
    private StoryboardIntroduccion datos;
    private Action alCerrar;
    private RectTransform segura, zonaArte;
    private Image arte;
    private AspectRatioFitter ajuste;
    private CanvasGroup fundido;
    private Animator animador;
    private Text progreso, textoModo, lectura;
    private Button anterior;
    private int indice;
    private bool automatico = true, cambiando, cerrando;
    private float tiempo;
    private Rect zonaAnterior;
    private int ultimaEntrada = -1;
    private Selectable[] selectoresMenu;
    private bool[] interactivosMenu;
    private GameObject seleccionadoMenu;

    public static bool Abrir(Transform padre, Action alCerrar)
    {
        var datos = Resources.Load<StoryboardIntroduccion>("StoryboardIntroduccion");
        if (datos == null || datos.viñetas == null || datos.viñetas.Length != Duraciones.Length ||
            Array.Exists(datos.viñetas, viñeta => viñeta == null))
        {
            Debug.LogError("No se encontró el catálogo completo de la introducción de NovaTech.");
            return false;
        }
        var raiz = Rect(padre, "Cinemática de NovaTech", 0, 0, 1, 1);
        var secuencia = raiz.gameObject.AddComponent<IntroduccionNovaTech>();
        secuencia.datos = datos;
        secuencia.alCerrar = alCerrar;
        secuencia.Construir(padre);
        return true;
    }

    private void Construir(Transform menu)
    {
        selectoresMenu = menu.GetComponentsInChildren<Selectable>();
        interactivosMenu = new bool[selectoresMenu.Length];
        if (EventSystem.current != null) seleccionadoMenu = EventSystem.current.currentSelectedGameObject;
        for (int i = 0; i < selectoresMenu.Length; i++)
        {
            interactivosMenu[i] = selectoresMenu[i].interactable;
            selectoresMenu[i].interactable = false;
        }
        var fondo = gameObject.AddComponent<Image>();
        fondo.color = Fondo;
        segura = Rect(transform, "Área segura", 0, 0, 1, 1);
        progreso = Etiqueta(Rect(segura, "Progreso", .035f, .929f, .49f, .99f), "", 33, Acento, TextAnchor.MiddleLeft);
        Boton(Rect(segura, "Omitir introducción", .70f, .929f, .965f, .99f), "OMITIR INTRODUCCIÓN", () => Cambiar(1, true));
        zonaArte = Rect(segura, "Encuadre", .025f, .111f, .975f, .92f);
        var fit = Rect(zonaArte, "Proporción original", 0, 0, 1, 1);
        ajuste = fit.gameObject.AddComponent<AspectRatioFitter>();
        ajuste.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        var imagen = Rect(fit, "Viñeta", 0, 0, 1, 1);
        arte = imagen.gameObject.AddComponent<Image>();
        arte.preserveAspect = true;
        fundido = imagen.gameObject.AddComponent<CanvasGroup>();
        if (datos.transiciones != null)
        {
            animador = imagen.gameObject.AddComponent<Animator>();
            animador.runtimeAnimatorController = datos.transiciones;
            animador.updateMode = AnimatorUpdateMode.UnscaledTime;
        }
        Boton(Rect(zonaArte, "Clic en la escena", 0, 0, 1, 1), "", () => Cambiar(1), true);
        var trans = Rect(segura, "Transcripción", .10f, .106f, .90f, .298f);
        trans.gameObject.AddComponent<Image>().color = Superficie;
        lectura = Etiqueta(Rect(trans, "Texto de la escena", .03f, .035f, .97f, .965f), "", 29, Texto, TextAnchor.MiddleLeft);
        trans.gameObject.SetActive(false);
        anterior = Boton(Rect(segura, "Anterior", .035f, .028f, .22f, .093f), "‹ ANTERIOR", () => Cambiar(-1));
        Boton(Rect(segura, "Siguiente", .78f, .028f, .965f, .093f), "SIGUIENTE ›", () => Cambiar(1));
        var modo = Rect(segura, "Modo de lectura", .24f, .028f, .49f, .093f);
        Boton(modo, "", AlternarAutomatico);
        textoModo = Etiqueta(Rect(modo, "Etiqueta", .05f, 0, .95f, 1), "AUTO · ENCENDIDO", 28, Texto, TextAnchor.MiddleCenter);
        Boton(Rect(segura, "Leer texto", .51f, .028f, .76f, .093f), "LEER TEXTO", AlternarLectura);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        Mostrar();
        AjustarZona();
    }

    private void Update()
    {
        AjustarZona();
        if (cambiando || cerrando) return;
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.RightArrow)) Cambiar(1);
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) Cambiar(-1);
        else if (automatico && (tiempo += Time.unscaledDeltaTime) >= Duraciones[indice]) Cambiar(1);
    }

    private void AjustarZona()
    {
        Rect zona = ControlesTactiles.AreaSegura;
        if (zona == zonaAnterior || Screen.width < 1 || Screen.height < 1) return;
        zonaAnterior = zona;
        segura.anchorMin = new Vector2(zona.xMin / Screen.width, zona.yMin / Screen.height);
        segura.anchorMax = new Vector2(zona.xMax / Screen.width, zona.yMax / Screen.height);
    }

    private void AlternarAutomatico()
    {
        automatico = !automatico;
        tiempo = 0f;
        textoModo.text = automatico ? "AUTO · ENCENDIDO" : "AUTO · PAUSADO";
        AudioManager.Interaccion();
    }

    private void AlternarLectura()
    {
        bool abrir = !lectura.transform.parent.gameObject.activeSelf;
        lectura.transform.parent.gameObject.SetActive(abrir);
        zonaArte.anchorMin = new Vector2(.025f, abrir ? .312f : .111f);
        if (abrir && automatico) AlternarAutomatico();
        else AudioManager.Interaccion();
    }

    private void Cambiar(int paso, bool omitir = false)
    {
        if (cambiando || cerrando || ultimaEntrada == Time.frameCount) return;
        int destino = omitir ? datos.viñetas.Length : indice + paso;
        if (destino < 0) return;
        ultimaEntrada = Time.frameCount;
        AudioManager.Interaccion();
        StartCoroutine(Transicion(destino));
    }

    private IEnumerator Transicion(int destino)
    {
        cambiando = true;
        if (animador != null) animador.Play("Salida", 0, 0f);
        var espera = 0f;
        do
        {
            espera += Time.unscaledDeltaTime;
            if (animador == null) fundido.alpha = 1f - Mathf.Clamp01(espera / TiempoFundido);
            yield return null;
        } while (espera < TiempoFundido);
        if (destino >= datos.viñetas.Length)
        {
            cerrando = true;
            gameObject.SetActive(false);
            RestaurarMenu();
            Destroy(gameObject);
            alCerrar?.Invoke();
            yield break;
        }
        indice = destino;
        Mostrar();
        cambiando = false;
    }

    private void RestaurarMenu()
    {
        for (int i = 0; i < selectoresMenu.Length; i++)
            if (selectoresMenu[i] != null) selectoresMenu[i].interactable = interactivosMenu[i];
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(seleccionadoMenu);
    }

    private void Mostrar()
    {
        tiempo = 0f;
        arte.sprite = datos.viñetas[indice];
        ajuste.aspectRatio = arte.sprite.rect.width / arte.sprite.rect.height;
        progreso.text = $"ESCENA {indice + 1:00} / {datos.viñetas.Length:00}";
        lectura.text = Transcripcion[indice];
        anterior.interactable = indice > 0;
        fundido.alpha = 1f;
        if (animador != null) animador.Play("Entrada", 0, 0f);
    }

    private static RectTransform Rect(Transform padre, string nombre, float l, float b, float r, float t)
    {
        var rect = new GameObject(nombre, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.anchorMin = new Vector2(l, b);
        rect.anchorMax = new Vector2(r, t);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static Text Etiqueta(RectTransform area, string texto, int tamano, Color color, TextAnchor alineacion)
    {
        var etiqueta = area.gameObject.AddComponent<Text>();
        etiqueta.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        etiqueta.text = texto;
        etiqueta.alignment = alineacion;
        etiqueta.color = color;
        etiqueta.fontSize = tamano;
        etiqueta.resizeTextForBestFit = true;
        etiqueta.resizeTextMinSize = 12;
        etiqueta.resizeTextMaxSize = tamano;
        etiqueta.horizontalOverflow = HorizontalWrapMode.Wrap;
        etiqueta.verticalOverflow = VerticalWrapMode.Truncate;
        etiqueta.raycastTarget = false;
        return etiqueta;
    }

    private static Button Boton(RectTransform area, string texto, UnityAction accion, bool invisible = false)
    {
        var imagen = area.gameObject.AddComponent<Image>();
        imagen.color = invisible ? Color.clear : Superficie;
        var boton = area.gameObject.AddComponent<Button>();
        boton.targetGraphic = imagen;
        boton.navigation = new Navigation { mode = Navigation.Mode.None };
        var colores = boton.colors;
        colores.highlightedColor = Acento;
        colores.pressedColor = new Color32(156, 166, 184, 255);
        colores.fadeDuration = .17f;
        boton.colors = colores;
        boton.onClick.AddListener(accion);
        if (!string.IsNullOrEmpty(texto)) Etiqueta(Rect(area, "Etiqueta", .055f, 0, .945f, 1), texto, 28, Texto, TextAnchor.MiddleCenter);
        return boton;
    }
}
