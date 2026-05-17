using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.Persistence.Repositories;

/// <summary>
/// ImplementaciÃ³n PostgreSQL de <see cref="IUserRepository"/>
/// utilizando Entity Framework Core.
/// </summary>
/// <remarks>
/// Este repositorio encapsula las operaciones de persistencia
/// relacionadas con la entidad <see cref="User"/>.
///
/// Los usuarios representan identidades globales dentro
/// de la plataforma SaaS.
///
/// A diferencia de:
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
/// los usuarios NO son tenant-scoped.
///
/// Un mismo usuario puede pertenecer
/// a mÃºltiples tenants mediante:
///
/// <see cref="TenantMembership"/>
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
/// </remarks>
internal sealed class PostgresUserRepository : IUserRepository
{
    private readonly Levistation_bknDbContext _dbContext;

    /// <summary>
    /// Inicializa una nueva instancia del repositorio de usuarios.
    /// </summary>
    /// <param name="dbContext">
    /// Contexto EF Core principal de la aplicaciÃ³n.
    /// </param>
    public PostgresUserRepository(Levistation_bknDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Agrega un nuevo usuario al contexto de persistencia.
    /// </summary>
    /// <param name="user">
    /// Usuario que serÃ¡ persistido.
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
    public async Task<User> AddAsync(
        User user,
        CancellationToken cancellationToken)
    {
        await _dbContext.Users.AddAsync(
            user,
            cancellationToken);

        return user;
    }

    /// <summary>
    /// Obtiene un usuario a partir de su email.
    /// </summary>
    /// <param name="email">
    /// DirecciÃ³n de correo electrÃ³nico del usuario.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El usuario encontrado o <c>null</c>
    /// si no existe.
    /// </returns>
    /// <remarks>
    /// Este mÃ©todo es utilizado principalmente durante:
    ///
    /// <list type="bullet">
    /// <item>
    /// <description>autenticaciÃ³n</description>
    /// </item>
    /// <item>
    /// <description>registro de usuarios</description>
    /// </item>
    /// <item>
    /// <description>validaciÃ³n de unicidad</description>
    /// </item>
    /// </list>
    /// </remarks>
    public Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .FirstOrDefaultAsync(
                user => user.Email == email,
                cancellationToken);
    }

    /// <summary>
    /// Obtiene un usuario por su identificador Ãºnico.
    /// </summary>
    /// <param name="id">
    /// Identificador del usuario.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El usuario encontrado o <c>null</c>
    /// si no existe.
    /// </returns>
    public async Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.FindAsync(
            [id],
            cancellationToken);

        return user;
    }

    /// <summary>
    /// Obtiene mÃºltiples usuarios
    /// a partir de sus identificadores.
    /// </summary>
    /// <param name="ids">
    /// Identificadores de usuarios a consultar.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de usuarios encontrados.
    /// </returns>
    /// <remarks>
    /// Si la colecciÃ³n estÃ¡ vacÃ­a,
    /// se devuelve una lista vacÃ­a
    /// sin consultar la base de datos.
    /// </remarks>
    public async Task<IReadOnlyList<User>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await _dbContext.Users
            .Where(user => ids.Contains(user.Id))
            .ToListAsync(cancellationToken);
    }
}
