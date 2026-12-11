using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Prueba de humo reproducible. Ejecutar únicamente en Play Mode desde MainMenu sin una partida en curso.</summary>
public static class PruebaIntegracionNovaTech
{
    private static IEnumerator<Action> pasos;
    private static double siguiente;
    private static int recortes;
    private static string guardadoAntes;
    private static MainMenuController menu;
    private static GameObject raiz;
    private static RecoleccionNovaTech objeto;
    private static PlayerInteractor jugador;
    private static int objetivo;

    [MenuItem("NovaTech/Diagnóstico/Probar introducción y maletín (Play Mode)")]
    public static void Execute()
    {
        Afirmar(EditorApplication.isPlaying && SceneManager.GetActiveScene().name == "MainMenu", "La prueba requiere Play Mode desde MainMenu.");
        Afirmar(!SaveService.Existe, "La prueba no se ejecuta sobre una partida existente.");
        if (pasos != null) return;
        recortes = 0;
        pasos = Secuencia().GetEnumerator();
        siguiente = EditorApplication.timeSinceStartup + .5;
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
        catch (Exception ex) { Debug.LogError("PRUEBA NOVATECH: " + ex); Limpiar(); }
    }

    private static void Limpiar()
    {
        EditorApplication.update -= Actualizar;
        pasos?.Dispose();
        pasos = null;
    }

    private static IEnumerable<Action> Secuencia()
    {
        yield return () =>
        {
            menu = UnityEngine.Object.FindAnyObjectByType<MainMenuController>();
            Afirmar(menu != null, "No se encontró el menú.");
            guardadoAntes = HuellaGuardado();
            float musica = AudioManager.VolumenMusica, sonido = AudioManager.VolumenSonido;
            Clic(BotonPortada("Lateral_Izquierda/Boton_Musica"));
            Clic(BotonPortada("Lateral_Izquierda/Boton_Sonido"));
            bool cambios = !Mathf.Approximately(musica, AudioManager.VolumenMusica) && !Mathf.Approximately(sonido, AudioManager.VolumenSonido);
            Clic(BotonPortada("Lateral_Izquierda/Boton_Musica"));
            Clic(BotonPortada("Lateral_Izquierda/Boton_Sonido"));
            Afirmar(cambios && Mathf.Approximately(musica, AudioManager.VolumenMusica) && Mathf.Approximately(sonido, AudioManager.VolumenSonido), "Los botones de audio no respetan su estado.");
            Clic(BotonPortada("Lateral_Derecha/Boton_Perfil"));
            Afirmar(menu.transform.Find("Ventana PERFIL DE ALEX") != null, "No abrió el perfil.");
            menu.CerrarAviso();
            Clic(BotonPortada("Lateral_Derecha/Boton_Salir"));
            var salir = menu.transform.Find("Ventana ¿SALIR DEL VIDEOJUEGO?/Área segura de ventana/Panel");
            Afirmar(salir != null, "La salida no pidió confirmación.");
            Clic(salir.Find("CANCELAR"));
            Clic(BotonPortada("Botones/Boton_Misiones"));
            var expediente = menu.transform.Find("Ventana EXPEDIENTE NOVATECH/Área segura de ventana/Panel");
            Afirmar(expediente != null && expediente.GetComponentsInChildren<Button>().Count(b => b.name == "Misión" && b.interactable) == 1, "El expediente no bloqueó las misiones pendientes.");
            menu.CerrarAviso();
            Clic(BotonPortada("Lateral_Derecha/Boton_Introduccion"));
        };
        yield return () => Clic(menu.transform.Find("Cinemática de NovaTech/Área segura/Omitir introducción"), "Omitir repetición lateral");
        yield return () =>
        {
            Afirmar(HuellaGuardado() == guardadoAntes && menu.transform.Find("Cinemática de NovaTech") == null, "La repetición lateral alteró el guardado o no cerró.");
            Clic(BotonPortada("Botones/Boton_Ajustes"));
            Clic(menu.transform.Find("Ventana AJUSTES/Área segura de ventana/Panel/VER INTRODUCCIÓN"), "Ver introducción desde Ajustes");
        };
        yield return () =>
        {
            raiz = menu.transform.Find("Cinemática de NovaTech")?.gameObject;
            Afirmar(raiz != null, "Ver introducción no abrió la cinemática.");
            Clic(raiz.transform.Find("Área segura/Modo de lectura"));
            Clic(raiz.transform.Find("Área segura/Leer texto"));
            Afirmar(raiz.transform.Find("Área segura/Transcripción").gameObject.activeSelf, "No se abrió la transcripción.");
            Clic(raiz.transform.Find("Área segura/Leer texto"));
        };
        for (int i = 1; i <= 12; i++)
        {
            int n = i;
            yield return () =>
            {
                Afirmar(PanelValido(raiz, n), "No se mostró correctamente la viñeta " + n);
                recortes++;
                if (n < 12) Clic(raiz.transform.Find("Área segura/Siguiente"));
            };
        }
        yield return () => Clic(raiz.transform.Find("Área segura/Anterior"));
        yield return () =>
        {
            Afirmar(PanelValido(raiz, 11), "Anterior no volvió a la viñeta 11.");
            Clic(raiz.transform.Find("Área segura/Siguiente"));
        };
        yield return () => Clic(raiz.transform.Find("Área segura/Siguiente"));
        yield return () =>
        {
            Afirmar(SceneManager.GetActiveScene().name == "MainMenu" && HuellaGuardado() == guardadoAntes &&
                menu.transform.Find("Ventana AJUSTES") != null && menu.transform.Find("Cinemática de NovaTech") == null,
                "La repetición no volvió a Ajustes o alteró el guardado.");
            menu.CerrarAviso();
            Clic(BotonPortada("Botones/Boton_Jugar"));
        };
        yield return () =>
        {
            raiz = menu.transform.Find("Cinemática de NovaTech").gameObject;
            Afirmar(PanelValido(raiz, 1), "Jugar no abrió una nueva introducción.");
            Clic(raiz.transform.Find("Área segura/Omitir introducción"));
        };
        yield return () => { };
        yield return () =>
        {
            Afirmar(SceneManager.GetActiveScene().name == "01_ElPrimerDia", "Omitir no llevó a la primera misión.");
            Afirmar(GameUI.Instancia != null && GameUI.Instancia.BannerVisible, "No se inicializaron HUD y misión.");
            Afirmar(ProgressService.Instancia.Xp == 0 && InventoryService.Todos.Count == 0, "La introducción otorgó progreso.");
            Afirmar(UnityEngine.Object.FindObjectsByType<RecoleccionNovaTech>(FindObjectsSortMode.None).Length >= 3, "No se colocaron suministros de exploración.");
            typeof(GameUI).GetMethod("CerrarBanner", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(GameUI.Instancia, null);
            objeto = UnityEngine.Object.FindObjectsByType<RecoleccionNovaTech>(FindObjectsSortMode.None).First(x => x.name == "Memoria USB");
            jugador = UnityEngine.Object.FindAnyObjectByType<PlayerInteractor>();
            Afirmar(jugador != null, "No se encontró el controlador de interacción de Alex.");
            var posicion = objeto.PuntoInteraccion;
            posicion.z = jugador.transform.position.z;
            jugador.transform.position = posicion;
            jugador.GetComponent<Rigidbody2D>().position = posicion;
            Physics2D.SyncTransforms();
        };
        yield return () =>
        {
            var cercano = InteractableBase.MasCercano(jugador.transform.position, 1.9f);
            Afirmar(cercano == objeto, $"No se seleccionó el USB: Alex {jugador.transform.position}, USB {objeto.PuntoInteraccion}, selección {cercano?.name ?? "ninguna"}.");
            cercano.Interactuar();
        };
        yield return () =>
        {
            objeto.Interactuar();
            Afirmar(InventoryService.Instancia.Obtener("usb")?.Cantidad == 1 && !objeto.gameObject.activeSelf, "Falló la recolección única del USB.");
            var servicio = InventoryService.Instancia;
            var equipo = UnityEngine.Object.FindAnyObjectByType<BrokenComputer>();
            Afirmar(equipo != null, "No se encontró la computadora de la misión para probar el rechazo.");
            bool ejecuto = false;
            Afirmar(!servicio.IntentarUso("usb", equipo.PuntoInteraccion, () => ejecuto = true, out string rechazo) &&
                rechazo == "Este componente no corresponde con el diagnóstico del equipo" && !ejecuto && servicio.Contiene("usb"),
                "La pieza incompatible se aceptó, se consumió o mostró un aviso incorrecto: " + rechazo);
            objetivo = ProgressService.Instancia.Datos.objetosRecogidos.Count;
            GameUI.Instancia.AbrirInventario();
        };
        yield return () => Afirmar(GameUI.Instancia.PanelVisible && objetivo == 1, "El panel del maletín o el guardado de la recolección no funcionan.");
        yield return () =>
        {
            GameUI.Instancia.CerrarPaneles();
            ProgressService.Instancia.Guardar();
            SceneManager.LoadScene("MainMenu");
        };
        yield return () =>
        {
            menu = UnityEngine.Object.FindAnyObjectByType<MainMenuController>();
            Clic(BotonPortada("Botones/Boton_Jugar"));
            Afirmar(menu.transform.Find("Cinemática de NovaTech") == null, "Continuar repitió la introducción.");
        };
        yield return () =>
        {
            Afirmar(SceneManager.GetActiveScene().name == "01_ElPrimerDia" && InventoryService.Instancia.Obtener("usb")?.Cantidad == 1,
                "Continuar no restauró el objeto de la sesión.");
            Afirmar(UnityEngine.Object.FindObjectsByType<RecoleccionNovaTech>(FindObjectsSortMode.None).All(x => x.name != "Memoria USB"), "El objeto reapareció.");
            ComprobarBases("Computadora_Incidente");
            Debug.Log("PRUEBA NOVATECH: OK · " + recortes + "/12 viñetas, transcripción, anterior, fin, omitir, repetir sin guardado, continuar, HUD, maletín, recolección única y persistencia de sesión.");
        };
        yield return () => SceneManager.LoadScene(CampanaNovaTech.Escena(1));
        yield return () =>
        {
            ComprobarBases("Equipo_Taller", "Estanteria_Repuestos");
            CerrarBanner();
            GameObject.Find("NPC_Marco").GetComponent<NpcInteractable>().Interactuar();
        };
        for (int i = 0; i < 5; i++) yield return AvanzarDialogo;
        yield return () =>
        {
            var inventario = InventoryService.Instancia;
            var ram = UnityEngine.Object.FindObjectsByType<RecoleccionNovaTech>(FindObjectsSortMode.None).Where(x => x.name == "Memoria RAM DDR4").ToArray();
            Afirmar(ram.Length == 2, "No se generaron las dos memorias de la misión 02.");
            foreach (var unidad in ram) unidad.Interactuar();
            Afirmar(inventario.Obtener("ram_ddr4")?.Cantidad == 2, "La memoria RAM no se acumuló.");
            Afirmar(TicketService.Instancia.Obtener("TKT-2001") != null, "Marco no asignó el ticket de hardware.");
            var equipo = GameObject.Find("Equipo_Taller").GetComponent<BrokenComputer>();
            var herramientas = UnityEngine.Object.FindObjectsByType<RecoleccionNovaTech>(FindObjectsSortMode.None);
            herramientas.First(x => x.name == "Multímetro").Interactuar();
            Afirmar(!inventario.IntentarUso("multimetro", equipo.PuntoInteraccion, null, out string rechazo) &&
                rechazo == "Primero identifica la causa del problema antes de cambiar componentes.", "Se permitió usar la herramienta antes de desenergizar.");
            equipo.Interactuar();
            ElegirPrimeraOpcion();
            Afirmar(inventario.IntentarUso("multimetro", equipo.PuntoInteraccion, null, out _) && inventario.Contiene("multimetro"), "La herramienta de diagnóstico no se pudo reutilizar.");
            ElegirPrimeraOpcion();
            GameObject.Find("Estanteria_Repuestos").GetComponent<ObjetoExaminable>().Interactuar();
        };
        for (int i = 0; i < 3; i++) yield return AvanzarDialogo;
        yield return () =>
        {
            var inventario = InventoryService.Instancia;
            var equipo = GameObject.Find("Equipo_Taller").GetComponent<BrokenComputer>();
            Afirmar(inventario.IntentarUso("fuente_alimentacion", equipo.PuntoInteraccion, null, out _) && !inventario.Contiene("fuente_alimentacion"),
                "La instalación de la fuente no consumió la pieza correcta.");
            equipo.Interactuar();
            Afirmar(equipo.EstadoActual == BrokenComputer.Estado.Encendida, "No se verificó el arranque.");
            GameObject.Find("Martin").GetComponent<NpcInteractable>().Interactuar();
        };
        for (int i = 0; i < 3; i++) yield return AvanzarDialogo;
        yield return () =>
        {
            Afirmar(ProgressService.Instancia.MisionCompletada("M02") && TicketService.Instancia.Obtener("TKT-2001").estado == EstadoTicket.Resuelto,
                "Martín no cerró el ticket de hardware.");
            Debug.Log("PRUEBA NOVATECH: OK · misión 02 completada; RAM acumulada, herramienta reutilizable y fuente consumida una sola vez.");
            SceneManager.LoadScene(CampanaNovaTech.Escena(2));
        };
        yield return () =>
        {
            Afirmar(UnityEngine.Object.FindAnyObjectByType<Mision03SinConexion>() != null && UnityEngine.Object.FindAnyObjectByType<RecoleccionNovaTech>() != null,
                "La misión 03 no inicializó el controlador o los suministros.");
            ComprobarBases("Switch_Red", "Terminal_Red", "Panel_Parches");
            SceneManager.LoadScene(CampanaNovaTech.Escena(3));
        };
        yield return () =>
        {
            Afirmar(UnityEngine.Object.FindAnyObjectByType<Mision04CodigoRojo>() != null && UnityEngine.Object.FindAnyObjectByType<RecoleccionNovaTech>() != null,
                "La misión 04 no inicializó el controlador o los suministros.");
            ComprobarBases("Servidor_Critico", "Consola_Respaldo", "Armario_Respaldo", "Escritorio_Sabotaje");
            Debug.Log("PRUEBA NOVATECH: OK · bases físicas detectadas en 4 misiones; controlador y suministros inicializados en 03 y 04.");
        };
    }

    private static void ComprobarBases(params string[] nombres)
    {
        foreach (string nombre in nombres)
        {
            var caja = GameObject.Find(nombre)?.GetComponent<BoxCollider2D>();
            Afirmar(caja != null && caja.enabled && !caja.isTrigger && Physics2D.OverlapPointAll(caja.bounds.center).Contains(caja),
                "No se detectó una base física sólida en " + nombre);
        }
    }

    private static void CerrarBanner()
    {
        if (GameUI.Instancia.BannerVisible)
            typeof(GameUI).GetMethod("CerrarBanner", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(GameUI.Instancia, null);
    }

    private static void AvanzarDialogo() => DialogueRunner.Instancia?.Avanzar();

    private static void ElegirPrimeraOpcion()
    {
        Afirmar(GameUI.Instancia.DecisionVisible, "No se abrió la decisión técnica.");
        typeof(GameUI).GetMethod("ElegirOpcion", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(GameUI.Instancia, new object[] { 0 });
    }

    private static bool PanelValido(GameObject raiz, int n)
    {
        Canvas.ForceUpdateCanvases();
        var panel = raiz.transform.Find("Área segura/Encuadre/Proporción original/Viñeta").GetComponent<Image>();
        var texto = raiz.transform.Find("Área segura/Progreso").GetComponent<Text>();
        return panel.sprite != null && panel.sprite.name.StartsWith(n.ToString("00") + "_") && panel.preserveAspect &&
            panel.GetComponent<Animator>() != null && panel.GetComponent<CanvasGroup>().alpha > .7f &&
            texto.font != null && texto.text == $"ESCENA {n:00} / 12";
    }

    private static Transform BotonPortada(string ruta) => menu.transform.Find("Portada NovaTech/Área segura/Composición 16 a 9/" + ruta);

    private static string HuellaGuardado() => SaveService.Existe ? File.ReadAllText(SaveService.Ruta) : "";
    private static void Clic(Transform t, string descripcion = null)
    {
        var b = t?.GetComponent<Button>();
        Afirmar(b != null && b.isActiveAndEnabled && b.IsInteractable(), "Botón no disponible: " + (descripcion ?? t?.name ?? "ruta no encontrada"));
        b.onClick.Invoke();
    }
    private static void Afirmar(bool valor, string mensaje) { if (!valor) throw new InvalidOperationException(mensaje); }
}
