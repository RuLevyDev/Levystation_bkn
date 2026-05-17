using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.Persistence.Repositories;

/// <summary>
/// ImplementaciÃ³n PostgreSQL de <see cref="ITenantRepository"/>
/// utilizando Entity Framework Core.
/// </summary>
/// <remarks>
/// Este repositorio encapsula las operaciones de persistencia
/// relacionadas con la entidad <see cref="Tenant"/>.
///
/// Los tenants representan organizaciones, cuentas o workspaces
/// dentro de la plataforma SaaS multi-tenant.
///
/// Esta implementaciÃ³n utiliza:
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
/// </remarks>
internal sealed class PostgresTenantRepository : ITenantRepository
{
    private readonly Levistation_bknDbContext _dbContext;

    /// <summary>
    /// Inicializa una nueva instancia del repositorio de tenants.
    /// </summary>
    /// <param name="dbContext">
    /// Contexto EF Core principal de la aplicaciÃ³n.
    /// </param>
    public PostgresTenantRepository(Levistation_bknDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Agrega un nuevo tenant al contexto de persistencia.
    /// </summary>
    /// <param name="tenant">
    /// Tenant que serÃ¡ persistido.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La misma entidad agregada al contexto.
    /// </returns>
    /// <remarks>
    /// La persistencia real ocurre al ejecutar
    /// <see cref="IUnitOfWork.SaveChangesAsync(CancellationToken)"/>.
    /// </remarks>
    public async Task<Tenant> AddAsync(
        Tenant tenant,
        CancellationToken cancellationToken)
    {
        await _dbContext.Tenants.AddAsync(tenant, cancellationToken);

        return tenant;
    }

    /// <summary>
    /// Obtiene un tenant por su identificador Ãºnico.
    /// </summary>
    /// <param name="id">
    /// Identificador del tenant.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El tenant encontrado o <c>null</c> si no existe.
    /// </returns>
    public async Task<Tenant?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tenant = await _dbContext.Tenants.FindAsync(
            [id],
            cancellationToken);

        return tenant;
    }

    /// <summary>
    /// Obtiene un tenant por su slug Ãºnico.
    /// </summary>
    /// <param name="slug">
    /// Slug identificador del tenant.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El tenant encontrado o <c>null</c> si no existe.
    /// </returns>
    public Task<Tenant?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken)
    {
        return _dbContext.Tenants.FirstOrDefaultAsync(
            tenant => tenant.Slug == slug,
            cancellationToken);
    }

    /// <summary>
    /// Obtiene una colecciÃ³n de tenants a partir
    /// de sus identificadores.
    /// </summary>
    /// <param name="ids">
    /// Identificadores de tenants a consultar.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de tenants encontrados.
    /// </returns>
    /// <remarks>
    /// Si la colecciÃ³n de identificadores estÃ¡ vacÃ­a,
    /// devuelve una lista vacÃ­a sin consultar la base de datos.
    /// </remarks>
    public async Task<IReadOnlyList<Tenant>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await _dbContext.Tenants
            .Where(tenant => ids.Contains(tenant.Id))
            .ToListAsync(cancellationToken);
    }
}
