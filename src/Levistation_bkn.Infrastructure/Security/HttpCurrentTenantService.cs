using Microsoft.AspNetCore.Http;
using Levistation_bkn.Application.Interfaces;

namespace Levistation_bkn.Infrastructure.Security;

/// <summary>
/// ImplementaciÃ³n de <see cref="ICurrentTenantService"/>
/// basada en el contexto HTTP actual.
/// </summary>
/// <remarks>
/// Este servicio resuelve el tenant activo
/// desde la cabecera HTTP:
///
/// <c>X-Tenant-Id</c>
///
/// permitiendo que la aplicaciÃ³n trabaje
/// en contexto multi-tenant por request.
///
/// El tenant activo NO se almacena dentro del JWT,
/// ya que un usuario puede pertenecer a mÃºltiples tenants.
///
/// El JWT representa identidad.
/// El header representa contexto operativo.
///
/// Ejemplo:
///
/// <code>
/// GET /api/projects
/// Authorization: Bearer &lt;token&gt;
/// X-Tenant-Id: 5e9d7e7c-6b5f-4d6c-9f2a-9df5b0ff9e23
/// </code>
///
/// Esta implementaciÃ³n pertenece a Infrastructure
/// porque depende de:
///
/// <list type="bullet">
/// <item>
/// <description>IHttpContextAccessor</description>
/// </item>
/// <item>
/// <description>ASP.NET Core HTTP pipeline</description>
/// </item>
/// </list>
///
/// Application solo conoce el contrato:
///
/// <see cref="ICurrentTenantService"/>
/// </remarks>
internal sealed class HttpCurrentTenantService
    : ICurrentTenantService
{
    /// <summary>
    /// Nombre de la cabecera HTTP utilizada
    /// para resolver el tenant activo.
    /// </summary>
    public const string TenantHeaderName = "X-Tenant-Id";

    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Inicializa una nueva instancia del servicio
    /// de resoluciÃ³n de tenant actual.
    /// </summary>
    /// <param name="httpContextAccessor">
    /// Acceso al contexto HTTP actual.
    /// </param>
    public HttpCurrentTenantService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Identificador del tenant activo
    /// asociado a la request actual.
    /// </summary>
    /// <remarks>
    /// Si la cabecera:
    ///
    /// <c>X-Tenant-Id</c>
    ///
    /// no existe o no contiene un Guid vÃ¡lido,
    /// el valor serÃ¡ <c>null</c>.
    /// </remarks>
    public Guid? TenantId
    {
        get
        {
            var value = _httpContextAccessor
                .HttpContext?
                .Request
                .Headers[TenantHeaderName]
                .FirstOrDefault();

            return Guid.TryParse(value, out var tenantId)
                ? tenantId
                : null;
        }
    }
}
