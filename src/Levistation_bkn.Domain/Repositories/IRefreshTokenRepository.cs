using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Domain.Repositories;

/// <summary>
/// Define las operaciones de persistencia para refresh tokens.
/// </summary>
public interface IRefreshTokenRepository
{
    /// <summary>
    /// Persiste un nuevo refresh token.
    /// </summary>
    /// <param name="refreshToken">Refresh token a persistir.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El refresh token persistido.
    /// </returns>
    Task<RefreshToken> AddAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un refresh token a partir de su valor Ãºnico.
    /// </summary>
    /// <param name="token">Valor Ãºnico del refresh token.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El refresh token encontrado o <see langword="null"/> si no existe.
    /// </returns>
    Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza el estado de un refresh token persistido.
    /// </summary>
    /// <param name="refreshToken">Refresh token a actualizar.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    Task UpdateAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken);
}
