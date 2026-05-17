using System;

namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Representa un refresh token asociado a un usuario autenticado.
/// </summary>
public class RefreshToken
{
    /// <summary>
    /// Identificador Ãºnico del refresh token.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Identificador del usuario propietario del token.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Valor Ãºnico del refresh token.
    /// </summary>
    public string Token { get; private set; }

    /// <summary>
    /// Fecha UTC en la que el token expira.
    /// </summary>
    public DateTime ExpiresAt { get; private set; }

    /// <summary>
    /// Fecha UTC en la que el token fue creado.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Fecha UTC en la que el token fue revocado.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>
    /// Constructor requerido por Entity Framework Core.
    /// </summary>
    private RefreshToken()
    {
        Token = default!;
    }

    /// <summary>
    /// Crea un nuevo refresh token para un usuario.
    /// </summary>
    /// <param name="userId">Identificador del usuario propietario.</param>
    /// <param name="token">Valor Ãºnico del refresh token.</param>
    /// <param name="expireMinutes">Cantidad de minutos antes de expirar.</param>
    /// <exception cref="ArgumentNullException">
    /// Se produce cuando <paramref name="token"/> es <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Se produce cuando <paramref name="expireMinutes"/> es menor o igual a cero.
    /// </exception>
    public RefreshToken(Guid userId, string token, int expireMinutes)
    {
        if (expireMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expireMinutes), "Expire minutes must be greater than zero.");
        }

        Id = Guid.NewGuid();
        UserId = userId;
        Token = token ?? throw new ArgumentNullException(nameof(token));
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = CreatedAt.AddMinutes(expireMinutes);
    }

    /// <summary>
    /// Indica si el refresh token ya expirÃ³.
    /// </summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    /// <summary>
    /// Indica si el refresh token fue revocado.
    /// </summary>
    public bool IsRevoked => RevokedAt.HasValue;

    /// <summary>
    /// Indica si el refresh token sigue activo y puede utilizarse.
    /// </summary>
    public bool IsActive => !IsExpired && !IsRevoked;

    /// <summary>
    /// Revoca el refresh token y registra la fecha UTC de revocaciÃ³n.
    /// </summary>
    public void Revoke()
    {
        RevokedAt = DateTime.UtcNow;
    }
}
