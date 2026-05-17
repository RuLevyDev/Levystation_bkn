using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;

namespace Levistation_bkn.Application.Features.Projects.Commands;

/// <summary>
/// Comando encargado de actualizar un proyecto
/// dentro del tenant activo.
/// </summary>
/// <param name="ProjectId">
/// Identificador del proyecto a actualizar.
/// </param>
/// <param name="Name">
/// Nuevo nombre del proyecto.
/// </param>
/// <param name="Description">
/// Nueva descripciÃ³n opcional del proyecto.
/// </param>
public record UpdateProjectCommand(
    Guid ProjectId,
    string Name,
    string? Description = null
) : IRequest, ITenantScopedRequest;
