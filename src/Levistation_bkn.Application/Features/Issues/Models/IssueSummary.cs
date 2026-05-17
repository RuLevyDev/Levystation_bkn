using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Application.Features.Issues.Models;

/// <summary>
/// Modelo resumido utilizado para exponer informaciÃ³n
/// de incidencias en consultas de lectura.
/// </summary>
/// <param name="IssueId">
/// Identificador Ãºnico de la incidencia.
/// </param>
/// <param name="ProjectId">
/// Identificador del proyecto asociado.
/// </param>
/// <param name="Title">
/// TÃ­tulo descriptivo de la incidencia.
/// </param>
/// <param name="Description">
/// DescripciÃ³n opcional de la incidencia.
/// </param>
/// <param name="Status">
/// Estado actual de la incidencia.
/// </param>
/// <param name="CreatedAt">
/// Fecha UTC de creaciÃ³n de la incidencia.
/// </param>
public record IssueSummary(
    Guid IssueId,
    Guid ProjectId,
    string Title,
    string? Description,
    IssueStatus Status,
    DateTime CreatedAt);
