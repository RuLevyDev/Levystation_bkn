using MediatR;
using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Tenants.Contracts;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Behaviors;

/// <summary>
/// Behavior de MediatR encargado de validar el acceso del usuario
/// autenticado al tenant activo de la request.
/// </summary>
/// <typeparam name="TRequest">
/// Tipo de request procesada por el pipeline.
/// </typeparam>
/// <typeparam name="TResponse">
/// Tipo de respuesta devuelta por el handler.
/// </typeparam>
public class TenantAccessBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ICurrentTenantService _currentTenantService;
    private readonly ITenantMembershipRepository _tenantMembershipRepository;

    /// <summary>
    /// Inicializa una nueva instancia del behavior de validaciÃ³n de acceso tenant.
    /// </summary>
    /// <param name="currentUserService">
    /// Servicio que expone el contexto del usuario autenticado.
    /// </param>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo resuelto para la request actual.
    /// </param>
    /// <param name="tenantMembershipRepository">
    /// Repositorio utilizado para validar membresÃ­as activas del usuario.
    /// </param>
    public TenantAccessBehavior(
        ICurrentUserService currentUserService,
        ICurrentTenantService currentTenantService,
        ITenantMembershipRepository tenantMembershipRepository)
    {
        _currentUserService = currentUserService;
        _currentTenantService = currentTenantService;
        _tenantMembershipRepository = tenantMembershipRepository;
    }

    /// <summary>
    /// Ejecuta la validaciÃ³n de acceso tenant antes de continuar
    /// con el siguiente elemento del pipeline.
    /// </summary>
    /// <param name="request">
    /// Request actual procesada por MediatR.
    /// </param>
    /// <param name="next">
    /// Delegado que representa el siguiente elemento del pipeline.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La respuesta generada por el handler correspondiente.
    /// </returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Se produce cuando no existe un usuario autenticado vÃ¡lido.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Se produce cuando no se proporciona el header <c>X-Tenant-Id</c>.
    /// </exception>
    /// <exception cref="ForbiddenAccessException">
    /// Se produce cuando el usuario no pertenece al tenant activo
    /// o la membresÃ­a se encuentra desactivada.
    /// </exception>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ITenantScopedRequest)
        {
            return await next();
        }

        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId is null)
        {
            throw new UnauthorizedAccessException("Authenticated user context is required.");
        }

        if (_currentTenantService.TenantId is null)
        {
            throw new ArgumentException("The X-Tenant-Id header is required.", "X-Tenant-Id");
        }

        var membership = await _tenantMembershipRepository.GetByUserAndTenantAsync(
            _currentUserService.UserId.Value,
            _currentTenantService.TenantId.Value,
            cancellationToken);

        if (membership is null || !membership.IsActive)
        {
            throw new ForbiddenAccessException("You do not have access to the requested tenant.");
        }

        return await next();
    }
}
