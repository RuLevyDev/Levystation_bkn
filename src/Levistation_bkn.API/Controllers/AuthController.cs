using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Levistation_bkn.Application.Features.Users.Commands;

namespace Levistation_bkn.API.Controllers;

/// <summary>
/// Expone endpoints de identidad global para registro, autenticaciÃ³n
/// y renovaciÃ³n de tokens de acceso.
/// </summary>
[Produces("application/json")]
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Registra un usuario global y ejecuta onboarding inicial tenant-scoped.
    /// </summary>
    /// <remarks>
    /// El flujo actual crea:
    /// <list type="bullet">
    /// <item><description><c>User</c> global</description></item>
    /// <item><description><c>Tenant</c> inicial</description></item>
    /// <item><description><c>TenantMembership</c> con rol <c>Owner</c></description></item>
    /// </list>
    /// </remarks>
    /// <param name="command">Datos de registro recibidos por HTTP.</param>
    /// <param name="cancellationToken">Token de cancelaciÃ³n del request.</param>
    /// <returns>Resultado del registro con informaciÃ³n de identidad y tenants disponibles.</returns>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Autentica credenciales de usuario y devuelve tokens de sesiÃ³n.
    /// </summary>
    /// <param name="command">Credenciales de acceso.</param>
    /// <param name="cancellationToken">Token de cancelaciÃ³n del request.</param>
    /// <returns>Access token, refresh token y contexto funcional inicial.</returns>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthenticateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Renueva la sesiÃ³n a partir de un refresh token vÃ¡lido.
    /// </summary>
    /// <param name="command">Comando con el refresh token.</param>
    /// <param name="cancellationToken">Token de cancelaciÃ³n del request.</param>
    /// <returns>Nuevos tokens de sesiÃ³n y contexto actualizado.</returns>
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }
}

