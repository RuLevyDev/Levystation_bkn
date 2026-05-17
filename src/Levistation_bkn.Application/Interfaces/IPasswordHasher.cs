namespace Levistation_bkn.Application.Interfaces;

/// <summary>
/// Define el contrato encargado de generar
/// y verificar hashes seguros de contraseÃ±as.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Genera un hash seguro a partir de una contraseÃ±a en texto plano.
    /// </summary>
    /// <param name="password">
    /// ContraseÃ±a en texto plano.
    /// </param>
    /// <returns>
    /// Hash seguro de la contraseÃ±a proporcionada.
    /// </returns>
    string Hash(string password);

    /// <summary>
    /// Verifica si una contraseÃ±a coincide
    /// con un hash previamente generado.
    /// </summary>
    /// <param name="password">
    /// ContraseÃ±a en texto plano proporcionada para validaciÃ³n.
    /// </param>
    /// <param name="passwordHash">
    /// Hash almacenado contra el que se verificarÃ¡ la contraseÃ±a.
    /// </param>
    /// <returns>
    /// <c>true</c> si la contraseÃ±a coincide con el hash;
    /// de lo contrario, <c>false</c>.
    /// </returns>
    bool Verify(string password, string passwordHash);
}
