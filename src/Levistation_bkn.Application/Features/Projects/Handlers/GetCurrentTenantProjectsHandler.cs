using MediatR;
using Levistation_bkn.Application.Features.Projects.Models;
using Levistation_bkn.Application.Features.Projects.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Projects.Handlers;

/// <summary>
/// Handler encargado de obtener los proyectos
/// asociados al tenant activo.
/// </summary>
public class GetCurrentTenantProjectsHandler
    : IRequestHandler<GetCurrentTenantProjectsQuery, IReadOnlyList<ProjectSummary>>
{
    private readonly ICurrentTenantService _currentTenantService;
    private readonly IProjectRepository _projectRepository;

    /// <summary>
    /// Inicializa una nueva instancia del handler de consulta de proyectos.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo de la request.
    /// </param>
    /// <param name="projectRepository">
    /// Repositorio utilizado para obtener proyectos del tenant.
    /// </param>
    public GetCurrentTenantProjectsHandler(
        ICurrentTenantService currentTenantService,
        IProjectRepository projectRepository)
    {
        _currentTenantService = currentTenantService;
        _projectRepository = projectRepository;
    }

    /// <summary>
    /// Ejecuta el caso de uso de consulta de proyectos
    /// del tenant activo.
    /// </summary>
    /// <param name="request">
    /// Query utilizada para solicitar los proyectos del tenant actual.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n resumida de proyectos pertenecientes al tenant activo.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Se produce cuando el tenant activo no fue resuelto correctamente.
    /// </exception>
    public async Task<IReadOnlyList<ProjectSummary>> Handle(
        GetCurrentTenantProjectsQuery request,
        CancellationToken cancellationToken)
    {
        var tenantId = _currentTenantService.TenantId
            ?? throw new ArgumentException(
                "The X-Tenant-Id header is required.",
                "X-Tenant-Id");

        var projects = await _projectRepository.GetByTenantIdAsync(
            tenantId,
            cancellationToken);

        return projects
            .Select(project => new ProjectSummary(
                project.Id,
                project.Name,
                project.Description,
                project.CreatedAt))
            .ToList();
    }
}
