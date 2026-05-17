using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;

namespace Levistation_bkn.Application.Features.Issues.Commands;

/// <summary>
/// Comando encargado de eliminar una incidencia
/// perteneciente al proyecto y tenant activos.
/// </summary>
/// <param name="ProjectId">
/// Identificador del proyecto asociado a la incidencia.
/// </param>
/// <param name="IssueId">
/// Identificador de la incidencia a eliminar.
/// </param>
public record DeleteIssueCommand(
    Guid ProjectId,
    Guid IssueId
) : IRequest, ITenantScopedRequest;
