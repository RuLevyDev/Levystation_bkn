using MediatR;
using Levistation_bkn.Application.Features.Projects.Models;
using Levistation_bkn.Application.Features.Tenants.Contracts;

namespace Levistation_bkn.Application.Features.Projects.Queries;

/// <summary>
/// Query encargada de obtener los proyectos
/// asociados al tenant activo.
/// </summary>
public record GetCurrentTenantProjectsQuery()
    : IRequest<IReadOnlyList<ProjectSummary>>, ITenantScopedRequest;
