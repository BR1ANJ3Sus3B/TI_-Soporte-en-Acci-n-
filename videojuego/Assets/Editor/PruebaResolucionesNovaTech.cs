using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Prueba la vista de juego a cuatro tamaños fijos y guarda evidencia fuera de Assets.</summary>
public static class PruebaResolucionesNovaTech
{
    private const BindingFlags Instancia = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static readonly Vector2Int[] Resoluciones =
    {
        new Vector2Int(1280, 720), new Vector2Int(1366, 768),
        new Vector2Int(1920, 1080), new Vector2Int(2560, 1440)
    };
    private static IEnumerator<Action> pasos;
    private static EditorWindow vista;
    private static PropertyInfo seleccion;
    private static object grupo;
    private static int anterior, cantidadOriginal;
    private static bool restaurar;
    private static double siguiente;
    private static string carpeta;

    [MenuItem("NovaTech/Diagnóstico/Probar cuatro resoluciones (Play Mode)")]
    public static void Execute()
    {
        if (pasos != null) return;
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "MainMenu" || SaveService.Existe)
            throw new InvalidOperationException("Inicia Play Mode en MainMenu sin una partida en curso.");
        carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AuraForUnity", "CapturedImages", "NovaTech");
        Directory.CreateDirectory(carpeta);
        pasos = Secuencia().GetEnumerator();
        siguiente = EditorApplication.timeSinceStartup;
        EditorApplication.update += Actualizar;
    }

    private static void Actualizar()
    {
        if (EditorApplication.timeSinceStartup < siguiente) return;
        try
        {
            if (!EditorApplication.isPlaying || !pasos.MoveNext()) { Limpiar(); return; }
            pasos.Current();
            siguiente = EditorApplication.timeSinceStartup + .65;
        }
        catch (Exception ex)
        {
            Debug.LogError("RESOLUCIONES NOVATECH: " + ex);
            Limpiar();
        }
    }

    private static void Limpiar()
    {
        EditorApplication.update -= Actualizar;
        pasos?.Dispose();
        pasos = null;
        if (!restaurar) return;
        restaurar = false;
        if (vista != null) seleccion.SetValue(vista, anterior);
        var tipoGrupo = grupo.GetType();
        var contar = tipoGrupo.GetMethod("GetCustomCount", Instancia);
        var eliminar = tipoGrupo.GetMethod("RemoveCustomSize", Instancia);
        for (int i = (int)contar.Invoke(grupo, null) - 1; i >= cantidadOriginal; i--)
            eliminar.Invoke(grupo, new object[] { i });
        if (vista != null) vista.Repaint();
    }

    private static IEnumerable<Action> Secuencia()
    {
        yield return ConfigurarVista;
        var botones = new[] { "Botones/Boton_Jugar", "Botones/Boton_Misiones", "Botones/Boton_Ajustes",
            "Lateral_Izquierda/Boton_Musica", "Lateral_Izquierda/Boton_Sonido", "Lateral_Derecha/Boton_Perfil",
            "Lateral_Derecha/Boton_Introduccion", "Lateral_Derecha/Boton_Salir" };
        var menu = UnityEngine.Object.FindAnyObjectByType<MainMenuController>();
        Afirmar(menu != null, "No se encontró el menú principal.");
        var portada = menu.transform.Find("Portada NovaTech/Área segura/Composición 16 a 9");
        Afirmar(portada != null, "No se encontró la nueva composición.");
        for (int i = 0; i < Resoluciones.Length; i++)
        {
            int indice = i;
            yield return () => Elegir(indice);
            yield return () =>
            {
                var medida = ConfirmarResolucion(indice);
                var scaler = menu.GetComponent<CanvasScaler>();
                Afirmar(scaler != null && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize &&
                    scaler.referenceResolution == new Vector2(1920, 1080) && scaler.screenMatchMode == CanvasScaler.ScreenMatchMode.MatchWidthOrHeight &&
                    Mathf.Approximately(scaler.matchWidthOrHeight, .5f), "CanvasScaler incorrecto.");
                foreach (string boton in botones)
                {
                    var nodo = portada.Find(boton);
                    if (nodo == null && ControlesTactiles.Activos && boton.EndsWith("Boton_Salir")) continue;
                    PuntoDeClic(nodo);
                    DentroDePantalla((RectTransform)nodo);
                }
                DentroDePantalla((RectTransform)portada.Find("Cabecera"));
                DentroDePantalla((RectTransform)portada.Find("Barra de información"));
                Capturar(medida, "MenuRediseño");
                Debug.Log("RESOLUCIONES NOVATECH: interfaz y raycasts del menú OK · " + medida);
            };
        }
        yield return () => Clic(portada.Find("Botones/Boton_Jugar"));
        Transform intro = null;
        yield return () =>
        {
            intro = menu.transform.Find("Cinemática de NovaTech/Área segura");
            Afirmar(intro != null, "El clic de Jugar no abrió la introducción.");
            Clic(intro.Find("Leer texto"));
        };
        for (int i = 0; i < Resoluciones.Length; i++)
        {
            int indice = i;
            yield return () => Elegir(indice);
            yield return () =>
            {
                var medida = ConfirmarResolucion(indice);
                var panel = intro.Find("Encuadre/Proporción original/Viñeta").GetComponent<Image>();
                var area = panel.rectTransform.rect;
                Afirmar(panel.sprite != null && panel.preserveAspect && area.height > 0 &&
                    Mathf.Abs(area.width / area.height - panel.sprite.rect.width / panel.sprite.rect.height) < .01f,
                    "La viñeta se deformó en " + medida);
                foreach (string nombre in new[] { "Omitir introducción", "Siguiente", "Modo de lectura", "Leer texto" })
                    PuntoDeClic(intro.Find(nombre));
                Capturar(medida, "Intro");
                Debug.Log("RESOLUCIONES NOVATECH: formato y raycasts de la intro OK · " + medida);
            };
        }
        yield return () => Clic(intro.Find("Omitir introducción"));
        yield return () => { };
        yield return () =>
        {
            Afirmar(SceneManager.GetActiveScene().name == "01_ElPrimerDia", "No se abrió la primera misión.");
            var ui = GameUI.Instancia;
            Afirmar(ui != null && ui.BannerVisible, "No se abrió el reporte inicial.");
            typeof(GameUI).GetMethod("CerrarBanner", Instancia).Invoke(ui, null);
        };
        for (int i = 0; i < Resoluciones.Length; i++)
        {
            int indice = i;
            yield return () => Elegir(indice);
            yield return () =>
            {
                var medida = ConfirmarResolucion(indice);
                var ui = GameUI.Instancia;
                ui.MostrarAviso("Martín te espera en recepción. Habla con él para consultar el primer ticket de Sofía.", Color.white);
                ui.MostrarToast("+1 Memoria USB · añadido al inventario.", CatalogoMaletin.Buscar("usb")?.icono);
                Capturar(medida, "Mision01");
            };
            yield return () => GameUI.Instancia.MostrarDialogo("Martín", TextoLargo);
            yield return () =>
            {
                var ui = GameUI.Instancia;
                var medida = ConfirmarResolucion(indice);
                Afirmar((bool)typeof(GameUI).GetProperty("OcultarAvisos", Instancia).GetValue(ui), "Los avisos no se ocultaron durante el diálogo.");
                Capturar(medida, "Dialogo");
                Afirmar(ui.AvanzarPaginaDialogo(), "El diálogo largo no se paginó en " + medida);
            };
            yield return () => GameUI.Instancia.OcultarDialogo();
        }
        yield return () =>
        {
            foreach (var r in Resoluciones)
                foreach (string fase in new[] { "MenuRediseño", "Intro", "Mision01", "Dialogo" })
                    Afirmar(File.Exists(Ruta(r.x + "x" + r.y, fase)), "No se guardó una captura de " + fase + " a " + r);
            Debug.Log("RESOLUCIONES NOVATECH: OK · cuatro tamaños verificados en Game View; evidencia en " + carpeta);
        };
    }

    private static readonly string TextoLargo = string.Join("\n\n", new[]
    {
        "Bienvenido, Alex. Antes de empezar, recuerda que toda intervención se documenta en el ticket. Si un equipo falla, registra los síntomas antes de sustituir componentes. Así la siguiente persona que lea el reporte sabrá qué verificaste y qué queda pendiente.",
        "Para el primer encargo, habla con Sofía y pregúntale qué estaba haciendo cuando ocurrió el incidente. Revisa las conexiones y el estado del equipo, explica tu diagnóstico y comprueba con ella que puede volver a trabajar.",
        "Regresa a recepción al finalizar. Revisaremos juntos el reporte antes de cerrar el ticket."
    });

    private static void ConfigurarVista()
    {
        var editor = typeof(EditorWindow).Assembly;
        var vistaTipo = editor.GetType("UnityEditor.GameView", true);
        var tamanosTipo = editor.GetType("UnityEditor.GameViewSizes", true);
        var tamanoTipo = editor.GetType("UnityEditor.GameViewSize", true);
        var enumTipo = editor.GetType("UnityEditor.GameViewSizeType", true);
        vista = EditorWindow.GetWindow(vistaTipo);
        seleccion = vistaTipo.GetProperty("selectedSizeIndex", Instancia);
        anterior = (int)seleccion.GetValue(vista);
        var tamanos = typeof(ScriptableSingleton<>).MakeGenericType(tamanosTipo).GetProperty("instance").GetValue(null);
        var plataforma = tamanosTipo.GetProperty("currentGroupType", Instancia).GetValue(tamanos);
        grupo = tamanosTipo.GetMethod("GetGroup", Instancia).Invoke(tamanos, new[] { plataforma });
        var tipoGrupo = grupo.GetType();
        cantidadOriginal = (int)tipoGrupo.GetMethod("GetCustomCount", Instancia).Invoke(grupo, null);
        var agregar = tipoGrupo.GetMethod("AddCustomSize", Instancia);
        var constructor = tamanoTipo.GetConstructor(Instancia, null, new[] { enumTipo, typeof(int), typeof(int), typeof(string) }, null);
        var fijo = Enum.Parse(enumTipo, "FixedResolution");
        restaurar = true;
        foreach (var r in Resoluciones)
            agregar.Invoke(grupo, new[] { constructor.Invoke(new[] { fijo, (object)r.x, r.y, "Prueba NovaTech" }) });
    }

    private static void Elegir(int indice)
    {
        int integrados = (int)grupo.GetType().GetMethod("GetBuiltinCount", Instancia).Invoke(grupo, null);
        seleccion.SetValue(vista, integrados + cantidadOriginal + indice);
        vista.Focus();
        vista.Repaint();
    }

    private static string ConfirmarResolucion(int indice)
    {
        Canvas.ForceUpdateCanvases();
        var r = Resoluciones[indice];
        Afirmar(Screen.width == r.x && Screen.height == r.y, $"Esperaba {r.x}×{r.y}, pero Game View está en {Screen.width}×{Screen.height}.");
        return r.x + "x" + r.y;
    }

    private static void DentroDePantalla(RectTransform rect)
    {
        Afirmar(rect != null, "Falta un elemento de la portada.");
        var esquinas = new Vector3[4];
        rect.GetWorldCorners(esquinas);
        foreach (var esquina in esquinas)
        {
            var p = RectTransformUtility.WorldToScreenPoint(null, esquina);
            Afirmar(p.x >= 0 && p.y >= 0 && p.x <= Screen.width && p.y <= Screen.height, "Se cortó " + rect.name);
        }
    }

    private static PointerEventData PuntoDeClic(Transform nodo)
    {
        var boton = nodo?.GetComponent<Button>();
        Afirmar(boton != null && boton.IsInteractable() && EventSystem.current != null, "Botón no disponible: " + nodo?.name);
        var rect = (RectTransform)nodo;
        var evento = new PointerEventData(EventSystem.current)
        {
            position = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center)),
            button = PointerEventData.InputButton.Left
        };
        var impactos = new List<RaycastResult>();
        EventSystem.current.RaycastAll(evento, impactos);
        Afirmar(impactos.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(impactos[0].gameObject) == nodo.gameObject,
            "Punto de clic obstruido: " + nodo.parent.name + "/" + nodo.name);
        return evento;
    }

    private static void Clic(Transform nodo) => ExecuteEvents.Execute(nodo.gameObject, PuntoDeClic(nodo), ExecuteEvents.pointerClickHandler);
    private static string Ruta(string medida, string fase) => Path.Combine(carpeta, fase + "-" + medida + ".png");
    private static void Capturar(string medida, string fase) => ScreenCapture.CaptureScreenshot(Ruta(medida, fase));
    private static void Afirmar(bool condicion, string mensaje) { if (!condicion) throw new InvalidOperationException(mensaje); }
}
