using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Domain.Repositories;

/// <summary>
/// Define las operaciones de persistencia para incidencias.
/// </summary>
public interface IIssueRepository
{
    /// <summary>
    /// Persiste una nueva incidencia.
    /// </summary>
    /// <param name="issue">Incidencia a persistir.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La incidencia persistida.
    /// </returns>
    Task<Issue> AddAsync(Issue issue, CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una incidencia por su identificador dentro de un proyecto y tenant concretos.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant.</param>
    /// <param name="projectId">Identificador del proyecto.</param>
    /// <param name="issueId">Identificador de la incidencia.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La incidencia encontrada o <see langword="null"/> si no existe.
    /// </returns>
    Task<Issue?> GetByIdAsync(
        Guid tenantId,
        Guid projectId,
        Guid issueId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene todas las incidencias asociadas a un proyecto dentro de un tenant.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant.</param>
    /// <param name="projectId">Identificador del proyecto.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de incidencias asociadas al proyecto.
    /// </returns>
    Task<IReadOnlyList<Issue>> GetByProjectIdAsync(
        Guid tenantId,
        Guid projectId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Marca una incidencia para su eliminaciÃ³n.
    /// </summary>
    /// <param name="issue">Incidencia a eliminar.</param>
    void Remove(Issue issue);
}
