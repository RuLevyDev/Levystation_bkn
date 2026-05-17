using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Application.Interfaces;

/// <summary>
/// Define el contrato encargado de generar
/// tokens JWT para usuarios autenticados.
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Genera un access token JWT para el usuario especificado.
    /// </summary>
    /// <param name="user">
    /// Usuario autenticado para el que se generarÃ¡ el token.
    /// </param>
    /// <returns>
    /// JWT serializado listo para ser utilizado por el cliente.
    /// </returns>
    string GenerateToken(User user);
}
