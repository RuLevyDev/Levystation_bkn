using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;

namespace Levistation_bkn.Application.Features.Projects.Commands;

/// <summary>
/// Comando encargado de crear un nuevo proyecto
/// dentro del tenant activo.
/// </summary>
/// <param name="Name">
/// Nombre del proyecto.
/// </param>
/// <param name="Description">
/// DescripciÃ³n opcional del proyecto.
/// </param>
public record CreateProjectCommand(
    string Name,
    string? Description = null
) : IRequest<Guid>, ITenantScopedRequest;
