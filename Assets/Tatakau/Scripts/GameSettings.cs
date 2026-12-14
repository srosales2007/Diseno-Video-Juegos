/// <summary>
/// Configuración compartida entre escenas (se mantiene al cambiar de escena por ser estática).
/// </summary>
public static class GameSettings
{
    public const string EscenaMenu = "MenuPrincipal";
    public const string EscenaLaboratorio = "Escenario01_Laboratorio";
    public const string EscenaFavela = "Escenario02_Favela";
    public const string EscenaPelea = EscenaLaboratorio;

    /// <summary>Escenario elegido desde el menú principal.</summary>
    public static string EscenaSeleccionada = EscenaLaboratorio;

    /// <summary>false = Erland vs Kenji controlado por la IA. true = dos jugadores en el mismo teclado.</summary>
    public static bool DosJugadores = false;
}
