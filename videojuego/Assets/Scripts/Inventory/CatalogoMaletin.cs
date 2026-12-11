using System;
using UnityEngine;

public enum CategoriaMaletin { Hardware, Redes, Herramientas, Mision, Evidencias }
public enum TipoMaletin { Componente, Reutilizable, Narrativo }

[Serializable]
public sealed class DefinicionMaletin
{
    public string id, nombre;
    [TextArea] public string descripcion;
    [TextArea] public string uso;
    public CategoriaMaletin categoria;
    public TipoMaletin tipo;
    [Min(1)] public int maximo = 1;
    public bool consumible, requerido;
    public string compatibilidad;
    public Sprite icono;

    public static string Etiqueta(CategoriaMaletin categoria) => categoria == CategoriaMaletin.Mision ? "Objetos de misión" : categoria.ToString();
}

[CreateAssetMenu(menuName = "NovaTech/Catálogo del maletín")]
public sealed class CatalogoMaletin : ScriptableObject
{
    public DefinicionMaletin[] objetos;
    private static CatalogoMaletin instancia;
    private static readonly DefinicionMaletin[] Iniciales = CrearDefiniciones();

    public static DefinicionMaletin Buscar(string id)
    {
        if (instancia == null) instancia = Resources.Load<CatalogoMaletin>("CatalogoMaletin");
        var lista = instancia != null ? instancia.objetos : Iniciales;
        return Array.Find(lista, item => item != null && item.id == id);
    }

    public static DefinicionMaletin[] CrearDefiniciones()
    {
        const CategoriaMaletin H = CategoriaMaletin.Hardware, R = CategoriaMaletin.Redes, T = CategoriaMaletin.Herramientas,
            M = CategoriaMaletin.Mision, E = CategoriaMaletin.Evidencias;
        return new[]
        {
            D("ram_ddr4", "Memoria RAM DDR4", H, "Memoria temporal que utiliza el equipo mientras trabaja.", "Sustituye un módulo defectuoso de la misma generación.", "Ranura DIMM DDR4", 4),
            D("hdd_sata", "Disco duro HDD", H, "Disco mecánico de almacenamiento no volátil.", "Permite recuperar capacidad sin confundir una avería lógica con una física.", "Bahía SATA de 3,5 pulgadas", 2),
            D("ssd_sata", "Unidad SSD", H, "Almacenamiento sólido sin partes móviles.", "Sustituye el almacenamiento tras verificar conexión y respaldo.", "Puerto SATA", 3),
            D("fuente_alimentacion", "Fuente de repuesto", H, "Convierte la corriente para alimentar los componentes internos.", "Instálala después de aislar y diagnosticar el equipo del taller.", "Equipo del taller (M02)", 1, true),
            D("ventilador", "Ventilador", H, "Mueve aire para disipar el calor.", "Sustituye un ventilador detenido del tamaño y conector adecuados.", "Chasis y cabezal de ventilador", 2),
            D("tarjeta_madre", "Tarjeta madre", H, "Placa que conecta el procesador, memoria y periféricos.", "Verifica formato, socket y generación de memoria antes de reemplazarla.", "Chasis y socket compatibles"),
            D("procesador", "Procesador", H, "Ejecuta las instrucciones del equipo.", "Comprueba socket, firmware y refrigeración antes de instalarlo.", "Socket y firmware compatibles"),
            D("pasta_termica", "Pasta térmica", H, "Mejora el contacto térmico entre el procesador y el disipador.", "Se aplica al reinstalar el disipador.", "Superficie de contacto del disipador", 3),
            D("parche_red", "Parche de red", R, "Cable Ethernet corto para unir puertos o paneles cercanos.", "Conéctalo al puerto identificado después de diagnosticar el enlace.", "Switch del laboratorio (M03)", 1, true),
            D("ethernet", "Cable Ethernet", R, "Transporta datos de la red local.", "Conecta un equipo de red a una roseta o puerto compatible.", "Puerto RJ45", 4),
            D("rj45", "Conector RJ45", R, "Conector de ocho contactos empleado en Ethernet.", "Termina un cable respetando el orden de conductores.", "Cable de par trenzado", 6),
            D("router", "Router", R, "Encamina tráfico entre distintas redes.", "Se utiliza cuando es necesario conectar dos redes.", "Enlace WAN y red local"),
            D("switch_reserva", "Switch de reserva", R, "Une equipos dentro de una red local.", "Amplía o sustituye puertos de acceso siguiendo el plano de red.", "Red Ethernet local"),
            D("adaptador_red", "Adaptador de red", R, "Añade o reemplaza una interfaz de conexión.", "Prueba la conexión del equipo mediante una interfaz compatible.", "USB y el controlador correspondiente", 2),
            D("cable_alimentacion", "Cable de alimentación", M, "Lleva corriente desde la toma eléctrica al equipo.", "Instálalo en el equipo de Sofía una vez comprobada la alimentación.", "Computadora del primer incidente (M01)", 1, true, true),
            D("destornillador", "Destornillador", T, "Herramienta para abrir un gabinete.", "Usa la punta correcta y trabaja con el gabinete desconectado.", "Gabinete del taller (M02)"),
            D("multimetro", "Multímetro", T, "Instrumento para medir magnitudes eléctricas.", "Comprueba la continuidad con el equipo desenergizado.", "Equipo del taller (M02)"),
            D("kit_limpieza", "Kit de limpieza", T, "Cepillo y materiales para retirar polvo externo.", "Limpia con el equipo apagado y sin rociar componentes.", "Mantenimiento preventivo"),
            D("usb", "Memoria USB", T, "Almacenamiento portátil para archivos y diagnósticos autorizados.", "Úsala únicamente en equipos y tareas autorizados.", "Puerto USB"),
            D("kit_reparacion", "Herramientas de reparación", T, "Estuche de herramientas para desmontaje.", "Selecciona la herramienta correcta sin forzar las piezas.", "Mantenimiento preventivo"),
            D("laptop", "Computadora portátil", T, "Equipo portátil de diagnóstico.", "Permite consultar documentación y comprobaciones del enlace.", "Switch del laboratorio (M03)"),
            D("probador_cables", "Probador de cables", T, "Prueba continuidad y orden de hilos en un latiguillo.", "Ayuda a comprobar un enlace físico antes de cambiar el cable.", "Switch del laboratorio (M03)"),
            D("tarjeta_acceso", "Tarjeta de acceso", M, "Identificación del personal autorizado.", "Guarda la identificación como referencia del expediente.", "Control de acceso"),
            D("documento", "Documento de mantenimiento", E, "Guía de los equipos instalados en NovaTech.", "Consulta las especificaciones antes de elegir un repuesto.", "Archivo"),
            D("reporte_incidente", "Reporte de incidente", E, "Resumen de síntomas y comprobaciones de soporte.", "Documenta lo comprobado para evitar repetir pruebas.", "Mesa de ayuda"),
            D("registro_servidor", "Registro de servidor", E, "Extracto de actividad de una sala de servidores.", "Consulta su cronología como contexto del expediente.", "Área de servidores"),
            D("respaldo_verificado", "Respaldo verificado", M, "Copia de confianza conservada fuera del servidor afectado.", "Úsala en la consola después de contener y diagnosticar el incidente.", "Consola de respaldo (M04)", 1, true, true),
            D("evidencia_adicional", "Evidencia digital", E, "Anexo del expediente técnico; no sustituye una pista de campaña.", "Conserva el registro para consultarlo en el maletín.", "Expediente NovaTech"),
            D("taller_desbloqueado", "Acceso al taller", M, "Autorización del primer reporte.", "Permite acceder al taller al progresar en la historia.", "Campaña", 1, true)
        };
    }

    private static DefinicionMaletin D(string id, string nombre, CategoriaMaletin cat, string desc, string uso,
        string compatibilidad, int max = 1, bool requerido = false, bool consumir = false)
    {
        return new DefinicionMaletin { id = id, nombre = nombre, categoria = cat, descripcion = desc, uso = uso,
            tipo = cat == CategoriaMaletin.Herramientas ? TipoMaletin.Reutilizable :
                cat == CategoriaMaletin.Hardware || cat == CategoriaMaletin.Redes || consumir ? TipoMaletin.Componente : TipoMaletin.Narrativo,
            compatibilidad = compatibilidad, maximo = max, requerido = requerido,
            consumible = consumir || cat == CategoriaMaletin.Hardware || cat == CategoriaMaletin.Redes };
    }
}
