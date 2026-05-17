using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Application.Interfaces;

/// <summary>
/// Define el contrato encargado de validar
/// autorizaciÃ³n contextual dentro de un tenant.
/// </summary>
public interface ITenantAuthorizationService
{
    /// <summary>
    /// Garantiza que el usuario autenticado posee
    /// al menos el rol requerido dentro del tenant activo.
    /// </summary>
    /// <param name="requiredRole">
    /// Rol mÃ­nimo requerido para ejecutar la operaciÃ³n.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Una tarea que representa la validaciÃ³n asincrÃ³nica.
    /// </returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Se produce cuando no existe un usuario autenticado vÃ¡lido.
    /// </exception>
    /// <exception cref="ForbiddenAccessException">
    /// Se produce cuando el usuario no posee permisos suficientes
    /// dentro del tenant activo.
    /// </exception>
    Task EnsureMinimumRoleAsync(
        TenantRole requiredRole,
        CancellationToken cancellationToken);
}
