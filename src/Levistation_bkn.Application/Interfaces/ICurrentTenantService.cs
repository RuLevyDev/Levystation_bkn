namespace Levistation_bkn.Application.Interfaces;

/// <summary>
/// Expone el tenant activo resuelto
/// para la request actual.
/// </summary>
/// <remarks>
/// El contexto tenant se obtiene actualmente
/// mediante la cabecera HTTP <c>X-Tenant-Id</c>.
/// </remarks>
public interface ICurrentTenantService
{
    /// <summary>
    /// Identificador del tenant activo asociado
    /// a la request actual.
    /// </summary>
    Guid? TenantId { get; }
}
