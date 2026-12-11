using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Prioridad con la que se registra un ticket de soporte.</summary>
public enum PrioridadTicket
{
    Baja = 0,
    Media = 1,
    Alta = 2,
    Critica = 3
}

/// <summary>Ciclo de vida de un ticket de soporte.</summary>
public enum EstadoTicket
{
    Pendiente = 0,
    EnInvestigacion = 1,
    EnProceso = 2,
    Resuelto = 3
}

/// <summary>
/// Un ticket de la mesa de ayuda de NovaTech. Es serializable de forma plana para
/// guardarse junto al progreso del jugador con <see cref="JsonUtility"/>.
/// </summary>
[Serializable]
public class TicketData
{
    public string id = "";
    public string titulo = "";
    public string solicitante = "";
    public string area = "";
    public string equipo = "";

    [TextArea(2, 5)]
    public string descripcion = "";

    public PrioridadTicket prioridad = PrioridadTicket.Media;
    public EstadoTicket estado = EstadoTicket.Pendiente;

    public List<string> objetivos = new List<string>();
    public string solucion = "";

    public int recompensaXp;
    public int recompensaReputacion;

    public bool Resuelto => estado == EstadoTicket.Resuelto;

    public bool TieneObjetivo(string objetivo)
    {
        if (string.IsNullOrEmpty(objetivo) || objetivos == null) return false;
        return objetivos.Contains(objetivo);
    }

    public static string EtiquetaEstado(EstadoTicket valor) => valor switch
    {
        EstadoTicket.Pendiente => "PENDIENTE",
        EstadoTicket.EnInvestigacion => "EN INVESTIGACIÓN",
        EstadoTicket.EnProceso => "EN PROCESO",
        _ => "RESUELTO"
    };

    public static string EtiquetaPrioridad(PrioridadTicket valor) => valor switch
    {
        PrioridadTicket.Baja => "BAJA",
        PrioridadTicket.Alta => "ALTA",
        PrioridadTicket.Critica => "CRÍTICA",
        _ => "MEDIA"
    };

    public static Color ColorEstado(EstadoTicket valor) => valor switch
    {
        EstadoTicket.Pendiente => new Color(1f, 0.78f, 0.35f),
        EstadoTicket.EnInvestigacion => new Color(0.55f, 0.85f, 1f),
        EstadoTicket.EnProceso => new Color(0.62f, 0.82f, 1f),
        _ => new Color(0.44f, 0.95f, 0.58f)
    };
}
