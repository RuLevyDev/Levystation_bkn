using MediatR;
using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Issues.Commands;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Issues.Handlers;

/// <summary>
/// Handler encargado de crear nuevas incidencias
/// dentro del tenant y proyecto activos.
/// </summary>
public class CreateIssueHandler : IRequestHandler<CreateIssueCommand, Guid>
{
    private readonly ICurrentTenantService _currentTenantService;
    private readonly IProjectRepository _projectRepository;
    private readonly IIssueRepository _issueRepository;
    private readonly ITenantAuthorizationService _tenantAuthorizationService;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa una nueva instancia del handler de creaciÃ³n de incidencias.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo de la request.
    /// </param>
    /// <param name="projectRepository">
    /// Repositorio utilizado para acceder a proyectos.
    /// </param>
    /// <param name="issueRepository">
    /// Repositorio utilizado para persistir incidencias.
    /// </param>
    /// <param name="tenantAuthorizationService">
    /// Servicio encargado de validar autorizaciÃ³n contextual por tenant.
    /// </param>
    /// <param name="unitOfWork">
    /// Unidad de trabajo utilizada para persistir cambios de forma transaccional.
    /// </param>
    public CreateIssueHandler(
        ICurrentTenantService currentTenantService,
        IProjectRepository projectRepository,
        IIssueRepository issueRepository,
        ITenantAuthorizationService tenantAuthorizationService,
        IUnitOfWork unitOfWork)
    {
        _currentTenantService = currentTenantService;
        _projectRepository = projectRepository;
        _issueRepository = issueRepository;
        _tenantAuthorizationService = tenantAuthorizationService;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Ejecuta el caso de uso de creaciÃ³n de incidencias.
    /// </summary>
    /// <param name="request">
    /// Comando que contiene la informaciÃ³n de la incidencia a crear.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Identificador de la incidencia creada.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Se produce cuando el tenant activo no fue resuelto correctamente.
    /// </exception>
    /// <exception cref="NotFoundException">
    /// Se produce cuando el proyecto solicitado no existe
    /// dentro del tenant actual.
    /// </exception>
    public async Task<Guid> Handle(
        CreateIssueCommand request,
        CancellationToken cancellationToken)
    {
        await _tenantAuthorizationService.EnsureMinimumRoleAsync(
            TenantRole.Member,
            cancellationToken);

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

        var issue = new Issue(
            tenantId,
            project.Id,
            request.Title,
            request.Description);

        await _issueRepository.AddAsync(issue, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return issue.Id;
    }
}
