using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;
using Levistation_bkn.Application.Features.Tenants.Models;

namespace Levistation_bkn.Application.Features.Tenants.Queries;

/// <summary>
/// Query encargada de obtener la informaciÃ³n
/// del tenant activo de la request.
/// </summary>
public record GetCurrentTenantQuery()
    : IRequest<TenantSummary>, ITenantScopedRequest;
