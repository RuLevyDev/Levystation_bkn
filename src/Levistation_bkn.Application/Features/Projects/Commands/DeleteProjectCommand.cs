using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;

namespace Levistation_bkn.Application.Features.Projects.Commands;

/// <summary>
/// Comando encargado de eliminar un proyecto
/// dentro del tenant activo.
/// </summary>
/// <param name="ProjectId">
/// Identificador del proyecto a eliminar.
/// </param>
public record DeleteProjectCommand(Guid ProjectId)
    : IRequest, ITenantScopedRequest;
