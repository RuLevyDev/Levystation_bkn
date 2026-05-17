namespace Levistation_bkn.Application.Features.Tenants.Contracts;

/// <summary>
/// Marca una request que requiere ejecutarse
/// dentro de un contexto tenant vÃ¡lido.
/// </summary>
/// <remarks>
/// Las requests que implementan esta interfaz son procesadas
/// por behaviors de pipeline encargados de validar:
/// - resoluciÃ³n de tenant activo
/// - membresÃ­a del usuario
/// - autorizaciÃ³n contextual
/// </remarks>
public interface ITenantScopedRequest
{
}
