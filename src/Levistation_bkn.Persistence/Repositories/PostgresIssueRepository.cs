using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.Persistence.Repositories;

/// <summary>
/// ImplementaciÃ³n PostgreSQL de <see cref="IIssueRepository"/>
/// utilizando Entity Framework Core.
/// </summary>
/// <remarks>
/// Este repositorio encapsula el acceso a persistencia
/// de la entidad <see cref="Issue"/>.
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
/// Todas las operaciones estÃ¡n contextualizadas por tenant
/// para garantizar aislamiento multi-tenant.
///
/// La entidad <see cref="Issue"/> ademÃ¡s estÃ¡ protegida
/// mediante filtros globales tenant-scoped definidos en:
///
/// <see cref="Levistation_bknDbContext"/>
/// </remarks>
internal sealed class PostgresIssueRepository : IIssueRepository
{
    private readonly Levistation_bknDbContext _dbContext;

    /// <summary>
    /// Inicializa una nueva instancia del repositorio de incidencias.
    /// </summary>
    /// <param name="dbContext">
    /// Contexto EF Core principal de la aplicaciÃ³n.
    /// </param>
    public PostgresIssueRepository(Levistation_bknDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Agrega una nueva incidencia al contexto de persistencia.
    /// </summary>
    /// <param name="issue">
    /// Incidencia a persistir.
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
    public async Task<Issue> AddAsync(
        Issue issue,
        CancellationToken cancellationToken)
    {
        await _dbContext.Issues.AddAsync(issue, cancellationToken);

        return issue;
    }

    /// <summary>
    /// Obtiene una incidencia especÃ­fica perteneciente
    /// a un proyecto y tenant determinados.
    /// </summary>
    /// <param name="tenantId">
    /// Identificador del tenant propietario.
    /// </param>
    /// <param name="projectId">
    /// Identificador del proyecto asociado.
    /// </param>
    /// <param name="issueId">
    /// Identificador de la incidencia.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La incidencia encontrada o <c>null</c>
    /// si no existe.
    /// </returns>
    public async Task<Issue?> GetByIdAsync(
        Guid tenantId,
        Guid projectId,
        Guid issueId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Issues
            .FirstOrDefaultAsync(
                issue =>
                    issue.TenantId == tenantId &&
                    issue.ProjectId == projectId &&
                    issue.Id == issueId,
                cancellationToken);
    }

    /// <summary>
    /// Obtiene todas las incidencias asociadas
    /// a un proyecto dentro de un tenant.
    /// </summary>
    /// <param name="tenantId">
    /// Identificador del tenant propietario.
    /// </param>
    /// <param name="projectId">
    /// Identificador del proyecto asociado.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Lista ordenada de incidencias pertenecientes al proyecto.
    /// </returns>
    /// <remarks>
    /// Los resultados se ordenan por fecha de creaciÃ³n ascendente.
    /// </remarks>
    public async Task<IReadOnlyList<Issue>> GetByProjectIdAsync(
        Guid tenantId,
        Guid projectId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Issues
            .Where(issue =>
                issue.TenantId == tenantId &&
                issue.ProjectId == projectId)
            .OrderBy(issue => issue.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Marca una incidencia para eliminaciÃ³n
    /// dentro del contexto actual.
    /// </summary>
    /// <param name="issue">
    /// Incidencia que serÃ¡ eliminada.
    /// </param>
    /// <remarks>
    /// La eliminaciÃ³n real ocurre al ejecutar:
    ///
    /// <see cref="IUnitOfWork.SaveChangesAsync(CancellationToken)"/>
    /// </remarks>
    public void Remove(Issue issue)
    {
        _dbContext.Issues.Remove(issue);
    }
}
