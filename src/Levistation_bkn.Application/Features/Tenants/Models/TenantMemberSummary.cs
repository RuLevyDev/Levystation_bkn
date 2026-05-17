using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Application.Features.Tenants.Models;

/// <summary>
/// Modelo resumido utilizado para exponer informaciÃ³n
/// de miembros pertenecientes a un tenant.
/// </summary>
/// <param name="UserId">
/// Identificador Ãºnico del usuario.
/// </param>
/// <param name="Name">
/// Nombre visible del usuario.
/// </param>
/// <param name="Email">
/// Correo electrÃ³nico del usuario.
/// </param>
/// <param name="Role">
/// Rol del usuario dentro del tenant.
/// </param>
/// <param name="IsActive">
/// Indica si la membresÃ­a del usuario se encuentra activa.
/// </param>
/// <param name="JoinedAt">
/// Fecha UTC en la que el usuario se uniÃ³ al tenant.
/// </param>
public record TenantMemberSummary(
    Guid UserId,
    string Name,
    string Email,
    TenantRole Role,
    bool IsActive,
    DateTime JoinedAt);
