using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Domain.Repositories;

/// <summary>
/// Define las operaciones de persistencia para membresÃ­as de tenant.
/// </summary>
public interface ITenantMembershipRepository
{
    /// <summary>
    /// Persiste una nueva membresÃ­a de tenant.
    /// </summary>
    /// <param name="membership">MembresÃ­a a persistir.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La membresÃ­a persistida.
    /// </returns>
    Task<TenantMembership> AddAsync(
        TenantMembership membership,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene la membresÃ­a de un usuario dentro de un tenant concreto.
    /// </summary>
    /// <param name="userId">Identificador del usuario.</param>
    /// <param name="tenantId">Identificador del tenant.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La membresÃ­a encontrada o <see langword="null"/> si no existe.
    /// </returns>
    Task<TenantMembership?> GetByUserAndTenantAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene todas las membresÃ­as asociadas a un usuario.
    /// </summary>
    /// <param name="userId">Identificador del usuario.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de membresÃ­as asociadas al usuario.
    /// </returns>
    Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene todas las membresÃ­as asociadas a un tenant.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de membresÃ­as asociadas al tenant.
    /// </returns>
    Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(
        Guid tenantId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una membresÃ­a persistida.
    /// </summary>
    /// <param name="membership">MembresÃ­a a actualizar.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    Task UpdateAsync(
        TenantMembership membership,
        CancellationToken cancellationToken);
}
