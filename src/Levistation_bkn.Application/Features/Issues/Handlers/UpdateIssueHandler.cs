using MediatR;
using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Issues.Commands;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.Application.Features.Issues.Handlers;

/// <summary>
/// Handler encargado de actualizar incidencias
/// dentro del tenant y proyecto activos.
/// </summary>
public class UpdateIssueHandler : IRequestHandler<UpdateIssueCommand>
{
    private readonly ICurrentTenantService _currentTenantService;
    private readonly IIssueRepository _issueRepository;
    private readonly ITenantAuthorizationService _tenantAuthorizationService;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Inicializa una nueva instancia del handler de actualizaciÃ³n de incidencias.
    /// </summary>
    /// <param name="currentTenantService">
    /// Servicio que expone el tenant activo de la request.
    /// </param>
    /// <param name="issueRepository">
    /// Repositorio utilizado para obtener y actualizar incidencias.
    /// </param>
    /// <param name="tenantAuthorizationService">
    /// Servicio encargado de validar autorizaciÃ³n contextual por tenant.
    /// </param>
    /// <param name="unitOfWork">
    /// Unidad de trabajo utilizada para persistir cambios de forma transaccional.
    /// </param>
    public UpdateIssueHandler(
        ICurrentTenantService currentTenantService,
        IIssueRepository issueRepository,
        ITenantAuthorizationService tenantAuthorizationService,
        IUnitOfWork unitOfWork)
    {
        _currentTenantService = currentTenantService;
        _issueRepository = issueRepository;
        _tenantAuthorizationService = tenantAuthorizationService;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Ejecuta el caso de uso de actualizaciÃ³n de incidencias.
    /// </summary>
    /// <param name="request">
    /// Comando que contiene los datos actualizados de la incidencia.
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
    /// Se produce cuando la incidencia solicitada no existe
    /// dentro del proyecto actual.
    /// </exception>
    public async Task Handle(
        UpdateIssueCommand request,
        CancellationToken cancellationToken)
    {
        await _tenantAuthorizationService.EnsureMinimumRoleAsync(
            TenantRole.Member,
            cancellationToken);

        var tenantId = _currentTenantService.TenantId
            ?? throw new ArgumentException(
                "The X-Tenant-Id header is required.",
                "X-Tenant-Id");

        var issue = await _issueRepository.GetByIdAsync(
                tenantId,
                request.ProjectId,
                request.IssueId,
                cancellationToken)
            ?? throw new NotFoundException(
                "Issue was not found in the current project.");

        issue.Rename(request.Title);
        issue.UpdateDescription(request.Description);
        issue.ChangeStatus(request.Status);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
