namespace Levistation_bkn.Application.Interfaces;

/// <summary>
/// Expone informaciÃ³n del usuario autenticado
/// asociada a la request actual.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Indica si existe un usuario autenticado vÃ¡lido
    /// en el contexto actual.
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Identificador del usuario autenticado actual.
    /// </summary>
    Guid? UserId { get; }
}
