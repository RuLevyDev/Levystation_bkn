using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Levistation_bkn.Application.Interfaces;

namespace Levistation_bkn.Infrastructure.Security;

/// <summary>
/// ImplementaciÃ³n de <see cref="ICurrentUserService"/>
/// basada en el contexto HTTP actual.
/// </summary>
/// <remarks>
/// Este servicio resuelve la identidad del usuario autenticado
/// a partir de los claims presentes en el principal HTTP.
///
/// Pertenece a Infrastructure porque depende de:
/// <list type="bullet">
/// <item>
/// <description><see cref="IHttpContextAccessor"/></description>
/// </item>
/// <item>
/// <description>claims del pipeline de autenticaciÃ³n ASP.NET Core</description>
/// </item>
/// </list>
///
/// Application solo conoce el contrato:
/// <see cref="ICurrentUserService"/>.
/// </remarks>
internal sealed class HttpCurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Inicializa una nueva instancia del servicio
    /// de resoluciÃ³n del usuario actual.
    /// </summary>
    /// <param name="httpContextAccessor">
    /// Acceso al contexto HTTP actual.
    /// </param>
    public HttpCurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Indica si la request actual contiene
    /// un usuario autenticado vÃ¡lido.
    /// </summary>
    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

    /// <summary>
    /// Identificador del usuario autenticado actual.
    /// </summary>
    /// <remarks>
    /// El identificador se intenta resolver primero desde el claim estÃ¡ndar JWT:
    /// <c>sub</c>.
    ///
    /// Si no existe, se usa como fallback:
    /// <see cref="ClaimTypes.NameIdentifier"/>.
    ///
    /// Si ningÃºn claim contiene un <see cref="Guid"/> vÃ¡lido,
    /// el valor serÃ¡ <see langword="null"/>.
    /// </remarks>
    public Guid? UserId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(value, out var userId) ? userId : null;
        }
    }
}
