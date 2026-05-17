using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;

namespace Levistation_bkn.Application.Features.Issues.Commands;

/// <summary>
/// Comando encargado de crear una nueva incidencia
/// dentro del proyecto y tenant activos.
/// </summary>
/// <param name="ProjectId">
/// Identificador del proyecto asociado a la incidencia.
/// </param>
/// <param name="Title">
/// TÃ­tulo descriptivo de la incidencia.
/// </param>
/// <param name="Description">
/// DescripciÃ³n opcional de la incidencia.
/// </param>
public record CreateIssueCommand(
    Guid ProjectId,
    string Title,
    string? Description = null
) : IRequest<Guid>, ITenantScopedRequest;
