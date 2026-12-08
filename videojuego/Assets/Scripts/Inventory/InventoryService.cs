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
        if (Lista.RemoveAll(item => item != null && item.id == id) == 0) return false;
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
