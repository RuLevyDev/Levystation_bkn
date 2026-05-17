using MediatR;
using Levistation_bkn.Application.Features.Tenants.Contracts;
using Levistation_bkn.Application.Features.Tenants.Models;

namespace Levistation_bkn.Application.Features.Tenants.Queries;

/// <summary>
/// Query encargada de obtener los miembros
/// asociados al tenant activo.
/// </summary>
public record GetCurrentTenantMembersQuery()
    : IRequest<IReadOnlyList<TenantMemberSummary>>, ITenantScopedRequest;
