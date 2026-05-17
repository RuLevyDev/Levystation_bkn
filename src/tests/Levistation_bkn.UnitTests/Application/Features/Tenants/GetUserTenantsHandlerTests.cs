using Levistation_bkn.Application.Features.Tenants.Handlers;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Tenants;

public class GetUserTenantsHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsOnlyActiveMembershipsWithExistingActiveTenants()
    {
        var userId = Guid.NewGuid();
        var activeTenant = new Tenant("Acme", "acme");
        var inactiveTenant = new Tenant("Beta", "beta");
        inactiveTenant.Deactivate();

        var memberships = new[]
        {
            new TenantMembership(activeTenant.Id, userId, TenantRole.Owner),
            new TenantMembership(inactiveTenant.Id, userId, TenantRole.Member)
        };

        memberships[1].Deactivate();

        var handler = new GetUserTenantsHandler(
            new InMemoryTenantMembershipRepository(memberships),
            new InMemoryTenantRepository(activeTenant, inactiveTenant));

        var result = await handler.Handle(new GetUserTenantsQuery(userId), CancellationToken.None);

        var tenant = Assert.Single(result);
        Assert.Equal(activeTenant.Id, tenant.TenantId);
        Assert.Equal(TenantRole.Owner, tenant.Role);
    }

    private sealed class InMemoryTenantMembershipRepository : ITenantMembershipRepository
    {
        private readonly List<TenantMembership> _memberships;

        public InMemoryTenantMembershipRepository(params TenantMembership[] memberships)
        {
            _memberships = memberships.ToList();
        }

        public Task<TenantMembership> AddAsync(TenantMembership membership, CancellationToken cancellationToken)
        {
            _memberships.Add(membership);
            return Task.FromResult(membership);
        }

        public Task<TenantMembership?> GetByUserAndTenantAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult(_memberships.SingleOrDefault(membership => membership.UserId == userId && membership.TenantId == tenantId));
        }

        public Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>(_memberships.Where(membership => membership.UserId == userId).ToList());
        }

        public Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>(_memberships.Where(membership => membership.TenantId == tenantId).ToList());
        }

        public Task UpdateAsync(TenantMembership membership, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryTenantRepository : ITenantRepository
    {
        private readonly List<Tenant> _tenants;

        public InMemoryTenantRepository(params Tenant[] tenants)
        {
            _tenants = tenants.ToList();
        }

        public Task<Tenant> AddAsync(Tenant tenant, CancellationToken cancellationToken)
        {
            _tenants.Add(tenant);
            return Task.FromResult(tenant);
        }

        public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(_tenants.SingleOrDefault(tenant => tenant.Id == id));
        }

        public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
        {
            return Task.FromResult(_tenants.SingleOrDefault(tenant => tenant.Slug == slug));
        }

        public Task<IReadOnlyList<Tenant>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Tenant>>(_tenants.Where(tenant => ids.Contains(tenant.Id)).ToList());
        }
    }
}

