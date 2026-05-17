using MediatR;

namespace Levistation_bkn.Application.Features.Users.Commands;

/// <summary>
/// Comando encargado de autenticar un usuario
/// mediante correo electrÃ³nico y contraseÃ±a.
/// </summary>
/// <param name="Email">
/// Correo electrÃ³nico del usuario.
/// </param>
/// <param name="Password">
/// ContraseÃ±a en texto plano proporcionada por el usuario.
/// </param>
public record AuthenticateUserCommand(
    string Email,
    string Password
) : IRequest<AuthenticationResult>;
