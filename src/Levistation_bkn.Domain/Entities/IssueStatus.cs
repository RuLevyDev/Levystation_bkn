namespace Levistation_bkn.Domain.Entities;

/// <summary>
/// Define los estados posibles de una incidencia dentro de un proyecto.
/// </summary>
public enum IssueStatus
{
    /// <summary>
    /// La incidencia fue creada y aÃºn no comenzÃ³ su resoluciÃ³n.
    /// </summary>
    Open = 1,

    /// <summary>
    /// La incidencia se encuentra actualmente en progreso.
    /// </summary>
    InProgress = 2,

    /// <summary>
    /// La incidencia fue completada o resuelta.
    /// </summary>
    Closed = 3
}
