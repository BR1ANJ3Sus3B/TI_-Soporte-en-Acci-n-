using System.IO;
using UnityEngine;

public static class VerGuardado
{
    public static string Execute()
    {
        string ruta = SaveService.Ruta;
        if (!File.Exists(ruta)) return "sin archivo: " + ruta;
        return ruta + "\n" + File.ReadAllText(ruta);
    }
}
