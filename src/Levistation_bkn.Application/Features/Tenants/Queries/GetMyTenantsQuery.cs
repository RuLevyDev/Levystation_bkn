using MediatR;
using Levistation_bkn.Application.Features.Tenants.Models;

namespace Levistation_bkn.Application.Features.Tenants.Queries;

/// <summary>
/// Query encargada de obtener los tenants
/// asociados al usuario autenticado actual.
/// </summary>
public record GetMyTenantsQuery()
    : IRequest<IReadOnlyList<TenantSummary>>;
