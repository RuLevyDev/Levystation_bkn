using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Features.Users.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Users;

public class RegisterUserHandlerTests
{
    [Fact]
    public async Task Handle_WithNewUser_CreatesUserTenantAndOwnerMembership()
    {
        var userRepository = new InMemoryUserRepository();
        var tenantRepository = new InMemoryTenantRepository();
        var membershipRepository = new InMemoryTenantMembershipRepository();
        var unitOfWork = new SpyUnitOfWork();
        var handler = new RegisterUserHandler(
            userRepository,
            tenantRepository,
            membershipRepository,
            new StubPasswordHasher(),
            unitOfWork);

        var result = await handler.Handle(
            new RegisterUserCommand("Ruben", "ruben@example.com", "secret123", "Acme"),
            CancellationToken.None);

        var user = Assert.Single(userRepository.Users);
        var tenant = Assert.Single(tenantRepository.Tenants);
        var membership = Assert.Single(membershipRepository.Memberships);

        Assert.Equal(result.UserId, user.Id);
        Assert.Equal(result.TenantId, tenant.Id);
        Assert.Equal("hashed:secret123", user.PasswordHash);
        Assert.Equal("acme", tenant.Slug);
        Assert.Equal(TenantRole.Owner, membership.Role);
        Assert.Equal(user.Id, membership.UserId);
        Assert.Equal(tenant.Id, membership.TenantId);
        Assert.True(unitOfWork.SaveChangesCalled);
    }

    [Fact]
    public async Task Handle_WhenEmailAlreadyExists_ThrowsInvalidOperationException()
    {
        var userRepository = new InMemoryUserRepository();
        await userRepository.AddAsync(new User("Existing", "ruben@example.com", "hash"), CancellationToken.None);

        var handler = new RegisterUserHandler(
            userRepository,
            new InMemoryTenantRepository(),
            new InMemoryTenantMembershipRepository(),
            new StubPasswordHasher(),
            new SpyUnitOfWork());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new RegisterUserCommand("Ruben", "ruben@example.com", "secret123"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenSlugExists_AppendsNumericSuffix()
    {
        var tenantRepository = new InMemoryTenantRepository(new Tenant("Acme", "acme"));
        var handler = new RegisterUserHandler(
            new InMemoryUserRepository(),
            tenantRepository,
            new InMemoryTenantMembershipRepository(),
            new StubPasswordHasher(),
            new SpyUnitOfWork());

        var result = await handler.Handle(
            new RegisterUserCommand("Ruben", "ruben@example.com", "secret123", "Acme"),
            CancellationToken.None);

        Assert.Equal("acme-1", result.TenantSlug);
    }

    private sealed class StubPasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return $"hashed:{password}";
        }

        public bool Verify(string password, string passwordHash)
        {
            return passwordHash == Hash(password);
        }
    }

    private sealed class InMemoryUserRepository : IUserRepository
    {
        public List<User> Users { get; } = new();

        public Task<User> AddAsync(User user, CancellationToken cancellationToken)
        {
            Users.Add(user);
            return Task.FromResult(user);
        }

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Users.SingleOrDefault(user => user.Id == id));
        }

        public Task<IReadOnlyList<User>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<User>>(Users.Where(user => ids.Contains(user.Id)).ToList());
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return Task.FromResult(Users.SingleOrDefault(user => user.Email == email));
        }
    }

    private sealed class InMemoryTenantRepository : ITenantRepository
    {
        public List<Tenant> Tenants { get; }

        public InMemoryTenantRepository(params Tenant[] tenants)
        {
            Tenants = tenants.ToList();
        }

        public Task<Tenant> AddAsync(Tenant tenant, CancellationToken cancellationToken)
        {
            Tenants.Add(tenant);
            return Task.FromResult(tenant);
        }

        public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(Tenants.SingleOrDefault(tenant => tenant.Id == id));
        }

        public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
        {
            return Task.FromResult(Tenants.SingleOrDefault(tenant => tenant.Slug == slug));
        }

        public Task<IReadOnlyList<Tenant>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Tenant>>(Tenants.Where(tenant => ids.Contains(tenant.Id)).ToList());
        }
    }

    private sealed class InMemoryTenantMembershipRepository : ITenantMembershipRepository
    {
        public List<TenantMembership> Memberships { get; } = new();

        public Task<TenantMembership> AddAsync(TenantMembership membership, CancellationToken cancellationToken)
        {
            Memberships.Add(membership);
            return Task.FromResult(membership);
        }

        public Task<TenantMembership?> GetByUserAndTenantAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Memberships.SingleOrDefault(membership => membership.UserId == userId && membership.TenantId == tenantId));
        }

        public Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>(Memberships.Where(membership => membership.UserId == userId).ToList());
        }

        public Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>(Memberships.Where(membership => membership.TenantId == tenantId).ToList());
        }

        public Task UpdateAsync(TenantMembership membership, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class SpyUnitOfWork : IUnitOfWork
    {
        public bool SaveChangesCalled { get; private set; }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            SaveChangesCalled = true;
            return Task.CompletedTask;
        }
    }
}

