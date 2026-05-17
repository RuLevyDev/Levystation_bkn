namespace Levistation_bkn.Application.Features.Projects.Models;

/// <summary>
/// Modelo resumido utilizado para exponer informaciÃ³n
/// de proyectos en consultas de lectura.
/// </summary>
/// <param name="ProjectId">
/// Identificador Ãºnico del proyecto.
/// </param>
/// <param name="Name">
/// Nombre del proyecto.
/// </param>
/// <param name="Description">
/// DescripciÃ³n opcional del proyecto.
/// </param>
/// <param name="CreatedAt">
/// Fecha UTC de creaciÃ³n del proyecto.
/// </param>
public record ProjectSummary(
    Guid ProjectId,
    string Name,
    string? Description,
    DateTime CreatedAt);
