using System;

namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Representa un usuario global autenticable dentro de la plataforma.
/// </summary>
public class User
{
    /// <summary>
    /// Identificador Ãºnico del usuario.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Nombre visible del usuario.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// DirecciÃ³n de correo electrÃ³nico Ãºnica del usuario.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Fecha UTC de creaciÃ³n del usuario.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Hash seguro de la contraseÃ±a del usuario.
    /// </summary>
    public string PasswordHash { get; private set; }

    /// <summary>
    /// Rol global del usuario dentro de la plataforma.
    /// </summary>
    public UserRole Role { get; private set; }

    /// <summary>
    /// Constructor requerido por Entity Framework Core.
    /// </summary>
    private User()
    {
        Name = default!;
        Email = default!;
        PasswordHash = default!;
    }

    /// <summary>
    /// Crea un nuevo usuario global.
    /// </summary>
    /// <param name="name">Nombre visible del usuario.</param>
    /// <param name="email">Correo electrÃ³nico Ãºnico del usuario.</param>
    /// <param name="passwordHash">Hash seguro de la contraseÃ±a.</param>
    /// <param name="role">Rol global inicial del usuario.</param>
    /// <exception cref="ArgumentException">
    /// Se produce cuando <paramref name="name"/>, <paramref name="email"/>
    /// o <paramref name="passwordHash"/> estÃ¡n vacÃ­os.
    /// </exception>
    public User(string name, string email, string passwordHash, UserRole role = UserRole.User)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash cannot be empty");
        }

        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        CreatedAt = DateTime.UtcNow;
        PasswordHash = passwordHash;
        Role = role;
    }

    /// <summary>
    /// Cambia el rol global del usuario.
    /// </summary>
    /// <param name="role">Nuevo rol global asignado.</param>
    public void SetRole(UserRole role)
    {
        Role = role;
    }
}
