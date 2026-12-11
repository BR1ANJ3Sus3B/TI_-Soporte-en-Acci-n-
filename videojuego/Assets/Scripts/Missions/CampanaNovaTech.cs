/// <summary>Expediente de campaña. Las pistas se recuperan de las misiones guardadas.</summary>
public static class CampanaNovaTech
{
    public const int Total = 4;
    public const string EscenaFinal = "04_CodigoRojo";
    public const string Evidencia = "campana_sabotaje_evidencia";
    public const string Arresto = "campana_sabotaje_arresto";
    public const string Sinopsis = "Alex empieza su primer turno de soporte en NovaTech. Lo que parece una serie de averías se convierte en una investigación: alguien está intentando encubrir un sabotaje desde dentro del edificio.";

    private static readonly string[] Ids = { "M01", "M02", "M03", "M04" };
    private static readonly string[] Escenas = { "01_ElPrimerDia", "02_ProblemasDeHardware", "03_SinConexion", EscenaFinal };
    private static readonly string[] Titulos = { "El primer día", "Problemas de hardware", "Sin conexión", "Código rojo" };
    private static readonly string[] Pistas =
    {
        "Sofía vio a alguien junto a su equipo justo antes del primer aviso.",
        "El intento de acceso al taller usó una credencial dada de baja.",
        "Un equipo no registrado respondió desde detrás del laboratorio.",
        "El plano de mantenimiento revela una pared falsa al fondo del laboratorio."
    };

    public static string Escena(int indice) => Escenas[indice];
    public static string Titulo(int indice) => Titulos[indice];
    public static string Pista(int indice) => Pistas[indice];
    public static bool Completada(SaveData datos, int indice) => datos?.misionesCompletadas?.Contains(Ids[indice]) == true;
    public static bool FinalResuelto(SaveData datos) => datos?.objetivos?.Contains(Arresto) == true;
    public static int Completadas(SaveData datos)
    {
        int cuenta = 0;
        for (int i = 0; i < Total; i++) if (Completada(datos, i)) cuenta++;
        return cuenta;
    }
    public static bool PuedeInvestigar(SaveData datos) => Completadas(datos) == Total;
    public static bool NivelDisponible(SaveData datos, int indice)
    {
        for (int i = 0; i < indice; i++) if (!Completada(datos, i)) return false;
        return true;
    }
    public static int SiguienteMision(SaveData datos)
    {
        for (int i = 0; i < Total; i++) if (!Completada(datos, i)) return i;
        return Total - 1;
    }
}
