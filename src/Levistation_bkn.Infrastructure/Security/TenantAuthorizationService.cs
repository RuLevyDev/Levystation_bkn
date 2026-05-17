using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Infrastructure.Security;

/// <summary>
/// Servicio encargado de validar la autorizaciÃ³n contextual
/// de un usuario dentro del tenant activo.
/// </summary>
/// <remarks>
/// Esta implementaciÃ³n comprueba que el usuario autenticado:
/// <list type="bullet">
/// <item>
/// <description>existe en el contexto actual</description>
/// </item>
/// <item>
/// <description>opera sobre un tenant activo en la request</description>
/// </item>
/// <item>
/// <description>tiene una membresÃ­a activa en ese tenant</description>
/// </item>
/// <item>
/// <description>posee al menos el rol requerido para la operaciÃ³n</description>
/// </item>
/// </list>
///
/// La autorizaciÃ³n es contextual porque el rol del usuario
/// depende del tenant sobre el que opera, no solo de su rol global.
///
/// Esta implementaciÃ³n pertenece a Infrastructure porque coordina
/// servicios tÃ©cnicos de contexto actual y repositorios concretos
/// registrados en el contenedor de dependencias.
/// </remarks>
public sealed class TenantAuthorizationService : ITenantAuthorizationService
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ICurrentTenantService _currentTenantService;
    private readonly ITenantMembershipRepository _tenantMembershipRepository;

    /// <summary>
    /// Inicializa una nueva instancia del servicio
    /// de autorizaciÃ³n contextual por tenant.
    /// </summary>
    /// <param name="currentUserService">
    /// Servicio utilizado para resolver el usuario autenticado actual.
    /// </param>
    /// <param name="currentTenantService">
    /// Servicio utilizado para resolver el tenant activo de la request.
    /// </param>
    /// <param name="tenantMembershipRepository">
    /// Repositorio utilizado para consultar la membresÃ­a del usuario en el tenant.
    /// </param>
    public TenantAuthorizationService(
        ICurrentUserService currentUserService,
        ICurrentTenantService currentTenantService,
        ITenantMembershipRepository tenantMembershipRepository)
    {
        _currentUserService = currentUserService;
        _currentTenantService = currentTenantService;
        _tenantMembershipRepository = tenantMembershipRepository;
    }

    /// <summary>
    /// Garantiza que el usuario autenticado tenga al menos
    /// el rol requerido dentro del tenant activo.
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
    /// Se produce cuando no existe usuario autenticado en el contexto actual.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Se produce cuando no se proporcionÃ³ un tenant activo vÃ¡lido.
    /// </exception>
    /// <exception cref="ForbiddenAccessException">
    /// Se produce cuando el usuario no pertenece al tenant,
    /// su membresÃ­a estÃ¡ inactiva o su rol es insuficiente.
    /// </exception>
    public async Task EnsureMinimumRoleAsync(
        TenantRole requiredRole,
        CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is null)
        {
            throw new UnauthorizedAccessException(
                "Authenticated user context is required.");
        }

        if (_currentTenantService.TenantId is null)
        {
            throw new ArgumentException(
                "The X-Tenant-Id header is required.",
                "X-Tenant-Id");
        }

        var membership = await _tenantMembershipRepository.GetByUserAndTenantAsync(
            _currentUserService.UserId.Value,
            _currentTenantService.TenantId.Value,
            cancellationToken);

        if (membership is null || !membership.IsActive)
        {
            throw new ForbiddenAccessException(
                "You do not have access to the requested tenant.");
        }

        if (GetLevel(membership.Role) < GetLevel(requiredRole))
        {
            throw new ForbiddenAccessException(
                "You do not have the required tenant role for this action.");
        }
    }

    /// <summary>
    /// Obtiene el nivel jerÃ¡rquico asociado a un rol de tenant.
    /// </summary>
    /// <param name="role">
    /// Rol tenant a evaluar.
    /// </param>
    /// <returns>
    /// Nivel numÃ©rico del rol. Un valor mayor implica mÃ¡s permisos.
    /// </returns>
    private static int GetLevel(TenantRole role)
    {
        return role switch
        {
            TenantRole.Owner => 3,
            TenantRole.Admin => 2,
            TenantRole.Member => 1,
            _ => 0
        };
    }
}
