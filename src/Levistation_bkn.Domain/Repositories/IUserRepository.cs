using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Domain.Repositories;

/// <summary>
/// Define las operaciones de persistencia para usuarios.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Persiste un nuevo usuario.
    /// </summary>
    /// <param name="user">Usuario a persistir.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El usuario persistido.
    /// </returns>
    Task<User> AddAsync(
        User user,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un usuario por su identificador Ãºnico.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El usuario encontrado o <see langword="null"/> si no existe.
    /// </returns>
    Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una colecciÃ³n de usuarios a partir de sus identificadores.
    /// </summary>
    /// <param name="ids">
    /// ColecciÃ³n de identificadores de usuarios.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de usuarios encontrados.
    /// </returns>
    Task<IReadOnlyList<User>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un usuario a partir de su correo electrÃ³nico.
    /// </summary>
    /// <param name="email">Correo electrÃ³nico del usuario.</param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// El usuario encontrado o <see langword="null"/> si no existe.
    /// </returns>
    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken);
}
