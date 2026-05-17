using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;
using Levistation_bkn.Infrastructure.Security;

namespace Levistation_bkn.UnitTests.Infrastructure.Security;

public class TenantAuthorizationServiceTests
{
    [Fact]
    public async Task EnsureMinimumRoleAsync_WhenRoleIsEnough_AllowsExecution()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var service = new TenantAuthorizationService(
            new StubCurrentUserService(userId),
            new StubCurrentTenantService(tenantId),
            new InMemoryTenantMembershipRepository(new TenantMembership(tenantId, userId, TenantRole.Owner)));

        await service.EnsureMinimumRoleAsync(TenantRole.Admin, CancellationToken.None);
    }

    [Fact]
    public async Task EnsureMinimumRoleAsync_WhenRoleIsTooLow_ThrowsForbiddenAccessException()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var service = new TenantAuthorizationService(
            new StubCurrentUserService(userId),
            new StubCurrentTenantService(tenantId),
            new InMemoryTenantMembershipRepository(new TenantMembership(tenantId, userId, TenantRole.Member)));

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            service.EnsureMinimumRoleAsync(TenantRole.Admin, CancellationToken.None));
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

