namespace Levistation_bkn.Application.Configurations;

/// <summary>
/// Define las opciones de configuraciÃ³n utilizadas para la generaciÃ³n
/// y expiraciÃ³n de refresh tokens.
/// </summary>
public class RefreshTokenOptions
{
    /// <summary>
    /// Cantidad de minutos antes de que un refresh token expire.
    /// </summary>
    /// <remarks>
    /// El valor por defecto representa 7 dÃ­as.
    /// </remarks>
    public int ExpireMinutes { get; set; } = 60 * 24 * 7;
}
