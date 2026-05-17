using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Levistation_bkn.Application.Features.Issues.Commands;
using Levistation_bkn.Application.Features.Issues.Queries;
using Levistation_bkn.Application.Features.Projects.Commands;
using Levistation_bkn.Application.Features.Projects.Queries;
using Levistation_bkn.Application.Features.Tenants.Queries;

namespace Levistation_bkn.API.Controllers;

/// <summary>
/// Expone endpoints tenant-scoped para consulta de contexto actual
/// y gestiÃ³n de recursos por tenant.
/// </summary>
[Produces("application/json")]
[ApiController]
[Authorize]
[Route("api/tenants")]
public class TenantsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TenantsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Lista los tenants accesibles para el usuario autenticado.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelaciÃ³n del request.</param>
    /// <returns>ColecciÃ³n de tenants disponibles para el usuario actual.</returns>
    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        var tenants = await _mediator.Send(new GetMyTenantsQuery(), cancellationToken);
        return Ok(tenants);
    }

    /// <summary>
    /// Obtiene el tenant activo resuelto para el request actual.
    /// </summary>
    /// <remarks>
    /// El tenant activo se determina por <c>X-Tenant-Id</c> y se valida
    /// contra memberships activas en el pipeline de aplicaciÃ³n.
    /// </remarks>
    /// <param name="cancellationToken">Token de cancelaciÃ³n del request.</param>
    /// <returns>Resumen del tenant activo.</returns>
    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent(CancellationToken cancellationToken)
    {
        var tenant = await _mediator.Send(new GetCurrentTenantQuery(), cancellationToken);
        return Ok(tenant);
    }

    /// <summary>
    /// Lista miembros del tenant activo.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelaciÃ³n del request.</param>
    /// <returns>Listado de miembros y roles en el tenant actual.</returns>
    [HttpGet("current/members")]
    public async Task<IActionResult> GetCurrentMembers(CancellationToken cancellationToken)
    {
        var members = await _mediator.Send(new GetCurrentTenantMembersQuery(), cancellationToken);
        return Ok(members);
    }

    /// <summary>
    /// Lista proyectos del tenant activo.
    /// </summary>
    [HttpGet("current/projects")]
    public async Task<IActionResult> GetCurrentProjects(CancellationToken cancellationToken)
    {
        var projects = await _mediator.Send(new GetCurrentTenantProjectsQuery(), cancellationToken);
        return Ok(projects);
    }

    /// <summary>
    /// Crea un proyecto en el tenant activo.
    /// </summary>
    [HttpPost("current/projects")]
    public async Task<IActionResult> CreateCurrentProject(CreateProjectCommand command, CancellationToken cancellationToken)
    {
        var projectId = await _mediator.Send(command, cancellationToken);
        return Ok(new { id = projectId });
    }

    /// <summary>
    /// Actualiza un proyecto del tenant activo.
    /// </summary>
    [HttpPut("current/projects/{projectId:guid}")]
    public async Task<IActionResult> UpdateCurrentProject(Guid projectId, UpdateProjectCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command with { ProjectId = projectId }, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Elimina un proyecto del tenant activo.
    /// </summary>
    [HttpDelete("current/projects/{projectId:guid}")]
    public async Task<IActionResult> DeleteCurrentProject(Guid projectId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteProjectCommand(projectId), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Lista issues de un proyecto perteneciente al tenant activo.
    /// </summary>
    [HttpGet("current/projects/{projectId:guid}/issues")]
    public async Task<IActionResult> GetCurrentProjectIssues(Guid projectId, CancellationToken cancellationToken)
    {
        var issues = await _mediator.Send(new GetCurrentProjectIssuesQuery(projectId), cancellationToken);
        return Ok(issues);
    }

    /// <summary>
    /// Crea una issue en un proyecto del tenant activo.
    /// </summary>
    [HttpPost("current/projects/{projectId:guid}/issues")]
    public async Task<IActionResult> CreateCurrentProjectIssue(Guid projectId, CreateIssueCommand command, CancellationToken cancellationToken)
    {
        var issueId = await _mediator.Send(command with { ProjectId = projectId }, cancellationToken);
        return Ok(new { id = issueId });
    }

    /// <summary>
    /// Actualiza una issue en un proyecto del tenant activo.
    /// </summary>
    [HttpPut("current/projects/{projectId:guid}/issues/{issueId:guid}")]
    public async Task<IActionResult> UpdateCurrentProjectIssue(Guid projectId, Guid issueId, UpdateIssueCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command with { ProjectId = projectId, IssueId = issueId }, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Elimina una issue en un proyecto del tenant activo.
    /// </summary>
    [HttpDelete("current/projects/{projectId:guid}/issues/{issueId:guid}")]
    public async Task<IActionResult> DeleteCurrentProjectIssue(Guid projectId, Guid issueId, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteIssueCommand(projectId, issueId), cancellationToken);
        return NoContent();
    }
}

