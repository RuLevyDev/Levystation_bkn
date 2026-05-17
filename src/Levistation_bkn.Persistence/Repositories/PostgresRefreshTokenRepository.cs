using Microsoft.EntityFrameworkCore;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Persistence.Contexts;

namespace Levistation_bkn.Persistence.Repositories;

/// <summary>
/// ImplementaciÃ³n PostgreSQL de <see cref="IRefreshTokenRepository"/>
/// utilizando Entity Framework Core.
/// </summary>
/// <remarks>
/// Este repositorio encapsula las operaciones de persistencia
/// relacionadas con la entidad <see cref="RefreshToken"/>.
///
/// Los refresh tokens forman parte del flujo de autenticaciÃ³n
/// y permiten:
///
/// <list type="bullet">
/// <item>
/// <description>renovar access tokens expirados</description>
/// </item>
/// <item>
/// <description>mantener sesiones persistentes</description>
/// </item>
/// <item>
/// <description>revocar sesiones comprometidas</description>
/// </item>
/// </list>
///
/// La implementaciÃ³n utiliza:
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
/// A diferencia de entidades tenant-scoped,
/// los refresh tokens estÃ¡n asociados globalmente
/// al usuario autenticado.
/// </remarks>
internal sealed class PostgresRefreshTokenRepository
    : IRefreshTokenRepository
{
    private readonly Levistation_bknDbContext _dbContext;

    /// <summary>
    /// Inicializa una nueva instancia del repositorio
    /// de refresh tokens.
    /// </summary>
    /// <param name="dbContext">
    /// Contexto EF Core principal de la aplicaciÃ³n.
    /// </param>
    public PostgresRefreshTokenRepository(
        Levistation_bknDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Agrega un nuevo refresh token
    /// al contexto de persistencia.
    /// </summary>
    /// <param name="refreshToken">
    /// Refresh token que serÃ¡ persistido.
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
    public async Task<RefreshToken> AddAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        await _dbContext.RefreshTokens.AddAsync(
            refreshToken,
            cancellationToken);

        return refreshToken;
    }

    /// <summary>
    /// Obtiene un refresh token especÃ­fico
    /// a partir de su valor serializado.
    /// </summary>
    /// <param name="token">
    /// Valor Ãºnico del refresh token.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El refresh token encontrado o <c>null</c>
    /// si no existe.
    /// </returns>
    public Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken)
    {
        return _dbContext.RefreshTokens
            .FirstOrDefaultAsync(
                rt => rt.Token == token,
                cancellationToken);
    }

    /// <summary>
    /// Marca un refresh token como modificado
    /// dentro del contexto actual.
    /// </summary>
    /// <param name="refreshToken">
    /// Refresh token que serÃ¡ actualizado.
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
    /// Este mÃ©todo se utiliza principalmente para:
    ///
    /// <list type="bullet">
    /// <item>
    /// <description>revocar refresh tokens</description>
    /// </item>
    /// <item>
    /// <description>rotaciÃ³n de sesiones</description>
    /// </item>
    /// </list>
    /// </remarks>
    public Task UpdateAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        _dbContext.RefreshTokens.Update(refreshToken);

        return Task.CompletedTask;
    }
}
