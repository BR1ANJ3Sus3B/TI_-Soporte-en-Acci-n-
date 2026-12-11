using UnityEditor;
using UnityEngine;

public static class ReiniciarGuardadoPrueba
{
    public static void Execute()
    {
        Debug.Log("[Prueba] Guardado previo en: " + SaveService.Ruta + " existe=" + SaveService.Existe);
        SaveService.Borrar();
        Debug.Log("[Prueba] Guardado borrado. existe=" + SaveService.Existe);
    }
}
