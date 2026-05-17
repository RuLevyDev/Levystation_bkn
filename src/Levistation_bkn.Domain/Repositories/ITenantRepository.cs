using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Domain.Repositories;

/// <summary>
/// Define las operaciones de persistencia para tenants.
/// </summary>
public interface ITenantRepository
{
    /// <summary>
    /// Persiste un nuevo tenant.
    /// </summary>
    /// <param name="tenant">Tenant a persistir.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El tenant persistido.
    /// </returns>
    Task<Tenant> AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un tenant por su identificador Ãºnico.
    /// </summary>
    /// <param name="id">Identificador del tenant.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El tenant encontrado o <see langword="null"/> si no existe.
    /// </returns>
    Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un tenant a partir de su slug Ãºnico.
    /// </summary>
    /// <param name="slug">Slug identificador del tenant.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El tenant encontrado o <see langword="null"/> si no existe.
    /// </returns>
    Task<Tenant?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una colecciÃ³n de tenants a partir de sus identificadores.
    /// </summary>
    /// <param name="ids">
    /// ColecciÃ³n de identificadores de tenants.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de tenants encontrados.
    /// </returns>
    Task<IReadOnlyList<Tenant>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);
}
