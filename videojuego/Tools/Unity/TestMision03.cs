using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

public static class TestMision03
{
    public static string Execute()
    {
        var go = new GameObject("__TestM03__");
        go.AddComponent<DriverM03>();
        return "driver de prueba creado";
    }
}

public class DriverM03 : MonoBehaviour
{
    private readonly StringBuilder log = new StringBuilder();
    private string respaldo;

    void Start() => StartCoroutine(Guion());

    private void Anotar(string linea)
    {
        log.AppendLine(linea);
        Debug.Log("[TEST M03] " + linea);
    }

    private IEnumerator Guion()
    {
        string ruta = SaveService.Ruta;
        respaldo = ruta + ".bak_test";
        if (File.Exists(ruta)) File.Copy(ruta, respaldo, true);
        Anotar("save=" + ruta + " existe=" + File.Exists(ruta));

        yield return new WaitForSeconds(0.8f);

        Anotar("banner=" + CampoTexto("bannerTitulo"));
        Anotar("objetivo=" + CampoTexto("tituloObjetivo") + " | " + CampoTexto("objetivo"));
        if (GameUI.Instancia != null && GameUI.Instancia.BannerVisible)
        {
            CerrarBanner();
            yield return null;
        }
        Anotar("objetivo tras intro=" + CampoTexto("objetivo"));

        // 1. Sofía registra el reporte.
        yield return Hablar("Sofía");
        Anotar("ticket=" + DescribirTicket());
        Anotar("estado M03=" + MissionService.Instancia.Estado("M03"));
        Anotar("objetivo=" + CampoTexto("objetivo"));

        // 2. Decisión de enlace: primero una respuesta incorrecta.
        Tocar("Gameplay/Nivel03/Switch_Red");
        yield return null;
        Anotar("decision enlace visible=" + (GameUI.Instancia != null && GameUI.Instancia.DecisionVisible));
        Elegir(1);
        yield return null;
        Anotar("respuesta incorrecta -> aviso=" + CampoTexto("aviso") + " | " + DescribirTicket());

        Tocar("Gameplay/Nivel03/Switch_Red");
        yield return null;
        Elegir(0);
        yield return null;
        Anotar("tras enlace: " + DescribirTicket() + " | obj=" + CampoTexto("objetivo"));

        // 3. Parche del panel.
        Tocar("Gameplay/Nivel03/Panel_Parches");
        yield return null;
        Anotar("inventario=" + DescribirInventario() + " | obj=" + CampoTexto("objetivo"));
        yield return SaltarDialogos();

        // 4. Puerto correcto.
        Tocar("Gameplay/Nivel03/Switch_Red");
        yield return null;
        Elegir(0);
        yield return null;
        Anotar("tras puerto: " + DescribirTicket() + " | inv=" + DescribirInventario() + " | obj=" + CampoTexto("objetivo"));

        // 5. Prueba de conectividad.
        Tocar("Gameplay/Nivel03/Terminal_Red");
        yield return null;
        Elegir(0);
        yield return null;
        var switchGo = GameObject.Find("Gameplay/Nivel03/Switch_Red");
        var terminalGo = GameObject.Find("Gameplay/Nivel03/Terminal_Red");
        Anotar("tras ping: " + DescribirTicket() +
               " | switch=" + (switchGo != null ? switchGo.GetComponent<BrokenComputer>().EstadoActual.ToString() : "?") +
               " | terminal=" + (terminalGo != null ? terminalGo.GetComponent<BrokenComputer>().EstadoActual.ToString() : "?") +
               " | obj=" + CampoTexto("objetivo"));

        // 6. Richard cierra el ticket.
        yield return Hablar("Richard");
        Anotar("banner final=" + CampoTexto("bannerTitulo"));
        Anotar("M03 completada=" + ProgressService.Instancia.MisionCompletada("M03"));
        Anotar("xp=" + ProgressService.Instancia.Xp + " reputacion=" + ProgressService.Instancia.Reputacion +
               " insignias=" + ProgressService.Instancia.InsigniasCount);
        Anotar("servidores_desbloqueado=" + ProgressService.Instancia.ObjetivoHecho("servidores_desbloqueado"));
        Anotar("ticket final=" + DescribirTicket());
        Anotar("objetivo final=" + CampoTexto("tituloObjetivo") + " | " + CampoTexto("objetivo"));

        yield return new WaitForSeconds(0.2f);
        if (File.Exists(respaldo))
        {
            File.Copy(respaldo, ruta, true);
            Anotar("save restaurado desde respaldo");
        }

        Escribir();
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
        var ticket = TicketService.Instancia != null ? TicketService.Instancia.Obtener("TKT-3001") : null;
        if (ticket == null) return "SIN TICKET";
        return ticket.estado + " objetivos=" + (ticket.objetivos != null ? ticket.objetivos.Count : 0) +
               " solucion=" + (string.IsNullOrEmpty(ticket.solucion) ? "-" : ticket.solucion.Length + " caracteres");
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

    private void Escribir()
    {
        Directory.CreateDirectory("Tools/ref");
        File.WriteAllText("Tools/ref/test_m03.txt", log.ToString());
    }
}
