using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.Persistence.Repositories;

/// <summary>
/// ImplementaciÃ³n PostgreSQL de <see cref="ITenantMembershipRepository"/>
/// utilizando Entity Framework Core.
/// </summary>
/// <remarks>
/// Este repositorio encapsula las operaciones de persistencia
/// relacionadas con la entidad <see cref="TenantMembership"/>.
///
/// Las memberships representan la relaciÃ³n contextual entre:
///
/// <list type="bullet">
/// <item>
/// <description>usuarios globales</description>
/// </item>
/// <item>
/// <description>tenants u organizaciones</description>
/// </item>
/// </list>
///
/// y son la base del modelo multi-tenant actual.
///
/// A travÃ©s de las memberships se controla:
///
/// <list type="bullet">
/// <item>
/// <description>acceso a tenants</description>
/// </item>
/// <item>
/// <description>roles contextuales</description>
/// </item>
/// <item>
/// <description>autorizaciÃ³n tenant-scoped</description>
/// </item>
/// <item>
/// <description>usuarios activos por organizaciÃ³n</description>
/// </item>
/// </list>
///
/// Esta implementaciÃ³n utiliza:
///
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
/// A diferencia de entidades como:
///
/// <list type="bullet">
/// <item>
/// <description>Project</description>
/// </item>
/// <item>
/// <description>Issue</description>
/// </item>
/// </list>
///
/// las memberships NO utilizan filtros globales tenant-scoped,
/// ya que frecuentemente deben consultarse transversalmente
/// para resolver autorizaciÃ³n y acceso.
/// </remarks>
internal sealed class PostgresTenantMembershipRepository
    : ITenantMembershipRepository
{
    private readonly Levistation_bknDbContext _dbContext;

    /// <summary>
    /// Inicializa una nueva instancia del repositorio
    /// de memberships tenant.
    /// </summary>
    /// <param name="dbContext">
    /// Contexto EF Core principal de la aplicaciÃ³n.
    /// </param>
    public PostgresTenantMembershipRepository(
        Levistation_bknDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Agrega una nueva membership tenant
    /// al contexto de persistencia.
    /// </summary>
    /// <param name="membership">
    /// Membership que serÃ¡ persistida.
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
    public async Task<TenantMembership> AddAsync(
        TenantMembership membership,
        CancellationToken cancellationToken)
    {
        await _dbContext.TenantMemberships.AddAsync(
            membership,
            cancellationToken);

        return membership;
    }

    /// <summary>
    /// Obtiene la membership especÃ­fica
    /// de un usuario dentro de un tenant.
    /// </summary>
    /// <param name="userId">
    /// Identificador del usuario.
    /// </param>
    /// <param name="tenantId">
    /// Identificador del tenant.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// La membership encontrada o <c>null</c>
    /// si no existe.
    /// </returns>
    /// <remarks>
    /// Este mÃ©todo es utilizado frecuentemente por:
    ///
    /// <list type="bullet">
    /// <item>
    /// <description>TenantAccessBehavior</description>
    /// </item>
    /// <item>
    /// <description>TenantAuthorizationService</description>
    /// </item>
    /// </list>
    ///
    /// para validar acceso contextual multi-tenant.
    /// </remarks>
    public Task<TenantMembership?> GetByUserAndTenantAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        return _dbContext.TenantMemberships
            .FirstOrDefaultAsync(
                membership =>
                    membership.UserId == userId &&
                    membership.TenantId == tenantId,
                cancellationToken);
    }

    /// <summary>
    /// Obtiene todas las memberships
    /// asociadas a un usuario especÃ­fico.
    /// </summary>
    /// <param name="userId">
    /// Identificador del usuario.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Lista ordenada de memberships del usuario.
    /// </returns>
    /// <remarks>
    /// Este mÃ©todo permite resolver:
    ///
    /// <list type="bullet">
    /// <item>
    /// <description>tenants accesibles</description>
    /// </item>
    /// <item>
    /// <description>roles contextuales</description>
    /// </item>
    /// <item>
    /// <description>organizaciones activas</description>
    /// </item>
    /// </list>
    /// </remarks>
    public async Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.TenantMemberships
            .Where(membership => membership.UserId == userId)
            .OrderBy(membership => membership.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene todas las memberships
    /// pertenecientes a un tenant especÃ­fico.
    /// </summary>
    /// <param name="tenantId">
    /// Identificador del tenant.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Lista ordenada de memberships del tenant.
    /// </returns>
    /// <remarks>
    /// Este mÃ©todo se utiliza para:
    ///
    /// <list type="bullet">
    /// <item>
    /// <description>listar miembros de la organizaciÃ³n</description>
    /// </item>
    /// <item>
    /// <description>gestiÃ³n administrativa</description>
    /// </item>
    /// <item>
    /// <description>auditorÃ­a y reporting</description>
    /// </item>
    /// </list>
    /// </remarks>
    public async Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.TenantMemberships
            .Where(membership => membership.TenantId == tenantId)
            .OrderBy(membership => membership.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Marca una membership como modificada
    /// dentro del contexto actual.
    /// </summary>
    /// <param name="membership">
    /// Membership que serÃ¡ actualizada.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Una tarea completada inmediatamente.
    /// </returns>
    /// <remarks>
    /// La persistencia real ocurre al ejecutar:
    ///
    /// <see cref="IUnitOfWork.SaveChangesAsync(CancellationToken)"/>
    ///
    /// Este mÃ©todo se utiliza tÃ­picamente para:
    ///
    /// <list type="bullet">
    /// <item>
    /// <description>desactivar memberships</description>
    /// </item>
    /// <item>
    /// <description>cambiar roles tenant</description>
    /// </item>
    /// <item>
    /// <description>gestionar permisos organizacionales</description>
    /// </item>
    /// </list>
    /// </remarks>
    public Task UpdateAsync(
        TenantMembership membership,
        CancellationToken cancellationToken)
    {
        _dbContext.TenantMemberships.Update(membership);

        return Task.CompletedTask;
    }
}
