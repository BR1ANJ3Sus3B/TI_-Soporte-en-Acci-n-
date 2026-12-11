using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Inventario del técnico. Guarda los objetos que Alex recoge en el mundo y los
/// persiste con el resto del progreso, para que una pieza recogida no se pierda
/// al cambiar de área.
/// </summary>
public class InventoryService : MonoBehaviour
{
    public static InventoryService Instancia { get; private set; }

    public event Action AlCambiar;
    private readonly List<UsoLocal> usos = new List<UsoLocal>();
    private sealed class UsoLocal
    {
        public InteractableBase Equipo;
        public string Id;
        public Func<bool> Disponible;
        public Action Ejecutar;
    }

    public void RegistrarUso(InteractableBase equipo, string id, Func<bool> disponible, Action ejecutar)
    {
        if (equipo == null || ejecutar == null) return;
        usos.RemoveAll(u => u.Equipo == equipo && u.Id == id);
        usos.Add(new UsoLocal { Equipo = equipo, Id = id, Disponible = disponible, Ejecutar = ejecutar });
    }

    public bool IntentarUso(string id, Vector2 posicion, Action antesDeEjecutar, out string aviso)
    {
        aviso = "Acércate al equipo autorizado para usar el objeto.";
        if (!Contiene(id)) return false;
        UsoLocal mejor = null;
        bool equipoCercano = false;
        float distancia = float.PositiveInfinity;
        foreach (var uso in usos)
        {
            if (uso.Equipo == null || !uso.Equipo.PuedeInteractuar) continue;
            float d = Vector2.Distance(posicion, uso.Equipo.PuntoInteraccion);
            if (d > Mathf.Max(1.9f, uso.Equipo.RadioInteraccion)) continue;
            equipoCercano = true;
            if (uso.Id != id || d >= distancia) continue;
            distancia = d;
            mejor = uso;
        }
        if (mejor == null)
        {
            if (equipoCercano) aviso = "Este componente no corresponde con el diagnóstico del equipo";
            return false;
        }
        if (mejor.Disponible != null && !mejor.Disponible())
        {
            aviso = "Primero identifica la causa del problema antes de cambiar componentes.";
            return false;
        }
        antesDeEjecutar?.Invoke();
        mejor.Ejecutar();
        aviso = null;
        return true;
    }

    private void Start()
    {
        if (Instancia == this) RecoleccionNovaTech.Poblar(gameObject.scene);
    }

    public bool YaRecogido(string clave) => ProgressService.Instancia?.Datos?.objetosRecogidos?.Contains(clave) == true;

    public bool Recoger(DefinicionMaletin definicion, string clave)
    {
        var datos = ProgressService.Instancia?.Datos;
        if (datos == null || definicion == null || string.IsNullOrWhiteSpace(clave) || YaRecogido(clave)) return false;
        var item = Obtener(definicion.id);
        if (item != null && item.Cantidad >= definicion.maximo)
        {
            GameUI.Instancia?.MostrarAviso("No hay espacio para más unidades de " + definicion.nombre + ".", Color.white);
            return false;
        }
        if (item == null) Lista.Add(new ItemInventario(definicion.id, definicion.nombre, definicion.descripcion));
        else item.cantidad = item.Cantidad + 1;
        if (datos.objetosRecogidos == null) datos.objetosRecogidos = new List<string>();
        datos.objetosRecogidos.Add(clave);
        Notificar();
        GameUI.Instancia?.MostrarToast("+1 " + definicion.nombre + " · añadido al inventario.", definicion.icono);
        return true;
    }

    private readonly List<ItemInventario> respaldo = new List<ItemInventario>();

    private List<ItemInventario> Lista
    {
        get
        {
            var progreso = ProgressService.Instancia;
            if (progreso != null && progreso.Datos != null && progreso.Datos.inventario != null)
                return progreso.Datos.inventario;
            return respaldo;
        }
    }

    public IReadOnlyList<ItemInventario> Objetos => Lista;

    public static IReadOnlyList<ItemInventario> Todos =>
        Instancia != null ? (IReadOnlyList<ItemInventario>)Instancia.Lista : Array.Empty<ItemInventario>();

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

    public bool Contiene(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;
        foreach (var item in Lista)
            if (item != null && item.id == id) return true;
        return false;
    }

    public ItemInventario Obtener(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (var item in Lista)
            if (item != null && item.id == id) return item;
        return null;
    }

    public ItemInventario Agregar(string id, string nombre, string descripcion = "")
    {
        if (string.IsNullOrEmpty(id)) return null;

        var existente = Obtener(id);
        if (existente != null) return existente;

        var item = new ItemInventario(id, nombre, descripcion);
        Lista.Add(item);
        Notificar();
        return item;
    }

    public bool Quitar(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;
        var item = Obtener(id);
        if (item == null) return false;
        if (item.Cantidad > 1) item.cantidad = item.Cantidad - 1;
        else Lista.Remove(item);
        Notificar();
        return true;
    }

    public void Vaciar()
    {
        if (Lista.Count == 0) return;
        Lista.Clear();
        Notificar();
    }

    private void Notificar()
    {
        ProgressService.Instancia?.Guardar();
        AlCambiar?.Invoke();
    }
}
