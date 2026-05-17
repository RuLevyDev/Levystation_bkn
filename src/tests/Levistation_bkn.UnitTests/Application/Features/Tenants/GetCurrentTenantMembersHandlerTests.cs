using Levistation_bkn.Application.Features.Tenants.Handlers;
using Levistation_bkn.Application.Features.Tenants.Queries;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Tenants;

public class GetCurrentTenantMembersHandlerTests
{
    [Fact]
    public async Task Handle_WhenUserIsAdmin_ReturnsTenantMembers()
    {
        var tenantId = Guid.NewGuid();
        var owner = new User("Owner", "owner@example.com", "hash");
        var member = new User("Member", "member@example.com", "hash");
        var memberships = new[]
        {
            new TenantMembership(tenantId, owner.Id, TenantRole.Admin),
            new TenantMembership(tenantId, member.Id, TenantRole.Member)
        };

        var handler = new GetCurrentTenantMembersHandler(
            new StubCurrentTenantService(tenantId),
            new InMemoryTenantMembershipRepository(memberships),
            new InMemoryUserRepository(owner, member),
            new AllowTenantAuthorizationService());

        var result = await handler.Handle(new GetCurrentTenantMembersQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, item => item.Email == "owner@example.com" && item.Role == TenantRole.Admin);
        Assert.Contains(result, item => item.Email == "member@example.com" && item.Role == TenantRole.Member);
    }

    private sealed class StubCurrentTenantService : ICurrentTenantService
    {
        public StubCurrentTenantService(Guid? tenantId)
        {
            TenantId = tenantId;
        }

        public Guid? TenantId { get; }
    }

    private sealed class AllowTenantAuthorizationService : ITenantAuthorizationService
    {
        public Task EnsureMinimumRoleAsync(TenantRole requiredRole, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users;

        public InMemoryUserRepository(params User[] users)
        {
            _users = users.ToList();
        }

        public Task<User> AddAsync(User user, CancellationToken cancellationToken)
        {
            _users.Add(user);
            return Task.FromResult(user);
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(_users.SingleOrDefault(user => user.Id == id));
        }

        public Task<IReadOnlyList<User>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<User>>(_users.Where(user => ids.Contains(user.Id)).ToList());
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return Task.FromResult(_users.SingleOrDefault(user => user.Email == email));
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

