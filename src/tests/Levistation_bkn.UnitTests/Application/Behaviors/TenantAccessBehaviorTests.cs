using MediatR;
using Levistation_bkn.Application.Behaviors;
using Levistation_bkn.Application.Exceptions;
using Levistation_bkn.Application.Features.Tenants.Contracts;
using Levistation_bkn.Application.Interfaces;
using Levistation_bkn.Domain.Entities;
using Levistation_bkn.Domain.Repositories;

namespace Levistation_bkn.UnitTests.Application.Behaviors;

public class TenantAccessBehaviorTests
{
    [Fact]
    public async Task Handle_WhenRequestIsNotTenantScoped_SkipsValidation()
    {
        var behavior = CreateBehavior(
            new StubCurrentUserService(Guid.NewGuid()),
            new StubCurrentTenantService(Guid.NewGuid()),
            new InMemoryTenantMembershipRepository());

        var response = await behavior.Handle(
            new PlainRequest(),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        Assert.Equal("ok", response);
    }

    [Fact]
    public async Task Handle_WhenTenantHeaderIsMissing_ThrowsArgumentException()
    {
        var behavior = CreateBehavior(
            new StubCurrentUserService(Guid.NewGuid()),
            new StubCurrentTenantService(null),
            new InMemoryTenantMembershipRepository());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            behavior.Handle(new TenantRequest(), _ => Task.FromResult("ok"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenMembershipIsMissing_ThrowsForbiddenAccessException()
    {
        var behavior = CreateBehavior(
            new StubCurrentUserService(Guid.NewGuid()),
            new StubCurrentTenantService(Guid.NewGuid()),
            new InMemoryTenantMembershipRepository());

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            behavior.Handle(new TenantRequest(), _ => Task.FromResult("ok"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenMembershipIsActive_ContinuesPipeline()
    {
        var userId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var behavior = CreateBehavior(
            new StubCurrentUserService(userId),
            new StubCurrentTenantService(tenantId),
            new InMemoryTenantMembershipRepository(
                new TenantMembership(tenantId, userId, TenantRole.Owner)));

        var response = await behavior.Handle(
            new TenantRequest(),
            _ => Task.FromResult("ok"),
            CancellationToken.None);

        Assert.Equal("ok", response);
    }

    private static TenantAccessBehavior<IRequest<string>, string> CreateBehavior(
        ICurrentUserService currentUserService,
        ICurrentTenantService currentTenantService,
        ITenantMembershipRepository tenantMembershipRepository)
    {
        return new TenantAccessBehavior<IRequest<string>, string>(
            currentUserService,
            currentTenantService,
            tenantMembershipRepository);
    }

    private sealed record PlainRequest() : IRequest<string>;

    private sealed record TenantRequest() : IRequest<string>, ITenantScopedRequest;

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

