using Microsoft.Extensions.Options;
using Levistation_bkn.Application.Configurations;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Features.Users.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Users;

public class AuthenticateUserHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCredentials_ReturnsTokensAndPersistsRefreshToken()
    {
        var user = new User("Ruben", "ruben@example.com", "hashed:secret123");
        var userRepository = new InMemoryUserRepository(user);
        var refreshTokenRepository = new InMemoryRefreshTokenRepository();
        var membershipRepository = new InMemoryTenantMembershipRepository();
        var tenantRepository = new InMemoryTenantRepository();
        var unitOfWork = new SpyUnitOfWork();
        var handler = CreateHandler(userRepository, refreshTokenRepository, membershipRepository, tenantRepository, unitOfWork);
        var command = new AuthenticateUserCommand("ruben@example.com", "secret123");

        var result = await handler.Handle(command, CancellationToken.None);

        var refreshToken = Assert.Single(refreshTokenRepository.RefreshTokens);
        Assert.Equal($"jwt:{user.Id}", result.AccessToken);
        Assert.Equal(refreshToken.Token, result.RefreshToken);
        Assert.Equal(user.Id, refreshToken.UserId);
        Assert.True(refreshToken.IsActive);
        Assert.Empty(result.Tenants);
        Assert.True(unitOfWork.SaveChangesCalled);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ThrowsUnauthorizedAccessException()
    {
        var handler = CreateHandler(
            new InMemoryUserRepository(),
            new InMemoryRefreshTokenRepository(),
            new InMemoryTenantMembershipRepository(),
            new InMemoryTenantRepository(),
            new SpyUnitOfWork());
        var command = new AuthenticateUserCommand("missing@example.com", "secret123");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenPasswordIsInvalid_ThrowsUnauthorizedAccessException()
    {
        var user = new User("Ruben", "ruben@example.com", "hashed:secret123");
        var handler = CreateHandler(
            new InMemoryUserRepository(user),
            new InMemoryRefreshTokenRepository(),
            new InMemoryTenantMembershipRepository(),
            new InMemoryTenantRepository(),
            new SpyUnitOfWork());
        var command = new AuthenticateUserCommand("ruben@example.com", "wrong-password");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    private static AuthenticateUserHandler CreateHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITenantMembershipRepository tenantMembershipRepository,
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork)
    {
        return new AuthenticateUserHandler(
            userRepository,
            new StubPasswordHasher(),
            new StubJwtTokenGenerator(),
            refreshTokenRepository,
            tenantMembershipRepository,
            tenantRepository,
            unitOfWork,
            Options.Create(new RefreshTokenOptions { ExpireMinutes = 60 }));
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

    private sealed class StubJwtTokenGenerator : IJwtTokenGenerator
    {
        public string GenerateToken(User user)
        {
            return $"jwt:{user.Id}";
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

    private sealed class InMemoryRefreshTokenRepository : IRefreshTokenRepository
    {
        public List<RefreshToken> RefreshTokens { get; } = new();

        public Task<RefreshToken> AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
        {
            RefreshTokens.Add(refreshToken);
            return Task.FromResult(refreshToken);
        }

        public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken)
        {
            return Task.FromResult(RefreshTokens.SingleOrDefault(refreshToken => refreshToken.Token == token));
        }

        public Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryTenantMembershipRepository : ITenantMembershipRepository
    {
        public Task<TenantMembership> AddAsync(TenantMembership membership, CancellationToken cancellationToken)
        {
            return Task.FromResult(membership);
        }

        public Task<TenantMembership?> GetByUserAndTenantAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult<TenantMembership?>(null);
        }

        public Task<IReadOnlyList<TenantMembership>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>([]);
        }

        public Task<IReadOnlyList<TenantMembership>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<TenantMembership>>([]);
        }

        public Task UpdateAsync(TenantMembership membership, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryTenantRepository : ITenantRepository
    {
        public Task<Tenant> AddAsync(Tenant tenant, CancellationToken cancellationToken)
        {
            return Task.FromResult(tenant);
        }

        public Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult<Tenant?>(null);
        }

        public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
        {
            return Task.FromResult<Tenant?>(null);
        }

        public Task<IReadOnlyList<Tenant>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Tenant>>([]);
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

