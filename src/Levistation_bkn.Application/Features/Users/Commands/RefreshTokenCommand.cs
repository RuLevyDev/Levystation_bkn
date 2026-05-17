using MediatR;

namespace Levistation_bkn.Application.Features.Users.Commands;

/// <summary>
/// Comando encargado de renovar la autenticaciÃ³n
/// utilizando un refresh token vÃ¡lido.
/// </summary>
/// <param name="Token">
/// Refresh token utilizado para generar nuevos tokens de acceso.
/// </param>
public record RefreshTokenCommand(string Token)
    : IRequest<AuthenticationResult>;
