using Levistation_bkn.Application.Features.Tenants.Models;

namespace Levistation_bkn.Application.Features.Users.Commands;

/// <summary>
/// Resultado devuelto tras una autenticaciÃ³n exitosa.
/// </summary>
/// <param name="AccessToken">
/// JWT utilizado para autenticar requests del usuario.
/// </param>
/// <param name="RefreshToken">
/// Token utilizado para renovar el access token sin requerir login nuevamente.
/// </param>
/// <param name="Tenants">
/// ColecciÃ³n de tenants asociados al usuario autenticado.
/// </param>
public record AuthenticationResult(
    string AccessToken,
    string RefreshToken,
    IReadOnlyList<TenantSummary> Tenants);
