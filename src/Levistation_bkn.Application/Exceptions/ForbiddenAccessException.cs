namespace Levistation_bkn.Application.Exceptions;

/// <summary>
/// ExcepciÃ³n lanzada cuando un usuario autenticado
/// no tiene permisos suficientes para acceder
/// a un recurso o ejecutar una operaciÃ³n.
/// </summary>
public class ForbiddenAccessException : Exception
{
    /// <summary>
    /// Inicializa una nueva instancia de la excepciÃ³n
    /// <see cref="ForbiddenAccessException"/>.
    /// </summary>
    /// <param name="message">
    /// Mensaje descriptivo del error de autorizaciÃ³n.
    /// </param>
    public ForbiddenAccessException(string message)
        : base(message)
    {
    }
}
