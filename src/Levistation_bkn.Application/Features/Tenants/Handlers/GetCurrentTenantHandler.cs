using MediatR;
using Levistation_bkn.Application.Features.Tenants.Models;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Tenants.Handlers;

/// <summary>
/// Handler encargado de obtener la informaciÃ³n
/// del tenant activo para el usuario autenticado.
/// </summary>
public class GetCurrentTenantHandler
    : IRequestHandler<GetCurrentTenantQuery, TenantSummary>
{
    private readonly ICurrentTenantService _currentTenantService;
    private readonly ICurrentUserService _currentUserService;
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantMembershipRepository _tenantMembershipRepository;

    /// <summary>
    /// Inicializa una nueva instancia del handler
    /// de consulta del tenant actual.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo de la request.
    /// </param>
    /// <param name="currentUserService">
    /// Servicio que expone el usuario autenticado actual.
    /// </param>
    /// <param name="tenantRepository">
    /// Repositorio utilizado para obtener informaciÃ³n de tenants.
    /// </param>
    /// <param name="tenantMembershipRepository">
    /// Repositorio utilizado para validar membresÃ­as del usuario.
    /// </param>
    public GetCurrentTenantHandler(
        ICurrentTenantService currentTenantService,
        ICurrentUserService currentUserService,
        ITenantRepository tenantRepository,
        ITenantMembershipRepository tenantMembershipRepository)
    {
        _currentTenantService = currentTenantService;
        _currentUserService = currentUserService;
        _tenantRepository = tenantRepository;
        _tenantMembershipRepository = tenantMembershipRepository;
    }

    /// <summary>
    /// Ejecuta el caso de uso de consulta
    /// del tenant activo.
    /// </summary>
    /// <param name="request">
    /// Query utilizada para solicitar el tenant actual.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// InformaciÃ³n resumida del tenant actual y la membresÃ­a asociada.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Se produce cuando el tenant activo no fue resuelto correctamente.
    /// </exception>
    /// <exception cref="UnauthorizedAccessException">
    /// Se produce cuando no existe un usuario autenticado vÃ¡lido.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Se produce cuando el tenant o la membresÃ­a solicitada no existen.
    /// </exception>
    public async Task<TenantSummary> Handle(
        GetCurrentTenantQuery request,
        CancellationToken cancellationToken)
    {
        var tenantId = _currentTenantService.TenantId
            ?? throw new ArgumentException(
                "The X-Tenant-Id header is required.",
                "X-Tenant-Id");

        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException(
                "Authenticated user context is required.");

        var tenant = await _tenantRepository.GetByIdAsync(
                tenantId,
                cancellationToken)
            ?? throw new InvalidOperationException(
                "Requested tenant was not found.");

        var membership = await _tenantMembershipRepository.GetByUserAndTenantAsync(
                userId,
                tenantId,
                cancellationToken)
            ?? throw new InvalidOperationException(
                "Tenant membership was not found.");

        return new TenantSummary(
            tenant.Id,
            tenant.Name,
            tenant.Slug,
            membership.Role,
            tenant.IsActive);
    }
}
