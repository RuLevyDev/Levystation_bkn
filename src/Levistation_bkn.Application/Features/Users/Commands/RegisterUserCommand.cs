using MediatR;

namespace Levistation_bkn.Application.Features.Users.Commands;

/// <summary>
/// Comando encargado de registrar un nuevo usuario
/// y crear opcionalmente un tenant inicial.
/// </summary>
/// <param name="Name">
/// Nombre visible del usuario.
/// </param>
/// <param name="Email">
/// Correo electrÃ³nico Ãºnico utilizado para el registro.
/// </param>
/// <param name="Password">
/// ContraseÃ±a en texto plano proporcionada por el usuario.
/// </param>
/// <param name="TenantName">
/// Nombre opcional del tenant inicial que serÃ¡ creado
/// durante el proceso de registro.
/// </param>
public record RegisterUserCommand(
    string Name,
    string Email,
    string Password,
    string? TenantName = null
) : IRequest<RegisterUserResult>;
