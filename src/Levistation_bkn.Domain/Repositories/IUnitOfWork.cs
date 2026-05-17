namespace Levistation_bkn.Domain.Repositories;

/// <summary>
/// Define una frontera transaccional para coordinar la persistencia de cambios.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Persiste de forma atÃ³mica los cambios pendientes en el contexto actual.
    /// </summary>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
