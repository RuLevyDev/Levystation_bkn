using MediatR;
using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Projects.Commands;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Projects.Handlers;

/// <summary>
/// Handler encargado de actualizar proyectos
/// dentro del tenant activo.
/// </summary>
public class UpdateProjectHandler : IRequestHandler<UpdateProjectCommand>
{
    private readonly ICurrentTenantService _currentTenantService;
    private readonly IProjectRepository _projectRepository;
    private readonly ITenantAuthorizationService _tenantAuthorizationService;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa una nueva instancia del handler de actualizaciÃ³n de proyectos.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo de la request.
    /// </param>
    /// <param name="projectRepository">
    /// Repositorio utilizado para obtener y actualizar proyectos.
    /// </param>
    /// <param name="tenantAuthorizationService">
    /// Servicio encargado de validar autorizaciÃ³n contextual por tenant.
    /// </param>
    /// <param name="unitOfWork">
    /// Unidad de trabajo utilizada para persistir cambios de forma transaccional.
    /// </param>
    public UpdateProjectHandler(
        ICurrentTenantService currentTenantService,
        IProjectRepository projectRepository,
        ITenantAuthorizationService tenantAuthorizationService,
        IUnitOfWork unitOfWork)
    {
        _currentTenantService = currentTenantService;
        _projectRepository = projectRepository;
        _tenantAuthorizationService = tenantAuthorizationService;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Ejecuta el caso de uso de actualizaciÃ³n de proyectos.
    /// </summary>
    /// <param name="request">
    /// Comando que contiene los datos actualizados del proyecto.
    /// </param>
    /// <param name="cancellationToken">
    /// Token utilizado para cancelar la operaciÃ³n asincrÃ³nica.
    /// </param>
    /// <returns>
    /// Una tarea que representa la operaciÃ³n asincrÃ³nica.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Se produce cuando el tenant activo no fue resuelto correctamente.
    /// </exception>
    /// <exception cref="NotFoundException">
    /// Se produce cuando el proyecto solicitado no existe
    /// dentro del tenant actual.
    /// </exception>
    public async Task Handle(
        UpdateProjectCommand request,
        CancellationToken cancellationToken)
    {
        await _tenantAuthorizationService.EnsureMinimumRoleAsync(
            TenantRole.Admin,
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

        project.Rename(request.Name);
        project.UpdateDescription(request.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
