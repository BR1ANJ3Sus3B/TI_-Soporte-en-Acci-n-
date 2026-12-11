using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

public static class TestMision02
{
    public static string Execute()
    {
        var go = new GameObject("__TestM02__");
        go.AddComponent<DriverM02>();
        return "driver de prueba creado";
    }
}

public class DriverM02 : MonoBehaviour
{
    private readonly StringBuilder log = new StringBuilder();
    private string respaldo;

    void Start() => StartCoroutine(Guion());

    private void Anotar(string linea)
    {
        log.AppendLine(linea);
        Debug.Log("[TEST M02] " + linea);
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
        Anotar("objetivo tras intro=" + CampoTexto("tituloObjetivo") + " | " + CampoTexto("objetivo"));

        // 1. Marco asigna el diagnóstico.
        yield return Hablar("Marco");
        Anotar("ticket=" + DescribirTicket());
        Anotar("estado M02=" + MissionService.Instancia.Estado("M02"));
        Anotar("objetivo=" + CampoTexto("objetivo"));

        // 2. Decisión de seguridad.
        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        Anotar("decision seguridad visible=" + (GameUI.Instancia != null && GameUI.Instancia.DecisionVisible));
        Elegir(0);
        yield return null;
        Anotar("tras seguridad: " + DescribirTicket() + " | obj=" + CampoTexto("objetivo"));

        // 3. Decisión de causa.
        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        Anotar("decision causa visible=" + (GameUI.Instancia != null && GameUI.Instancia.DecisionVisible));
        Elegir(0);
        yield return null;
        Anotar("tras causa: " + DescribirTicket() + " | obj=" + CampoTexto("objetivo"));

        // 4. Estantería.
        Tocar("Gameplay/Nivel02/Estanteria_Repuestos");
        yield return null;
        Anotar("inventario=" + DescribirInventario() + " | obj=" + CampoTexto("objetivo"));
        yield return SaltarDialogos();

        // 5. Instalar la fuente.
        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        Anotar("tras instalar: " + DescribirTicket() + " | inv=" + DescribirInventario() + " | obj=" + CampoTexto("objetivo"));

        // 6. Verificar el arranque.
        Tocar("Gameplay/Nivel02/Equipo_Taller");
        yield return null;
        var equipo = GameObject.Find("Gameplay/Nivel02/Equipo_Taller");
        Anotar("tras verificar: " + DescribirTicket() +
               " | equipo=" + (equipo != null ? equipo.GetComponent<BrokenComputer>().EstadoActual.ToString() : "?") +
               " | obj=" + CampoTexto("objetivo"));

        // 7. Martín cierra el ticket.
        yield return Hablar("Martín");
        Anotar("banner final=" + CampoTexto("bannerTitulo"));
        Anotar("M02 completada=" + ProgressService.Instancia.MisionCompletada("M02"));
        Anotar("xp=" + ProgressService.Instancia.Xp + " reputacion=" + ProgressService.Instancia.Reputacion +
               " insignias=" + ProgressService.Instancia.InsigniasCount);
        Anotar("ticket final=" + DescribirTicket());
        Anotar("objetivo final=" + CampoTexto("tituloObjetivo") + " | " + CampoTexto("objetivo"));

        // 8. Dejar la partida como estaba.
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
        var ticket = TicketService.Instancia != null ? TicketService.Instancia.Obtener("TKT-2001") : null;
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
        File.WriteAllText("Tools/ref/test_m02.txt", log.ToString());
    }
}
