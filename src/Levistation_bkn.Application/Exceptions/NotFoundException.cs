namespace Levistation_bkn.Application.Exceptions;

/// <summary>
/// ExcepciÃ³n lanzada cuando un recurso solicitado
/// no existe o no puede encontrarse.
/// </summary>
public class NotFoundException : Exception
{
    /// <summary>
    /// Inicializa una nueva instancia de la excepciÃ³n
    /// <see cref="NotFoundException"/>.
    /// </summary>
    /// <param name="message">
    /// Mensaje descriptivo del recurso no encontrado.
    /// </param>
    public NotFoundException(string message)
        : base(message)
    {
    }
}
