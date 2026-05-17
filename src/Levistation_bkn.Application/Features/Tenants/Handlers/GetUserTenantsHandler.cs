using MediatR;
using Levistation_bkn.Application.Features.Tenants.Models;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Tenants.Handlers;

/// <summary>
/// Handler encargado de obtener los tenants
/// asociados a un usuario concreto.
/// </summary>
public class GetUserTenantsHandler
    : IRequestHandler<GetUserTenantsQuery, IReadOnlyList<TenantSummary>>
{
    private readonly ITenantMembershipRepository _tenantMembershipRepository;
    private readonly ITenantRepository _tenantRepository;

    /// <summary>
    /// Inicializa una nueva instancia del handler
    /// de consulta de tenants por usuario.
    /// </summary>
    /// <param name="tenantMembershipRepository">
    /// Repositorio utilizado para obtener las membresÃ­as del usuario.
    /// </param>
    /// <param name="tenantRepository">
    /// Repositorio utilizado para obtener los tenants asociados.
    /// </param>
    public GetUserTenantsHandler(
        ITenantMembershipRepository tenantMembershipRepository,
        ITenantRepository tenantRepository)
    {
        _tenantMembershipRepository = tenantMembershipRepository;
        _tenantRepository = tenantRepository;
    }

    /// <summary>
    /// Ejecuta el caso de uso de consulta
    /// de tenants asociados a un usuario.
    /// </summary>
    /// <param name="query">
    /// Query que contiene el identificador del usuario.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n resumida de tenants activos asociados al usuario.
    /// </returns>
    public async Task<IReadOnlyList<TenantSummary>> Handle(
        GetUserTenantsQuery query,
        CancellationToken cancellationToken)
    {
        var memberships = await _tenantMembershipRepository.GetByUserIdAsync(
            query.UserId,
            cancellationToken);

        var activeMemberships = memberships
            .Where(membership => membership.IsActive)
            .ToList();

        var tenants = await _tenantRepository.GetByIdsAsync(
            activeMemberships
                .Select(membership => membership.TenantId)
                .Distinct()
                .ToArray(),
            cancellationToken);

        return activeMemberships
            .Join(
                tenants.Where(tenant => tenant.IsActive),
                membership => membership.TenantId,
                tenant => tenant.Id,
                (membership, tenant) => new TenantSummary(
                    tenant.Id,
                    tenant.Name,
                    tenant.Slug,
                    membership.Role,
                    tenant.IsActive))
            .OrderBy(summary => summary.Name)
            .ToList();
    }
}
