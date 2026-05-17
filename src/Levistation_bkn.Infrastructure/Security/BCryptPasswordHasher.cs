using Levistation_bkn.Application.Interfaces;

namespace Levistation_bkn.Infrastructure.Security;

/// <summary>
/// ImplementaciÃ³n de <see cref="IPasswordHasher"/>
/// utilizando BCrypt para hashing seguro de contraseÃ±as.
/// </summary>
/// <remarks>
/// BCrypt genera hashes con salt incorporado,
/// lo que ayuda a proteger contra:
/// <list type="bullet">
/// <item>
/// <description>rainbow tables</description>
/// </item>
/// <item>
/// <description>ataques de diccionario</description>
/// </item>
/// <item>
/// <description>fuerza bruta acelerada</description>
/// </item>
/// </list>
///
/// Esta implementaciÃ³n pertenece a Infrastructure
/// porque depende de una librerÃ­a tÃ©cnica concreta:
///
/// <c>BCrypt.Net</c>.
///
/// Application solo conoce el contrato:
///
/// <see cref="IPasswordHasher"/>
/// </remarks>
public class BCryptPasswordHasher : IPasswordHasher
{
    /// <summary>
    /// Genera un hash seguro para la contraseÃ±a especificada.
    /// </summary>
    /// <param name="password">
    /// ContraseÃ±a en texto plano.
    /// </param>
    /// <returns>
    /// Hash BCrypt serializado listo para persistencia.
    /// </returns>
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    /// <summary>
    /// Verifica si una contraseÃ±a coincide
    /// con un hash BCrypt previamente generado.
    /// </summary>
    /// <param name="password">
    /// ContraseÃ±a en texto plano proporcionada para validaciÃ³n.
    /// </param>
    /// <param name="passwordHash">
    /// Hash BCrypt almacenado.
    /// </param>
    /// <returns>
    /// <c>true</c> si la contraseÃ±a coincide con el hash;
    /// en caso contrario, <c>false</c>.
    /// </returns>
    public bool Verify(string password, string passwordHash)
    {
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
