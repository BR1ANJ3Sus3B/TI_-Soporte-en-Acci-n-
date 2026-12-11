using System;
using UnityEngine;

/// <summary>Objeto que Alex puede llevar encima (cable, destornillador, etc.).</summary>
[Serializable]
public class ItemInventario
{
    public string id = "";
    public string nombre = "";
    [Min(1)] public int cantidad = 1;
    public int Cantidad => Mathf.Max(1, cantidad);

    [TextArea(1, 3)]
    public string descripcion = "";

    public ItemInventario() { }

    public ItemInventario(string id, string nombre, string descripcion)
    {
        this.id = id;
        this.nombre = nombre;
        this.descripcion = descripcion ?? "";
    }
}
