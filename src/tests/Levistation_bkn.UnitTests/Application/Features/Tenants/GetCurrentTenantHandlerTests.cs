using Levistation_bkn.Application.Features.Tenants.Handlers;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Tenants;

public class GetCurrentTenantHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsCurrentTenantSummary()
    {
        var userId = Guid.NewGuid();
        var tenant = new Tenant("Acme", "acme");
        var membership = new TenantMembership(tenant.Id, userId, TenantRole.Admin);
        var handler = new GetCurrentTenantHandler(
            new StubCurrentTenantService(tenant.Id),
            new StubCurrentUserService(userId),
            new InMemoryTenantRepository(tenant),
            new InMemoryTenantMembershipRepository(membership));

        var result = await handler.Handle(new GetCurrentTenantQuery(), CancellationToken.None);

        Assert.Equal(tenant.Id, result.TenantId);
        Assert.Equal("Acme", result.Name);
        Assert.Equal(TenantRole.Admin, result.Role);
    }

    private sealed class StubCurrentUserService : ICurrentUserService
    {
        public StubCurrentUserService(Guid? userId)
        {
            UserId = userId;
        }

        public bool IsAuthenticated => UserId is not null;

        public Guid? UserId { get; }
    }

    private sealed class StubCurrentTenantService : ICurrentTenantService
    {
        public StubCurrentTenantService(Guid? tenantId)
        {
            TenantId = tenantId;
        }

        public Guid? TenantId { get; }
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
            return Task.FromResult(_memberships.SingleOrDefault(
                membership => membership.UserId == userId && membership.TenantId == tenantId));
        }

        public Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>(
                _memberships.Where(membership => membership.UserId == userId).ToList());
        }

        public Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>(
                _memberships.Where(membership => membership.TenantId == tenantId).ToList());
        }

        public Task UpdateAsync(TenantMembership membership, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}

