using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.Persistence.Repositories;

/// <summary>
/// ImplementaciÃ³n PostgreSQL de <see cref="IProjectRepository"/>
/// utilizando Entity Framework Core.
/// </summary>
/// <remarks>
/// Este repositorio encapsula las operaciones de persistencia
/// relacionadas con la entidad <see cref="Project"/>.
///
/// La implementaciÃ³n utiliza:
/// <list type="bullet">
/// <item>
/// <description>Entity Framework Core</description>
/// </item>
/// <item>
/// <description>LINQ</description>
/// </item>
/// <item>
/// <description>PostgreSQL</description>
/// </item>
/// </list>
///
/// Todas las operaciones son tenant-scoped para garantizar
/// aislamiento multi-tenant.
///
/// La entidad <see cref="Project"/> ademÃ¡s estÃ¡ protegida
/// mediante filtros globales configurados en:
///
/// <see cref="Levistation_bknDbContext"/>
/// </remarks>
internal sealed class PostgresProjectRepository : IProjectRepository
{
    private readonly Levistation_bknDbContext _dbContext;

    /// <summary>
    /// Inicializa una nueva instancia del repositorio de proyectos.
    /// </summary>
    /// <param name="dbContext">
    /// Contexto EF Core principal de la aplicaciÃ³n.
    /// </param>
    public PostgresProjectRepository(Levistation_bknDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Agrega un nuevo proyecto al contexto de persistencia.
    /// </summary>
    /// <param name="project">
    /// Proyecto que serÃ¡ persistido.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La misma entidad agregada al contexto.
    /// </returns>
    /// <remarks>
    /// La persistencia real ocurre al ejecutar:
    ///
    /// <see cref="IUnitOfWork.SaveChangesAsync(CancellationToken)"/>
    /// </remarks>
    public async Task<Project> AddAsync(
        Project project,
        CancellationToken cancellationToken)
    {
        await _dbContext.Projects.AddAsync(project, cancellationToken);

        return project;
    }

    /// <summary>
    /// Obtiene un proyecto especÃ­fico perteneciente
    /// a un tenant determinado.
    /// </summary>
    /// <param name="tenantId">
    /// Identificador del tenant propietario.
    /// </param>
    /// <param name="projectId">
    /// Identificador del proyecto.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El proyecto encontrado o <c>null</c>
    /// si no existe.
    /// </returns>
    public async Task<Project?> GetByIdAsync(
        Guid tenantId,
        Guid projectId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Projects
            .FirstOrDefaultAsync(
                project =>
                    project.TenantId == tenantId &&
                    project.Id == projectId,
                cancellationToken);
    }

    /// <summary>
    /// Obtiene todos los proyectos pertenecientes
    /// a un tenant especÃ­fico.
    /// </summary>
    /// <param name="tenantId">
    /// Identificador del tenant propietario.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Lista ordenada de proyectos del tenant.
    /// </returns>
    /// <remarks>
    /// Los resultados se ordenan por fecha de creaciÃ³n ascendente.
    /// </remarks>
    public async Task<IReadOnlyList<Project>> GetByTenantIdAsync(
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Projects
            .Where(project => project.TenantId == tenantId)
            .OrderBy(project => project.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Marca un proyecto para eliminaciÃ³n
    /// dentro del contexto actual.
    /// </summary>
    /// <param name="project">
    /// Proyecto que serÃ¡ eliminado.
    /// </param>
    /// <remarks>
    /// La eliminaciÃ³n real ocurre al ejecutar:
    ///
    /// <see cref="IUnitOfWork.SaveChangesAsync(CancellationToken)"/>
    /// </remarks>
    public void Remove(Project project)
    {
        _dbContext.Projects.Remove(project);
    }
}
