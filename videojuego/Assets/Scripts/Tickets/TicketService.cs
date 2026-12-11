using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mesa de ayuda de NovaTech. Crea, actualiza y cierra tickets, y guarda cada
/// cambio en el progreso persistente para que la lista siga existiendo al
/// reabrir el juego. No decide la trama: las misiones son quienes la usan.
/// </summary>
public class TicketService : MonoBehaviour
{
    public static TicketService Instancia { get; private set; }

    /// <summary>Se dispara cuando un ticket se crea, cambia de estado o cierra.</summary>
    public event Action AlCambiar;

    private readonly List<TicketData> respaldo = new List<TicketData>();

    private List<TicketData> Lista
    {
        get
        {
            var progreso = ProgressService.Instancia;
            if (progreso != null && progreso.Datos != null && progreso.Datos.tickets != null)
                return progreso.Datos.tickets;
            return respaldo;
        }
    }

    public IReadOnlyList<TicketData> Tickets => Lista;

    /// <summary>Lista de tickets disponible aunque el servicio aún no exista.</summary>
    public static IReadOnlyList<TicketData> Todos =>
        Instancia != null ? (IReadOnlyList<TicketData>)Instancia.Lista : Array.Empty<TicketData>();

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(this);
            return;
        }
        Instancia = this;
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    public TicketData Obtener(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (var ticket in Lista)
            if (ticket != null && ticket.id == id) return ticket;
        return null;
    }

    /// <summary>Crea el ticket si no existe todavía. Devuelve siempre el existente.</summary>
    public TicketData Crear(string id, string titulo, string solicitante, string area, string descripcion,
        PrioridadTicket prioridad = PrioridadTicket.Media, int recompensaXp = 0,
        int recompensaReputacion = 0, string equipo = "")
    {
        if (string.IsNullOrEmpty(id)) return null;

        var existente = Obtener(id);
        if (existente != null) return existente;

        var ticket = new TicketData
        {
            id = id,
            titulo = titulo ?? "",
            solicitante = solicitante ?? "",
            area = area ?? "",
            descripcion = descripcion ?? "",
            equipo = equipo ?? "",
            prioridad = prioridad,
            estado = EstadoTicket.Pendiente,
            objetivos = new List<string>(),
            solucion = "",
            recompensaXp = recompensaXp,
            recompensaReputacion = recompensaReputacion
        };

        Lista.Add(ticket);
        Notificar();
        return ticket;
    }

    public void CambiarEstado(string id, EstadoTicket estado)
    {
        var ticket = Obtener(id);
        if (ticket == null || ticket.estado == estado) return;

        ticket.estado = estado;
        Notificar();
    }

    /// <summary>Añade un objetivo cumplido al ticket y lo deja como mínimo en proceso.</summary>
    public void MarcarObjetivo(string id, string objetivo)
    {
        var ticket = Obtener(id);
        if (ticket == null || string.IsNullOrEmpty(objetivo)) return;

        if (ticket.objetivos == null) ticket.objetivos = new List<string>();
        if (ticket.objetivos.Contains(objetivo)) return;

        ticket.objetivos.Add(objetivo);
        if (ticket.estado != EstadoTicket.Resuelto && ticket.estado < EstadoTicket.EnProceso)
            ticket.estado = EstadoTicket.EnProceso;

        Notificar();
    }

    /// <summary>
    /// Cierra el ticket guardando la solución. Entrega la recompensa una sola vez,
    /// de modo que reabrir la escena no vuelve a sumar experiencia.
    /// </summary>
    public bool Resolver(string id, string solucion, bool otorgarRecompensas = true)
    {
        var ticket = Obtener(id);
        if (ticket == null || ticket.estado == EstadoTicket.Resuelto) return false;

        ticket.estado = EstadoTicket.Resuelto;
        ticket.solucion = solucion ?? "";

        var progreso = ProgressService.Instancia;
        if (otorgarRecompensas && progreso != null)
        {
            if (ticket.recompensaXp > 0) progreso.OtorgarXp(ticket.recompensaXp);
            if (ticket.recompensaReputacion > 0) progreso.OtorgarReputacion(ticket.recompensaReputacion);
        }

        Notificar();
        return true;
    }

    public void Olvidar(string id)
    {
        if (string.IsNullOrEmpty(id)) return;
        if (Lista.RemoveAll(ticket => ticket != null && ticket.id == id) == 0) return;
        Notificar();
    }

    private void Notificar()
    {
        ProgressService.Instancia?.Guardar();
        AlCambiar?.Invoke();
    }
}
