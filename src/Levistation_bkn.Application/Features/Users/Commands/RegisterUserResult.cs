namespace Levistation_bkn.Application.Features.Users.Commands;

/// <summary>
/// Resultado devuelto tras un registro exitoso.
/// </summary>
/// <param name="UserId">
/// Identificador Ãºnico del usuario creado.
/// </param>
/// <param name="TenantId">
/// Identificador Ãºnico del tenant creado durante el registro.
/// </param>
/// <param name="TenantName">
/// Nombre del tenant asociado al usuario.
/// </param>
/// <param name="TenantSlug">
/// Slug identificador del tenant asociado.
/// </param>
public record RegisterUserResult(
    Guid UserId,
    Guid TenantId,
    string TenantName,
    string TenantSlug);
