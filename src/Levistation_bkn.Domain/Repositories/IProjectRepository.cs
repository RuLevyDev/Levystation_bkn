using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Domain.Repositories;

/// <summary>
/// Define las operaciones de persistencia para proyectos.
/// </summary>
public interface IProjectRepository
{
    /// <summary>
    /// Persiste un nuevo proyecto.
    /// </summary>
    /// <param name="project">Proyecto a persistir.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El proyecto persistido.
    /// </returns>
    Task<Project> AddAsync(Project project, CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un proyecto por su identificador dentro de un tenant concreto.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant.</param>
    /// <param name="projectId">Identificador del proyecto.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El proyecto encontrado o <see langword="null"/> si no existe.
    /// </returns>
    Task<Project?> GetByIdAsync(
        Guid tenantId,
        Guid projectId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene todos los proyectos asociados a un tenant.
    /// </summary>
    /// <param name="tenantId">Identificador del tenant.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de proyectos asociados al tenant.
    /// </returns>
    Task<IReadOnlyList<Project>> GetByTenantIdAsync(
        Guid tenantId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Marca un proyecto para su eliminaciÃ³n.
    /// </summary>
    /// <param name="project">Proyecto a eliminar.</param>
    void Remove(Project project);
}
