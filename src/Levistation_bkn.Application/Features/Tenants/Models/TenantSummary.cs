using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Application.Features.Tenants.Models;

/// <summary>
/// Modelo resumido utilizado para exponer informaciÃ³n
/// de tenants asociados a un usuario.
/// </summary>
/// <param name="TenantId">
/// Identificador Ãºnico del tenant.
/// </param>
/// <param name="Name">
/// Nombre visible del tenant.
/// </param>
/// <param name="Slug">
/// Slug identificador del tenant.
/// </param>
/// <param name="Role">
/// Rol del usuario dentro del tenant.
/// </param>
/// <param name="IsActive">
/// Indica si el tenant se encuentra activo.
/// </param>
public record TenantSummary(
    Guid TenantId,
    string Name,
    string Slug,
    TenantRole Role,
    bool IsActive);
