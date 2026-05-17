using MediatR;
using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Issues.Models;
using Levistation_bkn.Application.Features.Issues.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Issues.Handlers;

/// <summary>
/// Handler encargado de obtener las incidencias
/// de un proyecto dentro del tenant activo.
/// </summary>
public class GetCurrentProjectIssuesHandler
    : IRequestHandler<GetCurrentProjectIssuesQuery, IReadOnlyList<IssueSummary>>
{
    private readonly ICurrentTenantService _currentTenantService;
    private readonly IProjectRepository _projectRepository;
    private readonly IIssueRepository _issueRepository;

    /// <summary>
    /// Inicializa una nueva instancia del handler de consulta de incidencias por proyecto.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo de la request.
    /// </param>
    /// <param name="projectRepository">
    /// Repositorio utilizado para validar la existencia del proyecto.
    /// </param>
    /// <param name="issueRepository">
    /// Repositorio utilizado para obtener las incidencias del proyecto.
    /// </param>
    public GetCurrentProjectIssuesHandler(
        ICurrentTenantService currentTenantService,
        IProjectRepository projectRepository,
        IIssueRepository issueRepository)
    {
        _currentTenantService = currentTenantService;
        _projectRepository = projectRepository;
        _issueRepository = issueRepository;
    }

    /// <summary>
    /// Ejecuta el caso de uso de consulta de incidencias
    /// del proyecto indicado en el tenant activo.
    /// </summary>
    /// <param name="request">
    /// Query que contiene el identificador del proyecto.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// ColecciÃ³n de incidencias resumidas asociadas al proyecto.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Se produce cuando el tenant activo no fue resuelto correctamente.
    /// </exception>
    /// <exception cref="NotFoundException">
    /// Se produce cuando el proyecto solicitado no existe
    /// dentro del tenant actual.
    /// </exception>
    public async Task<IReadOnlyList<IssueSummary>> Handle(
        GetCurrentProjectIssuesQuery request,
        CancellationToken cancellationToken)
    {
        var tenantId = _currentTenantService.TenantId
            ?? throw new ArgumentException(
                "The X-Tenant-Id header is required.",
                "X-Tenant-Id");

        var project = await _projectRepository.GetByIdAsync(
                tenantId,
                request.ProjectId,
                cancellationToken)
            ?? throw new NotFoundException(
                "Project was not found in the current tenant.");

        var issues = await _issueRepository.GetByProjectIdAsync(
            tenantId,
            project.Id,
            cancellationToken);

        return issues
            .Select(issue => new IssueSummary(
                issue.Id,
                issue.ProjectId,
                issue.Title,
                issue.Description,
                issue.Status,
                issue.CreatedAt))
            .ToList();
    }
}
