using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.API.Controllers;

/// <summary>
/// Endpoints administrativos globales protegidos por la policy <c>AdminOnly</c>.
/// </summary>
[Produces("application/json")]
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Endpoint de verificaciÃ³n para zona administrativa global.
    /// </summary>
    /// <returns>Mensaje de acceso autorizado para administradores globales.</returns>
    [Authorize(Policy = "AdminOnly")]
    [HttpGet("admin")]
    public IActionResult AdminArea()
    {
        return Ok(new { message = "This endpoint is restricted to administrators." });
    }

    /// <summary>
    /// Crea un usuario global desde un endpoint administrativo.
    /// </summary>
    /// <param name="command">Datos del usuario a crear.</param>
    /// <param name="cancellationToken">Token de cancelaciÃ³n del request.</param>
    /// <returns>Identificador del usuario creado.</returns>
    [Authorize(Policy = "AdminOnly")]
    [HttpPost("admin")]
    public async Task<IActionResult> Create(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return Ok(new { id });
    }
}

