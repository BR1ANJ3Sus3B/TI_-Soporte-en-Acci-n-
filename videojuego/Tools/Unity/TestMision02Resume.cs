using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class TestMision02Resume
{
    public static string Execute()
    {
        var go = new GameObject("__TestM02R__");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<DriverM02Resume>();
        return "driver de reanudación creado";
    }
}

public class DriverM02Resume : MonoBehaviour
{
    private readonly StringBuilder log = new StringBuilder();
    private string respaldo;

    void Start() => StartCoroutine(Guion());

    private void Anotar(string linea)
    {
        log.AppendLine(linea);
        Debug.Log("[TEST M02R] " + linea);
    }

    private IEnumerator Guion()
    {
        string ruta = SaveService.Ruta;
        respaldo = ruta + ".bak_test";
        if (File.Exists(ruta)) File.Copy(ruta, respaldo, true);

        yield return new WaitForSeconds(0.8f);

        if (GameUI.Instancia != null && GameUI.Instancia.BannerVisible)
        {
            CerrarBanner();
            yield return null;
        }

        yield return Hablar("Marco");
        Anotar("tras Marco: " + DescribirTicket());

        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        Elegir(0);
        yield return null;
        Anotar("tras seguridad: " + DescribirTicket() + " | obj=" + CampoTexto("objetivo"));

        // Recarga de la escena: simula salir y volver a entrar a mitad de la misión.
        SceneManager.LoadScene("02_ProblemasDeHardware");
        yield return new WaitForSeconds(0.9f);

        Anotar("TRAS RECARGA banner=" + CampoTexto("bannerTitulo"));
        Anotar("TRAS RECARGA obj=" + CampoTexto("tituloObjetivo") + " | " + CampoTexto("objetivo"));

        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        Anotar("tras recarga, decision visible=" + (GameUI.Instancia != null && GameUI.Instancia.DecisionVisible));
        Elegir(0);
        yield return null;
        Anotar("causa elegida: " + DescribirTicket());

        Tocar("Gameplay/Nivel02/Estanteria_Repuestos");
        yield return null;
        yield return SaltarDialogos();
        Anotar("inventario=" + DescribirInventario());

        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        var equipo = GameObject.Find("Gameplay/Nivel02/Equipo_Taller");
        Anotar("equipo=" + (equipo != null ? equipo.GetComponent<BrokenComputer>().EstadoActual.ToString() : "?") +
               " | " + DescribirTicket());

        yield return Hablar("Martín");
        Anotar("banner final=" + CampoTexto("bannerTitulo"));
        Anotar("M02 completada=" + ProgressService.Instancia.MisionCompletada("M02") +
               " xp=" + ProgressService.Instancia.Xp + " rep=" + ProgressService.Instancia.Reputacion);
        Anotar("ticket final=" + DescribirTicket());

        // Reinicio del nivel ya completado.
        SceneManager.LoadScene("02_ProblemasDeHardware");
        yield return new WaitForSeconds(0.9f);
        Anotar("TRAS COMPLETAR obj=" + CampoTexto("tituloObjetivo") + " | " + CampoTexto("objetivo"));
        var equipo2 = GameObject.Find("Gameplay/Nivel02/Equipo_Taller");
        Anotar("TRAS COMPLETAR equipo=" + (equipo2 != null ? equipo2.GetComponent<BrokenComputer>().EstadoActual.ToString() : "?"));

        yield return new WaitForSeconds(0.2f);
        if (File.Exists(respaldo))
        {
            File.Copy(respaldo, ruta, true);
            Anotar("save restaurado");
        }

        Directory.CreateDirectory("Tools/ref");
        File.WriteAllText("Tools/ref/test_m02_resume.txt", log.ToString());
    }

    private IEnumerator Hablar(string nombre)
    {
        foreach (var npc in FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None))
        {
            if (!string.Equals(npc.nombre, nombre, StringComparison.OrdinalIgnoreCase)) continue;
            npc.Interactuar();
            yield return null;
            break;
        }
        yield return SaltarDialogos();
    }

    private IEnumerator SaltarDialogos()
    {
        for (int i = 0; i < 40; i++)
        {
            if (DialogueRunner.Instancia == null || !DialogueRunner.Instancia.Activo) yield break;
            DialogueRunner.Instancia.Avanzar();
            yield return new WaitForSeconds(0.05f);
        }
    }

    private void Tocar(string ruta)
    {
        var go = GameObject.Find(ruta);
        if (go == null) { Anotar("no encontrado " + ruta); return; }
        var interactivo = go.GetComponent<InteractableBase>();
        if (interactivo == null) { Anotar("sin interactivo " + ruta); return; }
        interactivo.Interactuar();
    }

    private string DescribirTicket()
    {
        var ticket = TicketService.Instancia != null ? TicketService.Instancia.Obtener("TKT-2001") : null;
        if (ticket == null) return "SIN TICKET";
        return ticket.estado + " objetivos=" + (ticket.objetivos != null ? ticket.objetivos.Count : 0);
    }

    private string DescribirInventario()
    {
        if (InventoryService.Instancia == null) return "-";
        var sb = new StringBuilder();
        foreach (var item in InventoryService.Instancia.Objetos) sb.Append(item.id).Append(',');
        return sb.Length == 0 ? "vacio" : sb.ToString();
    }

    private string CampoTexto(string campo)
    {
        if (GameUI.Instancia == null) return "-";
        var f = typeof(GameUI).GetField(campo, BindingFlags.Instance | BindingFlags.NonPublic);
        if (f == null) return "?";
        var valor = f.GetValue(GameUI.Instancia);
        return valor == null ? "vacio" : valor.ToString();
    }

    private void Elegir(int indice)
    {
        if (GameUI.Instancia == null) return;
        var campo = typeof(GameUI).GetField("alElegir", BindingFlags.Instance | BindingFlags.NonPublic);
        if (campo == null) return;
        var callback = campo.GetValue(GameUI.Instancia) as Action<int>;
        campo.SetValue(GameUI.Instancia, null);
        callback?.Invoke(indice);
    }

    private void CerrarBanner()
    {
        if (GameUI.Instancia == null) return;
        var tipo = typeof(GameUI);
        var accion = tipo.GetField("alCerrarBanner", BindingFlags.Instance | BindingFlags.NonPublic);
        var titulo = tipo.GetField("bannerTitulo", BindingFlags.Instance | BindingFlags.NonPublic);
        var detalle = tipo.GetField("bannerDetalle", BindingFlags.Instance | BindingFlags.NonPublic);
        var callback = accion?.GetValue(GameUI.Instancia) as Action;
        titulo?.SetValue(GameUI.Instancia, null);
        detalle?.SetValue(GameUI.Instancia, null);
        accion?.SetValue(GameUI.Instancia, null);
        callback?.Invoke();
    }
}
