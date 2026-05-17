using MediatR;
using Levistation_bkn.Application.Features.Tenants.Models;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Application.Interfaces;

namespace Levistation_bkn.Application.Features.Tenants.Handlers;

/// <summary>
/// Handler encargado de obtener los tenants
/// asociados al usuario autenticado actual.
/// </summary>
public class GetMyTenantsHandler
    : IRequestHandler<GetMyTenantsQuery, IReadOnlyList<TenantSummary>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IRequestHandler<GetUserTenantsQuery, IReadOnlyList<TenantSummary>> _getUserTenantsHandler;

    /// <summary>
    /// Inicializa una nueva instancia del handler
    /// de consulta de tenants del usuario actual.
    /// </summary>
    /// <param name="currentUserService">
    /// Servicio que expone el usuario autenticado actual.
    /// </param>
    /// <param name="getUserTenantsHandler">
    /// Handler reutilizado para obtener los tenants asociados a un usuario concreto.
    /// </param>
    public GetMyTenantsHandler(
        ICurrentUserService currentUserService,
        IRequestHandler<GetUserTenantsQuery, IReadOnlyList<TenantSummary>> getUserTenantsHandler)
    {
        _currentUserService = currentUserService;
        _getUserTenantsHandler = getUserTenantsHandler;
    }

    /// <summary>
    /// Ejecuta el caso de uso de consulta
    /// de tenants del usuario autenticado actual.
    /// </summary>
    /// <param name="request">
    /// Query utilizada para solicitar los tenants del usuario actual.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n resumida de tenants asociados al usuario autenticado.
    /// </returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Se produce cuando no existe un usuario autenticado vÃ¡lido.
    /// </exception>
    public async Task<IReadOnlyList<TenantSummary>> Handle(
        GetMyTenantsQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId is null)
        {
            throw new UnauthorizedAccessException(
                "Authenticated user context is required.");
        }

        return await _getUserTenantsHandler.Handle(
            new GetUserTenantsQuery(_currentUserService.UserId.Value),
            cancellationToken);
    }
}
