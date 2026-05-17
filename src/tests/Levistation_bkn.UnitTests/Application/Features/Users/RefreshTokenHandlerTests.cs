using Microsoft.Extensions.Options;
using Levistation_bkn.Application.Configurations;
using Levistation_bkn.Application.Features.Users.Commands;
using Levistation_bkn.Application.Features.Users.Handlers;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Features.Users;

public class RefreshTokenHandlerTests
{
    [Fact]
    public async Task Handle_WithActiveToken_RevokesOldTokenAndReturnsNewTokens()
    {
        var user = new User("Ruben", "ruben@example.com", "hash");
        var oldRefreshToken = new RefreshToken(user.Id, "old-token", 60);
        var refreshTokenRepository = new InMemoryRefreshTokenRepository(oldRefreshToken);
        var unitOfWork = new SpyUnitOfWork();
        var handler = CreateHandler(
            refreshTokenRepository,
            new InMemoryUserRepository(user),
            new InMemoryTenantMembershipRepository(),
            new InMemoryTenantRepository(),
            unitOfWork);
        var command = new RefreshTokenCommand("old-token");

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(oldRefreshToken.IsRevoked);
        Assert.Equal($"jwt:{user.Id}", result.AccessToken);
        Assert.NotEqual("old-token", result.RefreshToken);
        Assert.Equal(2, refreshTokenRepository.RefreshTokens.Count);
        Assert.Contains(refreshTokenRepository.RefreshTokens, token => token.Token == result.RefreshToken && token.IsActive);
        Assert.Empty(result.Tenants);
        Assert.True(unitOfWork.SaveChangesCalled);
    }

    [Fact]
    public async Task Handle_WhenTokenDoesNotExist_ThrowsUnauthorizedAccessException()
    {
        var handler = CreateHandler(
            new InMemoryRefreshTokenRepository(),
            new InMemoryUserRepository(),
            new InMemoryTenantMembershipRepository(),
            new InMemoryTenantRepository(),
            new SpyUnitOfWork());
        var command = new RefreshTokenCommand("missing-token");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenTokenIsRevoked_ThrowsUnauthorizedAccessException()
    {
        var token = new RefreshToken(Guid.NewGuid(), "revoked-token", 60);
        token.Revoke();
        var handler = CreateHandler(
            new InMemoryRefreshTokenRepository(token),
            new InMemoryUserRepository(),
            new InMemoryTenantMembershipRepository(),
            new InMemoryTenantRepository(),
            new SpyUnitOfWork());
        var command = new RefreshTokenCommand("revoked-token");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ThrowsInvalidOperationException()
    {
        var token = new RefreshToken(Guid.NewGuid(), "token-value", 60);
        var handler = CreateHandler(
            new InMemoryRefreshTokenRepository(token),
            new InMemoryUserRepository(),
            new InMemoryTenantMembershipRepository(),
            new InMemoryTenantRepository(),
            new SpyUnitOfWork());
        var command = new RefreshTokenCommand("token-value");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    private static RefreshTokenHandler CreateHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        ITenantMembershipRepository tenantMembershipRepository,
        ITenantRepository tenantRepository,
        IUnitOfWork unitOfWork)
    {
        return new RefreshTokenHandler(
            refreshTokenRepository,
            userRepository,
            new StubJwtTokenGenerator(),
            tenantMembershipRepository,
            tenantRepository,
            unitOfWork,
            Options.Create(new RefreshTokenOptions { ExpireMinutes = 60 }));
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
        public List<RefreshToken> RefreshTokens { get; }

        public InMemoryRefreshTokenRepository(params RefreshToken[] refreshTokens)
        {
            RefreshTokens = refreshTokens.ToList();
        }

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

