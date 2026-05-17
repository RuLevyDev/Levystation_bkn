using MediatR;
using Levistation_bkn.Application.Features.Tenants.Models;

namespace Levistation_bkn.Application.Features.Tenants.Queries;

/// <summary>
/// Query encargada de obtener los tenants
/// asociados a un usuario especÃ­fico.
/// </summary>
/// <param name="UserId">
/// Identificador del usuario cuyos tenants serÃ¡n consultados.
/// </param>
public record GetUserTenantsQuery(Guid UserId)
    : IRequest<IReadOnlyList<TenantSummary>>;
