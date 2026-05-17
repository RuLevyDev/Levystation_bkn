using MediatR;
using Levistation_bkn.Application.Features.Issues.Models;
using Levistation_bkn.Application.Features.Tenants.Contracts;

namespace Levistation_bkn.Application.Features.Issues.Queries;

/// <summary>
/// Query encargada de obtener las incidencias
/// asociadas al proyecto del tenant activo.
/// </summary>
/// <param name="ProjectId">
/// Identificador del proyecto cuyas incidencias serÃ¡n consultadas.
/// </param>
public record GetCurrentProjectIssuesQuery(Guid ProjectId)
    : IRequest<IReadOnlyList<IssueSummary>>, ITenantScopedRequest;
    
