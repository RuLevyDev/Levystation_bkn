using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;
using Levistation_bkn.Domain.Entities;

namespace Levistation_bkn.Application.Features.Issues.Commands;

/// <summary>
/// Comando encargado de actualizar una incidencia
/// dentro del proyecto y tenant activos.
/// </summary>
/// <param name="ProjectId">
/// Identificador del proyecto asociado a la incidencia.
/// </param>
/// <param name="IssueId">
/// Identificador de la incidencia a actualizar.
/// </param>
/// <param name="Title">
/// Nuevo tÃ­tulo de la incidencia.
/// </param>
/// <param name="Description">
/// Nueva descripciÃ³n opcional de la incidencia.
/// </param>
/// <param name="Status">
/// Nuevo estado asignado a la incidencia.
/// </param>
public record UpdateIssueCommand(
    Guid ProjectId,
    Guid IssueId,
    string Title,
    string? Description,
    IssueStatus Status
) : IRequest, ITenantScopedRequest;
