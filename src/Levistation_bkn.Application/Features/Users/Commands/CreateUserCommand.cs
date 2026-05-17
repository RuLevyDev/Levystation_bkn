using MediatR;
using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Application.Features.Users.Commands;

/// <summary>
/// Comando encargado de crear un nuevo usuario
/// dentro del sistema.
/// </summary>
/// <param name="Name">
/// Nombre visible del usuario.
/// </param>
/// <param name="Email">
/// Correo electrÃ³nico Ãºnico del usuario.
/// </param>
/// <param name="Password">
/// ContraseÃ±a en texto plano proporcionada para el registro.
/// </param>
/// <param name="Role">
/// Rol global asignado al usuario.
/// </param>
public record CreateUserCommand(
    string Name,
    string Email,
    string Password,
    UserRole Role = UserRole.User
) : IRequest<Guid>;
