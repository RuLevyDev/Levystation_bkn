using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Abstractions.Execution;

namespace Levistation_bkn.Infrastructure.Security;

/// <summary>
/// ImplementaciÃ³n del contexto de ejecuciÃ³n tenant
/// compartido entre Infrastructure y Persistence.
/// </summary>
/// <remarks>
/// Este servicio actÃºa como adaptador entre:
///
/// <list type="bullet">
/// <item>
/// <description>
/// el contexto tenant expuesto por Application
/// </description>
/// </item>
/// <item>
/// <description>
/// las capas tÃ©cnicas que necesitan conocer
/// el tenant activo durante la ejecuciÃ³n
/// </description>
/// </item>
/// </list>
///
/// Su objetivo principal es evitar que:
///
/// <list type="bullet">
/// <item>
/// <description>Persistence dependa de Application</description>
/// </item>
/// <item>
/// <description>Domain conozca detalles tÃ©cnicos de ejecuciÃ³n</description>
/// </item>
/// </list>
///
/// La abstracciÃ³n compartida vive en:
///
/// <c>Levistation_bkn.Abstractions</c>
///
/// permitiendo mantener las dependencias limpias:
///
/// <code>
/// Persistence -> Abstractions
/// Infrastructure -> Application + Abstractions
/// </code>
/// </remarks>
internal sealed class CurrentTenantExecutionContext
    : ITenantExecutionContext
{
    private readonly ICurrentTenantService _currentTenantService;

    /// <summary>
    /// Inicializa una nueva instancia del contexto
    /// de ejecuciÃ³n tenant actual.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio utilizado para resolver el tenant activo
    /// de la request actual.
    /// </param>
    public CurrentTenantExecutionContext(
        ICurrentTenantService currentTenantService)
    {
        _currentTenantService = currentTenantService;
    }

    /// <summary>
    /// Identificador del tenant activo
    /// asociado a la ejecuciÃ³n actual.
    /// </summary>
    /// <remarks>
    /// Este valor normalmente se resuelve desde:
    ///
    /// <c>X-Tenant-Id</c>
    ///
    /// dentro del contexto HTTP actual.
    /// </remarks>
    public Guid? TenantId => _currentTenantService.TenantId;
}
