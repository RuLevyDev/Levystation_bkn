using MediatR;
using Levistation_bkn.Application.Features.Tenants.Models;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Tenants.Handlers;

/// <summary>
/// Handler encargado de obtener los miembros
/// asociados al tenant activo.
/// </summary>
public class GetCurrentTenantMembersHandler
    : IRequestHandler<GetCurrentTenantMembersQuery, IReadOnlyList<TenantMemberSummary>>
{
    private readonly ICurrentTenantService _currentTenantService;
    private readonly ITenantMembershipRepository _tenantMembershipRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITenantAuthorizationService _tenantAuthorizationService;

    /// <summary>
    /// Inicializa una nueva instancia del handler
    /// de consulta de miembros del tenant actual.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo de la request.
    /// </param>
    /// <param name="tenantMembershipRepository">
    /// Repositorio utilizado para obtener las membresÃ­as del tenant.
    /// </param>
    /// <param name="userRepository">
    /// Repositorio utilizado para obtener los usuarios asociados a las membresÃ­as.
    /// </param>
    /// <param name="tenantAuthorizationService">
    /// Servicio encargado de validar autorizaciÃ³n contextual por tenant.
    /// </param>
    public GetCurrentTenantMembersHandler(
        ICurrentTenantService currentTenantService,
        ITenantMembershipRepository tenantMembershipRepository,
        IUserRepository userRepository,
        ITenantAuthorizationService tenantAuthorizationService)
    {
        _currentTenantService = currentTenantService;
        _tenantMembershipRepository = tenantMembershipRepository;
        _userRepository = userRepository;
        _tenantAuthorizationService = tenantAuthorizationService;
    }

    /// <summary>
    /// Ejecuta el caso de uso de consulta
    /// de miembros del tenant activo.
    /// </summary>
    /// <param name="request">
    /// Query utilizada para solicitar los miembros del tenant actual.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n resumida de miembros asociados al tenant activo.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Se produce cuando el tenant activo no fue resuelto correctamente.
    /// </exception>
    public async Task<IReadOnlyList<TenantMemberSummary>> Handle(
        GetCurrentTenantMembersQuery request,
        CancellationToken cancellationToken)
    {
        await _tenantAuthorizationService.EnsureMinimumRoleAsync(
            TenantRole.Admin,
            cancellationToken);

        var tenantId = _currentTenantService.TenantId
            ?? throw new ArgumentException(
                "The X-Tenant-Id header is required.",
                "X-Tenant-Id");

        var memberships = await _tenantMembershipRepository.GetByTenantIdAsync(
            tenantId,
            cancellationToken);

        var users = await _userRepository.GetByIdsAsync(
            memberships
                .Select(membership => membership.UserId)
                .Distinct()
                .ToArray(),
            cancellationToken);

        return memberships
            .Join(
                users,
                membership => membership.UserId,
                user => user.Id,
                (membership, user) => new TenantMemberSummary(
                    user.Id,
                    user.Name,
                    user.Email,
                    membership.Role,
                    membership.IsActive,
                    membership.CreatedAt))
            .OrderBy(member => member.JoinedAt)
            .ToList();
    }
}
